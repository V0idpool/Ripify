#nullable enable

using System;
using System.Buffers;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using NAudio.Wave;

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
        public bool TwoPassLoudnorm { get; set; }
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

    public sealed record PreviewReadyResult(
        string FilePath,
        double DurationSeconds,
        float[]? CachedPeaks,
        bool IsFromCache);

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
        TimeSpan? Duration,
        bool IsYouTubeMusic = false);

    public static class AudioStudioEngine
    {
        public static readonly string[] FxPresets = AudioFxPresetStore.BuiltInPresetNames;

        private static string FfmpegPath => AppPaths.FfmpegPath;
        private static string FfprobePath => AppPaths.FfprobePath;
        private static string YtDlpPath => AppPaths.YtDlpPath;
        private static string QjsPath => AppPaths.QjsPath;
        private static string FfmpegDir => AppPaths.BaseDirectory;
        private static string PreviewCacheDir => AppPaths.TempDir;
        private const int MaxCachedPreviews = 12;
        private sealed class CachedPreviewEntry
        {
            public required string FilePath;
            public double DurationSeconds;
            public float[]? Peaks;
        }
        private static readonly object PreviewLruLock = new();
        private static readonly Dictionary<string, LinkedListNode<(string Key, CachedPreviewEntry Entry)>> PreviewLruMap = new(StringComparer.OrdinalIgnoreCase);
        private static readonly LinkedList<(string Key, CachedPreviewEntry Entry)> PreviewLruList = new();
        private static readonly HttpClient WebSearchHttp = CreateSearchHttpClient();

        private static bool TryGetCachedPreview(string key, out PreviewReadyResult result)
        {
            lock (PreviewLruLock)
            {
                if (PreviewLruMap.TryGetValue(key, out var node))
                {
                    if (File.Exists(node.Value.Entry.FilePath))
                    {
                        PreviewLruList.Remove(node);
                        PreviewLruList.AddFirst(node);
                        result = new PreviewReadyResult(
                            node.Value.Entry.FilePath,
                            node.Value.Entry.DurationSeconds,
                            node.Value.Entry.Peaks,
                            IsFromCache: true);
                        return true;
                    }

                    PreviewLruList.Remove(node);
                    PreviewLruMap.Remove(key);
                }
            }

            result = default!;
            return false;
        }

        private static void StoreCachedPreview(string key, string filePath, double durationSeconds = 0, float[]? peaks = null)
        {
            string? evictedPath = null;
            lock (PreviewLruLock)
            {
                if (PreviewLruMap.TryGetValue(key, out var existing))
                {
                    existing.Value.Entry.FilePath = filePath;
                    if (durationSeconds > 0) existing.Value.Entry.DurationSeconds = durationSeconds;
                    if (peaks is { Length: > 0 }) existing.Value.Entry.Peaks = peaks;
                    PreviewLruList.Remove(existing);
                    PreviewLruList.AddFirst(existing);
                }
                else
                {
                    var node = new LinkedListNode<(string Key, CachedPreviewEntry Entry)>((key, new CachedPreviewEntry
                    {
                        FilePath = filePath,
                        DurationSeconds = durationSeconds,
                        Peaks = peaks
                    }));
                    PreviewLruList.AddFirst(node);
                    PreviewLruMap[key] = node;

                    while (PreviewLruList.Count > MaxCachedPreviews && PreviewLruList.Last != null)
                    {
                        var last = PreviewLruList.Last;
                        PreviewLruList.RemoveLast();
                        PreviewLruMap.Remove(last.Value.Key);
                        if (!last.Value.Entry.FilePath.Equals(filePath, StringComparison.OrdinalIgnoreCase))
                            evictedPath = last.Value.Entry.FilePath;
                    }
                }
            }

            if (!string.IsNullOrEmpty(evictedPath))
            {
                try { if (File.Exists(evictedPath)) File.Delete(evictedPath); } catch { }
            }
        }

        public static void UpdateCachedPreviewPeaks(string key, float[] peaks, double durationSeconds)
        {
            if (string.IsNullOrWhiteSpace(key) || peaks is not { Length: > 0 }) return;
            lock (PreviewLruLock)
            {
                if (PreviewLruMap.TryGetValue(key, out var node))
                {
                    node.Value.Entry.Peaks = peaks;
                    if (durationSeconds > 0) node.Value.Entry.DurationSeconds = durationSeconds;
                }
            }
        }

        public static void CleanupTempPreviews()
        {
            lock (PreviewLruLock)
            {
                PreviewLruMap.Clear();
                PreviewLruList.Clear();
            }

            try
            {
                if (!Directory.Exists(PreviewCacheDir)) return;
                foreach (string pattern in new[] { "preview_*.wav", "qprev_*.*", "albumsrc_*.*", "dlraw_*.*", "cover_*.*" })
                {
                    foreach (string file in Directory.GetFiles(PreviewCacheDir, pattern))
                    {
                        try { File.Delete(file); } catch { }
                    }
                }
            }
            catch { }
        }

        internal static void AppendJsRuntimeArgs(IList<string> args)
        {
            if (File.Exists(QjsPath))
            {
                args.Add("--js-runtimes");
                args.Add($"quickjs:{QjsPath}");
            }
            args.Add("--js-runtimes");
            args.Add("node");
            args.Add("--remote-components");
            args.Add("ejs:github");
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
                ProcessResult res = await ProcessRunner.RunAsync(
                    FfprobePath,
                    new[] { "-v", "error", "-show_entries", "format=duration", "-of", "default=noprint_wrappers=1:nokey=1", filePath },
                    new ProcessRunOptions
                    {
                        CaptureStdout = true,
                        Timeout = TimeSpan.FromSeconds(30)
                    },
                    ct).ConfigureAwait(false);

                if (res.TimedOut || res.ExitCode != 0)
                    return 0;

                string output = res.Stdout.Trim();
                return double.TryParse(output, NumberStyles.Float, CultureInfo.InvariantCulture, out double sec) && sec > 0
                    ? sec
                    : 0;
            }
            catch (OperationCanceledException)
            {
                throw;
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
                var args = new List<string> { "--dump-json", "--no-playlist", "--no-warnings" };
                AppendJsRuntimeArgs(args);
                CookieHelper.AppendYtDlpCookieArgs(args, settings, forceFileFallback);
                args.Add("--");
                args.Add(videoUrl);

                ProcessResult r = await ProcessRunner.RunAsync(
                    YtDlpPath,
                    args,
                    new ProcessRunOptions
                    {
                        CaptureStdout = true,
                        CaptureStderr = true,
                        Timeout = TimeSpan.FromSeconds(45)
                    },
                    ct).ConfigureAwait(false);

                return r.TimedOut ? (-1, string.Empty, "Timed out reading YouTube chapters.") : (r.ExitCode, r.Stdout, r.Stderr);
            }

            try
            {
                bool triedBrowser = CookieHelper.IsBrowserSource(settings.CookieSource) && !CookieHelper.IsUsingFileFallback(settings);
                var res = await RunDump(forceFileFallback: false);
                if (res.ExitCode != 0 && triedBrowser && CookieHelper.IsBrowserCookieFailure(res.Stderr))
                {
                    if (File.Exists(CookieHelper.CookiesFilePath))
                    {
                        CookieHelper.MarkBrowserCookieFailed(settings.CookieSource);
                        res = await RunDump(forceFileFallback: true);
                    }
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
            catch (OperationCanceledException)
            {
                throw;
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
                var args = new List<string> { "--flat-playlist", "--dump-json", "--ignore-errors" };
                if (!bypassCookies)
                    CookieHelper.AppendYtDlpCookieArgs(args, settings, forceFileFallback);
                args.Add("--");
                args.Add($"ytsearch{safeLimit}:{safeQuery}");

                ProcessResult r = await ProcessRunner.RunAsync(
                    YtDlpPath,
                    args,
                    new ProcessRunOptions
                    {
                        CaptureStdout = true,
                        CaptureStderr = true,
                        Timeout = TimeSpan.FromSeconds(45)
                    },
                    ct).ConfigureAwait(false);

                return r.TimedOut ? (-1, string.Empty, "yt-dlp search timed out.") : (r.ExitCode, r.Stdout, r.Stderr);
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
                bool triedBrowser = CookieHelper.IsBrowserSource(settings.CookieSource) && !CookieHelper.IsUsingFileFallback(settings);
                var res = await RunSearch(forceFileFallback: false, bypassCookies: false);

                if (res.ExitCode != 0 && triedBrowser && CookieHelper.IsBrowserCookieFailure(res.Stderr))
                {
                    if (File.Exists(CookieHelper.CookiesFilePath))
                    {
                        CookieHelper.MarkBrowserCookieFailed(settings.CookieSource);
                        res = await RunSearch(forceFileFallback: true, bypassCookies: false);
                    }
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

        private const string YtmClientVersion = "1.20260101.03.00";
        private const string YtmSongsFilterParam = "EgWKAQIIAWoKEAMQBBAJEAoQBQ==";

        public static async Task<(List<YouTubeSearchCandidate> Results, string Error)> SearchYouTubeMusicAsync(
            string query,
            int limit,
            AppSettings settings,
            CancellationToken ct = default)
        {
            var results = new List<YouTubeSearchCandidate>();
            if (string.IsNullOrWhiteSpace(query))
                return (results, "Empty query");

            int safeLimit = Math.Clamp(limit, 1, 25);

            var (filtered, filteredErr) = await PostYouTubeMusicSearchAsync(query, safeLimit, YtmSongsFilterParam, settings, ct).ConfigureAwait(false);
            if (filtered.Count > 0)
                return (filtered, string.Empty);

            var (unfiltered, unfilteredErr) = await PostYouTubeMusicSearchAsync(query, safeLimit, null, settings, ct).ConfigureAwait(false);
            if (unfiltered.Count > 0)
                return (unfiltered, string.Empty);

            string err = !string.IsNullOrWhiteSpace(filteredErr) ? filteredErr : unfilteredErr;
            return (results, err);
        }

        private static async Task<(List<YouTubeSearchCandidate> Results, string Error)> PostYouTubeMusicSearchAsync(
            string query,
            int limit,
            string? filterParams,
            AppSettings settings,
            CancellationToken ct)
        {
            var results = new List<YouTubeSearchCandidate>();
            try
            {
                object payload = string.IsNullOrEmpty(filterParams)
                    ? new
                    {
                        context = new
                        {
                            client = new
                            {
                                clientName = "WEB_REMIX",
                                clientVersion = YtmClientVersion,
                                hl = "en",
                                gl = "US"
                            }
                        },
                        query
                    }
                    : new
                    {
                        context = new
                        {
                            client = new
                            {
                                clientName = "WEB_REMIX",
                                clientVersion = YtmClientVersion,
                                hl = "en",
                                gl = "US"
                            }
                        },
                        query,
                        @params = filterParams
                    };

                string bodyJson = JsonSerializer.Serialize(payload);
                using var req = new HttpRequestMessage(HttpMethod.Post, "https://music.youtube.com/youtubei/v1/search?prettyPrint=false")
                {
                    Content = new StringContent(bodyJson, Encoding.UTF8, "application/json")
                };

                req.Headers.TryAddWithoutValidation("Origin", "https://music.youtube.com");
                req.Headers.TryAddWithoutValidation("Referer", "https://music.youtube.com/");
                req.Headers.TryAddWithoutValidation("X-YouTube-Client-Name", "67");
                req.Headers.TryAddWithoutValidation("X-YouTube-Client-Version", YtmClientVersion);

                string cookieHeader = CookieHelper.BuildYouTubeCookieHeader(settings);
                if (!string.IsNullOrWhiteSpace(cookieHeader))
                    req.Headers.TryAddWithoutValidation("Cookie", cookieHeader);
                else
                    req.Headers.TryAddWithoutValidation("Cookie", "CONSENT=YES+cb; SOCS=CAI;");

                using var resp = await WebSearchHttp.SendAsync(req, ct).ConfigureAwait(false);
                if (!resp.IsSuccessStatusCode)
                    return (results, $"YT Music HTTP {(int)resp.StatusCode}");

                string json = await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
                if (string.IsNullOrWhiteSpace(json))
                    return (results, "Empty YT Music response");

                using JsonDocument doc = JsonDocument.Parse(json);
                var seenIds = new HashSet<string>(StringComparer.Ordinal);
                bool isSongsFiltered = !string.IsNullOrEmpty(filterParams) && filterParams == YtmSongsFilterParam;
                CollectMusicListItems(doc.RootElement, results, seenIds, limit, isSongsFiltered);

                return (results, results.Count > 0 ? string.Empty : "No playable tracks in YT Music response");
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

        private static void CollectMusicListItems(
            JsonElement element,
            List<YouTubeSearchCandidate> results,
            HashSet<string> seenIds,
            int limit,
            bool isSongsFiltered)
        {
            if (results.Count >= limit) return;

            if (element.ValueKind == JsonValueKind.Object)
            {
                if (element.TryGetProperty("musicCardShelfRenderer", out var card) && card.ValueKind == JsonValueKind.Object)
                {
                    var topCandidate = ParseMusicCardShelf(card);
                    if (topCandidate != null && seenIds.Add(topCandidate.Url))
                        results.Add(topCandidate);
                }

                if (element.TryGetProperty("musicResponsiveListItemRenderer", out var item) && item.ValueKind == JsonValueKind.Object)
                {
                    var candidate = ParseMusicListItem(item, isSongsFiltered);
                    if (candidate != null && seenIds.Add(candidate.Url))
                        results.Add(candidate);
                    return;
                }

                foreach (JsonProperty prop in element.EnumerateObject())
                {
                    CollectMusicListItems(prop.Value, results, seenIds, limit, isSongsFiltered);
                    if (results.Count >= limit) return;
                }
            }
            else if (element.ValueKind == JsonValueKind.Array)
            {
                foreach (JsonElement el in element.EnumerateArray())
                {
                    CollectMusicListItems(el, results, seenIds, limit, isSongsFiltered);
                    if (results.Count >= limit) return;
                }
            }
        }

        private static YouTubeSearchCandidate? ParseMusicCardShelf(JsonElement card)
        {
            string videoId = string.Empty;
            string videoType = string.Empty;

            if (TryGetNested(card, out var titleWatch, "title", "runs") &&
                titleWatch.ValueKind == JsonValueKind.Array && titleWatch.GetArrayLength() > 0 &&
                TryGetNested(titleWatch[0], out var weTitle, "navigationEndpoint", "watchEndpoint"))
            {
                videoId = GetJsonStringSafe(weTitle, "videoId");
                videoType = GetMusicVideoType(weTitle);
            }

            if (string.IsNullOrWhiteSpace(videoId) &&
                TryGetNested(card, out var overlayWatch, "thumbnailOverlay", "musicItemThumbnailOverlayRenderer", "content", "musicPlayButtonRenderer", "playNavigationEndpoint", "watchEndpoint"))
            {
                videoId = GetJsonStringSafe(overlayWatch, "videoId");
                videoType = GetMusicVideoType(overlayWatch);
            }

            if (string.IsNullOrWhiteSpace(videoId))
                return null;

            string title = card.TryGetProperty("title", out var tObj) ? ExtractRunsOrSimpleTextFromObj(tObj) : string.Empty;
            if (string.IsNullOrWhiteSpace(title))
                return null;

            string artist = string.Empty;
            TimeSpan? duration = null;
            bool labelIsSong = false;
            bool labelIsVideoOrPodcast = false;

            if (card.TryGetProperty("subtitle", out var subObj) && subObj.ValueKind == JsonValueKind.Object)
            {
                ParseMusicMetaColumn(subObj, out artist, out duration, out labelIsSong, out labelIsVideoOrPodcast);
            }

            bool isAtv = videoType.Equals("MUSIC_VIDEO_TYPE_ATV", StringComparison.OrdinalIgnoreCase) ||
                         (string.IsNullOrEmpty(videoType) && labelIsSong);
            if (videoType.Equals("MUSIC_VIDEO_TYPE_OMV", StringComparison.OrdinalIgnoreCase) ||
                videoType.Equals("MUSIC_VIDEO_TYPE_UGC", StringComparison.OrdinalIgnoreCase) ||
                labelIsVideoOrPodcast)
            {
                isAtv = false;
            }

            string thumb = ExtractBestMusicThumbnail(card, videoId);
            return new YouTubeSearchCandidate(title, artist, $"https://www.youtube.com/watch?v={videoId}", thumb, duration, IsYouTubeMusic: isAtv);
        }

        private static YouTubeSearchCandidate? ParseMusicListItem(JsonElement item, bool isSongsFiltered)
        {
            string videoId = string.Empty;
            string videoType = string.Empty;

            if (item.TryGetProperty("playlistItemData", out var pid) && pid.ValueKind == JsonValueKind.Object)
                videoId = GetJsonStringSafe(pid, "videoId");

            if (TryGetNested(item, out var overlayWatch, "overlay", "musicItemThumbnailOverlayRenderer", "content", "musicPlayButtonRenderer", "playNavigationEndpoint", "watchEndpoint"))
            {
                if (string.IsNullOrWhiteSpace(videoId))
                    videoId = GetJsonStringSafe(overlayWatch, "videoId");
                string vt = GetMusicVideoType(overlayWatch);
                if (!string.IsNullOrEmpty(vt))
                    videoType = vt;
            }

            string title = string.Empty;
            string artist = string.Empty;
            TimeSpan? duration = null;
            bool labelIsSong = false;
            bool labelIsVideoOrPodcast = false;

            if (item.TryGetProperty("flexColumns", out var flexCols) && flexCols.ValueKind == JsonValueKind.Array)
            {
                if (flexCols.GetArrayLength() > 0 &&
                    TryGetNested(flexCols[0], out var col0Text, "musicResponsiveListItemFlexColumnRenderer", "text"))
                {
                    title = ExtractRunsOrSimpleTextFromObj(col0Text);
                    if (col0Text.TryGetProperty("runs", out var r0) && r0.ValueKind == JsonValueKind.Array && r0.GetArrayLength() > 0 &&
                        TryGetNested(r0[0], out var we0, "navigationEndpoint", "watchEndpoint"))
                    {
                        if (string.IsNullOrWhiteSpace(videoId))
                            videoId = GetJsonStringSafe(we0, "videoId");
                        string vt = GetMusicVideoType(we0);
                        if (!string.IsNullOrEmpty(vt))
                            videoType = vt;
                    }
                }

                if (flexCols.GetArrayLength() > 1 &&
                    TryGetNested(flexCols[1], out var col1Text, "musicResponsiveListItemFlexColumnRenderer", "text"))
                {
                    ParseMusicMetaColumn(col1Text, out artist, out duration, out labelIsSong, out labelIsVideoOrPodcast);
                }
            }

            if (string.IsNullOrWhiteSpace(videoId) || string.IsNullOrWhiteSpace(title))
                return null;

            bool isExplicitVideo = videoType.Equals("MUSIC_VIDEO_TYPE_OMV", StringComparison.OrdinalIgnoreCase) ||
                                   videoType.Equals("MUSIC_VIDEO_TYPE_UGC", StringComparison.OrdinalIgnoreCase) ||
                                   videoType.Equals("MUSIC_VIDEO_TYPE_PODCAST_EPISODE", StringComparison.OrdinalIgnoreCase);

            bool isAtv = videoType.Equals("MUSIC_VIDEO_TYPE_ATV", StringComparison.OrdinalIgnoreCase) ||
                         (!isExplicitVideo && (labelIsSong || (isSongsFiltered && !labelIsVideoOrPodcast)));

            string thumb = ExtractBestMusicThumbnail(item, videoId);

            string watchUrl = $"https://www.youtube.com/watch?v={videoId}";
            return new YouTubeSearchCandidate(title, artist, watchUrl, thumb, duration, IsYouTubeMusic: isAtv);
        }

        private static void ParseMusicMetaColumn(
            JsonElement colText,
            out string artist,
            out TimeSpan? duration,
            out bool labelIsSong,
            out bool labelIsVideoOrPodcast)
        {
            artist = string.Empty;
            duration = null;
            labelIsSong = false;
            labelIsVideoOrPodcast = false;

            var structuredArtists = new List<string>();
            var channelFallbacks = new List<string>();

            if (colText.TryGetProperty("runs", out var runs) && runs.ValueKind == JsonValueKind.Array)
            {
                foreach (JsonElement run in runs.EnumerateArray())
                {
                    if (run.ValueKind != JsonValueKind.Object) continue;
                    string runText = GetJsonStringSafe(run, "text").Trim();
                    if (string.IsNullOrEmpty(runText)) continue;

                    if (TryGetNested(run, out var pageCfg, "navigationEndpoint", "browseEndpoint", "browseEndpointContextSupportedConfigs", "browseEndpointContextMusicConfig"))
                    {
                        string pageType = GetJsonStringSafe(pageCfg, "pageType");
                        if (pageType.Equals("MUSIC_PAGE_TYPE_ARTIST", StringComparison.OrdinalIgnoreCase))
                        {
                            if (!structuredArtists.Contains(runText, StringComparer.OrdinalIgnoreCase))
                                structuredArtists.Add(runText);
                        }
                        else if (pageType.Equals("MUSIC_PAGE_TYPE_USER_CHANNEL", StringComparison.OrdinalIgnoreCase))
                        {
                            if (!channelFallbacks.Contains(runText, StringComparer.OrdinalIgnoreCase))
                                channelFallbacks.Add(runText);
                        }
                    }
                }
            }

            string metaLine = ExtractRunsOrSimpleTextFromObj(colText);
            string[] segments = metaLine.Split('•', StringSplitOptions.RemoveEmptyEntries);
            var cleanedSegs = new List<string>(segments.Length);
            foreach (string seg in segments)
            {
                string t = seg.Trim();
                if (!string.IsNullOrEmpty(t))
                    cleanedSegs.Add(t);
            }

            for (int i = cleanedSegs.Count - 1; i >= 0; i--)
            {
                TimeSpan? d = ParseDurationText(cleanedSegs[i]);
                if (d.HasValue)
                {
                    duration = d;
                    cleanedSegs.RemoveAt(i);
                    break;
                }
            }

            if (cleanedSegs.Count > 1)
            {
                string firstLow = cleanedSegs[0].ToLowerInvariant();
                if (firstLow is "song" or "single")
                {
                    labelIsSong = true;
                    cleanedSegs.RemoveAt(0);
                }
                else if (firstLow is "video" or "episode" or "podcast")
                {
                    labelIsVideoOrPodcast = true;
                    cleanedSegs.RemoveAt(0);
                }
                else if (firstLow is "ep" or "album")
                {
                    cleanedSegs.RemoveAt(0);
                }
            }

            if (structuredArtists.Count > 0)
            {
                artist = string.Join(", ", structuredArtists);
            }
            else if (channelFallbacks.Count > 0)
            {
                artist = string.Join(", ", channelFallbacks);
            }
            else
            {
                foreach (string seg in cleanedSegs)
                {
                    string low = seg.ToLowerInvariant();
                    if (low.EndsWith(" plays") || low.EndsWith(" play") || low.EndsWith(" views") || low.EndsWith(" view"))
                        continue;
                    if (seg.Length == 4 && int.TryParse(seg, out int yr) && yr >= 1900 && yr <= 2100)
                        continue;
                    artist = seg;
                    break;
                }
            }
        }

        private static string ExtractBestMusicThumbnail(JsonElement container, string videoId)
        {
            string thumb = string.Empty;
            if (TryGetNested(container, out var thArr, "thumbnail", "musicThumbnailRenderer", "thumbnail", "thumbnails") &&
                thArr.ValueKind == JsonValueKind.Array)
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

            return !string.IsNullOrWhiteSpace(thumb) ? thumb : $"https://i.ytimg.com/vi/{videoId}/hqdefault.jpg";
        }

        private static string GetMusicVideoType(JsonElement watchEndpoint)
        {
            if (TryGetNested(watchEndpoint, out var cfg, "watchEndpointMusicSupportedConfigs", "watchEndpointMusicConfig"))
                return GetJsonStringSafe(cfg, "musicVideoType");
            return string.Empty;
        }

        private static bool TryGetNested(JsonElement root, out JsonElement found, params string[] path)
        {
            JsonElement cur = root;
            foreach (string seg in path)
            {
                if (cur.ValueKind != JsonValueKind.Object || !cur.TryGetProperty(seg, out cur))
                {
                    found = default;
                    return false;
                }
            }
            found = cur;
            return true;
        }

        private static string ExtractRunsOrSimpleTextFromObj(JsonElement p)
        {
            if (p.ValueKind != JsonValueKind.Object) return string.Empty;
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

        public static async Task<PreviewReadyResult> DownloadPreviewForPlaybackAsync(
            string videoUrl,
            AppSettings settings,
            Action<string>? onWarning = null,
            CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(videoUrl))
                throw new ArgumentException("Video URL is empty.", nameof(videoUrl));

            if (TryGetCachedPreview(videoUrl, out PreviewReadyResult cached))
                return cached;

            if (!File.Exists(YtDlpPath))
                throw new FileNotFoundException("yt-dlp.exe is missing from the Ripify directory.", YtDlpPath);

            Directory.CreateDirectory(PreviewCacheDir);
            string tokenId = Guid.NewGuid().ToString("N");
            string templatePath = Path.Combine(PreviewCacheDir, $"qprev_{tokenId}.%(ext)s");

            async Task<(int ExitCode, string Stderr)> RunPreviewDownload(bool forceFileFallback, bool bypassCookies)
            {
                var args = new List<string>
                {
                    "-f", "ba[ext=m4a][abr<=128]/ba[abr<=128]/ba/bestaudio/b/best",
                    "--no-playlist",
                    "--no-progress",
                    "--no-warnings",
                    "--no-part",
                    "--no-mtime",
                    "--no-write-subs",
                    "--no-write-thumbnail",
                    "--concurrent-fragments", "4"
                };
                AppendJsRuntimeArgs(args);
                args.Add("--ffmpeg-location");
                args.Add(FfmpegDir);
                if (!bypassCookies)
                    CookieHelper.AppendYtDlpCookieArgs(args, settings, forceFileFallback);
                args.Add("-o");
                args.Add(templatePath);
                args.Add("--");
                args.Add(videoUrl);

                ProcessResult r = await ProcessRunner.RunAsync(
                    YtDlpPath,
                    args,
                    new ProcessRunOptions
                    {
                        CaptureStdout = false,
                        CaptureStderr = true,
                        Timeout = TimeSpan.FromMinutes(3)
                    },
                    ct).ConfigureAwait(false);

                return r.TimedOut ? (-1, "Preview download timed out.") : (r.ExitCode, r.Stderr);
            }

            string? rawPreviewFile = null;
            bool keepRawPreviewFile = false;
            try
            {
                bool usedCookies = !string.IsNullOrEmpty(CookieHelper.BuildYtDlpCookieArgs(settings, false));
                bool triedBrowser = CookieHelper.IsBrowserSource(settings.CookieSource) && !CookieHelper.IsUsingFileFallback(settings);
                var res = await RunPreviewDownload(forceFileFallback: false, bypassCookies: false).ConfigureAwait(false);

                if (res.ExitCode != 0 && triedBrowser && CookieHelper.IsBrowserCookieFailure(res.Stderr))
                {
                    if (File.Exists(CookieHelper.CookiesFilePath))
                    {
                        if (CookieHelper.MarkBrowserCookieFailed(settings.CookieSource))
                        {
                            string msg = $"Browser cookie read failed ({CookieHelper.GetDisplayLabel(settings.CookieSource)}); using cookies.txt for the rest of this session.";
                            ExceptionHandler.LogMessage(msg);
                            onWarning?.Invoke(msg);
                        }
                        res = await RunPreviewDownload(forceFileFallback: true, bypassCookies: false).ConfigureAwait(false);
                    }
                }

                if (res.ExitCode != 0 && usedCookies && ShouldRetryWithoutCookies(res.Stderr))
                {
                    res = await RunPreviewDownload(forceFileFallback: false, bypassCookies: true).ConfigureAwait(false);
                }

                if (res.ExitCode != 0)
                {
                    string lastErr = res.Stderr.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).LastOrDefault()
                                     ?? $"yt-dlp exit code {res.ExitCode}";
                    throw new InvalidOperationException(lastErr);
                }

                rawPreviewFile = Directory.GetFiles(PreviewCacheDir, $"qprev_{tokenId}.*")
                    .FirstOrDefault(f => !f.EndsWith(".part", StringComparison.OrdinalIgnoreCase) &&
                                         !f.EndsWith(".ytdl", StringComparison.OrdinalIgnoreCase));
                if (string.IsNullOrEmpty(rawPreviewFile) || !File.Exists(rawPreviewFile))
                    throw new FileNotFoundException("Preview audio file was not created.");

                string rawExt = Path.GetExtension(rawPreviewFile).ToLowerInvariant();
                if (rawExt is ".m4a" or ".mp3" or ".wav" or ".aac")
                {
                    keepRawPreviewFile = true;
                    StoreCachedPreview(videoUrl, rawPreviewFile);
                    return new PreviewReadyResult(rawPreviewFile, 0, null, IsFromCache: false);
                }

                string wavPath = await DecodeToTempWavAsync(rawPreviewFile, ct).ConfigureAwait(false);
                StoreCachedPreview(videoUrl, wavPath);
                return new PreviewReadyResult(wavPath, 0, null, IsFromCache: false);
            }
            finally
            {
                try
                {
                    foreach (string leftover in Directory.GetFiles(PreviewCacheDir, $"qprev_{tokenId}.*"))
                    {
                        if (keepRawPreviewFile &&
                            !string.IsNullOrEmpty(rawPreviewFile) &&
                            leftover.Equals(rawPreviewFile, StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }
                        try { File.Delete(leftover); } catch { }
                    }
                }
                catch { }
            }
        }

        public static async Task<string> DecodeToTempWavAsync(string inputPath, CancellationToken ct = default)
        {
            if (!File.Exists(inputPath))
                throw new FileNotFoundException("Audio file not found.", inputPath);
            if (!File.Exists(FfmpegPath))
                throw new FileNotFoundException("ffmpeg.exe is missing from the Ripify directory.", FfmpegPath);

            Directory.CreateDirectory(PreviewCacheDir);
            string tempWav = Path.Combine(PreviewCacheDir, $"preview_{Guid.NewGuid():N}.wav");

            try
            {
                ProcessResult res = await ProcessRunner.RunAsync(
                    FfmpegPath,
                    new[] { "-y", "-v", "error", "-i", inputPath, "-vn", "-ac", "2", "-ar", "44100", "-c:a", "pcm_s16le", "-map_metadata", "-1", tempWav },
                    new ProcessRunOptions
                    {
                        CaptureStderr = true,
                        Timeout = TimeSpan.FromMinutes(5)
                    },
                    ct).ConfigureAwait(false);

                if (res.TimedOut)
                    throw new InvalidOperationException("FFmpeg timed out decoding this audio file.");

                if (res.ExitCode != 0 || !File.Exists(tempWav))
                    throw new InvalidOperationException(string.IsNullOrWhiteSpace(res.Stderr) ? "FFmpeg could not decode this audio file." : res.Stderr.Trim());

                ct.ThrowIfCancellationRequested();
                return tempWav;
            }
            catch
            {
                try { if (File.Exists(tempWav)) File.Delete(tempWav); } catch { }
                throw;
            }
        }

        public static async Task<PreviewReadyResult> DecodeLocalPreviewAsync(string localPath, CancellationToken ct = default)
        {
            string cacheKey = $"local|{localPath}";
            if (TryGetCachedPreview(cacheKey, out PreviewReadyResult cached))
                return cached;

            string wavPath = await DecodeToTempWavAsync(localPath, ct).ConfigureAwait(false);
            StoreCachedPreview(cacheKey, wavPath);
            return new PreviewReadyResult(wavPath, 0, null, IsFromCache: false);
        }

        public static Task<(float[] Peaks, double DurationSeconds)> ComputeWaveformPeaksAsync(
            string filePath,
            int peakBuckets = 220,
            CancellationToken ct = default)
        {
            return Task.Run(() =>
            {
                ct.ThrowIfCancellationRequested();
                if (!File.Exists(filePath))
                    return (Array.Empty<float>(), 0.0);

                string ext = Path.GetExtension(filePath).ToLowerInvariant();
                if (ext == ".wav")
                    return ReadWavPeaks(filePath, peakBuckets);

                return ReadAudioPeaksWithNAudio(filePath, peakBuckets, ct);
            }, ct);
        }

        public static async Task<WaveformLoadResult> DownloadAndDecodePreview(
            string videoUrl,
            AppSettings settings,
            int peakBuckets = 220,
            CancellationToken ct = default)
        {
            PreviewReadyResult ready = await DownloadPreviewForPlaybackAsync(videoUrl, settings, null, ct).ConfigureAwait(false);
            if (ready.CachedPeaks is { Length: > 0 } && ready.DurationSeconds > 0)
                return new WaveformLoadResult(ready.FilePath, ready.CachedPeaks, ready.DurationSeconds);

            var (peaks, duration) = await ComputeWaveformPeaksAsync(ready.FilePath, peakBuckets, ct).ConfigureAwait(false);
            UpdateCachedPreviewPeaks(videoUrl, peaks, duration);
            return new WaveformLoadResult(ready.FilePath, peaks, duration);
        }

        public static async Task<WaveformLoadResult> DecodeForStudio(string inputPath, int peakBuckets = 480, CancellationToken ct = default)
        {
            if (!File.Exists(inputPath))
                throw new FileNotFoundException("Audio file not found.", inputPath);
            if (!File.Exists(FfmpegPath))
                throw new FileNotFoundException("ffmpeg.exe is missing from the Ripify directory.", FfmpegPath);

            Directory.CreateDirectory(PreviewCacheDir);
            string tempWav = Path.Combine(PreviewCacheDir, $"preview_{Guid.NewGuid():N}.wav");

            try
            {
                ProcessResult res = await ProcessRunner.RunAsync(
                    FfmpegPath,
                    new[] { "-y", "-v", "error", "-i", inputPath, "-vn", "-ac", "2", "-ar", "44100", "-c:a", "pcm_s16le", "-map_metadata", "-1", tempWav },
                    new ProcessRunOptions
                    {
                        CaptureStderr = true,
                        Timeout = TimeSpan.FromMinutes(5)
                    },
                    ct).ConfigureAwait(false);

                if (res.TimedOut)
                    throw new InvalidOperationException("FFmpeg timed out decoding this audio file.");

                if (res.ExitCode != 0 || !File.Exists(tempWav))
                    throw new InvalidOperationException(string.IsNullOrWhiteSpace(res.Stderr) ? "FFmpeg could not decode this audio file." : res.Stderr.Trim());

                (float[] peaks, double durationSec) = await Task.Run(() => ReadWavPeaks(tempWav, peakBuckets), ct).ConfigureAwait(false);
                ct.ThrowIfCancellationRequested();
                return new WaveformLoadResult(tempWav, peaks, durationSec);
            }
            catch
            {
                try { if (File.Exists(tempWav)) File.Delete(tempWav); } catch { }
                throw;
            }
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

            List<string> filters = BuildFilterChain(opts, clipLen);

            var args = new List<string> { "-y", "-v", "error" };
            if (hasTrim)
            {
                args.Add("-ss");
                args.Add(clipStart.ToString("F3", CultureInfo.InvariantCulture));
                if (clipEnd > clipStart + 0.1)
                {
                    args.Add("-to");
                    args.Add(clipEnd.ToString("F3", CultureInfo.InvariantCulture));
                }
            }

            args.Add("-i");
            args.Add(opts.InputPath);
            args.Add("-vn");
            if (filters.Count > 0)
            {
                args.Add("-af");
                args.Add(string.Join(",", filters));
            }
            args.AddRange(new[] { "-ac", "2", "-ar", "44100", "-c:a", "pcm_s16le", "-map_metadata", "-1", tempWav });

            try
            {
                ProcessResult res = await ProcessRunner.RunAsync(
                    FfmpegPath,
                    args,
                    new ProcessRunOptions
                    {
                        CaptureStderr = true,
                        Timeout = TimeSpan.FromMinutes(10)
                    },
                    ct).ConfigureAwait(false);

                if (res.TimedOut)
                    throw new InvalidOperationException("FFmpeg timed out rendering filter preview.");

                if (res.ExitCode != 0 || !File.Exists(tempWav))
                    throw new InvalidOperationException(string.IsNullOrWhiteSpace(res.Stderr) ? "FFmpeg could not render filter preview." : res.Stderr.Trim());

                (float[] peaks, double outDuration) = await Task.Run(() => ReadWavPeaks(tempWav, peakBuckets), ct).ConfigureAwait(false);
                ct.ThrowIfCancellationRequested();
                return new WaveformLoadResult(tempWav, peaks, outDuration);
            }
            catch
            {
                try { if (File.Exists(tempWav)) File.Delete(tempWav); } catch { }
                throw;
            }
        }

        private static List<string> BuildFilterChain(AudioProcessOptions opts, double clipLen, string? loudnormOverride = null)
        {
            var filters = new List<string>();

            if (opts.TrimSilence)
            {
                filters.Add("silenceremove=start_periods=1:start_silence=0.1:start_threshold=-50dB,areverse,silenceremove=start_periods=1:start_silence=0.1:start_threshold=-50dB,areverse");
            }

            string fxFilter = GetFxFilter(opts.FxPreset);
            if (!string.IsNullOrEmpty(fxFilter))
                filters.Add(fxFilter);

            if (opts.NormalizeLoudness)
                filters.Add(!string.IsNullOrWhiteSpace(loudnormOverride) ? loudnormOverride : "loudnorm=I=-14:TP=-1.5:LRA=11");

            double speedFactor = AudioFxPresetStore.GetSpeedFactor(opts.FxPreset);
            double effectiveLen = clipLen > 0 ? clipLen / speedFactor : 0;
            bool lengthChangedDynamically = opts.TrimSilence || Math.Abs(speedFactor - 1.0) > 0.001;

            if (opts.FadeInSeconds > 0.05)
            {
                double fi = effectiveLen > 0.5 ? Math.Min(opts.FadeInSeconds, effectiveLen * 0.45) : opts.FadeInSeconds;
                filters.Add($"afade=t=in:st=0:d={fi.ToString("F3", CultureInfo.InvariantCulture)}");
            }

            if (opts.FadeOutSeconds > 0.05 && (effectiveLen <= 0 || effectiveLen > 0.5))
            {
                double fo = effectiveLen > 0.5 ? Math.Min(opts.FadeOutSeconds, effectiveLen * 0.45) : opts.FadeOutSeconds;
                string foStr = fo.ToString("F3", CultureInfo.InvariantCulture);

                if (lengthChangedDynamically && clipLen <= 1200)
                {
                    filters.Add($"areverse,afade=t=in:st=0:d={foStr},areverse");
                }
                else if (effectiveLen > 0.5)
                {
                    double fadeStart = Math.Max(0, effectiveLen - fo);
                    filters.Add($"afade=t=out:st={fadeStart.ToString("F3", CultureInfo.InvariantCulture)}:d={foStr}");
                }
            }

            return filters;
        }

        private static (float[] Peaks, double DurationSeconds) ReadAudioPeaksWithNAudio(
            string filePath,
            int bucketCount,
            CancellationToken ct)
        {
            using var reader = new AudioFileReader(filePath);
            int channels = Math.Max(1, reader.WaveFormat.Channels);
            int sampleRate = Math.Max(8000, reader.WaveFormat.SampleRate);
            double totalSeconds = reader.TotalTime.TotalSeconds;
            if (totalSeconds <= 0.05)
                return (Array.Empty<float>(), 0);

            long totalFrames = Math.Max(1, (long)Math.Round(totalSeconds * sampleRate));
            int safeBuckets = Math.Clamp(bucketCount, 64, 1200);
            float[] peaks = new float[safeBuckets];
            long framesPerBucket = Math.Max(1, totalFrames / safeBuckets);

            int bufLen = 16384 - (16384 % channels);
            if (bufLen < channels) bufLen = channels * 1024;
            float[] buffer = ArrayPool<float>.Shared.Rent(bufLen);
            ISampleProvider sampleProvider = reader;

            try
            {
                int bucket = 0;
                long framesInBucket = 0;
                float bucketMax = 0f;
                int samplesRead;

                while ((samplesRead = sampleProvider.Read(buffer.AsSpan(0, bufLen))) > 0)
                {
                    ct.ThrowIfCancellationRequested();
                    int frames = samplesRead / channels;
                    int idx = 0;

                    for (int f = 0; f < frames; f++)
                    {
                        float frameMax = 0f;
                        for (int c = 0; c < channels; c++)
                        {
                            float v = MathF.Abs(buffer[idx++]);
                            if (v > frameMax) frameMax = v;
                        }

                        if (frameMax > bucketMax) bucketMax = frameMax;
                        framesInBucket++;

                        if (framesInBucket >= framesPerBucket && bucket < safeBuckets - 1)
                        {
                            peaks[bucket] = Math.Clamp(bucketMax, 0f, 1f);
                            bucket++;
                            framesInBucket = 0;
                            bucketMax = 0f;
                        }
                    }
                }

                if (bucket < safeBuckets)
                    peaks[bucket] = Math.Clamp(bucketMax, 0f, 1f);
            }
            finally
            {
                ArrayPool<float>.Shared.Return(buffer);
            }

            return (peaks, totalSeconds);
        }

        private static (float[] Peaks, double DurationSeconds) ReadWavPeaks(string wavPath, int bucketCount)
        {
            using var fs = new FileStream(wavPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, 65536, FileOptions.SequentialScan);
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

            int bytesPerSample = bitsPerSample / 8;
            int bytesPerFrame = channels * bytesPerSample;
            if (bytesPerFrame <= 0) return (Array.Empty<float>(), 0);

            long totalFrames = dataLength / bytesPerFrame;
            double durationSec = totalFrames / (double)sampleRate;

            int safeBuckets = Math.Clamp(bucketCount, 64, 1200);
            float[] peaks = new float[safeBuckets];
            int[] maxInts = new int[safeBuckets];
            long framesPerBucket = Math.Max(1, totalFrames / safeBuckets);

            int chunkBytes = 131072 - (131072 % bytesPerFrame);
            if (chunkBytes < bytesPerFrame) chunkBytes = bytesPerFrame * 1024;
            byte[] buffer = ArrayPool<byte>.Shared.Rent(chunkBytes);
            fs.Position = dataStart;

            try
            {
                int bucket = 0;
                long framesInBucket = 0;
                int bucketMax = 0;
                long remainingBytes = dataLength;

                while (remainingBytes > 0)
                {
                    int toRead = (int)Math.Min(chunkBytes, remainingBytes);
                    int read = fs.Read(buffer, 0, toRead);
                    if (read <= 0) break;

                    int framesInChunk = read / bytesPerFrame;

                    if (bitsPerSample == 16)
                    {
                        ReadOnlySpan<short> samples = MemoryMarshal.Cast<byte, short>(buffer.AsSpan(0, framesInChunk * bytesPerFrame));
                        if (channels == 2)
                        {
                            for (int i = 0; i < samples.Length; i += 2)
                            {
                                int l = samples[i];
                                if (l < 0) l = -l;
                                int r = samples[i + 1];
                                if (r < 0) r = -r;
                                int m = l >= r ? l : r;
                                if (m > bucketMax) bucketMax = m;

                                if (++framesInBucket >= framesPerBucket && bucket < safeBuckets - 1)
                                {
                                    maxInts[bucket++] = bucketMax;
                                    framesInBucket = 0;
                                    bucketMax = 0;
                                }
                            }
                        }
                        else if (channels == 1)
                        {
                            for (int i = 0; i < samples.Length; i++)
                            {
                                int s = samples[i];
                                if (s < 0) s = -s;
                                if (s > bucketMax) bucketMax = s;

                                if (++framesInBucket >= framesPerBucket && bucket < safeBuckets - 1)
                                {
                                    maxInts[bucket++] = bucketMax;
                                    framesInBucket = 0;
                                    bucketMax = 0;
                                }
                            }
                        }
                        else
                        {
                            int idx = 0;
                            for (int f = 0; f < framesInChunk; f++)
                            {
                                int m = 0;
                                for (int c = 0; c < channels; c++)
                                {
                                    int s = samples[idx++];
                                    if (s < 0) s = -s;
                                    if (s > m) m = s;
                                }
                                if (m > bucketMax) bucketMax = m;

                                if (++framesInBucket >= framesPerBucket && bucket < safeBuckets - 1)
                                {
                                    maxInts[bucket++] = bucketMax;
                                    framesInBucket = 0;
                                    bucketMax = 0;
                                }
                            }
                        }
                    }

                    remainingBytes -= read;
                }

                if (bucket < safeBuckets)
                    maxInts[bucket] = bucketMax;
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(buffer);
            }

            const float invScale = 1f / 32767f;
            for (int i = 0; i < safeBuckets; i++)
            {
                int v = maxInts[i];
                peaks[i] = v >= 32767 ? 1f : v * invScale;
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

            string? twoPassLoudnormFilter = null;
            if (opts.NormalizeLoudness && opts.TwoPassLoudnorm)
            {
                twoPassLoudnormFilter = await MeasureLoudnessPassAsync(opts, hasTrim, clipStart, clipEnd, ct).ConfigureAwait(false);
            }

            List<string> filters = BuildFilterChain(opts, clipLen, twoPassLoudnormFilter);

            bool canStreamCopy = filters.Count == 0 && inExt.Equals(outExt, StringComparison.OrdinalIgnoreCase);

            string tempOut = Path.Combine(outDir, $".ripify_tmp_{Guid.NewGuid():N}.{outExt}");
            var args = new List<string> { "-y", "-v", "error" };

            if (hasTrim)
            {
                args.Add("-ss");
                args.Add(clipStart.ToString("F3", CultureInfo.InvariantCulture));
                if (clipEnd > clipStart + 0.1)
                {
                    args.Add("-to");
                    args.Add(clipEnd.ToString("F3", CultureInfo.InvariantCulture));
                }
            }

            args.Add("-i");
            args.Add(opts.InputPath);
            args.Add("-vn");

            if (!opts.PreserveTags)
            {
                args.Add("-map_metadata");
                args.Add("-1");
            }

            if (canStreamCopy)
            {
                args.Add("-c:a");
                args.Add("copy");
            }
            else
            {
                if (filters.Count > 0)
                {
                    args.Add("-af");
                    args.Add(string.Join(",", filters));
                }

                args.AddRange(GetCodecArgs(outExt, opts.Bitrate).Split(' ', StringSplitOptions.RemoveEmptyEntries));
            }

            args.Add(tempOut);

            try
            {
                ProcessResult res = await ProcessRunner.RunAsync(
                    FfmpegPath,
                    args,
                    new ProcessRunOptions
                    {
                        CaptureStderr = true,
                        Timeout = TimeSpan.FromMinutes(15)
                    },
                    ct).ConfigureAwait(false);

                if (res.TimedOut)
                {
                    try { if (File.Exists(tempOut)) File.Delete(tempOut); } catch { }
                    return (false, "FFmpeg timed out while processing audio.");
                }

                if (res.ExitCode != 0 || !File.Exists(tempOut) || new FileInfo(tempOut).Length == 0)
                {
                    try { if (File.Exists(tempOut)) File.Delete(tempOut); } catch { }
                    return (false, string.IsNullOrWhiteSpace(res.Stderr) ? $"FFmpeg failed (exit {res.ExitCode})." : res.Stderr.Trim());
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
                            savedTags.Genre,
                            year: savedTags.Year,
                            discNumber: savedTags.DiscNumber,
                            lyrics: savedTags.Lyrics);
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

        private static async Task<string?> MeasureLoudnessPassAsync(
            AudioProcessOptions opts,
            bool hasTrim,
            double clipStart,
            double clipEnd,
            CancellationToken ct)
        {
            var preFilters = new List<string>();
            if (opts.TrimSilence)
            {
                preFilters.Add("silenceremove=start_periods=1:start_silence=0.1:start_threshold=-50dB,areverse,silenceremove=start_periods=1:start_silence=0.1:start_threshold=-50dB,areverse");
            }
            string fxFilter = GetFxFilter(opts.FxPreset);
            if (!string.IsNullOrEmpty(fxFilter))
                preFilters.Add(fxFilter);
            preFilters.Add("loudnorm=I=-14:TP=-1.5:LRA=11:print_format=json");

            var args = new List<string> { "-y", "-hide_banner", "-v", "info" };
            if (hasTrim)
            {
                args.Add("-ss");
                args.Add(clipStart.ToString("F3", CultureInfo.InvariantCulture));
                if (clipEnd > clipStart + 0.1)
                {
                    args.Add("-to");
                    args.Add(clipEnd.ToString("F3", CultureInfo.InvariantCulture));
                }
            }
            args.AddRange(new[] { "-i", opts.InputPath, "-vn", "-af", string.Join(",", preFilters), "-f", "null", "NUL" });

            try
            {
                ProcessResult res = await ProcessRunner.RunAsync(
                    FfmpegPath,
                    args,
                    new ProcessRunOptions
                    {
                        CaptureStderr = true,
                        Timeout = TimeSpan.FromMinutes(10)
                    },
                    ct).ConfigureAwait(false);

                if (res.TimedOut || string.IsNullOrWhiteSpace(res.Stderr))
                    return null;

                int end = res.Stderr.LastIndexOf('}');
                if (end < 0) return null;
                int start = res.Stderr.LastIndexOf('{', end);
                if (start < 0 || end <= start) return null;

                string json = res.Stderr.Substring(start, end - start + 1);
                using JsonDocument doc = JsonDocument.Parse(json);
                JsonElement root = doc.RootElement;

                static bool TryReadFinite(JsonElement obj, string prop, out double val)
                {
                    val = 0;
                    if (!obj.TryGetProperty(prop, out var p)) return false;
                    string? raw = p.ValueKind == JsonValueKind.String ? p.GetString() : p.GetRawText();
                    return !string.IsNullOrWhiteSpace(raw) &&
                           double.TryParse(raw.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out val) &&
                           double.IsFinite(val);
                }

                if (!TryReadFinite(root, "input_i", out double mI) ||
                    !TryReadFinite(root, "input_lra", out double mLra) ||
                    !TryReadFinite(root, "input_tp", out double mTp) ||
                    !TryReadFinite(root, "input_thresh", out double mThresh) ||
                    !TryReadFinite(root, "target_offset", out double mOffset))
                {
                    return null;
                }

                return string.Create(CultureInfo.InvariantCulture,
                    $"loudnorm=I=-14:TP=-1.5:LRA=11:measured_I={mI:F2}:measured_LRA={mLra:F2}:measured_TP={mTp:F2}:measured_thresh={mThresh:F2}:offset={mOffset:F2}:linear=true");
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch
            {
                return null;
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
                TwoPassLoudnorm = settings.TwoPassLoudnorm,
                TrimSilence = settings.AutoTrimSilence,
                PreserveTags = false
            }, ct);
        }

        public static Task<(bool Success, string Error)> ApplyPostDownloadProcessing(
            string filePath,
            AppSettings settings,
            CancellationToken ct = default)
        {
            return ApplyPostDownloadProcessing(filePath, filePath, settings, ct);
        }

        public static Task<(bool Success, string Error)> ApplyPostDownloadProcessing(
            string inputPath,
            string outputPath,
            AppSettings settings,
            CancellationToken ct = default)
        {
            bool sameFile = inputPath.Equals(outputPath, StringComparison.OrdinalIgnoreCase);
            if (sameFile && !settings.AutoNormalize && !settings.AutoTrimSilence)
                return Task.FromResult((true, string.Empty));

            return ProcessAudio(new AudioProcessOptions
            {
                InputPath = inputPath,
                OutputPath = outputPath,
                OutputFormat = settings.FileExtension,
                Bitrate = settings.AudioBitrate,
                NormalizeLoudness = settings.AutoNormalize,
                TwoPassLoudnorm = settings.TwoPassLoudnorm,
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

        private static string GetFxFilter(string? preset) => AudioFxPresetStore.GetFilterString(preset);
    }

    public sealed class StudioAudioPlayer : IDisposable
    {
        private readonly object _lock = new();
        private WaveOut? _output;
        private AudioFileReader? _reader;
        private string? _loadedPath;
        private bool _deleteOnClose = true;
        private int _volumePercent = 85;
        private bool _disposed;

        public bool IsLoaded
        {
            get { lock (_lock) { return _output != null && _reader != null; } }
        }

        public int VolumePercent
        {
            get { lock (_lock) { return _volumePercent; } }
        }

        public string? LastError
        {
            get { lock (_lock) { return _lastError; } }
        }
        private string? _lastError;

        public bool IsPlaying
        {
            get { lock (_lock) { return _output?.PlaybackState == PlaybackState.Playing; } }
        }

        public bool IsPaused
        {
            get { lock (_lock) { return _output?.PlaybackState == PlaybackState.Paused; } }
        }

        public bool Load(string audioPath, bool deleteOnClose = true)
        {
            lock (_lock)
            {
                CloseLocked();
                _lastError = null;

                if (_disposed || string.IsNullOrWhiteSpace(audioPath) || !File.Exists(audioPath))
                {
                    _lastError = "Audio file not found.";
                    return false;
                }

                _loadedPath = audioPath;
                _deleteOnClose = deleteOnClose;

                AudioFileReader? reader = null;
                WaveOut? output = null;
                try
                {
                    reader = new AudioFileReader(audioPath)
                    {
                        Volume = _volumePercent / 100f
                    };

                    output = new WaveOut
                    {
                        BufferMilliseconds = 80,
                        NumberOfBuffers = 2
                    };
                    output.Init(reader);

                    _reader = reader;
                    _output = output;
                    return true;
                }
                catch (Exception ex)
                {
                    _lastError = ex.Message;
                    ExceptionHandler.LogMessage($"NAudio failed to open '{Path.GetFileName(audioPath)}': {ex.Message}");
                    try { output?.Dispose(); } catch { }
                    try { reader?.Dispose(); } catch { }
                    return false;
                }
            }
        }

        public void PlayFrom(double seconds)
        {
            lock (_lock)
            {
                if (_output == null || _reader == null) return;
                SeekLocked(seconds, clampBeforeEnd: true);
                try
                {
                    _output.Play();
                }
                catch (Exception ex)
                {
                    _lastError = ex.Message;
                    ExceptionHandler.LogMessage($"NAudio PlayFrom failed: {ex.Message}");
                }
            }
        }

        public void PlayOrResume(double fallbackStartSeconds = 0)
        {
            lock (_lock)
            {
                if (_output == null || _reader == null) return;
                if (_output.PlaybackState == PlaybackState.Paused)
                {
                    try { _output.Play(); }
                    catch (Exception ex)
                    {
                        _lastError = ex.Message;
                        ExceptionHandler.LogMessage($"NAudio resume failed: {ex.Message}");
                    }
                }
                else if (_output.PlaybackState != PlaybackState.Playing)
                {
                    SeekLocked(fallbackStartSeconds, clampBeforeEnd: true);
                    try { _output.Play(); }
                    catch (Exception ex)
                    {
                        _lastError = ex.Message;
                        ExceptionHandler.LogMessage($"NAudio play failed: {ex.Message}");
                    }
                }
            }
        }

        public void Pause()
        {
            lock (_lock)
            {
                if (_output?.PlaybackState == PlaybackState.Playing)
                {
                    try { _output.Pause(); } catch { }
                }
            }
        }

        public void Stop()
        {
            lock (_lock)
            {
                if (_output == null || _reader == null) return;
                try { _output.Stop(); } catch { }
                SeekLocked(0, clampBeforeEnd: false);
            }
        }

        public void Seek(double seconds)
        {
            lock (_lock)
            {
                if (_output == null || _reader == null) return;
                SeekLocked(seconds, clampBeforeEnd: false);
            }
        }

        private void SeekLocked(double seconds, bool clampBeforeEnd)
        {
            if (_reader == null) return;
            try
            {
                double total = _reader.TotalTime.TotalSeconds;
                double max = (clampBeforeEnd && total > 0.05) ? total - 0.05 : Math.Max(0, total);
                double clamped = Math.Clamp(seconds, 0, max);
                _reader.CurrentTime = TimeSpan.FromSeconds(clamped);
            }
            catch (Exception ex)
            {
                ExceptionHandler.LogMessage($"NAudio seek failed: {ex.Message}");
            }
        }

        public void SetVolume(int percent)
        {
            lock (_lock)
            {
                _volumePercent = Math.Clamp(percent, 0, 100);
                if (_reader != null)
                {
                    try { _reader.Volume = _volumePercent / 100f; } catch { }
                }
            }
        }

        public double TotalDurationSeconds
        {
            get
            {
                lock (_lock)
                {
                    if (_reader == null) return 0;
                    try { return Math.Max(0, _reader.TotalTime.TotalSeconds); }
                    catch { return 0; }
                }
            }
        }

        public double GetPositionSeconds()
        {
            lock (_lock)
            {
                if (_reader == null) return 0;
                try
                {
                    double pos = _reader.CurrentTime.TotalSeconds;
                    double total = _reader.TotalTime.TotalSeconds;
                    return total > 0 ? Math.Clamp(pos, 0, total) : Math.Max(0, pos);
                }
                catch
                {
                    return 0;
                }
            }
        }

        public string GetMode()
        {
            lock (_lock)
            {
                if (_output == null) return string.Empty;
                return _output.PlaybackState switch
                {
                    PlaybackState.Playing => "playing",
                    PlaybackState.Paused => "paused",
                    PlaybackState.Stopped => "stopped",
                    _ => string.Empty
                };
            }
        }

        public void Close()
        {
            lock (_lock)
            {
                CloseLocked();
            }
        }

        private void CloseLocked()
        {
            if (_output != null)
            {
                try { _output.Stop(); } catch { }
                try { _output.Dispose(); } catch { }
                _output = null;
            }

            if (_reader != null)
            {
                try { _reader.Dispose(); } catch { }
                _reader = null;
            }

            if (!string.IsNullOrEmpty(_loadedPath))
            {
                string old = _loadedPath;
                bool shouldDelete = _deleteOnClose;
                _loadedPath = null;
                _deleteOnClose = true;

                if (shouldDelete)
                {
                    try { if (File.Exists(old)) File.Delete(old); } catch { }
                }
            }
        }

        public void Dispose()
        {
            lock (_lock)
            {
                _disposed = true;
                CloseLocked();
            }
        }
    }
}
