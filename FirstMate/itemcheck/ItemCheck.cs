// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace FirstMate.Core;

public sealed record ParsedItem(
    string ItemClass, string Rarity, string Name, string BaseType, int ItemLevel, int Quality, bool Corrupted, bool Identified, int Influences,
    double PhysMin, double PhysMax, IReadOnlyList<(double Min, double Max)> Elemental, double ChaosMin, double ChaosMax, double CritChance, double AttacksPerSecond, int StackSize = 1)
{
    public bool IsUnique => Rarity == "Unique";

        public bool IsWeapon => AttacksPerSecond > 0 && (PhysMax > 0 || Elemental.Count > 0 || ChaosMax > 0);
}

public static class ItemTextParser
{
    private static readonly string[] InfluenceLines = { "Shaper Item", "Elder Item", "Crusader Item", "Hunter Item", "Redeemer Item", "Warlord Item" };
    private static readonly Regex Range = new(@"(?<a>\d+(?:\.\d+)?)\s*-\s*(?<b>\d+(?:\.\d+)?)", RegexOptions.Compiled);

        internal static readonly Regex NameValueLine = new(@"^[A-Za-z' ]{2,30}: ", RegexOptions.Compiled);

        public static ParsedItem? Parse(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;
        var sections = Regex.Split(text.Replace("\r", ""), @"\n-{4,}\n").Select(s => s.Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0).ToList()).Where(s => s.Count > 0).ToList();
        if (sections.Count == 0) return null;
        var head = sections[0];
        string? Value(IEnumerable<string> lines, string key) => lines.FirstOrDefault(l => l.StartsWith(key + ":", StringComparison.OrdinalIgnoreCase)) is { } l ? l[(key.Length + 1)..].Trim() : null;

        var itemClass = Value(head, "Item Class");
        var rarity = Value(head, "Rarity");
        if (itemClass is null || rarity is null) return null;

        var names = head.Where(l => !NameValueLine.IsMatch(l)).ToList();
        var name = names.Count > 0 ? names[0] : "";
        var baseType = names.Count > 1 ? names[1] : names.Count == 1 ? names[0] : "";

        var all = sections.SelectMany(s => s).ToList();
        var level = int.TryParse(Value(all, "Item Level"), out var il) ? il : 0;
        var quality = 0;
        if (Value(all, "Quality") is { } q && Regex.Match(q, @"[+-]?(\d+)%") is { Success: true } qm) quality = int.Parse(qm.Groups[1].Value);
        var aps = Number(Value(all, "Attacks per Second"));
        var crit = Number(Value(all, "Critical Strike Chance"));
        var phys = RangeOf(Value(all, "Physical Damage"));
        var chaos = RangeOf(Value(all, "Chaos Damage"));
        var ele = new List<(double, double)>();
        if (Value(all, "Elemental Damage") is { } e)
            foreach (Match m in Range.Matches(e)) ele.Add((double.Parse(m.Groups["a"].Value, CultureInfo.InvariantCulture), double.Parse(m.Groups["b"].Value, CultureInfo.InvariantCulture)));

        return new ParsedItem(itemClass.Trim(), rarity.Trim(), name, baseType, level, quality, all.Contains("Corrupted"), !all.Contains("Unidentified"),
            all.Count(l => InfluenceLines.Contains(l)), phys.Min, phys.Max, ele, chaos.Min, chaos.Max, crit, aps, StackOf(Value(all, "Stack Size")));
    }

        private static int StackOf(string? text) =>
        text is not null && Regex.Match(text, @"^\s*([\d,\.]+)") is { Success: true } m && int.TryParse(m.Groups[1].Value.Replace(",", "").Replace(".", ""), out var n) && n > 0 ? n : 1;

    private static double Number(string? text) =>
        text is not null && Regex.Match(text, @"\d+(?:\.\d+)?") is { Success: true } m ? double.Parse(m.Value, CultureInfo.InvariantCulture) : 0;

    private static (double Min, double Max) RangeOf(string? text) =>
        text is not null && Range.Match(text) is { Success: true } m
            ? (double.Parse(m.Groups["a"].Value, CultureInfo.InvariantCulture), double.Parse(m.Groups["b"].Value, CultureInfo.InvariantCulture))
            : (0, 0);
}

public sealed record WeaponDamage(double Physical, double Elemental, double Chaos, double Total, double CritChance, double AttacksPerSecond)
{
    public static WeaponDamage? Of(ParsedItem item)
    {
        if (!item.IsWeapon) return null;
        var aps = item.AttacksPerSecond;
        var phys = (item.PhysMin + item.PhysMax) / 2 * aps;
        var ele = item.Elemental.Sum(r => (r.Min + r.Max) / 2) * aps;
        var chaos = (item.ChaosMin + item.ChaosMax) / 2 * aps;
        return new WeaponDamage(Math.Round(phys, 1), Math.Round(ele, 1), Math.Round(chaos, 1), Math.Round(phys + ele + chaos, 1), item.CritChance, aps);
    }
}

public static class Dust
{
        public static long ForUnique(double value, int itemLevel, int quality, int influences, int corruptionImplicits)
    {
        var low = Math.Min(Math.Max(itemLevel, 46), 68) - 46;
        var high = Math.Min(Math.Max(itemLevel, 68), 84) - 68;
        var byLevel = 50 + 2 * low + (int)Math.Floor(3.0 * low / 11) + 25 * high;
        var factors = (influences * 50 + Math.Max(0, quality) * 2 + corruptionImplicits * 50 + 100) / 100.0;
        return (long)Math.Floor(value * 5 * byLevel * factors);
    }
}

public sealed class UniqueEntry
{
    public string Name { get; set; } = "";
    public string Variant { get; set; } = "";
    public string BaseItem { get; set; } = "";
    public string Category { get; set; } = "";

        public string Tier { get; set; } = "";

        public int TierNumber { get; set; } = -1;

        public string League { get; set; } = "";

    public string Dimensions { get; set; } = "";
    public int DropLevel { get; set; }
    public string WikiUrl { get; set; } = "";
    public string DbUrl { get; set; } = "";
}

public sealed class UniqueList
{
    private static readonly JsonSerializerOptions Json = new() { WriteIndented = false, PropertyNameCaseInsensitive = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
    private readonly Dictionary<string, List<UniqueEntry>> _byName = new(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyList<UniqueEntry> All { get; private set; } = new List<UniqueEntry>();

    public int Count => All.Count;

    public static string Slug(string text) => Regex.Replace(text.ToLowerInvariant(), "[^a-z0-9]+", "-").Trim('-');

        public static string PictureName(UniqueEntry e) => Slug(e.Name + e.Variant);

    public void Set(IEnumerable<UniqueEntry> entries)
    {
        All = entries.ToList();
        _byName.Clear();
        foreach (var e in All)
        {
            if (!_byName.TryGetValue(e.Name, out var list)) _byName[e.Name] = list = new List<UniqueEntry>();
            list.Add(e);
        }
    }

        public IReadOnlyList<UniqueEntry> Find(string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) return Array.Empty<UniqueEntry>();
        foreach (var candidate in new[] { name.Trim(), Regex.Replace(name.Trim(), @"^(Foulborn|Replica)\s+", "", RegexOptions.IgnoreCase) })
            if (_byName.TryGetValue(candidate, out var list)) return list.OrderBy(e => e.TierNumber < 0 ? 99 : e.TierNumber).ToList();
        return Array.Empty<UniqueEntry>();
    }

        private static readonly Dictionary<string, string> SlotWords = new(StringComparer.OrdinalIgnoreCase)
    {
        ["chest"] = "Body Armour", ["body"] = "Body Armour", ["armour"] = "Body Armour", ["armor"] = "Body Armour", ["robe"] = "Body Armour", ["plate"] = "Body Armour", ["vest"] = "Body Armour",
        ["helm"] = "Helmet", ["helmet"] = "Helmet", ["hat"] = "Helmet", ["head"] = "Helmet", ["glove"] = "Gloves", ["gloves"] = "Gloves", ["gauntlets"] = "Gloves", ["hands"] = "Gloves",
        ["boot"] = "Boots", ["boots"] = "Boots", ["shoes"] = "Boots", ["feet"] = "Boots", ["greaves"] = "Boots", ["belt"] = "Belt", ["sash"] = "Belt", ["ring"] = "Ring", ["rings"] = "Ring",
        ["amulet"] = "Amulet", ["amulets"] = "Amulet", ["neck"] = "Amulet", ["necklace"] = "Amulet", ["talisman"] = "Amulet", ["shield"] = "Shield", ["buckler"] = "Shield", ["quiver"] = "Quiver",
        ["flask"] = "Flask", ["flasks"] = "Flask", ["jewel"] = "Jewel", ["jewels"] = "Jewel", ["map"] = "Map", ["sword"] = "Sword", ["swords"] = "Sword", ["axe"] = "Axe", ["axes"] = "Axe",
        ["bow"] = "Bow", ["bows"] = "Bow", ["mace"] = "Mace", ["maces"] = "Mace", ["staff"] = "Staff", ["staves"] = "Staff", ["sceptre"] = "Sceptre", ["scepter"] = "Sceptre", ["wand"] = "Wand",
        ["wands"] = "Wand", ["dagger"] = "Dagger", ["daggers"] = "Dagger", ["claw"] = "Claw", ["claws"] = "Claw", ["weapon"] = "*", ["weapons"] = "*", ["tincture"] = "Tincture", ["rod"] = "Fishing Rod",
    };

    private static readonly HashSet<string> WeaponCategories = new(StringComparer.OrdinalIgnoreCase) { "Sword", "Axe", "Bow", "Mace", "Staff", "Sceptre", "Wand", "Dagger", "Claw", "Weapon" };

    private static string[] Words(string? text) =>
        Regex.Replace((text ?? "").ToLowerInvariant().Replace("'", "").Replace("’", ""), "[^a-z0-9]+", " ").Split(' ', StringSplitOptions.RemoveEmptyEntries);

        private static int Distance(string a, string b, int max)
    {
        if (Math.Abs(a.Length - b.Length) > max) return max + 1;
        var prev = Enumerable.Range(0, b.Length + 1).ToArray();
        for (var i = 1; i <= a.Length; i++)
        {
            var cur = new int[b.Length + 1];
            cur[0] = i;
            var best = cur[0];
            for (var j = 1; j <= b.Length; j++)
            {
                cur[j] = Math.Min(Math.Min(cur[j - 1] + 1, prev[j] + 1), prev[j - 1] + (a[i - 1] == b[j - 1] ? 0 : 1));
                best = Math.Min(best, cur[j]);
            }
            if (best > max) return max + 1;
            prev = cur;
        }
        return prev[b.Length];
    }

        public IReadOnlyList<UniqueEntry> Search(string? query, int limit = 12, Func<UniqueEntry, string>? sourceText = null)
    {
        var tokens = Words(query);
        if (tokens.Length == 0) return Array.Empty<UniqueEntry>();
        var flatQuery = string.Concat(tokens);
        var scored = new List<(int Score, UniqueEntry Entry)>();
        foreach (var name in _byName.Keys)
        {
            var e = Find(name)[0];
            var nameWords = Words(name);
            var flatName = string.Concat(nameWords);
            var baseWords = Words(e.BaseItem);
            var category = e.Category ?? "";
            var tierWords = Words(e.Tier + " " + e.League);
            var sourceWords = sourceText is null ? Array.Empty<string>() : Words(sourceText(e));
            var total = 0;
            foreach (var t in tokens)
            {
                var best = 0;
                for (var k = 0; k < nameWords.Length; k++)
                {
                    var w = nameWords[k];
                    if (w.StartsWith(t, StringComparison.Ordinal)) best = Math.Max(best, 100 + (k == 0 ? 20 : 0));
                    else if (t.Length >= 2 && w.Contains(t, StringComparison.Ordinal)) best = Math.Max(best, 55);
                    else if (t.Length >= 5)
                    {
                        var head = w.Length > t.Length ? w[..t.Length] : w;
                        if (Distance(t, head, t.Length >= 7 ? 2 : 1) <= (t.Length >= 7 ? 2 : 1)) best = Math.Max(best, 40);
                    }
                }
                if (best < 55)
                {
                    foreach (var w in baseWords)
                        if (w.StartsWith(t, StringComparison.Ordinal)) best = Math.Max(best, 50);
                        else if (t.Length >= 3 && w.Contains(t, StringComparison.Ordinal)) best = Math.Max(best, 28);
                    if (SlotWords.TryGetValue(t, out var slot) && (slot == "*" ? WeaponCategories.Contains(category) : string.Equals(slot, category, StringComparison.OrdinalIgnoreCase))) best = Math.Max(best, 60);
                    else if (t.Length >= 3 && category.StartsWith(t, StringComparison.OrdinalIgnoreCase)) best = Math.Max(best, 45);
                    foreach (var w in tierWords)
                        if (w == t || (t.Length >= 3 && w.StartsWith(t, StringComparison.Ordinal))) best = Math.Max(best, 45);
                    foreach (var w in sourceWords)
                        if (t.Length >= 3 && w.StartsWith(t, StringComparison.Ordinal)) best = Math.Max(best, 30);
                }
                if (best == 0) { total = -1; break; }
                total += best;
            }
            if (total < 0) continue;
            if (flatName == flatQuery) total += 200;
            else if (flatName.StartsWith(flatQuery, StringComparison.Ordinal)) total += 80;
            total += e.TierNumber >= 0 ? 6 - e.TierNumber : 0;
            scored.Add((total, e));
        }
        return scored.OrderByDescending(x => x.Score).ThenBy(x => x.Entry.Name, StringComparer.OrdinalIgnoreCase).Take(limit).Select(x => x.Entry).ToList();
    }

    public string ToJson() => JsonSerializer.Serialize(All, Json);

    public static UniqueList FromJson(string json)
    {
        var list = new UniqueList();
        try { list.Set(JsonSerializer.Deserialize<List<UniqueEntry>>(json, Json) ?? new()); }
        catch (JsonException) {  }
        return list;
    }

        public int ImportCsv(string csv)
    {
        var rows = ParseCsv(csv);
        if (rows.Count < 2) return 0;
        var header = rows[0].Select(h => h.Trim().ToLowerInvariant()).ToList();
        int Col(string name) => header.IndexOf(name);
        var iName = Col("name");
        var iGroup = Col("grouping");
        if (iName < 0 || iGroup < 0) return 0;
        string Cell(List<string> row, string name) => Col(name) is var i and >= 0 && i < row.Count ? row[i].Trim() : "";
        var entries = new List<UniqueEntry>();
        foreach (var row in rows.Skip(1))
        {
            var name = Cell(row, "name");
            if (name.Length == 0) continue;
            var group = Cell(row, "grouping").Replace('_', ' ');
            entries.Add(new UniqueEntry
            {
                Name = name,
                Variant = Cell(row, "disambiguation"),
                BaseItem = Cell(row, "baseitem"),
                Category = Cell(row, "category"),
                Tier = group,
                TierNumber = Regex.Match(group, @"^T([0-5])$") is { Success: true } m ? int.Parse(m.Groups[1].Value) : -1,
                League = Cell(row, "league"),
                Dimensions = Cell(row, "dimensions"),
                DropLevel = int.TryParse(Cell(row, "minilvl"), out var lv) ? lv : 0,
                WikiUrl = Cell(row, "poewikilink"),
                DbUrl = Cell(row, "poedburl"),
            });
        }
        Set(entries);
        return entries.Count;
    }

        public static List<List<string>> ParseCsv(string text)
    {
        var rows = new List<List<string>>();
        var row = new List<string>();
        var cell = new StringBuilder();
        var quoted = false;
        text = text.TrimStart('﻿');
        for (var i = 0; i < text.Length; i++)
        {
            var c = text[i];
            if (quoted)
            {
                if (c == '"') { if (i + 1 < text.Length && text[i + 1] == '"') { cell.Append('"'); i++; } else quoted = false; }
                else cell.Append(c);
            }
            else if (c == '"') quoted = true;
            else if (c == ',') { row.Add(cell.ToString()); cell.Clear(); }
            else if (c == '\n' || c == '\r')
            {
                if (c == '\r' && i + 1 < text.Length && text[i + 1] == '\n') i++;
                row.Add(cell.ToString()); cell.Clear();
                if (row.Count > 1 || row[0].Length > 0) rows.Add(row);
                row = new List<string>();
            }
            else cell.Append(c);
        }
        if (cell.Length > 0 || row.Count > 0) { row.Add(cell.ToString()); rows.Add(row); }
        return rows;
    }
}

public sealed class ItemCheckResult
{
    public long Id { get; set; }
    public DateTime At { get; set; } = DateTime.Now;

        public int X { get; set; }
    public int Y { get; set; }

        public string Kind { get; set; } = "none";

    public string Name { get; set; } = "";
    public string BaseType { get; set; } = "";
    public string ItemClass { get; set; } = "";
    public string Rarity { get; set; } = "";
    public int ItemLevel { get; set; }
    public int Quality { get; set; }
    public bool Corrupted { get; set; }
    public int Influences { get; set; }

        public string Tier { get; set; } = "";
    public int TierNumber { get; set; } = -1;
    public string League { get; set; } = "";
    public string Variant { get; set; } = "";
    public bool InList { get; set; }

        public string Picture { get; set; } = "";

        public long? Dust { get; set; }
    public string DustNote { get; set; } = "";

    public WeaponDamage? Damage { get; set; }

        public PriceInfo? Price { get; set; }

        public int Stack { get; set; } = 1;

        public string Note { get; set; } = "";

        public bool Sample { get; set; }

        public MapCheckResult? Map { get; set; }

        public int Seconds { get; set; } = 8;
    public string Side { get; set; } = "auto";
}

public sealed class ItemChecker
{
    private readonly UniqueList _list;
    private readonly Func<IReadOnlyDictionary<string, double>?> _dustValues;
    private readonly Func<UniqueEntry, string> _picture;
    private readonly IMapRatings? _maps;
    private readonly Func<PriceBook?>? _prices;

    public ItemChecker(UniqueList list, Func<IReadOnlyDictionary<string, double>?> dustValues, Func<UniqueEntry, string> picture, IMapRatings? maps = null, Func<PriceBook?>? prices = null)
    {
        _prices = prices;
        _list = list;
        _dustValues = dustValues;
        _picture = picture;
        _maps = maps;
    }

        public ItemCheckResult Check(string? text, bool weaponsToo = true)
    {
        var r = new ItemCheckResult();
        if (MapItemParser.Parse(text) is { } map)
        {
            r.Name = map.Name; r.BaseType = map.BaseType; r.ItemClass = map.ItemClass; r.Rarity = map.Rarity; r.ItemLevel = map.ItemLevel; r.Corrupted = map.Corrupted;
            if (!map.Identified)
            {
                r.Kind = "unidentified";
                r.Name = map.BaseType.Length > 0 ? map.BaseType : map.Name;
                r.BaseType = "";
                r.Note = "Identify it to see its mods.";
                return r;
            }
            r.Kind = "map";
            r.Map = MapCheckResult.Of(map, _maps);
            return r;
        }
        var item = ItemTextParser.Parse(text);
        if (item is null) { r.Note = "That is not an item's text."; return r; }
        r.Name = item.Name; r.BaseType = item.BaseType; r.ItemClass = item.ItemClass; r.Rarity = item.Rarity;
        r.ItemLevel = item.ItemLevel; r.Quality = item.Quality; r.Corrupted = item.Corrupted; r.Influences = item.Influences;
        r.Damage = WeaponDamage.Of(item);
        r.Stack = item.StackSize;

        if (!item.IsUnique && item.Rarity is "Currency" or "Divination Card" or "Normal" && !item.IsWeapon)
        {
            var book = _prices?.Invoke();
            var stack = book?.StackPrice(item.Name, item.StackSize);
            if (stack is not null) { r.Kind = "currency"; r.Price = stack; return r; }
            if (item.Rarity != "Normal" && _prices is not null)
            {
                r.Kind = "currency";
                r.Price = new PriceInfo { Stack = item.StackSize, Note = book is null ? "Prices are still being fetched, try again in a minute." : "No price listed for this." };
                return r;
            }
        }

        if (!item.Identified && (item.IsUnique || (item.IsWeapon && weaponsToo)))
        {
            r.Kind = "unidentified";
            r.Name = item.BaseType.Length > 0 ? item.BaseType : item.Name;
            r.BaseType = "";
            r.Damage = null;
            r.Note = item.IsUnique && item.IsWeapon ? "Identify it to see its name, tier, dust and damage."
                : item.IsUnique ? "Identify it to see its name, tier and dust." : "Identify it to see its damage: it changes with what it is identified as.";
            return r;
        }

        if (item.IsUnique)
        {
            r.Kind = "unique";
            var found = _list.Find(item.Name);
            if (found.Count > 0)
            {
                var best = found[0];
                r.InList = true; r.Tier = best.Tier; r.TierNumber = best.TierNumber; r.League = best.League;
                r.Variant = found.Count > 1 ? "A version of it, " + string.Join(", ", found.Select(f => f.Variant).Where(v => v.Length > 0)) : best.Variant;
                r.Picture = _picture(best);
                if (r.BaseType.Length == 0) r.BaseType = best.BaseItem;
            }
            else r.Note = _list.Count == 0 ? "The tier list has not been imported yet." : "Not in the tier list.";
            if (_prices?.Invoke() is { } uniquePrices)
                r.Price = uniquePrices.UniquePrice(item.Name) ?? new PriceInfo { Divine = uniquePrices.Divine, Note = "No price listed for this unique." };
            else if (_prices is not null) r.Price = new PriceInfo { Note = "Prices are still being fetched, try again in a minute." };
            var values = _dustValues();
            if (values is null) r.DustNote = "No dust number for this one yet.";
            else if (values.TryGetValue(item.Name, out var value))
            {
                r.Dust = FirstMate.Core.Dust.ForUnique(value, item.ItemLevel, item.Quality, item.Influences, 0);
                r.DustNote = item.Corrupted ? "A corruption implicit adds 50% more" : "";
            }
            else r.DustNote = "Not in the game's disenchant table.";
            return r;
        }

        if (weaponsToo && r.Damage is not null) r.Kind = "weapon";
        else r.Note = "Nothing to show for this item.";
        return r;
    }
}
