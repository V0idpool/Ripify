#pragma warning disable WFO1000
#nullable enable

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using Ripify.GUI;
using Ripify.Helpers;

namespace Ripify
{
    public partial class YouTubeMatchPickerDlg : Form
    {
        private sealed record CandidateRow(YouTubeSearchCandidate Candidate, int Score, bool IsCurrent);

        private int _hoverIndex = -1;

        public YouTubeSearchCandidate? SelectedCandidate { get; private set; }

        public YouTubeMatchPickerDlg()
        {
            InitializeComponent();
        }

        public YouTubeMatchPickerDlg(TrackInfo track, IReadOnlyList<(YouTubeSearchCandidate Candidate, int Score)> candidates) : this()
        {
            lblPrompt.Text = $"Matches for: {track.SearchQuery}";

            int initialSelect = 0;
            lstCandidates.BeginUpdate();
            try
            {
                for (int i = 0; i < candidates.Count; i++)
                {
                    var (cand, score) = candidates[i];
                    if (cand == null || string.IsNullOrWhiteSpace(cand.Url)) continue;
                    bool isCurrent = !string.IsNullOrWhiteSpace(track.ResolvedYouTubeUrl) &&
                                     cand.Url.Equals(track.ResolvedYouTubeUrl, StringComparison.OrdinalIgnoreCase);
                    if (isCurrent) initialSelect = lstCandidates.Items.Count;
                    lstCandidates.Items.Add(new CandidateRow(cand, score, isCurrent));
                }
            }
            finally
            {
                lstCandidates.EndUpdate();
            }

            if (lstCandidates.Items.Count > 0)
                lstCandidates.SelectedIndex = Math.Clamp(initialSelect, 0, lstCandidates.Items.Count - 1);
            else
                UpdateButtons();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
                Close();
                return true;
            }
            if (keyData == Keys.Enter && btnUse.Enabled)
            {
                ConfirmSelection();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void UpdateButtons()
        {
            if (lstCandidates is null || btnUse is null || btnOpen is null) return;
            bool hasSel = lstCandidates.SelectedItem is CandidateRow;
            btnUse.Enabled = hasSel;
            btnOpen.Enabled = hasSel;
        }

        private void ConfirmSelection()
        {
            if (lstCandidates.SelectedItem is not CandidateRow row) return;
            SelectedCandidate = row.Candidate;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void lstCandidates_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateButtons();
        }

        private void lstCandidates_DoubleClick(object? sender, EventArgs e)
        {
            ConfirmSelection();
        }

        private void lstCandidates_MouseMove(object? sender, MouseEventArgs e)
        {
            int idx = lstCandidates.IndexFromPoint(e.Location);
            if (idx < 0 || idx >= lstCandidates.Items.Count) idx = -1;
            if (idx != _hoverIndex)
            {
                int prev = _hoverIndex;
                _hoverIndex = idx;
                if (prev >= 0 && prev < lstCandidates.Items.Count) lstCandidates.Invalidate(lstCandidates.GetItemRectangle(prev));
                if (_hoverIndex >= 0 && _hoverIndex < lstCandidates.Items.Count) lstCandidates.Invalidate(lstCandidates.GetItemRectangle(_hoverIndex));
            }
        }

        private void lstCandidates_MouseLeave(object? sender, EventArgs e)
        {
            if (_hoverIndex >= 0 && _hoverIndex < lstCandidates.Items.Count)
            {
                int prev = _hoverIndex;
                _hoverIndex = -1;
                lstCandidates.Invalidate(lstCandidates.GetItemRectangle(prev));
            }
        }

        private void btnOpen_Click(object? sender, EventArgs e)
        {
            if (lstCandidates.SelectedItem is CandidateRow row && !string.IsNullOrWhiteSpace(row.Candidate.Url))
            {
                try { Process.Start(new ProcessStartInfo(row.Candidate.Url) { UseShellExecute = true }); }
                catch (Exception ex) { MessageBox.Show($"Could not open browser: {ex.Message}", "Ripify", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnUse_Click(object? sender, EventArgs e)
        {
            ConfirmSelection();
        }

        private void lstCandidates_DrawItem(object? sender, DrawItemEventArgs e)
        {
            Graphics g = e.Graphics;
            if (e.Index < 0 || e.Index >= lstCandidates.Items.Count || lstCandidates.Items[e.Index] is not CandidateRow row)
            {
                g.FillRectangle(RipGdi.BgVinyl, e.Bounds);
                return;
            }

            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            bool hovered = e.Index == _hoverIndex && !selected;

            SolidBrush bg = selected
                ? RipGdi.VinylRedTint
                : (hovered ? RipGdi.SurfaceElevated : (e.Index % 2 == 0 ? RipGdi.BgVinyl : RipGdi.SurfaceRowAlt));
            g.FillRectangle(bg, e.Bounds);

            if (selected)
                g.FillRectangle(RipGdi.VinylRedBright, e.Bounds.X, e.Bounds.Y, 3, e.Bounds.Height);

            g.DrawLine(RipGdi.RowHairlinePen, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);

            Rectangle rankRect = new(e.Bounds.X + 12, e.Bounds.Y, 26, e.Bounds.Height);
            RipDraw.Text(g, $"#{e.Index + 1}", selected ? RipGdi.MonoBold825 : RipGdi.MonoRegular825, rankRect,
                selected ? RipPalette.VinylRedBright : RipPalette.TextMuted,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter);

            int rightX = e.Bounds.Right - 14;
            string scoreText = $"SCORE {row.Score}";
            Rectangle scoreRect = new(rightX - 72, e.Bounds.Y + 15, 72, 22);
            bool isStrong = row.Score >= MetadataHelper.StrongMatchScoreThreshold;
            bool isOkay = row.Score >= 50;
            SolidBrush scoreBg = isStrong ? RipGdi.StatusOkTint : (isOkay ? RipGdi.StatusWarnTint : RipGdi.SurfaceElevated);
            Color scoreFg = isStrong ? RipPalette.StatusOk : (isOkay ? RipPalette.StatusWarn : RipPalette.TextSecondary);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath sp = RipDraw.RoundedRect(scoreRect, 4))
                g.FillPath(scoreBg, sp);
            RipDraw.Text(g, scoreText, RipGdi.UiBold725, scoreRect, scoreFg,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            rightX -= 78;

            if (row.IsCurrent)
            {
                Rectangle curRect = new(rightX - 62, e.Bounds.Y + 15, 62, 22);
                using (GraphicsPath cp = RipDraw.RoundedRect(curRect, 4))
                    g.FillPath(RipGdi.VinylRedTint, cp);
                RipDraw.Text(g, "CURRENT", RipGdi.UiBold725, curRect, RipPalette.VinylRedBright,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                rightX -= 68;
            }
            g.SmoothingMode = SmoothingMode.Default;

            int textX = rankRect.Right + 12;
            int textW = Math.Max(60, rightX - textX);

            RipDraw.Text(g, row.Candidate.Title, selected ? RipGdi.UiBold9 : RipGdi.UiRegular875,
                new Rectangle(textX, e.Bounds.Y + 8, textW, 18),
                selected ? Color.White : RipPalette.TextPrimary,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

            string dur = row.Candidate.Duration.HasValue
                ? (row.Candidate.Duration.Value.TotalHours >= 1
                    ? row.Candidate.Duration.Value.ToString(@"h\:mm\:ss")
                    : row.Candidate.Duration.Value.ToString(@"m\:ss"))
                : "?:??";
            string srcTag = row.Candidate.IsYouTubeMusic ? "  •  YT Music" : string.Empty;
            string sub = $"{row.Candidate.ChannelName}  •  {dur}{srcTag}";
            RipDraw.Text(g, sub, RipGdi.UiRegular8,
                new Rectangle(textX, e.Bounds.Y + 28, textW, 16),
                selected ? Color.FromArgb(225, 195, 198) : RipPalette.TextSecondary,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }
}
