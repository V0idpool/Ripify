#nullable enable

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace Ripify.Helpers
{
    public sealed class PinnedPlaylist
    {
        public string Name { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public DateTime LastSyncedUtc { get; set; }
        public List<string> KnownTrackKeys { get; set; } = new();
    }

    public sealed class QueueState
    {
        public string CollectionName { get; set; } = string.Empty;
        public string SourceUrl { get; set; } = string.Empty;
        public List<TrackInfo> Tracks { get; set; } = new();
        public List<int> FailedIndices { get; set; } = new();
        public List<PinnedPlaylist> PinnedPlaylists { get; set; } = new();
        public DateTime SavedUtc { get; set; }
    }

    public static class QueueStateStore
    {
        private static readonly object FileLock = new();
        private static readonly UTF8Encoding Utf8NoBom = new(encoderShouldEmitUTF8Identifier: false);
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = false,
            PropertyNameCaseInsensitive = true
        };

        public static string BuildTrackKey(TrackInfo track)
        {
            string artist = (track.Artist ?? string.Empty).Trim().ToLowerInvariant();
            string title = (track.Title ?? string.Empty).Trim().ToLowerInvariant();
            return $"{artist}|{title}";
        }

        public static void Save(string collectionName, IReadOnlyList<TrackInfo> tracks, string? sourceUrl = null)
        {
            lock (FileLock)
            {
                QueueState existing = LoadLocked() ?? new QueueState();
                var pinned = existing.PinnedPlaylists ?? new List<PinnedPlaylist>();

                if (tracks.Count == 0 && pinned.Count == 0)
                {
                    DeleteFileLocked();
                    return;
                }

                var failedIndices = new List<int>();
                var snapshot = new List<TrackInfo>(tracks.Count);
                for (int i = 0; i < tracks.Count; i++)
                {
                    TrackInfo t = tracks[i];
                    snapshot.Add(t);
                    if (t.Status == TrackDownloadStatus.Failed)
                        failedIndices.Add(i);
                }

                var state = new QueueState
                {
                    CollectionName = tracks.Count > 0 ? (collectionName ?? string.Empty) : string.Empty,
                    SourceUrl = tracks.Count > 0 ? (sourceUrl ?? string.Empty) : string.Empty,
                    Tracks = snapshot,
                    FailedIndices = failedIndices,
                    PinnedPlaylists = pinned,
                    SavedUtc = DateTime.UtcNow
                };

                WriteLocked(state);
            }
        }

        public static void SavePinnedPlaylists(IReadOnlyList<PinnedPlaylist> pinnedPlaylists)
        {
            lock (FileLock)
            {
                QueueState state = LoadLocked() ?? new QueueState();
                state.PinnedPlaylists = new List<PinnedPlaylist>(pinnedPlaylists);
                state.SavedUtc = DateTime.UtcNow;

                if ((state.Tracks == null || state.Tracks.Count == 0) && state.PinnedPlaylists.Count == 0)
                {
                    DeleteFileLocked();
                    return;
                }

                WriteLocked(state);
            }
        }

        public static List<PinnedPlaylist> LoadPinnedPlaylists()
        {
            lock (FileLock)
            {
                QueueState? state = LoadLocked();
                return state?.PinnedPlaylists ?? new List<PinnedPlaylist>();
            }
        }

        public static QueueState? Load()
        {
            lock (FileLock)
            {
                QueueState? state = LoadLocked();
                if (state == null || state.Tracks == null || state.Tracks.Count == 0)
                    return null;

                if (state.FailedIndices != null)
                {
                    foreach (int idx in state.FailedIndices)
                    {
                        if (idx >= 0 && idx < state.Tracks.Count)
                        {
                            state.Tracks[idx].Status = TrackDownloadStatus.Failed;
                            state.Tracks[idx].StatusMessage = "Failed in previous session";
                        }
                    }
                }

                return state;
            }
        }

        public static void Clear()
        {
            lock (FileLock)
            {
                QueueState? existing = LoadLocked();
                if (existing != null && existing.PinnedPlaylists is { Count: > 0 })
                {
                    existing.CollectionName = string.Empty;
                    existing.SourceUrl = string.Empty;
                    existing.Tracks = new List<TrackInfo>();
                    existing.FailedIndices = new List<int>();
                    existing.SavedUtc = DateTime.UtcNow;
                    WriteLocked(existing);
                    return;
                }

                DeleteFileLocked();
            }
        }

        private static QueueState? LoadLocked()
        {
            string path = AppPaths.QueueStatePath;
            if (!File.Exists(path))
                return null;

            try
            {
                string json = File.ReadAllText(path, Encoding.UTF8);
                return JsonSerializer.Deserialize<QueueState>(json, JsonOptions);
            }
            catch (Exception ex)
            {
                ExceptionHandler.LogMessage($"Could not load saved queue state: {ex.Message}");
                return null;
            }
        }

        private static void WriteLocked(QueueState state)
        {
            string path = AppPaths.QueueStatePath;
            string json = JsonSerializer.Serialize(state, JsonOptions);
            string? dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);

            string tempPath = $"{path}.{Guid.NewGuid():N}.tmp";
            try
            {
                File.WriteAllText(tempPath, json, Utf8NoBom);
                File.Move(tempPath, path, overwrite: true);
            }
            catch (Exception ex)
            {
                ExceptionHandler.LogMessage($"Could not save queue state: {ex.Message}");
                try { if (File.Exists(tempPath)) File.Delete(tempPath); } catch { }
            }
        }

        private static void DeleteFileLocked()
        {
            string path = AppPaths.QueueStatePath;
            try
            {
                if (File.Exists(path))
                    File.Delete(path);
            }
            catch { }
        }
    }
}
