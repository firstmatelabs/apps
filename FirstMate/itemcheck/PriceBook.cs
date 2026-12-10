// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Globalization;
using System.Text.Json;

namespace FirstMate.Core;

public sealed record PriceLine(string Variant, int Links, double Chaos, int Listings);

public sealed class PriceInfo
{
        public double Each { get; set; }

        public double High { get; set; }

    public int Stack { get; set; } = 1;
    public double Total => Each * Stack;
    public double TotalHigh => High * Stack;

        public double Divine { get; set; }

        public int Versions { get; set; } = 1;

        public int Listings { get; set; }

    public string League { get; set; } = "";
    public DateTime Updated { get; set; }

        public string Note { get; set; } = "";

    public bool HasRange => High > Each * 1.05 + 0.05;
    public bool Found => Each > 0;

        public string Words(double chaos) => PriceBook.Words(chaos, Divine);

        public string Alt(double chaos) => PriceBook.Alt(chaos, Divine);
}

public sealed class PriceBook
{
    private static readonly JsonSerializerOptions Json = new() { WriteIndented = false, PropertyNameCaseInsensitive = true };

    public string League { get; private set; } = "";
    public DateTime Updated { get; private set; }
    private Dictionary<string, double> _chaos = new(StringComparer.OrdinalIgnoreCase);
    private Dictionary<string, List<PriceLine>> _uniques = new(StringComparer.OrdinalIgnoreCase);

    public int CurrencyCount => _chaos.Count;
    public int UniqueCount => _uniques.Count;
    public double Divine => _chaos.TryGetValue("Divine Orb", out var d) ? d : 0;

        public static PriceBook? FromCurrencyJson(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return null;
        try
        {
            using var doc = JsonDocument.Parse(json);
            var r = doc.RootElement;
            if (r.ValueKind != JsonValueKind.Object || !r.TryGetProperty("chaos", out var chaos) || chaos.ValueKind != JsonValueKind.Object) return null;
            var book = new PriceBook();
            foreach (var p in chaos.EnumerateObject())
                if (p.Value.ValueKind == JsonValueKind.Number && p.Value.TryGetDouble(out var v) && v > 0 && v < 1e8) book._chaos[p.Name] = v;
            if (book._chaos.Count == 0) return null;
            book.League = r.TryGetProperty("league", out var l) && l.ValueKind == JsonValueKind.String ? l.GetString() ?? "" : "";
            if (r.TryGetProperty("updated", out var u) && u.ValueKind == JsonValueKind.String && DateTime.TryParse(u.GetString(), CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var at)) book.Updated = at;
            return book;
        }
        catch (JsonException) { return null; }
    }

        public static int AddUniquesFromOverview(string? json, List<(string Name, PriceLine Line)> into)
    {
        if (string.IsNullOrWhiteSpace(json)) return 0;
        var n = 0;
        try
        {
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.ValueKind != JsonValueKind.Object || !doc.RootElement.TryGetProperty("lines", out var lines) || lines.ValueKind != JsonValueKind.Array) return 0;
            foreach (var line in lines.EnumerateArray())
            {
                if (line.ValueKind != JsonValueKind.Object) continue;
                var name = line.TryGetProperty("name", out var nm) && nm.ValueKind == JsonValueKind.String ? nm.GetString() : null;
                if (string.IsNullOrWhiteSpace(name) || name.Length > 80) continue;
                if (!line.TryGetProperty("chaosValue", out var cv) || cv.ValueKind != JsonValueKind.Number || !cv.TryGetDouble(out var chaos) || chaos <= 0 || chaos > 1e8) continue;
                var variant = line.TryGetProperty("variant", out var vr) && vr.ValueKind == JsonValueKind.String ? vr.GetString() ?? "" : "";
                var links = line.TryGetProperty("links", out var lk) && lk.ValueKind == JsonValueKind.Number && lk.TryGetInt32(out var l) ? l : 0;
                var listed = line.TryGetProperty("listingCount", out var lc) && lc.ValueKind == JsonValueKind.Number && lc.TryGetInt32(out var c) ? c : 0;
                into.Add((name, new PriceLine(variant, links, Math.Round(chaos, 2), listed)));
                n++;
            }
        }
        catch (JsonException) { return 0; }
        return n;
    }

        public int AddFromExchange(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return 0;
        var n = 0;
        try
        {
            using var doc = JsonDocument.Parse(json);
            var r = doc.RootElement;
            if (r.ValueKind != JsonValueKind.Object || !r.TryGetProperty("items", out var items) || items.ValueKind != JsonValueKind.Array || !r.TryGetProperty("lines", out var lines) || lines.ValueKind != JsonValueKind.Array) return 0;
            var names = new Dictionary<string, string>();
            foreach (var i in items.EnumerateArray())
                if (i.ValueKind == JsonValueKind.Object && i.TryGetProperty("id", out var id) && id.ValueKind == JsonValueKind.String && i.TryGetProperty("name", out var nm) && nm.ValueKind == JsonValueKind.String)
                    names[id.GetString()!] = nm.GetString()!;
            foreach (var l in lines.EnumerateArray())
            {
                if (l.ValueKind != JsonValueKind.Object || !l.TryGetProperty("id", out var id) || id.ValueKind != JsonValueKind.String || !names.TryGetValue(id.GetString()!, out var name)) continue;
                if (!l.TryGetProperty("primaryValue", out var pv) || pv.ValueKind != JsonValueKind.Number || !pv.TryGetDouble(out var v) || v <= 0 || v > 1e8 || name.Length is 0 or > 80) continue;
                if (_chaos.TryAdd(name, Math.Round(v, 2))) n++;
            }
        }
        catch (JsonException) { return 0; }
        return n;
    }

        public string ToCurrencyJson() => JsonSerializer.Serialize(new { league = League, updated = Updated.ToString("o", CultureInfo.InvariantCulture), chaos = _chaos });

        public static string UniquesToJson(IEnumerable<(string Name, PriceLine Line)> lines, string league, DateTime updated) =>
        JsonSerializer.Serialize(new UniqueFile
        {
            League = league, Updated = updated,
            Lines = lines.Select(x => new UniqueRow { N = x.Name, V = x.Line.Variant, L = x.Line.Links, C = x.Line.Chaos, K = x.Line.Listings }).ToList(),
        }, Json);

        public int AddUniquesFromFile(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return 0;
        try
        {
            var f = JsonSerializer.Deserialize<UniqueFile>(json, Json);
            if (f?.Lines is null) return 0;
            var map = new Dictionary<string, List<PriceLine>>(StringComparer.OrdinalIgnoreCase);
            foreach (var row in f.Lines)
            {
                if (string.IsNullOrWhiteSpace(row.N) || row.C <= 0) continue;
                if (!map.TryGetValue(row.N, out var list)) map[row.N] = list = [];
                list.Add(new PriceLine(row.V ?? "", row.L, row.C, row.K));
            }
            _uniques = map;
            return map.Count;
        }
        catch (JsonException) { return 0; }
    }

    private sealed class UniqueFile { public string League { get; set; } = ""; public DateTime Updated { get; set; } public List<UniqueRow> Lines { get; set; } = []; }
    private sealed class UniqueRow { public string N { get; set; } = ""; public string? V { get; set; } public int L { get; set; } public double C { get; set; } public int K { get; set; } }

        public void SetUniques(IEnumerable<(string Name, PriceLine Line)> lines)
    {
        var map = new Dictionary<string, List<PriceLine>>(StringComparer.OrdinalIgnoreCase);
        foreach (var (name, line) in lines)
        {
            if (!map.TryGetValue(name, out var list)) map[name] = list = [];
            list.Add(line);
        }
        _uniques = map;
    }

        public double? CurrencyPrice(string? name) => !string.IsNullOrWhiteSpace(name) && _chaos.TryGetValue(name.Trim(), out var v) ? v : null;

        public PriceInfo? UniquePrice(string? name)
    {
        if (string.IsNullOrWhiteSpace(name) || !_uniques.TryGetValue(name.Trim(), out var lines) || lines.Count == 0) return null;
        var plain = lines.Where(l => l.Links < 5).ToList();
        if (plain.Count == 0) plain = lines;
        return new PriceInfo
        {
            Each = plain.Min(l => l.Chaos), High = plain.Max(l => l.Chaos), Versions = plain.Count, Listings = plain.Sum(l => l.Listings),
            Divine = Divine, League = League, Updated = Updated,
        };
    }

        public PriceInfo? StackPrice(string? name, int stack) =>
        CurrencyPrice(name) is { } v ? new PriceInfo { Each = v, High = v, Stack = Math.Max(1, stack), Divine = Divine, League = League, Updated = Updated } : null;

    public static string Words(double chaos, double divine)
    {
        if (divine > 0 && chaos >= divine * 1.5) return Num(chaos / divine, chaos / divine >= 10 ? "0" : "0.#") + " div";
        return Num(chaos, chaos >= 100 ? "0" : chaos >= 10 ? "0.#" : "0.##") + "c";
    }

    public static string Alt(double chaos, double divine)
    {
        if (divine <= 0) return "";
        if (chaos >= divine * 1.5) return Num(chaos, chaos >= 100 ? "0" : "0.#") + "c";
        return chaos >= divine * 0.3 ? Num(chaos / divine, "0.##") + " div" : "";
    }

    private static string Num(double v, string format) => v.ToString(format, CultureInfo.InvariantCulture);
}
