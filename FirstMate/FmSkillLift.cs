// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Text.Json;

namespace LabMate;

sealed partial class MainForm
{

    static readonly int[] GemLadder = [0, 3, 6, 10, 14, 18, 22, 26, 31, 36, 41, 46, 52, 58, 64, 66, 72, 78, 84, 90];
    readonly Dictionary<string, int> skillLift = new(StringComparer.OrdinalIgnoreCase), skillLiftShown = new(StringComparer.OrdinalIgnoreCase);
    string skillLiftWho = "";
    readonly object skillLiftLock = new();

    string SkillLiftFile => Path.Combine(Path.GetDirectoryName(settingsFile) ?? ".", "skill-lift.json");

    Dictionary<string, int> SkillLift(string who, List<(string Name, int Level)> shown)
    {
        lock (skillLiftLock)
        {
            if (who.Length == 0)
            {
                return [];
            }
            Dictionary<string, Dictionary<string, int>> Read()
            {
                try
                {
                    return File.Exists(SkillLiftFile) ? JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, int>>>(File.ReadAllText(SkillLiftFile)) ?? [] : [];
                }
                catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
                {
                    return [];
                }
            }
            if (who != skillLiftWho)
            {
                skillLiftWho = who;
                skillLift.Clear();
                skillLiftShown.Clear();
                foreach (var (n, v) in Read().GetValueOrDefault(who) ?? [])
                {
                    skillLift[n] = v;
                }
            }
            var top = char2Name == who && char2Level > 0 ? GemLadder.Count(x => x <= char2Level) : 0;
            var said = new List<string>();
            foreach (var (n, lv) in shown.Where(x => x.Level > 0))
            {
                var was = skillLift.GetValueOrDefault(n);
                var now = was;
                if (skillLiftShown.TryGetValue(n, out var before) && lv < before)
                {
                    now = Math.Max(0, was - (before - lv));
                }
                if (top > 0 && lv - top is > 0 and <= 3)
                {
                    now = Math.Max(now, lv - top);
                }
                skillLiftShown[n] = lv;
                if (now != was)
                {
                    skillLift[n] = now;
                    said.Add($"{n} shown as {lv}, {now} of it from gear");
                }
            }
            if (said.Count > 0)
            {
                log.Write("Skill levels: " + string.Join("; ", said));
                try
                {
                    var all = Read();
                    all[who] = new(skillLift);
                    File.WriteAllText(SkillLiftFile, JsonSerializer.Serialize(all));
                }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException)
                {
                }
            }
            return new(skillLift);
        }
    }
}
