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
            lineDiv = new Panel();
            lblThreadsHeader = new Label();
            lblThreadsHint = new Label();
            concurrentDownloads = new RipNumericUpDown();
            pnlFooter = new Panel();
            lineFooterTop = new Panel();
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
            ripWindow.IconImage = null;
            ripWindow.Location = new Point(0, 0);
            ripWindow.Name = "ripWindow";
            ripWindow.NavDividerX = 0;
            ripWindow.ShowChromeDivider = false;
            ripWindow.ShowCloseButton = true;
            ripWindow.ShowMinimizeButton = false;
            ripWindow.Size = new Size(520, 248);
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
            pnlBody.Controls.Add(lineDiv);
            pnlBody.Controls.Add(lblThreadsHeader);
            pnlBody.Controls.Add(lblThreadsHint);
            pnlBody.Controls.Add(concurrentDownloads);
            pnlBody.Location = new Point(1, 48);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(518, 141);
            pnlBody.TabIndex = 0;
            // 
            // lblFolderHeader
            // 
            lblFolderHeader.AutoSize = true;
            lblFolderHeader.BackColor = Color.FromArgb(10, 10, 12);
            lblFolderHeader.Font = new Font("Segoe UI", 7.75F, FontStyle.Bold);
            lblFolderHeader.ForeColor = Color.FromArgb(148, 148, 163);
            lblFolderHeader.Location = new Point(18, 16);
            lblFolderHeader.Name = "lblFolderHeader";
            lblFolderHeader.Size = new Size(106, 13);
            lblFolderHeader.TabIndex = 0;
            lblFolderHeader.Text = "DOWNLOAD FOLDER";
            // 
            // downloadPath
            // 
            downloadPath.BackColor = Color.Transparent;
            downloadPath.Font = new Font("Segoe UI", 9.25F);
            downloadPath.Location = new Point(18, 35);
            downloadPath.MaxLength = 32767;
            downloadPath.Name = "downloadPath";
            downloadPath.PlaceholderText = "Select folder to store downloaded MP3s...";
            downloadPath.ReadOnly = false;
            downloadPath.Size = new Size(392, 34);
            downloadPath.TabIndex = 1;
            // 
            // browseFolder
            // 
            browseFolder.BackColor = Color.Transparent;
            browseFolder.ButtonStyle = RipButtonStyle.Secondary;
            browseFolder.CornerRadius = 5;
            browseFolder.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            browseFolder.ForeColor = Color.FromArgb(242, 242, 245);
            browseFolder.Location = new Point(418, 35);
            browseFolder.Name = "browseFolder";
            browseFolder.Size = new Size(82, 34);
            browseFolder.TabIndex = 2;
            browseFolder.Text = "Browse...";
            browseFolder.Click += browseFolder_Click;
            // 
            // lineDiv
            // 
            lineDiv.BackColor = Color.FromArgb(38, 38, 46);
            lineDiv.Location = new Point(18, 82);
            lineDiv.Name = "lineDiv";
            lineDiv.Size = new Size(482, 1);
            lineDiv.TabIndex = 3;
            // 
            // lblThreadsHeader
            // 
            lblThreadsHeader.AutoSize = true;
            lblThreadsHeader.BackColor = Color.FromArgb(10, 10, 12);
            lblThreadsHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblThreadsHeader.ForeColor = Color.FromArgb(242, 242, 245);
            lblThreadsHeader.Location = new Point(18, 94);
            lblThreadsHeader.Name = "lblThreadsHeader";
            lblThreadsHeader.Size = new Size(146, 15);
            lblThreadsHeader.TabIndex = 4;
            lblThreadsHeader.Text = "Concurrent Downloads";
            // 
            // lblThreadsHint
            // 
            lblThreadsHint.AutoSize = true;
            lblThreadsHint.BackColor = Color.FromArgb(10, 10, 12);
            lblThreadsHint.Font = new Font("Segoe UI", 8F);
            lblThreadsHint.ForeColor = Color.FromArgb(94, 94, 108);
            lblThreadsHint.Location = new Point(18, 113);
            lblThreadsHint.Name = "lblThreadsHint";
            lblThreadsHint.Size = new Size(305, 13);
            lblThreadsHint.TabIndex = 5;
            lblThreadsHint.Text = "Simultaneous tracks (1–3 recommended to avoid YouTube limits)";
            // 
            // concurrentDownloads
            // 
            concurrentDownloads.BackColor = Color.Transparent;
            concurrentDownloads.Font = new Font("Consolas", 9.5F, FontStyle.Bold);
            concurrentDownloads.Location = new Point(396, 95);
            concurrentDownloads.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            concurrentDownloads.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            concurrentDownloads.Name = "concurrentDownloads";
            concurrentDownloads.Size = new Size(104, 32);
            concurrentDownloads.TabIndex = 6;
            concurrentDownloads.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.FromArgb(18, 18, 22);
            pnlFooter.Controls.Add(lineFooterTop);
            pnlFooter.Controls.Add(cancelBtn);
            pnlFooter.Controls.Add(saveSettingsBtn);
            pnlFooter.Location = new Point(1, 189);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(518, 58);
            pnlFooter.TabIndex = 1;
            // 
            // lineFooterTop
            // 
            lineFooterTop.BackColor = Color.FromArgb(38, 38, 46);
            lineFooterTop.Location = new Point(0, 0);
            lineFooterTop.Name = "lineFooterTop";
            lineFooterTop.Size = new Size(518, 1);
            lineFooterTop.TabIndex = 0;
            // 
            // cancelBtn
            // 
            cancelBtn.BackColor = Color.Transparent;
            cancelBtn.ButtonStyle = RipButtonStyle.Secondary;
            cancelBtn.CornerRadius = 5;
            cancelBtn.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            cancelBtn.ForeColor = Color.FromArgb(242, 242, 245);
            cancelBtn.Location = new Point(290, 13);
            cancelBtn.Name = "cancelBtn";
            cancelBtn.Size = new Size(86, 32);
            cancelBtn.TabIndex = 1;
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
            saveSettingsBtn.Location = new Point(384, 13);
            saveSettingsBtn.Name = "saveSettingsBtn";
            saveSettingsBtn.Size = new Size(116, 32);
            saveSettingsBtn.TabIndex = 2;
            saveSettingsBtn.Text = "Save Settings";
            saveSettingsBtn.Click += saveSettingsBtn_Click;
            // 
            // Settings
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(10, 10, 12);
            ClientSize = new Size(520, 248);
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
        private Panel lineDiv = null!;
        private Label lblThreadsHeader = null!;
        private Label lblThreadsHint = null!;
        private RipNumericUpDown concurrentDownloads = null!;
        private Panel pnlFooter = null!;
        private Panel lineFooterTop = null!;
        private RipButton cancelBtn = null!;
        private RipButton saveSettingsBtn = null!;
        private FolderBrowserDialog downloadFolderDlg = null!;
    }
}