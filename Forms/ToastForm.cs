#nullable enable

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using Ripify.GUI;
using Timer = System.Windows.Forms.Timer;

namespace Ripify
{
    public partial class ToastForm : Form
    {
        private Timer? _timer;
        private string _message = string.Empty;

        protected override bool ShowWithoutActivation => true;

        public ToastForm()
        {
            InitializeComponent();
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
        }

        public ToastForm(string message, int durationMs = 3000, bool autoClose = true) : this()
        {
            _message = message ?? string.Empty;
            StartPosition = FormStartPosition.Manual;
            Opacity = 0.96;
            ShowInTaskbar = false;
            TopMost = true;
            Cursor = Cursors.Hand;

            if (autoClose)
                StartAutoCloseTimer(durationMs);
        }

        private void StartAutoCloseTimer(int durationMs)
        {
            _timer?.Stop();
            _timer?.Dispose();
            _timer = new Timer { Interval = Math.Max(250, durationMs) };
            _timer.Tick += (_, _) =>
            {
                _timer?.Stop();
                Close();
            };
            _timer.Start();
        }

        public void ShowAt(Point location)
        {
            Location = location;
            Show();
        }

        public void UpdateMessage(string message, int durationMs = 2000)
        {
            _message = message ?? string.Empty;
            Invalidate();
            StartAutoCloseTimer(durationMs);
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _timer?.Stop();
            _timer?.Dispose();
            _timer = null;
            base.OnFormClosing(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            using (SolidBrush bg = new(RipPalette.SurfaceBar))
                g.FillRectangle(bg, ClientRectangle);

            using (SolidBrush accent = new(RipPalette.VinylRedBright))
                g.FillRectangle(accent, 0, 0, 3, Height);

            using (Pen border = new(RipPalette.BorderHairline, 1f))
                g.DrawRectangle(border, 0, 0, Width - 1, Height - 1);

            using Font tagFont = new("Segoe UI", 7.25f, FontStyle.Bold);
            using Font msgFont = new("Segoe UI", 9.25f, FontStyle.Bold);

            RipDraw.Text(g, "RIPIFY", tagFont, new Rectangle(16, 10, Width - 28, 14), RipPalette.VinylRedBright,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

            RipDraw.Text(g, _message, msgFont, new Rectangle(16, 26, Width - 28, Height - 34), RipPalette.TextPrimary,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);
        }
    }
}