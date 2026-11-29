using Ripify.GUI;
using Ripify.Helpers;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using YoutubeExplode;
using System.Threading.Channels;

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

        private string clientID = string.Empty;
        private string clientSecret = string.Empty;
        public int concurrentDownloads = 1;
        public string downloadsPath = string.Empty;
        public string saveFolder = string.Empty;

        private string _taskCounterText = "0/0";
        private string _percentText = "0%";

        private readonly string exeFfmpeg = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ffmpeg.exe");
        private readonly string ffmpegFolder = AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\', '/');
        private readonly string exeFfprobe = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ffprobe.exe");
        private readonly string cookiesPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cookies.txt");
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
            string versionString = currentVersion != null ? $"{currentVersion.Major}.{currentVersion.Minor}" : "1.0";

            Text = $"Ripify v{versionString}";
            ripWindow.Text = "RIPIFY";
            ripWindow.VersionText = $"v{versionString}";
            lblAboutTagline.Text = $"v{versionString}  •  Spotify & YouTube 320k Audio Studio";

            string ytdlpExePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "yt-dlp.exe");
            string qjscExePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "qjs.exe");

            YtDlpUpdater.CleanupOldBinaries(AppDomain.CurrentDomain.BaseDirectory);
            if (!File.Exists(ytdlpExePath))
            {
                SaveFiles.SaveToDisk("Ripify.Executables.yt-dlp.exe", ytdlpExePath);
            }
            if (!File.Exists(qjscExePath))
            {
                SaveFiles.SaveToDisk("Ripify.Executables.qjs.exe", qjscExePath);
            }
            if (!File.Exists(exeFfmpeg))
            {
                SaveFiles.SaveToDisk("Ripify.Executables.ffmpeg.exe", exeFfmpeg);
            }
            if (!File.Exists(exeFfprobe))
            {
                SaveFiles.SaveToDisk("Ripify.Executables.ffprobe.exe", exeFfprobe);
            }

            string userconfigs = Path.Combine(Application.StartupPath, "UserCFG.ini");
            if (!File.Exists(userconfigs))
            {
                MessageBox.Show("UserCFG.ini not found in Application Directory, creating default config...", "Ripify", MessageBoxButtons.OK, MessageBoxIcon.Information);
                SaveFiles.SaveToDisk("UserCFG.ini", userconfigs);
            }

            var ini = new IniHandler { Path = userconfigs };
            recentLinkManager = new RecentFilesManager(cmsRecentLinks.BackingMenuItem, link =>
            {
                playListURL.Text = link;
                tabQueue.Selected = true;
            }, ini);

            ReloadUserConfigAndStatus();
            UpdateQueueUi();

            tabQueue.Selected = true;
            LogActivity($"Ripify v{versionString} ready.", RipPalette.TextPrimary);
        }

        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            try { cts?.Cancel(); } catch { }
        }

        private void SafeUi(Action action)
        {
            if (IsDisposed || !IsHandleCreated) return;
            if (InvokeRequired) BeginInvoke(action);
            else action();
        }

        private void LogActivity(string message, Color? color = null)
        {
            SafeUi(() => consoleLog.AppendLog(message, color ?? RipPalette.TextPrimary));
        }

        private void ReloadUserConfigAndStatus()
        {
            string cfgPath = Path.Combine(Application.StartupPath, "UserCFG.ini");

            string rawClientId = IniHandler.UserSettings(cfgPath, "ClientID");
            clientID = string.IsNullOrEmpty(rawClientId) ? "Input Spotify Client ID..." : rawClientId;

            string rawClientSecret = IniHandler.UserSettings(cfgPath, "ClientSecret");
            clientSecret = string.IsNullOrEmpty(rawClientSecret) ? "Input Spotify Client Secret..." : rawClientSecret;

            string rawDownloadPath = IniHandler.UserSettings(cfgPath, "DownloadPath");
            downloadsPath = string.IsNullOrEmpty(rawDownloadPath) ? string.Empty : rawDownloadPath;

            string maxDownloads = IniHandler.UserSettings(cfgPath, "MaxDownloads");
            if (!int.TryParse(maxDownloads, out concurrentDownloads) || concurrentDownloads <= 0)
                concurrentDownloads = 1;

            bool hasCookies = File.Exists(cookiesPath);
            statusCookies.Text = hasCookies ? "Cookies OK" : "No Cookies";
            statusCookies.DotColor = hasCookies ? RipPalette.StatusOk : RipPalette.VinylRedBright;

            rowCookiesHelper.Subtitle = hasCookies
                ? "cookies.txt detected in app folder"
                : "Missing cookies.txt — click for setup";

            rowOpenDownloads.Subtitle = !string.IsNullOrWhiteSpace(downloadsPath) && Directory.Exists(downloadsPath)
                ? downloadsPath
                : "Not set in Settings yet (prompts on download)";

            UpdateTransportMeta();
        }

        private void UpdateQueueUi()
        {
            SafeUi(() =>
            {
                int total = trackList.Items.Count;
                lblEmptyQueue.Visible = total == 0;
                lblColTrack.Text = total == 0
                    ? "TRACK"
                    : (total == 1 ? "TRACK  •  1 LOADED" : $"TRACK  •  {total} LOADED");
                UpdateTransportMeta();
            });
        }

        private void UpdateTransportMeta()
        {
            SafeUi(() =>
            {
                int selected = trackList.SelectedItems.Count;
                string threadLabel = concurrentDownloads == 1 ? "1 thread" : $"{concurrentDownloads} threads";
                lblTransportMeta.Text = $"{selected} selected  •  {_taskCounterText}  •  {_percentText}  •  {threadLabel}";
            });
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

        private bool TrackAlreadyExists(string artist, string title, string outputFolder, string expectedMp3Path)
        {
            if (File.Exists(expectedMp3Path))
                return true;

            string normArtist = Normalize(artist);
            string normTitle = Normalize(title);
            if (string.IsNullOrWhiteSpace(normTitle))
                return false;

            foreach (var file in Directory.GetFiles(outputFolder, "*.mp3"))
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

        private async Task<(bool Success, string Error, string OutputFilePath)> DownloadAudioFromYoutube(
             string videoUrl,
             string outputFolder,
             TrackInfo track,
             CancellationToken token,
             Action<double>? onTrackPercent = null,
             bool allowAutoUpdateRetry = true)
        {
            string ytDlpPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "yt-dlp.exe");
            string qjsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "qjs.exe");

            string cleanBaseName = MetadataHelper.BuildSafeFileName(track.Artist, track.Title);
            string expectedMp3Path = Path.Combine(outputFolder, $"{cleanBaseName}.mp3");
            string escapedTemplateBase = cleanBaseName.Replace("%", "%%");
            string outputTemplate = Path.Combine(outputFolder, $"{escapedTemplateBase}.%(ext)s");

            DateTime attemptStartedUtc = DateTime.UtcNow;

            var psi = new ProcessStartInfo
            {
                FileName = ytDlpPath,
                Arguments = $"--extract-audio --audio-format mp3 --audio-quality 320k " +
                    $"--js-runtimes \"quickjs:{qjsPath}\" " +
                    $"--remote-components ejs:github " +
                    $"--cookies \"{cookiesPath}\" " +
                    $"--ffmpeg-location \"{ffmpegFolder}\" " +
                    $"-f \"ba/b\" " +
                    $"--newline --progress " +
                    $"--min-sleep-interval 5 --max-sleep-interval 12 " +
                    $"--no-check-certificate --no-warnings " +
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
                return (false, "Cancelled", expectedMp3Path);
            }

            if (process.ExitCode != 0)
            {
                string errText = stderr.ToString().Trim();
                string lastLine = errText.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).LastOrDefault()
                                  ?? $"Exit code {process.ExitCode}";

                if (!token.IsCancellationRequested)
                {
                    ExceptionHandler.LogDownload($"yt-dlp failed with exit code {process.ExitCode}: {errText} | Output: {stdout}");

                    if (allowAutoUpdateRetry)
                    {
                        var update = await YtDlpUpdater.CheckAndUpdateAsync(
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
                            return await DownloadAudioFromYoutube(videoUrl, outputFolder, track, token, onTrackPercent, allowAutoUpdateRetry: false);
                        }
                    }
                }

                return (false, lastLine, expectedMp3Path);
            }

            onTrackPercent?.Invoke(100.0);
            return (true, string.Empty, expectedMp3Path);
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
            string inputUrl = playListURL.Text.Trim();
            if (string.IsNullOrWhiteSpace(inputUrl))
            {
                MessageBox.Show("Paste a Spotify or YouTube URL first.", "Ripify", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            fetchBTN.Enabled = false;
            trackList.Items.Clear();
            trackQueries.Clear();
            _taskCounterText = "0/0";
            _percentText = "0%";
            progressBar1.Value = 0;
            progressLbl.Text = "Fetching metadata...";
            UpdateQueueUi();

            LogActivity($"Fetching: {inputUrl}", RipPalette.TextPrimary);

            var youtube = new YoutubeClient();
            int currentCount = 0;
            var progressForm = new ProgressForm();
            progressForm.Show(this);

            if (inputUrl.Contains("youtube.com", StringComparison.OrdinalIgnoreCase) ||
                inputUrl.Contains("youtu.be", StringComparison.OrdinalIgnoreCase))
            {
                Stopwatch swYT = Stopwatch.StartNew();
                recentLinkManager?.AddLink(inputUrl);

                try
                {
                    if (inputUrl.Contains("watch?v=", StringComparison.OrdinalIgnoreCase) ||
                        inputUrl.Contains("youtu.be/", StringComparison.OrdinalIgnoreCase))
                    {
                        progressForm.UpdateStatusText("Loading YouTube video metadata...");
                        var videoInfo = await youtube.Videos.GetAsync(inputUrl);
                        string? thumb = videoInfo.Thumbnails.OrderByDescending(t => t.Resolution.Area).FirstOrDefault()?.Url;
                        var track = MetadataHelper.FromYouTubeVideo(videoInfo.Title, videoInfo.Author.ChannelTitle, videoInfo.Url, thumb, 1);

                        trackQueries.Add(track);
                        trackList.Items.Add(track);
                        currentCount++;

                        UpdateFetchStatus(progressForm, currentCount, 1, swYT.Elapsed);
                        LogActivity($"Loaded YouTube track: {track}", RipPalette.StatusOk);
                    }
                    else if (inputUrl.Contains("list=", StringComparison.OrdinalIgnoreCase))
                    {
                        SafeUi(() => progressLbl.Text = "Fetching YouTube playlist...");
                        progressForm.UpdateStatusText("Fetching YouTube playlist tracks...");

                        await foreach (var video in youtube.Playlists.GetVideosAsync(inputUrl))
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
                    SafeUi(() => progressLbl.Text = $"Loaded {currentCount} track(s). Select tracks and click Rip Selected.");
                    UpdateQueueUi();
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
                recentLinkManager?.AddLink(inputUrl);
                var (type, id) = ExtractPlaylistId(inputUrl);

                if (string.IsNullOrEmpty(type) || string.IsNullOrEmpty(id))
                {
                    MessageBox.Show("Invalid Spotify playlist, album, or track URL.", "Ripify", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    progressForm.Close();
                    return;
                }

                Stopwatch sw = Stopwatch.StartNew();
                await ProcessSpotifyPlaylist(inputUrl, progressForm, sw);

                _taskCounterText = $"0/{trackQueries.Count}";
                SafeUi(() => progressLbl.Text = $"Loaded {trackQueries.Count} track(s). Select tracks and click Rip Selected.");
                UpdateQueueUi();
                LogActivity($"Fetched {trackQueries.Count} Spotify track(s) in {sw.Elapsed.TotalSeconds:F1}s.", RipPalette.StatusOk);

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
                throw new FileNotFoundException("yt-dlp.exe is missing from the application folder.");

            SafeUi(() => progressLbl.Text = "Fetching tracks...");
            form.UpdateStatusText("Fetching Spotify metadata...");

            var (type, id) = ExtractPlaylistId(url);
            if (type == "track" && !string.IsNullOrEmpty(id))
            {
                SafeUi(() => progressLbl.Text = "Executing scraper for single track...");
                int singleCount = await SpotifyScraper(type, id, form);
                if (singleCount == 0)
                    throw new Exception("Failed to scrape single track details.");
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

            try
            {
                await webView.EnsureCoreWebView2Async(null);
                string url = $"https://open.spotify.com/{type}/{id}";

                var navTcs = new TaskCompletionSource<bool>();
                EventHandler<Microsoft.Web.WebView2.Core.CoreWebView2NavigationCompletedEventArgs>? navHandler = null;
                navHandler = (_, _) =>
                {
                    webView.CoreWebView2.NavigationCompleted -= navHandler;
                    navTcs.TrySetResult(true);
                };
                webView.CoreWebView2.NavigationCompleted += navHandler;

                SafeUi(() => progressLbl.Text = "Loading Spotify page...");
                form.UpdateStatusText("Loading Spotify page...");
                webView.CoreWebView2.Navigate(url);
                await navTcs.Task;

                await Task.Delay(3500);

                var msgChannel = Channel.CreateUnbounded<string>();
                void OnWebMessage(object? s, Microsoft.Web.WebView2.Core.CoreWebView2WebMessageReceivedEventArgs args)
                {
                    try { msgChannel.Writer.TryWrite(args.TryGetWebMessageAsString()); } catch { }
                }
                webView.CoreWebView2.WebMessageReceived += OnWebMessage;

                SafeUi(() => progressLbl.Text = "Scraping tracks...");
                form.UpdateStatusText("Scanning Spotify track list...");
                form.UpdateEstimatedTimeText("Calculating...");

                string js = @"
            (async function() {
                try {
                    var tracksMap = new Map();
                    var consecutiveNoScroll = 0;
                    var lastScrollTop = -1;
                    var pageType = '" + type + @"';

                    var banners = document.querySelectorAll('#onetrust-banner-sdk, .NavBarFooter');
                    banners.forEach(function(b) { b.remove(); });

                    var headerTitleEl = document.querySelector('[data-testid=""entityTitle""] h1, main h1, h1');
                    var pageAlbum = (pageType === 'album' && headerTitleEl) ? headerTitleEl.textContent.trim() : '';

                    var headerImg = document.querySelector('[data-testid=""cover-art""] img, [data-testid=""entity-image""] img, main img[src*=""i.scdn.co/image/""]');
                    var pageCover = headerImg ? headerImg.src : '';

                    var totalExpected = 0;
                    var grid = document.querySelector('[role=""grid""][aria-rowcount]');
                    if (grid) {
                        var rc = parseInt(grid.getAttribute('aria-rowcount'), 10);
                        if (!isNaN(rc) && rc > 1) totalExpected = rc - 1;
                    }
                    if (totalExpected <= 0 && pageType === 'track') {
                        totalExpected = 1;
                    }
                    if (totalExpected <= 0) {
                        var headerText = (document.querySelector('main') || document.body).innerText || '';
                        var match = headerText.match(/(\d[\d,]*)\s+songs?/i);
                        if (match) {
                            var parsed = parseInt(match[1].replace(/,/g, ''), 10);
                            if (!isNaN(parsed) && parsed > 0) totalExpected = parsed;
                        }
                    }

                    var scrollNode = document.querySelector('.main-view-container__scroll-node [data-overlayscrollbars-viewport]');

                    if (!scrollNode && pageType !== 'track') {
                        window.chrome.webview.postMessage(JSON.stringify({ type: 'done', success: false, error: 'Could not find the main playlist scroll container.' }));
                        return;
                    }

                    function harvestVisibleRows() {
                        var rows = document.querySelectorAll('div[data-testid=""tracklist-row""]');
                        rows.forEach(function(row) {
                            var titleEl = row.querySelector('a[data-testid=""internal-track-link""], div[dir=""auto""]');
                            var artistEls = row.querySelectorAll('a[href^=""/artist/""]');
                            var albumEl = row.querySelector('a[href^=""/album/""]');
                            var imgEl = row.querySelector('img[src*=""i.scdn.co/image/""], img');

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
                                var album = albumEl && albumEl.textContent ? albumEl.textContent.trim() : pageAlbum;
                                var coverUrl = (imgEl && imgEl.src) ? imgEl.src : pageCover;

                                if (title !== '') {
                                    var key = (artist || 'Unknown') + ' - ' + title;
                                    if (!tracksMap.has(key)) {
                                        tracksMap.set(key, { title: title, artist: artist, album: album, coverUrl: coverUrl });
                                    }
                                }
                            }
                        });
                    }

                    if (scrollNode) {
                        scrollNode.scrollTop = 0;
                        await new Promise(r => setTimeout(r, 800));

                        while (consecutiveNoScroll < 6) {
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

                            scrollNode.scrollBy({ top: 1400, behavior: 'auto' });
                            await new Promise(r => setTimeout(r, 650));

                            if (Math.abs(scrollNode.scrollTop - lastScrollTop) < 5) {
                                consecutiveNoScroll++;
                                var currentRows = document.querySelectorAll('div[data-testid=""tracklist-row""]');
                                if (currentRows.length > 0) {
                                    currentRows[currentRows.length - 1].scrollIntoView({ behavior: 'auto', block: 'end' });
                                }
                                await new Promise(r => setTimeout(r, 250));
                            } else {
                                consecutiveNoScroll = 0;
                                lastScrollTop = scrollNode.scrollTop;
                            }
                        }

                        harvestVisibleRows();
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
                        data: Array.from(tracksMap.values())
                    }));
                } catch (err) {
                    window.chrome.webview.postMessage(JSON.stringify({ type: 'done', success: false, error: err.message }));
                }
            })();
        ";

                Stopwatch scrapeSw = Stopwatch.StartNew();
                await webView.CoreWebView2.ExecuteScriptAsync(js);

                string? finalResult = null;
                while (await msgChannel.Reader.WaitToReadAsync())
                {
                    while (msgChannel.Reader.TryRead(out string? msg))
                    {
                        using JsonDocument doc = JsonDocument.Parse(msg);
                        string msgType = doc.RootElement.GetProperty("type").GetString() ?? "";

                        if (msgType == "progress")
                        {
                            int currentScraped = doc.RootElement.GetProperty("count").GetInt32();
                            int totalExpected = doc.RootElement.TryGetProperty("total", out var tp) ? tp.GetInt32() : 0;
                            double scrollRatio = doc.RootElement.TryGetProperty("scrollRatio", out var sr) ? sr.GetDouble() : 0.0;

                            string labelText = totalExpected > 0
                                ? $"Scanning Spotify ({currentScraped}/{totalExpected} tracks)..."
                                : $"Scanning Spotify ({currentScraped} tracks found)...";

                            SafeUi(() => progressLbl.Text = labelText);
                            form.UpdateStatusText(labelText);
                            UpdateFetchStatus(form, currentScraped, totalExpected, scrapeSw.Elapsed, scrollRatio);
                        }
                        else if (msgType == "done")
                        {
                            finalResult = msg;
                            break;
                        }
                    }

                    if (finalResult != null) break;
                }

                webView.CoreWebView2.WebMessageReceived -= OnWebMessage;

                using JsonDocument finalDoc = JsonDocument.Parse(finalResult!);
                if (finalDoc.RootElement.GetProperty("success").GetBoolean())
                {
                    var tracksArray = finalDoc.RootElement.GetProperty("data");
                    Invoke(() => trackList.BeginUpdate());

                    foreach (JsonElement element in tracksArray.EnumerateArray())
                    {
                        string tTitle = element.TryGetProperty("title", out var tp) ? tp.GetString() ?? "" : "";
                        string tArtist = element.TryGetProperty("artist", out var ap) ? ap.GetString() ?? "" : "";
                        string tAlbum = element.TryGetProperty("album", out var alp) ? alp.GetString() ?? "" : "";
                        string tCover = element.TryGetProperty("coverUrl", out var cp) ? cp.GetString() ?? "" : "";

                        if (string.IsNullOrWhiteSpace(tTitle)) continue;

                        count++;
                        var track = new TrackInfo
                        {
                            Title = tTitle.Trim(),
                            Artist = tArtist.Trim(),
                            Album = tAlbum.Trim(),
                            CoverUrl = tCover,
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
            string cfgPath = Path.Combine(Application.StartupPath, "UserCFG.ini");
            cts = new CancellationTokenSource();
            var token = cts.Token;

            if (trackList.SelectedItems.Count == 0)
            {
                MessageBox.Show("Select at least one track to download.", "Ripify", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!File.Exists(cookiesPath))
            {
                PromptCookiesHelper();
                return;
            }

            saveFolder = IniHandler.UserSettings(cfgPath, "DownloadPath");
            if (string.IsNullOrWhiteSpace(saveFolder) || !Directory.Exists(saveFolder))
            {
                if (folderBrowserDialog1.ShowDialog() != DialogResult.OK)
                    return;
                saveFolder = folderBrowserDialog1.SelectedPath;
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

            LogActivity($"Ripping {totalCount} track(s) -> {saveFolder} ({maxConcurrency} thread(s))", RipPalette.TextPrimary);

            var downloadTasks = new List<Task>();

            try
            {
                for (int i = 0; i < totalCount; i++)
                {
                    if (token.IsCancellationRequested) break;
                    int trackIdx = i;
                    TrackInfo track = selectedItems[trackIdx];

                    await semaphore.WaitAsync(token);

                    var task = Task.Run(async () =>
                    {
                        try
                        {
                            await Task.Delay(Random.Shared.Next(2000, 5000), token);
                            int startedIndex = trackIdx + 1;

                            _taskCounterText = $"{startedIndex}/{totalCount}";
                            UpdateTransportMeta();

                            string cleanBaseName = MetadataHelper.BuildSafeFileName(track.Artist, track.Title);
                            string expectedMp3Path = Path.Combine(saveFolder, $"{cleanBaseName}.mp3");

                            if (TrackAlreadyExists(track.Artist, track.Title, saveFolder, expectedMp3Path))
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
                                    await ApplyTrackMetadataAsync(outPath, track, null, token);

                                lock (failedDownloads)
                                {
                                    completedCount++;
                                    if (!success)
                                    {
                                        failedDownloads.Add($"{track} ({err})");
                                        lock (failedTrackQueries) { failedTrackQueries.Add(track); }
                                    }
                                }

                                LogActivity(success ? $"Saved & tagged: {cleanBaseName}.mp3" : $"Failed ({track}): {err}",
                                    success ? RipPalette.StatusOk : RipPalette.VinylRedBright);

                                UpdateLiveProgress(trackIdx, 100.0);
                            }
                            else
                            {
                                var searchResults = youtube.Search.GetVideosAsync(track.SearchQuery).Take(5);
                                bool found = false;
                                int tried = 0;
                                string lastErr = "0 YouTube search results returned";

                                await foreach (var video in searchResults)
                                {
                                    token.ThrowIfCancellationRequested();
                                    if (string.IsNullOrEmpty(video?.Url)) continue;

                                    tried++;
                                    SafeUi(() => progressLbl.Text = $"Downloading: {track}");

                                    var (success, err, outPath) = await DownloadAudioFromYoutube(
                                        video.Url, saveFolder, track, token, pct => UpdateLiveProgress(trackIdx, pct));

                                    if (success)
                                    {
                                        string? ytThumb = video.Thumbnails.OrderByDescending(t => t.Resolution.Area).FirstOrDefault()?.Url;
                                        await ApplyTrackMetadataAsync(outPath, track, ytThumb, token);

                                        found = true;
                                        LogActivity($"Saved & tagged: {cleanBaseName}.mp3", RipPalette.StatusOk);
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

        private async Task ApplyTrackMetadataAsync(string mp3Path, TrackInfo track, string? fallbackCoverUrl, CancellationToken token)
        {
            if (!File.Exists(mp3Path)) return;

            try
            {
                string coverUrl = !string.IsNullOrWhiteSpace(track.CoverUrl)
                    ? track.CoverUrl
                    : (fallbackCoverUrl ?? string.Empty);

                byte[]? artBytes = await MetadataHelper.DownloadImageAsBytesAsync(coverUrl, token);
                MetadataHelper.AddTagsToFile(mp3Path, track.Title, track.Artist, track.Album, artBytes, track.TrackNumber);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                LogActivity($"Tagging skipped for '{track.Title}': {ex.Message}", RipPalette.StatusWarn);
            }
        }

        private void PromptCookiesHelper()
        {
            var result = MessageBox.Show(
                "Missing cookies.txt file — this is required to download tracks from YouTube.\n\n" +
                "To fix this:\n" +
                "1. Install the 'Get cookies.txt LOCALLY' Chrome extension.\n" +
                "2. Export your YouTube cookies while signed in.\n" +
                "3. Save the exported file as cookies.txt in Ripify's folder.\n\n" +
                "Open the Chrome extension page now?",
                "YouTube cookies.txt",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "https://chromewebstore.google.com/detail/get-cookiestxt-locally/cclelndahbckbenkjhflpdbgdldlbecc",
                    UseShellExecute = true
                });
            }

            ReloadUserConfigAndStatus();
        }

        private void btnSelectAll_Click(object? sender, EventArgs e)
        {
            trackList.BeginUpdate();
            for (int i = 0; i < trackList.Items.Count; i++)
                trackList.SetSelected(i, true);
            trackList.EndUpdate();
            UpdateTransportMeta();
        }

        private void btnSelectNone_Click(object? sender, EventArgs e)
        {
            trackList.ClearSelected();
            UpdateTransportMeta();
        }

        private void btnClearQueue_Click(object? sender, EventArgs e)
        {
            trackList.Items.Clear();
            trackQueries.Clear();
            _taskCounterText = "0/0";
            _percentText = "0%";
            progressBar1.Value = 0;
            progressLbl.Text = "Queue cleared.";
            UpdateQueueUi();
        }

        private void trackList_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateTransportMeta();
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
            LogActivity("Reloaded settings from UserCFG.ini.", RipPalette.TextSecondary);
        }

        private void btnOpenOutput_Click(object? sender, EventArgs e)
        {
            string target = !string.IsNullOrWhiteSpace(downloadsPath) && Directory.Exists(downloadsPath)
                ? downloadsPath
                : (!string.IsNullOrWhiteSpace(saveFolder) && Directory.Exists(saveFolder) ? saveFolder : string.Empty);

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
            if (!File.Exists(cookiesPath))
            {
                PromptCookiesHelper();
            }
            else
            {
                MessageBox.Show($"cookies.txt found and ready:\n{cookiesPath}", "YouTube Cookies Ready", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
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
            LogActivity("Reloaded UserCFG.ini and re-checked cookies.txt.", RipPalette.StatusOk);
        }

        private async void rowUpdateYtDlp_Click(object? sender, EventArgs e)
        {
            string ytDlpPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "yt-dlp.exe");
            rowUpdateYtDlp.Enabled = false;

            try
            {
                var result = await YtDlpUpdater.CheckAndUpdateAsync(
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

        private void btnRipifyGitHub_Click(object sender, EventArgs e)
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

        private void btnBMAC_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo("https://buymeacoffee.com/rustforgedev") { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                ExceptionHandler.LogError(ex);
                MessageBox.Show($"Could not open GitHub link: {ex.Message}", "Ripify", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}