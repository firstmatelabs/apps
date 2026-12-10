// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Globalization;
using System.Text.Json;

namespace LabMate;

static class FateValues
{

        static readonly Dictionary<string, double> BuiltInPrices = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Divine Orb"] = 215, ["Hinekora's Lock"] = 12474, ["Mirror Shard"] = 6670, ["Fracturing Orb"] = 1333,
        ["Reflecting Mist"] = 732, ["Sacred Orb"] = 19.8, ["Orb of Annulment"] = 6.9, ["Ancient Orb"] = 13.1,
        ["Stacked Deck"] = 3.1, ["Gemcutter's Prism"] = 3.5, ["Foulborn Exalted Orb"] = 54.3, ["Unique Jewel"] = 45,
        ["Viscera"] = 10, ["Greater Viscera"] = 5, ["Chaos Orb"] = 1,
    };

    static Dictionary<string, double> livePrices = new(StringComparer.OrdinalIgnoreCase);

        public static string[] PricedNames() => [.. livePrices.Keys];
    static DateTime pricesAt;

        public static string PriceSource { get; private set; } = "built-in 19 Nov";

        public static double Price(string name) =>
        livePrices.TryGetValue(name, out var p) && p > 0 ? p : BuiltInPrices.GetValueOrDefault(name);

        public static void LoadPriceCache(string file)
    {
        try
        {
            if (File.Exists(file) && TakePrices(File.ReadAllText(file)))
            {
                pricesAt = File.GetLastWriteTimeUtc(file);
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {

        }
    }

        public static bool PricesStale => (DateTime.UtcNow - pricesAt).TotalHours >= 2;

    static DateTime lastTry;

        public static async Task RefreshPrices(Func<string, Task<string?>> get, string cacheFile, Action<string>? log = null)
    {
        if (!PricesStale || (DateTime.UtcNow - lastTry).TotalMinutes < 30)
        {
            return;
        }
        lastTry = DateTime.UtcNow;
        var text = await get("prices").ConfigureAwait(false);
        if (text is null || !TakePrices(text))
        {
            return;
        }
        pricesAt = DateTime.UtcNow;
        try
        {
            File.WriteAllText(cacheFile, text);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {

        }
        log?.Invoke($"Fate Cards: prices from labmate.gg ({PriceSource}), Divine Orb {Price("Divine Orb"):0}c");
    }

        public static bool TakePrices(string json)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            var r = doc.RootElement;
            if (r.ValueKind != JsonValueKind.Object || !r.TryGetProperty("chaos", out var chaos) || chaos.ValueKind != JsonValueKind.Object)
            {
                return false;
            }
            var got = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
            foreach (var p in chaos.EnumerateObject())
            {
                if (p.Value.ValueKind == JsonValueKind.Number && p.Value.TryGetDouble(out var v) && v > 0 && v < 1e7)
                {
                    got[p.Name] = v;
                }
            }
            if (got.Count == 0)
            {
                return false;
            }
            livePrices = got;
            var league = r.TryGetProperty("league", out var l) && l.ValueKind == JsonValueKind.String ? l.GetString() : "";
            var updated = r.TryGetProperty("updated", out var u) && u.ValueKind == JsonValueKind.String ? u.GetString() : "";
            PriceSource = $"{league} {updated}".Trim();
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }

        public static bool AllowTriples { get; set; } = true;

        public static double RarityBoost { get; set; } = 1.0;

        public static double SingleShare { get; set; } = 0.5;

    sealed record Over(double? Plain, double? Set, int? Need);
    static Dictionary<string, Over> overrides = [];

        public static void ApplyOverrides(string? json)
    {
        var got = new Dictionary<string, Over>();
        AllowTriples = true;
        RarityBoost = 1.0;
        SingleShare = 0.5;
        if (!string.IsNullOrWhiteSpace(json))
        {
            try
            {
                using var doc = JsonDocument.Parse(json);
                foreach (var p in doc.RootElement.EnumerateObject())
                {
                    switch (p.Name)
                    {
                        case "_allowTriples" when p.Value.ValueKind is JsonValueKind.True or JsonValueKind.False:
                            AllowTriples = p.Value.GetBoolean();
                            continue;
                        case "_rarityBoost" when p.Value.ValueKind == JsonValueKind.Number:
                            RarityBoost = Math.Clamp(p.Value.GetDouble(), 1, 3);
                            continue;
                        case "_singleShare" when p.Value.ValueKind == JsonValueKind.Number:
                            SingleShare = Math.Clamp(p.Value.GetDouble(), 0, 1);
                            continue;
                    }
                    if (p.Value.ValueKind == JsonValueKind.Number)
                    {
                        got[p.Name] = new Over(p.Value.GetDouble(), p.Value.GetDouble(), null);
                    }
                    else if (p.Value.ValueKind == JsonValueKind.Object)
                    {
                        double? Num(string n) => p.Value.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetDouble() : null;
                        got[p.Name] = new Over(Num("plain"), Num("set"), Num("need") is { } need ? (int)Math.Clamp(need, 1, 9) : null);
                    }
                }
            }
            catch (Exception e) when (e is JsonException or InvalidOperationException)
            {
                got.Clear();
            }
        }
        overrides = got;
    }

        public static double Curve(int worth) => worth <= 0 ? 0 : Math.Round(Math.Pow(1.9, Math.Min(worth, 10)), 1);

        public static int Slider(double chaos) => chaos < 1 ? 0 : (int)Math.Clamp(Math.Round(Math.Log(chaos) / Math.Log(1.9)), 1, 10);

        public const string DivineOne = "DivineOrbOne", DivineMany = "DivineOrbs", AnnulOne = "AnnulmentOrbOne", AnnulMany = "AnnulmentOrbs";

        public static string Icon(string reward) => reward switch
    {
        DivineOne or DivineMany => "DivineOrb",
        AnnulOne or AnnulMany => "AnnulmentOrb",
        _ => reward,
    };

        public static bool IsCurrency(string reward) => reward == "Currency";

    public static bool IsRarity(string reward) => reward == "IncreasedRarityAffectedMonster";

        public static (double Chaos, int Need) Line(string reward, bool set, bool trade, bool maps)
    {
        var (chaos, need) = BuiltIn(reward, set, trade, maps);
        if (overrides.TryGetValue(reward, out var o))
        {
            chaos = (set ? o.Set : o.Plain) ?? chaos;
            need = o.Need ?? need;
        }
        if (FateRules.FateWorth.TryGetValue(Icon(reward), out var own))
        {

            var def = Slider(BuiltIn(Icon(reward), set, trade, maps).Chaos);
            chaos = reward != Icon(reward) && def > 0 ? chaos * Curve(own) / Curve(def) : Curve(own);
        }
        return (chaos, Math.Max(1, need));
    }

        public static int DefaultSlider(string reward, bool trade, bool maps) =>
        Slider(BuiltIn(reward, ChaseSet.Contains(reward), trade, maps).Chaos);

        public static bool AlwaysSet(string reward) => ChaseSet.Contains(Icon(reward));

        static readonly HashSet<string> ChaseSet = ["DivineOrb", "AnnulmentOrb", "HinekorasLock", "MirrorShard", "FracturingOrb", "ReflectiveMist", "SacredOrb"];

    static (double Chaos, int Need) BuiltIn(string reward, bool set, bool trade, bool maps)
    {
        if (maps && FateRules.GoldGoal && reward == "Gold")
        {
            return (set ? 60 : 30, 2);
        }
        var div = Price("Divine Orb");
        var annul = Price("Orb of Annulment");

        switch (reward)
        {
            case DivineOne: return (div, 2);
            case DivineMany: return (div * 2.5, 3);
            case "DivineOrb": return (div * 2.5, 3);
            case AnnulOne: return (annul * (trade ? 1 : 3), 2);
            case AnnulMany: return (annul * 3 * (trade ? 1 : 3), 3);
            case "AnnulmentOrb": return (annul * 3 * (trade ? 1 : 3), 3);
            case "HinekorasLock": return (Price("Hinekora's Lock") * (trade ? 1 : 0.3) * 0.85, 3);
            case "MirrorShard": return (Price("Mirror Shard") * (trade ? 1 : 0.1), 3);
            case "FracturingOrb": return (Price("Fracturing Orb") * (trade || FateRules.SsfCurrency ? 1 : 0.5), 3);
            case "ReflectiveMist": return (Price("Reflecting Mist") * (trade || FateRules.SsfCurrency ? 1 : 0.5), 3);
            case "SacredOrb": return (Price("Sacred Orb") * (trade ? 1 : 2), 3);
        }
        if (trade && maps)
        {

            return reward switch
            {

                "Currency" => (set ? 8 : 3, 2),

                "IncreasedRarityAffectedMonster" => (set ? 1 : 0.5, 2),
                "ExceptionalGems" => (set ? 30 : 10, 3),
                "UniqueJewel" => (Price("Unique Jewel") * 0.85, 2),
                "Viscera" => (Price("Viscera"), 2),
                "Divination" => (Price("Stacked Deck") * 3, 2),
                "Gems" => (Price("Gemcutter's Prism") * (set ? 6 : 3), 2),
                "UniqueWeapon" or "UniqueArmour" or "UniqueJewellery" => (set ? 25 : 2, 2),
                "UniqueFlask" => (8, 2),
                "Threads" => (set ? 4 : 2, 2),
                "Gold" => (set ? 2 : 1, 2),
                "Maps" => (set ? 2 : 1, 2),
                "Transformative" => (3, 2),
                _ => (Curve(FateRules.OldBase(reward, set, true, true)), 2),
            };
        }

        var w = FateRules.OldBase(reward, set, trade, maps);
        if (!trade && maps && FateRules.SsfCurrency)
        {

            return reward switch
            {
                "Currency" => (set ? 16 : 6, 2),
                "Gems" => (Price("Gemcutter's Prism") * (set ? 6 : 3), 2),
                "Divination" => (Price("Stacked Deck") * 3, 2),
                "IncreasedRarityAffectedMonster" => (set ? 1 : 0.5, 2),
                "ExceptionalGems" => (Math.Min(Curve(w), 170) * 0.5, 3),
                _ => (Curve(w) * 0.5, 2),
            };
        }
        return reward switch
        {
            "Currency" when maps => (set ? 7 : 3.6, 2),
            "IncreasedRarityAffectedMonster" => (set ? 1 : 0.5, 2),
            "ExceptionalGems" => (Math.Min(Curve(w), 170) * 0.5, 3),
            _ => (Curve(w), 2),
        };
    }

        public static string Shown(double chaos, bool plus = false)
    {
        if (FateRules.Trade)
        {
            var (n, div) = Amount(chaos);
            return I18n.T((plus ? "ov.worth.plus" : "ov.worth.approx") + (div ? ".div" : ".chaos"), ("n", n));
        }
        var stars = Math.Clamp((int)Math.Round(Slider(chaos) / 2.0, MidpointRounding.AwayFromZero), 1, 5);
        return new string('★', stars) + new string('☆', 5 - stars);
    }

        public static string Words(double chaos)
    {
        var (n, div) = Amount(chaos);
        return I18n.T(div ? "ov.worth.about.div" : "ov.worth.about.chaos", ("n", n));
    }

        static (string N, bool Div) Amount(double chaos)
    {
        var div = Price("Divine Orb");
        if (div > 0 && chaos >= div * 1.5)
        {
            return ((chaos / div).ToString(chaos / div >= 10 ? "0" : "0.0", CultureInfo.InvariantCulture), true);
        }
        return ((chaos >= 20 ? Math.Round(chaos / 5) * 5 : Math.Round(chaos)).ToString("0", CultureInfo.InvariantCulture), false);
    }
}
