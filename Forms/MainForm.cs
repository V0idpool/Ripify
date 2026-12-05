#nullable enable

using Ripify.GUI;
using Ripify.Helpers;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using System.Windows.Forms;
using YoutubeExplode;
using YoutubeExplode.Search;

namespace Ripify
{
    public partial class MainForm : Form
    {
        public static MainForm Instance { get; private set; } = null!;
        public static readonly object GdiPlusLock = new object();

        private readonly List<TrackInfo> trackQueries = new();
        private readonly List<TrackInfo> failedTrackQueries = new();
        private CancellationTokenSource? cts;
        private RecentFilesManager? recentLinkManager;
        private AppSettings appSettings = new();
        private readonly object _searchStateLock = new();
        private static readonly YoutubeClient SharedYouTube = new();
        private readonly SemaphoreSlim _searchPaceLock = new(1, 1);
        private DateTime _lastSearchUtc = DateTime.MinValue;
        private int _ytExplodeZeroStreak;
        private DateTime _ytExplodeCooldownUntilUtc = DateTime.MinValue;
        public int concurrentDownloads = 1;
        public string downloadsPath = string.Empty;
        public string saveFolder = string.Empty;
        private string _currentCollectionName = string.Empty;
        private string _lastDownloadedFile = string.Empty;
        private string _taskCounterText = "0/0";
        private string _percentText = "0%";
        private readonly StudioAudioPlayer _previewPlayer = new();
        private CancellationTokenSource? _previewCts;
        private TrackInfo? _previewLoadedTrack;
        private bool _previewLoading;
        private bool _syncingVolumes;
        private bool _suppressSelectionEvents;

        [DllImport("user32.dll")]
        private static extern nint SendMessage(nint hWnd, int msg, nint wParam, nint lParam);
        private const int LB_SETSEL = 0x0185;
        private readonly StudioAudioPlayer _studioPlayer = new();
        private string _studioCurrentFile = string.Empty;
        private byte[]? _studioCoverBytes;
        private bool _studioCoverCleared;
        private bool _studioBusy;
        private bool _studioFxPreviewActive;
        private double _studioOrigDuration;
        private double _studioOrigTrimStart;
        private double _studioOrigTrimEnd;

        private readonly string exeFfmpeg = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ffmpeg.exe");
        private readonly string ffmpegFolder = AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\', '/');
        private readonly string exeFfprobe = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ffprobe.exe");
        private readonly string cookiesPath = CookieHelper.CookiesFilePath;
        private static readonly Regex YtDlpPercentRegex = new(@"\[download\]\s+(\d+(?:\.\d+)?)%", RegexOptions.Compiled);

        public MainForm()
        {
            InitializeComponent();
            Instance = this;

            playListURL.Base.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter && fetchBTN.Enabled)
                {
                    e.SuppressKeyPress = true;
                    fetchBTN_Click(fetchBTN, EventArgs.Empty);
                }
            };
        }

        private void MainForm_Load(object? sender, EventArgs e)
        {
            Version? currentVersion = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;
            string versionString = currentVersion != null ? $"{currentVersion.Major}.{currentVersion.Minor}" : "2.0";

            Text = $"Ripify v{versionString}";
            tabQueue.Selected = true;
            ripWindow.VersionText = versionString;
            string ytdlpExePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "yt-dlp.exe");
            string qjscExePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "qjs.exe");

            YtDlpUpdater.CleanupOldBinaries(AppDomain.CurrentDomain.BaseDirectory);
            AudioStudioEngine.CleanupTempPreviews();

            if (!File.Exists(ytdlpExePath))
                SaveFiles.SaveToDisk("Ripify.Executables.yt-dlp.exe", ytdlpExePath);
            if (!File.Exists(qjscExePath))
                SaveFiles.SaveToDisk("Ripify.Executables.qjs.exe", qjscExePath);
            if (!File.Exists(exeFfmpeg))
                SaveFiles.SaveToDisk("Ripify.Executables.ffmpeg.exe", exeFfmpeg);
            if (!File.Exists(exeFfprobe))
                SaveFiles.SaveToDisk("Ripify.Executables.ffprobe.exe", exeFfprobe);

            string userconfigs = AppSettings.GetConfigPath();
            if (!File.Exists(userconfigs))
            {
                MessageBox.Show("UserCFG.ini not found in App Directory, creating default config...", "Ripify", MessageBoxButtons.OK, MessageBoxIcon.Information);
                SaveFiles.SaveToDisk("UserCFG.ini", userconfigs);
            }

            var ini = new IniHandler { Path = userconfigs };
            recentLinkManager = new RecentFilesManager(cmsRecentLinks.BackingMenuItem, link =>
            {
                playListURL.Text = link;
                tabQueue.Selected = true;
            }, ini);

            ReloadUserConfigAndStatus();
            InitializeStudioTab();
            InitializeMiniPlayer();
            UpdateQueueUi();

            tabQueue.Selected = true;
            LogActivity($"Ripify v{versionString} ready ({appSettings.FormatSummary}, cookies: {CookieHelper.GetDisplayLabel(appSettings.CookieSource)}).", RipPalette.TextPrimary);

            if (appSettings.CheckUpdatesOnStart)
            {
                _ = Updates.CheckForUpdates();
            }
        }

        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            try { cts?.Cancel(); } catch { }
            DisposePreviewResources();
            DisposeStudioResources();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.A) && tabQueue.Selected && !IsTextInputFocused())
            {
                if (trackList.Items.Count > 0)
                {
                    SelectAllQueueTracks();
                    return true;
                }
            }

            if (tabStudio.Selected && !_studioBusy && _studioPlayer.IsLoaded && !IsTextInputFocused())
            {
                Keys key = keyData & Keys.KeyCode;
                bool shift = (keyData & Keys.Shift) == Keys.Shift;

                if (key == Keys.Space)
                {
                    btnStudioPlay_Click(btnStudioPlay, EventArgs.Empty);
                    return true;
                }

                if (key == Keys.I && keyData == Keys.I)
                {
                    double pos = _studioPlayer.IsPlaying ? _studioPlayer.GetPositionSeconds() : studioWaveform.PositionSeconds;
                    studioWaveform.TrimStartSeconds = pos;
                    double kept = Math.Max(0, studioWaveform.TrimEndSeconds - studioWaveform.TrimStartSeconds);
                    lblStudioStatus.Text = $"IN marker set to {FormatShortTime(studioWaveform.TrimStartSeconds)} | keeping {FormatShortTime(kept)}";
                    return true;
                }

                if (key == Keys.O && keyData == Keys.O)
                {
                    double pos = _studioPlayer.IsPlaying ? _studioPlayer.GetPositionSeconds() : studioWaveform.PositionSeconds;
                    studioWaveform.TrimEndSeconds = pos;
                    double kept = Math.Max(0, studioWaveform.TrimEndSeconds - studioWaveform.TrimStartSeconds);
                    lblStudioStatus.Text = $"OUT marker set to {FormatShortTime(studioWaveform.TrimEndSeconds)} | keeping {FormatShortTime(kept)}";
                    return true;
                }

                if (key == Keys.Left || key == Keys.Right)
                {
                    double step = shift ? 5.0 : 1.0;
                    double cur = _studioPlayer.IsPlaying ? _studioPlayer.GetPositionSeconds() : studioWaveform.PositionSeconds;
                    double target = Math.Clamp(cur + (key == Keys.Right ? step : -step), 0, studioWaveform.DurationSeconds);
                    studioWaveform.PositionSeconds = target;
                    _studioPlayer.Seek(target);
                    return true;
                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private bool IsTextInputFocused()
        {
            Control? active = ActiveControl;
            while (active is ContainerControl cc && cc.ActiveControl != null)
                active = cc.ActiveControl;
            return active is TextBoxBase;
        }

        private static string FormatShortTime(double sec)
        {
            if (sec < 0) sec = 0;
            TimeSpan ts = TimeSpan.FromSeconds(sec);
            return ts.TotalHours >= 1
                ? $"{(int)ts.TotalHours}:{ts.Minutes:00}:{ts.Seconds:00}"
                : $"{ts.Minutes:00}:{ts.Seconds:00}";
        }

        private void SafeUi(Action action)
        {
            if (IsDisposed || !IsHandleCreated) return;
            if (InvokeRequired) BeginInvoke(action);
            else action();
        }

        private void LogActivity(string message, Color? color = null)
        {
            ExceptionHandler.LogMessage(message);
            SafeUi(() => consoleLog.AppendLog(message, color ?? RipPalette.TextPrimary));
        }

        private void ReloadUserConfigAndStatus()
        {
            appSettings = AppSettings.Load();
            downloadsPath = appSettings.DownloadPath;
            concurrentDownloads = appSettings.MaxDownloads;

            bool hasFile = File.Exists(cookiesPath);
            string src = (appSettings.CookieSource ?? "file").ToLowerInvariant();

            if (CookieHelper.IsBrowserSource(src))
            {
                string label = CookieHelper.GetDisplayLabel(src);
                statusCookies.Text = label;
                statusCookies.DotColor = RipPalette.StatusOk;
                rowCookiesHelper.Subtitle = hasFile
                    ? $"Browser: {label} (with cookies.txt fallback)"
                    : $"Browser: {label} (click to sign in for backup)";
            }
            else if (src == "none")
            {
                statusCookies.Text = "No Cookies";
                statusCookies.DotColor = RipPalette.StatusWarn;
                rowCookiesHelper.Subtitle = "Cookies disabled in Settings";
            }
            else
            {
                statusCookies.Text = hasFile ? "Cookies OK" : "No Cookies";
                statusCookies.DotColor = hasFile ? RipPalette.StatusOk : RipPalette.VinylRedBright;
                rowCookiesHelper.Subtitle = hasFile
                    ? "cookies.txt detected in app folder"
                    : "Missing cookies.txt, click to sign in to YouTube";
            }

            rowOpenDownloads.Subtitle = !string.IsNullOrWhiteSpace(downloadsPath) && Directory.Exists(downloadsPath)
                ? downloadsPath
                : "Not set in Settings yet (prompts on download)";

            _syncingVolumes = true;
            sldStudioVolume.Value = Math.Clamp(appSettings.StudioVolume, 0, 100);
            sldPreviewVolume.Value = Math.Clamp(appSettings.PreviewVolume, 0, 100);
            _syncingVolumes = false;

            _studioPlayer.SetVolume(appSettings.StudioVolume);
            _previewPlayer.SetVolume(appSettings.PreviewVolume);

            UpdateTransportMeta();
        }

        private void UpdateQueueUi()
        {
            SafeUi(() =>
            {
                int totalLoaded = trackQueries.Count;
                int visible = trackList.Items.Count;

                lblEmptyQueue.Visible = totalLoaded == 0;
                if (totalLoaded == 0)
                {
                    lblColTrack.Text = "TRACK";
                }
                else if (visible != totalLoaded)
                {
                    lblColTrack.Text = $"TRACK  •  {visible} OF {totalLoaded}";
                }
                else
                {
                    lblColTrack.Text = totalLoaded == 1 ? "TRACK  •  1 LOADED" : $"TRACK  •  {totalLoaded} LOADED";
                }

                UpdateTransportMeta();
            });
        }

        private void UpdateTransportMeta()
        {
            SafeUi(() =>
            {
                int selected = trackList.SelectedItems.Count;
                string threadLabel = concurrentDownloads == 1 ? "1 thread" : $"{concurrentDownloads} threads";
                lblTransportMeta.Text = $"{selected} selected  •  {_taskCounterText}  •  {_percentText}  •  {appSettings.FormatSummary}  •  {threadLabel}";
            });
        }

        private void RefreshFilteredTrackList()
        {
            string filter = txtQueueFilter.Text.Trim();
            var previouslySelected = new HashSet<TrackInfo>(trackList.SelectedItems.OfType<TrackInfo>());

            _suppressSelectionEvents = true;
            trackList.BeginUpdate();
            try
            {
                trackList.Items.Clear();
                foreach (TrackInfo track in trackQueries)
                {
                    if (string.IsNullOrEmpty(filter) ||
                        track.Title.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                        track.Artist.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                        track.Album.Contains(filter, StringComparison.OrdinalIgnoreCase))
                    {
                        int idx = trackList.Items.Add(track);
                        if (previouslySelected.Contains(track))
                            trackList.SetSelected(idx, true);
                    }
                }
            }
            finally
            {
                trackList.EndUpdate();
                _suppressSelectionEvents = false;
            }

            UpdateQueueUi();
            UpdateMiniPlayerSelection(trackList.SelectedItem as TrackInfo);
        }

        private (string? Type, string? Id) ExtractPlaylistId(string url)
        {
            try
            {
                var uri = new Uri(url);
                var segments = uri.Segments;
                if (segments.Length >= 3)
                {
                    string type = segments[1].Trim('/');
                    string id = segments[2].Trim('/');
                    return (type, id);
                }
            }
            catch { }

            return (null, null);
        }

        private static bool LooksLikeUrl(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return false;
            return input.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                   input.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
                   input.Contains("spotify.com/", StringComparison.OrdinalIgnoreCase) ||
                   input.Contains("youtube.com/", StringComparison.OrdinalIgnoreCase) ||
                   input.Contains("youtu.be/", StringComparison.OrdinalIgnoreCase);
        }

        private bool TrackAlreadyExists(string artist, string title, string outputFolder, string expectedOutPath)
        {
            if (File.Exists(expectedOutPath))
                return true;

            string normArtist = Normalize(artist);
            string normTitle = Normalize(title);
            if (string.IsNullOrWhiteSpace(normTitle) || !Directory.Exists(outputFolder))
                return false;

            string pattern = $"*.{appSettings.FileExtension}";
            foreach (var file in Directory.GetFiles(outputFolder, pattern))
            {
                string normFile = Normalize(Path.GetFileNameWithoutExtension(file));
                if (normFile.Contains(normTitle) &&
                    (string.IsNullOrWhiteSpace(normArtist) || normFile.Contains(normArtist)))
                {
                    return true;
                }
            }

            return false;
        }

        private string Normalize(string input)
        {
            return input
                .ToLowerInvariant()
                .Replace("_", " ")
                .Replace("-", " ")
                .Replace("(", " ")
                .Replace(")", " ")
                .Replace("[", " ")
                .Replace("]", " ")
                .Replace("official video", "")
                .Replace("lyrics", "")
                .Replace("audio", "")
                .Replace("hd", "")
                .Replace("hq", "")
                .Trim();
        }

        private static string BuildSimplifiedSearchQuery(TrackInfo track)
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

        private async Task<List<YouTubeSearchCandidate>> SearchYouTubeCandidates(
             string query,
             int limit,
             CancellationToken ct,
             string? simplifiedFallbackQuery = null)
        {
            await _searchPaceLock.WaitAsync(ct);
            try
            {
                TimeSpan sinceLast = DateTime.UtcNow - _lastSearchUtc;
                if (sinceLast.TotalMilliseconds < 450)
                    await Task.Delay(450 - (int)sinceLast.TotalMilliseconds, ct);

                var results = new List<YouTubeSearchCandidate>();
                bool skipYtExplode;
                string ytExplodeErr = string.Empty;

                lock (_searchStateLock)
                {
                    skipYtExplode = DateTime.UtcNow < _ytExplodeCooldownUntilUtc;
                }

                if (!skipYtExplode)
                {
                    try
                    {
                        await foreach (var v in SharedYouTube.Search.GetVideosAsync(query).Take(limit).WithCancellation(ct))
                        {
                            if (string.IsNullOrEmpty(v?.Url)) continue;
                            string thumb = v.Thumbnails.OrderByDescending(t => t.Resolution.Area).FirstOrDefault()?.Url ?? string.Empty;
                            results.Add(new YouTubeSearchCandidate(v.Title, v.Author.ChannelTitle, v.Url, thumb, v.Duration));
                        }

                        if (results.Count > 0)
                        {
                            lock (_searchStateLock) { _ytExplodeZeroStreak = 0; }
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

                var (htmlResults, htmlErr) = await AudioStudioEngine.SearchYouTubeViaWebHtml(query, limit, appSettings, ct);
                if (htmlResults.Count == 0 &&
                    !string.IsNullOrWhiteSpace(simplifiedFallbackQuery) &&
                    !simplifiedFallbackQuery.Equals(query, StringComparison.OrdinalIgnoreCase))
                {
                    (htmlResults, htmlErr) = await AudioStudioEngine.SearchYouTubeViaWebHtml(simplifiedFallbackQuery, limit, appSettings, ct);
                }

                if (htmlResults.Count > 0)
                {
                    RecordYtExplodeFallbackSuccess(skipYtExplode);
                    return htmlResults;
                }

                var (ytDlpResults, ytDlpErr) = await AudioStudioEngine.SearchYouTubeWithYtDlp(query, limit, appSettings, ct);
                if (ytDlpResults.Count == 0 &&
                    !string.IsNullOrWhiteSpace(simplifiedFallbackQuery) &&
                    !simplifiedFallbackQuery.Equals(query, StringComparison.OrdinalIgnoreCase))
                {
                    (ytDlpResults, ytDlpErr) = await AudioStudioEngine.SearchYouTubeWithYtDlp(simplifiedFallbackQuery, limit, appSettings, ct);
                }

                if (ytDlpResults.Count > 0)
                {
                    RecordYtExplodeFallbackSuccess(skipYtExplode);
                    return ytDlpResults;
                }

                string diag = string.Join(" | ",
                    new[]
                    {
                        string.IsNullOrWhiteSpace(ytExplodeErr) ? null : $"YtExplode: {ytExplodeErr}",
                        string.IsNullOrWhiteSpace(htmlErr) ? null : $"WebHTML: {htmlErr}",
                        string.IsNullOrWhiteSpace(ytDlpErr) ? null : $"yt-dlp: {ytDlpErr}"
                    }.Where(s => s != null));

                if (!string.IsNullOrWhiteSpace(diag))
                {
                    ExceptionHandler.LogDownload($"Search failed for '{query}': {diag}");
                    LogActivity($"Search diagnostic ('{query}'): {diag}", RipPalette.TextMuted);
                }

                return results;
            }
            finally
            {
                _lastSearchUtc = DateTime.UtcNow;
                _searchPaceLock.Release();
            }
        }

        private void RecordYtExplodeFallbackSuccess(bool wasAlreadySkipped)
        {
            if (wasAlreadySkipped) return;

            bool enteredCooldown = false;
            lock (_searchStateLock)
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
                LogActivity("YouTube anonymous search is throttled | switched to web/yt-dlp search for 15 minutes.", RipPalette.StatusWarn);
            }
        }

        private async Task<(bool Success, string Error, string OutputFilePath)> DownloadAudioFromYoutube(
             string videoUrl,
             string outputFolder,
             TrackInfo track,
             CancellationToken token,
             Action<double>? onTrackPercent = null,
             bool allowAutoUpdateRetry = true,
             bool forceCookieFileFallback = false,
             bool bypassCookies = false,
             string? customBaseNameOverride = null)
        {
            string ytDlpPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "yt-dlp.exe");

            string ext = appSettings.FileExtension;
            string qualityArg = appSettings.IsLossless ? "--audio-quality 0" : $"--audio-quality {appSettings.AudioBitrate}";
            string cookieArgs = bypassCookies
                ? string.Empty
                : CookieHelper.BuildYtDlpCookieArgs(appSettings, forceCookieFileFallback);
            string jsArgs = AudioStudioEngine.BuildJsRuntimeArgs();

            string cleanBaseName = !string.IsNullOrWhiteSpace(customBaseNameOverride)
                ? customBaseNameOverride
                : MetadataHelper.BuildFileNameFromPattern(track, appSettings.FileNamePattern);
            string expectedOutPath = Path.Combine(outputFolder, $"{cleanBaseName}.{ext}");
            string escapedTemplateBase = cleanBaseName.Replace("%", "%%");
            string outputTemplate = Path.Combine(outputFolder, $"{escapedTemplateBase}.%(ext)s");

            DateTime attemptStartedUtc = DateTime.UtcNow;

            var psi = new ProcessStartInfo
            {
                FileName = ytDlpPath,
                Arguments = $"--extract-audio --audio-format {ext} {qualityArg} " +
                    $"{jsArgs}" +
                    $"{cookieArgs}" +
                    $"--ffmpeg-location \"{ffmpegFolder}\" " +
                    $"-f \"ba/bestaudio/b/best\" " +
                    $"--newline --progress " +
                    $"--min-sleep-interval 5 --max-sleep-interval 12 " +
                    $"--no-check-certificate " +
                    $"-o \"{outputTemplate}\" \"{videoUrl}\"",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using var process = new Process { StartInfo = psi };

            StringBuilder stderr = new();
            StringBuilder stdout = new();
            process.OutputDataReceived += (_, e) =>
            {
                if (e.Data == null) return;
                stdout.AppendLine(e.Data);

                if (onTrackPercent != null)
                {
                    Match m = YtDlpPercentRegex.Match(e.Data);
                    if (m.Success && double.TryParse(m.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out double pct))
                    {
                        onTrackPercent(Math.Clamp(pct, 0.0, 100.0));
                    }
                }
            };
            process.ErrorDataReceived += (_, e) => { if (e.Data != null) stderr.AppendLine(e.Data); };

            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();

            using var registration = token.Register(() =>
            {
                Task.Run(() =>
                {
                    try { if (!process.HasExited) process.Kill(true); } catch { }
                });
            });

            try
            {
                await process.WaitForExitAsync(token);
            }
            catch (OperationCanceledException)
            {
                return (false, "Cancelled", expectedOutPath);
            }

            if (process.ExitCode != 0)
            {
                string errText = stderr.ToString().Trim();
                string[] errLines = errText.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                string lastLine = errLines.LastOrDefault(l => l.StartsWith("ERROR:", StringComparison.OrdinalIgnoreCase))
                                  ?? errLines.LastOrDefault()
                                  ?? $"Exit code {process.ExitCode}";

                if (!token.IsCancellationRequested)
                {
                    ExceptionHandler.LogDownload($"yt-dlp failed with exit code {process.ExitCode}: {errText} | Output: {stdout}");

                    if (!bypassCookies && !forceCookieFileFallback &&
                        CookieHelper.IsBrowserSource(appSettings.CookieSource) &&
                        CookieHelper.IsBrowserCookieFailure(errText))
                    {
                        if (File.Exists(cookiesPath))
                        {
                            LogActivity($"Browser cookie read failed ({CookieHelper.GetDisplayLabel(appSettings.CookieSource)}), falling back to cookies.txt...", RipPalette.StatusWarn);
                            onTrackPercent?.Invoke(0.0);
                            return await DownloadAudioFromYoutube(
                                videoUrl, outputFolder, track, token, onTrackPercent,
                                allowAutoUpdateRetry: allowAutoUpdateRetry,
                                forceCookieFileFallback: true,
                                bypassCookies: false,
                                customBaseNameOverride: customBaseNameOverride);
                        }
                    }

                    if (!bypassCookies && !string.IsNullOrEmpty(cookieArgs) &&
                        AudioStudioEngine.ShouldRetryWithoutCookies(errText))
                    {
                        LogActivity($"Cookies hit YouTube format/SABR block for '{track.Title}', retrying without cookies...", RipPalette.StatusWarn);
                        onTrackPercent?.Invoke(0.0);
                        return await DownloadAudioFromYoutube(
                            videoUrl, outputFolder, track, token, onTrackPercent,
                            allowAutoUpdateRetry: allowAutoUpdateRetry,
                            forceCookieFileFallback: forceCookieFileFallback,
                            bypassCookies: true,
                            customBaseNameOverride: customBaseNameOverride);
                    }

                    if (allowAutoUpdateRetry)
                    {
                        var update = await YtDlpUpdater.CheckAndUpdate(
                            ytDlpPath,
                            forceCheck: false,
                            attemptStartedUtc: attemptStartedUtc,
                            onStatus: msg =>
                            {
                                SafeUi(() => progressLbl.Text = msg);
                                LogActivity(msg, RipPalette.StatusWarn);
                            },
                            ct: token);

                        if (update.Updated)
                            LogActivity(update.Message, RipPalette.StatusOk);

                        if (update.ShouldRetry)
                        {
                            onTrackPercent?.Invoke(0.0);
                            return await DownloadAudioFromYoutube(
                                videoUrl, outputFolder, track, token, onTrackPercent,
                                allowAutoUpdateRetry: false,
                                forceCookieFileFallback: forceCookieFileFallback,
                                bypassCookies: bypassCookies,
                                customBaseNameOverride: customBaseNameOverride);
                        }
                    }
                }

                return (false, lastLine, expectedOutPath);
            }

            onTrackPercent?.Invoke(100.0);
            return (true, string.Empty, expectedOutPath);
        }

        private void UpdateFetchStatus(ProgressForm form, int current, int total, TimeSpan elapsed, double? fallbackRatio = null)
        {
            if (total > 0)
            {
                int percentage = Math.Clamp((int)Math.Round((double)current / total * 100.0), 0, 100);
                form.UpdateProgress(percentage);

                if (current >= total)
                {
                    form.UpdateEstimatedTime(TimeSpan.Zero);
                }
                else if (current > 0 && elapsed.TotalMilliseconds > 50)
                {
                    double msPerTrack = elapsed.TotalMilliseconds / current;
                    double remainingMs = msPerTrack * (total - current);
                    form.UpdateEstimatedTime(TimeSpan.FromMilliseconds(remainingMs));
                }
                else
                {
                    form.UpdateEstimatedTimeText("Calculating...");
                }
                return;
            }

            if (fallbackRatio is > 0.02 and < 1.0)
            {
                int pct = Math.Clamp((int)Math.Round(fallbackRatio.Value * 100.0), 1, 99);
                form.UpdateProgress(pct);
                double remainingMs = (elapsed.TotalMilliseconds / fallbackRatio.Value) * (1.0 - fallbackRatio.Value);
                form.UpdateEstimatedTime(TimeSpan.FromMilliseconds(remainingMs));
                return;
            }

            int estimatedPct = Math.Clamp((int)Math.Round(95.0 * (1.0 - Math.Exp(-current / 35.0))), 5, 95);
            form.UpdateProgress(estimatedPct);
            form.UpdateEstimatedTimeText($"Scanning... ({current} found • {elapsed:mm\\:ss})");
        }

        private async void fetchBTN_Click(object? sender, EventArgs e)
        {
            string input = playListURL.Text.Trim();
            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show("Paste a Spotify/YouTube URL or type a song/artist name to search.", "Ripify", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            StopPreviewPlayback(resetUi: true);

            fetchBTN.Enabled = false;
            txtQueueFilter.Text = string.Empty;
            trackList.Items.Clear();
            trackQueries.Clear();
            _currentCollectionName = string.Empty;
            _taskCounterText = "0/0";
            _percentText = "0%";
            progressBar1.Value = 0;
            progressLbl.Text = "Fetching metadata...";
            UpdateQueueUi();

            var youtube = new YoutubeClient();
            int currentCount = 0;
            var progressForm = new ProgressForm();
            progressForm.Show(this);

            if (!LooksLikeUrl(input))
            {
                Stopwatch swSearch = Stopwatch.StartNew();
                LogActivity($"Searching YouTube: {input}", RipPalette.TextPrimary);

                try
                {
                    const int maxResults = 15;
                    SafeUi(() => progressLbl.Text = $"Searching YouTube for \"{input}\"...");
                    progressForm.UpdateStatusText($"Searching YouTube for \"{input}\"...");

                    var searchMatches = await SearchYouTubeCandidates(input, maxResults, CancellationToken.None);
                    foreach (var video in searchMatches)
                    {
                        currentCount++;
                        var track = MetadataHelper.FromYouTubeVideo(video.Title, video.ChannelName, video.Url, video.ThumbnailUrl, currentCount);

                        trackQueries.Add(track);
                        trackList.Items.Add(track);

                        progressForm.UpdateStatusText($"Found {currentCount} match(es)...");
                        UpdateFetchStatus(progressForm, currentCount, maxResults, swSearch.Elapsed);
                    }

                    UpdateFetchStatus(progressForm, currentCount, Math.Max(1, currentCount), swSearch.Elapsed);
                    _taskCounterText = $"0/{currentCount}";
                    SafeUi(() => progressLbl.Text = currentCount > 0
                        ? $"Found {currentCount} YouTube result(s). Click any track to preview or rip."
                        : $"No YouTube matches found for \"{input}\".");
                    UpdateQueueUi();
                    LogActivity($"YouTube search loaded {currentCount} result(s) for \"{input}\".", currentCount > 0 ? RipPalette.StatusOk : RipPalette.StatusWarn);

                    if (trackList.Items.Count > 0)
                        trackList.SetSelected(0, true);
                }
                catch (Exception ex)
                {
                    LogActivity($"YouTube search error: {ex.Message}", RipPalette.VinylRedBright);
                    MessageBox.Show("Error searching YouTube: " + ex.Message, "Ripify", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                await Task.Delay(350);
                progressForm.Close();
                progressForm.Dispose();
                fetchBTN.Enabled = true;
                return;
            }

            LogActivity($"Fetching: {input}", RipPalette.TextPrimary);

            if (input.Contains("youtube.com", StringComparison.OrdinalIgnoreCase) ||
                input.Contains("youtu.be", StringComparison.OrdinalIgnoreCase))
            {
                Stopwatch swYT = Stopwatch.StartNew();
                recentLinkManager?.AddLink(input);

                try
                {
                    if (input.Contains("watch?v=", StringComparison.OrdinalIgnoreCase) ||
                        input.Contains("youtu.be/", StringComparison.OrdinalIgnoreCase))
                    {
                        progressForm.UpdateStatusText("Loading YouTube video metadata...");
                        var videoInfo = await youtube.Videos.GetAsync(input);
                        string? thumb = videoInfo.Thumbnails.OrderByDescending(t => t.Resolution.Area).FirstOrDefault()?.Url;

                        bool loadedChapters = false;
                        if (appSettings.SplitYouTubeChapters)
                        {
                            progressForm.UpdateStatusText("Checking video for album chapters...");
                            var chapterInfo = await AudioStudioEngine.FetchYouTubeChapters(videoInfo.Url, appSettings);

                            if (chapterInfo != null && chapterInfo.Chapters.Count >= 2)
                            {
                                progressForm.Hide();
                                var ask = MessageBox.Show(
                                    $"Found {chapterInfo.Chapters.Count} chapters in \"{videoInfo.Title}\".\n\n" +
                                    "Load each chapter as a separate numbered track so Ripify splits the album automatically?",
                                    "YouTube Chapters Detected",
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Question);
                                progressForm.Show(this);

                                if (ask == DialogResult.Yes)
                                {
                                    string cleanAlbum = MetadataHelper.CleanYouTubeTitle(videoInfo.Title);
                                    string defaultArtist = (videoInfo.Author.ChannelTitle ?? string.Empty).Trim();
                                    if (defaultArtist.EndsWith(" - Topic", StringComparison.OrdinalIgnoreCase))
                                        defaultArtist = defaultArtist[..^8].Trim();

                                    _currentCollectionName = cleanAlbum;

                                    for (int c = 0; c < chapterInfo.Chapters.Count; c++)
                                    {
                                        var ch = chapterInfo.Chapters[c];
                                        string chTitle = MetadataHelper.CleanYouTubeTitle(ch.Title);
                                        string chArtist = defaultArtist;

                                        int splitIdx = chTitle.IndexOf(" - ", StringComparison.Ordinal);
                                        if (splitIdx > 0 && splitIdx < chTitle.Length - 3)
                                        {
                                            chArtist = chTitle[..splitIdx].Trim();
                                            chTitle = chTitle[(splitIdx + 3)..].Trim();
                                        }

                                        currentCount++;
                                        var chTrack = new TrackInfo
                                        {
                                            Title = chTitle,
                                            Artist = chArtist,
                                            Album = cleanAlbum,
                                            CoverUrl = !string.IsNullOrWhiteSpace(chapterInfo.ThumbnailUrl) ? chapterInfo.ThumbnailUrl : (thumb ?? string.Empty),
                                            SourceUrl = videoInfo.Url,
                                            TrackNumber = currentCount,
                                            ChapterStartSeconds = ch.StartSeconds,
                                            ChapterEndSeconds = ch.EndSeconds
                                        };

                                        trackQueries.Add(chTrack);
                                        trackList.Items.Add(chTrack);
                                    }

                                    loadedChapters = true;
                                    UpdateFetchStatus(progressForm, currentCount, currentCount, swYT.Elapsed);
                                    LogActivity($"Loaded {currentCount} chapters from YouTube video: {cleanAlbum}", RipPalette.StatusOk);
                                }
                            }
                        }

                        if (!loadedChapters)
                        {
                            var track = MetadataHelper.FromYouTubeVideo(videoInfo.Title, videoInfo.Author.ChannelTitle, videoInfo.Url, thumb, 1);
                            trackQueries.Add(track);
                            trackList.Items.Add(track);
                            currentCount++;

                            UpdateFetchStatus(progressForm, currentCount, 1, swYT.Elapsed);
                            LogActivity($"Loaded YouTube track: {track}", RipPalette.StatusOk);
                        }
                    }
                    else if (input.Contains("list=", StringComparison.OrdinalIgnoreCase))
                    {
                        SafeUi(() => progressLbl.Text = "Fetching YouTube playlist...");
                        progressForm.UpdateStatusText("Fetching YouTube playlist tracks...");

                        try
                        {
                            var plInfo = await youtube.Playlists.GetAsync(input);
                            _currentCollectionName = plInfo.Title ?? string.Empty;
                        }
                        catch { }

                        await foreach (var video in youtube.Playlists.GetVideosAsync(input))
                        {
                            currentCount++;
                            string? thumb = video.Thumbnails.OrderByDescending(t => t.Resolution.Area).FirstOrDefault()?.Url;
                            var track = MetadataHelper.FromYouTubeVideo(video.Title, video.Author.ChannelTitle, video.Url, thumb, currentCount);

                            trackQueries.Add(track);
                            trackList.Items.Add(track);

                            progressForm.UpdateStatusText($"Fetching YouTube playlist... ({currentCount} tracks)");
                            UpdateFetchStatus(progressForm, currentCount, 0, swYT.Elapsed);
                        }

                        UpdateFetchStatus(progressForm, currentCount, currentCount, swYT.Elapsed);
                        LogActivity($"Loaded {currentCount} tracks from YouTube playlist.", RipPalette.StatusOk);
                    }
                    else
                    {
                        MessageBox.Show("Could not identify a valid video or playlist ID in the YouTube URL.", "Ripify", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        progressForm.Close();
                        fetchBTN.Enabled = true;
                        return;
                    }

                    _taskCounterText = $"0/{currentCount}";
                    SafeUi(() => progressLbl.Text = $"Loaded {currentCount} track(s). Select tracks to preview or click Rip Selected.");
                    UpdateQueueUi();

                    if (trackList.Items.Count > 0)
                        trackList.SetSelected(0, true);
                }
                catch (Exception ex)
                {
                    LogActivity($"YouTube fetch error: {ex.Message}", RipPalette.VinylRedBright);
                    MessageBox.Show("Error fetching YouTube link: " + ex.Message, "Ripify", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                await Task.Delay(500);
                progressForm.Close();
                progressForm.Dispose();
                fetchBTN.Enabled = true;
                return;
            }

            try
            {
                recentLinkManager?.AddLink(input);
                var (type, id) = ExtractPlaylistId(input);

                if (string.IsNullOrEmpty(type) || string.IsNullOrEmpty(id))
                {
                    MessageBox.Show("Invalid Spotify playlist, album, or track URL.", "Ripify", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    progressForm.Close();
                    return;
                }

                Stopwatch sw = Stopwatch.StartNew();
                await ProcessSpotifyPlaylist(input, progressForm, sw);

                _taskCounterText = $"0/{trackQueries.Count}";
                SafeUi(() => progressLbl.Text = $"Loaded {trackQueries.Count} track(s). Select tracks to preview or click Rip Selected.");
                UpdateQueueUi();
                LogActivity($"Fetched {trackQueries.Count} Spotify track(s) in {sw.Elapsed.TotalSeconds:F1}s.", RipPalette.StatusOk);

                if (trackList.Items.Count > 0)
                    trackList.SetSelected(0, true);

                var toast = new ToastForm($"Fetched {trackQueries.Count} tracks successfully.");
                Rectangle wa = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1920, 1080);
                toast.ShowAt(new Point((wa.Width - toast.Width) / 2, (wa.Height - toast.Height) / 2));
                toast.Refresh();

                progressForm.UpdateStatusText($"Loaded {trackQueries.Count} tracks!");
                progressForm.UpdateProgress(100);
                progressForm.UpdateEstimatedTime(TimeSpan.Zero);
                await Task.Delay(900);
            }
            catch (Exception ex)
            {
                LogActivity($"Metadata fetch error: {ex.Message}", RipPalette.VinylRedBright);
                MessageBox.Show("Error fetching metadata: " + ex.Message, "Ripify", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                progressForm?.Close();
                progressForm?.Dispose();
                fetchBTN.Enabled = true;
            }
        }

        private async Task ProcessSpotifyPlaylist(string url, ProgressForm form, Stopwatch sw)
        {
            string ytDlpPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "yt-dlp.exe");
            if (!File.Exists(ytDlpPath))
                throw new FileNotFoundException("yt-dlp.exe is missing from the app folder.");

            SafeUi(() => progressLbl.Text = "Fetching tracks...");
            form.UpdateStatusText("Fetching Spotify metadata...");

            var (type, id) = ExtractPlaylistId(url);
            if ((type == "track" || type == "artist") && !string.IsNullOrEmpty(id))
            {
                SafeUi(() => progressLbl.Text = type == "artist"
                    ? "Scanning artist discography..."
                    : "Executing scraper for single track...");
                int scrapedCount = await SpotifyScraper(type, id, form);
                if (scrapedCount == 0)
                    throw new Exception(type == "artist"
                        ? "Failed to scrape artist tracks from Spotify."
                        : "Failed to scrape single track details.");
                return;
            }

            var psi = new ProcessStartInfo
            {
                FileName = ytDlpPath,
                Arguments = $"--flat-playlist --dump-json --no-warnings --playlist-items : \"{url}\"",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using var process = new Process { StartInfo = psi };
            process.Start();

            int currentCount = 0;
            int totalExpected = 0;
            Stopwatch fetchSw = Stopwatch.StartNew();

            while (!process.StandardOutput.EndOfStream)
            {
                string? line = await process.StandardOutput.ReadLineAsync();
                if (string.IsNullOrWhiteSpace(line)) continue;

                try
                {
                    using JsonDocument doc = JsonDocument.Parse(line);
                    JsonElement root = doc.RootElement;

                    if (totalExpected <= 0)
                    {
                        if (root.TryGetProperty("playlist_count", out var pc) && pc.ValueKind == JsonValueKind.Number && pc.TryGetInt32(out int pcVal) && pcVal > 0)
                            totalExpected = pcVal;
                        else if (root.TryGetProperty("n_entries", out var ne) && ne.ValueKind == JsonValueKind.Number && ne.TryGetInt32(out int neVal) && neVal > 0)
                            totalExpected = neVal;
                    }

                    if (string.IsNullOrWhiteSpace(_currentCollectionName) &&
                        root.TryGetProperty("playlist_title", out var pt) &&
                        pt.ValueKind == JsonValueKind.String)
                    {
                        _currentCollectionName = pt.GetString() ?? string.Empty;
                    }

                    string title = root.TryGetProperty("title", out var tProp) ? tProp.GetString() ?? "" : "";
                    string artist = root.TryGetProperty("artist", out var aProp) ? aProp.GetString() ?? "" : "";
                    if (string.IsNullOrWhiteSpace(artist))
                        artist = root.TryGetProperty("uploader", out var uProp) ? uProp.GetString() ?? "" : "";
                    string album = root.TryGetProperty("album", out var alProp) ? alProp.GetString() ?? "" : "";
                    string coverUrl = root.TryGetProperty("thumbnail", out var thProp) ? thProp.GetString() ?? "" : "";

                    if (!string.IsNullOrEmpty(title))
                    {
                        currentCount++;
                        var track = new TrackInfo
                        {
                            Title = title.Trim(),
                            Artist = artist.Trim(),
                            Album = album.Trim(),
                            CoverUrl = coverUrl,
                            TrackNumber = currentCount
                        };

                        trackQueries.Add(track);
                        int snap = currentCount;

                        SafeUi(() =>
                        {
                            trackList.Items.Add(track);
                            progressLbl.Text = totalExpected > 0
                                ? $"Fetched {snap}/{totalExpected} tracks..."
                                : $"Fetched {snap} tracks...";
                            _taskCounterText = $"{snap} loaded";
                            UpdateQueueUi();
                        });

                        form.UpdateStatusText(totalExpected > 0
                            ? $"Fetching tracks ({snap}/{totalExpected})..."
                            : $"Fetching tracks ({snap} found)...");
                        UpdateFetchStatus(form, currentCount, totalExpected, fetchSw.Elapsed);
                    }
                }
                catch { }
            }

            await process.WaitForExitAsync();

            if (currentCount == 0)
            {
                SafeUi(() => progressLbl.Text = "Running WebView2 fallback scraper...");
                form.UpdateStatusText("Loading Spotify page in WebView2...");
                LogActivity("yt-dlp returned 0 Spotify tracks, falling back to WebView2 scraper...", RipPalette.StatusWarn);

                if (!string.IsNullOrEmpty(type) && !string.IsNullOrEmpty(id))
                    currentCount = await SpotifyScraper(type, id, form);

                if (currentCount == 0)
                    throw new Exception("Both yt-dlp and the fallback failed. Spotify likely updated their UI. Download the latest release of yt-dlp.exe from GitHub and replace the file in your folder.");
            }
            else
            {
                UpdateFetchStatus(form, currentCount, currentCount, fetchSw.Elapsed);
            }
        }

        private async Task<int> SpotifyScraper(string type, string id, ProgressForm form)
        {
            int count = 0;
            SafeUi(() => progressLbl.Text = "Initializing browser...");
            form.UpdateStatusText("Initializing Spotify scraper...");
            form.UpdateEstimatedTimeText("Loading page...");

            var webView = new Microsoft.Web.WebView2.WinForms.WebView2
            {
                Size = new Size(1920, 1080),
                Location = new Point(-3000, -3000)
            };
            this.Controls.Add(webView);

            static async Task NavigateAndWaitAsync(Microsoft.Web.WebView2.WinForms.WebView2 wv, string targetUrl, int settleMs = 3000)
            {
                var navTcs = new TaskCompletionSource<bool>();
                EventHandler<Microsoft.Web.WebView2.Core.CoreWebView2NavigationCompletedEventArgs>? navHandler = null;
                navHandler = (_, _) =>
                {
                    wv.CoreWebView2.NavigationCompleted -= navHandler;
                    navTcs.TrySetResult(true);
                };
                wv.CoreWebView2.NavigationCompleted += navHandler;
                wv.CoreWebView2.Navigate(targetUrl);
                await navTcs.Task;
                await Task.Delay(settleMs);
            }

            static async Task<JsonDocument> RunScriptUntilDoneAsync(
                Microsoft.Web.WebView2.WinForms.WebView2 wv,
                string script,
                Action<JsonElement>? onProgress = null)
            {
                var msgChannel = Channel.CreateUnbounded<string>();
                void OnWebMessage(object? s, Microsoft.Web.WebView2.Core.CoreWebView2WebMessageReceivedEventArgs args)
                {
                    try { msgChannel.Writer.TryWrite(args.TryGetWebMessageAsString()); } catch { }
                }

                wv.CoreWebView2.WebMessageReceived += OnWebMessage;
                try
                {
                    await wv.CoreWebView2.ExecuteScriptAsync(script);

                    while (await msgChannel.Reader.WaitToReadAsync())
                    {
                        while (msgChannel.Reader.TryRead(out string? msg))
                        {
                            JsonDocument doc = JsonDocument.Parse(msg);
                            string msgType = doc.RootElement.TryGetProperty("type", out var mt) ? mt.GetString() ?? "" : "";

                            if (msgType == "progress")
                            {
                                onProgress?.Invoke(doc.RootElement);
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
                    wv.CoreWebView2.WebMessageReceived -= OnWebMessage;
                }
            }

            static string BuildTracklistScraperJs(string pageType, string fallbackArtist, string fallbackCover = "")
            {
                string escapedFallbackArtist = JsonSerializer.Serialize(fallbackArtist ?? string.Empty);
                string escapedFallbackCover = JsonSerializer.Serialize(fallbackCover ?? string.Empty);

                return @"
        (async function() {
            try {
                var tracksMap = new Map();
                var consecutiveNoScroll = 0;
                var maxScrollTop = -1;
                var iterations = 0;
                var maxIterations = 250;
                var pageType = '" + pageType + @"';
                var fallbackArtist = " + escapedFallbackArtist + @";
                var fallbackCover = " + escapedFallbackCover + @";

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
                        await new Promise(r => setTimeout(r, 800));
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

                var totalExpected = 0;
                if (pageType === 'playlist' || pageType === 'album') {
                    var grid = document.querySelector('[role=""grid""][aria-rowcount]');
                    if (grid) {
                        var rc = parseInt(grid.getAttribute('aria-rowcount'), 10);
                        if (!isNaN(rc) && rc > 1) totalExpected = rc - 1;
                    }
                    if (totalExpected <= 0) {
                        var headerText = (document.querySelector('main') || document.body).innerText || '';
                        var match = headerText.match(/(\d[\d,]*)\s+songs?/i);
                        if (match) {
                            var parsed = parseInt(match[1].replace(/,/g, ''), 10);
                            if (!isNaN(parsed) && parsed > 0) totalExpected = parsed;
                        }
                    }
                } else if (pageType === 'track') {
                    totalExpected = 1;
                }

                var scrollNode = document.querySelector('.main-view-container__scroll-node [data-overlayscrollbars-viewport]')
                              || document.querySelector('[data-overlayscrollbars-viewport]');

                if (!scrollNode && pageType !== 'track') {
                    window.chrome.webview.postMessage(JSON.stringify({ type: 'done', success: false, error: 'Could not find the main scroll container.' }));
                    return;
                }

                function harvestVisibleRows() {
                    if (!pageCover) pageCover = resolvePageCover();
                    var rows = document.querySelectorAll('div[data-testid=""tracklist-row""]');
                    rows.forEach(function(row) {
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
                                }
                            }
                        }
                    });
                }

                if (scrollNode) {
                    scrollNode.scrollTop = 0;
                    await new Promise(r => setTimeout(r, 600));
                    maxScrollTop = scrollNode.scrollTop;

                    while (consecutiveNoScroll < 4 && iterations < maxIterations) {
                        iterations++;
                        harvestVisibleRows();

                        var maxScroll = Math.max(1, scrollNode.scrollHeight - scrollNode.clientHeight);
                        var scrollRatio = Math.min(1, Math.max(0, scrollNode.scrollTop / maxScroll));

                        window.chrome.webview.postMessage(JSON.stringify({
                            type: 'progress',
                            count: tracksMap.size,
                            total: totalExpected,
                            scrollRatio: scrollRatio
                        }));

                        if (totalExpected > 0 && tracksMap.size >= totalExpected) {
                            break;
                        }

                        var beforeCount = tracksMap.size;
                        scrollNode.scrollBy({ top: 1400, behavior: 'auto' });
                        await new Promise(r => setTimeout(r, 550));
                        harvestVisibleRows();

                        if (scrollNode.scrollTop > maxScrollTop + 5) {
                            maxScrollTop = scrollNode.scrollTop;
                            consecutiveNoScroll = 0;
                        } else {
                            consecutiveNoScroll++;
                            if (pageType !== 'artist') {
                                var currentRows = document.querySelectorAll('div[data-testid=""tracklist-row""]');
                                if (currentRows.length > 0) {
                                    var lastRow = currentRows[currentRows.length - 1];
                                    var rowRect = lastRow.getBoundingClientRect();
                                    var scrollRect = scrollNode.getBoundingClientRect();
                                    if (rowRect.bottom > scrollRect.bottom) {
                                        lastRow.scrollIntoView({ behavior: 'auto', block: 'end' });
                                        await new Promise(r => setTimeout(r, 250));
                                    }
                                }
                            }
                            if (tracksMap.size > beforeCount) {
                                consecutiveNoScroll = 0;
                            }
                        }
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
                    collectionName: (pageType === 'playlist' || pageType === 'album' || pageType === 'artist') ? collectionTitle : '',
                    data: Array.from(tracksMap.values())
                }));
            } catch (err) {
                window.chrome.webview.postMessage(JSON.stringify({ type: 'done', success: false, error: err.message }));
            }
        })();
    ";
            }

            try
            {
                await webView.EnsureCoreWebView2Async(null);
                Stopwatch scrapeSw = Stopwatch.StartNew();

                if (type == "artist")
                {
                    SafeUi(() => progressLbl.Text = "Loading artist discography...");
                    form.UpdateStatusText("Loading artist discography...");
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
                                _currentCollectionName = artistName;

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
                            string albumId = albumIds[i];

                            string statusMsg = $"Scanning release {i + 1}/{albumIds.Count} ({count} tracks found)...";
                            SafeUi(() => progressLbl.Text = statusMsg);
                            form.UpdateStatusText(statusMsg);
                            UpdateFetchStatus(form, i, albumIds.Count, scrapeSw.Elapsed);

                            await NavigateAndWaitAsync(webView, $"https://open.spotify.com/album/{albumId}", 2400);

                            string fallbackCover = albumCovers.TryGetValue(albumId, out string? mappedCover) ? mappedCover : string.Empty;
                            using JsonDocument albumDoc = await RunScriptUntilDoneAsync(webView, BuildTracklistScraperJs("album", artistName, fallbackCover));
                            if (!albumDoc.RootElement.TryGetProperty("success", out var aOk) || !aOk.GetBoolean())
                                continue;

                            string albumPageCover = albumDoc.RootElement.TryGetProperty("pageCover", out var pc) ? pc.GetString() ?? "" : "";
                            if (string.IsNullOrWhiteSpace(albumPageCover))
                                albumPageCover = fallbackCover;
                            if (string.IsNullOrWhiteSpace(albumPageCover))
                                albumPageCover = await MetadataHelper.FetchSpotifyOEmbedCoverAsync("album", albumId);

                            var tracksArray = albumDoc.RootElement.GetProperty("data");
                            Invoke(() => trackList.BeginUpdate());
                            try
                            {
                                foreach (JsonElement element in tracksArray.EnumerateArray())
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
                                    var track = new TrackInfo
                                    {
                                        Title = tTitle.Trim(),
                                        Artist = tArtist.Trim(),
                                        Album = tAlbum.Trim(),
                                        CoverUrl = MetadataHelper.UpgradeCoverArtUrl(tCover),
                                        TrackNumber = count
                                    };

                                    trackQueries.Add(track);
                                    Invoke(() => trackList.Items.Add(track));
                                }
                            }
                            finally
                            {
                                Invoke(() => trackList.EndUpdate());
                            }
                        }

                        if (count > 0)
                        {
                            UpdateQueueUi();
                            return count;
                        }
                    }
                    else if (inlineTracks.Count > 0)
                    {
                        string artistFallbackCover = inlineTracks.Any(t => string.IsNullOrWhiteSpace(t.CoverUrl)) ? await MetadataHelper.FetchSpotifyOEmbedCoverAsync("artist", id) : string.Empty;
                        Invoke(() => trackList.BeginUpdate());
                        try
                        {
                            foreach (var track in inlineTracks)
                            {
                                if (string.IsNullOrWhiteSpace(track.CoverUrl))
                                    track.CoverUrl = artistFallbackCover;

                                string dedupeKey = $"{track.Artist}|{track.Title}";
                                if (!seenTrackKeys.Add(dedupeKey)) continue;
                                count++;
                                track.TrackNumber = count;
                                trackQueries.Add(track);
                                Invoke(() => trackList.Items.Add(track));
                            }
                        }
                        finally
                        {
                            Invoke(() => trackList.EndUpdate());
                        }

                        UpdateQueueUi();
                        return count;
                    }
                }

                string url = $"https://open.spotify.com/{type}/{id}";
                SafeUi(() => progressLbl.Text = "Loading Spotify page...");
                form.UpdateStatusText("Loading Spotify page...");
                await NavigateAndWaitAsync(webView, url, 3500);

                SafeUi(() => progressLbl.Text = "Scraping tracks...");
                form.UpdateStatusText("Scanning Spotify track list...");
                form.UpdateEstimatedTimeText("Calculating...");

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

                        SafeUi(() => progressLbl.Text = labelText);
                        form.UpdateStatusText(labelText);
                        UpdateFetchStatus(form, currentScraped, totalExpected, scrapeSw.Elapsed, scrollRatio);
                    });

                if (finalDoc.RootElement.GetProperty("success").GetBoolean())
                {
                    string fallbackEntityCover = finalDoc.RootElement.TryGetProperty("pageCover", out var fpc) ? fpc.GetString() ?? "" : "";
                    if (string.IsNullOrWhiteSpace(fallbackEntityCover))
                        fallbackEntityCover = await MetadataHelper.FetchSpotifyOEmbedCoverAsync(type, id);

                    if (finalDoc.RootElement.TryGetProperty("collectionName", out var colProp) && colProp.ValueKind == JsonValueKind.String)
                        _currentCollectionName = colProp.GetString() ?? string.Empty;

                    var tracksArray = finalDoc.RootElement.GetProperty("data");
                    Invoke(() => trackList.BeginUpdate());

                    foreach (JsonElement element in tracksArray.EnumerateArray())
                    {
                        string tTitle = element.TryGetProperty("title", out var tp) ? tp.GetString() ?? "" : "";
                        string tArtist = element.TryGetProperty("artist", out var ap) ? ap.GetString() ?? "" : "";
                        string tAlbum = element.TryGetProperty("album", out var alp) ? alp.GetString() ?? "" : "";
                        string tCover = element.TryGetProperty("coverUrl", out var cp) ? cp.GetString() ?? "" : "";
                        if (string.IsNullOrWhiteSpace(tCover)) tCover = fallbackEntityCover;

                        if (string.IsNullOrWhiteSpace(tTitle)) continue;

                        count++;
                        var track = new TrackInfo
                        {
                            Title = tTitle.Trim(),
                            Artist = tArtist.Trim(),
                            Album = tAlbum.Trim(),
                            CoverUrl = MetadataHelper.UpgradeCoverArtUrl(tCover),
                            TrackNumber = count
                        };

                        trackQueries.Add(track);
                        Invoke(() => trackList.Items.Add(track));
                    }
                }
                else
                {
                    string err = finalDoc.RootElement.GetProperty("error").GetString() ?? "Unknown error";
                    throw new Exception($"Scraper Error: {err}");
                }
            }
            catch (Exception ex)
            {
                ExceptionHandler.LogMessage($"Critical error: {ex.Message}");
                throw;
            }
            finally
            {
                Invoke(() =>
                {
                    trackList.EndUpdate();
                    this.Controls.Remove(webView);
                    webView.Dispose();
                });
            }

            UpdateQueueUi();
            return count;
        }

        private async void downloadSelected_Click(object? sender, EventArgs e)
        {
            List<string> failedDownloads = new();
            failedTrackQueries.Clear();
            ReloadUserConfigAndStatus();

            cts = new CancellationTokenSource();
            var token = cts.Token;

            if (trackList.SelectedItems.Count == 0)
            {
                MessageBox.Show("Select at least one track to download.", "Ripify", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!CookieHelper.HasUsableCookieConfig(appSettings))
            {
                PromptCookiesHelper();
                if (!CookieHelper.HasUsableCookieConfig(appSettings))
                    return;
            }

            string rootFolder = appSettings.DownloadPath;
            if (string.IsNullOrWhiteSpace(rootFolder) || !Directory.Exists(rootFolder))
            {
                if (folderBrowserDialog1.ShowDialog() != DialogResult.OK)
                    return;
                rootFolder = folderBrowserDialog1.SelectedPath;
            }

            if (appSettings.PlaylistSubfolder && !string.IsNullOrWhiteSpace(_currentCollectionName))
            {
                string subName = MetadataHelper.SanitizeName(_currentCollectionName, 80, "Playlist");
                string rootLeaf = Path.GetFileName(rootFolder.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
                saveFolder = rootLeaf.Equals(subName, StringComparison.OrdinalIgnoreCase) ? rootFolder : Path.Combine(rootFolder, subName);
                Directory.CreateDirectory(saveFolder);
            }
            else
            {
                saveFolder = rootFolder;
            }

            downloadSelected.Enabled = false;
            fetchBTN.Enabled = false;
            cancelDownloads.Enabled = true;

            var youtube = new YoutubeClient();
            int maxConcurrency = Math.Max(1, concurrentDownloads);
            var semaphore = new SemaphoreSlim(maxConcurrency);

            var selectedItems = trackList.SelectedItems.OfType<TrackInfo>().ToList();
            int totalCount = selectedItems.Count;
            int completedCount = 0;
            double[] trackProgress = new double[totalCount];
            object progressLock = new();

            void UpdateLiveProgress(int index, double pct)
            {
                int scaledSum;
                int overallPct;
                lock (progressLock)
                {
                    trackProgress[index] = Math.Clamp(pct, 0.0, 100.0);
                    double totalPctSum = 0;
                    for (int k = 0; k < totalCount; k++) totalPctSum += trackProgress[k];
                    scaledSum = (int)Math.Round(totalPctSum);
                    overallPct = (int)Math.Round(totalPctSum / totalCount);
                }

                _percentText = $"{overallPct}%";
                SafeUi(() =>
                {
                    progressBar1.Maximum = Math.Max(1, totalCount * 100);
                    progressBar1.Value = Math.Clamp(scaledSum, 0, progressBar1.Maximum);
                });
                UpdateTransportMeta();
            }

            progressBar1.Maximum = Math.Max(1, totalCount * 100);
            progressBar1.Value = 0;
            _taskCounterText = $"0/{totalCount}";
            _percentText = "0%";
            UpdateTransportMeta();

            LogActivity($"Ripping {totalCount} track(s) [{appSettings.FormatSummary}] -> {saveFolder} ({maxConcurrency} thread(s))", RipPalette.TextPrimary);

            var downloadTasks = new List<Task>();

            var chapterEntries = new List<(int Index, TrackInfo Track)>();
            var normalEntries = new List<(int Index, TrackInfo Track)>();

            for (int i = 0; i < totalCount; i++)
            {
                if (selectedItems[i].HasChapterRange && selectedItems[i].IsDirectYouTube)
                    chapterEntries.Add((i, selectedItems[i]));
                else
                    normalEntries.Add((i, selectedItems[i]));
            }

            try
            {
                foreach (var group in chapterEntries.GroupBy(x => x.Track.SourceUrl, StringComparer.OrdinalIgnoreCase))
                {
                    if (token.IsCancellationRequested) break;

                    var itemsInGroup = group.ToList();
                    string sourceUrl = group.Key;
                    string tempDir = Path.Combine(Path.GetTempPath(), "RipifyStudio");
                    Directory.CreateDirectory(tempDir);
                    string tempBase = $"albumsrc_{Guid.NewGuid():N}";

                    var groupTask = Task.Run(async () =>
                    {
                        string? downloadedSourcePath = null;
                        try
                        {
                            SafeUi(() => progressLbl.Text = $"Downloading full YouTube album for {itemsInGroup.Count} chapter(s)...");
                            LogActivity($"Downloading full source once for {itemsInGroup.Count} chapter(s)...", RipPalette.TextPrimary);

                            var (dlOk, dlErr, srcPath) = await DownloadAudioFromYoutube(
                                sourceUrl,
                                tempDir,
                                itemsInGroup[0].Track,
                                token,
                                pct =>
                                {
                                    foreach (var entry in itemsInGroup)
                                        UpdateLiveProgress(entry.Index, pct * 0.5);
                                },
                                customBaseNameOverride: tempBase);

                            downloadedSourcePath = srcPath;

                            if (!dlOk || !File.Exists(srcPath))
                            {
                                foreach (var entry in itemsInGroup)
                                {
                                    lock (failedDownloads)
                                    {
                                        completedCount++;
                                        failedDownloads.Add($"{entry.Track} ({dlErr})");
                                    }
                                    lock (failedTrackQueries) { failedTrackQueries.Add(entry.Track); }
                                    UpdateLiveProgress(entry.Index, 100.0);
                                }
                                LogActivity($"Failed album download for chapters: {dlErr}", RipPalette.VinylRedBright);
                                return;
                            }

                            double totalDuration = await AudioStudioEngine.ProbeDuration(srcPath, token);
                            string ext = appSettings.FileExtension;

                            foreach (var (trackIdx, track) in itemsInGroup)
                            {
                                token.ThrowIfCancellationRequested();

                                string cleanBase = MetadataHelper.BuildFileNameFromPattern(track, appSettings.FileNamePattern);
                                string outPath = Path.Combine(saveFolder, $"{cleanBase}.{ext}");

                                _taskCounterText = $"{completedCount + 1}/{totalCount}";
                                UpdateTransportMeta();
                                SafeUi(() => progressLbl.Text = $"Splitting chapter: {track.Title}");

                                var (splitOk, splitErr) = await AudioStudioEngine.SplitChapterAudio(
                                    srcPath,
                                    outPath,
                                    track.ChapterStartSeconds!.Value,
                                    track.ChapterEndSeconds!.Value,
                                    totalDuration,
                                    appSettings,
                                    token);

                                if (splitOk)
                                {
                                    await ApplyTrackMetadata(outPath, track, null, token);
                                    _lastDownloadedFile = outPath;
                                    LogActivity($"Split & tagged: {cleanBase}.{ext}", RipPalette.StatusOk);
                                }
                                else
                                {
                                    lock (failedDownloads) { failedDownloads.Add($"{track} ({splitErr})"); }
                                    lock (failedTrackQueries) { failedTrackQueries.Add(track); }
                                    LogActivity($"Chapter split failed ({track.Title}): {splitErr}", RipPalette.VinylRedBright);
                                }

                                lock (failedDownloads) { completedCount++; }
                                UpdateLiveProgress(trackIdx, 100.0);
                            }
                        }
                        catch (OperationCanceledException) { }
                        catch (Exception ex)
                        {
                            foreach (var entry in itemsInGroup)
                            {
                                lock (failedDownloads)
                                {
                                    completedCount++;
                                    failedDownloads.Add($"{entry.Track} (Error: {ex.Message})");
                                }
                                lock (failedTrackQueries) { failedTrackQueries.Add(entry.Track); }
                            }
                            LogActivity($"Chapter processing error: {ex.Message}", RipPalette.VinylRedBright);
                        }
                        finally
                        {
                            if (!string.IsNullOrEmpty(downloadedSourcePath))
                            {
                                try { if (File.Exists(downloadedSourcePath)) File.Delete(downloadedSourcePath); } catch { }
                            }
                        }
                    }, token);

                    downloadTasks.Add(groupTask);
                }

                foreach (var (trackIdx, track) in normalEntries)
                {
                    if (token.IsCancellationRequested) break;

                    await semaphore.WaitAsync(token);

                    var task = Task.Run(async () =>
                    {
                        try
                        {
                            await Task.Delay(Random.Shared.Next(2000, 5000), token);
                            int startedIndex = trackIdx + 1;

                            _taskCounterText = $"{startedIndex}/{totalCount}";
                            UpdateTransportMeta();

                            string ext = appSettings.FileExtension;
                            string cleanBaseName = MetadataHelper.BuildFileNameFromPattern(track, appSettings.FileNamePattern);
                            string expectedOutPath = Path.Combine(saveFolder, $"{cleanBaseName}.{ext}");

                            if (TrackAlreadyExists(track.Artist, track.Title, saveFolder, expectedOutPath))
                            {
                                SafeUi(() => progressLbl.Text = $"Skipping existing: {track.Title}");
                                LogActivity($"Skipped existing: {track}", RipPalette.TextMuted);
                                lock (failedDownloads) { completedCount++; }
                                UpdateLiveProgress(trackIdx, 100.0);
                                return;
                            }

                            if (track.IsDirectYouTube)
                            {
                                SafeUi(() => progressLbl.Text = $"Downloading: {track}");

                                var (success, err, outPath) = await DownloadAudioFromYoutube(
                                    track.SourceUrl, saveFolder, track, token, pct => UpdateLiveProgress(trackIdx, pct));

                                if (success)
                                    await FinalizeDownloadedTrack(outPath, track, null, token);

                                lock (failedDownloads)
                                {
                                    completedCount++;
                                    if (!success)
                                    {
                                        failedDownloads.Add($"{track} ({err})");
                                        lock (failedTrackQueries) { failedTrackQueries.Add(track); }
                                    }
                                }

                                LogActivity(success ? $"Saved & tagged: {cleanBaseName}.{ext}" : $"Failed ({track}): {err}",
                                    success ? RipPalette.StatusOk : RipPalette.VinylRedBright);

                                UpdateLiveProgress(trackIdx, 100.0);
                            }
                            else
                            {
                                int fetchLimit = appSettings.SmartYouTubeMatch ? 8 : 5;
                                string simplified = BuildSimplifiedSearchQuery(track);
                                var candidates = await SearchYouTubeCandidates(track.SearchQuery, fetchLimit, token, simplified);

                                IEnumerable<YouTubeSearchCandidate> orderedCandidates = appSettings.SmartYouTubeMatch
                                    ? candidates
                                        .OrderByDescending(v => MetadataHelper.ScoreYouTubeCandidate(track, v.Title, v.ChannelName, v.Duration))
                                        .Take(5)
                                    : candidates.Take(5);

                                bool found = false;
                                int tried = 0;
                                string lastErr = "0 YouTube search results returned";

                                foreach (var video in orderedCandidates)
                                {
                                    token.ThrowIfCancellationRequested();

                                    tried++;
                                    SafeUi(() => progressLbl.Text = $"Downloading: {track}");

                                    var (success, err, outPath) = await DownloadAudioFromYoutube(
                                        video.Url, saveFolder, track, token, pct => UpdateLiveProgress(trackIdx, pct));

                                    if (success)
                                    {
                                        await FinalizeDownloadedTrack(outPath, track, video.ThumbnailUrl, token);

                                        found = true;
                                        LogActivity($"Saved & tagged: {cleanBaseName}.{ext}", RipPalette.StatusOk);
                                        break;
                                    }

                                    lastErr = err;
                                    LogActivity($"Attempt {tried} failed ({video.Title}): {err}", RipPalette.StatusWarn);
                                }

                                if (!found)
                                {
                                    string reason = tried == 0 ? lastErr : $"yt-dlp failed ({tried} tries): {lastErr}";
                                    lock (failedDownloads) { failedDownloads.Add($"{track} ({reason})"); }
                                    lock (failedTrackQueries) { failedTrackQueries.Add(track); }
                                    LogActivity($"Failed '{track}' -> {reason}", RipPalette.VinylRedBright);
                                }

                                lock (failedDownloads) { completedCount++; }
                                UpdateLiveProgress(trackIdx, 100.0);
                            }
                        }
                        catch (OperationCanceledException) { }
                        catch (Exception ex)
                        {
                            lock (failedDownloads) { failedDownloads.Add($"{track} (Error: {ex.Message})"); }
                            lock (failedTrackQueries) { failedTrackQueries.Add(track); }
                            LogActivity($"Error downloading '{track}': {ex.Message}", RipPalette.VinylRedBright);
                            ExceptionHandler.LogDownload($"{track} (Error: {ex.Message})");
                        }
                        finally
                        {
                            semaphore.Release();
                        }
                    }, token);

                    downloadTasks.Add(task);
                }

                await Task.WhenAll(downloadTasks);
            }
            catch (OperationCanceledException)
            {
                _taskCounterText = "0/0";
                _percentText = "0%";
                SafeUi(() =>
                {
                    progressLbl.Text = "Downloads cancelled.";
                    progressBar1.Value = 0;
                });
                UpdateTransportMeta();
                LogActivity("Downloads cancelled by user.", RipPalette.StatusWarn);
            }
            catch (Exception ex)
            {
                LogActivity($"Fatal download error: {ex.Message}", RipPalette.VinylRedBright);
                MessageBox.Show("Fatal Error: " + ex.Message, "Ripify", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _taskCounterText = $"{completedCount}/{totalCount}";
                SafeUi(() =>
                {
                    if (progressLbl.Text != "Downloads cancelled.")
                        progressLbl.Text = "Download complete.";

                    downloadSelected.Enabled = true;
                    fetchBTN.Enabled = true;
                    cancelDownloads.Enabled = false;
                });
                UpdateTransportMeta();

                if (failedDownloads.Count > 0 && !token.IsCancellationRequested)
                {
                    var result = MessageBox.Show(
                        $"{failedTrackQueries.Count} track(s) failed to download.\n\n" +
                        "Select the failed tracks in the list to try again?",
                        "Download Errors",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (result == DialogResult.Yes)
                    {
                        trackList.SelectedItems.Clear();
                        foreach (TrackInfo failedTrack in failedTrackQueries)
                        {
                            int index = trackList.Items.IndexOf(failedTrack);
                            if (index != -1)
                                trackList.SetSelected(index, true);
                        }
                        UpdateQueueUi();
                    }
                }
                else if (!token.IsCancellationRequested)
                {
                    LogActivity($"Finished ripping {totalCount} track(s).", RipPalette.StatusOk);
                    MessageBox.Show("All selected tracks downloaded successfully.", "Ripify", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                cts?.Dispose();
                cts = null;
            }
        }

        private async Task FinalizeDownloadedTrack(string outPath, TrackInfo track, string? fallbackCoverUrl, CancellationToken token)
        {
            if (!File.Exists(outPath)) return;

            if (appSettings.AutoNormalize || appSettings.AutoTrimSilence)
            {
                SafeUi(() => progressLbl.Text = $"Mastering audio: {track.Title}");
                var (ok, err) = await AudioStudioEngine.ApplyPostDownloadProcessing(outPath, appSettings, token);
                if (!ok && !token.IsCancellationRequested)
                    LogActivity($"Post-processing skipped for '{track.Title}': {err}", RipPalette.StatusWarn);
            }

            await ApplyTrackMetadata(outPath, track, fallbackCoverUrl, token);
            _lastDownloadedFile = outPath;
        }

        private async Task ApplyTrackMetadata(string filePath, TrackInfo track, string? fallbackCoverUrl, CancellationToken token)
        {
            if (!File.Exists(filePath)) return;
            if (Path.GetExtension(filePath).Equals(".wav", StringComparison.OrdinalIgnoreCase)) return;

            try
            {
                byte[]? artBytes;
                if (!string.IsNullOrWhiteSpace(track.CoverFilePath) && File.Exists(track.CoverFilePath))
                {
                    artBytes = await File.ReadAllBytesAsync(track.CoverFilePath, token);
                }
                else
                {
                    string coverUrl = !string.IsNullOrWhiteSpace(track.CoverUrl)
                        ? track.CoverUrl
                        : (fallbackCoverUrl ?? string.Empty);

                    artBytes = await MetadataHelper.DownloadImageAsBytes(coverUrl, token);
                }

                MetadataHelper.AddTagsToFile(filePath, track.Title, track.Artist, track.Album, artBytes, track.TrackNumber, track.Genre);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                LogActivity($"Tagging skipped for '{track.Title}': {ex.Message}", RipPalette.StatusWarn);
            }
        }

        private void cancelDownloads_Click(object? sender, EventArgs e)
        {
            if (cts != null)
            {
                var toast = new ToastForm("Cancelling, please wait...");
                Rectangle wa = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1920, 1080);
                toast.ShowAt(new Point((wa.Width - toast.Width) / 2, (wa.Height - toast.Height) / 2));
                toast.Refresh();

                cts.Cancel();
                progressLbl.Text = "Cancelling... please wait.";
                UpdateTransportMeta();
                cancelDownloads.Enabled = false;
            }
        }

        private void PromptCookiesHelper()
        {
            var result = MessageBox.Show(
                "YouTube cookies are needed to download tracks cleanly.\n\n" +
                "Yes: Sign in to YouTube right inside Ripify (auto-saves cookies.txt, works for Chrome users)\n" +
                "No: Open Settings to pick a browser (Chrome / Firefox / Edge / Brave)\n" +
                "Cancel: Close",
                "YouTube Cookies Setup",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Information);

            if (result == DialogResult.Yes)
            {
                using var login = new YouTubeLoginDlg();
                if (login.ShowDialog(this) == DialogResult.OK)
                {
                    appSettings.CookieSource = "file";
                    appSettings.Save();
                    LogActivity($"Saved {login.ExportedCookieCount} YouTube cookies to cookies.txt.", RipPalette.StatusOk);
                }
            }
            else if (result == DialogResult.No)
            {
                btnSettings_Click(btnSettings, EventArgs.Empty);
                return;
            }

            ReloadUserConfigAndStatus();
        }

        private void txtQueueFilter_TextChanged(object? sender, EventArgs e)
        {
            RefreshFilteredTrackList();
        }

        private void trackList_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right) return;
            int idx = trackList.IndexFromPoint(e.Location);
            if (idx >= 0 && idx < trackList.Items.Count && !trackList.GetSelected(idx))
            {
                trackList.ClearSelected();
                trackList.SetSelected(idx, true);
            }
        }

        private async void miQueueListen_Click(object? sender, EventArgs e)
        {
            if (trackList.SelectedItem is not TrackInfo track) return;
            await StartPreviewForTrack(track);
        }

        private void miQueueEdit_Click(object? sender, EventArgs e)
        {
            if (trackList.SelectedItem is not TrackInfo track) return;

            using var dlg = new TrackEditDlg(track);
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                trackList.Invalidate();
                UpdateMiniPlayerSelection(track);
                LogActivity($"Updated queued track info: {track}", RipPalette.TextSecondary);
            }
        }

        private void miQueuePreview_Click(object? sender, EventArgs e)
        {
            if (trackList.SelectedItem is not TrackInfo track) return;

            string targetUrl = track.IsDirectYouTube
                ? track.SourceUrl
                : $"https://www.youtube.com/results?search_query={Uri.EscapeDataString(track.SearchQuery)}";

            try { Process.Start(new ProcessStartInfo(targetUrl) { UseShellExecute = true }); }
            catch (Exception ex) { MessageBox.Show($"Could not open browser: {ex.Message}", "Ripify", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void miQueueCopy_Click(object? sender, EventArgs e)
        {
            var selected = trackList.SelectedItems.OfType<TrackInfo>().Select(t => t.SearchQuery).ToList();
            if (selected.Count == 0) return;

            try { Clipboard.SetText(string.Join(Environment.NewLine, selected)); } catch { }
        }

        private void miQueueRemove_Click(object? sender, EventArgs e)
        {
            var toRemove = trackList.SelectedItems.OfType<TrackInfo>().ToList();
            if (toRemove.Count == 0) return;

            if (_previewLoadedTrack != null && toRemove.Contains(_previewLoadedTrack))
                StopPreviewPlayback(resetUi: true);

            foreach (TrackInfo t in toRemove)
                trackQueries.Remove(t);

            RefreshFilteredTrackList();
        }

        private void SelectAllQueueTracks()
        {
            int count = trackList.Items.Count;
            if (count == 0) return;

            int topIdx = Math.Clamp(trackList.TopIndex, 0, count - 1);
            _suppressSelectionEvents = true;
            trackList.BeginUpdate();
            try
            {
                SendMessage(trackList.Handle, LB_SETSEL, (nint)1, (nint)(-1));
                trackList.SetSelected(topIdx, true);
                trackList.TopIndex = topIdx;
            }
            finally
            {
                trackList.EndUpdate();
                _suppressSelectionEvents = false;
            }

            UpdateTransportMeta();
            UpdateMiniPlayerSelection(trackList.SelectedItem as TrackInfo);
        }

        private void btnSelectAll_Click(object? sender, EventArgs e)
        {
            SelectAllQueueTracks();
        }

        private void btnSelectNone_Click(object? sender, EventArgs e)
        {
            int topIdx = trackList.TopIndex;
            _suppressSelectionEvents = true;
            trackList.BeginUpdate();
            try
            {
                trackList.ClearSelected();
                if (trackList.Items.Count > 0)
                    trackList.TopIndex = Math.Clamp(topIdx, 0, trackList.Items.Count - 1);
            }
            finally
            {
                trackList.EndUpdate();
                _suppressSelectionEvents = false;
            }

            UpdateTransportMeta();
            UpdateMiniPlayerSelection(null);
        }

        private void btnClearQueue_Click(object? sender, EventArgs e)
        {
            StopPreviewPlayback(resetUi: true);
            txtQueueFilter.Text = string.Empty;
            trackList.Items.Clear();
            trackQueries.Clear();
            _currentCollectionName = string.Empty;
            _taskCounterText = "0/0";
            _percentText = "0%";
            progressBar1.Value = 0;
            progressLbl.Text = "Queue cleared.";
            UpdateQueueUi();
        }

        private void trackList_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_suppressSelectionEvents) return;
            UpdateTransportMeta();
            UpdateMiniPlayerSelection(trackList.SelectedItem as TrackInfo);
        }

        private void lblEmptyQueue_Click(object? sender, EventArgs e)
        {
            playListURL.Base.Focus();
        }

        private void btnRecent_Click(object? sender, EventArgs e)
        {
            if (!cmsRecentLinks.ShowBackedItemsBelow(btnRecent))
            {
                MessageBox.Show("No recent links saved yet. Fetch a Spotify or YouTube link to build your history.", "Recent Links", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSettings_Click(object? sender, EventArgs e)
        {
            using var settings = new Settings();
            settings.ShowDialog(this);
            ReloadUserConfigAndStatus();
            SyncStudioDefaultsFromSettings();
            LogActivity($"Reloaded settings ({appSettings.FormatSummary}, cookies: {CookieHelper.GetDisplayLabel(appSettings.CookieSource)}, {concurrentDownloads} thread(s)).", RipPalette.TextSecondary);
        }

        private void btnOpenOutput_Click(object? sender, EventArgs e)
        {
            string target = !string.IsNullOrWhiteSpace(saveFolder) && Directory.Exists(saveFolder)
                ? saveFolder
                : (!string.IsNullOrWhiteSpace(downloadsPath) && Directory.Exists(downloadsPath) ? downloadsPath : string.Empty);

            if (string.IsNullOrEmpty(target))
            {
                MessageBox.Show("No download folder configured yet. Set one in Settings first.", "Output Folder", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Process.Start(new ProcessStartInfo(target) { UseShellExecute = true });
        }

        private void statusCookies_Click(object? sender, EventArgs e)
        {
            ReloadUserConfigAndStatus();
            PromptCookiesHelper();
        }

        private void btnCopyLog_Click(object? sender, EventArgs e)
        {
            consoleLog.CopyAllToClipboard();
            LogActivity("Copied session activity log to clipboard.", RipPalette.TextSecondary);
        }

        private void btnClearLog_Click(object? sender, EventArgs e)
        {
            consoleLog.Clear();
        }

        private void rowOpenLogFile_Click(object? sender, EventArgs e)
        {
            try
            {
                string logFilePath = ExceptionHandler.GetLogFilePath();
                string target = File.Exists(logFilePath)
                    ? logFilePath
                    : Path.GetDirectoryName(logFilePath) ?? Application.StartupPath;

                Process.Start(new ProcessStartInfo(target) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                ExceptionHandler.LogMessage($"Could not open log file: {ex.Message}");
                MessageBox.Show($"Could not open log file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void rowOpenLogFolder_Click(object? sender, EventArgs e)
        {
            try
            {
                string logFilePath = ExceptionHandler.GetLogFilePath();
                string dir = Path.GetDirectoryName(logFilePath) ?? Application.StartupPath;
                Process.Start(new ProcessStartInfo(dir) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                ExceptionHandler.LogMessage($"Could not open log folder: {ex.Message}");
                MessageBox.Show($"Could not open log folder: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void rowOpenAppFolder_Click(object? sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo(AppDomain.CurrentDomain.BaseDirectory) { UseShellExecute = true });
        }

        private void rowReloadConfig_Click(object? sender, EventArgs e)
        {
            ReloadUserConfigAndStatus();
            LogActivity("Reloaded UserCFG.ini and re-checked cookies status.", RipPalette.StatusOk);
        }

        private async void rowUpdateYtDlp_Click(object? sender, EventArgs e)
        {
            string ytDlpPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "yt-dlp.exe");
            rowUpdateYtDlp.Enabled = false;

            try
            {
                var result = await YtDlpUpdater.CheckAndUpdate(
                    ytDlpPath,
                    forceCheck: true,
                    onStatus: msg => LogActivity(msg, RipPalette.TextPrimary));

                LogActivity(result.Message, result.Updated ? RipPalette.StatusOk : RipPalette.TextSecondary);
                MessageBox.Show(result.Message, "Update yt-dlp", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            finally
            {
                rowUpdateYtDlp.Enabled = true;
            }
        }

        private void btnRipifyGitHub_Click(object? sender, EventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo("https://github.com/V0idpool/Ripify") { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                ExceptionHandler.LogError(ex);
                MessageBox.Show($"Could not open GitHub link: {ex.Message}", "Ripify", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBMAC_Click(object? sender, EventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo("https://buymeacoffee.com/rustforgedev") { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                ExceptionHandler.LogError(ex);
                MessageBox.Show($"Could not open Buy Me a Coffee link: {ex.Message}", "Ripify", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeMiniPlayer()
        {
            _previewPlayer.SetVolume(appSettings.PreviewVolume);
            lblPreviewTime.Text = "00:00 / -00:00";
        }

        private void DisposePreviewResources()
        {
            try
            {
                _previewCts?.Cancel();
                _previewCts?.Dispose();
                _previewCts = null;
                previewPlaybackTimer?.Stop();
                _previewPlayer.Dispose();
                SetMiniPlayerCover(null);
            }
            catch { }
        }

        private void StopPreviewPlayback(bool resetUi = false)
        {
            try { _previewCts?.Cancel(); } catch { }
            previewPlaybackTimer.Stop();
            _previewPlayer.Close();
            _previewLoading = false;
            _previewLoadedTrack = null;

            btnPreviewPlay.Text = "▶";
            btnPreviewStop.Enabled = false;
            miniWaveform.Clear();
            lblPreviewTime.Text = "00:00 / -00:00";

            if (resetUi)
            {
                lblPreviewTitle.Text = "Select a track to preview";
                lblPreviewArtist.Text = "Click ▶ to listen before ripping";
                btnPreviewPlay.Enabled = false;
                SetMiniPlayerCover(null);
            }
            else
            {
                btnPreviewPlay.Enabled = trackList.SelectedItem is TrackInfo;
            }
        }

        private void UpdateMiniPlayerSelection(TrackInfo? track)
        {
            if (track == null)
            {
                if (!_previewPlayer.IsPlaying && !_previewLoading)
                {
                    lblPreviewTitle.Text = "Select a track to preview";
                    lblPreviewArtist.Text = "Click ▶ to listen before ripping";
                    btnPreviewPlay.Enabled = false;
                    SetMiniPlayerCover(null);
                }
                return;
            }

            if (ReferenceEquals(track, _previewLoadedTrack) && (_previewPlayer.IsLoaded || _previewLoading))
            {
                btnPreviewPlay.Enabled = !_previewLoading;
                return;
            }

            if (!_previewPlayer.IsPlaying && !_previewLoading)
            {
                lblPreviewTitle.Text = track.Title;
                lblPreviewArtist.Text = !string.IsNullOrWhiteSpace(track.Artist) ? track.Artist : "Ready to preview";
                btnPreviewPlay.Text = "▶";
                btnPreviewPlay.Enabled = true;
                btnPreviewStop.Enabled = false;
                miniWaveform.Clear();
                lblPreviewTime.Text = track.HasChapterRange
                    ? $"{FormatShortTime(0)} / -{FormatShortTime(track.ChapterEndSeconds!.Value - track.ChapterStartSeconds!.Value)}"
                    : "00:00 / -00:00";

                _ = LoadMiniPlayerCoverAsync(track);
            }
            else
            {
                btnPreviewPlay.Enabled = !_previewLoading;
            }
        }

        private async Task LoadMiniPlayerCoverAsync(TrackInfo track)
        {
            try
            {
                byte[]? bytes = null;
                if (!string.IsNullOrWhiteSpace(track.CoverFilePath) && File.Exists(track.CoverFilePath))
                {
                    bytes = await File.ReadAllBytesAsync(track.CoverFilePath);
                }
                else if (!string.IsNullOrWhiteSpace(track.CoverUrl))
                {
                    bytes = await MetadataHelper.DownloadImageAsBytes(track.CoverUrl);
                }

                if (IsDisposed) return;

                if (ReferenceEquals(trackList.SelectedItem, track) || ReferenceEquals(_previewLoadedTrack, track))
                {
                    SafeUi(() => SetMiniPlayerCover(bytes));
                }
            }
            catch { }
        }

        private void SetMiniPlayerCover(byte[]? imageBytes)
        {
            Image? old = picPreviewCover.Image;
            picPreviewCover.Image = null;
            old?.Dispose();

            if (imageBytes is not { Length: > 0 })
                return;

            try
            {
                using var ms = new MemoryStream(imageBytes);
                using var temp = Image.FromStream(ms);
                picPreviewCover.Image = new Bitmap(temp);
            }
            catch { }
        }

        private async void btnPreviewPlay_Click(object? sender, EventArgs e)
        {
            if (_previewLoading) return;

            TrackInfo? selected = trackList.SelectedItem as TrackInfo;
            if (selected == null && _previewLoadedTrack == null) return;

            if (_previewLoadedTrack != null && (selected == null || ReferenceEquals(selected, _previewLoadedTrack)) && _previewPlayer.IsLoaded)
            {
                if (_previewPlayer.IsPlaying)
                {
                    _previewPlayer.Pause();
                    previewPlaybackTimer.Stop();
                    btnPreviewPlay.Text = "▶";
                }
                else
                {
                    PauseStudioPlayerIfPlaying();
                    if (_previewPlayer.IsPaused)
                        _previewPlayer.PlayOrResume(miniWaveform.PositionSeconds);
                    else
                        _previewPlayer.PlayFrom(miniWaveform.PositionSeconds);

                    previewPlaybackTimer.Start();
                    btnPreviewPlay.Text = "❚❚";
                }
                return;
            }

            if (selected != null)
                await StartPreviewForTrack(selected);
        }

        private async Task StartPreviewForTrack(TrackInfo track)
        {
            PauseStudioPlayerIfPlaying();

            try { _previewCts?.Cancel(); } catch { }
            _previewCts?.Dispose();
            _previewCts = new CancellationTokenSource();
            CancellationToken ct = _previewCts.Token;

            previewPlaybackTimer.Stop();
            _previewPlayer.Close();

            _previewLoadedTrack = track;
            _previewLoading = true;
            btnPreviewPlay.Enabled = false;
            btnPreviewStop.Enabled = true;
            btnPreviewPlay.Text = "…";
            lblPreviewTitle.Text = track.Title;
            lblPreviewArtist.Text = !string.IsNullOrWhiteSpace(track.Artist) ? track.Artist : "Resolving stream...";
            lblPreviewTime.Text = "Loading...";
            miniWaveform.SetLoading(true);
            _ = LoadMiniPlayerCoverAsync(track);

            try
            {
                string videoUrl = track.IsDirectYouTube ? track.SourceUrl : track.ResolvedYouTubeUrl;

                if (string.IsNullOrWhiteSpace(videoUrl))
                {
                    int limit = appSettings.SmartYouTubeMatch ? 6 : 3;
                    string simplified = BuildSimplifiedSearchQuery(track);
                    var candidates = await SearchYouTubeCandidates(track.SearchQuery, limit, ct, simplified);

                    YouTubeSearchCandidate? best = appSettings.SmartYouTubeMatch
                        ? candidates.OrderByDescending(v => MetadataHelper.ScoreYouTubeCandidate(track, v.Title, v.ChannelName, v.Duration)).FirstOrDefault()
                        : candidates.FirstOrDefault();

                    if (best == null)
                        throw new InvalidOperationException("No matching YouTube track found to preview.");

                    videoUrl = best.Url;
                    track.ResolvedYouTubeUrl = videoUrl;

                    if (string.IsNullOrWhiteSpace(track.CoverUrl) && string.IsNullOrWhiteSpace(track.CoverFilePath) && !string.IsNullOrWhiteSpace(best.ThumbnailUrl))
                    {
                        track.CoverUrl = best.ThumbnailUrl;
                        _ = LoadMiniPlayerCoverAsync(track);
                    }
                }

                WaveformLoadResult result = await AudioStudioEngine.DownloadAndDecodePreview(videoUrl, appSettings, 220, ct);
                ct.ThrowIfCancellationRequested();

                _previewPlayer.Load(result.PreviewWavPath);
                _previewPlayer.SetVolume(sldPreviewVolume.Value);
                miniWaveform.SetWaveform(result.Peaks, result.DurationSeconds);

                double startPos = track.HasChapterRange ? Math.Clamp(track.ChapterStartSeconds!.Value, 0, result.DurationSeconds) : 0;
                miniWaveform.PositionSeconds = startPos;
                _previewPlayer.PlayFrom(startPos);

                _previewLoading = false;
                btnPreviewPlay.Enabled = true;
                btnPreviewStop.Enabled = true;
                btnPreviewPlay.Text = "❚❚";
                lblPreviewArtist.Text = !string.IsNullOrWhiteSpace(track.Artist) ? track.Artist : "Playing preview";
                UpdatePreviewTimeLabel(startPos, result.DurationSeconds);
                previewPlaybackTimer.Start();
            }
            catch (OperationCanceledException)
            {
                _previewLoading = false;
            }
            catch (Exception ex)
            {
                _previewLoading = false;
                miniWaveform.Clear();
                btnPreviewPlay.Text = "▶";
                btnPreviewPlay.Enabled = trackList.SelectedItem is TrackInfo;
                btnPreviewStop.Enabled = false;
                lblPreviewTime.Text = "00:00 / -00:00";
                lblPreviewArtist.Text = "Preview failed (check Session log)";
                LogActivity($"Preview failed for '{track}': {ex.Message}", RipPalette.StatusWarn);
            }
        }

        private void btnPreviewStop_Click(object? sender, EventArgs e)
        {
            StopPreviewPlayback(resetUi: false);
            UpdateMiniPlayerSelection(trackList.SelectedItem as TrackInfo);
        }

        private void miniWaveform_SeekRequested(object? sender, double seconds)
        {
            if (!_previewPlayer.IsLoaded) return;
            _previewPlayer.Seek(seconds);
            UpdatePreviewTimeLabel(seconds, miniWaveform.DurationSeconds);
        }

        private void previewPlaybackTimer_Tick(object? sender, EventArgs e)
        {
            if (!_previewPlayer.IsLoaded)
            {
                previewPlaybackTimer.Stop();
                btnPreviewPlay.Text = "▶";
                return;
            }

            double pos = _previewPlayer.GetPositionSeconds();
            double dur = miniWaveform.DurationSeconds;
            miniWaveform.PositionSeconds = pos;
            UpdatePreviewTimeLabel(pos, dur);

            bool hitChapterEnd = _previewLoadedTrack is { HasChapterRange: true } &&
                                 pos >= _previewLoadedTrack.ChapterEndSeconds!.Value;

            if (hitChapterEnd || !_previewPlayer.IsPlaying)
            {
                previewPlaybackTimer.Stop();
                _previewPlayer.Pause();
                btnPreviewPlay.Text = "▶";
            }
        }

        private void UpdatePreviewTimeLabel(double currentSec, double totalSec)
        {
            double remaining = Math.Max(0, totalSec - currentSec);
            lblPreviewTime.Text = $"{FormatShortTime(currentSec)} / -{FormatShortTime(remaining)}";
        }

        private void sldPreviewVolume_ValueChanged(object? sender, EventArgs e)
        {
            _previewPlayer.SetVolume(sldPreviewVolume.Value);
            if (!_syncingVolumes)
            {
                appSettings.PreviewVolume = sldPreviewVolume.Value;
                appSettings.Save();
            }
        }

        private void PausePreviewPlayerIfPlaying()
        {
            if (_previewPlayer.IsPlaying)
            {
                _previewPlayer.Pause();
                previewPlaybackTimer.Stop();
                btnPreviewPlay.Text = "▶";
            }
        }

        private void InitializeStudioTab()
        {
            cmbStudioFx.SelectedIndex = 0;
            SyncStudioDefaultsFromSettings();
        }

        private void SyncStudioDefaultsFromSettings()
        {
            cmbStudioFormat.SelectedIndex = appSettings.FileExtension switch
            {
                "m4a" => 1,
                "flac" => 2,
                "wav" => 3,
                "opus" => 4,
                _ => 0
            };

            cmbStudioBitrate.SelectedIndex = appSettings.AudioBitrate switch
            {
                "256k" => 1,
                "192k" => 2,
                "128k" => 3,
                _ => 0
            };

            UpdateStudioBitrateState();
        }

        private void DisposeStudioResources()
        {
            try
            {
                studioPlaybackTimer?.Stop();
                _studioPlayer.Dispose();
                AudioStudioEngine.CleanupTempPreviews();
            }
            catch { }
        }

        private void PauseStudioPlayerIfPlaying()
        {
            if (_studioPlayer.IsPlaying)
            {
                _studioPlayer.Pause();
                studioPlaybackTimer.Stop();
                btnStudioPlay.Text = "▶ Play";
            }
        }

        private void sldStudioVolume_ValueChanged(object? sender, EventArgs e)
        {
            _studioPlayer.SetVolume(sldStudioVolume.Value);
            if (!_syncingVolumes)
            {
                appSettings.StudioVolume = sldStudioVolume.Value;
                appSettings.Save();
            }
        }

        private void UpdateStudioBitrateState()
        {
            bool lossless = cmbStudioFormat.SelectedIndex is 2 or 3;
            cmbStudioBitrate.Enabled = !lossless;
        }

        private string GetSelectedStudioFormat() => cmbStudioFormat.SelectedIndex switch
        {
            1 => "m4a",
            2 => "flac",
            3 => "wav",
            4 => "opus",
            _ => "mp3"
        };

        private string GetSelectedStudioBitrate() => cmbStudioBitrate.SelectedIndex switch
        {
            1 => "256k",
            2 => "192k",
            3 => "128k",
            _ => "320k"
        };

        private void SetStudioBusy(bool busy, string? statusText = null)
        {
            _studioBusy = busy;
            bool hasFile = !string.IsNullOrWhiteSpace(_studioCurrentFile) && File.Exists(_studioCurrentFile);

            btnStudioOpen.Enabled = !busy;
            btnStudioLoadLast.Enabled = !busy;
            btnStudioBatchRun.Enabled = !busy;
            btnStudioPlay.Enabled = !busy && hasFile && _studioPlayer.IsLoaded;
            btnStudioStop.Enabled = !busy && hasFile && _studioPlayer.IsLoaded;
            btnStudioResetTrim.Enabled = !busy && hasFile && studioWaveform.DurationSeconds > 0;
            btnStudioCoverFile.Enabled = !busy && hasFile;
            btnStudioCoverClear.Enabled = !busy && hasFile;
            btnStudioSaveTags.Enabled = !busy && hasFile;
            btnStudioRenameFromTags.Enabled = !busy && hasFile;
            btnStudioExport.Enabled = !busy && hasFile;
            btnStudioPreviewFx.Enabled = !busy && hasFile;
            btnStudioClearFx.Enabled = !busy && hasFile && (_studioFxPreviewActive || HasAnyStudioFilterSelected());
            if (statusText != null)
                lblStudioStatus.Text = statusText;
        }

        private async Task LoadAudioFileIntoStudio(string filePath)
        {
            if (_studioBusy || string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                return;

            studioPlaybackTimer.Stop();
            _studioPlayer.Close();
            btnStudioPlay.Text = "▶ Play";

            _studioCurrentFile = filePath;
            lblStudioFile.Text = Path.GetFileName(filePath);
            lblStudioFile.ForeColor = RipPalette.TextPrimary;
            lblTagStatus.Text = string.Empty;
            prgStudio.Value = 20;

            SetStudioBusy(true, $"Decoding waveform: {Path.GetFileName(filePath)}...");

            try
            {
                var result = await AudioStudioEngine.DecodeForStudio(filePath, 480);

                _studioPlayer.Load(result.PreviewWavPath);
                _studioPlayer.SetVolume(sldStudioVolume.Value);
                studioWaveform.SetWaveform(result.Peaks, result.DurationSeconds);
                _studioFxPreviewActive = false;
                _studioOrigDuration = result.DurationSeconds;
                _studioOrigTrimStart = 0;
                _studioOrigTrimEnd = result.DurationSeconds;

                LocalAudioTags tags = MetadataHelper.ReadTagsFromFile(filePath);
                txtTagTitle.Text = tags.Title;
                txtTagArtist.Text = tags.Artist;
                txtTagAlbum.Text = tags.Album;
                txtTagGenre.Text = tags.Genre;
                numTagTrack.Value = Math.Clamp(tags.TrackNumber, (int)numTagTrack.Minimum, (int)numTagTrack.Maximum);
                _studioCoverBytes = tags.CoverArtBytes;
                _studioCoverCleared = false;
                SetStudioCoverPreview(_studioCoverBytes);

                string ext = Path.GetExtension(filePath).TrimStart('.').ToLowerInvariant();
                cmbStudioFormat.SelectedIndex = ext switch
                {
                    "m4a" => 1,
                    "flac" => 2,
                    "wav" => 3,
                    "opus" => 4,
                    _ => 0
                };
                UpdateStudioBitrateState();

                prgStudio.Value = 0;
                LogActivity($"Studio loaded: {Path.GetFileName(filePath)} ({TimeSpan.FromSeconds(result.DurationSeconds):mm\\:ss})", RipPalette.TextPrimary);
                SetStudioBusy(false, $"Loaded: {Path.GetFileName(filePath)} | Space: Play, I/O: Trim, Arrows: Seek");
            }
            catch (Exception ex)
            {
                _studioCurrentFile = string.Empty;
                studioWaveform.Clear();
                prgStudio.Value = 0;
                lblStudioFile.Text = "No audio file loaded";
                lblStudioFile.ForeColor = RipPalette.TextSecondary;
                LogActivity($"Studio decode error: {ex.Message}", RipPalette.VinylRedBright);
                SetStudioBusy(false, $"Could not load file: {ex.Message}");
                MessageBox.Show($"Could not decode audio file:\n{ex.Message}", "Ripify Studio", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetStudioCoverPreview(byte[]? imageBytes)
        {
            Image? old = picStudioCover.Image;
            picStudioCover.Image = null;
            old?.Dispose();

            if (imageBytes is not { Length: > 0 })
                return;

            try
            {
                using var ms = new MemoryStream(imageBytes);
                using var temp = Image.FromStream(ms);
                picStudioCover.Image = new Bitmap(temp);
            }
            catch { }
        }

        private void Studio_DragEnter(object? sender, DragEventArgs e)
        {
            if (e.Data != null && e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy;
        }

        private async void Studio_DragDrop(object? sender, DragEventArgs e)
        {
            if (e.Data?.GetData(DataFormats.FileDrop) is not string[] files || files.Length == 0)
                return;

            string first = files.FirstOrDefault(f => File.Exists(f)) ?? string.Empty;
            if (!string.IsNullOrEmpty(first))
                await LoadAudioFileIntoStudio(first);
        }

        private async void btnStudioOpen_Click(object? sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(downloadsPath) && Directory.Exists(downloadsPath))
                ofdStudioAudio.InitialDirectory = downloadsPath;

            if (ofdStudioAudio.ShowDialog(this) == DialogResult.OK)
                await LoadAudioFileIntoStudio(ofdStudioAudio.FileName);
        }

        private async void btnStudioLoadLast_Click(object? sender, EventArgs e)
        {
            string candidate = _lastDownloadedFile;

            if (string.IsNullOrWhiteSpace(candidate) || !File.Exists(candidate))
            {
                string searchDir = !string.IsNullOrWhiteSpace(saveFolder) && Directory.Exists(saveFolder)
                    ? saveFolder
                    : (!string.IsNullOrWhiteSpace(downloadsPath) && Directory.Exists(downloadsPath) ? downloadsPath : string.Empty);

                if (!string.IsNullOrEmpty(searchDir))
                {
                    string[] exts = { ".mp3", ".m4a", ".flac", ".wav", ".opus" };
                    candidate = Directory.EnumerateFiles(searchDir, "*.*", SearchOption.TopDirectoryOnly)
                        .Where(f => exts.Contains(Path.GetExtension(f).ToLowerInvariant()))
                        .OrderByDescending(File.GetLastWriteTimeUtc)
                        .FirstOrDefault() ?? string.Empty;
                }
            }

            if (string.IsNullOrWhiteSpace(candidate) || !File.Exists(candidate))
            {
                MessageBox.Show("No recent downloaded audio file found yet. Rip a track or click Open Audio.", "Ripify Studio", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            await LoadAudioFileIntoStudio(candidate);
        }

        private void btnStudioPlay_Click(object? sender, EventArgs e)
        {
            if (!_studioPlayer.IsLoaded) return;

            if (_studioPlayer.IsPlaying)
            {
                _studioPlayer.Pause();
                studioPlaybackTimer.Stop();
                btnStudioPlay.Text = "▶ Play";
            }
            else
            {
                PausePreviewPlayerIfPlaying();

                double pos = studioWaveform.PositionSeconds;
                if (pos < studioWaveform.TrimStartSeconds || pos >= studioWaveform.TrimEndSeconds - 0.1)
                {
                    pos = studioWaveform.TrimStartSeconds;
                    studioWaveform.PositionSeconds = pos;
                    _studioPlayer.PlayFrom(pos);
                }
                else if (_studioPlayer.IsPaused)
                {
                    _studioPlayer.PlayOrResume(pos);
                }
                else
                {
                    _studioPlayer.PlayFrom(pos);
                }

                studioPlaybackTimer.Start();
                btnStudioPlay.Text = "❚❚ Pause";
            }
        }

        private void btnStudioStop_Click(object? sender, EventArgs e)
        {
            if (!_studioPlayer.IsLoaded) return;
            studioPlaybackTimer.Stop();
            _studioPlayer.Stop();
            studioWaveform.PositionSeconds = studioWaveform.TrimStartSeconds;
            btnStudioPlay.Text = "▶ Play";
        }

        private void btnStudioResetTrim_Click(object? sender, EventArgs e)
        {
            studioWaveform.ResetTrim();
            lblStudioStatus.Text = "Trim markers reset to full track length.";
        }

        private void studioWaveform_SeekRequested(object? sender, double seconds)
        {
            if (!_studioPlayer.IsLoaded) return;
            _studioPlayer.Seek(seconds);
        }

        private void studioWaveform_TrimRangeChanged(object? sender, EventArgs e)
        {
            if (!_studioFxPreviewActive)
            {
                _studioOrigTrimStart = studioWaveform.TrimStartSeconds;
                _studioOrigTrimEnd = studioWaveform.TrimEndSeconds;
            }

            if (studioWaveform.HasActiveTrim)
            {
                double kept = Math.Max(0, studioWaveform.TrimEndSeconds - studioWaveform.TrimStartSeconds);
                lblStudioStatus.Text = $"Trim active | keeping {TimeSpan.FromSeconds(kept):mm\\:ss\\.f} of track.";
            }
        }

        private void studioPlaybackTimer_Tick(object? sender, EventArgs e)
        {
            if (!_studioPlayer.IsLoaded)
            {
                studioPlaybackTimer.Stop();
                btnStudioPlay.Text = "▶ Play";
                return;
            }

            double pos = _studioPlayer.GetPositionSeconds();
            studioWaveform.PositionSeconds = pos;

            bool hitTrimEnd = studioWaveform.TrimEndSeconds > 0 && pos >= studioWaveform.TrimEndSeconds;
            if (hitTrimEnd || !_studioPlayer.IsPlaying)
            {
                studioPlaybackTimer.Stop();
                _studioPlayer.Pause();
                if (hitTrimEnd)
                    studioWaveform.PositionSeconds = studioWaveform.TrimStartSeconds;
                btnStudioPlay.Text = "▶ Play";
            }
        }

        private void cmbStudioFormat_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateStudioBitrateState();
        }

        private void btnStudioCoverFile_Click(object? sender, EventArgs e)
        {
            if (ofdStudioCover.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                _studioCoverBytes = File.ReadAllBytes(ofdStudioCover.FileName);
                _studioCoverCleared = false;
                SetStudioCoverPreview(_studioCoverBytes);
                lblTagStatus.Text = "Cover loaded | click Save Tags.";
                lblTagStatus.ForeColor = RipPalette.TextSecondary;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not read image: {ex.Message}", "Ripify Studio", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStudioCoverClear_Click(object? sender, EventArgs e)
        {
            _studioCoverBytes = null;
            _studioCoverCleared = true;
            SetStudioCoverPreview(null);
            lblTagStatus.Text = "Cover cleared | click Save Tags.";
            lblTagStatus.ForeColor = RipPalette.TextSecondary;
        }

        private void btnStudioSaveTags_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_studioCurrentFile) || !File.Exists(_studioCurrentFile))
                return;

            if (Path.GetExtension(_studioCurrentFile).Equals(".wav", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("WAV files have limited ID3 support. Export as MP3, FLAC, or M4A to embed full tags and cover art.", "Ripify Studio", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                MetadataHelper.AddTagsToFile(
                    _studioCurrentFile,
                    txtTagTitle.Text.Trim(),
                    txtTagArtist.Text.Trim(),
                    txtTagAlbum.Text.Trim(),
                    _studioCoverBytes,
                    (int)numTagTrack.Value,
                    txtTagGenre.Text.Trim(),
                    clearPicturesIfNull: _studioCoverCleared);

                lblTagStatus.Text = "Tags saved!";
                lblTagStatus.ForeColor = RipPalette.StatusOk;
                LogActivity($"Saved tags to: {Path.GetFileName(_studioCurrentFile)}", RipPalette.StatusOk);
            }
            catch (Exception ex)
            {
                lblTagStatus.Text = "Tag save failed.";
                lblTagStatus.ForeColor = RipPalette.VinylRedBright;
                MessageBox.Show($"Could not save tags:\n{ex.Message}", "Ripify Studio", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStudioRenameFromTags_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_studioCurrentFile) || !File.Exists(_studioCurrentFile))
                return;

            string title = txtTagTitle.Text.Trim();
            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Enter a song Title before renaming the file.", "Rename File", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var tempTrack = new TrackInfo
            {
                Title = title,
                Artist = txtTagArtist.Text.Trim(),
                TrackNumber = (int)numTagTrack.Value
            };

            string dir = Path.GetDirectoryName(_studioCurrentFile)!;
            string ext = Path.GetExtension(_studioCurrentFile);
            string newBase = MetadataHelper.BuildFileNameFromPattern(tempTrack, appSettings.FileNamePattern);
            string newPath = Path.Combine(dir, $"{newBase}{ext}");

            if (newPath.Equals(_studioCurrentFile, StringComparison.OrdinalIgnoreCase))
            {
                lblTagStatus.Text = "Filename already matches tags.";
                lblTagStatus.ForeColor = RipPalette.TextSecondary;
                return;
            }

            try
            {
                File.Move(_studioCurrentFile, newPath, overwrite: false);
                _studioCurrentFile = newPath;
                lblStudioFile.Text = Path.GetFileName(newPath);
                lblTagStatus.Text = $"Renamed -> {Path.GetFileName(newPath)}";
                lblTagStatus.ForeColor = RipPalette.StatusOk;
                LogActivity($"Renamed studio file -> {Path.GetFileName(newPath)}", RipPalette.StatusOk);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not rename file:\n{ex.Message}", "Rename File", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnStudioExport_Click(object? sender, EventArgs e)
        {
            if (_studioBusy || string.IsNullOrWhiteSpace(_studioCurrentFile) || !File.Exists(_studioCurrentFile))
                return;

            string outExt = GetSelectedStudioFormat();
            string dir = Path.GetDirectoryName(_studioCurrentFile)!;
            string baseName = Path.GetFileNameWithoutExtension(_studioCurrentFile);

            string outputPath = tglStudioOverwrite.Checked
                ? Path.Combine(dir, $"{baseName}.{outExt}")
                : Path.Combine(dir, $"{baseName}_studio.{outExt}");

            studioPlaybackTimer.Stop();
            _studioPlayer.Pause();
            btnStudioPlay.Text = "▶ Play";

            var opts = new AudioProcessOptions
            {
                InputPath = _studioCurrentFile,
                OutputPath = outputPath,
                OutputFormat = outExt,
                Bitrate = GetSelectedStudioBitrate(),
                TrimStartSeconds = _studioFxPreviewActive ? _studioOrigTrimStart : studioWaveform.TrimStartSeconds,
                TrimEndSeconds = _studioFxPreviewActive ? _studioOrigTrimEnd : studioWaveform.TrimEndSeconds,
                TotalDurationSeconds = _studioFxPreviewActive ? _studioOrigDuration : studioWaveform.DurationSeconds,
                NormalizeLoudness = tglStudioNormalize.Checked,
                TrimSilence = tglStudioSilence.Checked,
                FadeInSeconds = (double)numStudioFadeIn.Value,
                FadeOutSeconds = (double)numStudioFadeOut.Value,
                FxPreset = cmbStudioFx.SelectedItem?.ToString() ?? "None",
                PreserveTags = true
            };

            prgStudio.Maximum = 100;
            prgStudio.Value = 35;
            SetStudioBusy(true, $"Processing {Path.GetFileName(outputPath)} with FFmpeg...");

            var (success, err) = await AudioStudioEngine.ProcessAudio(opts);

            if (success)
            {
                prgStudio.Value = 100;
                LogActivity($"Studio exported: {Path.GetFileName(outputPath)} ({outExt.ToUpperInvariant()}, FX: {opts.FxPreset})", RipPalette.StatusOk);
                SetStudioBusy(false, $"Exported: {Path.GetFileName(outputPath)}");

                if (outputPath.Equals(_studioCurrentFile, StringComparison.OrdinalIgnoreCase))
                {
                    await LoadAudioFileIntoStudio(outputPath);
                    lblStudioStatus.Text = $"Updated & reloaded: {Path.GetFileName(outputPath)}";
                }
                else
                {
                    var toast = new ToastForm($"Saved {Path.GetFileName(outputPath)}");
                    Rectangle wa = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1920, 1080);
                    toast.ShowAt(new Point((wa.Width - toast.Width) / 2, (wa.Height - toast.Height) / 2));
                }
            }
            else
            {
                prgStudio.Value = 0;
                LogActivity($"Studio export failed: {err}", RipPalette.VinylRedBright);
                SetStudioBusy(false, $"Export failed: {err}");
                MessageBox.Show($"FFmpeg export failed:\n{err}", "Ripify Studio", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnStudioBatchRun_Click(object? sender, EventArgs e)
        {
            if (_studioBusy) return;

            if (!string.IsNullOrWhiteSpace(downloadsPath) && Directory.Exists(downloadsPath))
                ofdStudioBatch.InitialDirectory = downloadsPath;

            if (ofdStudioBatch.ShowDialog(this) != DialogResult.OK || ofdStudioBatch.FileNames.Length == 0)
                return;

            string[] files = ofdStudioBatch.FileNames;
            string outExt = GetSelectedStudioFormat();
            string bitrate = GetSelectedStudioBitrate();
            string fxPreset = cmbStudioFx.SelectedItem?.ToString() ?? "None";
            bool normalize = tglStudioNormalize.Checked;
            bool silence = tglStudioSilence.Checked;
            bool overwrite = tglStudioOverwrite.Checked;
            double fadeIn = (double)numStudioFadeIn.Value;
            double fadeOut = (double)numStudioFadeOut.Value;

            prgStudio.Maximum = files.Length;
            prgStudio.Value = 0;
            SetStudioBusy(true, $"Batch processing 0/{files.Length} file(s)...");
            LogActivity($"Studio batch started: {files.Length} file(s) -> {outExt.ToUpperInvariant()} (FX: {fxPreset}, Norm: {normalize}, Silence: {silence})", RipPalette.TextPrimary);

            int okCount = 0;
            int failCount = 0;

            for (int i = 0; i < files.Length; i++)
            {
                string src = files[i];
                string dir = Path.GetDirectoryName(src)!;
                string baseName = Path.GetFileNameWithoutExtension(src);
                string dst = overwrite
                    ? Path.Combine(dir, $"{baseName}.{outExt}")
                    : Path.Combine(dir, $"{baseName}_studio.{outExt}");

                lblStudioStatus.Text = $"Batch ({i + 1}/{files.Length}): {Path.GetFileName(src)}";

                var (success, err) = await AudioStudioEngine.ProcessAudio(new AudioProcessOptions
                {
                    InputPath = src,
                    OutputPath = dst,
                    OutputFormat = outExt,
                    Bitrate = bitrate,
                    NormalizeLoudness = normalize,
                    TrimSilence = silence,
                    FadeInSeconds = fadeIn,
                    FadeOutSeconds = fadeOut,
                    FxPreset = fxPreset,
                    PreserveTags = true
                });

                if (success)
                {
                    okCount++;
                    LogActivity($"Batch saved: {Path.GetFileName(dst)}", RipPalette.StatusOk);
                }
                else
                {
                    failCount++;
                    LogActivity($"Batch failed ({Path.GetFileName(src)}): {err}", RipPalette.VinylRedBright);
                }

                prgStudio.Value = i + 1;
            }

            SetStudioBusy(false, $"Batch complete: {okCount} succeeded, {failCount} failed.");
            MessageBox.Show($"Batch processing complete.\n\nSucceeded: {okCount}\nFailed: {failCount}", "Ripify Studio", MessageBoxButtons.OK,
                failCount > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
        }

        private bool HasAnyStudioFilterSelected() =>
            cmbStudioFx.SelectedIndex > 0 ||
            tglStudioNormalize.Checked ||
            tglStudioSilence.Checked ||
            numStudioFadeIn.Value > 0 ||
            numStudioFadeOut.Value > 0 ||
            studioWaveform.HasActiveTrim;

        private async void btnStudioPreviewFx_Click(object? sender, EventArgs e)
        {
            if (_studioBusy || string.IsNullOrWhiteSpace(_studioCurrentFile) || !File.Exists(_studioCurrentFile))
                return;

            if (!_studioFxPreviewActive)
            {
                _studioOrigTrimStart = studioWaveform.TrimStartSeconds;
                _studioOrigTrimEnd = studioWaveform.TrimEndSeconds;
            }

            string fxName = cmbStudioFx.SelectedItem?.ToString() ?? "None";
            var opts = new AudioProcessOptions
            {
                InputPath = _studioCurrentFile,
                TrimStartSeconds = _studioOrigTrimStart,
                TrimEndSeconds = _studioOrigTrimEnd,
                TotalDurationSeconds = _studioOrigDuration,
                NormalizeLoudness = tglStudioNormalize.Checked,
                TrimSilence = tglStudioSilence.Checked,
                FadeInSeconds = (double)numStudioFadeIn.Value,
                FadeOutSeconds = (double)numStudioFadeOut.Value,
                FxPreset = fxName
            };

            studioPlaybackTimer.Stop();
            _studioPlayer.Close();
            btnStudioPlay.Text = "▶ Play";
            prgStudio.Maximum = 100;
            prgStudio.Value = 40;
            SetStudioBusy(true, $"Rendering live filter preview ({fxName})...");

            try
            {
                var result = await AudioStudioEngine.RenderStudioFilterPreview(opts, 480);

                _studioFxPreviewActive = true;
                _studioPlayer.Load(result.PreviewWavPath);
                _studioPlayer.SetVolume(sldStudioVolume.Value);
                studioWaveform.SetWaveform(result.Peaks, result.DurationSeconds);

                PausePreviewPlayerIfPlaying();
                _studioPlayer.PlayFrom(0);
                studioPlaybackTimer.Start();
                btnStudioPlay.Text = "❚❚ Pause";

                prgStudio.Value = 0;
                LogActivity($"Studio filter preview applied (FX: {fxName}, Norm: {opts.NormalizeLoudness}, Silence: {opts.TrimSilence}).", RipPalette.StatusOk);
                SetStudioBusy(false, $"Filters applied (live preview) | Click Remove Filters to revert or Apply & Export to save.");
            }
            catch (Exception ex)
            {
                prgStudio.Value = 0;
                LogActivity($"Studio filter preview failed: {ex.Message}", RipPalette.VinylRedBright);
                SetStudioBusy(false, $"Filter preview failed: {ex.Message}");
                MessageBox.Show($"Could not preview filters:\n{ex.Message}", "Ripify Studio", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnStudioClearFx_Click(object? sender, EventArgs e)
        {
            if (_studioBusy || string.IsNullOrWhiteSpace(_studioCurrentFile) || !File.Exists(_studioCurrentFile))
                return;

            cmbStudioFx.SelectedIndex = 0;
            tglStudioNormalize.Checked = false;
            tglStudioSilence.Checked = false;
            numStudioFadeIn.Value = 0;
            numStudioFadeOut.Value = 0;

            if (_studioFxPreviewActive)
            {
                double restoreStart = _studioOrigTrimStart;
                double restoreEnd = _studioOrigTrimEnd;

                await LoadAudioFileIntoStudio(_studioCurrentFile);

                if (restoreEnd > restoreStart + 0.5 && restoreEnd <= studioWaveform.DurationSeconds)
                {
                    studioWaveform.TrimStartSeconds = restoreStart;
                    studioWaveform.TrimEndSeconds = restoreEnd;
                }

                lblStudioStatus.Text = "Filters removed | restored clean original audio.";
            }
            else
            {
                lblStudioStatus.Text = "Filter settings reset to None.";
                SetStudioBusy(false);
            }
        }
    }
}