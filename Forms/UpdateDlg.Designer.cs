#pragma warning disable WFO1000

using System.Drawing;
using System.Windows.Forms;
using Ripify.GUI;

namespace Ripify
{
    partial class UpdateDlg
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
            pnlVersionStrip = new Panel();
            lblHeader = new Label();
            lblVersionDiff = new Label();
            lineStripBottom = new Panel();
            txtNotes = new RipNotesView();
            pnlFooter = new Panel();
            lineFooterTop = new Panel();
            lblFooterBrand = new Label();
            btnLater = new RipButton();
            btnDownload = new RipButton();
            ripWindow.SuspendLayout();
            pnlVersionStrip.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();
            // 
            // ripWindow
            // 
            ripWindow.BackColor = Color.FromArgb(10, 10, 12);
            ripWindow.Controls.Add(pnlVersionStrip);
            ripWindow.Controls.Add(txtNotes);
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
            ripWindow.Size = new Size(440, 300);
            ripWindow.SmartBounds = true;
            ripWindow.TabIndex = 0;
            ripWindow.Text = "RIPIFY";
            ripWindow.VersionText = "UPDATE";
            // 
            // pnlVersionStrip
            // 
            pnlVersionStrip.BackColor = Color.FromArgb(14, 14, 18);
            pnlVersionStrip.Controls.Add(lblHeader);
            pnlVersionStrip.Controls.Add(lblVersionDiff);
            pnlVersionStrip.Controls.Add(lineStripBottom);
            pnlVersionStrip.Location = new Point(1, 48);
            pnlVersionStrip.Name = "pnlVersionStrip";
            pnlVersionStrip.Size = new Size(438, 44);
            pnlVersionStrip.TabIndex = 0;
            // 
            // lblHeader
            // 
            lblHeader.AutoEllipsis = true;
            lblHeader.BackColor = Color.FromArgb(14, 14, 18);
            lblHeader.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            lblHeader.ForeColor = Color.FromArgb(242, 242, 245);
            lblHeader.Location = new Point(16, 0);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(168, 43);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Ripify update available";
            lblHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblVersionDiff
            // 
            lblVersionDiff.BackColor = Color.FromArgb(14, 14, 18);
            lblVersionDiff.Font = new Font("Consolas", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblVersionDiff.ForeColor = Color.FromArgb(229, 36, 43);
            lblVersionDiff.Location = new Point(205, 0);
            lblVersionDiff.Name = "lblVersionDiff";
            lblVersionDiff.Size = new Size(217, 43);
            lblVersionDiff.TabIndex = 1;
            lblVersionDiff.Text = "Current: v1.0  /  New: v2.0";
            lblVersionDiff.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lineStripBottom
            // 
            lineStripBottom.BackColor = Color.FromArgb(38, 38, 46);
            lineStripBottom.Location = new Point(0, 43);
            lineStripBottom.Name = "lineStripBottom";
            lineStripBottom.Size = new Size(438, 1);
            lineStripBottom.TabIndex = 2;
            // 
            // txtNotes
            // 
            txtNotes.BackColor = Color.FromArgb(10, 10, 12);
            txtNotes.Font = new Font("Segoe UI", 8.75F);
            txtNotes.ForeColor = Color.FromArgb(148, 148, 163);
            txtNotes.Location = new Point(1, 92);
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(438, 151);
            txtNotes.TabIndex = 1;
            txtNotes.Text = "A newer build of Ripify is now on the GitHub Releases page!";
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.FromArgb(18, 18, 22);
            pnlFooter.Controls.Add(lineFooterTop);
            pnlFooter.Controls.Add(lblFooterBrand);
            pnlFooter.Controls.Add(btnLater);
            pnlFooter.Controls.Add(btnDownload);
            pnlFooter.Location = new Point(1, 243);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(438, 56);
            pnlFooter.TabIndex = 2;
            // 
            // lineFooterTop
            // 
            lineFooterTop.BackColor = Color.FromArgb(38, 38, 46);
            lineFooterTop.Location = new Point(0, 0);
            lineFooterTop.Name = "lineFooterTop";
            lineFooterTop.Size = new Size(438, 1);
            lineFooterTop.TabIndex = 0;
            // 
            // lblFooterBrand
            // 
            lblFooterBrand.BackColor = Color.FromArgb(18, 18, 22);
            lblFooterBrand.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblFooterBrand.ForeColor = Color.FromArgb(94, 94, 108);
            lblFooterBrand.Location = new Point(16, 1);
            lblFooterBrand.Name = "lblFooterBrand";
            lblFooterBrand.Size = new Size(168, 55);
            lblFooterBrand.TabIndex = 1;
            lblFooterBrand.Text = "VOID TECH STUDIOS";
            lblFooterBrand.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnLater
            // 
            btnLater.BackColor = Color.Transparent;
            btnLater.ButtonStyle = RipButtonStyle.Ghost;
            btnLater.CornerRadius = 5;
            btnLater.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnLater.ForeColor = Color.FromArgb(242, 242, 245);
            btnLater.Location = new Point(214, 12);
            btnLater.Name = "btnLater";
            btnLater.Size = new Size(68, 32);
            btnLater.TabIndex = 2;
            btnLater.Text = "Later";
            btnLater.Click += btnLater_Click;
            // 
            // btnDownload
            // 
            btnDownload.BackColor = Color.Transparent;
            btnDownload.ButtonStyle = RipButtonStyle.Primary;
            btnDownload.CornerRadius = 5;
            btnDownload.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnDownload.ForeColor = Color.White;
            btnDownload.Location = new Point(288, 12);
            btnDownload.Name = "btnDownload";
            btnDownload.Size = new Size(134, 32);
            btnDownload.TabIndex = 3;
            btnDownload.Text = "Download ↗";
            btnDownload.Click += btnDownload_Click;
            // 
            // UpdateDlg
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(10, 10, 12);
            ClientSize = new Size(440, 300);
            Controls.Add(ripWindow);
            ForeColor = Color.FromArgb(242, 242, 245);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "UpdateDlg";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Ripify Update Available";
            ripWindow.ResumeLayout(false);
            pnlVersionStrip.ResumeLayout(false);
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private RipWindowContainer ripWindow = null!;
        private Panel pnlVersionStrip = null!;
        private Label lblHeader = null!;
        private Label lblVersionDiff = null!;
        private Panel lineStripBottom = null!;
        private RipNotesView txtNotes = null!;
        private Panel pnlFooter = null!;
        private Panel lineFooterTop = null!;
        private Label lblFooterBrand = null!;
        private RipButton btnLater = null!;
        private RipButton btnDownload = null!;
    }
}