#nullable enable

using Microsoft.Web.WebView2.Core;
using Ripify.Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Ripify
{
    public partial class YouTubeLoginDlg : Form
    {
        public int ExportedCookieCount { get; private set; }
        private bool _navSubscribed;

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
                string userDataDir = AppPaths.WebView2UserDataDir;
                Directory.CreateDirectory(userDataDir);

                var env = await CoreWebView2Environment.CreateAsync(null, userDataDir);
                if (IsDisposed || Disposing || webView.IsDisposed) return;

                await webView.EnsureCoreWebView2Async(env);
                if (IsDisposed || Disposing || webView.IsDisposed || webView.CoreWebView2 == null) return;

                webView.CoreWebView2.NavigationCompleted += CoreWebView2_NavigationCompleted;
                _navSubscribed = true;
                webView.CoreWebView2.Navigate("https://www.youtube.com/");

                btnSaveCookies.Enabled = true;
                lblLoginStatus.Text = "Sign in to YouTube above, then click Save cookies.txt.";
            }
            catch (Exception ex)
            {
                if (IsDisposed || Disposing) return;

                lblLoginStatus.Text = "WebView2 failed to start.";
                MessageBox.Show(
                    $"Could not initialize embedded browser:\n{ex.Message}",
                    "YouTube Sign In",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_navSubscribed)
            {
                try
                {
                    if (!webView.IsDisposed && webView.CoreWebView2 != null)
                        webView.CoreWebView2.NavigationCompleted -= CoreWebView2_NavigationCompleted;
                }
                catch { }
                _navSubscribed = false;
            }

            base.OnFormClosing(e);
        }

        private void CoreWebView2_NavigationCompleted(object? sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            if (IsDisposed || Disposing || webView.IsDisposed || webView.CoreWebView2 == null) return;
            string current = webView.CoreWebView2.Source ?? string.Empty;
            if (current.Contains("youtube.com", StringComparison.OrdinalIgnoreCase))
            {
                lblLoginStatus.Text = "Ready | once signed in, click Save cookies.txt.";
            }
        }

        private async void btnSaveCookies_Click(object? sender, EventArgs e)
        {
            if (IsDisposed || webView.IsDisposed || webView.CoreWebView2 == null) return;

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
                    if (IsDisposed || Disposing || webView.IsDisposed) return;
                    var list = await manager.GetCookiesAsync(uri);
                    if (list != null) allCookies.AddRange(list);
                }

                if (IsDisposed || Disposing) return;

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

                    if (IsDisposed || Disposing) return;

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

                if (IsDisposed || Disposing) return;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                if (IsDisposed || Disposing) return;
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
