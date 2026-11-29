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
            pnlQueueHeader = new Panel();
            lblColNum = new Label();
            lblColTrack = new Label();
            btnSelectAll = new RipButton();
            btnSelectNone = new RipButton();
            btnClearQueue = new RipButton();
            lineQueueHdr = new Panel();
            pnlUrlBar = new Panel();
            playListURL = new RipTextBox();
            fetchBTN = new RipButton();
            lineUrl = new Panel();
            pnlTransport = new Panel();
            lineTransportTop = new Panel();
            progressLbl = new Label();
            progressBar1 = new RipScrubberBar();
            lblTransportMeta = new Label();
            btnOpenOutput = new RipButton();
            cancelDownloads = new RipButton();
            downloadSelected = new RipButton();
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
            rowSettings = new RipLinkRow();
            rowOpenLogFile = new RipLinkRow();
            rowOpenLogFolder = new RipLinkRow();
            rowOpenAppFolder = new RipLinkRow();
            rowReloadConfig = new RipLinkRow();
            rowUpdateYtDlp = new RipLinkRow();
            tabAbout = new RipTopTab();
            pnlAbout = new Panel();
            btnBMAC = new RipButton();
            btnRipifyGitHub = new RipButton();
            picAboutLogo = new PictureBox();
            lblAboutTitle = new Label();
            lblAboutTagline = new Label();
            lblAboutDesc = new Label();
            lineAboutHoriz = new Panel();
            panel1 = new Panel();
            lblAboutEngine = new Label();
            linkYtDlp = new RipLinkRow();
            lineAboutVert = new Panel();
            lblAboutLinksHdr = new Label();
            linkStudio = new RipLinkRow();
            linkOvercapped = new RipLinkRow();
            linkDonate = new RipLinkRow();
            linkDiscord = new RipLinkRow();
            statusCookies = new RipStatusDot();
            btnRecent = new RipButton();
            btnSettings = new RipButton();
            pnlContent = new Panel();
            cmsRecentLinks = new RipContextMenuStrip(components);
            folderBrowserDialog1 = new FolderBrowserDialog();
            ripWindow.SuspendLayout();
            pnlQueue.SuspendLayout();
            pnlQueueHeader.SuspendLayout();
            pnlUrlBar.SuspendLayout();
            pnlTransport.SuspendLayout();
            pnlActivity.SuspendLayout();
            pnlActivityHdr.SuspendLayout();
            pnlToolsHdr.SuspendLayout();
            pnlAbout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picAboutLogo).BeginInit();
            lineAboutHoriz.SuspendLayout();
            pnlContent.SuspendLayout();
            SuspendLayout();
            // 
            // ripWindow
            // 
            ripWindow.BackColor = Color.FromArgb(10, 10, 12);
            ripWindow.Controls.Add(tabQueue);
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
            ripWindow.VersionText = "v1.0";
            // 
            // tabQueue
            // 
            tabQueue.BackColor = Color.FromArgb(18, 18, 22);
            tabQueue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            tabQueue.LinkedPanel = pnlQueue;
            tabQueue.Location = new Point(166, 2);
            tabQueue.Name = "tabQueue";
            tabQueue.Selected = true;
            tabQueue.Size = new Size(68, 45);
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
            pnlQueue.Controls.Add(pnlTransport);
            pnlQueue.Dock = DockStyle.Fill;
            pnlQueue.Location = new Point(0, 0);
            pnlQueue.Name = "pnlQueue";
            pnlQueue.Size = new Size(818, 511);
            pnlQueue.TabIndex = 0;
            // 
            // lblEmptyQueue
            // 
            lblEmptyQueue.BackColor = Color.FromArgb(10, 10, 12);
            lblEmptyQueue.Cursor = Cursors.Hand;
            lblEmptyQueue.Font = new Font("Segoe UI", 9.5F);
            lblEmptyQueue.ForeColor = Color.FromArgb(94, 94, 108);
            lblEmptyQueue.Location = new Point(160, 224);
            lblEmptyQueue.Name = "lblEmptyQueue";
            lblEmptyQueue.Size = new Size(498, 60);
            lblEmptyQueue.TabIndex = 3;
            lblEmptyQueue.Text = "No tracks loaded.\r\nPaste a Spotify playlist, album, track, or YouTube URL above and hit Fetch.";
            lblEmptyQueue.TextAlign = ContentAlignment.MiddleCenter;
            lblEmptyQueue.Click += lblEmptyQueue_Click;
            // 
            // trackList
            // 
            trackList.BackColor = Color.FromArgb(10, 10, 12);
            trackList.BorderStyle = BorderStyle.None;
            trackList.DrawMode = DrawMode.OwnerDrawFixed;
            trackList.Font = new Font("Segoe UI", 9.25F);
            trackList.ForeColor = Color.FromArgb(242, 242, 245);
            trackList.IntegralHeight = false;
            trackList.ItemHeight = 32;
            trackList.Location = new Point(0, 88);
            trackList.Name = "trackList";
            trackList.SelectionMode = SelectionMode.MultiExtended;
            trackList.Size = new Size(818, 345);
            trackList.TabIndex = 2;
            trackList.SelectedIndexChanged += trackList_SelectedIndexChanged;
            // 
            // pnlQueueHeader
            // 
            pnlQueueHeader.BackColor = Color.FromArgb(14, 14, 18);
            pnlQueueHeader.Controls.Add(lblColNum);
            pnlQueueHeader.Controls.Add(lblColTrack);
            pnlQueueHeader.Controls.Add(btnSelectAll);
            pnlQueueHeader.Controls.Add(btnSelectNone);
            pnlQueueHeader.Controls.Add(btnClearQueue);
            pnlQueueHeader.Controls.Add(lineQueueHdr);
            pnlQueueHeader.Location = new Point(0, 56);
            pnlQueueHeader.Name = "pnlQueueHeader";
            pnlQueueHeader.Size = new Size(818, 32);
            pnlQueueHeader.TabIndex = 1;
            // 
            // lblColNum
            // 
            lblColNum.BackColor = Color.FromArgb(14, 14, 18);
            lblColNum.Font = new Font("Consolas", 8F, FontStyle.Bold);
            lblColNum.ForeColor = Color.FromArgb(94, 94, 108);
            lblColNum.Location = new Point(12, 0);
            lblColNum.Name = "lblColNum";
            lblColNum.Size = new Size(32, 31);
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
            lblColTrack.Size = new Size(360, 31);
            lblColTrack.TabIndex = 1;
            lblColTrack.Text = "TRACK";
            lblColTrack.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnSelectAll
            // 
            btnSelectAll.BackColor = Color.Transparent;
            btnSelectAll.ButtonStyle = RipButtonStyle.Ghost;
            btnSelectAll.CornerRadius = 4;
            btnSelectAll.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnSelectAll.ForeColor = Color.FromArgb(148, 148, 163);
            btnSelectAll.Location = new Point(620, 4);
            btnSelectAll.Name = "btnSelectAll";
            btnSelectAll.Size = new Size(68, 23);
            btnSelectAll.TabIndex = 2;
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
            btnSelectNone.Location = new Point(692, 4);
            btnSelectNone.Name = "btnSelectNone";
            btnSelectNone.Size = new Size(50, 23);
            btnSelectNone.TabIndex = 3;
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
            btnClearQueue.Location = new Point(746, 4);
            btnClearQueue.Name = "btnClearQueue";
            btnClearQueue.Size = new Size(56, 23);
            btnClearQueue.TabIndex = 4;
            btnClearQueue.Text = "Clear";
            btnClearQueue.Click += btnClearQueue_Click;
            // 
            // lineQueueHdr
            // 
            lineQueueHdr.BackColor = Color.FromArgb(38, 38, 46);
            lineQueueHdr.Location = new Point(0, 31);
            lineQueueHdr.Name = "lineQueueHdr";
            lineQueueHdr.Size = new Size(818, 1);
            lineQueueHdr.TabIndex = 5;
            // 
            // pnlUrlBar
            // 
            pnlUrlBar.BackColor = Color.FromArgb(14, 14, 18);
            pnlUrlBar.Controls.Add(playListURL);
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
            playListURL.PlaceholderText = "Paste a Spotify playlist, album, track, or YouTube URL and press Enter...";
            playListURL.ReadOnly = false;
            playListURL.Size = new Size(684, 32);
            playListURL.TabIndex = 0;
            // 
            // fetchBTN
            // 
            fetchBTN.BackColor = Color.Transparent;
            fetchBTN.ButtonStyle = RipButtonStyle.Primary;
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
            pnlTransport.TabIndex = 4;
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
            lblTransportMeta.TabIndex = 2;
            lblTransportMeta.Text = "0 selected  •  0/0  •  0%  •  1 thread";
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
            btnOpenOutput.TabIndex = 3;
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
            cancelDownloads.TabIndex = 4;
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
            downloadSelected.TabIndex = 5;
            downloadSelected.Text = "Rip Selected";
            downloadSelected.Click += downloadSelected_Click;
            // 
            // tabActivity
            // 
            tabActivity.BackColor = Color.FromArgb(18, 18, 22);
            tabActivity.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            tabActivity.LinkedPanel = pnlActivity;
            tabActivity.Location = new Point(236, 2);
            tabActivity.Name = "tabActivity";
            tabActivity.Selected = false;
            tabActivity.Size = new Size(74, 45);
            tabActivity.TabIndex = 1;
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
            pnlActivity.TabIndex = 1;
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
            rowOpenDownloads.Size = new Size(277, 56);
            rowOpenDownloads.Subtitle = "Jump to your saved MP3 tracks";
            rowOpenDownloads.TabIndex = 4;
            rowOpenDownloads.Title = "Open Downloads Folder";
            rowOpenDownloads.TrailingText = "→";
            rowOpenDownloads.Url = "";
            rowOpenDownloads.Click += btnOpenOutput_Click;
            // 
            // rowCookiesHelper
            // 
            rowCookiesHelper.BackColor = Color.FromArgb(10, 10, 12);
            rowCookiesHelper.Location = new Point(541, 92);
            rowCookiesHelper.Name = "rowCookiesHelper";
            rowCookiesHelper.Size = new Size(277, 56);
            rowCookiesHelper.Subtitle = "Verify or export YouTube cookies";
            rowCookiesHelper.TabIndex = 5;
            rowCookiesHelper.Title = "YouTube cookies.txt";
            rowCookiesHelper.TrailingText = "→";
            rowCookiesHelper.Url = "";
            rowCookiesHelper.Click += statusCookies_Click;
            // 
            // rowSettings
            // 
            rowSettings.BackColor = Color.FromArgb(10, 10, 12);
            rowSettings.Location = new Point(541, 148);
            rowSettings.Name = "rowSettings";
            rowSettings.Size = new Size(277, 56);
            rowSettings.Subtitle = "Output path, threads & Spotify keys";
            rowSettings.TabIndex = 6;
            rowSettings.Title = "Downloader Settings";
            rowSettings.TrailingText = "→";
            rowSettings.Url = "";
            rowSettings.Click += btnSettings_Click;
            // 
            // rowOpenLogFile
            // 
            rowOpenLogFile.BackColor = Color.FromArgb(10, 10, 12);
            rowOpenLogFile.Location = new Point(541, 204);
            rowOpenLogFile.Name = "rowOpenLogFile";
            rowOpenLogFile.Size = new Size(277, 56);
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
            rowOpenLogFolder.Location = new Point(541, 260);
            rowOpenLogFolder.Name = "rowOpenLogFolder";
            rowOpenLogFolder.Size = new Size(277, 56);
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
            rowOpenAppFolder.Location = new Point(541, 316);
            rowOpenAppFolder.Name = "rowOpenAppFolder";
            rowOpenAppFolder.Size = new Size(277, 56);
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
            rowReloadConfig.Location = new Point(541, 372);
            rowReloadConfig.Name = "rowReloadConfig";
            rowReloadConfig.Size = new Size(277, 56);
            rowReloadConfig.Subtitle = "Re-read UserCFG.ini & cookies status";
            rowReloadConfig.TabIndex = 10;
            rowReloadConfig.Title = "Reload Config";
            rowReloadConfig.TrailingText = "↻";
            rowReloadConfig.Url = "";
            rowReloadConfig.Click += rowReloadConfig_Click;
            // 
            // rowUpdateYtDlp
            // 
            rowUpdateYtDlp.BackColor = Color.FromArgb(10, 10, 12);
            rowUpdateYtDlp.Location = new Point(541, 428);
            rowUpdateYtDlp.Name = "rowUpdateYtDlp";
            rowUpdateYtDlp.Size = new Size(277, 56);
            rowUpdateYtDlp.Subtitle = "Check GitHub Releases & clear player cache";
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
            tabAbout.Location = new Point(312, 2);
            tabAbout.Name = "tabAbout";
            tabAbout.Selected = false;
            tabAbout.Size = new Size(64, 45);
            tabAbout.TabIndex = 2;
            tabAbout.Text = "About";
            // 
            // pnlAbout
            // 
            pnlAbout.BackColor = Color.FromArgb(10, 10, 12);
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
            pnlAbout.Controls.Add(lblAboutLinksHdr);
            pnlAbout.Controls.Add(linkStudio);
            pnlAbout.Controls.Add(linkOvercapped);
            pnlAbout.Controls.Add(linkDonate);
            pnlAbout.Controls.Add(linkDiscord);
            pnlAbout.Dock = DockStyle.Fill;
            pnlAbout.Location = new Point(0, 0);
            pnlAbout.Name = "pnlAbout";
            pnlAbout.Size = new Size(818, 511);
            pnlAbout.TabIndex = 2;
            pnlAbout.Visible = false;
            // 
            // btnBMAC
            // 
            btnBMAC.BackColor = Color.Transparent;
            btnBMAC.ButtonStyle = RipButtonStyle.Danger;
            btnBMAC.CornerRadius = 5;
            btnBMAC.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnBMAC.ForeColor = Color.FromArgb(242, 242, 245);
            btnBMAC.Location = new Point(207, 353);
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
            btnRipifyGitHub.Location = new Point(32, 353);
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
            lblAboutTagline.Size = new Size(184, 15);
            lblAboutTagline.TabIndex = 2;
            lblAboutTagline.Text = "Spotify & YouTube Audio Studio";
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
            lblAboutDesc.Text = "Lightweight app for grabbing audio from Spotify playlists, albums, and tracks through YouTube, or pulling single YouTube videos and playlists straight from a URL.";
            // 
            // lineAboutHoriz
            // 
            lineAboutHoriz.BackColor = Color.FromArgb(38, 38, 46);
            lineAboutHoriz.Controls.Add(panel1);
            lineAboutHoriz.Location = new Point(32, 214);
            lineAboutHoriz.Name = "lineAboutHoriz";
            lineAboutHoriz.Size = new Size(418, 1);
            lineAboutHoriz.TabIndex = 4;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(38, 38, 46);
            panel1.Location = new Point(0, 118);
            panel1.Name = "panel1";
            panel1.Size = new Size(418, 1);
            panel1.TabIndex = 5;
            // 
            // lblAboutEngine
            // 
            lblAboutEngine.BackColor = Color.FromArgb(10, 10, 12);
            lblAboutEngine.Font = new Font("Segoe UI", 9.25F);
            lblAboutEngine.ForeColor = Color.FromArgb(148, 148, 163);
            lblAboutEngine.Location = new Point(32, 232);
            lblAboutEngine.Name = "lblAboutEngine";
            lblAboutEngine.Size = new Size(418, 113);
            lblAboutEngine.TabIndex = 5;
            lblAboutEngine.Text = resources.GetString("lblAboutEngine.Text");
            // 
            // linkYtDlp
            // 
            linkYtDlp.BackColor = Color.FromArgb(10, 10, 12);
            linkYtDlp.Location = new Point(483, 300);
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
            // lblAboutLinksHdr
            // 
            lblAboutLinksHdr.BackColor = Color.FromArgb(10, 10, 12);
            lblAboutLinksHdr.Font = new Font("Segoe UI", 7.75F, FontStyle.Bold);
            lblAboutLinksHdr.ForeColor = Color.FromArgb(94, 94, 108);
            lblAboutLinksHdr.Location = new Point(499, 26);
            lblAboutLinksHdr.Name = "lblAboutLinksHdr";
            lblAboutLinksHdr.Size = new Size(280, 20);
            lblAboutLinksHdr.TabIndex = 8;
            lblAboutLinksHdr.Text = "VOID TECH STUDIOS";
            // 
            // linkStudio
            // 
            linkStudio.BackColor = Color.FromArgb(10, 10, 12);
            linkStudio.Location = new Point(483, 52);
            linkStudio.Name = "linkStudio";
            linkStudio.Size = new Size(335, 62);
            linkStudio.Subtitle = "Official website & desktop tools";
            linkStudio.TabIndex = 9;
            linkStudio.Title = "Void Tech Studios";
            linkStudio.TrailingText = "↗";
            linkStudio.Url = "https://voidtechstudios.us/";
            // 
            // linkOvercapped
            // 
            linkOvercapped.BackColor = Color.FromArgb(10, 10, 12);
            linkOvercapped.Location = new Point(483, 114);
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
            linkDonate.Location = new Point(483, 176);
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
            linkDiscord.Location = new Point(483, 238);
            linkDiscord.Name = "linkDiscord";
            linkDiscord.Size = new Size(335, 62);
            linkDiscord.Subtitle = "Community support & updates";
            linkDiscord.TabIndex = 12;
            linkDiscord.Title = "Discord Server";
            linkDiscord.TrailingText = "↗";
            linkDiscord.Url = "https://discord.gg/tfwf9Qr7rG";
            // 
            // statusCookies
            // 
            statusCookies.BackColor = Color.FromArgb(18, 18, 22);
            statusCookies.DotColor = Color.FromArgb(34, 197, 94);
            statusCookies.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            statusCookies.Location = new Point(468, 10);
            statusCookies.Name = "statusCookies";
            statusCookies.Size = new Size(104, 28);
            statusCookies.TabIndex = 3;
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
            btnRecent.TabIndex = 4;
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
            btnSettings.TabIndex = 5;
            btnSettings.Text = "Settings";
            btnSettings.Click += btnSettings_Click;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(10, 10, 12);
            pnlContent.Controls.Add(pnlQueue);
            pnlContent.Controls.Add(pnlAbout);
            pnlContent.Controls.Add(pnlActivity);
            pnlContent.Location = new Point(1, 48);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(818, 511);
            pnlContent.TabIndex = 6;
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
            pnlQueueHeader.ResumeLayout(false);
            pnlUrlBar.ResumeLayout(false);
            pnlTransport.ResumeLayout(false);
            pnlActivity.ResumeLayout(false);
            pnlActivityHdr.ResumeLayout(false);
            pnlToolsHdr.ResumeLayout(false);
            pnlAbout.ResumeLayout(false);
            pnlAbout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picAboutLogo).EndInit();
            lineAboutHoriz.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private RipWindowContainer ripWindow = null!;
        private RipTopTab tabQueue = null!;
        private RipTopTab tabActivity = null!;
        private RipTopTab tabAbout = null!;
        private RipStatusDot statusCookies = null!;
        private RipButton btnRecent = null!;
        private RipButton btnSettings = null!;
        private Panel pnlContent = null!;

        // Queue Tab
        private Panel pnlQueue = null!;
        private Panel pnlUrlBar = null!;
        private RipTextBox playListURL = null!;
        private RipButton fetchBTN = null!;
        private Panel lineUrl = null!;
        private Panel pnlQueueHeader = null!;
        private Label lblColNum = null!;
        private Label lblColTrack = null!;
        private RipButton btnSelectAll = null!;
        private RipButton btnSelectNone = null!;
        private RipButton btnClearQueue = null!;
        private Panel lineQueueHdr = null!;
        private Label lblEmptyQueue = null!;
        private RipTrackList trackList = null!;
        private Panel pnlTransport = null!;
        private RipScrubberBar progressBar1 = null!;
        private Label progressLbl = null!;
        private Label lblTransportMeta = null!;
        private RipButton btnOpenOutput = null!;
        private RipButton cancelDownloads = null!;
        private RipButton downloadSelected = null!;

        // Activity Tab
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
        private RipLinkRow rowSettings = null!;
        private RipLinkRow rowOpenLogFile = null!;
        private RipLinkRow rowOpenLogFolder = null!;
        private RipLinkRow rowOpenAppFolder = null!;
        private RipLinkRow rowReloadConfig = null!;
        private Panel lineTransportTop = null!;
        private RipLinkRow rowUpdateYtDlp = null!;
        private FolderBrowserDialog folderBrowserDialog1 = null!;
        private RipContextMenuStrip cmsRecentLinks = null!;
        private Panel pnlAbout;
        private RipButton btnBMAC;
        private RipButton btnRipifyGitHub;
        private PictureBox picAboutLogo;
        private Label lblAboutTitle;
        private Label lblAboutTagline;
        private Label lblAboutDesc;
        private Panel lineAboutHoriz;
        private Panel panel1;
        private Label lblAboutEngine;
        private RipLinkRow linkYtDlp;
        private Panel lineAboutVert;
        private Label lblAboutLinksHdr;
        private RipLinkRow linkStudio;
        private RipLinkRow linkOvercapped;
        private RipLinkRow linkDonate;
        private RipLinkRow linkDiscord;
    }
}