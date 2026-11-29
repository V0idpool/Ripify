#nullable enable

using System;
using System.IO;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using TagLib;

namespace Ripify.Helpers
{
    public sealed class TrackInfo
    {
        public string Title { get; init; } = string.Empty;
        public string Artist { get; init; } = string.Empty;
        public string Album { get; init; } = string.Empty;
        public string CoverUrl { get; init; } = string.Empty;
        public string SourceUrl { get; init; } = string.Empty;
        public int TrackNumber { get; init; }
        public bool IsDirectYouTube =>
            !string.IsNullOrWhiteSpace(SourceUrl) &&
            (SourceUrl.Contains("youtube.com", StringComparison.OrdinalIgnoreCase) ||
             SourceUrl.Contains("youtu.be", StringComparison.OrdinalIgnoreCase));

        public string SearchQuery =>
            !string.IsNullOrWhiteSpace(Artist) ? $"{Artist} - {Title}" : Title;

        public override string ToString() => SearchQuery;
    }

    public static class MetadataHelper
    {
        private static readonly HttpClient Http = CreateClient();

        private static readonly Regex JunkTagRegex = new(
            @"\s*[\(\[]\s*(?:official(?:\s+music|\s+lyric|\s+audio|\s+visualizer|\s+hd|\s+4k)?\s*(?:video|audio|mv|visualizer|clip)?|lyrics?(?:\s+video)?|audio(?:\s+only)?|hd|hq|4k(?:\s+upgrade|\s+remaster)?|explicit|clean|music\s+video|visualizer|full\s+song|high\s+quality)\s*[\)\]]",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private static readonly Regex MultiSpaceRegex = new(@"\s{2,}", RegexOptions.Compiled);

        private static HttpClient CreateClient()
        {
            var client = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
            client.DefaultRequestHeaders.UserAgent.ParseAdd("Ripify/1.0");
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

        public static string BuildSafeFileName(string artist, string title)
        {
            string raw = !string.IsNullOrWhiteSpace(artist) ? $"{artist} - {title}" : title;
            foreach (char c in Path.GetInvalidFileNameChars())
                raw = raw.Replace(c, '_');

            raw = MultiSpaceRegex.Replace(raw, " ").Trim().TrimEnd('.');
            if (raw.Length > 150) raw = raw[..150].TrimEnd(' ', '.');
            return string.IsNullOrWhiteSpace(raw) ? "Unknown Track" : raw;
        }

        public static void AddTagsToFile(
            string filePath,
            string title,
            string artist,
            string album,
            byte[]? albumArtBytes,
            int trackNumber = 0)
        {
            if (!System.IO.File.Exists(filePath)) return;

            TagLib.Id3v2.Tag.DefaultVersion = 3;
            TagLib.Id3v2.Tag.ForceDefaultVersion = true;

            using var file = TagLib.File.Create(filePath);

            if (!string.IsNullOrWhiteSpace(title))
                file.Tag.Title = title.Trim();

            if (!string.IsNullOrWhiteSpace(artist))
            {
                string[] artists = artist.Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries);
                file.Tag.Performers = artists.Length > 0 ? artists : new[] { artist.Trim() };
                file.Tag.AlbumArtists = new[] { artists.Length > 0 ? artists[0] : artist.Trim() };
            }

            if (!string.IsNullOrWhiteSpace(album))
                file.Tag.Album = album.Trim();

            if (trackNumber > 0)
                file.Tag.Track = (uint)trackNumber;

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

            file.Save();
        }

        public static async Task<byte[]?> DownloadImageAsBytesAsync(string imageUrl, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(imageUrl)) return null;
            try
            {
                return await Http.GetByteArrayAsync(imageUrl, ct);
            }
            catch
            {
                return null;
            }
        }
    }
}