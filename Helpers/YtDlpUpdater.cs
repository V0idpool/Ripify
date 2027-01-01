#nullable enable

using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Ripify.Helpers
{
    public sealed record YtDlpUpdateResult(
        bool Updated,
        bool ShouldRetry,
        string LocalVersion,
        string LatestVersion,
        string Message);

    public static class YtDlpUpdater
    {
        private const string LatestReleaseApi = "https://api.github.com/repos/yt-dlp/yt-dlp/releases/latest";
        private const string DirectLatestExeUrl = "https://github.com/yt-dlp/yt-dlp/releases/latest/download/yt-dlp.exe";

        private static readonly HttpClient ApiHttp = CreateClient(TimeSpan.FromSeconds(30));
        private static readonly HttpClient DownloadHttp = CreateClient(TimeSpan.FromMinutes(10));
        private static readonly SemaphoreSlim UpdateLock = new(1, 1);

        private static DateTime _lastCheckUtc = DateTime.MinValue;
        private static DateTime _lastUpdateAppliedUtc = DateTime.MinValue;
        private static readonly TimeSpan AutoCheckCooldown = TimeSpan.FromMinutes(10);

        private static HttpClient CreateClient(TimeSpan timeout)
        {
            var client = new HttpClient { Timeout = timeout };
            client.DefaultRequestHeaders.UserAgent.ParseAdd("Ripify-Updater/1.0");
            client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
            return client;
        }

        public static void CleanupOldBinaries(string baseDir)
        {
            try
            {
                foreach (string pattern in new[] { "yt-dlp.exe*.old", "yt-dlp.exe.new" })
                {
                    foreach (string oldFile in Directory.GetFiles(baseDir, pattern))
                    {
                        try { File.Delete(oldFile); } catch { }
                    }
                }
            }
            catch { }
        }

        public static async Task<string> GetLocalVersion(string ytDlpPath, CancellationToken ct = default)
        {
            if (!File.Exists(ytDlpPath)) return string.Empty;

            try
            {
                ProcessResult res = await ProcessRunner.RunAsync(
                    ytDlpPath,
                    new[] { "--version" },
                    new ProcessRunOptions
                    {
                        CaptureStdout = true,
                        Timeout = TimeSpan.FromSeconds(20)
                    },
                    ct).ConfigureAwait(false);

                if (res.TimedOut || res.ExitCode != 0 || string.IsNullOrWhiteSpace(res.Stdout))
                    return string.Empty;

                return res.Stdout
                    .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                    .FirstOrDefault()?.Trim() ?? string.Empty;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch
            {
                return string.Empty;
            }
        }

        public static async Task<YtDlpUpdateResult> CheckAndUpdate(
            string ytDlpPath,
            bool forceCheck,
            DateTime? attemptStartedUtc = null,
            Action<string>? onStatus = null,
            CancellationToken ct = default)
        {
            await UpdateLock.WaitAsync(ct).ConfigureAwait(false);
            string tempPath = $"{ytDlpPath}.{Guid.NewGuid():N}.new";
            string? backupPath = null;
            bool movedOriginal = false;

            try
            {
                if (!forceCheck && attemptStartedUtc.HasValue && _lastUpdateAppliedUtc > attemptStartedUtc.Value)
                {
                    string ver = await GetLocalVersion(ytDlpPath, ct).ConfigureAwait(false);
                    return new YtDlpUpdateResult(false, true, ver, ver, $"yt-dlp was just updated to {ver}; retrying track.");
                }

                if (!forceCheck && (DateTime.UtcNow - _lastCheckUtc) < AutoCheckCooldown)
                {
                    string ver = await GetLocalVersion(ytDlpPath, ct).ConfigureAwait(false);
                    return new YtDlpUpdateResult(false, false, ver, ver, "Already checked for yt-dlp updates recently.");
                }

                _lastCheckUtc = DateTime.UtcNow;

                string localVersion = await GetLocalVersion(ytDlpPath, ct).ConfigureAwait(false);
                if (string.IsNullOrEmpty(localVersion) && File.Exists(ytDlpPath) && !forceCheck)
                {
                    return new YtDlpUpdateResult(false, false, string.Empty, string.Empty, "Could not verify local yt-dlp version; skipping auto-update.");
                }

                onStatus?.Invoke($"Checking GitHub for yt-dlp updates (installed: {(string.IsNullOrEmpty(localVersion) ? "unknown" : localVersion)})...");

                string latestTag = string.Empty;
                string downloadUrl = DirectLatestExeUrl;

                using (var resp = await ApiHttp.GetAsync(LatestReleaseApi, ct).ConfigureAwait(false))
                {
                    resp.EnsureSuccessStatusCode();
                    string json = await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(false);

                    using JsonDocument doc = JsonDocument.Parse(json);
                    JsonElement root = doc.RootElement;

                    latestTag = root.TryGetProperty("tag_name", out var tagProp)
                        ? (tagProp.GetString() ?? string.Empty).Trim().TrimStart('v', 'V')
                        : string.Empty;

                    if (root.TryGetProperty("assets", out var assetsProp) && assetsProp.ValueKind == JsonValueKind.Array)
                    {
                        foreach (JsonElement asset in assetsProp.EnumerateArray())
                        {
                            string name = asset.TryGetProperty("name", out var n) ? n.GetString() ?? "" : "";
                            if (name.Equals("yt-dlp.exe", StringComparison.OrdinalIgnoreCase))
                            {
                                string? assetUrl = asset.TryGetProperty("browser_download_url", out var u) ? u.GetString() : null;
                                if (!string.IsNullOrWhiteSpace(assetUrl))
                                    downloadUrl = assetUrl;
                                break;
                            }
                        }
                    }
                }

                if (string.IsNullOrWhiteSpace(latestTag))
                    return new YtDlpUpdateResult(false, false, localVersion, string.Empty, "Could not read latest yt-dlp release tag from GitHub.");

                if (!IsNewerVersion(localVersion, latestTag))
                {
                    return new YtDlpUpdateResult(false, false, localVersion, latestTag, $"yt-dlp is already up to date ({localVersion}).");
                }

                onStatus?.Invoke($"Updating yt-dlp {localVersion} -> {latestTag} from GitHub...");

                using (var dlResp = await DownloadHttp.GetAsync(downloadUrl, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false))
                {
                    dlResp.EnsureSuccessStatusCode();
                    await using var netStream = await dlResp.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
                    await using var fileStream = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None, 81920, useAsync: true);
                    await netStream.CopyToAsync(fileStream, ct).ConfigureAwait(false);
                }

                if (new FileInfo(tempPath).Length < 1_000_000)
                {
                    return new YtDlpUpdateResult(false, false, localVersion, latestTag, "Downloaded yt-dlp.exe was unexpectedly small; aborted swap.");
                }

                if (File.Exists(ytDlpPath))
                {
                    backupPath = $"{ytDlpPath}.{DateTime.UtcNow.Ticks}.old";
                    File.Move(ytDlpPath, backupPath, overwrite: true);
                    movedOriginal = true;
                }

                File.Move(tempPath, ytDlpPath, overwrite: true);
                movedOriginal = false;
                _lastUpdateAppliedUtc = DateTime.UtcNow;

                await ClearCache(ytDlpPath, ct).ConfigureAwait(false);

                string verified = await GetLocalVersion(ytDlpPath, ct).ConfigureAwait(false);
                return new YtDlpUpdateResult(true, true, verified, latestTag, $"Updated yt-dlp to {verified} and cleared player cache.");
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                TryRollback(ytDlpPath, backupPath, movedOriginal);
                return new YtDlpUpdateResult(false, false, string.Empty, string.Empty, $"yt-dlp update check failed: {ex.Message}");
            }
            catch (OperationCanceledException)
            {
                TryRollback(ytDlpPath, backupPath, movedOriginal);
                throw;
            }
            finally
            {
                try { if (File.Exists(tempPath)) File.Delete(tempPath); } catch { }
                UpdateLock.Release();
            }
        }

        private static void TryRollback(string ytDlpPath, string? backupPath, bool movedOriginal)
        {
            if (!movedOriginal || string.IsNullOrEmpty(backupPath)) return;
            try
            {
                if (!File.Exists(ytDlpPath) && File.Exists(backupPath))
                    File.Move(backupPath, ytDlpPath, overwrite: true);
            }
            catch (Exception ex)
            {
                ExceptionHandler.LogMessage($"Failed to roll back yt-dlp.exe from backup: {ex.Message}");
            }
        }

        private static async Task ClearCache(string ytDlpPath, CancellationToken ct)
        {
            try
            {
                await ProcessRunner.RunAsync(
                    ytDlpPath,
                    new[] { "--rm-cache-dir" },
                    new ProcessRunOptions { Timeout = TimeSpan.FromSeconds(20) },
                    ct).ConfigureAwait(false);
            }
            catch (OperationCanceledException) { throw; }
            catch { }
        }

        private static bool IsNewerVersion(string localVersion, string remoteVersion)
        {
            if (string.IsNullOrWhiteSpace(localVersion)) return true;

            string[] lParts = localVersion.Split('.', StringSplitOptions.RemoveEmptyEntries);
            string[] rParts = remoteVersion.Split('.', StringSplitOptions.RemoveEmptyEntries);
            int max = Math.Max(lParts.Length, rParts.Length);

            for (int i = 0; i < max; i++)
            {
                int l = i < lParts.Length && int.TryParse(lParts[i], out int lv) ? lv : 0;
                int r = i < rParts.Length && int.TryParse(rParts[i], out int rv) ? rv : 0;
                if (r != l) return r > l;
            }

            return false;
        }
    }
}
