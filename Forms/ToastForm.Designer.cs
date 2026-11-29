using System.Drawing;
using System.Windows.Forms;

namespace Ripify
{
    partial class ToastForm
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
            SuspendLayout();
            // 
            // ToastForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 18, 22);
            ClientSize = new Size(340, 68);
            ForeColor = Color.FromArgb(242, 242, 245);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ToastForm";
            Opacity = 0.96D;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            Text = "Ripify";
            TopMost = true;
            ResumeLayout(false);
        }

        #endregion
    }
}