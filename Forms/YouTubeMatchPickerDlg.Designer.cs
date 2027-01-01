#pragma warning disable WFO1000
#nullable enable

using System.Drawing;
using System.Windows.Forms;
using Ripify.GUI;

namespace Ripify
{
    partial class YouTubeMatchPickerDlg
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
            pnlHeader = new Panel();
            lblPrompt = new Label();
            lineHeader = new Panel();
            lstCandidates = new ListBox();
            pnlFooter = new Panel();
            lineFooter = new Panel();
            btnOpen = new RipButton();
            btnCancel = new RipButton();
            btnUse = new RipButton();
            ripWindow.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();
            // 
            // ripWindow
            // 
            ripWindow.BackColor = Color.FromArgb(10, 10, 12);
            ripWindow.Controls.Add(pnlHeader);
            ripWindow.Controls.Add(lstCandidates);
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
            ripWindow.Size = new Size(640, 420);
            ripWindow.SmartBounds = true;
            ripWindow.TabIndex = 0;
            ripWindow.Text = "PICK YOUTUBE MATCH";
            ripWindow.VersionText = "";
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(14, 14, 18);
            pnlHeader.Controls.Add(lblPrompt);
            pnlHeader.Controls.Add(lineHeader);
            pnlHeader.Location = new Point(1, 48);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(638, 42);
            pnlHeader.TabIndex = 0;
            // 
            // lblPrompt
            // 
            lblPrompt.AutoEllipsis = true;
            lblPrompt.BackColor = Color.FromArgb(14, 14, 18);
            lblPrompt.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPrompt.ForeColor = Color.FromArgb(242, 242, 245);
            lblPrompt.Location = new Point(16, 0);
            lblPrompt.Name = "lblPrompt";
            lblPrompt.Size = new Size(606, 41);
            lblPrompt.TabIndex = 0;
            lblPrompt.Text = "Matches";
            lblPrompt.TextAlign = ContentAlignment.MiddleLeft;
            lblPrompt.UseMnemonic = false;
            // 
            // lineHeader
            // 
            lineHeader.BackColor = Color.FromArgb(38, 38, 46);
            lineHeader.Location = new Point(0, 41);
            lineHeader.Name = "lineHeader";
            lineHeader.Size = new Size(638, 1);
            lineHeader.TabIndex = 1;
            // 
            // lstCandidates
            // 
            lstCandidates.BackColor = Color.FromArgb(10, 10, 12);
            lstCandidates.BorderStyle = BorderStyle.None;
            lstCandidates.DrawMode = DrawMode.OwnerDrawFixed;
            lstCandidates.Font = new Font("Segoe UI", 8.75F);
            lstCandidates.ForeColor = Color.FromArgb(242, 242, 245);
            lstCandidates.FormattingEnabled = true;
            lstCandidates.IntegralHeight = false;
            lstCandidates.ItemHeight = 52;
            lstCandidates.Location = new Point(1, 90);
            lstCandidates.Name = "lstCandidates";
            lstCandidates.Size = new Size(638, 272);
            lstCandidates.TabIndex = 1;
            lstCandidates.DrawItem += lstCandidates_DrawItem;
            lstCandidates.SelectedIndexChanged += lstCandidates_SelectedIndexChanged;
            lstCandidates.DoubleClick += lstCandidates_DoubleClick;
            lstCandidates.MouseLeave += lstCandidates_MouseLeave;
            lstCandidates.MouseMove += lstCandidates_MouseMove;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.FromArgb(18, 18, 22);
            pnlFooter.Controls.Add(lineFooter);
            pnlFooter.Controls.Add(btnOpen);
            pnlFooter.Controls.Add(btnCancel);
            pnlFooter.Controls.Add(btnUse);
            pnlFooter.Location = new Point(1, 362);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(638, 57);
            pnlFooter.TabIndex = 2;
            // 
            // lineFooter
            // 
            lineFooter.BackColor = Color.FromArgb(38, 38, 46);
            lineFooter.Location = new Point(0, 0);
            lineFooter.Name = "lineFooter";
            lineFooter.Size = new Size(638, 1);
            lineFooter.TabIndex = 0;
            // 
            // btnOpen
            // 
            btnOpen.BackColor = Color.Transparent;
            btnOpen.ButtonStyle = RipButtonStyle.Ghost;
            btnOpen.CornerRadius = 5;
            btnOpen.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnOpen.ForeColor = Color.FromArgb(242, 242, 245);
            btnOpen.Location = new Point(16, 13);
            btnOpen.Name = "btnOpen";
            btnOpen.Size = new Size(138, 32);
            btnOpen.TabIndex = 1;
            btnOpen.Text = "Open in Browser ↗";
            btnOpen.Click += btnOpen_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Transparent;
            btnCancel.ButtonStyle = RipButtonStyle.Secondary;
            btnCancel.CornerRadius = 5;
            btnCancel.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(242, 242, 245);
            btnCancel.Location = new Point(406, 13);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(86, 32);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "Cancel";
            btnCancel.Click += btnCancel_Click;
            // 
            // btnUse
            // 
            btnUse.BackColor = Color.Transparent;
            btnUse.ButtonStyle = RipButtonStyle.Primary;
            btnUse.CornerRadius = 5;
            btnUse.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnUse.ForeColor = Color.White;
            btnUse.Location = new Point(500, 13);
            btnUse.Name = "btnUse";
            btnUse.Size = new Size(122, 32);
            btnUse.TabIndex = 3;
            btnUse.Text = "Use Selected";
            btnUse.Click += btnUse_Click;
            // 
            // YouTubeMatchPickerDlg
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(10, 10, 12);
            ClientSize = new Size(640, 420);
            Controls.Add(ripWindow);
            ForeColor = Color.FromArgb(242, 242, 245);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "YouTubeMatchPickerDlg";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Pick YouTube Match";
            ripWindow.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private RipWindowContainer ripWindow = null!;
        private Panel pnlHeader = null!;
        private Label lblPrompt = null!;
        private Panel lineHeader = null!;
        private ListBox lstCandidates = null!;
        private Panel pnlFooter = null!;
        private Panel lineFooter = null!;
        private RipButton btnOpen = null!;
        private RipButton btnCancel = null!;
        private RipButton btnUse = null!;
    }
}
