#nullable enable

using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Ripify.Helpers
{
    public sealed record LyricsResult(
        string? PlainLyrics,
        string? SyncedLyrics,
        bool Instrumental)
    {
        public bool HasAny => !Instrumental && (!string.IsNullOrWhiteSpace(SyncedLyrics) || !string.IsNullOrWhiteSpace(PlainLyrics));
    }

    public static class LyricsHelper
    {
        private static readonly UTF8Encoding Utf8NoBom = new(encoderShouldEmitUTF8Identifier: false);
        private static readonly HttpClient Http = CreateClient();

        private static HttpClient CreateClient()
        {
            var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
            client.DefaultRequestHeaders.UserAgent.ParseAdd("Ripify/2.2 (https://github.com/V0idpool/Ripify)");
            client.DefaultRequestHeaders.Accept.ParseAdd("application/json");
            return client;
        }

        public static async Task<LyricsResult?> FetchAsync(
            TrackInfo track,
            double? durationSeconds = null,
            CancellationToken ct = default)
        {
            string title = (track.Title ?? string.Empty).Trim();
            string artist = (track.Artist ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(artist))
                return null;

            string primaryArtist = artist.Split(new[] { ',', '&', ';' }, StringSplitOptions.RemoveEmptyEntries)[0].Trim();
            if (string.IsNullOrWhiteSpace(primaryArtist))
                primaryArtist = artist;

            var sb = new StringBuilder("https://lrclib.net/api/get?track_name=");
            sb.Append(Uri.EscapeDataString(title));
            sb.Append("&artist_name=");
            sb.Append(Uri.EscapeDataString(primaryArtist));
            if (!string.IsNullOrWhiteSpace(track.Album))
            {
                sb.Append("&album_name=");
                sb.Append(Uri.EscapeDataString(track.Album.Trim()));
            }
            if (durationSeconds is > 1.0)
            {
                sb.Append("&duration=");
                sb.Append((int)Math.Round(durationSeconds.Value));
            }

            LyricsResult? exact = await TryGetSingleAsync(sb.ToString(), ct).ConfigureAwait(false);
            if (exact != null && (exact.HasAny || exact.Instrumental))
                return exact;

            string query = $"{primaryArtist} {MetadataHelper.CleanYouTubeTitle(title)}".Trim();
            string searchUrl = $"https://lrclib.net/api/search?q={Uri.EscapeDataString(query)}";
            return await TrySearchAsync(searchUrl, ct).ConfigureAwait(false);
        }

        private static async Task<LyricsResult?> TryGetSingleAsync(string url, CancellationToken ct)
        {
            try
            {
                using var resp = await Http.GetAsync(url, ct).ConfigureAwait(false);
                if (!resp.IsSuccessStatusCode)
                    return null;

                string json = await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
                using JsonDocument doc = JsonDocument.Parse(json);
                return ParseEntry(doc.RootElement);
            }
            catch (OperationCanceledException) { throw; }
            catch
            {
                return null;
            }
        }

        private static async Task<LyricsResult?> TrySearchAsync(string url, CancellationToken ct)
        {
            try
            {
                using var resp = await Http.GetAsync(url, ct).ConfigureAwait(false);
                if (!resp.IsSuccessStatusCode)
                    return null;

                string json = await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
                using JsonDocument doc = JsonDocument.Parse(json);
                if (doc.RootElement.ValueKind != JsonValueKind.Array)
                    return null;

                LyricsResult? plainFallback = null;
                foreach (JsonElement el in doc.RootElement.EnumerateArray())
                {
                    LyricsResult? parsed = ParseEntry(el);
                    if (parsed == null || parsed.Instrumental) continue;
                    if (!string.IsNullOrWhiteSpace(parsed.SyncedLyrics))
                        return parsed;
                    plainFallback ??= parsed.HasAny ? parsed : null;
                }

                return plainFallback;
            }
            catch (OperationCanceledException) { throw; }
            catch
            {
                return null;
            }
        }

        private static LyricsResult? ParseEntry(JsonElement el)
        {
            if (el.ValueKind != JsonValueKind.Object) return null;

            bool instrumental = el.TryGetProperty("instrumental", out var instProp) && instProp.ValueKind == JsonValueKind.True;
            string? synced = el.TryGetProperty("syncedLyrics", out var syncProp) && syncProp.ValueKind == JsonValueKind.String
                ? syncProp.GetString()?.Trim()
                : null;
            string? plain = el.TryGetProperty("plainLyrics", out var plainProp) && plainProp.ValueKind == JsonValueKind.String
                ? plainProp.GetString()?.Trim()
                : null;

            if (string.IsNullOrWhiteSpace(synced)) synced = null;
            if (string.IsNullOrWhiteSpace(plain)) plain = null;

            return new LyricsResult(plain, synced, instrumental);
        }

        public static async Task SaveLrcFileAsync(string audioFilePath, string syncedLyrics, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(audioFilePath) || string.IsNullOrWhiteSpace(syncedLyrics))
                return;

            string lrcPath = Path.ChangeExtension(audioFilePath, ".lrc");
            string tempPath = $"{lrcPath}.{Guid.NewGuid():N}.tmp";
            try
            {
                await File.WriteAllTextAsync(tempPath, syncedLyrics.Trim() + Environment.NewLine, Utf8NoBom, ct).ConfigureAwait(false);
                File.Move(tempPath, lrcPath, overwrite: true);
            }
            catch
            {
                try { if (File.Exists(tempPath)) File.Delete(tempPath); } catch { }
                throw;
            }
        }
    }
}
