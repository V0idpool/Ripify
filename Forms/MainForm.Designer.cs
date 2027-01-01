using System.Drawing;
using System.Windows.Forms;
using Ripify.GUI;

namespace Ripify
{
    partial class MainForm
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            ripWindow = new RipWindowContainer();
            tabQueue = new RipTopTab();
            pnlQueue = new Panel();
            lblEmptyQueue = new Label();
            trackList = new RipTrackList();
            cmsQueueTrack = new RipContextMenuStrip(components);
            miQueueListen = new ToolStripMenuItem();
            miQueueEdit = new ToolStripMenuItem();
            miQueuePickMatch = new ToolStripMenuItem();
            miQueuePreview = new ToolStripMenuItem();
            miQueueCopy = new ToolStripMenuItem();
            miQueueSendToStudio = new ToolStripMenuItem();
            miQueueSep = new ToolStripSeparator();
            miQueueRemove = new ToolStripMenuItem();
            pnlQueueHeader = new Panel();
            lblColNum = new Label();
            lblColTrack = new Label();
            txtQueueFilter = new RipTextBox();
            btnSelectAll = new RipButton();
            btnSelectNone = new RipButton();
            btnClearQueue = new RipButton();
            lineQueueHdr = new Panel();
            pnlUrlBar = new Panel();
            playListURL = new RipTextBox();
            btnSyncPlaylist = new RipButton();
            fetchBTN = new RipButton();
            lineUrl = new Panel();
            pnlMiniPlayer = new Panel();
            lineMiniTop = new Panel();
            picPreviewCover = new PictureBox();
            lblPreviewTitle = new Label();
            lblPreviewArtist = new Label();
            btnPreviewPlay = new RipButton();
            btnPreviewStop = new RipButton();
            miniWaveform = new RipMiniWaveform();
            lblPreviewTime = new Label();
            lblPreviewVol = new Label();
            sldPreviewVolume = new RipSlider();
            pnlTransport = new Panel();
            lineTransportTop = new Panel();
            progressLbl = new Label();
            progressBar1 = new RipScrubberBar();
            lblTransportMeta = new Label();
            btnOpenOutput = new RipButton();
            cancelDownloads = new RipButton();
            downloadSelected = new RipButton();
            tabStudio = new RipTopTab();
            pnlStudio = new Panel();
            pnlStudioTop = new Panel();
            btnStudioOpen = new RipButton();
            btnStudioLoadLast = new RipButton();
            lblStudioFile = new Label();
            btnStudioPlay = new RipButton();
            btnStudioStop = new RipButton();
            btnStudioResetTrim = new RipButton();
            lblStudioVol = new Label();
            sldStudioVolume = new RipSlider();
            lineStudioTop = new Panel();
            studioWaveform = new RipWaveformControl();
            lineStudioVert = new Panel();
            lblStudioTagsHdr = new Label();
            picStudioCover = new PictureBox();
            btnStudioCoverFile = new RipButton();
            btnStudioCoverClear = new RipButton();
            lblTagTitle = new Label();
            txtTagTitle = new RipTextBox();
            lblTagArtist = new Label();
            txtTagArtist = new RipTextBox();
            lblTagAlbum = new Label();
            txtTagAlbum = new RipTextBox();
            lblTagGenre = new Label();
            txtTagGenre = new RipTextBox();
            lblTagTrackNum = new Label();
            numTagTrack = new RipNumericUpDown();
            btnStudioRenameFromTags = new RipButton();
            btnStudioSaveTags = new RipButton();
            lblTagStatus = new Label();
            lblStudioFxHdr = new Label();
            btnStudioPreviewFx = new RipButton();
            btnStudioClearFx = new RipButton();
            lblStudioOutFmt = new Label();
            cmbStudioFormat = new RipComboBox();
            lblStudioOutBitrate = new Label();
            cmbStudioBitrate = new RipComboBox();
            lblStudioFxPreset = new Label();
            cmbStudioFx = new RipComboBox();
            btnStudioManageFx = new RipButton();
            lblStudioFadeIn = new Label();
            numStudioFadeIn = new RipNumericUpDown();
            lblStudioFadeOut = new Label();
            numStudioFadeOut = new RipNumericUpDown();
            lblStudioNorm = new Label();
            lblStudioNormSub = new Label();
            tglStudioNormalize = new RipToggle();
            lblStudioSilence = new Label();
            lblStudioSilenceSub = new Label();
            tglStudioSilence = new RipToggle();
            lblStudioOverwrite = new Label();
            lblStudioOverwriteSub = new Label();
            tglStudioOverwrite = new RipToggle();
            pnlStudioFooter = new Panel();
            lineStudioFooter = new Panel();
            lblStudioStatus = new Label();
            prgStudio = new RipScrubberBar();
            btnStudioBatchRun = new RipButton();
            btnStudioExport = new RipButton();
            tabActivity = new RipTopTab();
            pnlActivity = new Panel();
            pnlActivityHdr = new Panel();
            lblActivityHdr = new Label();
            btnCopyLog = new RipButton();
            btnClearLog = new RipButton();
            lineActivityHdr = new Panel();
            consoleLog = new RipConsoleView();
            pnlActivityDiv = new Panel();
            pnlToolsHdr = new Panel();
            lblToolsHdr = new Label();
            lineToolsHdr = new Panel();
            rowOpenDownloads = new RipLinkRow();
            rowCookiesHelper = new RipLinkRow();
            rowSpotifyLogin = new RipLinkRow();
            rowLikedSongs = new RipLinkRow();
            rowSettings = new RipLinkRow();
            rowOpenLogFile = new RipLinkRow();
            rowOpenLogFolder = new RipLinkRow();
            rowOpenAppFolder = new RipLinkRow();
            rowReloadConfig = new RipLinkRow();
            rowUpdateYtDlp = new RipLinkRow();
            tabAbout = new RipTopTab();
            pnlAbout = new Panel();
            panel2 = new Panel();
            panel1 = new Panel();
            btnBMAC = new RipButton();
            btnRipifyGitHub = new RipButton();
            picAboutLogo = new PictureBox();
            lblAboutTitle = new Label();
            lblAboutTagline = new Label();
            lblAboutDesc = new Label();
            lineAboutHoriz = new Panel();
            lblAboutEngine = new Label();
            linkYtDlp = new RipLinkRow();
            lineAboutVert = new Panel();
            linkOvercapped = new RipLinkRow();
            linkDonate = new RipLinkRow();
            linkDiscord = new RipLinkRow();
            statusCookies = new RipStatusDot();
            btnRecent = new RipButton();
            btnSettings = new RipButton();
            pnlContent = new Panel();
            cmsRecentLinks = new RipContextMenuStrip(components);
            cmsSyncPlaylists = new RipContextMenuStrip(components);
            folderBrowserDialog1 = new FolderBrowserDialog();
            ofdStudioAudio = new OpenFileDialog();
            ofdStudioCover = new OpenFileDialog();
            ofdStudioBatch = new OpenFileDialog();
            studioPlaybackTimer = new System.Windows.Forms.Timer(components);
            previewPlaybackTimer = new System.Windows.Forms.Timer(components);
            volumeSaveTimer = new System.Windows.Forms.Timer(components);
            filterDebounceTimer = new System.Windows.Forms.Timer(components);
            queueSaveTimer = new System.Windows.Forms.Timer(components);
            ripWindow.SuspendLayout();
            pnlQueue.SuspendLayout();
            cmsQueueTrack.SuspendLayout();
            pnlQueueHeader.SuspendLayout();
            pnlUrlBar.SuspendLayout();
            pnlMiniPlayer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picPreviewCover).BeginInit();
            pnlTransport.SuspendLayout();
            pnlStudio.SuspendLayout();
            pnlStudioTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picStudioCover).BeginInit();
            pnlStudioFooter.SuspendLayout();
            pnlActivity.SuspendLayout();
            pnlActivityHdr.SuspendLayout();
            pnlToolsHdr.SuspendLayout();
            pnlAbout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picAboutLogo).BeginInit();
            pnlContent.SuspendLayout();
            SuspendLayout();
            // 
            // ripWindow
            // 
            ripWindow.BackColor = Color.FromArgb(10, 10, 12);
            ripWindow.Controls.Add(tabQueue);
            ripWindow.Controls.Add(tabStudio);
            ripWindow.Controls.Add(tabActivity);
            ripWindow.Controls.Add(tabAbout);
            ripWindow.Controls.Add(statusCookies);
            ripWindow.Controls.Add(btnRecent);
            ripWindow.Controls.Add(btnSettings);
            ripWindow.Controls.Add(pnlContent);
            ripWindow.Dock = DockStyle.Fill;
            ripWindow.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            ripWindow.ForeColor = Color.FromArgb(242, 242, 245);
            ripWindow.IconImage = Properties.Resources.iconripify;
            ripWindow.Location = new Point(0, 0);
            ripWindow.Name = "ripWindow";
            ripWindow.NavDividerX = 156;
            ripWindow.ShowChromeDivider = true;
            ripWindow.ShowCloseButton = true;
            ripWindow.ShowMinimizeButton = true;
            ripWindow.Size = new Size(820, 560);
            ripWindow.SmartBounds = true;
            ripWindow.TabIndex = 0;
            ripWindow.Text = "RIPIFY";
            ripWindow.VersionText = "v2.0";
            // 
            // tabQueue
            // 
            tabQueue.BackColor = Color.FromArgb(18, 18, 22);
            tabQueue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            tabQueue.LinkedPanel = pnlQueue;
            tabQueue.Location = new Point(164, 2);
            tabQueue.Name = "tabQueue";
            tabQueue.Selected = false;
            tabQueue.Size = new Size(62, 45);
            tabQueue.TabIndex = 0;
            tabQueue.Text = "Queue";
            // 
            // pnlQueue
            // 
            pnlQueue.BackColor = Color.FromArgb(10, 10, 12);
            pnlQueue.Controls.Add(lblEmptyQueue);
            pnlQueue.Controls.Add(trackList);
            pnlQueue.Controls.Add(pnlQueueHeader);
            pnlQueue.Controls.Add(pnlUrlBar);
            pnlQueue.Controls.Add(pnlMiniPlayer);
            pnlQueue.Controls.Add(pnlTransport);
            pnlQueue.AllowDrop = true;
            pnlQueue.Dock = DockStyle.Fill;
            pnlQueue.Location = new Point(0, 0);
            pnlQueue.Name = "pnlQueue";
            pnlQueue.Size = new Size(818, 511);
            pnlQueue.TabIndex = 0;
            pnlQueue.DragDrop += Queue_DragDrop;
            pnlQueue.DragEnter += Queue_DragEnter;
            // 
            // lblEmptyQueue
            // 
            lblEmptyQueue.AllowDrop = true;
            lblEmptyQueue.BackColor = Color.Transparent;
            lblEmptyQueue.Cursor = Cursors.Hand;
            lblEmptyQueue.Font = new Font("Segoe UI", 9.5F);
            lblEmptyQueue.ForeColor = Color.FromArgb(94, 94, 108);
            lblEmptyQueue.Location = new Point(160, 200);
            lblEmptyQueue.Name = "lblEmptyQueue";
            lblEmptyQueue.Size = new Size(498, 60);
            lblEmptyQueue.TabIndex = 3;
            lblEmptyQueue.Text = "No tracks loaded.\r\nPaste a Spotify/YouTube URL or type a song/artist name above and hit Fetch.";
            lblEmptyQueue.TextAlign = ContentAlignment.MiddleCenter;
            lblEmptyQueue.Click += lblEmptyQueue_Click;
            lblEmptyQueue.DragDrop += Queue_DragDrop;
            lblEmptyQueue.DragEnter += Queue_DragEnter;
            // 
            // trackList
            // 
            trackList.AllowDrop = true;
            trackList.BackColor = Color.FromArgb(10, 10, 12);
            trackList.BorderStyle = BorderStyle.None;
            trackList.ContextMenuStrip = cmsQueueTrack;
            trackList.DrawMode = DrawMode.OwnerDrawFixed;
            trackList.Font = new Font("Segoe UI", 9.25F);
            trackList.ForeColor = Color.FromArgb(242, 242, 245);
            trackList.IntegralHeight = false;
            trackList.ItemHeight = 32;
            trackList.Location = new Point(0, 94);
            trackList.Name = "trackList";
            trackList.SelectionMode = SelectionMode.MultiExtended;
            trackList.Size = new Size(818, 279);
            trackList.TabIndex = 2;
            trackList.SelectedIndexChanged += trackList_SelectedIndexChanged;
            trackList.DoubleClick += trackList_DoubleClick;
            trackList.DragDrop += Queue_DragDrop;
            trackList.DragEnter += Queue_DragEnter;
            trackList.MouseDown += trackList_MouseDown;
            // 
            // cmsQueueTrack
            // 
            cmsQueueTrack.BackColor = Color.FromArgb(18, 18, 22);
            cmsQueueTrack.Font = new Font("Segoe UI", 8.75F);
            cmsQueueTrack.ForeColor = Color.FromArgb(242, 242, 245);
            cmsQueueTrack.Items.AddRange(new ToolStripItem[] { miQueueListen, miQueueEdit, miQueuePickMatch, miQueuePreview, miQueueCopy, miQueueSendToStudio, miQueueSep, miQueueRemove });
            cmsQueueTrack.MaxDisplayChars = 56;
            cmsQueueTrack.Name = "cmsQueueTrack";
            cmsQueueTrack.ShowImageMargin = false;
            cmsQueueTrack.Size = new Size(216, 164);
            cmsQueueTrack.Opening += cmsQueueTrack_Opening;
            // 
            // miQueueListen
            // 
            miQueueListen.Name = "miQueueListen";
            miQueueListen.Size = new Size(203, 22);
            miQueueListen.Text = "▶ Preview Track";
            miQueueListen.Click += miQueueListen_Click;
            // 
            // miQueueEdit
            // 
            miQueueEdit.Name = "miQueueEdit";
            miQueueEdit.Size = new Size(203, 22);
            miQueueEdit.Text = "Edit Track Info...";
            miQueueEdit.Click += miQueueEdit_Click;
            // 
            // miQueuePickMatch
            // 
            miQueuePickMatch.Enabled = false;
            miQueuePickMatch.Name = "miQueuePickMatch";
            miQueuePickMatch.Size = new Size(215, 22);
            miQueuePickMatch.Text = "Pick YouTube Match...";
            miQueuePickMatch.Click += miQueuePickMatch_Click;
            // 
            // miQueuePreview
            // 
            miQueuePreview.Name = "miQueuePreview";
            miQueuePreview.Size = new Size(203, 22);
            miQueuePreview.Text = "Open / Search on YouTube ↗";
            miQueuePreview.Click += miQueuePreview_Click;
            // 
            // miQueueCopy
            // 
            miQueueCopy.Name = "miQueueCopy";
            miQueueCopy.Size = new Size(203, 22);
            miQueueCopy.Text = "Copy Track Name";
            miQueueCopy.Click += miQueueCopy_Click;
            // 
            // miQueueSendToStudio
            // 
            miQueueSendToStudio.Enabled = false;
            miQueueSendToStudio.Name = "miQueueSendToStudio";
            miQueueSendToStudio.Size = new Size(203, 22);
            miQueueSendToStudio.Text = "Send to Studio";
            miQueueSendToStudio.Click += miQueueSendToStudio_Click;
            // 
            // miQueueSep
            // 
            miQueueSep.Name = "miQueueSep";
            miQueueSep.Size = new Size(200, 6);
            // 
            // miQueueRemove
            // 
            miQueueRemove.Name = "miQueueRemove";
            miQueueRemove.Size = new Size(203, 22);
            miQueueRemove.Text = "Remove Selected";
            miQueueRemove.Click += miQueueRemove_Click;
            // 
            // pnlQueueHeader
            // 
            pnlQueueHeader.BackColor = Color.FromArgb(14, 14, 18);
            pnlQueueHeader.Controls.Add(lblColNum);
            pnlQueueHeader.Controls.Add(lblColTrack);
            pnlQueueHeader.Controls.Add(txtQueueFilter);
            pnlQueueHeader.Controls.Add(btnSelectAll);
            pnlQueueHeader.Controls.Add(btnSelectNone);
            pnlQueueHeader.Controls.Add(btnClearQueue);
            pnlQueueHeader.Controls.Add(lineQueueHdr);
            pnlQueueHeader.Location = new Point(0, 56);
            pnlQueueHeader.Name = "pnlQueueHeader";
            pnlQueueHeader.Size = new Size(818, 38);
            pnlQueueHeader.TabIndex = 1;
            // 
            // lblColNum
            // 
            lblColNum.BackColor = Color.FromArgb(14, 14, 18);
            lblColNum.Font = new Font("Consolas", 8F, FontStyle.Bold);
            lblColNum.ForeColor = Color.FromArgb(94, 94, 108);
            lblColNum.Location = new Point(12, 0);
            lblColNum.Name = "lblColNum";
            lblColNum.Size = new Size(32, 37);
            lblColNum.TabIndex = 0;
            lblColNum.Text = "#";
            lblColNum.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblColTrack
            // 
            lblColTrack.BackColor = Color.FromArgb(14, 14, 18);
            lblColTrack.Font = new Font("Segoe UI", 7.75F, FontStyle.Bold);
            lblColTrack.ForeColor = Color.FromArgb(94, 94, 108);
            lblColTrack.Location = new Point(60, 0);
            lblColTrack.Name = "lblColTrack";
            lblColTrack.Size = new Size(216, 37);
            lblColTrack.TabIndex = 1;
            lblColTrack.Text = "TRACK";
            lblColTrack.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtQueueFilter
            // 
            txtQueueFilter.BackColor = Color.Transparent;
            txtQueueFilter.Font = new Font("Segoe UI", 8.5F);
            txtQueueFilter.Location = new Point(282, 3);
            txtQueueFilter.MaxLength = 160;
            txtQueueFilter.Name = "txtQueueFilter";
            txtQueueFilter.PlaceholderText = "Filter loaded tracks...";
            txtQueueFilter.ReadOnly = false;
            txtQueueFilter.Size = new Size(324, 32);
            txtQueueFilter.TabIndex = 2;
            txtQueueFilter.TextChanged += txtQueueFilter_TextChanged;
            // 
            // btnSelectAll
            // 
            btnSelectAll.BackColor = Color.Transparent;
            btnSelectAll.ButtonStyle = RipButtonStyle.Ghost;
            btnSelectAll.CornerRadius = 4;
            btnSelectAll.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnSelectAll.ForeColor = Color.FromArgb(148, 148, 163);
            btnSelectAll.Location = new Point(616, 7);
            btnSelectAll.Name = "btnSelectAll";
            btnSelectAll.Size = new Size(68, 24);
            btnSelectAll.TabIndex = 3;
            btnSelectAll.Text = "Select All";
            btnSelectAll.Click += btnSelectAll_Click;
            // 
            // btnSelectNone
            // 
            btnSelectNone.BackColor = Color.Transparent;
            btnSelectNone.ButtonStyle = RipButtonStyle.Ghost;
            btnSelectNone.CornerRadius = 4;
            btnSelectNone.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnSelectNone.ForeColor = Color.FromArgb(148, 148, 163);
            btnSelectNone.Location = new Point(688, 7);
            btnSelectNone.Name = "btnSelectNone";
            btnSelectNone.Size = new Size(52, 24);
            btnSelectNone.TabIndex = 4;
            btnSelectNone.Text = "None";
            btnSelectNone.Click += btnSelectNone_Click;
            // 
            // btnClearQueue
            // 
            btnClearQueue.BackColor = Color.Transparent;
            btnClearQueue.ButtonStyle = RipButtonStyle.Ghost;
            btnClearQueue.CornerRadius = 4;
            btnClearQueue.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnClearQueue.ForeColor = Color.FromArgb(148, 148, 163);
            btnClearQueue.Location = new Point(744, 7);
            btnClearQueue.Name = "btnClearQueue";
            btnClearQueue.Size = new Size(58, 24);
            btnClearQueue.TabIndex = 5;
            btnClearQueue.Text = "Clear";
            btnClearQueue.Click += btnClearQueue_Click;
            // 
            // lineQueueHdr
            // 
            lineQueueHdr.BackColor = Color.FromArgb(38, 38, 46);
            lineQueueHdr.Location = new Point(0, 37);
            lineQueueHdr.Name = "lineQueueHdr";
            lineQueueHdr.Size = new Size(818, 1);
            lineQueueHdr.TabIndex = 6;
            // 
            // pnlUrlBar
            // 
            pnlUrlBar.BackColor = Color.FromArgb(14, 14, 18);
            pnlUrlBar.Controls.Add(playListURL);
            pnlUrlBar.Controls.Add(btnSyncPlaylist);
            pnlUrlBar.Controls.Add(fetchBTN);
            pnlUrlBar.Controls.Add(lineUrl);
            pnlUrlBar.Location = new Point(0, 0);
            pnlUrlBar.Name = "pnlUrlBar";
            pnlUrlBar.Size = new Size(818, 56);
            pnlUrlBar.TabIndex = 0;
            // 
            // playListURL
            // 
            playListURL.BackColor = Color.Transparent;
            playListURL.Font = new Font("Segoe UI", 9.5F);
            playListURL.Location = new Point(16, 11);
            playListURL.MaxLength = 32767;
            playListURL.Name = "playListURL";
            playListURL.PlaceholderText = "Paste a Spotify/YouTube URL or type a song/artist to search YouTube...";
            playListURL.ReadOnly = false;
            playListURL.Size = new Size(564, 32);
            playListURL.TabIndex = 0;
            // 
            // btnSyncPlaylist
            // 
            btnSyncPlaylist.BackColor = Color.Transparent;
            btnSyncPlaylist.ButtonStyle = RipButtonStyle.Secondary;
            btnSyncPlaylist.CornerRadius = 5;
            btnSyncPlaylist.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnSyncPlaylist.ForeColor = Color.FromArgb(242, 242, 245);
            btnSyncPlaylist.Location = new Point(588, 11);
            btnSyncPlaylist.Name = "btnSyncPlaylist";
            btnSyncPlaylist.Size = new Size(114, 34);
            btnSyncPlaylist.TabIndex = 1;
            btnSyncPlaylist.Text = "Sync Playlist ▾";
            btnSyncPlaylist.Click += btnSyncPlaylist_Click;
            // 
            // fetchBTN
            // 
            fetchBTN.BackColor = Color.Transparent;
            fetchBTN.ButtonStyle = RipButtonStyle.Danger;
            fetchBTN.CornerRadius = 5;
            fetchBTN.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            fetchBTN.ForeColor = Color.White;
            fetchBTN.Location = new Point(710, 11);
            fetchBTN.Name = "fetchBTN";
            fetchBTN.Size = new Size(92, 34);
            fetchBTN.TabIndex = 1;
            fetchBTN.Text = "Fetch";
            fetchBTN.Click += fetchBTN_Click;
            // 
            // lineUrl
            // 
            lineUrl.BackColor = Color.FromArgb(38, 38, 46);
            lineUrl.Location = new Point(0, 55);
            lineUrl.Name = "lineUrl";
            lineUrl.Size = new Size(818, 1);
            lineUrl.TabIndex = 2;
            // 
            // pnlMiniPlayer
            // 
            pnlMiniPlayer.BackColor = Color.FromArgb(14, 14, 18);
            pnlMiniPlayer.Controls.Add(lineMiniTop);
            pnlMiniPlayer.Controls.Add(picPreviewCover);
            pnlMiniPlayer.Controls.Add(lblPreviewTitle);
            pnlMiniPlayer.Controls.Add(lblPreviewArtist);
            pnlMiniPlayer.Controls.Add(btnPreviewPlay);
            pnlMiniPlayer.Controls.Add(btnPreviewStop);
            pnlMiniPlayer.Controls.Add(miniWaveform);
            pnlMiniPlayer.Controls.Add(lblPreviewTime);
            pnlMiniPlayer.Controls.Add(lblPreviewVol);
            pnlMiniPlayer.Controls.Add(sldPreviewVolume);
            pnlMiniPlayer.Location = new Point(0, 373);
            pnlMiniPlayer.Name = "pnlMiniPlayer";
            pnlMiniPlayer.Size = new Size(818, 60);
            pnlMiniPlayer.TabIndex = 4;
            // 
            // lineMiniTop
            // 
            lineMiniTop.BackColor = Color.FromArgb(38, 38, 46);
            lineMiniTop.Location = new Point(0, 0);
            lineMiniTop.Name = "lineMiniTop";
            lineMiniTop.Size = new Size(818, 1);
            lineMiniTop.TabIndex = 0;
            // 
            // picPreviewCover
            // 
            picPreviewCover.BackColor = Color.FromArgb(18, 18, 22);
            picPreviewCover.BorderStyle = BorderStyle.FixedSingle;
            picPreviewCover.Location = new Point(14, 9);
            picPreviewCover.Name = "picPreviewCover";
            picPreviewCover.Size = new Size(44, 44);
            picPreviewCover.SizeMode = PictureBoxSizeMode.Zoom;
            picPreviewCover.TabIndex = 1;
            picPreviewCover.TabStop = false;
            // 
            // lblPreviewTitle
            // 
            lblPreviewTitle.AutoEllipsis = true;
            lblPreviewTitle.BackColor = Color.FromArgb(14, 14, 18);
            lblPreviewTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblPreviewTitle.ForeColor = Color.FromArgb(242, 242, 245);
            lblPreviewTitle.Location = new Point(66, 11);
            lblPreviewTitle.Name = "lblPreviewTitle";
            lblPreviewTitle.Size = new Size(186, 18);
            lblPreviewTitle.TabIndex = 2;
            lblPreviewTitle.Text = "Select a track to preview";
            lblPreviewTitle.UseMnemonic = false;
            // 
            // lblPreviewArtist
            // 
            lblPreviewArtist.AutoEllipsis = true;
            lblPreviewArtist.BackColor = Color.FromArgb(14, 14, 18);
            lblPreviewArtist.Font = new Font("Segoe UI", 7.75F);
            lblPreviewArtist.ForeColor = Color.FromArgb(148, 148, 163);
            lblPreviewArtist.Location = new Point(66, 31);
            lblPreviewArtist.Name = "lblPreviewArtist";
            lblPreviewArtist.Size = new Size(186, 16);
            lblPreviewArtist.TabIndex = 3;
            lblPreviewArtist.Text = "Click ▶ to listen before ripping";
            lblPreviewArtist.UseMnemonic = false;
            // 
            // btnPreviewPlay
            // 
            btnPreviewPlay.BackColor = Color.Transparent;
            btnPreviewPlay.ButtonStyle = RipButtonStyle.Primary;
            btnPreviewPlay.CornerRadius = 5;
            btnPreviewPlay.Enabled = false;
            btnPreviewPlay.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnPreviewPlay.ForeColor = Color.White;
            btnPreviewPlay.Location = new Point(258, 14);
            btnPreviewPlay.Name = "btnPreviewPlay";
            btnPreviewPlay.Size = new Size(34, 32);
            btnPreviewPlay.TabIndex = 4;
            btnPreviewPlay.Text = "▶";
            btnPreviewPlay.Click += btnPreviewPlay_Click;
            // 
            // btnPreviewStop
            // 
            btnPreviewStop.BackColor = Color.Transparent;
            btnPreviewStop.ButtonStyle = RipButtonStyle.Secondary;
            btnPreviewStop.CornerRadius = 5;
            btnPreviewStop.Enabled = false;
            btnPreviewStop.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            btnPreviewStop.ForeColor = Color.FromArgb(242, 242, 245);
            btnPreviewStop.Location = new Point(296, 14);
            btnPreviewStop.Name = "btnPreviewStop";
            btnPreviewStop.Size = new Size(32, 32);
            btnPreviewStop.TabIndex = 5;
            btnPreviewStop.Text = "■";
            btnPreviewStop.Click += btnPreviewStop_Click;
            // 
            // miniWaveform
            // 
            miniWaveform.BackColor = Color.FromArgb(14, 14, 18);
            miniWaveform.Location = new Point(336, 15);
            miniWaveform.Name = "miniWaveform";
            miniWaveform.Size = new Size(250, 30);
            miniWaveform.TabIndex = 6;
            miniWaveform.SeekRequested += miniWaveform_SeekRequested;
            // 
            // lblPreviewTime
            // 
            lblPreviewTime.BackColor = Color.FromArgb(14, 14, 18);
            lblPreviewTime.Font = new Font("Consolas", 7.75F, FontStyle.Bold);
            lblPreviewTime.ForeColor = Color.FromArgb(148, 148, 163);
            lblPreviewTime.Location = new Point(592, 14);
            lblPreviewTime.Name = "lblPreviewTime";
            lblPreviewTime.Size = new Size(108, 32);
            lblPreviewTime.TabIndex = 7;
            lblPreviewTime.Text = "00:00 / -00:00";
            lblPreviewTime.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPreviewVol
            // 
            lblPreviewVol.BackColor = Color.FromArgb(14, 14, 18);
            lblPreviewVol.Font = new Font("Segoe UI", 7F, FontStyle.Bold);
            lblPreviewVol.ForeColor = Color.FromArgb(94, 94, 108);
            lblPreviewVol.Location = new Point(704, 19);
            lblPreviewVol.Name = "lblPreviewVol";
            lblPreviewVol.Size = new Size(26, 22);
            lblPreviewVol.TabIndex = 8;
            lblPreviewVol.Text = "VOL";
            lblPreviewVol.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sldPreviewVolume
            // 
            sldPreviewVolume.BackColor = Color.Transparent;
            sldPreviewVolume.Location = new Point(732, 19);
            sldPreviewVolume.Maximum = 100;
            sldPreviewVolume.Minimum = 0;
            sldPreviewVolume.Name = "sldPreviewVolume";
            sldPreviewVolume.Size = new Size(72, 22);
            sldPreviewVolume.TabIndex = 9;
            sldPreviewVolume.Value = 85;
            sldPreviewVolume.ValueChanged += sldPreviewVolume_ValueChanged;
            // 
            // pnlTransport
            // 
            pnlTransport.BackColor = Color.FromArgb(18, 18, 22);
            pnlTransport.Controls.Add(lineTransportTop);
            pnlTransport.Controls.Add(progressLbl);
            pnlTransport.Controls.Add(progressBar1);
            pnlTransport.Controls.Add(lblTransportMeta);
            pnlTransport.Controls.Add(btnOpenOutput);
            pnlTransport.Controls.Add(cancelDownloads);
            pnlTransport.Controls.Add(downloadSelected);
            pnlTransport.Location = new Point(0, 433);
            pnlTransport.Name = "pnlTransport";
            pnlTransport.Size = new Size(818, 78);
            pnlTransport.TabIndex = 5;
            // 
            // lineTransportTop
            // 
            lineTransportTop.BackColor = Color.FromArgb(38, 38, 46);
            lineTransportTop.Location = new Point(0, 0);
            lineTransportTop.Name = "lineTransportTop";
            lineTransportTop.Size = new Size(818, 1);
            lineTransportTop.TabIndex = 0;
            // 
            // progressLbl
            // 
            progressLbl.AutoEllipsis = true;
            progressLbl.BackColor = Color.FromArgb(18, 18, 22);
            progressLbl.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            progressLbl.ForeColor = Color.FromArgb(242, 242, 245);
            progressLbl.Location = new Point(16, 10);
            progressLbl.Name = "progressLbl";
            progressLbl.Size = new Size(442, 18);
            progressLbl.TabIndex = 1;
            progressLbl.Text = "Ready";
            // 
            // progressBar1
            // 
            progressBar1.BackColor = Color.Transparent;
            progressBar1.Location = new Point(16, 33);
            progressBar1.Maximum = 100;
            progressBar1.Minimum = 0;
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(442, 10);
            progressBar1.TabIndex = 2;
            progressBar1.Value = 0;
            // 
            // lblTransportMeta
            // 
            lblTransportMeta.AutoEllipsis = true;
            lblTransportMeta.BackColor = Color.FromArgb(18, 18, 22);
            lblTransportMeta.Font = new Font("Segoe UI", 8F);
            lblTransportMeta.ForeColor = Color.FromArgb(148, 148, 163);
            lblTransportMeta.Location = new Point(16, 50);
            lblTransportMeta.Name = "lblTransportMeta";
            lblTransportMeta.Size = new Size(442, 17);
            lblTransportMeta.TabIndex = 3;
            lblTransportMeta.Text = "0 selected  •  0/0  •  0%  •  MP3 320k";
            // 
            // btnOpenOutput
            // 
            btnOpenOutput.BackColor = Color.Transparent;
            btnOpenOutput.ButtonStyle = RipButtonStyle.Secondary;
            btnOpenOutput.CornerRadius = 5;
            btnOpenOutput.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnOpenOutput.ForeColor = Color.FromArgb(242, 242, 245);
            btnOpenOutput.Location = new Point(472, 22);
            btnOpenOutput.Name = "btnOpenOutput";
            btnOpenOutput.Size = new Size(104, 34);
            btnOpenOutput.TabIndex = 4;
            btnOpenOutput.Text = "Open Folder";
            btnOpenOutput.Click += btnOpenOutput_Click;
            // 
            // cancelDownloads
            // 
            cancelDownloads.BackColor = Color.Transparent;
            cancelDownloads.ButtonStyle = RipButtonStyle.Danger;
            cancelDownloads.CornerRadius = 5;
            cancelDownloads.Enabled = false;
            cancelDownloads.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            cancelDownloads.ForeColor = Color.FromArgb(242, 242, 245);
            cancelDownloads.Location = new Point(584, 22);
            cancelDownloads.Name = "cancelDownloads";
            cancelDownloads.Size = new Size(80, 34);
            cancelDownloads.TabIndex = 5;
            cancelDownloads.Text = "Cancel";
            cancelDownloads.Click += cancelDownloads_Click;
            // 
            // downloadSelected
            // 
            downloadSelected.BackColor = Color.Transparent;
            downloadSelected.ButtonStyle = RipButtonStyle.Primary;
            downloadSelected.CornerRadius = 5;
            downloadSelected.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            downloadSelected.ForeColor = Color.White;
            downloadSelected.Location = new Point(672, 22);
            downloadSelected.Name = "downloadSelected";
            downloadSelected.Size = new Size(130, 34);
            downloadSelected.TabIndex = 6;
            downloadSelected.Text = "Rip Selected";
            downloadSelected.Click += downloadSelected_Click;
            // 
            // tabStudio
            // 
            tabStudio.BackColor = Color.FromArgb(18, 18, 22);
            tabStudio.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            tabStudio.LinkedPanel = pnlStudio;
            tabStudio.Location = new Point(228, 2);
            tabStudio.Name = "tabStudio";
            tabStudio.Selected = true;
            tabStudio.Size = new Size(62, 45);
            tabStudio.TabIndex = 1;
            tabStudio.Text = "Studio";
            // 
            // pnlStudio
            // 
            pnlStudio.AllowDrop = true;
            pnlStudio.BackColor = Color.FromArgb(10, 10, 12);
            pnlStudio.Controls.Add(pnlStudioTop);
            pnlStudio.Controls.Add(studioWaveform);
            pnlStudio.Controls.Add(lineStudioVert);
            pnlStudio.Controls.Add(lblStudioTagsHdr);
            pnlStudio.Controls.Add(picStudioCover);
            pnlStudio.Controls.Add(btnStudioCoverFile);
            pnlStudio.Controls.Add(btnStudioCoverClear);
            pnlStudio.Controls.Add(lblTagTitle);
            pnlStudio.Controls.Add(txtTagTitle);
            pnlStudio.Controls.Add(lblTagArtist);
            pnlStudio.Controls.Add(txtTagArtist);
            pnlStudio.Controls.Add(lblTagAlbum);
            pnlStudio.Controls.Add(txtTagAlbum);
            pnlStudio.Controls.Add(lblTagGenre);
            pnlStudio.Controls.Add(txtTagGenre);
            pnlStudio.Controls.Add(lblTagTrackNum);
            pnlStudio.Controls.Add(numTagTrack);
            pnlStudio.Controls.Add(btnStudioRenameFromTags);
            pnlStudio.Controls.Add(btnStudioSaveTags);
            pnlStudio.Controls.Add(lblTagStatus);
            pnlStudio.Controls.Add(lblStudioFxHdr);
            pnlStudio.Controls.Add(btnStudioPreviewFx);
            pnlStudio.Controls.Add(btnStudioClearFx);
            pnlStudio.Controls.Add(lblStudioOutFmt);
            pnlStudio.Controls.Add(cmbStudioFormat);
            pnlStudio.Controls.Add(lblStudioOutBitrate);
            pnlStudio.Controls.Add(cmbStudioBitrate);
            pnlStudio.Controls.Add(lblStudioFxPreset);
            pnlStudio.Controls.Add(cmbStudioFx);
            pnlStudio.Controls.Add(btnStudioManageFx);
            pnlStudio.Controls.Add(lblStudioFadeIn);
            pnlStudio.Controls.Add(numStudioFadeIn);
            pnlStudio.Controls.Add(lblStudioFadeOut);
            pnlStudio.Controls.Add(numStudioFadeOut);
            pnlStudio.Controls.Add(lblStudioNorm);
            pnlStudio.Controls.Add(lblStudioNormSub);
            pnlStudio.Controls.Add(tglStudioNormalize);
            pnlStudio.Controls.Add(lblStudioSilence);
            pnlStudio.Controls.Add(lblStudioSilenceSub);
            pnlStudio.Controls.Add(tglStudioSilence);
            pnlStudio.Controls.Add(lblStudioOverwrite);
            pnlStudio.Controls.Add(lblStudioOverwriteSub);
            pnlStudio.Controls.Add(tglStudioOverwrite);
            pnlStudio.Controls.Add(pnlStudioFooter);
            pnlStudio.Dock = DockStyle.Fill;
            pnlStudio.Location = new Point(0, 0);
            pnlStudio.Name = "pnlStudio";
            pnlStudio.Size = new Size(818, 511);
            pnlStudio.TabIndex = 1;
            pnlStudio.Visible = false;
            pnlStudio.DragDrop += Studio_DragDrop;
            pnlStudio.DragEnter += Studio_DragEnter;
            // 
            // pnlStudioTop
            // 
            pnlStudioTop.BackColor = Color.FromArgb(14, 14, 18);
            pnlStudioTop.Controls.Add(btnStudioOpen);
            pnlStudioTop.Controls.Add(btnStudioLoadLast);
            pnlStudioTop.Controls.Add(lblStudioFile);
            pnlStudioTop.Controls.Add(btnStudioPlay);
            pnlStudioTop.Controls.Add(btnStudioStop);
            pnlStudioTop.Controls.Add(btnStudioResetTrim);
            pnlStudioTop.Controls.Add(lblStudioVol);
            pnlStudioTop.Controls.Add(sldStudioVolume);
            pnlStudioTop.Controls.Add(lineStudioTop);
            pnlStudioTop.Location = new Point(0, 0);
            pnlStudioTop.Name = "pnlStudioTop";
            pnlStudioTop.Size = new Size(818, 48);
            pnlStudioTop.TabIndex = 0;
            // 
            // btnStudioOpen
            // 
            btnStudioOpen.BackColor = Color.Transparent;
            btnStudioOpen.ButtonStyle = RipButtonStyle.Danger;
            btnStudioOpen.CornerRadius = 5;
            btnStudioOpen.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnStudioOpen.ForeColor = Color.White;
            btnStudioOpen.Location = new Point(14, 9);
            btnStudioOpen.Name = "btnStudioOpen";
            btnStudioOpen.Size = new Size(94, 30);
            btnStudioOpen.TabIndex = 0;
            btnStudioOpen.Text = "Open Audio";
            btnStudioOpen.Click += btnStudioOpen_Click;
            // 
            // btnStudioLoadLast
            // 
            btnStudioLoadLast.BackColor = Color.Transparent;
            btnStudioLoadLast.ButtonStyle = RipButtonStyle.Secondary;
            btnStudioLoadLast.CornerRadius = 5;
            btnStudioLoadLast.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            btnStudioLoadLast.ForeColor = Color.FromArgb(242, 242, 245);
            btnStudioLoadLast.Location = new Point(114, 9);
            btnStudioLoadLast.Name = "btnStudioLoadLast";
            btnStudioLoadLast.Size = new Size(76, 30);
            btnStudioLoadLast.TabIndex = 1;
            btnStudioLoadLast.Text = "Last Rip";
            btnStudioLoadLast.Click += btnStudioLoadLast_Click;
            // 
            // lblStudioFile
            // 
            lblStudioFile.AutoEllipsis = true;
            lblStudioFile.BackColor = Color.FromArgb(14, 14, 18);
            lblStudioFile.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblStudioFile.ForeColor = Color.FromArgb(148, 148, 163);
            lblStudioFile.Location = new Point(198, 0);
            lblStudioFile.Name = "lblStudioFile";
            lblStudioFile.Size = new Size(264, 47);
            lblStudioFile.TabIndex = 2;
            lblStudioFile.Text = "No audio file loaded";
            lblStudioFile.TextAlign = ContentAlignment.MiddleLeft;
            lblStudioFile.UseMnemonic = false;
            // 
            // btnStudioPlay
            // 
            btnStudioPlay.BackColor = Color.Transparent;
            btnStudioPlay.ButtonStyle = RipButtonStyle.Secondary;
            btnStudioPlay.CornerRadius = 5;
            btnStudioPlay.Enabled = false;
            btnStudioPlay.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            btnStudioPlay.ForeColor = Color.FromArgb(242, 242, 245);
            btnStudioPlay.Location = new Point(468, 9);
            btnStudioPlay.Name = "btnStudioPlay";
            btnStudioPlay.Size = new Size(72, 30);
            btnStudioPlay.TabIndex = 3;
            btnStudioPlay.Text = "▶ Play";
            btnStudioPlay.Click += btnStudioPlay_Click;
            // 
            // btnStudioStop
            // 
            btnStudioStop.BackColor = Color.Transparent;
            btnStudioStop.ButtonStyle = RipButtonStyle.Secondary;
            btnStudioStop.CornerRadius = 5;
            btnStudioStop.Enabled = false;
            btnStudioStop.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            btnStudioStop.ForeColor = Color.FromArgb(242, 242, 245);
            btnStudioStop.Location = new Point(544, 9);
            btnStudioStop.Name = "btnStudioStop";
            btnStudioStop.Size = new Size(62, 30);
            btnStudioStop.TabIndex = 4;
            btnStudioStop.Text = "■ Stop";
            btnStudioStop.Click += btnStudioStop_Click;
            // 
            // btnStudioResetTrim
            // 
            btnStudioResetTrim.BackColor = Color.Transparent;
            btnStudioResetTrim.ButtonStyle = RipButtonStyle.Ghost;
            btnStudioResetTrim.CornerRadius = 5;
            btnStudioResetTrim.Enabled = false;
            btnStudioResetTrim.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnStudioResetTrim.ForeColor = Color.FromArgb(148, 148, 163);
            btnStudioResetTrim.Location = new Point(610, 9);
            btnStudioResetTrim.Name = "btnStudioResetTrim";
            btnStudioResetTrim.Size = new Size(76, 30);
            btnStudioResetTrim.TabIndex = 5;
            btnStudioResetTrim.Text = "Reset Trim";
            btnStudioResetTrim.Click += btnStudioResetTrim_Click;
            // 
            // lblStudioVol
            // 
            lblStudioVol.BackColor = Color.FromArgb(14, 14, 18);
            lblStudioVol.Font = new Font("Segoe UI", 7F, FontStyle.Bold);
            lblStudioVol.ForeColor = Color.FromArgb(94, 94, 108);
            lblStudioVol.Location = new Point(692, 13);
            lblStudioVol.Name = "lblStudioVol";
            lblStudioVol.Size = new Size(26, 22);
            lblStudioVol.TabIndex = 6;
            lblStudioVol.Text = "VOL";
            lblStudioVol.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sldStudioVolume
            // 
            sldStudioVolume.BackColor = Color.Transparent;
            sldStudioVolume.Location = new Point(722, 13);
            sldStudioVolume.Maximum = 100;
            sldStudioVolume.Minimum = 0;
            sldStudioVolume.Name = "sldStudioVolume";
            sldStudioVolume.Size = new Size(82, 22);
            sldStudioVolume.TabIndex = 7;
            sldStudioVolume.Value = 85;
            sldStudioVolume.ValueChanged += sldStudioVolume_ValueChanged;
            // 
            // lineStudioTop
            // 
            lineStudioTop.BackColor = Color.FromArgb(38, 38, 46);
            lineStudioTop.Location = new Point(0, 47);
            lineStudioTop.Name = "lineStudioTop";
            lineStudioTop.Size = new Size(818, 1);
            lineStudioTop.TabIndex = 8;
            // 
            // studioWaveform
            // 
            studioWaveform.AllowDrop = true;
            studioWaveform.BackColor = Color.FromArgb(10, 10, 12);
            studioWaveform.Location = new Point(0, 48);
            studioWaveform.Name = "studioWaveform";
            studioWaveform.Size = new Size(818, 114);
            studioWaveform.TabIndex = 1;
            studioWaveform.SeekRequested += studioWaveform_SeekRequested;
            studioWaveform.TrimRangeChanged += studioWaveform_TrimRangeChanged;
            studioWaveform.DragDrop += Studio_DragDrop;
            studioWaveform.DragEnter += Studio_DragEnter;
            // 
            // lineStudioVert
            // 
            lineStudioVert.BackColor = Color.FromArgb(38, 38, 46);
            lineStudioVert.Location = new Point(416, 162);
            lineStudioVert.Name = "lineStudioVert";
            lineStudioVert.Size = new Size(1, 290);
            lineStudioVert.TabIndex = 2;
            // 
            // lblStudioTagsHdr
            // 
            lblStudioTagsHdr.AutoSize = true;
            lblStudioTagsHdr.BackColor = Color.FromArgb(10, 10, 12);
            lblStudioTagsHdr.Font = new Font("Segoe UI", 7.75F, FontStyle.Bold);
            lblStudioTagsHdr.ForeColor = Color.FromArgb(148, 148, 163);
            lblStudioTagsHdr.Location = new Point(16, 172);
            lblStudioTagsHdr.Name = "lblStudioTagsHdr";
            lblStudioTagsHdr.Size = new Size(143, 13);
            lblStudioTagsHdr.TabIndex = 3;
            lblStudioTagsHdr.Text = "TAG & COVER ART EDITOR";
            lblStudioTagsHdr.UseMnemonic = false;
            // 
            // picStudioCover
            // 
            picStudioCover.BackColor = Color.FromArgb(18, 18, 22);
            picStudioCover.BorderStyle = BorderStyle.FixedSingle;
            picStudioCover.Location = new Point(16, 196);
            picStudioCover.Name = "picStudioCover";
            picStudioCover.Size = new Size(96, 96);
            picStudioCover.SizeMode = PictureBoxSizeMode.Zoom;
            picStudioCover.TabIndex = 4;
            picStudioCover.TabStop = false;
            // 
            // btnStudioCoverFile
            // 
            btnStudioCoverFile.BackColor = Color.Transparent;
            btnStudioCoverFile.ButtonStyle = RipButtonStyle.Secondary;
            btnStudioCoverFile.CornerRadius = 4;
            btnStudioCoverFile.Enabled = false;
            btnStudioCoverFile.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnStudioCoverFile.ForeColor = Color.FromArgb(242, 242, 245);
            btnStudioCoverFile.Location = new Point(16, 298);
            btnStudioCoverFile.Name = "btnStudioCoverFile";
            btnStudioCoverFile.Size = new Size(96, 26);
            btnStudioCoverFile.TabIndex = 5;
            btnStudioCoverFile.Text = "Change Art";
            btnStudioCoverFile.Click += btnStudioCoverFile_Click;
            // 
            // btnStudioCoverClear
            // 
            btnStudioCoverClear.BackColor = Color.Transparent;
            btnStudioCoverClear.ButtonStyle = RipButtonStyle.Ghost;
            btnStudioCoverClear.CornerRadius = 4;
            btnStudioCoverClear.Enabled = false;
            btnStudioCoverClear.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnStudioCoverClear.ForeColor = Color.FromArgb(148, 148, 163);
            btnStudioCoverClear.Location = new Point(16, 328);
            btnStudioCoverClear.Name = "btnStudioCoverClear";
            btnStudioCoverClear.Size = new Size(96, 24);
            btnStudioCoverClear.TabIndex = 6;
            btnStudioCoverClear.Text = "Clear Art";
            btnStudioCoverClear.Click += btnStudioCoverClear_Click;
            // 
            // lblTagTitle
            // 
            lblTagTitle.AutoSize = true;
            lblTagTitle.BackColor = Color.FromArgb(10, 10, 12);
            lblTagTitle.Font = new Font("Segoe UI", 7.25F, FontStyle.Bold);
            lblTagTitle.ForeColor = Color.FromArgb(94, 94, 108);
            lblTagTitle.Location = new Point(124, 194);
            lblTagTitle.Name = "lblTagTitle";
            lblTagTitle.Size = new Size(30, 12);
            lblTagTitle.TabIndex = 7;
            lblTagTitle.Text = "TITLE";
            // 
            // txtTagTitle
            // 
            txtTagTitle.BackColor = Color.Transparent;
            txtTagTitle.Font = new Font("Segoe UI", 9F);
            txtTagTitle.Location = new Point(124, 208);
            txtTagTitle.MaxLength = 300;
            txtTagTitle.Name = "txtTagTitle";
            txtTagTitle.PlaceholderText = "Song title";
            txtTagTitle.ReadOnly = false;
            txtTagTitle.Size = new Size(276, 32);
            txtTagTitle.TabIndex = 8;
            // 
            // lblTagArtist
            // 
            lblTagArtist.AutoSize = true;
            lblTagArtist.BackColor = Color.FromArgb(10, 10, 12);
            lblTagArtist.Font = new Font("Segoe UI", 7.25F, FontStyle.Bold);
            lblTagArtist.ForeColor = Color.FromArgb(94, 94, 108);
            lblTagArtist.Location = new Point(124, 246);
            lblTagArtist.Name = "lblTagArtist";
            lblTagArtist.Size = new Size(40, 12);
            lblTagArtist.TabIndex = 9;
            lblTagArtist.Text = "ARTIST";
            // 
            // txtTagArtist
            // 
            txtTagArtist.BackColor = Color.Transparent;
            txtTagArtist.Font = new Font("Segoe UI", 9F);
            txtTagArtist.Location = new Point(124, 260);
            txtTagArtist.MaxLength = 300;
            txtTagArtist.Name = "txtTagArtist";
            txtTagArtist.PlaceholderText = "Artist";
            txtTagArtist.ReadOnly = false;
            txtTagArtist.Size = new Size(276, 32);
            txtTagArtist.TabIndex = 10;
            // 
            // lblTagAlbum
            // 
            lblTagAlbum.AutoSize = true;
            lblTagAlbum.BackColor = Color.FromArgb(10, 10, 12);
            lblTagAlbum.Font = new Font("Segoe UI", 7.25F, FontStyle.Bold);
            lblTagAlbum.ForeColor = Color.FromArgb(94, 94, 108);
            lblTagAlbum.Location = new Point(124, 298);
            lblTagAlbum.Name = "lblTagAlbum";
            lblTagAlbum.Size = new Size(40, 12);
            lblTagAlbum.TabIndex = 11;
            lblTagAlbum.Text = "ALBUM";
            // 
            // txtTagAlbum
            // 
            txtTagAlbum.BackColor = Color.Transparent;
            txtTagAlbum.Font = new Font("Segoe UI", 9F);
            txtTagAlbum.Location = new Point(124, 312);
            txtTagAlbum.MaxLength = 300;
            txtTagAlbum.Name = "txtTagAlbum";
            txtTagAlbum.PlaceholderText = "Album";
            txtTagAlbum.ReadOnly = false;
            txtTagAlbum.Size = new Size(276, 32);
            txtTagAlbum.TabIndex = 12;
            // 
            // lblTagGenre
            // 
            lblTagGenre.AutoSize = true;
            lblTagGenre.BackColor = Color.FromArgb(10, 10, 12);
            lblTagGenre.Font = new Font("Segoe UI", 7.25F, FontStyle.Bold);
            lblTagGenre.ForeColor = Color.FromArgb(94, 94, 108);
            lblTagGenre.Location = new Point(16, 356);
            lblTagGenre.Name = "lblTagGenre";
            lblTagGenre.Size = new Size(37, 12);
            lblTagGenre.TabIndex = 13;
            lblTagGenre.Text = "GENRE";
            // 
            // txtTagGenre
            // 
            txtTagGenre.BackColor = Color.Transparent;
            txtTagGenre.Font = new Font("Segoe UI", 9F);
            txtTagGenre.Location = new Point(16, 370);
            txtTagGenre.MaxLength = 120;
            txtTagGenre.Name = "txtTagGenre";
            txtTagGenre.PlaceholderText = "Genre";
            txtTagGenre.ReadOnly = false;
            txtTagGenre.Size = new Size(192, 32);
            txtTagGenre.TabIndex = 14;
            // 
            // lblTagTrackNum
            // 
            lblTagTrackNum.AutoSize = true;
            lblTagTrackNum.BackColor = Color.FromArgb(10, 10, 12);
            lblTagTrackNum.Font = new Font("Segoe UI", 7.25F, FontStyle.Bold);
            lblTagTrackNum.ForeColor = Color.FromArgb(94, 94, 108);
            lblTagTrackNum.Location = new Point(218, 356);
            lblTagTrackNum.Name = "lblTagTrackNum";
            lblTagTrackNum.Size = new Size(46, 12);
            lblTagTrackNum.TabIndex = 15;
            lblTagTrackNum.Text = "TRACK #";
            // 
            // numTagTrack
            // 
            numTagTrack.BackColor = Color.Transparent;
            numTagTrack.Font = new Font("Consolas", 9F, FontStyle.Bold);
            numTagTrack.Location = new Point(218, 370);
            numTagTrack.Maximum = new decimal(new int[] { 999, 0, 0, 0 });
            numTagTrack.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            numTagTrack.Name = "numTagTrack";
            numTagTrack.Size = new Size(88, 32);
            numTagTrack.TabIndex = 16;
            numTagTrack.Value = new decimal(new int[] { 0, 0, 0, 0 });
            // 
            // btnStudioRenameFromTags
            // 
            btnStudioRenameFromTags.BackColor = Color.Transparent;
            btnStudioRenameFromTags.ButtonStyle = RipButtonStyle.Secondary;
            btnStudioRenameFromTags.CornerRadius = 5;
            btnStudioRenameFromTags.Enabled = false;
            btnStudioRenameFromTags.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnStudioRenameFromTags.ForeColor = Color.FromArgb(242, 242, 245);
            btnStudioRenameFromTags.Location = new Point(314, 370);
            btnStudioRenameFromTags.Name = "btnStudioRenameFromTags";
            btnStudioRenameFromTags.Size = new Size(86, 32);
            btnStudioRenameFromTags.TabIndex = 17;
            btnStudioRenameFromTags.Text = "Rename File";
            btnStudioRenameFromTags.Click += btnStudioRenameFromTags_Click;
            // 
            // btnStudioSaveTags
            // 
            btnStudioSaveTags.BackColor = Color.Transparent;
            btnStudioSaveTags.ButtonStyle = RipButtonStyle.Danger;
            btnStudioSaveTags.CornerRadius = 5;
            btnStudioSaveTags.Enabled = false;
            btnStudioSaveTags.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnStudioSaveTags.ForeColor = Color.White;
            btnStudioSaveTags.Location = new Point(16, 412);
            btnStudioSaveTags.Name = "btnStudioSaveTags";
            btnStudioSaveTags.Size = new Size(134, 30);
            btnStudioSaveTags.TabIndex = 18;
            btnStudioSaveTags.Text = "Save Tags to File";
            btnStudioSaveTags.Click += btnStudioSaveTags_Click;
            // 
            // lblTagStatus
            // 
            lblTagStatus.AutoEllipsis = true;
            lblTagStatus.BackColor = Color.FromArgb(10, 10, 12);
            lblTagStatus.Font = new Font("Segoe UI", 8F);
            lblTagStatus.ForeColor = Color.FromArgb(148, 148, 163);
            lblTagStatus.Location = new Point(160, 412);
            lblTagStatus.Name = "lblTagStatus";
            lblTagStatus.Size = new Size(240, 30);
            lblTagStatus.TabIndex = 19;
            lblTagStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblStudioFxHdr
            // 
            lblStudioFxHdr.AutoSize = true;
            lblStudioFxHdr.BackColor = Color.FromArgb(10, 10, 12);
            lblStudioFxHdr.Font = new Font("Segoe UI", 7.75F, FontStyle.Bold);
            lblStudioFxHdr.ForeColor = Color.FromArgb(148, 148, 163);
            lblStudioFxHdr.Location = new Point(433, 172);
            lblStudioFxHdr.Name = "lblStudioFxHdr";
            lblStudioFxHdr.Size = new Size(161, 13);
            lblStudioFxHdr.TabIndex = 20;
            lblStudioFxHdr.Text = "FFMPEG EXPORT & AUDIO FX";
            lblStudioFxHdr.UseMnemonic = false;
            // 
            // btnStudioPreviewFx
            // 
            btnStudioPreviewFx.BackColor = Color.Transparent;
            btnStudioPreviewFx.ButtonStyle = RipButtonStyle.Primary;
            btnStudioPreviewFx.CornerRadius = 4;
            btnStudioPreviewFx.Enabled = false;
            btnStudioPreviewFx.Font = new Font("Segoe UI", 7.75F, FontStyle.Bold);
            btnStudioPreviewFx.ForeColor = Color.White;
            btnStudioPreviewFx.Location = new Point(606, 166);
            btnStudioPreviewFx.Name = "btnStudioPreviewFx";
            btnStudioPreviewFx.Size = new Size(94, 24);
            btnStudioPreviewFx.TabIndex = 21;
            btnStudioPreviewFx.Text = "Apply Filters";
            btnStudioPreviewFx.Click += btnStudioPreviewFx_Click;
            // 
            // btnStudioClearFx
            // 
            btnStudioClearFx.BackColor = Color.Transparent;
            btnStudioClearFx.ButtonStyle = RipButtonStyle.Ghost;
            btnStudioClearFx.CornerRadius = 4;
            btnStudioClearFx.Enabled = false;
            btnStudioClearFx.Font = new Font("Segoe UI", 7.75F, FontStyle.Bold);
            btnStudioClearFx.ForeColor = Color.FromArgb(148, 148, 163);
            btnStudioClearFx.Location = new Point(704, 166);
            btnStudioClearFx.Name = "btnStudioClearFx";
            btnStudioClearFx.Size = new Size(98, 24);
            btnStudioClearFx.TabIndex = 22;
            btnStudioClearFx.Text = "Remove Filters";
            btnStudioClearFx.Click += btnStudioClearFx_Click;
            // 
            // lblStudioOutFmt
            // 
            lblStudioOutFmt.AutoSize = true;
            lblStudioOutFmt.BackColor = Color.FromArgb(10, 10, 12);
            lblStudioOutFmt.Font = new Font("Segoe UI", 7.25F, FontStyle.Bold);
            lblStudioOutFmt.ForeColor = Color.FromArgb(94, 94, 108);
            lblStudioOutFmt.Location = new Point(433, 194);
            lblStudioOutFmt.Name = "lblStudioOutFmt";
            lblStudioOutFmt.Size = new Size(90, 12);
            lblStudioOutFmt.TabIndex = 21;
            lblStudioOutFmt.Text = "OUTPUT FORMAT";
            // 
            // cmbStudioFormat
            // 
            cmbStudioFormat.BackColor = Color.FromArgb(26, 26, 32);
            cmbStudioFormat.DrawMode = DrawMode.OwnerDrawFixed;
            cmbStudioFormat.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStudioFormat.Font = new Font("Segoe UI", 9F);
            cmbStudioFormat.ForeColor = Color.FromArgb(242, 242, 245);
            cmbStudioFormat.FormattingEnabled = true;
            cmbStudioFormat.ItemHeight = 24;
            cmbStudioFormat.Items.AddRange(new object[] { "MP3", "M4A (AAC)", "FLAC (Lossless)", "WAV (Lossless)", "OPUS" });
            cmbStudioFormat.Location = new Point(433, 208);
            cmbStudioFormat.Name = "cmbStudioFormat";
            cmbStudioFormat.Size = new Size(180, 30);
            cmbStudioFormat.TabIndex = 22;
            cmbStudioFormat.SelectedIndexChanged += cmbStudioFormat_SelectedIndexChanged;
            // 
            // lblStudioOutBitrate
            // 
            lblStudioOutBitrate.AutoSize = true;
            lblStudioOutBitrate.BackColor = Color.FromArgb(10, 10, 12);
            lblStudioOutBitrate.Font = new Font("Segoe UI", 7.25F, FontStyle.Bold);
            lblStudioOutBitrate.ForeColor = Color.FromArgb(94, 94, 108);
            lblStudioOutBitrate.Location = new Point(623, 194);
            lblStudioOutBitrate.Name = "lblStudioOutBitrate";
            lblStudioOutBitrate.Size = new Size(44, 12);
            lblStudioOutBitrate.TabIndex = 23;
            lblStudioOutBitrate.Text = "BITRATE";
            // 
            // cmbStudioBitrate
            // 
            cmbStudioBitrate.BackColor = Color.FromArgb(26, 26, 32);
            cmbStudioBitrate.DrawMode = DrawMode.OwnerDrawFixed;
            cmbStudioBitrate.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStudioBitrate.Font = new Font("Segoe UI", 9F);
            cmbStudioBitrate.ForeColor = Color.FromArgb(242, 242, 245);
            cmbStudioBitrate.FormattingEnabled = true;
            cmbStudioBitrate.ItemHeight = 24;
            cmbStudioBitrate.Items.AddRange(new object[] { "320 kbps", "256 kbps", "192 kbps", "128 kbps" });
            cmbStudioBitrate.Location = new Point(623, 208);
            cmbStudioBitrate.Name = "cmbStudioBitrate";
            cmbStudioBitrate.Size = new Size(179, 30);
            cmbStudioBitrate.TabIndex = 24;
            // 
            // lblStudioFxPreset
            // 
            lblStudioFxPreset.AutoSize = true;
            lblStudioFxPreset.BackColor = Color.FromArgb(10, 10, 12);
            lblStudioFxPreset.Font = new Font("Segoe UI", 7.25F, FontStyle.Bold);
            lblStudioFxPreset.ForeColor = Color.FromArgb(94, 94, 108);
            lblStudioFxPreset.Location = new Point(433, 246);
            lblStudioFxPreset.Name = "lblStudioFxPreset";
            lblStudioFxPreset.Size = new Size(90, 12);
            lblStudioFxPreset.TabIndex = 25;
            lblStudioFxPreset.Text = "AUDIO FX PRESET";
            // 
            // cmbStudioFx
            // 
            cmbStudioFx.BackColor = Color.FromArgb(26, 26, 32);
            cmbStudioFx.DrawMode = DrawMode.OwnerDrawFixed;
            cmbStudioFx.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStudioFx.Font = new Font("Segoe UI", 9F);
            cmbStudioFx.ForeColor = Color.FromArgb(242, 242, 245);
            cmbStudioFx.FormattingEnabled = true;
            cmbStudioFx.ItemHeight = 24;
            cmbStudioFx.Items.AddRange(new object[] { "None", "Bass Boost", "Vocal Clarity", "Slowed + Reverb", "Nightcore", "Warm Vinyl" });
            cmbStudioFx.Location = new Point(433, 260);
            cmbStudioFx.MaxDropDownItems = 12;
            cmbStudioFx.Name = "cmbStudioFx";
            cmbStudioFx.Size = new Size(134, 30);
            cmbStudioFx.TabIndex = 26;
            cmbStudioFx.SelectedIndexChanged += cmbStudioFx_SelectedIndexChanged;
            // 
            // btnStudioManageFx
            // 
            btnStudioManageFx.BackColor = Color.Transparent;
            btnStudioManageFx.ButtonStyle = RipButtonStyle.Secondary;
            btnStudioManageFx.CornerRadius = 4;
            btnStudioManageFx.Font = new Font("Segoe UI", 7.75F, FontStyle.Bold);
            btnStudioManageFx.ForeColor = Color.FromArgb(242, 242, 245);
            btnStudioManageFx.Location = new Point(571, 260);
            btnStudioManageFx.Name = "btnStudioManageFx";
            btnStudioManageFx.Size = new Size(42, 30);
            btnStudioManageFx.TabIndex = 26;
            btnStudioManageFx.Text = "FX...";
            btnStudioManageFx.Click += btnStudioManageFx_Click;
            // 
            // lblStudioFadeIn
            // 
            lblStudioFadeIn.AutoSize = true;
            lblStudioFadeIn.BackColor = Color.FromArgb(10, 10, 12);
            lblStudioFadeIn.Font = new Font("Segoe UI", 7.25F, FontStyle.Bold);
            lblStudioFadeIn.ForeColor = Color.FromArgb(94, 94, 108);
            lblStudioFadeIn.Location = new Point(623, 246);
            lblStudioFadeIn.Name = "lblStudioFadeIn";
            lblStudioFadeIn.Size = new Size(57, 12);
            lblStudioFadeIn.TabIndex = 27;
            lblStudioFadeIn.Text = "FADE IN (s)";
            // 
            // numStudioFadeIn
            // 
            numStudioFadeIn.BackColor = Color.Transparent;
            numStudioFadeIn.Font = new Font("Consolas", 9F, FontStyle.Bold);
            numStudioFadeIn.Location = new Point(623, 260);
            numStudioFadeIn.Maximum = new decimal(new int[] { 15, 0, 0, 0 });
            numStudioFadeIn.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            numStudioFadeIn.Name = "numStudioFadeIn";
            numStudioFadeIn.Size = new Size(84, 30);
            numStudioFadeIn.TabIndex = 28;
            numStudioFadeIn.Value = new decimal(new int[] { 0, 0, 0, 0 });
            // 
            // lblStudioFadeOut
            // 
            lblStudioFadeOut.AutoSize = true;
            lblStudioFadeOut.BackColor = Color.FromArgb(10, 10, 12);
            lblStudioFadeOut.Font = new Font("Segoe UI", 7.25F, FontStyle.Bold);
            lblStudioFadeOut.ForeColor = Color.FromArgb(94, 94, 108);
            lblStudioFadeOut.Location = new Point(718, 246);
            lblStudioFadeOut.Name = "lblStudioFadeOut";
            lblStudioFadeOut.Size = new Size(67, 12);
            lblStudioFadeOut.TabIndex = 29;
            lblStudioFadeOut.Text = "FADE OUT (s)";
            // 
            // numStudioFadeOut
            // 
            numStudioFadeOut.BackColor = Color.Transparent;
            numStudioFadeOut.Font = new Font("Consolas", 9F, FontStyle.Bold);
            numStudioFadeOut.Location = new Point(718, 260);
            numStudioFadeOut.Maximum = new decimal(new int[] { 15, 0, 0, 0 });
            numStudioFadeOut.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            numStudioFadeOut.Name = "numStudioFadeOut";
            numStudioFadeOut.Size = new Size(84, 30);
            numStudioFadeOut.TabIndex = 30;
            numStudioFadeOut.Value = new decimal(new int[] { 0, 0, 0, 0 });
            // 
            // lblStudioNorm
            // 
            lblStudioNorm.AutoSize = true;
            lblStudioNorm.BackColor = Color.FromArgb(10, 10, 12);
            lblStudioNorm.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblStudioNorm.ForeColor = Color.FromArgb(242, 242, 245);
            lblStudioNorm.Location = new Point(433, 306);
            lblStudioNorm.Name = "lblStudioNorm";
            lblStudioNorm.Size = new Size(179, 15);
            lblStudioNorm.TabIndex = 31;
            lblStudioNorm.Text = "Normalize Loudness (-14 LUFS)";
            // 
            // lblStudioNormSub
            // 
            lblStudioNormSub.AutoSize = true;
            lblStudioNormSub.BackColor = Color.FromArgb(10, 10, 12);
            lblStudioNormSub.Font = new Font("Segoe UI", 7.75F);
            lblStudioNormSub.ForeColor = Color.FromArgb(94, 94, 108);
            lblStudioNormSub.Location = new Point(433, 323);
            lblStudioNormSub.Name = "lblStudioNormSub";
            lblStudioNormSub.Size = new Size(196, 13);
            lblStudioNormSub.TabIndex = 32;
            lblStudioNormSub.Text = "Spotify / YouTube loudness equalizer";
            // 
            // tglStudioNormalize
            // 
            tglStudioNormalize.BackColor = Color.Transparent;
            tglStudioNormalize.Checked = false;
            tglStudioNormalize.Location = new Point(760, 312);
            tglStudioNormalize.Name = "tglStudioNormalize";
            tglStudioNormalize.Size = new Size(42, 22);
            tglStudioNormalize.TabIndex = 33;
            // 
            // lblStudioSilence
            // 
            lblStudioSilence.AutoSize = true;
            lblStudioSilence.BackColor = Color.FromArgb(10, 10, 12);
            lblStudioSilence.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblStudioSilence.ForeColor = Color.FromArgb(242, 242, 245);
            lblStudioSilence.Location = new Point(433, 352);
            lblStudioSilence.Name = "lblStudioSilence";
            lblStudioSilence.Size = new Size(139, 15);
            lblStudioSilence.TabIndex = 34;
            lblStudioSilence.Text = "Auto-Trim Dead Silence";
            // 
            // lblStudioSilenceSub
            // 
            lblStudioSilenceSub.AutoSize = true;
            lblStudioSilenceSub.BackColor = Color.FromArgb(10, 10, 12);
            lblStudioSilenceSub.Font = new Font("Segoe UI", 7.75F);
            lblStudioSilenceSub.ForeColor = Color.FromArgb(94, 94, 108);
            lblStudioSilenceSub.Location = new Point(433, 369);
            lblStudioSilenceSub.Name = "lblStudioSilenceSub";
            lblStudioSilenceSub.Size = new Size(211, 13);
            lblStudioSilenceSub.TabIndex = 35;
            lblStudioSilenceSub.Text = "Remove quiet intros and trailing silence";
            // 
            // tglStudioSilence
            // 
            tglStudioSilence.BackColor = Color.Transparent;
            tglStudioSilence.Checked = false;
            tglStudioSilence.Location = new Point(760, 358);
            tglStudioSilence.Name = "tglStudioSilence";
            tglStudioSilence.Size = new Size(42, 22);
            tglStudioSilence.TabIndex = 36;
            // 
            // lblStudioOverwrite
            // 
            lblStudioOverwrite.AutoSize = true;
            lblStudioOverwrite.BackColor = Color.FromArgb(10, 10, 12);
            lblStudioOverwrite.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblStudioOverwrite.ForeColor = Color.FromArgb(242, 242, 245);
            lblStudioOverwrite.Location = new Point(433, 398);
            lblStudioOverwrite.Name = "lblStudioOverwrite";
            lblStudioOverwrite.Size = new Size(133, 15);
            lblStudioOverwrite.TabIndex = 37;
            lblStudioOverwrite.Text = "Overwrite Original File";
            // 
            // lblStudioOverwriteSub
            // 
            lblStudioOverwriteSub.AutoSize = true;
            lblStudioOverwriteSub.BackColor = Color.FromArgb(10, 10, 12);
            lblStudioOverwriteSub.Font = new Font("Segoe UI", 7.75F);
            lblStudioOverwriteSub.ForeColor = Color.FromArgb(94, 94, 108);
            lblStudioOverwriteSub.Location = new Point(433, 415);
            lblStudioOverwriteSub.Name = "lblStudioOverwriteSub";
            lblStudioOverwriteSub.Size = new Size(213, 13);
            lblStudioOverwriteSub.TabIndex = 38;
            lblStudioOverwriteSub.Text = "Off saves a new copy with _studio suffix";
            // 
            // tglStudioOverwrite
            // 
            tglStudioOverwrite.BackColor = Color.Transparent;
            tglStudioOverwrite.Checked = false;
            tglStudioOverwrite.Location = new Point(760, 404);
            tglStudioOverwrite.Name = "tglStudioOverwrite";
            tglStudioOverwrite.Size = new Size(42, 22);
            tglStudioOverwrite.TabIndex = 39;
            // 
            // pnlStudioFooter
            // 
            pnlStudioFooter.BackColor = Color.FromArgb(18, 18, 22);
            pnlStudioFooter.Controls.Add(lineStudioFooter);
            pnlStudioFooter.Controls.Add(lblStudioStatus);
            pnlStudioFooter.Controls.Add(prgStudio);
            pnlStudioFooter.Controls.Add(btnStudioBatchRun);
            pnlStudioFooter.Controls.Add(btnStudioExport);
            pnlStudioFooter.Location = new Point(0, 452);
            pnlStudioFooter.Name = "pnlStudioFooter";
            pnlStudioFooter.Size = new Size(818, 59);
            pnlStudioFooter.TabIndex = 40;
            // 
            // lineStudioFooter
            // 
            lineStudioFooter.BackColor = Color.FromArgb(38, 38, 46);
            lineStudioFooter.Location = new Point(0, 0);
            lineStudioFooter.Name = "lineStudioFooter";
            lineStudioFooter.Size = new Size(818, 1);
            lineStudioFooter.TabIndex = 0;
            // 
            // lblStudioStatus
            // 
            lblStudioStatus.AutoEllipsis = true;
            lblStudioStatus.BackColor = Color.FromArgb(18, 18, 22);
            lblStudioStatus.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblStudioStatus.ForeColor = Color.FromArgb(242, 242, 245);
            lblStudioStatus.Location = new Point(16, 12);
            lblStudioStatus.Name = "lblStudioStatus";
            lblStudioStatus.Size = new Size(480, 18);
            lblStudioStatus.TabIndex = 1;
            lblStudioStatus.Text = "Studio ready | Space: Play/Pause, I/O: Set Trim, Left/Right: Seek 1s";
            // 
            // prgStudio
            // 
            prgStudio.BackColor = Color.Transparent;
            prgStudio.Location = new Point(16, 36);
            prgStudio.Maximum = 100;
            prgStudio.Minimum = 0;
            prgStudio.Name = "prgStudio";
            prgStudio.Size = new Size(480, 9);
            prgStudio.TabIndex = 2;
            prgStudio.Value = 0;
            // 
            // btnStudioBatchRun
            // 
            btnStudioBatchRun.BackColor = Color.Transparent;
            btnStudioBatchRun.ButtonStyle = RipButtonStyle.Secondary;
            btnStudioBatchRun.CornerRadius = 5;
            btnStudioBatchRun.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnStudioBatchRun.ForeColor = Color.FromArgb(242, 242, 245);
            btnStudioBatchRun.Location = new Point(512, 13);
            btnStudioBatchRun.Name = "btnStudioBatchRun";
            btnStudioBatchRun.Size = new Size(134, 34);
            btnStudioBatchRun.TabIndex = 3;
            btnStudioBatchRun.Text = "Batch Files...";
            btnStudioBatchRun.Click += btnStudioBatchRun_Click;
            // 
            // btnStudioExport
            // 
            btnStudioExport.BackColor = Color.Transparent;
            btnStudioExport.ButtonStyle = RipButtonStyle.Danger;
            btnStudioExport.CornerRadius = 5;
            btnStudioExport.Enabled = false;
            btnStudioExport.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnStudioExport.ForeColor = Color.White;
            btnStudioExport.Location = new Point(654, 13);
            btnStudioExport.Name = "btnStudioExport";
            btnStudioExport.Size = new Size(148, 34);
            btnStudioExport.TabIndex = 4;
            btnStudioExport.Text = "Apply & Export";
            btnStudioExport.Click += btnStudioExport_Click;
            // 
            // tabActivity
            // 
            tabActivity.BackColor = Color.FromArgb(18, 18, 22);
            tabActivity.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            tabActivity.LinkedPanel = pnlActivity;
            tabActivity.Location = new Point(292, 2);
            tabActivity.Name = "tabActivity";
            tabActivity.Selected = false;
            tabActivity.Size = new Size(68, 45);
            tabActivity.TabIndex = 2;
            tabActivity.Text = "Session";
            // 
            // pnlActivity
            // 
            pnlActivity.BackColor = Color.FromArgb(10, 10, 12);
            pnlActivity.Controls.Add(pnlActivityHdr);
            pnlActivity.Controls.Add(consoleLog);
            pnlActivity.Controls.Add(pnlActivityDiv);
            pnlActivity.Controls.Add(pnlToolsHdr);
            pnlActivity.Controls.Add(rowOpenDownloads);
            pnlActivity.Controls.Add(rowCookiesHelper);
            pnlActivity.Controls.Add(rowSpotifyLogin);
            pnlActivity.Controls.Add(rowLikedSongs);
            pnlActivity.Controls.Add(rowSettings);
            pnlActivity.Controls.Add(rowOpenLogFile);
            pnlActivity.Controls.Add(rowOpenLogFolder);
            pnlActivity.Controls.Add(rowOpenAppFolder);
            pnlActivity.Controls.Add(rowReloadConfig);
            pnlActivity.Controls.Add(rowUpdateYtDlp);
            pnlActivity.Dock = DockStyle.Fill;
            pnlActivity.Location = new Point(0, 0);
            pnlActivity.Name = "pnlActivity";
            pnlActivity.Size = new Size(818, 511);
            pnlActivity.TabIndex = 2;
            pnlActivity.Visible = false;
            // 
            // pnlActivityHdr
            // 
            pnlActivityHdr.BackColor = Color.FromArgb(14, 14, 18);
            pnlActivityHdr.Controls.Add(lblActivityHdr);
            pnlActivityHdr.Controls.Add(btnCopyLog);
            pnlActivityHdr.Controls.Add(btnClearLog);
            pnlActivityHdr.Controls.Add(lineActivityHdr);
            pnlActivityHdr.Location = new Point(0, 0);
            pnlActivityHdr.Name = "pnlActivityHdr";
            pnlActivityHdr.Size = new Size(540, 36);
            pnlActivityHdr.TabIndex = 0;
            // 
            // lblActivityHdr
            // 
            lblActivityHdr.BackColor = Color.FromArgb(14, 14, 18);
            lblActivityHdr.Font = new Font("Segoe UI", 7.75F, FontStyle.Bold);
            lblActivityHdr.ForeColor = Color.FromArgb(148, 148, 163);
            lblActivityHdr.Location = new Point(16, 0);
            lblActivityHdr.Name = "lblActivityHdr";
            lblActivityHdr.Size = new Size(260, 35);
            lblActivityHdr.TabIndex = 0;
            lblActivityHdr.Text = "SESSION ACTIVITY";
            lblActivityHdr.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnCopyLog
            // 
            btnCopyLog.BackColor = Color.Transparent;
            btnCopyLog.ButtonStyle = RipButtonStyle.Ghost;
            btnCopyLog.CornerRadius = 4;
            btnCopyLog.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnCopyLog.ForeColor = Color.FromArgb(148, 148, 163);
            btnCopyLog.Location = new Point(422, 6);
            btnCopyLog.Name = "btnCopyLog";
            btnCopyLog.Size = new Size(52, 23);
            btnCopyLog.TabIndex = 1;
            btnCopyLog.Text = "Copy";
            btnCopyLog.Click += btnCopyLog_Click;
            // 
            // btnClearLog
            // 
            btnClearLog.BackColor = Color.Transparent;
            btnClearLog.ButtonStyle = RipButtonStyle.Ghost;
            btnClearLog.CornerRadius = 4;
            btnClearLog.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnClearLog.ForeColor = Color.FromArgb(148, 148, 163);
            btnClearLog.Location = new Point(478, 6);
            btnClearLog.Name = "btnClearLog";
            btnClearLog.Size = new Size(52, 23);
            btnClearLog.TabIndex = 2;
            btnClearLog.Text = "Clear";
            btnClearLog.Click += btnClearLog_Click;
            // 
            // lineActivityHdr
            // 
            lineActivityHdr.BackColor = Color.FromArgb(38, 38, 46);
            lineActivityHdr.Location = new Point(0, 35);
            lineActivityHdr.Name = "lineActivityHdr";
            lineActivityHdr.Size = new Size(540, 1);
            lineActivityHdr.TabIndex = 3;
            // 
            // consoleLog
            // 
            consoleLog.BackColor = Color.FromArgb(10, 10, 12);
            consoleLog.Font = new Font("Consolas", 8.5F);
            consoleLog.ForeColor = Color.FromArgb(242, 242, 245);
            consoleLog.Location = new Point(0, 36);
            consoleLog.Name = "consoleLog";
            consoleLog.Size = new Size(540, 475);
            consoleLog.TabIndex = 1;
            // 
            // pnlActivityDiv
            // 
            pnlActivityDiv.BackColor = Color.FromArgb(38, 38, 46);
            pnlActivityDiv.Location = new Point(540, 0);
            pnlActivityDiv.Name = "pnlActivityDiv";
            pnlActivityDiv.Size = new Size(1, 511);
            pnlActivityDiv.TabIndex = 2;
            // 
            // pnlToolsHdr
            // 
            pnlToolsHdr.BackColor = Color.FromArgb(14, 14, 18);
            pnlToolsHdr.Controls.Add(lblToolsHdr);
            pnlToolsHdr.Controls.Add(lineToolsHdr);
            pnlToolsHdr.Location = new Point(541, 0);
            pnlToolsHdr.Name = "pnlToolsHdr";
            pnlToolsHdr.Size = new Size(277, 36);
            pnlToolsHdr.TabIndex = 3;
            // 
            // lblToolsHdr
            // 
            lblToolsHdr.BackColor = Color.FromArgb(14, 14, 18);
            lblToolsHdr.Font = new Font("Segoe UI", 7.75F, FontStyle.Bold);
            lblToolsHdr.ForeColor = Color.FromArgb(148, 148, 163);
            lblToolsHdr.Location = new Point(16, 0);
            lblToolsHdr.Name = "lblToolsHdr";
            lblToolsHdr.Size = new Size(240, 35);
            lblToolsHdr.TabIndex = 0;
            lblToolsHdr.Text = "UTILITIES & LOGS";
            lblToolsHdr.TextAlign = ContentAlignment.MiddleLeft;
            lblToolsHdr.UseMnemonic = false;
            // 
            // lineToolsHdr
            // 
            lineToolsHdr.BackColor = Color.FromArgb(38, 38, 46);
            lineToolsHdr.Location = new Point(0, 35);
            lineToolsHdr.Name = "lineToolsHdr";
            lineToolsHdr.Size = new Size(277, 1);
            lineToolsHdr.TabIndex = 1;
            // 
            // rowOpenDownloads
            // 
            rowOpenDownloads.BackColor = Color.FromArgb(10, 10, 12);
            rowOpenDownloads.Location = new Point(541, 36);
            rowOpenDownloads.Name = "rowOpenDownloads";
            rowOpenDownloads.Size = new Size(277, 47);
            rowOpenDownloads.Subtitle = "Jump to your saved audio tracks";
            rowOpenDownloads.TabIndex = 4;
            rowOpenDownloads.Title = "Open Downloads Folder";
            rowOpenDownloads.TrailingText = "→";
            rowOpenDownloads.Url = "";
            rowOpenDownloads.Click += btnOpenOutput_Click;
            // 
            // rowCookiesHelper
            // 
            rowCookiesHelper.BackColor = Color.FromArgb(10, 10, 12);
            rowCookiesHelper.Location = new Point(541, 83);
            rowCookiesHelper.Name = "rowCookiesHelper";
            rowCookiesHelper.Size = new Size(277, 47);
            rowCookiesHelper.Subtitle = "Sign in to YouTube or manage cookies";
            rowCookiesHelper.TabIndex = 5;
            rowCookiesHelper.Title = "YouTube Cookies";
            rowCookiesHelper.TrailingText = "→";
            rowCookiesHelper.Url = "";
            rowCookiesHelper.Click += statusCookies_Click;
            // 
            // rowSpotifyLogin
            // 
            rowSpotifyLogin.BackColor = Color.FromArgb(10, 10, 12);
            rowSpotifyLogin.Location = new Point(541, 130);
            rowSpotifyLogin.Name = "rowSpotifyLogin";
            rowSpotifyLogin.Size = new Size(277, 47);
            rowSpotifyLogin.Subtitle = "Sign in for private playlists & Liked Songs";
            rowSpotifyLogin.TabIndex = 6;
            rowSpotifyLogin.Title = "Spotify Account (Optional)";
            rowSpotifyLogin.TrailingText = "→";
            rowSpotifyLogin.Url = "";
            rowSpotifyLogin.Click += rowSpotifyLogin_Click;
            // 
            // rowLikedSongs
            // 
            rowLikedSongs.BackColor = Color.FromArgb(10, 10, 12);
            rowLikedSongs.Location = new Point(541, 177);
            rowLikedSongs.Name = "rowLikedSongs";
            rowLikedSongs.Size = new Size(277, 47);
            rowLikedSongs.Subtitle = "Load your Spotify Liked Songs";
            rowLikedSongs.TabIndex = 7;
            rowLikedSongs.Title = "Fetch Liked Songs";
            rowLikedSongs.TrailingText = "→";
            rowLikedSongs.Url = "";
            rowLikedSongs.Click += rowLikedSongs_Click;
            // 
            // rowSettings
            // 
            rowSettings.BackColor = Color.FromArgb(10, 10, 12);
            rowSettings.Location = new Point(541, 224);
            rowSettings.Name = "rowSettings";
            rowSettings.Size = new Size(277, 47);
            rowSettings.Subtitle = "Format, bitrate, cookies & post-processing";
            rowSettings.TabIndex = 6;
            rowSettings.Title = "Downloader Settings";
            rowSettings.TrailingText = "→";
            rowSettings.Url = "";
            rowSettings.Click += btnSettings_Click;
            // 
            // rowOpenLogFile
            // 
            rowOpenLogFile.BackColor = Color.FromArgb(10, 10, 12);
            rowOpenLogFile.Location = new Point(541, 271);
            rowOpenLogFile.Name = "rowOpenLogFile";
            rowOpenLogFile.Size = new Size(277, 47);
            rowOpenLogFile.Subtitle = "View download & yt-dlp error logs";
            rowOpenLogFile.TabIndex = 7;
            rowOpenLogFile.Title = "Open Log File";
            rowOpenLogFile.TrailingText = "→";
            rowOpenLogFile.Url = "";
            rowOpenLogFile.Click += rowOpenLogFile_Click;
            // 
            // rowOpenLogFolder
            // 
            rowOpenLogFolder.BackColor = Color.FromArgb(10, 10, 12);
            rowOpenLogFolder.Location = new Point(541, 318);
            rowOpenLogFolder.Name = "rowOpenLogFolder";
            rowOpenLogFolder.Size = new Size(277, 47);
            rowOpenLogFolder.Subtitle = "Browse Ripify logs directory";
            rowOpenLogFolder.TabIndex = 8;
            rowOpenLogFolder.Title = "Open Logs Folder";
            rowOpenLogFolder.TrailingText = "→";
            rowOpenLogFolder.Url = "";
            rowOpenLogFolder.Click += rowOpenLogFolder_Click;
            // 
            // rowOpenAppFolder
            // 
            rowOpenAppFolder.BackColor = Color.FromArgb(10, 10, 12);
            rowOpenAppFolder.Location = new Point(541, 365);
            rowOpenAppFolder.Name = "rowOpenAppFolder";
            rowOpenAppFolder.Size = new Size(277, 47);
            rowOpenAppFolder.Subtitle = "yt-dlp.exe, ffmpeg.exe & cookies.txt";
            rowOpenAppFolder.TabIndex = 9;
            rowOpenAppFolder.Title = "Open App Directory";
            rowOpenAppFolder.TrailingText = "→";
            rowOpenAppFolder.Url = "";
            rowOpenAppFolder.Click += rowOpenAppFolder_Click;
            // 
            // rowReloadConfig
            // 
            rowReloadConfig.BackColor = Color.FromArgb(10, 10, 12);
            rowReloadConfig.Location = new Point(541, 412);
            rowReloadConfig.Name = "rowReloadConfig";
            rowReloadConfig.Size = new Size(277, 47);
            rowReloadConfig.Subtitle = "Re-read settings.json & cookies status";
            rowReloadConfig.TabIndex = 10;
            rowReloadConfig.Title = "Reload Config";
            rowReloadConfig.TrailingText = "↻";
            rowReloadConfig.Url = "";
            rowReloadConfig.Click += rowReloadConfig_Click;
            // 
            // rowUpdateYtDlp
            // 
            rowUpdateYtDlp.BackColor = Color.FromArgb(10, 10, 12);
            rowUpdateYtDlp.Location = new Point(541, 459);
            rowUpdateYtDlp.Name = "rowUpdateYtDlp";
            rowUpdateYtDlp.Size = new Size(277, 47);
            rowUpdateYtDlp.Subtitle = "Update yt-dlp & clear player cache";
            rowUpdateYtDlp.TabIndex = 11;
            rowUpdateYtDlp.Title = "Update yt-dlp Engine";
            rowUpdateYtDlp.TrailingText = "↓";
            rowUpdateYtDlp.Url = "";
            rowUpdateYtDlp.Click += rowUpdateYtDlp_Click;
            // 
            // tabAbout
            // 
            tabAbout.BackColor = Color.FromArgb(18, 18, 22);
            tabAbout.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            tabAbout.LinkedPanel = pnlAbout;
            tabAbout.Location = new Point(362, 2);
            tabAbout.Name = "tabAbout";
            tabAbout.Selected = false;
            tabAbout.Size = new Size(60, 45);
            tabAbout.TabIndex = 3;
            tabAbout.Text = "About";
            // 
            // pnlAbout
            // 
            pnlAbout.BackColor = Color.FromArgb(10, 10, 12);
            pnlAbout.Controls.Add(panel2);
            pnlAbout.Controls.Add(panel1);
            pnlAbout.Controls.Add(btnBMAC);
            pnlAbout.Controls.Add(btnRipifyGitHub);
            pnlAbout.Controls.Add(picAboutLogo);
            pnlAbout.Controls.Add(lblAboutTitle);
            pnlAbout.Controls.Add(lblAboutTagline);
            pnlAbout.Controls.Add(lblAboutDesc);
            pnlAbout.Controls.Add(lineAboutHoriz);
            pnlAbout.Controls.Add(lblAboutEngine);
            pnlAbout.Controls.Add(linkYtDlp);
            pnlAbout.Controls.Add(lineAboutVert);
            pnlAbout.Controls.Add(linkOvercapped);
            pnlAbout.Controls.Add(linkDonate);
            pnlAbout.Controls.Add(linkDiscord);
            pnlAbout.Dock = DockStyle.Fill;
            pnlAbout.Location = new Point(0, 0);
            pnlAbout.Name = "pnlAbout";
            pnlAbout.Size = new Size(818, 511);
            pnlAbout.TabIndex = 3;
            pnlAbout.Visible = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(38, 38, 46);
            panel2.Location = new Point(32, 108);
            panel2.Name = "panel2";
            panel2.Size = new Size(418, 1);
            panel2.TabIndex = 5;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(38, 38, 46);
            panel1.Location = new Point(32, 345);
            panel1.Name = "panel1";
            panel1.Size = new Size(418, 1);
            panel1.TabIndex = 5;
            // 
            // btnBMAC
            // 
            btnBMAC.BackColor = Color.Transparent;
            btnBMAC.ButtonStyle = RipButtonStyle.Danger;
            btnBMAC.CornerRadius = 5;
            btnBMAC.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnBMAC.ForeColor = Color.FromArgb(242, 242, 245);
            btnBMAC.Location = new Point(207, 362);
            btnBMAC.Name = "btnBMAC";
            btnBMAC.Size = new Size(243, 40);
            btnBMAC.TabIndex = 15;
            btnBMAC.Text = "Donate To Support (Buy me a Coffee)";
            btnBMAC.Click += btnBMAC_Click;
            // 
            // btnRipifyGitHub
            // 
            btnRipifyGitHub.BackColor = Color.Transparent;
            btnRipifyGitHub.ButtonStyle = RipButtonStyle.Primary;
            btnRipifyGitHub.CornerRadius = 5;
            btnRipifyGitHub.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnRipifyGitHub.ForeColor = Color.FromArgb(242, 242, 245);
            btnRipifyGitHub.Location = new Point(32, 362);
            btnRipifyGitHub.Name = "btnRipifyGitHub";
            btnRipifyGitHub.Size = new Size(169, 40);
            btnRipifyGitHub.TabIndex = 14;
            btnRipifyGitHub.Text = "RIPIFY Source (GitHub)";
            btnRipifyGitHub.Click += btnRipifyGitHub_Click;
            // 
            // picAboutLogo
            // 
            picAboutLogo.BackColor = Color.FromArgb(10, 10, 12);
            picAboutLogo.Image = Properties.Resources.iconripify;
            picAboutLogo.Location = new Point(32, 36);
            picAboutLogo.Name = "picAboutLogo";
            picAboutLogo.Size = new Size(68, 68);
            picAboutLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picAboutLogo.TabIndex = 0;
            picAboutLogo.TabStop = false;
            // 
            // lblAboutTitle
            // 
            lblAboutTitle.AutoSize = true;
            lblAboutTitle.BackColor = Color.FromArgb(10, 10, 12);
            lblAboutTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblAboutTitle.ForeColor = Color.FromArgb(242, 242, 245);
            lblAboutTitle.Location = new Point(114, 40);
            lblAboutTitle.Name = "lblAboutTitle";
            lblAboutTitle.Size = new Size(88, 32);
            lblAboutTitle.TabIndex = 1;
            lblAboutTitle.Text = "RIPIFY";
            // 
            // lblAboutTagline
            // 
            lblAboutTagline.AutoSize = true;
            lblAboutTagline.BackColor = Color.FromArgb(10, 10, 12);
            lblAboutTagline.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAboutTagline.ForeColor = Color.FromArgb(229, 36, 43);
            lblAboutTagline.Location = new Point(116, 74);
            lblAboutTagline.Name = "lblAboutTagline";
            lblAboutTagline.Size = new Size(257, 15);
            lblAboutTagline.TabIndex = 2;
            lblAboutTagline.Text = "Spotify/YouTube Downloader & Audio Studio";
            lblAboutTagline.UseMnemonic = false;
            // 
            // lblAboutDesc
            // 
            lblAboutDesc.BackColor = Color.FromArgb(10, 10, 12);
            lblAboutDesc.Font = new Font("Segoe UI", 9.5F);
            lblAboutDesc.ForeColor = Color.FromArgb(148, 148, 163);
            lblAboutDesc.Location = new Point(32, 124);
            lblAboutDesc.Name = "lblAboutDesc";
            lblAboutDesc.Size = new Size(418, 76);
            lblAboutDesc.TabIndex = 3;
            lblAboutDesc.Text = resources.GetString("lblAboutDesc.Text");
            lblAboutDesc.UseMnemonic = false;
            // 
            // lineAboutHoriz
            // 
            lineAboutHoriz.BackColor = Color.FromArgb(38, 38, 46);
            lineAboutHoriz.Location = new Point(32, 214);
            lineAboutHoriz.Name = "lineAboutHoriz";
            lineAboutHoriz.Size = new Size(418, 1);
            lineAboutHoriz.TabIndex = 4;
            // 
            // lblAboutEngine
            // 
            lblAboutEngine.BackColor = Color.FromArgb(10, 10, 12);
            lblAboutEngine.Font = new Font("Segoe UI", 9.25F);
            lblAboutEngine.ForeColor = Color.FromArgb(148, 148, 163);
            lblAboutEngine.Location = new Point(32, 225);
            lblAboutEngine.Name = "lblAboutEngine";
            lblAboutEngine.Size = new Size(418, 113);
            lblAboutEngine.TabIndex = 5;
            lblAboutEngine.Text = resources.GetString("lblAboutEngine.Text");
            // 
            // linkYtDlp
            // 
            linkYtDlp.BackColor = Color.FromArgb(10, 10, 12);
            linkYtDlp.Location = new Point(483, 191);
            linkYtDlp.Name = "linkYtDlp";
            linkYtDlp.Size = new Size(335, 62);
            linkYtDlp.Subtitle = "Open-source audio & video extraction engine";
            linkYtDlp.TabIndex = 13;
            linkYtDlp.Title = "yt-dlp on GitHub";
            linkYtDlp.TrailingText = "↗";
            linkYtDlp.Url = "https://github.com/yt-dlp/yt-dlp";
            // 
            // lineAboutVert
            // 
            lineAboutVert.BackColor = Color.FromArgb(38, 38, 46);
            lineAboutVert.Location = new Point(482, 0);
            lineAboutVert.Name = "lineAboutVert";
            lineAboutVert.Size = new Size(1, 511);
            lineAboutVert.TabIndex = 7;
            // 
            // linkOvercapped
            // 
            linkOvercapped.BackColor = Color.FromArgb(10, 10, 12);
            linkOvercapped.Location = new Point(483, 5);
            linkOvercapped.Name = "linkOvercapped";
            linkOvercapped.Size = new Size(335, 62);
            linkOvercapped.Subtitle = "Free open-source PC & game optimizer";
            linkOvercapped.TabIndex = 10;
            linkOvercapped.Title = "Overcapped Optimizer";
            linkOvercapped.TrailingText = "↗";
            linkOvercapped.Url = "https://overcapped.us/";
            // 
            // linkDonate
            // 
            linkDonate.BackColor = Color.FromArgb(10, 10, 12);
            linkDonate.Location = new Point(483, 67);
            linkDonate.Name = "linkDonate";
            linkDonate.Size = new Size(335, 62);
            linkDonate.Subtitle = "Support free development on Buy Me a Coffee";
            linkDonate.TabIndex = 11;
            linkDonate.Title = "Support Development";
            linkDonate.TrailingText = "↗";
            linkDonate.Url = "https://buymeacoffee.com/rustforgedev";
            // 
            // linkDiscord
            // 
            linkDiscord.BackColor = Color.FromArgb(10, 10, 12);
            linkDiscord.Location = new Point(483, 129);
            linkDiscord.Name = "linkDiscord";
            linkDiscord.Size = new Size(335, 62);
            linkDiscord.Subtitle = "Community support & updates";
            linkDiscord.TabIndex = 12;
            linkDiscord.Title = "Discord Server";
            linkDiscord.TrailingText = "↗";
            linkDiscord.Url = "https://discord.gg/agSNnGXamJ";
            // 
            // statusCookies
            // 
            statusCookies.BackColor = Color.FromArgb(18, 18, 22);
            statusCookies.DotColor = Color.FromArgb(34, 197, 94);
            statusCookies.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            statusCookies.Location = new Point(468, 10);
            statusCookies.Name = "statusCookies";
            statusCookies.Size = new Size(104, 28);
            statusCookies.TabIndex = 4;
            statusCookies.Text = "Cookies OK";
            statusCookies.Click += statusCookies_Click;
            // 
            // btnRecent
            // 
            btnRecent.BackColor = Color.Transparent;
            btnRecent.ButtonStyle = RipButtonStyle.Ghost;
            btnRecent.CornerRadius = 5;
            btnRecent.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnRecent.ForeColor = Color.FromArgb(242, 242, 245);
            btnRecent.Location = new Point(576, 10);
            btnRecent.Name = "btnRecent";
            btnRecent.Size = new Size(76, 28);
            btnRecent.TabIndex = 5;
            btnRecent.Text = "Recent ▾";
            btnRecent.Click += btnRecent_Click;
            // 
            // btnSettings
            // 
            btnSettings.BackColor = Color.Transparent;
            btnSettings.ButtonStyle = RipButtonStyle.Ghost;
            btnSettings.CornerRadius = 5;
            btnSettings.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnSettings.ForeColor = Color.FromArgb(242, 242, 245);
            btnSettings.Location = new Point(656, 10);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(66, 28);
            btnSettings.TabIndex = 6;
            btnSettings.Text = "Settings";
            btnSettings.Click += btnSettings_Click;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(10, 10, 12);
            pnlContent.Controls.Add(pnlAbout);
            pnlContent.Controls.Add(pnlQueue);
            pnlContent.Controls.Add(pnlStudio);
            pnlContent.Controls.Add(pnlActivity);
            pnlContent.Location = new Point(1, 48);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(818, 511);
            pnlContent.TabIndex = 7;
            // 
            // cmsRecentLinks
            // 
            cmsRecentLinks.BackColor = Color.FromArgb(18, 18, 22);
            cmsRecentLinks.Font = new Font("Segoe UI", 8.75F);
            cmsRecentLinks.ForeColor = Color.FromArgb(242, 242, 245);
            cmsRecentLinks.MaxDisplayChars = 56;
            cmsRecentLinks.Name = "cmsRecentLinks";
            cmsRecentLinks.ShowImageMargin = false;
            cmsRecentLinks.Size = new Size(36, 4);
            // 
            // cmsSyncPlaylists
            // 
            cmsSyncPlaylists.BackColor = Color.FromArgb(18, 18, 22);
            cmsSyncPlaylists.Font = new Font("Segoe UI", 8.75F);
            cmsSyncPlaylists.ForeColor = Color.FromArgb(242, 242, 245);
            cmsSyncPlaylists.MaxDisplayChars = 48;
            cmsSyncPlaylists.Name = "cmsSyncPlaylists";
            cmsSyncPlaylists.ShowImageMargin = false;
            cmsSyncPlaylists.Size = new Size(36, 4);
            // 
            // ofdStudioAudio
            // 
            ofdStudioAudio.Filter = "Audio Files|*.mp3;*.m4a;*.flac;*.wav;*.opus;*.ogg;*.aac|All Files|*.*";
            ofdStudioAudio.Title = "Open Audio File in Ripify Studio";
            // 
            // ofdStudioCover
            // 
            ofdStudioCover.Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp;*.webp|All Files|*.*";
            ofdStudioCover.Title = "Select Album Cover Image";
            // 
            // ofdStudioBatch
            // 
            ofdStudioBatch.Filter = "Audio Files|*.mp3;*.m4a;*.flac;*.wav;*.opus;*.ogg;*.aac|All Files|*.*";
            ofdStudioBatch.Multiselect = true;
            ofdStudioBatch.Title = "Select Audio Files to Batch Process";
            // 
            // studioPlaybackTimer
            // 
            studioPlaybackTimer.Interval = 50;
            studioPlaybackTimer.Tick += studioPlaybackTimer_Tick;
            // 
            // previewPlaybackTimer
            // 
            previewPlaybackTimer.Interval = 50;
            previewPlaybackTimer.Tick += previewPlaybackTimer_Tick;
            // 
            // volumeSaveTimer
            // 
            volumeSaveTimer.Interval = 400;
            volumeSaveTimer.Tick += volumeSaveTimer_Tick;
            // 
            // filterDebounceTimer
            // 
            filterDebounceTimer.Interval = 150;
            filterDebounceTimer.Tick += filterDebounceTimer_Tick;
            // 
            // queueSaveTimer
            // 
            queueSaveTimer.Interval = 500;
            queueSaveTimer.Tick += queueSaveTimer_Tick;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(10, 10, 12);
            ClientSize = new Size(820, 560);
            Controls.Add(ripWindow);
            ForeColor = Color.FromArgb(242, 242, 245);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ripify";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            ripWindow.ResumeLayout(false);
            pnlQueue.ResumeLayout(false);
            cmsQueueTrack.ResumeLayout(false);
            pnlQueueHeader.ResumeLayout(false);
            pnlUrlBar.ResumeLayout(false);
            pnlMiniPlayer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picPreviewCover).EndInit();
            pnlTransport.ResumeLayout(false);
            pnlStudio.ResumeLayout(false);
            pnlStudio.PerformLayout();
            pnlStudioTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picStudioCover).EndInit();
            pnlStudioFooter.ResumeLayout(false);
            pnlActivity.ResumeLayout(false);
            pnlActivityHdr.ResumeLayout(false);
            pnlToolsHdr.ResumeLayout(false);
            pnlAbout.ResumeLayout(false);
            pnlAbout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picAboutLogo).EndInit();
            pnlContent.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private RipWindowContainer ripWindow = null!;
        private RipTopTab tabQueue = null!;
        private RipTopTab tabStudio = null!;
        private RipTopTab tabActivity = null!;
        private RipTopTab tabAbout = null!;
        private RipStatusDot statusCookies = null!;
        private RipButton btnRecent = null!;
        private RipButton btnSettings = null!;
        private Panel pnlContent = null!;
        private Panel pnlQueue = null!;
        private Panel pnlUrlBar = null!;
        private RipTextBox playListURL = null!;
        private RipButton btnSyncPlaylist = null!;
        private RipButton fetchBTN = null!;
        private Panel lineUrl = null!;
        private Panel pnlQueueHeader = null!;
        private Label lblColNum = null!;
        private Label lblColTrack = null!;
        private RipTextBox txtQueueFilter = null!;
        private RipButton btnSelectAll = null!;
        private RipButton btnSelectNone = null!;
        private RipButton btnClearQueue = null!;
        private Panel lineQueueHdr = null!;
        private Label lblEmptyQueue = null!;
        private RipTrackList trackList = null!;
        private Panel pnlMiniPlayer = null!;
        private Panel lineMiniTop = null!;
        private PictureBox picPreviewCover = null!;
        private Label lblPreviewTitle = null!;
        private Label lblPreviewArtist = null!;
        private RipButton btnPreviewPlay = null!;
        private RipButton btnPreviewStop = null!;
        private RipMiniWaveform miniWaveform = null!;
        private Label lblPreviewTime = null!;
        private Label lblPreviewVol = null!;
        private RipSlider sldPreviewVolume = null!;
        private Panel pnlTransport = null!;
        private Panel lineTransportTop = null!;
        private RipScrubberBar progressBar1 = null!;
        private Label progressLbl = null!;
        private Label lblTransportMeta = null!;
        private RipButton btnOpenOutput = null!;
        private RipButton cancelDownloads = null!;
        private RipButton downloadSelected = null!;
        private Panel pnlStudio = null!;
        private Panel pnlStudioTop = null!;
        private RipButton btnStudioOpen = null!;
        private RipButton btnStudioLoadLast = null!;
        private Label lblStudioFile = null!;
        private RipButton btnStudioPlay = null!;
        private RipButton btnStudioStop = null!;
        private RipButton btnStudioResetTrim = null!;
        private Label lblStudioVol = null!;
        private RipSlider sldStudioVolume = null!;
        private Panel lineStudioTop = null!;
        private RipWaveformControl studioWaveform = null!;
        private Panel lineStudioVert = null!;
        private Label lblStudioTagsHdr = null!;
        private PictureBox picStudioCover = null!;
        private RipButton btnStudioCoverFile = null!;
        private RipButton btnStudioCoverClear = null!;
        private Label lblTagTitle = null!;
        private RipTextBox txtTagTitle = null!;
        private Label lblTagArtist = null!;
        private RipTextBox txtTagArtist = null!;
        private Label lblTagAlbum = null!;
        private RipTextBox txtTagAlbum = null!;
        private Label lblTagGenre = null!;
        private RipTextBox txtTagGenre = null!;
        private Label lblTagTrackNum = null!;
        private RipNumericUpDown numTagTrack = null!;
        private RipButton btnStudioRenameFromTags = null!;
        private RipButton btnStudioSaveTags = null!;
        private Label lblTagStatus = null!;
        private Label lblStudioFxHdr = null!;
        private Label lblStudioOutFmt = null!;
        private RipComboBox cmbStudioFormat = null!;
        private Label lblStudioOutBitrate = null!;
        private RipComboBox cmbStudioBitrate = null!;
        private Label lblStudioFxPreset = null!;
        private RipComboBox cmbStudioFx = null!;
        private RipButton btnStudioManageFx = null!;
        private Label lblStudioFadeIn = null!;
        private RipNumericUpDown numStudioFadeIn = null!;
        private Label lblStudioFadeOut = null!;
        private RipNumericUpDown numStudioFadeOut = null!;
        private Label lblStudioNorm = null!;
        private Label lblStudioNormSub = null!;
        private RipToggle tglStudioNormalize = null!;
        private Label lblStudioSilence = null!;
        private Label lblStudioSilenceSub = null!;
        private RipToggle tglStudioSilence = null!;
        private Label lblStudioOverwrite = null!;
        private Label lblStudioOverwriteSub = null!;
        private RipToggle tglStudioOverwrite = null!;
        private Panel pnlStudioFooter = null!;
        private Panel lineStudioFooter = null!;
        private Label lblStudioStatus = null!;
        private RipScrubberBar prgStudio = null!;
        private RipButton btnStudioBatchRun = null!;
        private RipButton btnStudioExport = null!;
        private Panel pnlActivity = null!;
        private Panel pnlActivityHdr = null!;
        private Label lblActivityHdr = null!;
        private RipButton btnCopyLog = null!;
        private RipButton btnClearLog = null!;
        private Panel lineActivityHdr = null!;
        private RipConsoleView consoleLog = null!;
        private Panel pnlActivityDiv = null!;
        private Panel pnlToolsHdr = null!;
        private Label lblToolsHdr = null!;
        private Panel lineToolsHdr = null!;
        private RipLinkRow rowOpenDownloads = null!;
        private RipLinkRow rowCookiesHelper = null!;
        private RipLinkRow rowSpotifyLogin = null!;
        private RipLinkRow rowLikedSongs = null!;
        private RipLinkRow rowSettings = null!;
        private RipLinkRow rowOpenLogFile = null!;
        private RipLinkRow rowOpenLogFolder = null!;
        private RipLinkRow rowOpenAppFolder = null!;
        private RipLinkRow rowReloadConfig = null!;
        private RipLinkRow rowUpdateYtDlp = null!;
        private Panel pnlAbout = null!;
        private RipButton btnBMAC = null!;
        private RipButton btnRipifyGitHub = null!;
        private PictureBox picAboutLogo = null!;
        private Label lblAboutTitle = null!;
        private Label lblAboutTagline = null!;
        private Label lblAboutDesc = null!;
        private Panel lineAboutHoriz = null!;
        private Label lblAboutEngine = null!;
        private RipLinkRow linkYtDlp = null!;
        private Panel lineAboutVert = null!;
        private RipLinkRow linkOvercapped = null!;
        private RipLinkRow linkDonate = null!;
        private RipLinkRow linkDiscord = null!;
        private RipContextMenuStrip cmsRecentLinks = null!;
        private RipContextMenuStrip cmsSyncPlaylists = null!;
        private RipContextMenuStrip cmsQueueTrack = null!;
        private ToolStripMenuItem miQueueListen = null!;
        private ToolStripMenuItem miQueueEdit = null!;
        private ToolStripMenuItem miQueuePickMatch = null!;
        private ToolStripMenuItem miQueuePreview = null!;
        private ToolStripMenuItem miQueueCopy = null!;
        private ToolStripMenuItem miQueueSendToStudio = null!;
        private ToolStripSeparator miQueueSep = null!;
        private ToolStripMenuItem miQueueRemove = null!;
        private FolderBrowserDialog folderBrowserDialog1 = null!;
        private OpenFileDialog ofdStudioAudio = null!;
        private OpenFileDialog ofdStudioCover = null!;
        private OpenFileDialog ofdStudioBatch = null!;
        private System.Windows.Forms.Timer studioPlaybackTimer = null!;
        private System.Windows.Forms.Timer previewPlaybackTimer = null!;
        private System.Windows.Forms.Timer volumeSaveTimer = null!;
        private System.Windows.Forms.Timer filterDebounceTimer = null!;
        private System.Windows.Forms.Timer queueSaveTimer = null!;
        private Panel panel1;
        private Panel panel2;
        private RipButton btnStudioPreviewFx = null!;
        private RipButton btnStudioClearFx = null!;
    }
}
