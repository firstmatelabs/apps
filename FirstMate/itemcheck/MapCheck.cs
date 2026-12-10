// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Globalization;
using System.Text.RegularExpressions;

namespace FirstMate.Core;

public static class ModRating
{
    public const string Danger = "danger";
    public const string Warning = "warning";
    public const string Good = "good";

        public const string Fine = "fine";

        public const string None = "";

    public static bool IsValid(string? r) => r is Danger or Warning or Good or Fine or None;
}

public interface IMapRatings
{
        string RatingOf(string key);

        void NoteSeen(string key, string text);
}

public static class MapModKey
{
    private static readonly Regex Number = new(@"[+-]?\d+(?:\.\d+)?", RegexOptions.Compiled);
    private static readonly Regex Tag = new(@"\s*\((?:implicit|enchant|crafted|fractured|augmented|unscalable value)\)\s*$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public static string Of(string text)
    {
        var t = Tag.Replace(text.Trim(), "");
        t = Number.Replace(t, "#").ToLowerInvariant().Replace('’', '\'');
        t = Regex.Replace(t, @"#\s*to\s*#", "#");
        return Regex.Replace(t, @"\s+", " ").Trim();
    }
}

public static class MapModDefaults
{
        public static readonly IReadOnlyList<(string Text, string Rating)> All = new (string, string)[]
    {
        ("Monsters reflect #% of Physical Damage", ModRating.Danger),
        ("Monsters reflect #% of Elemental Damage", ModRating.Danger),
        ("Players cannot Regenerate Life, Mana or Energy Shield", ModRating.Danger),
        ("Players have #% less Recovery Rate of Life and Energy Shield", ModRating.Danger),
        ("Players have -#% to all maximum Resistances", ModRating.Warning),
        ("maximum Player Resistances", ModRating.Warning),
        ("Players are Cursed with", ModRating.Warning),
        ("Players have #% less Area of Effect", ModRating.Warning),
        ("Monsters cannot be Stunned", ModRating.Warning),
        ("Monsters' Action Speed cannot be modified to below base value", ModRating.Warning),
        ("Monsters fire # additional Projectiles", ModRating.Warning),
        ("Monsters' skills Chain # additional times", ModRating.Warning),
        ("Monsters have #% chance to Avoid Elemental Ailments", ModRating.Warning),
        ("Monsters have +#% chance to Suppress Spell Damage", ModRating.Warning),
        ("Monsters have #% increased Critical Strike Chance", ModRating.Warning),
        ("to Monster Critical Strike Multiplier", ModRating.Warning),
        ("Monsters have #% increased Area of Effect", ModRating.Warning),
        ("Monsters Penetrate #% Elemental Resistances", ModRating.Warning),
        ("Monsters deal #% extra Physical Damage as", ModRating.Warning),
        ("Monsters deal #% extra Damage as", ModRating.Warning),
        ("Monsters are Hexproof", ModRating.Warning),
        ("Unique Boss deals #% increased Damage", ModRating.Warning),
        ("Unique Boss has #% increased Attack and Cast Speed", ModRating.Warning),
        ("Area has patches of Burning Ground", ModRating.Warning),
        ("Area has patches of Chilled Ground", ModRating.Warning),
        ("Area has patches of Shocked Ground", ModRating.Warning),
        ("Area contains two Unique Bosses", ModRating.Good),
        ("additional Magic Monster Packs", ModRating.Good),
        ("additional Rare Monsters", ModRating.Good),
        ("increased number of Rare Monsters", ModRating.Good),
        ("increased number of Magic Monsters", ModRating.Good),
    };

        public static readonly IReadOnlyList<(string Text, string Rating)> Waystone = new (string, string)[]
    {
        ("Players have #% less Recovery Rate of Life and Energy Shield", ModRating.Danger),
        ("-#% maximum Player Resistances", ModRating.Warning),
        ("Players are periodically Cursed with", ModRating.Warning),
        ("Players gain #% reduced Flask Charges", ModRating.Warning),
        ("Players have #% less Cooldown Recovery Rate", ModRating.Warning),
        ("Monster Damage Penetrates #% Elemental Resistances", ModRating.Warning),
        ("Monsters deal #% of Damage as Extra", ModRating.Warning),
        ("Monsters have #% increased Critical Hit Chance", ModRating.Warning),
        ("Monsters have +#% Critical Damage Bonus", ModRating.Warning),
        ("Monsters have #% increased Attack, Cast and Movement Speed", ModRating.Warning),
        ("Monsters fire # additional Projectiles", ModRating.Warning),
        ("Monsters have #% increased Area of Effect", ModRating.Warning),
        ("Monsters Break Armour equal to", ModRating.Warning),
        ("#% increased Monster Damage", ModRating.Warning),
        ("Monsters take #% reduced Extra Damage from Critical Hits", ModRating.Warning),
        ("#% less effect of Curses on Monsters", ModRating.Warning),
        ("Area has patches of Ignited Ground", ModRating.Warning),
        ("Area has patches of Chilled Ground", ModRating.Warning),
        ("Area has patches of Shocked Ground", ModRating.Warning),
        ("#% more Rarity of Items found in this Area", ModRating.Good),
        ("Waystones found in Area", ModRating.Good),
        ("#% more Pack size", ModRating.Good),
        ("#% more Magic and Rare Monsters", ModRating.Good),
        ("#% increased Rare Monsters", ModRating.Good),
    };

    private static readonly IReadOnlyList<(string Key, string Rating)> Keys = All.Select(a => (MapModKey.Of(a.Text), a.Rating)).ToList();
    private static readonly IReadOnlyList<(string Key, string Rating)> WaystoneKeys = Waystone.Select(a => (MapModKey.Of(a.Text), a.Rating)).ToList();

        public static string RatingOf(string key) => RatingIn(Keys, key);

        public static string WaystoneRatingOf(string key) => RatingIn(WaystoneKeys, key);

    private static string RatingIn(IReadOnlyList<(string Key, string Rating)> keys, string key)
    {
        var found = keys.Where(k => key.Contains(k.Key, StringComparison.Ordinal)).Select(k => k.Rating).ToList();
        return found.Contains(ModRating.Danger) ? ModRating.Danger : found.Contains(ModRating.Warning) ? ModRating.Warning : found.Contains(ModRating.Good) ? ModRating.Good : ModRating.None;
    }
}

public sealed record ParsedMap(
    string Kind, string ItemClass, string Rarity, string Name, string BaseType, int Tier, int ItemLevel, bool Corrupted, bool Identified,
    int Quantity, int Rarity_, int PackSize, int MoreMaps, int MoreCurrency, int MoreScarabs, int Quality, IReadOnlyList<string> Mods);

public static class MapItemParser
{
    private static readonly Dictionary<string, string> Kinds = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Maps"] = "map", ["Map"] = "map", ["Contracts"] = "contract", ["Blueprints"] = "blueprint", ["Expedition Logbooks"] = "logbook", ["Logbooks"] = "logbook",
        ["Waystones"] = "waystone", ["Waystone"] = "waystone",
    };

    private static readonly string[] NotMods =
    {
        "Map Tier", "Waystone Tier", "Waystone Drop Chance", "Revives Available", "Monster Effectiveness", "Item Quantity", "Atlas Drops", "Item Tier", "Item Rarity", "Monster Pack Size", "More Maps", "More Currency", "More Scarabs", "More Divination", "Quality", "Item Level", "Atlas Region", "Area Level",
        "Requirements", "Requires", "Sockets", "Limit", "Rarity", "Item Class", "Travel to", "Can be used", "Place into", "Right click", "Obtained", "Note", "Corrupted", "Unidentified",
        "Mirrored", "Split", "Objective", "Wings", "Heist", "Contract", "Blueprint", "Reveals", "Grants", "Use ",
    };

        public static ParsedMap? Parse(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;
        var sections = Regex.Split(text.Replace("\r", ""), @"\n-{4,}\n").Select(s => s.Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0).ToList()).Where(s => s.Count > 0).ToList();
        if (sections.Count == 0) return null;
        var head = sections[0];
        string? Value(IEnumerable<string> lines, string key) => lines.FirstOrDefault(l => l.StartsWith(key + ":", StringComparison.OrdinalIgnoreCase)) is { } l ? l[(key.Length + 1)..].Trim() : null;
        var itemClass = Value(head, "Item Class");
        var rarity = Value(head, "Rarity");
        if (itemClass is null || rarity is null || !Kinds.TryGetValue(itemClass.Trim(), out var kind)) return null;
        var names = head.Where(l => !ItemTextParser.NameValueLine.IsMatch(l)).ToList();
        var name = names.Count > 0 ? names[0] : "";
        var baseType = names.Count > 1 ? names[1] : name;

        var all = sections.SelectMany(s => s).ToList();
        int Number(string key) => Value(all, key) is { } v && Regex.Match(v, @"[+-]?\d+") is { Success: true } m ? int.Parse(m.Value, CultureInfo.InvariantCulture) : 0;

        var mods = new List<string>();
        foreach (var section in sections.Skip(1))
        {
            if (section.Any(l => l.StartsWith("Map Tier", StringComparison.OrdinalIgnoreCase) || l.StartsWith("Waystone Tier", StringComparison.OrdinalIgnoreCase) || l.StartsWith("Item Level", StringComparison.OrdinalIgnoreCase) || l.StartsWith("Requirements", StringComparison.OrdinalIgnoreCase)
                || l.StartsWith("Travel to", StringComparison.OrdinalIgnoreCase) || l.StartsWith("Can be used", StringComparison.OrdinalIgnoreCase) || l.StartsWith("Place into", StringComparison.OrdinalIgnoreCase))) continue;
            foreach (var line in section)
            {
                if (line.StartsWith('{') && line.EndsWith('}')) continue;
                if (NotMods.Any(p => line.StartsWith(p, StringComparison.OrdinalIgnoreCase)) || Regex.IsMatch(line, @"^[A-Za-z' ]{3,24}: ")) continue;
                mods.Add(line);
            }
        }
        return new ParsedMap(kind, itemClass.Trim(), rarity.Trim(), name, baseType, Number("Map Tier") is var tier and not 0 ? tier : Number("Waystone Tier"), Number("Item Level"), all.Contains("Corrupted"), !all.Contains("Unidentified"),

            Number("Item Quantity") is var q and not 0 ? q : Number("Atlas Drops"), Number("Item Rarity"), Number("Monster Pack Size"), Number("More Maps"), Number("More Currency"), Number("More Scarabs"), Number("Quality"), mods);
    }
}

public sealed class MapModLine
{
    public string Text { get; set; } = "";
    public string Key { get; set; } = "";

        public string Rating { get; set; } = "";
}

public sealed class MapCheckResult
{
        public string Kind { get; set; } = "map";
    public int Tier { get; set; }
    public int Quantity { get; set; }
    public int RarityPct { get; set; }
    public int PackSize { get; set; }
    public int MoreMaps { get; set; }
    public int MoreCurrency { get; set; }
    public int MoreScarabs { get; set; }
    public List<MapModLine> Mods { get; set; } = new();
    public int Dangers => Mods.Count(m => m.Rating == ModRating.Danger);
    public int Warnings => Mods.Count(m => m.Rating == ModRating.Warning);
    public int Goods => Mods.Count(m => m.Rating == ModRating.Good);
    public int Unrated => Mods.Count(m => m.Rating == ModRating.None);

        public string Verdict => Dangers > 0 ? "danger" : Warnings > 0 ? "warning" : Mods.Count == 0 ? "empty" : Unrated == Mods.Count ? "unknown" : "good";

        public string Summary
    {
        get
        {
            var parts = new List<string>();
            if (Dangers > 0) parts.Add(Dangers + (Dangers == 1 ? " dangerous mod" : " dangerous mods"));
            if (Warnings > 0) parts.Add(Warnings + " to be careful with");
            if (Goods > 0) parts.Add(Goods + " good");
            if (Unrated > 0) parts.Add(Unrated + " not rated");
            return Mods.Count == 0 ? "No mods" : parts.Count == 0 ? "Nothing to worry about" : string.Join(", ", parts);
        }
    }

    public static MapCheckResult Of(ParsedMap map, IMapRatings? ratings)
    {
        var r = new MapCheckResult { Kind = map.Kind, Tier = map.Tier, Quantity = map.Quantity, RarityPct = map.Rarity_, PackSize = map.PackSize, MoreMaps = map.MoreMaps, MoreCurrency = map.MoreCurrency, MoreScarabs = map.MoreScarabs };
        foreach (var text in map.Mods)
        {
            var key = MapModKey.Of(text);
            if (key.Length == 0) continue;
            ratings?.NoteSeen(key, text);
            r.Mods.Add(new MapModLine { Text = text, Key = key, Rating = ratings?.RatingOf(key) ?? (map.Kind == "waystone" ? MapModDefaults.WaystoneRatingOf(key) : MapModDefaults.RatingOf(key)) });
        }
        return r;
    }
}
