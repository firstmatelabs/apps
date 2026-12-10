// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace LabMate;

sealed partial class MainForm
{

    static readonly (string Size, int Level)[] Flask2Sizes =
    [
        ("Lesser", 1), ("Medium", 4), ("Greater", 10), ("Grand", 16), ("Giant", 23), ("Colossal", 30), ("Gargantuan", 40), ("Transcendent", 50), ("Ultimate", 60),
    ];

    static readonly (string Name, int Level, string Does)[] Charm2Bases =
    [
        ("Ruby Charm", 5, "fire resistance"), ("Sapphire Charm", 5, "cold resistance"), ("Topaz Charm", 5, "lightning resistance"),
        ("Stone Charm", 8, "can't be stunned"), ("Silver Charm", 10, "slows don't slow you"), ("Thawing Charm", 12, "no freeze"),
        ("Staunching Charm", 18, "no bleeding"), ("Antidote Charm", 24, "no poison"), ("Dousing Charm", 32, "no ignite"),
        ("Grounding Charm", 32, "no shock"), ("Amethyst Charm", 40, "chaos resistance"), ("Cleansing Charm", 40, "no curses"),
        ("Golden Charm", 50, "more item rarity"),
    ];

    static readonly (string Word, string Kind)[] WeaponKinds =
    [
        ("Crossbow", "crossbow"), ("Bow", "bow"), ("Quarterstaff", "quarterstaff"), ("Quarterstaves", "quarterstaff"), ("Spear", "spear"),
        ("Wand", "wand"), ("Staff", "staff"), ("Staves", "staff"), ("Sceptre", "sceptre"), ("Mace", "mace"), ("Maul", "mace"), ("Hammer", "mace"),
        ("Club", "mace"), ("Sword", "sword"), ("Axe", "axe"), ("Dagger", "dagger"), ("Claw", "claw"), ("Flail", "flail"), ("Talisman", "talisman"),
    ];

    static readonly Regex GearDamageLine = new(@"^(Physical|Fire|Cold|Lightning|Elemental|Chaos) Damage:\s*(.+)$", RegexOptions.Compiled | RegexOptions.Multiline);
    static readonly Regex GearRange = new(@"(\d+(?:\.\d+)?)\s*-\s*(\d+(?:\.\d+)?)", RegexOptions.Compiled);

    sealed record GearWeapon(string Name, string Kind, int Level, double Physical, double Total);

    bool levelTipsOn = true, levelTipsLoaded;
    readonly Dictionary<string, GearWeapon> gearWeapon = [];
    readonly Dictionary<string, int> gearFlask = [];
    string gearLastText = "";
    DateTime gearLastAt;

    string LevelTipsFile => Path.Combine(root, "levelling.json");

    void LevelTipsLoad()
    {
        if (levelTipsLoaded)
        {
            return;
        }
        levelTipsLoaded = true;
        try
        {
            if (!File.Exists(LevelTipsFile))
            {
                return;
            }
            var r = JsonNode.Parse(File.ReadAllText(LevelTipsFile));
            levelTipsOn = r?["on"]?.GetValue<bool>() ?? true;
            foreach (var game in new[] { "poe1", "poe2" })
            {
                if (r?["weapon"]?[game] is JsonObject w)
                {
                    gearWeapon[game] = new GearWeapon(w["name"]?.GetValue<string>() ?? "", w["kind"]?.GetValue<string>() ?? "", w["level"]?.GetValue<int>() ?? 0,
                        w["physical"]?.GetValue<double>() ?? 0, w["total"]?.GetValue<double>() ?? 0);
                }
                if (r?["flask"]?[game]?.GetValue<int>() is { } f)
                {
                    gearFlask[game] = f;
                }
            }
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException or InvalidOperationException or FormatException)
        {
        }
    }

    void LevelTipsSave()
    {
        try
        {
            var weapons = new JsonObject();
            foreach (var (game, w) in gearWeapon)
            {
                weapons[game] = new JsonObject { ["name"] = w.Name, ["kind"] = w.Kind, ["level"] = w.Level, ["physical"] = w.Physical, ["total"] = w.Total };
            }
            var flasks = new JsonObject();
            foreach (var (game, f) in gearFlask)
            {
                flasks[game] = f;
            }
            File.WriteAllText(LevelTipsFile, new JsonObject { ["on"] = levelTipsOn, ["weapon"] = weapons, ["flask"] = flasks }.ToJsonString());
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            log.Write("Levelling tips: could not be saved (" + e.Message + ")");
        }
    }

    bool LevelTipsMessage(string type, JsonElement message)
    {
        if (type != "fmlevelling")
        {
            return false;
        }
        LevelTipsLoad();
        if (message.TryGetProperty("on", out var on) && on.ValueKind is JsonValueKind.True or JsonValueKind.False)
        {
            levelTipsOn = on.ValueKind == JsonValueKind.True;
            log.Write(levelTipsOn ? "Levelling tips: on" : "Levelling tips: off");
            LevelTipsSave();
        }
        LevelTipsPost();
        return true;
    }

    void LevelTipsPost()
    {
        Post(new
        {
            type = "fmlevelling",
            on = levelTipsOn,
            weapon = gearWeapon.ToDictionary(x => x.Key, x => new { name = x.Value.Name, level = x.Value.Level }),
            flask = gearFlask.ToDictionary(x => x.Key, x => new { level = x.Value }),
        });
    }

        int GearPlayerLevel(string game) => game == "poe2" ? (char2Name is not null ? char2Level : 0) : CharCurrent?.Level ?? 0;

    static int GearNeeds(string text)
    {

        var m = Regex.Match(text, @"(?m)^Requires:.*?Level (\d+)");
        if (!m.Success)
        {
            m = Regex.Match(text, @"(?m)^Level: (\d+)");
        }
        return m.Success ? int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture) : 1;
    }

    static string? GearKind(string words)
    {
        foreach (var (word, kind) in WeaponKinds)
        {
            if (words.Contains(word, StringComparison.OrdinalIgnoreCase))
            {
                return kind;
            }
        }
        return null;
    }

        static (double Physical, double Total)? GearDps(string text)
    {
        var aps = Regex.Match(text, @"(?m)^Attacks per Second:\s*(\d+(?:\.\d+)?)");
        if (!aps.Success)
        {
            return null;
        }
        var speed = double.Parse(aps.Groups[1].Value, CultureInfo.InvariantCulture);
        double phys = 0, all = 0;
        foreach (Match line in GearDamageLine.Matches(text))
        {
            double sum = 0;
            foreach (Match r in GearRange.Matches(line.Groups[2].Value))
            {
                sum += (double.Parse(r.Groups[1].Value, CultureInfo.InvariantCulture) + double.Parse(r.Groups[2].Value, CultureInfo.InvariantCulture)) / 2;
            }
            all += sum * speed;
            if (line.Groups[1].Value == "Physical")
            {
                phys += sum * speed;
            }
        }
        return all > 0 ? (phys, all) : null;
    }

        string? BuildWeaponKind(string game)
    {
        try
        {
            var path = BuildFile(game);
            if (!File.Exists(path) || PobXml(File.ReadAllText(path)) is not { } xml)
            {
                return null;
            }
            var items = BuildXmlRoot(xml)?.Element("Items");
            var slot = items?.Descendants("Slot").FirstOrDefault(s => (string?)s.Attribute("name") == "Weapon 1" && (string?)s.Attribute("itemId") is { Length: > 0 } id && id != "0");
            var item = slot is null ? null : items!.Elements("Item").FirstOrDefault(i => (string?)i.Attribute("id") == (string?)slot.Attribute("itemId"));
            if (item is null)
            {
                return null;
            }

            var head = string.Join(" ", item.Value.Replace("\r", "").Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Take(3));
            return GearKind(head);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or System.Xml.XmlException)
        {
            return null;
        }
    }

    static string Percent(double now, double was)
    {
        var p = (int)Math.Round((now / was - 1) * 20) * 5;
        return p > 0 ? "+" + p + "%" : p + "%";
    }

        List<(string Text, Color Color)> LevelTipLines(string text, bool alone)
    {
        LevelTipsLoad();
        var lines = new List<(string, Color)>();
        if (!levelTipsOn)
        {
            return lines;
        }
        var game = zoneGame == "poe2" ? "poe2" : "poe1";
        var cls = Regex.Match(text, @"^Item Class:\s*(.+)$", RegexOptions.Multiline) is { Success: true } c ? c.Groups[1].Value.Trim() : "";
        var head = text.Replace("\r", "").Split("--------")[0].Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(l => !l.Contains(": ", StringComparison.Ordinal)).ToList();
        var name = head.FirstOrDefault() ?? "";
        var level = GearPlayerLevel(game);
        var needs = GearNeeds(text);
        var grey = FmLook.Second;
        if (alone)
        {
            lines.Add((name, FmLook.Head));
        }
        if (game == "poe2" && cls.Contains("Flask", StringComparison.OrdinalIgnoreCase))
        {
            var kind = cls.Contains("Mana", StringComparison.OrdinalIgnoreCase) ? "Mana" : "Life";
            var all = string.Join(" ", head);
            var at = Array.FindLastIndex(Flask2Sizes, s => all.Contains(s.Size + " " + kind + " Flask", StringComparison.OrdinalIgnoreCase));
            if (at < 0)
            {
                return alone ? [] : lines;
            }
            if (kind == "Life")
            {
                gearFlask[game] = Flask2Sizes[at].Level;
                LevelTipsSave();
                LevelTipsPost();
            }
            if (level <= 0)
            {
                lines.Add(($"{Flask2Sizes[at].Size} {kind} Flask, size {at + 1} of {Flask2Sizes.Length}", grey));
                return lines;
            }
            var best = Array.FindLastIndex(Flask2Sizes, s => s.Level <= level);
            lines.Add(best <= at ? ($"✓ The biggest {kind.ToLowerInvariant()} flask for your level {level}", FmLook.Green)
                : ($"{best - at} size{(best - at == 1 ? "" : "s")} behind: a {Flask2Sizes[best].Size} {kind} Flask works at your level {level}", best - at >= 2 ? FmLook.Amber : FmLook.Main));
            if (best + 1 < Flask2Sizes.Length)
            {
                lines.Add(($"Next size: {Flask2Sizes[best + 1].Size} at level {Flask2Sizes[best + 1].Level}", grey));
            }
            return lines;
        }
        if (game == "poe2" && cls.Contains("Charm", StringComparison.OrdinalIgnoreCase))
        {
            var all = string.Join(" ", head);
            var charm = Charm2Bases.FirstOrDefault(b => all.Contains(b.Name, StringComparison.OrdinalIgnoreCase));
            if (charm.Name is null)
            {
                return alone ? [] : lines;
            }
            lines.Add(($"{charm.Name}: {charm.Does}", FmLook.Main));
            if (level > 0 && Charm2Bases.FirstOrDefault(b => b.Level > level) is { Name: not null } next)
            {
                lines.Add(($"Next new charm: {next.Name} ({next.Does}) at level {next.Level}", grey));
            }
            return lines;
        }
        if (GearDps(text) is not { } dps)
        {
            return alone ? [] : lines;
        }
        var kindNow = GearKind(cls) ?? GearKind(string.Join(" ", head)) ?? "";
        var weapon = new GearWeapon(name, kindNow, needs, Math.Round(dps.Physical, 1), Math.Round(dps.Total, 1));

        var twice = text == gearLastText && (DateTime.UtcNow - gearLastAt).TotalSeconds < 10;
        gearLastText = text;
        gearLastAt = DateTime.UtcNow;
        if (twice || !gearWeapon.TryGetValue(game, out var mine))
        {
            gearWeapon[game] = weapon;
            LevelTipsSave();
            LevelTipsPost();
            lines.Add(("Saved as your weapon, to compare others with", FmLook.Green));
            return lines;
        }
        if (mine.Total > 0)
        {
            var diff = dps.Total / mine.Total;
            lines.Add(Math.Abs(diff - 1) < 0.05 ? ("About the same damage per second as your weapon", FmLook.Main)
                : ($"About {Percent(dps.Total, mine.Total)} damage per second against your weapon", diff > 1 ? FmLook.Green : FmLook.Amber));
            if (mine.Physical > 0 && dps.Physical > 0 && Math.Abs(dps.Physical / mine.Physical - diff) > 0.1)
            {
                lines.Add(($"Physical only: about {Percent(dps.Physical, mine.Physical)}", grey));
            }
        }
        if (BuildWeaponKind(game) is { } wants && kindNow.Length > 0)
        {
            lines.Add(wants == kindNow ? ($"✓ A {kindNow}, the kind your build uses", FmLook.Green) : ($"Your build uses a {wants}, this is a {kindNow}", FmLook.Amber));
        }
        lines.Add(("Copy it twice to save it as your weapon", grey));
        return lines;
    }
}
