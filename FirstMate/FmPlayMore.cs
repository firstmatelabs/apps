// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Text.Json;
using System.Text.RegularExpressions;

namespace LabMate;

sealed partial class MainForm
{
    readonly List<int> playPath = [];
    string playPathArea = "";
    uint playPathSeed;
    int playX, playY, playLastX, playLastY;
    DateTime playPlaceAt, playPointAt, playPathAt;
    readonly Dictionary<string, DateTime> playTalked = [];
    readonly HashSet<string> playFirsts = [];
    DateTime playBossFrom;
    string playSkillsWas = "";

        (int X, int Y)? PlaySpot => (DateTime.UtcNow - playPlaceAt).TotalSeconds < 15 && zoneEntry is { } z && z.Area == playPathArea && z.Seed == playPathSeed ? (playX, playY) : null;

        void PlayPlace(string area, uint seed, double x, double y)
    {
        if (!fm.Play)
        {
            return;
        }
        var now = DateTime.UtcNow;
        if (area != playPathArea || seed != playPathSeed)
        {
            PlayPathOut();
            (playPathArea, playPathSeed) = (area, seed);
        }
        (playX, playY, playPlaceAt) = ((int)Math.Round(x), (int)Math.Round(y), now);
        var moved = Math.Abs(playX - playLastX) + Math.Abs(playY - playLastY);
        if (playPath.Count > 0 && ((now - playPointAt).TotalSeconds < 2 || (moved < 45 && (now - playPointAt).TotalSeconds < 20)))
        {
            return;
        }
        if (playPath.Count == 0)
        {
            playPathAt = playPointAt = now;
        }
        playPath.AddRange([(int)Math.Min(3600, (now - playPointAt).TotalSeconds), playX, playY]);
        (playLastX, playLastY, playPointAt) = (playX, playY, now);
        if (playPath.Count >= 180)
        {
            PlayPathOut();
        }
    }

        void PlayPathOut()
    {
        if (playPath.Count > 0)
        {
            var p = playPath.ToArray();
            playPath.Clear();
            PlayNote("path", new { area = playPathArea, seed = playPathSeed, at = new DateTimeOffset(playPathAt).ToUnixTimeMilliseconds(), p });
        }
    }

        void PlayFirst(string what)
    {
        if (!fm.Play || fm.PlayFirsts?.Contains(what) == true || !playFirsts.Add(what))
        {
            return;
        }
        fm.PlayFirsts = [.. fm.PlayFirsts ?? [], what];
        FmSave();
        PlayNote("first", new { what });
    }

    static readonly HashSet<string> PlayPeople = ["Una", "Renly", "Finn", "Leitis", "Delwyn", "Mortimer", "Farrow", "Zarka", "Shambrin", "Risu", "Asala", "Balbala", "Servi", "Oswald", "Alva", "Doryani", "Dannig", "Tujen", "Rog", "Gwennen"];
    HashSet<string> playPeopleMore = [];

    void PlayPeopleFrom(JsonElement guide)
    {
        if (guide.ValueKind == JsonValueKind.Object && guide.TryGetProperty("people", out var p) && p.ValueKind == JsonValueKind.Array)
        {
            playPeopleMore = [.. p.EnumerateArray().Where(x => x.ValueKind == JsonValueKind.String).Select(x => x.GetString()!).Take(2000)];
        }
    }

    static readonly Regex PlayNameShape = new(@"^\p{Lu}[\p{L}'’\-]*(?:,? [\p{L}'’\-]+){0,7}$", RegexOptions.CultureInvariant);

    string? PlayGameName(string who) =>
        who.Length <= 60 && PlayNameShape.IsMatch(who) && (who.Contains(' ') || PlayPeople.Contains(who) || playPeopleMore.Contains(who)) ? who : null;

        void PlayTalk(string who)
    {
        if (!fm.Play || string.IsNullOrEmpty(here2Area) || PlayGameName(who) is not { } name)
        {
            return;
        }
        var key = here2Area + "|" + name;
        if (playTalked.TryGetValue(key, out var at) && (DateTime.UtcNow - at).TotalSeconds < 60)
        {
            return;
        }
        if (playTalked.Count > 500)
        {
            playTalked.Clear();
        }
        playTalked[key] = DateTime.UtcNow;
        var s = PlaySpot;
        PlayNote("talk", new { area = here2Area ?? "", who = name, x = s?.X, y = s?.Y });
    }

        void PlayReward(string text)
    {
        if (!fm.Play)
        {
            return;
        }
        string[] words = ["Spirit", "Passive", "Life", "Mana", "Fire Resistance", "Cold Resistance", "Lightning Resistance", "Chaos Resistance", "Strength", "Dexterity", "Intelligence", "Charm", "Flask", "Energy Shield", "Evasion", "Armour", "Movement Speed"];
        var what = words.FirstOrDefault(w => text.Contains(w, StringComparison.OrdinalIgnoreCase)) ?? "other";
        var n = Regex.Match(text, "[0-9]{1,4}");
        PlayNote("reward", new { area = here2Area ?? "", what, n = n.Success ? int.Parse(n.Value, System.Globalization.CultureInfo.InvariantCulture) : 0 });
    }

        void PlayBoss(string verdict)
    {
        if (!fm.Play || playBossFrom == default)
        {
            return;
        }
        var how = verdict.StartsWith("killed", StringComparison.Ordinal) ? "killed"
            : verdict.Contains("he died", StringComparison.Ordinal) || verdict.Contains("respawn", StringComparison.Ordinal) ? "died"
            : verdict.Contains("he left", StringComparison.Ordinal) ? "left" : "not sure";

        var name = bossName.Length is >= 4 and <= 60 && bossName.Trim().Contains(' ') && Regex.IsMatch(bossName.Trim(), @"^[A-Z][A-Z',\- ]+$") ? bossName.Trim() : "";
        var s = PlaySpot;
        PlayNote("boss", new { area = bossArea, name, s = (int)Math.Clamp((bossSeenAt - playBossFrom).TotalSeconds, 0, 7200), looks = bossLooks, hp = (int)Math.Round(Math.Clamp(bossHealth, 0, 1) * 100), how, x = s?.X, y = s?.Y });
        playBossFrom = default;
    }

        void PlaySkills(List<FmSkillList.Entry> order)
    {
        if (!fm.Play || order.Count == 0)
        {
            return;
        }
        var list = order.Take(24).Select(r => new { n = r.Name, l = r.Level, s = r.Socks.Take(6).ToArray() }).ToArray();
        var now = char2Class + JsonSerializer.Serialize(list);
        if (now != playSkillsWas)
        {
            playSkillsWas = now;
            PlayNote("skills", new { lvl = char2Level, cls = char2Class, list });
        }
    }

        void PlayLine1(string line, string? me)
    {
        if (!fm.Play || (!line.Contains(" is now level ", StringComparison.Ordinal) && !line.Contains(" has been slain", StringComparison.Ordinal)))
        {
            return;
        }
        if (CharLevelUp().Match(line) is { Success: true } u && u.Groups[1].Value == me)
        {
            PlayNote("level", new { g = 1, n = int.Parse(u.Groups[3].Value, System.Globalization.CultureInfo.InvariantCulture), cls = u.Groups[2].Value, area = hereArea ?? "" });
        }
        else if (CharSlain().Match(line) is { Success: true } s && s.Groups[1].Value == me)
        {
            PlayNote("death", new { g = 1, area = hereArea ?? "" });
        }
    }
}
