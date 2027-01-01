#nullable enable

using System;
using System.IO;
using System.Windows.Forms;
using Ripify.Helpers;

namespace Ripify
{
    public partial class Settings : Form
    {
        private AppSettings _loaded = new();

        public Settings()
        {
            InitializeComponent();
        }

        private void Settings_Load(object? sender, EventArgs e)
        {
            _loaded = AppSettings.Load();
            ApplyToControls(_loaded);
        }

        private void ApplyToControls(AppSettings s)
        {
            downloadPath.Text = s.DownloadPath;
            concurrentDownloads.Value = Math.Clamp(s.MaxDownloads, (int)concurrentDownloads.Minimum, (int)concurrentDownloads.Maximum);

            cmbAudioFormat.SelectedIndex = s.FileExtension switch
            {
                "m4a" => 1,
                "flac" => 2,
                "wav" => 3,
                "opus" => 4,
                _ => 0
            };

            cmbAudioBitrate.SelectedIndex = s.AudioBitrate switch
            {
                "256k" => 1,
                "192k" => 2,
                "128k" => 3,
                _ => 0
            };

            int patternIdx = cmbFilePattern.Items.IndexOf(s.FileNamePattern);
            if (patternIdx < 0 && !string.IsNullOrWhiteSpace(s.FileNamePattern))
            {
                patternIdx = cmbFilePattern.Items.Add(s.FileNamePattern);
            }
            cmbFilePattern.SelectedIndex = patternIdx >= 0 ? patternIdx : 0;

            cmbCookieSource.SelectedIndex = (s.CookieSource ?? "file").ToLowerInvariant() switch
            {
                "chrome" => 1,
                "firefox" => 2,
                "edge" => 3,
                "brave" => 4,
                "opera" => 5,
                "none" => 6,
                _ => 0
            };

            cmbDuplicateMode.SelectedIndex = (s.DuplicateMode ?? "skip").ToLowerInvariant() switch
            {
                "overwrite" => 1,
                "rename" => 2,
                _ => 0
            };

            tglPlaylistSubfolder.Checked = s.PlaylistSubfolder;
            tglSplitChapters.Checked = s.SplitYouTubeChapters;
            tglSmartMatch.Checked = s.SmartYouTubeMatch;
            tglAutoNormalize.Checked = s.AutoNormalize;
            tglTwoPassLoudnorm.Checked = s.TwoPassLoudnorm;
            tglAutoTrimSilence.Checked = s.AutoTrimSilence;
            tglCheckUpdates.Checked = s.CheckUpdatesOnStart;
            tglExportM3u8.Checked = s.ExportM3u8;
            tglFetchLyrics.Checked = s.FetchLyrics;
            tglSaveLrcFile.Checked = s.SaveLrcFile;
            tglEmbedLyrics.Checked = s.EmbedLyrics;
            tglPersistQueue.Checked = s.PersistQueue;
            tglPreferYouTubeMusic.Checked = s.PreferYouTubeMusic;

            UpdateBitrateEnabledState();
            UpdateCookieHint();
            UpdateDependentToggleStates();
        }

        private void UpdateBitrateEnabledState()
        {
            bool lossless = cmbAudioFormat.SelectedIndex is 2 or 3;
            cmbAudioBitrate.Enabled = !lossless;
            lblFormatNote.Visible = lossless;
        }

        private void UpdateDependentToggleStates()
        {
            tglTwoPassLoudnorm.Enabled = tglAutoNormalize.Checked;
            lblTwoPassTitle.ForeColor = tglAutoNormalize.Checked
                ? Ripify.GUI.RipPalette.TextPrimary
                : Ripify.GUI.RipPalette.TextMuted;

            bool lyricsOn = tglFetchLyrics.Checked;
            tglSaveLrcFile.Enabled = lyricsOn;
            tglEmbedLyrics.Enabled = lyricsOn;
            lblLrcTitle.ForeColor = lyricsOn ? Ripify.GUI.RipPalette.TextPrimary : Ripify.GUI.RipPalette.TextMuted;
            lblEmbedLyricsTitle.ForeColor = lyricsOn ? Ripify.GUI.RipPalette.TextPrimary : Ripify.GUI.RipPalette.TextMuted;
        }

        private void UpdateCookieHint()
        {
            bool hasFile = File.Exists(CookieHelper.CookiesFilePath);
            lblCookieHint.Text = cmbCookieSource.SelectedIndex switch
            {
                1 or 3 or 4 or 5 => hasFile
                    ? "Chromium browser selected | auto-falls back to cookies.txt if locked by Windows"
                    : "Note: Chrome/Edge often lock cookies while open. Use Sign in to YouTube as backup.",
                2 => "Reads cookies directly from Firefox via yt-dlp --cookies-from-browser",
                6 => "No cookies will be sent (some YouTube tracks may require sign-in)",
                _ => hasFile
                    ? "cookies.txt detected in Ripify folder"
                    : "No cookies.txt yet | click Sign in to YouTube to generate one automatically"
            };
        }

        private void cmbAudioFormat_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateBitrateEnabledState();
        }

        private void cmbCookieSource_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateCookieHint();
        }

        private void tglAutoNormalize_CheckedChanged(object? sender, EventArgs e)
        {
            UpdateDependentToggleStates();
        }

        private void tglFetchLyrics_CheckedChanged(object? sender, EventArgs e)
        {
            UpdateDependentToggleStates();
        }

        private void btnSignInYouTube_Click(object? sender, EventArgs e)
        {
            using var login = new YouTubeLoginDlg();
            if (login.ShowDialog(this) == DialogResult.OK)
            {
                cmbCookieSource.SelectedIndex = 0;
                UpdateCookieHint();
            }
        }

        private void browseFolder_Click(object? sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(downloadPath.Text) && Directory.Exists(downloadPath.Text))
                downloadFolderDlg.SelectedPath = downloadPath.Text;

            if (downloadFolderDlg.ShowDialog(this) == DialogResult.OK)
                downloadPath.Text = downloadFolderDlg.SelectedPath;
        }

        private void btnResetDefaults_Click(object? sender, EventArgs e)
        {
            var defaults = new AppSettings
            {
                DownloadPath = downloadPath.Text.Trim(),
                SpotifySignedInHint = _loaded.SpotifySignedInHint,
                StudioVolume = _loaded.StudioVolume,
                PreviewVolume = _loaded.PreviewVolume
            };
            ApplyToControls(defaults);
        }

        private void saveSettingsBtn_Click(object? sender, EventArgs e)
        {
            string formatCode = cmbAudioFormat.SelectedIndex switch
            {
                1 => "m4a",
                2 => "flac",
                3 => "wav",
                4 => "opus",
                _ => "mp3"
            };

            string bitrate = cmbAudioBitrate.SelectedIndex switch
            {
                1 => "256k",
                2 => "192k",
                3 => "128k",
                _ => "320k"
            };

            string cookieSrc = cmbCookieSource.SelectedIndex switch
            {
                1 => "chrome",
                2 => "firefox",
                3 => "edge",
                4 => "brave",
                5 => "opera",
                6 => "none",
                _ => "file"
            };

            string dupMode = cmbDuplicateMode.SelectedIndex switch
            {
                1 => "overwrite",
                2 => "rename",
                _ => "skip"
            };

            var settings = new AppSettings
            {
                DownloadPath = downloadPath.Text.Trim(),
                MaxDownloads = (int)concurrentDownloads.Value,
                AudioFormat = formatCode,
                AudioBitrate = bitrate,
                FileNamePattern = cmbFilePattern.SelectedItem?.ToString() ?? "Artist - Title",
                CookieSource = cookieSrc,
                DuplicateMode = dupMode,
                PlaylistSubfolder = tglPlaylistSubfolder.Checked,
                SplitYouTubeChapters = tglSplitChapters.Checked,
                SmartYouTubeMatch = tglSmartMatch.Checked,
                AutoNormalize = tglAutoNormalize.Checked,
                TwoPassLoudnorm = tglTwoPassLoudnorm.Checked,
                AutoTrimSilence = tglAutoTrimSilence.Checked,
                CheckUpdatesOnStart = tglCheckUpdates.Checked,
                ExportM3u8 = tglExportM3u8.Checked,
                FetchLyrics = tglFetchLyrics.Checked,
                SaveLrcFile = tglSaveLrcFile.Checked,
                EmbedLyrics = tglEmbedLyrics.Checked,
                PersistQueue = tglPersistQueue.Checked,
                PreferYouTubeMusic = tglPreferYouTubeMusic.Checked,
                SpotifySignedInHint = _loaded.SpotifySignedInHint,
                StudioVolume = _loaded.StudioVolume,
                PreviewVolume = _loaded.PreviewVolume
            };

            settings.Save();
            DialogResult = DialogResult.OK;
            Close();
        }

        private void cancelBtn_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
