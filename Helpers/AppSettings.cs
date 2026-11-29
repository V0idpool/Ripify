#nullable enable

using System;
using System.IO;
using System.Windows.Forms;

namespace Ripify.Helpers
{
    public sealed class AppSettings
    {
        public string DownloadPath { get; set; } = string.Empty;
        public int MaxDownloads { get; set; } = 1;
        public string AudioFormat { get; set; } = "mp3";
        public string AudioBitrate { get; set; } = "320k";
        public string FileNamePattern { get; set; } = "Artist - Title";
        public string CookieSource { get; set; } = "file";
        public bool PlaylistSubfolder { get; set; } = false;
        public bool SplitYouTubeChapters { get; set; } = true;
        public bool AutoNormalize { get; set; } = false;
        public bool AutoTrimSilence { get; set; } = false;
        public bool SmartYouTubeMatch { get; set; } = true;
        public bool CheckUpdatesOnStart { get; set; } = true;
        public int StudioVolume { get; set; } = 85;
        public int PreviewVolume { get; set; } = 85;

        public string FileExtension => AudioFormat.ToLowerInvariant() switch
        {
            "m4a" => "m4a",
            "flac" => "flac",
            "wav" => "wav",
            "opus" => "opus",
            _ => "mp3"
        };

        public bool IsLossless => FileExtension is "flac" or "wav";

        public string FormatSummary => IsLossless
            ? FileExtension.ToUpperInvariant()
            : $"{FileExtension.ToUpperInvariant()} {AudioBitrate}";

        public static string GetConfigPath() =>
            Path.Combine(Application.StartupPath, "UserCFG.ini");

        public static AppSettings Load()
        {
            string cfgPath = GetConfigPath();
            if (!File.Exists(cfgPath))
                SaveFiles.SaveToDisk("UserCFG.ini", cfgPath);

            var s = new AppSettings();

            string rawPath = IniHandler.UserSettings(cfgPath, "DownloadPath");
            if (!string.IsNullOrWhiteSpace(rawPath) &&
                !rawPath.Equals("Folder To Store Downloads...", StringComparison.OrdinalIgnoreCase) &&
                !rawPath.Equals("Input Download Path Here...", StringComparison.OrdinalIgnoreCase))
            {
                s.DownloadPath = rawPath.Trim();
            }

            if (int.TryParse(IniHandler.UserSettings(cfgPath, "MaxDownloads"), out int maxDl) && maxDl > 0)
                s.MaxDownloads = Math.Clamp(maxDl, 1, 10);

            string fmt = (IniHandler.UserSettings(cfgPath, "AudioFormat") ?? string.Empty).Trim().ToLowerInvariant();
            if (fmt is "mp3" or "m4a" or "flac" or "wav" or "opus")
                s.AudioFormat = fmt;

            string bitrate = (IniHandler.UserSettings(cfgPath, "AudioBitrate") ?? string.Empty).Trim().ToLowerInvariant();
            if (bitrate is "320k" or "256k" or "192k" or "128k")
                s.AudioBitrate = bitrate;

            string pattern = (IniHandler.UserSettings(cfgPath, "FileNamePattern") ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(pattern))
                s.FileNamePattern = pattern;

            string cookieSrc = (IniHandler.UserSettings(cfgPath, "CookieSource") ?? string.Empty).Trim().ToLowerInvariant();
            if (cookieSrc is "file" or "chrome" or "firefox" or "edge" or "brave" or "opera" or "none")
                s.CookieSource = cookieSrc;

            s.PlaylistSubfolder = ReadBool(cfgPath, "PlaylistSubfolder", false);
            s.SplitYouTubeChapters = ReadBool(cfgPath, "SplitYouTubeChapters", true);
            s.AutoNormalize = ReadBool(cfgPath, "AutoNormalize", false);
            s.AutoTrimSilence = ReadBool(cfgPath, "AutoTrimSilence", false);
            s.SmartYouTubeMatch = ReadBool(cfgPath, "SmartYouTubeMatch", true);
            s.CheckUpdatesOnStart = ReadBool(cfgPath, "CheckUpdatesOnStart", true);

            if (int.TryParse(IniHandler.UserSettings(cfgPath, "StudioVolume"), out int sVol))
                s.StudioVolume = Math.Clamp(sVol, 0, 100);

            if (int.TryParse(IniHandler.UserSettings(cfgPath, "PreviewVolume"), out int pVol))
                s.PreviewVolume = Math.Clamp(pVol, 0, 100);

            return s;
        }

        public void Save()
        {
            string cfgPath = GetConfigPath();
            if (!File.Exists(cfgPath))
                SaveFiles.SaveToDisk("UserCFG.ini", cfgPath);

            var ini = new IniHandler { Path = cfgPath };
            string p = ini.GetPath();

            ini.WriteValue("Settings", "DownloadPath", DownloadPath.Trim(), p);
            ini.WriteValue("Settings", "MaxDownloads", Math.Clamp(MaxDownloads, 1, 10).ToString(), p);
            ini.WriteValue("Settings", "AudioFormat", FileExtension, p);
            ini.WriteValue("Settings", "AudioBitrate", AudioBitrate, p);
            ini.WriteValue("Settings", "FileNamePattern", FileNamePattern, p);
            ini.WriteValue("Settings", "CookieSource", CookieSource, p);
            ini.WriteValue("Settings", "PlaylistSubfolder", PlaylistSubfolder ? "true" : "false", p);
            ini.WriteValue("Settings", "SplitYouTubeChapters", SplitYouTubeChapters ? "true" : "false", p);
            ini.WriteValue("Settings", "AutoNormalize", AutoNormalize ? "true" : "false", p);
            ini.WriteValue("Settings", "AutoTrimSilence", AutoTrimSilence ? "true" : "false", p);
            ini.WriteValue("Settings", "SmartYouTubeMatch", SmartYouTubeMatch ? "true" : "false", p);
            ini.WriteValue("Settings", "CheckUpdatesOnStart", CheckUpdatesOnStart ? "true" : "false", p);
            ini.WriteValue("Settings", "StudioVolume", Math.Clamp(StudioVolume, 0, 100).ToString(), p);
            ini.WriteValue("Settings", "PreviewVolume", Math.Clamp(PreviewVolume, 0, 100).ToString(), p);
        }

        private static bool ReadBool(string cfgPath, string key, bool defaultVal)
        {
            string val = (IniHandler.UserSettings(cfgPath, key) ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(val)) return defaultVal;
            return val.Equals("true", StringComparison.OrdinalIgnoreCase) || val == "1";
        }
    }
}