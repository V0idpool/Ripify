#nullable enable

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace Ripify.Helpers
{
    public sealed class AudioFxPreset
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string FilterString { get; set; } = string.Empty;
        public double SpeedFactor { get; set; } = 1.0;
        public bool UseRawFilter { get; set; }
        public int BassDb { get; set; }
        public int MidDb { get; set; }
        public int TrebleDb { get; set; }
        public int HighPassHz { get; set; }
        public int LowPassHz { get; set; } = 20000;
        public int SpeedPercent { get; set; } = 100;
        public bool LinkPitchToSpeed { get; set; } = true;
        public int PitchSemitones { get; set; }
        public int ReverbPercent { get; set; }
        public int StereoWidthPercent { get; set; } = 100;
        public int CrystalizerPercent { get; set; }
        public int CompressionPercent { get; set; }
        public int BitcrushPercent { get; set; }
        public bool EightDEnabled { get; set; }
        public bool DeNoiseEnabled { get; set; }

        [JsonIgnore]
        public bool IsBuiltIn { get; set; }

        public AudioFxPreset Clone(bool asCustom = false, string? newName = null) => new()
        {
            Name = newName ?? Name,
            Description = Description,
            FilterString = FilterString,
            SpeedFactor = SpeedFactor,
            UseRawFilter = UseRawFilter,
            BassDb = BassDb,
            MidDb = MidDb,
            TrebleDb = TrebleDb,
            HighPassHz = HighPassHz,
            LowPassHz = LowPassHz,
            SpeedPercent = SpeedPercent,
            LinkPitchToSpeed = LinkPitchToSpeed,
            PitchSemitones = PitchSemitones,
            ReverbPercent = ReverbPercent,
            StereoWidthPercent = StereoWidthPercent,
            CrystalizerPercent = CrystalizerPercent,
            CompressionPercent = CompressionPercent,
            BitcrushPercent = BitcrushPercent,
            EightDEnabled = EightDEnabled,
            DeNoiseEnabled = DeNoiseEnabled,
            IsBuiltIn = !asCustom && IsBuiltIn
        };

        public override string ToString() => Name;
    }

    public static class AudioFxPresetStore
    {
        private static readonly object StoreLock = new();
        private static readonly UTF8Encoding Utf8NoBom = new(encoderShouldEmitUTF8Identifier: false);
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        private static readonly Regex AtempoRegex = new(@"\batempo\s*=\s*([0-9]+(?:\.[0-9]+)?)", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex AsetrateMultRegex = new(@"\basetrate\s*=\s*44100\s*\*\s*([0-9]+(?:\.[0-9]+)?)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private static List<AudioFxPreset>? _cachedCustom;

        public static readonly IReadOnlyList<AudioFxPreset> BuiltInPresets = new AudioFxPreset[]
        {
            MakeBuiltIn("None", "No audio effects applied.", string.Empty),
            MakeBuiltIn("Bass Boost", "Punchy low-end boost with gentle compression.",
                "bass=g=6:f=90:w=0.6,acompressor=threshold=-12dB:ratio=2:attack=20:release=250"),
            MakeBuiltIn("Vocal Clarity", "Cuts low rumble and mud while lifting vocal presence.",
                "highpass=f=80,equalizer=f=3000:t=q:w=1.2:g=3.5,equalizer=f=250:t=q:w=1.0:g=-2"),
            MakeBuiltIn("Slowed + Reverb", "0.86x tape slowdown with warm echo.",
                "aresample=44100,asetrate=44100*0.86,aresample=44100,aecho=0.8:0.88:55|85:0.35|0.25", 0.86),
            MakeBuiltIn("Nightcore", "1.20x speed and pitch boost.",
                "aresample=44100,asetrate=44100*1.20,aresample=44100", 1.20),
            MakeBuiltIn("Warm Vinyl", "Rolled-off highs and subtle warm low end.",
                "lowpass=f=13500,bass=g=3:f=120:w=0.8,treble=g=-2:f=8000"),
            MakeBuiltIn("Sub Bass Heavy", "Deep sub-bass slam with peak limiter.",
                "bass=g=10:f=65:w=0.5,bass=g=4:f=120:w=0.7,alimiter=limit=0.95"),
            MakeBuiltIn("Car / Phonk Punch", "Aggressive kick/sub punch with tight mids and crisp highs.",
                "highpass=f=28,bass=g=8:f=70:w=0.55,equalizer=f=400:t=q:w=1.1:g=-2,treble=g=2.5:f=8500:w=0.8,acompressor=threshold=-16dB:ratio=3.5:attack=10:release=160,alimiter=limit=0.95"),
            MakeBuiltIn("Punchy Mastering", "Balanced V-curve EQ, crystalizer, compression, and limiter.",
                "highpass=f=30,bass=g=2.5:f=80:w=0.7,equalizer=f=350:t=q:w=1.0:g=-1.5,treble=g=2:f=10000:w=0.7,crystalizer=i=1.2,acompressor=threshold=-14dB:ratio=2.5:attack=15:release=180,alimiter=limit=0.95"),
            MakeBuiltIn("Studio Crisp", "Sharpens detail and treble without extra bass.",
                "highpass=f=40,crystalizer=i=1.8,treble=g=3:f=9500:w=0.7,alimiter=limit=0.95"),
            MakeBuiltIn("Podcast / Voice", "Reduces background noise, boosts speech, and evens volume.",
                "highpass=f=90,afftdn=nf=-25,equalizer=f=250:t=q:w=1.0:g=-2.5,equalizer=f=3200:t=q:w=1.2:g=4,acompressor=threshold=-18dB:ratio=4:attack=10:release=150"),
            MakeBuiltIn("Acoustic / Folk", "Clean mids, airy shimmer, and controlled low end.",
                "highpass=f=60,bass=g=1.5:f=110:w=0.8,equalizer=f=2500:t=q:w=1.0:g=2,treble=g=2.5:f=11000:w=0.8"),
            MakeBuiltIn("Wide Stereo", "Expands the stereo soundstage.",
                "extrastereo=m=1.6,alimiter=limit=0.95"),
            MakeBuiltIn("Night Listening", "Evens out loud and quiet parts for low-volume listening.",
                "dynaudnorm=f=150:g=15:p=0.9,alimiter=limit=0.9"),
            MakeBuiltIn("De-Noise", "Gentle FFT background noise reduction.",
                "afftdn=nf=-28"),
            MakeBuiltIn("Super Slowed", "0.76x slowdown with deep cavernous reverb.",
                "aresample=44100,asetrate=44100*0.76,aresample=44100,aecho=0.8:0.88:70|120:0.42|0.3,lowpass=f=12000", 0.76),
            MakeBuiltIn("Sped Up", "1.15x speed and pitch boost.",
                "aresample=44100,asetrate=44100*1.15,aresample=44100", 1.15),
            MakeBuiltIn("8D Audio", "Slow orbiting stereo auto-pan with light room reverb.",
                "apulsator=hz=0.125,aecho=0.8:0.88:40|60:0.25|0.18,extrastereo=m=1.3"),
            MakeBuiltIn("Lo-Fi Chill", "Band-limited warm cassette vibe with soft echo.",
                "highpass=f=120,lowpass=f=3800,bass=g=3:f=150:w=0.8,aecho=0.8:0.85:35:0.2"),
            MakeBuiltIn("Concert Hall", "Wide multi-tap room reflection.",
                "aecho=0.8:0.9:60|110|180:0.35|0.25|0.18,extrastereo=m=1.25"),
            MakeBuiltIn("Dreamy Phaser", "Swirling triangle phaser with subtle tail.",
                "aphaser=in_gain=0.6:out_gain=0.8:delay=3.0:decay=0.45:speed=0.4:type=t,aecho=0.8:0.88:50:0.22"),
            MakeBuiltIn("Underwater / Muffled", "Heavily muffled club-next-door sound.",
                "lowpass=f=480,bass=g=5:f=95:w=0.7,aecho=0.8:0.88:45:0.25"),
            MakeBuiltIn("Telephone / Radio", "Tight bandpass AM radio / phone effect.",
                "highpass=f=350,lowpass=f=3000,acompressor=threshold=-20dB:ratio=6:attack=5:release=100,volume=2dB"),
            MakeBuiltIn("8-Bit Retro", "Bitcrushed arcade texture.",
                "acrusher=level_in=1:level_out=1:bits=6:mode=log:aa=1,aresample=22050,aresample=44100")
        };

        public static string[] BuiltInPresetNames => BuiltInPresets.Select(p => p.Name).ToArray();

        private static AudioFxPreset MakeBuiltIn(string name, string description, string filter, double speedFactor = 1.0) => new()
        {
            Name = name,
            Description = description,
            FilterString = filter,
            SpeedFactor = speedFactor,
            UseRawFilter = !string.IsNullOrEmpty(filter),
            IsBuiltIn = true
        };

        public static bool IsBuiltInName(string? name)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;
            string trimmed = name.Trim();
            return BuiltInPresets.Any(p => p.Name.Equals(trimmed, StringComparison.OrdinalIgnoreCase));
        }

        public static List<AudioFxPreset> LoadCustomPresets(bool forceReload = false)
        {
            lock (StoreLock)
            {
                if (_cachedCustom != null && !forceReload)
                    return _cachedCustom.Select(p => p.Clone(asCustom: true)).ToList();

                var loaded = new List<AudioFxPreset>();
                string path = AppPaths.CustomFxPresetsPath;

                if (File.Exists(path))
                {
                    try
                    {
                        string json = File.ReadAllText(path, Encoding.UTF8);
                        var parsed = JsonSerializer.Deserialize<List<AudioFxPreset>>(json, JsonOptions);
                        if (parsed != null)
                        {
                            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                            foreach (AudioFxPreset item in parsed)
                            {
                                string cleanName = (item.Name ?? string.Empty).Trim();
                                if (string.IsNullOrEmpty(cleanName) || IsBuiltInName(cleanName) || !seen.Add(cleanName))
                                    continue;

                                item.Name = cleanName;
                                item.Description = (item.Description ?? string.Empty).Trim();
                                item.FilterString = SanitizeFilterString(item.FilterString);
                                item.IsBuiltIn = false;
                                if (!item.UseRawFilter)
                                {
                                    var (built, spd) = BuildFilterFromParams(item);
                                    item.FilterString = built;
                                    item.SpeedFactor = spd;
                                }
                                else if (item.SpeedFactor <= 0.1 || item.SpeedFactor > 10.0)
                                {
                                    item.SpeedFactor = EstimateSpeedFactorFromFilter(item.FilterString);
                                }

                                loaded.Add(item);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ExceptionHandler.LogMessage($"Could not load fx_presets.json: {ex.Message}");
                    }
                }

                _cachedCustom = loaded;
                return _cachedCustom.Select(p => p.Clone(asCustom: true)).ToList();
            }
        }

        public static void SaveCustomPresets(IReadOnlyList<AudioFxPreset> presets)
        {
            lock (StoreLock)
            {
                var toSave = new List<AudioFxPreset>();
                var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                foreach (AudioFxPreset raw in presets)
                {
                    string cleanName = (raw.Name ?? string.Empty).Trim();
                    if (string.IsNullOrEmpty(cleanName) || IsBuiltInName(cleanName) || !seen.Add(cleanName))
                        continue;

                    AudioFxPreset copy = raw.Clone(asCustom: true, newName: cleanName);
                    copy.Description = (copy.Description ?? string.Empty).Trim();
                    if (!copy.UseRawFilter)
                    {
                        var (built, spd) = BuildFilterFromParams(copy);
                        copy.FilterString = built;
                        copy.SpeedFactor = spd;
                    }
                    else
                    {
                        copy.FilterString = SanitizeFilterString(copy.FilterString);
                        copy.SpeedFactor = EstimateSpeedFactorFromFilter(copy.FilterString);
                    }
                    toSave.Add(copy);
                }

                string path = AppPaths.CustomFxPresetsPath;
                string? dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir))
                    Directory.CreateDirectory(dir);

                string tempPath = $"{path}.{Guid.NewGuid():N}.tmp";
                try
                {
                    string json = JsonSerializer.Serialize(toSave, JsonOptions);
                    File.WriteAllText(tempPath, json, Utf8NoBom);
                    File.Move(tempPath, path, overwrite: true);
                    _cachedCustom = toSave;
                }
                catch
                {
                    try { if (File.Exists(tempPath)) File.Delete(tempPath); } catch { }
                    throw;
                }
            }
        }

        public static List<AudioFxPreset> GetAllPresets()
        {
            var all = new List<AudioFxPreset>(BuiltInPresets.Count + 8);
            all.AddRange(BuiltInPresets);
            all.AddRange(LoadCustomPresets());
            return all;
        }

        public static bool TryFindPreset(string? name, out AudioFxPreset preset)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                preset = BuiltInPresets[0];
                return false;
            }

            string trimmed = name.Trim();
            foreach (AudioFxPreset p in BuiltInPresets)
            {
                if (p.Name.Equals(trimmed, StringComparison.OrdinalIgnoreCase))
                {
                    preset = p;
                    return true;
                }
            }

            foreach (AudioFxPreset p in LoadCustomPresets())
            {
                if (p.Name.Equals(trimmed, StringComparison.OrdinalIgnoreCase))
                {
                    preset = p;
                    return true;
                }
            }

            preset = BuiltInPresets[0];
            return false;
        }

        public static string GetFilterString(string? name) =>
            TryFindPreset(name, out AudioFxPreset p) ? SanitizeFilterString(p.FilterString) : string.Empty;

        public static double GetSpeedFactor(string? name) =>
            TryFindPreset(name, out AudioFxPreset p) && p.SpeedFactor > 0.1 && p.SpeedFactor <= 10.0
                ? p.SpeedFactor
                : 1.0;

        public static string SanitizeFilterString(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return string.Empty;
            return raw.Replace("\r", " ").Replace("\n", " ").Trim().Trim(',');
        }

        public static (string Filter, double SpeedFactor) BuildFilterFromParams(AudioFxPreset p)
        {
            var inv = CultureInfo.InvariantCulture;
            var chain = new List<string>();
            double speed = Math.Clamp(p.SpeedPercent <= 0 ? 100 : p.SpeedPercent, 50, 150) / 100.0;
            bool speedChanged = Math.Abs(speed - 1.0) > 0.005;

            if (p.DeNoiseEnabled)
                chain.Add("afftdn=nf=-28");

            if (p.HighPassHz > 20)
                chain.Add($"highpass=f={Math.Clamp(p.HighPassHz, 20, 2000)}");

            if (p.LowPassHz is >= 200 and < 19500)
                chain.Add($"lowpass=f={Math.Clamp(p.LowPassHz, 200, 19500)}");

            if (p.BassDb != 0)
                chain.Add($"bass=g={Math.Clamp(p.BassDb, -15, 15).ToString("F1", inv)}:f=90:w=0.65");

            if (p.MidDb != 0)
                chain.Add($"equalizer=f=1000:t=q:w=1.0:g={Math.Clamp(p.MidDb, -15, 15).ToString("F1", inv)}");

            if (p.TrebleDb != 0)
                chain.Add($"treble=g={Math.Clamp(p.TrebleDb, -15, 15).ToString("F1", inv)}:f=9000:w=0.7");

            if (p.CrystalizerPercent > 0)
            {
                double intensity = Math.Clamp(p.CrystalizerPercent, 0, 100) / 100.0 * 4.0;
                chain.Add($"crystalizer=i={intensity.ToString("F2", inv)}");
            }

            if (p.BitcrushPercent > 0)
            {
                double bits = 14.0 - (Math.Clamp(p.BitcrushPercent, 1, 100) / 100.0 * 10.0);
                chain.Add($"acrusher=level_in=1:level_out=1:bits={bits.ToString("F1", inv)}:mode=log:aa=1");
            }

            if (p.LinkPitchToSpeed)
            {
                if (speedChanged)
                    chain.Add($"aresample=44100,asetrate=44100*{speed.ToString("F3", inv)},aresample=44100");
            }
            else
            {
                int semis = Math.Clamp(p.PitchSemitones, -12, 12);
                double pitchFactor = semis != 0 ? Math.Pow(2.0, semis / 12.0) : 1.0;
                double tempoFactor = speed / pitchFactor;

                if (semis != 0)
                    chain.Add($"aresample=44100,asetrate=44100*{pitchFactor.ToString("F4", inv)},aresample=44100");

                if (Math.Abs(tempoFactor - 1.0) > 0.005)
                    AppendAtempoChain(chain, tempoFactor);
            }

            if (p.ReverbPercent > 0)
            {
                double r = Math.Clamp(p.ReverbPercent, 1, 100) / 100.0;
                int d1 = (int)Math.Round(35 + r * 35);
                int d2 = (int)Math.Round(65 + r * 70);
                double dec1 = 0.14 + r * 0.34;
                double dec2 = 0.08 + r * 0.24;
                chain.Add($"aecho=0.8:0.88:{d1}|{d2}:{dec1.ToString("F2", inv)}|{dec2.ToString("F2", inv)}");
            }

            if (p.StereoWidthPercent != 100)
            {
                int w = Math.Clamp(p.StereoWidthPercent, 0, 200);
                if (w == 0)
                    chain.Add("pan=stereo|c0=0.5*c0+0.5*c1|c1=0.5*c0+0.5*c1");
                else
                    chain.Add($"extrastereo=m={(w / 100.0).ToString("F2", inv)}");
            }

            if (p.EightDEnabled)
                chain.Add("apulsator=hz=0.125");

            if (p.CompressionPercent > 0)
            {
                double c = Math.Clamp(p.CompressionPercent, 1, 100) / 100.0;
                int thresh = (int)Math.Round(-8 - c * 16);
                double ratio = 1.5 + c * 4.5;
                chain.Add($"acompressor=threshold={thresh}dB:ratio={ratio.ToString("F1", inv)}:attack=12:release=180");
            }

            if (p.BassDb >= 5 || p.TrebleDb >= 5 || p.MidDb >= 5 || p.CrystalizerPercent >= 40 || p.StereoWidthPercent >= 140)
                chain.Add("alimiter=limit=0.95");

            return (string.Join(",", chain), speed);
        }

        private static void AppendAtempoChain(List<string> chain, double factor)
        {
            double remaining = Math.Clamp(factor, 0.25, 4.0);
            while (remaining < 0.5)
            {
                chain.Add("atempo=0.5");
                remaining /= 0.5;
            }
            while (remaining > 2.0)
            {
                chain.Add("atempo=2.0");
                remaining /= 2.0;
            }
            if (Math.Abs(remaining - 1.0) > 0.002)
                chain.Add($"atempo={remaining.ToString("F4", CultureInfo.InvariantCulture)}");
        }

        public static double EstimateSpeedFactorFromFilter(string? filter)
        {
            if (string.IsNullOrWhiteSpace(filter)) return 1.0;
            double factor = 1.0;

            foreach (Match m in AsetrateMultRegex.Matches(filter))
            {
                if (double.TryParse(m.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out double v) && v is > 0.1 and <= 10.0)
                    factor *= v;
            }

            foreach (Match m in AtempoRegex.Matches(filter))
            {
                if (double.TryParse(m.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out double v) && v is > 0.1 and <= 10.0)
                    factor *= v;
            }

            return Math.Clamp(factor, 0.25, 4.0);
        }

        public static async Task<(bool Valid, string Message)> ValidateFilterStringAsync(string filterString, CancellationToken ct = default)
        {
            string clean = SanitizeFilterString(filterString);
            if (string.IsNullOrEmpty(clean))
                return (true, "Empty filter (passes audio unchanged).");

            if (!File.Exists(AppPaths.FfmpegPath))
                return (false, "ffmpeg.exe not found in the app directory.");

            try
            {
                ProcessResult res = await ProcessRunner.RunAsync(
                    AppPaths.FfmpegPath,
                    new[]
                    {
                        "-hide_banner", "-v", "error",
                        "-f", "lavfi", "-i", "anullsrc=r=44100:cl=stereo:d=0.1",
                        "-t", "0.1",
                        "-af", clean,
                        "-f", "null", "NUL"
                    },
                    new ProcessRunOptions
                    {
                        CaptureStderr = true,
                        Timeout = TimeSpan.FromSeconds(10)
                    },
                    ct).ConfigureAwait(false);

                if (res.TimedOut)
                    return (false, "FFmpeg timed out while testing this filter.");

                if (res.ExitCode == 0)
                    return (true, "Valid FFmpeg filter.");

                string firstLine = res.Stderr
                    .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                    .FirstOrDefault()?.Trim() ?? $"FFmpeg exited with code {res.ExitCode}.";
                return (false, firstLine);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}
