#nullable enable

using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Ripify.Helpers;

namespace Ripify
{
    public partial class TrackEditDlg : Form
    {
        private readonly TrackInfo _track;
        private string _selectedCoverFilePath = string.Empty;
        private bool _syncingCover;

        public TrackEditDlg()
        {
            InitializeComponent();
            _track = new TrackInfo();
        }

        public TrackEditDlg(TrackInfo track) : this()
        {
            _track = track;
            txtTitle.Text = track.Title;
            txtArtist.Text = track.Artist;
            txtAlbum.Text = track.Album;
            txtGenre.Text = track.Genre;
            numTrack.Value = Math.Clamp(track.TrackNumber, (int)numTrack.Minimum, (int)numTrack.Maximum);

            _selectedCoverFilePath = track.CoverFilePath;

            _syncingCover = true;
            txtCoverUrl.Text = string.IsNullOrWhiteSpace(_selectedCoverFilePath) ? track.CoverUrl : string.Empty;
            _syncingCover = false;
        }

        private async void TrackEditDlg_Load(object? sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(_selectedCoverFilePath) && File.Exists(_selectedCoverFilePath))
            {
                LoadLocalCoverPreview(_selectedCoverFilePath);
                return;
            }

            if (!string.IsNullOrWhiteSpace(txtCoverUrl.Text))
            {
                lblCoverSource.Text = "Using image URL";
                byte[]? bytes = await MetadataHelper.DownloadImageAsBytes(txtCoverUrl.Text.Trim());
                if (!IsDisposed && string.IsNullOrWhiteSpace(_selectedCoverFilePath) && bytes is { Length: > 0 })
                {
                    SetCoverPreview(bytes);
                }
            }
            else
            {
                lblCoverSource.Text = "Default (Spotify / YouTube thumbnail)";
            }
        }

        private void TrackEditDlg_FormClosed(object? sender, FormClosedEventArgs e)
        {
            SetCoverPreview(null);
        }

        private void LoadLocalCoverPreview(string path)
        {
            try
            {
                byte[] bytes = File.ReadAllBytes(path);
                SetCoverPreview(bytes);
                lblCoverSource.Text = $"Local file: {Path.GetFileName(path)}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not load image:\n{ex.Message}", "Album Cover", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetCoverPreview(byte[]? imageBytes)
        {
            Image? old = picCover.Image;
            picCover.Image = null;
            old?.Dispose();

            if (imageBytes is not { Length: > 0 })
                return;

            try
            {
                using var ms = new MemoryStream(imageBytes);
                using var temp = Image.FromStream(ms);
                picCover.Image = new Bitmap(temp);
            }
            catch { }
        }

        private void btnUploadCover_Click(object? sender, EventArgs e)
        {
            if (ofdCoverArt.ShowDialog(this) != DialogResult.OK)
                return;

            _selectedCoverFilePath = ofdCoverArt.FileName;

            _syncingCover = true;
            txtCoverUrl.Text = string.Empty;
            _syncingCover = false;

            LoadLocalCoverPreview(_selectedCoverFilePath);
        }

        private void btnClearCover_Click(object? sender, EventArgs e)
        {
            _selectedCoverFilePath = string.Empty;

            _syncingCover = true;
            txtCoverUrl.Text = string.Empty;
            _syncingCover = false;

            SetCoverPreview(null);
            lblCoverSource.Text = "Default (YouTube thumbnail)";
        }

        private void txtCoverUrl_TextChanged(object? sender, EventArgs e)
        {
            if (_syncingCover) return;

            string url = txtCoverUrl.Text.Trim();
            if (!string.IsNullOrWhiteSpace(url))
            {
                _selectedCoverFilePath = string.Empty;
                lblCoverSource.Text = "Using custom image URL";
            }
            else if (string.IsNullOrWhiteSpace(_selectedCoverFilePath))
            {
                SetCoverPreview(null);
                lblCoverSource.Text = "Default (YouTube thumbnail)";
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
                Close();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            string title = txtTitle.Text.Trim();
            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Track title cannot be empty.", "Edit Track", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Base.Focus();
                return;
            }

            _track.Title = title;
            _track.Artist = txtArtist.Text.Trim();
            _track.Album = txtAlbum.Text.Trim();
            _track.Genre = txtGenre.Text.Trim();
            _track.CoverFilePath = _selectedCoverFilePath;
            _track.CoverUrl = string.IsNullOrWhiteSpace(_selectedCoverFilePath) ? txtCoverUrl.Text.Trim() : string.Empty;
            _track.TrackNumber = (int)numTrack.Value;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}