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
        public static string CookiesFilePath =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cookies.txt");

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

        public static bool IsBrowserSource(string cookieSource) =>
            (cookieSource ?? string.Empty).ToLowerInvariant() is "chrome" or "firefox" or "edge" or "brave" or "opera";

        public static bool HasUsableCookieConfig(AppSettings settings)
        {
            string src = (settings.CookieSource ?? "file").ToLowerInvariant();
            if (src == "none") return true;
            if (IsBrowserSource(src)) return true;
            return File.Exists(CookiesFilePath);
        }

        public static string BuildYtDlpCookieArgs(AppSettings settings, bool forceFileFallback = false)
        {
            string src = (settings.CookieSource ?? "file").ToLowerInvariant();

            if (!forceFileFallback && IsBrowserSource(src))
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

            File.WriteAllText(outputPath, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            return count;
        }

        public static string BuildYouTubeCookieHeader(AppSettings settings)
        {
            string src = (settings.CookieSource ?? "file").ToLowerInvariant();
            if (src == "none" || !File.Exists(CookiesFilePath))
                return string.Empty;

            try
            {
                long nowUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                var pairs = new List<string>();
                var seen = new HashSet<string>(StringComparer.Ordinal);

                foreach (string rawLine in File.ReadLines(CookiesFilePath))
                {
                    if (string.IsNullOrWhiteSpace(rawLine) || rawLine.StartsWith('#'))
                        continue;

                    string[] cols = rawLine.Split('\t');
                    if (cols.Length < 7) continue;

                    string domain = cols[0].Trim();
                    if (!domain.EndsWith("youtube.com", StringComparison.OrdinalIgnoreCase))
                        continue;

                    if (long.TryParse(cols[4].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out long exp) &&
                        exp > 0 && exp < nowUnix)
                    {
                        continue;
                    }

                    string name = cols[5].Trim();
                    string val = cols[6].Trim();
                    if (!string.IsNullOrEmpty(name) && seen.Add(name))
                        pairs.Add($"{name}={val}");
                }

                return string.Join("; ", pairs);
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}