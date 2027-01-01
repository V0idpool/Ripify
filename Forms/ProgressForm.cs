#nullable enable

using System;
using System.Drawing;
using System.Windows.Forms;
using System.ComponentModel;

namespace Ripify
{
    public partial class ProgressForm : Form
    {
        private Bitmap? _iconBitmap;
        private bool _cancelRequested;

        public event EventHandler? CancelRequested;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool AllowCancel
        {
            get => btnCancel.Visible;
            set
            {
                btnCancel.Visible = value;
                btnCancel.Enabled = value && !_cancelRequested;
            }
        }

        public ProgressForm()
        {
            InitializeComponent();
        }

        private void ProgressForm_Load(object? sender, EventArgs e)
        {
            try
            {
                if (this.Icon != null)
                {
                    _iconBitmap?.Dispose();
                    _iconBitmap = this.Icon.ToBitmap();
                    ripWindow.IconImage = _iconBitmap;
                }
            }
            catch { }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape && btnCancel.Visible && btnCancel.Enabled)
            {
                TriggerCancel();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            TriggerCancel();
        }

        private void TriggerCancel()
        {
            if (_cancelRequested) return;
            _cancelRequested = true;
            btnCancel.Enabled = false;
            btnCancel.Text = "Stopping...";
            label1.Text = "Cancelling...";
            CancelRequested?.Invoke(this, EventArgs.Empty);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            ripWindow.IconImage = null;
            _iconBitmap?.Dispose();
            _iconBitmap = null;
            base.OnFormClosed(e);
        }

        private void SafeUpdate(Action action)
        {
            if (IsDisposed || Disposing || !IsHandleCreated) return;
            if (InvokeRequired)
            {
                try
                {
                    BeginInvoke((Action)(() =>
                    {
                        if (IsDisposed || Disposing || !IsHandleCreated) return;
                        action();
                    }));
                }
                catch (ObjectDisposedException) { }
                catch (InvalidOperationException) { }
                return;
            }

            action();
        }

        public void UpdateStatusText(string text)
        {
            SafeUpdate(() => label1.Text = text);
        }

        public void UpdateProgress(int percentage)
        {
            int clamped = Math.Clamp(percentage, 0, 100);
            SafeUpdate(() =>
            {
                nsProgressBar1.Value = clamped;
                lblPercent.Text = $"{clamped}%";
            });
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
            SafeUpdate(() => estimatedTimeLbl.Text = text);
        }
    }
}
