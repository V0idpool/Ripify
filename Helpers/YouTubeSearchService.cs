#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using YoutubeExplode;

namespace Ripify.Helpers
{
    public sealed class YouTubeSearchService : IDisposable
    {
        private readonly object _stateLock = new();
        private readonly SemaphoreSlim _paceLock = new(1, 1);
        private DateTime _lastSearchUtc = DateTime.MinValue;
        private int _ytExplodeZeroStreak;
        private DateTime _ytExplodeCooldownUntilUtc = DateTime.MinValue;
        private int _ytMusicFailStreak;
        private DateTime _ytMusicCooldownUntilUtc = DateTime.MinValue;

        public YoutubeClient Client { get; } = new();

        public static string BuildSimplifiedSearchQuery(TrackInfo track)
        {
            string primaryArtist = (track.Artist ?? string.Empty)
                .Split(new[] { ',', '&', ';' }, StringSplitOptions.RemoveEmptyEntries)
                .FirstOrDefault()?.Trim() ?? string.Empty;

            string cleanTitle = MetadataHelper.CleanYouTubeTitle(track.Title);
            int dashIdx = cleanTitle.IndexOf(" - ", StringComparison.Ordinal);
            if (dashIdx > 2)
                cleanTitle = cleanTitle[..dashIdx].Trim();

            return !string.IsNullOrWhiteSpace(primaryArtist)
                ? $"{primaryArtist} {cleanTitle}".Trim()
                : cleanTitle;
        }

        private bool IsYtMusicInCooldown()
        {
            lock (_stateLock)
            {
                return DateTime.UtcNow < _ytMusicCooldownUntilUtc;
            }
        }

        private static void MergeCandidates(List<YouTubeSearchCandidate> target, Dictionary<string, int> urlIndex, IEnumerable<YouTubeSearchCandidate> incoming)
        {
            foreach (var cand in incoming)
            {
                if (string.IsNullOrWhiteSpace(cand.Url)) continue;
                if (urlIndex.TryGetValue(cand.Url, out int existingIdx))
                {
                    if (cand.IsYouTubeMusic && !target[existingIdx].IsYouTubeMusic)
                        target[existingIdx] = cand;
                    continue;
                }
                urlIndex[cand.Url] = target.Count;
                target.Add(cand);
            }
        }

        private async Task<(List<YouTubeSearchCandidate> Results, string Error)> SearchYouTubeMusicPacedAsync(
            string query,
            int limit,
            AppSettings settings,
            CancellationToken ct,
            Action<string, bool>? onLog)
        {
            await _paceLock.WaitAsync(ct).ConfigureAwait(false);
            try
            {
                TimeSpan sinceLast = DateTime.UtcNow - _lastSearchUtc;
                if (sinceLast.TotalMilliseconds < 450)
                    await Task.Delay(450 - (int)sinceLast.TotalMilliseconds, ct).ConfigureAwait(false);

                var (ytmResults, ytmErr) = await AudioStudioEngine.SearchYouTubeMusicAsync(query, limit, settings, ct).ConfigureAwait(false);
                if (ytmResults.Count > 0)
                {
                    lock (_stateLock) { _ytMusicFailStreak = 0; }
                }
                else if (!string.IsNullOrWhiteSpace(ytmErr) && ytmErr.Contains("HTTP", StringComparison.OrdinalIgnoreCase))
                {
                    RecordYtMusicFailure(onLog);
                }
                return (ytmResults, ytmErr);
            }
            finally
            {
                _lastSearchUtc = DateTime.UtcNow;
                _paceLock.Release();
            }
        }

        public async Task<List<YouTubeSearchCandidate>> SearchOrderedForTrackAsync(
            TrackInfo track,
            AppSettings settings,
            int maxReturn,
            CancellationToken ct,
            Action<string, bool>? onLog = null)
        {
            int fetchLimit = settings.SmartYouTubeMatch ? Math.Max(8, maxReturn + 3) : Math.Max(5, maxReturn);
            string simplified = BuildSimplifiedSearchQuery(track);
            var combined = new List<YouTubeSearchCandidate>();
            var urlIndex = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            List<YouTubeSearchCandidate> RankAndTake()
            {
                if (!settings.SmartYouTubeMatch)
                    return combined.Take(maxReturn).ToList();

                return combined
                    .Select((v, idx) => (Candidate: v, Score: MetadataHelper.ScoreYouTubeCandidate(track, v.Title, v.ChannelName, v.Duration, v.IsYouTubeMusic), Index: idx))
                    .OrderByDescending(x => x.Score)
                    .ThenBy(x => x.Index)
                    .Take(maxReturn)
                    .Select(x => x.Candidate)
                    .ToList();
            }

            int BestScore()
            {
                if (combined.Count == 0) return int.MinValue;
                int best = int.MinValue;
                foreach (var v in combined)
                {
                    int sc = MetadataHelper.ScoreYouTubeCandidate(track, v.Title, v.ChannelName, v.Duration, v.IsYouTubeMusic);
                    if (sc > best) best = sc;
                }
                return best;
            }

            bool triedYtMusic = false;
            if (settings.PreferYouTubeMusic && !IsYtMusicInCooldown())
            {
                triedYtMusic = true;
                string ytmQuery = !string.IsNullOrWhiteSpace(track.Artist)
                    ? $"{track.Artist} {track.Title}".Trim()
                    : (track.Title ?? string.Empty).Trim();

                var (ytmResults, _) = await SearchYouTubeMusicPacedAsync(ytmQuery, fetchLimit, settings, ct, onLog).ConfigureAwait(false);
                MergeCandidates(combined, urlIndex, ytmResults);

                if (combined.Count > 0 && (!settings.SmartYouTubeMatch || BestScore() >= MetadataHelper.StrongMatchScoreThreshold))
                    return RankAndTake();

                if (!string.IsNullOrWhiteSpace(simplified) &&
                    !simplified.Equals(ytmQuery, StringComparison.OrdinalIgnoreCase) &&
                    !IsYtMusicInCooldown())
                {
                    var (ytmSimple, _) = await SearchYouTubeMusicPacedAsync(simplified, fetchLimit, settings, ct, onLog).ConfigureAwait(false);
                    MergeCandidates(combined, urlIndex, ytmSimple);

                    if (combined.Count > 0 && (!settings.SmartYouTubeMatch || BestScore() >= MetadataHelper.StrongMatchScoreThreshold))
                        return RankAndTake();
                }
            }

            var ytResults = await SearchCandidatesAsync(
                track.SearchQuery,
                fetchLimit,
                settings,
                ct,
                simplified,
                onLog,
                skipYouTubeMusic: triedYtMusic).ConfigureAwait(false);

            MergeCandidates(combined, urlIndex, ytResults);
            return RankAndTake();
        }

        public async Task<List<YouTubeSearchCandidate>> SearchCandidatesAsync(
            string query,
            int limit,
            AppSettings settings,
            CancellationToken ct,
            string? simplifiedFallbackQuery = null,
            Action<string, bool>? onLog = null,
            bool skipYouTubeMusic = false)
        {
            await _paceLock.WaitAsync(ct).ConfigureAwait(false);
            try
            {
                TimeSpan sinceLast = DateTime.UtcNow - _lastSearchUtc;
                if (sinceLast.TotalMilliseconds < 450)
                    await Task.Delay(450 - (int)sinceLast.TotalMilliseconds, ct).ConfigureAwait(false);

                var results = new List<YouTubeSearchCandidate>();
                bool skipYtMusic;
                bool skipYtExplode;
                string ytMusicErr = string.Empty;
                string ytExplodeErr = string.Empty;

                lock (_stateLock)
                {
                    DateTime now = DateTime.UtcNow;
                    skipYtMusic = skipYouTubeMusic || !settings.PreferYouTubeMusic || now < _ytMusicCooldownUntilUtc;
                    skipYtExplode = now < _ytExplodeCooldownUntilUtc;
                }

                if (!skipYtMusic)
                {
                    string ytmQuery = query.Replace(" - ", " ").Trim();
                    var (ytmResults, ytmErr) = await AudioStudioEngine.SearchYouTubeMusicAsync(ytmQuery, limit, settings, ct).ConfigureAwait(false);
                    if (ytmResults.Count == 0 &&
                        !string.IsNullOrWhiteSpace(simplifiedFallbackQuery) &&
                        !simplifiedFallbackQuery.Equals(ytmQuery, StringComparison.OrdinalIgnoreCase))
                    {
                        (ytmResults, ytmErr) = await AudioStudioEngine.SearchYouTubeMusicAsync(simplifiedFallbackQuery, limit, settings, ct).ConfigureAwait(false);
                    }

                    if (ytmResults.Count > 0)
                    {
                        lock (_stateLock) { _ytMusicFailStreak = 0; }
                        return ytmResults;
                    }

                    ytMusicErr = ytmErr;
                    if (!string.IsNullOrWhiteSpace(ytmErr) && ytmErr.Contains("HTTP", StringComparison.OrdinalIgnoreCase))
                    {
                        RecordYtMusicFailure(onLog);
                    }
                }

                if (!skipYtExplode)
                {
                    try
                    {
                        await foreach (var v in Client.Search.GetVideosAsync(query, ct).ConfigureAwait(false))
                        {
                            if (string.IsNullOrEmpty(v?.Url)) continue;
                            string thumb = v.Thumbnails.OrderByDescending(t => t.Resolution.Area).FirstOrDefault()?.Url ?? string.Empty;
                            results.Add(new YouTubeSearchCandidate(v.Title, v.Author.ChannelTitle, v.Url, thumb, v.Duration));
                            if (results.Count >= limit) break;
                        }

                        if (results.Count > 0)
                        {
                            lock (_stateLock) { _ytExplodeZeroStreak = 0; }
                            return results;
                        }
                    }
                    catch (OperationCanceledException)
                    {
                        throw;
                    }
                    catch (Exception ex)
                    {
                        ytExplodeErr = ex.Message;
                    }
                }

                var (htmlResults, htmlErr) = await AudioStudioEngine.SearchYouTubeViaWebHtml(query, limit, settings, ct).ConfigureAwait(false);
                if (htmlResults.Count == 0 &&
                    !string.IsNullOrWhiteSpace(simplifiedFallbackQuery) &&
                    !simplifiedFallbackQuery.Equals(query, StringComparison.OrdinalIgnoreCase))
                {
                    (htmlResults, htmlErr) = await AudioStudioEngine.SearchYouTubeViaWebHtml(simplifiedFallbackQuery, limit, settings, ct).ConfigureAwait(false);
                }

                if (htmlResults.Count > 0)
                {
                    RecordYtExplodeFallbackSuccess(skipYtExplode, onLog);
                    return htmlResults;
                }

                var (ytDlpResults, ytDlpErr) = await AudioStudioEngine.SearchYouTubeWithYtDlp(query, limit, settings, ct).ConfigureAwait(false);
                if (ytDlpResults.Count == 0 &&
                    !string.IsNullOrWhiteSpace(simplifiedFallbackQuery) &&
                    !simplifiedFallbackQuery.Equals(query, StringComparison.OrdinalIgnoreCase))
                {
                    (ytDlpResults, ytDlpErr) = await AudioStudioEngine.SearchYouTubeWithYtDlp(simplifiedFallbackQuery, limit, settings, ct).ConfigureAwait(false);
                }

                if (ytDlpResults.Count > 0)
                {
                    RecordYtExplodeFallbackSuccess(skipYtExplode, onLog);
                    return ytDlpResults;
                }

                string diag = string.Join(" | ",
                    new[]
                    {
                        string.IsNullOrWhiteSpace(ytMusicErr) ? null : $"YTMusic: {ytMusicErr}",
                        string.IsNullOrWhiteSpace(ytExplodeErr) ? null : $"YtExplode: {ytExplodeErr}",
                        string.IsNullOrWhiteSpace(htmlErr) ? null : $"WebHTML: {htmlErr}",
                        string.IsNullOrWhiteSpace(ytDlpErr) ? null : $"yt-dlp: {ytDlpErr}"
                    }.Where(s => s != null));

                if (!string.IsNullOrWhiteSpace(diag))
                {
                    ExceptionHandler.LogDownload($"Search failed for '{query}': {diag}");
                    onLog?.Invoke($"Search diagnostic ('{query}'): {diag}", false);
                }

                return results;
            }
            finally
            {
                _lastSearchUtc = DateTime.UtcNow;
                _paceLock.Release();
            }
        }

        private void RecordYtExplodeFallbackSuccess(bool wasAlreadySkipped, Action<string, bool>? onLog)
        {
            if (wasAlreadySkipped) return;

            bool enteredCooldown = false;
            lock (_stateLock)
            {
                _ytExplodeZeroStreak++;
                if (_ytExplodeZeroStreak >= 2)
                {
                    _ytExplodeCooldownUntilUtc = DateTime.UtcNow.AddMinutes(15);
                    enteredCooldown = true;
                }
            }

            if (enteredCooldown)
            {
                onLog?.Invoke("YouTube anonymous search is throttled | switched to web/yt-dlp search for 15 minutes.", true);
            }
        }

        private void RecordYtMusicFailure(Action<string, bool>? onLog)
        {
            bool enteredCooldown = false;
            lock (_stateLock)
            {
                _ytMusicFailStreak++;
                if (_ytMusicFailStreak >= 3)
                {
                    _ytMusicCooldownUntilUtc = DateTime.UtcNow.AddMinutes(10);
                    enteredCooldown = true;
                }
            }

            if (enteredCooldown)
            {
                onLog?.Invoke("YouTube Music search returned repeated errors | falling back to regular YouTube for 10 minutes.", true);
            }
        }

        public void Dispose()
        {
            _paceLock.Dispose();
        }
    }
}
