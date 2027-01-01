#pragma warning disable WFO1000
#nullable enable

using System.Drawing;
using System.Windows.Forms;
using Ripify.GUI;

namespace Ripify
{
    partial class FxPresetEditorDlg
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
            pnlLeft = new Panel();
            lblSavedHdr = new Label();
            btnNew = new RipButton();
            btnDelete = new RipButton();
            lstPresets = new ListBox();
            lblCloneHdr = new Label();
            cmbCloneBuiltIn = new RipComboBox();
            btnClone = new RipButton();
            lineVert = new Panel();
            pnlEditor = new Panel();
            lblName = new Label();
            txtName = new RipTextBox();
            lblDesc = new Label();
            txtDescription = new RipTextBox();
            lineDiv1 = new Panel();
            lblSlidersHdr = new Label();
            lblBass = new Label();
            lblBassVal = new Label();
            sldBass = new RipSlider();
            lblMid = new Label();
            lblMidVal = new Label();
            sldMid = new RipSlider();
            lblTreble = new Label();
            lblTrebleVal = new Label();
            sldTreble = new RipSlider();
            lblHighPass = new Label();
            lblHighPassVal = new Label();
            sldHighPass = new RipSlider();
            lblLowPass = new Label();
            lblLowPassVal = new Label();
            sldLowPass = new RipSlider();
            lblSpeed = new Label();
            lblSpeedVal = new Label();
            sldSpeed = new RipSlider();
            lblLinkPitch = new Label();
            tglLinkPitch = new RipToggle();
            lblPitch = new Label();
            lblPitchVal = new Label();
            sldPitch = new RipSlider();
            lblReverb = new Label();
            lblReverbVal = new Label();
            sldReverb = new RipSlider();
            lblStereo = new Label();
            lblStereoVal = new Label();
            sldStereo = new RipSlider();
            lblCrystal = new Label();
            lblCrystalVal = new Label();
            sldCrystal = new RipSlider();
            lblComp = new Label();
            lblCompVal = new Label();
            sldComp = new RipSlider();
            lblCrush = new Label();
            lblCrushVal = new Label();
            sldCrush = new RipSlider();
            lblEightD = new Label();
            tglEightD = new RipToggle();
            lblDeNoise = new Label();
            tglDeNoise = new RipToggle();
            lineDiv2 = new Panel();
            lblRawHdr = new Label();
            lblRawMode = new Label();
            tglRawMode = new RipToggle();
            txtFilterChain = new TextBox();
            btnTestFilter = new RipButton();
            lblTestStatus = new Label();
            pnlFooter = new Panel();
            lineFooterTop = new Panel();
            btnReset = new RipButton();
            btnClose = new RipButton();
            btnSave = new RipButton();
            btnSaveAndUse = new RipButton();
            ripWindow.SuspendLayout();
            pnlLeft.SuspendLayout();
            pnlEditor.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();
            // 
            // ripWindow
            // 
            ripWindow.BackColor = Color.FromArgb(10, 10, 12);
            ripWindow.Controls.Add(pnlLeft);
            ripWindow.Controls.Add(lineVert);
            ripWindow.Controls.Add(pnlEditor);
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
            ripWindow.Size = new Size(780, 580);
            ripWindow.SmartBounds = true;
            ripWindow.TabIndex = 0;
            ripWindow.Text = "CUSTOM AUDIO FX PRESETS";
            ripWindow.VersionText = "";
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.FromArgb(14, 14, 18);
            pnlLeft.Controls.Add(lblSavedHdr);
            pnlLeft.Controls.Add(btnNew);
            pnlLeft.Controls.Add(btnDelete);
            pnlLeft.Controls.Add(lstPresets);
            pnlLeft.Controls.Add(lblCloneHdr);
            pnlLeft.Controls.Add(cmbCloneBuiltIn);
            pnlLeft.Controls.Add(btnClone);
            pnlLeft.Location = new Point(1, 48);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(238, 474);
            pnlLeft.TabIndex = 0;
            // 
            // lblSavedHdr
            // 
            lblSavedHdr.AutoSize = true;
            lblSavedHdr.BackColor = Color.FromArgb(14, 14, 18);
            lblSavedHdr.Font = new Font("Segoe UI", 7.75F, FontStyle.Bold);
            lblSavedHdr.ForeColor = Color.FromArgb(148, 148, 163);
            lblSavedHdr.Location = new Point(14, 12);
            lblSavedHdr.Name = "lblSavedHdr";
            lblSavedHdr.Size = new Size(102, 13);
            lblSavedHdr.TabIndex = 0;
            lblSavedHdr.Text = "CUSTOM PRESETS";
            // 
            // btnNew
            // 
            btnNew.BackColor = Color.Transparent;
            btnNew.ButtonStyle = RipButtonStyle.Primary;
            btnNew.CornerRadius = 4;
            btnNew.Font = new Font("Segoe UI", 7.75F, FontStyle.Bold);
            btnNew.ForeColor = Color.White;
            btnNew.Location = new Point(14, 30);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(102, 26);
            btnNew.TabIndex = 1;
            btnNew.Text = "+ New Preset";
            btnNew.Click += btnNew_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Transparent;
            btnDelete.ButtonStyle = RipButtonStyle.Danger;
            btnDelete.CornerRadius = 4;
            btnDelete.Enabled = false;
            btnDelete.Font = new Font("Segoe UI", 7.75F, FontStyle.Bold);
            btnDelete.ForeColor = Color.FromArgb(242, 242, 245);
            btnDelete.Location = new Point(122, 30);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(102, 26);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";
            btnDelete.Click += btnDelete_Click;
            // 
            // lstPresets
            // 
            lstPresets.BackColor = Color.FromArgb(10, 10, 12);
            lstPresets.BorderStyle = BorderStyle.FixedSingle;
            lstPresets.DrawMode = DrawMode.OwnerDrawFixed;
            lstPresets.Font = new Font("Segoe UI", 8.75F);
            lstPresets.ForeColor = Color.FromArgb(242, 242, 245);
            lstPresets.FormattingEnabled = true;
            lstPresets.IntegralHeight = false;
            lstPresets.ItemHeight = 40;
            lstPresets.Location = new Point(14, 64);
            lstPresets.Name = "lstPresets";
            lstPresets.Size = new Size(210, 336);
            lstPresets.TabIndex = 3;
            lstPresets.DrawItem += lstPresets_DrawItem;
            lstPresets.SelectedIndexChanged += lstPresets_SelectedIndexChanged;
            // 
            // lblCloneHdr
            // 
            lblCloneHdr.AutoSize = true;
            lblCloneHdr.BackColor = Color.FromArgb(14, 14, 18);
            lblCloneHdr.Font = new Font("Segoe UI", 7.25F, FontStyle.Bold);
            lblCloneHdr.ForeColor = Color.FromArgb(94, 94, 108);
            lblCloneHdr.Location = new Point(14, 412);
            lblCloneHdr.Name = "lblCloneHdr";
            lblCloneHdr.Size = new Size(112, 12);
            lblCloneHdr.TabIndex = 4;
            lblCloneHdr.Text = "START FROM BUILT-IN";
            // 
            // cmbCloneBuiltIn
            // 
            cmbCloneBuiltIn.BackColor = Color.FromArgb(26, 26, 32);
            cmbCloneBuiltIn.DrawMode = DrawMode.OwnerDrawFixed;
            cmbCloneBuiltIn.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCloneBuiltIn.Font = new Font("Segoe UI", 8.25F);
            cmbCloneBuiltIn.ForeColor = Color.FromArgb(242, 242, 245);
            cmbCloneBuiltIn.FormattingEnabled = true;
            cmbCloneBuiltIn.ItemHeight = 22;
            cmbCloneBuiltIn.Location = new Point(14, 428);
            cmbCloneBuiltIn.MaxDropDownItems = 12;
            cmbCloneBuiltIn.Name = "cmbCloneBuiltIn";
            cmbCloneBuiltIn.Size = new Size(150, 28);
            cmbCloneBuiltIn.TabIndex = 5;
            // 
            // btnClone
            // 
            btnClone.BackColor = Color.Transparent;
            btnClone.ButtonStyle = RipButtonStyle.Secondary;
            btnClone.CornerRadius = 4;
            btnClone.Font = new Font("Segoe UI", 7.75F, FontStyle.Bold);
            btnClone.ForeColor = Color.FromArgb(242, 242, 245);
            btnClone.Location = new Point(168, 428);
            btnClone.Name = "btnClone";
            btnClone.Size = new Size(56, 28);
            btnClone.TabIndex = 6;
            btnClone.Text = "Clone";
            btnClone.Click += btnClone_Click;
            // 
            // lineVert
            // 
            lineVert.BackColor = Color.FromArgb(38, 38, 46);
            lineVert.Location = new Point(239, 48);
            lineVert.Name = "lineVert";
            lineVert.Size = new Size(1, 474);
            lineVert.TabIndex = 1;
            // 
            // pnlEditor
            // 
            pnlEditor.AutoScroll = true;
            pnlEditor.AutoScrollMargin = new Size(0, 18);
            pnlEditor.BackColor = Color.FromArgb(10, 10, 12);
            pnlEditor.Controls.Add(lblName);
            pnlEditor.Controls.Add(txtName);
            pnlEditor.Controls.Add(lblDesc);
            pnlEditor.Controls.Add(txtDescription);
            pnlEditor.Controls.Add(lineDiv1);
            pnlEditor.Controls.Add(lblSlidersHdr);
            pnlEditor.Controls.Add(lblBass);
            pnlEditor.Controls.Add(lblBassVal);
            pnlEditor.Controls.Add(sldBass);
            pnlEditor.Controls.Add(lblMid);
            pnlEditor.Controls.Add(lblMidVal);
            pnlEditor.Controls.Add(sldMid);
            pnlEditor.Controls.Add(lblTreble);
            pnlEditor.Controls.Add(lblTrebleVal);
            pnlEditor.Controls.Add(sldTreble);
            pnlEditor.Controls.Add(lblHighPass);
            pnlEditor.Controls.Add(lblHighPassVal);
            pnlEditor.Controls.Add(sldHighPass);
            pnlEditor.Controls.Add(lblLowPass);
            pnlEditor.Controls.Add(lblLowPassVal);
            pnlEditor.Controls.Add(sldLowPass);
            pnlEditor.Controls.Add(lblSpeed);
            pnlEditor.Controls.Add(lblSpeedVal);
            pnlEditor.Controls.Add(sldSpeed);
            pnlEditor.Controls.Add(lblLinkPitch);
            pnlEditor.Controls.Add(tglLinkPitch);
            pnlEditor.Controls.Add(lblPitch);
            pnlEditor.Controls.Add(lblPitchVal);
            pnlEditor.Controls.Add(sldPitch);
            pnlEditor.Controls.Add(lblReverb);
            pnlEditor.Controls.Add(lblReverbVal);
            pnlEditor.Controls.Add(sldReverb);
            pnlEditor.Controls.Add(lblStereo);
            pnlEditor.Controls.Add(lblStereoVal);
            pnlEditor.Controls.Add(sldStereo);
            pnlEditor.Controls.Add(lblCrystal);
            pnlEditor.Controls.Add(lblCrystalVal);
            pnlEditor.Controls.Add(sldCrystal);
            pnlEditor.Controls.Add(lblComp);
            pnlEditor.Controls.Add(lblCompVal);
            pnlEditor.Controls.Add(sldComp);
            pnlEditor.Controls.Add(lblCrush);
            pnlEditor.Controls.Add(lblCrushVal);
            pnlEditor.Controls.Add(sldCrush);
            pnlEditor.Controls.Add(lblEightD);
            pnlEditor.Controls.Add(tglEightD);
            pnlEditor.Controls.Add(lblDeNoise);
            pnlEditor.Controls.Add(tglDeNoise);
            pnlEditor.Controls.Add(lineDiv2);
            pnlEditor.Controls.Add(lblRawHdr);
            pnlEditor.Controls.Add(lblRawMode);
            pnlEditor.Controls.Add(tglRawMode);
            pnlEditor.Controls.Add(txtFilterChain);
            pnlEditor.Controls.Add(btnTestFilter);
            pnlEditor.Controls.Add(lblTestStatus);
            pnlEditor.Location = new Point(240, 48);
            pnlEditor.Name = "pnlEditor";
            pnlEditor.Size = new Size(539, 474);
            pnlEditor.TabIndex = 2;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.BackColor = Color.FromArgb(10, 10, 12);
            lblName.Font = new Font("Segoe UI", 7.25F, FontStyle.Bold);
            lblName.ForeColor = Color.FromArgb(148, 148, 163);
            lblName.Location = new Point(18, 12);
            lblName.Name = "lblName";
            lblName.Size = new Size(72, 12);
            lblName.TabIndex = 0;
            lblName.Text = "PRESET NAME";
            // 
            // txtName
            // 
            txtName.BackColor = Color.Transparent;
            txtName.Font = new Font("Segoe UI", 9F);
            txtName.Location = new Point(18, 28);
            txtName.MaxLength = 60;
            txtName.Name = "txtName";
            txtName.PlaceholderText = "e.g. Late Night Phonk";
            txtName.ReadOnly = false;
            txtName.Size = new Size(230, 32);
            txtName.TabIndex = 1;
            // 
            // lblDesc
            // 
            lblDesc.AutoSize = true;
            lblDesc.BackColor = Color.FromArgb(10, 10, 12);
            lblDesc.Font = new Font("Segoe UI", 7.25F, FontStyle.Bold);
            lblDesc.ForeColor = Color.FromArgb(148, 148, 163);
            lblDesc.Location = new Point(258, 12);
            lblDesc.Name = "lblDesc";
            lblDesc.Size = new Size(118, 12);
            lblDesc.TabIndex = 2;
            lblDesc.Text = "DESCRIPTION (OPTIONAL)";
            // 
            // txtDescription
            // 
            txtDescription.BackColor = Color.Transparent;
            txtDescription.Font = new Font("Segoe UI", 9F);
            txtDescription.Location = new Point(258, 28);
            txtDescription.MaxLength = 140;
            txtDescription.Name = "txtDescription";
            txtDescription.PlaceholderText = "Short note about this preset";
            txtDescription.ReadOnly = false;
            txtDescription.Size = new Size(242, 32);
            txtDescription.TabIndex = 3;
            // 
            // lineDiv1
            // 
            lineDiv1.BackColor = Color.FromArgb(38, 38, 46);
            lineDiv1.Location = new Point(18, 72);
            lineDiv1.Name = "lineDiv1";
            lineDiv1.Size = new Size(482, 1);
            lineDiv1.TabIndex = 4;
            // 
            // lblSlidersHdr
            // 
            lblSlidersHdr.AutoSize = true;
            lblSlidersHdr.BackColor = Color.FromArgb(10, 10, 12);
            lblSlidersHdr.Font = new Font("Segoe UI", 7.75F, FontStyle.Bold);
            lblSlidersHdr.ForeColor = Color.FromArgb(148, 148, 163);
            lblSlidersHdr.Location = new Point(18, 82);
            lblSlidersHdr.Name = "lblSlidersHdr";
            lblSlidersHdr.Size = new Size(116, 13);
            lblSlidersHdr.TabIndex = 5;
            lblSlidersHdr.Text = "VISUAL FX BUILDER";
            // 
            // lblBass
            // 
            lblBass.AutoSize = true;
            lblBass.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblBass.ForeColor = Color.FromArgb(242, 242, 245);
            lblBass.Location = new Point(18, 106);
            lblBass.Name = "lblBass";
            lblBass.Size = new Size(80, 13);
            lblBass.TabIndex = 6;
            lblBass.Text = "Bass (90 Hz)";
            // 
            // lblBassVal
            // 
            lblBassVal.Font = new Font("Consolas", 8.25F, FontStyle.Bold);
            lblBassVal.ForeColor = Color.FromArgb(148, 148, 163);
            lblBassVal.Location = new Point(428, 106);
            lblBassVal.Name = "lblBassVal";
            lblBassVal.Size = new Size(72, 16);
            lblBassVal.TabIndex = 7;
            lblBassVal.Text = "0 dB";
            lblBassVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sldBass
            // 
            sldBass.BackColor = Color.Transparent;
            sldBass.Location = new Point(176, 103);
            sldBass.Minimum = -12;
            sldBass.Maximum = 12;
            sldBass.Name = "sldBass";
            sldBass.Size = new Size(246, 22);
            sldBass.TabIndex = 8;
            sldBass.Value = 0;
            sldBass.ValueChanged += BuilderControl_Changed;
            // 
            // lblMid
            // 
            lblMid.AutoSize = true;
            lblMid.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblMid.ForeColor = Color.FromArgb(242, 242, 245);
            lblMid.Location = new Point(18, 136);
            lblMid.Name = "lblMid";
            lblMid.Size = new Size(76, 13);
            lblMid.TabIndex = 9;
            lblMid.Text = "Mid (1 kHz)";
            // 
            // lblMidVal
            // 
            lblMidVal.Font = new Font("Consolas", 8.25F, FontStyle.Bold);
            lblMidVal.ForeColor = Color.FromArgb(148, 148, 163);
            lblMidVal.Location = new Point(428, 136);
            lblMidVal.Name = "lblMidVal";
            lblMidVal.Size = new Size(72, 16);
            lblMidVal.TabIndex = 10;
            lblMidVal.Text = "0 dB";
            lblMidVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sldMid
            // 
            sldMid.BackColor = Color.Transparent;
            sldMid.Location = new Point(176, 133);
            sldMid.Minimum = -12;
            sldMid.Maximum = 12;
            sldMid.Name = "sldMid";
            sldMid.Size = new Size(246, 22);
            sldMid.TabIndex = 11;
            sldMid.Value = 0;
            sldMid.ValueChanged += BuilderControl_Changed;
            // 
            // lblTreble
            // 
            lblTreble.AutoSize = true;
            lblTreble.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblTreble.ForeColor = Color.FromArgb(242, 242, 245);
            lblTreble.Location = new Point(18, 166);
            lblTreble.Name = "lblTreble";
            lblTreble.Size = new Size(88, 13);
            lblTreble.TabIndex = 12;
            lblTreble.Text = "Treble (9 kHz)";
            // 
            // lblTrebleVal
            // 
            lblTrebleVal.Font = new Font("Consolas", 8.25F, FontStyle.Bold);
            lblTrebleVal.ForeColor = Color.FromArgb(148, 148, 163);
            lblTrebleVal.Location = new Point(428, 166);
            lblTrebleVal.Name = "lblTrebleVal";
            lblTrebleVal.Size = new Size(72, 16);
            lblTrebleVal.TabIndex = 13;
            lblTrebleVal.Text = "0 dB";
            lblTrebleVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sldTreble
            // 
            sldTreble.BackColor = Color.Transparent;
            sldTreble.Location = new Point(176, 163);
            sldTreble.Minimum = -12;
            sldTreble.Maximum = 12;
            sldTreble.Name = "sldTreble";
            sldTreble.Size = new Size(246, 22);
            sldTreble.TabIndex = 14;
            sldTreble.Value = 0;
            sldTreble.ValueChanged += BuilderControl_Changed;
            // 
            // lblHighPass
            // 
            lblHighPass.AutoSize = true;
            lblHighPass.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblHighPass.ForeColor = Color.FromArgb(242, 242, 245);
            lblHighPass.Location = new Point(18, 196);
            lblHighPass.Name = "lblHighPass";
            lblHighPass.Size = new Size(92, 13);
            lblHighPass.TabIndex = 15;
            lblHighPass.Text = "High-Pass Cut";
            // 
            // lblHighPassVal
            // 
            lblHighPassVal.Font = new Font("Consolas", 8.25F, FontStyle.Bold);
            lblHighPassVal.ForeColor = Color.FromArgb(148, 148, 163);
            lblHighPassVal.Location = new Point(428, 196);
            lblHighPassVal.Name = "lblHighPassVal";
            lblHighPassVal.Size = new Size(72, 16);
            lblHighPassVal.TabIndex = 16;
            lblHighPassVal.Text = "Off";
            lblHighPassVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sldHighPass
            // 
            sldHighPass.BackColor = Color.Transparent;
            sldHighPass.Location = new Point(176, 193);
            sldHighPass.Minimum = 0;
            sldHighPass.Maximum = 500;
            sldHighPass.Name = "sldHighPass";
            sldHighPass.Size = new Size(246, 22);
            sldHighPass.TabIndex = 17;
            sldHighPass.Value = 0;
            sldHighPass.ValueChanged += BuilderControl_Changed;
            // 
            // lblLowPass
            // 
            lblLowPass.AutoSize = true;
            lblLowPass.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblLowPass.ForeColor = Color.FromArgb(242, 242, 245);
            lblLowPass.Location = new Point(18, 226);
            lblLowPass.Name = "lblLowPass";
            lblLowPass.Size = new Size(90, 13);
            lblLowPass.TabIndex = 18;
            lblLowPass.Text = "Low-Pass Cut";
            // 
            // lblLowPassVal
            // 
            lblLowPassVal.Font = new Font("Consolas", 8.25F, FontStyle.Bold);
            lblLowPassVal.ForeColor = Color.FromArgb(148, 148, 163);
            lblLowPassVal.Location = new Point(428, 226);
            lblLowPassVal.Name = "lblLowPassVal";
            lblLowPassVal.Size = new Size(72, 16);
            lblLowPassVal.TabIndex = 19;
            lblLowPassVal.Text = "Off";
            lblLowPassVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sldLowPass
            // 
            sldLowPass.BackColor = Color.Transparent;
            sldLowPass.Location = new Point(176, 223);
            sldLowPass.Minimum = 400;
            sldLowPass.Maximum = 20000;
            sldLowPass.Name = "sldLowPass";
            sldLowPass.Size = new Size(246, 22);
            sldLowPass.TabIndex = 20;
            sldLowPass.Value = 20000;
            sldLowPass.ValueChanged += BuilderControl_Changed;
            // 
            // lblSpeed
            // 
            lblSpeed.AutoSize = true;
            lblSpeed.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblSpeed.ForeColor = Color.FromArgb(242, 242, 245);
            lblSpeed.Location = new Point(18, 256);
            lblSpeed.Name = "lblSpeed";
            lblSpeed.Size = new Size(46, 13);
            lblSpeed.TabIndex = 21;
            lblSpeed.Text = "Speed";
            // 
            // lblSpeedVal
            // 
            lblSpeedVal.Font = new Font("Consolas", 8.25F, FontStyle.Bold);
            lblSpeedVal.ForeColor = Color.FromArgb(148, 148, 163);
            lblSpeedVal.Location = new Point(428, 256);
            lblSpeedVal.Name = "lblSpeedVal";
            lblSpeedVal.Size = new Size(72, 16);
            lblSpeedVal.TabIndex = 22;
            lblSpeedVal.Text = "100%";
            lblSpeedVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sldSpeed
            // 
            sldSpeed.BackColor = Color.Transparent;
            sldSpeed.Location = new Point(176, 253);
            sldSpeed.Minimum = 50;
            sldSpeed.Maximum = 150;
            sldSpeed.Name = "sldSpeed";
            sldSpeed.Size = new Size(246, 22);
            sldSpeed.TabIndex = 23;
            sldSpeed.Value = 100;
            sldSpeed.ValueChanged += BuilderControl_Changed;
            // 
            // lblLinkPitch
            // 
            lblLinkPitch.AutoSize = true;
            lblLinkPitch.Font = new Font("Segoe UI", 8F);
            lblLinkPitch.ForeColor = Color.FromArgb(148, 148, 163);
            lblLinkPitch.Location = new Point(32, 286);
            lblLinkPitch.Name = "lblLinkPitch";
            lblLinkPitch.Size = new Size(240, 13);
            lblLinkPitch.TabIndex = 24;
            lblLinkPitch.Text = "Link pitch to speed (tape / Nightcore / Slowed)";
            // 
            // tglLinkPitch
            // 
            tglLinkPitch.BackColor = Color.Transparent;
            tglLinkPitch.Checked = true;
            tglLinkPitch.Location = new Point(458, 282);
            tglLinkPitch.Name = "tglLinkPitch";
            tglLinkPitch.Size = new Size(42, 22);
            tglLinkPitch.TabIndex = 25;
            tglLinkPitch.CheckedChanged += BuilderControl_Changed;
            // 
            // lblPitch
            // 
            lblPitch.AutoSize = true;
            lblPitch.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblPitch.ForeColor = Color.FromArgb(148, 148, 163);
            lblPitch.Location = new Point(18, 316);
            lblPitch.Name = "lblPitch";
            lblPitch.Size = new Size(106, 13);
            lblPitch.TabIndex = 26;
            lblPitch.Text = "Pitch Shift (st)";
            // 
            // lblPitchVal
            // 
            lblPitchVal.Font = new Font("Consolas", 8.25F, FontStyle.Bold);
            lblPitchVal.ForeColor = Color.FromArgb(148, 148, 163);
            lblPitchVal.Location = new Point(428, 316);
            lblPitchVal.Name = "lblPitchVal";
            lblPitchVal.Size = new Size(72, 16);
            lblPitchVal.TabIndex = 27;
            lblPitchVal.Text = "0 st";
            lblPitchVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sldPitch
            // 
            sldPitch.BackColor = Color.Transparent;
            sldPitch.Enabled = false;
            sldPitch.Location = new Point(176, 313);
            sldPitch.Minimum = -6;
            sldPitch.Maximum = 6;
            sldPitch.Name = "sldPitch";
            sldPitch.Size = new Size(246, 22);
            sldPitch.TabIndex = 28;
            sldPitch.Value = 0;
            sldPitch.ValueChanged += BuilderControl_Changed;
            // 
            // lblReverb
            // 
            lblReverb.AutoSize = true;
            lblReverb.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblReverb.ForeColor = Color.FromArgb(242, 242, 245);
            lblReverb.Location = new Point(18, 346);
            lblReverb.Name = "lblReverb";
            lblReverb.Size = new Size(92, 13);
            lblReverb.TabIndex = 29;
            lblReverb.Text = "Reverb / Echo";
            // 
            // lblReverbVal
            // 
            lblReverbVal.Font = new Font("Consolas", 8.25F, FontStyle.Bold);
            lblReverbVal.ForeColor = Color.FromArgb(148, 148, 163);
            lblReverbVal.Location = new Point(428, 346);
            lblReverbVal.Name = "lblReverbVal";
            lblReverbVal.Size = new Size(72, 16);
            lblReverbVal.TabIndex = 30;
            lblReverbVal.Text = "Off";
            lblReverbVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sldReverb
            // 
            sldReverb.BackColor = Color.Transparent;
            sldReverb.Location = new Point(176, 343);
            sldReverb.Minimum = 0;
            sldReverb.Maximum = 100;
            sldReverb.Name = "sldReverb";
            sldReverb.Size = new Size(246, 22);
            sldReverb.TabIndex = 31;
            sldReverb.Value = 0;
            sldReverb.ValueChanged += BuilderControl_Changed;
            // 
            // lblStereo
            // 
            lblStereo.AutoSize = true;
            lblStereo.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblStereo.ForeColor = Color.FromArgb(242, 242, 245);
            lblStereo.Location = new Point(18, 376);
            lblStereo.Name = "lblStereo";
            lblStereo.Size = new Size(84, 13);
            lblStereo.TabIndex = 32;
            lblStereo.Text = "Stereo Width";
            // 
            // lblStereoVal
            // 
            lblStereoVal.Font = new Font("Consolas", 8.25F, FontStyle.Bold);
            lblStereoVal.ForeColor = Color.FromArgb(148, 148, 163);
            lblStereoVal.Location = new Point(428, 376);
            lblStereoVal.Name = "lblStereoVal";
            lblStereoVal.Size = new Size(72, 16);
            lblStereoVal.TabIndex = 33;
            lblStereoVal.Text = "100%";
            lblStereoVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sldStereo
            // 
            sldStereo.BackColor = Color.Transparent;
            sldStereo.Location = new Point(176, 373);
            sldStereo.Minimum = 0;
            sldStereo.Maximum = 200;
            sldStereo.Name = "sldStereo";
            sldStereo.Size = new Size(246, 22);
            sldStereo.TabIndex = 34;
            sldStereo.Value = 100;
            sldStereo.ValueChanged += BuilderControl_Changed;
            // 
            // lblCrystal
            // 
            lblCrystal.AutoSize = true;
            lblCrystal.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblCrystal.ForeColor = Color.FromArgb(242, 242, 245);
            lblCrystal.Location = new Point(18, 406);
            lblCrystal.Name = "lblCrystal";
            lblCrystal.Size = new Size(124, 13);
            lblCrystal.TabIndex = 35;
            lblCrystal.Text = "Clarity (Crystalizer)";
            // 
            // lblCrystalVal
            // 
            lblCrystalVal.Font = new Font("Consolas", 8.25F, FontStyle.Bold);
            lblCrystalVal.ForeColor = Color.FromArgb(148, 148, 163);
            lblCrystalVal.Location = new Point(428, 406);
            lblCrystalVal.Name = "lblCrystalVal";
            lblCrystalVal.Size = new Size(72, 16);
            lblCrystalVal.TabIndex = 36;
            lblCrystalVal.Text = "Off";
            lblCrystalVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sldCrystal
            // 
            sldCrystal.BackColor = Color.Transparent;
            sldCrystal.Location = new Point(176, 403);
            sldCrystal.Minimum = 0;
            sldCrystal.Maximum = 100;
            sldCrystal.Name = "sldCrystal";
            sldCrystal.Size = new Size(246, 22);
            sldCrystal.TabIndex = 37;
            sldCrystal.Value = 0;
            sldCrystal.ValueChanged += BuilderControl_Changed;
            // 
            // lblComp
            // 
            lblComp.AutoSize = true;
            lblComp.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblComp.ForeColor = Color.FromArgb(242, 242, 245);
            lblComp.Location = new Point(18, 436);
            lblComp.Name = "lblComp";
            lblComp.Size = new Size(84, 13);
            lblComp.TabIndex = 38;
            lblComp.Text = "Compression";
            // 
            // lblCompVal
            // 
            lblCompVal.Font = new Font("Consolas", 8.25F, FontStyle.Bold);
            lblCompVal.ForeColor = Color.FromArgb(148, 148, 163);
            lblCompVal.Location = new Point(428, 436);
            lblCompVal.Name = "lblCompVal";
            lblCompVal.Size = new Size(72, 16);
            lblCompVal.TabIndex = 39;
            lblCompVal.Text = "Off";
            lblCompVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sldComp
            // 
            sldComp.BackColor = Color.Transparent;
            sldComp.Location = new Point(176, 433);
            sldComp.Minimum = 0;
            sldComp.Maximum = 100;
            sldComp.Name = "sldComp";
            sldComp.Size = new Size(246, 22);
            sldComp.TabIndex = 40;
            sldComp.Value = 0;
            sldComp.ValueChanged += BuilderControl_Changed;
            // 
            // lblCrush
            // 
            lblCrush.AutoSize = true;
            lblCrush.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblCrush.ForeColor = Color.FromArgb(242, 242, 245);
            lblCrush.Location = new Point(18, 466);
            lblCrush.Name = "lblCrush";
            lblCrush.Size = new Size(92, 13);
            lblCrush.TabIndex = 41;
            lblCrush.Text = "Lo-Fi Bitcrush";
            // 
            // lblCrushVal
            // 
            lblCrushVal.Font = new Font("Consolas", 8.25F, FontStyle.Bold);
            lblCrushVal.ForeColor = Color.FromArgb(148, 148, 163);
            lblCrushVal.Location = new Point(428, 466);
            lblCrushVal.Name = "lblCrushVal";
            lblCrushVal.Size = new Size(72, 16);
            lblCrushVal.TabIndex = 42;
            lblCrushVal.Text = "Off";
            lblCrushVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sldCrush
            // 
            sldCrush.BackColor = Color.Transparent;
            sldCrush.Location = new Point(176, 463);
            sldCrush.Minimum = 0;
            sldCrush.Maximum = 100;
            sldCrush.Name = "sldCrush";
            sldCrush.Size = new Size(246, 22);
            sldCrush.TabIndex = 43;
            sldCrush.Value = 0;
            sldCrush.ValueChanged += BuilderControl_Changed;
            // 
            // lblEightD
            // 
            lblEightD.AutoSize = true;
            lblEightD.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblEightD.ForeColor = Color.FromArgb(242, 242, 245);
            lblEightD.Location = new Point(18, 498);
            lblEightD.Name = "lblEightD";
            lblEightD.Size = new Size(140, 13);
            lblEightD.TabIndex = 44;
            lblEightD.Text = "8D Orbiting Auto-Pan";
            // 
            // tglEightD
            // 
            tglEightD.BackColor = Color.Transparent;
            tglEightD.Checked = false;
            tglEightD.Location = new Point(196, 494);
            tglEightD.Name = "tglEightD";
            tglEightD.Size = new Size(42, 22);
            tglEightD.TabIndex = 45;
            tglEightD.CheckedChanged += BuilderControl_Changed;
            // 
            // lblDeNoise
            // 
            lblDeNoise.AutoSize = true;
            lblDeNoise.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblDeNoise.ForeColor = Color.FromArgb(242, 242, 245);
            lblDeNoise.Location = new Point(282, 498);
            lblDeNoise.Name = "lblDeNoise";
            lblDeNoise.Size = new Size(100, 13);
            lblDeNoise.TabIndex = 46;
            lblDeNoise.Text = "De-Noise (FFT)";
            // 
            // tglDeNoise
            // 
            tglDeNoise.BackColor = Color.Transparent;
            tglDeNoise.Checked = false;
            tglDeNoise.Location = new Point(458, 494);
            tglDeNoise.Name = "tglDeNoise";
            tglDeNoise.Size = new Size(42, 22);
            tglDeNoise.TabIndex = 47;
            tglDeNoise.CheckedChanged += BuilderControl_Changed;
            // 
            // lineDiv2
            // 
            lineDiv2.BackColor = Color.FromArgb(38, 38, 46);
            lineDiv2.Location = new Point(18, 530);
            lineDiv2.Name = "lineDiv2";
            lineDiv2.Size = new Size(482, 1);
            lineDiv2.TabIndex = 48;
            // 
            // lblRawHdr
            // 
            lblRawHdr.AutoSize = true;
            lblRawHdr.Font = new Font("Segoe UI", 7.75F, FontStyle.Bold);
            lblRawHdr.ForeColor = Color.FromArgb(148, 148, 163);
            lblRawHdr.Location = new Point(18, 542);
            lblRawHdr.Name = "lblRawHdr";
            lblRawHdr.Size = new Size(156, 13);
            lblRawHdr.TabIndex = 49;
            lblRawHdr.Text = "FFMPEG FILTER CHAIN (-af)";
            // 
            // lblRawMode
            // 
            lblRawMode.AutoSize = true;
            lblRawMode.Font = new Font("Segoe UI", 8F);
            lblRawMode.ForeColor = Color.FromArgb(148, 148, 163);
            lblRawMode.Location = new Point(316, 542);
            lblRawMode.Name = "lblRawMode";
            lblRawMode.Size = new Size(134, 13);
            lblRawMode.TabIndex = 50;
            lblRawMode.Text = "Edit raw chain manually";
            // 
            // tglRawMode
            // 
            tglRawMode.BackColor = Color.Transparent;
            tglRawMode.Checked = false;
            tglRawMode.Location = new Point(458, 538);
            tglRawMode.Name = "tglRawMode";
            tglRawMode.Size = new Size(42, 22);
            tglRawMode.TabIndex = 51;
            tglRawMode.CheckedChanged += tglRawMode_CheckedChanged;
            // 
            // txtFilterChain
            // 
            txtFilterChain.BackColor = Color.FromArgb(22, 22, 28);
            txtFilterChain.BorderStyle = BorderStyle.FixedSingle;
            txtFilterChain.Font = new Font("Consolas", 8.5F);
            txtFilterChain.ForeColor = Color.FromArgb(200, 200, 212);
            txtFilterChain.Location = new Point(18, 566);
            txtFilterChain.Multiline = true;
            txtFilterChain.Name = "txtFilterChain";
            txtFilterChain.ReadOnly = true;
            txtFilterChain.ScrollBars = ScrollBars.Vertical;
            txtFilterChain.Size = new Size(482, 58);
            txtFilterChain.TabIndex = 52;
            txtFilterChain.TextChanged += txtFilterChain_TextChanged;
            // 
            // btnTestFilter
            // 
            btnTestFilter.BackColor = Color.Transparent;
            btnTestFilter.ButtonStyle = RipButtonStyle.Secondary;
            btnTestFilter.CornerRadius = 4;
            btnTestFilter.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnTestFilter.ForeColor = Color.FromArgb(242, 242, 245);
            btnTestFilter.Location = new Point(18, 632);
            btnTestFilter.Name = "btnTestFilter";
            btnTestFilter.Size = new Size(92, 28);
            btnTestFilter.TabIndex = 53;
            btnTestFilter.Text = "Test Filter";
            btnTestFilter.Click += btnTestFilter_Click;
            // 
            // lblTestStatus
            // 
            lblTestStatus.AutoEllipsis = true;
            lblTestStatus.Font = new Font("Segoe UI", 8F);
            lblTestStatus.ForeColor = Color.FromArgb(148, 148, 163);
            lblTestStatus.Location = new Point(118, 632);
            lblTestStatus.Name = "lblTestStatus";
            lblTestStatus.Size = new Size(382, 28);
            lblTestStatus.TabIndex = 54;
            lblTestStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.FromArgb(18, 18, 22);
            pnlFooter.Controls.Add(lineFooterTop);
            pnlFooter.Controls.Add(btnReset);
            pnlFooter.Controls.Add(btnClose);
            pnlFooter.Controls.Add(btnSave);
            pnlFooter.Controls.Add(btnSaveAndUse);
            pnlFooter.Location = new Point(1, 522);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(778, 57);
            pnlFooter.TabIndex = 3;
            // 
            // lineFooterTop
            // 
            lineFooterTop.BackColor = Color.FromArgb(38, 38, 46);
            lineFooterTop.Location = new Point(0, 0);
            lineFooterTop.Name = "lineFooterTop";
            lineFooterTop.Size = new Size(778, 1);
            lineFooterTop.TabIndex = 0;
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.Transparent;
            btnReset.ButtonStyle = RipButtonStyle.Ghost;
            btnReset.CornerRadius = 5;
            btnReset.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnReset.ForeColor = Color.FromArgb(148, 148, 163);
            btnReset.Location = new Point(16, 13);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(106, 32);
            btnReset.TabIndex = 1;
            btnReset.Text = "Reset Sliders";
            btnReset.Click += btnReset_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.Transparent;
            btnClose.ButtonStyle = RipButtonStyle.Secondary;
            btnClose.CornerRadius = 5;
            btnClose.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnClose.ForeColor = Color.FromArgb(242, 242, 245);
            btnClose.Location = new Point(430, 13);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(84, 32);
            btnClose.TabIndex = 2;
            btnClose.Text = "Close";
            btnClose.Click += btnClose_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Transparent;
            btnSave.ButtonStyle = RipButtonStyle.Secondary;
            btnSave.CornerRadius = 5;
            btnSave.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnSave.ForeColor = Color.FromArgb(242, 242, 245);
            btnSave.Location = new Point(522, 13);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(108, 32);
            btnSave.TabIndex = 3;
            btnSave.Text = "Save Preset";
            btnSave.Click += btnSave_Click;
            // 
            // btnSaveAndUse
            // 
            btnSaveAndUse.BackColor = Color.Transparent;
            btnSaveAndUse.ButtonStyle = RipButtonStyle.Primary;
            btnSaveAndUse.CornerRadius = 5;
            btnSaveAndUse.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnSaveAndUse.ForeColor = Color.White;
            btnSaveAndUse.Location = new Point(638, 13);
            btnSaveAndUse.Name = "btnSaveAndUse";
            btnSaveAndUse.Size = new Size(124, 32);
            btnSaveAndUse.TabIndex = 4;
            btnSaveAndUse.Text = "Save & Use";
            btnSaveAndUse.Click += btnSaveAndUse_Click;
            // 
            // FxPresetEditorDlg
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(10, 10, 12);
            ClientSize = new Size(780, 580);
            Controls.Add(ripWindow);
            ForeColor = Color.FromArgb(242, 242, 245);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FxPresetEditorDlg";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Custom Audio FX Presets";
            Load += FxPresetEditorDlg_Load;
            ripWindow.ResumeLayout(false);
            pnlLeft.ResumeLayout(false);
            pnlLeft.PerformLayout();
            pnlEditor.ResumeLayout(false);
            pnlEditor.PerformLayout();
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private RipWindowContainer ripWindow = null!;
        private Panel pnlLeft = null!;
        private Label lblSavedHdr = null!;
        private RipButton btnNew = null!;
        private RipButton btnDelete = null!;
        private ListBox lstPresets = null!;
        private Label lblCloneHdr = null!;
        private RipComboBox cmbCloneBuiltIn = null!;
        private RipButton btnClone = null!;
        private Panel lineVert = null!;
        private Panel pnlEditor = null!;
        private Label lblName = null!;
        private RipTextBox txtName = null!;
        private Label lblDesc = null!;
        private RipTextBox txtDescription = null!;
        private Panel lineDiv1 = null!;
        private Label lblSlidersHdr = null!;
        private Label lblBass = null!;
        private Label lblBassVal = null!;
        private RipSlider sldBass = null!;
        private Label lblMid = null!;
        private Label lblMidVal = null!;
        private RipSlider sldMid = null!;
        private Label lblTreble = null!;
        private Label lblTrebleVal = null!;
        private RipSlider sldTreble = null!;
        private Label lblHighPass = null!;
        private Label lblHighPassVal = null!;
        private RipSlider sldHighPass = null!;
        private Label lblLowPass = null!;
        private Label lblLowPassVal = null!;
        private RipSlider sldLowPass = null!;
        private Label lblSpeed = null!;
        private Label lblSpeedVal = null!;
        private RipSlider sldSpeed = null!;
        private Label lblLinkPitch = null!;
        private RipToggle tglLinkPitch = null!;
        private Label lblPitch = null!;
        private Label lblPitchVal = null!;
        private RipSlider sldPitch = null!;
        private Label lblReverb = null!;
        private Label lblReverbVal = null!;
        private RipSlider sldReverb = null!;
        private Label lblStereo = null!;
        private Label lblStereoVal = null!;
        private RipSlider sldStereo = null!;
        private Label lblCrystal = null!;
        private Label lblCrystalVal = null!;
        private RipSlider sldCrystal = null!;
        private Label lblComp = null!;
        private Label lblCompVal = null!;
        private RipSlider sldComp = null!;
        private Label lblCrush = null!;
        private Label lblCrushVal = null!;
        private RipSlider sldCrush = null!;
        private Label lblEightD = null!;
        private RipToggle tglEightD = null!;
        private Label lblDeNoise = null!;
        private RipToggle tglDeNoise = null!;
        private Panel lineDiv2 = null!;
        private Label lblRawHdr = null!;
        private Label lblRawMode = null!;
        private RipToggle tglRawMode = null!;
        private TextBox txtFilterChain = null!;
        private RipButton btnTestFilter = null!;
        private Label lblTestStatus = null!;
        private Panel pnlFooter = null!;
        private Panel lineFooterTop = null!;
        private RipButton btnReset = null!;
        private RipButton btnClose = null!;
        private RipButton btnSave = null!;
        private RipButton btnSaveAndUse = null!;
    }
}
