#nullable enable

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using TagLib;

namespace Ripify.Helpers
{
    public enum TrackDownloadStatus
    {
        Idle = 0,
        Queued = 1,
        Searching = 2,
        Downloading = 3,
        Mastering = 4,
        Done = 5,
        Skipped = 6,
        Failed = 7
    }

    public sealed class TrackInfo
    {
        public string Title { get; set; } = string.Empty;
        public string Artist { get; set; } = string.Empty;
        public string Album { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public string CoverUrl { get; set; } = string.Empty;
        public string SourceUrl { get; set; } = string.Empty;
        public string ResolvedYouTubeUrl { get; set; } = string.Empty;
        public string CoverFilePath { get; set; } = string.Empty;
        public int TrackNumber { get; set; }
        public int DiscNumber { get; set; }
        public int Year { get; set; }
        public double? ChapterStartSeconds { get; set; }
        public double? ChapterEndSeconds { get; set; }

        [JsonIgnore]
        public TrackDownloadStatus Status { get; set; } = TrackDownloadStatus.Idle;

        [JsonIgnore]
        public double ProgressPercent { get; set; }

        [JsonIgnore]
        public string StatusMessage { get; set; } = string.Empty;

        [JsonIgnore]
        public string OutputFilePath { get; set; } = string.Empty;

        public void ResetStatus()
        {
            Status = TrackDownloadStatus.Idle;
            ProgressPercent = 0;
            StatusMessage = string.Empty;
        }

        [JsonIgnore]
        public bool HasChapterRange =>
            ChapterStartSeconds.HasValue &&
            ChapterEndSeconds.HasValue &&
            ChapterEndSeconds.Value > ChapterStartSeconds.Value + 0.2;

        [JsonIgnore]
        public bool IsDirectYouTube =>
            !string.IsNullOrWhiteSpace(SourceUrl) &&
            (SourceUrl.Contains("youtube.com", StringComparison.OrdinalIgnoreCase) ||
             SourceUrl.Contains("youtu.be", StringComparison.OrdinalIgnoreCase));

        [JsonIgnore]
        public string SearchQuery =>
            !string.IsNullOrWhiteSpace(Artist) ? $"{Artist} - {Title}" : Title;

        public override string ToString() => SearchQuery;
    }

    public sealed class LocalAudioTags
    {
        public string Title { get; set; } = string.Empty;
        public string Artist { get; set; } = string.Empty;
        public string Album { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public int TrackNumber { get; set; }
        public int DiscNumber { get; set; }
        public int Year { get; set; }
        public string Lyrics { get; set; } = string.Empty;
        public byte[]? CoverArtBytes { get; set; }
    }

    public static class MetadataHelper
    {
        private const int MaxCoverCacheEntries = 128;
        private const int MaxCachedCoverBytes = 10 * 1024 * 1024;
        private static readonly ConcurrentDictionary<string, byte[]> CoverCache = new(StringComparer.OrdinalIgnoreCase);
        private static readonly HttpClient Http = CreateClient();

        public static void ClearCoverCache() => CoverCache.Clear();

        private static readonly Regex JunkTagRegex = new(
            @"\s*[\(\[]\s*(?:official(?:\s+music|\s+lyric|\s+audio|\s+visualizer|\s+hd|\s+4k)?\s*(?:video|audio|mv|visualizer|clip)?|lyrics?(?:\s+video)?|audio(?:\s+only)?|hd|hq|4k(?:\s+upgrade|\s+remaster)?|explicit|clean|music\s+video|visualizer|full\s+song|high\s+quality)\s*[\)\]]",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private static readonly Regex MultiSpaceRegex = new(@"\s{2,}", RegexOptions.Compiled);

        private static readonly System.Collections.Generic.HashSet<string> ReservedWindowsNames = new(StringComparer.OrdinalIgnoreCase)
        {
            "CON", "PRN", "AUX", "NUL",
            "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9",
            "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9"
        };

        static MetadataHelper()
        {
            TagLib.Id3v2.Tag.DefaultVersion = 3;
            TagLib.Id3v2.Tag.ForceDefaultVersion = true;
        }

        public const int StrongMatchScoreThreshold = 85;

        private static readonly Regex FeatParenRegex = new(
            @"\s*[\(\[]\s*(?:feat\.?|ft\.?|featuring|with)\s+[^\)\]]+[\)\]]",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private static readonly Regex FeatTrailRegex = new(
            @"\s+(?:feat\.?|ft\.?|featuring)\s+.+$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private static readonly Regex EditionSuffixRegex = new(
            @"(?:\s*-\s*|\s*[\(\[]\s*)(?:\d{4}\s+)?(?:remaster(?:ed)?(?:\s+\d{4})?|radio\s+edit|single\s+version|album\s+version|explicit|clean|bonus\s+track|deluxe(?:\s+edition)?|mono|stereo|original\s+mix)(?:\s*[\)\]])?",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private static readonly Regex ArtistSplitRegex = new(
            @"\s*(?:,|&|;|\bx\b|\bfeat\.?\b|\bft\.?\b|\bwith\b)\s*",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private static readonly Regex NonAlphaNumRegex = new(@"[^\p{L}\p{Nd}]+", RegexOptions.Compiled);

        private static readonly (string Name, Regex Pattern, bool CheckChannel)[] PenaltyPatterns =
        {
            ("cover", new Regex(@"\bcover\b", RegexOptions.IgnoreCase | RegexOptions.Compiled), false),
            ("karaoke", new Regex(@"\bkaraoke\b", RegexOptions.IgnoreCase | RegexOptions.Compiled), true),
            ("tribute", new Regex(@"\btribute\b", RegexOptions.IgnoreCase | RegexOptions.Compiled), true),
            ("instrumental", new Regex(@"\binstrumental\b", RegexOptions.IgnoreCase | RegexOptions.Compiled), false),
            ("1 hour", new Regex(@"\b1\s*hour\b", RegexOptions.IgnoreCase | RegexOptions.Compiled), false),
            ("10 hours", new Regex(@"\b10\s*hours?\b", RegexOptions.IgnoreCase | RegexOptions.Compiled), false),
            ("loop", new Regex(@"\bloop(?:ed|s)?\b", RegexOptions.IgnoreCase | RegexOptions.Compiled), false),
            ("slowed", new Regex(@"\bslowed\b", RegexOptions.IgnoreCase | RegexOptions.Compiled), false),
            ("reverb", new Regex(@"\breverb\b", RegexOptions.IgnoreCase | RegexOptions.Compiled), false),
            ("nightcore", new Regex(@"\bnightcore\b", RegexOptions.IgnoreCase | RegexOptions.Compiled), false),
            ("sped up", new Regex(@"\bsped\s*up\b", RegexOptions.IgnoreCase | RegexOptions.Compiled), false),
            ("remix", new Regex(@"\bremix\b", RegexOptions.IgnoreCase | RegexOptions.Compiled), false),
            ("live", new Regex(@"\blive\b", RegexOptions.IgnoreCase | RegexOptions.Compiled), false),
            ("acoustic", new Regex(@"\bacoustic\b", RegexOptions.IgnoreCase | RegexOptions.Compiled), false),
            ("reaction", new Regex(@"\breaction\b", RegexOptions.IgnoreCase | RegexOptions.Compiled), false),
            ("tutorial", new Regex(@"\btutorial\b", RegexOptions.IgnoreCase | RegexOptions.Compiled), false),
            ("piano", new Regex(@"\bpiano\b", RegexOptions.IgnoreCase | RegexOptions.Compiled), false),
            ("guitar lesson", new Regex(@"\bguitar\s+lesson\b", RegexOptions.IgnoreCase | RegexOptions.Compiled), false),
            ("8d", new Regex(@"\b8d\b", RegexOptions.IgnoreCase | RegexOptions.Compiled), false),
            ("mashup", new Regex(@"\bmashup\b", RegexOptions.IgnoreCase | RegexOptions.Compiled), false),
            ("8 bit", new Regex(@"\b8\s*-?\s*bit\b", RegexOptions.IgnoreCase | RegexOptions.Compiled), false),
            ("chopped", new Regex(@"\bchopped\b", RegexOptions.IgnoreCase | RegexOptions.Compiled), false),
            ("screwed", new Regex(@"\bscrewed\b", RegexOptions.IgnoreCase | RegexOptions.Compiled), false),
            ("pitched", new Regex(@"\bpitched\b", RegexOptions.IgnoreCase | RegexOptions.Compiled), false)
        };

        private static HttpClient CreateClient()
        {
            var client = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
            client.DefaultRequestHeaders.UserAgent.ParseAdd(
                "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36");
            return client;
        }

        public static string CleanYouTubeTitle(string rawTitle)
        {
            if (string.IsNullOrWhiteSpace(rawTitle)) return string.Empty;
            string cleaned = JunkTagRegex.Replace(rawTitle, string.Empty);
            cleaned = MultiSpaceRegex.Replace(cleaned, " ").Trim(' ', '-', '|', '•');
            return string.IsNullOrWhiteSpace(cleaned) ? rawTitle.Trim() : cleaned;
        }

        public static TrackInfo FromYouTubeVideo(string rawTitle, string channelName, string url, string? thumbnailUrl, int trackNumber = 0)
        {
            string cleaned = CleanYouTubeTitle(rawTitle);
            string artist = (channelName ?? string.Empty).Trim();

            if (artist.EndsWith(" - Topic", StringComparison.OrdinalIgnoreCase))
                artist = artist[..^8].Trim();
            else if (artist.EndsWith("VEVO", StringComparison.OrdinalIgnoreCase) && artist.Length > 4)
                artist = artist[..^4].Trim();

            string title = cleaned;
            int split = cleaned.IndexOf(" - ", StringComparison.Ordinal);
            if (split > 0 && split < cleaned.Length - 3)
            {
                artist = cleaned[..split].Trim();
                title = cleaned[(split + 3)..].Trim();
            }

            return new TrackInfo
            {
                Title = title,
                Artist = artist,
                Album = string.Empty,
                CoverUrl = thumbnailUrl ?? string.Empty,
                SourceUrl = url,
                TrackNumber = trackNumber
            };
        }

        public static string SanitizeName(string raw, int maxLen = 150, string fallback = "Unknown")
        {
            if (string.IsNullOrWhiteSpace(raw)) return fallback;
            string clean = raw;
            foreach (char c in Path.GetInvalidFileNameChars())
                clean = clean.Replace(c, '_');

            clean = MultiSpaceRegex.Replace(clean, " ").Trim().TrimEnd('.');
            if (clean.Length > maxLen) clean = clean[..maxLen].TrimEnd(' ', '.');
            if (string.IsNullOrWhiteSpace(clean)) return fallback;
            if (ReservedWindowsNames.Contains(clean)) clean = "_" + clean;
            return clean;
        }

        public static string BuildSafeFileName(string artist, string title)
        {
            string raw = !string.IsNullOrWhiteSpace(artist) ? $"{artist} - {title}" : title;
            return SanitizeName(raw, 150, "Unknown Track");
        }

        private static readonly Regex TemplateTokenRegex = new(@"\{(artist|album|track|title|year|disc)\}", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex EmptyParensRegex = new(@"\(\s*\)|\[\s*\]", RegexOptions.Compiled);

        public static bool PatternUsesSubfolders(string? pattern) =>
            !string.IsNullOrWhiteSpace(pattern) && (pattern.Contains('/') || pattern.Contains('\\'));

        public static string BuildFileNameFromPattern(TrackInfo track, string pattern)
        {
            string rel = BuildRelativePathFromPattern(track, pattern);
            string leaf = Path.GetFileName(rel);
            return string.IsNullOrWhiteSpace(leaf) ? "Unknown Track" : leaf;
        }

        public static string BuildRelativePathFromPattern(TrackInfo track, string? pattern)
        {
            string pat = (pattern ?? string.Empty).Trim();
            string num = track.TrackNumber > 0 ? track.TrackNumber.ToString("00") : "00";
            string artist = (track.Artist ?? string.Empty).Trim();
            string title = (track.Title ?? string.Empty).Trim();
            string album = (track.Album ?? string.Empty).Trim();
            string year = track.Year > 0 ? track.Year.ToString() : string.Empty;
            string disc = track.DiscNumber > 0 ? track.DiscNumber.ToString() : string.Empty;

            if (!pat.Contains('{'))
            {
                string raw = pat switch
                {
                    "01 - Artist - Title" => !string.IsNullOrWhiteSpace(artist) ? $"{num} - {artist} - {title}" : $"{num} - {title}",
                    "01 - Title" => $"{num} - {title}",
                    "Title" => title,
                    _ => !string.IsNullOrWhiteSpace(artist) ? $"{artist} - {title}" : title
                };
                return SanitizeName(raw, 150, "Unknown Track");
            }

            string[] rawSegments = pat.Split(new[] { '/', '\\' }, StringSplitOptions.RemoveEmptyEntries);
            var cleanSegments = new List<string>(rawSegments.Length);

            for (int i = 0; i < rawSegments.Length; i++)
            {
                bool isLeaf = i == rawSegments.Length - 1;
                string seg = TemplateTokenRegex.Replace(rawSegments[i], m =>
                {
                    string key = m.Groups[1].Value.ToLowerInvariant();
                    return key switch
                    {
                        "artist" => !string.IsNullOrWhiteSpace(artist) ? artist : (isLeaf ? string.Empty : "Unknown Artist"),
                        "album" => !string.IsNullOrWhiteSpace(album) ? album : (isLeaf ? string.Empty : "Unknown Album"),
                        "track" => num,
                        "title" => title,
                        "year" => year,
                        "disc" => disc,
                        _ => string.Empty
                    };
                });

                seg = EmptyParensRegex.Replace(seg, string.Empty);
                seg = MultiSpaceRegex.Replace(seg, " ").Trim(' ', '-', '.', '_');

                string trimmed = seg.Trim();
                if (trimmed is "" or "." or "..")
                {
                    if (!isLeaf) continue;
                    trimmed = BuildSafeFileName(artist, title);
                }

                string fallback = isLeaf ? "Unknown Track" : "Unknown";
                cleanSegments.Add(SanitizeName(trimmed, isLeaf ? 140 : 80, fallback));
            }

            if (cleanSegments.Count == 0)
                return BuildSafeFileName(artist, title);

            return Path.Combine(cleanSegments.ToArray());
        }

        public static string ResolveSafeOutputPath(string rootFolder, string relativeBase, string extension)
        {
            string fullRoot = Path.GetFullPath(rootFolder).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            string rootPrefix = fullRoot + Path.DirectorySeparatorChar;
            string cleanExt = (extension ?? "mp3").TrimStart('.');
            string candidate = Path.GetFullPath(Path.Combine(fullRoot, $"{relativeBase}.{cleanExt}"));

            if (!candidate.StartsWith(rootPrefix, StringComparison.OrdinalIgnoreCase))
            {
                string safeLeaf = SanitizeName(Path.GetFileName(relativeBase), 140, "Unknown Track");
                candidate = Path.Combine(fullRoot, $"{safeLeaf}.{cleanExt}");
            }

            return candidate;
        }

        public static string GetUniqueRelativeBase(
            string rootFolder,
            string relativeBase,
            string extension,
            HashSet<string>? reservedRelPaths = null,
            object? indexLock = null)
        {
            static string NormKey(string rel) => rel.Replace('\\', '/');

            bool IsTaken(string relCandidate)
            {
                string full = ResolveSafeOutputPath(rootFolder, relCandidate, extension);
                if (System.IO.File.Exists(full)) return true;
                if (reservedRelPaths != null && indexLock != null)
                {
                    lock (indexLock)
                    {
                        if (reservedRelPaths.Contains(NormKey(relCandidate)))
                            return true;
                    }
                }
                return false;
            }

            if (!IsTaken(relativeBase))
                return relativeBase;

            string? subDir = Path.GetDirectoryName(relativeBase);
            string leaf = Path.GetFileName(relativeBase);

            for (int n = 2; n < 10000; n++)
            {
                string numberedLeaf = $"{leaf} ({n})";
                string candidate = string.IsNullOrEmpty(subDir) ? numberedLeaf : Path.Combine(subDir, numberedLeaf);
                if (!IsTaken(candidate))
                    return candidate;
            }

            string fallbackLeaf = $"{leaf} ({Guid.NewGuid().ToString("N")[..6]})";
            return string.IsNullOrEmpty(subDir) ? fallbackLeaf : Path.Combine(subDir, fallbackLeaf);
        }

        public static string? ExportM3u8Playlist(
            string playlistFolder,
            string playlistName,
            IReadOnlyList<(TrackInfo Track, string FilePath)> entries)
        {
            if (string.IsNullOrWhiteSpace(playlistFolder) || entries.Count == 0)
                return null;

            Directory.CreateDirectory(playlistFolder);
            string safeName = SanitizeName(playlistName, 100, "Playlist");
            string m3uPath = Path.Combine(playlistFolder, $"{safeName}.m3u8");
            var sb = new StringBuilder();
            sb.AppendLine("#EXTM3U");

            foreach (var (track, filePath) in entries)
            {
                if (string.IsNullOrWhiteSpace(filePath) || !System.IO.File.Exists(filePath))
                    continue;

                string display = !string.IsNullOrWhiteSpace(track.Artist)
                    ? $"{track.Artist} - {track.Title}"
                    : track.Title;
                display = display.Replace("\r", " ").Replace("\n", " ").Trim();

                string rel = Path.GetRelativePath(playlistFolder, filePath).Replace('\\', '/');
                sb.AppendLine($"#EXTINF:-1,{display}");
                sb.AppendLine(rel);
            }

            string tempPath = $"{m3uPath}.{Guid.NewGuid():N}.tmp";
            try
            {
                System.IO.File.WriteAllText(tempPath, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
                System.IO.File.Move(tempPath, m3uPath, overwrite: true);
                return m3uPath;
            }
            catch (Exception ex)
            {
                ExceptionHandler.LogMessage($"Could not export M3U8 playlist: {ex.Message}");
                try { if (System.IO.File.Exists(tempPath)) System.IO.File.Delete(tempPath); } catch { }
                return null;
            }
        }

        public static string NormalizeForMatch(string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;

            string replaced = input
                .Replace('ø', 'o').Replace('Ø', 'O')
                .Replace("ß", "ss")
                .Replace("æ", "ae").Replace("Æ", "AE")
                .Replace("œ", "oe").Replace("Œ", "OE")
                .Replace("'", string.Empty)
                .Replace("\u2019", string.Empty)
                .Replace("`", string.Empty);

            string decomposed = replaced.Normalize(NormalizationForm.FormKD);
            var sb = new StringBuilder(decomposed.Length);
            foreach (char ch in decomposed)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                    sb.Append(ch);
            }

            string clean = NonAlphaNumRegex.Replace(sb.ToString(), " ").Trim().ToLowerInvariant();
            return clean;
        }

        private static string ExtractCoreTitle(string? rawTitle)
        {
            if (string.IsNullOrWhiteSpace(rawTitle)) return string.Empty;
            string s = JunkTagRegex.Replace(rawTitle, string.Empty);
            s = FeatParenRegex.Replace(s, string.Empty);
            s = FeatTrailRegex.Replace(s, string.Empty);
            s = EditionSuffixRegex.Replace(s, string.Empty);
            string normalized = NormalizeForMatch(s);
            return !string.IsNullOrEmpty(normalized) ? normalized : NormalizeForMatch(rawTitle);
        }

        private static string[] TokenizeNormalized(string normalized) =>
            string.IsNullOrEmpty(normalized)
                ? Array.Empty<string>()
                : normalized.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        private static List<string> SplitNormalizedArtists(string? raw)
        {
            var list = new List<string>();
            if (string.IsNullOrWhiteSpace(raw)) return list;

            foreach (string part in ArtistSplitRegex.Split(raw))
            {
                string norm = NormalizeForMatch(part);
                if (!string.IsNullOrEmpty(norm) && !list.Contains(norm, StringComparer.Ordinal))
                    list.Add(norm);
            }
            return list;
        }

        private static bool ContainsAllTokens(HashSet<string> haystack, string[] needle)
        {
            if (needle.Length == 0 || haystack.Count == 0) return false;
            foreach (string t in needle)
            {
                if (!haystack.Contains(t))
                    return false;
            }
            return true;
        }

        private static bool IsCompactEqual(string a, string b)
        {
            if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b)) return false;
            return a.Replace(" ", string.Empty).Equals(b.Replace(" ", string.Empty), StringComparison.Ordinal);
        }

        public static int ScoreYouTubeCandidate(TrackInfo track, string videoTitle, string channelName, TimeSpan? duration, bool isYouTubeMusic = false)
        {
            string rawReqTitle = track.Title ?? string.Empty;
            string rawReqArtist = track.Artist ?? string.Empty;
            string rawCandTitle = videoTitle ?? string.Empty;
            string rawCandChan = (channelName ?? string.Empty).Trim();

            bool isTopic = rawCandChan.EndsWith(" - Topic", StringComparison.OrdinalIgnoreCase);
            string cleanChanRaw = rawCandChan;
            if (isTopic)
                cleanChanRaw = cleanChanRaw[..^8].Trim();
            else if (cleanChanRaw.EndsWith("VEVO", StringComparison.OrdinalIgnoreCase) && cleanChanRaw.Length > 4)
                cleanChanRaw = cleanChanRaw[..^4].Trim();

            string normChan = NormalizeForMatch(cleanChanRaw);
            string[] chanTokensArr = TokenizeNormalized(normChan);
            var chanTokenSet = new HashSet<string>(chanTokensArr, StringComparer.Ordinal);
            List<string> chanParts = SplitNormalizedArtists(cleanChanRaw);

            string normReqFull = NormalizeForMatch(rawReqTitle);
            string normReqCore = ExtractCoreTitle(rawReqTitle);
            string[] reqTokens = TokenizeNormalized(normReqCore);

            string candLeftNorm = string.Empty;
            string candRightCore = string.Empty;
            if (!isYouTubeMusic)
            {
                string cleanedYt = JunkTagRegex.Replace(rawCandTitle, string.Empty).Trim();
                int dashIdx = cleanedYt.IndexOf(" - ", StringComparison.Ordinal);
                if (dashIdx > 0 && dashIdx < cleanedYt.Length - 3)
                {
                    candLeftNorm = NormalizeForMatch(cleanedYt[..dashIdx]);
                    candRightCore = ExtractCoreTitle(cleanedYt[(dashIdx + 3)..]);
                }
            }

            string normCandFull = NormalizeForMatch(rawCandTitle);
            string normCandCore = ExtractCoreTitle(rawCandTitle);
            var candFullTokenSet = new HashSet<string>(TokenizeNormalized(normCandFull), StringComparer.Ordinal);

            int score = 0;

            List<string> reqArtists = SplitNormalizedArtists(rawReqArtist);
            string normFullReqArtist = NormalizeForMatch(rawReqArtist);
            bool artistMatched = false;
            bool artistInLeft = false;

            if (reqArtists.Count > 0)
            {
                string primary = reqArtists[0];
                string[] primaryTokens = TokenizeNormalized(primary);
                int bestArtist = 0;

                if (normChan == primary ||
                    normChan == normFullReqArtist ||
                    IsCompactEqual(normChan, primary) ||
                    chanParts.Contains(primary, StringComparer.Ordinal))
                {
                    bestArtist = 55;
                }
                else if (ContainsAllTokens(chanTokenSet, primaryTokens))
                {
                    bestArtist = 42;
                }
                else if (primary.Length >= 6 &&
                         (normChan.Contains(primary, StringComparison.Ordinal) ||
                          (normChan.Length >= 6 && primary.Contains(normChan, StringComparison.Ordinal))))
                {
                    bestArtist = 24;
                }
                else if (!string.IsNullOrEmpty(candLeftNorm) &&
                         (candLeftNorm == primary ||
                          IsCompactEqual(candLeftNorm, primary) ||
                          ContainsAllTokens(new HashSet<string>(TokenizeNormalized(candLeftNorm), StringComparer.Ordinal), primaryTokens)))
                {
                    bestArtist = 38;
                    artistInLeft = true;
                }
                else if (ContainsAllTokens(candFullTokenSet, primaryTokens))
                {
                    bestArtist = 30;
                }

                int extraArtistHits = 0;
                for (int i = 1; i < reqArtists.Count; i++)
                {
                    string sec = reqArtists[i];
                    string[] secTokens = TokenizeNormalized(sec);
                    if (secTokens.Length == 0) continue;
                    if (chanParts.Contains(sec, StringComparer.Ordinal) ||
                        ContainsAllTokens(chanTokenSet, secTokens) ||
                        ContainsAllTokens(candFullTokenSet, secTokens))
                    {
                        extraArtistHits++;
                    }
                }

                if (bestArtist > 0)
                {
                    artistMatched = true;
                    score += bestArtist + Math.Min(12, extraArtistHits * 6);
                }
                else if (extraArtistHits > 0)
                {
                    artistMatched = true;
                    score += 22 + Math.Min(8, (extraArtistHits - 1) * 4);
                }
                else
                {
                    score -= 55;
                }
            }
            else
            {
                artistMatched = true;
            }

            bool titleMatched = false;
            if (reqTokens.Length > 0)
            {
                string targetCand = (artistInLeft && !string.IsNullOrEmpty(candRightCore)) ? candRightCore : normCandCore;
                string[] candTokens = TokenizeNormalized(targetCand);

                if (targetCand == normReqCore ||
                    (!string.IsNullOrEmpty(candRightCore) && candRightCore == normReqCore) ||
                    IsCompactEqual(targetCand, normReqCore))
                {
                    score += 60;
                    titleMatched = true;
                    if (!string.IsNullOrEmpty(normReqFull) && normCandFull == normReqFull)
                        score += 4;
                }
                else if (candTokens.Length > 0)
                {
                    var candSet = new HashSet<string>(candTokens, StringComparer.Ordinal);
                    int matched = reqTokens.Count(t => candSet.Contains(t));
                    double recall = (double)matched / reqTokens.Length;

                    var reqSet = new HashSet<string>(reqTokens, StringComparer.Ordinal);
                    int extra = candTokens.Count(t => !reqSet.Contains(t));
                    double precision = (double)matched / candTokens.Length;

                    if (matched == reqTokens.Length)
                    {
                        int tScore = Math.Max(18, 48 - extra * 7);
                        if ($" {targetCand} ".Contains($" {normReqCore} ", StringComparison.Ordinal))
                            tScore += 6;
                        score += tScore;
                        titleMatched = true;
                    }
                    else if (matched > 0)
                    {
                        int tScore = (int)Math.Round(42.0 * recall * (0.6 + 0.4 * precision));
                        if (recall < 0.5)
                            tScore -= 28;
                        else
                            titleMatched = true;
                        score += tScore;
                    }
                    else
                    {
                        score -= 65;
                    }
                }
                else
                {
                    score -= 65;
                }
            }
            else
            {
                titleMatched = true;
            }

            int penaltyTotal = 0;
            foreach (var (_, pattern, checkChannel) in PenaltyPatterns)
            {
                bool inCand = pattern.IsMatch(rawCandTitle) || (checkChannel && pattern.IsMatch(rawCandChan));
                bool inReq = pattern.IsMatch(rawReqTitle);
                if (inCand && !inReq)
                    penaltyTotal += 40;
                else if (inCand && inReq)
                    score += 10;
            }
            score -= Math.Min(100, penaltyTotal);

            if (artistMatched && titleMatched && penaltyTotal == 0)
            {
                string vtLow = rawCandTitle.ToLowerInvariant();
                if (isYouTubeMusic || isTopic)
                    score += 18;
                else if (vtLow.Contains("official audio") || vtLow.Contains("audio only"))
                    score += 14;
                else if (vtLow.Contains("official lyric video"))
                    score += 8;
                else if (vtLow.Contains("official music video") || vtLow.Contains("official video"))
                    score += 4;
            }

            if (duration.HasValue)
            {
                double secs = duration.Value.TotalSeconds;
                string rtLow = rawReqTitle.ToLowerInvariant();
                if (secs < 30) score -= 50;
                else if (secs < 50) score -= 25;
                else if (secs > 900 && !rtLow.Contains("mix") && !rtLow.Contains("extended") && !rtLow.Contains("set")) score -= 45;
                else if (secs >= 90 && secs <= 480) score += 6;
            }

            return score;
        }

        public static LocalAudioTags ReadTagsFromFile(string filePath)
        {
            var result = new LocalAudioTags();
            if (!System.IO.File.Exists(filePath)) return result;

            try
            {
                using var file = TagLib.File.Create(filePath);
                result.Title = file.Tag.Title ?? string.Empty;
                result.Artist = file.Tag.Performers is { Length: > 0 }
                    ? string.Join(", ", file.Tag.Performers)
                    : (file.Tag.FirstAlbumArtist ?? string.Empty);
                result.Album = file.Tag.Album ?? string.Empty;
                result.Genre = file.Tag.FirstGenre ?? string.Empty;
                result.TrackNumber = (int)file.Tag.Track;
                result.DiscNumber = (int)file.Tag.Disc;
                result.Year = (int)file.Tag.Year;
                result.Lyrics = file.Tag.Lyrics ?? string.Empty;

                if (file.Tag.Pictures is { Length: > 0 } && file.Tag.Pictures[0]?.Data?.Data is { Length: > 0 } picData)
                {
                    result.CoverArtBytes = (byte[])picData.Clone();
                }
            }
            catch { }

            if (string.IsNullOrWhiteSpace(result.Title))
                result.Title = Path.GetFileNameWithoutExtension(filePath);

            return result;
        }

        public static void AddTagsToFile(
            string filePath,
            string title,
            string artist,
            string album,
            byte[]? albumArtBytes,
            int trackNumber = 0,
            string genre = "",
            bool clearPicturesIfNull = false,
            int year = 0,
            int discNumber = 0,
            string? lyrics = null)
        {
            if (!System.IO.File.Exists(filePath)) return;

            using var file = TagLib.File.Create(filePath);

            file.Tag.Title = title?.Trim() ?? string.Empty;

            if (!string.IsNullOrWhiteSpace(artist))
            {
                string[] artists = artist.Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries);
                file.Tag.Performers = artists.Length > 0 ? artists : new[] { artist.Trim() };
                file.Tag.AlbumArtists = new[] { artists.Length > 0 ? artists[0] : artist.Trim() };
            }
            else
            {
                file.Tag.Performers = Array.Empty<string>();
                file.Tag.AlbumArtists = Array.Empty<string>();
            }

            file.Tag.Album = album?.Trim() ?? string.Empty;
            file.Tag.Genres = !string.IsNullOrWhiteSpace(genre) ? new[] { genre.Trim() } : Array.Empty<string>();
            file.Tag.Track = trackNumber > 0 ? (uint)trackNumber : 0;
            if (discNumber > 0) file.Tag.Disc = (uint)discNumber;
            if (year > 0) file.Tag.Year = (uint)year;
            if (!string.IsNullOrWhiteSpace(lyrics)) file.Tag.Lyrics = lyrics.Trim();

            if (albumArtBytes is { Length: > 0 })
            {
                bool isPng = albumArtBytes.Length >= 4 &&
                             albumArtBytes[0] == 0x89 &&
                             albumArtBytes[1] == 0x50 &&
                             albumArtBytes[2] == 0x4E &&
                             albumArtBytes[3] == 0x47;

                IPicture pic = new Picture
                {
                    Type = PictureType.FrontCover,
                    Description = "Cover",
                    MimeType = isPng ? "image/png" : "image/jpeg",
                    Data = new ByteVector(albumArtBytes)
                };

                file.Tag.Pictures = new[] { pic };
            }
            else if (clearPicturesIfNull)
            {
                file.Tag.Pictures = Array.Empty<IPicture>();
            }

            file.Save();
        }

        public static string UpgradeCoverArtUrl(string imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl)) return string.Empty;
            string url = imageUrl.Trim();

            if (url.Contains("i.scdn.co/image/", StringComparison.OrdinalIgnoreCase))
            {
                url = Regex.Replace(
                    url,
                    @"ab67616d0000[0-9a-f]{4}(?=[0-9a-f]{24})",
                    "ab67616d0000b273",
                    RegexOptions.IgnoreCase);
                return url;
            }

            if (url.Contains("lh3.googleusercontent.com/", StringComparison.OrdinalIgnoreCase))
            {
                return Regex.Replace(url, @"=w\d+-h\d+[^&\s]*", "=w600-h600-l90-rj", RegexOptions.IgnoreCase);
            }

            if (url.Contains("i.ytimg.com/vi/", StringComparison.OrdinalIgnoreCase))
            {
                return Regex.Replace(url, @"/(?:default|mqdefault|hqdefault|sddefault)\.jpg(\?.*)?$", "/maxresdefault.jpg", RegexOptions.IgnoreCase);
            }

            return url;
        }

        public static async Task<string> FetchSpotifyOEmbedCoverAsync(string type, string id, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(type) || string.IsNullOrWhiteSpace(id))
                return string.Empty;

            string cleanType = type.Trim().ToLowerInvariant();
            string cleanId = id.Trim();

            try
            {
                string targetUrl = $"https://open.spotify.com/{cleanType}/{cleanId}";
                string oembedUrl = $"https://open.spotify.com/oembed?url={Uri.EscapeDataString(targetUrl)}";

                using var resp = await Http.GetAsync(oembedUrl, ct);
                if (resp.IsSuccessStatusCode)
                {
                    string json = await resp.Content.ReadAsStringAsync(ct);
                    using var doc = System.Text.Json.JsonDocument.Parse(json);
                    if (doc.RootElement.TryGetProperty("thumbnail_url", out var thumb) &&
                        thumb.ValueKind == System.Text.Json.JsonValueKind.String)
                    {
                        string found = thumb.GetString() ?? string.Empty;
                        if (!string.IsNullOrWhiteSpace(found))
                            return UpgradeCoverArtUrl(found);
                    }
                }
            }
            catch (OperationCanceledException) { throw; }
            catch { }

            try
            {
                string embedUrl = $"https://open.spotify.com/embed/{cleanType}/{cleanId}";
                using var resp = await Http.GetAsync(embedUrl, ct);
                if (resp.IsSuccessStatusCode)
                {
                    string html = await resp.Content.ReadAsStringAsync(ct);

                    string preferredPrefix = cleanType == "artist" ? "ab676161" : "ab67616d";
                    Match prefMatch = Regex.Match(
                        html,
                        $@"https://i\.scdn\.co/image/{preferredPrefix}[0-9a-fA-F]+",
                        RegexOptions.IgnoreCase);
                    if (prefMatch.Success)
                        return UpgradeCoverArtUrl(prefMatch.Value);

                    Match anyScdn = Regex.Match(
                        html,
                        @"https://(?:i\.scdn\.co/image/|image-cdn-[a-z0-9-]+\.spotifycdn\.com/image/)[A-Za-z0-9_\-]+",
                        RegexOptions.IgnoreCase);
                    if (anyScdn.Success)
                        return UpgradeCoverArtUrl(anyScdn.Value);
                }
            }
            catch (OperationCanceledException) { throw; }
            catch { }

            try
            {
                string pageUrl = $"https://open.spotify.com/{cleanType}/{cleanId}";
                using var resp = await Http.GetAsync(pageUrl, ct);
                if (resp.IsSuccessStatusCode)
                {
                    string html = await resp.Content.ReadAsStringAsync(ct);
                    Match ogMatch = Regex.Match(
                        html,
                        @"<meta\s+(?:property|name)=[""'](?:og:image|twitter:image)[""']\s+content=[""']([^""']+)[""']",
                        RegexOptions.IgnoreCase);
                    if (ogMatch.Success && ogMatch.Groups[1].Value.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                        return UpgradeCoverArtUrl(ogMatch.Groups[1].Value);
                }
            }
            catch (OperationCanceledException) { throw; }
            catch { }

            return string.Empty;
        }

        public static async Task<byte[]?> DownloadImageAsBytes(string imageUrl, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(imageUrl)) return null;

            string upgraded = UpgradeCoverArtUrl(imageUrl);
            string cacheKey = !string.IsNullOrWhiteSpace(upgraded) ? upgraded : imageUrl.Trim();
            if (CoverCache.TryGetValue(cacheKey, out byte[]? cached))
                return cached;

            var candidates = new System.Collections.Generic.List<string>();

            if (!string.IsNullOrWhiteSpace(upgraded))
                candidates.Add(upgraded);

            if (upgraded.EndsWith("/maxresdefault.jpg", StringComparison.OrdinalIgnoreCase))
                candidates.Add(upgraded[..^"maxresdefault.jpg".Length] + "sddefault.jpg");

            if (!upgraded.Equals(imageUrl, StringComparison.OrdinalIgnoreCase))
                candidates.Add(imageUrl);

            foreach (string url in candidates)
            {
                try
                {
                    using var resp = await Http.GetAsync(url, ct);
                    if (resp.IsSuccessStatusCode)
                    {
                        byte[] data = await resp.Content.ReadAsByteArrayAsync(ct);
                        if (data.Length > 512)
                        {
                            if (IsWebPOrAvi(data))
                            {
                                byte[]? converted = await ConvertImageBytesToJpegAsync(data, ct);
                                if (converted is { Length: > 512 })
                                {
                                    StoreCoverInCache(cacheKey, converted);
                                    return converted;
                                }
                            }
                            else
                            {
                                StoreCoverInCache(cacheKey, data);
                                return data;
                            }
                        }
                    }
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch { }
            }

            return null;
        }

        private static void StoreCoverInCache(string key, byte[] bytes)
        {
            if (bytes.Length > MaxCachedCoverBytes) return;
            if (CoverCache.Count >= MaxCoverCacheEntries)
                CoverCache.Clear();
            CoverCache[key] = bytes;
        }

        private static bool IsWebPOrAvi(byte[] data)
        {
            if (data.Length < 12) return false;

            bool isWebP = data[0] == (byte)'R' && data[1] == (byte)'I' && data[2] == (byte)'F' && data[3] == (byte)'F' &&
                          data[8] == (byte)'W' && data[9] == (byte)'E' && data[10] == (byte)'B' && data[11] == (byte)'P';
            if (isWebP) return true;

            bool isIsoBmff = data[4] == (byte)'f' && data[5] == (byte)'t' && data[6] == (byte)'y' && data[7] == (byte)'p';
            return isIsoBmff;
        }

        private static async Task<byte[]?> ConvertImageBytesToJpegAsync(byte[] inputBytes, CancellationToken ct)
        {
            string ffmpegPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ffmpeg.exe");
            if (!System.IO.File.Exists(ffmpegPath))
                return null;

            string tempDir = Path.Combine(Path.GetTempPath(), "RipifyStudio");
            Directory.CreateDirectory(tempDir);
            string id = Guid.NewGuid().ToString("N");
            string inPath = Path.Combine(tempDir, $"cover_{id}.img");
            string outPath = Path.Combine(tempDir, $"cover_{id}.jpg");

            try
            {
                await System.IO.File.WriteAllBytesAsync(inPath, inputBytes, ct);

                ProcessResult res = await ProcessRunner.RunAsync(
                    ffmpegPath,
                    new[] { "-hide_banner", "-loglevel", "error", "-y", "-i", inPath, "-frames:v", "1", "-q:v", "2", outPath },
                    new ProcessRunOptions { Timeout = TimeSpan.FromSeconds(30) },
                    ct).ConfigureAwait(false);

                if (!res.TimedOut && res.ExitCode == 0 && System.IO.File.Exists(outPath))
                {
                    byte[] jpg = await System.IO.File.ReadAllBytesAsync(outPath, ct);
                    if (jpg.Length > 512)
                        return jpg;
                }
            }
            catch (OperationCanceledException) { throw; }
            catch { }
            finally
            {
                try { if (System.IO.File.Exists(inPath)) System.IO.File.Delete(inPath); } catch { }
                try { if (System.IO.File.Exists(outPath)) System.IO.File.Delete(outPath); } catch { }
            }

            return null;
        }
    }
}
