#nullable enable

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace Ripify.Helpers
{
    public sealed class RecentFilesManager
    {
        private const int MaxRecentFiles = 10;
        private static readonly UTF8Encoding Utf8NoBom = new(encoderShouldEmitUTF8Identifier: false);
        private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

        private readonly ToolStripMenuItem _recentLinksMenuItem;
        private readonly Action<string> _openLinkCallback;
        private readonly string _storagePath;
        private readonly List<string> _recentLinksList = new();

        public static string GetDefaultStoragePath() =>
            AppPaths.RecentLinksPath;

        public RecentFilesManager(ToolStripMenuItem recentFilesMenuItem, Action<string> openLinkCallback, string? storagePath = null)
        {
            _recentLinksMenuItem = recentFilesMenuItem ?? throw new ArgumentNullException(nameof(recentFilesMenuItem));
            _openLinkCallback = openLinkCallback ?? throw new ArgumentNullException(nameof(openLinkCallback));
            _storagePath = string.IsNullOrWhiteSpace(storagePath) ? GetDefaultStoragePath() : storagePath;

            LoadRecentLinks();
            UpdateMenu();
        }

        private void LoadRecentLinks()
        {
            _recentLinksList.Clear();

            if (File.Exists(_storagePath))
            {
                try
                {
                    string json = File.ReadAllText(_storagePath, Encoding.UTF8);
                    List<string>? parsed = JsonSerializer.Deserialize<List<string>>(json);
                    if (parsed != null)
                    {
                        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                        foreach (string raw in parsed)
                        {
                            string link = (raw ?? string.Empty).Trim();
                            if (!string.IsNullOrEmpty(link) && seen.Add(link))
                            {
                                _recentLinksList.Add(link);
                                if (_recentLinksList.Count >= MaxRecentFiles) break;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    ExceptionHandler.LogMessage($"Could not read recent.json: {ex.Message}");
                }
                return;
            }

            string legacyIniPath = AppSettings.GetLegacyIniPath();
            if (!File.Exists(legacyIniPath))
                return;

            var sections = IniHandler.ParseFile(legacyIniPath);
            if (!sections.TryGetValue("RecentLinks", out var map) || map.Count == 0)
                return;

            var importedSeen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < MaxRecentFiles; i++)
            {
                if (map.TryGetValue($"Url{i}", out string? urlPath))
                {
                    string link = (urlPath ?? string.Empty).Trim();
                    if (!string.IsNullOrEmpty(link) && importedSeen.Add(link))
                        _recentLinksList.Add(link);
                }
            }

            if (_recentLinksList.Count > 0)
            {
                SaveRecentLinks();
                ExceptionHandler.LogMessage($"Migrated {_recentLinksList.Count} recent link(s) from UserCFG.ini to recent.json.");
            }
        }

        public void AddLink(string linkUrl)
        {
            string normalized = (linkUrl ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(normalized))
                return;

            _recentLinksList.RemoveAll(x => x.Equals(normalized, StringComparison.OrdinalIgnoreCase));
            _recentLinksList.Insert(0, normalized);

            if (_recentLinksList.Count > MaxRecentFiles)
                _recentLinksList.RemoveRange(MaxRecentFiles, _recentLinksList.Count - MaxRecentFiles);

            SaveRecentLinks();
            UpdateMenu();
        }

        private void SaveRecentLinks()
        {
            string tempPath = $"{_storagePath}.{Guid.NewGuid():N}.tmp";
            try
            {
                string? dir = Path.GetDirectoryName(_storagePath);
                if (!string.IsNullOrEmpty(dir))
                    Directory.CreateDirectory(dir);

                string json = JsonSerializer.Serialize(_recentLinksList, JsonOptions);
                File.WriteAllText(tempPath, json, Utf8NoBom);
                File.Move(tempPath, _storagePath, overwrite: true);
            }
            catch (Exception ex)
            {
                ExceptionHandler.LogMessage($"Could not save recent.json: {ex.Message}");
                try { if (File.Exists(tempPath)) File.Delete(tempPath); } catch { }
            }
        }

        private void UpdateMenu()
        {
            while (_recentLinksMenuItem.DropDownItems.Count > 0)
            {
                ToolStripItem old = _recentLinksMenuItem.DropDownItems[0];
                _recentLinksMenuItem.DropDownItems.RemoveAt(0);
                old.Dispose();
            }

            if (_recentLinksList.Count == 0)
                return;

            foreach (string url in _recentLinksList)
            {
                var item = new ToolStripMenuItem(url) { Tag = url };
                item.Click += OnRecentLinkClick;
                _recentLinksMenuItem.DropDownItems.Add(item);
            }

            _recentLinksMenuItem.DropDownItems.Add(new ToolStripSeparator());

            var clearItem = new ToolStripMenuItem("Clear All");
            clearItem.Click += OnClearRecentLinkClick;
            _recentLinksMenuItem.DropDownItems.Add(clearItem);
        }

        private void OnRecentLinkClick(object? sender, EventArgs e)
        {
            if (sender is ToolStripMenuItem { Tag: string url } && !string.IsNullOrEmpty(url))
            {
                _openLinkCallback.Invoke(url);
            }
        }

        private void OnClearRecentLinkClick(object? sender, EventArgs e)
        {
            _recentLinksList.Clear();
            SaveRecentLinks();
            UpdateMenu();
        }
    }
}
