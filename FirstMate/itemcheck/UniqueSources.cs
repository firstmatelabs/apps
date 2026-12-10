// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Text.Json;
using System.Text.RegularExpressions;

namespace FirstMate.Core;

public sealed class SourceCard
{
    public string Card { get; set; } = "";

        public int Stack { get; set; }

        public List<string> Places { get; set; } = new();

    public bool Foulborn { get; set; }
}

public sealed class SourceBoss
{
    public string Boss { get; set; } = "";

        public string Kind { get; set; } = "";

    public string Pct { get; set; } = "";
}

public sealed class UniqueSource
{
    public List<SourceCard> Cards { get; set; } = new();
    public List<SourceBoss> Bosses { get; set; } = new();
}

public sealed class UniqueSources
{
    private static readonly JsonSerializerOptions Json = new() { PropertyNameCaseInsensitive = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
    private readonly Dictionary<string, UniqueSource> _byName = new(StringComparer.OrdinalIgnoreCase);

    public int Count => _byName.Count;

    public static UniqueSources FromJson(string json)
    {
        var s = new UniqueSources();
        try
        {
            foreach (var (name, src) in JsonSerializer.Deserialize<Dictionary<string, UniqueSource>>(json, Json) ?? new())
                if (src is not null) s._byName[name] = src;
        }
        catch (JsonException) {  }
        return s;
    }

    public UniqueSource? Find(string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) return null;
        foreach (var candidate in new[] { name.Trim(), Regex.Replace(name.Trim(), @"^(Foulborn|Replica)\s+", "", RegexOptions.IgnoreCase) })
            if (_byName.TryGetValue(candidate, out var s)) return s;
        return null;
    }

        public static string MapTierText(int level) => level is >= 68 and <= 84 ? $"T{level - 67}+ maps" : level > 84 ? "T17 maps" : "";

        public static string DropText(int level) => level <= 0 ? "" : MapTierText(level) is { Length: > 0 } t ? $"Drop level {level} \u00b7 {t}" : $"Drop level {level}";

        public string SearchText(string? name)
    {
        var s = Find(name);
        return s is null ? "" : string.Join(' ', s.Bosses.Select(b => b.Boss).Concat(s.Cards.Select(c => c.Card)).Concat(s.Cards.SelectMany(c => c.Places)));
    }

        public static List<string> Lines(UniqueEntry? entry, UniqueSource? src)
    {
        var lines = new List<string>();
        foreach (var b in (src?.Bosses ?? new()).GroupBy(b => (b.Boss, b.Kind)).Select(g => g.First()))
        {
            var text = (b.Kind == "Uber" ? "Uber " : "") + b.Boss;
            if (b.Pct.Length > 0) text += " · " + b.Pct + (b.Kind == "Additional drops" ? " per kill" : "");
            lines.Add(text);
        }
        var cards = (src?.Cards ?? new()).OrderBy(c => c.Foulborn).ToList();
        foreach (var c in cards.Take(4))
        {
            var text = c.Card + (c.Stack > 0 ? $" ({c.Stack} cards)" : "");
            if (c.Places.Count == 0) text += " · drops randomly";
            else text += " · " + string.Join(", ", c.Places.Take(2)) + (c.Places.Count > 2 ? $" and {c.Places.Count - 2} more" : "");
            if (c.Foulborn) text += " (Foulborn version)";
            lines.Add(text);
        }
        if (cards.Count > 4) lines.Add($"and {cards.Count - 4} more cards");
        if (lines.Count == 0 && entry is { Tier: "League" }) lines.Add(entry.League.Length > 0 ? "League drop: " + entry.League : "A league mechanic drop");
        else if (lines.Count == 0 && entry is { TierNumber: >= 0 }) lines.Add(entry.DropLevel > 0 ? "Drops anywhere, from level " + entry.DropLevel + (MapTierText(entry.DropLevel) is { Length: > 0 } t ? " \u00b7 " + t : "") : "Drops anywhere");
        return lines;
    }
}
