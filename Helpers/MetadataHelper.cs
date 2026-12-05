#nullable enable

using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using TagLib;

namespace Ripify.Helpers
{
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
        public double? ChapterStartSeconds { get; set; }
        public double? ChapterEndSeconds { get; set; }

        public bool HasChapterRange =>
            ChapterStartSeconds.HasValue &&
            ChapterEndSeconds.HasValue &&
            ChapterEndSeconds.Value > ChapterStartSeconds.Value + 0.2;

        public bool IsDirectYouTube =>
            !string.IsNullOrWhiteSpace(SourceUrl) &&
            (SourceUrl.Contains("youtube.com", StringComparison.OrdinalIgnoreCase) ||
             SourceUrl.Contains("youtu.be", StringComparison.OrdinalIgnoreCase));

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
        public byte[]? CoverArtBytes { get; set; }
    }

    public static class MetadataHelper
    {
        private static readonly HttpClient Http = CreateClient();

        private static readonly Regex JunkTagRegex = new(
            @"\s*[\(\[]\s*(?:official(?:\s+music|\s+lyric|\s+audio|\s+visualizer|\s+hd|\s+4k)?\s*(?:video|audio|mv|visualizer|clip)?|lyrics?(?:\s+video)?|audio(?:\s+only)?|hd|hq|4k(?:\s+upgrade|\s+remaster)?|explicit|clean|music\s+video|visualizer|full\s+song|high\s+quality)\s*[\)\]]",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private static readonly Regex MultiSpaceRegex = new(@"\s{2,}", RegexOptions.Compiled);

        private static readonly string[] PenaltyTerms =
        {
            "cover", "karaoke", "instrumental", "1 hour", "10 hours", "loop",
            "slowed", "reverb", "nightcore", "sped up", "remix", "live",
            "acoustic", "reaction", "tutorial", "piano", "guitar lesson", "8d audio", "mashup"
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
            return string.IsNullOrWhiteSpace(clean) ? fallback : clean;
        }

        public static string BuildSafeFileName(string artist, string title)
        {
            string raw = !string.IsNullOrWhiteSpace(artist) ? $"{artist} - {title}" : title;
            return SanitizeName(raw, 150, "Unknown Track");
        }

        public static string BuildFileNameFromPattern(TrackInfo track, string pattern)
        {
            string num = track.TrackNumber > 0 ? track.TrackNumber.ToString("00") : "00";
            string artist = track.Artist.Trim();
            string title = track.Title.Trim();

            string raw = pattern switch
            {
                "01 - Artist - Title" => !string.IsNullOrWhiteSpace(artist) ? $"{num} - {artist} - {title}" : $"{num} - {title}",
                "01 - Title" => $"{num} - {title}",
                "Title" => title,
                _ => !string.IsNullOrWhiteSpace(artist) ? $"{artist} - {title}" : title
            };

            return SanitizeName(raw, 150, "Unknown Track");
        }

        public static int ScoreYouTubeCandidate(TrackInfo track, string videoTitle, string channelName, TimeSpan? duration)
        {
            int score = 0;
            string vTitle = (videoTitle ?? string.Empty).ToLowerInvariant();
            string vChan = (channelName ?? string.Empty).ToLowerInvariant();
            string reqTitle = (track.Title ?? string.Empty).ToLowerInvariant();
            string reqArtist = (track.Artist ?? string.Empty).ToLowerInvariant();
            string primaryArtist = reqArtist.Split(new[] { ',', '&' }, StringSplitOptions.RemoveEmptyEntries)
                .FirstOrDefault()?.Trim() ?? reqArtist;

            if (vChan.EndsWith(" - topic")) score += 45;
            if (vTitle.Contains("official audio")) score += 28;
            else if (vTitle.Contains("official music video") || vTitle.Contains("official video")) score += 12;
            else if (vTitle.Contains("audio")) score += 8;

            if (!string.IsNullOrWhiteSpace(primaryArtist))
            {
                if (vChan.Contains(primaryArtist)) score += 25;
                if (vTitle.Contains(primaryArtist)) score += 15;
            }

            if (!string.IsNullOrWhiteSpace(reqTitle))
            {
                if (vTitle.Contains(reqTitle)) score += 30;
                else
                {
                    string[] words = reqTitle.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    int matched = words.Count(w => w.Length > 2 && vTitle.Contains(w));
                    if (words.Length > 0)
                        score += (int)Math.Round(20.0 * matched / words.Length);
                }
            }

            foreach (string term in PenaltyTerms)
            {
                if (vTitle.Contains(term) && !reqTitle.Contains(term))
                    score -= 35;
            }

            if (duration.HasValue)
            {
                double secs = duration.Value.TotalSeconds;
                if (secs < 45) score -= 40;
                else if (secs > 720 && !reqTitle.Contains("mix") && !reqTitle.Contains("extended")) score -= 45;
                else if (secs >= 90 && secs <= 420) score += 10;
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
            bool clearPicturesIfNull = false)
        {
            if (!System.IO.File.Exists(filePath)) return;

            TagLib.Id3v2.Tag.DefaultVersion = 3;
            TagLib.Id3v2.Tag.ForceDefaultVersion = true;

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
                                    return converted;
                            }
                            else
                            {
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

                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = ffmpegPath,
                    Arguments = $"-hide_banner -loglevel error -y -i \"{inPath}\" -frames:v 1 -q:v 2 \"{outPath}\"",
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using var proc = System.Diagnostics.Process.Start(psi);
                if (proc == null) return null;

                await proc.WaitForExitAsync(ct);

                if (proc.ExitCode == 0 && System.IO.File.Exists(outPath))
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