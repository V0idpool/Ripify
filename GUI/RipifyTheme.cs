#pragma warning disable WFO1000
#nullable enable

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Ripify.Helpers;

namespace Ripify.GUI
{
    // Theme: RIPVinyl Red Accent
    // Site: https://voidtechstudios.us/
    // Copyright © 2026 Void Tech Studios
    public static class RipPalette
    {
        public static readonly Color BgVinyl = Color.FromArgb(10, 10, 12);
        public static readonly Color SurfaceRowAlt = Color.FromArgb(14, 14, 18);
        public static readonly Color SurfaceBar = Color.FromArgb(18, 18, 22);
        public static readonly Color SurfaceElevated = Color.FromArgb(26, 26, 32);
        public static readonly Color SurfaceHover = Color.FromArgb(34, 34, 42);
        public static readonly Color BorderHairline = Color.FromArgb(38, 38, 46);
        public static readonly Color VinylRed = Color.FromArgb(200, 24, 30);
        public static readonly Color VinylRedBright = Color.FromArgb(229, 36, 43);
        public static readonly Color VinylRedDark = Color.FromArgb(156, 18, 23);
        public static readonly Color VinylRedTint = Color.FromArgb(36, 17, 20);
        public static readonly Color TextPrimary = Color.FromArgb(242, 242, 245);
        public static readonly Color TextSecondary = Color.FromArgb(148, 148, 163);
        public static readonly Color TextMuted = Color.FromArgb(94, 94, 108);
        public static readonly Color StatusOk = Color.FromArgb(34, 197, 94);
        public static readonly Color StatusWarn = Color.FromArgb(245, 158, 11);
    }

    internal static class RipGdi
    {
        public static readonly Font UiRegular8 = new("Segoe UI", 8f, FontStyle.Regular);
        public static readonly Font UiRegular85 = new("Segoe UI", 8.5f, FontStyle.Regular);
        public static readonly Font UiRegular875 = new("Segoe UI", 8.75f, FontStyle.Regular);
        public static readonly Font UiBold725 = new("Segoe UI", 7.25f, FontStyle.Bold);
        public static readonly Font UiBold775 = new("Segoe UI", 7.75f, FontStyle.Bold);
        public static readonly Font UiBold9 = new("Segoe UI", 9f, FontStyle.Bold);
        public static readonly Font UiBold925 = new("Segoe UI", 9.25f, FontStyle.Bold);
        public static readonly Font UiBold10 = new("Segoe UI", 10f, FontStyle.Bold);
        public static readonly Font MonoRegular825 = new("Consolas", 8.25f, FontStyle.Regular);
        public static readonly Font MonoBold775 = new("Consolas", 7.75f, FontStyle.Bold);
        public static readonly Font MonoBold8 = new("Consolas", 8f, FontStyle.Bold);
        public static readonly Font MonoBold825 = new("Consolas", 8.25f, FontStyle.Bold);

        public static readonly SolidBrush BgVinyl = new(RipPalette.BgVinyl);
        public static readonly SolidBrush SurfaceRowAlt = new(RipPalette.SurfaceRowAlt);
        public static readonly SolidBrush SurfaceBar = new(RipPalette.SurfaceBar);
        public static readonly SolidBrush SurfaceElevated = new(RipPalette.SurfaceElevated);
        public static readonly SolidBrush SurfaceHover = new(RipPalette.SurfaceHover);
        public static readonly SolidBrush BorderHairline = new(RipPalette.BorderHairline);
        public static readonly SolidBrush VinylRed = new(RipPalette.VinylRed);
        public static readonly SolidBrush VinylRedBright = new(RipPalette.VinylRedBright);
        public static readonly SolidBrush VinylRedTint = new(RipPalette.VinylRedTint);
        public static readonly SolidBrush StatusOkTint = new(Color.FromArgb(20, 48, 30));
        public static readonly SolidBrush StatusWarnTint = new(Color.FromArgb(52, 38, 16));
        public static readonly SolidBrush StatusErrTint = new(Color.FromArgb(62, 20, 24));
        public static readonly SolidBrush TextMuted = new(RipPalette.TextMuted);
        public static readonly SolidBrush White = new(Color.White);
        public static readonly SolidBrush WaveTrimBand = new(Color.FromArgb(34, RipPalette.VinylRed));
        public static readonly SolidBrush WaveActiveUnplayed = new(Color.FromArgb(165, RipPalette.VinylRed));
        public static readonly SolidBrush WaveDimmed = new(Color.FromArgb(52, 52, 64));
        public static readonly SolidBrush WaveShade = new(Color.FromArgb(130, 8, 8, 10));
        public static readonly SolidBrush MiniWaveUnplayed = new(Color.FromArgb(95, RipPalette.TextSecondary));

        public static readonly Pen BorderHairlinePen = new(RipPalette.BorderHairline, 1f);
        public static readonly Pen RowHairlinePen = new(Color.FromArgb(24, 24, 30), 1f);
        public static readonly Pen WaveMidPen = new(Color.FromArgb(30, 30, 38), 1f);
        public static readonly Pen IdleWavePen = new(RipPalette.BorderHairline, 2f);
        public static readonly Pen PlayedWavePen = new(RipPalette.VinylRedBright, 2f);
        public static readonly Pen PlayheadPen = new(Color.White, 1.5f);
        public static readonly Pen TrimLinePen = new(RipPalette.VinylRedBright, 1.5f);
        public static readonly Pen TrimLineHotPen = new(Color.White, 2f);
        public static readonly Pen IconRingPen = new(Color.FromArgb(140, RipPalette.VinylRed), 1f);
        public static readonly Pen MenuBorderHotPen = new(Color.FromArgb(140, RipPalette.VinylRed), 1f);
        public static readonly Pen ChromeIconPen = new(RipPalette.TextSecondary, 1.5f);
        public static readonly Pen ChromeIconHotPen = new(Color.White, 1.5f);

        public static readonly RipMenuRenderer SharedMenuRenderer = new();
    }

    public static class RipDraw
    {
        public static GraphicsPath RoundedRect(Rectangle rect, int radius)
        {
            GraphicsPath path = new();
            if (rect.Width <= 0 || rect.Height <= 0) return path;

            int r = Math.Max(1, Math.Min(radius, Math.Min(rect.Width / 2, rect.Height / 2)));
            int d = r * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180f, 90f);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270f, 90f);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0f, 90f);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90f, 90f);
            path.CloseFigure();
            return path;
        }

        public static void Text(IDeviceContext dc, string? text, Font font, Rectangle bounds, Color color, TextFormatFlags flags)
        {
            TextRenderer.DrawText(dc, text ?? string.Empty, font, bounds, color, flags | TextFormatFlags.NoPrefix);
        }

        public static void Text(IDeviceContext dc, string? text, Font font, Point pt, Color color)
        {
            TextRenderer.DrawText(dc, text ?? string.Empty, font, new Rectangle(pt.X, pt.Y, 4096, 4096), color,
                TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.NoPrefix);
        }
    }

    public sealed class RipColorTable : ProfessionalColorTable
    {
        public override Color ToolStripDropDownBackground => RipPalette.SurfaceBar;
        public override Color ImageMarginGradientBegin => RipPalette.SurfaceBar;
        public override Color ImageMarginGradientMiddle => RipPalette.SurfaceBar;
        public override Color ImageMarginGradientEnd => RipPalette.SurfaceBar;
        public override Color MenuItemSelected => RipPalette.SurfaceHover;
        public override Color MenuItemSelectedGradientBegin => RipPalette.SurfaceHover;
        public override Color MenuItemSelectedGradientEnd => RipPalette.SurfaceHover;
        public override Color MenuItemBorder => RipPalette.VinylRed;
        public override Color MenuItemPressedGradientBegin => RipPalette.SurfaceElevated;
        public override Color MenuItemPressedGradientEnd => RipPalette.SurfaceElevated;
        public override Color MenuItemPressedGradientMiddle => RipPalette.SurfaceElevated;
        public override Color MenuBorder => RipPalette.BorderHairline;
        public override Color SeparatorDark => RipPalette.BorderHairline;
        public override Color SeparatorLight => RipPalette.SurfaceBar;
    }

    public sealed class RipMenuRenderer : ToolStripProfessionalRenderer
    {
        public RipMenuRenderer() : base(new RipColorTable()) { RoundedEdges = false; }

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            e.Graphics.FillRectangle(RipGdi.SurfaceBar, e.AffectedBounds);
        }

        protected override void OnRenderImageMargin(ToolStripRenderEventArgs e)
        {
            e.Graphics.FillRectangle(RipGdi.SurfaceBar, e.AffectedBounds);
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            e.Graphics.DrawRectangle(RipGdi.BorderHairlinePen, 0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);

            using LinearGradientBrush topEdge = new(
                new Rectangle(1, 1, Math.Max(1, e.ToolStrip.Width - 2), 2),
                RipPalette.VinylRed,
                Color.FromArgb(60, RipPalette.VinylRed),
                0f);
            e.Graphics.FillRectangle(topEdge, 1, 1, Math.Max(1, e.ToolStrip.Width - 2), 2);
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            if (!e.Item.Enabled || (!e.Item.Selected && !e.Item.Pressed)) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new(4, 1, Math.Max(1, e.Item.Width - 9), Math.Max(1, e.Item.Height - 3));
            using GraphicsPath path = RipDraw.RoundedRect(rect, 4);
            e.Graphics.FillPath(RipGdi.VinylRedTint, path);
            e.Graphics.DrawPath(RipGdi.MenuBorderHotPen, path);
            e.Graphics.FillRectangle(RipGdi.VinylRedBright, rect.X + 1, rect.Y + 4, 2, Math.Max(4, rect.Height - 8));
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = e.Item.Enabled
                ? (e.Item.Selected ? Color.White : RipPalette.TextPrimary)
                : RipPalette.TextMuted;
            e.TextFormat |= TextFormatFlags.NoPrefix;
            base.OnRenderItemText(e);
        }

        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            using Pen p = new(RipPalette.BorderHairline, 1f);
            int y = e.Item.Height / 2;
            e.Graphics.DrawLine(p, 10, y, e.Item.Width - 10, y);
        }
    }

    public class RipContextMenuStrip : ContextMenuStrip
    {
        private readonly ToolStripMenuItem _backingMenuItem = new("Recent Links");

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ToolStripMenuItem BackingMenuItem => _backingMenuItem;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool HasBackedItems => _backingMenuItem.DropDownItems.Count > 0;

        [Category("Appearance Ripify"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int MaxDisplayChars { get; set; } = 56;

        public RipContextMenuStrip()
        {
            ApplyStudioStyle();
        }

        public RipContextMenuStrip(IContainer container) : base(container)
        {
            ApplyStudioStyle();
        }

        private void ApplyStudioStyle()
        {
            if (!ReferenceEquals(Renderer, RipGdi.SharedMenuRenderer))
                Renderer = RipGdi.SharedMenuRenderer;
            BackColor = RipPalette.SurfaceBar;
            ForeColor = RipPalette.TextPrimary;
            if (!ReferenceEquals(Font, RipGdi.UiRegular875))
                Font = RipGdi.UiRegular875;
            ShowImageMargin = false;
            ShowCheckMargin = false;
            ShowItemToolTips = true;
            Padding = new Padding(2, 6, 2, 4);
        }

        protected override void OnOpening(CancelEventArgs e)
        {
            if (!ReferenceEquals(Renderer, RipGdi.SharedMenuRenderer))
                Renderer = RipGdi.SharedMenuRenderer;
            base.OnOpening(e);
        }

        public bool ShowBackedItemsBelow(Control anchor, int yOffset = 3)
        {
            if (_backingMenuItem.DropDownItems.Count == 0)
                return false;

            SuspendLayout();
            try
            {
                while (Items.Count > 0)
                {
                    ToolStripItem old = Items[0];
                    Items.RemoveAt(0);
                    old.Dispose();
                }

                foreach (ToolStripItem orig in _backingMenuItem.DropDownItems)
                {
                    if (orig is ToolStripSeparator)
                    {
                        Items.Add(new ToolStripSeparator());
                        continue;
                    }

                    string rawText = orig.Text ?? string.Empty;
                    string displayText = (MaxDisplayChars > 10 && rawText.Length > MaxDisplayChars)
                        ? rawText[..(MaxDisplayChars - 1)] + "…"
                        : rawText;

                    ToolStripItem capturedOrig = orig;
                    var proxy = new ToolStripMenuItem(displayText)
                    {
                        Enabled = orig.Enabled,
                        ToolTipText = rawText,
                        ForeColor = orig.Enabled ? RipPalette.TextPrimary : RipPalette.TextMuted,
                        BackColor = RipPalette.SurfaceBar,
                        Font = Font,
                        Padding = new Padding(6, 4, 8, 4)
                    };
                    proxy.Click += (_, _) => capturedOrig.PerformClick();
                    Items.Add(proxy);
                }
            }
            finally
            {
                ResumeLayout(true);
            }

            ApplyStudioStyle();
            Size menuSize = GetPreferredSize(Size.Empty);
            Rectangle wa = Screen.FromControl(anchor).WorkingArea;

            Point belowLeft = anchor.PointToScreen(new Point(0, anchor.Height + yOffset));
            Point belowRight = anchor.PointToScreen(new Point(anchor.Width, anchor.Height + yOffset));

            int formRight = anchor.FindForm()?.Right ?? wa.Right;
            int maxRight = Math.Min(formRight - 8, wa.Right - 4);

            int x = (belowLeft.X + menuSize.Width > maxRight)
                ? belowRight.X - menuSize.Width
                : belowLeft.X;
            int y = belowLeft.Y;

            x = Math.Clamp(x, wa.Left + 4, Math.Max(wa.Left + 4, wa.Right - menuSize.Width - 4));
            y = Math.Clamp(y, wa.Top + 4, Math.Max(wa.Top + 4, wa.Bottom - menuSize.Height - 4));

            Show(new Point(x, y), ToolStripDropDownDirection.BelowRight);
            return true;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _backingMenuItem.Dispose();
            base.Dispose(disposing);
        }
    }

    public class RipWindowContainer : ContainerControl
    {
        private const int HeaderHeight = 48;

        private Rectangle _closeRect;
        private Rectangle _minRect;
        private Rectangle _dragRect;
        private bool _hoverClose;
        private bool _hoverMin;
        private bool _hasShown;
        private Form? _hookedForm;

        private Image? _iconImage;
        [Category("Appearance Ripify"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Image? IconImage { get => _iconImage; set { _iconImage = value; Invalidate(); } }

        private string _versionText = "v1.0";
        [Category("Appearance Ripify"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string VersionText { get => _versionText; set { _versionText = value ?? string.Empty; Invalidate(); } }

        private int _navDividerX = 166;
        [Category("Appearance Ripify"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int NavDividerX { get => _navDividerX; set { _navDividerX = value; Invalidate(); } }

        private bool _smartBounds = true;
        [Category("Behavior Ripify"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool SmartBounds { get => _smartBounds; set => _smartBounds = value; }

        private bool _showMinimizeButton = true;
        [Category("Appearance Ripify"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool ShowMinimizeButton
        {
            get => _showMinimizeButton;
            set { _showMinimizeButton = value; UpdateChromeButtons(); Invalidate(); }
        }

        private bool _showCloseButton = true;
        [Category("Appearance Ripify"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool ShowCloseButton
        {
            get => _showCloseButton;
            set { _showCloseButton = value; UpdateChromeButtons(); Invalidate(); }
        }

        private bool _showChromeDivider = true;
        [Category("Appearance Ripify"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool ShowChromeDivider
        {
            get => _showChromeDivider;
            set { _showChromeDivider = value; Invalidate(); }
        }

        public RipWindowContainer()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
            Dock = DockStyle.Fill;
            BackColor = RipPalette.BgVinyl;
            ForeColor = RipPalette.TextPrimary;
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            Text = "RIPIFY";
        }

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern nint SendMessage(nint hWnd, int msg, nint wParam, nint lParam);

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HT_CAPTION = 0x2;

        internal static void BeginWindowDrag(Control source)
        {
            Form? form = source.FindForm();
            if (form is null || form.WindowState == FormWindowState.Maximized) return;

            ReleaseCapture();
            SendMessage(form.Handle, WM_NCLBUTTONDOWN, new nint(HT_CAPTION), nint.Zero);

            RipWindowContainer? container = source as RipWindowContainer ?? source.Parent as RipWindowContainer;
            if (container is { SmartBounds: true })
            {
                Rectangle wa = Screen.FromControl(form).WorkingArea;
                int x = Math.Clamp(form.Location.X, wa.X, Math.Max(wa.X, wa.Right - form.Width));
                int y = Math.Clamp(form.Location.Y, wa.Y, Math.Max(wa.Y, wa.Bottom - form.Height));
                form.Location = new Point(x, y);
            }
        }

        protected override void OnParentChanged(EventArgs e)
        {
            if (_hookedForm is not null)
            {
                _hookedForm.Shown -= OnParentFormShown;
                _hookedForm = null;
            }

            base.OnParentChanged(e);
            if (Parent is null) return;

            if (ParentForm is not null && !DesignMode)
            {
                ParentForm.FormBorderStyle = FormBorderStyle.None;
                ParentForm.BackColor = RipPalette.BgVinyl;
                ParentForm.Shown += OnParentFormShown;
                _hookedForm = ParentForm;
            }
        }

        private void OnParentFormShown(object? sender, EventArgs e)
        {
            if (_hasShown || ParentForm is null) return;
            Rectangle wa = Screen.FromControl(ParentForm).WorkingArea;
            Rectangle cb = ParentForm.Bounds;
            ParentForm.Location = new Point(
                wa.Left + (wa.Width - cb.Width) / 2,
                wa.Top + (wa.Height - cb.Height) / 2);
            _hasShown = true;
        }

        private void UpdateChromeButtons()
        {
            int btnW = 36;
            int btnH = 28;
            int btnY = (HeaderHeight - btnH) / 2;

            _closeRect = _showCloseButton
                ? new Rectangle(Width - btnW - 8, btnY, btnW, btnH)
                : Rectangle.Empty;

            if (_showMinimizeButton)
            {
                int minLeft = _showCloseButton ? (_closeRect.Left - btnW - 2) : (Width - btnW - 8);
                _minRect = new Rectangle(minLeft, btnY, btnW, btnH);
            }
            else
            {
                _minRect = Rectangle.Empty;
            }
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            _dragRect = new Rectangle(1, 1, Math.Max(0, Width - 2), HeaderHeight - 1);
            UpdateChromeButtons();
            Invalidate();
            base.OnSizeChanged(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            bool overClose = _showCloseButton && _closeRect.Contains(e.Location);
            bool overMin = _showMinimizeButton && _minRect.Contains(e.Location);

            if (overClose != _hoverClose || overMin != _hoverMin)
            {
                _hoverClose = overClose;
                _hoverMin = overMin;
                Invalidate(new Rectangle(0, 0, Width, HeaderHeight));
            }

            Cursor = (overClose || overMin) ? Cursors.Hand : Cursors.Default;
            base.OnMouseMove(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && ParentForm is not null)
            {
                if (_showCloseButton && _closeRect.Contains(e.Location)) { ParentForm.Close(); return; }
                if (_showMinimizeButton && _minRect.Contains(e.Location)) { ParentForm.WindowState = FormWindowState.Minimized; return; }

                if (_dragRect.Contains(e.Location))
                {
                    BeginWindowDrag(this);
                    return;
                }
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            if (_hoverClose || _hoverMin)
            {
                _hoverClose = false;
                _hoverMin = false;
                Invalidate(new Rectangle(0, 0, Width, HeaderHeight));
            }
            Cursor = Cursors.Default;
            base.OnMouseLeave(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_hookedForm is not null)
                {
                    _hookedForm.Shown -= OnParentFormShown;
                    _hookedForm = null;
                }
                _iconImage?.Dispose();
                _iconImage = null;
            }
            base.Dispose(disposing);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width <= 4 || Height <= 4) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            g.Clear(RipPalette.BgVinyl);

            g.FillRectangle(RipGdi.SurfaceBar, 0, 0, Width, HeaderHeight);

            using (LinearGradientBrush topEdge = new(new Rectangle(0, 0, Math.Max(1, Width), 2), RipPalette.VinylRed, Color.FromArgb(60, RipPalette.VinylRed), 0f))
                g.FillRectangle(topEdge, 0, 0, Width, 2);

            int titleX = 16;
            if (_iconImage is not null)
            {
                int sz = 28;
                Rectangle iconRect = new(14, (HeaderHeight - sz) / 2 + 1, sz, sz);
                GraphicsState st = g.Save();
                using (GraphicsPath circle = new())
                {
                    circle.AddEllipse(iconRect);
                    g.SetClip(circle);
                    g.DrawImage(_iconImage, iconRect);
                }
                g.Restore(st);

                g.DrawEllipse(RipGdi.IconRingPen, iconRect);

                titleX = iconRect.Right + 10;
            }

            string brand = Text.ToUpperInvariant();
            Size brandSz = TextRenderer.MeasureText(g, brand, Font, new Size(200, HeaderHeight), TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            RipDraw.Text(g, brand, Font, new Rectangle(titleX, 1, brandSz.Width + 4, HeaderHeight - 1), RipPalette.TextPrimary,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

            if (!string.IsNullOrWhiteSpace(_versionText))
            {
                int verX = titleX + brandSz.Width + 6;
                RipDraw.Text(g, _versionText, RipGdi.MonoBold775, new Rectangle(verX, 2, 54, HeaderHeight - 1), RipPalette.TextMuted,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }

            if (_navDividerX > 0 && _navDividerX < Width - 120)
                g.DrawLine(RipGdi.BorderHairlinePen, _navDividerX, 13, _navDividerX, HeaderHeight - 13);

            if (_showChromeDivider && (_showMinimizeButton || _showCloseButton))
            {
                int chromeLeft = _showMinimizeButton ? _minRect.Left : _closeRect.Left;
                int chromeDivX = chromeLeft - 8;
                if (chromeDivX > _navDividerX)
                    g.DrawLine(RipGdi.BorderHairlinePen, chromeDivX, 13, chromeDivX, HeaderHeight - 13);
            }

            if (_showMinimizeButton)
            {
                if (_hoverMin)
                {
                    using GraphicsPath mp = RipDraw.RoundedRect(_minRect, 5);
                    g.FillPath(RipGdi.SurfaceHover, mp);
                }
                Pen minPen = _hoverMin ? RipGdi.ChromeIconHotPen : RipGdi.ChromeIconPen;
                int y = _minRect.Y + _minRect.Height / 2 + 2;
                g.DrawLine(minPen, _minRect.X + 12, y, _minRect.Right - 12, y);
            }

            if (_showCloseButton)
            {
                if (_hoverClose)
                {
                    using GraphicsPath cp = RipDraw.RoundedRect(_closeRect, 5);
                    g.FillPath(RipGdi.VinylRed, cp);
                }
                Pen closePen = _hoverClose ? RipGdi.ChromeIconHotPen : RipGdi.ChromeIconPen;
                int cx = _closeRect.X + _closeRect.Width / 2;
                int cy = _closeRect.Y + _closeRect.Height / 2;
                g.DrawLine(closePen, cx - 5, cy - 5, cx + 5, cy + 5);
                g.DrawLine(closePen, cx + 5, cy - 5, cx - 5, cy + 5);
            }

            g.DrawLine(RipGdi.BorderHairlinePen, 0, HeaderHeight - 1, Width, HeaderHeight - 1);
            g.DrawRectangle(RipGdi.BorderHairlinePen, 0, 0, Width - 1, Height - 1);
        }
    }

    [DefaultEvent("Click")]
    public class RipTopTab : Control
    {
        private bool _isHovered;
        private bool _isSelected;

        [Category("Behavior Ripify"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Control? LinkedPanel { get; set; }

        [Category("Appearance Ripify"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool Selected
        {
            get => _isSelected;
            set
            {
                if (_isSelected == value) return;
                _isSelected = value;
                if (_isSelected) ActivateLinkedPanel();
                Invalidate();
            }
        }

        public RipTopTab()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.SupportsTransparentBackColor, true);
            SetStyle(ControlStyles.Selectable, false);
            BackColor = RipPalette.SurfaceBar;
            Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            Size = new Size(74, 45);
            Cursor = Cursors.Hand;
        }

        private void ActivateLinkedPanel()
        {
            if (Parent != null)
            {
                foreach (Control ctrl in Parent.Controls)
                {
                    if (ctrl is RipTopTab other && other != this)
                    {
                        if (other._isSelected) { other._isSelected = false; other.Invalidate(); }
                        if (other.LinkedPanel != null && other.LinkedPanel != LinkedPanel)
                            other.LinkedPanel.Visible = false;
                    }
                }
            }

            if (LinkedPanel != null)
            {
                LinkedPanel.Visible = true;
                LinkedPanel.BringToFront();
            }
        }

        protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }
        protected override void OnMouseEnter(EventArgs e) { _isHovered = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _isHovered = false; Invalidate(); base.OnMouseLeave(e); }
        private bool _leftDown;
        private bool _draggedWindow;
        private Point _mouseDownPt;

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _leftDown = true;
                _draggedWindow = false;
                _mouseDownPt = e.Location;
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (_leftDown && (Math.Abs(e.X - _mouseDownPt.X) >= 6 || Math.Abs(e.Y - _mouseDownPt.Y) >= 6))
            {
                _leftDown = false;
                _draggedWindow = true;
                RipWindowContainer.BeginWindowDrag(this);
                return;
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            _leftDown = false;
            base.OnMouseUp(e);
        }

        protected override void OnClick(EventArgs e)
        {
            if (_draggedWindow)
            {
                _draggedWindow = false;
                return;
            }
            Selected = true;
            base.OnClick(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            using (SolidBrush bg = new(RipPalette.SurfaceBar))
                g.FillRectangle(bg, ClientRectangle);

            Color textCol = _isSelected ? RipPalette.TextPrimary : (_isHovered ? Color.White : RipPalette.TextSecondary);
            RipDraw.Text(g, Text, Font, new Rectangle(0, 1, Width, Height - 3), textCol,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            if (_isSelected)
            {
                using SolidBrush bar = new(RipPalette.VinylRedBright);
                g.FillRectangle(bar, 10, Height - 3, Math.Max(8, Width - 20), 3);
            }
            else if (_isHovered)
            {
                using SolidBrush bar = new(RipPalette.BorderHairline);
                g.FillRectangle(bar, 14, Height - 2, Math.Max(8, Width - 28), 2);
            }
        }
    }

    public enum RipButtonStyle
    {
        Secondary = 0,
        Primary = 1,
        Ghost = 2,
        Danger = 3
    }

    [DefaultEvent("Click")]
    public class RipButton : Control
    {
        private RipButtonStyle _buttonStyle = RipButtonStyle.Secondary;
        [Category("Appearance Ripify"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public RipButtonStyle ButtonStyle { get => _buttonStyle; set { _buttonStyle = value; Invalidate(); } }

        private int _cornerRadius = 5;
        [Category("Appearance Ripify"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int CornerRadius { get => _cornerRadius; set { _cornerRadius = Math.Max(2, value); Invalidate(); } }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public override string Text { get => base.Text; set { base.Text = value; Invalidate(); } }

        private bool _isHovered;
        private bool _isDown;

        public RipButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.SupportsTransparentBackColor, true);
            SetStyle(ControlStyles.Selectable, false);
            BackColor = Color.Transparent;
            ForeColor = RipPalette.TextPrimary;
            Font = new Font("Segoe UI", 8.75f, FontStyle.Bold);
            Size = new Size(100, 32);
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e) { _isHovered = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _isHovered = false; _isDown = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) { _isDown = true; Invalidate(); } base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _isDown = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Cursor = Enabled ? Cursors.Hand : Cursors.Default; Invalidate(); base.OnEnabledChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width <= 4 || Height <= 4) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Rectangle rect = new(0, 0, Width - 1, Height - 1);
            Color fill = Color.Transparent;
            Color border = Color.Transparent;
            Color textCol = RipPalette.TextPrimary;

            if (!Enabled)
            {
                if (_buttonStyle != RipButtonStyle.Ghost)
                {
                    fill = RipPalette.SurfaceBar;
                    border = RipPalette.BorderHairline;
                }
                textCol = RipPalette.TextMuted;
            }
            else
            {
                switch (_buttonStyle)
                {
                    case RipButtonStyle.Primary:
                        fill = _isDown ? RipPalette.VinylRedDark : (_isHovered ? RipPalette.VinylRedBright : RipPalette.VinylRed);
                        border = fill;
                        textCol = Color.White;
                        break;

                    case RipButtonStyle.Secondary:
                        fill = _isDown ? RipPalette.BgVinyl : (_isHovered ? RipPalette.SurfaceHover : RipPalette.SurfaceElevated);
                        border = _isHovered ? Color.FromArgb(140, RipPalette.VinylRed) : RipPalette.BorderHairline;
                        textCol = _isHovered ? Color.White : RipPalette.TextPrimary;
                        break;

                    case RipButtonStyle.Danger:
                        fill = _isDown ? RipPalette.VinylRedDark : (_isHovered ? RipPalette.VinylRed : RipPalette.VinylRedTint);
                        border = _isHovered ? RipPalette.VinylRedBright : Color.FromArgb(110, RipPalette.VinylRed);
                        textCol = _isHovered ? Color.White : Color.FromArgb(255, 138, 142);
                        break;

                    case RipButtonStyle.Ghost:
                        fill = _isDown ? RipPalette.SurfaceElevated : (_isHovered ? RipPalette.SurfaceElevated : Color.Transparent);
                        border = Color.Transparent;
                        textCol = _isHovered ? Color.White : RipPalette.TextSecondary;
                        break;
                }
            }

            if (fill != Color.Transparent || border != Color.Transparent)
            {
                using GraphicsPath path = RipDraw.RoundedRect(rect, _cornerRadius);
                if (fill != Color.Transparent)
                {
                    using SolidBrush bg = new(fill);
                    g.FillPath(bg, path);
                }
                if (border != Color.Transparent)
                {
                    using Pen pen = new(border, 1f);
                    g.DrawPath(pen, path);
                }
            }

            int pressY = (_isDown && Enabled) ? 1 : 0;
            RipDraw.Text(g, Text, Font, new Rectangle(6, pressY, Width - 12, Height), textCol,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }

    [DefaultEvent("Click")]
    public class RipStatusDot : Control
    {
        private Color _dotColor = RipPalette.StatusOk;
        [Category("Appearance Ripify"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color DotColor { get => _dotColor; set { _dotColor = value; Invalidate(); } }

        private bool _isHovered;

        public RipStatusDot()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.SupportsTransparentBackColor, true);
            SetStyle(ControlStyles.Selectable, false);
            BackColor = RipPalette.SurfaceBar;
            Font = new Font("Segoe UI", 8.25f, FontStyle.Bold);
            Size = new Size(106, 28);
            Text = "Cookies";
            Cursor = Cursors.Hand;
        }

        protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }
        protected override void OnMouseEnter(EventArgs e) { _isHovered = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _isHovered = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            using (SolidBrush baseBg = new(RipPalette.SurfaceBar))
                g.FillRectangle(baseBg, ClientRectangle);

            if (_isHovered)
            {
                using GraphicsPath path = RipDraw.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), 5);
                using SolidBrush bg = new(RipPalette.SurfaceElevated);
                g.FillPath(bg, path);
            }

            int dotSz = 7;
            int dotY = (Height - dotSz) / 2;
            using (SolidBrush halo = new(Color.FromArgb(55, _dotColor)))
            using (SolidBrush dot = new(_dotColor))
            {
                g.FillEllipse(halo, 7, dotY - 2, dotSz + 4, dotSz + 4);
                g.FillEllipse(dot, 9, dotY, dotSz, dotSz);
            }

            RipDraw.Text(g, Text, Font, new Rectangle(22, 0, Width - 26, Height),
                _isHovered ? Color.White : RipPalette.TextSecondary,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }

    [DefaultEvent("TextChanged")]
    public class RipTextBox : Control
    {
        public readonly TextBox Base;

        protected override Size DefaultSize => new(300, 34);

        public RipTextBox()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;

            Base = new TextBox
            {
                Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
                BorderStyle = BorderStyle.None,
                ForeColor = RipPalette.TextPrimary,
                BackColor = RipPalette.SurfaceElevated,
                Location = new Point(12, 8)
            };

            Controls.Add(Base);
            Base.TextChanged += (_, _) => { base.Text = Base.Text; };
            Base.KeyDown += (_, e) => { if (e.Control && e.KeyCode == Keys.A) { Base.SelectAll(); e.SuppressKeyPress = true; } };
            Base.Enter += (_, _) => Invalidate();
            Base.Leave += (_, _) => Invalidate();
            UpdateBaseLayout();
        }

        [Category("Appearance Ripify"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string PlaceholderText { get => Base.PlaceholderText; set => Base.PlaceholderText = value ?? string.Empty; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int MaxLength { get => Base.MaxLength; set => Base.MaxLength = value; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool ReadOnly { get => Base.ReadOnly; set => Base.ReadOnly = value; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public override string Text { get => base.Text; set { base.Text = value ?? string.Empty; Base.Text = value ?? string.Empty; } }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public override Font Font { get => base.Font; set { base.Font = value; Base.Font = value; UpdateBaseLayout(); } }

        private void UpdateBaseLayout()
        {
            if (Base == null) return;
            Base.Width = Math.Max(10, Width - 24);
            Height = Math.Max(32, Base.Height + 14);
            Base.Top = Math.Max(4, (Height - Base.Height) / 2);
        }

        protected override void OnResize(EventArgs e) { UpdateBaseLayout(); Invalidate(); base.OnResize(e); }
        protected override void OnMouseDown(MouseEventArgs e) { Base.Focus(); base.OnMouseDown(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width <= 4 || Height <= 4) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new(0, 0, Width - 1, Height - 1);
            using GraphicsPath path = RipDraw.RoundedRect(rect, 5);
            using SolidBrush bg = new(RipPalette.SurfaceElevated);
            using Pen border = new(Base.Focused ? RipPalette.VinylRed : RipPalette.BorderHairline, Base.Focused ? 1.4f : 1f);
            e.Graphics.FillPath(bg, path);
            e.Graphics.DrawPath(border, path);
        }
    }

    public class RipTrackList : ListBox
    {
        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowTheme(nint hWnd, string pszSubAppName, string? pszSubIdList);

        private int _hoverIndex = -1;
        private int _tooltipIndex = -1;
        private readonly ToolTip _rowToolTip = new()
        {
            AutoPopDelay = 8000,
            InitialDelay = 350,
            ReshowDelay = 150,
            ShowAlways = true
        };
        private Font? _cachedBoldTitleFont;
        private Font? _cachedBoldSourceFont;

        public RipTrackList()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            DrawMode = DrawMode.OwnerDrawFixed;
            BorderStyle = BorderStyle.None;
            IntegralHeight = false;
            ItemHeight = 32;
            BackColor = RipPalette.BgVinyl;
            ForeColor = RipPalette.TextPrimary;
            Font = new Font("Segoe UI", 9.25f, FontStyle.Regular);
            SelectionMode = SelectionMode.MultiExtended;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            try { SetWindowTheme(Handle, "DarkMode_Explorer", null); } catch { }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int idx = IndexFromPoint(e.Location);
            if (idx < 0 || idx >= Items.Count) idx = -1;

            if (idx != _hoverIndex)
            {
                int prev = _hoverIndex;
                _hoverIndex = idx;
                if (prev >= 0 && prev < Items.Count) Invalidate(GetItemRectangle(prev));
                if (_hoverIndex >= 0 && _hoverIndex < Items.Count) Invalidate(GetItemRectangle(_hoverIndex));
                UpdateHoverToolTip(_hoverIndex);
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            if (_hoverIndex >= 0 && _hoverIndex < Items.Count)
            {
                int prev = _hoverIndex;
                _hoverIndex = -1;
                Invalidate(GetItemRectangle(prev));
            }
            UpdateHoverToolTip(-1);
            base.OnMouseLeave(e);
        }

        private void UpdateHoverToolTip(int index)
        {
            if (index == _tooltipIndex) return;
            _tooltipIndex = index;

            if (index < 0 || index >= Items.Count || Items[index] is not TrackInfo track || string.IsNullOrWhiteSpace(track.StatusMessage))
            {
                _rowToolTip.SetToolTip(this, string.Empty);
                return;
            }

            _rowToolTip.SetToolTip(this, track.StatusMessage);
        }

        private Font GetTitleFont(bool selected)
        {
            if (!selected) return Font;
            if (!ReferenceEquals(_cachedBoldSourceFont, Font) || _cachedBoldTitleFont == null)
            {
                _cachedBoldTitleFont?.Dispose();
                _cachedBoldTitleFont = new Font(Font.FontFamily, Font.Size, FontStyle.Bold);
                _cachedBoldSourceFont = Font;
            }
            return _cachedBoldTitleFont;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _rowToolTip.Dispose();
                _cachedBoldTitleFont?.Dispose();
                _cachedBoldTitleFont = null;
                _cachedBoldSourceFont = null;
            }
            base.Dispose(disposing);
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            Graphics g = e.Graphics;
            if (e.Index < 0 || e.Index >= Items.Count)
            {
                g.FillRectangle(RipGdi.BgVinyl, e.Bounds);
                return;
            }

            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            bool hovered = e.Index == _hoverIndex && !selected;

            SolidBrush rowBrush = selected
                ? RipGdi.VinylRedTint
                : (hovered ? RipGdi.SurfaceElevated : (e.Index % 2 == 0 ? RipGdi.BgVinyl : RipGdi.SurfaceRowAlt));
            g.FillRectangle(rowBrush, e.Bounds);

            if (selected)
                g.FillRectangle(RipGdi.VinylRedBright, e.Bounds.X, e.Bounds.Y, 3, e.Bounds.Height);

            g.DrawLine(RipGdi.RowHairlinePen, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);

            Rectangle numRect = new(e.Bounds.X + 12, e.Bounds.Y, 32, e.Bounds.Height);
            RipDraw.Text(g, (e.Index + 1).ToString("00"),
                selected ? RipGdi.MonoBold825 : RipGdi.MonoRegular825,
                numRect,
                selected ? RipPalette.VinylRedBright : RipPalette.TextMuted,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter);

            object item = Items[e.Index];
            TrackInfo? trackInfo = item as TrackInfo;
            string titleText;
            string artistText;

            if (trackInfo != null)
            {
                titleText = !string.IsNullOrWhiteSpace(trackInfo.Title) ? trackInfo.Title : trackInfo.ToString();
                artistText = trackInfo.Artist ?? string.Empty;
            }
            else
            {
                string raw = item?.ToString() ?? string.Empty;
                titleText = raw;
                artistText = string.Empty;
                int split = raw.IndexOf(" - ", StringComparison.Ordinal);
                if (split > 0 && split < raw.Length - 3)
                {
                    artistText = raw[..split].Trim();
                    titleText = raw[(split + 3)..].Trim();
                }
            }

            bool hasStatus = trackInfo != null && trackInfo.Status != TrackDownloadStatus.Idle;
            int statusColW = hasStatus ? 76 : 0;
            int rightEdge = e.Bounds.Right - 14;

            if (hasStatus && trackInfo != null)
            {
                (string badgeText, SolidBrush badgeBg, Color badgeFg) = trackInfo.Status switch
                {
                    TrackDownloadStatus.Queued => ("QUEUED", RipGdi.SurfaceElevated, RipPalette.TextMuted),
                    TrackDownloadStatus.Searching => ("SEARCH…", RipGdi.StatusWarnTint, RipPalette.StatusWarn),
                    TrackDownloadStatus.Downloading => ($"{Math.Clamp((int)Math.Round(trackInfo.ProgressPercent), 0, 100)}%", RipGdi.VinylRedTint, RipPalette.VinylRedBright),
                    TrackDownloadStatus.Mastering => ("MASTER…", RipGdi.StatusWarnTint, RipPalette.StatusWarn),
                    TrackDownloadStatus.Done => ("DONE", RipGdi.StatusOkTint, RipPalette.StatusOk),
                    TrackDownloadStatus.Skipped => ("SKIPPED", RipGdi.SurfaceElevated, RipPalette.TextSecondary),
                    TrackDownloadStatus.Failed => ("FAILED", RipGdi.StatusErrTint, RipPalette.VinylRedBright),
                    _ => (string.Empty, RipGdi.SurfaceElevated, RipPalette.TextMuted)
                };

                Rectangle badgeRect = new(rightEdge - statusColW + 8, e.Bounds.Y + 6, statusColW - 8, Math.Max(16, e.Bounds.Height - 12));
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using GraphicsPath bp = RipDraw.RoundedRect(badgeRect, 4);
                g.FillPath(badgeBg, bp);
                g.SmoothingMode = SmoothingMode.Default;

                RipDraw.Text(g, badgeText, RipGdi.UiBold725, badgeRect, badgeFg,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                rightEdge -= statusColW + 6;
            }

            int titleX = numRect.Right + 16;
            bool hasArtistCol = !string.IsNullOrEmpty(artistText) && (rightEdge - titleX) >= 340;
            int artistColW = hasArtistCol ? Math.Min(210, (rightEdge - titleX) / 3) : 0;
            int titleW = Math.Max(40, rightEdge - titleX - artistColW - (hasArtistCol ? 12 : 4));

            RipDraw.Text(g, titleText, GetTitleFont(selected),
                new Rectangle(titleX, e.Bounds.Y, titleW, e.Bounds.Height),
                selected ? Color.White : RipPalette.TextPrimary,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

            if (hasArtistCol)
            {
                Rectangle artistRect = new(rightEdge - artistColW, e.Bounds.Y, artistColW, e.Bounds.Height);
                RipDraw.Text(g, artistText, RipGdi.UiRegular85, artistRect,
                    selected ? Color.FromArgb(225, 195, 198) : RipPalette.TextSecondary,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }
        }
    }

    public class RipScrubberBar : Control
    {
        private int _minimum;
        [Category("Behavior Ripify"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int Minimum
        {
            get => _minimum;
            set { _minimum = Math.Max(0, value); if (_value < _minimum) _value = _minimum; Invalidate(); }
        }

        private int _maximum = 100;
        [Category("Behavior Ripify"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int Maximum
        {
            get => _maximum;
            set { _maximum = Math.Max(_minimum + 1, value); if (_value > _maximum) _value = _maximum; Invalidate(); }
        }

        private int _value;
        [Category("Behavior Ripify"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int Value
        {
            get => _value;
            set { _value = Math.Clamp(value, _minimum, _maximum); Invalidate(); }
        }

        public RipScrubberBar()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.SupportsTransparentBackColor, true);
            SetStyle(ControlStyles.Selectable, false);
            BackColor = Color.Transparent;
            Size = new Size(442, 10);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width <= 6 || Height <= 4) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle outer = new(0, 0, Width - 1, Height - 1);
            int radius = Math.Min(4, Height / 2);

            using GraphicsPath outerPath = RipDraw.RoundedRect(outer, radius);
            using (SolidBrush track = new(RipPalette.BgVinyl))
                g.FillPath(track, outerPath);

            double range = Math.Max(1, _maximum - _minimum);
            int fillW = (int)Math.Round((_value - _minimum) / range * (Width - 2));
            if (fillW > 2)
            {
                Rectangle fillRect = new(1, 1, Math.Min(Width - 2, fillW), Height - 2);
                using GraphicsPath fillPath = RipDraw.RoundedRect(fillRect, Math.Max(1, radius - 1));
                using LinearGradientBrush fill = new(fillRect, RipPalette.VinylRedDark, RipPalette.VinylRedBright, 0f);
                g.FillPath(fill, fillPath);
            }

            using Pen border = new(RipPalette.BorderHairline, 1f);
            g.DrawPath(border, outerPath);
        }
    }

    [DefaultEvent("Click")]
    public class RipLinkRow : Control
    {
        private string _title = "Action";
        [Category("Appearance Ripify"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string Title { get => _title; set { _title = value ?? string.Empty; Invalidate(); } }

        private string _subtitle = "";
        [Category("Appearance Ripify"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string Subtitle { get => _subtitle; set { _subtitle = value ?? string.Empty; Invalidate(); } }

        private string _trailingText = "↗";
        [Category("Appearance Ripify"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string TrailingText { get => _trailingText; set { _trailingText = value ?? string.Empty; Invalidate(); } }

        [Category("Behavior Ripify"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string Url { get; set; } = string.Empty;

        private bool _isHovered;

        public RipLinkRow()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer, true);
            SetStyle(ControlStyles.Selectable, false);
            BackColor = RipPalette.BgVinyl;
            Size = new Size(276, 54);
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e) { _isHovered = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _isHovered = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            if (!string.IsNullOrWhiteSpace(Url))
            {
                try { Process.Start(new ProcessStartInfo(Url) { UseShellExecute = true }); }
                catch (Exception ex) { MessageBox.Show($"Could not open link: {ex.Message}", "Ripify", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            g.FillRectangle(_isHovered ? RipGdi.SurfaceElevated : RipGdi.BgVinyl, ClientRectangle);

            if (_isHovered)
                g.FillRectangle(RipGdi.VinylRedBright, 0, 10, 2, Height - 20);

            g.DrawLine(RipGdi.BorderHairlinePen, 14, Height - 1, Width - 14, Height - 1);

            int textW = Math.Max(20, Width - 48);
            Font titleFont = RipGdi.UiBold9;
            Font subFont = RipGdi.UiRegular8;

            if (string.IsNullOrWhiteSpace(_subtitle))
            {
                RipDraw.Text(g, _title, titleFont, new Rectangle(16, 0, textW, Height),
                    _isHovered ? Color.White : RipPalette.TextPrimary,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }
            else
            {
                RipDraw.Text(g, _title, titleFont, new Rectangle(16, 9, textW, 18),
                    _isHovered ? Color.White : RipPalette.TextPrimary,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                RipDraw.Text(g, _subtitle, subFont, new Rectangle(16, 28, textW, 16),
                    RipPalette.TextSecondary,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }

            if (!string.IsNullOrEmpty(_trailingText))
            {
                RipDraw.Text(g, _trailingText, titleFont, new Rectangle(Width - 32, 0, 22, Height),
                    _isHovered ? RipPalette.VinylRedBright : RipPalette.TextMuted,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }
    }

    public class RipConsoleView : Control
    {
        private sealed class ConsoleEntry
        {
            public required string Timestamp;
            public required string Message;
            public required string PaddedMessage;
            public Color Color;
            public int MeasuredWidth;
            public int CachedHeight;
        }

        private readonly List<ConsoleEntry> _entries = [];
        private const int MaxEntries = 500;
        private int _layoutWidth = -1;
        private int _cachedTotalHeight = 4;
        private bool _layoutDirty = true;

        private int _scrollOffset;
        private int _maxScroll;
        private bool _autoScroll = true;
        private bool _draggingThumb;
        private int _dragStartY;
        private int _dragStartScroll;
        private Rectangle _thumbRect;
        private Rectangle _trackRect;
        private bool _hoverThumb;

        public RipConsoleView()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer, true);
            SetStyle(ControlStyles.Selectable, true);
            BackColor = RipPalette.BgVinyl;
            ForeColor = RipPalette.TextPrimary;
            Font = new Font("Consolas", 8.5f, FontStyle.Regular);
            Size = new Size(520, 440);
        }

        public void AppendLog(string message, Color color)
        {
            string ts = $"[{DateTime.Now:HH:mm:ss}] ";
            bool wasAtBottom = _autoScroll || (_maxScroll - _scrollOffset <= 12);

            _entries.Add(new ConsoleEntry
            {
                Timestamp = ts,
                Message = message,
                PaddedMessage = new string(' ', ts.Length) + message,
                Color = color,
                MeasuredWidth = -1,
                CachedHeight = 0
            });
            if (_entries.Count > MaxEntries)
                _entries.RemoveAt(0);

            _layoutDirty = true;
            _autoScroll = wasAtBottom;
            Invalidate();
        }

        public void CopyAllToClipboard()
        {
            if (_entries.Count == 0) return;
            string all = string.Join(Environment.NewLine, _entries.Select(x => $"{x.Timestamp}{x.Message}"));
            try { Clipboard.SetText(all); } catch { }
        }

        public void Clear()
        {
            _entries.Clear();
            _scrollOffset = 0;
            _maxScroll = 0;
            _cachedTotalHeight = 4;
            _layoutDirty = false;
            _autoScroll = true;
            Invalidate();
        }

        protected override void OnFontChanged(EventArgs e)
        {
            _layoutWidth = -1;
            _layoutDirty = true;
            base.OnFontChanged(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.Control && e.KeyCode == Keys.C) CopyAllToClipboard();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            if (_maxScroll <= 0) return;
            _scrollOffset = Math.Clamp(_scrollOffset + (e.Delta > 0 ? -28 : 28), 0, _maxScroll);
            _autoScroll = _scrollOffset >= _maxScroll - 4;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();
            if (e.Button == MouseButtons.Left && _maxScroll > 0)
            {
                if (_thumbRect.Contains(e.Location))
                {
                    _draggingThumb = true;
                    _dragStartY = e.Y;
                    _dragStartScroll = _scrollOffset;
                    Invalidate();
                }
                else if (_trackRect.Contains(e.Location))
                {
                    float ratio = Math.Clamp((e.Y - _trackRect.Y) / (float)Math.Max(1, _trackRect.Height), 0f, 1f);
                    _scrollOffset = Math.Clamp((int)(ratio * _maxScroll), 0, _maxScroll);
                    _autoScroll = _scrollOffset >= _maxScroll - 4;
                    Invalidate();
                }
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_draggingThumb && _maxScroll > 0)
            {
                int travel = Math.Max(1, _trackRect.Height - _thumbRect.Height);
                _scrollOffset = Math.Clamp(_dragStartScroll + (int)Math.Round(((e.Y - _dragStartY) / (double)travel) * _maxScroll), 0, _maxScroll);
                _autoScroll = _scrollOffset >= _maxScroll - 4;
                Invalidate();
                return;
            }

            bool over = _maxScroll > 0 && _thumbRect.Contains(e.Location);
            if (over != _hoverThumb) { _hoverThumb = over; Cursor = over ? Cursors.Hand : Cursors.Default; Invalidate(); }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (_draggingThumb) { _draggingThumb = false; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width <= 10 || Height <= 10) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(RipPalette.BgVinyl);

            Rectangle viewport = new(14, 10, Width - 28, Height - 20);
            if (viewport.Width <= 10 || viewport.Height <= 10) return;

            int textMaxW = Math.Max(20, viewport.Width - 4);
            if (_layoutDirty || _layoutWidth != textMaxW)
            {
                int total = 4;
                foreach (var entry in _entries)
                {
                    if (entry.MeasuredWidth != textMaxW)
                    {
                        SizeF sz = g.MeasureString(entry.Timestamp + entry.Message, Font, textMaxW);
                        entry.CachedHeight = Math.Max(16, (int)Math.Ceiling(sz.Height) + 2);
                        entry.MeasuredWidth = textMaxW;
                    }
                    total += entry.CachedHeight + 4;
                }
                _cachedTotalHeight = total;
                _layoutWidth = textMaxW;
                _layoutDirty = false;
            }

            int totalH = _cachedTotalHeight;
            _maxScroll = Math.Max(0, totalH - viewport.Height);
            _scrollOffset = _autoScroll ? _maxScroll : Math.Clamp(_scrollOffset, 0, _maxScroll);

            GraphicsState st = g.Save();
            g.SetClip(viewport);

            int curY = viewport.Y - _scrollOffset;

            foreach (var item in _entries)
            {
                int h = item.CachedHeight;
                if (curY > viewport.Bottom) break;
                if (curY + h >= viewport.Top)
                {
                    g.DrawString(item.Timestamp, Font, RipGdi.TextMuted, new PointF(viewport.X, curY));
                    using SolidBrush msgBrush = new(item.Color);
                    g.DrawString(item.PaddedMessage, Font, msgBrush, new RectangleF(viewport.X, curY, textMaxW, h + 4));
                }
                curY += h + 4;
            }

            g.Restore(st);

            if (_maxScroll > 0)
            {
                _trackRect = new Rectangle(Width - 8, 8, 4, Height - 16);
                float ratio = (float)viewport.Height / Math.Max(1, totalH);
                int thumbH = Math.Max(24, (int)(_trackRect.Height * ratio));
                int thumbY = _trackRect.Y + (int)((_scrollOffset / (float)_maxScroll) * Math.Max(1, _trackRect.Height - thumbH));
                _thumbRect = new Rectangle(_trackRect.X, thumbY, _trackRect.Width, thumbH);

                using GraphicsPath tp = RipDraw.RoundedRect(_thumbRect, 2);
                using SolidBrush tb = new((_draggingThumb || _hoverThumb) ? RipPalette.VinylRedBright : RipPalette.BorderHairline);
                g.FillPath(tb, tp);
            }
            else
            {
                _trackRect = Rectangle.Empty;
                _thumbRect = Rectangle.Empty;
            }
        }
    }

    [DefaultEvent("ValueChanged")]
    public class RipNumericUpDown : Control
    {
        public event EventHandler? ValueChanged;

        private decimal _minimum = 1;
        [Category("Data Ripify"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public decimal Minimum
        {
            get => _minimum;
            set { _minimum = value; if (_value < _minimum) Value = _minimum; }
        }

        private decimal _maximum = 10;
        [Category("Data Ripify"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public decimal Maximum
        {
            get => _maximum;
            set { _maximum = Math.Max(_minimum, value); if (_value > _maximum) Value = _maximum; }
        }

        private decimal _value = 1;
        [Category("Data Ripify"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public decimal Value
        {
            get => _value;
            set
            {
                decimal clamped = Math.Clamp(value, _minimum, _maximum);
                if (_value == clamped) return;
                _value = clamped;
                ValueChanged?.Invoke(this, EventArgs.Empty);
                Invalidate();
            }
        }

        private Rectangle _minusRect;
        private Rectangle _plusRect;
        private int _hoverBtn;

        public RipNumericUpDown()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Font = new Font("Consolas", 9.5f, FontStyle.Bold);
            Size = new Size(104, 32);
            Cursor = Cursors.Hand;
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            int bw = 28;
            _minusRect = new Rectangle(2, 2, bw, Math.Max(4, Height - 4));
            _plusRect = new Rectangle(Width - bw - 2, 2, bw, Math.Max(4, Height - 4));
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int h = _minusRect.Contains(e.Location) ? -1 : (_plusRect.Contains(e.Location) ? 1 : 0);
            if (h != _hoverBtn) { _hoverBtn = h; Invalidate(); }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e) { _hoverBtn = 0; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (_minusRect.Contains(e.Location)) Value -= 1;
                else if (_plusRect.Contains(e.Location)) Value += 1;
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            Value += e.Delta > 0 ? 1 : -1;
            base.OnMouseWheel(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width <= 8 || Height <= 8) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Rectangle rect = new(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = RipDraw.RoundedRect(rect, 5))
            using (SolidBrush bg = new(RipPalette.SurfaceElevated))
            using (Pen border = new(RipPalette.BorderHairline, 1f))
            {
                g.FillPath(bg, path);
                g.DrawPath(border, path);
            }

            DrawStepBtn(g, _minusRect, "−", _hoverBtn == -1);
            DrawStepBtn(g, _plusRect, "+", _hoverBtn == 1);

            Rectangle valRect = new(_minusRect.Right, 0, _plusRect.Left - _minusRect.Right, Height);
            RipDraw.Text(g, _value.ToString("0"), Font, valRect, RipPalette.TextPrimary,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private static void DrawStepBtn(Graphics g, Rectangle r, string glyph, bool hover)
        {
            using GraphicsPath p = RipDraw.RoundedRect(r, 4);
            g.FillPath(hover ? RipGdi.VinylRed : RipGdi.SurfaceBar, p);
            RipDraw.Text(g, glyph, RipGdi.UiBold10, r, hover ? Color.White : RipPalette.TextSecondary,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }

    public class RipNotesView : Control
    {
        private readonly record struct NoteBlock(string Text, bool IsHeading, bool IsBullet, bool IsSpacer, int Height);
        private readonly List<NoteBlock> _cachedBlocks = new();
        private int _cachedLayoutWidth = -1;
        private int _cachedTotalHeight;
        private bool _blocksDirty = true;
        private Font? _cachedHeadingFont;
        private Font? _cachedHeadingSourceFont;

        private string _notesText = string.Empty;
        private int _scrollOffset;
        private int _maxScroll;
        private bool _draggingThumb;
        private int _dragStartY;
        private int _dragStartScroll;
        private Rectangle _thumbRect;
        private Rectangle _trackRect;
        private bool _hoverThumb;

        [Category("Appearance Ripify"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public override string Text
        {
            get => _notesText;
            set
            {
                _notesText = value ?? string.Empty;
                _scrollOffset = 0;
                _blocksDirty = true;
                Invalidate();
            }
        }

        public RipNotesView()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer, true);
            SetStyle(ControlStyles.Selectable, true);
            BackColor = RipPalette.BgVinyl;
            ForeColor = RipPalette.TextSecondary;
            Font = new Font("Segoe UI", 8.75f, FontStyle.Regular);
            Size = new Size(438, 151);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.Control && e.KeyCode == Keys.C && !string.IsNullOrEmpty(_notesText))
            {
                try { Clipboard.SetText(_notesText); } catch { }
            }
        }

        protected override void OnFontChanged(EventArgs e)
        {
            _blocksDirty = true;
            _cachedLayoutWidth = -1;
            base.OnFontChanged(e);
        }

        private Font GetHeadingFont()
        {
            if (!ReferenceEquals(_cachedHeadingSourceFont, Font) || _cachedHeadingFont == null)
            {
                _cachedHeadingFont?.Dispose();
                _cachedHeadingFont = new Font(Font.FontFamily, Font.Size, FontStyle.Bold);
                _cachedHeadingSourceFont = Font;
            }
            return _cachedHeadingFont;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _cachedHeadingFont?.Dispose();
                _cachedHeadingFont = null;
                _cachedHeadingSourceFont = null;
            }
            base.Dispose(disposing);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            if (_maxScroll <= 0) return;
            _scrollOffset = Math.Clamp(_scrollOffset + (e.Delta > 0 ? -26 : 26), 0, _maxScroll);
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();
            if (e.Button == MouseButtons.Left && _maxScroll > 0)
            {
                if (_thumbRect.Contains(e.Location))
                {
                    _draggingThumb = true;
                    _dragStartY = e.Y;
                    _dragStartScroll = _scrollOffset;
                    Invalidate();
                }
                else if (_trackRect.Contains(e.Location))
                {
                    float ratio = Math.Clamp((e.Y - _trackRect.Y) / (float)Math.Max(1, _trackRect.Height), 0f, 1f);
                    _scrollOffset = Math.Clamp((int)(ratio * _maxScroll), 0, _maxScroll);
                    Invalidate();
                }
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_draggingThumb && _maxScroll > 0)
            {
                int travel = Math.Max(1, _trackRect.Height - _thumbRect.Height);
                _scrollOffset = Math.Clamp(_dragStartScroll + (int)Math.Round(((e.Y - _dragStartY) / (double)travel) * _maxScroll), 0, _maxScroll);
                Invalidate();
                return;
            }

            bool over = _maxScroll > 0 && _thumbRect.Contains(e.Location);
            if (over != _hoverThumb)
            {
                _hoverThumb = over;
                Cursor = over ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (_draggingThumb) { _draggingThumb = false; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width <= 10 || Height <= 10) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(RipPalette.BgVinyl);

            Rectangle viewport = new(16, 12, Width - 32, Height - 24);
            if (viewport.Width <= 10 || viewport.Height <= 10) return;

            Font headingFont = GetHeadingFont();
            const TextFormatFlags wrapFlags = TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix;

            if (_blocksDirty || _cachedLayoutWidth != viewport.Width)
            {
                _cachedBlocks.Clear();
                string normalized = _notesText.Replace("\r\n", "\n").Replace('\r', '\n');
                string[] rawLines = normalized.Split('\n');
                int total = 0;

                foreach (string line in rawLines)
                {
                    string trimmed = line.Trim();
                    if (trimmed.Length == 0)
                    {
                        _cachedBlocks.Add(new NoteBlock(string.Empty, false, false, true, 7));
                        total += 7;
                        continue;
                    }

                    bool isHeading = trimmed.StartsWith('#');
                    bool isBullet = !isHeading && (trimmed.StartsWith("- ") || trimmed.StartsWith("* ") || trimmed.StartsWith("• "));

                    string clean = trimmed;
                    if (isHeading) clean = clean.TrimStart('#').Trim();
                    else if (isBullet) clean = clean[2..].Trim();

                    clean = clean.Replace("**", string.Empty).Replace("__", string.Empty);

                    int availW = isBullet ? Math.Max(20, viewport.Width - 14) : viewport.Width;
                    Font useFont = isHeading ? headingFont : Font;
                    Size measured = TextRenderer.MeasureText(g, clean, useFont, new Size(availW, int.MaxValue), wrapFlags);
                    int rowH = Math.Max(16, measured.Height) + (isHeading ? 5 : 4);

                    _cachedBlocks.Add(new NoteBlock(clean, isHeading, isBullet, false, rowH));
                    total += rowH;
                }

                _cachedTotalHeight = total;
                _cachedLayoutWidth = viewport.Width;
                _blocksDirty = false;
            }

            int totalH = _cachedTotalHeight;
            _maxScroll = Math.Max(0, totalH - viewport.Height);
            _scrollOffset = Math.Clamp(_scrollOffset, 0, _maxScroll);

            GraphicsState st = g.Save();
            g.SetClip(viewport);

            int curY = viewport.Y - _scrollOffset;

            foreach (var b in _cachedBlocks)
            {
                if (curY > viewport.Bottom) break;
                if (!b.IsSpacer && curY + b.Height >= viewport.Top)
                {
                    if (b.IsBullet)
                    {
                        g.FillEllipse(RipGdi.VinylRedBright, viewport.X + 2, curY + 6, 4, 4);
                        Rectangle r = new(viewport.X + 14, curY, Math.Max(20, viewport.Width - 14), b.Height);
                        TextRenderer.DrawText(g, b.Text, Font, r, RipPalette.TextSecondary, wrapFlags);
                    }
                    else if (b.IsHeading)
                    {
                        Rectangle r = new(viewport.X, curY, viewport.Width, b.Height);
                        TextRenderer.DrawText(g, b.Text, headingFont, r, RipPalette.TextPrimary, wrapFlags);
                    }
                    else
                    {
                        Rectangle r = new(viewport.X, curY, viewport.Width, b.Height);
                        TextRenderer.DrawText(g, b.Text, Font, r, RipPalette.TextSecondary, wrapFlags);
                    }
                }
                curY += b.Height;
            }

            g.Restore(st);

            if (_maxScroll > 0)
            {
                _trackRect = new Rectangle(Width - 8, 10, 4, Height - 20);
                float ratio = (float)viewport.Height / Math.Max(1, totalH);
                int thumbH = Math.Max(22, (int)(_trackRect.Height * ratio));
                int thumbY = _trackRect.Y + (int)((_scrollOffset / (float)_maxScroll) * Math.Max(1, _trackRect.Height - thumbH));
                _thumbRect = new Rectangle(_trackRect.X, thumbY, _trackRect.Width, thumbH);

                using GraphicsPath tp = RipDraw.RoundedRect(_thumbRect, 2);
                using SolidBrush tb = new((_draggingThumb || _hoverThumb) ? RipPalette.VinylRedBright : RipPalette.BorderHairline);
                g.FillPath(tb, tp);
            }
            else
            {
                _trackRect = Rectangle.Empty;
                _thumbRect = Rectangle.Empty;
            }
        }
    }

    public class RipComboBox : ComboBox
    {
        public RipComboBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            DrawMode = DrawMode.OwnerDrawFixed;
            DropDownStyle = ComboBoxStyle.DropDownList;
            BackColor = RipPalette.SurfaceElevated;
            ForeColor = RipPalette.TextPrimary;
            Font = new Font("Segoe UI", 9f, FontStyle.Regular);
            ItemHeight = 24;
            Cursor = Cursors.Hand;
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Cursor = Enabled ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width <= 6 || Height <= 6) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Rectangle rect = new(0, 0, Width - 1, Height - 1);
            Color fill = Enabled ? RipPalette.SurfaceElevated : RipPalette.SurfaceBar;
            Color border = (Focused && Enabled) ? RipPalette.VinylRed : RipPalette.BorderHairline;

            using (GraphicsPath path = RipDraw.RoundedRect(rect, 5))
            using (SolidBrush bg = new(fill))
            using (Pen pen = new(border, (Focused && Enabled) ? 1.4f : 1f))
            {
                g.FillPath(bg, path);
                g.DrawPath(pen, path);
            }

            if (SelectedIndex >= 0)
            {
                Rectangle textRect = new(10, 0, Math.Max(10, Width - 32), Height);
                RipDraw.Text(g, Text, Font, textRect,
                    Enabled ? RipPalette.TextPrimary : RipPalette.TextMuted,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }

            using Pen arrowPen = new(Enabled ? RipPalette.TextSecondary : RipPalette.TextMuted, 1.75f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round
            };
            int ax = Width - 17;
            int ay = Height / 2 - 2;
            g.DrawLine(arrowPen, ax, ay, ax + 4, ay + 4);
            g.DrawLine(arrowPen, ax + 4, ay + 4, ax + 8, ay);
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            using (SolidBrush bg = new(selected ? RipPalette.VinylRedTint : RipPalette.SurfaceBar))
                e.Graphics.FillRectangle(bg, e.Bounds);

            if (selected)
            {
                using SolidBrush accent = new(RipPalette.VinylRedBright);
                e.Graphics.FillRectangle(accent, e.Bounds.X, e.Bounds.Y + 3, 2, Math.Max(4, e.Bounds.Height - 6));
            }

            string text = Items[e.Index]?.ToString() ?? string.Empty;
            Rectangle textRect = new(e.Bounds.X + 10, e.Bounds.Y, Math.Max(10, e.Bounds.Width - 16), e.Bounds.Height);
            RipDraw.Text(e.Graphics, text, Font, textRect,
                selected ? Color.White : RipPalette.TextPrimary,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }

    [DefaultEvent("CheckedChanged")]
    public class RipToggle : Control
    {
        public event EventHandler? CheckedChanged;

        private bool _checked;
        [Category("Appearance Ripify"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool Checked
        {
            get => _checked;
            set
            {
                if (_checked == value) return;
                _checked = value;
                CheckedChanged?.Invoke(this, EventArgs.Empty);
                Invalidate();
            }
        }

        private bool _isHovered;

        public RipToggle()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.SupportsTransparentBackColor, true);
            SetStyle(ControlStyles.Selectable, false);
            BackColor = Color.Transparent;
            Size = new Size(42, 22);
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e) { _isHovered = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _isHovered = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnClick(EventArgs e) { if (Enabled) Checked = !Checked; base.OnClick(e); }
        protected override void OnEnabledChanged(EventArgs e) { Cursor = Enabled ? Cursors.Hand : Cursors.Default; Invalidate(); base.OnEnabledChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width <= 8 || Height <= 8) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new(0, 0, Width - 1, Height - 1);
            int radius = Height / 2;
            Color trackFill = !Enabled
                ? RipPalette.SurfaceBar
                : (_checked ? (_isHovered ? RipPalette.VinylRedBright : RipPalette.VinylRed) : (_isHovered ? RipPalette.SurfaceHover : RipPalette.SurfaceElevated));
            Color border = _checked && Enabled ? RipPalette.VinylRedBright : RipPalette.BorderHairline;

            using (GraphicsPath path = RipDraw.RoundedRect(rect, radius))
            using (SolidBrush bg = new(trackFill))
            using (Pen pen = new(border, 1f))
            {
                g.FillPath(bg, path);
                g.DrawPath(pen, path);
            }

            int pad = 3;
            int knob = Math.Max(6, Height - pad * 2);
            int kx = _checked ? (Width - knob - pad) : pad;
            using SolidBrush kb = new(Enabled ? Color.White : RipPalette.TextMuted);
            g.FillEllipse(kb, kx, pad, knob, knob);
        }
    }

    public class RipWaveformControl : Control
    {
        public event EventHandler<double>? SeekRequested;
        public event EventHandler? TrimRangeChanged;

        private float[] _peaks = Array.Empty<float>();
        private double _durationSeconds;
        private double _positionSeconds;
        private double _trimStartSeconds;
        private double _trimEndSeconds;

        private enum DragMode { None, Seek, TrimStart, TrimEnd }
        private DragMode _dragMode = DragMode.None;
        private bool _hoverStart;
        private bool _hoverEnd;

        private Bitmap? _baseWaveCache;
        private Bitmap? _playedWaveCache;
        private Size _cacheSize;
        private int _cacheStartX = -1;
        private int _cacheEndX = -1;
        private float[]? _cachePeaksRef;

        private const int PadX = 12;
        private const int FooterH = 22;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public double DurationSeconds
        {
            get => _durationSeconds;
            set
            {
                _durationSeconds = Math.Max(0, value);
                _positionSeconds = Math.Clamp(_positionSeconds, 0, _durationSeconds);
                _trimStartSeconds = 0;
                _trimEndSeconds = _durationSeconds;
                Invalidate();
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public double PositionSeconds
        {
            get => _positionSeconds;
            set
            {
                double clamped = _durationSeconds > 0 ? Math.Clamp(value, 0, _durationSeconds) : 0;
                if (Math.Abs(_positionSeconds - clamped) < 0.01) return;
                _positionSeconds = clamped;
                Invalidate();
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public double TrimStartSeconds
        {
            get => _trimStartSeconds;
            set
            {
                double maxStart = Math.Max(0, _trimEndSeconds - 0.5);
                double clamped = Math.Clamp(value, 0, maxStart);
                if (Math.Abs(_trimStartSeconds - clamped) < 0.01) return;
                _trimStartSeconds = clamped;
                Invalidate();
                TrimRangeChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public double TrimEndSeconds
        {
            get => _trimEndSeconds;
            set
            {
                double minEnd = Math.Min(_durationSeconds, _trimStartSeconds + 0.5);
                double clamped = Math.Clamp(value, minEnd, _durationSeconds);
                if (Math.Abs(_trimEndSeconds - clamped) < 0.01) return;
                _trimEndSeconds = clamped;
                Invalidate();
                TrimRangeChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public bool HasActiveTrim =>
            _durationSeconds > 0.5 && (_trimStartSeconds > 0.05 || _trimEndSeconds < _durationSeconds - 0.05);

        public RipWaveformControl()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer, true);
            SetStyle(ControlStyles.Selectable, false);
            BackColor = RipPalette.BgVinyl;
            Size = new Size(786, 114);
        }

        public void SetWaveform(float[]? peaks, double durationSeconds)
        {
            _peaks = peaks ?? Array.Empty<float>();
            _durationSeconds = Math.Max(0, durationSeconds);
            _positionSeconds = 0;
            _trimStartSeconds = 0;
            _trimEndSeconds = _durationSeconds;
            Invalidate();
            TrimRangeChanged?.Invoke(this, EventArgs.Empty);
        }

        public void ResetTrim()
        {
            _trimStartSeconds = 0;
            _trimEndSeconds = _durationSeconds;
            Invalidate();
            TrimRangeChanged?.Invoke(this, EventArgs.Empty);
        }

        public void Clear()
        {
            _peaks = Array.Empty<float>();
            _durationSeconds = 0;
            _positionSeconds = 0;
            _trimStartSeconds = 0;
            _trimEndSeconds = 0;
            DisposeWaveCache();
            Invalidate();
        }

        private void DisposeWaveCache()
        {
            _baseWaveCache?.Dispose();
            _baseWaveCache = null;
            _playedWaveCache?.Dispose();
            _playedWaveCache = null;
            _cachePeaksRef = null;
            _cacheSize = Size.Empty;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) DisposeWaveCache();
            base.Dispose(disposing);
        }

        private void EnsureWaveCache(Rectangle wave, int startRel, int endRel)
        {
            if (_baseWaveCache != null &&
                _playedWaveCache != null &&
                _cacheSize == wave.Size &&
                _cacheStartX == startRel &&
                _cacheEndX == endRel &&
                ReferenceEquals(_cachePeaksRef, _peaks))
            {
                return;
            }

            DisposeWaveCache();
            if (wave.Width <= 0 || wave.Height <= 0 || _peaks.Length == 0)
                return;

            _baseWaveCache = new Bitmap(wave.Width, wave.Height);
            _playedWaveCache = new Bitmap(wave.Width, wave.Height);

            using Graphics gb = Graphics.FromImage(_baseWaveCache);
            using Graphics gp = Graphics.FromImage(_playedWaveCache);

            gb.Clear(RipPalette.SurfaceRowAlt);
            gp.Clear(RipPalette.SurfaceRowAlt);

            int midY = wave.Height / 2;
            gb.DrawLine(RipGdi.WaveMidPen, 0, midY, wave.Width, midY);
            gp.DrawLine(RipGdi.WaveMidPen, 0, midY, wave.Width, midY);

            if (endRel > startRel)
            {
                gb.FillRectangle(RipGdi.WaveTrimBand, startRel, 0, endRel - startRel, wave.Height);
                gp.FillRectangle(RipGdi.WaveTrimBand, startRel, 0, endRel - startRel, wave.Height);
            }

            int maxHalfH = Math.Max(4, wave.Height / 2 - 4);
            const int barStep = 3;
            int barCount = Math.Max(1, wave.Width / barStep);

            for (int i = 0; i < barCount; i++)
            {
                int x = i * barStep;
                int peakIdx = Math.Clamp((int)((i / (double)barCount) * _peaks.Length), 0, _peaks.Length - 1);
                float amp = Math.Clamp(_peaks[peakIdx], 0.03f, 1.0f);
                int halfH = Math.Max(2, (int)Math.Round(amp * maxHalfH));

                bool insideTrim = x >= startRel && x <= endRel;
                gb.FillRectangle(insideTrim ? RipGdi.WaveActiveUnplayed : RipGdi.WaveDimmed, x, midY - halfH, 2, halfH * 2);
                if (insideTrim)
                    gp.FillRectangle(RipGdi.VinylRedBright, x, midY - halfH, 2, halfH * 2);
            }

            if (startRel > 0)
                gb.FillRectangle(RipGdi.WaveShade, 0, 0, startRel, wave.Height);
            if (endRel < wave.Width)
                gb.FillRectangle(RipGdi.WaveShade, endRel, 0, wave.Width - endRel, wave.Height);

            _cacheSize = wave.Size;
            _cacheStartX = startRel;
            _cacheEndX = endRel;
            _cachePeaksRef = _peaks;
        }

        private Rectangle GetWaveArea() =>
            new(PadX, 8, Math.Max(10, Width - PadX * 2), Math.Max(16, Height - FooterH - 12));

        private int TimeToX(double seconds, Rectangle waveRect)
        {
            if (_durationSeconds <= 0) return waveRect.Left;
            double ratio = Math.Clamp(seconds / _durationSeconds, 0.0, 1.0);
            return waveRect.Left + (int)Math.Round(ratio * waveRect.Width);
        }

        private double XToTime(int x, Rectangle waveRect)
        {
            if (_durationSeconds <= 0 || waveRect.Width <= 0) return 0;
            double ratio = Math.Clamp((x - waveRect.Left) / (double)waveRect.Width, 0.0, 1.0);
            return ratio * _durationSeconds;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left || _durationSeconds <= 0) return;

            Rectangle wave = GetWaveArea();
            int startX = TimeToX(_trimStartSeconds, wave);
            int endX = TimeToX(_trimEndSeconds, wave);

            if (Math.Abs(e.X - startX) <= 8)
                _dragMode = DragMode.TrimStart;
            else if (Math.Abs(e.X - endX) <= 8)
                _dragMode = DragMode.TrimEnd;
            else if (wave.Contains(e.Location))
            {
                _dragMode = DragMode.Seek;
                double t = XToTime(e.X, wave);
                _positionSeconds = t;
                Invalidate();
                SeekRequested?.Invoke(this, t);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_durationSeconds <= 0)
            {
                Cursor = Cursors.Default;
                return;
            }

            Rectangle wave = GetWaveArea();

            if (_dragMode == DragMode.TrimStart)
            {
                double t = XToTime(e.X, wave);
                _trimStartSeconds = Math.Clamp(t, 0, Math.Max(0, _trimEndSeconds - 0.5));
                Invalidate();
                TrimRangeChanged?.Invoke(this, EventArgs.Empty);
                return;
            }

            if (_dragMode == DragMode.TrimEnd)
            {
                double t = XToTime(e.X, wave);
                _trimEndSeconds = Math.Clamp(t, Math.Min(_durationSeconds, _trimStartSeconds + 0.5), _durationSeconds);
                Invalidate();
                TrimRangeChanged?.Invoke(this, EventArgs.Empty);
                return;
            }

            if (_dragMode == DragMode.Seek)
            {
                double t = XToTime(e.X, wave);
                _positionSeconds = t;
                Invalidate();
                SeekRequested?.Invoke(this, t);
                return;
            }

            int startX = TimeToX(_trimStartSeconds, wave);
            int endX = TimeToX(_trimEndSeconds, wave);
            bool hs = Math.Abs(e.X - startX) <= 8 && e.Y <= wave.Bottom + 4;
            bool he = !hs && Math.Abs(e.X - endX) <= 8 && e.Y <= wave.Bottom + 4;

            if (hs != _hoverStart || he != _hoverEnd)
            {
                _hoverStart = hs;
                _hoverEnd = he;
                Invalidate();
            }

            Cursor = (hs || he) ? Cursors.SizeWE : (wave.Contains(e.Location) ? Cursors.Hand : Cursors.Default);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _dragMode = DragMode.None;
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_dragMode == DragMode.None && (_hoverStart || _hoverEnd))
            {
                _hoverStart = false;
                _hoverEnd = false;
                Invalidate();
            }
        }

        private static string FormatTime(double sec)
        {
            if (sec < 0) sec = 0;
            TimeSpan ts = TimeSpan.FromSeconds(sec);
            return ts.TotalHours >= 1
                ? $"{(int)ts.TotalHours}:{ts.Minutes:00}:{ts.Seconds:00}"
                : $"{ts.Minutes:00}:{ts.Seconds:00}.{ts.Milliseconds / 100}";
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width <= 20 || Height <= 20) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(RipPalette.BgVinyl);

            Rectangle wave = GetWaveArea();

            if (_durationSeconds <= 0 || _peaks.Length == 0)
            {
                g.FillRectangle(RipGdi.SurfaceRowAlt, wave);
                g.DrawLine(RipGdi.WaveMidPen, wave.Left, wave.Top + wave.Height / 2, wave.Right, wave.Top + wave.Height / 2);
                RipDraw.Text(g, "Load an audio file (MP3, WAV, FLAC, M4A, OPUS) to inspect waveform, trim, tag, or apply FFmpeg FX",
                    RipGdi.UiRegular875, wave, RipPalette.TextMuted,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }
            else
            {
                int startX = TimeToX(_trimStartSeconds, wave);
                int endX = TimeToX(_trimEndSeconds, wave);
                int playX = TimeToX(_positionSeconds, wave);

                EnsureWaveCache(wave, startX - wave.Left, endX - wave.Left);

                if (_baseWaveCache != null)
                {
                    g.DrawImageUnscaled(_baseWaveCache, wave.Left, wave.Top);

                    int playedLeft = Math.Max(wave.Left, startX);
                    int playedRight = Math.Min(endX, playX + 1);
                    if (_playedWaveCache != null && playedRight > playedLeft)
                    {
                        GraphicsState st = g.Save();
                        g.SetClip(new Rectangle(playedLeft, wave.Top, playedRight - playedLeft, wave.Height));
                        g.DrawImageUnscaled(_playedWaveCache, wave.Left, wave.Top);
                        g.Restore(st);
                    }
                }

                DrawTrimHandle(g, startX, wave, isStart: true, highlight: _hoverStart || _dragMode == DragMode.TrimStart);
                DrawTrimHandle(g, endX, wave, isStart: false, highlight: _hoverEnd || _dragMode == DragMode.TrimEnd);
                g.DrawLine(RipGdi.PlayheadPen, playX, wave.Top, playX, wave.Bottom);

                int fy = wave.Bottom + 4;
                int fh = FooterH - 4;
                RipDraw.Text(g, $"IN  {FormatTime(_trimStartSeconds)}", RipGdi.MonoBold8,
                    new Rectangle(wave.Left, fy, 130, fh), RipPalette.TextSecondary,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

                string midLabel = $"{FormatTime(_positionSeconds)} / {FormatTime(_durationSeconds)}   (KEEP: {FormatTime(_trimEndSeconds - _trimStartSeconds)})";
                RipDraw.Text(g, midLabel, RipGdi.MonoBold8,
                    new Rectangle(wave.Left + 130, fy, Math.Max(40, wave.Width - 260), fh), RipPalette.TextPrimary,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                RipDraw.Text(g, $"OUT  {FormatTime(_trimEndSeconds)}", RipGdi.MonoBold8,
                    new Rectangle(wave.Right - 130, fy, 130, fh), RipPalette.TextSecondary,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            }

            g.DrawRectangle(RipGdi.BorderHairlinePen, wave.X, wave.Y, wave.Width - 1, wave.Height - 1);
            g.DrawLine(RipGdi.BorderHairlinePen, 0, Height - 1, Width, Height - 1);
        }

        private static void DrawTrimHandle(Graphics g, int x, Rectangle wave, bool isStart, bool highlight)
        {
            g.DrawLine(highlight ? RipGdi.TrimLineHotPen : RipGdi.TrimLinePen, x, wave.Top, x, wave.Bottom);

            Point[] tab = isStart
                ? new[] { new Point(x, wave.Top), new Point(x + 8, wave.Top), new Point(x, wave.Top + 8) }
                : new[] { new Point(x, wave.Top), new Point(x - 8, wave.Top), new Point(x, wave.Top + 8) };
            g.FillPolygon(highlight ? RipGdi.White : RipGdi.VinylRedBright, tab);
        }
    }

    [DefaultEvent("ValueChanged")]
    public class RipSlider : Control
    {
        public event EventHandler? ValueChanged;

        private int _minimum;
        [Category("Data Ripify"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int Minimum
        {
            get => _minimum;
            set
            {
                _minimum = value;
                if (_maximum < _minimum) _maximum = _minimum + 1;
                if (_value < _minimum) Value = _minimum;
                Invalidate();
            }
        }

        private int _maximum = 100;
        [Category("Data Ripify"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int Maximum
        {
            get => _maximum;
            set
            {
                _maximum = Math.Max(_minimum + 1, value);
                if (_value > _maximum) Value = _maximum;
                Invalidate();
            }
        }

        private int _value = 85;
        [Category("Data Ripify"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int Value
        {
            get => _value;
            set
            {
                int clamped = Math.Clamp(value, _minimum, _maximum);
                if (_value == clamped) return;
                _value = clamped;
                ValueChanged?.Invoke(this, EventArgs.Empty);
                Invalidate();
            }
        }

        private bool _dragging;
        private bool _hovered;

        public RipSlider()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.SupportsTransparentBackColor, true);
            SetStyle(ControlStyles.Selectable, false);
            BackColor = Color.Transparent;
            Size = new Size(76, 22);
            Cursor = Cursors.Hand;
        }

        private void UpdateFromX(int mouseX)
        {
            const int pad = 6;
            int trackW = Math.Max(1, Width - pad * 2);
            double ratio = Math.Clamp((mouseX - pad) / (double)trackW, 0.0, 1.0);
            Value = _minimum + (int)Math.Round(ratio * (_maximum - _minimum));
        }

        protected override void OnMouseEnter(EventArgs e) { _hovered = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hovered = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (Enabled && e.Button == MouseButtons.Left)
            {
                _dragging = true;
                Capture = true;
                UpdateFromX(e.X);
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (_dragging) UpdateFromX(e.X);
            base.OnMouseMove(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (_dragging)
            {
                _dragging = false;
                Capture = false;
                Invalidate();
            }
            base.OnMouseUp(e);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            if (Enabled) Value += e.Delta > 0 ? 5 : -5;
            base.OnMouseWheel(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width <= 14 || Height <= 8) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            const int pad = 6;
            int trackH = 4;
            int trackY = (Height - trackH) / 2;
            int trackW = Math.Max(4, Width - pad * 2);
            Rectangle trackRect = new(pad, trackY, trackW, trackH);

            using (GraphicsPath tp = RipDraw.RoundedRect(trackRect, 2))
            using (SolidBrush tb = new(RipPalette.SurfaceElevated))
                g.FillPath(tb, tp);

            double ratio = (_value - _minimum) / (double)Math.Max(1, _maximum - _minimum);
            int fillW = (int)Math.Round(ratio * trackW);
            if (fillW > 1)
            {
                Rectangle fillRect = new(pad, trackY, Math.Min(trackW, fillW), trackH);
                using GraphicsPath fp = RipDraw.RoundedRect(fillRect, 2);
                using SolidBrush fb = new(Enabled ? RipPalette.VinylRedBright : RipPalette.TextMuted);
                g.FillPath(fb, fp);
            }

            int knobSz = (_dragging || _hovered) ? 11 : 9;
            int kx = pad + fillW - knobSz / 2;
            int ky = (Height - knobSz) / 2;
            using SolidBrush kb = new(Enabled ? Color.White : RipPalette.TextMuted);
            g.FillEllipse(kb, kx, ky, knobSz, knobSz);
        }
    }

    [DefaultEvent("SeekRequested")]
    public class RipMiniWaveform : Control
    {
        public event EventHandler<double>? SeekRequested;

        private float[] _peaks = Array.Empty<float>();
        private double _durationSeconds;
        private double _positionSeconds;
        private bool _isLoading;
        private bool _dragging;

        private Bitmap? _baseCache;
        private Bitmap? _playedCache;
        private Size _cacheSize;
        private float[]? _cachePeaksRef;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public double DurationSeconds => _durationSeconds;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public double PositionSeconds
        {
            get => _positionSeconds;
            set
            {
                double clamped = _durationSeconds > 0 ? Math.Clamp(value, 0, _durationSeconds) : 0;
                if (Math.Abs(_positionSeconds - clamped) < 0.02) return;
                _positionSeconds = clamped;
                Invalidate();
            }
        }

        public RipMiniWaveform()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer, true);
            SetStyle(ControlStyles.Selectable, false);
            BackColor = RipPalette.SurfaceBar;
            Size = new Size(340, 30);
            Cursor = Cursors.Hand;
        }

        public void SetLoading(bool loading)
        {
            _isLoading = loading;
            if (loading)
            {
                _peaks = Array.Empty<float>();
                _durationSeconds = 0;
                _positionSeconds = 0;
            }
            Invalidate();
        }

        public void SetDurationOnly(double durationSeconds)
        {
            _isLoading = false;
            _peaks = Array.Empty<float>();
            _durationSeconds = Math.Max(0, durationSeconds);
            _positionSeconds = 0;
            DisposeCache();
            Invalidate();
        }

        public void SetWaveform(float[]? peaks, double durationSeconds, bool preservePosition = false)
        {
            _isLoading = false;
            _peaks = peaks ?? Array.Empty<float>();
            _durationSeconds = Math.Max(0, durationSeconds);
            if (preservePosition && _durationSeconds > 0)
                _positionSeconds = Math.Clamp(_positionSeconds, 0, _durationSeconds);
            else
                _positionSeconds = 0;
            Invalidate();
        }

        public void Clear()
        {
            _isLoading = false;
            _peaks = Array.Empty<float>();
            _durationSeconds = 0;
            _positionSeconds = 0;
            DisposeCache();
            Invalidate();
        }

        private void DisposeCache()
        {
            _baseCache?.Dispose();
            _baseCache = null;
            _playedCache?.Dispose();
            _playedCache = null;
            _cachePeaksRef = null;
            _cacheSize = Size.Empty;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) DisposeCache();
            base.Dispose(disposing);
        }

        private void EnsureCache(Size innerSize)
        {
            if (_baseCache != null && _playedCache != null && _cacheSize == innerSize && ReferenceEquals(_cachePeaksRef, _peaks))
                return;

            DisposeCache();
            if (innerSize.Width <= 0 || innerSize.Height <= 0 || _peaks.Length == 0)
                return;

            _baseCache = new Bitmap(innerSize.Width, innerSize.Height);
            _playedCache = new Bitmap(innerSize.Width, innerSize.Height);

            using Graphics gb = Graphics.FromImage(_baseCache);
            using Graphics gp = Graphics.FromImage(_playedCache);
            gb.Clear(RipPalette.BgVinyl);
            gp.Clear(RipPalette.BgVinyl);

            int midY = innerSize.Height / 2;
            int maxHalfH = Math.Max(2, innerSize.Height / 2 - 1);
            const int step = 3;
            int bars = Math.Max(1, innerSize.Width / step);

            for (int i = 0; i < bars; i++)
            {
                int x = i * step;
                int idx = Math.Clamp((int)((i / (double)bars) * _peaks.Length), 0, _peaks.Length - 1);
                float amp = Math.Clamp(_peaks[idx], 0.08f, 1.0f);
                int halfH = Math.Max(1, (int)Math.Round(amp * maxHalfH));
                gb.FillRectangle(RipGdi.MiniWaveUnplayed, x, midY - halfH, 2, halfH * 2);
                gp.FillRectangle(RipGdi.VinylRedBright, x, midY - halfH, 2, halfH * 2);
            }

            _cacheSize = innerSize;
            _cachePeaksRef = _peaks;
        }

        private double XToTime(int x)
        {
            if (_durationSeconds <= 0 || Width <= 8) return 0;
            double ratio = Math.Clamp((x - 4) / (double)(Width - 8), 0.0, 1.0);
            return ratio * _durationSeconds;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (!Enabled || e.Button != MouseButtons.Left || _durationSeconds <= 0) return;

            _dragging = true;
            Capture = true;
            double t = XToTime(e.X);
            _positionSeconds = t;
            Invalidate();
            SeekRequested?.Invoke(this, t);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_dragging && _durationSeconds > 0)
            {
                double t = XToTime(e.X);
                _positionSeconds = t;
                Invalidate();
                SeekRequested?.Invoke(this, t);
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (_dragging)
            {
                _dragging = false;
                Capture = false;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width <= 12 || Height <= 8) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Rectangle outer = new(0, 0, Width - 1, Height - 1);
            using GraphicsPath path = RipDraw.RoundedRect(outer, 4);
            g.FillPath(RipGdi.BgVinyl, path);

            Rectangle inner = new(4, 3, Math.Max(4, Width - 8), Math.Max(4, Height - 6));

            if (_isLoading)
            {
                RipDraw.Text(g, "Loading audio preview...", RipGdi.UiBold775, inner, RipPalette.TextSecondary,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
            else if (_durationSeconds <= 0)
            {
                int midY = Height / 2;
                g.DrawLine(RipGdi.IdleWavePen, inner.Left + 4, midY, inner.Right - 4, midY);
            }
            else if (_peaks.Length == 0)
            {
                double playRatio = Math.Clamp(_positionSeconds / _durationSeconds, 0.0, 1.0);
                int playX = inner.Left + (int)Math.Round(playRatio * inner.Width);
                int midY = Height / 2;
                g.DrawLine(RipGdi.IdleWavePen, inner.Left + 2, midY, inner.Right - 2, midY);
                if (playX > inner.Left + 2)
                    g.DrawLine(RipGdi.PlayedWavePen, inner.Left + 2, midY, Math.Min(inner.Right - 2, playX), midY);
                g.DrawLine(RipGdi.PlayheadPen, playX, inner.Top + 2, playX, inner.Bottom - 2);
            }
            else
            {
                EnsureCache(inner.Size);
                double playRatio = Math.Clamp(_positionSeconds / _durationSeconds, 0.0, 1.0);
                int playX = inner.Left + (int)Math.Round(playRatio * inner.Width);

                if (_baseCache != null)
                {
                    g.DrawImageUnscaled(_baseCache, inner.Left, inner.Top);
                    int playedW = playX - inner.Left + 1;
                    if (_playedCache != null && playedW > 0)
                    {
                        GraphicsState st = g.Save();
                        g.SetClip(new Rectangle(inner.Left, inner.Top, Math.Min(inner.Width, playedW), inner.Height));
                        g.DrawImageUnscaled(_playedCache, inner.Left, inner.Top);
                        g.Restore(st);
                    }
                }

                g.DrawLine(RipGdi.PlayheadPen, playX, inner.Top, playX, inner.Bottom);
            }

            g.DrawPath(RipGdi.BorderHairlinePen, path);
        }
    }
}
