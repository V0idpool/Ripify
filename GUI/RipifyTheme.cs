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

namespace Ripify.GUI
{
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
            using SolidBrush b = new(RipPalette.SurfaceBar);
            e.Graphics.FillRectangle(b, e.AffectedBounds);
        }

        protected override void OnRenderImageMargin(ToolStripRenderEventArgs e)
        {
            using SolidBrush b = new(RipPalette.SurfaceBar);
            e.Graphics.FillRectangle(b, e.AffectedBounds);
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            using (Pen p = new(RipPalette.BorderHairline, 1f))
                e.Graphics.DrawRectangle(p, 0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);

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
            using SolidBrush bg = new(RipPalette.VinylRedTint);
            using Pen border = new(Color.FromArgb(140, RipPalette.VinylRed), 1f);
            e.Graphics.FillPath(bg, path);
            e.Graphics.DrawPath(border, path);

            using SolidBrush accent = new(RipPalette.VinylRedBright);
            e.Graphics.FillRectangle(accent, rect.X + 1, rect.Y + 4, 2, Math.Max(4, rect.Height - 8));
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
            Renderer = new RipMenuRenderer();
            BackColor = RipPalette.SurfaceBar;
            ForeColor = RipPalette.TextPrimary;
            Font = new Font("Segoe UI", 8.75f, FontStyle.Regular);
            ShowImageMargin = false;
            ShowCheckMargin = false;
            ShowItemToolTips = true;
            Padding = new Padding(2, 6, 2, 4);
        }

        protected override void OnOpening(CancelEventArgs e)
        {
            if (Renderer is not RipMenuRenderer)
                Renderer = new RipMenuRenderer();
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
        private bool _doneCreation;
        private bool _hasShown;
        private bool _wmLmButtonDown;
        private Message _dragMsg;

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

        protected override void OnHandleCreated(EventArgs e)
        {
            if (_doneCreation && Parent != null)
                _dragMsg = Message.Create(Parent.Handle, 161, new nint(2), nint.Zero);
            base.OnHandleCreated(e);
        }

        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);
            if (Parent is null) return;

            _dragMsg = Message.Create(Parent.Handle, 161, new nint(2), nint.Zero);
            if (ParentForm is not null && !DesignMode)
            {
                ParentForm.FormBorderStyle = FormBorderStyle.None;
                ParentForm.BackColor = RipPalette.BgVinyl;
                ParentForm.Shown += OnParentFormShown;
            }

            _doneCreation = true;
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
                    Capture = false;
                    _wmLmButtonDown = true;
                    DefWndProc(ref _dragMsg);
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

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (_wmLmButtonDown && m.Msg == 513)
            {
                _wmLmButtonDown = false;
                if (!_smartBounds || Parent is null) return;
                Rectangle wa = Screen.FromControl(Parent).WorkingArea;
                int x = Math.Clamp(Parent.Location.X, wa.X, Math.Max(wa.X, wa.Right - Parent.Width));
                int y = Math.Clamp(Parent.Location.Y, wa.Y, Math.Max(wa.Y, wa.Bottom - Parent.Height));
                Parent.Location = new Point(x, y);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width <= 4 || Height <= 4) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            g.Clear(RipPalette.BgVinyl);

            using (SolidBrush hdrBg = new(RipPalette.SurfaceBar))
                g.FillRectangle(hdrBg, 0, 0, Width, HeaderHeight);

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

                using Pen ringPen = new(Color.FromArgb(140, RipPalette.VinylRed), 1f);
                g.DrawEllipse(ringPen, iconRect);

                titleX = iconRect.Right + 10;
            }

            string brand = Text.ToUpperInvariant();
            Size brandSz = TextRenderer.MeasureText(g, brand, Font, new Size(200, HeaderHeight), TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            RipDraw.Text(g, brand, Font, new Rectangle(titleX, 1, brandSz.Width + 4, HeaderHeight - 1), RipPalette.TextPrimary,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

            if (!string.IsNullOrWhiteSpace(_versionText))
            {
                using Font verFont = new("Consolas", 7.75f, FontStyle.Bold);
                int verX = titleX + brandSz.Width + 6;
                RipDraw.Text(g, _versionText, verFont, new Rectangle(verX, 2, 54, HeaderHeight - 1), RipPalette.TextMuted,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }

            using (Pen divPen = new(RipPalette.BorderHairline, 1f))
            {
                if (_navDividerX > 0 && _navDividerX < Width - 120)
                    g.DrawLine(divPen, _navDividerX, 13, _navDividerX, HeaderHeight - 13);

                if (_showChromeDivider && (_showMinimizeButton || _showCloseButton))
                {
                    int chromeLeft = _showMinimizeButton ? _minRect.Left : _closeRect.Left;
                    int chromeDivX = chromeLeft - 8;
                    if (chromeDivX > _navDividerX)
                        g.DrawLine(divPen, chromeDivX, 13, chromeDivX, HeaderHeight - 13);
                }
            }

            if (_showMinimizeButton)
            {
                if (_hoverMin)
                {
                    using GraphicsPath mp = RipDraw.RoundedRect(_minRect, 5);
                    using SolidBrush mb = new(RipPalette.SurfaceHover);
                    g.FillPath(mb, mp);
                }
                using Pen minPen = new(_hoverMin ? Color.White : RipPalette.TextSecondary, 1.5f);
                int y = _minRect.Y + _minRect.Height / 2 + 2;
                g.DrawLine(minPen, _minRect.X + 12, y, _minRect.Right - 12, y);
            }

            if (_showCloseButton)
            {
                if (_hoverClose)
                {
                    using GraphicsPath cp = RipDraw.RoundedRect(_closeRect, 5);
                    using SolidBrush cb = new(RipPalette.VinylRed);
                    g.FillPath(cb, cp);
                }
                using Pen closePen = new(_hoverClose ? Color.White : RipPalette.TextSecondary, 1.5f);
                int cx = _closeRect.X + _closeRect.Width / 2;
                int cy = _closeRect.Y + _closeRect.Height / 2;
                g.DrawLine(closePen, cx - 5, cy - 5, cx + 5, cy + 5);
                g.DrawLine(closePen, cx + 5, cy - 5, cx - 5, cy + 5);
            }

            using Pen framePen = new(RipPalette.BorderHairline, 1f);
            g.DrawLine(framePen, 0, HeaderHeight - 1, Width, HeaderHeight - 1);
            g.DrawRectangle(framePen, 0, 0, Width - 1, Height - 1);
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
        protected override void OnClick(EventArgs e) { Selected = true; base.OnClick(e); }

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
            base.OnMouseLeave(e);
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            Graphics g = e.Graphics;
            if (e.Index < 0 || e.Index >= Items.Count)
            {
                using SolidBrush emptyBg = new(RipPalette.BgVinyl);
                g.FillRectangle(emptyBg, e.Bounds);
                return;
            }

            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            bool hovered = e.Index == _hoverIndex && !selected;

            Color rowBg = selected
                ? RipPalette.VinylRedTint
                : (hovered ? RipPalette.SurfaceElevated : (e.Index % 2 == 0 ? RipPalette.BgVinyl : RipPalette.SurfaceRowAlt));

            using (SolidBrush bg = new(rowBg))
                g.FillRectangle(bg, e.Bounds);

            if (selected)
            {
                using SolidBrush accent = new(RipPalette.VinylRedBright);
                g.FillRectangle(accent, e.Bounds.X, e.Bounds.Y, 3, e.Bounds.Height);
            }

            using (Pen hair = new(Color.FromArgb(24, 24, 30), 1f))
                g.DrawLine(hair, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);

            Rectangle numRect = new(e.Bounds.X + 12, e.Bounds.Y, 32, e.Bounds.Height);
            using (Font numFont = new("Consolas", 8.25f, selected ? FontStyle.Bold : FontStyle.Regular))
            {
                RipDraw.Text(g, (e.Index + 1).ToString("00"), numFont, numRect,
                    selected ? RipPalette.VinylRedBright : RipPalette.TextMuted,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            }

            string raw = Items[e.Index]?.ToString() ?? string.Empty;
            string titleText = raw;
            string artistText = string.Empty;

            int split = raw.IndexOf(" - ", StringComparison.Ordinal);
            if (split > 0 && split < raw.Length - 3)
            {
                artistText = raw[..split].Trim();
                titleText = raw[(split + 3)..].Trim();
            }

            int titleX = numRect.Right + 16;
            bool hasArtistCol = !string.IsNullOrEmpty(artistText) && e.Bounds.Width >= 460;
            int artistColW = hasArtistCol ? 230 : 0;
            int titleW = Math.Max(40, e.Bounds.Right - titleX - artistColW - (hasArtistCol ? 24 : 16));

            using (Font titleFont = new(Font.FontFamily, Font.Size, selected ? FontStyle.Bold : FontStyle.Regular))
            {
                RipDraw.Text(g, titleText, titleFont,
                    new Rectangle(titleX, e.Bounds.Y, titleW, e.Bounds.Height),
                    selected ? Color.White : RipPalette.TextPrimary,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }

            if (hasArtistCol)
            {
                using Font artistFont = new("Segoe UI", 8.5f, FontStyle.Regular);
                Rectangle artistRect = new(e.Bounds.Right - artistColW - 14, e.Bounds.Y, artistColW, e.Bounds.Height);
                RipDraw.Text(g, artistText, artistFont, artistRect,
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

            using (SolidBrush bg = new(_isHovered ? RipPalette.SurfaceElevated : RipPalette.BgVinyl))
                g.FillRectangle(bg, ClientRectangle);

            if (_isHovered)
            {
                using SolidBrush accent = new(RipPalette.VinylRedBright);
                g.FillRectangle(accent, 0, 10, 2, Height - 20);
            }

            using (Pen divider = new(RipPalette.BorderHairline, 1f))
                g.DrawLine(divider, 14, Height - 1, Width - 14, Height - 1);

            int textW = Math.Max(20, Width - 48);
            using Font titleFont = new("Segoe UI", 9f, FontStyle.Bold);
            using Font subFont = new("Segoe UI", 8f, FontStyle.Regular);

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
        private readonly List<(string Timestamp, string Message, Color Color)> _entries = [];
        private const int MaxEntries = 500;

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

            _entries.Add((ts, message, color));
            if (_entries.Count > MaxEntries)
                _entries.RemoveAt(0);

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
            _autoScroll = true;
            Invalidate();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.Control && e.KeyCode == Keys.C) CopyAllToClipboard();
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); Focus(); }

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
            int totalH = 4;
            var measured = new List<(string Timestamp, string Message, Color Color, int Height)>(_entries.Count);

            foreach (var entry in _entries)
            {
                SizeF sz = g.MeasureString(entry.Timestamp + entry.Message, Font, textMaxW);
                int rowH = Math.Max(16, (int)Math.Ceiling(sz.Height) + 2);
                measured.Add((entry.Timestamp, entry.Message, entry.Color, rowH));
                totalH += rowH + 4;
            }

            _maxScroll = Math.Max(0, totalH - viewport.Height);
            _scrollOffset = _autoScroll ? _maxScroll : Math.Clamp(_scrollOffset, 0, _maxScroll);

            GraphicsState st = g.Save();
            g.SetClip(viewport);

            using SolidBrush tsBrush = new(RipPalette.TextMuted);
            int curY = viewport.Y - _scrollOffset;

            foreach (var item in measured)
            {
                if (curY + item.Height >= viewport.Top && curY <= viewport.Bottom)
                {
                    g.DrawString(item.Timestamp, Font, tsBrush, new PointF(viewport.X, curY));
                    using SolidBrush msgBrush = new(item.Color);
                    string pad = new(' ', item.Timestamp.Length);
                    g.DrawString(pad + item.Message, Font, msgBrush, new RectangleF(viewport.X, curY, textMaxW, item.Height + 4));
                }
                curY += item.Height + 4;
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
            using SolidBrush b = new(hover ? RipPalette.VinylRed : RipPalette.SurfaceBar);
            g.FillPath(b, p);
            using Font f = new("Segoe UI", 10f, FontStyle.Bold);
            RipDraw.Text(g, glyph, f, r, hover ? Color.White : RipPalette.TextSecondary,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }

    public class RipNotesView : Control
    {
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

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); Focus(); }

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

            string normalized = _notesText.Replace("\r\n", "\n").Replace('\r', '\n');
            string[] rawLines = normalized.Split('\n');

            using Font headingFont = new(Font.FontFamily, Font.Size, FontStyle.Bold);
            const TextFormatFlags wrapFlags = TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix;

            var blocks = new List<(string Text, bool IsHeading, bool IsBullet, bool IsSpacer, int Height)>(rawLines.Length);
            int totalH = 0;

            foreach (string line in rawLines)
            {
                string trimmed = line.Trim();
                if (trimmed.Length == 0)
                {
                    blocks.Add((string.Empty, false, false, true, 7));
                    totalH += 7;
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

                blocks.Add((clean, isHeading, isBullet, false, rowH));
                totalH += rowH;
            }

            _maxScroll = Math.Max(0, totalH - viewport.Height);
            _scrollOffset = Math.Clamp(_scrollOffset, 0, _maxScroll);

            GraphicsState st = g.Save();
            g.SetClip(viewport);

            int curY = viewport.Y - _scrollOffset;
            using SolidBrush bulletBrush = new(RipPalette.VinylRedBright);

            foreach (var b in blocks)
            {
                if (!b.IsSpacer && curY + b.Height >= viewport.Top && curY <= viewport.Bottom)
                {
                    if (b.IsBullet)
                    {
                        g.FillEllipse(bulletBrush, viewport.X + 2, curY + 6, 4, 4);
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
}