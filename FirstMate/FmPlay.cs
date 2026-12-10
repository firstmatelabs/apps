// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace LabMate;

sealed partial class MainForm
{
    const int PlayMost = 60_000;
    const int PlayFiles = 200;
    readonly List<string> playNow = [];
    readonly Dictionary<string, int> playCounts = [];
    readonly Dictionary<string, DateTime> playStepAt = [];
    int playSize;
    bool playSending, playBegan;
    string playStep = "";
    DateTime playFlushed;
    System.Windows.Forms.Timer? playTimer;

    string PlayDir => Path.Combine(root, "play-send");

        void PlaySwitch()
    {
        if (!fm.Play)
        {
            playNow.Clear();
            playCounts.Clear();
            playPath.Clear();
            playSize = 0;
            playBegan = false;
            return;
        }
        if (playBegan)
        {
            return;
        }
        playBegan = true;
        if (playTimer is null)
        {

            fm.PlayFrom ??= DateTime.UtcNow;
            playTimer = new System.Windows.Forms.Timer { Interval = 5 * 60000 };
            playTimer.Tick += (_, _) =>
            {
                if ((DateTime.UtcNow - fm.PlayFrom.Value).TotalDays < 3 || (DateTime.UtcNow - playFlushed).TotalMinutes >= 29)
                {
                    PlayFlush();
                }
            };
            playTimer.Start();
            FormClosed += (_, _) =>
            {
                playTimer.Dispose();
                PlayKeep();
            };
        }
        var was = fm.PlayVersion ?? "";
        var lang = "";
        try
        {
            lang = File.Exists(AsideConfigFile) && File.ReadLines(AsideConfigFile).FirstOrDefault(l => l.StartsWith("language=", StringComparison.OrdinalIgnoreCase)) is { } l2 ? l2[9..].Trim() : "";
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
        }
        PlayNote("start", new { was, lang, screen = AsideGameRect(out var g) ? g.Width + "x" + g.Height : "" });
        if (was != Version)
        {
            fm.PlayVersion = Version;
            FmSave();
        }
        log.Write("Play data: on for this account");
        PlayFlush();
    }

    void PlayNote(string kind, object fields)
    {
        if (!fm.Play)
        {
            return;
        }
        var o = JsonSerializer.SerializeToNode(fields)!.AsObject();
        o["k"] = kind;
        o["t"] = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        var line = o.ToJsonString();
        playNow.Add(line);
        playSize += line.Length + 1;
        if (playSize > PlayMost / 2 || playNow.Count >= 300)
        {
            PlayFlush();
        }
    }

        void PlayCount(string what)
    {
        if (fm.Play && (playCounts.Count < 40 || playCounts.ContainsKey(what)))
        {
            playCounts[what] = playCounts.GetValueOrDefault(what) + 1;
        }
    }

        static string PlayArrowWhy(string why) =>
        why.Contains(" is talking", StringComparison.Ordinal) ? "talk"
        : why.StartsWith("a click", StringComparison.Ordinal) ? "click"
        : why.StartsWith("a window key", StringComparison.Ordinal) ? "window key"
        : why.StartsWith("a window", StringComparison.Ordinal) ? "window"
        : why.StartsWith("not sure the screen", StringComparison.Ordinal) ? "screen not sure"
        : why.StartsWith("not sure", StringComparison.Ordinal) ? "place not sure"
        : why is "switched off" or "there" or "off the line" or "no place yet" ? why
        : why == "the game isn't in front" ? "game not in front"
        : "other";

        void PlayGuide(JsonElement line)
    {
        if (!fm.Play)
        {
            return;
        }
        string S(string n) => line.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";
        double? N(string n) => line.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetDouble() : null;
        var id = S("id");
        int? Sat() => playStepAt.TryGetValue(id, out var at) ? (int)(DateTime.UtcNow - at).TotalSeconds : null;
        switch (S("ev"))
        {
            case "step":
                playStep = id;
                if (id.Length > 0)
                {
                    playStepAt[id] = DateTime.UtcNow;
                    PlayNote("step", new { id });
                }
                break;
            case "tick":
                PlayFirst("tick");
                PlayNote("tick", new { id, how = S("how"), sat = Sat(), x = PlaySpot?.X, y = PlaySpot?.Y });
                break;
            case "untick":
                PlayNote("untick", new { id });
                break;
            case "click":
                PlayNote("click", new { what = S("what"), id });
                break;
            case "log" when S("kind") == "death":
                PlayNote("death", new { g = 2, area = here2Area ?? S("zone"), id = playStep, lvl = char2Level, cls = char2Class, x = PlaySpot?.X, y = PlaySpot?.Y });
                break;
            case "log" when S("kind") == "level":
                PlayNote("level", new { g = 2, n = N("n"), cls = char2Class, area = here2Area ?? "" });
                break;
            case "log" when S("kind") == "load":
                PlayNote("load", new { s = N("seconds") });
                break;
            case "log" when S("kind") == "unpassive":
                PlayNote("unpassive", new { id });
                break;
            case "log" when S("kind") == "points":
                PlayNote("points", new { n = N("n"), area = here2Area ?? "" });
                break;
            case "log" when S("kind") == "afk":
                PlayNote("afk", new { on = line.TryGetProperty("on", out var afk) && afk.ValueKind == JsonValueKind.True ? 1 : 0 });
                break;
        }
    }

        void PlayKeep()
    {
        PlayPathOut();
        if (playCounts.Count > 0)
        {
            var n = new JsonObject();
            foreach (var c in playCounts)
            {
                n[c.Key] = c.Value;
            }
            playNow.Add(new JsonObject { ["k"] = "health", ["t"] = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), ["n"] = n }.ToJsonString());
            playCounts.Clear();
        }
        if (playNow.Count == 0)
        {
            return;
        }
        try
        {
            Directory.CreateDirectory(PlayDir);
            var name = DateTime.UtcNow.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture) + "-" + Guid.NewGuid().ToString("N")[..16];
            File.WriteAllText(Path.Combine(PlayDir, name + ".json"), "{\"version\":\"" + Version + "\",\"events\":[" + string.Join(",", playNow) + "]}");
            foreach (var f in new DirectoryInfo(PlayDir).GetFiles("*.json").OrderByDescending(f => f.Name, StringComparer.Ordinal).Skip(PlayFiles))
            {
                f.Delete();
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            log.Write("Play data: not kept, " + e.Message);
        }
        playNow.Clear();
        playSize = 0;
    }

    void PlayFlush()
    {
        playFlushed = DateTime.UtcNow;
        PlayKeep();
        _ = PlaySend();
    }

    async Task PlaySend()
    {
        if (playSending || !fm.Play || FmToken is null)
        {
            return;
        }
        playSending = true;
        int sent = 0, events = 0;
        try
        {
            foreach (var f in Directory.Exists(PlayDir) ? new DirectoryInfo(PlayDir).GetFiles("*.json").OrderBy(f => f.Name, StringComparer.Ordinal).Take(20).ToArray() : [])
            {
                if (!fm.Play)
                {
                    break;
                }
                JsonElement batch;
                try
                {
                    batch = JsonSerializer.Deserialize<JsonElement>(File.ReadAllText(f.FullName));
                    _ = batch.GetProperty("events").GetArrayLength();
                }
                catch (Exception e) when (e is JsonException or KeyNotFoundException or InvalidOperationException)
                {
                    f.Delete();
                    continue;
                }
                var answer = await FmPost("fm/play", new { install = InstallId(), version = batch.GetProperty("version").GetString(), id = Path.GetFileNameWithoutExtension(f.Name), events = batch.GetProperty("events") });
                if (answer?.StartsWith("{\"ok\":true", StringComparison.Ordinal) == true || answer?.Contains("\"bad\":true", StringComparison.Ordinal) == true)
                {
                    f.Delete();
                    sent++;
                    events += batch.GetProperty("events").GetArrayLength();
                    continue;
                }
                log.Write("Play data: not sent, " + (answer is null ? "no answer" : answer[..Math.Min(120, answer.Length)]));
                break;
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException or KeyNotFoundException or InvalidOperationException)
        {
            log.Write("Play data: not sent, " + e.Message);
        }
        if (sent > 0)
        {
            log.Write($"Play data: {events} events sent");
        }
        playSending = false;
    }
}
