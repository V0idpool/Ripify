using System.Drawing;
using System.Windows.Forms;
using Ripify.GUI;

namespace Ripify
{
    partial class Settings
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Settings));
            ripWindow = new RipWindowContainer();
            pnlBody = new Panel();
            lblFolderHeader = new Label();
            downloadPath = new RipTextBox();
            browseFolder = new RipButton();
            lblFormatHeader = new Label();
            cmbAudioFormat = new RipComboBox();
            lblBitrateHeader = new Label();
            cmbAudioBitrate = new RipComboBox();
            lblPatternHeader = new Label();
            cmbFilePattern = new RipComboBox();
            lblCookieHeader = new Label();
            cmbCookieSource = new RipComboBox();
            btnSignInYouTube = new RipButton();
            lblCookieHint = new Label();
            lineDiv1 = new Panel();
            lblThreadsHeader = new Label();
            lblThreadsHint = new Label();
            concurrentDownloads = new RipNumericUpDown();
            lblSubfolderTitle = new Label();
            lblSubfolderHint = new Label();
            tglPlaylistSubfolder = new RipToggle();
            lblChaptersTitle = new Label();
            lblChaptersHint = new Label();
            tglSplitChapters = new RipToggle();
            lblSmartMatchTitle = new Label();
            lblSmartMatchHint = new Label();
            tglSmartMatch = new RipToggle();
            lineDiv2 = new Panel();
            lblNormalizeTitle = new Label();
            lblNormalizeHint = new Label();
            tglAutoNormalize = new RipToggle();
            lblSilenceTitle = new Label();
            lblSilenceHint = new Label();
            tglAutoTrimSilence = new RipToggle();
            lblUpdatesTitle = new Label();
            lblUpdatesHint = new Label();
            tglCheckUpdates = new RipToggle();
            pnlFooter = new Panel();
            lineFooterTop = new Panel();
            btnResetDefaults = new RipButton();
            cancelBtn = new RipButton();
            saveSettingsBtn = new RipButton();
            downloadFolderDlg = new FolderBrowserDialog();
            ripWindow.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();
            // 
            // ripWindow
            // 
            ripWindow.BackColor = Color.FromArgb(10, 10, 12);
            ripWindow.Controls.Add(pnlBody);
            ripWindow.Controls.Add(pnlFooter);
            ripWindow.Dock = DockStyle.Fill;
            ripWindow.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            ripWindow.ForeColor = Color.FromArgb(242, 242, 245);
            ripWindow.IconImage = Properties.Resources.iconripify;
            ripWindow.Location = new Point(0, 0);
            ripWindow.Name = "ripWindow";
            ripWindow.NavDividerX = 0;
            ripWindow.ShowChromeDivider = false;
            ripWindow.ShowCloseButton = true;
            ripWindow.ShowMinimizeButton = false;
            ripWindow.Size = new Size(560, 628);
            ripWindow.SmartBounds = true;
            ripWindow.TabIndex = 0;
            ripWindow.Text = "RIPIFY SETTINGS";
            ripWindow.VersionText = "";
            // 
            // pnlBody
            // 
            pnlBody.BackColor = Color.FromArgb(10, 10, 12);
            pnlBody.Controls.Add(lblFolderHeader);
            pnlBody.Controls.Add(downloadPath);
            pnlBody.Controls.Add(browseFolder);
            pnlBody.Controls.Add(lblFormatHeader);
            pnlBody.Controls.Add(cmbAudioFormat);
            pnlBody.Controls.Add(lblBitrateHeader);
            pnlBody.Controls.Add(cmbAudioBitrate);
            pnlBody.Controls.Add(lblPatternHeader);
            pnlBody.Controls.Add(cmbFilePattern);
            pnlBody.Controls.Add(lblCookieHeader);
            pnlBody.Controls.Add(cmbCookieSource);
            pnlBody.Controls.Add(btnSignInYouTube);
            pnlBody.Controls.Add(lblCookieHint);
            pnlBody.Controls.Add(lineDiv1);
            pnlBody.Controls.Add(lblThreadsHeader);
            pnlBody.Controls.Add(lblThreadsHint);
            pnlBody.Controls.Add(concurrentDownloads);
            pnlBody.Controls.Add(lblSubfolderTitle);
            pnlBody.Controls.Add(lblSubfolderHint);
            pnlBody.Controls.Add(tglPlaylistSubfolder);
            pnlBody.Controls.Add(lblChaptersTitle);
            pnlBody.Controls.Add(lblChaptersHint);
            pnlBody.Controls.Add(tglSplitChapters);
            pnlBody.Controls.Add(lblSmartMatchTitle);
            pnlBody.Controls.Add(lblSmartMatchHint);
            pnlBody.Controls.Add(tglSmartMatch);
            pnlBody.Controls.Add(lineDiv2);
            pnlBody.Controls.Add(lblNormalizeTitle);
            pnlBody.Controls.Add(lblNormalizeHint);
            pnlBody.Controls.Add(tglAutoNormalize);
            pnlBody.Controls.Add(lblSilenceTitle);
            pnlBody.Controls.Add(lblSilenceHint);
            pnlBody.Controls.Add(tglAutoTrimSilence);
            pnlBody.Controls.Add(lblUpdatesTitle);
            pnlBody.Controls.Add(lblUpdatesHint);
            pnlBody.Controls.Add(tglCheckUpdates);
            pnlBody.Location = new Point(1, 48);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(558, 522);
            pnlBody.TabIndex = 0;
            // 
            // lblFolderHeader
            // 
            lblFolderHeader.AutoSize = true;
            lblFolderHeader.BackColor = Color.FromArgb(10, 10, 12);
            lblFolderHeader.Font = new Font("Segoe UI", 7.75F, FontStyle.Bold);
            lblFolderHeader.ForeColor = Color.FromArgb(148, 148, 163);
            lblFolderHeader.Location = new Point(18, 12);
            lblFolderHeader.Name = "lblFolderHeader";
            lblFolderHeader.Size = new Size(106, 13);
            lblFolderHeader.TabIndex = 0;
            lblFolderHeader.Text = "DOWNLOAD FOLDER";
            // 
            // downloadPath
            // 
            downloadPath.BackColor = Color.Transparent;
            downloadPath.Font = new Font("Segoe UI", 9.25F);
            downloadPath.Location = new Point(18, 29);
            downloadPath.MaxLength = 32767;
            downloadPath.Name = "downloadPath";
            downloadPath.PlaceholderText = "Select folder to store downloaded tracks...";
            downloadPath.ReadOnly = false;
            downloadPath.Size = new Size(432, 32);
            downloadPath.TabIndex = 1;
            // 
            // browseFolder
            // 
            browseFolder.BackColor = Color.Transparent;
            browseFolder.ButtonStyle = RipButtonStyle.Secondary;
            browseFolder.CornerRadius = 5;
            browseFolder.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            browseFolder.ForeColor = Color.FromArgb(242, 242, 245);
            browseFolder.Location = new Point(458, 29);
            browseFolder.Name = "browseFolder";
            browseFolder.Size = new Size(82, 32);
            browseFolder.TabIndex = 2;
            browseFolder.Text = "Browse...";
            browseFolder.Click += browseFolder_Click;
            // 
            // lblFormatHeader
            // 
            lblFormatHeader.AutoSize = true;
            lblFormatHeader.BackColor = Color.FromArgb(10, 10, 12);
            lblFormatHeader.Font = new Font("Segoe UI", 7.75F, FontStyle.Bold);
            lblFormatHeader.ForeColor = Color.FromArgb(148, 148, 163);
            lblFormatHeader.Location = new Point(18, 72);
            lblFormatHeader.Name = "lblFormatHeader";
            lblFormatHeader.Size = new Size(92, 13);
            lblFormatHeader.TabIndex = 3;
            lblFormatHeader.Text = "OUTPUT FORMAT";
            // 
            // cmbAudioFormat
            // 
            cmbAudioFormat.BackColor = Color.FromArgb(26, 26, 32);
            cmbAudioFormat.DrawMode = DrawMode.OwnerDrawFixed;
            cmbAudioFormat.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAudioFormat.Font = new Font("Segoe UI", 9F);
            cmbAudioFormat.ForeColor = Color.FromArgb(242, 242, 245);
            cmbAudioFormat.FormattingEnabled = true;
            cmbAudioFormat.ItemHeight = 24;
            cmbAudioFormat.Items.AddRange(new object[] { "MP3", "M4A (AAC)", "FLAC (Lossless)", "WAV (Lossless)", "OPUS" });
            cmbAudioFormat.Location = new Point(18, 89);
            cmbAudioFormat.Name = "cmbAudioFormat";
            cmbAudioFormat.Size = new Size(148, 30);
            cmbAudioFormat.TabIndex = 4;
            cmbAudioFormat.SelectedIndexChanged += cmbAudioFormat_SelectedIndexChanged;
            // 
            // lblBitrateHeader
            // 
            lblBitrateHeader.AutoSize = true;
            lblBitrateHeader.BackColor = Color.FromArgb(10, 10, 12);
            lblBitrateHeader.Font = new Font("Segoe UI", 7.75F, FontStyle.Bold);
            lblBitrateHeader.ForeColor = Color.FromArgb(148, 148, 163);
            lblBitrateHeader.Location = new Point(178, 72);
            lblBitrateHeader.Name = "lblBitrateHeader";
            lblBitrateHeader.Size = new Size(49, 13);
            lblBitrateHeader.TabIndex = 5;
            lblBitrateHeader.Text = "BITRATE";
            // 
            // cmbAudioBitrate
            // 
            cmbAudioBitrate.BackColor = Color.FromArgb(26, 26, 32);
            cmbAudioBitrate.DrawMode = DrawMode.OwnerDrawFixed;
            cmbAudioBitrate.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAudioBitrate.Font = new Font("Segoe UI", 9F);
            cmbAudioBitrate.ForeColor = Color.FromArgb(242, 242, 245);
            cmbAudioBitrate.FormattingEnabled = true;
            cmbAudioBitrate.ItemHeight = 24;
            cmbAudioBitrate.Items.AddRange(new object[] { "320 kbps", "256 kbps", "192 kbps", "128 kbps" });
            cmbAudioBitrate.Location = new Point(178, 89);
            cmbAudioBitrate.Name = "cmbAudioBitrate";
            cmbAudioBitrate.Size = new Size(104, 30);
            cmbAudioBitrate.TabIndex = 6;
            // 
            // lblPatternHeader
            // 
            lblPatternHeader.AutoSize = true;
            lblPatternHeader.BackColor = Color.FromArgb(10, 10, 12);
            lblPatternHeader.Font = new Font("Segoe UI", 7.75F, FontStyle.Bold);
            lblPatternHeader.ForeColor = Color.FromArgb(148, 148, 163);
            lblPatternHeader.Location = new Point(294, 72);
            lblPatternHeader.Name = "lblPatternHeader";
            lblPatternHeader.Size = new Size(76, 13);
            lblPatternHeader.TabIndex = 7;
            lblPatternHeader.Text = "FILE NAMING";
            // 
            // cmbFilePattern
            // 
            cmbFilePattern.BackColor = Color.FromArgb(26, 26, 32);
            cmbFilePattern.DrawMode = DrawMode.OwnerDrawFixed;
            cmbFilePattern.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilePattern.Font = new Font("Segoe UI", 9F);
            cmbFilePattern.ForeColor = Color.FromArgb(242, 242, 245);
            cmbFilePattern.FormattingEnabled = true;
            cmbFilePattern.ItemHeight = 24;
            cmbFilePattern.Items.AddRange(new object[] { "Artist - Title", "01 - Artist - Title", "01 - Title", "Title" });
            cmbFilePattern.Location = new Point(294, 89);
            cmbFilePattern.Name = "cmbFilePattern";
            cmbFilePattern.Size = new Size(246, 30);
            cmbFilePattern.TabIndex = 8;
            // 
            // lblCookieHeader
            // 
            lblCookieHeader.AutoSize = true;
            lblCookieHeader.BackColor = Color.FromArgb(10, 10, 12);
            lblCookieHeader.Font = new Font("Segoe UI", 7.75F, FontStyle.Bold);
            lblCookieHeader.ForeColor = Color.FromArgb(148, 148, 163);
            lblCookieHeader.Location = new Point(18, 130);
            lblCookieHeader.Name = "lblCookieHeader";
            lblCookieHeader.Size = new Size(146, 13);
            lblCookieHeader.TabIndex = 9;
            lblCookieHeader.Text = "YOUTUBE COOKIES SOURCE";
            // 
            // cmbCookieSource
            // 
            cmbCookieSource.BackColor = Color.FromArgb(26, 26, 32);
            cmbCookieSource.DrawMode = DrawMode.OwnerDrawFixed;
            cmbCookieSource.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCookieSource.Font = new Font("Segoe UI", 9F);
            cmbCookieSource.ForeColor = Color.FromArgb(242, 242, 245);
            cmbCookieSource.FormattingEnabled = true;
            cmbCookieSource.ItemHeight = 24;
            cmbCookieSource.Items.AddRange(new object[] { "cookies.txt (File)", "Google Chrome", "Mozilla Firefox", "Microsoft Edge", "Brave Browser", "Opera", "None (No Cookies)" });
            cmbCookieSource.Location = new Point(18, 147);
            cmbCookieSource.Name = "cmbCookieSource";
            cmbCookieSource.Size = new Size(336, 30);
            cmbCookieSource.TabIndex = 10;
            cmbCookieSource.SelectedIndexChanged += cmbCookieSource_SelectedIndexChanged;
            // 
            // btnSignInYouTube
            // 
            btnSignInYouTube.BackColor = Color.Transparent;
            btnSignInYouTube.ButtonStyle = RipButtonStyle.Secondary;
            btnSignInYouTube.CornerRadius = 5;
            btnSignInYouTube.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnSignInYouTube.ForeColor = Color.FromArgb(242, 242, 245);
            btnSignInYouTube.Location = new Point(362, 147);
            btnSignInYouTube.Name = "btnSignInYouTube";
            btnSignInYouTube.Size = new Size(178, 30);
            btnSignInYouTube.TabIndex = 11;
            btnSignInYouTube.Text = "Sign in to YouTube...";
            btnSignInYouTube.Click += btnSignInYouTube_Click;
            // 
            // lblCookieHint
            // 
            lblCookieHint.AutoEllipsis = true;
            lblCookieHint.BackColor = Color.FromArgb(10, 10, 12);
            lblCookieHint.Font = new Font("Segoe UI", 7.75F);
            lblCookieHint.ForeColor = Color.FromArgb(94, 94, 108);
            lblCookieHint.Location = new Point(18, 181);
            lblCookieHint.Name = "lblCookieHint";
            lblCookieHint.Size = new Size(522, 16);
            lblCookieHint.TabIndex = 12;
            lblCookieHint.Text = "Use Sign in to YouTube for 1-click cookies.txt or choose a browser to auto-import.";
            // 
            // lineDiv1
            // 
            lineDiv1.BackColor = Color.FromArgb(38, 38, 46);
            lineDiv1.Location = new Point(18, 204);
            lineDiv1.Name = "lineDiv1";
            lineDiv1.Size = new Size(522, 1);
            lineDiv1.TabIndex = 13;
            // 
            // lblThreadsHeader
            // 
            lblThreadsHeader.AutoSize = true;
            lblThreadsHeader.BackColor = Color.FromArgb(10, 10, 12);
            lblThreadsHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblThreadsHeader.ForeColor = Color.FromArgb(242, 242, 245);
            lblThreadsHeader.Location = new Point(18, 216);
            lblThreadsHeader.Name = "lblThreadsHeader";
            lblThreadsHeader.Size = new Size(137, 15);
            lblThreadsHeader.TabIndex = 14;
            lblThreadsHeader.Text = "Concurrent Downloads";
            // 
            // lblThreadsHint
            // 
            lblThreadsHint.AutoSize = true;
            lblThreadsHint.BackColor = Color.FromArgb(10, 10, 12);
            lblThreadsHint.Font = new Font("Segoe UI", 8F);
            lblThreadsHint.ForeColor = Color.FromArgb(94, 94, 108);
            lblThreadsHint.Location = new Point(18, 234);
            lblThreadsHint.Name = "lblThreadsHint";
            lblThreadsHint.Size = new Size(310, 13);
            lblThreadsHint.TabIndex = 15;
            lblThreadsHint.Text = "Simultaneous tracks (1-3 recommended to avoid YouTube limits)";
            // 
            // concurrentDownloads
            // 
            concurrentDownloads.BackColor = Color.Transparent;
            concurrentDownloads.Font = new Font("Consolas", 9.5F, FontStyle.Bold);
            concurrentDownloads.Location = new Point(436, 219);
            concurrentDownloads.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            concurrentDownloads.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            concurrentDownloads.Name = "concurrentDownloads";
            concurrentDownloads.Size = new Size(104, 30);
            concurrentDownloads.TabIndex = 16;
            concurrentDownloads.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblSubfolderTitle
            // 
            lblSubfolderTitle.AutoSize = true;
            lblSubfolderTitle.BackColor = Color.FromArgb(10, 10, 12);
            lblSubfolderTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSubfolderTitle.ForeColor = Color.FromArgb(242, 242, 245);
            lblSubfolderTitle.Location = new Point(18, 260);
            lblSubfolderTitle.Name = "lblSubfolderTitle";
            lblSubfolderTitle.Size = new Size(155, 15);
            lblSubfolderTitle.TabIndex = 17;
            lblSubfolderTitle.Text = "Create Playlist Subfolders";
            // 
            // lblSubfolderHint
            // 
            lblSubfolderHint.AutoSize = true;
            lblSubfolderHint.BackColor = Color.FromArgb(10, 10, 12);
            lblSubfolderHint.Font = new Font("Segoe UI", 8F);
            lblSubfolderHint.ForeColor = Color.FromArgb(94, 94, 108);
            lblSubfolderHint.Location = new Point(18, 278);
            lblSubfolderHint.Name = "lblSubfolderHint";
            lblSubfolderHint.Size = new Size(315, 13);
            lblSubfolderHint.TabIndex = 18;
            lblSubfolderHint.Text = "Save playlists and albums inside their own named subfolder";
            // 
            // tglPlaylistSubfolder
            // 
            tglPlaylistSubfolder.BackColor = Color.Transparent;
            tglPlaylistSubfolder.Checked = false;
            tglPlaylistSubfolder.Location = new Point(498, 266);
            tglPlaylistSubfolder.Name = "tglPlaylistSubfolder";
            tglPlaylistSubfolder.Size = new Size(42, 22);
            tglPlaylistSubfolder.TabIndex = 19;
            // 
            // lblChaptersTitle
            // 
            lblChaptersTitle.AutoSize = true;
            lblChaptersTitle.BackColor = Color.FromArgb(10, 10, 12);
            lblChaptersTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblChaptersTitle.ForeColor = Color.FromArgb(242, 242, 245);
            lblChaptersTitle.Location = new Point(18, 302);
            lblChaptersTitle.Name = "lblChaptersTitle";
            lblChaptersTitle.Size = new Size(176, 15);
            lblChaptersTitle.TabIndex = 20;
            lblChaptersTitle.Text = "Split YouTube Album Chapters";
            // 
            // lblChaptersHint
            // 
            lblChaptersHint.AutoSize = true;
            lblChaptersHint.BackColor = Color.FromArgb(10, 10, 12);
            lblChaptersHint.Font = new Font("Segoe UI", 8F);
            lblChaptersHint.ForeColor = Color.FromArgb(94, 94, 108);
            lblChaptersHint.Location = new Point(18, 320);
            lblChaptersHint.Name = "lblChaptersHint";
            lblChaptersHint.Size = new Size(348, 13);
            lblChaptersHint.TabIndex = 21;
            lblChaptersHint.Text = "Detect chapter timestamps on YouTube videos and split into separate tracks";
            // 
            // tglSplitChapters
            // 
            tglSplitChapters.BackColor = Color.Transparent;
            tglSplitChapters.Checked = true;
            tglSplitChapters.Location = new Point(498, 308);
            tglSplitChapters.Name = "tglSplitChapters";
            tglSplitChapters.Size = new Size(42, 22);
            tglSplitChapters.TabIndex = 22;
            // 
            // lblSmartMatchTitle
            // 
            lblSmartMatchTitle.AutoSize = true;
            lblSmartMatchTitle.BackColor = Color.FromArgb(10, 10, 12);
            lblSmartMatchTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSmartMatchTitle.ForeColor = Color.FromArgb(242, 242, 245);
            lblSmartMatchTitle.Location = new Point(18, 344);
            lblSmartMatchTitle.Name = "lblSmartMatchTitle";
            lblSmartMatchTitle.Size = new Size(176, 15);
            lblSmartMatchTitle.TabIndex = 23;
            lblSmartMatchTitle.Text = "Smart YouTube Match Scoring";
            // 
            // lblSmartMatchHint
            // 
            lblSmartMatchHint.AutoSize = true;
            lblSmartMatchHint.BackColor = Color.FromArgb(10, 10, 12);
            lblSmartMatchHint.Font = new Font("Segoe UI", 8F);
            lblSmartMatchHint.ForeColor = Color.FromArgb(94, 94, 108);
            lblSmartMatchHint.Location = new Point(18, 362);
            lblSmartMatchHint.Name = "lblSmartMatchHint";
            lblSmartMatchHint.Size = new Size(358, 13);
            lblSmartMatchHint.TabIndex = 24;
            lblSmartMatchHint.Text = "Prefer Topic / Official Audio uploads and avoid covers, live sets, or loops";
            // 
            // tglSmartMatch
            // 
            tglSmartMatch.BackColor = Color.Transparent;
            tglSmartMatch.Checked = true;
            tglSmartMatch.Location = new Point(498, 350);
            tglSmartMatch.Name = "tglSmartMatch";
            tglSmartMatch.Size = new Size(42, 22);
            tglSmartMatch.TabIndex = 25;
            // 
            // lineDiv2
            // 
            lineDiv2.BackColor = Color.FromArgb(38, 38, 46);
            lineDiv2.Location = new Point(18, 386);
            lineDiv2.Name = "lineDiv2";
            lineDiv2.Size = new Size(522, 1);
            lineDiv2.TabIndex = 26;
            // 
            // lblNormalizeTitle
            // 
            lblNormalizeTitle.AutoSize = true;
            lblNormalizeTitle.BackColor = Color.FromArgb(10, 10, 12);
            lblNormalizeTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNormalizeTitle.ForeColor = Color.FromArgb(242, 242, 245);
            lblNormalizeTitle.Location = new Point(18, 398);
            lblNormalizeTitle.Name = "lblNormalizeTitle";
            lblNormalizeTitle.Size = new Size(192, 15);
            lblNormalizeTitle.TabIndex = 27;
            lblNormalizeTitle.Text = "Auto-Normalize Loudness (-14 LUFS)";
            // 
            // lblNormalizeHint
            // 
            lblNormalizeHint.AutoSize = true;
            lblNormalizeHint.BackColor = Color.FromArgb(10, 10, 12);
            lblNormalizeHint.Font = new Font("Segoe UI", 8F);
            lblNormalizeHint.ForeColor = Color.FromArgb(94, 94, 108);
            lblNormalizeHint.Location = new Point(18, 416);
            lblNormalizeHint.Name = "lblNormalizeHint";
            lblNormalizeHint.Size = new Size(326, 13);
            lblNormalizeHint.TabIndex = 28;
            lblNormalizeHint.Text = "Level track volume after download using FFmpeg EBU R128 filter";
            // 
            // tglAutoNormalize
            // 
            tglAutoNormalize.BackColor = Color.Transparent;
            tglAutoNormalize.Checked = false;
            tglAutoNormalize.Location = new Point(498, 404);
            tglAutoNormalize.Name = "tglAutoNormalize";
            tglAutoNormalize.Size = new Size(42, 22);
            tglAutoNormalize.TabIndex = 29;
            // 
            // lblSilenceTitle
            // 
            lblSilenceTitle.AutoSize = true;
            lblSilenceTitle.BackColor = Color.FromArgb(10, 10, 12);
            lblSilenceTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSilenceTitle.ForeColor = Color.FromArgb(242, 242, 245);
            lblSilenceTitle.Location = new Point(18, 440);
            lblSilenceTitle.Name = "lblSilenceTitle";
            lblSilenceTitle.Size = new Size(148, 15);
            lblSilenceTitle.TabIndex = 30;
            lblSilenceTitle.Text = "Auto-Trim Dead Silence";
            // 
            // lblSilenceHint
            // 
            lblSilenceHint.AutoSize = true;
            lblSilenceHint.BackColor = Color.FromArgb(10, 10, 12);
            lblSilenceHint.Font = new Font("Segoe UI", 8F);
            lblSilenceHint.ForeColor = Color.FromArgb(94, 94, 108);
            lblSilenceHint.Location = new Point(18, 458);
            lblSilenceHint.Name = "lblSilenceHint";
            lblSilenceHint.Size = new Size(315, 13);
            lblSilenceHint.TabIndex = 31;
            lblSilenceHint.Text = "Strip quiet music-video intros and trailing silence automatically";
            // 
            // tglAutoTrimSilence
            // 
            tglAutoTrimSilence.BackColor = Color.Transparent;
            tglAutoTrimSilence.Checked = false;
            tglAutoTrimSilence.Location = new Point(498, 446);
            tglAutoTrimSilence.Name = "tglAutoTrimSilence";
            tglAutoTrimSilence.Size = new Size(42, 22);
            tglAutoTrimSilence.TabIndex = 32;
            // 
            // lblUpdatesTitle
            // 
            lblUpdatesTitle.AutoSize = true;
            lblUpdatesTitle.BackColor = Color.FromArgb(10, 10, 12);
            lblUpdatesTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUpdatesTitle.ForeColor = Color.FromArgb(242, 242, 245);
            lblUpdatesTitle.Location = new Point(18, 482);
            lblUpdatesTitle.Name = "lblUpdatesTitle";
            lblUpdatesTitle.Size = new Size(165, 15);
            lblUpdatesTitle.TabIndex = 33;
            lblUpdatesTitle.Text = "Check for Updates on Start";
            // 
            // lblUpdatesHint
            // 
            lblUpdatesHint.AutoSize = true;
            lblUpdatesHint.BackColor = Color.FromArgb(10, 10, 12);
            lblUpdatesHint.Font = new Font("Segoe UI", 8F);
            lblUpdatesHint.ForeColor = Color.FromArgb(94, 94, 108);
            lblUpdatesHint.Location = new Point(18, 500);
            lblUpdatesHint.Name = "lblUpdatesHint";
            lblUpdatesHint.Size = new Size(292, 13);
            lblUpdatesHint.TabIndex = 34;
            lblUpdatesHint.Text = "Notify when a newer build of Ripify is up on GitHub";
            // 
            // tglCheckUpdates
            // 
            tglCheckUpdates.BackColor = Color.Transparent;
            tglCheckUpdates.Checked = true;
            tglCheckUpdates.Location = new Point(498, 488);
            tglCheckUpdates.Name = "tglCheckUpdates";
            tglCheckUpdates.Size = new Size(42, 22);
            tglCheckUpdates.TabIndex = 35;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.FromArgb(18, 18, 22);
            pnlFooter.Controls.Add(lineFooterTop);
            pnlFooter.Controls.Add(btnResetDefaults);
            pnlFooter.Controls.Add(cancelBtn);
            pnlFooter.Controls.Add(saveSettingsBtn);
            pnlFooter.Location = new Point(1, 570);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(558, 57);
            pnlFooter.TabIndex = 1;
            // 
            // lineFooterTop
            // 
            lineFooterTop.BackColor = Color.FromArgb(38, 38, 46);
            lineFooterTop.Location = new Point(0, 0);
            lineFooterTop.Name = "lineFooterTop";
            lineFooterTop.Size = new Size(558, 1);
            lineFooterTop.TabIndex = 0;
            // 
            // btnResetDefaults
            // 
            btnResetDefaults.BackColor = Color.Transparent;
            btnResetDefaults.ButtonStyle = RipButtonStyle.Ghost;
            btnResetDefaults.CornerRadius = 5;
            btnResetDefaults.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnResetDefaults.ForeColor = Color.FromArgb(148, 148, 163);
            btnResetDefaults.Location = new Point(18, 13);
            btnResetDefaults.Name = "btnResetDefaults";
            btnResetDefaults.Size = new Size(112, 32);
            btnResetDefaults.TabIndex = 1;
            btnResetDefaults.Text = "Reset Defaults";
            btnResetDefaults.Click += btnResetDefaults_Click;
            // 
            // cancelBtn
            // 
            cancelBtn.BackColor = Color.Transparent;
            cancelBtn.ButtonStyle = RipButtonStyle.Secondary;
            cancelBtn.CornerRadius = 5;
            cancelBtn.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            cancelBtn.ForeColor = Color.FromArgb(242, 242, 245);
            cancelBtn.Location = new Point(330, 13);
            cancelBtn.Name = "cancelBtn";
            cancelBtn.Size = new Size(86, 32);
            cancelBtn.TabIndex = 2;
            cancelBtn.Text = "Cancel";
            cancelBtn.Click += cancelBtn_Click;
            // 
            // saveSettingsBtn
            // 
            saveSettingsBtn.BackColor = Color.Transparent;
            saveSettingsBtn.ButtonStyle = RipButtonStyle.Primary;
            saveSettingsBtn.CornerRadius = 5;
            saveSettingsBtn.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            saveSettingsBtn.ForeColor = Color.White;
            saveSettingsBtn.Location = new Point(424, 13);
            saveSettingsBtn.Name = "saveSettingsBtn";
            saveSettingsBtn.Size = new Size(116, 32);
            saveSettingsBtn.TabIndex = 3;
            saveSettingsBtn.Text = "Save Settings";
            saveSettingsBtn.Click += saveSettingsBtn_Click;
            // 
            // Settings
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(10, 10, 12);
            ClientSize = new Size(560, 628);
            Controls.Add(ripWindow);
            ForeColor = Color.FromArgb(242, 242, 245);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Settings";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Ripify Settings";
            Load += Settings_Load;
            ripWindow.ResumeLayout(false);
            pnlBody.ResumeLayout(false);
            pnlBody.PerformLayout();
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private RipWindowContainer ripWindow = null!;
        private Panel pnlBody = null!;
        private Label lblFolderHeader = null!;
        private RipTextBox downloadPath = null!;
        private RipButton browseFolder = null!;
        private Label lblFormatHeader = null!;
        private RipComboBox cmbAudioFormat = null!;
        private Label lblBitrateHeader = null!;
        private RipComboBox cmbAudioBitrate = null!;
        private Label lblPatternHeader = null!;
        private RipComboBox cmbFilePattern = null!;
        private Label lblCookieHeader = null!;
        private RipComboBox cmbCookieSource = null!;
        private RipButton btnSignInYouTube = null!;
        private Label lblCookieHint = null!;
        private Panel lineDiv1 = null!;
        private Label lblThreadsHeader = null!;
        private Label lblThreadsHint = null!;
        private RipNumericUpDown concurrentDownloads = null!;
        private Label lblSubfolderTitle = null!;
        private Label lblSubfolderHint = null!;
        private RipToggle tglPlaylistSubfolder = null!;
        private Label lblChaptersTitle = null!;
        private Label lblChaptersHint = null!;
        private RipToggle tglSplitChapters = null!;
        private Label lblSmartMatchTitle = null!;
        private Label lblSmartMatchHint = null!;
        private RipToggle tglSmartMatch = null!;
        private Panel lineDiv2 = null!;
        private Label lblNormalizeTitle = null!;
        private Label lblNormalizeHint = null!;
        private RipToggle tglAutoNormalize = null!;
        private Label lblSilenceTitle = null!;
        private Label lblSilenceHint = null!;
        private RipToggle tglAutoTrimSilence = null!;
        private Label lblUpdatesTitle = null!;
        private Label lblUpdatesHint = null!;
        private RipToggle tglCheckUpdates = null!;
        private Panel pnlFooter = null!;
        private Panel lineFooterTop = null!;
        private RipButton btnResetDefaults = null!;
        private RipButton cancelBtn = null!;
        private RipButton saveSettingsBtn = null!;
        private FolderBrowserDialog downloadFolderDlg = null!;
    }
}