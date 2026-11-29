using System.Drawing;
using System.Windows.Forms;
using Ripify.GUI;

namespace Ripify
{
    partial class TrackEditDlg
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
            pnlBody = new Panel();
            lblTitle = new Label();
            txtTitle = new RipTextBox();
            lblArtist = new Label();
            txtArtist = new RipTextBox();
            lblAlbum = new Label();
            txtAlbum = new RipTextBox();
            lblGenre = new Label();
            txtGenre = new RipTextBox();
            lblTrackNum = new Label();
            numTrack = new RipNumericUpDown();
            lineCoverDiv = new Panel();
            lblCoverHdr = new Label();
            picCover = new PictureBox();
            btnUploadCover = new RipButton();
            btnClearCover = new RipButton();
            lblCoverSource = new Label();
            txtCoverUrl = new RipTextBox();
            pnlFooter = new Panel();
            lineFooter = new Panel();
            btnCancel = new RipButton();
            btnSave = new RipButton();
            ofdCoverArt = new OpenFileDialog();
            ripWindow.SuspendLayout();
            pnlBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCover).BeginInit();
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
            ripWindow.Size = new Size(460, 478);
            ripWindow.SmartBounds = true;
            ripWindow.TabIndex = 0;
            ripWindow.Text = "EDIT TRACK INFO";
            ripWindow.VersionText = "";
            // 
            // pnlBody
            // 
            pnlBody.BackColor = Color.FromArgb(10, 10, 12);
            pnlBody.Controls.Add(lblTitle);
            pnlBody.Controls.Add(txtTitle);
            pnlBody.Controls.Add(lblArtist);
            pnlBody.Controls.Add(txtArtist);
            pnlBody.Controls.Add(lblAlbum);
            pnlBody.Controls.Add(txtAlbum);
            pnlBody.Controls.Add(lblGenre);
            pnlBody.Controls.Add(txtGenre);
            pnlBody.Controls.Add(lblTrackNum);
            pnlBody.Controls.Add(numTrack);
            pnlBody.Controls.Add(lineCoverDiv);
            pnlBody.Controls.Add(lblCoverHdr);
            pnlBody.Controls.Add(picCover);
            pnlBody.Controls.Add(btnUploadCover);
            pnlBody.Controls.Add(btnClearCover);
            pnlBody.Controls.Add(lblCoverSource);
            pnlBody.Controls.Add(txtCoverUrl);
            pnlBody.Location = new Point(1, 48);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(458, 372);
            pnlBody.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.FromArgb(10, 10, 12);
            lblTitle.Font = new Font("Segoe UI", 7.75F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(148, 148, 163);
            lblTitle.Location = new Point(18, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(34, 13);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "TITLE";
            // 
            // txtTitle
            // 
            txtTitle.BackColor = Color.Transparent;
            txtTitle.Font = new Font("Segoe UI", 9.25F);
            txtTitle.Location = new Point(18, 28);
            txtTitle.MaxLength = 300;
            txtTitle.Name = "txtTitle";
            txtTitle.PlaceholderText = "Track title";
            txtTitle.ReadOnly = false;
            txtTitle.Size = new Size(422, 32);
            txtTitle.TabIndex = 1;
            // 
            // lblArtist
            // 
            lblArtist.AutoSize = true;
            lblArtist.BackColor = Color.FromArgb(10, 10, 12);
            lblArtist.Font = new Font("Segoe UI", 7.75F, FontStyle.Bold);
            lblArtist.ForeColor = Color.FromArgb(148, 148, 163);
            lblArtist.Location = new Point(18, 68);
            lblArtist.Name = "lblArtist";
            lblArtist.Size = new Size(42, 13);
            lblArtist.TabIndex = 2;
            lblArtist.Text = "ARTIST";
            // 
            // txtArtist
            // 
            txtArtist.BackColor = Color.Transparent;
            txtArtist.Font = new Font("Segoe UI", 9.25F);
            txtArtist.Location = new Point(18, 84);
            txtArtist.MaxLength = 300;
            txtArtist.Name = "txtArtist";
            txtArtist.PlaceholderText = "Artist name(s)";
            txtArtist.ReadOnly = false;
            txtArtist.Size = new Size(422, 32);
            txtArtist.TabIndex = 3;
            // 
            // lblAlbum
            // 
            lblAlbum.AutoSize = true;
            lblAlbum.BackColor = Color.FromArgb(10, 10, 12);
            lblAlbum.Font = new Font("Segoe UI", 7.75F, FontStyle.Bold);
            lblAlbum.ForeColor = Color.FromArgb(148, 148, 163);
            lblAlbum.Location = new Point(18, 124);
            lblAlbum.Name = "lblAlbum";
            lblAlbum.Size = new Size(44, 13);
            lblAlbum.TabIndex = 4;
            lblAlbum.Text = "ALBUM";
            // 
            // txtAlbum
            // 
            txtAlbum.BackColor = Color.Transparent;
            txtAlbum.Font = new Font("Segoe UI", 9.25F);
            txtAlbum.Location = new Point(18, 140);
            txtAlbum.MaxLength = 300;
            txtAlbum.Name = "txtAlbum";
            txtAlbum.PlaceholderText = "Album name (optional)";
            txtAlbum.ReadOnly = false;
            txtAlbum.Size = new Size(422, 32);
            txtAlbum.TabIndex = 5;
            // 
            // lblGenre
            // 
            lblGenre.AutoSize = true;
            lblGenre.BackColor = Color.FromArgb(10, 10, 12);
            lblGenre.Font = new Font("Segoe UI", 7.75F, FontStyle.Bold);
            lblGenre.ForeColor = Color.FromArgb(148, 148, 163);
            lblGenre.Location = new Point(18, 180);
            lblGenre.Name = "lblGenre";
            lblGenre.Size = new Size(42, 13);
            lblGenre.TabIndex = 6;
            lblGenre.Text = "GENRE";
            // 
            // txtGenre
            // 
            txtGenre.BackColor = Color.Transparent;
            txtGenre.Font = new Font("Segoe UI", 9.25F);
            txtGenre.Location = new Point(18, 196);
            txtGenre.MaxLength = 120;
            txtGenre.Name = "txtGenre";
            txtGenre.PlaceholderText = "Genre (optional)";
            txtGenre.ReadOnly = false;
            txtGenre.Size = new Size(306, 32);
            txtGenre.TabIndex = 7;
            // 
            // lblTrackNum
            // 
            lblTrackNum.AutoSize = true;
            lblTrackNum.BackColor = Color.FromArgb(10, 10, 12);
            lblTrackNum.Font = new Font("Segoe UI", 7.75F, FontStyle.Bold);
            lblTrackNum.ForeColor = Color.FromArgb(148, 148, 163);
            lblTrackNum.Location = new Point(336, 180);
            lblTrackNum.Name = "lblTrackNum";
            lblTrackNum.Size = new Size(51, 13);
            lblTrackNum.TabIndex = 8;
            lblTrackNum.Text = "TRACK #";
            // 
            // numTrack
            // 
            numTrack.BackColor = Color.Transparent;
            numTrack.Font = new Font("Consolas", 9.5F, FontStyle.Bold);
            numTrack.Location = new Point(336, 196);
            numTrack.Maximum = new decimal(new int[] { 999, 0, 0, 0 });
            numTrack.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            numTrack.Name = "numTrack";
            numTrack.Size = new Size(104, 32);
            numTrack.TabIndex = 9;
            numTrack.Value = new decimal(new int[] { 0, 0, 0, 0 });
            // 
            // lineCoverDiv
            // 
            lineCoverDiv.BackColor = Color.FromArgb(38, 38, 46);
            lineCoverDiv.Location = new Point(18, 240);
            lineCoverDiv.Name = "lineCoverDiv";
            lineCoverDiv.Size = new Size(422, 1);
            lineCoverDiv.TabIndex = 10;
            // 
            // lblCoverHdr
            // 
            lblCoverHdr.AutoSize = true;
            lblCoverHdr.BackColor = Color.FromArgb(10, 10, 12);
            lblCoverHdr.Font = new Font("Segoe UI", 7.75F, FontStyle.Bold);
            lblCoverHdr.ForeColor = Color.FromArgb(148, 148, 163);
            lblCoverHdr.Location = new Point(18, 250);
            lblCoverHdr.Name = "lblCoverHdr";
            lblCoverHdr.Size = new Size(106, 13);
            lblCoverHdr.TabIndex = 11;
            lblCoverHdr.Text = "ALBUM COVER ART";
            // 
            // picCover
            // 
            picCover.BackColor = Color.FromArgb(18, 18, 22);
            picCover.BorderStyle = BorderStyle.FixedSingle;
            picCover.Location = new Point(18, 268);
            picCover.Name = "picCover";
            picCover.Size = new Size(88, 88);
            picCover.SizeMode = PictureBoxSizeMode.Zoom;
            picCover.TabIndex = 12;
            picCover.TabStop = false;
            // 
            // btnUploadCover
            // 
            btnUploadCover.BackColor = Color.Transparent;
            btnUploadCover.ButtonStyle = RipButtonStyle.Secondary;
            btnUploadCover.CornerRadius = 5;
            btnUploadCover.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnUploadCover.ForeColor = Color.FromArgb(242, 242, 245);
            btnUploadCover.Location = new Point(118, 268);
            btnUploadCover.Name = "btnUploadCover";
            btnUploadCover.Size = new Size(140, 30);
            btnUploadCover.TabIndex = 13;
            btnUploadCover.Text = "Browse Image...";
            btnUploadCover.Click += btnUploadCover_Click;
            // 
            // btnClearCover
            // 
            btnClearCover.BackColor = Color.Transparent;
            btnClearCover.ButtonStyle = RipButtonStyle.Ghost;
            btnClearCover.CornerRadius = 5;
            btnClearCover.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            btnClearCover.ForeColor = Color.FromArgb(148, 148, 163);
            btnClearCover.Location = new Point(264, 268);
            btnClearCover.Name = "btnClearCover";
            btnClearCover.Size = new Size(68, 30);
            btnClearCover.TabIndex = 14;
            btnClearCover.Text = "Clear";
            btnClearCover.Click += btnClearCover_Click;
            // 
            // lblCoverSource
            // 
            lblCoverSource.AutoEllipsis = true;
            lblCoverSource.BackColor = Color.FromArgb(10, 10, 12);
            lblCoverSource.Font = new Font("Segoe UI", 7.75F);
            lblCoverSource.ForeColor = Color.FromArgb(148, 148, 163);
            lblCoverSource.Location = new Point(118, 303);
            lblCoverSource.Name = "lblCoverSource";
            lblCoverSource.Size = new Size(322, 16);
            lblCoverSource.TabIndex = 15;
            lblCoverSource.Text = "Default (Spotify / YouTube thumbnail)";
            // 
            // txtCoverUrl
            // 
            txtCoverUrl.BackColor = Color.Transparent;
            txtCoverUrl.Font = new Font("Segoe UI", 8.75F);
            txtCoverUrl.Location = new Point(118, 324);
            txtCoverUrl.MaxLength = 2048;
            txtCoverUrl.Name = "txtCoverUrl";
            txtCoverUrl.PlaceholderText = "Optional: paste image URL instead (https://...)";
            txtCoverUrl.ReadOnly = false;
            txtCoverUrl.Size = new Size(322, 32);
            txtCoverUrl.TabIndex = 16;
            txtCoverUrl.TextChanged += txtCoverUrl_TextChanged;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.FromArgb(18, 18, 22);
            pnlFooter.Controls.Add(lineFooter);
            pnlFooter.Controls.Add(btnCancel);
            pnlFooter.Controls.Add(btnSave);
            pnlFooter.Location = new Point(1, 420);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(458, 57);
            pnlFooter.TabIndex = 1;
            // 
            // lineFooter
            // 
            lineFooter.BackColor = Color.FromArgb(38, 38, 46);
            lineFooter.Location = new Point(0, 0);
            lineFooter.Name = "lineFooter";
            lineFooter.Size = new Size(458, 1);
            lineFooter.TabIndex = 0;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Transparent;
            btnCancel.ButtonStyle = RipButtonStyle.Secondary;
            btnCancel.CornerRadius = 5;
            btnCancel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(242, 242, 245);
            btnCancel.Location = new Point(242, 13);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(84, 32);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Cancel";
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Transparent;
            btnSave.ButtonStyle = RipButtonStyle.Primary;
            btnSave.CornerRadius = 5;
            btnSave.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(334, 13);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(106, 32);
            btnSave.TabIndex = 2;
            btnSave.Text = "Save Track";
            btnSave.Click += btnSave_Click;
            // 
            // ofdCoverArt
            // 
            ofdCoverArt.Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp;*.webp|All Files|*.*";
            ofdCoverArt.Title = "Select Album Cover Image";
            // 
            // TrackEditDlg
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(10, 10, 12);
            ClientSize = new Size(460, 478);
            Controls.Add(ripWindow);
            ForeColor = Color.FromArgb(242, 242, 245);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "TrackEditDlg";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Edit Track Info";
            FormClosed += TrackEditDlg_FormClosed;
            Load += TrackEditDlg_Load;
            ripWindow.ResumeLayout(false);
            pnlBody.ResumeLayout(false);
            pnlBody.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picCover).EndInit();
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private RipWindowContainer ripWindow = null!;
        private Panel pnlBody = null!;
        private Label lblTitle = null!;
        private RipTextBox txtTitle = null!;
        private Label lblArtist = null!;
        private RipTextBox txtArtist = null!;
        private Label lblAlbum = null!;
        private RipTextBox txtAlbum = null!;
        private Label lblGenre = null!;
        private RipTextBox txtGenre = null!;
        private Label lblTrackNum = null!;
        private RipNumericUpDown numTrack = null!;
        private Panel lineCoverDiv = null!;
        private Label lblCoverHdr = null!;
        private PictureBox picCover = null!;
        private RipButton btnUploadCover = null!;
        private RipButton btnClearCover = null!;
        private Label lblCoverSource = null!;
        private RipTextBox txtCoverUrl = null!;
        private Panel pnlFooter = null!;
        private Panel lineFooter = null!;
        private RipButton btnCancel = null!;
        private RipButton btnSave = null!;
        private OpenFileDialog ofdCoverArt = null!;
    }
}