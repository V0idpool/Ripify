# Ripify
![Ripify](https://img.shields.io/badge/version-3.1.0.0-darkred) ![Original Release](https://img.shields.io/badge/Originally%20Released-06%2F11%2F2025-blue) ![Platform](https://img.shields.io/badge/Platform-Windows-lightgrey)

<p align="center">
  <img src="https://github.com/V0idpool/Ripify/blob/main/iconripify.png" alt="Ripify Logo" width="260" height="260">
</p>

**Ripify** is a free, open-source Windows app (.NET 10) for downloading audio from Spotify playlists (including private playlists and Liked Songs with optional sign-in), albums, full artist discographies, and tracks through YouTube, pulling YouTube videos, Shorts, and playlists directly, or searching straight from the app with YouTube Music prioritized first. It supports syncing and pinning playlists, clean file names, folder templates, full metadata tags, HD album covers, optional synced lyrics, and `.m3u8` playlist exports, and includes a built-in Audio Studio for trimming, tagging, format conversion, 23 built-in FX presets, a custom FX preset builder, and batch processing.

No ads, no Spotify API keys needed, and everything runs locally on your PC using [yt-dlp](https://github.com/yt-dlp/yt-dlp), FFmpeg, QuickJS, NAudio, WebView2, YouTubeExplode, TagLibSharp, and optional [LRCLIB](https://lrclib.net/) lookups for lyrics.

---

## Table of Contents

- [What Ripify Does](#what-ripify-does)
- [Getting Started](#getting-started)
- [YouTube Cookies Setup](#youtube-cookies-setup)
- [Optional Spotify Sign-In](#optional-spotify-sign-in)
- [Queue and Downloading](#queue-and-downloading)
- [Sync and Pin Playlists](#sync-and-pin-playlists)
- [Built-in Preview Player](#built-in-preview-player)
- [YouTube Album Chapter Splitter](#youtube-album-chapter-splitter)
- [Audio Studio](#audio-studio)
- [Keyboard Shortcuts](#keyboard-shortcuts)
- [Session Tab and Auto-Updater](#session-tab-and-auto-updater)
- [Settings and Configuration](#settings-and-configuration)
- [Troubleshooting](#troubleshooting)
- [Links and Support](#links-and-support)

---

## What Ripify Does

- **Spotify links with no API key**: Paste any public (or private, if signed in) Spotify playlist, album, artist (pulls the full discography across albums, EPs, and singles), Liked Songs (`/collection/tracks`), or track URL. Supports localized `/intl-xx/` links, `/embed/`, legacy `/user/` playlist URLs, and `spotify.link` / `spoti.fi` short links. Pulls 640x640 HD cover art and automatically converts WebP/AVIF covers to JPEG.
- **Sync and pin playlists**: Pin Spotify or YouTube playlists and re-sync them in one click to queue and select only newly added tracks.
- **YouTube videos, Shorts, playlists, and chapters**: Paste a single video, Short, `/live/` or `/embed/` link, a full playlist, a combined video+playlist link (Ripify asks whether to load the whole playlist or just that video), or a full-album video with chapter timestamps.
- **Direct search**: Type a song or artist name right into the URL bar (like `Linkin Park - Numb`) and hit Fetch to pull the top 15 matches directly without opening a browser.
- **Built-in Preview Player (NAudio)**: Listen to any queued track with a live seekable waveform, cover art, elapsed/remaining time, and volume control before ripping it. Already-downloaded tracks play straight off disk, new previews start playing immediately while the waveform builds in the background, and the last 12 previews stay cached for the session.
- **YouTube Music-first smart matching and manual picker**: Searches `music.youtube.com` before regular YouTube for cleaner official audio tracks, with a rewritten scorer that normalizes accents/punctuation, strips edition suffixes, penalizes missing artists/titles and unwanted modifiers (using word boundaries), and automatically falls back to regular YouTube when the best match scores under 85. You can also right-click any Spotify track to manually pick from the top 5 scored matches.
- **Multiple formats and bitrates**: Rip to MP3, M4A (AAC), FLAC, WAV, or OPUS at 320k, 256k, 192k, or 128k (note: FLAC and WAV are converted from the YouTube source, not native lossless).
- **Clean naming, tags, lyrics, and playlists**: Strips junk like `(Official Video)`, `(Lyrics)`, and `[HD]`, writes metadata tags (including Year and Disc # when available) and HD album art, optionally fetches synced/plain lyrics from LRCLIB (`.lrc` sidecar and/or embedded), supports custom token and subfolder naming templates, configurable duplicate handling, and `.m3u8` playlist export.
- **Queue persistence and live status**: Automatically saves and restores your queue and failed tracks between restarts, with inline status badges (`QUEUED`, `SEARCH...`, `%`, `MASTER...`, `DONE`, `SKIPPED`, `FAILED`) and hover tooltips for errors or skip reasons.
- **Built-in Audio Studio**: Load local audio files (or drag and drop them in, or send a downloaded track straight from the queue) to trim on a waveform, edit tags and album art, pick from 23 built-in FFmpeg FX presets or create your own in the **FX...** preset editor (visual sliders + raw `-af` chain mode with live validation), preview filters live, convert formats, apply single- or two-pass `-14 LUFS` loudness normalization, strip dead silence, and run cancelable batch processing across multiple files.
- **Self-updating yt-dlp**: Extracts its own bundled `yt-dlp.exe`, `ffmpeg.exe`, `ffprobe.exe`, and `qjs.exe` in the background on first launch, and auto-updates `yt-dlp.exe` from GitHub (with rollback if a swap fails) when YouTube breaks downloads.

[Back to top](#ripify)

---

## Getting Started

### 1. Download a Release
Head over to the [Releases page](https://github.com/V0idpool/Ripify/releases/) and grab the latest build. Extract it to its own normal folder (somewhere writable like `Documents\Ripify` or `Desktop\Ripify`, not `Program Files` so Windows does not block `yt-dlp` auto-updates) and run `Ripify.exe`.

On first launch, Ripify extracts `yt-dlp.exe`, `qjs.exe`, `ffmpeg.exe`, and `ffprobe.exe` in the background and creates a default `settings.json`. Existing binaries are never overwritten on startup so your `yt-dlp` updates stick. If you are upgrading from an older v2.x version with a `UserCFG.ini`, Ripify migrates your settings and recent links into `settings.json` and `recent.json` automatically (leaving `UserCFG.ini` untouched as a backup). If you are upgrading from v3.0.x, copy over your `settings.json`, `recent.json`, `queue.json`, and `cookies.txt` and any new settings fill in with defaults automatically.

If Ripify is run from a read-only folder, it automatically stores `settings.json`, `recent.json`, `queue.json`, `fx_presets.json`, `cookies.txt`, and `log_file.txt` under `%LocalAppData%\Ripify`. To force it to stay in the app folder, place an empty `portable.flag` file next to `Ripify.exe`.

Requirements:
- Windows 10 or 11.
- **Microsoft Edge WebView2 Runtime** (already included in Windows 10/11).
- **.NET 10 Desktop Runtime** (only required if you download a framework-dependent build).

### 2. Building From Source
If you want to compile Ripify yourself:
1. Install the **.NET 10 SDK** and open `Ripify.sln` in Visual Studio.
2. Download the latest **FFmpeg Full Build** from https://www.gyan.dev/ffmpeg/builds/ and place `ffmpeg.exe` and `ffprobe.exe` in the `Executables` folder.
3. Place `yt-dlp.exe` (from [yt-dlp Releases](https://github.com/yt-dlp/yt-dlp/releases)) and `qjs.exe` (QuickJS) in the `Executables` folder. (`qjs.exe` is embedded automatically when present.)
4. Restore NuGet packages (`NAudio`, `Microsoft.Web.WebView2`, `taglib-sharp-netstandard2.0`, `YoutubeExplode`) and make sure the **Microsoft Edge WebView2 Runtime** is installed.
5. Build the solution as a normal C# WinForms project (`net10.0-windows`).

[Back to top](#ripify)

---

## YouTube Cookies Setup

YouTube frequently blocks or rate-limits requests without a signed-in session. Ripify gives you three ways to handle cookies, and you can switch between them anytime from **Settings** or by clicking the **Cookies** status pill in the top bar.

### Option 1: Built-in YouTube Sign-In (Recommended for Chrome Users)
1. Click the **Cookies** status badge in the top bar (or open **Settings** and click **Sign in to YouTube...**).
2. Sign in to your YouTube account inside the popup window.
3. Click **Save cookies.txt**.

Ripify writes a Netscape-format `cookies.txt` into its data folder (the app folder by default, or `%LocalAppData%\Ripify` if read-only). No browser extensions needed, and it completely avoids Windows Chrome cookie locks. Embedded browser session data is kept under `%LocalAppData%\Ripify\WebView2`.

### Option 2: Browser Auto-Import (`--cookies-from-browser`)
Open **Settings** and pick your browser under **YouTube Cookies Source**:
- **Mozilla Firefox** works cleanly right out of the box.
- **Google Chrome**, **Microsoft Edge**, **Brave**, and **Opera** are supported, though newer Chromium builds on Windows lock and encrypt their cookie database while the browser is running. If a browser cookie read fails with a lock or DPAPI error and you have a `cookies.txt` saved, Ripify logs the fallback once, switches the top-bar badge to **Cookies OK**, and routes all remaining downloads, previews, chapter lookups, and `yt-dlp` searches straight to `cookies.txt` for the rest of the session. Saving **Settings** or clicking **Reload Config** on the **Session** tab resets that cache.

### Option 3: Manual `cookies.txt`
If you prefer exporting manually, export your YouTube cookies using a Netscape cookies extension (such as [Get cookies.txt LOCALLY](https://chromewebstore.google.com/detail/get-cookiestxt-locally/cclelndahbckbenkjhflpdbgdldlbecc)), name the file `cookies.txt`, and drop it in the same folder as `Ripify.exe`.

> **Note:** If a signed-in YouTube session ever hits a format or SABR restriction (`Requested format is not available`), Ripify automatically retries the track without cookies so downloads and previews keep working.

[Back to top](#ripify)

---

## Optional Spotify Sign-In

Public Spotify playlists, albums, artists, and tracks do not require a Spotify account or API key. If you want to load **private playlists** or your **Liked Songs**, you can optionally sign in through the embedded WebView2 browser:

1. Open the **Session** tab and click **Spotify Account (Optional)**.
2. Sign in at `open.spotify.com` inside the popup window.
3. Click **Confirm Sign In** (or click **Sign Out** anytime to clear Spotify session cookies).

This shares the same `%LocalAppData%\Ripify\WebView2` profile used by the Spotify scraper, so there is no cookie export step, no Spotify Developer Client ID, and no DRM bypass. Audio is still matched and downloaded from YouTube.

To load your Liked Songs once signed in, click **Fetch Liked Songs** in the **Session** tab, choose **Fetch / Sync Spotify Liked Songs** from the **Sync Playlist** menu, or paste `https://open.spotify.com/collection/tracks` into the URL bar.

[Back to top](#ripify)

---

## Queue and Downloading

### Loading Tracks
Paste any of the following into the top input bar and click **Fetch** (or press **Enter**), or **drag and drop a URL** straight onto the Queue tab:
- **Spotify URL**: Public (or private, if signed in) playlist, album, artist (fetches full discography), Liked Songs (`/collection/tracks`), or single track, including `intl-*`, `/embed/`, legacy `/user/` playlist links, and `spotify.link` / `spoti.fi` short links.
- **YouTube URL**: Single video, Short, `/live/`, `/embed/`, `youtu.be`, full playlist, or full-album video with chapters. Combined `watch?v=...&list=...` links prompt you to choose the full playlist or just the single video.
- **Plain text search**: Type an artist or song name (for example, `Linkin Park - Numb`) to pull the top 15 matches directly into the queue.

You can hit **Cancel** (or press **Escape**) on the loading popup at any time to stop a long playlist, Liked Songs, or discography fetch and keep whatever tracks were already loaded.

For large Spotify playlists and Liked Songs libraries, the WebView2 scraper uses adaptive scrolling, viewport hydration polling (waiting for virtualized rows to load before advancing), dynamic row-count checks, up to 3,000 scroll iterations, and a 15-minute overall timeout (with a 45-second idle timeout).

Your recent links are saved automatically in `recent.json` under the **Recent** dropdown in the top bar. If **Remember Queue Across Restarts** is enabled in Settings, your loaded queue and failed-track states are also saved to `queue.json` and restored next time you open Ripify.

### Filtering and Editing Before Ripping
- **Filter bar**: Type in the `Filter loaded tracks...` box above the queue to narrow down large playlists by song title, artist, or album.
- **Quick selection**: Use **Select All** (or `Ctrl+A`), **None**, **Clear**, or standard Shift/Ctrl clicking. Press `Delete` to remove selected tracks, or double-click any track to preview it.
- **Right-click menu**: Right-click any track in the queue to:
  - **Preview Track**: Load and play the track in the Mini-Player.
  - **Edit Track Info...**: Change Title, Artist, Album, Genre, Track #, upload a custom album cover image from your PC (with a live preview), or paste an image URL.
  - **Pick YouTube Match...**: Available on Spotify tracks. Searches YouTube Music first (with automatic regular YouTube fallback when scores are weak) and opens a dialog showing the top 5 scored candidates with channel, duration, a `YT Music` tag on YouTube Music audio hits, and color-coded match scores (`85+` green, `50` to `84` amber, under `50` gray).
  - **Open / Search on YouTube**: Open the track or search query in your web browser.
  - **Copy Track Name**: Copy the selected track names to your clipboard.
  - **Send to Studio**: Opens an already-downloaded track directly in the Audio Studio tab.
  - **Remove Selected**: Drop unwanted tracks from the queue.

### Ripping Your Selection
1. Highlight the tracks you want (or hit **Select All**).
2. Click **Rip Selected**. If you have not set a default download folder in Settings yet, Ripify will ask where to save them.
3. Watch live overall progress at the bottom transport bar and per-track status badges on each row (`QUEUED`, `SEARCH...`, `%`, `MASTER...`, `DONE`, `SKIPPED`, `FAILED`). Hover any skipped or failed row to see the exact reason. Hit **Cancel** anytime to stop.
4. Existing files are checked up front before any download sleep delay and handled according to your **Duplicate File Handling** setting (**Skip Existing**, **Overwrite**, or **Auto-Rename (2)**).
5. If **Auto-Normalize** or **Auto-Trim Silence** is turned on, Ripify downloads the raw audio stream and runs a single FFmpeg pass to master and encode it without double-encoding.
6. If **Export .m3u8 Playlist File** is turned on and you rip 2 or more tracks, a relative-path `.m3u8` file is written to the output folder.
7. If any tracks fail, Ripify asks if you want to auto-select the failed ones to retry.

[Back to top](#ripify)

---

## Sync and Pin Playlists

Click the **Sync Playlist** dropdown button next to **Fetch** on the **Queue** tab to keep local folders caught up with active playlists without re-fetching everything manually.

- **Sync Now**: Scans the currently loaded or pasted playlist (works with Spotify playlists, albums, artists, Liked Songs, and YouTube playlists).
- **Pin / Unpin Current Playlist**: Saves the playlist as a persistent bookmark in `queue.json` (name, URL, last synced date, and already-synced track keys).
- **Fetch / Sync Spotify Liked Songs**: Quick shortcut to pull your Liked Songs.
- **Pinned Playlists / Remove Pinned**: One-click sync any saved playlist, or remove pins you no longer need.

When you run a sync, Ripify checks fetched tracks against both your existing files on disk and the playlist's saved track history:
- If new tracks were added, it replaces the queue with **only** those new tracks and selects all of them so you can click **Rip Selected** right away.
- If nothing is new, your current queue is left alone and Ripify shows a toast.
- Syncing never auto-downloads in the background and never deletes local audio files if a song is removed from a playlist.
- Pinned playlists stay intact when you click **Clear** on the queue or restart Ripify (even if **Remember Queue Across Restarts** is turned off).

[Back to top](#ripify)

---

## Built-in Preview Player

The Mini-Player sits at the bottom of the **Queue** tab right above the download bar so you can check songs before downloading them.

- Powered by **NAudio 3.4.0** (no legacy Windows MCI backend).
- Click any track in the queue to load its title, artist, and cover art into the Mini-Player.
- Click the red **Play** button, double-click the track row, or right-click and choose **Preview Track**.
- **Instant local playback**: If a track is already downloaded on disk (`.mp3`, `.m4a`, `.wav`, or `.aac`), it plays straight off disk with no `yt-dlp` call or temp file. Already-downloaded `.flac` and `.opus` files decode to a cached temp WAV instead of re-downloading. Already-split local chapter files play from `0:00` instead of jumping to or stopping at old chapter timestamps.
- **Play first, waveform in the background**: Fresh previews start playing as soon as the audio file is ready. The mini waveform shows a seekable flat progress bar with a playhead right away, then swaps in the full waveform bars once the background scan finishes.
- **Session cache**: Keeps the last 12 preview files and their computed waveform peaks in `%TEMP%\RipifyStudio` for the session, so switching back to a track you already previewed starts right away. The cache is cleared automatically on exit.
- Fresh previews prefer low-bitrate M4A (`abr<=128`), with full 44.1 kHz stereo PCM decoding for `.webm` and `.opus` streams. When you preview a Spotify track, its resolved YouTube URL is cached and saved to `queue.json` so it is reused when you rip it.
- Click or drag anywhere on the mini waveform to seek live, check elapsed and remaining time (`00:00 / -03:45`), and adjust playback with the dedicated **VOL** slider.
- Starting playback in the Mini-Player automatically pauses the Studio player (and vice versa).

[Back to top](#ripify)

---

## YouTube Album Chapter Splitter

Lots of full albums, mixtapes, and DJ sets on YouTube are uploaded as one long video with chapter timestamps.

1. Make sure **Split YouTube Album Chapters** is turned on in **Settings** (enabled by default).
2. Paste the YouTube video URL and click **Fetch**.
3. If Ripify finds 2 or more chapters, it asks whether you want to load each chapter as a separate numbered track.
4. Select the chapters you want and click **Rip Selected**. Ripify downloads the full source audio **once** (skipping the extra `yt-dlp` transcode when mastering is enabled), splits every selected chapter with FFmpeg, applies any enabled normalization or silence trimming, respects your duplicate handling mode, and writes individual tags and album art to each track.

[Back to top](#ripify)

---

## Audio Studio

Switch to the **Studio** tab to edit, trim, re-tag, convert, or apply audio effects to local audio files.

### Loading Audio
- Click **Open Audio** to browse for any MP3, M4A, FLAC, WAV, OPUS, OGG, or AAC file.
- Click **Last Rip** to pull in the last track you downloaded.
- Right-click any downloaded track in the Queue and choose **Send to Studio**.
- Or just **drag and drop** an audio file straight onto the Studio tab or waveform.

Studio decodes loaded files to a temporary WAV so seeking stays sample-accurate and your original file is never locked when renaming or overwriting.

### Waveform Trimming
- Click anywhere on the waveform to seek.
- Drag the red **IN** and **OUT** handles to cut off long intros, talking skits, or silent outros.
- Click **Reset Trim** to snap the markers back to the full track length.
- Adjust listening volume with the **VOL** slider in the top Studio toolbar.

### Tag and Cover Art Editor (Left Side)
- Edit **Title**, **Artist**, **Album**, **Genre**, and **Track #**.
- Click **Change Art** to pick a new cover image from your PC, or **Clear Art** to strip the embedded artwork.
- Click **Save Tags to File** to write your changes straight to the file (MP3, M4A, FLAC, OPUS).
- Click **Rename File** to rename the audio file on disk using your configured file naming pattern from Settings.
- Existing Year, Disc #, and Lyrics tags are preserved automatically when exporting.

### FFmpeg Export, FX Presets, and Batch Processing (Right Side)
- **Output Format & Bitrate**: Convert to MP3, M4A (AAC), FLAC, WAV, or OPUS at 320k, 256k, 192k, or 128k.
- **23 Built-In Audio FX Presets**: Select `None` or pick from 23 stock FFmpeg presets (with a short description shown in the Studio status bar):
  - **Classic**: `Bass Boost`, `Vocal Clarity`, `Slowed + Reverb`, `Nightcore`, `Warm Vinyl`.
  - **Mixing & Utility**: `Sub Bass Heavy`, `Car / Phonk Punch`, `Punchy Mastering`, `Studio Crisp`, `Podcast / Voice`, `Acoustic / Folk`, `Wide Stereo`, `Night Listening`, `De-Noise`.
  - **Creative & Vibe**: `Super Slowed`, `Sped Up`, `8D Audio`, `Lo-Fi Chill`, `Concert Hall`, `Dreamy Phaser`, `Underwater / Muffled`, `Telephone / Radio`, `8-Bit Retro`.
- **Custom FX Preset Editor (`FX...`)**: Click **FX...** next to the preset dropdown (works even before loading a track) to create, edit, or delete your own presets, or clone any built-in preset as a starting point. Custom presets save to `fx_presets.json` in your data folder.
  - **Visual FX Builder**: 12 sliders and 3 toggles covering EQ (`Bass`, `Mid`, `Treble`, `High-Pass Cut`, `Low-Pass Cut`), speed and pitch (`Speed`, **Link pitch to speed**, `Pitch Shift`), and space/dynamics (`Reverb / Echo`, `Stereo Width`, `Clarity (Crystalizer)`, `Compression`, `Lo-Fi Bitcrush`, **8D Orbiting Auto-Pan**, **De-Noise (FFT)**). Adds an automatic peak limiter (`alimiter=limit=0.95`) on heavy boosts, and saves slider positions so reopening a preset puts everything back where you left it.
  - **Raw FFmpeg Chain Mode**: Displays the generated `-af` filter string live while moving sliders. Turn on **Edit raw chain manually** to write or paste any custom FFmpeg filtergraph (like `flanger`, `vibrato`, or `chorus`). Click **Test Filter** to run an instant `0.1s` FFmpeg dry-run (`anullsrc` to `NUL`) and verify syntax before saving. Raw presets are also validated automatically on save.
- **Fade In / Fade Out**: Add smooth 0 to 15 second fades to the start or end of your clip. Speed factors from built-in and custom presets (including `asetrate` and `atempo` multipliers parsed from raw chains) are tracked automatically so fade-outs land on the actual ending.
- **Normalize Loudness (-14 LUFS)**: Levels track volume using FFmpeg's EBU R128 loudness filter. If **Two-Pass Loudness Normalization** is enabled in Settings, Studio exports and batch runs use linear two-pass normalization (live filter preview stays single-pass for speed).
- **Auto-Trim Dead Silence**: Removes quiet leading and trailing silence.
- **Filter Order**: Filters run in mastering order (`silenceremove` -> FX -> `loudnorm` -> fades) so normalization does not boost quiet fade tails.
- **Apply Filters / Remove Filters**: Click **Apply Filters** to render and listen to your FX, fades, normalization, silence trim, and trim markers before saving. **Remove Filters** enables live whenever any filter, fade, or trim is active and reverts back to the clean original audio.
- **Overwrite Original File**: Turn this off (default) to save a new file with an incrementing suffix (`_studio`, `_studio_2`, `_studio_3`, etc.), or turn it on to replace the original file directly.
- **Apply & Export**: Exports the current loaded track with all active trims, filters, and tags preserved. If you have unsaved tag or cover edits, Ripify prompts you to save them first so they make it into the exported file.
- **Batch Files...**: Select multiple audio files at once to run your chosen format, bitrate, FX preset, fades, loudness normalization, and silence trimming across all of them. While running, the button changes to **Cancel Batch** so you can stop early.

[Back to top](#ripify)

---

## Keyboard Shortcuts

### Queue Tab (when not typing in a text box)

| Key | Action |
|---|---|
| `Ctrl + A` | Select all visible tracks |
| `Delete` | Remove selected tracks |
| `Escape` | Cancel an active fetch in the progress popup |

### Studio Tab (with a track loaded, not typing in a text box)

| Key | Action |
|---|---|
| `Space` | Play / Pause |
| `I` | Set the **IN** trim marker at the current playhead |
| `O` | Set the **OUT** trim marker at the current playhead |
| `Left Arrow` | Seek backward 1 second |
| `Right Arrow` | Seek forward 1 second |
| `Shift + Left Arrow` | Seek backward 5 seconds |
| `Shift + Right Arrow` | Seek forward 5 seconds |

[Back to top](#ripify)

---

## Session Tab and Auto-Updater

The **Session** tab gives you a live timestamped log of everything Ripify is doing (fetches, downloads, exact `yt-dlp` errors, cookie fallbacks, and Studio exports) with **Copy** and **Clear** buttons. Logs are also written to `log_file.txt` (thread-safe, with automatic rotation to `log_file.1.txt` at 5 MB).

On the right side you have quick utility shortcuts:
- **Open Downloads Folder**
- **YouTube Cookies** (opens cookie setup / YouTube Sign-In)
- **Spotify Account (Optional)** (opens embedded Spotify Sign-In / Sign-Out)
- **Fetch Liked Songs** (loads your Spotify Liked Songs into the Queue)
- **Downloader Settings**
- **Open Log File** / **Open Logs Folder**
- **Open App Directory** (quick access to `yt-dlp.exe`, `ffmpeg.exe`, `cookies.txt`, `settings.json`, and `fx_presets.json`)
- **Reload Config** (re-reads `settings.json` and resets the session browser-cookie fallback cache)
- **Update yt-dlp Engine**: Manually checks GitHub for the latest `yt-dlp.exe`, swaps it in (with automatic rollback on failure), and clears the player cache. Ripify also triggers this automatically if a download fails.

[Back to top](#ripify)

---

## Settings and Configuration

All settings are stored in `settings.json` (UTF-8) inside Ripify's data folder and can be changed from the scrollable **Settings** window (with a **Reset Defaults** button if you want to start fresh). Recent links are stored in `recent.json`, the persisted queue and pinned playlists are stored in `queue.json`, and custom Audio Studio FX presets are stored in `fx_presets.json`.

```json
{
  "DownloadPath": "C:\\Users\\You\\Music\\Ripify",
  "MaxDownloads": 1,
  "AudioFormat": "mp3",
  "AudioBitrate": "320k",
  "FileNamePattern": "Artist - Title",
  "CookieSource": "file",
  "PlaylistSubfolder": false,
  "SplitYouTubeChapters": true,
  "AutoNormalize": false,
  "TwoPassLoudnorm": false,
  "AutoTrimSilence": false,
  "SmartYouTubeMatch": true,
  "PreferYouTubeMusic": true,
  "SpotifySignedInHint": false,
  "DuplicateMode": "skip",
  "ExportM3u8": false,
  "FetchLyrics": false,
  "EmbedLyrics": true,
  "SaveLrcFile": true,
  "PersistQueue": true,
  "CheckUpdatesOnStart": true,
  "StudioVolume": 85,
  "PreviewVolume": 85
}
```

| Key | Options / Description |
|---|---|
| `DownloadPath` | Default folder where ripped tracks are saved (leave blank to prompt every time). |
| `MaxDownloads` | Concurrent download threads (`1` to `10`). `1` to `3` is recommended to avoid YouTube rate limits. |
| `AudioFormat` | `mp3`, `m4a`, `flac`, `wav`, or `opus`. Selecting `flac` or `wav` displays a note in Settings reminding you the file is converted from the YouTube source (not native lossless). |
| `AudioBitrate` | `320k`, `256k`, `192k`, or `128k` (ignored for FLAC/WAV). |
| `FileNamePattern` | Presets include `Artist - Title`, `01 - Artist - Title`, `01 - Title`, `Title`, `{artist}/{album}/{track} - {title}`, `{artist}/{track} - {title}`, `{album}/{track} - {title}`, and `{artist} - {title} ({year})`. Custom templates edited in `settings.json` are preserved and support `{artist}`, `{album}`, `{track}`, `{title}`, `{year}`, `{disc}`, and `/` subfolders. |
| `CookieSource` | `file` (`cookies.txt`), `chrome`, `firefox`, `edge`, `brave`, `opera`, or `none`. |
| `PlaylistSubfolder` | `true` / `false` to save playlists and albums inside their own named subfolder. |
| `SplitYouTubeChapters` | `true` / `false` to detect and split YouTube album chapters into separate tracks. |
| `AutoNormalize` | `true` / `false` to apply `-14 LUFS` loudness normalization when ripping. |
| `TwoPassLoudnorm` | `true` / `false` to use two-pass linear EBU R128 normalization when `AutoNormalize` is on (also used by Studio exports and batch runs). |
| `AutoTrimSilence` | `true` / `false` to strip quiet intros and trailing silence when ripping. |
| `SmartYouTubeMatch` | `true` / `false` to score and rank search results toward exact artist/title matches and official audio uploads. |
| `PreferYouTubeMusic` | `true` / `false` to search `music.youtube.com` before regular YouTube (backs off for 10 minutes after 3 consecutive HTTP errors and falls back to regular YouTube automatically when matches score under 85). |
| `SpotifySignedInHint` | Internal `true` / `false` flag updated when you sign in or out via **Spotify Account (Optional)** so the **Session** tab shows the right status without launching WebView2 on startup. |
| `DuplicateMode` | `skip` (skip existing), `overwrite` (replace existing), or `rename` (save as `Name (2)`). |
| `ExportM3u8` | `true` / `false` to write a relative-path `.m3u8` playlist when ripping 2 or more tracks. |
| `FetchLyrics` | `true` / `false` to look up lyrics on LRCLIB during tagging. |
| `EmbedLyrics` | `true` / `false` to embed fetched lyrics into MP3 / FLAC / M4A / OPUS tags (when `FetchLyrics` is on). |
| `SaveLrcFile` | `true` / `false` to save synced timestamps as a matching `.lrc` sidecar file (when `FetchLyrics` is on). |
| `PersistQueue` | `true` / `false` to auto-save loaded tracks and failed items to `queue.json` across restarts (pinned playlists are always kept). |
| `CheckUpdatesOnStart` | `true` / `false` to check GitHub for newer Ripify releases on startup. |
| `StudioVolume` / `PreviewVolume` | Saved playback volume (`0` to `100`) for the Audio Studio and Queue Mini-Player. |

[Back to top](#ripify)

---

## Troubleshooting

- **"Could not copy Chrome cookie database" or DPAPI errors**: Chrome and Edge lock and encrypt their cookies on Windows while open. Click **Settings > Sign in to YouTube...** to generate a local `cookies.txt` and switch **YouTube Cookies Source** to `cookies.txt (File)` to skip even the first locked-database check (or switch to Firefox). If left on Chrome with a `cookies.txt` present, Ripify will log the fallback once and use `cookies.txt` for the rest of the session.
- **"Requested format is not available"**: Usually means YouTube rotated or flagged your session cookies, or `yt-dlp.exe` needs an update. Ripify will automatically retry without cookies and check GitHub for a newer `yt-dlp.exe`. You can also click **Update yt-dlp Engine** in the **Session** tab or refresh your login via **Sign in to YouTube...**.
- **Wrong YouTube track got downloaded for a Spotify song**: Right-click the track in the queue and pick **Pick YouTube Match...** to select the right upload from the top 5 scored results, then rip it again. You can also toggle **Prefer YouTube Music Search** in **Settings** if you prefer regular YouTube search first.
- **Private Spotify playlist or Liked Songs asks for sign-in or returns 0 tracks**: Go to the **Session** tab, click **Spotify Account (Optional)**, sign in, and click **Confirm Sign In**. Public links still do not need a Spotify account.
- **Large Spotify playlist or Liked Songs stops early**: Check `log_file.txt` (via **Session > Open Log File**) for the `Spotify scrape (...):` summary line showing how many tracks were collected, the expected total, and the stop reason. You can also click **Cancel** (or press `Escape`) on the loading popup at any time.
- **Warning about missing `qjs.exe` on startup**: `yt-dlp` uses QuickJS (or Node.js) to solve YouTube JS challenges. Drop `qjs.exe` into Ripify's folder (or install Node.js) if you see that warning in the Session log.
- **Need to see what failed?**: Hover the `FAILED` badge on the track row for the short error, or check the **Session** tab / click **Open Log File** for the full `yt-dlp` or FFmpeg output.

[Back to top](#ripify)

---

## Links and Support

- **Discord Server**: [https://discord.gg/agSNnGXamJ](https://discord.gg/agSNnGXamJ)
- **Releases & Source**: [Ripify on GitHub](https://github.com/V0idpool/Ripify)
- **Void Tech Studios**: [https://voidtechstudios.us/](https://voidtechstudios.us/)
- **Overcapped PC & Gaming Optimizer**: [https://overcapped.us/](https://overcapped.us/)

- **Support Development**: [Buy Me a Coffee](https://buymeacoffee.com/rustforgedev)
- **Extraction Tools**: [yt-dlp on GitHub](https://github.com/yt-dlp/yt-dlp)

If Ripify saves you some time, feel free to star the repo or buy me a coffee to help keep it updated. Thanks for using Ripify!

## Disclaimer

Ripify is an independent, free, open-source project and is not affiliated with, endorsed by, or connected to Spotify, YouTube, or Google in any way. All trademarks, logos, and brand names belong to their respective owners.

Ripify does not bypass Spotify DRM or pull audio files directly from Spotify servers. It is a local front-end wrapper around open-source tools (`yt-dlp`, `FFmpeg`, `NAudio`, `TagLibSharp`) and is intended strictly for personal use, archiving audio you own or have permission to download, and working with royalty-free or Creative Commons content.

You are solely responsible for how you use this software and for following your local copyright laws and the Terms of Service of any third-party platform you interact with. This software is provided "as is" under the GNU GPLv3 license with no warranty of any kind. Void Tech Studios and the developer assume no liability for misuse, copyright violations, or account restrictions resulting from the use of this app.
