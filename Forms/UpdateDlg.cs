#pragma warning disable WFO1000
#nullable enable

using System;
using System.Windows.Forms;

namespace Ripify
{
    public partial class UpdateDlg : Form
    {
        public UpdateDlg()
        {
            InitializeComponent();
        }

        public UpdateDlg(string currentVer, string latestVer, string releaseNotes) : this()
        {
            string cur = (currentVer ?? string.Empty).Trim().TrimStart('v', 'V');
            string latest = (latestVer ?? string.Empty).Trim().TrimStart('v', 'V');

            lblHeader.Text = $"Ripify v{latest} Update Available";
            lblVersionDiff.Text = $"Current: v{cur}  /  New: v{latest}";
            txtNotes.Text = string.IsNullOrWhiteSpace(releaseNotes)
                ? "A newer build of Ripify is now on the GitHub Releases page!"
                : releaseNotes.Trim();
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

        private void btnDownload_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnLater_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}