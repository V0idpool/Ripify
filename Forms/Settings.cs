#nullable enable

using AngleSharp.Dom;
using Ripify.Helpers;
using System;
using System.IO;
using System.Windows.Forms;

namespace Ripify
{
    public partial class Settings : Form
    {
        public Settings()
        {
            InitializeComponent();
        }

        private void Settings_Load(object? sender, EventArgs e)
        {
            try
            {
                if (this.Icon != null)
                    ripWindow.IconImage = this.Icon.ToBitmap();
            }
            catch { }

            string cfgPath = Path.Combine(Application.StartupPath, "UserCFG.ini");
            if (!File.Exists(cfgPath))
            {
                SaveFiles.SaveToDisk("UserCFG.ini", cfgPath);
            }

            string savedFolder = IniHandler.UserSettings(cfgPath, "DownloadPath");
            if (string.IsNullOrWhiteSpace(savedFolder) ||
                savedFolder.Equals("Folder To Store Downloads...", StringComparison.OrdinalIgnoreCase) ||
                savedFolder.Equals("Input Download Path Here...", StringComparison.OrdinalIgnoreCase))
            {
                downloadPath.Text = string.Empty;
            }
            else
            {
                downloadPath.Text = savedFolder;
            }

            if (int.TryParse(IniHandler.UserSettings(cfgPath, "MaxDownloads"), out int maxDownloads))
            {
                concurrentDownloads.Value = Math.Clamp(maxDownloads, (int)concurrentDownloads.Minimum, (int)concurrentDownloads.Maximum);
            }
            else
            {
                concurrentDownloads.Value = 1;
            }
        }

        private void browseFolder_Click(object? sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(downloadPath.Text) && Directory.Exists(downloadPath.Text))
                downloadFolderDlg.SelectedPath = downloadPath.Text;

            if (downloadFolderDlg.ShowDialog(this) == DialogResult.OK)
                downloadPath.Text = downloadFolderDlg.SelectedPath;
        }

        private void saveSettingsBtn_Click(object? sender, EventArgs e)
        {
            string cfgPath = Path.Combine(Application.StartupPath, "UserCFG.ini");
            var ini = new IniHandler { Path = cfgPath };

            string cleanPath = downloadPath.Text.Trim();
            ini.WriteValue("Settings", "DownloadPath", cleanPath, ini.GetPath());
            ini.WriteValue("Settings", "MaxDownloads", ((int)concurrentDownloads.Value).ToString(), ini.GetPath());

            DialogResult = DialogResult.OK;
            Close();
        }

        private void cancelBtn_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}