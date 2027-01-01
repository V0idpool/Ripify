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
using System.Threading.Tasks;
using System.Windows.Forms;
using YoutubeExplode;

namespace Ripify
{
    public partial class MainForm : Form
    {
        public static MainForm Instance { get; private set; } = null!;
        public static readonly object GdiPlusLock = new object();

        private readonly List<TrackInfo> trackQueries = new();
        private readonly List<TrackInfo> failedTrackQueries = new();
        private CancellationTokenSource? cts;
        private CancellationTokenSource? _fetchCts;
        private RecentFilesManager? recentLinkManager;
        private AppSettings appSettings = new();
        private readonly YouTubeSearchService _searchService = new();
        private CancellationTokenSource? _studioBatchCts;
        private bool _studioTagsDirty;
        private bool _loadingStudioTags;
        private long _lastRowInvalidateTick;
        public int concurrentDownloads = 1;
        public string downloadsPath = string.Empty;
        public string saveFolder = string.Empty;
        private string _currentCollectionName = string.Empty;
        private string _currentSourceUrl = string.Empty;
        private List<PinnedPlaylist> _pinnedPlaylists = new();
        private string _lastDownloadedFile = string.Empty;
        private string _taskCounterText = "0/0";
        private string _percentText = "0%";
        private readonly StudioAudioPlayer _previewPlayer = new();
        private CancellationTokenSource? _previewCts;
        private TrackInfo? _previewLoadedTrack;
        private bool _previewLoading;
        private bool _previewIsLocalFile;
        private bool _syncingVolumes;
        private bool _suppressSelectionEvents;
        private bool _suppressFilterEvents;
        private bool _volumeSavePending;
        private bool _queueSavePending;
        private bool _pickingMatch;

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

        private readonly string exeFfmpeg = AppPaths.FfmpegPath;
        private readonly string ffmpegFolder = AppPaths.BaseDirectory;
        private readonly string exeFfprobe = AppPaths.FfprobePath;
        private readonly string cookiesPath = AppPaths.CookiesPath;
        private static readonly Regex YtDlpPercentRegex = new(@"\[download\]\s+(\d+(?:\.\d+)?)%", RegexOptions.Compiled);
        private static readonly Regex MultiSpaceRegex = new(@"\s{2,}", RegexOptions.Compiled);
        private static readonly Regex LeadingTrackNumRegex = new(@"^\d{1,3}[\.\s]+", RegexOptions.Compiled);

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

        private void volumeSaveTimer_Tick(object? sender, EventArgs e)
        {
            FlushPendingVolumeSave();
        }

        private void filterDebounceTimer_Tick(object? sender, EventArgs e)
        {
            filterDebounceTimer.Stop();
            RefreshFilteredTrackList();
        }

        private void queueSaveTimer_Tick(object? sender, EventArgs e)
        {
            FlushPendingQueueSave();
        }

        private async void MainForm_Load(object? sender, EventArgs e)
        {
            Version? currentVersion = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;
            string versionString = currentVersion != null ? $"{currentVersion.Major}.{currentVersion.Minor}" : "2.0";

            Text = $"Ripify v{versionString}";
            tabQueue.Selected = true;
            ripWindow.VersionText = versionString;

            string baseDir = AppPaths.BaseDirectory;
            string ytdlpExePath = AppPaths.YtDlpPath;
            string qjscExePath = AppPaths.QjsPath;

            _ = Task.Run(() =>
            {
                YtDlpUpdater.CleanupOldBinaries(baseDir);
                AudioStudioEngine.CleanupTempPreviews();
            });

            recentLinkManager = new RecentFilesManager(cmsRecentLinks.BackingMenuItem, link =>
            {
                playListURL.Text = link;
                tabQueue.Selected = true;
            });

            ReloadUserConfigAndStatus();
            InitializeStudioTab();
            InitializeMiniPlayer();
            RestoreSavedQueue();
            UpdateQueueUi();

            var bundled = new (string Resource, string Target, string Label)[]
            {
                ("Ripify.Executables.yt-dlp.exe", ytdlpExePath, "yt-dlp.exe"),
                ("Ripify.Executables.qjs.exe", qjscExePath, "qjs.exe"),
                ("Ripify.Executables.ffmpeg.exe", exeFfmpeg, "ffmpeg.exe"),
                ("Ripify.Executables.ffprobe.exe", exeFfprobe, "ffprobe.exe")
            };

            var toExtract = bundled.Where(b => !File.Exists(b.Target)).ToList();
            var missingBinaries = new List<string>();

            if (toExtract.Count > 0)
            {
                SetToolControlsEnabled(false);
                try
                {
                    foreach (var item in toExtract)
                    {
                        if (IsDisposed || Disposing) return;
                        progressLbl.Text = $"Extracting {item.Label} (first run)...";
                        try
                        {
                            bool ok = await SaveFiles.SaveToDiskAsync(item.Resource, item.Target);
                            if (!ok)
                                missingBinaries.Add(item.Label);
                        }
                        catch (Exception ex)
                        {
                            ExceptionHandler.LogError(ex);
                            missingBinaries.Add($"{item.Label} ({ex.Message})");
                        }
                    }
                }
                finally
                {
                    if (!IsDisposed && !Disposing)
                    {
                        SetToolControlsEnabled(true);
                        progressLbl.Text = "Ready";
                    }
                }
            }

            if (IsDisposed || Disposing) return;

            LogActivity($"Ripify v{versionString} ready ({appSettings.FormatSummary}, cookies: {CookieHelper.GetDisplayLabel(appSettings.CookieSource)}).", RipPalette.TextPrimary);

            if (missingBinaries.Count > 0)
            {
                LogActivity($"Warning: could not extract embedded binary/binaries: {string.Join(", ", missingBinaries)}.", RipPalette.StatusWarn);
            }

            if (appSettings.CheckUpdatesOnStart)
            {
                _ = Updates.CheckForUpdates();
            }
        }

        private void SetToolControlsEnabled(bool enabled)
        {
            fetchBTN.Enabled = enabled;
            btnSyncPlaylist.Enabled = enabled;
            downloadSelected.Enabled = enabled;
            btnStudioOpen.Enabled = enabled;
            btnStudioLoadLast.Enabled = enabled;
            btnStudioBatchRun.Enabled = enabled;
            rowUpdateYtDlp.Enabled = enabled;
        }

        private void ScheduleVolumeSave()
        {
            _volumeSavePending = true;
            volumeSaveTimer.Stop();
            volumeSaveTimer.Start();
        }

        private void FlushPendingVolumeSave()
        {
            if (!_volumeSavePending) return;
            _volumeSavePending = false;
            volumeSaveTimer.Stop();
            try
            {
                appSettings.Save();
            }
            catch (Exception ex)
            {
                ExceptionHandler.LogError(ex);
            }
        }

        private void ClearQueueFilterImmediate()
        {
            filterDebounceTimer.Stop();
            if (txtQueueFilter.Text.Length == 0) return;
            _suppressFilterEvents = true;
            try
            {
                txtQueueFilter.Text = string.Empty;
            }
            finally
            {
                _suppressFilterEvents = false;
            }
        }

        private void ScheduleQueueSave()
        {
            if (!appSettings.PersistQueue || IsDisposed || Disposing) return;
            _queueSavePending = true;
            SafeUi(() =>
            {
                queueSaveTimer.Stop();
                queueSaveTimer.Start();
            });
        }

        private void FlushPendingQueueSave()
        {
            if (!_queueSavePending) return;
            _queueSavePending = false;
            try { queueSaveTimer.Stop(); } catch { }
            if (!appSettings.PersistQueue) return;

            var snapshot = trackQueries.ToList();
            string collection = _currentCollectionName;
            string sourceUrl = _currentSourceUrl;
            QueueStateStore.Save(collection, snapshot, sourceUrl);
        }

        private void RestoreSavedQueue()
        {
            _pinnedPlaylists = QueueStateStore.LoadPinnedPlaylists();

            if (!appSettings.PersistQueue) return;
            QueueState? state = QueueStateStore.Load();
            if (state == null || state.Tracks.Count == 0) return;

            _currentCollectionName = state.CollectionName ?? string.Empty;
            _currentSourceUrl = state.SourceUrl ?? string.Empty;
            AppendTracksToQueue(state.Tracks);
            _taskCounterText = $"0/{trackQueries.Count}";

            int failedCount = state.Tracks.Count(t => t.Status == TrackDownloadStatus.Failed);
            string msg = failedCount > 0
                ? $"Restored {trackQueries.Count} queued track(s) from last session ({failedCount} failed, ready to retry)."
                : $"Restored {trackQueries.Count} queued track(s) from last session.";
            LogActivity(msg, failedCount > 0 ? RipPalette.StatusWarn : RipPalette.TextSecondary);
            progressLbl.Text = $"Restored {trackQueries.Count} track(s) from last session.";
        }

        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            filterDebounceTimer.Stop();
            queueSaveTimer.Stop();
            FlushPendingVolumeSave();
            if (appSettings.PersistQueue)
            {
                _queueSavePending = true;
                FlushPendingQueueSave();
            }
            try { cts?.Cancel(); } catch { }
            try { _fetchCts?.Cancel(); } catch { }
            try { _studioBatchCts?.Cancel(); } catch { }
            DisposePreviewResources();
            DisposeStudioResources();
            try { _searchService.Dispose(); } catch { }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (tabQueue.Selected && !IsTextInputFocused())
            {
                if (keyData == (Keys.Control | Keys.A) && trackList.Items.Count > 0)
                {
                    SelectAllQueueTracks();
                    return true;
                }

                if (keyData == Keys.Delete && downloadSelected.Enabled && trackList.SelectedItems.Count > 0)
                {
                    miQueueRemove_Click(trackList, EventArgs.Empty);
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
            if (IsDisposed || Disposing || !IsHandleCreated) return;
            if (InvokeRequired)
            {
                try
                {
                    BeginInvoke((Action)(() =>
                    {
                        if (IsDisposed || Disposing || !IsHandleCreated) return;
                        action();
                    }));
                }
                catch (ObjectDisposedException) { }
                catch (InvalidOperationException) { }
            }
            else
            {
                action();
            }
        }

        private void ShowToast(string message, bool forceRefresh = false)
        {
            if (IsDisposed || Disposing) return;
            var toast = new ToastForm(message);
            Rectangle wa = (IsHandleCreated ? Screen.FromControl(this) : Screen.PrimaryScreen)?.WorkingArea
                           ?? new Rectangle(0, 0, 1920, 1080);
            toast.ShowAt(new Point(wa.Left + (wa.Width - toast.Width) / 2, wa.Top + (wa.Height - toast.Height) / 2));
            if (forceRefresh) toast.Refresh();
        }

        private void LogActivity(string message, Color? color = null)
        {
            ExceptionHandler.LogMessage(message);
            SafeUi(() => consoleLog.AppendLog(message, color ?? RipPalette.TextPrimary));
        }

        private void ReloadUserConfigAndStatus()
        {
            _volumeSavePending = false;
            volumeSaveTimer.Stop();
            appSettings = AppSettings.Load();
            downloadsPath = appSettings.DownloadPath;
            concurrentDownloads = appSettings.MaxDownloads;

            bool hasFile = File.Exists(cookiesPath);
            string src = (appSettings.CookieSource ?? "file").ToLowerInvariant();

            if (CookieHelper.IsBrowserSource(src))
            {
                string label = CookieHelper.GetDisplayLabel(src);
                bool usingFallback = CookieHelper.IsUsingFileFallback(appSettings);
                statusCookies.Text = usingFallback ? "Cookies OK" : label;
                statusCookies.DotColor = RipPalette.StatusOk;
                rowCookiesHelper.Subtitle = usingFallback
                    ? $"Using cookies.txt ({label} locked this session)"
                    : (hasFile
                        ? $"Browser: {label} (with cookies.txt fallback)"
                        : $"Browser: {label} (click to sign in for backup)");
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

            rowSpotifyLogin.Subtitle = appSettings.SpotifySignedInHint
                ? "Signed in (private playlists & Liked Songs)"
                : "Sign in for private playlists & Liked Songs";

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
            SafeUi(UpdateTransportMetaCore);
        }

        private void UpdateTransportMetaCore()
        {
            int selected = trackList.SelectedItems.Count;
            string threadLabel = concurrentDownloads == 1 ? "1 thread" : $"{concurrentDownloads} threads";
            lblTransportMeta.Text = $"{selected} selected  •  {_taskCounterText}  •  {_percentText}  •  {appSettings.FormatSummary}  •  {threadLabel}";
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

        private void SetTrackStatus(TrackInfo track, TrackDownloadStatus status, double? progress = null, string? message = null, bool throttleRepaint = false)
        {
            track.Status = status;
            if (progress.HasValue)
                track.ProgressPercent = Math.Clamp(progress.Value, 0.0, 100.0);
            if (message != null)
                track.StatusMessage = message;

            if (throttleRepaint)
            {
                long now = Environment.TickCount64;
                long prev = Volatile.Read(ref _lastRowInvalidateTick);
                if (now - prev < 120) return;
                Interlocked.Exchange(ref _lastRowInvalidateTick, now);
            }

            SafeUi(() =>
            {
                int idx = trackList.Items.IndexOf(track);
                if (idx >= 0 && idx < trackList.Items.Count)
                {
                    Rectangle rect = trackList.GetItemRectangle(idx);
                    if (rect.IntersectsWith(trackList.ClientRectangle))
                        trackList.Invalidate(rect);
                }
            });
        }

        private void LogSearchMessage(string message, bool isWarning)
        {
            LogActivity(message, isWarning ? RipPalette.StatusWarn : RipPalette.TextMuted);
        }

        private static (HashSet<string> ExactBases, HashSet<string> NormalizedStems) BuildExistingTrackIndex(string outputFolder, string fileExtension, bool recursive = false)
        {
            var exact = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var normalized = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (string.IsNullOrWhiteSpace(outputFolder) || !Directory.Exists(outputFolder))
                return (exact, normalized);

            try
            {
                SearchOption opt = recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
                foreach (string file in Directory.EnumerateFiles(outputFolder, $"*.{fileExtension}", opt))
                {
                    string rel = Path.GetRelativePath(outputFolder, file);
                    string relNoExt = Path.ChangeExtension(rel, null)?.Replace('\\', '/') ?? string.Empty;
                    if (!string.IsNullOrWhiteSpace(relNoExt))
                        exact.Add(relNoExt);

                    string baseName = Path.GetFileNameWithoutExtension(file);
                    if (string.IsNullOrWhiteSpace(baseName)) continue;

                    string stem = NormalizeStem(baseName);
                    if (!string.IsNullOrEmpty(stem))
                        normalized.Add(stem);
                }
            }
            catch (Exception ex)
            {
                ExceptionHandler.LogMessage($"Could not index existing tracks in '{outputFolder}': {ex.Message}");
            }

            return (exact, normalized);
        }

        private static bool TrackExistsInIndex(
            TrackInfo track,
            string relativeBase,
            HashSet<string> exactBases,
            HashSet<string> normalizedStems,
            object indexLock)
        {
            string relKey = relativeBase.Replace('\\', '/');
            string leaf = Path.GetFileName(relativeBase);
            string normBase = NormalizeStem(leaf);
            string normArtistTitle = !string.IsNullOrWhiteSpace(track.Artist)
                ? NormalizeStem($"{track.Artist} {track.Title}")
                : NormalizeStem(track.Title);

            lock (indexLock)
            {
                if (exactBases.Contains(relKey))
                    return true;
                if (!string.IsNullOrEmpty(normBase) && normalizedStems.Contains(normBase))
                    return true;
                if (!string.IsNullOrEmpty(normArtistTitle) && normalizedStems.Contains(normArtistTitle))
                    return true;
            }

            return false;
        }

        private static void RegisterTrackInIndex(
            string relativeBase,
            TrackInfo track,
            HashSet<string> exactBases,
            HashSet<string> normalizedStems,
            object indexLock)
        {
            string relKey = relativeBase.Replace('\\', '/');
            string leaf = Path.GetFileName(relativeBase);
            string normBase = NormalizeStem(leaf);
            string normArtistTitle = !string.IsNullOrWhiteSpace(track.Artist)
                ? NormalizeStem($"{track.Artist} {track.Title}")
                : NormalizeStem(track.Title);

            lock (indexLock)
            {
                exactBases.Add(relKey);
                if (!string.IsNullOrEmpty(normBase))
                    normalizedStems.Add(normBase);
                if (!string.IsNullOrEmpty(normArtistTitle))
                    normalizedStems.Add(normArtistTitle);
            }
        }

        private static string NormalizeStem(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;
            string cleaned = MetadataHelper.CleanYouTubeTitle(input)
                .ToLowerInvariant()
                .Replace("_", " ")
                .Replace("-", " ")
                .Replace("(", " ")
                .Replace(")", " ")
                .Replace("[", " ")
                .Replace("]", " ")
                .Trim();

            cleaned = MultiSpaceRegex.Replace(cleaned, " ");
            cleaned = LeadingTrackNumRegex.Replace(cleaned, string.Empty).Trim();
            return cleaned;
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
             string? customBaseNameOverride = null,
             bool skipExtractAudio = false,
             bool forceOverwrite = false)
        {
            string ytDlpPath = AppPaths.YtDlpPath;

            string ext = appSettings.FileExtension;
            string cleanBaseName = !string.IsNullOrWhiteSpace(customBaseNameOverride)
                ? customBaseNameOverride
                : MetadataHelper.BuildRelativePathFromPattern(track, appSettings.FileNamePattern);
            string expectedOutPath = MetadataHelper.ResolveSafeOutputPath(outputFolder, cleanBaseName, ext);
            string targetDir = Path.GetDirectoryName(expectedOutPath) ?? outputFolder;
            Directory.CreateDirectory(targetDir);
            string leafBase = Path.GetFileNameWithoutExtension(expectedOutPath);
            string escapedTemplateBase = leafBase.Replace("%", "%%");
            string outputTemplate = Path.Combine(targetDir, $"{escapedTemplateBase}.%(ext)s");

            var args = new List<string>();
            if (forceOverwrite)
                args.Add("--force-overwrites");
            if (!skipExtractAudio)
            {
                args.AddRange(new[]
                {
                    "--extract-audio",
                    "--audio-format", ext,
                    "--audio-quality", appSettings.IsLossless ? "0" : appSettings.AudioBitrate
                });
            }
            AudioStudioEngine.AppendJsRuntimeArgs(args);
            bool usedCookies = !bypassCookies && CookieHelper.AppendYtDlpCookieArgs(args, appSettings, forceCookieFileFallback);
            args.AddRange(new[]
            {
                "--ffmpeg-location", ffmpegFolder,
                "-f", "ba/bestaudio/b/best",
                "--newline",
                "--progress",
                "--min-sleep-interval", "5",
                "--max-sleep-interval", "12",
                "-o", outputTemplate,
                "--", videoUrl
            });

            bool triedBrowser = !bypassCookies && !forceCookieFileFallback &&
                                CookieHelper.IsBrowserSource(appSettings.CookieSource) &&
                                !CookieHelper.IsUsingFileFallback(appSettings);
            DateTime attemptStartedUtc = DateTime.UtcNow;
            ProcessResult procResult;

            try
            {
                procResult = await ProcessRunner.RunAsync(
                    ytDlpPath,
                    args,
                    new ProcessRunOptions
                    {
                        CaptureStdout = true,
                        CaptureStderr = true,
                        Timeout = TimeSpan.FromMinutes(15),
                        OnStdoutLine = onTrackPercent == null ? null : line =>
                        {
                            Match m = YtDlpPercentRegex.Match(line);
                            if (m.Success && double.TryParse(m.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out double pct))
                            {
                                onTrackPercent(Math.Clamp(pct, 0.0, 100.0));
                            }
                        }
                    },
                    token);
            }
            catch (OperationCanceledException)
            {
                return (false, "Cancelled", expectedOutPath);
            }

            if (procResult.TimedOut)
            {
                ExceptionHandler.LogDownload($"yt-dlp timed out for '{track}': {procResult.Stderr}");
                return (false, "Download timed out", expectedOutPath);
            }

            if (procResult.ExitCode != 0)
            {
                string errText = procResult.Stderr.Trim();
                string[] errLines = errText.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                string lastLine = errLines.LastOrDefault(l => l.StartsWith("ERROR:", StringComparison.OrdinalIgnoreCase))
                                  ?? errLines.LastOrDefault()
                                  ?? $"Exit code {procResult.ExitCode}";

                if (!token.IsCancellationRequested)
                {
                    ExceptionHandler.LogDownload($"yt-dlp failed with exit code {procResult.ExitCode}: {errText} | Output: {procResult.Stdout}");

                    if (triedBrowser && CookieHelper.IsBrowserCookieFailure(errText))
                    {
                        if (File.Exists(cookiesPath))
                        {
                            if (CookieHelper.MarkBrowserCookieFailed(appSettings.CookieSource))
                            {
                                LogActivity($"Browser cookie read failed ({CookieHelper.GetDisplayLabel(appSettings.CookieSource)}); using cookies.txt for the rest of this session.", RipPalette.StatusWarn);
                                SafeUi(ReloadUserConfigAndStatus);
                            }
                            onTrackPercent?.Invoke(0.0);
                            return await DownloadAudioFromYoutube(
                                videoUrl, outputFolder, track, token, onTrackPercent,
                                allowAutoUpdateRetry: allowAutoUpdateRetry,
                                forceCookieFileFallback: true,
                                bypassCookies: false,
                                customBaseNameOverride: customBaseNameOverride,
                                skipExtractAudio: skipExtractAudio,
                                forceOverwrite: forceOverwrite);
                        }
                    }

                    if (!bypassCookies && usedCookies &&
                        AudioStudioEngine.ShouldRetryWithoutCookies(errText))
                    {
                        LogActivity($"Cookies hit YouTube format/SABR block for '{track.Title}', retrying without cookies...", RipPalette.StatusWarn);
                        onTrackPercent?.Invoke(0.0);
                        return await DownloadAudioFromYoutube(
                            videoUrl, outputFolder, track, token, onTrackPercent,
                            allowAutoUpdateRetry: allowAutoUpdateRetry,
                            forceCookieFileFallback: forceCookieFileFallback,
                            bypassCookies: true,
                            customBaseNameOverride: customBaseNameOverride,
                            skipExtractAudio: skipExtractAudio,
                            forceOverwrite: forceOverwrite);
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
                                customBaseNameOverride: customBaseNameOverride,
                                skipExtractAudio: skipExtractAudio,
                                forceOverwrite: forceOverwrite);
                        }
                    }
                }

                return (false, lastLine, expectedOutPath);
            }

            string resolvedOutPath = expectedOutPath;
            if (skipExtractAudio && Directory.Exists(targetDir))
            {
                string? rawMatch = Directory.GetFiles(targetDir, $"{leafBase}.*")
                    .FirstOrDefault(f => !f.EndsWith(".part", StringComparison.OrdinalIgnoreCase) &&
                                         !f.EndsWith(".ytdl", StringComparison.OrdinalIgnoreCase) &&
                                         !f.EndsWith(".temp", StringComparison.OrdinalIgnoreCase));
                if (!string.IsNullOrEmpty(rawMatch))
                    resolvedOutPath = rawMatch;
            }

            onTrackPercent?.Invoke(100.0);
            return (true, string.Empty, resolvedOutPath);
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
            btnSyncPlaylist.Enabled = false;
            ClearQueueFilterImmediate();
            trackList.Items.Clear();
            trackQueries.Clear();
            _currentCollectionName = string.Empty;
            _currentSourceUrl = string.Empty;
            _taskCounterText = "0/0";
            _percentText = "0%";
            progressBar1.Value = 0;
            progressLbl.Text = "Fetching metadata...";
            UpdateQueueUi();

            try { _fetchCts?.Cancel(); } catch { }
            _fetchCts?.Dispose();
            var requestCts = new CancellationTokenSource();
            _fetchCts = requestCts;
            CancellationToken fetchToken = requestCts.Token;

            var youtube = _searchService.Client;
            int currentCount = 0;
            var progressForm = new ProgressForm();
            progressForm.CancelRequested += (_, _) =>
            {
                try { requestCts.Cancel(); } catch { }
            };
            progressForm.Show(this);

            void CleanupFetchUi()
            {
                try { if (!progressForm.IsDisposed) progressForm.Close(); } catch { }
                try { if (!progressForm.IsDisposed) progressForm.Dispose(); } catch { }
                if (ReferenceEquals(_fetchCts, requestCts))
                {
                    _fetchCts = null;
                }
                requestCts.Dispose();
                if (appSettings.PersistQueue)
                    ScheduleQueueSave();
                SafeUi(() =>
                {
                    fetchBTN.Enabled = true;
                    btnSyncPlaylist.Enabled = true;
                });
            }

            void HandleFetchCancelled()
            {
                SafeUi(() =>
                {
                    _taskCounterText = $"0/{trackQueries.Count}";
                    progressLbl.Text = trackQueries.Count > 0
                        ? $"Fetch cancelled ({trackQueries.Count} track(s) loaded so far)."
                        : "Fetch cancelled.";
                });
                UpdateQueueUi();
                LogActivity("Fetch cancelled by user.", RipPalette.StatusWarn);
            }

            try
            {
                string effectiveInput = input;
                if (UrlRouter.IsShortSpotifyUrl(effectiveInput))
                {
                    progressForm.UpdateStatusText("Expanding short Spotify link...");
                    effectiveInput = await UrlRouter.ResolveShortUrlAsync(effectiveInput, fetchToken);
                    fetchToken.ThrowIfCancellationRequested();
                }

                ParsedInput parsed = UrlRouter.Parse(effectiveInput);

                if (parsed.Kind == InputKind.Empty)
                {
                    return;
                }

                if (parsed.Kind is InputKind.UnsupportedUrl or InputKind.InvalidUrl)
                {
                    progressForm.Hide();
                    MessageBox.Show(parsed.Error ?? "Unsupported or invalid URL.", "Ripify", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    SafeUi(() => progressLbl.Text = "Ready");
                    return;
                }

                if (parsed.Kind == InputKind.SearchQuery)
                {
                    Stopwatch swSearch = Stopwatch.StartNew();
                    LogActivity($"Searching YouTube: {input}", RipPalette.TextPrimary);

                    const int maxResults = 15;
                    SafeUi(() => progressLbl.Text = $"Searching YouTube for \"{input}\"...");
                    progressForm.UpdateStatusText($"Searching YouTube for \"{input}\"...");

                    var searchMatches = await _searchService.SearchCandidatesAsync(
                        input, maxResults, appSettings, fetchToken, onLog: LogSearchMessage);

                    trackList.BeginUpdate();
                    try
                    {
                        foreach (var video in searchMatches)
                        {
                            fetchToken.ThrowIfCancellationRequested();
                            currentCount++;
                            var track = MetadataHelper.FromYouTubeVideo(video.Title, video.ChannelName, video.Url, video.ThumbnailUrl, currentCount);
                            trackQueries.Add(track);
                            trackList.Items.Add(track);
                        }
                    }
                    finally
                    {
                        trackList.EndUpdate();
                    }

                    progressForm.UpdateStatusText($"Found {currentCount} match(es)...");
                    UpdateFetchStatus(progressForm, currentCount, Math.Max(1, currentCount), swSearch.Elapsed);
                    _taskCounterText = $"0/{currentCount}";
                    SafeUi(() => progressLbl.Text = currentCount > 0
                        ? $"Found {currentCount} YouTube result(s). Click any track to preview or rip."
                        : $"No YouTube matches found for \"{input}\".");
                    UpdateQueueUi();
                    LogActivity($"YouTube search loaded {currentCount} result(s) for \"{input}\".", currentCount > 0 ? RipPalette.StatusOk : RipPalette.StatusWarn);

                    if (trackList.Items.Count > 0)
                        trackList.SetSelected(0, true);

                    await Task.Delay(350, fetchToken);
                    return;
                }

                LogActivity($"Fetching: {parsed.NormalizedUrl}", RipPalette.TextPrimary);

                if (parsed.Kind is InputKind.YouTubeVideo or InputKind.YouTubePlaylist or InputKind.YouTubeVideoAndPlaylist)
                {
                    bool loadPlaylist = parsed.Kind == InputKind.YouTubePlaylist;

                    if (parsed.Kind == InputKind.YouTubeVideoAndPlaylist)
                    {
                        progressForm.Hide();
                        var choice = MessageBox.Show(
                            "This YouTube link includes a playlist.\n\n" +
                            "Yes: Load the entire playlist\n" +
                            "No: Load only this single video\n" +
                            "Cancel: Abort",
                            "YouTube Playlist Detected",
                            MessageBoxButtons.YesNoCancel,
                            MessageBoxIcon.Question);

                        if (choice == DialogResult.Cancel)
                        {
                            SafeUi(() => progressLbl.Text = "Ready");
                            return;
                        }

                        loadPlaylist = choice == DialogResult.Yes;
                        progressForm.Show(this);
                    }

                    Stopwatch swYT = Stopwatch.StartNew();
                    recentLinkManager?.AddLink(input);

                    if (!loadPlaylist && !string.IsNullOrWhiteSpace(parsed.VideoId))
                    {
                        string videoUrl = $"https://www.youtube.com/watch?v={Uri.EscapeDataString(parsed.VideoId)}";
                        progressForm.UpdateStatusText("Loading YouTube video metadata...");
                        var videoInfo = await youtube.Videos.GetAsync(videoUrl, fetchToken);
                        string? thumb = videoInfo.Thumbnails.OrderByDescending(t => t.Resolution.Area).FirstOrDefault()?.Url;

                        bool loadedChapters = false;
                        if (appSettings.SplitYouTubeChapters)
                        {
                            progressForm.UpdateStatusText("Checking video for album chapters...");
                            var chapterInfo = await AudioStudioEngine.FetchYouTubeChapters(videoInfo.Url, appSettings, fetchToken);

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

                                    trackList.BeginUpdate();
                                    try
                                    {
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
                                    }
                                    finally
                                    {
                                        trackList.EndUpdate();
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
                            if (videoInfo.UploadDate.Year > 1900) track.Year = videoInfo.UploadDate.Year;
                            trackQueries.Add(track);
                            trackList.Items.Add(track);
                            currentCount++;

                            UpdateFetchStatus(progressForm, currentCount, 1, swYT.Elapsed);
                            LogActivity($"Loaded YouTube track: {track}", RipPalette.StatusOk);
                        }
                    }
                    else if (!string.IsNullOrWhiteSpace(parsed.PlaylistId))
                    {
                        string playlistUrl = $"https://www.youtube.com/playlist?list={Uri.EscapeDataString(parsed.PlaylistId)}";
                        _currentSourceUrl = playlistUrl;
                        SafeUi(() => progressLbl.Text = "Fetching YouTube playlist...");
                        progressForm.UpdateStatusText("Fetching YouTube playlist tracks...");

                        try
                        {
                            var plInfo = await youtube.Playlists.GetAsync(playlistUrl, fetchToken);
                            _currentCollectionName = plInfo.Title ?? string.Empty;
                        }
                        catch (OperationCanceledException) { throw; }
                        catch { }

                        var fetchedBatch = new List<TrackInfo>();
                        await foreach (var video in youtube.Playlists.GetVideosAsync(playlistUrl, fetchToken))
                        {
                            currentCount++;
                            string? thumb = video.Thumbnails.OrderByDescending(t => t.Resolution.Area).FirstOrDefault()?.Url;
                            var track = MetadataHelper.FromYouTubeVideo(video.Title, video.Author.ChannelTitle, video.Url, thumb, currentCount);
                            fetchedBatch.Add(track);

                            if (fetchedBatch.Count >= 25)
                            {
                                AppendTracksToQueue(fetchedBatch);
                                fetchedBatch.Clear();
                            }

                            progressForm.UpdateStatusText($"Fetching YouTube playlist... ({currentCount} tracks)");
                            UpdateFetchStatus(progressForm, currentCount, 0, swYT.Elapsed);
                        }

                        if (fetchedBatch.Count > 0)
                            AppendTracksToQueue(fetchedBatch);

                        UpdateFetchStatus(progressForm, currentCount, Math.Max(1, currentCount), swYT.Elapsed);
                        LogActivity($"Loaded {currentCount} tracks from YouTube playlist.", RipPalette.StatusOk);
                    }

                    _taskCounterText = $"0/{currentCount}";
                    SafeUi(() => progressLbl.Text = $"Loaded {currentCount} track(s). Select tracks to preview or click Rip Selected.");
                    UpdateQueueUi();

                    if (trackList.Items.Count > 0)
                        trackList.SetSelected(0, true);

                    await Task.Delay(400, fetchToken);
                    return;
                }

                if (parsed.Kind == InputKind.Spotify && !string.IsNullOrEmpty(parsed.SpotifyType) && !string.IsNullOrEmpty(parsed.SpotifyId))
                {
                    if (!parsed.SpotifyType.Equals("collection", StringComparison.OrdinalIgnoreCase))
                        recentLinkManager?.AddLink(parsed.NormalizedUrl);
                    if (parsed.SpotifyType is "playlist" or "album" or "artist" or "collection")
                        _currentSourceUrl = parsed.NormalizedUrl;

                    Stopwatch sw = Stopwatch.StartNew();
                    await ProcessSpotifyPlaylist(parsed.NormalizedUrl, parsed.SpotifyType, parsed.SpotifyId, progressForm, fetchToken);

                    _taskCounterText = $"0/{trackQueries.Count}";
                    SafeUi(() => progressLbl.Text = $"Loaded {trackQueries.Count} track(s). Select tracks to preview or click Rip Selected.");
                    UpdateQueueUi();
                    LogActivity($"Fetched {trackQueries.Count} Spotify track(s) in {sw.Elapsed.TotalSeconds:F1}s.", RipPalette.StatusOk);

                    if (trackList.Items.Count > 0)
                        trackList.SetSelected(0, true);

                    ShowToast($"Fetched {trackQueries.Count} tracks successfully.", forceRefresh: true);

                    progressForm.UpdateStatusText($"Loaded {trackQueries.Count} tracks!");
                    progressForm.UpdateProgress(100);
                    progressForm.UpdateEstimatedTime(TimeSpan.Zero);
                    await Task.Delay(700, fetchToken);
                }
            }
            catch (OperationCanceledException)
            {
                HandleFetchCancelled();
            }
            catch (Exception ex)
            {
                LogActivity($"Fetch error: {ex.Message}", RipPalette.VinylRedBright);
                if (!IsDisposed && !Disposing)
                {
                    progressForm.Hide();
                    MessageBox.Show("Error fetching metadata: " + ex.Message, "Ripify", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                CleanupFetchUi();
            }
        }

        private void AppendTracksToQueue(IReadOnlyList<TrackInfo> batch)
        {
            if (batch.Count == 0 || IsDisposed || Disposing) return;

            void Apply()
            {
                if (IsDisposed || Disposing || trackList.IsDisposed) return;
                trackList.BeginUpdate();
                try
                {
                    trackQueries.AddRange(batch);
                    foreach (TrackInfo t in batch)
                        trackList.Items.Add(t);
                }
                finally
                {
                    trackList.EndUpdate();
                }
            }

            if (InvokeRequired)
                SafeUi(Apply);
            else
                Apply();
        }

        private async Task ProcessSpotifyPlaylist(
            string url,
            string type,
            string id,
            ProgressForm form,
            CancellationToken ct = default,
            List<TrackInfo>? collectInto = null)
        {
            bool appendToUi = collectInto == null;
            string ytDlpPath = AppPaths.YtDlpPath;
            if (!File.Exists(ytDlpPath))
                throw new FileNotFoundException("yt-dlp.exe is missing from the app folder.");

            SafeUi(() => progressLbl.Text = "Fetching tracks...");
            form.UpdateStatusText("Fetching Spotify metadata...");

            async Task<int> RunWebViewFallbackAsync()
            {
                SpotifyScrapeResult result = await SpotifyScraperService.ScrapeAsync(
                    this,
                    type,
                    id,
                    onProgress: p =>
                    {
                        SafeUi(() => progressLbl.Text = p.StatusText);
                        form.UpdateStatusText(p.StatusText);
                        if (!string.IsNullOrEmpty(p.EstimatedTextOverride))
                            form.UpdateEstimatedTimeText(p.EstimatedTextOverride);
                        else
                            UpdateFetchStatus(form, p.Current, p.Total, p.Elapsed, p.FallbackRatio);
                    },
                    onBatchReady: batch =>
                    {
                        if (collectInto != null)
                        {
                            collectInto.AddRange(batch);
                            return;
                        }
                        if (!IsDisposed && !Disposing)
                        {
                            AppendTracksToQueue(batch);
                            UpdateQueueUi();
                        }
                    },
                    ct: ct);

                if (!string.IsNullOrWhiteSpace(result.CollectionName))
                    _currentCollectionName = result.CollectionName;

                return result.Tracks.Count;
            }

            if (type is "track" or "artist" or "collection")
            {
                SafeUi(() => progressLbl.Text = type switch
                {
                    "artist" => "Scanning artist discography...",
                    "collection" => "Loading Spotify Liked Songs...",
                    _ => "Executing scraper for single track..."
                });
                int scrapedCount = await RunWebViewFallbackAsync();
                if (scrapedCount == 0)
                    throw new Exception(type switch
                    {
                        "artist" => "Failed to scrape artist tracks from Spotify.",
                        "collection" => "No Liked Songs found. Make sure you are signed in to Spotify under the Session tab.",
                        _ => "Failed to scrape single track details."
                    });
                return;
            }

            object parseLock = new();
            var parsedTracks = new List<TrackInfo>();
            int totalExpected = 0;
            string collectionName = string.Empty;
            Stopwatch fetchSw = Stopwatch.StartNew();

            ProcessResult res = await ProcessRunner.RunAsync(
                ytDlpPath,
                new[] { "--flat-playlist", "--dump-json", "--no-warnings", "--playlist-items", ":", "--", url },
                new ProcessRunOptions
                {
                    CaptureStderr = true,
                    Timeout = TimeSpan.FromMinutes(3),
                    OnStdoutLine = line =>
                    {
                        if (string.IsNullOrWhiteSpace(line)) return;
                        try
                        {
                            using JsonDocument doc = JsonDocument.Parse(line);
                            JsonElement root = doc.RootElement;

                            string title = root.TryGetProperty("title", out var tProp) ? tProp.GetString() ?? "" : "";
                            if (string.IsNullOrEmpty(title)) return;

                            string artist = root.TryGetProperty("artist", out var aProp) ? aProp.GetString() ?? "" : "";
                            if (string.IsNullOrWhiteSpace(artist))
                                artist = root.TryGetProperty("uploader", out var uProp) ? uProp.GetString() ?? "" : "";
                            string album = root.TryGetProperty("album", out var alProp) ? alProp.GetString() ?? "" : "";
                            string coverUrl = root.TryGetProperty("thumbnail", out var thProp) ? thProp.GetString() ?? "" : "";
                            int year = 0;
                            if (root.TryGetProperty("release_year", out var ry) && ry.ValueKind == JsonValueKind.Number && ry.TryGetInt32(out int ryVal))
                                year = ryVal;
                            else if (root.TryGetProperty("release_date", out var rd) && rd.ValueKind == JsonValueKind.String && rd.GetString() is { Length: >= 4 } rds && int.TryParse(rds[..4], out int rdy))
                                year = rdy;
                            else if (root.TryGetProperty("upload_date", out var ud) && ud.ValueKind == JsonValueKind.String && ud.GetString() is { Length: >= 4 } uds && int.TryParse(uds[..4], out int udy))
                                year = udy;

                            int discNumber = 0;
                            if (root.TryGetProperty("disc_number", out var dn) && dn.ValueKind == JsonValueKind.Number && dn.TryGetInt32(out int dnVal))
                                discNumber = dnVal;

                            int snap;
                            int expectedSnap;
                            lock (parseLock)
                            {
                                if (totalExpected <= 0)
                                {
                                    if (root.TryGetProperty("playlist_count", out var pc) && pc.ValueKind == JsonValueKind.Number && pc.TryGetInt32(out int pcVal) && pcVal > 0)
                                        totalExpected = pcVal;
                                    else if (root.TryGetProperty("n_entries", out var ne) && ne.ValueKind == JsonValueKind.Number && ne.TryGetInt32(out int neVal) && neVal > 0)
                                        totalExpected = neVal;
                                }

                                if (string.IsNullOrWhiteSpace(collectionName) &&
                                    root.TryGetProperty("playlist_title", out var pt) &&
                                    pt.ValueKind == JsonValueKind.String)
                                {
                                    collectionName = pt.GetString() ?? string.Empty;
                                }

                                snap = parsedTracks.Count + 1;
                                expectedSnap = totalExpected;
                                parsedTracks.Add(new TrackInfo
                                {
                                    Title = title.Trim(),
                                    Artist = artist.Trim(),
                                    Album = album.Trim(),
                                    CoverUrl = coverUrl,
                                    TrackNumber = snap,
                                    Year = year,
                                    DiscNumber = discNumber
                                });
                            }

                            if (snap <= 20 || snap % 10 == 0 || (expectedSnap > 0 && snap == expectedSnap))
                            {
                                SafeUi(() =>
                                {
                                    progressLbl.Text = expectedSnap > 0
                                        ? $"Fetched {snap}/{expectedSnap} tracks..."
                                        : $"Fetched {snap} tracks...";
                                    _taskCounterText = $"{snap} loaded";
                                });

                                form.UpdateStatusText(expectedSnap > 0
                                    ? $"Fetching tracks ({snap}/{expectedSnap})..."
                                    : $"Fetching tracks ({snap} found)...");
                                UpdateFetchStatus(form, snap, expectedSnap, fetchSw.Elapsed);
                            }
                        }
                        catch { }
                    }
                },
                ct);

            if (res.TimedOut)
                LogActivity("yt-dlp Spotify metadata fetch timed out.", RipPalette.StatusWarn);

            int currentCount = parsedTracks.Count;
            if (currentCount > 0)
            {
                if (!string.IsNullOrWhiteSpace(collectionName))
                    _currentCollectionName = collectionName;

                if (appendToUi)
                {
                    AppendTracksToQueue(parsedTracks);
                    UpdateQueueUi();
                }
                else
                {
                    collectInto!.AddRange(parsedTracks);
                }
                UpdateFetchStatus(form, currentCount, currentCount, fetchSw.Elapsed);
                return;
            }

            SafeUi(() => progressLbl.Text = "Running WebView2 fallback scraper...");
            form.UpdateStatusText("Loading Spotify page in WebView2...");
            LogActivity("yt-dlp returned 0 Spotify tracks, falling back to WebView2 scraper...", RipPalette.StatusWarn);

            currentCount = await RunWebViewFallbackAsync();
            if (currentCount == 0)
                throw new Exception("Both yt-dlp and the fallback failed. Spotify likely updated their UI. Try updating yt-dlp from the Session tab.");
        }

        private async void downloadSelected_Click(object? sender, EventArgs e)
        {
            List<string> failedDownloads = new();
            failedTrackQueries.Clear();
            FlushPendingVolumeSave();
            ReloadUserConfigAndStatus();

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

            cts?.Dispose();
            cts = new CancellationTokenSource();
            var token = cts.Token;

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
            btnSyncPlaylist.Enabled = false;
            cancelDownloads.Enabled = true;

            int maxConcurrency = Math.Max(1, concurrentDownloads);
            using var semaphore = new SemaphoreSlim(maxConcurrency);

            var selectedItems = trackList.SelectedItems.OfType<TrackInfo>().ToList();
            int totalCount = selectedItems.Count;
            int completedCount = 0;
            int skippedCount = 0;
            const int MaxIndividualSkipLogs = 25;
            double[] trackProgress = new double[totalCount];
            object progressLock = new();
            long lastProgressUiTick = 0;
            int lastReportedScaledSum = -1;
            int maxBarValue = Math.Max(1, totalCount * 100);

            void UpdateLiveProgress(int index, double pct, bool force = false)
            {
                int scaledSum;
                int overallPct;
                lock (progressLock)
                {
                    if (index >= 0 && index < totalCount)
                        trackProgress[index] = Math.Clamp(pct, 0.0, 100.0);

                    double totalPctSum = 0;
                    for (int k = 0; k < totalCount; k++) totalPctSum += trackProgress[k];
                    scaledSum = Math.Clamp((int)Math.Round(totalPctSum), 0, maxBarValue);
                    overallPct = (int)Math.Round(totalPctSum / totalCount);

                    long nowTick = Environment.TickCount64;
                    if (!force &&
                        scaledSum != maxBarValue &&
                        (scaledSum == lastReportedScaledSum || (nowTick - lastProgressUiTick) < 100))
                    {
                        return;
                    }

                    lastProgressUiTick = nowTick;
                    lastReportedScaledSum = scaledSum;
                }

                string pctSnap = $"{overallPct}%";
                string counterSnap = $"{Volatile.Read(ref completedCount)}/{totalCount}";
                SafeUi(() =>
                {
                    _percentText = pctSnap;
                    _taskCounterText = counterSnap;
                    progressBar1.Value = scaledSum;
                    UpdateTransportMetaCore();
                });
            }

            progressBar1.Maximum = maxBarValue;
            progressBar1.Value = 0;
            _taskCounterText = $"0/{totalCount}";
            _percentText = "0%";
            UpdateTransportMetaCore();

            string targetExt = appSettings.FileExtension;
            string dupMode = appSettings.DuplicateMode;
            bool forceOverwrite = dupMode == "overwrite";
            bool recursiveIndex = MetadataHelper.PatternUsesSubfolders(appSettings.FileNamePattern);
            var exportedFiles = new (TrackInfo Track, string FilePath)?[totalCount];
            object existingIndexLock = new();
            HashSet<string> existingExactBases = new(StringComparer.OrdinalIgnoreCase);
            HashSet<string> existingNormBases = new(StringComparer.OrdinalIgnoreCase);

            LogActivity($"Ripping {totalCount} track(s) [{appSettings.FormatSummary}] -> {saveFolder} ({maxConcurrency} thread(s))", RipPalette.TextPrimary);

            var downloadTasks = new List<Task>();

            var chapterEntries = new List<(int Index, TrackInfo Track)>();
            var normalEntries = new List<(int Index, TrackInfo Track)>();

            for (int i = 0; i < totalCount; i++)
            {
                selectedItems[i].ResetStatus();
                selectedItems[i].Status = TrackDownloadStatus.Queued;
                if (selectedItems[i].HasChapterRange && selectedItems[i].IsDirectYouTube)
                    chapterEntries.Add((i, selectedItems[i]));
                else
                    normalEntries.Add((i, selectedItems[i]));
            }
            trackList.Invalidate();

            try
            {
                try
                {
                    if (dupMode != "overwrite")
                    {
                        SafeUi(() => progressLbl.Text = "Scanning destination folder for existing tracks...");
                        (existingExactBases, existingNormBases) = await Task.Run(
                            () => BuildExistingTrackIndex(saveFolder, targetExt, recursiveIndex),
                            token);
                    }

                    foreach (var group in chapterEntries.GroupBy(x => x.Track.SourceUrl, StringComparer.OrdinalIgnoreCase))
                    {
                        if (token.IsCancellationRequested) break;

                        var itemsInGroup = new List<(int Index, TrackInfo Track, string RelativeBase)>();
                        foreach (var entry in group)
                        {
                            string chRel = MetadataHelper.BuildRelativePathFromPattern(entry.Track, appSettings.FileNamePattern);
                            if (dupMode == "skip" && TrackExistsInIndex(entry.Track, chRel, existingExactBases, existingNormBases, existingIndexLock))
                            {
                                string existingPath = MetadataHelper.ResolveSafeOutputPath(saveFolder, chRel, targetExt);
                                entry.Track.OutputFilePath = existingPath;
                                if (File.Exists(existingPath)) exportedFiles[entry.Index] = (entry.Track, existingPath);
                                SetTrackStatus(entry.Track, TrackDownloadStatus.Skipped, 100, "Already exists in output folder");
                                skippedCount++;
                                if (skippedCount <= MaxIndividualSkipLogs)
                                    LogActivity($"Skipped existing: {entry.Track}", RipPalette.TextMuted);
                                Interlocked.Increment(ref completedCount);
                                lock (progressLock) { trackProgress[entry.Index] = 100.0; }
                            }
                            else
                            {
                                if (dupMode == "rename")
                                {
                                    chRel = MetadataHelper.GetUniqueRelativeBase(saveFolder, chRel, targetExt, existingExactBases, existingIndexLock);
                                    lock (existingIndexLock) { existingExactBases.Add(chRel.Replace('\\', '/')); }
                                }
                                itemsInGroup.Add((entry.Index, entry.Track, chRel));
                            }
                        }

                        if (itemsInGroup.Count == 0)
                            continue;

                        await semaphore.WaitAsync(token);

                        string sourceUrl = group.Key;
                        string tempDir = AppPaths.TempDir;
                        Directory.CreateDirectory(tempDir);
                        string tempBase = $"albumsrc_{Guid.NewGuid():N}";

                        var groupTask = Task.Run(async () =>
                        {
                            string? downloadedSourcePath = null;
                            int processedInGroup = 0;
                            try
                            {
                                token.ThrowIfCancellationRequested();
                                SafeUi(() => progressLbl.Text = $"Downloading full YouTube album for {itemsInGroup.Count} chapter(s)...");
                                LogActivity($"Downloading full source once for {itemsInGroup.Count} chapter(s)...", RipPalette.TextPrimary);

                                bool chapterNeedsMastering = appSettings.AutoNormalize || appSettings.AutoTrimSilence;
                                var (dlOk, dlErr, srcPath) = await DownloadAudioFromYoutube(
                                    sourceUrl,
                                    tempDir,
                                    itemsInGroup[0].Track,
                                    token,
                                    pct =>
                                    {
                                        foreach (var entry in itemsInGroup)
                                        {
                                            SetTrackStatus(entry.Track, TrackDownloadStatus.Downloading, pct * 0.5, throttleRepaint: true);
                                            UpdateLiveProgress(entry.Index, pct * 0.5);
                                        }
                                    },
                                    customBaseNameOverride: tempBase,
                                    skipExtractAudio: chapterNeedsMastering);

                                downloadedSourcePath = srcPath;
                                token.ThrowIfCancellationRequested();

                                if (!dlOk || !File.Exists(srcPath))
                                {
                                    foreach (var entry in itemsInGroup)
                                    {
                                        lock (failedDownloads)
                                        {
                                            failedDownloads.Add($"{entry.Track} ({dlErr})");
                                        }
                                        lock (failedTrackQueries) { failedTrackQueries.Add(entry.Track); }
                                        SetTrackStatus(entry.Track, TrackDownloadStatus.Failed, 0, dlErr);
                                        Interlocked.Increment(ref completedCount);
                                        processedInGroup++;
                                        UpdateLiveProgress(entry.Index, 100.0, force: true);
                                    }
                                    LogActivity($"Failed album download for chapters: {dlErr}", RipPalette.VinylRedBright);
                                    return;
                                }

                                double totalDuration = await AudioStudioEngine.ProbeDuration(srcPath, token);
                                string ext = appSettings.FileExtension;

                                foreach (var (trackIdx, track, cleanBase) in itemsInGroup)
                                {
                                    token.ThrowIfCancellationRequested();

                                    string outPath = MetadataHelper.ResolveSafeOutputPath(saveFolder, cleanBase, ext);
                                    string? outSubDir = Path.GetDirectoryName(outPath);
                                    if (!string.IsNullOrEmpty(outSubDir)) Directory.CreateDirectory(outSubDir);

                                    int doneSnap = Volatile.Read(ref completedCount);
                                    _taskCounterText = $"{doneSnap + 1}/{totalCount}";
                                    UpdateTransportMeta();
                                    SetTrackStatus(track, TrackDownloadStatus.Mastering, 75, "Splitting chapter...");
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
                                        RegisterTrackInIndex(cleanBase, track, existingExactBases, existingNormBases, existingIndexLock);
                                        track.OutputFilePath = outPath;
                                        exportedFiles[trackIdx] = (track, outPath);
                                        SetTrackStatus(track, TrackDownloadStatus.Done, 100, $"Saved to {Path.GetFileName(outPath)}");
                                        _lastDownloadedFile = outPath;
                                        LogActivity($"Split & tagged: {cleanBase}.{ext}", RipPalette.StatusOk);
                                    }
                                    else
                                    {
                                        lock (failedDownloads) { failedDownloads.Add($"{track} ({splitErr})"); }
                                        lock (failedTrackQueries) { failedTrackQueries.Add(track); }
                                        SetTrackStatus(track, TrackDownloadStatus.Failed, 0, splitErr);
                                        LogActivity($"Chapter split failed ({track.Title}): {splitErr}", RipPalette.VinylRedBright);
                                    }

                                    Interlocked.Increment(ref completedCount);
                                    processedInGroup++;
                                    UpdateLiveProgress(trackIdx, 100.0, force: true);
                                }
                            }
                            catch (OperationCanceledException) { }
                            catch (Exception ex)
                            {
                                foreach (var entry in itemsInGroup.Skip(processedInGroup))
                                {
                                    lock (failedDownloads)
                                    {
                                        failedDownloads.Add($"{entry.Track} (Error: {ex.Message})");
                                    }
                                    lock (failedTrackQueries) { failedTrackQueries.Add(entry.Track); }
                                    SetTrackStatus(entry.Track, TrackDownloadStatus.Failed, 0, ex.Message);
                                    Interlocked.Increment(ref completedCount);
                                }
                                LogActivity($"Chapter processing error: {ex.Message}", RipPalette.VinylRedBright);
                            }
                            finally
                            {
                                if (!string.IsNullOrEmpty(downloadedSourcePath))
                                {
                                    try { if (File.Exists(downloadedSourcePath)) File.Delete(downloadedSourcePath); } catch { }
                                }
                                semaphore.Release();
                            }
                        });

                        downloadTasks.Add(groupTask);
                    }

                    var entriesToDownload = new List<(int Index, TrackInfo Track, string CleanBaseName)>();
                    foreach (var (trackIdx, track) in normalEntries)
                    {
                        string cleanBaseName = MetadataHelper.BuildRelativePathFromPattern(track, appSettings.FileNamePattern);
                        if (dupMode == "skip" && TrackExistsInIndex(track, cleanBaseName, existingExactBases, existingNormBases, existingIndexLock))
                        {
                            string existingPath = MetadataHelper.ResolveSafeOutputPath(saveFolder, cleanBaseName, targetExt);
                            track.OutputFilePath = existingPath;
                            if (File.Exists(existingPath)) exportedFiles[trackIdx] = (track, existingPath);
                            SetTrackStatus(track, TrackDownloadStatus.Skipped, 100, "Already exists in output folder");
                            skippedCount++;
                            if (skippedCount <= MaxIndividualSkipLogs)
                                LogActivity($"Skipped existing: {track}", RipPalette.TextMuted);
                            Interlocked.Increment(ref completedCount);
                            lock (progressLock) { trackProgress[trackIdx] = 100.0; }
                        }
                        else
                        {
                            if (dupMode == "rename")
                            {
                                cleanBaseName = MetadataHelper.GetUniqueRelativeBase(saveFolder, cleanBaseName, targetExt, existingExactBases, existingIndexLock);
                                lock (existingIndexLock) { existingExactBases.Add(cleanBaseName.Replace('\\', '/')); }
                            }
                            entriesToDownload.Add((trackIdx, track, cleanBaseName));
                        }
                    }

                    if (skippedCount > 0)
                    {
                        if (skippedCount > MaxIndividualSkipLogs)
                            LogActivity($"...and {skippedCount - MaxIndividualSkipLogs} more existing track(s) skipped.", RipPalette.TextMuted);
                        UpdateLiveProgress(-1, 0, force: true);
                    }

                    foreach (var (trackIdx, track, cleanBaseName) in entriesToDownload)
                    {
                        if (token.IsCancellationRequested) break;

                        await semaphore.WaitAsync(token);

                        var task = Task.Run(async () =>
                        {
                            try
                            {
                                token.ThrowIfCancellationRequested();

                                if (dupMode == "skip" && TrackExistsInIndex(track, cleanBaseName, existingExactBases, existingNormBases, existingIndexLock))
                                {
                                    SetTrackStatus(track, TrackDownloadStatus.Skipped, 100, "Duplicate in current batch");
                                    LogActivity($"Skipped duplicate in batch: {track}", RipPalette.TextMuted);
                                    Interlocked.Increment(ref completedCount);
                                    UpdateLiveProgress(trackIdx, 100.0, force: true);
                                    return;
                                }

                                await Task.Delay(Random.Shared.Next(2000, 5000), token);

                                string ext = targetExt;
                                bool needsMastering = appSettings.AutoNormalize || appSettings.AutoTrimSilence;
                                string finalOutPath = MetadataHelper.ResolveSafeOutputPath(saveFolder, cleanBaseName, ext);
                                string? finalSubDir = Path.GetDirectoryName(finalOutPath);
                                if (!string.IsNullOrEmpty(finalSubDir)) Directory.CreateDirectory(finalSubDir);

                                async Task<(bool Ok, string Err)> DownloadAndFinalizeAsync(string targetUrl, string? fallbackCoverUrl)
                                {
                                    SetTrackStatus(track, TrackDownloadStatus.Downloading, 0, string.Empty);

                                    if (!needsMastering)
                                    {
                                        var (ok, err, outPath) = await DownloadAudioFromYoutube(
                                            targetUrl, saveFolder, track, token, pct =>
                                            {
                                                SetTrackStatus(track, TrackDownloadStatus.Downloading, pct, throttleRepaint: true);
                                                UpdateLiveProgress(trackIdx, pct);
                                            },
                                            customBaseNameOverride: cleanBaseName,
                                            forceOverwrite: forceOverwrite);
                                        if (!ok) return (false, err);

                                        return await FinalizeDownloadedTrack(outPath, outPath, isTempRawInput: false, track, fallbackCoverUrl, token);
                                    }

                                    string rawTempDir = AppPaths.TempDir;
                                    Directory.CreateDirectory(rawTempDir);
                                    string rawBase = $"dlraw_{Guid.NewGuid():N}";
                                    try
                                    {
                                        var (ok, err, rawPath) = await DownloadAudioFromYoutube(
                                            targetUrl, rawTempDir, track, token,
                                            pct =>
                                            {
                                                SetTrackStatus(track, TrackDownloadStatus.Downloading, pct * 0.7, throttleRepaint: true);
                                                UpdateLiveProgress(trackIdx, pct * 0.7);
                                            },
                                            customBaseNameOverride: rawBase,
                                            skipExtractAudio: true);
                                        if (!ok) return (false, err);

                                        return await FinalizeDownloadedTrack(rawPath, finalOutPath, isTempRawInput: true, track, fallbackCoverUrl, token);
                                    }
                                    finally
                                    {
                                        try
                                        {
                                            foreach (string leftover in Directory.GetFiles(rawTempDir, $"{rawBase}.*"))
                                            {
                                                try { File.Delete(leftover); } catch { }
                                            }
                                        }
                                        catch { }
                                    }
                                }

                                if (track.IsDirectYouTube)
                                {
                                    SafeUi(() => progressLbl.Text = $"Downloading: {track}");

                                    var (success, err) = await DownloadAndFinalizeAsync(track.SourceUrl, null);

                                    if (success)
                                    {
                                        track.OutputFilePath = finalOutPath;
                                        exportedFiles[trackIdx] = (track, finalOutPath);
                                        SetTrackStatus(track, TrackDownloadStatus.Done, 100, $"Saved to {Path.GetFileName(finalOutPath)}");
                                        RegisterTrackInIndex(cleanBaseName, track, existingExactBases, existingNormBases, existingIndexLock);
                                    }
                                    else if (!token.IsCancellationRequested)
                                    {
                                        SetTrackStatus(track, TrackDownloadStatus.Failed, 0, err);
                                        lock (failedDownloads) { failedDownloads.Add($"{track} ({err})"); }
                                        lock (failedTrackQueries) { failedTrackQueries.Add(track); }
                                    }

                                    Interlocked.Increment(ref completedCount);
                                    if (!token.IsCancellationRequested)
                                    {
                                        LogActivity(success ? $"Saved & tagged: {cleanBaseName}.{ext}" : $"Failed ({track}): {err}",
                                            success ? RipPalette.StatusOk : RipPalette.VinylRedBright);
                                    }

                                    UpdateLiveProgress(trackIdx, 100.0, force: true);
                                }
                                else
                                {
                                    bool found = false;
                                    int tried = 0;
                                    string lastErr = "0 YouTube search results returned";
                                    string? failedResolvedUrl = null;

                                    if (!string.IsNullOrWhiteSpace(track.ResolvedYouTubeUrl))
                                    {
                                        token.ThrowIfCancellationRequested();
                                        tried++;
                                        SafeUi(() => progressLbl.Text = $"Downloading: {track}");

                                        var (success, err) = await DownloadAndFinalizeAsync(track.ResolvedYouTubeUrl, null);

                                        if (success)
                                        {
                                            track.OutputFilePath = finalOutPath;
                                            exportedFiles[trackIdx] = (track, finalOutPath);
                                            SetTrackStatus(track, TrackDownloadStatus.Done, 100, $"Saved to {Path.GetFileName(finalOutPath)}");
                                            RegisterTrackInIndex(cleanBaseName, track, existingExactBases, existingNormBases, existingIndexLock);
                                            found = true;
                                            LogActivity($"Saved & tagged: {cleanBaseName}.{ext}", RipPalette.StatusOk);
                                        }
                                        else if (!token.IsCancellationRequested)
                                        {
                                            failedResolvedUrl = track.ResolvedYouTubeUrl;
                                            lastErr = err;
                                            LogActivity($"Cached preview URL failed ({track.Title}), searching alternatives: {err}", RipPalette.StatusWarn);
                                        }
                                    }

                                    if (!found && !token.IsCancellationRequested)
                                    {
                                        SetTrackStatus(track, TrackDownloadStatus.Searching, 0, "Searching YouTube...");
                                        var orderedCandidates = await _searchService.SearchOrderedForTrackAsync(
                                            track, appSettings, 5, token, LogSearchMessage);

                                        foreach (var video in orderedCandidates)
                                        {
                                            token.ThrowIfCancellationRequested();
                                            if (!string.IsNullOrEmpty(failedResolvedUrl) &&
                                                video.Url.Equals(failedResolvedUrl, StringComparison.OrdinalIgnoreCase))
                                            {
                                                continue;
                                            }

                                            tried++;
                                            SafeUi(() => progressLbl.Text = $"Downloading: {track}");

                                            var (success, err) = await DownloadAndFinalizeAsync(video.Url, video.ThumbnailUrl);

                                            if (success)
                                            {
                                                track.ResolvedYouTubeUrl = video.Url;
                                                track.OutputFilePath = finalOutPath;
                                                exportedFiles[trackIdx] = (track, finalOutPath);
                                                SetTrackStatus(track, TrackDownloadStatus.Done, 100, $"Saved to {Path.GetFileName(finalOutPath)}");
                                                RegisterTrackInIndex(cleanBaseName, track, existingExactBases, existingNormBases, existingIndexLock);
                                                found = true;
                                                LogActivity($"Saved & tagged: {cleanBaseName}.{ext}", RipPalette.StatusOk);
                                                break;
                                            }

                                            lastErr = err;
                                            LogActivity($"Attempt {tried} failed ({video.Title}): {err}", RipPalette.StatusWarn);
                                        }
                                    }

                                    if (!found && !token.IsCancellationRequested)
                                    {
                                        string reason = tried == 0 ? lastErr : $"yt-dlp failed ({tried} tries): {lastErr}";
                                        SetTrackStatus(track, TrackDownloadStatus.Failed, 0, reason);
                                        lock (failedDownloads) { failedDownloads.Add($"{track} ({reason})"); }
                                        lock (failedTrackQueries) { failedTrackQueries.Add(track); }
                                        LogActivity($"Failed '{track}' -> {reason}", RipPalette.VinylRedBright);
                                    }

                                    Interlocked.Increment(ref completedCount);
                                    UpdateLiveProgress(trackIdx, 100.0, force: true);
                                }
                            }
                            catch (OperationCanceledException)
                            {
                                SetTrackStatus(track, TrackDownloadStatus.Idle, 0, string.Empty);
                            }
                            catch (Exception ex)
                            {
                                SetTrackStatus(track, TrackDownloadStatus.Failed, 0, ex.Message);
                                lock (failedDownloads) { failedDownloads.Add($"{track} (Error: {ex.Message})"); }
                                lock (failedTrackQueries) { failedTrackQueries.Add(track); }
                                LogActivity($"Error downloading '{track}': {ex.Message}", RipPalette.VinylRedBright);
                                ExceptionHandler.LogDownload($"{track} (Error: {ex.Message})");
                            }
                            finally
                            {
                                semaphore.Release();
                            }
                        });

                        downloadTasks.Add(task);
                    }
                }
                catch (OperationCanceledException)
                {
                    // Wait below for active workers to finish cleanly.
                }

                if (downloadTasks.Count > 0)
                {
                    try { await Task.WhenAll(downloadTasks); }
                    catch (OperationCanceledException) { }
                }

                if (token.IsCancellationRequested)
                {
                    foreach (TrackInfo t in selectedItems)
                    {
                        if (t.Status is TrackDownloadStatus.Queued or TrackDownloadStatus.Searching or TrackDownloadStatus.Downloading or TrackDownloadStatus.Mastering)
                            t.ResetStatus();
                    }
                    SafeUi(() => trackList.Invalidate());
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
            }
            catch (Exception ex)
            {
                LogActivity($"Fatal download error: {ex.Message}", RipPalette.VinylRedBright);
                if (!IsDisposed && !Disposing)
                    MessageBox.Show("Fatal Error: " + ex.Message, "Ripify", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                bool wasCancelled = token.IsCancellationRequested;
                int finalCompleted = Volatile.Read(ref completedCount);
                _taskCounterText = $"{finalCompleted}/{totalCount}";

                SafeUi(() =>
                {
                    if (!wasCancelled && progressLbl.Text != "Downloads cancelled.")
                        progressLbl.Text = "Download complete.";

                    downloadSelected.Enabled = true;
                    fetchBTN.Enabled = true;
                    btnSyncPlaylist.Enabled = true;
                    cancelDownloads.Enabled = false;
                });
                UpdateTransportMeta();

                if (!wasCancelled && appSettings.ExportM3u8)
                {
                    var playlistEntries = exportedFiles.Where(x => x.HasValue).Select(x => x!.Value).ToList();
                    if (playlistEntries.Count >= 2)
                    {
                        string plName = !string.IsNullOrWhiteSpace(_currentCollectionName) ? _currentCollectionName : "Ripify Playlist";
                        string? m3uPath = MetadataHelper.ExportM3u8Playlist(saveFolder, plName, playlistEntries);
                        if (!string.IsNullOrEmpty(m3uPath))
                            LogActivity($"Exported playlist: {Path.GetFileName(m3uPath)} ({playlistEntries.Count} tracks)", RipPalette.StatusOk);
                    }
                }

                if (appSettings.PersistQueue)
                    ScheduleQueueSave();

                if (!IsDisposed && !Disposing && IsHandleCreated && !wasCancelled)
                {
                    if (failedDownloads.Count > 0)
                    {
                        var result = MessageBox.Show(
                            $"{failedTrackQueries.Count} track(s) failed to download.\n\n" +
                            "Select the failed tracks in the list to try again?",
                            "Download Errors",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning);

                        if (result == DialogResult.Yes && !IsDisposed && !trackList.IsDisposed)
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
                    else
                    {
                        LogActivity($"Finished ripping {totalCount} track(s).", RipPalette.StatusOk);
                        MessageBox.Show("All selected tracks downloaded successfully.", "Ripify", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                cts?.Dispose();
                cts = null;
            }
        }

        private async Task<(bool Ok, string Error)> FinalizeDownloadedTrack(
            string downloadedPath,
            string finalOutputPath,
            bool isTempRawInput,
            TrackInfo track,
            string? fallbackCoverUrl,
            CancellationToken token)
        {
            if (!File.Exists(downloadedPath))
                return (false, "Downloaded audio file was not found.");

            try
            {
                if (isTempRawInput || appSettings.AutoNormalize || appSettings.AutoTrimSilence)
                {
                    SetTrackStatus(track, TrackDownloadStatus.Mastering, 85, "Mastering with FFmpeg...");
                    SafeUi(() => progressLbl.Text = $"Mastering audio: {track.Title}");
                    var (ok, err) = await AudioStudioEngine.ApplyPostDownloadProcessing(downloadedPath, finalOutputPath, appSettings, token);
                    if (!ok)
                    {
                        if (token.IsCancellationRequested)
                            return (false, "Cancelled");

                        if (isTempRawInput)
                        {
                            LogActivity($"Mastering failed for '{track.Title}' ({err}); retrying clean encode...", RipPalette.StatusWarn);
                            var (fbOk, fbErr) = await AudioStudioEngine.ProcessAudio(new AudioProcessOptions
                            {
                                InputPath = downloadedPath,
                                OutputPath = finalOutputPath,
                                OutputFormat = appSettings.FileExtension,
                                Bitrate = appSettings.AudioBitrate,
                                PreserveTags = false
                            }, token);
                            if (!fbOk)
                                return (false, fbErr);
                        }
                        else
                        {
                            LogActivity($"Post-processing skipped for '{track.Title}': {err}", RipPalette.StatusWarn);
                        }
                    }
                }

                await ApplyTrackMetadata(finalOutputPath, track, fallbackCoverUrl, token);
                _lastDownloadedFile = finalOutputPath;
                return (true, string.Empty);
            }
            finally
            {
                if (isTempRawInput && !downloadedPath.Equals(finalOutputPath, StringComparison.OrdinalIgnoreCase))
                {
                    try { if (File.Exists(downloadedPath)) File.Delete(downloadedPath); } catch { }
                }
            }
        }

        private async Task ApplyTrackMetadata(string filePath, TrackInfo track, string? fallbackCoverUrl, CancellationToken token)
        {
            if (!File.Exists(filePath)) return;
            bool isWav = Path.GetExtension(filePath).Equals(".wav", StringComparison.OrdinalIgnoreCase);

            string? lyricsToEmbed = null;
            if (appSettings.FetchLyrics && (appSettings.EmbedLyrics || appSettings.SaveLrcFile))
            {
                try
                {
                    double durSec = await AudioStudioEngine.ProbeDuration(filePath, token);
                    LyricsResult? lyrics = await LyricsHelper.FetchAsync(track, durSec > 1 ? durSec : null, token);
                    if (lyrics is { HasAny: true })
                    {
                        if (appSettings.SaveLrcFile && !string.IsNullOrWhiteSpace(lyrics.SyncedLyrics))
                            await LyricsHelper.SaveLrcFileAsync(filePath, lyrics.SyncedLyrics, token);

                        if (appSettings.EmbedLyrics && !isWav)
                            lyricsToEmbed = !string.IsNullOrWhiteSpace(lyrics.SyncedLyrics) ? lyrics.SyncedLyrics : lyrics.PlainLyrics;
                    }
                }
                catch (OperationCanceledException) { throw; }
                catch (Exception ex)
                {
                    LogActivity($"Lyrics lookup skipped for '{track.Title}': {ex.Message}", RipPalette.TextMuted);
                }
            }

            if (isWav) return;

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

                MetadataHelper.AddTagsToFile(
                    filePath,
                    track.Title,
                    track.Artist,
                    track.Album,
                    artBytes,
                    track.TrackNumber,
                    track.Genre,
                    year: track.Year,
                    discNumber: track.DiscNumber,
                    lyrics: lyricsToEmbed);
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
                ShowToast("Cancelling, please wait...", forceRefresh: true);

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
            if (_suppressFilterEvents) return;
            filterDebounceTimer.Stop();
            filterDebounceTimer.Start();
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

        private async void trackList_DoubleClick(object? sender, EventArgs e)
        {
            if (trackList.SelectedItem is TrackInfo track)
                await StartPreviewForTrack(track);
        }

        private string? ResolveExistingTrackFilePath(TrackInfo? track)
        {
            if (track == null) return null;
            if (!string.IsNullOrWhiteSpace(track.OutputFilePath) && File.Exists(track.OutputFilePath))
                return track.OutputFilePath;

            string relBase = MetadataHelper.BuildRelativePathFromPattern(track, appSettings.FileNamePattern);
            string ext = appSettings.FileExtension;

            foreach (string dir in new[] { saveFolder, downloadsPath })
            {
                if (string.IsNullOrWhiteSpace(dir) || !Directory.Exists(dir)) continue;
                string candidate = MetadataHelper.ResolveSafeOutputPath(dir, relBase, ext);
                if (File.Exists(candidate)) return candidate;
            }

            return null;
        }

        private void cmsQueueTrack_Opening(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            TrackInfo? selected = trackList.SelectedItem as TrackInfo;
            bool hasSingle = selected != null;
            miQueueListen.Enabled = hasSingle;
            miQueueEdit.Enabled = hasSingle && downloadSelected.Enabled;
            miQueuePickMatch.Enabled = hasSingle && !selected!.IsDirectYouTube && downloadSelected.Enabled && !_pickingMatch;
            miQueuePreview.Enabled = hasSingle;
            miQueueCopy.Enabled = trackList.SelectedItems.Count > 0;
            miQueueSendToStudio.Enabled = hasSingle && ResolveExistingTrackFilePath(selected) != null;
            miQueueRemove.Enabled = trackList.SelectedItems.Count > 0 && downloadSelected.Enabled;
        }

        private async void miQueueSendToStudio_Click(object? sender, EventArgs e)
        {
            if (trackList.SelectedItem is not TrackInfo track) return;
            string? path = ResolveExistingTrackFilePath(track);
            if (string.IsNullOrEmpty(path))
            {
                MessageBox.Show("Download this track first before opening it in Studio.", "Ripify Studio", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            tabStudio.Selected = true;
            await LoadAudioFileIntoStudio(path);
        }

        private void Queue_DragEnter(object? sender, DragEventArgs e)
        {
            if (e.Data == null) return;
            if (e.Data.GetDataPresent(DataFormats.UnicodeText) || e.Data.GetDataPresent(DataFormats.Text))
            {
                string dropped = (e.Data.GetData(DataFormats.UnicodeText) as string
                                  ?? e.Data.GetData(DataFormats.Text) as string
                                  ?? string.Empty).Trim();
                if (!string.IsNullOrWhiteSpace(dropped))
                    e.Effect = DragDropEffects.Copy;
            }
        }

        private void Queue_DragDrop(object? sender, DragEventArgs e)
        {
            if (e.Data == null || !fetchBTN.Enabled) return;
            string dropped = (e.Data.GetData(DataFormats.UnicodeText) as string
                              ?? e.Data.GetData(DataFormats.Text) as string
                              ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(dropped)) return;

            string firstLine = dropped.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault()?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(firstLine)) return;

            playListURL.Text = firstLine;
            tabQueue.Selected = true;
            fetchBTN_Click(fetchBTN, EventArgs.Empty);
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
                ScheduleQueueSave();
                LogActivity($"Updated queued track info: {track}", RipPalette.TextSecondary);
            }
        }

        private async void miQueuePickMatch_Click(object? sender, EventArgs e)
        {
            if (_pickingMatch || trackList.SelectedItem is not TrackInfo track || track.IsDirectYouTube)
                return;

            _pickingMatch = true;
            string prevStatus = progressLbl.Text;
            progressLbl.Text = $"Searching YouTube matches for \"{track.Title}\"...";

            try
            {
                using var searchCts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
                var candidates = await _searchService.SearchOrderedForTrackAsync(track, appSettings, 5, searchCts.Token, LogSearchMessage);

                if (IsDisposed || Disposing) return;

                if (candidates.Count == 0)
                {
                    MessageBox.Show($"No YouTube candidates found for:\n{track.SearchQuery}", "Pick YouTube Match", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var scored = candidates
                    .Select(c => (Candidate: c, Score: MetadataHelper.ScoreYouTubeCandidate(track, c.Title, c.ChannelName, c.Duration, c.IsYouTubeMusic)))
                    .ToList();

                using var dlg = new YouTubeMatchPickerDlg(track, scored);
                if (dlg.ShowDialog(this) == DialogResult.OK && dlg.SelectedCandidate != null)
                {
                    track.ResolvedYouTubeUrl = dlg.SelectedCandidate.Url;
                    if (string.IsNullOrWhiteSpace(track.CoverUrl) && string.IsNullOrWhiteSpace(track.CoverFilePath) && !string.IsNullOrWhiteSpace(dlg.SelectedCandidate.ThumbnailUrl))
                        track.CoverUrl = dlg.SelectedCandidate.ThumbnailUrl;
                    if (track.Status == TrackDownloadStatus.Failed)
                        track.Status = TrackDownloadStatus.Idle;
                    track.StatusMessage = $"Match: {dlg.SelectedCandidate.Title}";
                    trackList.Invalidate();
                    ScheduleQueueSave();
                    LogActivity($"Picked YouTube match for '{track.Title}': {dlg.SelectedCandidate.Title} ({dlg.SelectedCandidate.ChannelName})", RipPalette.StatusOk);
                }
            }
            catch (Exception ex)
            {
                LogActivity($"Match picker error for '{track.Title}': {ex.Message}", RipPalette.VinylRedBright);
                if (!IsDisposed && !Disposing)
                    MessageBox.Show($"Could not load YouTube matches:\n{ex.Message}", "Pick YouTube Match", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _pickingMatch = false;
                if (!IsDisposed && !Disposing)
                    progressLbl.Text = prevStatus;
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
            ScheduleQueueSave();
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
            ClearQueueFilterImmediate();
            trackList.Items.Clear();
            trackQueries.Clear();
            _currentCollectionName = string.Empty;
            _currentSourceUrl = string.Empty;
            _taskCounterText = "0/0";
            _percentText = "0%";
            progressBar1.Value = 0;
            _queueSavePending = false;
            queueSaveTimer.Stop();
            QueueStateStore.Clear();
            progressLbl.Text = "Queue cleared.";
            UpdateQueueUi();
        }
        private static bool IsSyncableUrl(string? url)
        {
            if (string.IsNullOrWhiteSpace(url)) return false;
            ParsedInput parsed = UrlRouter.Parse(url);
            return parsed.Kind is InputKind.YouTubePlaylist
                or InputKind.YouTubeVideoAndPlaylist
                || (parsed.Kind == InputKind.Spotify && parsed.SpotifyType is "playlist" or "album" or "artist" or "collection");
        }

        private string GetCandidateSyncUrl()
        {
            if (IsSyncableUrl(_currentSourceUrl))
                return _currentSourceUrl;
            string box = playListURL.Text.Trim();
            if (IsSyncableUrl(box))
            {
                ParsedInput p = UrlRouter.Parse(box);
                if (p.Kind == InputKind.YouTubeVideoAndPlaylist && !string.IsNullOrWhiteSpace(p.PlaylistId))
                    return $"https://www.youtube.com/playlist?list={Uri.EscapeDataString(p.PlaylistId)}";
                return p.NormalizedUrl;
            }
            return string.Empty;
        }

        private void btnSyncPlaylist_Click(object? sender, EventArgs e)
        {
            if (!btnSyncPlaylist.Enabled) return;

            cmsSyncPlaylists.SuspendLayout();
            try
            {
                while (cmsSyncPlaylists.Items.Count > 0)
                {
                    ToolStripItem old = cmsSyncPlaylists.Items[0];
                    cmsSyncPlaylists.Items.RemoveAt(0);
                    old.Dispose();
                }

                string currentUrl = GetCandidateSyncUrl();
                PinnedPlaylist? existingPin = string.IsNullOrEmpty(currentUrl)
                    ? null
                    : _pinnedPlaylists.FirstOrDefault(p => p.Url.Equals(currentUrl, StringComparison.OrdinalIgnoreCase));

                string currentLabel = !string.IsNullOrEmpty(currentUrl)
                    ? $"Sync Now: {(!string.IsNullOrWhiteSpace(_currentCollectionName) && currentUrl.Equals(_currentSourceUrl, StringComparison.OrdinalIgnoreCase) ? _currentCollectionName : (existingPin?.Name ?? "URL in Bar"))}"
                    : "Sync Current Playlist (load one first)";

                var miSyncCurrent = new ToolStripMenuItem(TruncateMenuText(currentLabel, 48))
                {
                    Enabled = !string.IsNullOrEmpty(currentUrl) && fetchBTN.Enabled,
                    Padding = new Padding(6, 4, 8, 4)
                };
                miSyncCurrent.Click += async (_, _) => await SyncPlaylistAsync(currentUrl, existingPin);
                cmsSyncPlaylists.Items.Add(miSyncCurrent);

                var miPin = new ToolStripMenuItem(existingPin != null ? "Unpin Current Playlist" : "Pin Current Playlist")
                {
                    Enabled = !string.IsNullOrEmpty(currentUrl),
                    Padding = new Padding(6, 4, 8, 4)
                };
                miPin.Click += (_, _) =>
                {
                    if (existingPin != null)
                    {
                        _pinnedPlaylists.Remove(existingPin);
                        QueueStateStore.SavePinnedPlaylists(_pinnedPlaylists);
                        LogActivity($"Unpinned playlist: {existingPin.Name}", RipPalette.TextSecondary);
                    }
                    else
                    {
                        PinPlaylist(currentUrl);
                    }
                };
                cmsSyncPlaylists.Items.Add(miPin);

                cmsSyncPlaylists.Items.Add(new ToolStripSeparator());

                var miLiked = new ToolStripMenuItem("Fetch / Sync Spotify Liked Songs")
                {
                    Enabled = fetchBTN.Enabled,
                    Padding = new Padding(6, 4, 8, 4)
                };
                miLiked.Click += (_, _) => rowLikedSongs_Click(miLiked, EventArgs.Empty);
                cmsSyncPlaylists.Items.Add(miLiked);

                if (_pinnedPlaylists.Count > 0)
                {
                    cmsSyncPlaylists.Items.Add(new ToolStripSeparator());

                    var miHeader = new ToolStripMenuItem("PINNED PLAYLISTS")
                    {
                        Enabled = false,
                        ForeColor = RipPalette.TextMuted,
                        Padding = new Padding(6, 2, 8, 2)
                    };
                    cmsSyncPlaylists.Items.Add(miHeader);

                    foreach (PinnedPlaylist pin in _pinnedPlaylists.ToList())
                    {
                        PinnedPlaylist captured = pin;
                        string syncedHint = pin.LastSyncedUtc > DateTime.MinValue
                            ? $" ({pin.LastSyncedUtc.ToLocalTime():MMM d})"
                            : string.Empty;
                        var miPinItem = new ToolStripMenuItem(TruncateMenuText($"{pin.Name}{syncedHint}", 48))
                        {
                            Enabled = fetchBTN.Enabled,
                            ToolTipText = pin.Url,
                            Padding = new Padding(6, 4, 8, 4)
                        };
                        miPinItem.Click += async (_, _) => await SyncPlaylistAsync(captured.Url, captured);
                        cmsSyncPlaylists.Items.Add(miPinItem);
                    }

                    cmsSyncPlaylists.Items.Add(new ToolStripSeparator());

                    var miRemoveMenu = new ToolStripMenuItem("Remove Pinned")
                    {
                        Padding = new Padding(6, 4, 8, 4)
                    };
                    foreach (PinnedPlaylist pin in _pinnedPlaylists.ToList())
                    {
                        PinnedPlaylist captured = pin;
                        var miRem = new ToolStripMenuItem(TruncateMenuText(pin.Name, 44));
                        miRem.Click += (_, _) =>
                        {
                            _pinnedPlaylists.Remove(captured);
                            QueueStateStore.SavePinnedPlaylists(_pinnedPlaylists);
                            LogActivity($"Removed pinned playlist: {captured.Name}", RipPalette.TextSecondary);
                        };
                        miRemoveMenu.DropDownItems.Add(miRem);
                    }
                    cmsSyncPlaylists.Items.Add(miRemoveMenu);
                }
            }
            finally
            {
                cmsSyncPlaylists.ResumeLayout(true);
            }

            Size menuSize = cmsSyncPlaylists.GetPreferredSize(Size.Empty);
            Rectangle wa = Screen.FromControl(btnSyncPlaylist).WorkingArea;
            Point belowLeft = btnSyncPlaylist.PointToScreen(new Point(0, btnSyncPlaylist.Height + 3));
            Point belowRight = btnSyncPlaylist.PointToScreen(new Point(btnSyncPlaylist.Width, btnSyncPlaylist.Height + 3));
            int x = (belowLeft.X + menuSize.Width > wa.Right - 4) ? belowRight.X - menuSize.Width : belowLeft.X;
            int y = belowLeft.Y;
            x = Math.Clamp(x, wa.Left + 4, Math.Max(wa.Left + 4, wa.Right - menuSize.Width - 4));
            y = Math.Clamp(y, wa.Top + 4, Math.Max(wa.Top + 4, wa.Bottom - menuSize.Height - 4));
            cmsSyncPlaylists.Show(new Point(x, y), ToolStripDropDownDirection.BelowRight);
        }

        private static string TruncateMenuText(string text, int maxChars)
        {
            if (string.IsNullOrEmpty(text) || text.Length <= maxChars) return text;
            return text[..(maxChars - 1)] + "…";
        }

        private void PinPlaylist(string url)
        {
            string name = !string.IsNullOrWhiteSpace(_currentCollectionName) && url.Equals(_currentSourceUrl, StringComparison.OrdinalIgnoreCase)
                ? _currentCollectionName
                : (url.Contains("/collection/tracks", StringComparison.OrdinalIgnoreCase) ? "Liked Songs" : "Pinned Playlist");

            var knownKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (url.Equals(_currentSourceUrl, StringComparison.OrdinalIgnoreCase))
            {
                foreach (TrackInfo t in trackQueries)
                {
                    if (t.Status is TrackDownloadStatus.Done or TrackDownloadStatus.Skipped)
                        knownKeys.Add(QueueStateStore.BuildTrackKey(t));
                }
            }

            var pin = new PinnedPlaylist
            {
                Name = name,
                Url = url,
                LastSyncedUtc = DateTime.UtcNow,
                KnownTrackKeys = knownKeys.ToList()
            };

            _pinnedPlaylists.Add(pin);
            QueueStateStore.SavePinnedPlaylists(_pinnedPlaylists);
            LogActivity($"Pinned playlist: {pin.Name}", RipPalette.StatusOk);
            ShowToast($"Pinned \"{pin.Name}\".");
        }

        private string ResolveSyncOutputFolder(string collectionName)
        {
            string root = !string.IsNullOrWhiteSpace(appSettings.DownloadPath) && Directory.Exists(appSettings.DownloadPath)
                ? appSettings.DownloadPath
                : (!string.IsNullOrWhiteSpace(saveFolder) && Directory.Exists(saveFolder) ? saveFolder : string.Empty);

            if (string.IsNullOrEmpty(root)) return string.Empty;

            if (appSettings.PlaylistSubfolder && !string.IsNullOrWhiteSpace(collectionName))
            {
                string subName = MetadataHelper.SanitizeName(collectionName, 80, "Playlist");
                string rootLeaf = Path.GetFileName(root.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
                return rootLeaf.Equals(subName, StringComparison.OrdinalIgnoreCase) ? root : Path.Combine(root, subName);
            }

            return root;
        }

        private async Task SyncPlaylistAsync(string url, PinnedPlaylist? pinned)
        {
            if (string.IsNullOrWhiteSpace(url) || !fetchBTN.Enabled) return;

            StopPreviewPlayback(resetUi: true);
            fetchBTN.Enabled = false;
            btnSyncPlaylist.Enabled = false;
            progressBar1.Value = 0;
            progressLbl.Text = "Syncing playlist...";

            try { _fetchCts?.Cancel(); } catch { }
            _fetchCts?.Dispose();
            var requestCts = new CancellationTokenSource();
            _fetchCts = requestCts;
            CancellationToken syncToken = requestCts.Token;

            var progressForm = new ProgressForm();
            progressForm.CancelRequested += (_, _) =>
            {
                try { requestCts.Cancel(); } catch { }
            };
            progressForm.Show(this);

            string previousCollection = _currentCollectionName;
            string previousSourceUrl = _currentSourceUrl;

            try
            {
                string effectiveUrl = url;
                if (UrlRouter.IsShortSpotifyUrl(effectiveUrl))
                    effectiveUrl = await UrlRouter.ResolveShortUrlAsync(effectiveUrl, syncToken);

                ParsedInput parsed = UrlRouter.Parse(effectiveUrl);
                var fetchedTracks = new List<TrackInfo>();
                string resolvedCollection = pinned?.Name ?? string.Empty;
                Stopwatch sw = Stopwatch.StartNew();

                if (parsed.Kind is InputKind.YouTubePlaylist or InputKind.YouTubeVideoAndPlaylist && !string.IsNullOrWhiteSpace(parsed.PlaylistId))
                {
                    string plUrl = $"https://www.youtube.com/playlist?list={Uri.EscapeDataString(parsed.PlaylistId)}";
                    effectiveUrl = plUrl;
                    progressForm.UpdateStatusText("Syncing YouTube playlist...");
                    try
                    {
                        var plInfo = await _searchService.Client.Playlists.GetAsync(plUrl, syncToken);
                        if (!string.IsNullOrWhiteSpace(plInfo.Title))
                            resolvedCollection = plInfo.Title;
                    }
                    catch (OperationCanceledException) { throw; }
                    catch { }

                    int idx = 0;
                    await foreach (var video in _searchService.Client.Playlists.GetVideosAsync(plUrl, syncToken))
                    {
                        idx++;
                        string? thumb = video.Thumbnails.OrderByDescending(t => t.Resolution.Area).FirstOrDefault()?.Url;
                        fetchedTracks.Add(MetadataHelper.FromYouTubeVideo(video.Title, video.Author.ChannelTitle, video.Url, thumb, idx));
                        progressForm.UpdateStatusText($"Scanning YouTube playlist... ({idx} tracks)");
                        UpdateFetchStatus(progressForm, idx, 0, sw.Elapsed);
                    }
                }
                else if (parsed.Kind == InputKind.Spotify && !string.IsNullOrEmpty(parsed.SpotifyType) && !string.IsNullOrEmpty(parsed.SpotifyId))
                {
                    effectiveUrl = parsed.NormalizedUrl;
                    _currentCollectionName = resolvedCollection;
                    await ProcessSpotifyPlaylist(effectiveUrl, parsed.SpotifyType, parsed.SpotifyId, progressForm, syncToken, collectInto: fetchedTracks);
                    if (!string.IsNullOrWhiteSpace(_currentCollectionName))
                        resolvedCollection = _currentCollectionName;
                }
                else
                {
                    throw new InvalidOperationException("This URL is not a supported playlist, album, artist, or Liked Songs link.");
                }

                syncToken.ThrowIfCancellationRequested();

                string targetFolder = ResolveSyncOutputFolder(resolvedCollection);
                string ext = appSettings.FileExtension;
                bool recursive = MetadataHelper.PatternUsesSubfolders(appSettings.FileNamePattern);
                object indexLock = new();
                var (exactBases, normStems) = !string.IsNullOrEmpty(targetFolder) && Directory.Exists(targetFolder)
                    ? await Task.Run(() => BuildExistingTrackIndex(targetFolder, ext, recursive), syncToken)
                    : (new HashSet<string>(StringComparer.OrdinalIgnoreCase), new HashSet<string>(StringComparer.OrdinalIgnoreCase));

                var knownKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                if (pinned?.KnownTrackKeys != null)
                {
                    foreach (string k in pinned.KnownTrackKeys)
                        knownKeys.Add(k);
                }

                if (pinned == null && effectiveUrl.Equals(previousSourceUrl, StringComparison.OrdinalIgnoreCase))
                {
                    foreach (TrackInfo t in trackQueries)
                    {
                        if (t.Status is TrackDownloadStatus.Done or TrackDownloadStatus.Skipped)
                            knownKeys.Add(QueueStateStore.BuildTrackKey(t));
                    }
                }

                var newTracks = new List<TrackInfo>();
                int alreadyPresent = 0;
                foreach (TrackInfo t in fetchedTracks)
                {
                    string key = QueueStateStore.BuildTrackKey(t);
                    string relBase = MetadataHelper.BuildRelativePathFromPattern(t, appSettings.FileNamePattern);
                    bool onDisk = !string.IsNullOrEmpty(targetFolder) && TrackExistsInIndex(t, relBase, exactBases, normStems, indexLock);
                    bool inKnown = knownKeys.Contains(key);

                    if (onDisk || inKnown)
                    {
                        alreadyPresent++;
                        knownKeys.Add(key);
                    }
                    else
                    {
                        newTracks.Add(t);
                    }
                }

                if (pinned != null)
                {
                    if (!string.IsNullOrWhiteSpace(resolvedCollection))
                        pinned.Name = resolvedCollection;
                    pinned.LastSyncedUtc = DateTime.UtcNow;
                    pinned.KnownTrackKeys = knownKeys.ToList();
                    QueueStateStore.SavePinnedPlaylists(_pinnedPlaylists);
                }

                if (newTracks.Count == 0)
                {
                    _currentCollectionName = previousCollection;
                    _currentSourceUrl = previousSourceUrl;
                    string upToDate = $"Playlist is up to date ({alreadyPresent} existing track(s), 0 new).";
                    SafeUi(() => progressLbl.Text = upToDate);
                    LogActivity($"Sync complete ({resolvedCollection}): {upToDate}", RipPalette.StatusOk);
                    ShowToast("Playlist is up to date (0 new tracks).", forceRefresh: true);
                    return;
                }

                ClearQueueFilterImmediate();
                trackList.Items.Clear();
                trackQueries.Clear();
                _currentCollectionName = resolvedCollection;
                _currentSourceUrl = effectiveUrl;
                playListURL.Text = effectiveUrl;

                AppendTracksToQueue(newTracks);
                SelectAllQueueTracks();
                _taskCounterText = $"0/{newTracks.Count}";
                string summary = $"Sync found {newTracks.Count} new track(s) ({alreadyPresent} already synced/downloaded).";
                SafeUi(() => progressLbl.Text = summary);
                UpdateQueueUi();
                LogActivity($"Sync complete ({resolvedCollection}): {summary}", RipPalette.StatusOk);
                ShowToast($"Found {newTracks.Count} new track(s)!", forceRefresh: true);
                ScheduleQueueSave();
            }
            catch (OperationCanceledException)
            {
                _currentCollectionName = previousCollection;
                _currentSourceUrl = previousSourceUrl;
                SafeUi(() => progressLbl.Text = "Playlist sync cancelled.");
                LogActivity("Playlist sync cancelled by user.", RipPalette.StatusWarn);
            }
            catch (Exception ex)
            {
                _currentCollectionName = previousCollection;
                _currentSourceUrl = previousSourceUrl;
                LogActivity($"Playlist sync error: {ex.Message}", RipPalette.VinylRedBright);
                if (!IsDisposed && !Disposing)
                {
                    progressForm.Hide();
                    MessageBox.Show($"Could not sync playlist:\n{ex.Message}", "Sync Playlist", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                try { if (!progressForm.IsDisposed) progressForm.Close(); } catch { }
                try { if (!progressForm.IsDisposed) progressForm.Dispose(); } catch { }
                if (ReferenceEquals(_fetchCts, requestCts)) _fetchCts = null;
                requestCts.Dispose();
                SafeUi(() =>
                {
                    fetchBTN.Enabled = true;
                    btnSyncPlaylist.Enabled = true;
                });
            }
        }

        private void rowSpotifyLogin_Click(object? sender, EventArgs e)
        {
            using var dlg = new SpotifyLoginDlg();
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                appSettings.SpotifySignedInHint = dlg.IsSignedIn;
                appSettings.Save();
                ReloadUserConfigAndStatus();
                LogActivity(dlg.IsSignedIn
                    ? "Signed in to Spotify in embedded browser (private playlists & Liked Songs unlocked)."
                    : "Signed out of Spotify in embedded browser.",
                    dlg.IsSignedIn ? RipPalette.StatusOk : RipPalette.TextSecondary);
            }
        }

        private void rowLikedSongs_Click(object? sender, EventArgs e)
        {
            if (!fetchBTN.Enabled) return;

            if (!appSettings.SpotifySignedInHint)
            {
                var ask = MessageBox.Show(
                    "Spotify Liked Songs requires signing in to your Spotify account first.\n\nOpen the Spotify sign-in window now?",
                    "Spotify Sign In Required",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (ask != DialogResult.Yes) return;
                rowSpotifyLogin_Click(rowSpotifyLogin, EventArgs.Empty);
                if (!appSettings.SpotifySignedInHint) return;
            }

            playListURL.Text = "https://open.spotify.com/collection/tracks";
            tabQueue.Selected = true;
            fetchBTN_Click(fetchBTN, EventArgs.Empty);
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
            FlushPendingVolumeSave();
            using var settings = new Settings();
            settings.ShowDialog(this);
            CookieHelper.ResetBrowserCookieFailures();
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

            try
            {
                Process.Start(new ProcessStartInfo(target) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                ExceptionHandler.LogError(ex);
                MessageBox.Show($"Could not open folder: {ex.Message}", "Ripify", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
            try
            {
                Process.Start(new ProcessStartInfo(AppPaths.BaseDirectory) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                ExceptionHandler.LogError(ex);
                MessageBox.Show($"Could not open app directory: {ex.Message}", "Ripify", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void rowReloadConfig_Click(object? sender, EventArgs e)
        {
            CookieHelper.ResetBrowserCookieFailures();
            ReloadUserConfigAndStatus();
            LogActivity("Reloaded settings.json and re-checked cookies status.", RipPalette.StatusOk);
        }

        private async void rowUpdateYtDlp_Click(object? sender, EventArgs e)
        {
            string ytDlpPath = AppPaths.YtDlpPath;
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
            _previewIsLocalFile = false;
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
            var requestCts = new CancellationTokenSource();
            _previewCts = requestCts;
            CancellationToken ct = requestCts.Token;

            previewPlaybackTimer.Stop();
            _previewPlayer.Close();

            _previewLoadedTrack = track;
            _previewLoading = true;
            _previewIsLocalFile = false;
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
                string? playbackPath = null;
                string? cacheKey = null;
                float[]? cachedPeaks = null;
                double cachedDuration = 0;
                bool isLocalFile = false;

                string? localPath = ResolveExistingTrackFilePath(track);
                if (!string.IsNullOrEmpty(localPath) && File.Exists(localPath))
                {
                    string localExt = Path.GetExtension(localPath).ToLowerInvariant();
                    if (localExt is ".mp3" or ".m4a" or ".wav" or ".aac")
                    {
                        playbackPath = localPath;
                        isLocalFile = true;
                    }
                    else
                    {
                        lblPreviewTime.Text = "Decoding...";
                        PreviewReadyResult localReady = await AudioStudioEngine.DecodeLocalPreviewAsync(localPath, ct);
                        playbackPath = localReady.FilePath;
                        cacheKey = $"local|{localPath}";
                        cachedPeaks = localReady.CachedPeaks;
                        cachedDuration = localReady.DurationSeconds;
                        isLocalFile = true;
                    }
                }
                else
                {
                    string videoUrl = track.IsDirectYouTube ? track.SourceUrl : track.ResolvedYouTubeUrl;

                    if (string.IsNullOrWhiteSpace(videoUrl))
                    {
                        var ordered = await _searchService.SearchOrderedForTrackAsync(track, appSettings, 1, ct, LogSearchMessage);
                        YouTubeSearchCandidate? best = ordered.FirstOrDefault();

                        if (best == null)
                            throw new InvalidOperationException("No matching YouTube track found to preview.");

                        videoUrl = best.Url;
                        track.ResolvedYouTubeUrl = videoUrl;
                        ScheduleQueueSave();

                        if (string.IsNullOrWhiteSpace(track.CoverUrl) && string.IsNullOrWhiteSpace(track.CoverFilePath) && !string.IsNullOrWhiteSpace(best.ThumbnailUrl))
                        {
                            track.CoverUrl = best.ThumbnailUrl;
                            _ = LoadMiniPlayerCoverAsync(track);
                        }
                    }

                    PreviewReadyResult ready = await AudioStudioEngine.DownloadPreviewForPlaybackAsync(
                        videoUrl,
                        appSettings,
                        onWarning: msg =>
                        {
                            LogActivity(msg, RipPalette.StatusWarn);
                            SafeUi(ReloadUserConfigAndStatus);
                        },
                        ct: ct);

                    playbackPath = ready.FilePath;
                    cacheKey = videoUrl;
                    cachedPeaks = ready.CachedPeaks;
                    cachedDuration = ready.DurationSeconds;
                }

                if (ct.IsCancellationRequested || !ReferenceEquals(_previewCts, requestCts) || IsDisposed || Disposing)
                    return;

                if (string.IsNullOrEmpty(playbackPath) || !_previewPlayer.Load(playbackPath, deleteOnClose: false))
                {
                    _previewPlayer.Close();
                    throw new InvalidOperationException($"Audio player could not open preview: {_previewPlayer.LastError ?? "Unknown error"}");
                }

                double duration = cachedDuration > 0 ? cachedDuration : _previewPlayer.TotalDurationSeconds;
                _previewIsLocalFile = isLocalFile;
                _previewPlayer.SetVolume(sldPreviewVolume.Value);

                double startPos = (!isLocalFile && track.HasChapterRange && duration > 0)
                    ? Math.Clamp(track.ChapterStartSeconds!.Value, 0, duration)
                    : 0;

                if (cachedPeaks is { Length: > 0 } && duration > 0)
                    miniWaveform.SetWaveform(cachedPeaks, duration);
                else
                    miniWaveform.SetDurationOnly(duration);

                miniWaveform.PositionSeconds = startPos;
                _previewPlayer.PlayFrom(startPos);

                _previewLoading = false;
                btnPreviewPlay.Enabled = true;
                btnPreviewStop.Enabled = true;
                btnPreviewPlay.Text = "❚❚";
                lblPreviewArtist.Text = !string.IsNullOrWhiteSpace(track.Artist) ? track.Artist : "Playing preview";
                UpdatePreviewTimeLabel(startPos, duration);
                previewPlaybackTimer.Start();

                if (cachedPeaks is not { Length: > 0 })
                {
                    string pathSnap = playbackPath;
                    string? keySnap = cacheKey;
                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            var (peaks, peakDur) = await AudioStudioEngine.ComputeWaveformPeaksAsync(pathSnap, 220, ct).ConfigureAwait(false);
                            if (ct.IsCancellationRequested || peaks.Length == 0) return;
                            if (!string.IsNullOrEmpty(keySnap))
                                AudioStudioEngine.UpdateCachedPreviewPeaks(keySnap, peaks, peakDur);

                            SafeUi(() =>
                            {
                                if (ct.IsCancellationRequested || !ReferenceEquals(_previewCts, requestCts) || !ReferenceEquals(_previewLoadedTrack, track))
                                    return;
                                double finalDur = peakDur > 0 ? peakDur : miniWaveform.DurationSeconds;
                                miniWaveform.SetWaveform(peaks, finalDur, preservePosition: true);
                            });
                        }
                        catch (OperationCanceledException) { }
                        catch { }
                    }, ct);
                }
            }
            catch (OperationCanceledException)
            {
                if (ReferenceEquals(_previewCts, requestCts) && !IsDisposed && !Disposing)
                    _previewLoading = false;
            }
            catch (Exception ex)
            {
                if (!ReferenceEquals(_previewCts, requestCts) || IsDisposed || Disposing)
                    return;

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

            bool hitChapterEnd = !_previewIsLocalFile &&
                                 _previewLoadedTrack is { HasChapterRange: true } &&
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
                ScheduleVolumeSave();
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

        private bool _reloadingFxPresets;

        private void ReloadStudioFxPresets(string? selectName = null)
        {
            string target = selectName ?? cmbStudioFx.SelectedItem?.ToString() ?? "None";
            _reloadingFxPresets = true;
            cmbStudioFx.BeginUpdate();
            try
            {
                cmbStudioFx.Items.Clear();
                foreach (AudioFxPreset preset in AudioFxPresetStore.GetAllPresets())
                    cmbStudioFx.Items.Add(preset.Name);

                int idx = cmbStudioFx.Items.IndexOf(target);
                cmbStudioFx.SelectedIndex = idx >= 0 ? idx : (cmbStudioFx.Items.Count > 0 ? 0 : -1);
            }
            finally
            {
                cmbStudioFx.EndUpdate();
                _reloadingFxPresets = false;
            }
            RefreshStudioClearFxState();
        }

        private void cmbStudioFx_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_reloadingFxPresets) return;
            RefreshStudioClearFxState();
            if (!_studioBusy && cmbStudioFx.SelectedItem is string name &&
                AudioFxPresetStore.TryFindPreset(name, out AudioFxPreset preset) &&
                !string.IsNullOrWhiteSpace(preset.Description) &&
                !preset.Name.Equals("None", StringComparison.OrdinalIgnoreCase))
            {
                string tag = preset.IsBuiltIn ? "Preset" : "Custom Preset";
                lblStudioStatus.Text = $"{tag}: {preset.Name} | {preset.Description}";
            }
        }

        private void btnStudioManageFx_Click(object? sender, EventArgs e)
        {
            if (_studioBusy) return;
            string? current = cmbStudioFx.SelectedItem?.ToString();
            using var dlg = new FxPresetEditorDlg(current);
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                ReloadStudioFxPresets(dlg.SelectedPresetName ?? current);
            }
        }

        private void InitializeStudioTab()
        {
            ReloadStudioFxPresets("None");
            SyncStudioDefaultsFromSettings();

            tglStudioNormalize.CheckedChanged += (_, _) => RefreshStudioClearFxState();
            tglStudioSilence.CheckedChanged += (_, _) => RefreshStudioClearFxState();
            numStudioFadeIn.ValueChanged += (_, _) => RefreshStudioClearFxState();
            numStudioFadeOut.ValueChanged += (_, _) => RefreshStudioClearFxState();
            studioWaveform.TrimRangeChanged += (_, _) => RefreshStudioClearFxState();

            txtTagTitle.TextChanged += StudioTagField_Changed;
            txtTagArtist.TextChanged += StudioTagField_Changed;
            txtTagAlbum.TextChanged += StudioTagField_Changed;
            txtTagGenre.TextChanged += StudioTagField_Changed;
            numTagTrack.ValueChanged += StudioTagField_Changed;
        }

        private void StudioTagField_Changed(object? sender, EventArgs e)
        {
            if (_loadingStudioTags || string.IsNullOrWhiteSpace(_studioCurrentFile)) return;
            _studioTagsDirty = true;
            lblTagStatus.Text = "Unsaved tag edits | click Save Tags.";
            lblTagStatus.ForeColor = RipPalette.StatusWarn;
        }

        private void RefreshStudioClearFxState()
        {
            bool hasFile = !string.IsNullOrWhiteSpace(_studioCurrentFile) && File.Exists(_studioCurrentFile);
            btnStudioClearFx.Enabled = !_studioBusy && hasFile && (_studioFxPreviewActive || HasAnyStudioFilterSelected());
        }

        private static string GetUniqueStudioOutputPath(string dir, string baseName, string ext)
        {
            string first = Path.Combine(dir, $"{baseName}_studio.{ext}");
            if (!File.Exists(first)) return first;

            for (int n = 2; n < 10000; n++)
            {
                string candidate = Path.Combine(dir, $"{baseName}_studio_{n}.{ext}");
                if (!File.Exists(candidate)) return candidate;
            }

            return Path.Combine(dir, $"{baseName}_studio_{Guid.NewGuid():N}.{ext}");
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
                ScheduleVolumeSave();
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
            btnStudioManageFx.Enabled = !busy;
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
                if (IsDisposed || Disposing)
                {
                    try { if (File.Exists(result.PreviewWavPath)) File.Delete(result.PreviewWavPath); } catch { }
                    return;
                }

                if (!_studioPlayer.Load(result.PreviewWavPath))
                {
                    _studioPlayer.Close();
                    throw new InvalidOperationException($"Audio player could not open file: {_studioPlayer.LastError ?? "Unknown error"}");
                }
                _studioPlayer.SetVolume(sldStudioVolume.Value);
                studioWaveform.SetWaveform(result.Peaks, result.DurationSeconds);
                _studioFxPreviewActive = false;
                _studioOrigDuration = result.DurationSeconds;
                _studioOrigTrimStart = 0;
                _studioOrigTrimEnd = result.DurationSeconds;

                LocalAudioTags tags = MetadataHelper.ReadTagsFromFile(filePath);
                _loadingStudioTags = true;
                try
                {
                    txtTagTitle.Text = tags.Title;
                    txtTagArtist.Text = tags.Artist;
                    txtTagAlbum.Text = tags.Album;
                    txtTagGenre.Text = tags.Genre;
                    numTagTrack.Value = Math.Clamp(tags.TrackNumber, (int)numTagTrack.Minimum, (int)numTagTrack.Maximum);
                }
                finally
                {
                    _loadingStudioTags = false;
                }
                _studioCoverBytes = tags.CoverArtBytes;
                _studioCoverCleared = false;
                _studioTagsDirty = false;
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
                _studioTagsDirty = true;
                SetStudioCoverPreview(_studioCoverBytes);
                lblTagStatus.Text = "Cover loaded | click Save Tags.";
                lblTagStatus.ForeColor = RipPalette.StatusWarn;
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
            _studioTagsDirty = true;
            SetStudioCoverPreview(null);
            lblTagStatus.Text = "Cover cleared | click Save Tags.";
            lblTagStatus.ForeColor = RipPalette.StatusWarn;
        }

        private void btnStudioSaveTags_Click(object? sender, EventArgs e)
        {
            SaveStudioTagsToDisk(showWavNotice: true);
        }

        private bool SaveStudioTagsToDisk(bool showWavNotice)
        {
            if (string.IsNullOrWhiteSpace(_studioCurrentFile) || !File.Exists(_studioCurrentFile))
                return false;

            if (Path.GetExtension(_studioCurrentFile).Equals(".wav", StringComparison.OrdinalIgnoreCase))
            {
                if (showWavNotice)
                    MessageBox.Show("WAV files have limited ID3 support. Export as MP3, FLAC, or M4A to embed full tags and cover art.", "Ripify Studio", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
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

                _studioTagsDirty = false;
                lblTagStatus.Text = "Tags saved!";
                lblTagStatus.ForeColor = RipPalette.StatusOk;
                LogActivity($"Saved tags to: {Path.GetFileName(_studioCurrentFile)}", RipPalette.StatusOk);
                return true;
            }
            catch (Exception ex)
            {
                lblTagStatus.Text = "Tag save failed.";
                lblTagStatus.ForeColor = RipPalette.VinylRedBright;
                MessageBox.Show($"Could not save tags:\n{ex.Message}", "Ripify Studio", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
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

            bool isSourceWav = Path.GetExtension(_studioCurrentFile).Equals(".wav", StringComparison.OrdinalIgnoreCase);
            if (_studioTagsDirty && !isSourceWav)
            {
                var saveAsk = MessageBox.Show(
                    "You have unsaved tag/cover edits in Studio.\n\n" +
                    "Yes: Save tags first, then export (included in the exported file)\n" +
                    "No: Export without your unsaved tag edits\n" +
                    "Cancel: Go back",
                    "Unsaved Tag Edits",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (saveAsk == DialogResult.Cancel) return;
                if (saveAsk == DialogResult.Yes && !SaveStudioTagsToDisk(showWavNotice: false)) return;
            }

            string outExt = GetSelectedStudioFormat();
            string dir = Path.GetDirectoryName(_studioCurrentFile)!;
            string baseName = Path.GetFileNameWithoutExtension(_studioCurrentFile);

            string outputPath = tglStudioOverwrite.Checked
                ? Path.Combine(dir, $"{baseName}.{outExt}")
                : GetUniqueStudioOutputPath(dir, baseName, outExt);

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
                TwoPassLoudnorm = appSettings.TwoPassLoudnorm,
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
                    ShowToast($"Saved {Path.GetFileName(outputPath)}");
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
            if (_studioBatchCts != null)
            {
                btnStudioBatchRun.Enabled = false;
                btnStudioBatchRun.Text = "Cancelling...";
                lblStudioStatus.Text = "Cancelling studio batch...";
                try { _studioBatchCts.Cancel(); } catch { }
                return;
            }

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

            var batchCts = new CancellationTokenSource();
            _studioBatchCts = batchCts;
            CancellationToken ct = batchCts.Token;

            prgStudio.Maximum = files.Length;
            prgStudio.Value = 0;
            SetStudioBusy(true, $"Batch processing 0/{files.Length} file(s)...");
            btnStudioBatchRun.Text = "Cancel Batch";
            btnStudioBatchRun.ButtonStyle = RipButtonStyle.Danger;
            btnStudioBatchRun.Enabled = true;

            LogActivity($"Studio batch started: {files.Length} file(s) -> {outExt.ToUpperInvariant()} (FX: {fxPreset}, Norm: {normalize}, Silence: {silence})", RipPalette.TextPrimary);

            int okCount = 0;
            int failCount = 0;
            bool wasCancelled = false;

            try
            {
                for (int i = 0; i < files.Length; i++)
                {
                    if (ct.IsCancellationRequested)
                    {
                        wasCancelled = true;
                        break;
                    }

                    string src = files[i];
                    string dir = Path.GetDirectoryName(src)!;
                    string baseName = Path.GetFileNameWithoutExtension(src);
                    string dst = overwrite
                        ? Path.Combine(dir, $"{baseName}.{outExt}")
                        : GetUniqueStudioOutputPath(dir, baseName, outExt);

                    lblStudioStatus.Text = $"Batch ({i + 1}/{files.Length}): {Path.GetFileName(src)}";

                    var (success, err) = await AudioStudioEngine.ProcessAudio(new AudioProcessOptions
                    {
                        InputPath = src,
                        OutputPath = dst,
                        OutputFormat = outExt,
                        Bitrate = bitrate,
                        NormalizeLoudness = normalize,
                        TwoPassLoudnorm = appSettings.TwoPassLoudnorm,
                        TrimSilence = silence,
                        FadeInSeconds = fadeIn,
                        FadeOutSeconds = fadeOut,
                        FxPreset = fxPreset,
                        PreserveTags = true
                    }, ct);

                    if (ct.IsCancellationRequested)
                    {
                        wasCancelled = true;
                        break;
                    }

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

                    if (!IsDisposed && !Disposing)
                        prgStudio.Value = i + 1;
                }
            }
            catch (OperationCanceledException)
            {
                wasCancelled = true;
            }
            finally
            {
                _studioBatchCts = null;
                batchCts.Dispose();

                if (!IsDisposed && !Disposing)
                {
                    btnStudioBatchRun.Text = "Batch Files...";
                    btnStudioBatchRun.ButtonStyle = RipButtonStyle.Secondary;
                    string summary = wasCancelled
                        ? $"Batch cancelled: {okCount} succeeded, {failCount} failed."
                        : $"Batch complete: {okCount} succeeded, {failCount} failed.";
                    SetStudioBusy(false, summary);
                    LogActivity(summary, wasCancelled ? RipPalette.StatusWarn : RipPalette.TextPrimary);

                    if (!wasCancelled)
                    {
                        MessageBox.Show($"Batch processing complete.\n\nSucceeded: {okCount}\nFailed: {failCount}", "Ripify Studio", MessageBoxButtons.OK,
                            failCount > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
                    }
                }
            }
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
                if (IsDisposed || Disposing)
                {
                    try { if (File.Exists(result.PreviewWavPath)) File.Delete(result.PreviewWavPath); } catch { }
                    return;
                }

                if (!_studioPlayer.Load(result.PreviewWavPath))
                {
                    _studioPlayer.Close();
                    throw new InvalidOperationException($"Audio player could not open rendered preview: {_studioPlayer.LastError ?? "Unknown error"}");
                }
                _studioFxPreviewActive = true;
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
