#nullable enable

using System;
using System.Windows.Forms;

namespace Ripify
{
    public partial class ProgressForm : Form
    {
        public ProgressForm()
        {
            InitializeComponent();
        }

        private void ProgressForm_Load(object? sender, EventArgs e)
        {
            try
            {
                if (this.Icon != null)
                    ripWindow.IconImage = this.Icon.ToBitmap();
            }
            catch { }
        }

        public void UpdateStatusText(string text)
        {
            if (IsDisposed || !IsHandleCreated) return;
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => UpdateStatusText(text)));
                return;
            }

            label1.Text = text;
        }

        public void UpdateProgress(int percentage)
        {
            if (IsDisposed || !IsHandleCreated) return;
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => UpdateProgress(percentage)));
                return;
            }

            int clamped = Math.Clamp(percentage, 0, 100);
            nsProgressBar1.Value = clamped;
            lblPercent.Text = $"{clamped}%";
        }

        public void UpdateEstimatedTime(TimeSpan estimatedTime)
        {
            if (estimatedTime <= TimeSpan.Zero)
            {
                UpdateEstimatedTimeText("00:00:00");
                return;
            }

            if (estimatedTime.TotalSeconds < 1.0)
            {
                UpdateEstimatedTimeText("< 1s");
                return;
            }

            UpdateEstimatedTimeText(estimatedTime.ToString(@"hh\:mm\:ss"));
        }

        public void UpdateEstimatedTimeText(string text)
        {
            if (IsDisposed || !IsHandleCreated) return;
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => UpdateEstimatedTimeText(text)));
                return;
            }

            estimatedTimeLbl.Text = text;
        }
    }
}