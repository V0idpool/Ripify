#nullable enable

using Microsoft.Web.WebView2.Core;
using Ripify.Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ripify
{
    public partial class YouTubeLoginDlg : Form
    {
        public int ExportedCookieCount { get; private set; }

        public YouTubeLoginDlg()
        {
            InitializeComponent();
        }

        private async void YouTubeLoginDlg_Load(object? sender, EventArgs e)
        {
            btnSaveCookies.Enabled = false;
            lblLoginStatus.Text = "Starting embedded browser...";

            try
            {
                string userDataDir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Ripify",
                    "WebView2");
                Directory.CreateDirectory(userDataDir);

                var env = await CoreWebView2Environment.CreateAsync(null, userDataDir);
                await webView.EnsureCoreWebView2Async(env);

                webView.CoreWebView2.NavigationCompleted += CoreWebView2_NavigationCompleted;
                webView.CoreWebView2.Navigate("https://www.youtube.com/");

                btnSaveCookies.Enabled = true;
                lblLoginStatus.Text = "Sign in to YouTube above, then click Save cookies.txt.";
            }
            catch (Exception ex)
            {
                lblLoginStatus.Text = "WebView2 failed to start.";
                MessageBox.Show(
                    $"Could not initialize embedded browser:\n{ex.Message}",
                    "YouTube Sign In",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void CoreWebView2_NavigationCompleted(object? sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            if (IsDisposed || webView.CoreWebView2 == null) return;
            string current = webView.CoreWebView2.Source ?? string.Empty;
            if (current.Contains("youtube.com", StringComparison.OrdinalIgnoreCase))
            {
                lblLoginStatus.Text = "Ready | once signed in, click Save cookies.txt.";
            }
        }

        private async void btnSaveCookies_Click(object? sender, EventArgs e)
        {
            if (webView.CoreWebView2 == null) return;

            btnSaveCookies.Enabled = false;
            lblLoginStatus.Text = "Reading YouTube session cookies...";

            try
            {
                var manager = webView.CoreWebView2.CookieManager;
                var allCookies = new List<CoreWebView2Cookie>();

                string[] targets =
                {
                    "https://www.youtube.com",
                    "https://music.youtube.com",
                    "https://accounts.google.com",
                    "https://www.google.com"
                };

                foreach (string uri in targets)
                {
                    var list = await manager.GetCookiesAsync(uri);
                    if (list != null) allCookies.AddRange(list);
                }

                bool looksSignedIn = allCookies.Any(c =>
                    c.Name.Equals("LOGIN_INFO", StringComparison.OrdinalIgnoreCase) ||
                    c.Name.Equals("SAPISID", StringComparison.OrdinalIgnoreCase) ||
                    c.Name.Equals("__Secure-3PAPISID", StringComparison.OrdinalIgnoreCase));

                if (!looksSignedIn)
                {
                    var warn = MessageBox.Show(
                        "You don't appear to be signed into a YouTube account yet.\n\nSave cookies anyway?",
                        "Not Signed In",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (warn != DialogResult.Yes)
                    {
                        btnSaveCookies.Enabled = true;
                        lblLoginStatus.Text = "Click Sign In on YouTube, then click Save cookies.txt.";
                        return;
                    }
                }

                int written = CookieHelper.WriteNetscapeCookiesFile(allCookies, CookieHelper.CookiesFilePath);
                ExportedCookieCount = written;

                MessageBox.Show(
                    $"Saved {written} cookies to cookies.txt.\n\nRipify is ready to download with your YouTube session.",
                    "Cookies Saved",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                btnSaveCookies.Enabled = true;
                lblLoginStatus.Text = "Failed to export cookies.";
                MessageBox.Show($"Could not export cookies:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}