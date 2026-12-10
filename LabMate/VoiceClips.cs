// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Media;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace LabMate;

sealed partial class MainForm
{
    const int ClipRate = 22050;
    Dictionary<string, string>? clipIndex;
    string[][] clipKeys = [];
    DateTime clipIndexTime;
    readonly HashSet<string> clipMissNoted = new(StringComparer.Ordinal);

    static string ClipWords(string text) =>
        string.Join(' ', Regex.Matches(text.ToLowerInvariant(), @"[a-z0-9']+(?:-[a-z0-9']+)*").Select(m => m.Value));

    string ClipFolder => Path.Combine(PiperFolder, "clips");

    bool LoadClips()
    {
        try
        {
            var file = Path.Combine(ClipFolder, "index.json");
            if (!File.Exists(file))
            {
                return false;
            }
            var time = File.GetLastWriteTimeUtc(file);
            if (clipIndex is null || time != clipIndexTime)
            {
                clipIndex = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(file)) ?? [];
                clipKeys = [.. clipIndex.Keys.Select(k => k.Split(' ')).OrderByDescending(k => k.Length)];
                clipIndexTime = time;
            }
            return clipIndex.Count > 0;
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
        {
            return false;
        }
    }

        List<string>? ClipsFor(string part, out bool whole)
    {
        whole = false;
        var key = ClipWords(part);
        if (key.Length == 0)
        {
            return [];
        }
        if (clipIndex!.TryGetValue(key, out var one))
        {
            whole = true;
            return [one];
        }
        var tokens = key.Split(' ');
        var found = new List<string>();
        for (var at = 0; at < tokens.Length;)
        {
            var piece = clipKeys.FirstOrDefault(k => k.Length <= tokens.Length - at && k.AsSpan().SequenceEqual(tokens.AsSpan(at, k.Length)));
            if (piece is null)
            {
                return null;
            }
            found.Add(clipIndex[string.Join(' ', piece)]);
            at += piece.Length;
        }
        return found;
    }

    void NoteMissingClip(string part)
    {
        var line = part.Trim();
        if (line.Length == 0 || !clipMissNoted.Add(ClipWords(line)))
        {
            return;
        }
        try
        {
            File.AppendAllText(Path.Combine(root, "voice-missing.txt"), line + Environment.NewLine);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
        }
    }

        bool ClipSay(string text)
    {
        if (!LoadClips())
        {
            return false;
        }
        var parts = Regex.Split(text.Replace('\r', ' ').Replace('\n', ' '), @",\s*then\s+", RegexOptions.IgnoreCase);
        var pieces = new List<(string File, int GapMs)>();
        clipIndex!.TryGetValue("then", out var thenClip);
        for (var i = 0; i < parts.Length; i++)
        {
            var clips = ClipsFor(parts[i], out var whole);
            if (clips is null)
            {
                NoteMissingClip(parts[i]);
                return false;
            }
            if (!whole)
            {
                NoteMissingClip(parts[i]);
            }
            if (i > 0 && thenClip is not null)
            {
                pieces.Add((thenClip, 220));
            }
            pieces.AddRange(clips.Select((f, j) => (f, i > 0 && j == 0 ? 90 : j == 0 ? 0 : 70)));
        }
        if (pieces.Count == 0)
        {
            return false;
        }
        var folder = ClipFolder;
        var loud = voiceVolume;
        _ = Task.Run(() =>
        {
            try
            {
                using var samples = new MemoryStream();
                foreach (var (file, gap) in pieces)
                {
                    samples.Write(new byte[ClipRate * gap / 1000 * 2]);
                    var wave = File.ReadAllBytes(Path.Combine(folder, file));
                    var at = WaveData(wave, out var length);
                    samples.Write(wave, at, Math.Min(length, wave.Length - at));
                }
                var sound = Quieter(MakeWave(samples.ToArray()), loud);
                speaking?.Stop();
                speaking?.Dispose();
                speaking = new SoundPlayer(new MemoryStream(sound));
                speaking.Play();
            }
            catch (Exception e) when (e is IOException or InvalidOperationException or UnauthorizedAccessException or ArgumentException)
            {
                log.Write("Voice: could not play the clips (" + e.Message + ")");
            }
        });
        return true;
    }

        static int WaveData(byte[] wave, out int length)
    {
        var at = 12;
        while (at + 8 <= wave.Length && !(wave[at] == 'd' && wave[at + 1] == 'a' && wave[at + 2] == 't' && wave[at + 3] == 'a'))
        {
            at += 8 + BitConverter.ToInt32(wave, at + 4);
        }
        length = at + 8 <= wave.Length ? BitConverter.ToInt32(wave, at + 4) : 0;
        return Math.Min(at + 8, wave.Length);
    }

    static byte[] MakeWave(byte[] samples)
    {
        using var file = new MemoryStream();
        using var w = new BinaryWriter(file, Encoding.ASCII);
        w.Write("RIFF"u8); w.Write(36 + samples.Length); w.Write("WAVE"u8);
        w.Write("fmt "u8); w.Write(16); w.Write((short)1); w.Write((short)1); w.Write(ClipRate); w.Write(ClipRate * 2); w.Write((short)2); w.Write((short)16);
        w.Write("data"u8); w.Write(samples.Length); w.Write(samples);
        w.Flush();
        return file.ToArray();
    }
}
