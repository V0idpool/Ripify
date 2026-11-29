#nullable enable

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Ripify.Helpers
{
    public sealed class AudioProcessOptions
    {
        public string InputPath { get; set; } = string.Empty;
        public string OutputPath { get; set; } = string.Empty;
        public string OutputFormat { get; set; } = "mp3";
        public string Bitrate { get; set; } = "320k";
        public double TrimStartSeconds { get; set; }
        public double TrimEndSeconds { get; set; }
        public double TotalDurationSeconds { get; set; }
        public bool NormalizeLoudness { get; set; }
        public bool TrimSilence { get; set; }
        public double FadeInSeconds { get; set; }
        public double FadeOutSeconds { get; set; }
        public string FxPreset { get; set; } = "None";
        public bool PreserveTags { get; set; } = true;
    }

    public sealed record WaveformLoadResult(
        string PreviewWavPath,
        float[] Peaks,
        double DurationSeconds);

    public sealed record YouTubeChapterItem(
        string Title,
        double StartSeconds,
        double EndSeconds);

    public sealed record YouTubeVideoChaptersResult(
        string VideoTitle,
        string ChannelName,
        string ThumbnailUrl,
        double DurationSeconds,
        List<YouTubeChapterItem> Chapters);

    public sealed record YouTubeSearchCandidate(
        string Title,
        string ChannelName,
        string Url,
        string ThumbnailUrl,
        TimeSpan? Duration);

    public static class AudioStudioEngine
    {
        public static readonly string[] FxPresets =
        {
            "None",
            "Bass Boost",
            "Vocal Clarity",
            "Slowed + Reverb",
            "Nightcore",
            "Warm Vinyl"
        };

        private static string FfmpegPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ffmpeg.exe");
        private static string FfprobePath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ffprobe.exe");
        private static string YtDlpPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "yt-dlp.exe");
        private static string QjsPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "qjs.exe");
        private static string FfmpegDir => AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\', '/');
        private static string PreviewCacheDir => Path.Combine(Path.GetTempPath(), "RipifyStudio");
        private static readonly HttpClient WebSearchHttp = CreateSearchHttpClient();

        public static void CleanupTempPreviews()
        {
            try
            {
                if (!Directory.Exists(PreviewCacheDir)) return;
                foreach (string pattern in new[] { "preview_*.wav", "qprev_*.*", "albumsrc_*.*" })
                {
                    foreach (string file in Directory.GetFiles(PreviewCacheDir, pattern))
                    {
                        try { File.Delete(file); } catch { }
                    }
                }
            }
            catch { }
        }

        internal static string BuildJsRuntimeArgs()
        {
            var sb = new StringBuilder();
            if (File.Exists(QjsPath))
                sb.Append($"--js-runtimes \"quickjs:{QjsPath}\" ");
            sb.Append("--js-runtimes node --remote-components ejs:github ");
            return sb.ToString();
        }

        internal static bool ShouldRetryWithoutCookies(string stderr)
        {
            if (string.IsNullOrWhiteSpace(stderr)) return false;
            return stderr.Contains("Requested format is not available", StringComparison.OrdinalIgnoreCase) ||
                   stderr.Contains("Only images are available", StringComparison.OrdinalIgnoreCase) ||
                   stderr.Contains("cookies are no longer valid", StringComparison.OrdinalIgnoreCase) ||
                   stderr.Contains("SABR", StringComparison.OrdinalIgnoreCase);
        }

        public static async Task<double> ProbeDuration(string filePath, CancellationToken ct = default)
        {
            if (!File.Exists(filePath) || !File.Exists(FfprobePath))
                return 0;

            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = FfprobePath,
                    Arguments = $"-v error -show_entries format=duration -of default=noprint_wrappers=1:nokey=1 \"{filePath}\"",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                using var p = Process.Start(psi);
                if (p == null) return 0;

                string output = (await p.StandardOutput.ReadToEndAsync(ct)).Trim();
                await p.WaitForExitAsync(ct);

                return double.TryParse(output, NumberStyles.Float, CultureInfo.InvariantCulture, out double sec) && sec > 0
                    ? sec
                    : 0;
            }
            catch
            {
                return 0;
            }
        }

        public static async Task<YouTubeVideoChaptersResult?> FetchYouTubeChapters(
            string videoUrl,
            AppSettings settings,
            CancellationToken ct = default)
        {
            if (!File.Exists(YtDlpPath) || string.IsNullOrWhiteSpace(videoUrl))
                return null;

            async Task<(int ExitCode, string Stdout, string Stderr)> RunDump(bool forceFileFallback)
            {
                string cookieArgs = CookieHelper.BuildYtDlpCookieArgs(settings, forceFileFallback);
                var psi = new ProcessStartInfo
                {
                    FileName = YtDlpPath,
                    Arguments = $"--dump-json --no-playlist --no-warnings --no-check-certificate " +
                                $"--js-runtimes \"quickjs:{QjsPath}\" " +
                                $"--remote-components ejs:github " +
                                $"{cookieArgs}\"{videoUrl}\"",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                using var p = Process.Start(psi);
                if (p == null) return (-1, string.Empty, "Could not launch yt-dlp.");

                Task<string> outTask = p.StandardOutput.ReadToEndAsync(ct);
                Task<string> errTask = p.StandardError.ReadToEndAsync(ct);
                await p.WaitForExitAsync(ct);
                return (p.ExitCode, await outTask, await errTask);
            }

            try
            {
                var res = await RunDump(forceFileFallback: false);
                if (res.ExitCode != 0 && CookieHelper.IsBrowserSource(settings.CookieSource) && CookieHelper.IsBrowserCookieFailure(res.Stderr))
                {
                    res = await RunDump(forceFileFallback: true);
                }

                if (res.ExitCode != 0 || string.IsNullOrWhiteSpace(res.Stdout))
                    return null;

                string jsonLine = res.Stdout.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                    .FirstOrDefault(l => l.TrimStart().StartsWith('{')) ?? string.Empty;
                if (string.IsNullOrEmpty(jsonLine))
                    return null;

                using JsonDocument doc = JsonDocument.Parse(jsonLine);
                JsonElement root = doc.RootElement;

                string title = root.TryGetProperty("title", out var tProp) ? tProp.GetString() ?? "" : "";
                string channel = root.TryGetProperty("uploader", out var uProp) ? uProp.GetString() ?? "" : "";
                if (string.IsNullOrWhiteSpace(channel))
                    channel = root.TryGetProperty("channel", out var cProp) ? cProp.GetString() ?? "" : "";
                string thumb = root.TryGetProperty("thumbnail", out var thProp) ? thProp.GetString() ?? "" : "";
                double duration = root.TryGetProperty("duration", out var dProp) && dProp.TryGetDouble(out double d) ? d : 0;

                var chapters = new List<YouTubeChapterItem>();
                if (root.TryGetProperty("chapters", out var chProp) && chProp.ValueKind == JsonValueKind.Array)
                {
                    foreach (JsonElement ch in chProp.EnumerateArray())
                    {
                        string chTitle = ch.TryGetProperty("title", out var ctProp) ? ctProp.GetString() ?? "" : "";
                        double start = ch.TryGetProperty("start_time", out var sProp) && sProp.TryGetDouble(out double sv) ? sv : 0;
                        double end = ch.TryGetProperty("end_time", out var eProp) && eProp.TryGetDouble(out double ev) ? ev : 0;
                        if (end <= start && duration > start) end = duration;
                        if (!string.IsNullOrWhiteSpace(chTitle) && end > start + 0.5)
                        {
                            chapters.Add(new YouTubeChapterItem(chTitle.Trim(), start, end));
                        }
                    }
                }

                return new YouTubeVideoChaptersResult(title, channel, thumb, duration, chapters);
            }
            catch
            {
                return null;
            }
        }

        private static string GetJsonStringSafe(JsonElement obj, string propName)
        {
            return obj.TryGetProperty(propName, out var p) && p.ValueKind == JsonValueKind.String
                ? (p.GetString() ?? string.Empty)
                : string.Empty;
        }

        private static long GetJsonInt64Safe(JsonElement obj, string propName)
        {
            return obj.TryGetProperty(propName, out var p) && p.ValueKind == JsonValueKind.Number && p.TryGetInt64(out long v)
                ? v
                : 0;
        }

        private static double GetJsonDoubleSafe(JsonElement obj, string propName)
        {
            return obj.TryGetProperty(propName, out var p) && p.ValueKind == JsonValueKind.Number && p.TryGetDouble(out double v)
                ? v
                : 0;
        }

        public static async Task<(List<YouTubeSearchCandidate> Results, string Error)> SearchYouTubeWithYtDlp(
            string query,
            int limit,
            AppSettings settings,
            CancellationToken ct = default)
        {
            var results = new List<YouTubeSearchCandidate>();
            if (!File.Exists(YtDlpPath) || string.IsNullOrWhiteSpace(query))
                return (results, "yt-dlp.exe missing or empty query");

            int safeLimit = Math.Clamp(limit, 1, 25);
            string safeQuery = query.Replace("\"", " ").Replace("\\", " ").Trim();

            async Task<(int ExitCode, string Stdout, string Stderr)> RunSearch(bool forceFileFallback, bool bypassCookies)
            {
                string cookieArgs = bypassCookies
                    ? string.Empty
                    : CookieHelper.BuildYtDlpCookieArgs(settings, forceFileFallback);

                var psi = new ProcessStartInfo
                {
                    FileName = YtDlpPath,
                    Arguments = $"--flat-playlist --dump-json --ignore-errors --no-check-certificate " +
                                $"{cookieArgs}\"ytsearch{safeLimit}:{safeQuery}\"",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                using var proc = Process.Start(psi);
                if (proc == null) return (-1, string.Empty, "Could not launch yt-dlp.");

                using var reg = ct.Register(() =>
                {
                    try { if (!proc.HasExited) proc.Kill(true); } catch { }
                });

                Task<string> outTask = proc.StandardOutput.ReadToEndAsync(ct);
                Task<string> errTask = proc.StandardError.ReadToEndAsync(ct);
                await proc.WaitForExitAsync(ct);
                return (proc.ExitCode, await outTask, await errTask);
            }

            static List<YouTubeSearchCandidate> ParseYtDlpLines(string stdout)
            {
                var parsed = new List<YouTubeSearchCandidate>();
                if (string.IsNullOrWhiteSpace(stdout)) return parsed;

                foreach (string line in stdout.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    if (!line.TrimStart().StartsWith('{')) continue;
                    try
                    {
                        using JsonDocument doc = JsonDocument.Parse(line);
                        JsonElement root = doc.RootElement;

                        string id = GetJsonStringSafe(root, "id");
                        string rawUrl = GetJsonStringSafe(root, "webpage_url");
                        if (string.IsNullOrWhiteSpace(rawUrl))
                            rawUrl = GetJsonStringSafe(root, "url");

                        string fullUrl = rawUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase)
                            ? rawUrl
                            : (!string.IsNullOrWhiteSpace(id) ? $"https://www.youtube.com/watch?v={id}" : string.Empty);

                        if (string.IsNullOrWhiteSpace(fullUrl)) continue;

                        string title = GetJsonStringSafe(root, "title");
                        string channel = GetJsonStringSafe(root, "channel");
                        if (string.IsNullOrWhiteSpace(channel))
                            channel = GetJsonStringSafe(root, "uploader");

                        double dSec = GetJsonDoubleSafe(root, "duration");
                        TimeSpan? duration = dSec > 0 ? TimeSpan.FromSeconds(dSec) : null;

                        string thumb = string.Empty;
                        if (root.TryGetProperty("thumbnails", out var thArr) && thArr.ValueKind == JsonValueKind.Array)
                        {
                            long bestArea = -1;
                            foreach (JsonElement th in thArr.EnumerateArray())
                            {
                                if (th.ValueKind != JsonValueKind.Object) continue;
                                string u = GetJsonStringSafe(th, "url");
                                if (string.IsNullOrWhiteSpace(u)) continue;
                                long w = GetJsonInt64Safe(th, "width");
                                long h = GetJsonInt64Safe(th, "height");
                                long area = w * h;
                                if (area >= bestArea)
                                {
                                    bestArea = area;
                                    thumb = u;
                                }
                            }
                        }

                        if (string.IsNullOrWhiteSpace(thumb))
                            thumb = GetJsonStringSafe(root, "thumbnail");
                        if (string.IsNullOrWhiteSpace(thumb) && !string.IsNullOrWhiteSpace(id))
                            thumb = $"https://i.ytimg.com/vi/{id}/hqdefault.jpg";

                        parsed.Add(new YouTubeSearchCandidate(title, channel, fullUrl, thumb, duration));
                    }
                    catch { }
                }

                return parsed;
            }

            try
            {
                bool usedCookies = !string.IsNullOrEmpty(CookieHelper.BuildYtDlpCookieArgs(settings, false));
                var res = await RunSearch(forceFileFallback: false, bypassCookies: false);

                if (res.ExitCode != 0 && CookieHelper.IsBrowserSource(settings.CookieSource) && CookieHelper.IsBrowserCookieFailure(res.Stderr))
                {
                    res = await RunSearch(forceFileFallback: true, bypassCookies: false);
                }

                results = ParseYtDlpLines(res.Stdout);

                if (results.Count == 0 && usedCookies)
                {
                    var noCookieRes = await RunSearch(forceFileFallback: false, bypassCookies: true);
                    var noCookieParsed = ParseYtDlpLines(noCookieRes.Stdout);
                    if (noCookieParsed.Count > 0)
                        return (noCookieParsed, string.Empty);

                    if (!string.IsNullOrWhiteSpace(noCookieRes.Stderr))
                        res = noCookieRes;
                }

                string errLine = res.Stderr.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                    .LastOrDefault(l => l.StartsWith("ERROR:", StringComparison.OrdinalIgnoreCase) || l.Contains("429", StringComparison.OrdinalIgnoreCase))
                    ?? res.Stderr.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).LastOrDefault()
                    ?? string.Empty;

                return (results, results.Count > 0 ? string.Empty : errLine);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                return (results, ex.Message);
            }
        }

        public static async Task<(List<YouTubeSearchCandidate> Results, string Error)> SearchYouTubeViaWebHtml(
            string query,
            int limit,
            AppSettings settings,
            CancellationToken ct = default)
        {
            var results = new List<YouTubeSearchCandidate>();
            if (string.IsNullOrWhiteSpace(query))
                return (results, "Empty query");

            int safeLimit = Math.Clamp(limit, 1, 25);
            string url = $"https://www.youtube.com/results?search_query={Uri.EscapeDataString(query)}&hl=en";

            try
            {
                using var req = new HttpRequestMessage(HttpMethod.Get, url);
                string cookieHeader = CookieHelper.BuildYouTubeCookieHeader(settings);
                if (!string.IsNullOrWhiteSpace(cookieHeader))
                    req.Headers.TryAddWithoutValidation("Cookie", cookieHeader);
                else
                    req.Headers.TryAddWithoutValidation("Cookie", "CONSENT=YES+cb;");

                using var resp = await WebSearchHttp.SendAsync(req, ct);
                if (!resp.IsSuccessStatusCode)
                    return (results, $"YouTube web HTTP {(int)resp.StatusCode}");

                string html = await resp.Content.ReadAsStringAsync(ct);
                string? json = ExtractJsonObjectAfter(html, "var ytInitialData = ")
                               ?? ExtractJsonObjectAfter(html, "window[\"ytInitialData\"] = ")
                               ?? ExtractJsonObjectAfter(html, "ytInitialData = ");

                if (string.IsNullOrEmpty(json))
                    return (results, "YouTube web page did not contain search data");

                using JsonDocument doc = JsonDocument.Parse(json);
                CollectVideoRenderers(doc.RootElement, results, safeLimit);

                return (results, results.Count > 0 ? string.Empty : "No videoRenderer items in YouTube web HTML");
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                return (results, ex.Message);
            }
        }

        private static string? ExtractJsonObjectAfter(string html, string marker)
        {
            int idx = html.IndexOf(marker, StringComparison.Ordinal);
            if (idx < 0) return null;
            int start = html.IndexOf('{', idx + marker.Length);
            if (start < 0) return null;

            int depth = 0;
            bool inString = false;
            bool escape = false;

            for (int i = start; i < html.Length; i++)
            {
                char c = html[i];
                if (inString)
                {
                    if (escape) { escape = false; continue; }
                    if (c == '\\') { escape = true; continue; }
                    if (c == '"') { inString = false; }
                    continue;
                }

                if (c == '"') { inString = true; continue; }
                if (c == '{') { depth++; continue; }
                if (c == '}')
                {
                    depth--;
                    if (depth == 0)
                        return html.Substring(start, i - start + 1);
                }
            }

            return null;
        }

        private static void CollectVideoRenderers(JsonElement element, List<YouTubeSearchCandidate> results, int limit)
        {
            if (results.Count >= limit) return;

            if (element.ValueKind == JsonValueKind.Object)
            {
                if (element.TryGetProperty("videoRenderer", out var vr) && vr.ValueKind == JsonValueKind.Object)
                {
                    var candidate = ParseVideoRenderer(vr);
                    if (candidate != null)
                        results.Add(candidate);
                    return;
                }

                foreach (JsonProperty prop in element.EnumerateObject())
                {
                    CollectVideoRenderers(prop.Value, results, limit);
                    if (results.Count >= limit) return;
                }
            }
            else if (element.ValueKind == JsonValueKind.Array)
            {
                foreach (JsonElement item in element.EnumerateArray())
                {
                    CollectVideoRenderers(item, results, limit);
                    if (results.Count >= limit) return;
                }
            }
        }

        private static YouTubeSearchCandidate? ParseVideoRenderer(JsonElement vr)
        {
            string videoId = GetJsonStringSafe(vr, "videoId");
            if (string.IsNullOrWhiteSpace(videoId)) return null;

            string title = ExtractRunsOrSimpleText(vr, "title");
            if (string.IsNullOrWhiteSpace(title)) return null;

            string channel = ExtractRunsOrSimpleText(vr, "ownerText");
            if (string.IsNullOrWhiteSpace(channel))
                channel = ExtractRunsOrSimpleText(vr, "longBylineText");

            string lenText = ExtractRunsOrSimpleText(vr, "lengthText");
            TimeSpan? duration = ParseDurationText(lenText);

            string thumb = string.Empty;
            if (vr.TryGetProperty("thumbnail", out var thObj) && thObj.ValueKind == JsonValueKind.Object &&
                thObj.TryGetProperty("thumbnails", out var thArr) && thArr.ValueKind == JsonValueKind.Array)
            {
                long bestArea = -1;
                foreach (JsonElement th in thArr.EnumerateArray())
                {
                    if (th.ValueKind != JsonValueKind.Object) continue;
                    string u = GetJsonStringSafe(th, "url");
                    if (string.IsNullOrWhiteSpace(u)) continue;
                    long area = GetJsonInt64Safe(th, "width") * GetJsonInt64Safe(th, "height");
                    if (area >= bestArea)
                    {
                        bestArea = area;
                        thumb = u;
                    }
                }
            }

            if (string.IsNullOrWhiteSpace(thumb))
                thumb = $"https://i.ytimg.com/vi/{videoId}/hqdefault.jpg";

            return new YouTubeSearchCandidate(
                title,
                channel,
                $"https://www.youtube.com/watch?v={videoId}",
                thumb,
                duration);
        }

        private static string ExtractRunsOrSimpleText(JsonElement obj, string propName)
        {
            if (!obj.TryGetProperty(propName, out var p) || p.ValueKind != JsonValueKind.Object)
                return string.Empty;

            string simple = GetJsonStringSafe(p, "simpleText");
            if (!string.IsNullOrWhiteSpace(simple)) return simple;

            if (p.TryGetProperty("runs", out var runs) && runs.ValueKind == JsonValueKind.Array)
            {
                var sb = new StringBuilder();
                foreach (JsonElement r in runs.EnumerateArray())
                {
                    if (r.ValueKind == JsonValueKind.Object)
                        sb.Append(GetJsonStringSafe(r, "text"));
                }
                return sb.ToString().Trim();
            }

            return string.Empty;
        }

        private static TimeSpan? ParseDurationText(string? text)
        {
            if (string.IsNullOrWhiteSpace(text)) return null;
            string[] parts = text.Trim().Split(':');
            if (parts.Length == 2 &&
                int.TryParse(parts[0], out int m) &&
                int.TryParse(parts[1], out int s))
                return new TimeSpan(0, m, s);

            if (parts.Length == 3 &&
                int.TryParse(parts[0], out int h) &&
                int.TryParse(parts[1], out int m3) &&
                int.TryParse(parts[2], out int s3))
                return new TimeSpan(h, m3, s3);

            return null;
        }

        private static HttpClient CreateSearchHttpClient()
        {
            var handler = new HttpClientHandler
            {
                AutomaticDecompression = System.Net.DecompressionMethods.GZip | System.Net.DecompressionMethods.Deflate
            };
            var client = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(15) };
            client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36");
            client.DefaultRequestHeaders.AcceptLanguage.ParseAdd("en-US,en;q=0.9");
            return client;
        }

        public static async Task<WaveformLoadResult> DownloadAndDecodePreview(
            string videoUrl,
            AppSettings settings,
            int peakBuckets = 220,
            CancellationToken ct = default)
        {
            if (!File.Exists(YtDlpPath))
                throw new FileNotFoundException("yt-dlp.exe is missing from the Ripify directory.", YtDlpPath);

            Directory.CreateDirectory(PreviewCacheDir);
            string tokenId = Guid.NewGuid().ToString("N");
            string templatePath = Path.Combine(PreviewCacheDir, $"qprev_{tokenId}.%(ext)s");

            async Task<(int ExitCode, string Stderr)> RunPreviewDownload(bool forceFileFallback, bool bypassCookies)
            {
                string cookieArgs = bypassCookies
                    ? string.Empty
                    : CookieHelper.BuildYtDlpCookieArgs(settings, forceFileFallback);
                string jsArgs = BuildJsRuntimeArgs();

                var psi = new ProcessStartInfo
                {
                    FileName = YtDlpPath,
                    Arguments = $"-f \"ba[abr<=128]/ba/bestaudio/b/best\" --no-playlist --no-check-certificate " +
                                $"{jsArgs}" +
                                $"--ffmpeg-location \"{FfmpegDir}\" " +
                                $"{cookieArgs}-o \"{templatePath}\" \"{videoUrl}\"",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                using var proc = Process.Start(psi) ?? throw new InvalidOperationException("Could not start yt-dlp.exe.");
                using var reg = ct.Register(() =>
                {
                    try { if (!proc.HasExited) proc.Kill(true); } catch { }
                });

                Task<string> errTask = proc.StandardError.ReadToEndAsync(ct);
                await proc.WaitForExitAsync(ct);
                return (proc.ExitCode, await errTask);
            }

            string? rawPreviewFile = null;
            try
            {
                bool usedCookies = !string.IsNullOrEmpty(CookieHelper.BuildYtDlpCookieArgs(settings, false));
                var res = await RunPreviewDownload(forceFileFallback: false, bypassCookies: false);

                if (res.ExitCode != 0 && CookieHelper.IsBrowserSource(settings.CookieSource) && CookieHelper.IsBrowserCookieFailure(res.Stderr))
                {
                    res = await RunPreviewDownload(forceFileFallback: true, bypassCookies: false);
                }

                if (res.ExitCode != 0 && usedCookies && ShouldRetryWithoutCookies(res.Stderr))
                {
                    res = await RunPreviewDownload(forceFileFallback: false, bypassCookies: true);
                }

                if (res.ExitCode != 0)
                {
                    string lastErr = res.Stderr.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).LastOrDefault()
                                     ?? $"yt-dlp exit code {res.ExitCode}";
                    throw new InvalidOperationException(lastErr);
                }

                rawPreviewFile = Directory.GetFiles(PreviewCacheDir, $"qprev_{tokenId}.*").FirstOrDefault();
                if (string.IsNullOrEmpty(rawPreviewFile) || !File.Exists(rawPreviewFile))
                    throw new FileNotFoundException("Preview audio file was not created.");

                return await DecodeForStudio(rawPreviewFile, peakBuckets, ct);
            }
            finally
            {
                if (!string.IsNullOrEmpty(rawPreviewFile))
                {
                    try { if (File.Exists(rawPreviewFile)) File.Delete(rawPreviewFile); } catch { }
                }
            }
        }

        public static async Task<WaveformLoadResult> DecodeForStudio(string inputPath, int peakBuckets = 480, CancellationToken ct = default)
        {
            if (!File.Exists(inputPath))
                throw new FileNotFoundException("Audio file not found.", inputPath);
            if (!File.Exists(FfmpegPath))
                throw new FileNotFoundException("ffmpeg.exe is missing from the Ripify directory.", FfmpegPath);

            Directory.CreateDirectory(PreviewCacheDir);
            string tempWav = Path.Combine(PreviewCacheDir, $"preview_{Guid.NewGuid():N}.wav");

            var psi = new ProcessStartInfo
            {
                FileName = FfmpegPath,
                Arguments = $"-y -v error -i \"{inputPath}\" -vn -ac 2 -ar 44100 -c:a pcm_s16le -map_metadata -1 \"{tempWav}\"",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using var process = Process.Start(psi) ?? throw new InvalidOperationException("Failed to start ffmpeg.exe.");
            using var reg = ct.Register(() =>
            {
                try { if (!process.HasExited) process.Kill(true); } catch { }
            });

            string stderr = await process.StandardError.ReadToEndAsync(ct);
            await process.WaitForExitAsync(ct);

            if (process.ExitCode != 0 || !File.Exists(tempWav))
            {
                try { if (File.Exists(tempWav)) File.Delete(tempWav); } catch { }
                throw new InvalidOperationException(string.IsNullOrWhiteSpace(stderr) ? "FFmpeg could not decode this audio file." : stderr.Trim());
            }

            (float[] peaks, double durationSec) = await Task.Run(() => ReadWavPeaks(tempWav, peakBuckets), ct);
            return new WaveformLoadResult(tempWav, peaks, durationSec);
        }

        public static async Task<WaveformLoadResult> RenderStudioFilterPreview(
            AudioProcessOptions opts,
            int peakBuckets = 480,
            CancellationToken ct = default)
        {
            if (!File.Exists(opts.InputPath))
                throw new FileNotFoundException("Audio file not found.", opts.InputPath);
            if (!File.Exists(FfmpegPath))
                throw new FileNotFoundException("ffmpeg.exe is missing from the Ripify directory.", FfmpegPath);

            Directory.CreateDirectory(PreviewCacheDir);
            string tempWav = Path.Combine(PreviewCacheDir, $"preview_{Guid.NewGuid():N}.wav");

            double duration = opts.TotalDurationSeconds > 0
                ? opts.TotalDurationSeconds
                : await ProbeDuration(opts.InputPath, ct);

            bool hasTrim = duration > 0.5 &&
                           (opts.TrimStartSeconds > 0.05 || (opts.TrimEndSeconds > 0 && opts.TrimEndSeconds < duration - 0.05));

            double clipStart = hasTrim ? Math.Max(0, opts.TrimStartSeconds) : 0;
            double clipEnd = (hasTrim && opts.TrimEndSeconds > clipStart + 0.1) ? opts.TrimEndSeconds : duration;
            double clipLen = Math.Max(0.2, clipEnd - clipStart);

            var filters = new List<string>();

            if (opts.FadeInSeconds > 0.05)
            {
                double fi = Math.Min(opts.FadeInSeconds, clipLen * 0.45);
                filters.Add($"afade=t=in:st=0:d={fi.ToString("F3", CultureInfo.InvariantCulture)}");
            }

            if (opts.FadeOutSeconds > 0.05 && clipLen > 0.5)
            {
                double fo = Math.Min(opts.FadeOutSeconds, clipLen * 0.45);
                double fadeStart = Math.Max(0, clipLen - fo);
                filters.Add($"afade=t=out:st={fadeStart.ToString("F3", CultureInfo.InvariantCulture)}:d={fo.ToString("F3", CultureInfo.InvariantCulture)}");
            }

            if (opts.TrimSilence)
            {
                filters.Add("silenceremove=start_periods=1:start_silence=0.1:start_threshold=-50dB,areverse,silenceremove=start_periods=1:start_silence=0.1:start_threshold=-50dB,areverse");
            }

            string fxFilter = GetFxFilter(opts.FxPreset);
            if (!string.IsNullOrEmpty(fxFilter))
                filters.Add(fxFilter);

            if (opts.NormalizeLoudness)
                filters.Add("loudnorm=I=-14:TP=-1.5:LRA=11");

            var args = new StringBuilder("-y -v error ");
            if (hasTrim)
            {
                args.Append($"-ss {clipStart.ToString("F3", CultureInfo.InvariantCulture)} ");
                if (clipEnd > clipStart + 0.1)
                    args.Append($"-to {clipEnd.ToString("F3", CultureInfo.InvariantCulture)} ");
            }

            args.Append($"-i \"{opts.InputPath}\" -vn ");
            if (filters.Count > 0)
                args.Append($"-af \"{string.Join(",", filters)}\" ");
            args.Append($"-ac 2 -ar 44100 -c:a pcm_s16le -map_metadata -1 \"{tempWav}\"");

            var psi = new ProcessStartInfo
            {
                FileName = FfmpegPath,
                Arguments = args.ToString(),
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using var process = Process.Start(psi) ?? throw new InvalidOperationException("Failed to start ffmpeg.exe.");
            using var reg = ct.Register(() =>
            {
                try { if (!process.HasExited) process.Kill(true); } catch { }
            });

            string stderr = await process.StandardError.ReadToEndAsync(ct);
            await process.WaitForExitAsync(ct);

            if (process.ExitCode != 0 || !File.Exists(tempWav))
            {
                try { if (File.Exists(tempWav)) File.Delete(tempWav); } catch { }
                throw new InvalidOperationException(string.IsNullOrWhiteSpace(stderr) ? "FFmpeg could not render filter preview." : stderr.Trim());
            }

            (float[] peaks, double outDuration) = await Task.Run(() => ReadWavPeaks(tempWav, peakBuckets), ct);
            return new WaveformLoadResult(tempWav, peaks, outDuration);
        }

        private static (float[] Peaks, double DurationSeconds) ReadWavPeaks(string wavPath, int bucketCount)
        {
            using var fs = new FileStream(wavPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            using var br = new BinaryReader(fs);

            if (fs.Length < 44) return (Array.Empty<float>(), 0);

            fs.Position = 12;
            int sampleRate = 44100;
            int channels = 2;
            int bitsPerSample = 16;
            long dataStart = -1;
            long dataLength = 0;

            while (fs.Position + 8 <= fs.Length)
            {
                string chunkId = Encoding.ASCII.GetString(br.ReadBytes(4));
                uint chunkSize = br.ReadUInt32();

                if (chunkId == "fmt " && chunkSize >= 16)
                {
                    br.ReadUInt16();
                    channels = Math.Max(1, (int)br.ReadUInt16());
                    sampleRate = Math.Max(8000, (int)br.ReadUInt32());
                    br.ReadUInt32();
                    br.ReadUInt16();
                    bitsPerSample = Math.Max(8, (int)br.ReadUInt16());
                    if (chunkSize > 16) fs.Position += chunkSize - 16;
                }
                else if (chunkId == "data")
                {
                    dataStart = fs.Position;
                    dataLength = Math.Min(chunkSize, fs.Length - fs.Position);
                    break;
                }
                else
                {
                    fs.Position += chunkSize + (chunkSize % 2);
                }
            }

            if (dataStart < 0 || dataLength <= 0)
                return (Array.Empty<float>(), 0);

            int bytesPerFrame = channels * (bitsPerSample / 8);
            if (bytesPerFrame <= 0) return (Array.Empty<float>(), 0);

            long totalFrames = dataLength / bytesPerFrame;
            double durationSec = totalFrames / (double)sampleRate;

            int safeBuckets = Math.Clamp(bucketCount, 64, 1200);
            float[] peaks = new float[safeBuckets];
            long framesPerBucket = Math.Max(1, totalFrames / safeBuckets);

            byte[] buffer = new byte[65536 - (65536 % bytesPerFrame)];
            fs.Position = dataStart;

            long framesProcessed = 0;
            long remainingBytes = dataLength;

            while (remainingBytes > 0)
            {
                int toRead = (int)Math.Min(buffer.Length, remainingBytes);
                int read = fs.Read(buffer, 0, toRead);
                if (read <= 0) break;

                int framesInChunk = read / bytesPerFrame;
                for (int f = 0; f < framesInChunk; f++)
                {
                    int offset = f * bytesPerFrame;
                    int bucket = (int)Math.Min(safeBuckets - 1, framesProcessed / framesPerBucket);

                    short sampleL = BitConverter.ToInt16(buffer, offset);
                    float absVal = Math.Abs(sampleL == short.MinValue ? 32767 : sampleL) / 32767f;

                    if (channels >= 2)
                    {
                        short sampleR = BitConverter.ToInt16(buffer, offset + 2);
                        float absR = Math.Abs(sampleR == short.MinValue ? 32767 : sampleR) / 32767f;
                        if (absR > absVal) absVal = absR;
                    }

                    if (absVal > peaks[bucket])
                        peaks[bucket] = absVal;

                    framesProcessed++;
                }

                remainingBytes -= read;
            }

            return (peaks, durationSec);
        }

        public static async Task<(bool Success, string Error)> ProcessAudio(AudioProcessOptions opts, CancellationToken ct = default)
        {
            if (!File.Exists(opts.InputPath))
                return (false, "Input audio file does not exist.");
            if (!File.Exists(FfmpegPath))
                return (false, "ffmpeg.exe is missing from the application directory.");

            string outExt = NormalizeFormat(opts.OutputFormat);
            string inExt = Path.GetExtension(opts.InputPath).TrimStart('.').ToLowerInvariant();
            string outDir = Path.GetDirectoryName(opts.OutputPath) ?? Path.GetDirectoryName(opts.InputPath)!;
            Directory.CreateDirectory(outDir);

            LocalAudioTags? savedTags = opts.PreserveTags ? MetadataHelper.ReadTagsFromFile(opts.InputPath) : null;

            double duration = opts.TotalDurationSeconds > 0
                ? opts.TotalDurationSeconds
                : await ProbeDuration(opts.InputPath, ct);

            bool hasTrim = duration > 0.5 &&
                           (opts.TrimStartSeconds > 0.05 || (opts.TrimEndSeconds > 0 && opts.TrimEndSeconds < duration - 0.05));

            double clipStart = hasTrim ? Math.Max(0, opts.TrimStartSeconds) : 0;
            double clipEnd = (hasTrim && opts.TrimEndSeconds > clipStart + 0.1) ? opts.TrimEndSeconds : duration;
            double clipLen = Math.Max(0.2, clipEnd - clipStart);

            var filters = new List<string>();

            if (opts.FadeInSeconds > 0.05)
            {
                double fi = Math.Min(opts.FadeInSeconds, clipLen * 0.45);
                filters.Add($"afade=t=in:st=0:d={fi.ToString("F3", CultureInfo.InvariantCulture)}");
            }

            if (opts.FadeOutSeconds > 0.05 && clipLen > 0.5)
            {
                double fo = Math.Min(opts.FadeOutSeconds, clipLen * 0.45);
                double fadeStart = Math.Max(0, clipLen - fo);
                filters.Add($"afade=t=out:st={fadeStart.ToString("F3", CultureInfo.InvariantCulture)}:d={fo.ToString("F3", CultureInfo.InvariantCulture)}");
            }

            if (opts.TrimSilence)
            {
                filters.Add("silenceremove=start_periods=1:start_silence=0.1:start_threshold=-50dB,areverse,silenceremove=start_periods=1:start_silence=0.1:start_threshold=-50dB,areverse");
            }

            string fxFilter = GetFxFilter(opts.FxPreset);
            if (!string.IsNullOrEmpty(fxFilter))
                filters.Add(fxFilter);

            if (opts.NormalizeLoudness)
                filters.Add("loudnorm=I=-14:TP=-1.5:LRA=11");

            bool canStreamCopy = filters.Count == 0 && inExt.Equals(outExt, StringComparison.OrdinalIgnoreCase);

            string tempOut = Path.Combine(outDir, $".ripify_tmp_{Guid.NewGuid():N}.{outExt}");
            var args = new StringBuilder("-y -v error ");

            if (hasTrim)
            {
                args.Append($"-ss {clipStart.ToString("F3", CultureInfo.InvariantCulture)} ");
                if (clipEnd > clipStart + 0.1)
                    args.Append($"-to {clipEnd.ToString("F3", CultureInfo.InvariantCulture)} ");
            }

            args.Append($"-i \"{opts.InputPath}\" -vn ");

            if (!opts.PreserveTags)
                args.Append("-map_metadata -1 ");

            if (canStreamCopy)
            {
                args.Append("-c:a copy ");
            }
            else
            {
                if (filters.Count > 0)
                    args.Append($"-af \"{string.Join(",", filters)}\" ");

                args.Append(GetCodecArgs(outExt, opts.Bitrate));
                args.Append(' ');
            }

            args.Append($"\"{tempOut}\"");

            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = FfmpegPath,
                    Arguments = args.ToString(),
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                using var p = Process.Start(psi);
                if (p == null) return (false, "Could not launch ffmpeg.exe.");

                string stderr = await p.StandardError.ReadToEndAsync(ct);
                await p.WaitForExitAsync(ct);

                if (p.ExitCode != 0 || !File.Exists(tempOut) || new FileInfo(tempOut).Length == 0)
                {
                    try { if (File.Exists(tempOut)) File.Delete(tempOut); } catch { }
                    return (false, string.IsNullOrWhiteSpace(stderr) ? $"FFmpeg failed (exit {p.ExitCode})." : stderr.Trim());
                }

                File.Move(tempOut, opts.OutputPath, overwrite: true);

                if (savedTags != null && outExt != "wav")
                {
                    try
                    {
                        MetadataHelper.AddTagsToFile(
                            opts.OutputPath,
                            savedTags.Title,
                            savedTags.Artist,
                            savedTags.Album,
                            savedTags.CoverArtBytes,
                            savedTags.TrackNumber,
                            savedTags.Genre);
                    }
                    catch { }
                }

                return (true, string.Empty);
            }
            catch (OperationCanceledException)
            {
                try { if (File.Exists(tempOut)) File.Delete(tempOut); } catch { }
                return (false, "Cancelled");
            }
            catch (Exception ex)
            {
                try { if (File.Exists(tempOut)) File.Delete(tempOut); } catch { }
                return (false, ex.Message);
            }
        }

        public static Task<(bool Success, string Error)> SplitChapterAudio(
            string sourceAudioPath,
            string outputPath,
            double startSeconds,
            double endSeconds,
            double totalDurationSeconds,
            AppSettings settings,
            CancellationToken ct = default)
        {
            return ProcessAudio(new AudioProcessOptions
            {
                InputPath = sourceAudioPath,
                OutputPath = outputPath,
                OutputFormat = settings.FileExtension,
                Bitrate = settings.AudioBitrate,
                TrimStartSeconds = startSeconds,
                TrimEndSeconds = endSeconds,
                TotalDurationSeconds = totalDurationSeconds,
                NormalizeLoudness = settings.AutoNormalize,
                TrimSilence = settings.AutoTrimSilence,
                PreserveTags = false
            }, ct);
        }

        public static Task<(bool Success, string Error)> ApplyPostDownloadProcessing(
            string filePath,
            AppSettings settings,
            CancellationToken ct = default)
        {
            if (!settings.AutoNormalize && !settings.AutoTrimSilence)
                return Task.FromResult((true, string.Empty));

            return ProcessAudio(new AudioProcessOptions
            {
                InputPath = filePath,
                OutputPath = filePath,
                OutputFormat = settings.FileExtension,
                Bitrate = settings.AudioBitrate,
                NormalizeLoudness = settings.AutoNormalize,
                TrimSilence = settings.AutoTrimSilence,
                PreserveTags = false
            }, ct);
        }

        private static string NormalizeFormat(string fmt) => (fmt ?? "mp3").Trim().ToLowerInvariant() switch
        {
            "m4a" or "aac" => "m4a",
            "flac" => "flac",
            "wav" => "wav",
            "opus" => "opus",
            _ => "mp3"
        };

        private static string GetCodecArgs(string ext, string bitrate)
        {
            string br = bitrate is "320k" or "256k" or "192k" or "128k" ? bitrate : "320k";
            return ext switch
            {
                "m4a" => $"-c:a aac -b:a {br}",
                "flac" => "-c:a flac -compression_level 5",
                "wav" => "-c:a pcm_s16le",
                "opus" => $"-c:a libopus -b:a {br}",
                _ => $"-c:a libmp3lame -b:a {br} -id3v2_version 3"
            };
        }

        private static string GetFxFilter(string? preset) => (preset ?? "None") switch
        {
            "Bass Boost" => "bass=g=6:f=90:w=0.6,acompressor=threshold=-12dB:ratio=2:attack=20:release=250",
            "Vocal Clarity" => "highpass=f=80,equalizer=f=3000:t=q:w=1.2:g=3.5,equalizer=f=250:t=q:w=1.0:g=-2",
            "Slowed + Reverb" => "aresample=44100,asetrate=44100*0.86,aresample=44100,aecho=0.8:0.88:55|85:0.35|0.25",
            "Nightcore" => "aresample=44100,asetrate=44100*1.20,aresample=44100",
            "Warm Vinyl" => "lowpass=f=13500,bass=g=3:f=120:w=0.8,treble=g=-2:f=8000",
            _ => string.Empty
        };
    }

    public sealed class StudioAudioPlayer : IDisposable
    {
        [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
        private static extern int mciSendString(string command, StringBuilder? returnValue, int returnLength, nint winHandle);

        private readonly string _alias = $"RipDeck_{Guid.NewGuid():N}"[..16];
        private string? _loadedWavPath;
        private int _volumePercent = 85;
        private bool _isOpen;

        public bool IsLoaded => _isOpen;
        public int VolumePercent => _volumePercent;
        public bool IsPlaying => _isOpen && GetMode().Equals("playing", StringComparison.OrdinalIgnoreCase);
        public bool IsPaused => _isOpen && GetMode().Equals("paused", StringComparison.OrdinalIgnoreCase);

        public void Load(string wavPath)
        {
            Close();
            if (string.IsNullOrWhiteSpace(wavPath) || !File.Exists(wavPath))
                return;

            _loadedWavPath = wavPath;

            int rc = Send($"open \"{wavPath}\" type mpegvideo alias {_alias}");
            if (rc != 0)
                rc = Send($"open \"{wavPath}\" type waveaudio alias {_alias}");

            if (rc == 0)
            {
                _isOpen = true;
                Send($"set {_alias} time format milliseconds");
                SetVolume(_volumePercent);
            }
        }

        public void PlayFrom(double seconds)
        {
            if (!_isOpen) return;
            long ms = Math.Max(0, (long)Math.Round(seconds * 1000.0));
            Send($"play {_alias} from {ms}");
            SetVolume(_volumePercent);
        }

        public void PlayOrResume(double fallbackStartSeconds = 0)
        {
            if (!_isOpen) return;
            if (IsPaused)
                Send($"resume {_alias}");
            else if (!IsPlaying)
                PlayFrom(fallbackStartSeconds);
        }

        public void Pause()
        {
            if (_isOpen && IsPlaying)
                Send($"pause {_alias}");
        }

        public void Stop()
        {
            if (!_isOpen) return;
            Send($"stop {_alias}");
            Send($"seek {_alias} to start");
        }

        public void Seek(double seconds)
        {
            if (!_isOpen) return;
            long ms = Math.Max(0, (long)Math.Round(seconds * 1000.0));
            if (IsPlaying)
                Send($"play {_alias} from {ms}");
            else
                Send($"seek {_alias} to {ms}");
        }

        public void SetVolume(int percent)
        {
            _volumePercent = Math.Clamp(percent, 0, 100);
            if (_isOpen)
                Send($"setaudio {_alias} volume to {_volumePercent * 10}");
        }

        public double GetPositionSeconds()
        {
            if (!_isOpen) return 0;
            string raw = Query($"status {_alias} position");
            return long.TryParse(raw, out long ms) ? ms / 1000.0 : 0;
        }

        public string GetMode() => _isOpen ? Query($"status {_alias} mode") : string.Empty;

        public void Close()
        {
            if (_isOpen)
            {
                Send($"stop {_alias}");
                Send($"close {_alias}");
                _isOpen = false;
            }

            if (!string.IsNullOrEmpty(_loadedWavPath))
            {
                string old = _loadedWavPath;
                _loadedWavPath = null;
                try { if (File.Exists(old)) File.Delete(old); } catch { }
            }
        }

        private static int Send(string cmd) => mciSendString(cmd, null, 0, nint.Zero);

        private static string Query(string cmd)
        {
            var sb = new StringBuilder(128);
            return mciSendString(cmd, sb, sb.Capacity, nint.Zero) == 0 ? sb.ToString().Trim() : string.Empty;
        }

        public void Dispose() => Close();
    }
}