#nullable enable

using System;
using System.IO;

namespace Ripify.Helpers
{
    public static class AppPaths
    {
        private static readonly Lazy<string> ResolvedDataDir = new(ResolveDataDirectory);

        public static string BaseDirectory =>
            AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\', '/');

        public static string LocalAppDataDirectory =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Ripify");

        public static string DataDirectory => ResolvedDataDir.Value;

        public static string WebView2UserDataDir =>
            Path.Combine(LocalAppDataDirectory, "WebView2");

        public static string TempDir =>
            Path.Combine(Path.GetTempPath(), "RipifyStudio");

        public static string SettingsPath => Path.Combine(DataDirectory, "settings.json");
        public static string LegacyIniPath => Path.Combine(DataDirectory, "UserCFG.ini");
        public static string RecentLinksPath => Path.Combine(DataDirectory, "recent.json");
        public static string QueueStatePath => Path.Combine(DataDirectory, "queue.json");
        public static string CustomFxPresetsPath => Path.Combine(DataDirectory, "fx_presets.json");
        public static string CookiesPath => Path.Combine(DataDirectory, "cookies.txt");
        public static string LogFilePath => Path.Combine(DataDirectory, "log_file.txt");

        public static string FfmpegPath => Path.Combine(BaseDirectory, "ffmpeg.exe");
        public static string FfprobePath => Path.Combine(BaseDirectory, "ffprobe.exe");
        public static string YtDlpPath => Path.Combine(BaseDirectory, "yt-dlp.exe");
        public static string QjsPath => Path.Combine(BaseDirectory, "qjs.exe");

        public static bool IsPortableMode =>
            DataDirectory.Equals(BaseDirectory, StringComparison.OrdinalIgnoreCase);

        private static string ResolveDataDirectory()
        {
            string baseDir = BaseDirectory;
            bool forcePortable = File.Exists(Path.Combine(baseDir, "portable.flag"));

            if (forcePortable || IsDirectoryWritable(baseDir))
            {
                return baseDir;
            }

            string local = LocalAppDataDirectory;
            try { Directory.CreateDirectory(local); } catch { }
            return local;
        }

        private static bool IsDirectoryWritable(string dir)
        {
            try
            {
                string probe = Path.Combine(dir, $".ripify_write_probe_{Guid.NewGuid():N}");
                using (FileStream fs = new(probe, FileMode.CreateNew, FileAccess.Write, FileShare.None, 1, FileOptions.DeleteOnClose))
                {
                    fs.WriteByte(0);
                }
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
