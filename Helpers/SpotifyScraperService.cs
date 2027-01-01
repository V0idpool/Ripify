#nullable enable

using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ripify.Helpers
{
    public sealed record SpotifyScrapeProgress(
        string StatusText,
        int Current,
        int Total,
        TimeSpan Elapsed,
        double? FallbackRatio = null,
        string? EstimatedTextOverride = null);

    public sealed record SpotifyScrapeResult(
        string CollectionName,
        List<TrackInfo> Tracks);

    public static class SpotifyScraperService
    {
        public static async Task<SpotifyScrapeResult> ScrapeAsync(
            Control hostControl,
            string type,
            string id,
            Action<SpotifyScrapeProgress>? onProgress = null,
            Action<IReadOnlyList<TrackInfo>>? onBatchReady = null,
            CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();

            var allTracks = new List<TrackInfo>();
            string collectionName = string.Empty;
            int count = 0;

            onProgress?.Invoke(new SpotifyScrapeProgress(
                "Initializing Spotify scraper...", 0, 0, TimeSpan.Zero, EstimatedTextOverride: "Loading page..."));

            var webView = new WebView2
            {
                Size = new Size(1920, 1080),
                Location = new Point(-3000, -3000)
            };

            hostControl.Controls.Add(webView);

            async Task NavigateAndWaitAsync(WebView2 wv, string targetUrl, int settleMs = 3000)
            {
                ct.ThrowIfCancellationRequested();
                var navTcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                void NavHandler(object? _, CoreWebView2NavigationCompletedEventArgs __) => navTcs.TrySetResult(true);

                wv.CoreWebView2.NavigationCompleted += NavHandler;
                try
                {
                    wv.CoreWebView2.Navigate(targetUrl);
                    using var navTimeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
                    navTimeoutCts.CancelAfter(TimeSpan.FromSeconds(30));
                    try
                    {
                        await navTcs.Task.WaitAsync(navTimeoutCts.Token);
                    }
                    catch (OperationCanceledException) when (!ct.IsCancellationRequested)
                    {
                        throw new TimeoutException($"Timed out loading Spotify page: {targetUrl}");
                    }
                }
                finally
                {
                    try { if (!wv.IsDisposed && wv.CoreWebView2 != null) wv.CoreWebView2.NavigationCompleted -= NavHandler; } catch { }
                }

                await Task.Delay(settleMs, ct);
            }

            async Task<JsonDocument> RunScriptUntilDoneAsync(WebView2 wv, string script, Action<JsonElement>? onScriptProgress = null)
            {
                ct.ThrowIfCancellationRequested();
                var msgChannel = Channel.CreateUnbounded<string>();
                void OnWebMessage(object? _, CoreWebView2WebMessageReceivedEventArgs args)
                {
                    try { msgChannel.Writer.TryWrite(args.TryGetWebMessageAsString()); } catch { }
                }

                wv.CoreWebView2.WebMessageReceived += OnWebMessage;
                try
                {
                    await wv.CoreWebView2.ExecuteScriptAsync(script);

                    using var overallCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
                    overallCts.CancelAfter(TimeSpan.FromMinutes(15));

                    while (true)
                    {
                        using var idleCts = CancellationTokenSource.CreateLinkedTokenSource(overallCts.Token);
                        idleCts.CancelAfter(TimeSpan.FromSeconds(45));

                        bool canRead;
                        try
                        {
                            canRead = await msgChannel.Reader.WaitToReadAsync(idleCts.Token);
                        }
                        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
                        {
                            throw new TimeoutException("Spotify scraper timed out waiting for page progress (page may be blocked or require login).");
                        }

                        if (!canRead) break;

                        while (msgChannel.Reader.TryRead(out string? msg))
                        {
                            JsonDocument doc = JsonDocument.Parse(msg);
                            string msgType = doc.RootElement.TryGetProperty("type", out var mt) ? mt.GetString() ?? "" : "";

                            if (msgType == "progress")
                            {
                                onScriptProgress?.Invoke(doc.RootElement);
                                doc.Dispose();
                            }
                            else if (msgType == "done")
                            {
                                return doc;
                            }
                            else
                            {
                                doc.Dispose();
                            }
                        }
                    }

                    throw new Exception("Scraper channel closed before completion.");
                }
                finally
                {
                    try { if (!wv.IsDisposed && wv.CoreWebView2 != null) wv.CoreWebView2.WebMessageReceived -= OnWebMessage; } catch { }
                }
            }

            try
            {
                string userDataDir = AppPaths.WebView2UserDataDir;
                Directory.CreateDirectory(userDataDir);

                using var initCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
                initCts.CancelAfter(TimeSpan.FromSeconds(30));
                var env = await CoreWebView2Environment.CreateAsync(null, userDataDir).WaitAsync(initCts.Token);
                ct.ThrowIfCancellationRequested();
                await webView.EnsureCoreWebView2Async(env).WaitAsync(initCts.Token);
                ct.ThrowIfCancellationRequested();

                Stopwatch scrapeSw = Stopwatch.StartNew();

                if (type == "artist")
                {
                    onProgress?.Invoke(new SpotifyScrapeProgress("Loading artist discography...", 0, 0, scrapeSw.Elapsed));
                    await NavigateAndWaitAsync(webView, $"https://open.spotify.com/artist/{id}/discography/all", 3500);

                    string discographyJs = @"
                (async function() {
                    try {
                        var albumIds = [];
                        var albumCovers = {};
                        var seen = new Set();
                        var tracksMap = new Map();
                        var banners = document.querySelectorAll('#onetrust-banner-sdk, .NavBarFooter');
                        banners.forEach(function(b) { b.remove(); });

                        var headerTitleEl = document.querySelector('[data-testid=""entityTitle""] h1') || document.querySelector('main h1') || document.querySelector('h1');
                        var artistName = headerTitleEl ? headerTitleEl.textContent.trim() : '';
                        
                        var scrollNode = document.querySelector('.main-view-container__scroll-node [data-overlayscrollbars-viewport]')
                                      || document.querySelector('[data-overlayscrollbars-viewport]');

                        function extractDiscImg(img) {
    if (!img) return '';
    var u = img.currentSrc || img.getAttribute('src') || img.src || '';
    if (!u && img.srcset) {
        var pts = img.srcset.split(',').map(function(s) { return s.trim().split(/\s+/)[0]; }).filter(Boolean);
        if (pts.length > 0) u = pts[pts.length - 1];
    }
    return (u && u.indexOf('http') === 0) ? u : '';
}

function findCardCover(anchor) {
    var node = anchor.parentElement;
    for (var depth = 0; depth < 6 && node && node.tagName !== 'MAIN' && node !== document.body; depth++) {
        var imgs = node.querySelectorAll('img[src*=""scdn.co/image/""], img[srcset*=""scdn.co/image/""], img[src*=""spotifycdn.com/image/""]');
        if (imgs.length === 1) {
            var u = extractDiscImg(imgs[0]);
            if (u) return u;
        }
        node = node.parentElement;
    }
    return '';
}

function harvest() {
    document.querySelectorAll('main a[href*=""/album/""]').forEach(function(a) {
        var href = a.getAttribute('href') || '';
        var m = href.match(/\/album\/([A-Za-z0-9]+)/);
        if (!m) return;
        var aid = m[1];
        if (!seen.has(aid)) {
            seen.add(aid);
            albumIds.push(aid);
        }
        if (!albumCovers[aid]) {
            var foundCover = findCardCover(a);
            if (foundCover) albumCovers[aid] = foundCover;
        }
    });

    document.querySelectorAll('div[data-testid=""tracklist-row""]').forEach(function(row) {
        var titleEl = row.querySelector('a[data-testid=""internal-track-link""], div[dir=""auto""]');
        if (!titleEl) return;
        var title = (titleEl.textContent || '').trim();
        if (!title) return;

        var artists = [];
        row.querySelectorAll('a[href^=""/artist/""]').forEach(function(a) {
            var nm = (a.textContent || '').trim();
            if (nm && artists.indexOf(nm) === -1) artists.push(nm);
        });
        var artist = artists.length > 0 ? artists.join(', ') : artistName;
        var imgEl = row.querySelector('img[src*=""scdn.co/image/""], img[src*=""spotifycdn.com/image/""], img');
        var coverUrl = extractDiscImg(imgEl);
        var key = ((artist || 'Unknown') + ' - ' + title).toLowerCase();
        if (!tracksMap.has(key)) {
            tracksMap.set(key, { title: title, artist: artist, album: '', coverUrl: coverUrl });
        }
    });
}

                        if (scrollNode) {
                            scrollNode.scrollTop = 0;
                            await new Promise(r => setTimeout(r, 500));
                            var maxScrollTop = scrollNode.scrollTop;
                            var stagnant = 0;
                            var iters = 0;

                            while (stagnant < 4 && iters < 120) {
                                iters++;
                                harvest();
                                scrollNode.scrollBy({ top: 1400, behavior: 'auto' });
                                await new Promise(r => setTimeout(r, 500));
                                harvest();

                                if (scrollNode.scrollTop > maxScrollTop + 5) {
                                    maxScrollTop = scrollNode.scrollTop;
                                    stagnant = 0;
                                } else {
                                    stagnant++;
                                }
                            }
                            harvest();
                        } else {
                            harvest();
                        }

                        window.chrome.webview.postMessage(JSON.stringify({
                            type: 'done',
                            success: true,
                            artistName: artistName,
                            albumCovers: albumCovers,
                            albumIds: albumIds,
                            inlineTracks: Array.from(tracksMap.values())
                        }));
                    } catch (err) {
                        window.chrome.webview.postMessage(JSON.stringify({ type: 'done', success: false, error: err.message }));
                    }
                })();
            ";


                    string artistName = string.Empty;
                    var albumIds = new List<string>();
                    var albumCovers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    var inlineTracks = new List<TrackInfo>();

                    using (JsonDocument discoDoc = await RunScriptUntilDoneAsync(webView, discographyJs))
                    {
                        if (discoDoc.RootElement.TryGetProperty("success", out var ok) && ok.GetBoolean())
                        {
                            artistName = discoDoc.RootElement.TryGetProperty("artistName", out var an) ? an.GetString() ?? "" : "";
                            if (!string.IsNullOrWhiteSpace(artistName))
                                collectionName = artistName;

                            if (discoDoc.RootElement.TryGetProperty("albumIds", out var aArr) && aArr.ValueKind == JsonValueKind.Array)
                            {
                                foreach (var el in aArr.EnumerateArray())
                                {
                                    string? aid = el.GetString();
                                    if (!string.IsNullOrWhiteSpace(aid)) albumIds.Add(aid);
                                }
                            }

                            if (discoDoc.RootElement.TryGetProperty("albumCovers", out var covObj) && covObj.ValueKind == JsonValueKind.Object)
                            {
                                foreach (var prop in covObj.EnumerateObject())
                                {
                                    string? urlVal = prop.Value.GetString();
                                    if (!string.IsNullOrWhiteSpace(urlVal))
                                        albumCovers[prop.Name] = urlVal;
                                }
                            }

                            if (discoDoc.RootElement.TryGetProperty("inlineTracks", out var tArr) && tArr.ValueKind == JsonValueKind.Array)
                            {
                                foreach (var el in tArr.EnumerateArray())
                                {
                                    string tTitle = el.TryGetProperty("title", out var tp) ? tp.GetString() ?? "" : "";
                                    string tArtist = el.TryGetProperty("artist", out var ap) ? ap.GetString() ?? "" : "";
                                    string tCover = el.TryGetProperty("coverUrl", out var cp) ? cp.GetString() ?? "" : "";
                                    if (!string.IsNullOrWhiteSpace(tTitle))
                                    {
                                        inlineTracks.Add(new TrackInfo
                                        {
                                            Title = tTitle.Trim(),
                                            Artist = string.IsNullOrWhiteSpace(tArtist) ? artistName : tArtist.Trim(),
                                            CoverUrl = MetadataHelper.UpgradeCoverArtUrl(tCover)
                                        });
                                    }
                                }
                            }
                        }
                    }

                    var seenTrackKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                    if (albumIds.Count > 0)
                    {
                        for (int i = 0; i < albumIds.Count; i++)
                        {
                            ct.ThrowIfCancellationRequested();
                            string albumId = albumIds[i];

                            onProgress?.Invoke(new SpotifyScrapeProgress(
                                $"Scanning release {i + 1}/{albumIds.Count} ({count} tracks found)...",
                                i, albumIds.Count, scrapeSw.Elapsed));

                            await NavigateAndWaitAsync(webView, $"https://open.spotify.com/album/{albumId}", 2400);

                            string fallbackCover = albumCovers.TryGetValue(albumId, out string? mappedCover) ? mappedCover : string.Empty;
                            using JsonDocument albumDoc = await RunScriptUntilDoneAsync(webView, BuildTracklistScraperJs("album", artistName, fallbackCover));
                            if (!albumDoc.RootElement.TryGetProperty("success", out var aOk) || !aOk.GetBoolean())
                                continue;

                            string albumPageCover = albumDoc.RootElement.TryGetProperty("pageCover", out var pc) ? pc.GetString() ?? "" : "";
                            if (string.IsNullOrWhiteSpace(albumPageCover))
                                albumPageCover = fallbackCover;
                            if (string.IsNullOrWhiteSpace(albumPageCover))
                                albumPageCover = await MetadataHelper.FetchSpotifyOEmbedCoverAsync("album", albumId, ct);

                            var batch = new List<TrackInfo>();
                            foreach (JsonElement element in albumDoc.RootElement.GetProperty("data").EnumerateArray())
                            {
                                string tTitle = element.TryGetProperty("title", out var tp) ? tp.GetString() ?? "" : "";
                                string tArtist = element.TryGetProperty("artist", out var ap) ? ap.GetString() ?? "" : "";
                                string tAlbum = element.TryGetProperty("album", out var alp) ? alp.GetString() ?? "" : "";
                                string tCover = element.TryGetProperty("coverUrl", out var cp) ? cp.GetString() ?? "" : "";
                                if (string.IsNullOrWhiteSpace(tCover)) tCover = albumPageCover;

                                if (string.IsNullOrWhiteSpace(tTitle)) continue;
                                if (string.IsNullOrWhiteSpace(tArtist)) tArtist = artistName;

                                string dedupeKey = $"{tArtist.Trim()}|{tTitle.Trim()}";
                                if (!seenTrackKeys.Add(dedupeKey)) continue;

                                count++;
                                batch.Add(new TrackInfo
                                {
                                    Title = tTitle.Trim(),
                                    Artist = tArtist.Trim(),
                                    Album = tAlbum.Trim(),
                                    CoverUrl = MetadataHelper.UpgradeCoverArtUrl(tCover),
                                    TrackNumber = count
                                });
                            }

                            if (batch.Count > 0)
                            {
                                allTracks.AddRange(batch);
                                onBatchReady?.Invoke(batch);
                            }
                        }

                        if (count > 0)
                            return new SpotifyScrapeResult(collectionName, allTracks);
                    }
                    else if (inlineTracks.Count > 0)
                    {
                        string artistFallbackCover = inlineTracks.Any(t => string.IsNullOrWhiteSpace(t.CoverUrl))
                            ? await MetadataHelper.FetchSpotifyOEmbedCoverAsync("artist", id, ct)
                            : string.Empty;

                        var batch = new List<TrackInfo>();
                        foreach (var track in inlineTracks)
                        {
                            if (string.IsNullOrWhiteSpace(track.CoverUrl))
                                track.CoverUrl = artistFallbackCover;

                            string dedupeKey = $"{track.Artist}|{track.Title}";
                            if (!seenTrackKeys.Add(dedupeKey)) continue;
                            count++;
                            track.TrackNumber = count;
                            batch.Add(track);
                        }

                        if (batch.Count > 0)
                        {
                            allTracks.AddRange(batch);
                            onBatchReady?.Invoke(batch);
                        }

                        return new SpotifyScrapeResult(collectionName, allTracks);
                    }
                }

                string url = $"https://open.spotify.com/{type}/{id}";
                onProgress?.Invoke(new SpotifyScrapeProgress("Loading Spotify page...", 0, 0, scrapeSw.Elapsed));
                await NavigateAndWaitAsync(webView, url, 3500);

                string landedUrl = webView.CoreWebView2?.Source ?? string.Empty;
                if (landedUrl.Contains("accounts.spotify.com", StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException("Spotify sign-in required. Open the Session tab and click Spotify Account to sign in first.");
                }

                onProgress?.Invoke(new SpotifyScrapeProgress(
                    "Scanning Spotify track list...", 0, 0, scrapeSw.Elapsed, EstimatedTextOverride: "Calculating..."));

                using JsonDocument finalDoc = await RunScriptUntilDoneAsync(
                    webView,
                    BuildTracklistScraperJs(type, string.Empty),
                    root =>
                    {
                        int currentScraped = root.GetProperty("count").GetInt32();
                        int totalExpected = root.TryGetProperty("total", out var tp) ? tp.GetInt32() : 0;
                        double scrollRatio = root.TryGetProperty("scrollRatio", out var sr) ? sr.GetDouble() : 0.0;

                        string labelText = totalExpected > 0
                            ? $"Scanning Spotify ({currentScraped}/{totalExpected} tracks)..."
                            : $"Scanning Spotify ({currentScraped} tracks found)...";

                        onProgress?.Invoke(new SpotifyScrapeProgress(labelText, currentScraped, totalExpected, scrapeSw.Elapsed, scrollRatio));
                    });

                if (finalDoc.RootElement.GetProperty("success").GetBoolean())
                {
                    string fallbackEntityCover = finalDoc.RootElement.TryGetProperty("pageCover", out var fpc) ? fpc.GetString() ?? "" : "";
                    if (string.IsNullOrWhiteSpace(fallbackEntityCover) && !type.Equals("collection", StringComparison.OrdinalIgnoreCase))
                        fallbackEntityCover = await MetadataHelper.FetchSpotifyOEmbedCoverAsync(type, id, ct);

                    if (finalDoc.RootElement.TryGetProperty("collectionName", out var colProp) && colProp.ValueKind == JsonValueKind.String)
                        collectionName = colProp.GetString() ?? string.Empty;
                    if (string.IsNullOrWhiteSpace(collectionName) && type.Equals("collection", StringComparison.OrdinalIgnoreCase))
                        collectionName = "Liked Songs";

                    var batch = new List<TrackInfo>();
                    foreach (JsonElement element in finalDoc.RootElement.GetProperty("data").EnumerateArray())
                    {
                        string tTitle = element.TryGetProperty("title", out var tp) ? tp.GetString() ?? "" : "";
                        string tArtist = element.TryGetProperty("artist", out var ap) ? ap.GetString() ?? "" : "";
                        string tAlbum = element.TryGetProperty("album", out var alp) ? alp.GetString() ?? "" : "";
                        string tCover = element.TryGetProperty("coverUrl", out var cp) ? cp.GetString() ?? "" : "";
                        if (string.IsNullOrWhiteSpace(tCover)) tCover = fallbackEntityCover;

                        if (string.IsNullOrWhiteSpace(tTitle)) continue;

                        count++;
                        batch.Add(new TrackInfo
                        {
                            Title = tTitle.Trim(),
                            Artist = tArtist.Trim(),
                            Album = tAlbum.Trim(),
                            CoverUrl = MetadataHelper.UpgradeCoverArtUrl(tCover),
                            TrackNumber = count
                        });
                    }

                    if (batch.Count > 0)
                    {
                        allTracks.AddRange(batch);
                        onBatchReady?.Invoke(batch);
                    }

                    int diagExpected = finalDoc.RootElement.TryGetProperty("totalExpected", out var de) && de.TryGetInt32(out int dev) ? dev : 0;
                    int diagMaxRow = finalDoc.RootElement.TryGetProperty("maxRowIndex", out var dmr) && dmr.TryGetInt32(out int dmrv) ? dmrv : 0;
                    string diagReason = finalDoc.RootElement.TryGetProperty("stopReason", out var dr) ? dr.GetString() ?? "" : "";
                    int diagScrollTop = finalDoc.RootElement.TryGetProperty("scrollTop", out var dst) && dst.TryGetInt32(out int dstv) ? dstv : 0;
                    int diagScrollHeight = finalDoc.RootElement.TryGetProperty("scrollHeight", out var dsh) && dsh.TryGetInt32(out int dshv) ? dshv : 0;
                    if (!string.IsNullOrEmpty(diagReason))
                    {
                        ExceptionHandler.LogMessage($"Spotify scrape ({type}/{id}): {count} track(s), expected={diagExpected}, maxRow={diagMaxRow}, reason={diagReason}, scroll={diagScrollTop}/{diagScrollHeight}");
                    }
                }
                else
                {
                    string err = finalDoc.RootElement.GetProperty("error").GetString() ?? "Unknown error";
                    throw new Exception($"Scraper Error: {err}");
                }
            }
            finally
            {
                void DisposeWebView()
                {
                    if (!webView.IsDisposed)
                    {
                        if (!hostControl.IsDisposed && hostControl.Controls.Contains(webView))
                            hostControl.Controls.Remove(webView);
                        webView.Dispose();
                    }
                }

                try
                {
                    if (!hostControl.IsDisposed && hostControl.IsHandleCreated && hostControl.InvokeRequired)
                        hostControl.Invoke((Action)DisposeWebView);
                    else
                        DisposeWebView();
                }
                catch { }
            }

            return new SpotifyScrapeResult(collectionName, allTracks);
        }

        private static string BuildTracklistScraperJs(string pageType, string fallbackArtist, string fallbackCover = "")
        {
            string escapedFallbackArtist = JsonSerializer.Serialize(fallbackArtist ?? string.Empty);
            string escapedFallbackCover = JsonSerializer.Serialize(fallbackCover ?? string.Empty);

            return @"
    (async function() {
        try {
            var sleep = function(ms) { return new Promise(function(r) { setTimeout(r, ms); }); };
            var tracksMap = new Map();
            var consecutiveStalls = 0;
            var maxScrollTop = -1;
            var maxRowIndex = 0;
            var iterations = 0;
            var pageType = '" + pageType + @"';
            var fallbackArtist = " + escapedFallbackArtist + @";
            var fallbackCover = " + escapedFallbackCover + @";
            var maxIterations = (pageType === 'collection' || pageType === 'playlist') ? 3000 : 600;
            var stopReason = 'completed';

            function extractImgUrl(el) {
                if (!el) return '';
                var u = el.currentSrc || el.getAttribute('src') || el.src || '';
                if (!u) {
                    var ss = el.getAttribute('srcset') || '';
                    if (ss) {
                        var parts = ss.split(',').map(function(s) { return s.trim().split(/\s+/)[0]; }).filter(Boolean);
                        if (parts.length > 0) u = parts[parts.length - 1];
                    }
                }
                return (u && u.indexOf('http') === 0) ? u : '';
            }

            function resolvePageCover() {
                var og = document.querySelector('meta[property=""og:image""], meta[name=""twitter:image""]');
                if (og) {
                    var ogUrl = (og.getAttribute('content') || '').trim();
                    if (ogUrl.indexOf('scdn.co/image/') !== -1 || ogUrl.indexOf('spotifycdn.com/image/') !== -1) {
                        return ogUrl;
                    }
                }

                var selectors = pageType === 'album'
                    ? [
                        'img[data-testid=""entity-image""]',
                        '[data-testid=""cover-art""] img',
                        '[data-testid=""entity-image""] img',
                        'main img[src*=""ab67616d""]',
                        'main img[srcset*=""ab67616d""]',
                        'main section img[src*=""scdn.co/image/""]',
                        'main section img[src*=""spotifycdn.com/image/""]'
                    ]
                    : [
                        'img[data-testid=""entity-image""]',
                        '[data-testid=""cover-art""] img',
                        '[data-testid=""entity-image""] img',
                        'main img[src*=""scdn.co/image/""]',
                        'main img[srcset*=""scdn.co/image/""]',
                        'main img[src*=""spotifycdn.com/image/""]'
                    ];

                for (var i = 0; i < selectors.length; i++) {
                    var img = document.querySelector(selectors[i]);
                    var url = extractImgUrl(img);
                    if (url) return url;
                }

                return fallbackCover || '';
            }

            function isInsideSidebar(el) {
                return !!(el && el.closest && el.closest('nav, aside, [data-testid=""left-sidebar""], #Desktop_LeftSidebar_Id'));
            }

            function findScrollContainer() {
                var firstRow = document.querySelector('main div[data-testid=""tracklist-row""], div[data-testid=""tracklist-row""]');
                var grid = document.querySelector('main [role=""grid""], [data-testid=""track-list""], [data-testid=""playlist-tracklist""], [role=""grid""]');
                var anchor = (firstRow && !isInsideSidebar(firstRow)) ? firstRow : ((grid && !isInsideSidebar(grid)) ? grid : null);
                var firstOverlayVp = null;

                if (anchor) {
                    var cur = anchor.parentElement;
                    while (cur && cur !== document.body && cur !== document.documentElement) {
                        if (isInsideSidebar(cur)) break;
                        var isOverlay = cur.hasAttribute && cur.hasAttribute('data-overlayscrollbars-viewport');
                        if (isOverlay && !firstOverlayVp) firstOverlayVp = cur;
                        var style = window.getComputedStyle(cur);
                        var scrollable = cur.scrollHeight > cur.clientHeight + 20;
                        if (isOverlay && scrollable) return cur;
                        if ((style.overflowY === 'auto' || style.overflowY === 'scroll') && scrollable) return cur;
                        cur = cur.parentElement;
                    }
                }

                if (firstOverlayVp) return firstOverlayVp;

                var mainVp = document.querySelector('.main-view-container__scroll-node [data-overlayscrollbars-viewport], .main-view-container [data-overlayscrollbars-viewport]');
                if (mainVp && !isInsideSidebar(mainVp)) return mainVp;

                var allVps = Array.from(document.querySelectorAll('[data-overlayscrollbars-viewport]'));
                var best = null;
                var bestH = -1;
                for (var i = 0; i < allVps.length; i++) {
                    var vp = allVps[i];
                    if (isInsideSidebar(vp)) continue;
                    var h = vp.scrollHeight || 0;
                    if (h > bestH) { bestH = h; best = vp; }
                }
                return best || document.querySelector('[data-overlayscrollbars-viewport]');
            }

            function readTotalExpected() {
                if (pageType === 'track') return 1;
                if (pageType !== 'playlist' && pageType !== 'album' && pageType !== 'collection') return 0;

                var best = 0;
                var grids = document.querySelectorAll('[role=""grid""][aria-rowcount]');
                for (var i = 0; i < grids.length; i++) {
                    var g = grids[i];
                    if (isInsideSidebar(g)) continue;
                    var rc = parseInt(g.getAttribute('aria-rowcount'), 10);
                    if (!isNaN(rc) && rc > 1) {
                        best = Math.max(best, rc - 1);
                    }
                }

                var entityTitle = document.querySelector('[data-testid=""entityTitle""]');
                var headerScope = (entityTitle && entityTitle.closest('section'))
                               || document.querySelector('[data-testid=""playlist-page""] section')
                               || document.querySelector('main section')
                               || document.querySelector('main');
                if (headerScope && !isInsideSidebar(headerScope)) {
                    var headerText = (headerScope.innerText || '').slice(0, 1500);
                    var match = headerText.match(/\b(\d{1,3}(?:[,\.\u00A0]\d{3})+|\d+)\s+songs?\b/i);
                    if (match) {
                        var digits = match[1].replace(/[^\d]/g, '');
                        var parsed = parseInt(digits, 10);
                        if (!isNaN(parsed) && parsed > 0) {
                            best = Math.max(best, parsed);
                        }
                    }
                }
                return best;
            }

            var initWaitStart = Date.now();
            while (Date.now() - initWaitStart < 10000) {
                var hasRows = document.querySelector('div[data-testid=""tracklist-row""]');
                var hasTitle = document.querySelector('[data-testid=""entityTitle""] h1, main h1');
                if (hasRows || (pageType === 'track' && hasTitle)) break;
                await sleep(300);
            }

            var banners = document.querySelectorAll('#onetrust-banner-sdk, .NavBarFooter');
            banners.forEach(function(b) { b.remove(); });

            if (pageType === 'artist') {
                var buttons = Array.from(document.querySelectorAll('main button'));
                var seeMore = buttons.find(function(b) {
                    var txt = (b.textContent || '').trim().toLowerCase();
                    return txt === 'see more' || txt === 'show more';
                });
                if (seeMore) {
                    seeMore.click();
                    await sleep(800);
                }
            }

            var headerTitleEl = document.querySelector('[data-testid=""entityTitle""] h1') || document.querySelector('main h1') || document.querySelector('h1');
            var collectionTitle = headerTitleEl ? headerTitleEl.textContent.trim() : '';
            var pageAlbum = (pageType === 'album') ? collectionTitle : '';
            var pageArtist = fallbackArtist;
            if (!pageArtist) {
                if (pageType === 'artist') {
                    pageArtist = collectionTitle;
                } else if (pageType === 'album') {
                    var albumArtists = [];
                    document.querySelectorAll('main a[data-testid=""creator-link""], main a[href^=""/artist/""]').forEach(function(a) {
                        if (!a.closest('div[data-testid=""tracklist-row""]')) {
                            var nm = a.textContent ? a.textContent.trim() : '';
                            if (nm && albumArtists.indexOf(nm) === -1) albumArtists.push(nm);
                        }
                    });
                    pageArtist = albumArtists.join(', ');
                }
            }

            var pageCover = resolvePageCover();
            var totalExpected = readTotalExpected();
            var scrollNode = findScrollContainer();

            if (!scrollNode && pageType !== 'track') {
                window.chrome.webview.postMessage(JSON.stringify({ type: 'done', success: false, error: 'Could not find the main scroll container.' }));
                return;
            }

            function harvestVisibleRows() {
                if (!pageCover) pageCover = resolvePageCover();
                var rows = document.querySelectorAll('div[data-testid=""tracklist-row""]');
                var added = 0;
                rows.forEach(function(row) {
                    if (isInsideSidebar(row)) return;
                    var gridRow = row.closest ? row.closest('[aria-rowindex]') : null;
                    if (gridRow) {
                        var ri = parseInt(gridRow.getAttribute('aria-rowindex'), 10);
                        if (!isNaN(ri) && ri > maxRowIndex) maxRowIndex = ri;
                    }

                    var titleEl = row.querySelector('a[data-testid=""internal-track-link""], div[dir=""auto""]');
                    var artistEls = row.querySelectorAll('a[href^=""/artist/""]');
                    var albumEl = row.querySelector('a[href^=""/album/""]');
                    var imgEl = row.querySelector('img[src*=""i.scdn.co/image/""], img[srcset*=""i.scdn.co/image/""]');

                    if (titleEl) {
                        var title = titleEl.textContent ? titleEl.textContent.trim() : '';
                        var artist = '';
                        if (artistEls.length > 0) {
                            var artists = [];
                            artistEls.forEach(function(a) {
                                var name = a.textContent ? a.textContent.trim() : '';
                                if (name && artists.indexOf(name) === -1) artists.push(name);
                            });
                            artist = artists.join(', ');
                        }
                        if (!artist) artist = pageArtist;

                        var album = albumEl && albumEl.textContent ? albumEl.textContent.trim() : pageAlbum;
                        var coverUrl = extractImgUrl(imgEl) || pageCover;

                        if (title !== '') {
                            var key = ((artist || 'Unknown') + ' - ' + title).toLowerCase();
                            if (!tracksMap.has(key)) {
                                tracksMap.set(key, { title: title, artist: artist, album: album, coverUrl: coverUrl });
                                added++;
                            }
                        }
                    }
                });
                return added;
            }

            function inspectViewportHydration() {
                if (!scrollNode) return { visible: 0, pending: 0 };
                var scrollRect = scrollNode.getBoundingClientRect();
                if (scrollRect.height <= 0) return { visible: 0, pending: 0 };

                var gridRows = document.querySelectorAll('[role=""grid""] [role=""row""][aria-rowindex]');
                var visible = 0;
                var pending = 0;
                for (var i = 0; i < gridRows.length; i++) {
                    var gr = gridRows[i];
                    if (isInsideSidebar(gr)) continue;
                    var rIdx = parseInt(gr.getAttribute('aria-rowindex'), 10);
                    if (isNaN(rIdx) || rIdx <= 1) continue;
                    var rect = gr.getBoundingClientRect();
                    if (rect.height <= 0 || rect.bottom < scrollRect.top || rect.top > scrollRect.bottom) continue;
                    visible++;
                    var inner = gr.querySelector('div[data-testid=""tracklist-row""]');
                    if (!inner) { pending++; continue; }
                    var titleEl = inner.querySelector('a[data-testid=""internal-track-link""], div[dir=""auto""]');
                    var titleTxt = titleEl && titleEl.textContent ? titleEl.textContent.trim() : '';
                    if (!titleTxt) pending++;
                }
                return { visible: visible, pending: pending };
            }

            if (scrollNode) {
                scrollNode.scrollTop = 0;
                scrollNode.dispatchEvent(new Event('scroll', { bubbles: true }));
                await sleep(600);
                maxScrollTop = scrollNode.scrollTop;
                harvestVisibleRows();

                while (iterations < maxIterations) {
                    iterations++;
                    totalExpected = Math.max(totalExpected, readTotalExpected());

                    var maxScroll = Math.max(1, scrollNode.scrollHeight - scrollNode.clientHeight);
                    var scrollRatio = Math.min(1, Math.max(0, scrollNode.scrollTop / maxScroll));
                    var atBottom = scrollNode.scrollTop >= maxScroll - 25;

                    window.chrome.webview.postMessage(JSON.stringify({
                        type: 'progress',
                        count: tracksMap.size,
                        total: totalExpected,
                        scrollRatio: scrollRatio
                    }));

                    if (totalExpected > 0 && tracksMap.size >= totalExpected && atBottom && consecutiveStalls >= 2) {
                        stopReason = 'reached_expected';
                        break;
                    }

                    var beforeCount = tracksMap.size;
                    var beforeScrollHeight = scrollNode.scrollHeight;
                    var beforeMaxRow = maxRowIndex;

                    var viewportH = scrollNode.clientHeight || 800;
                    var step = Math.max(240, Math.min(720, Math.floor(viewportH * 0.65)));
                    var nextTop = Math.min(scrollNode.scrollHeight, scrollNode.scrollTop + step);
                    scrollNode.scrollTop = nextTop;
                    scrollNode.dispatchEvent(new Event('scroll', { bubbles: true }));

                    await sleep(250);
                    harvestVisibleRows();
                    var curMaxScroll = Math.max(1, scrollNode.scrollHeight - scrollNode.clientHeight);
                    var inMiddle = scrollNode.scrollTop > 350 && scrollNode.scrollTop < curMaxScroll - 200;
                    var waitPolls = 0;
                    while (waitPolls < 14) {
                        var vh = inspectViewportHydration();
                        var needsWait = vh.pending > 0 || (inMiddle && vh.visible === 0);
                        if (!needsWait) break;
                        waitPolls++;
                        await sleep(250);
                        harvestVisibleRows();
                        totalExpected = Math.max(totalExpected, readTotalExpected());
                    }

                    totalExpected = Math.max(totalExpected, readTotalExpected());
                    var moved = scrollNode.scrollTop > maxScrollTop + 4;
                    var grew = scrollNode.scrollHeight > beforeScrollHeight + 4;
                    var foundNew = tracksMap.size > beforeCount || maxRowIndex > beforeMaxRow;

                    if (moved) {
                        maxScrollTop = scrollNode.scrollTop;
                    }

                    if (moved || grew || foundNew) {
                        consecutiveStalls = 0;
                    } else {
                        consecutiveStalls++;

                        if (consecutiveStalls === 2 && tracksMap.size < totalExpected) {
                            var alt = findScrollContainer();
                            if (alt && alt !== scrollNode) {
                                scrollNode = alt;
                                maxScrollTop = -1;
                                consecutiveStalls = 0;
                                continue;
                            }
                        }

                        if (pageType !== 'artist' && consecutiveStalls % 2 === 1) {
                            if (scrollNode.scrollTop > 400) {
                                scrollNode.scrollTop = Math.max(0, scrollNode.scrollTop - 350);
                                scrollNode.dispatchEvent(new Event('scroll', { bubbles: true }));
                                await sleep(200);
                            }
                            scrollNode.scrollTop = scrollNode.scrollHeight;
                            scrollNode.dispatchEvent(new Event('scroll', { bubbles: true }));
                            await sleep(700);
                        } else {
                            await sleep(600);
                        }

                        harvestVisibleRows();
                        totalExpected = Math.max(totalExpected, readTotalExpected());
                        if (tracksMap.size > beforeCount || scrollNode.scrollHeight > beforeScrollHeight + 4 || maxRowIndex > beforeMaxRow) {
                            if (scrollNode.scrollTop > maxScrollTop + 4) maxScrollTop = scrollNode.scrollTop;
                            consecutiveStalls = 0;
                            continue;
                        }

                        var stillMissing = totalExpected > 0
                            && tracksMap.size < Math.floor(totalExpected * 0.98)
                            && (maxRowIndex <= 0 || (maxRowIndex - 1) < totalExpected);
                        var maxStalls = stillMissing ? 20 : (pageType === 'collection' ? 10 : 6);

                        if (consecutiveStalls >= maxStalls) {
                            stopReason = stillMissing ? 'stalled_before_expected' : 'stalled_at_bottom';
                            break;
                        }
                    }
                }

                if (iterations >= maxIterations) {
                    stopReason = 'max_iterations';
                }

                harvestVisibleRows();
            }

            if (!pageCover) pageCover = resolvePageCover();
            if (pageCover) {
                tracksMap.forEach(function(v) {
                    if (!v.coverUrl) v.coverUrl = pageCover;
                });
            }

            if (tracksMap.size === 0 && pageType === 'track' && headerTitleEl) {
                var singleTitle = headerTitleEl.textContent ? headerTitleEl.textContent.trim() : '';
                var singleArtists = [];
                document.querySelectorAll('main a[href^=""/artist/""]').forEach(function(a) {
                    var name = a.textContent ? a.textContent.trim() : '';
                    if (name && singleArtists.indexOf(name) === -1) singleArtists.push(name);
                });
                var singleAlbumEl = document.querySelector('main a[href^=""/album/""]');
                var singleAlbum = singleAlbumEl && singleAlbumEl.textContent ? singleAlbumEl.textContent.trim() : '';
                if (singleTitle) {
                    tracksMap.set('single', {
                        title: singleTitle,
                        artist: singleArtists.join(', '),
                        album: singleAlbum,
                        coverUrl: pageCover
                    });
                }
            }

            window.chrome.webview.postMessage(JSON.stringify({
                type: 'done',
                success: true,
                pageCover: pageCover,
                totalExpected: totalExpected,
                maxRowIndex: maxRowIndex,
                stopReason: stopReason,
                scrollTop: scrollNode ? Math.round(scrollNode.scrollTop) : 0,
                scrollHeight: scrollNode ? Math.round(scrollNode.scrollHeight) : 0,
                collectionName: (pageType === 'playlist' || pageType === 'album' || pageType === 'artist' || pageType === 'collection') ? (collectionTitle || (pageType === 'collection' ? 'Liked Songs' : '')) : '',
                data: Array.from(tracksMap.values())
            }));
        } catch (err) {
            window.chrome.webview.postMessage(JSON.stringify({ type: 'done', success: false, error: err.message }));
        }
    })();
";
        }
    }
}

