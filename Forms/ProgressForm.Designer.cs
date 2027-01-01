using System.Drawing;
using System.Windows.Forms;
using Ripify.GUI;

namespace Ripify
{
    partial class ProgressForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProgressForm));
            ripWindow = new RipWindowContainer();
            pnlBody = new Panel();
            label1 = new Label();
            lblPercent = new Label();
            nsProgressBar1 = new RipScrubberBar();
            label3 = new Label();
            estimatedTimeLbl = new Label();
            btnCancel = new RipButton();
            ripWindow.SuspendLayout();
            pnlBody.SuspendLayout();
            SuspendLayout();
            // 
            // ripWindow
            // 
            ripWindow.BackColor = Color.FromArgb(10, 10, 12);
            ripWindow.Controls.Add(pnlBody);
            ripWindow.Dock = DockStyle.Fill;
            ripWindow.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            ripWindow.ForeColor = Color.FromArgb(242, 242, 245);
            ripWindow.IconImage = null;
            ripWindow.Location = new Point(0, 0);
            ripWindow.Name = "ripWindow";
            ripWindow.NavDividerX = 0;
            ripWindow.ShowChromeDivider = false;
            ripWindow.ShowCloseButton = false;
            ripWindow.ShowMinimizeButton = false;
            ripWindow.Size = new Size(460, 152);
            ripWindow.SmartBounds = true;
            ripWindow.TabIndex = 0;
            ripWindow.Text = "RIPIFY";
            ripWindow.VersionText = "LOADING";
            // 
            // pnlBody
            // 
            pnlBody.BackColor = Color.FromArgb(10, 10, 12);
            pnlBody.Controls.Add(label1);
            pnlBody.Controls.Add(lblPercent);
            pnlBody.Controls.Add(nsProgressBar1);
            pnlBody.Controls.Add(label3);
            pnlBody.Controls.Add(estimatedTimeLbl);
            pnlBody.Controls.Add(btnCancel);
            pnlBody.Location = new Point(1, 48);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(458, 103);
            pnlBody.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoEllipsis = true;
            label1.BackColor = Color.FromArgb(10, 10, 12);
            label1.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(242, 242, 245);
            label1.Location = new Point(18, 16);
            label1.Name = "label1";
            label1.Size = new Size(360, 19);
            label1.TabIndex = 0;
            label1.Text = "Fetching track list, please wait...";
            // 
            // lblPercent
            // 
            lblPercent.BackColor = Color.FromArgb(10, 10, 12);
            lblPercent.Font = new Font("Consolas", 9.25F, FontStyle.Bold);
            lblPercent.ForeColor = Color.FromArgb(229, 36, 43);
            lblPercent.Location = new Point(382, 16);
            lblPercent.Name = "lblPercent";
            lblPercent.Size = new Size(58, 19);
            lblPercent.TabIndex = 1;
            lblPercent.Text = "0%";
            lblPercent.TextAlign = ContentAlignment.MiddleRight;
            // 
            // nsProgressBar1
            // 
            nsProgressBar1.BackColor = Color.Transparent;
            nsProgressBar1.Location = new Point(18, 44);
            nsProgressBar1.Maximum = 100;
            nsProgressBar1.Minimum = 0;
            nsProgressBar1.Name = "nsProgressBar1";
            nsProgressBar1.Size = new Size(422, 10);
            nsProgressBar1.TabIndex = 2;
            nsProgressBar1.Value = 0;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.FromArgb(10, 10, 12);
            label3.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(148, 148, 163);
            label3.Location = new Point(18, 66);
            label3.Name = "label3";
            label3.Size = new Size(103, 13);
            label3.TabIndex = 3;
            label3.Text = "TIME REMAINING:";
            // 
            // estimatedTimeLbl
            // 
            estimatedTimeLbl.AutoSize = true;
            estimatedTimeLbl.BackColor = Color.FromArgb(10, 10, 12);
            estimatedTimeLbl.Font = new Font("Consolas", 8.5F, FontStyle.Bold);
            estimatedTimeLbl.ForeColor = Color.FromArgb(242, 242, 245);
            estimatedTimeLbl.Location = new Point(124, 65);
            estimatedTimeLbl.Name = "estimatedTimeLbl";
            estimatedTimeLbl.Size = new Size(105, 14);
            estimatedTimeLbl.TabIndex = 4;
            estimatedTimeLbl.Text = "Calculating...";
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Transparent;
            btnCancel.ButtonStyle = RipButtonStyle.Secondary;
            btnCancel.CornerRadius = 4;
            btnCancel.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(242, 242, 245);
            btnCancel.Location = new Point(362, 62);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(78, 26);
            btnCancel.TabIndex = 5;
            btnCancel.Text = "Cancel";
            btnCancel.Click += btnCancel_Click;
            // 
            // ProgressForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(10, 10, 12);
            ClientSize = new Size(460, 152);
            Controls.Add(ripWindow);
            ForeColor = Color.FromArgb(242, 242, 245);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ProgressForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Ripify [Loading Tracks...]";
            TopMost = true;
            Load += ProgressForm_Load;
            ripWindow.ResumeLayout(false);
            pnlBody.ResumeLayout(false);
            pnlBody.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private RipWindowContainer ripWindow = null!;
        private Panel pnlBody = null!;
        private RipScrubberBar nsProgressBar1 = null!;
        private Label lblPercent = null!;
        public Label estimatedTimeLbl = null!;
        public Label label3 = null!;
        public Label label1 = null!;
        private RipButton btnCancel = null!;
    }
}
