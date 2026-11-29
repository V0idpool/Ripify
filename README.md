# Ripify
![Ripify](https://img.shields.io/badge/version-2.1.0.0-darkred) ![Original Release](https://img.shields.io/badge/Originally%20Released-06%2F11%2F2025-blue) ![Platform](https://img.shields.io/badge/Platform-Windows-lightgrey)

<p align="center">
  <img src="https://github.com/V0idpool/Ripify/blob/main/iconripify.png" alt="Ripify Logo" width="260" height="260">
  <img width="818" height="560" alt="Screenshot 2026-11-29 031039" src="https://github.com/user-attachments/assets/3856123f-1e46-4126-9f85-b0b262601b2c" />
</p>

**Ripify** is a free, open-source Windows app for downloading audio from Spotify playlists, albums, and tracks through YouTube, pulling YouTube videos and playlists directly, or searching YouTube straight from the app. It grabs clean file names, full ID3 tags, and HD album covers, and includes a built-in Audio Studio for trimming, tagging, format conversion, audio FX, and batch processing.

No ads, no Spotify API keys needed, and everything runs locally on your PC using [yt-dlp](https://github.com/yt-dlp/yt-dlp), FFmpeg, QuickJS, WebView2, YouTubeExplode, and TagLibSharp.

---

## Table of Contents

- [What Ripify Does](#what-ripify-does)
- [Getting Started](#getting-started)
- [YouTube Cookies Setup](#youtube-cookies-setup)
- [Queue and Downloading](#queue-and-downloading)
- [Built-in Preview Player](#built-in-preview-player)
- [YouTube Album Chapter Splitter](#youtube-album-chapter-splitter)
- [Audio Studio](#audio-studio)
- [Studio Keyboard Shortcuts](#studio-keyboard-shortcuts)
- [Session Tab and Auto-Updater](#session-tab-and-auto-updater)
- [Settings and Configuration](#settings-and-configuration)
- [Troubleshooting](#troubleshooting)
- [Links and Support](#links-and-support)

---

## What Ripify Does

- **Spotify links with no API key**: Paste any public Spotify playlist, album, or track URL and Ripify pulls the track list, artist, album, track numbers, and 640x640 HD cover art.
- **YouTube videos, playlists, and chapters**: Paste a single YouTube video, a full playlist, or a full-album video with chapter timestamps.
- **Direct YouTube search**: Type a song or artist name right into the URL bar (like `Linkin Park - Numb`) and hit Fetch to search YouTube directly without opening a browser.
- **Built-in Preview Player**: Listen to any queued track with a live seekable waveform, cover art, elapsed/remaining time, and volume control before ripping it.
- **Smart YouTube matching**: Automatically scores Spotify search results to prefer Topic channels and Official Audio uploads while skipping covers, live sets, karaoke, remixes, and 1-hour loops.
- **Multiple formats and bitrates**: Rip to MP3, M4A (AAC), FLAC (Lossless), WAV (Lossless), or OPUS at 320k, 256k, 192k, or 128k.
- **Clean file names and tags**: Strips junk like `(Official Video)`, `(Lyrics)`, and `[HD]`, writes ID3 tags and HD album art automatically, and supports custom naming patterns and playlist subfolders.
- **Built-in Audio Studio**: Load local audio files (or drag and drop them in) to trim on a waveform, edit tags and album art, preview FFmpeg audio FX live, convert formats, normalize loudness, strip dead silence, and batch process multiple files at once.
- **Self-updating yt-dlp**: Extracts its own bundled `yt-dlp.exe`, `ffmpeg.exe`, `ffprobe.exe`, and `qjs.exe` on first launch and auto-updates `yt-dlp.exe` from GitHub if YouTube breaks downloads.

[Back to top](#ripify)

---

## Getting Started

### 1. Download a Release
Head over to the [Releases page](https://github.com/V0idpool/Ripify/releases/) and grab the latest build. Extract it to its own folder (somewhere writable like `Documents\Ripify` or `Desktop\Ripify`, not `Program Files`) and run `Ripify.exe`.

On first launch, Ripify automatically extracts `yt-dlp.exe`, `qjs.exe`, `ffmpeg.exe`, `ffprobe.exe`, and creates a default `UserCFG.ini` if they are not already in the folder. Existing binaries are never overwritten on startup so your `yt-dlp` updates stick.

### 2. Building From Source
If you want to compile Ripify yourself:
1. Open `Ripify.sln` in Visual Studio.
2. Download the latest **FFmpeg Full Build** from https://www.gyan.dev/ffmpeg/builds/ and place `ffmpeg.exe` and `ffprobe.exe` in the `Executables` folder.
3. Place `yt-dlp.exe` (from [yt-dlp Releases](https://github.com/yt-dlp/yt-dlp/releases)) and `qjs.exe` (QuickJS) in the `Executables` folder if you want them embedded into the binary.
4. Make sure the **Microsoft Edge WebView2 Runtime** is installed on your machine (Windows 10/11 includes it by default).
5. Build the solution as a normal C# WinForms project.

[Back to top](#ripify)

---

## YouTube Cookies Setup

YouTube frequently blocks or rate-limits requests without a signed-in session. Ripify gives you three ways to handle cookies, and you can switch between them anytime from **Settings** or by clicking the **Cookies** status pill in the top bar.

### Option 1: Built-in YouTube Sign-In (Recommended for Chrome Users)
1. Click the **Cookies** status badge in the top bar (or open **Settings** and click **Sign in to YouTube...**).
2. Sign in to your YouTube account inside the popup window.
3. Click **Save cookies.txt**.

Ripify writes a clean Netscape-format `cookies.txt` straight into its app folder. No browser extensions needed, and it completely avoids Windows Chrome cookie locks.

### Option 2: Browser Auto-Import (`--cookies-from-browser`)
Open **Settings** and pick your browser under **YouTube Cookies Source**:
- **Mozilla Firefox** works cleanly right out of the box.
- **Google Chrome**, **Microsoft Edge**, **Brave**, and **Opera** are supported, though newer Chromium builds on Windows lock and encrypt their cookie database while the browser is running. If that happens, Ripify automatically falls back to `cookies.txt` if you have one saved.

### Option 3: Manual `cookies.txt`
If you prefer exporting manually, export your YouTube cookies using a Netscape cookies extension (such as [Get cookies.txt LOCALLY](https://chromewebstore.google.com/detail/get-cookiestxt-locally/cclelndahbckbenkjhflpdbgdldlbecc)), name the file `cookies.txt`, and drop it in the same folder as `Ripify.exe`.

> **Note:** If a signed-in YouTube session ever hits a format or SABR restriction (`Requested format is not available`), Ripify automatically retries the track without cookies so downloads and previews keep working.

[Back to top](#ripify)

---

## Queue and Downloading

### Loading Tracks
Paste any of the following into the top input bar and click **Fetch** (or press **Enter**):
- **Spotify URL**: Public playlist, album, or single track.
- **YouTube URL**: Single video, playlist, or full-album video with chapters.
- **Plain text search**: Type an artist or song name (for example, `Linkin Park - Numb`) to pull the top 15 YouTube matches directly into the queue.

Your recent links are saved automatically under the **Recent** dropdown in the top bar.

### Filtering and Editing Before Ripping
- **Filter bar**: Type in the `Filter loaded tracks...` box above the queue to narrow down large playlists by song title, artist, or album.
- **Quick selection**: Use **Select All**, **None**, **Clear**, or standard Shift/Ctrl clicking.
- **Right-click menu**: Right-click any track in the queue to:
  - **Preview Track**: Load and play the track in the Mini-Player.
  - **Edit Track Info**: Change Title, Artist, Album, Genre, Track #, upload a custom album cover image straight from your PC (with a live preview), or optionally paste an image URL.
  - **Open / Search on YouTube**: Open the track or search query in your web browser.
  - **Copy Track Name**: Copy the selected track names to your clipboard.
  - **Remove Selected**: Drop unwanted tracks from the queue.

### Ripping Your Selection
1. Highlight the tracks you want (or hit **Select All**).
2. Click **Rip Selected**. If you have not set a default download folder in Settings yet, Ripify will ask where to save them.
3. Watch live progress at the bottom transport bar, or hit **Cancel** anytime to stop.
4. Existing tracks in the target folder are skipped automatically. If any tracks fail, Ripify asks if you want to auto-select the failed ones to retry.

[Back to top](#ripify)

---

## Built-in Preview Player

The Mini-Player sits at the bottom of the **Queue** tab right above the download bar so you can check songs before downloading them.

- Click any track in the queue to load its title, artist, and cover art into the Mini-Player.
- Click the red **Play** button (or right-click a track and choose **Preview Track**) to stream and decode a quick audio preview.
- Works for direct YouTube searches, YouTube videos/playlists, split chapters, and Spotify playlists (Spotify tracks automatically resolve the best smart-matched YouTube stream).
- Click or drag anywhere on the mini waveform to seek live, check elapsed and remaining time (`00:00 / -03:45`), and adjust playback with the dedicated **VOL** slider.
- Starting playback in the Mini-Player automatically pauses the Studio player (and vice versa).

[Back to top](#ripify)

---

## YouTube Album Chapter Splitter

Lots of full albums, mixtapes, and DJ sets on YouTube are uploaded as one long video with chapter timestamps.

1. Make sure **Split YouTube Album Chapters** is turned on in **Settings** (enabled by default).
2. Paste the YouTube video URL and click **Fetch**.
3. If Ripify finds 2 or more chapters, it asks whether you want to load each chapter as a separate numbered track.
4. Select the chapters you want and click **Rip Selected**. Ripify downloads the full source audio **once**, splits every selected chapter cleanly with FFmpeg, applies any enabled normalization or silence trimming, and writes individual ID3 tags and album art to each track.

[Back to top](#ripify)

---

## Audio Studio

Switch to the **Studio** tab to edit, trim, re-tag, convert, or apply audio effects to local audio files.

### Loading Audio
- Click **Open Audio** to browse for any MP3, M4A, FLAC, WAV, OPUS, OGG, or AAC file.
- Click **Last Rip** to instantly pull in the last track you downloaded.
- Or just **drag and drop** an audio file straight onto the Studio tab or waveform.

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

### FFmpeg Export, Live Filter Preview, and Batch Processing (Right Side)
- **Output Format & Bitrate**: Convert to MP3, M4A (AAC), FLAC (Lossless), WAV (Lossless), or OPUS at 320k, 256k, 192k, or 128k.
- **Audio FX Presets**: Choose from `None`, `Bass Boost`, `Vocal Clarity`, `Slowed + Reverb`, `Nightcore`, or `Warm Vinyl`.
- **Fade In / Fade Out**: Add smooth 0 to 15 second fades to the start or end of your clip.
- **Normalize Loudness (-14 LUFS)**: Levels track volume using FFmpeg's EBU R128 loudness filter.
- **Auto-Trim Dead Silence**: Removes quiet leading and trailing silence.
- **Apply Filters / Remove Filters**: Click **Apply Filters** to render and listen to your FX, fades, normalization, silence trim, and trim markers live in the Studio player before saving. Click **Remove Filters** to revert back to the clean original audio.
- **Overwrite Original File**: Turn this off (default) to save a new file with a `_studio` suffix, or turn it on to replace the original file directly.
- **Apply & Export**: Exports the current loaded track with all active trims, filters, and tags preserved.
- **Batch Files...**: Select multiple audio files at once to run your chosen format, bitrate, FX preset, fades, loudness normalization, and silence trimming across all of them automatically.

[Back to top](#ripify)

---

## Studio Keyboard Shortcuts

When you are on the **Studio** tab with a track loaded (and not typing inside a text box):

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

The **Session** tab gives you a live timestamped log of everything Ripify is doing (fetches, downloads, exact `yt-dlp` errors, cookie fallbacks, and Studio exports) with **Copy** and **Clear** buttons.

On the right side you have quick utility shortcuts:
- **Open Downloads Folder**
- **YouTube Cookies** (opens cookie setup / YouTube Sign-In)
- **Downloader Settings**
- **Open Log File** / **Open Logs Folder**
- **Open App Directory** (quick access to `yt-dlp.exe`, `ffmpeg.exe`, `cookies.txt`, and `UserCFG.ini`)
- **Reload Config**
- **Update yt-dlp Engine**: Manually checks GitHub for the latest `yt-dlp.exe`, swaps it in, and clears the player cache. Ripify also triggers this automatically if a download fails.

[Back to top](#ripify)

---

## Settings and Configuration

All settings are stored in `UserCFG.ini` inside Ripify's folder and can be changed from the **Settings** window (with a **Reset Defaults** button if you want to start fresh).

```ini
[Settings]
DownloadPath=C:\Users\You\Music\Ripify
MaxDownloads=3
AudioFormat=mp3
AudioBitrate=320k
FileNamePattern=Artist - Title
CookieSource=file
PlaylistSubfolder=false
SplitYouTubeChapters=true
AutoNormalize=false
AutoTrimSilence=false
SmartYouTubeMatch=true
CheckUpdatesOnStart=true
StudioVolume=85
PreviewVolume=85
```

| Key | Options / Description |
|---|---|
| `DownloadPath` | Default folder where ripped tracks are saved (leave blank to prompt every time). |
| `MaxDownloads` | Concurrent download threads (`1` to `10`). `1` to `3` is recommended to avoid YouTube rate limits. |
| `AudioFormat` | `mp3`, `m4a`, `flac`, `wav`, or `opus`. |
| `AudioBitrate` | `320k`, `256k`, `192k`, or `128k` (ignored for lossless FLAC/WAV). |
| `FileNamePattern` | `Artist - Title`, `01 - Artist - Title`, `01 - Title`, or `Title`. |
| `CookieSource` | `file` (`cookies.txt`), `chrome`, `firefox`, `edge`, `brave`, `opera`, or `none`. |
| `PlaylistSubfolder` | `true` / `false` to save playlists and albums inside their own named subfolder. |
| `SplitYouTubeChapters` | `true` / `false` to detect and split YouTube album chapters into separate tracks. |
| `AutoNormalize` | `true` / `false` to apply `-14 LUFS` loudness normalization right after each download. |
| `AutoTrimSilence` | `true` / `false` to strip quiet intros and trailing silence after each download. |
| `SmartYouTubeMatch` | `true` / `false` to rank YouTube search results toward Official Audio / Topic uploads. |
| `CheckUpdatesOnStart` | `true` / `false` to check GitHub for newer Ripify releases on startup. |
| `StudioVolume` / `PreviewVolume` | Saved playback volume (`0` to `100`) for the Audio Studio and Queue Mini-Player. |

[Back to top](#ripify)

---

## Troubleshooting

- **"Could not copy Chrome cookie database" or DPAPI errors**: Chrome and Edge lock and encrypt their cookies on Windows while open. Click **Settings > Sign in to YouTube...** to generate a local `cookies.txt` instead, or switch Cookie Source to Firefox.
- **"Requested format is not available"**: Usually means YouTube rotated or flagged your session cookies, or `yt-dlp.exe` needs an update. Ripify will automatically retry without cookies and check GitHub for a newer `yt-dlp.exe`. You can also click **Update yt-dlp Engine** in the **Session** tab or refresh your login via **Sign in to YouTube...**.
- **Spotify playlist returns 0 tracks**: Make sure the Spotify playlist is set to **Public**. Ripify automatically falls back to its built-in WebView2 scraper when `yt-dlp` cannot read a Spotify URL directly.
- **Need to see what failed?**: Check the **Session** tab or click **Open Log File** to view the exact `yt-dlp` or FFmpeg output.

[Back to top](#ripify)

---

## Links and Support

- **Discord Server**: [https://discord.gg/vzB4uaWahM](https://discord.gg/vzB4uaWahM)
- **Releases & Source**: [Ripify on GitHub](https://github.com/V0idpool/Ripify)
- **Void Tech Studios**: [https://voidtechstudios.us/](https://voidtechstudios.us/)
- **Overcapped PC & Gaming Optimizer**: [https://overcapped.us/](https://overcapped.us/)

- **Support Development**: [Buy Me a Coffee](https://buymeacoffee.com/rustforgedev)
- **Extraction Engine**: [yt-dlp on GitHub](https://github.com/yt-dlp/yt-dlp)

If Ripify saves you some time, feel free to star the repo or buy me a coffee to help keep it updated. Thanks for using Ripify!

## Disclaimer

Ripify is an independent, free, open-source project and is not affiliated with, endorsed by, or connected to Spotify, YouTube, or Google in any way. All trademarks, logos, and brand names belong to their respective owners.

Ripify does not bypass Spotify DRM or pull audio files directly from Spotify servers. It is a local front-end wrapper around open-source tools (`yt-dlp`, `FFmpeg`, `TagLibSharp`) and is intended strictly for personal use, archiving audio you own or have permission to download, and working with royalty-free or Creative Commons content.

You are solely responsible for how you use this software and for following your local copyright laws and the Terms of Service of any third-party platform you interact with. This software is provided "as is" under the GNU GPLv3 license with no warranty of any kind. Void Tech Studios and the developer assume no liability for misuse, copyright violations, or account restrictions resulting from the use of this app.
