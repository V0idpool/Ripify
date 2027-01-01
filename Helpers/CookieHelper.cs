#nullable enable

using Microsoft.Web.WebView2.Core;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Ripify.Helpers
{
    public static class CookieHelper
    {
        private static readonly object BrowserFailLock = new();
        private static readonly HashSet<string> FailedBrowserSources = new(StringComparer.OrdinalIgnoreCase);

        private static readonly object HeaderCacheLock = new();
        private static string _cachedHeaderPath = string.Empty;
        private static DateTime _cachedLastWriteUtc = DateTime.MinValue;
        private static long _cachedFileLength = -1;
        private static long _cachedValidUntilUnix;
        private static string _cachedHeader = string.Empty;

        public static string CookiesFilePath => AppPaths.CookiesPath;

        public static string GetDisplayLabel(string cookieSource) => (cookieSource ?? "file").ToLowerInvariant() switch
        {
            "chrome" => "Chrome",
            "firefox" => "Firefox",
            "edge" => "Edge",
            "brave" => "Brave",
            "opera" => "Opera",
            "none" => "Disabled",
            _ => "cookies.txt"
        };

        public static bool IsBrowserSource(string cookieSource)
        {
            return (cookieSource ?? string.Empty).ToLowerInvariant() is "chrome" or "firefox" or "edge" or "brave" or "opera";
        }

        public static bool MarkBrowserCookieFailed(string? cookieSource)
        {
            string src = (cookieSource ?? string.Empty).Trim().ToLowerInvariant();
            if (!IsBrowserSource(src)) return false;
            lock (BrowserFailLock)
            {
                return FailedBrowserSources.Add(src);
            }
        }

        public static bool IsBrowserCookieMarkedFailed(string? cookieSource)
        {
            string src = (cookieSource ?? string.Empty).Trim().ToLowerInvariant();
            if (!IsBrowserSource(src)) return false;
            lock (BrowserFailLock)
            {
                return FailedBrowserSources.Contains(src);
            }
        }

        public static void ResetBrowserCookieFailures()
        {
            lock (BrowserFailLock)
            {
                FailedBrowserSources.Clear();
            }
        }

        public static bool IsUsingFileFallback(AppSettings settings)
        {
            string src = (settings.CookieSource ?? "file").ToLowerInvariant();
            return IsBrowserSource(src) && IsBrowserCookieMarkedFailed(src) && File.Exists(CookiesFilePath);
        }

        public static bool HasUsableCookieConfig(AppSettings settings)
        {
            string src = (settings.CookieSource ?? "file").ToLowerInvariant();
            if (src == "none") return true;
            if (IsBrowserSource(src)) return true;
            return File.Exists(CookiesFilePath);
        }

        public static bool AppendYtDlpCookieArgs(IList<string> args, AppSettings settings, bool forceFileFallback = false)
        {
            string src = (settings.CookieSource ?? "file").ToLowerInvariant();
            bool useFileFallback = forceFileFallback || (IsBrowserCookieMarkedFailed(src) && File.Exists(CookiesFilePath));

            if (!useFileFallback && IsBrowserSource(src))
            {
                args.Add("--cookies-from-browser");
                args.Add(src);
                return true;
            }

            if (src != "none" && File.Exists(CookiesFilePath))
            {
                args.Add("--cookies");
                args.Add(CookiesFilePath);
                return true;
            }

            return false;
        }

        public static string BuildYtDlpCookieArgs(AppSettings settings, bool forceFileFallback = false)
        {
            string src = (settings.CookieSource ?? "file").ToLowerInvariant();
            bool useFileFallback = forceFileFallback || (IsBrowserCookieMarkedFailed(src) && File.Exists(CookiesFilePath));

            if (!useFileFallback && IsBrowserSource(src))
                return $"--cookies-from-browser {src} ";

            if (src != "none" && File.Exists(CookiesFilePath))
                return $"--cookies \"{CookiesFilePath}\" ";

            return string.Empty;
        }

        public static bool IsBrowserCookieFailure(string stderr)
        {
            if (string.IsNullOrWhiteSpace(stderr)) return false;

            return stderr.Contains("Could not copy Chrome cookie database", StringComparison.OrdinalIgnoreCase) ||
                   stderr.Contains("Failed to decrypt with DPAPI", StringComparison.OrdinalIgnoreCase) ||
                   stderr.Contains("could not find chrome cookies", StringComparison.OrdinalIgnoreCase) ||
                   stderr.Contains("cookies database", StringComparison.OrdinalIgnoreCase) ||
                   stderr.Contains("PermissionError", StringComparison.OrdinalIgnoreCase) ||
                   stderr.Contains("App-Bound", StringComparison.OrdinalIgnoreCase) ||
                   stderr.Contains("DPAPI", StringComparison.OrdinalIgnoreCase) ||
                   stderr.Contains("cannot decrypt", StringComparison.OrdinalIgnoreCase);
        }

        public static int WriteNetscapeCookiesFile(IEnumerable<CoreWebView2Cookie> cookies, string outputPath)
        {
            var sb = new StringBuilder();
            sb.AppendLine("# Netscape HTTP Cookie File");
            sb.AppendLine("# Exported by Ripify");
            sb.AppendLine();

            int count = 0;
            var seen = new HashSet<string>(StringComparer.Ordinal);

            foreach (CoreWebView2Cookie c in cookies)
            {
                if (string.IsNullOrWhiteSpace(c.Domain) || string.IsNullOrWhiteSpace(c.Name))
                    continue;

                string domain = c.Domain.Trim();
                bool includeSubdomains = domain.StartsWith('.');
                string path = string.IsNullOrWhiteSpace(c.Path) ? "/" : c.Path;
                string key = $"{domain}|{path}|{c.Name}";
                if (!seen.Add(key)) continue;

                long expiry = 0;
                if (!c.IsSession && c.Expires > DateTime.UnixEpoch)
                {
                    expiry = new DateTimeOffset(c.Expires.ToUniversalTime()).ToUnixTimeSeconds();
                    if (expiry < 0) expiry = 0;
                }

                string flag = includeSubdomains ? "TRUE" : "FALSE";
                string secure = c.IsSecure ? "TRUE" : "FALSE";

                sb.Append(domain).Append('\t')
                  .Append(flag).Append('\t')
                  .Append(path).Append('\t')
                  .Append(secure).Append('\t')
                  .Append(expiry.ToString(CultureInfo.InvariantCulture)).Append('\t')
                  .Append(c.Name).Append('\t')
                  .Append(c.Value ?? string.Empty).AppendLine();

                count++;
            }

            string tempPath = $"{outputPath}.{Guid.NewGuid():N}.tmp";
            try
            {
                File.WriteAllText(tempPath, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
                File.Move(tempPath, outputPath, overwrite: true);
                InvalidateHeaderCache();
            }
            catch
            {
                try { if (File.Exists(tempPath)) File.Delete(tempPath); } catch { }
                throw;
            }
            return count;
        }

        public static void InvalidateHeaderCache()
        {
            lock (HeaderCacheLock)
            {
                _cachedFileLength = -1;
                _cachedLastWriteUtc = DateTime.MinValue;
                _cachedValidUntilUnix = 0;
                _cachedHeader = string.Empty;
            }
        }

        public static string BuildYouTubeCookieHeader(AppSettings settings)
        {
            string src = (settings.CookieSource ?? "file").ToLowerInvariant();
            string path = CookiesFilePath;
            if (src == "none" || !File.Exists(path))
                return string.Empty;

            try
            {
                var info = new FileInfo(path);
                long nowUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

                lock (HeaderCacheLock)
                {
                    if (_cachedFileLength == info.Length &&
                        _cachedLastWriteUtc == info.LastWriteTimeUtc &&
                        _cachedHeaderPath.Equals(path, StringComparison.OrdinalIgnoreCase) &&
                        nowUnix < _cachedValidUntilUnix)
                    {
                        return _cachedHeader;
                    }
                }

                var pairs = new List<string>();
                var seen = new HashSet<string>(StringComparer.Ordinal);
                long earliestExpiry = long.MaxValue;

                foreach (string rawLine in File.ReadLines(path))
                {
                    if (string.IsNullOrWhiteSpace(rawLine) || rawLine.StartsWith('#'))
                        continue;

                    string[] cols = rawLine.Split('\t');
                    if (cols.Length < 7) continue;

                    string domain = cols[0].Trim();
                    if (!domain.Equals("youtube.com", StringComparison.OrdinalIgnoreCase) &&
                        !domain.EndsWith(".youtube.com", StringComparison.OrdinalIgnoreCase))
                        continue;

                    if (long.TryParse(cols[4].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out long exp) && exp > 0)
                    {
                        if (exp < nowUnix)
                            continue;
                        if (exp < earliestExpiry)
                            earliestExpiry = exp;
                    }

                    string name = cols[5].Trim();
                    string val = cols[6].Trim();
                    if (!string.IsNullOrEmpty(name) && seen.Add(name))
                        pairs.Add($"{name}={val}");
                }

                string header = string.Join("; ", pairs);
                long maxCacheUntil = nowUnix + 300;
                long validUntil = Math.Min(earliestExpiry, maxCacheUntil);

                lock (HeaderCacheLock)
                {
                    _cachedHeaderPath = path;
                    _cachedLastWriteUtc = info.LastWriteTimeUtc;
                    _cachedFileLength = info.Length;
                    _cachedValidUntilUnix = validUntil;
                    _cachedHeader = header;
                }

                return header;
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}
