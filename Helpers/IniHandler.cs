#nullable enable

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Ripify.Helpers
{
    internal static class IniHandler
    {
        public static Dictionary<string, Dictionary<string, string>> ParseFile(string filePath)
        {
            var sections = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                return sections;

            string currentSection = string.Empty;
            var currentMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            sections[currentSection] = currentMap;

            try
            {
                foreach (string rawLine in File.ReadLines(filePath, Encoding.UTF8))
                {
                    if (string.IsNullOrWhiteSpace(rawLine))
                        continue;

                    string trimmed = rawLine.Trim();
                    if (trimmed.StartsWith(';') || trimmed.StartsWith('#'))
                        continue;

                    if (trimmed.StartsWith('[') && trimmed.EndsWith(']') && trimmed.Length >= 2)
                    {
                        currentSection = trimmed[1..^1].Trim();
                        if (!sections.TryGetValue(currentSection, out var existing))
                        {
                            existing = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                            sections[currentSection] = existing;
                        }
                        currentMap = existing;
                        continue;
                    }

                    int eq = trimmed.IndexOf('=');
                    if (eq <= 0)
                        continue;

                    string key = trimmed[..eq].Trim();
                    string value = trimmed[(eq + 1)..].Trim();
                    if (key.Length > 0)
                        currentMap[key] = value;
                }
            }
            catch (Exception ex)
            {
                ExceptionHandler.LogMessage($"Could not read legacy INI '{filePath}': {ex.Message}");
            }

            return sections;
        }
    }
}
