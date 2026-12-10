// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace LabMate;

sealed partial class MainForm
{
    [GeneratedRegex(@"\] @From (?:<[^>]*>\s*)?(?<name>[^:\s]+): (?<text>.*)$")]
    private static partial Regex FmWhisperLine();

    const int WhisperKeep = 30;
    bool whisperOn = true, whisperLoaded;
    int whisperVolume = 60;
    string whisperSound = "chime";
    static readonly string[] WhisperSounds = ["chime", "bell", "ping", "low"];
    readonly List<(string Time, string Game, string From, string Text)> whispers = [];
    readonly Dictionary<(int, string), byte[]> whisperChimes = [];

    string WhisperFile => Path.Combine(root, "whisper-alert.json");

    void WhisperLoad()
    {
        if (whisperLoaded)
        {
            return;
        }
        whisperLoaded = true;
        try
        {
            if (File.Exists(WhisperFile))
            {
                var r = JsonDocument.Parse(File.ReadAllText(WhisperFile)).RootElement;
                whisperOn = r.TryGetProperty("on", out var on) && on.ValueKind == JsonValueKind.True;
                if (r.TryGetProperty("volume", out var v) && v.TryGetInt32(out var vol))
                {
                    whisperVolume = Math.Clamp(vol, 10, 100);
                }
                if (r.TryGetProperty("sound", out var s) && s.ValueKind == JsonValueKind.String && WhisperSounds.Contains(s.GetString()))
                {
                    whisperSound = s.GetString()!;
                }
            }
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
        {
        }
    }

    bool WhisperMessage(string type, JsonElement message)
    {
        if (type != "fmwhisper")
        {
            return false;
        }
        WhisperLoad();
        var changed = false;
        if (message.TryGetProperty("on", out var on) && on.ValueKind is JsonValueKind.True or JsonValueKind.False)
        {
            whisperOn = on.ValueKind == JsonValueKind.True;
            changed = true;
            log.Write(whisperOn ? "Whisper alert: on" : "Whisper alert: off");
        }
        if (message.TryGetProperty("volume", out var v) && v.TryGetInt32(out var vol))
        {
            whisperVolume = Math.Clamp(vol, 10, 100);
            changed = true;
        }
        if (message.TryGetProperty("sound", out var snd) && snd.ValueKind == JsonValueKind.String && WhisperSounds.Contains(snd.GetString()))
        {
            whisperSound = snd.GetString()!;
            changed = true;
        }
        if (changed)
        {
            try
            {
                File.WriteAllText(WhisperFile, JsonSerializer.Serialize(new { on = whisperOn, volume = whisperVolume, sound = whisperSound }));
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
            }
        }
        if (message.TryGetProperty("test", out var t) && t.ValueKind == JsonValueKind.True)
        {
            WhisperChime();
        }
        WhisperTell();
        return true;
    }

    void WhisperTell() => Post(new
    {
        type = "fmwhisper", on = whisperOn, volume = whisperVolume, sound = whisperSound,
        items = whispers.AsEnumerable().Reverse().Select(w => new { time = w.Time, game = w.Game, from = w.From, text = w.Text }),
    });

        void WhisperLine(string line, string game)
    {
        if (!FmUp || !line.Contains("@From ", StringComparison.Ordinal))
        {
            return;
        }
        WhisperLoad();
        if (!whisperOn || FmWhisperLine().Match(line) is not { Success: true } m || m.Groups["text"].Value.StartsWith("This player is AFK", StringComparison.Ordinal))
        {
            return;
        }
        var text = m.Groups["text"].Value;
        whispers.Add((DateTime.Now.ToString("HH:mm", System.Globalization.CultureInfo.InvariantCulture), game, m.Groups["name"].Value, text.Length > 300 ? text[..300] : text));
        if (whispers.Count > WhisperKeep)
        {
            whispers.RemoveAt(0);
        }
        WhisperChime();
        WhisperTell();
    }

        void WhisperChime()
    {
        var key = (whisperVolume, whisperSound);
        _ = Task.Run(() =>
        {
            try
            {
                byte[] wav;
                lock (whisperChimes)
                {
                    if (!whisperChimes.TryGetValue(key, out wav!))
                    {
                        whisperChimes[key] = wav = ChimeWave(key.Item1 / 100.0 * 0.35, key.Item2);
                    }
                    _ = FmPlaySound(wav, IntPtr.Zero, 0x0004);
                }
            }
            catch (Exception e) when (e is DllNotFoundException or EntryPointNotFoundException or InvalidOperationException)
            {
            }
        });
    }

        static byte[] ChimeWave(double amplitude, string sound = "chime")
    {
        const int rate = 44100;
        (double Hz, int Ms)[] notes = sound switch
        {
            "bell" => [(1046.5, 90), (1568.0, 90), (2093.0, 300)],
            "ping" => [(1760.0, 80), (0.0, 70), (1760.0, 130)],
            "low" => [(440.0, 170), (329.6, 260)],
            _ => [(880.0, 140), (1318.5, 220)],
        };
        var total = notes.Sum(n => rate * n.Ms / 1000);
        using var ms = new MemoryStream();
        using var w = new BinaryWriter(ms);
        w.Write("RIFF"u8.ToArray()); w.Write(36 + (total * 2)); w.Write("WAVEfmt "u8.ToArray());
        w.Write(16); w.Write((short)1); w.Write((short)1); w.Write(rate); w.Write(rate * 2); w.Write((short)2); w.Write((short)16);
        w.Write("data"u8.ToArray()); w.Write(total * 2);
        foreach (var (hz, len) in notes)
        {
            var n = rate * len / 1000;
            var fade = Math.Min(n / 2, rate * 12 / 1000);
            var tail = Math.Max(fade, n / 3);
            for (var i = 0; i < n; i++)
            {
                var env = i < fade ? (double)i / fade : i >= n - tail ? Math.Max(0, (double)(n - 1 - i) / tail) : 1.0;
                w.Write((short)(Math.Sin(2 * Math.PI * hz * i / rate) * env * 32767 * amplitude));
            }
        }
        return ms.ToArray();
    }

    [DllImport("winmm.dll", EntryPoint = "PlaySound")]
    [return: MarshalAs(UnmanagedType.Bool)]
    static extern bool FmPlaySound(byte[] data, IntPtr module, int flags);
}
