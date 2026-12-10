// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace LabMate;

sealed partial class MainForm
{
    [GeneratedRegex(@"Generating level (?<lvl>\d+) area ""(?<area>[^""]+)"" with seed (?<seed>\d+)")]
    private static partial Regex HistZone();

    [GeneratedRegex(@"\] : (?<name>[^\s:]+) \((?<cls>[^)]+)\) is now level (?<lvl>\d+)")]
    private static partial Regex HistLevel();

    [GeneratedRegex(@"\] : (?<name>[^\s:]+) has received (?<what>.{3,120}?)\.?\s*$")]
    private static partial Regex HistReward();

    [GeneratedRegex(@"\] : You have received (?<n>\d+) (?<ws>Weapon Set )?Passive Skill Points?\.")]
    private static partial Regex HistPoints();

    [GeneratedRegex(@"Successfully allocated passive skill id: (?<id>[^,\s]+)")]
    private static partial Regex HistPassive();

    [GeneratedRegex(@"Successfully unallocated passive skill id: (?<id>[^,\s]+)")]
    private static partial Regex HistUnpassive();

    [GeneratedRegex(@"\] : (?<name>[^\s:]+) has been slain\.")]
    private static partial Regex HistSlain();

    [GeneratedRegex(@"\[INFO Client \d+\] (?<who>[A-Z][^:\]\[@#$%&]{1,60}): (?<text>\S.*)$")]
    private static partial Regex HistSpeech();

    bool guide2HistoryBusy;

    bool Guide2HistoryMessage(string type, JsonElement message)
    {

        if (type != "g2history" && type != "g2pts" && type != "g3proofs")
        {
            return false;
        }
        var name = message.TryGetProperty("name", out var n) && n.ValueKind == JsonValueKind.String ? n.GetString() ?? "" : "";
        NameMet(name);
        var who = new HashSet<string>(StringComparer.Ordinal);
        if (message.TryGetProperty("who", out var w) && w.ValueKind == JsonValueKind.Array)
        {
            foreach (var x in w.EnumerateArray().Take(400))
            {
                if (x.ValueKind == JsonValueKind.String && x.GetString() is { Length: > 0 and < 80 } s)
                {
                    who.Add(s);
                }
            }
        }
        var path = poe2Log ?? FindPoe2Log();
        if (name.Length is 0 or > 40 || name.StartsWith('_') || guide2HistoryBusy || path is null || !File.Exists(path))
        {
            Post(new { type, name, found = false, busy = guide2HistoryBusy, events = Array.Empty<object>() });
            return true;
        }
        guide2HistoryBusy = true;
        var thread = new Thread(() =>
        {
            List<object> events = [];
            var found = false;
            try
            {
                (events, found) = Guide2HistoryRead(path, name, who);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or OutOfMemoryException)
            {
                events = [];
            }
            try
            {
                BeginInvoke(() =>
                {
                    guide2HistoryBusy = false;
                    if (type == "g3proofs")
                    {
                        var rewards = events.Where((e) => e.GetType().GetProperty("k")?.GetValue(e) is "reward" or "points").ToList();
                        log.Write($"Guide 3 proofs: {rewards.Count} rewards in the whole log for {name}" + (found ? "" : " (character not found)"));
                        Post(new { type, name, found, events = rewards });
                        return;
                    }
                    if (type == "g2pts")
                    {

                        var keep = events.Where((e) => e.GetType().GetProperty("k")?.GetValue(e) is "level" or "points" or "passive" or "unpassive").ToList();
                        Post(new { type, name, found, events = keep });
                        return;
                    }
                    log.Write($"Guide history: {events.Count} lines from the log" + (found ? "" : " (character not found)"));
                    Post(new { type, name, found, events });
                });
            }
            catch (InvalidOperationException)
            {

            }
        })
        { IsBackground = true, Priority = ThreadPriority.BelowNormal, Name = "Guide history" };
        thread.Start();
        return true;
    }

        static (List<object> Events, bool Found) Guide2HistoryRead(string path, string name, HashSet<string> who)
    {
        const int Most = 40_000;
        var all = new List<object>();
        var found = false;
        var session = new List<object>();
        string? owner = null, guess = null;
        var nameLevel = 0;
        string? lastWho = null;
        void Close()
        {

            if (owner is null && guess is null && lastWho == name && session.Count > 0)
            {
                all.AddRange(session.Where(e => e.GetType().GetProperty("k")?.GetValue(e) is "points" or "passive" or "unpassive"));
            }
            lastWho = owner ?? guess ?? lastWho;
            if ((owner ?? guess) == name && session.Count > 0)
            {
                found = true;
                all.AddRange(session);
                if (all.Count > Most)
                {
                    all.RemoveRange(0, all.Count - Most);
                }
            }
            session = [];
            owner = null;
            guess = null;
        }
        using var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete, 1 << 16);
        using var reader = new StreamReader(file, Encoding.UTF8, true, 1 << 16);
        string? line;
        string lastSaid = "";
        while ((line = reader.ReadLine()) is not null)
        {
            if (line.Contains("***** LOG FILE OPENING *****", StringComparison.Ordinal)
                || (line.Contains("Async connecting to", StringComparison.Ordinal) && line.Contains("login.pathofexile", StringComparison.OrdinalIgnoreCase)))
            {
                Close();
                continue;
            }
            if (line.Contains("Generating level ", StringComparison.Ordinal) && HistZone().Match(line) is { Success: true } z
                && uint.TryParse(z.Groups["seed"].Value, CultureInfo.InvariantCulture, out var seed) && int.TryParse(z.Groups["lvl"].Value, CultureInfo.InvariantCulture, out var zl))
            {
                session.Add(new { k = "zone", area = z.Groups["area"].Value, seed, level = zl });
                continue;
            }
            if (!line.Contains("] ", StringComparison.Ordinal))
            {
                continue;
            }
            if (line.Contains(" is now level ", StringComparison.Ordinal) && HistLevel().Match(line) is { Success: true } lv
                && int.TryParse(lv.Groups["lvl"].Value, CultureInfo.InvariantCulture, out var level))
            {
                var by = lv.Groups["name"].Value;
                owner ??= by;
                if (by == name)
                {
                    if (level < nameLevel)
                    {

                        all.Clear();
                        var keep = session.Count > 0 && (owner ?? guess) == name ? session : [];
                        session = [.. keep];
                    }
                    nameLevel = level;
                    session.Add(new { k = "level", n = level });
                }
                continue;
            }
            if (line.Contains(" Passive Skill Point", StringComparison.Ordinal) && HistPoints().Match(line) is { Success: true } pts
                && int.TryParse(pts.Groups["n"].Value, CultureInfo.InvariantCulture, out var np))
            {
                session.Add(new { k = pts.Groups["ws"].Success ? "wspoints" : "points", n = np });
                continue;
            }
            if (line.Contains("Successfully unallocated passive skill id: ", StringComparison.Ordinal) && HistUnpassive().Match(line) is { Success: true } un)
            {
                session.Add(new { k = "unpassive", id = un.Groups["id"].Value });
                continue;
            }
            if (line.Contains("Successfully allocated passive skill id: ", StringComparison.Ordinal) && HistPassive().Match(line) is { Success: true } ps)
            {
                session.Add(new { k = "passive", id = ps.Groups["id"].Value });
                continue;
            }
            if (line.Contains(" has received ", StringComparison.Ordinal) && HistReward().Match(line) is { Success: true } rw)
            {
                guess ??= rw.Groups["name"].Value;
                if (rw.Groups["name"].Value == name)
                {
                    session.Add(new { k = "reward", text = Regex.Replace(rw.Groups["what"].Value, @"\[(?:[^\]|]*\|)?([^\]]*)\]", "$1") });
                }
                continue;
            }
            if (line.Contains(" has been slain.", StringComparison.Ordinal) && HistSlain().Match(line) is { Success: true } dead)
            {
                guess ??= dead.Groups["name"].Value;
                if (dead.Groups["name"].Value == name)
                {
                    session.Add(new { k = "death" });
                }
                continue;
            }
            if (who.Count > 0 && line.Contains("[INFO Client ", StringComparison.Ordinal) && HistSpeech().Match(line) is { Success: true } sp)
            {
                var speaker = sp.Groups["who"].Value.Trim();
                if (!who.Contains(speaker))
                {
                    continue;
                }
                var said = sp.Groups["text"].Value.Trim();
                if (said.Length > 120)
                {
                    said = said[..120];
                }
                if (speaker + "\n" + said == lastSaid)
                {
                    continue;
                }
                lastSaid = speaker + "\n" + said;
                session.Add(new { k = "speech", who = speaker, text = said });
            }
        }
        Close();
        return (all, found);
    }
}
