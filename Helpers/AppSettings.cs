#nullable enable

using System;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows.Forms;

namespace Ripify.Helpers
{
    public sealed class AppSettings
    {
        private static readonly object SaveLock = new();
        private static readonly UTF8Encoding Utf8NoBom = new(encoderShouldEmitUTF8Identifier: false);
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        };

        public string DownloadPath { get; set; } = string.Empty;
        public int MaxDownloads { get; set; } = 1;
        public string AudioFormat { get; set; } = "mp3";
        public string AudioBitrate { get; set; } = "320k";
        public string FileNamePattern { get; set; } = "Artist - Title";
        public string CookieSource { get; set; } = "file";
        public bool PlaylistSubfolder { get; set; } = false;
        public bool SplitYouTubeChapters { get; set; } = true;
        public bool AutoNormalize { get; set; } = false;
        public bool TwoPassLoudnorm { get; set; } = false;
        public bool AutoTrimSilence { get; set; } = false;
        public bool SmartYouTubeMatch { get; set; } = true;
        public bool PreferYouTubeMusic { get; set; } = true;
        public bool SpotifySignedInHint { get; set; } = false;
        public string DuplicateMode { get; set; } = "skip";
        public bool ExportM3u8 { get; set; } = false;
        public bool FetchLyrics { get; set; } = false;
        public bool EmbedLyrics { get; set; } = true;
        public bool SaveLrcFile { get; set; } = true;
        public bool PersistQueue { get; set; } = true;
        public bool CheckUpdatesOnStart { get; set; } = true;
        public int StudioVolume { get; set; } = 85;
        public int PreviewVolume { get; set; } = 85;

        [JsonIgnore]
        public string FileExtension => (AudioFormat ?? "mp3").ToLowerInvariant() switch
        {
            "m4a" => "m4a",
            "flac" => "flac",
            "wav" => "wav",
            "opus" => "opus",
            _ => "mp3"
        };

        [JsonIgnore]
        public bool IsLossless => FileExtension is "flac" or "wav";

        [JsonIgnore]
        public string FormatSummary => IsLossless
            ? FileExtension.ToUpperInvariant()
            : $"{FileExtension.ToUpperInvariant()} {AudioBitrate}";

        public static string GetConfigPath() =>
            AppPaths.SettingsPath;

        public static string GetLegacyIniPath() =>
            AppPaths.LegacyIniPath;

        public static AppSettings Load()
        {
            string jsonPath = GetConfigPath();

            if (File.Exists(jsonPath))
            {
                try
                {
                    string json = File.ReadAllText(jsonPath, Encoding.UTF8);
                    AppSettings loaded = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions) ?? new AppSettings();
                    loaded.Normalize();
                    return loaded;
                }
                catch (Exception ex)
                {
                    ExceptionHandler.LogMessage($"Failed to parse settings.json, falling back to defaults: {ex.Message}");
                    var fallback = new AppSettings();
                    fallback.Normalize();
                    return fallback;
                }
            }

            string legacyIniPath = GetLegacyIniPath();
            if (File.Exists(legacyIniPath))
            {
                AppSettings migrated = ImportFromLegacyIni(legacyIniPath);
                try
                {
                    migrated.Save();
                    ExceptionHandler.LogMessage("Migrated settings from UserCFG.ini to settings.json.");
                }
                catch (Exception ex)
                {
                    ExceptionHandler.LogMessage($"Could not persist migrated settings.json: {ex.Message}");
                }
                return migrated;
            }

            var defaults = new AppSettings();
            defaults.Normalize();
            try
            {
                defaults.Save();
                ExceptionHandler.LogMessage("Created default settings.json.");
            }
            catch (Exception ex)
            {
                ExceptionHandler.LogMessage($"Could not create default settings.json: {ex.Message}");
            }
            return defaults;
        }

        public void Save()
        {
            Normalize();
            string jsonPath = GetConfigPath();
            string? dir = Path.GetDirectoryName(jsonPath);
            if (!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);

            string json = JsonSerializer.Serialize(this, JsonOptions);

            lock (SaveLock)
            {
                string tempPath = $"{jsonPath}.{Guid.NewGuid():N}.tmp";
                try
                {
                    File.WriteAllText(tempPath, json, Utf8NoBom);
                    File.Move(tempPath, jsonPath, overwrite: true);
                }
                catch
                {
                    try { if (File.Exists(tempPath)) File.Delete(tempPath); } catch { }
                    throw;
                }
            }
        }

        public void Normalize()
        {
            string rawPath = (DownloadPath ?? string.Empty).Trim();
            if (rawPath.Equals("Folder To Store Downloads...", StringComparison.OrdinalIgnoreCase) ||
                rawPath.Equals("Input Download Path Here...", StringComparison.OrdinalIgnoreCase))
            {
                rawPath = string.Empty;
            }
            DownloadPath = rawPath;

            MaxDownloads = Math.Clamp(MaxDownloads <= 0 ? 1 : MaxDownloads, 1, 10);

            string fmt = (AudioFormat ?? "mp3").Trim().ToLowerInvariant();
            AudioFormat = fmt is "mp3" or "m4a" or "flac" or "wav" or "opus" ? fmt : "mp3";

            string br = (AudioBitrate ?? "320k").Trim().ToLowerInvariant();
            AudioBitrate = br is "320k" or "256k" or "192k" or "128k" ? br : "320k";

            string pattern = (FileNamePattern ?? string.Empty).Trim();
            FileNamePattern = string.IsNullOrEmpty(pattern) ? "Artist - Title" : pattern;

            string cookie = (CookieSource ?? "file").Trim().ToLowerInvariant();
            CookieSource = cookie is "file" or "chrome" or "firefox" or "edge" or "brave" or "opera" or "none" ? cookie : "file";

            string dup = (DuplicateMode ?? "skip").Trim().ToLowerInvariant();
            DuplicateMode = dup is "skip" or "overwrite" or "rename" ? dup : "skip";

            StudioVolume = Math.Clamp(StudioVolume, 0, 100);
            PreviewVolume = Math.Clamp(PreviewVolume, 0, 100);
        }

        private static AppSettings ImportFromLegacyIni(string iniPath)
        {
            var sections = IniHandler.ParseFile(iniPath);
            sections.TryGetValue("Settings", out var settingsMap);

            string Read(string key)
            {
                if (settingsMap != null && settingsMap.TryGetValue(key, out string? val) && !string.IsNullOrEmpty(val))
                    return val;

                foreach (var kv in sections)
                {
                    if (kv.Key.Equals("RecentLinks", StringComparison.OrdinalIgnoreCase))
                        continue;
                    if (kv.Value.TryGetValue(key, out string? anyVal) && !string.IsNullOrEmpty(anyVal))
                        return anyVal;
                }

                return string.Empty;
            }

            static bool ParseBool(string raw, bool defaultVal)
            {
                if (string.IsNullOrWhiteSpace(raw)) return defaultVal;
                return raw.Equals("true", StringComparison.OrdinalIgnoreCase) || raw == "1";
            }

            var s = new AppSettings
            {
                DownloadPath = Read("DownloadPath"),
                AudioFormat = Read("AudioFormat"),
                AudioBitrate = Read("AudioBitrate"),
                FileNamePattern = Read("FileNamePattern"),
                CookieSource = Read("CookieSource"),
                PlaylistSubfolder = ParseBool(Read("PlaylistSubfolder"), false),
                SplitYouTubeChapters = ParseBool(Read("SplitYouTubeChapters"), true),
                AutoNormalize = ParseBool(Read("AutoNormalize"), false),
                AutoTrimSilence = ParseBool(Read("AutoTrimSilence"), false),
                SmartYouTubeMatch = ParseBool(Read("SmartYouTubeMatch"), true),
                CheckUpdatesOnStart = ParseBool(Read("CheckUpdatesOnStart"), true)
            };

            if (int.TryParse(Read("MaxDownloads"), out int maxDl))
                s.MaxDownloads = maxDl;
            if (int.TryParse(Read("StudioVolume"), out int sVol))
                s.StudioVolume = sVol;
            if (int.TryParse(Read("PreviewVolume"), out int pVol))
                s.PreviewVolume = pVol;

            s.Normalize();
            return s;
        }
    }
}
