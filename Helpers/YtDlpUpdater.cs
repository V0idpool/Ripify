#nullable enable

using System;
using System.Diagnostics;
using System.IO;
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

        private static readonly HttpClient Http = CreateClient();
        private static readonly SemaphoreSlim UpdateLock = new(1, 1);

        private static DateTime _lastCheckUtc = DateTime.MinValue;
        private static DateTime _lastUpdateAppliedUtc = DateTime.MinValue;
        private static readonly TimeSpan AutoCheckCooldown = TimeSpan.FromMinutes(10);

        private static HttpClient CreateClient()
        {
            var client = new HttpClient { Timeout = TimeSpan.FromSeconds(45) };
            client.DefaultRequestHeaders.UserAgent.ParseAdd("Ripify-Updater/1.0");
            client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
            return client;
        }

        public static void CleanupOldBinaries(string baseDir)
        {
            try
            {
                foreach (string oldFile in Directory.GetFiles(baseDir, "yt-dlp.exe*.old"))
                {
                    try { File.Delete(oldFile); } catch { }
                }
            }
            catch { }
        }

        public static async Task<string> GetLocalVersionAsync(string ytDlpPath, CancellationToken ct = default)
        {
            if (!File.Exists(ytDlpPath)) return string.Empty;

            try
            {
                using var p = Process.Start(new ProcessStartInfo
                {
                    FileName = ytDlpPath,
                    Arguments = "--version",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                });

                if (p == null) return string.Empty;
                string output = (await p.StandardOutput.ReadToEndAsync(ct)).Trim();
                await p.WaitForExitAsync(ct);
                return output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)[0].Trim();
            }
            catch
            {
                return string.Empty;
            }
        }

        public static async Task<YtDlpUpdateResult> CheckAndUpdateAsync(
            string ytDlpPath,
            bool forceCheck,
            DateTime? attemptStartedUtc = null,
            Action<string>? onStatus = null,
            CancellationToken ct = default)
        {
            await UpdateLock.WaitAsync(ct);
            try
            {
                if (!forceCheck && attemptStartedUtc.HasValue && _lastUpdateAppliedUtc > attemptStartedUtc.Value)
                {
                    string ver = await GetLocalVersionAsync(ytDlpPath, ct);
                    return new YtDlpUpdateResult(false, true, ver, ver, $"yt-dlp was just updated to {ver}; retrying track.");
                }

                if (!forceCheck && (DateTime.UtcNow - _lastCheckUtc) < AutoCheckCooldown)
                {
                    string ver = await GetLocalVersionAsync(ytDlpPath, ct);
                    return new YtDlpUpdateResult(false, false, ver, ver, "Already checked for yt-dlp updates recently.");
                }

                _lastCheckUtc = DateTime.UtcNow;

                string localVersion = await GetLocalVersionAsync(ytDlpPath, ct);
                onStatus?.Invoke($"Checking GitHub for yt-dlp updates (installed: {(string.IsNullOrEmpty(localVersion) ? "unknown" : localVersion)})...");

                string latestTag = string.Empty;
                string downloadUrl = DirectLatestExeUrl;

                using (var resp = await Http.GetAsync(LatestReleaseApi, ct))
                {
                    resp.EnsureSuccessStatusCode();
                    string json = await resp.Content.ReadAsStringAsync(ct);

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

                string tempPath = ytDlpPath + ".new";
                using (var dlResp = await Http.GetAsync(downloadUrl, HttpCompletionOption.ResponseHeadersRead, ct))
                {
                    dlResp.EnsureSuccessStatusCode();
                    await using var netStream = await dlResp.Content.ReadAsStreamAsync(ct);
                    await using var fileStream = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None, 81920, useAsync: true);
                    await netStream.CopyToAsync(fileStream, ct);
                }

                if (new FileInfo(tempPath).Length < 1_000_000)
                {
                    try { File.Delete(tempPath); } catch { }
                    return new YtDlpUpdateResult(false, false, localVersion, latestTag, "Downloaded yt-dlp.exe was unexpectedly small; aborted swap.");
                }

                if (File.Exists(ytDlpPath))
                {
                    string backupPath = $"{ytDlpPath}.{DateTime.UtcNow.Ticks}.old";
                    File.Move(ytDlpPath, backupPath, overwrite: true);
                }

                File.Move(tempPath, ytDlpPath, overwrite: true);
                _lastUpdateAppliedUtc = DateTime.UtcNow;

                await ClearCacheAsync(ytDlpPath, ct);

                string verified = await GetLocalVersionAsync(ytDlpPath, ct);
                return new YtDlpUpdateResult(true, true, verified, latestTag, $"Updated yt-dlp to {verified} and cleared player cache.");
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                return new YtDlpUpdateResult(false, false, string.Empty, string.Empty, $"yt-dlp update check failed: {ex.Message}");
            }
            finally
            {
                UpdateLock.Release();
            }
        }

        private static async Task ClearCacheAsync(string ytDlpPath, CancellationToken ct)
        {
            try
            {
                using var p = Process.Start(new ProcessStartInfo
                {
                    FileName = ytDlpPath,
                    Arguments = "--rm-cache-dir",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                });
                if (p != null) await p.WaitForExitAsync(ct);
            }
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