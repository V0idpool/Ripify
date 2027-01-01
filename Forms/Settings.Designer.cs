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
            lineDiv3 = new Panel();
            lblTwoPassTitle = new Label();
            lblTwoPassHint = new Label();
            tglTwoPassLoudnorm = new RipToggle();
            lblDuplicateTitle = new Label();
            lblDuplicateHint = new Label();
            cmbDuplicateMode = new RipComboBox();
            lblM3u8Title = new Label();
            lblM3u8Hint = new Label();
            tglExportM3u8 = new RipToggle();
            lblLyricsTitle = new Label();
            lblLyricsHint = new Label();
            tglFetchLyrics = new RipToggle();
            lblLrcTitle = new Label();
            lblLrcHint = new Label();
            tglSaveLrcFile = new RipToggle();
            lblEmbedLyricsTitle = new Label();
            lblEmbedLyricsHint = new Label();
            tglEmbedLyrics = new RipToggle();
            lblPersistQueueTitle = new Label();
            lblPersistQueueHint = new Label();
            tglPersistQueue = new RipToggle();
            lblFormatNote = new Label();
            lblPreferYtmTitle = new Label();
            lblPreferYtmHint = new Label();
            tglPreferYouTubeMusic = new RipToggle();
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
            ripWindow.Size = new Size(578, 668);
            ripWindow.SmartBounds = true;
            ripWindow.TabIndex = 0;
            ripWindow.Text = "RIPIFY SETTINGS";
            ripWindow.VersionText = "";
            // 
            // pnlBody
            // 
            pnlBody.AutoScroll = true;
            pnlBody.AutoScrollMargin = new Size(0, 18);
            pnlBody.BackColor = Color.FromArgb(10, 10, 12);
            pnlBody.Controls.Add(lblFolderHeader);
            pnlBody.Controls.Add(downloadPath);
            pnlBody.Controls.Add(browseFolder);
            pnlBody.Controls.Add(lblFormatHeader);
            pnlBody.Controls.Add(cmbAudioFormat);
            pnlBody.Controls.Add(lblFormatNote);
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
            pnlBody.Controls.Add(lineDiv3);
            pnlBody.Controls.Add(lblTwoPassTitle);
            pnlBody.Controls.Add(lblTwoPassHint);
            pnlBody.Controls.Add(tglTwoPassLoudnorm);
            pnlBody.Controls.Add(lblDuplicateTitle);
            pnlBody.Controls.Add(lblDuplicateHint);
            pnlBody.Controls.Add(cmbDuplicateMode);
            pnlBody.Controls.Add(lblM3u8Title);
            pnlBody.Controls.Add(lblM3u8Hint);
            pnlBody.Controls.Add(tglExportM3u8);
            pnlBody.Controls.Add(lblLyricsTitle);
            pnlBody.Controls.Add(lblLyricsHint);
            pnlBody.Controls.Add(tglFetchLyrics);
            pnlBody.Controls.Add(lblLrcTitle);
            pnlBody.Controls.Add(lblLrcHint);
            pnlBody.Controls.Add(tglSaveLrcFile);
            pnlBody.Controls.Add(lblEmbedLyricsTitle);
            pnlBody.Controls.Add(lblEmbedLyricsHint);
            pnlBody.Controls.Add(tglEmbedLyrics);
            pnlBody.Controls.Add(lblPersistQueueTitle);
            pnlBody.Controls.Add(lblPersistQueueHint);
            pnlBody.Controls.Add(tglPersistQueue);
            pnlBody.Controls.Add(lblPreferYtmTitle);
            pnlBody.Controls.Add(lblPreferYtmHint);
            pnlBody.Controls.Add(tglPreferYouTubeMusic);
            pnlBody.Location = new Point(1, 48);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(576, 562);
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
            // lblFormatNote
            // 
            lblFormatNote.AutoEllipsis = true;
            lblFormatNote.BackColor = Color.FromArgb(10, 10, 12);
            lblFormatNote.Font = new Font("Segoe UI", 7.75F, FontStyle.Italic);
            lblFormatNote.ForeColor = Color.FromArgb(245, 158, 11);
            lblFormatNote.Location = new Point(18, 123);
            lblFormatNote.Name = "lblFormatNote";
            lblFormatNote.Size = new Size(522, 16);
            lblFormatNote.TabIndex = 58;
            lblFormatNote.Text = "Note: Converted from YouTube source (not native lossless).";
            lblFormatNote.Visible = false;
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
            cmbFilePattern.Items.AddRange(new object[] { "Artist - Title", "01 - Artist - Title", "01 - Title", "Title", "{artist}/{album}/{track} - {title}", "{artist}/{track} - {title}", "{album}/{track} - {title}", "{artist} - {title} ({year})" });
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
            lblCookieHeader.Location = new Point(18, 148);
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
            cmbCookieSource.Location = new Point(18, 165);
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
            btnSignInYouTube.Location = new Point(362, 165);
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
            lblCookieHint.Location = new Point(18, 199);
            lblCookieHint.Name = "lblCookieHint";
            lblCookieHint.Size = new Size(522, 16);
            lblCookieHint.TabIndex = 12;
            lblCookieHint.Text = "Use Sign in to YouTube for 1-click cookies.txt or choose a browser to auto-import.";
            // 
            // lineDiv1
            // 
            lineDiv1.BackColor = Color.FromArgb(38, 38, 46);
            lineDiv1.Location = new Point(18, 222);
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
            lblThreadsHeader.Location = new Point(18, 234);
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
            lblThreadsHint.Location = new Point(18, 252);
            lblThreadsHint.Name = "lblThreadsHint";
            lblThreadsHint.Size = new Size(310, 13);
            lblThreadsHint.TabIndex = 15;
            lblThreadsHint.Text = "Simultaneous tracks (1-3 recommended to avoid YouTube limits)";
            // 
            // concurrentDownloads
            // 
            concurrentDownloads.BackColor = Color.Transparent;
            concurrentDownloads.Font = new Font("Consolas", 9.5F, FontStyle.Bold);
            concurrentDownloads.Location = new Point(436, 237);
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
            lblSubfolderTitle.Location = new Point(18, 278);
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
            lblSubfolderHint.Location = new Point(18, 296);
            lblSubfolderHint.Name = "lblSubfolderHint";
            lblSubfolderHint.Size = new Size(315, 13);
            lblSubfolderHint.TabIndex = 18;
            lblSubfolderHint.Text = "Save playlists and albums inside their own named subfolder";
            // 
            // tglPlaylistSubfolder
            // 
            tglPlaylistSubfolder.BackColor = Color.Transparent;
            tglPlaylistSubfolder.Checked = false;
            tglPlaylistSubfolder.Location = new Point(498, 284);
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
            lblChaptersTitle.Location = new Point(18, 320);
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
            lblChaptersHint.Location = new Point(18, 338);
            lblChaptersHint.Name = "lblChaptersHint";
            lblChaptersHint.Size = new Size(348, 13);
            lblChaptersHint.TabIndex = 21;
            lblChaptersHint.Text = "Detect chapter timestamps on YouTube videos and split into separate tracks";
            // 
            // tglSplitChapters
            // 
            tglSplitChapters.BackColor = Color.Transparent;
            tglSplitChapters.Checked = true;
            tglSplitChapters.Location = new Point(498, 326);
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
            lblSmartMatchTitle.Location = new Point(18, 362);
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
            lblSmartMatchHint.Location = new Point(18, 380);
            lblSmartMatchHint.Name = "lblSmartMatchHint";
            lblSmartMatchHint.Size = new Size(358, 13);
            lblSmartMatchHint.TabIndex = 24;
            lblSmartMatchHint.Text = "Prefer Topic / Official Audio uploads and avoid covers, live sets, or loops";
            // 
            // tglSmartMatch
            // 
            tglSmartMatch.BackColor = Color.Transparent;
            tglSmartMatch.Checked = true;
            tglSmartMatch.Location = new Point(498, 368);
            tglSmartMatch.Name = "tglSmartMatch";
            tglSmartMatch.Size = new Size(42, 22);
            tglSmartMatch.TabIndex = 25;
            // 
            // lineDiv2
            // 
            lineDiv2.BackColor = Color.FromArgb(38, 38, 46);
            lineDiv2.Location = new Point(18, 404);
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
            lblNormalizeTitle.Location = new Point(18, 416);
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
            lblNormalizeHint.Location = new Point(18, 434);
            lblNormalizeHint.Name = "lblNormalizeHint";
            lblNormalizeHint.Size = new Size(326, 13);
            lblNormalizeHint.TabIndex = 28;
            lblNormalizeHint.Text = "Level track volume after download using FFmpeg EBU R128 filter";
            // 
            // tglAutoNormalize
            // 
            tglAutoNormalize.BackColor = Color.Transparent;
            tglAutoNormalize.Checked = false;
            tglAutoNormalize.Location = new Point(498, 422);
            tglAutoNormalize.Name = "tglAutoNormalize";
            tglAutoNormalize.Size = new Size(42, 22);
            tglAutoNormalize.TabIndex = 29;
            tglAutoNormalize.CheckedChanged += tglAutoNormalize_CheckedChanged;
            // 
            // lblSilenceTitle
            // 
            lblSilenceTitle.AutoSize = true;
            lblSilenceTitle.BackColor = Color.FromArgb(10, 10, 12);
            lblSilenceTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSilenceTitle.ForeColor = Color.FromArgb(242, 242, 245);
            lblSilenceTitle.Location = new Point(18, 458);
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
            lblSilenceHint.Location = new Point(18, 476);
            lblSilenceHint.Name = "lblSilenceHint";
            lblSilenceHint.Size = new Size(315, 13);
            lblSilenceHint.TabIndex = 31;
            lblSilenceHint.Text = "Strip quiet music-video intros and trailing silence automatically";
            // 
            // tglAutoTrimSilence
            // 
            tglAutoTrimSilence.BackColor = Color.Transparent;
            tglAutoTrimSilence.Checked = false;
            tglAutoTrimSilence.Location = new Point(498, 464);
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
            lblUpdatesTitle.Location = new Point(18, 500);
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
            lblUpdatesHint.Location = new Point(18, 518);
            lblUpdatesHint.Name = "lblUpdatesHint";
            lblUpdatesHint.Size = new Size(292, 13);
            lblUpdatesHint.TabIndex = 34;
            lblUpdatesHint.Text = "Notify when a newer build of Ripify is up on GitHub";
            // 
            // tglCheckUpdates
            // 
            tglCheckUpdates.BackColor = Color.Transparent;
            tglCheckUpdates.Checked = true;
            tglCheckUpdates.Location = new Point(498, 506);
            tglCheckUpdates.Name = "tglCheckUpdates";
            tglCheckUpdates.Size = new Size(42, 22);
            tglCheckUpdates.TabIndex = 35;
            // 
            // lineDiv3
            // 
            lineDiv3.BackColor = Color.FromArgb(38, 38, 46);
            lineDiv3.Location = new Point(18, 546);
            lineDiv3.Name = "lineDiv3";
            lineDiv3.Size = new Size(522, 1);
            lineDiv3.TabIndex = 36;
            // 
            // lblTwoPassTitle
            // 
            lblTwoPassTitle.AutoSize = true;
            lblTwoPassTitle.BackColor = Color.FromArgb(10, 10, 12);
            lblTwoPassTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTwoPassTitle.ForeColor = Color.FromArgb(242, 242, 245);
            lblTwoPassTitle.Location = new Point(18, 558);
            lblTwoPassTitle.Name = "lblTwoPassTitle";
            lblTwoPassTitle.Size = new Size(196, 15);
            lblTwoPassTitle.TabIndex = 37;
            lblTwoPassTitle.Text = "Two-Pass Loudness Normalization";
            // 
            // lblTwoPassHint
            // 
            lblTwoPassHint.AutoSize = true;
            lblTwoPassHint.BackColor = Color.FromArgb(10, 10, 12);
            lblTwoPassHint.Font = new Font("Segoe UI", 8F);
            lblTwoPassHint.ForeColor = Color.FromArgb(94, 94, 108);
            lblTwoPassHint.Location = new Point(18, 576);
            lblTwoPassHint.Name = "lblTwoPassHint";
            lblTwoPassHint.Size = new Size(340, 13);
            lblTwoPassHint.TabIndex = 38;
            lblTwoPassHint.Text = "True EBU R128 linear gain without dynamic pumping (slower)";
            // 
            // tglTwoPassLoudnorm
            // 
            tglTwoPassLoudnorm.BackColor = Color.Transparent;
            tglTwoPassLoudnorm.Checked = false;
            tglTwoPassLoudnorm.Location = new Point(498, 564);
            tglTwoPassLoudnorm.Name = "tglTwoPassLoudnorm";
            tglTwoPassLoudnorm.Size = new Size(42, 22);
            tglTwoPassLoudnorm.TabIndex = 39;
            // 
            // lblDuplicateTitle
            // 
            lblDuplicateTitle.AutoSize = true;
            lblDuplicateTitle.BackColor = Color.FromArgb(10, 10, 12);
            lblDuplicateTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDuplicateTitle.ForeColor = Color.FromArgb(242, 242, 245);
            lblDuplicateTitle.Location = new Point(18, 602);
            lblDuplicateTitle.Name = "lblDuplicateTitle";
            lblDuplicateTitle.Size = new Size(150, 15);
            lblDuplicateTitle.TabIndex = 40;
            lblDuplicateTitle.Text = "Duplicate File Handling";
            // 
            // lblDuplicateHint
            // 
            lblDuplicateHint.AutoSize = true;
            lblDuplicateHint.BackColor = Color.FromArgb(10, 10, 12);
            lblDuplicateHint.Font = new Font("Segoe UI", 8F);
            lblDuplicateHint.ForeColor = Color.FromArgb(94, 94, 108);
            lblDuplicateHint.Location = new Point(18, 620);
            lblDuplicateHint.Name = "lblDuplicateHint";
            lblDuplicateHint.Size = new Size(310, 13);
            lblDuplicateHint.TabIndex = 41;
            lblDuplicateHint.Text = "Action when a track already exists in the output folder";
            // 
            // cmbDuplicateMode
            // 
            cmbDuplicateMode.BackColor = Color.FromArgb(26, 26, 32);
            cmbDuplicateMode.DrawMode = DrawMode.OwnerDrawFixed;
            cmbDuplicateMode.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDuplicateMode.Font = new Font("Segoe UI", 8.75F);
            cmbDuplicateMode.ForeColor = Color.FromArgb(242, 242, 245);
            cmbDuplicateMode.FormattingEnabled = true;
            cmbDuplicateMode.ItemHeight = 22;
            cmbDuplicateMode.Items.AddRange(new object[] { "Skip Existing", "Overwrite", "Auto-Rename (2)" });
            cmbDuplicateMode.Location = new Point(390, 604);
            cmbDuplicateMode.Name = "cmbDuplicateMode";
            cmbDuplicateMode.Size = new Size(150, 28);
            cmbDuplicateMode.TabIndex = 42;
            // 
            // lblM3u8Title
            // 
            lblM3u8Title.AutoSize = true;
            lblM3u8Title.BackColor = Color.FromArgb(10, 10, 12);
            lblM3u8Title.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblM3u8Title.ForeColor = Color.FromArgb(242, 242, 245);
            lblM3u8Title.Location = new Point(18, 646);
            lblM3u8Title.Name = "lblM3u8Title";
            lblM3u8Title.Size = new Size(160, 15);
            lblM3u8Title.TabIndex = 43;
            lblM3u8Title.Text = "Export .m3u8 Playlist File";
            // 
            // lblM3u8Hint
            // 
            lblM3u8Hint.AutoSize = true;
            lblM3u8Hint.BackColor = Color.FromArgb(10, 10, 12);
            lblM3u8Hint.Font = new Font("Segoe UI", 8F);
            lblM3u8Hint.ForeColor = Color.FromArgb(94, 94, 108);
            lblM3u8Hint.Location = new Point(18, 664);
            lblM3u8Hint.Name = "lblM3u8Hint";
            lblM3u8Hint.Size = new Size(340, 13);
            lblM3u8Hint.TabIndex = 44;
            lblM3u8Hint.Text = "Write a relative-path .m3u8 playlist when ripping 2+ tracks";
            // 
            // tglExportM3u8
            // 
            tglExportM3u8.BackColor = Color.Transparent;
            tglExportM3u8.Checked = false;
            tglExportM3u8.Location = new Point(498, 652);
            tglExportM3u8.Name = "tglExportM3u8";
            tglExportM3u8.Size = new Size(42, 22);
            tglExportM3u8.TabIndex = 45;
            // 
            // lblLyricsTitle
            // 
            lblLyricsTitle.AutoSize = true;
            lblLyricsTitle.BackColor = Color.FromArgb(10, 10, 12);
            lblLyricsTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblLyricsTitle.ForeColor = Color.FromArgb(242, 242, 245);
            lblLyricsTitle.Location = new Point(18, 690);
            lblLyricsTitle.Name = "lblLyricsTitle";
            lblLyricsTitle.Size = new Size(138, 15);
            lblLyricsTitle.TabIndex = 46;
            lblLyricsTitle.Text = "Fetch Lyrics (LRCLIB)";
            // 
            // lblLyricsHint
            // 
            lblLyricsHint.AutoSize = true;
            lblLyricsHint.BackColor = Color.FromArgb(10, 10, 12);
            lblLyricsHint.Font = new Font("Segoe UI", 8F);
            lblLyricsHint.ForeColor = Color.FromArgb(94, 94, 108);
            lblLyricsHint.Location = new Point(18, 708);
            lblLyricsHint.Name = "lblLyricsHint";
            lblLyricsHint.Size = new Size(320, 13);
            lblLyricsHint.TabIndex = 47;
            lblLyricsHint.Text = "Look up synced and plain lyrics automatically during tagging";
            // 
            // tglFetchLyrics
            // 
            tglFetchLyrics.BackColor = Color.Transparent;
            tglFetchLyrics.Checked = false;
            tglFetchLyrics.Location = new Point(498, 696);
            tglFetchLyrics.Name = "tglFetchLyrics";
            tglFetchLyrics.Size = new Size(42, 22);
            tglFetchLyrics.TabIndex = 48;
            tglFetchLyrics.CheckedChanged += tglFetchLyrics_CheckedChanged;
            // 
            // lblLrcTitle
            // 
            lblLrcTitle.AutoSize = true;
            lblLrcTitle.BackColor = Color.FromArgb(10, 10, 12);
            lblLrcTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblLrcTitle.ForeColor = Color.FromArgb(242, 242, 245);
            lblLrcTitle.Location = new Point(36, 732);
            lblLrcTitle.Name = "lblLrcTitle";
            lblLrcTitle.Size = new Size(140, 15);
            lblLrcTitle.TabIndex = 49;
            lblLrcTitle.Text = "Save .lrc Sidecar File";
            // 
            // lblLrcHint
            // 
            lblLrcHint.AutoSize = true;
            lblLrcHint.BackColor = Color.FromArgb(10, 10, 12);
            lblLrcHint.Font = new Font("Segoe UI", 8F);
            lblLrcHint.ForeColor = Color.FromArgb(94, 94, 108);
            lblLrcHint.Location = new Point(36, 750);
            lblLrcHint.Name = "lblLrcHint";
            lblLrcHint.Size = new Size(300, 13);
            lblLrcHint.TabIndex = 50;
            lblLrcHint.Text = "Save synced timestamps as a matching .lrc file";
            // 
            // tglSaveLrcFile
            // 
            tglSaveLrcFile.BackColor = Color.Transparent;
            tglSaveLrcFile.Checked = true;
            tglSaveLrcFile.Location = new Point(498, 738);
            tglSaveLrcFile.Name = "tglSaveLrcFile";
            tglSaveLrcFile.Size = new Size(42, 22);
            tglSaveLrcFile.TabIndex = 51;
            // 
            // lblEmbedLyricsTitle
            // 
            lblEmbedLyricsTitle.AutoSize = true;
            lblEmbedLyricsTitle.BackColor = Color.FromArgb(10, 10, 12);
            lblEmbedLyricsTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblEmbedLyricsTitle.ForeColor = Color.FromArgb(242, 242, 245);
            lblEmbedLyricsTitle.Location = new Point(36, 774);
            lblEmbedLyricsTitle.Name = "lblEmbedLyricsTitle";
            lblEmbedLyricsTitle.Size = new Size(156, 15);
            lblEmbedLyricsTitle.TabIndex = 52;
            lblEmbedLyricsTitle.Text = "Embed Lyrics in Audio Tags";
            // 
            // lblEmbedLyricsHint
            // 
            lblEmbedLyricsHint.AutoSize = true;
            lblEmbedLyricsHint.BackColor = Color.FromArgb(10, 10, 12);
            lblEmbedLyricsHint.Font = new Font("Segoe UI", 8F);
            lblEmbedLyricsHint.ForeColor = Color.FromArgb(94, 94, 108);
            lblEmbedLyricsHint.Location = new Point(36, 792);
            lblEmbedLyricsHint.Name = "lblEmbedLyricsHint";
            lblEmbedLyricsHint.Size = new Size(300, 13);
            lblEmbedLyricsHint.TabIndex = 53;
            lblEmbedLyricsHint.Text = "Write lyrics directly into MP3 / FLAC / M4A metadata";
            // 
            // tglEmbedLyrics
            // 
            tglEmbedLyrics.BackColor = Color.Transparent;
            tglEmbedLyrics.Checked = true;
            tglEmbedLyrics.Location = new Point(498, 780);
            tglEmbedLyrics.Name = "tglEmbedLyrics";
            tglEmbedLyrics.Size = new Size(42, 22);
            tglEmbedLyrics.TabIndex = 54;
            // 
            // lblPersistQueueTitle
            // 
            lblPersistQueueTitle.AutoSize = true;
            lblPersistQueueTitle.BackColor = Color.FromArgb(10, 10, 12);
            lblPersistQueueTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPersistQueueTitle.ForeColor = Color.FromArgb(242, 242, 245);
            lblPersistQueueTitle.Location = new Point(18, 818);
            lblPersistQueueTitle.Name = "lblPersistQueueTitle";
            lblPersistQueueTitle.Size = new Size(192, 15);
            lblPersistQueueTitle.TabIndex = 55;
            lblPersistQueueTitle.Text = "Remember Queue Across Restarts";
            // 
            // lblPersistQueueHint
            // 
            lblPersistQueueHint.AutoSize = true;
            lblPersistQueueHint.BackColor = Color.FromArgb(10, 10, 12);
            lblPersistQueueHint.Font = new Font("Segoe UI", 8F);
            lblPersistQueueHint.ForeColor = Color.FromArgb(94, 94, 108);
            lblPersistQueueHint.Location = new Point(18, 836);
            lblPersistQueueHint.Name = "lblPersistQueueHint";
            lblPersistQueueHint.Size = new Size(320, 13);
            lblPersistQueueHint.TabIndex = 56;
            lblPersistQueueHint.Text = "Auto-save loaded tracks and failed items to queue.json";
            // 
            // tglPersistQueue
            // 
            tglPersistQueue.BackColor = Color.Transparent;
            tglPersistQueue.Checked = true;
            tglPersistQueue.Location = new Point(498, 824);
            tglPersistQueue.Name = "tglPersistQueue";
            tglPersistQueue.Size = new Size(42, 22);
            tglPersistQueue.TabIndex = 57;
            // 
            // lblPreferYtmTitle
            // 
            lblPreferYtmTitle.AutoSize = true;
            lblPreferYtmTitle.BackColor = Color.FromArgb(10, 10, 12);
            lblPreferYtmTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPreferYtmTitle.ForeColor = Color.FromArgb(242, 242, 245);
            lblPreferYtmTitle.Location = new Point(18, 862);
            lblPreferYtmTitle.Name = "lblPreferYtmTitle";
            lblPreferYtmTitle.Size = new Size(168, 15);
            lblPreferYtmTitle.TabIndex = 59;
            lblPreferYtmTitle.Text = "Prefer YouTube Music Search";
            // 
            // lblPreferYtmHint
            // 
            lblPreferYtmHint.AutoSize = true;
            lblPreferYtmHint.BackColor = Color.FromArgb(10, 10, 12);
            lblPreferYtmHint.Font = new Font("Segoe UI", 8F);
            lblPreferYtmHint.ForeColor = Color.FromArgb(94, 94, 108);
            lblPreferYtmHint.Location = new Point(18, 880);
            lblPreferYtmHint.Name = "lblPreferYtmHint";
            lblPreferYtmHint.Size = new Size(348, 13);
            lblPreferYtmHint.TabIndex = 60;
            lblPreferYtmHint.Text = "Search music.youtube.com before regular YouTube for cleaner audio hits";
            // 
            // tglPreferYouTubeMusic
            // 
            tglPreferYouTubeMusic.BackColor = Color.Transparent;
            tglPreferYouTubeMusic.Checked = true;
            tglPreferYouTubeMusic.Location = new Point(498, 868);
            tglPreferYouTubeMusic.Name = "tglPreferYouTubeMusic";
            tglPreferYouTubeMusic.Size = new Size(42, 22);
            tglPreferYouTubeMusic.TabIndex = 61;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.FromArgb(18, 18, 22);
            pnlFooter.Controls.Add(lineFooterTop);
            pnlFooter.Controls.Add(btnResetDefaults);
            pnlFooter.Controls.Add(cancelBtn);
            pnlFooter.Controls.Add(saveSettingsBtn);
            pnlFooter.Location = new Point(1, 610);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(576, 57);
            pnlFooter.TabIndex = 1;
            // 
            // lineFooterTop
            // 
            lineFooterTop.BackColor = Color.FromArgb(38, 38, 46);
            lineFooterTop.Location = new Point(0, 0);
            lineFooterTop.Name = "lineFooterTop";
            lineFooterTop.Size = new Size(576, 1);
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
            cancelBtn.Location = new Point(348, 13);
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
            saveSettingsBtn.Location = new Point(442, 13);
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
            ClientSize = new Size(578, 668);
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
        private Panel lineDiv3 = null!;
        private Label lblTwoPassTitle = null!;
        private Label lblTwoPassHint = null!;
        private RipToggle tglTwoPassLoudnorm = null!;
        private Label lblDuplicateTitle = null!;
        private Label lblDuplicateHint = null!;
        private RipComboBox cmbDuplicateMode = null!;
        private Label lblM3u8Title = null!;
        private Label lblM3u8Hint = null!;
        private RipToggle tglExportM3u8 = null!;
        private Label lblLyricsTitle = null!;
        private Label lblLyricsHint = null!;
        private RipToggle tglFetchLyrics = null!;
        private Label lblLrcTitle = null!;
        private Label lblLrcHint = null!;
        private RipToggle tglSaveLrcFile = null!;
        private Label lblEmbedLyricsTitle = null!;
        private Label lblEmbedLyricsHint = null!;
        private RipToggle tglEmbedLyrics = null!;
        private Label lblPersistQueueTitle = null!;
        private Label lblPersistQueueHint = null!;
        private RipToggle tglPersistQueue = null!;
        private Label lblFormatNote = null!;
        private Label lblPreferYtmTitle = null!;
        private Label lblPreferYtmHint = null!;
        private RipToggle tglPreferYouTubeMusic = null!;
        private Panel pnlFooter = null!;
        private Panel lineFooterTop = null!;
        private RipButton btnResetDefaults = null!;
        private RipButton cancelBtn = null!;
        private RipButton saveSettingsBtn = null!;
        private FolderBrowserDialog downloadFolderDlg = null!;
    }
}
