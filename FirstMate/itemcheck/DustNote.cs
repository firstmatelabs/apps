// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Globalization;
using System.Text.RegularExpressions;

namespace FirstMate.Core;

public sealed class NotedMod
{
        public string Kind { get; set; } = "Other";

        public int Tier { get; set; }

        public string Tag { get; set; } = "";

    public string Text { get; set; } = "";
}

public sealed class ParsedAdvanced
{
    public string ItemClass { get; set; } = "";
    public string Rarity { get; set; } = "";
    public string Name { get; set; } = "";
    public string BaseType { get; set; } = "";
    public int ItemLevel { get; set; }
    public int Quality { get; set; }
    public bool Corrupted { get; set; }
    public bool Mirrored { get; set; }
    public bool Fractured { get; set; }
    public bool Synthesised { get; set; }
    public int Influences { get; set; }
    public List<NotedMod> Mods { get; set; } = new();

        public bool HasTiers { get; set; }
}

public static class AdvancedItemParser
{
    private static readonly string[] InfluenceLines = { "Shaper Item", "Elder Item", "Crusader Item", "Hunter Item", "Redeemer Item", "Warlord Item" };
    private static readonly Regex Header = new(@"^\{\s*(?<head>.*?)\s*\}$", RegexOptions.Compiled);
    private static readonly Regex TierOf = new(@"\((?:Tier|Rank):\s*(?<t>\d+)\)", RegexOptions.Compiled);

        public static ParsedAdvanced? Parse(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;
        var sections = Regex.Split(text.Replace("\r", ""), @"\n-{4,}\n").Select(s => s.Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0).ToList()).Where(s => s.Count > 0).ToList();
        if (sections.Count == 0) return null;
        var head = sections[0];
        string? Value(IEnumerable<string> lines, string key) => lines.FirstOrDefault(l => l.StartsWith(key + ":", StringComparison.OrdinalIgnoreCase)) is { } l ? l[(key.Length + 1)..].Trim() : null;
        var itemClass = Value(head, "Item Class");
        var rarity = Value(head, "Rarity");
        if (itemClass is null || rarity is null) return null;
        var names = head.Where(l => !l.StartsWith("Item Class:", StringComparison.OrdinalIgnoreCase) && !l.StartsWith("Rarity:", StringComparison.OrdinalIgnoreCase)).ToList();
        var all = sections.SelectMany(s => s).ToList();
        var r = new ParsedAdvanced
        {
            ItemClass = itemClass.Trim(), Rarity = rarity.Trim(), Name = names.Count > 0 ? names[0] : "", BaseType = names.Count > 1 ? names[1] : names.Count == 1 ? names[0] : "",
            ItemLevel = int.TryParse(Value(all, "Item Level"), out var il) ? il : 0, Corrupted = all.Contains("Corrupted"), Mirrored = all.Contains("Mirrored"),
            Fractured = all.Contains("Fractured Item"), Synthesised = all.Contains("Synthesised Item"), Influences = all.Count(l => InfluenceLines.Contains(l)),
        };
        if (Value(all, "Quality") is { } q && Regex.Match(q, @"[+-]?(\d+)%") is { Success: true } qm) r.Quality = int.Parse(qm.Groups[1].Value, CultureInfo.InvariantCulture);

        NotedMod? current = null;
        foreach (var line in all)
        {
            if (Header.Match(line) is { Success: true } m && m.Groups["head"].Value is var h && h.Contains("Modifier", StringComparison.OrdinalIgnoreCase))
            {
                r.HasTiers = true;
                current = new NotedMod
                {
                    Kind = h.Contains("Prefix", StringComparison.OrdinalIgnoreCase) ? "Prefix" : h.Contains("Suffix", StringComparison.OrdinalIgnoreCase) ? "Suffix" : h.Contains("Implicit", StringComparison.OrdinalIgnoreCase) ? "Implicit"
                        : h.Contains("Unique", StringComparison.OrdinalIgnoreCase) ? "Unique" : "Other",
                    Tier = TierOf.Match(h) is { Success: true } t ? int.Parse(t.Groups["t"].Value, CultureInfo.InvariantCulture) : 0,
                    Tag = h.Contains("Fractured", StringComparison.OrdinalIgnoreCase) ? "fractured" : h.Contains("Master Crafted", StringComparison.OrdinalIgnoreCase) || h.Contains("Crafted", StringComparison.OrdinalIgnoreCase) ? "crafted"
                        : h.Contains("Corruption", StringComparison.OrdinalIgnoreCase) ? "corruption" : "",
                };
                r.Mods.Add(current);
                continue;
            }
            if (current is not null && line.Length > 0 && !line.StartsWith("{") && !Regex.IsMatch(line, @"^[A-Za-z' ]{3,30}:") && line is not ("Corrupted" or "Mirrored" or "Unidentified" or "Fractured Item" or "Synthesised Item"))
            {
                current.Text = current.Text.Length == 0 ? line : current.Text + " / " + line;
            }
        }
        return r;
    }
}
