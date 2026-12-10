// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Text.RegularExpressions;

namespace LabMate;

sealed partial class MainForm
{
    [GeneratedRegex(@"\[INFO Client \d+\] (?<who>[A-Z][^:\]\[@#$%&]{1,60}): (?<text>\S.*)$")]
    private static partial Regex Guide2Speech();

    [GeneratedRegex(@"Successfully unallocated passive skill id: (?<id>[^,\s]+)")]
    private static partial Regex Guide2Unpassive();

    [GeneratedRegex(@"\] : You have received (?<n>\d+) Weapon Set Passive Skill Points?\.")]
    private static partial Regex Guide2WeaponSetPoints();

    [GeneratedRegex(@"\[SCENE\] Set Source \[(?<act>Act \d+)\]")]
    private static partial Regex Guide2MapOpened();

    [GeneratedRegex(@"\[LOADING SCREEN\] \((?<zone>[^)]{1,60})\) Duration = (?<s>\d+(?:\.\d+)?) seconds")]
    private static partial Regex Guide2Loaded();

    [GeneratedRegex(@"\] : (?<n>\d+) Items? identified")]
    private static partial Regex Guide2Identified();

    [GeneratedRegex(@"\] : (?<name>[^\s:]+) has received (?<what>.{3,120}?)\.?\s*$")]
    private static partial Regex Guide2Reward();

    [GeneratedRegex(@"Successfully allocated passive skill id: (?<id>[^,\s]+), name: (?<name>.{1,80}?)\s*$")]
    private static partial Regex Guide2Passive();

    [GeneratedRegex(@"\] : You have received (?<n>\d+) Passive Skill Points?\.")]
    private static partial Regex Guide2Points();

    [GeneratedRegex(@"\] : (?<name>[^\s:]+) has been slain\.")]
    private static partial Regex Guide2Slain();

    string guide2Spoke = "";
    long guide2SpokeAt;

        void Guide2Said(string[] tail)
    {
        string area = "", seed = "";
        foreach (var raw in tail)
        {
            var line = raw.TrimEnd();
            if (Fm2ZoneMade().Match(line) is { Success: true })
            {
                var a = line.IndexOf("area \"", StringComparison.Ordinal) + 6;
                area = line[a..line.IndexOf('"', a)];
                seed = line[(line.LastIndexOf(' ') + 1)..];
            }
            else if (area == "G2_3" && Guide2Speech().Match(line) is { Success: true } sp && sp.Groups["who"].Value.Trim() != char2Name)
            {
                Post(new { type = "fmsaid", area, seed, who = sp.Groups["who"].Value.Trim(), text = sp.Groups["text"].Value.Trim() });
            }
        }
    }

        void Guide2Line(string line)
    {
        PlannerLogLine(line);
        if (poe2Tail)
        {
            return;
        }
        LoadingLine(line);

        if (line.Contains("[SCENE] Set Source [Act ", StringComparison.Ordinal) && Guide2MapOpened().Match(line) is { Success: true } map)
        {
            Post(new { type = "fmlog2", kind = "map", act = map.Groups["act"].Value });
            return;
        }

        if (line.Contains("[LOADING SCREEN] (", StringComparison.Ordinal) && Guide2Loaded().Match(line) is { Success: true } load)
        {
            Post(new { type = "fmlog2", kind = "load", zone = load.Groups["zone"].Value, seconds = double.TryParse(load.Groups["s"].Value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var secs) ? Math.Round(secs, 1) : 0 });
            return;
        }
        if (line.Contains("] : AFK mode is now O", StringComparison.Ordinal))
        {
            Post(new { type = "fmlog2", kind = "afk", on = line.Contains("is now ON", StringComparison.Ordinal) });
            return;
        }
        if (line.Contains(" identified", StringComparison.Ordinal) && Guide2Identified().Match(line) is { Success: true } idn)
        {
            Post(new { type = "fmlog2", kind = "identified", n = int.Parse(idn.Groups["n"].Value, System.Globalization.CultureInfo.InvariantCulture) });
            return;
        }

        if (line.Contains(" Weapon Set Passive Skill Point", StringComparison.Ordinal) && Guide2WeaponSetPoints().Match(line) is { Success: true } ws)
        {
            Post(new { type = "fmlog2", kind = "wspoints", n = int.Parse(ws.Groups["n"].Value, System.Globalization.CultureInfo.InvariantCulture) });
            return;
        }

        if (line.Contains("You have received ", StringComparison.Ordinal) && Guide2Points().Match(line) is { Success: true } pts)
        {
            Post(new { type = "fmlog2", kind = "points", n = int.Parse(pts.Groups["n"].Value, System.Globalization.CultureInfo.InvariantCulture) });
            return;
        }
        if (line.Contains("Successfully unallocated passive skill id: ", StringComparison.Ordinal))
        {
            Post(new { type = "fmlog2", kind = "unpassive", id = Guide2Unpassive().Match(line) is { Success: true } un ? un.Groups["id"].Value : "" });
            return;
        }
        if (line.Contains(" has received ", StringComparison.Ordinal) && Guide2Reward().Match(line) is { Success: true } rw)
        {
            if (string.IsNullOrEmpty(char2Name) || rw.Groups["name"].Value == char2Name)
            {

                var what = Regex.Replace(rw.Groups["what"].Value, @"\[(?:[^\]|]*\|)?([^\]]*)\]", "$1");
                Post(new { type = "fmlog2", kind = "reward", text = what });
                PlayReward(what);
            }
            return;
        }
        if (line.Contains(" has been slain.", StringComparison.Ordinal) && Guide2Slain().Match(line) is { Success: true } dead)
        {
            if (string.IsNullOrEmpty(char2Name) || dead.Groups["name"].Value == char2Name)
            {
                Post(new { type = "fmlog2", kind = "death" });
            }
            return;
        }
        if (line.Contains("Successfully allocated passive skill id: ", StringComparison.Ordinal) && Guide2Passive().Match(line) is { Success: true } ps)
        {
            PlayNote("passive", new { id = ps.Groups["id"].Value, lvl = char2Level, cls = char2Class });
            Post(new { type = "fmlog2", kind = "passive", id = ps.Groups["id"].Value, name = ps.Groups["name"].Value });
            return;
        }
        if (Guide2Speech().Match(line) is { Success: true } sp)
        {
            var who = sp.Groups["who"].Value.Trim();
            if (who == char2Name)
            {
                return;
            }

            if (who.EndsWith(" hash", StringComparison.Ordinal) || who.StartsWith("Enumerated ", StringComparison.Ordinal) || who.StartsWith("Successfully ", StringComparison.Ordinal))
            {
                return;
            }

            var said = sp.Groups["text"].Value.Trim();
            if (said.Length > 120)
            {
                said = said[..120];
            }
            var now = Environment.TickCount64;
            var key = who + "\n" + said;
            if (key == guide2Spoke && now - guide2SpokeAt < 3000)
            {
                return;
            }
            guide2Spoke = key;
            guide2SpokeAt = now;
            Post(new { type = "fmlog2", kind = "speech", who, text = said });
            PlayTalk(who);
            ArrowTalk(who);
        }
    }
}
