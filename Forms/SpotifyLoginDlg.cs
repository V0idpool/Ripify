#pragma warning disable WFO1000
#nullable enable

using Microsoft.Web.WebView2.Core;
using Ripify.Helpers;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ripify
{
    public partial class SpotifyLoginDlg : Form
    {
        private bool _navSubscribed;

        public bool IsSignedIn { get; private set; }
        public bool SessionChanged { get; private set; }

        public SpotifyLoginDlg()
        {
            InitializeComponent();
        }

        private async void SpotifyLoginDlg_Load(object? sender, EventArgs e)
        {
            btnSaveSession.Enabled = false;
            btnSignOut.Enabled = false;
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
                webView.CoreWebView2.Navigate("https://open.spotify.com/");

                btnSaveSession.Enabled = true;
                btnSignOut.Enabled = true;
                await RefreshLoginStateAsync();
            }
            catch (Exception ex)
            {
                if (IsDisposed || Disposing) return;

                lblLoginStatus.Text = "WebView2 failed to start.";
                MessageBox.Show(
                    $"Could not initialize embedded browser:\n{ex.Message}",
                    "Spotify Sign In",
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

        private async void CoreWebView2_NavigationCompleted(object? sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            await RefreshLoginStateAsync();
        }

        private async Task<bool> CheckHasSessionCookieAsync()
        {
            if (IsDisposed || Disposing || webView.IsDisposed || webView.CoreWebView2 == null)
                return false;

            try
            {
                var cookies = await webView.CoreWebView2.CookieManager.GetCookiesAsync("https://open.spotify.com");
                return cookies != null && cookies.Any(c => c.Name.Equals("sp_dc", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(c.Value));
            }
            catch
            {
                return false;
            }
        }

        private async Task RefreshLoginStateAsync()
        {
            bool signedIn = await CheckHasSessionCookieAsync();
            if (IsDisposed || Disposing) return;

            IsSignedIn = signedIn;
            lblLoginStatus.Text = signedIn
                ? "Signed in to Spotify | click Confirm Sign In."
                : "Sign in to Spotify above, then click Confirm Sign In.";
        }

        private async void btnSaveSession_Click(object? sender, EventArgs e)
        {
            if (IsDisposed || webView.IsDisposed || webView.CoreWebView2 == null) return;

            bool signedIn = await CheckHasSessionCookieAsync();
            if (IsDisposed || Disposing) return;

            IsSignedIn = signedIn;
            if (!signedIn)
            {
                var warn = MessageBox.Show(
                    "You do not appear to be signed in to Spotify yet (no active session cookie found).\n\nKeep the window open to finish signing in?",
                    "Not Signed In",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (warn == DialogResult.Yes)
                    return;
            }

            SessionChanged = true;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnSignOut_Click(object? sender, EventArgs e)
        {
            if (IsDisposed || webView.IsDisposed || webView.CoreWebView2 == null) return;

            try
            {
                var mgr = webView.CoreWebView2.CookieManager;
                mgr.DeleteCookiesWithDomainAndPath("sp_dc", ".spotify.com", "/");
                mgr.DeleteCookiesWithDomainAndPath("sp_key", ".spotify.com", "/");
                mgr.DeleteCookies("sp_dc", "https://open.spotify.com");
                mgr.DeleteCookies("sp_key", "https://open.spotify.com");

                IsSignedIn = false;
                SessionChanged = true;
                lblLoginStatus.Text = "Signed out of Spotify session.";
                webView.CoreWebView2.Navigate("https://open.spotify.com/");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not clear Spotify session:\n{ex.Message}", "Spotify Sign Out", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = SessionChanged ? DialogResult.OK : DialogResult.Cancel;
            Close();
        }
    }
}
