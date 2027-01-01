#pragma warning disable WFO1000
#nullable enable

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Ripify.GUI;
using Ripify.Helpers;

namespace Ripify
{
    public partial class FxPresetEditorDlg : Form
    {
        private List<AudioFxPreset> _customPresets = new();
        private string? _editingOriginalName;
        private readonly string? _initialSelection;
        private bool _syncing;
        private bool _testing;

        public string? SelectedPresetName { get; private set; }
        public bool PresetsModified { get; private set; }

        public FxPresetEditorDlg()
        {
            InitializeComponent();
        }

        public FxPresetEditorDlg(string? initialSelection) : this()
        {
            _initialSelection = initialSelection;
        }

        private void FxPresetEditorDlg_Load(object? sender, EventArgs e)
        {
            cmbCloneBuiltIn.BeginUpdate();
            try
            {
                cmbCloneBuiltIn.Items.Clear();
                foreach (AudioFxPreset bp in AudioFxPresetStore.BuiltInPresets)
                {
                    if (!bp.Name.Equals("None", StringComparison.OrdinalIgnoreCase))
                        cmbCloneBuiltIn.Items.Add(bp.Name);
                }
                if (cmbCloneBuiltIn.Items.Count > 0)
                    cmbCloneBuiltIn.SelectedIndex = 0;
            }
            finally
            {
                cmbCloneBuiltIn.EndUpdate();
            }

            _customPresets = AudioFxPresetStore.LoadCustomPresets(forceReload: true);
            RefreshPresetList(_initialSelection);

            if (lstPresets.SelectedIndex < 0)
            {
                LoadIntoEditor(new AudioFxPreset(), null);
            }
        }

        private void RefreshPresetList(string? selectName = null)
        {
            lstPresets.BeginUpdate();
            try
            {
                lstPresets.Items.Clear();
                foreach (AudioFxPreset p in _customPresets)
                    lstPresets.Items.Add(p);

                if (!string.IsNullOrWhiteSpace(selectName))
                {
                    int idx = _customPresets.FindIndex(p => p.Name.Equals(selectName, StringComparison.OrdinalIgnoreCase));
                    if (idx >= 0)
                        lstPresets.SelectedIndex = idx;
                }
            }
            finally
            {
                lstPresets.EndUpdate();
            }

            btnDelete.Enabled = lstPresets.SelectedItem is AudioFxPreset;
        }

        private void LoadIntoEditor(AudioFxPreset preset, string? originalName)
        {
            _syncing = true;
            try
            {
                _editingOriginalName = originalName;
                txtName.Text = preset.Name;
                txtDescription.Text = preset.Description;

                sldBass.Value = Math.Clamp(preset.BassDb, sldBass.Minimum, sldBass.Maximum);
                sldMid.Value = Math.Clamp(preset.MidDb, sldMid.Minimum, sldMid.Maximum);
                sldTreble.Value = Math.Clamp(preset.TrebleDb, sldTreble.Minimum, sldTreble.Maximum);
                sldHighPass.Value = Math.Clamp(preset.HighPassHz, sldHighPass.Minimum, sldHighPass.Maximum);
                sldLowPass.Value = Math.Clamp(preset.LowPassHz <= 0 ? 20000 : preset.LowPassHz, sldLowPass.Minimum, sldLowPass.Maximum);
                sldSpeed.Value = Math.Clamp(preset.SpeedPercent <= 0 ? 100 : preset.SpeedPercent, sldSpeed.Minimum, sldSpeed.Maximum);
                tglLinkPitch.Checked = preset.LinkPitchToSpeed;
                sldPitch.Value = Math.Clamp(preset.PitchSemitones, sldPitch.Minimum, sldPitch.Maximum);
                sldReverb.Value = Math.Clamp(preset.ReverbPercent, sldReverb.Minimum, sldReverb.Maximum);
                sldStereo.Value = Math.Clamp(preset.StereoWidthPercent, sldStereo.Minimum, sldStereo.Maximum);
                sldCrystal.Value = Math.Clamp(preset.CrystalizerPercent, sldCrystal.Minimum, sldCrystal.Maximum);
                sldComp.Value = Math.Clamp(preset.CompressionPercent, sldComp.Minimum, sldComp.Maximum);
                sldCrush.Value = Math.Clamp(preset.BitcrushPercent, sldCrush.Minimum, sldCrush.Maximum);
                tglEightD.Checked = preset.EightDEnabled;
                tglDeNoise.Checked = preset.DeNoiseEnabled;

                tglRawMode.Checked = preset.UseRawFilter;
                UpdateValueLabels();
                UpdateModeEnabledState();

                if (preset.UseRawFilter)
                {
                    txtFilterChain.Text = preset.FilterString ?? string.Empty;
                }
                else
                {
                    var (built, _) = AudioFxPresetStore.BuildFilterFromParams(ReadFromEditor(false));
                    txtFilterChain.Text = built;
                }

                lblTestStatus.Text = string.Empty;
                lblTestStatus.ForeColor = RipPalette.TextSecondary;
            }
            finally
            {
                _syncing = false;
            }
        }

        private AudioFxPreset ReadFromEditor(bool includeRawText)
        {
            var p = new AudioFxPreset
            {
                Name = txtName.Text.Trim(),
                Description = txtDescription.Text.Trim(),
                UseRawFilter = tglRawMode.Checked,
                BassDb = sldBass.Value,
                MidDb = sldMid.Value,
                TrebleDb = sldTreble.Value,
                HighPassHz = sldHighPass.Value <= 20 ? 0 : sldHighPass.Value,
                LowPassHz = sldLowPass.Value >= 19500 ? 20000 : sldLowPass.Value,
                SpeedPercent = sldSpeed.Value,
                LinkPitchToSpeed = tglLinkPitch.Checked,
                PitchSemitones = sldPitch.Value,
                ReverbPercent = sldReverb.Value,
                StereoWidthPercent = sldStereo.Value,
                CrystalizerPercent = sldCrystal.Value,
                CompressionPercent = sldComp.Value,
                BitcrushPercent = sldCrush.Value,
                EightDEnabled = tglEightD.Checked,
                DeNoiseEnabled = tglDeNoise.Checked,
                IsBuiltIn = false
            };

            if (p.UseRawFilter && includeRawText)
            {
                p.FilterString = AudioFxPresetStore.SanitizeFilterString(txtFilterChain.Text);
                p.SpeedFactor = AudioFxPresetStore.EstimateSpeedFactorFromFilter(p.FilterString);
            }
            else
            {
                var (built, spd) = AudioFxPresetStore.BuildFilterFromParams(p);
                p.FilterString = built;
                p.SpeedFactor = spd;
            }

            return p;
        }

        private void UpdateValueLabels()
        {
            static string SignedDb(int v) => v > 0 ? $"+{v} dB" : $"{v} dB";

            lblBassVal.Text = SignedDb(sldBass.Value);
            lblMidVal.Text = SignedDb(sldMid.Value);
            lblTrebleVal.Text = SignedDb(sldTreble.Value);
            lblHighPassVal.Text = sldHighPass.Value <= 20 ? "Off" : $"{sldHighPass.Value} Hz";
            lblLowPassVal.Text = sldLowPass.Value >= 19500 ? "Off" : $"{sldLowPass.Value} Hz";
            lblSpeedVal.Text = $"{sldSpeed.Value}%";
            lblPitchVal.Text = tglLinkPitch.Checked
                ? "Auto"
                : (sldPitch.Value > 0 ? $"+{sldPitch.Value} st" : $"{sldPitch.Value} st");
            lblReverbVal.Text = sldReverb.Value == 0 ? "Off" : $"{sldReverb.Value}%";
            lblStereoVal.Text = sldStereo.Value == 0 ? "Mono" : $"{sldStereo.Value}%";
            lblCrystalVal.Text = sldCrystal.Value == 0 ? "Off" : $"{sldCrystal.Value}%";
            lblCompVal.Text = sldComp.Value == 0 ? "Off" : $"{sldComp.Value}%";
            lblCrushVal.Text = sldCrush.Value == 0 ? "Off" : $"{sldCrush.Value}%";
        }

        private void UpdateModeEnabledState()
        {
            bool visual = !tglRawMode.Checked;
            sldBass.Enabled = visual;
            sldMid.Enabled = visual;
            sldTreble.Enabled = visual;
            sldHighPass.Enabled = visual;
            sldLowPass.Enabled = visual;
            sldSpeed.Enabled = visual;
            tglLinkPitch.Enabled = visual;
            sldPitch.Enabled = visual && !tglLinkPitch.Checked;
            lblPitch.ForeColor = (visual && !tglLinkPitch.Checked) ? RipPalette.TextPrimary : RipPalette.TextMuted;
            sldReverb.Enabled = visual;
            sldStereo.Enabled = visual;
            sldCrystal.Enabled = visual;
            sldComp.Enabled = visual;
            sldCrush.Enabled = visual;
            tglEightD.Enabled = visual;
            tglDeNoise.Enabled = visual;

            txtFilterChain.ReadOnly = visual;
            txtFilterChain.BackColor = visual ? Color.FromArgb(20, 20, 26) : Color.FromArgb(28, 28, 36);
            txtFilterChain.ForeColor = visual ? Color.FromArgb(148, 148, 163) : RipPalette.TextPrimary;
        }

        private void BuilderControl_Changed(object? sender, EventArgs e)
        {
            if (_syncing) return;
            UpdateValueLabels();
            UpdateModeEnabledState();

            if (!tglRawMode.Checked)
            {
                _syncing = true;
                try
                {
                    var (built, _) = AudioFxPresetStore.BuildFilterFromParams(ReadFromEditor(false));
                    txtFilterChain.Text = built;
                }
                finally
                {
                    _syncing = false;
                }
            }

            lblTestStatus.Text = string.Empty;
        }

        private void tglRawMode_CheckedChanged(object? sender, EventArgs e)
        {
            if (_syncing) return;
            UpdateModeEnabledState();
            UpdateValueLabels();

            if (!tglRawMode.Checked)
            {
                _syncing = true;
                try
                {
                    var (built, _) = AudioFxPresetStore.BuildFilterFromParams(ReadFromEditor(false));
                    txtFilterChain.Text = built;
                }
                finally
                {
                    _syncing = false;
                }
            }
            lblTestStatus.Text = string.Empty;
        }

        private void txtFilterChain_TextChanged(object? sender, EventArgs e)
        {
            if (_syncing) return;
            lblTestStatus.Text = string.Empty;
        }

        private void lstPresets_SelectedIndexChanged(object? sender, EventArgs e)
        {
            btnDelete.Enabled = lstPresets.SelectedItem is AudioFxPreset;
            if (lstPresets.SelectedItem is AudioFxPreset selected)
            {
                LoadIntoEditor(selected, selected.Name);
            }
        }

        private void btnNew_Click(object? sender, EventArgs e)
        {
            lstPresets.ClearSelected();
            LoadIntoEditor(new AudioFxPreset(), null);
            txtName.Base.Focus();
        }

        private void btnClone_Click(object? sender, EventArgs e)
        {
            string? name = cmbCloneBuiltIn.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(name) || !AudioFxPresetStore.TryFindPreset(name, out AudioFxPreset bp))
                return;

            string suggested = MakeUniqueCustomName($"{bp.Name} (Custom)");
            AudioFxPreset clone = bp.Clone(asCustom: true, newName: suggested);
            clone.UseRawFilter = true;

            lstPresets.ClearSelected();
            LoadIntoEditor(clone, null);
            txtName.Base.Focus();
            lblTestStatus.Text = $"Cloned \"{bp.Name}\" into raw editor. Tweak and save.";
            lblTestStatus.ForeColor = RipPalette.TextSecondary;
        }

        private string MakeUniqueCustomName(string baseName)
        {
            bool Taken(string candidate) =>
                AudioFxPresetStore.IsBuiltInName(candidate) ||
                _customPresets.Any(p => p.Name.Equals(candidate, StringComparison.OrdinalIgnoreCase));

            if (!Taken(baseName)) return baseName;
            for (int n = 2; n < 1000; n++)
            {
                string c = $"{baseName} {n}";
                if (!Taken(c)) return c;
            }
            return $"{baseName} {Guid.NewGuid().ToString("N")[..4]}";
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (lstPresets.SelectedItem is not AudioFxPreset selected) return;

            var ask = MessageBox.Show(
                $"Delete custom preset \"{selected.Name}\"?",
                "Delete Preset",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (ask != DialogResult.Yes) return;

            _customPresets.RemoveAll(p => p.Name.Equals(selected.Name, StringComparison.OrdinalIgnoreCase));
            AudioFxPresetStore.SaveCustomPresets(_customPresets);
            PresetsModified = true;

            RefreshPresetList();
            if (lstPresets.Items.Count > 0)
                lstPresets.SelectedIndex = 0;
            else
                LoadIntoEditor(new AudioFxPreset(), null);
        }

        private async void btnTestFilter_Click(object? sender, EventArgs e)
        {
            if (_testing) return;
            string filter = AudioFxPresetStore.SanitizeFilterString(txtFilterChain.Text);

            _testing = true;
            btnTestFilter.Enabled = false;
            lblTestStatus.Text = "Testing with FFmpeg...";
            lblTestStatus.ForeColor = RipPalette.TextSecondary;

            try
            {
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(12));
                var (valid, msg) = await AudioFxPresetStore.ValidateFilterStringAsync(filter, cts.Token);
                if (IsDisposed || Disposing) return;

                lblTestStatus.Text = msg;
                lblTestStatus.ForeColor = valid ? RipPalette.StatusOk : RipPalette.VinylRedBright;
            }
            catch (Exception ex)
            {
                if (IsDisposed || Disposing) return;
                lblTestStatus.Text = ex.Message;
                lblTestStatus.ForeColor = RipPalette.VinylRedBright;
            }
            finally
            {
                _testing = false;
                if (!IsDisposed && !Disposing)
                    btnTestFilter.Enabled = true;
            }
        }

        private async Task<bool> TrySaveCurrentAsync()
        {
            AudioFxPreset candidate = ReadFromEditor(includeRawText: true);

            if (string.IsNullOrWhiteSpace(candidate.Name))
            {
                MessageBox.Show("Enter a preset name before saving.", "Custom FX Preset", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Base.Focus();
                return false;
            }

            if (AudioFxPresetStore.IsBuiltInName(candidate.Name))
            {
                MessageBox.Show($"\"{candidate.Name}\" is a built-in preset name. Pick a different name.", "Custom FX Preset", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Base.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(candidate.FilterString))
            {
                MessageBox.Show("This preset has no active filters yet. Move at least one slider or enter an FFmpeg filter chain.", "Custom FX Preset", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            bool collidesWithOther = _customPresets.Any(p =>
                p.Name.Equals(candidate.Name, StringComparison.OrdinalIgnoreCase) &&
                !p.Name.Equals(_editingOriginalName, StringComparison.OrdinalIgnoreCase));

            if (collidesWithOther)
            {
                var overwrite = MessageBox.Show(
                    $"A custom preset named \"{candidate.Name}\" already exists. Overwrite it?",
                    "Overwrite Preset",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if (overwrite != DialogResult.Yes) return false;
            }

            if (candidate.UseRawFilter)
            {
                btnSave.Enabled = false;
                btnSaveAndUse.Enabled = false;
                lblTestStatus.Text = "Validating filter with FFmpeg...";
                lblTestStatus.ForeColor = RipPalette.TextSecondary;
                try
                {
                    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(12));
                    var (valid, msg) = await AudioFxPresetStore.ValidateFilterStringAsync(candidate.FilterString, cts.Token);
                    if (IsDisposed || Disposing) return false;

                    lblTestStatus.Text = msg;
                    lblTestStatus.ForeColor = valid ? RipPalette.StatusOk : RipPalette.VinylRedBright;

                    if (!valid)
                    {
                        MessageBox.Show($"FFmpeg rejected this filter chain:\n\n{msg}", "Invalid Filter", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
                finally
                {
                    if (!IsDisposed && !Disposing)
                    {
                        btnSave.Enabled = true;
                        btnSaveAndUse.Enabled = true;
                    }
                }
            }

            int existingIdx = _editingOriginalName != null
                ? _customPresets.FindIndex(p => p.Name.Equals(_editingOriginalName, StringComparison.OrdinalIgnoreCase))
                : -1;

            if (existingIdx >= 0)
            {
                _customPresets.RemoveAll(p =>
                    p.Name.Equals(candidate.Name, StringComparison.OrdinalIgnoreCase) &&
                    !p.Name.Equals(_editingOriginalName, StringComparison.OrdinalIgnoreCase));

                existingIdx = _customPresets.FindIndex(p => p.Name.Equals(_editingOriginalName, StringComparison.OrdinalIgnoreCase));
                if (existingIdx >= 0) _customPresets[existingIdx] = candidate;
                else _customPresets.Add(candidate);
            }
            else
            {
                int dupIdx = _customPresets.FindIndex(p => p.Name.Equals(candidate.Name, StringComparison.OrdinalIgnoreCase));
                if (dupIdx >= 0) _customPresets[dupIdx] = candidate;
                else _customPresets.Add(candidate);
            }

            try
            {
                AudioFxPresetStore.SaveCustomPresets(_customPresets);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not save fx_presets.json:\n{ex.Message}", "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            PresetsModified = true;
            _editingOriginalName = candidate.Name;
            RefreshPresetList(candidate.Name);
            lblTestStatus.Text = $"Saved \"{candidate.Name}\".";
            lblTestStatus.ForeColor = RipPalette.StatusOk;
            return true;
        }

        private async void btnSave_Click(object? sender, EventArgs e)
        {
            await TrySaveCurrentAsync();
        }

        private async void btnSaveAndUse_Click(object? sender, EventArgs e)
        {
            if (await TrySaveCurrentAsync() && !IsDisposed && !Disposing)
            {
                SelectedPresetName = _editingOriginalName;
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void btnReset_Click(object? sender, EventArgs e)
        {
            var fresh = new AudioFxPreset
            {
                Name = txtName.Text.Trim(),
                Description = txtDescription.Text.Trim()
            };
            LoadIntoEditor(fresh, _editingOriginalName);
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            DialogResult = PresetsModified ? DialogResult.OK : DialogResult.Cancel;
            Close();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                DialogResult = PresetsModified ? DialogResult.OK : DialogResult.Cancel;
                Close();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void lstPresets_DrawItem(object? sender, DrawItemEventArgs e)
        {
            Graphics g = e.Graphics;
            if (e.Index < 0 || e.Index >= lstPresets.Items.Count || lstPresets.Items[e.Index] is not AudioFxPreset item)
            {
                g.FillRectangle(RipGdi.BgVinyl, e.Bounds);
                return;
            }

            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            g.FillRectangle(selected ? RipGdi.VinylRedTint : (e.Index % 2 == 0 ? RipGdi.BgVinyl : RipGdi.SurfaceRowAlt), e.Bounds);
            if (selected)
                g.FillRectangle(RipGdi.VinylRedBright, e.Bounds.X, e.Bounds.Y, 2, e.Bounds.Height);
            g.DrawLine(RipGdi.RowHairlinePen, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);

            int textW = Math.Max(20, e.Bounds.Width - 16);
            RipDraw.Text(g, item.Name, selected ? RipGdi.UiBold9 : RipGdi.UiRegular875,
                new Rectangle(e.Bounds.X + 8, e.Bounds.Y + 4, textW, 17),
                selected ? Color.White : RipPalette.TextPrimary,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

            string sub = !string.IsNullOrWhiteSpace(item.Description)
                ? item.Description
                : (item.UseRawFilter ? "Raw FFmpeg chain" : "Visual slider preset");
            RipDraw.Text(g, sub, RipGdi.UiRegular8,
                new Rectangle(e.Bounds.X + 8, e.Bounds.Y + 21, textW, 15),
                selected ? Color.FromArgb(225, 195, 198) : RipPalette.TextSecondary,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }
}
