#nullable enable

using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Ripify.Helpers
{
    public enum InputKind
    {
        Empty,
        SearchQuery,
        YouTubeVideo,
        YouTubePlaylist,
        YouTubeVideoAndPlaylist,
        Spotify,
        UnsupportedUrl,
        InvalidUrl
    }

    public sealed record ParsedInput(
        InputKind Kind,
        string NormalizedUrl,
        string? SpotifyType = null,
        string? SpotifyId = null,
        string? VideoId = null,
        string? PlaylistId = null,
        string? Error = null);

    public static class UrlRouter
    {
        private static readonly HttpClient RedirectHttp = new(new HttpClientHandler { AllowAutoRedirect = true })
        {
            Timeout = TimeSpan.FromSeconds(8)
        };

        private static readonly HashSet<string> SpotifyEntityTypes = new(StringComparer.OrdinalIgnoreCase)
        {
            "track", "album", "playlist", "artist"
        };

        public static bool LooksLikeUrl(string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return false;
            string s = input.Trim();
            return s.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                   s.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
                   s.StartsWith("www.", StringComparison.OrdinalIgnoreCase) ||
                   s.Contains("spotify.com/", StringComparison.OrdinalIgnoreCase) ||
                   s.Contains("spotify.link/", StringComparison.OrdinalIgnoreCase) ||
                   s.Contains("spoti.fi/", StringComparison.OrdinalIgnoreCase) ||
                   s.Contains("youtube.com/", StringComparison.OrdinalIgnoreCase) ||
                   s.Contains("youtu.be/", StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsShortSpotifyUrl(string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return false;
            string s = EnsureScheme(input.Trim());
            if (!Uri.TryCreate(s, UriKind.Absolute, out Uri? uri)) return false;
            string host = uri.Host.ToLowerInvariant();
            return host is "spotify.link" or "www.spotify.link" or "spoti.fi" or "www.spoti.fi";
        }

        public static async Task<string> ResolveShortUrlAsync(string url, CancellationToken ct)
        {
            string normalized = EnsureScheme(url.Trim());
            try
            {
                using var req = new HttpRequestMessage(HttpMethod.Get, normalized);
                using var resp = await RedirectHttp.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
                string? finalUri = resp.RequestMessage?.RequestUri?.AbsoluteUri;
                return !string.IsNullOrWhiteSpace(finalUri) ? finalUri : normalized;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch
            {
                return normalized;
            }
        }

        public static ParsedInput Parse(string? rawInput)
        {
            string input = (rawInput ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(input))
                return new ParsedInput(InputKind.Empty, string.Empty);

            if (!LooksLikeUrl(input))
                return new ParsedInput(InputKind.SearchQuery, input);

            string candidate = EnsureScheme(input);
            if (!Uri.TryCreate(candidate, UriKind.Absolute, out Uri? uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                return new ParsedInput(InputKind.InvalidUrl, input, Error: "The URL is not properly formatted.");
            }

            string host = uri.Host.ToLowerInvariant();
            if (host.StartsWith("www.", StringComparison.Ordinal))
                host = host[4..];
            if (host.StartsWith("m.", StringComparison.Ordinal))
                host = host[2..];

            if (host is "youtube.com" or "music.youtube.com" or "youtu.be")
                return ParseYouTube(uri, host);

            if (host is "spotify.com" or "open.spotify.com" or "play.spotify.com")
                return ParseSpotify(uri);

            if (host is "spotify.link" or "spoti.fi")
                return new ParsedInput(InputKind.InvalidUrl, candidate, Error: "Could not expand this short Spotify link. Open it in a browser and paste the full open.spotify.com URL.");

            return new ParsedInput(InputKind.UnsupportedUrl, candidate, Error: $"Unsupported site ({uri.Host}). Paste a Spotify or YouTube URL, or type a song/artist name to search.");
        }

        private static ParsedInput ParseYouTube(Uri uri, string host)
        {
            var query = ParseQueryString(uri.Query);
            string[] segments = GetPathSegments(uri);

            string? videoId = null;
            query.TryGetValue("list", out string? playlistId);
            if (string.IsNullOrWhiteSpace(playlistId)) playlistId = null;

            if (host == "youtu.be")
            {
                if (segments.Length >= 1 && !string.IsNullOrWhiteSpace(segments[0]))
                    videoId = segments[0];
            }
            else if (segments.Length >= 2 &&
                     (segments[0].Equals("shorts", StringComparison.OrdinalIgnoreCase) ||
                      segments[0].Equals("live", StringComparison.OrdinalIgnoreCase) ||
                      segments[0].Equals("embed", StringComparison.OrdinalIgnoreCase) ||
                      segments[0].Equals("v", StringComparison.OrdinalIgnoreCase)))
            {
                videoId = segments[1];
            }
            else if (query.TryGetValue("v", out string? vParam) && !string.IsNullOrWhiteSpace(vParam))
            {
                videoId = vParam;
            }

            if (!string.IsNullOrWhiteSpace(videoId) && !string.IsNullOrWhiteSpace(playlistId))
            {
                return new ParsedInput(
                    InputKind.YouTubeVideoAndPlaylist,
                    uri.AbsoluteUri,
                    VideoId: videoId,
                    PlaylistId: playlistId);
            }

            if (!string.IsNullOrWhiteSpace(videoId))
            {
                return new ParsedInput(
                    InputKind.YouTubeVideo,
                    $"https://www.youtube.com/watch?v={Uri.EscapeDataString(videoId)}",
                    VideoId: videoId);
            }

            if (!string.IsNullOrWhiteSpace(playlistId))
            {
                return new ParsedInput(
                    InputKind.YouTubePlaylist,
                    $"https://www.youtube.com/playlist?list={Uri.EscapeDataString(playlistId)}",
                    PlaylistId: playlistId);
            }

            return new ParsedInput(InputKind.InvalidUrl, uri.AbsoluteUri, Error: "Could not identify a valid video or playlist ID in the YouTube URL.");
        }

        private static ParsedInput ParseSpotify(Uri uri)
        {
            string[] segments = GetPathSegments(uri);
            int idx = 0;

            if (idx < segments.Length && segments[idx].StartsWith("intl-", StringComparison.OrdinalIgnoreCase))
                idx++;

            if (idx < segments.Length && segments[idx].Equals("embed", StringComparison.OrdinalIgnoreCase))
                idx++;

            if (idx + 1 < segments.Length && segments[idx].Equals("user", StringComparison.OrdinalIgnoreCase))
                idx += 2;

            if (idx + 1 < segments.Length &&
                segments[idx].Equals("collection", StringComparison.OrdinalIgnoreCase) &&
                segments[idx + 1].Equals("tracks", StringComparison.OrdinalIgnoreCase))
            {
                return new ParsedInput(
                    InputKind.Spotify,
                    "https://open.spotify.com/collection/tracks",
                    SpotifyType: "collection",
                    SpotifyId: "tracks");
            }

            if (idx + 1 < segments.Length && SpotifyEntityTypes.Contains(segments[idx]))
            {
                string entityType = segments[idx].ToLowerInvariant();
                string entityId = segments[idx + 1].Trim();
                if (!string.IsNullOrWhiteSpace(entityId))
                {
                    return new ParsedInput(
                        InputKind.Spotify,
                        $"https://open.spotify.com/{entityType}/{Uri.EscapeDataString(entityId)}",
                        SpotifyType: entityType,
                        SpotifyId: entityId);
                }
            }

            return new ParsedInput(InputKind.InvalidUrl, uri.AbsoluteUri, Error: "Invalid Spotify playlist, album, artist, or track URL.");
        }

        private static string EnsureScheme(string input)
        {
            if (input.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                input.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                return input;

            return "https://" + input;
        }

        private static string[] GetPathSegments(Uri uri)
        {
            var list = new List<string>();
            foreach (string raw in uri.Segments)
            {
                string trimmed = raw.Trim('/');
                if (!string.IsNullOrEmpty(trimmed))
                    list.Add(Uri.UnescapeDataString(trimmed));
            }
            return list.ToArray();
        }

        private static Dictionary<string, string> ParseQueryString(string query)
        {
            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrEmpty(query)) return map;

            string trimmed = query.StartsWith('?') ? query[1..] : query;
            foreach (string pair in trimmed.Split('&', StringSplitOptions.RemoveEmptyEntries))
            {
                int eq = pair.IndexOf('=');
                if (eq <= 0) continue;
                string key = Uri.UnescapeDataString(pair[..eq].Replace('+', ' '));
                string val = Uri.UnescapeDataString(pair[(eq + 1)..].Replace('+', ' '));
                map[key] = val;
            }
            return map;
        }
    }
}
