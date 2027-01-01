#pragma warning disable WFO1000
#nullable enable

using System.Drawing;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;
using Ripify.GUI;

namespace Ripify
{
    partial class SpotifyLoginDlg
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
            ripWindow = new RipWindowContainer();
            pnlInfo = new Panel();
            lblHint = new Label();
            lineInfoBottom = new Panel();
            webView = new WebView2();
            pnlFooter = new Panel();
            lineFooterTop = new Panel();
            lblLoginStatus = new Label();
            btnSignOut = new RipButton();
            btnCancel = new RipButton();
            btnSaveSession = new RipButton();
            ripWindow.SuspendLayout();
            pnlInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)webView).BeginInit();
            pnlFooter.SuspendLayout();
            SuspendLayout();
            // 
            // ripWindow
            // 
            ripWindow.BackColor = Color.FromArgb(10, 10, 12);
            ripWindow.Controls.Add(pnlInfo);
            ripWindow.Controls.Add(webView);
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
            ripWindow.Size = new Size(760, 580);
            ripWindow.SmartBounds = true;
            ripWindow.TabIndex = 0;
            ripWindow.Text = "SPOTIFY SIGN IN (OPTIONAL)";
            ripWindow.VersionText = "";
            // 
            // pnlInfo
            // 
            pnlInfo.BackColor = Color.FromArgb(14, 14, 18);
            pnlInfo.Controls.Add(lblHint);
            pnlInfo.Controls.Add(lineInfoBottom);
            pnlInfo.Location = new Point(1, 48);
            pnlInfo.Name = "pnlInfo";
            pnlInfo.Size = new Size(758, 36);
            pnlInfo.TabIndex = 0;
            // 
            // lblHint
            // 
            lblHint.BackColor = Color.FromArgb(14, 14, 18);
            lblHint.Font = new Font("Segoe UI", 8.5F);
            lblHint.ForeColor = Color.FromArgb(148, 148, 163);
            lblHint.Location = new Point(16, 0);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(726, 35);
            lblHint.TabIndex = 0;
            lblHint.Text = "Optional: sign in to Spotify to read private playlists and Liked Songs. No API key needed; audio is still matched from YouTube.";
            lblHint.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lineInfoBottom
            // 
            lineInfoBottom.BackColor = Color.FromArgb(38, 38, 46);
            lineInfoBottom.Location = new Point(0, 35);
            lineInfoBottom.Name = "lineInfoBottom";
            lineInfoBottom.Size = new Size(758, 1);
            lineInfoBottom.TabIndex = 1;
            // 
            // webView
            // 
            webView.AllowExternalDrop = false;
            webView.CreationProperties = null;
            webView.DefaultBackgroundColor = Color.FromArgb(10, 10, 12);
            webView.Location = new Point(1, 84);
            webView.Name = "webView";
            webView.Size = new Size(758, 438);
            webView.TabIndex = 1;
            webView.ZoomFactor = 1D;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.FromArgb(18, 18, 22);
            pnlFooter.Controls.Add(lineFooterTop);
            pnlFooter.Controls.Add(lblLoginStatus);
            pnlFooter.Controls.Add(btnSignOut);
            pnlFooter.Controls.Add(btnCancel);
            pnlFooter.Controls.Add(btnSaveSession);
            pnlFooter.Location = new Point(1, 522);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(758, 57);
            pnlFooter.TabIndex = 2;
            // 
            // lineFooterTop
            // 
            lineFooterTop.BackColor = Color.FromArgb(38, 38, 46);
            lineFooterTop.Location = new Point(0, 0);
            lineFooterTop.Name = "lineFooterTop";
            lineFooterTop.Size = new Size(758, 1);
            lineFooterTop.TabIndex = 0;
            // 
            // lblLoginStatus
            // 
            lblLoginStatus.AutoEllipsis = true;
            lblLoginStatus.BackColor = Color.FromArgb(18, 18, 22);
            lblLoginStatus.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblLoginStatus.ForeColor = Color.FromArgb(148, 148, 163);
            lblLoginStatus.Location = new Point(16, 1);
            lblLoginStatus.Name = "lblLoginStatus";
            lblLoginStatus.Size = new Size(346, 55);
            lblLoginStatus.TabIndex = 1;
            lblLoginStatus.Text = "Loading Spotify...";
            lblLoginStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnSignOut
            // 
            btnSignOut.BackColor = Color.Transparent;
            btnSignOut.ButtonStyle = RipButtonStyle.Ghost;
            btnSignOut.CornerRadius = 5;
            btnSignOut.Enabled = false;
            btnSignOut.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnSignOut.ForeColor = Color.FromArgb(148, 148, 163);
            btnSignOut.Location = new Point(372, 13);
            btnSignOut.Name = "btnSignOut";
            btnSignOut.Size = new Size(94, 32);
            btnSignOut.TabIndex = 2;
            btnSignOut.Text = "Sign Out";
            btnSignOut.Click += btnSignOut_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Transparent;
            btnCancel.ButtonStyle = RipButtonStyle.Secondary;
            btnCancel.CornerRadius = 5;
            btnCancel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(242, 242, 245);
            btnCancel.Location = new Point(474, 13);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(88, 32);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Close";
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSaveSession
            // 
            btnSaveSession.BackColor = Color.Transparent;
            btnSaveSession.ButtonStyle = RipButtonStyle.Primary;
            btnSaveSession.CornerRadius = 5;
            btnSaveSession.Enabled = false;
            btnSaveSession.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnSaveSession.ForeColor = Color.White;
            btnSaveSession.Location = new Point(570, 13);
            btnSaveSession.Name = "btnSaveSession";
            btnSaveSession.Size = new Size(172, 32);
            btnSaveSession.TabIndex = 4;
            btnSaveSession.Text = "Confirm Sign In";
            btnSaveSession.Click += btnSaveSession_Click;
            // 
            // SpotifyLoginDlg
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(10, 10, 12);
            ClientSize = new Size(760, 580);
            Controls.Add(ripWindow);
            ForeColor = Color.FromArgb(242, 242, 245);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SpotifyLoginDlg";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Spotify Sign In";
            Load += SpotifyLoginDlg_Load;
            ripWindow.ResumeLayout(false);
            pnlInfo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)webView).EndInit();
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private RipWindowContainer ripWindow = null!;
        private Panel pnlInfo = null!;
        private Label lblHint = null!;
        private Panel lineInfoBottom = null!;
        private WebView2 webView = null!;
        private Panel pnlFooter = null!;
        private Panel lineFooterTop = null!;
        private Label lblLoginStatus = null!;
        private RipButton btnSignOut = null!;
        private RipButton btnCancel = null!;
        private RipButton btnSaveSession = null!;
    }
}
