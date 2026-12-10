// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Text;
using System.Text.Json;
using FirstMate.Core;

namespace LabMate;

sealed class DustNoteStore
{
    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true, PropertyNameCaseInsensitive = true };
    private readonly string? _path;
    private readonly object _gate = new();
    private List<DustNote> _notes = new();

    public sealed class DustNote
    {
        public string Id { get; set; } = "";
        public DateTime At { get; set; }

                public string Text { get; set; } = "";

        public ParsedAdvanced Item { get; set; } = new();

                public double? Dust { get; set; }

                public double? DustAfter { get; set; }
    }

    public DustNoteStore(string? path)
    {
        _path = path;
        try
        {
            if (path is not null && File.Exists(path)) _notes = JsonSerializer.Deserialize<List<DustNote>>(File.ReadAllText(path), Json) ?? new();
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException) { _notes = new(); }
    }

        public DustNote? Add(string? text, double? dust = null)
    {
        var item = AdvancedItemParser.Parse(text);
        if (item is null || text is null) return null;
        lock (_gate)
        {

            if (_notes.FirstOrDefault(x => x.Dust is null && x.Text.Trim() == text.Trim()) is { } same) return same;
            var n = new DustNote { Id = Guid.NewGuid().ToString("N")[..8], At = DateTime.Now, Text = text, Item = item, Dust = dust is > 0 ? dust : null };
            _notes.Add(n);
            Save();
            return n;
        }
    }

    public bool SetDust(string id, double? dust)
    {
        lock (_gate)
        {
            var n = _notes.FirstOrDefault(x => x.Id == id);
            if (n is null) return false;
            n.Dust = dust is > 0 ? dust : null;
            Save();
            return true;
        }
    }

    public bool SetDustAfter(string id, double? dust)
    {
        lock (_gate)
        {
            var n = _notes.FirstOrDefault(x => x.Id == id);
            if (n is null) return false;
            n.DustAfter = dust is > 0 ? dust : null;
            Save();
            return true;
        }
    }

    public bool Delete(string id)
    {
        lock (_gate)
        {
            var removed = _notes.RemoveAll(x => x.Id == id) > 0;
            if (removed) Save();
            return removed;
        }
    }

        private static bool IsSample(DustNote n) => n.Item.Rarity == "Rare" && n.Item.HasTiers && n.Item.ItemLevel > 0 && n.Dust is > 0;

    private static List<int> TiersOf(DustNote n) => n.Item.Mods.Where(m => (m.Kind == "Prefix" || m.Kind == "Suffix") && m.Tier > 0).Select(m => m.Tier).ToList();

    private static DustSample SampleOf(DustNote n) => new(n.Item.ItemLevel, TiersOf(n), n.Item.Influences, n.Dust!.Value);

        private object? EstimateFor(DustNote n)
    {
        if (n.Item.Rarity != "Rare" || !n.Item.HasTiers || n.Item.ItemLevel <= 0) return null;
        var model = DustModel.Fit(_notes.Where(x => x != n && IsSample(x)).Select(SampleOf).ToList());
        if (model is null) return null;
        var e = model.Estimate(n.Item.ItemLevel, TiersOf(n), n.Item.Influences);
        double R(double v) => v >= 1000 ? Math.Round(v / 50) * 50 : Math.Round(v / 10) * 10;
        return new { mid = R(e.Mid), low = R(e.Low), high = R(e.High) };
    }

    public object View(string? current = null)
    {
        lock (_gate)
        {
            var samples = _notes.Where(IsSample).Select(SampleOf).ToList();
            var all = DustModel.Fit(samples);
            return new
            {
                current,
                model = all is null ? null : new
                {
                    count = all.Count, miss = Math.Round(all.MissFactor, 2), levelPercent = Math.Round(all.LevelGain * 100), influencePercent = Math.Round(all.InfluenceGain * 100),
                    tiers = new[] { 1, 2, 3, 4, 6, 8, 10 }.Select(t => new { tier = t, percent = Math.Round(all.ModGain(t) * 100) }).ToList(),
                },
                rares = samples.Count,
                needed = DustModel.MinSamples,
                total = _notes.Count,
                withDust = _notes.Count(n => n.Dust is not null),
                notes = _notes.OrderByDescending(n => n.At).Select(n => new
                {
                    n.Id, n.At, n.Dust, n.DustAfter,
                    text = n.Dust is null ? n.Text : null,
                    estimate = EstimateFor(n),
                    name = n.Item.Name, baseType = n.Item.BaseType, rarity = n.Item.Rarity, itemClass = n.Item.ItemClass, itemLevel = n.Item.ItemLevel, quality = n.Item.Quality,
                    corrupted = n.Item.Corrupted, influences = n.Item.Influences, mirrored = n.Item.Mirrored, fractured = n.Item.Fractured, synthesised = n.Item.Synthesised, hasTiers = n.Item.HasTiers,
                    prefixes = n.Item.Mods.Where(m => m.Kind == "Prefix").Select(m => m.Tier).ToList(), suffixes = n.Item.Mods.Where(m => m.Kind == "Suffix").Select(m => m.Tier).ToList(),
                    implicits = n.Item.Mods.Count(m => m.Kind == "Implicit"), corruptionImplicits = n.Item.Mods.Count(m => m.Tag == "corruption"),
                }).ToList(),
            };
        }
    }

        public string ExportCsv()
    {
        lock (_gate)
        {
            string Q(string t) => "\"" + t.Replace("\"", "\"\"") + "\"";
            var sb = new StringBuilder("id,at,dust,dust_after_corrupting,class,rarity,name,base,item_level,quality,corrupted,influences,mirrored,fractured,synthesised,prefix_tiers,suffix_tiers,implicits,corruption_implicits\r\n");
            foreach (var n in _notes.OrderBy(n => n.At))
            {
                var i = n.Item;
                sb.Append(string.Join(',', n.Id, n.At.ToString("yyyy-MM-dd HH:mm:ss"), n.Dust?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "", n.DustAfter?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "", Q(i.ItemClass), i.Rarity, Q(i.Name), Q(i.BaseType), i.ItemLevel, i.Quality,
                    i.Corrupted ? 1 : 0, i.Influences, i.Mirrored ? 1 : 0, i.Fractured ? 1 : 0, i.Synthesised ? 1 : 0, Q(string.Join(' ', i.Mods.Where(m => m.Kind == "Prefix").Select(m => m.Tier))),
                    Q(string.Join(' ', i.Mods.Where(m => m.Kind == "Suffix").Select(m => m.Tier))), i.Mods.Count(m => m.Kind == "Implicit"), i.Mods.Count(m => m.Tag == "corruption"))).Append("\r\n");
            }
            return sb.ToString();
        }
    }

    private void Save()
    {
        if (_path is null) return;
        try
        {
            var tmp = _path + ".tmp";
            File.WriteAllText(tmp, JsonSerializer.Serialize(_notes, Json));
            File.Move(tmp, _path, overwrite: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) {  }
    }
}
