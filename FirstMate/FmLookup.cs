// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Globalization;
using System.Text.Json;
using FirstMate.Core;

namespace LabMate;

sealed partial class MainForm
{
    UniqueList? uniqueList;
    Dictionary<string, double>? uniqueDust;
    DustNoteStore? dustNotes;
    bool dustTake;

    sealed record Poe2Unique(string Name, string BaseItem, string Category, int Level, List<string> Mods, List<string> Cultivated);

    UniqueList? poe2Uniques;
    Dictionary<string, Poe2Unique>? poe2UniqueInfo;
    bool poe2UniquesTried;

    UniqueList? Poe2Uniques()
    {
        if (poe2UniquesTried)
        {
            return poe2Uniques;
        }
        poe2UniquesTried = true;
        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "gamedata", "poe2-uniques.json")));
            static List<string> Lines(JsonElement e, string name) =>
                e.TryGetProperty(name, out var a) && a.ValueKind == JsonValueKind.Array ? a.EnumerateArray().Select(x => x.GetString() ?? "").Where(x => x.Length > 0).ToList() : [];
            static string S(JsonElement e, string name) => e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";
            var info = new Dictionary<string, Poe2Unique>(StringComparer.OrdinalIgnoreCase);
            foreach (var u in doc.RootElement.GetProperty("uniques").EnumerateArray())
            {
                var one = new Poe2Unique(S(u, "name"), S(u, "baseItem"), S(u, "category"),
                    u.TryGetProperty("level", out var lv) && lv.ValueKind == JsonValueKind.Number ? lv.GetInt32() : 0, Lines(u, "mods"), Lines(u, "cultivated"));
                if (one.Name.Length > 0)
                {
                    info.TryAdd(one.Name, one);
                }
            }
            var list = new UniqueList();
            list.Set(info.Values.Select(x => new UniqueEntry { Name = x.Name, BaseItem = x.BaseItem, Category = x.Category, Tier = "", TierNumber = -1 }));
            poe2UniqueInfo = info;
            poe2Uniques = list;
            log.Write($"Look up: {info.Count} PoE 2 uniques");
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException or KeyNotFoundException or InvalidOperationException)
        {
            log.Write("Look up: the PoE 2 unique list could not be read (" + e.Message + ")");
        }
        return poe2Uniques;
    }

    DustNoteStore DustNotes => dustNotes ??= new DustNoteStore(Path.Combine(root, "dust-notes.json"));

    void FmDustCopied(string text)
    {
        if (!dustTake)
        {
            return;
        }
        var note = DustNotes.Add(text);
        if (note is not null)
        {
            log.Write("Dust notes: an item was noted");
            Post(new { type = "fmdust", data = DustNotes.View(note.Id) });
        }
    }

    bool LookupMessage(string type, JsonElement message)
    {
        string Str(string name) => message.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";
        double? Num(string name) => message.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetDouble() : null;
        switch (type)
        {
            case "fmlookup" when Str("game") == "poe2":
            {
                var q = Str("q");
                var list2 = Poe2Uniques();
                var hits = list2 is null || q.Trim().Length == 0 ? [] : list2.Search(q, 30)
                    .Select(e => new { name = e.Name, variant = e.Variant, tier = "", baseType = e.BaseItem, category = e.Category }).ToList();
                Post(new { type = "fmlookupres", q, game = "poe2", results = hits, ready = list2 is not null });
                return true;
            }
            case "fmunique" when Str("game") == "poe2":
                Post(new { type = "fmuniqueinfo", game = "poe2", info = Poe2UniqueInfo(Str("name")) });
                return true;
            case "fmlookup":
            {
                var q = Str("q");
                var hits = uniqueList is null || q.Trim().Length == 0 ? [] : uniqueList.Search(q, 30, e => uniqueSources?.SearchText(e.Name) ?? "")
                    .Select(e => new { name = e.Name, variant = e.Variant, tier = e.Tier, baseType = e.BaseItem }).ToList();
                Post(new { type = "fmlookupres", q, game = "poe1", results = hits, ready = uniqueList is not null });
                return true;
            }
            case "fmunique":
                Post(new { type = "fmuniqueinfo", game = "poe1", info = UniqueInfo(Str("name"), Str("variant")) });
                _ = RefreshItemPrices();
                return true;
            case "fmdustget":
                Post(new { type = "fmdust", data = DustNotes.View(), take = dustTake });
                return true;
            case "fmdusttake":
                dustTake = message.TryGetProperty("on", out var on) && on.ValueKind == JsonValueKind.True;
                Post(new { type = "fmdust", data = DustNotes.View(), take = dustTake });
                return true;
            case "fmdustadd":
            {
                var n = DustNotes.Add(Str("text"));
                Post(new { type = "fmdust", data = DustNotes.View(n?.Id), take = dustTake, problem = n is null ? "That isn't an item's text. Copy the item in the game with Ctrl+Alt+C and paste it here" : "" });
                return true;
            }
            case "fmdustset":
                DustNotes.SetDust(Str("id"), Num("dust"));
                Post(new { type = "fmdust", data = DustNotes.View(), take = dustTake });
                return true;
            case "fmdustafter":
                DustNotes.SetDustAfter(Str("id"), Num("dust"));
                Post(new { type = "fmdust", data = DustNotes.View(), take = dustTake });
                return true;
            case "fmdustdel":
                DustNotes.Delete(Str("id"));
                Post(new { type = "fmdust", data = DustNotes.View(), take = dustTake });
                return true;
        }
        return false;
    }

        object? Poe2UniqueInfo(string name)
    {
        if (Poe2Uniques() is null || poe2UniqueInfo is null || !poe2UniqueInfo.TryGetValue(name, out var u))
        {
            return null;
        }
        return new
        {
            game = "poe2", name = u.Name, baseType = u.BaseItem, category = u.Category, level = u.Level, mods = u.Mods, cultivated = u.Cultivated,
            sources = Array.Empty<string>(), variants = Array.Empty<object>(),
        };
    }

        object? UniqueInfo(string name, string variant)
    {
        if (uniqueList is null)
        {
            return null;
        }
        var found = uniqueList.Find(name);
        if (found.Count == 0)
        {
            return null;
        }
        var e = found.FirstOrDefault(x => string.Equals(x.Variant, variant, StringComparison.OrdinalIgnoreCase)) ?? found[0];
        long? dust = null;
        var dustNote = "Not in the game's disenchant table";
        if (uniqueDust is not null && uniqueDust.TryGetValue(e.Name, out var v))
        {
            dust = Dust.ForUnique(v, 84, 0, 0, 0);
            dustNote = "At item level 84 or more";
        }
        string price = "";
        if (itemPrices?.UniquePrice(e.Name) is { Each: > 0 } p)
        {
            var chaos = p.Each >= 10 ? p.Each.ToString("0", CultureInfo.InvariantCulture) : p.Each.ToString("0.#", CultureInfo.InvariantCulture);
            price = p.Divine > 0 && p.Each >= p.Divine * 0.5 ? $"{chaos} chaos · {(p.Each / p.Divine).ToString("0.#", CultureInfo.InvariantCulture)} divine" : chaos + " chaos";
        }
        return new
        {
            name = e.Name, baseType = e.BaseItem, category = e.Category, tier = e.Tier, league = e.League, variant = e.Variant,
            dust, dustNote, price, dropText = UniqueSources.DropText(e.DropLevel),
            sources = UniqueSources.Lines(e, uniqueSources?.Find(e.Name)),
            variants = found.Select(x => new { variant = x.Variant, tier = x.Tier }).ToList(),
        };
    }
}
