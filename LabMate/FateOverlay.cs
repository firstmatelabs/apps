// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Drawing.Drawing2D;

namespace LabMate;

static class FateRules
{
        public static readonly Dictionary<string, int> FateWorth = [];

        public static bool Trade { get; set; }

        public static bool SsfCurrency { get; set; }

        public static bool GoldGoal { get; set; }

        public static bool InMaps { get; set; } = true;

        public static string BossWarning { get; set; } = "";

        public static int OfferNumber { get; set; } = 1;

    public static int CauldronsLeft { get; set; } = -1;

    public static IReadOnlyCollection<string> MapFates { get; set; } = [];

        public static int OldBase(string reward, bool set, bool trade, bool maps)
    {
        reward = FateValues.Icon(reward);
        if (trade)
        {
            return reward switch
            {
                "DivineOrb" or "HinekorasLock" or "MirrorShard" => 10,
                "FracturingOrb" or "ReflectiveMist" => 9,
                "SacredOrb" => 4,
                "AnnulmentOrb" => 2,
                "ExceptionalGems" => 8,
                "Currency" => set ? (maps ? 9 : 7) : 1,
                "UniqueJewel" => 6,
                "UniqueWeapon" or "UniqueArmour" or "UniqueJewellery" => set ? 5 : 1,
                "IncreasedRarityAffectedMonster" => maps ? (set ? 5 : 2) : set ? 3 : 1,
                "Viscera" => maps ? 4 : 2,
                "UniqueFlask" => 5,
                "Divination" => 3,
                "Transformative" => 3,
                "Gems" => set ? 4 : 3,
                "Threads" or "Gold" or "Maps" or "UniqueAuguryItem" => 1,
                _ => 1,
            };
        }
        return reward switch
        {
            "DivineOrb" or "HinekorasLock" => 10,
            "FracturingOrb" => 9,
            "ReflectiveMist" => 7,
            "MirrorShard" => 6,
            "SacredOrb" => 5,
            "AnnulmentOrb" => 4,
            "ExceptionalGems" => 9,
            "Viscera" => maps ? 8 : 9,
            "Currency" => set ? (maps ? 9 : 8) : maps ? 2 : 6,
            "UniqueJewel" => 7,
            "UniqueWeapon" or "UniqueArmour" or "UniqueJewellery" => set ? (maps ? 5 : 6) : maps ? 3 : 6,
            "IncreasedRarityAffectedMonster" => maps ? (set ? 4 : 2) : set ? 3 : 1,
            "UniqueAuguryItem" => maps ? 4 : 6,
            "Transformative" => 5,
            "UniqueFlask" => maps ? 4 : 5,
            "Threads" => maps ? 2 : 1,
            "Gems" => set ? (maps ? 6 : 5) : 4,
            "Gold" => maps ? 1 : 3,
            "Divination" => 4,
            "Maps" => maps ? 2 : 3,
            "Generic" => 3,
            _ => maps ? 3 : 5,
        };
    }

        public static int Base(string reward, bool set) => FateValues.DefaultSlider(reward, Trade, InMaps);

    static int Worth(string reward) => FateWorth.TryGetValue(reward, out var own) ? own : Base(reward, false);

        static readonly Dictionary<string, int> OldDefaults = new()
    {
        ["Currency"] = 9, ["UniqueAuguryItem"] = 9, ["Viscera"] = 8, ["Divination"] = 7, ["ExceptionalGems"] = 7,
        ["IncreasedRarityAffectedMonster"] = 6, ["Essences"] = 6, ["Threads"] = 6, ["Maps"] = 6, ["Transformative"] = 6,
        ["UniqueJewel"] = 6, ["UniqueJewellery"] = 6, ["Gold"] = 5, ["UniqueWeapon"] = 5, ["UniqueArmour"] = 5,
        ["UniqueFlask"] = 4, ["Gems"] = 4, ["Generic"] = 3,
    };

    static readonly Dictionary<string, int> Table0816 = new()
    {
        ["UniqueAuguryItem"] = 9, ["Viscera"] = 8, ["UniqueJewellery"] = 8, ["UniqueJewel"] = 8, ["UniqueWeapon"] = 7,
        ["UniqueArmour"] = 7, ["Currency"] = 7, ["Divination"] = 7, ["ExceptionalGems"] = 7,
        ["IncreasedRarityAffectedMonster"] = 6, ["Essences"] = 6, ["Threads"] = 6, ["Maps"] = 6, ["Transformative"] = 6,
        ["Gold"] = 5, ["UniqueFlask"] = 5, ["Gems"] = 4, ["Generic"] = 3,
    };

        public static List<object> WorthList(IEnumerable<string> rewards) =>
        [.. rewards.OrderByDescending(Worth).ThenBy(FateWord).Select(r => (object)new { id = r, name = ShownWord(r), worth = Worth(r) })];

    static readonly string[] Weapons = ["Wand", "Staff", "Bow", "Sword", "Axe", "Mace", "Sceptre", "Dagger", "Claw", "FishingRod"];
    static readonly string[] OffHands = ["Shield", "Quiver"];
    static readonly string[] Armour = ["Helmet", "BodyArmour", "Gloves", "Boots"];
    static readonly string[] Jewellery = ["Belt", "Ring", "Amulet"];
    static readonly Dictionary<string, string> DamageGear = new() { ["fire"] = "FireGear", ["cold"] = "ColdGear", ["lightning"] = "LightningGear",
        ["chaos"] = "ChaosGear", ["physical"] = "ItemsPhysMod", ["crit"] = "CriticalGear", ["speed"] = "ItemsSpeedMod" };

        public static Dictionary<string, int?> ProfileWorths(IReadOnlyCollection<string> weapons, string offhand, IReadOnlyCollection<string> slots, IReadOnlyCollection<string> damage, IReadOnlyCollection<string> defence, bool trade)
    {
        int Want(int ssf) => trade ? Math.Min(ssf, 4) : ssf;
        int Skip() => 1;
        var w = new Dictionary<string, int?>();

        var mine = weapons.Where(Weapons.Contains).ToList();
        if (mine.Count > 0)
        {
            foreach (var x in Weapons) { w[x] = mine.Contains(x) ? Want(7) : Skip(); }
            w["RareWeapon"] = mine.Any(x => x != "Bow") ? Want(4) : Skip();
            w["RareRanged"] = mine.Contains("Bow") ? Want(5) : Skip();
        }
        else
        {
            foreach (var x in Weapons.Append("RareWeapon").Append("RareRanged")) { w[x] = null; }
        }
        if (OffHands.Contains(offhand) || offhand == "none")
        {
            foreach (var x in OffHands) { w[x] = x == offhand ? Want(6) : Skip(); }
        }
        else
        {
            foreach (var x in OffHands) { w[x] = null; }
        }
        if (slots.Count > 0)
        {

            foreach (var x in Armour.Concat(Jewellery)) { w[x] = slots.Contains(x) ? Want(x == "BodyArmour" ? 7 : 6) : trade ? 1 : 2; }
            w["RareArmour"] = Armour.Any(slots.Contains) ? Want(4) : trade ? 1 : 2;
            w["RareJewellery"] = Jewellery.Any(slots.Contains) ? Want(5) : trade ? 1 : 2;
        }
        else
        {
            foreach (var x in Armour.Concat(Jewellery).Append("RareArmour").Append("RareJewellery")) { w[x] = null; }
        }
        foreach (var (pick, gear) in DamageGear) { w[gear] = damage.Count == 0 ? null : damage.Contains(pick) ? Want(5) : trade ? 1 : 2; }

        var onLife = defence.Contains("life") || defence.Contains("both");
        var onEs = defence.Contains("es") || defence.Contains("both") || defence.Contains("defences");
        w["LifeGear"] = defence.Count == 0 ? null : onLife ? Want(5) : defence.Contains("es") ? (trade ? 1 : 2) : null;
        w["DefensiveGear"] = defence.Count == 0 ? null : onEs ? Want(5) : null;
        return w;
    }

        public const int ProfileRules = 2;

        public static void SetProfile(string file, Dictionary<string, int?> worths)
    {
        foreach (var (reward, worth) in worths)
        {
            if (worth is { } v) { FateWorth[reward] = Math.Clamp(v, 0, 10); } else { FateWorth.Remove(reward); }
        }
        SaveWorth(file);
        ForgetRatings();
    }

        public static void SetWorth(string file, string reward, int worth)
    {
        FateWorth[reward] = Math.Clamp(worth, 0, 10);
        SaveWorth(file);
        ForgetRatings();
    }

    static void SaveWorth(string file)
    {
        try
        {

            var own = FateWorth.Where(p => Base(p.Key, false) != p.Value).OrderBy(p => p.Key).ToDictionary(p => p.Key, p => p.Value);
            own["_v"] = 3;
            File.WriteAllText(file, System.Text.Json.JsonSerializer.Serialize(own, new System.Text.Json.JsonSerializerOptions { WriteIndented = true }));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {

        }
    }

        public static void Load(string file)
    {
        try
        {
            if (File.Exists(file) && System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, int>>(File.ReadAllText(file)) is { } own)
            {

                var old = !own.ContainsKey("_v") || own["_v"] < 3;
                foreach (var (reward, worth) in own)
                {
                    if (reward == "_v" || (old && ((OldDefaults.TryGetValue(reward, out var was) && was == worth) || (Table0816.TryGetValue(reward, out var was2) && was2 == worth))))
                    {
                        continue;
                    }
                    FateWorth[reward] = Math.Clamp(worth, 0, 10);
                }
            }
        }
        catch (Exception e) when (e is IOException or System.Text.Json.JsonException or UnauthorizedAccessException)
        {

        }
    }

    static readonly Dictionary<string, string> FateWords = new()
    {
        ["IncreasedRarityAffectedMonster"] = "Rarer drops", ["UniqueAuguryItem"] = "League unique", ["ItemsPhysMod"] = "Physical gear",
        ["ItemsSpeedMod"] = "Speed gear", ["Divination"] = "Divination cards", ["Generic"] = "Items", ["RareRanged"] = "Rare ranged weapon",
        ["DivineOrb"] = "Divine Orb", ["MirrorShard"] = "Mirror Shard", ["HinekorasLock"] = "Hinekora's Lock", ["FracturingOrb"] = "Fracturing Orb",
        ["ReflectiveMist"] = "Reflecting Mist", ["SacredOrb"] = "Sacred Orb", ["AnnulmentOrb"] = "Orb of Annulment",
        [FateValues.DivineOne] = "1 Divine Orb", [FateValues.DivineMany] = "Divine Orbs (3 copies)", [FateValues.AnnulOne] = "1 Annulment",
        [FateValues.AnnulMany] = "Annulments (3 copies)",
    };

        public static string ShownWord(string reward) => I18n.Or("ov.reward." + reward, FateWord(reward));

    public static string FateWord(string reward)
    {
        if (FateWords.TryGetValue(reward, out var word))
        {
            return word;
        }
        var s = new System.Text.StringBuilder();
        foreach (var c in reward)
        {
            if (char.IsUpper(c) && s.Length > 0)
            {
                s.Append(' ').Append(char.ToLowerInvariant(c));
            }
            else
            {
                s.Append(c);
            }
        }
        return s.ToString();
    }

        static readonly Dictionary<string, string> Risky = new()
    {
        ["Savage"] = "ov.fate.risk.extraboss", ["Pestilent"] = "ov.fate.risk.extraboss", ["Sadist"] = "ov.fate.risk.extraboss",
    };

        public static readonly Dictionary<string, int> BossHeldMost = [];

        public static int Slots { get; set; } = 2;
        public static double LookScale { get; set; } = 1;
        public static bool AskSamples { get; set; }
    static readonly HashSet<string> GearTags = ["FireGear", "ColdGear", "LightningGear", "ChaosGear", "CriticalGear", "ItemsPhysMod", "ItemsSpeedMod", "LifeGear", "DefensiveGear", "CorruptedGear"];
    static bool Sample(FateCard c) => AskSamples && c.Rewards.Any(GearTags.Contains);
        public static bool HasGearLine(IEnumerable<FateCard> cards) => cards.Any(c => c.Rewards.Any(GearTags.Contains));
    public static int LookMid { get; set; }

        static readonly HashSet<string> UsuallyCombo = ["Currency", "Gold", "IncreasedRarityAffectedMonster", "UniqueJewellery", "Divination", "Essences", "Threads", "Maps", "Viscera", "Gems", "ExceptionalGems", "Transformative",
        "DivineOrb", "AnnulmentOrb", FateValues.DivineOne, FateValues.DivineMany, FateValues.AnnulOne, FateValues.AnnulMany];

        static readonly Dictionary<string, double[]> seenUnder = [];

        static List<FateCard> Sorted(List<FateCard> cards)
    {
        lock (seenUnder)
        {
            if (seenUnder.Count > 300)
            {
                seenUnder.Clear();
            }
            return [.. cards.Select(c =>
            {
                var key = c.Fate + "|" + string.Join(",", c.Rewards);
                if (c.Row is "choice" or "bosshand" && c.Under.Length == c.Rewards.Length)
                {
                    seenUnder[key] = seenUnder.TryGetValue(key, out var was) && was.Length == c.Under.Length ? [.. was.Zip(c.Under, Math.Min)] : c.Under;
                }
                return c with { Combo = seenUnder.TryGetValue(key, out var least) ? [.. least.Select(u => u >= 0.05)] : [.. c.Rewards.Select(UsuallyCombo.Contains)] };
            })];
        }
    }

    static bool IsCombo(FateCard c, int i) => i < c.Combo.Length ? c.Combo[i] : UsuallyCombo.Contains(c.Rewards[i]);

        public static int MaxCopies => FateValues.AllowTriples ? 3 : 2;

        static double Alone(FateCard c) => FatePlan.BossValue([c]);

        static double Tripled(FateCard c) => FatePlan.BossValue([c, c with { Rewards = [], Combo = [] }]);

    static readonly Dictionary<string, List<FatePlan.Rated>> ratings = [];

        public static void ValuesChanged() => ForgetRatings();

    static void ForgetRatings()
    {
        lock (ratings)
        {
            ratings.Clear();
        }
    }

    static string Key(IEnumerable<FateCard> offered, IEnumerable<FateCard> held) =>
        string.Join("|", offered.Select(Names)) + "#" + string.Join("|", held.Select(Names)) + $"#{Slots}#{OfferNumber}#{CauldronsLeft}#{Trade}#{SsfCurrency}#{GoldGoal}#{InMaps}";

    static string Names(FateCard c) => $"{c.Fate} [{string.Join(", ", c.Rewards.Select((r, i) => r + (IsCombo(c, i) ? "*" : "")))}]";

        static List<FatePlan.Rated> Rate(List<FateCard> offered, List<FateCard> held)
    {
        var key = Key(offered, held);
        lock (ratings)
        {
            if (ratings.TryGetValue(key, out var done))
            {
                return done;
            }
        }

        var blank = new FateCard("_none", 1, 0, 0, "choice", [], 1);
        var rated = FatePlan.RateOffer([.. offered, blank], held, Slots, Math.Max(OfferNumber, held.Count + 1), CauldronsLeft, MapFates);
        lock (ratings)
        {
            if (ratings.Count > 50)
            {
                ratings.Clear();
            }
            ratings[key] = rated;
        }
        return rated;
    }

        public static void Prepare(List<FateCard> seen, int openSlots = -1)
    {

        if (openSlots > Slots)
        {
            Slots = openSlots;
        }
        var cards = Sorted(seen);
        var offered = cards.Where(c => c.Row == "choice").ToList();
        if (offered.Count >= 2)
        {
            _ = Rate(offered, [.. cards.Where(c => c.Row is "hand" or "bosshand")]);
        }
    }

        static int TierOf(double chaos) => chaos >= 100 ? 2 : chaos >= 15 ? 1 : 0;

        public static (List<FateMark> Marks, string Said, bool Offer) Marks(List<FateCard> seen, int openSlots = -1, int freeSlots = -1)
    {

        if (openSlots > Slots)
        {
            Slots = openSlots;
        }
        var cards = Sorted(seen);
        var offered = cards.Where(c => c.Row == "choice").ToList();
        var held = cards.Where(c => c.Row is "hand" or "bosshand").ToList();
        var offer = offered.Count >= 2;
        var rated = offer ? offered : cards.Where(c => c.Row == "bosshand").ToList();
        if (rated.Count == 0)
        {

            var placed = cards.Where(c => c.Row == "slot").Select(c => c.Fate).ToList();
            if (!offer && placed.Count > 0 && LookMid > 0)
            {
                return ([new FateMark(LookMid, (int)Math.Round((FateOverlay.NewLayout ? 770 : 710) * LookScale), "", 0, "Confirm") { Tier = 2 }],
                    "all placed, Confirm framed; in slots: " + string.Join(", ", placed), offer);
            }
            return ([], "", offer);
        }

        string Words(FateCard c) => string.Join("\n", c.Rewards.Select((r, i) => ShownWord(r) + (r is "DivineOrb" or "AnnulmentOrb" ? I18n.T("ov.fate.oneorthree") : IsCombo(c, i) ? I18n.T("ov.fate.set") : r.StartsWith("Unique", StringComparison.Ordinal) && r != "UniqueAuguryItem" ? I18n.T("ov.fate.hover") : "")))
            + (Risky.TryGetValue(c.Fate, out var risk) ? ", " + I18n.T(risk) : "");
        string Warning() => BossWarning.Length > 0 ? "\n" + I18n.T(BossWarning) : "";

        string[] Short(FateCard c) => [.. c.Rewards.Select(ShownWord).Distinct().Take(2)];
        string Warn(FateCard c, bool lead) => string.Join(", ", new[] { Risky.TryGetValue(c.Fate, out var r) ? I18n.T(r) : "", lead && BossWarning.Length > 0 ? I18n.T(BossWarning) : "" }.Where(x => x.Length > 0));
        if (offer)
        {

            var rates = Rate(offered, held);
            var byCard = new Dictionary<FateCard, FatePlan.Rated>(ReferenceEqualityComparer.Instance);
            for (var i = 0; i < offered.Count && i < rates.Count; i++)
            {
                byCard[offered[i]] = rates[i];
            }
            double Expected(FateCard c) => byCard[c].Expected;
            var baseline = rates.Count > offered.Count ? rates[offered.Count].Expected : offered.Min(Expected);
            double Adds(FateCard c) => Math.Max(0, Expected(c) - baseline);
            double Now(FateCard c) => byCard[c].Now;

            var best = rated.OrderByDescending(c => Math.Round(Expected(c), 1)).ThenByDescending(Now).First();
            var tie = rated.Count(c => Math.Abs(Expected(c) - Expected(best)) < 0.05) > 1;
            var heldNow = FatePlan.BestBoss(held, Slots).Value;

            string Tag(FateCard c)
            {
                var plan = FatePlan.BestBoss([.. held, c], Slots).Order;
                if (!plan.Contains(c))
                {
                    return "";
                }
                if (plan.Any(o => !ReferenceEquals(o, c) && o.Fate == c.Fate))
                {
                    var lead = plan.First(o => o.Fate == c.Fate);
                    var top = lead.Rewards.Where((_, i) => !IsCombo(lead, i)).OrderByDescending(r => FateValues.Line(r, false, Trade, InMaps).Chaos).FirstOrDefault();
                    var kind = I18n.T(plan.Count(o => o.Fate == c.Fate) >= 3 ? "ov.fate.tag.triple" : "ov.fate.tag.twin");
                    return top is null ? kind : I18n.T("ov.fate.tag.kindof", ("kind", kind), ("reward", ShownWord(top).ToUpperInvariant()));
                }
                for (var i = 0; i < c.Rewards.Length; i++)
                {
                    if (IsCombo(c, i) && plan.Any(o => !ReferenceEquals(o, c) && o.Rewards.Where((_, j) => IsCombo(o, j)).Contains(c.Rewards[i])))
                    {
                        return I18n.T("ov.fate.tag.set", ("reward", ShownWord(c.Rewards[i]).ToUpperInvariant()));
                    }
                }
                return "";
            }
            var marks = rated.Select(c =>
            {
                var tag = Tag(c);
                return new FateMark(c.X, c.Y, Words(c) + (ReferenceEquals(c, best) ? Warning() : ""), (int)Math.Round(Expected(c)), Sample(c) ? "Sample" : ReferenceEquals(c, best) ? "Pick" : "")
                {
                    Tag = tag,
                    Tier = TierOf(Adds(c)),
                    Value = FateValues.Shown(Adds(c), plus: true),
                    Header = ReferenceEquals(c, best) ? I18n.T(FateRules.Trade ? "ov.fate.header.trade" : "ov.fate.header.ssf", ("worth", FateValues.Shown(Expected(c)))) : "",
                    Reasons = Short(c),
                    Warn = Warn(c, ReferenceEquals(c, best)),
                };
            }).ToList();
            var said = string.Join(" | ", rated.Select(c => $"{Names(c)} {Expected(c):0}c (now {Now(c):0}c)")) + $" -> {best.Fate}" + (tie ? " (tie)" : "")
                + $"; slots {Slots}; cauldron {Math.Max(OfferNumber, held.Count + 1)}" + (CauldronsLeft >= 0 ? $" of {Math.Max(OfferNumber, held.Count + 1) + CauldronsLeft}" : "")
                + $"; held {heldNow:0}c; {FatePlan.LastRuns} futures" + (held.Count > 0 ? "; held: " + string.Join(", ", held.Select(Names)) : "");
            return (marks, said, offer);
        }
        var inSlots = cards.Where(c => c.Row == "slot").Select(c => c.Fate).ToHashSet();
        var free = freeSlots >= 0 ? freeSlots : 1;

        if (inSlots.Count == 0)
        {
            BossHeldMost.Clear();
        }

        foreach (var g in rated.GroupBy(c => c.Fate))
        {
            BossHeldMost[g.Key] = Math.Max(BossHeldMost.GetValueOrDefault(g.Key), g.Count() + (inSlots.Contains(g.Key) ? 1 : 0));
        }
        int Placed(string fate) => inSlots.Contains(fate) ? Math.Max(1, BossHeldMost.GetValueOrDefault(fate) - rated.Count(c => c.Fate == fate)) : 0;

        rated = [.. rated.Where(c => Placed(c.Fate) < MaxCopies)];

        var twin = rated.Where(c => Placed(c.Fate) == 1).OrderBy(Tripled).ThenBy(Alone).FirstOrDefault();
        var third = rated.Where(c => Placed(c.Fate) == 2).OrderByDescending(Tripled).ThenByDescending(Alone).FirstOrDefault();
        var others = FatePlan.BestBoss([.. rated.Where(c => Placed(c.Fate) == 0)], free);

        List<FateCard> place = twin is not null ? [twin]
            : third is not null && Tripled(third) >= others.Value ? [third]
            : others.Order;
        if (free <= 0 || (place.Count == 0 && inSlots.Count > 0))
        {

            var full = string.Join(" | ", rated.Select(c => $"{Names(c)} {Alone(c):0}c")) + $" -> {(free <= 0 ? "slots full" : "nothing left to place")}, Confirm framed; in slots: {string.Join(", ", inSlots)}";
            return (LookMid > 0 ? [new FateMark(LookMid, (int)Math.Round((FateOverlay.NewLayout ? 770 : 710) * LookScale), "", 0, "Confirm")    { Tier = 2 }] : [], full, offer);
        }

        var planValue = twin is not null || (third is not null && ReferenceEquals(place[0], third)) ? Tripled(place[0]) : others.Value;

        var order = new List<FateCard>(place);
        if (place.Count == 1 && (twin is not null || ReferenceEquals(place[0], third)))
        {
            var lead = place[0];
            if (twin is not null && MaxCopies >= 3 && free >= 2)
            {

                var t3 = rated.Where(c => !ReferenceEquals(c, lead) && c.Fate == lead.Fate).OrderByDescending(Tripled).FirstOrDefault();
                if (t3 is not null)
                {
                    order.Add(t3);
                }
            }
            var left = free - order.Count;
            if (left > 0)
            {
                order.AddRange(FatePlan.BestBoss([.. rated.Where(c => Placed(c.Fate) == 0 && c.Fate != lead.Fate)], left).Order);
            }
        }
        order = [.. order.Take(Math.Max(0, free))];

        var list = rated.Select(c =>
        {
            var twinned = inSlots.Contains(c.Fate) || (place.Contains(c) && place.Any(o => !ReferenceEquals(o, c) && o.Fate == c.Fate));
            var first = place.Count > 0 && ReferenceEquals(place[0], c);
            var worth = first ? planValue : Alone(c);
            return new FateMark(c.X, c.Y, Words(c) + (first ? Warning() : ""), (int)Math.Round(worth), first ? "Place" : "")
            {

                Tag = first && Placed(c.Fate) == 1 && rated.Any(o => !ReferenceEquals(o, c) && o.Fate == c.Fate) && MaxCopies >= 3 && free >= 2 ? I18n.T("ov.fate.tag.middle")
                    : first && Placed(c.Fate) == 2 ? I18n.T("ov.fate.tag.triple") : twinned ? I18n.T("ov.fate.tag.twin") : "",
                Tier = Math.Max(TierOf(worth), twinned ? 1 : 0),
                Value = first ? (place.Count > 1 && FateRules.Trade ? I18n.T("ov.fate.withrest", ("worth", FateValues.Shown(worth))) : FateValues.Shown(worth)) : "",
                Reasons = Short(c),
                Warn = Warn(c, first),
                Others = first ? Math.Max(0, order.Count - 1) : 0,
                Worth = first ? FateValues.Shown(worth) : "",
                Step = order.Count > 1 ? order.IndexOf(c) + 1 : 0,
            };
        }).ToList();
        if (order.Count > 1 && LookMid > 0)
        {

            list.Add(new FateMark(LookMid, (int)Math.Round((FateOverlay.NewLayout ? 770 : 710) * LookScale), "", 0, "Confirm") { Tier = 1, Step = order.Count + 1 });
        }
        var what = string.Join(" | ", rated.Select(c => $"{Names(c)} {Alone(c):0}c")) + $" -> {(place.Count == 0 ? "nothing to place" : string.Join(", then ", place.Select(Names)))} ({planValue:0}c); free slots {free} of {Slots}" + (inSlots.Count > 0 ? "; in slots: " + string.Join(", ", inSlots) : "");
        return (list, what, offer);
    }
}

sealed record FateMark(int X, int Y, string Words, int Score, string Lead)
{
    public bool Best => Lead.Length > 0;

        public int Tier { get; init; }

        public int Step { get; init; }

        public string Tag { get; init; } = "";

        public string Value { get; init; } = "";

        public string Header { get; init; } = "";

        public string[] Reasons { get; init; } = [];

        public string Warn { get; init; } = "";

        public int Others { get; init; }

        public string Worth { get; init; } = "";
}

sealed class FateOverlay : Form
{
    static readonly Color Clear = Color.FromArgb(1, 2, 3);

        public static bool HideFromPictures { get; set; }
    List<FateMark> marks = [];
    string drawn = "", notice = "";

    public FateOverlay()
    {
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        BackColor = Clear;
        TransparencyKey = Clear;
        TopMost = true;
        DoubleBuffered = true;
    }

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    static extern bool SetWindowDisplayAffinity(IntPtr window, uint affinity);

        protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        if (!CaptureGuard.Register(Handle))
        {
            _ = SetWindowDisplayAffinity(Handle, HideFromPictures ? 0x11u : 0u);
        }
    }

    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            var p = base.CreateParams;
            p.ExStyle |= 0x80000 | 0x20 | 0x80 | 0x8000000 | 0x8;
            return p;
        }
    }

    public void Show(Rectangle window, List<FateMark> show)
    {
        var key = window + string.Join(";", show);
        if (key == drawn && Visible)
        {
            return;
        }
        drawn = key;
        marks = show;
        notice = "";
        Bounds = window;
        Invalidate();
        if (!Visible)
        {
            Show();
            Update();
        }
    }

        public new void Hide()
    {
        if (!Visible)
        {
            return;
        }
        marks = [];
        notice = "";
        drawn = "";
        Invalidate();
        Update();
        base.Hide();
    }

    Color? sayAccent;

        public void Say(Rectangle window, string text, Color? accent = null)
    {
        sayAccent = accent;
        drawn = window + text;
        marks = [];
        notice = text;
        Bounds = window;
        Invalidate();
        if (!Visible)
        {
            Show();
            Update();
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Draw(e.Graphics, Height, marks);
        if (notice.Length == 0)
        {
            return;
        }
        if (OverlayLook.Studio)
        {
            FateStudio.Notice(e.Graphics, Width, Height, notice, sayAccent);
            return;
        }
        var k = Height / 1440.0;
        e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SingleBitPerPixelGridFit;
        using var font = new Font(I18n.Family("Segoe UI"), (float)Math.Max(15, 24 * k), FontStyle.Bold, GraphicsUnit.Pixel);
        var size = e.Graphics.MeasureString(notice, font);
        var box = new RectangleF((Width - size.Width) / 2 - (float)(18 * k), (float)(Height * 0.2), size.Width + (float)(36 * k), size.Height + (float)(20 * k));
        using var plate = new SolidBrush(Color.FromArgb(24, 18, 30));
        using var edge = new Pen(sayAccent ?? Color.FromArgb(150, 152, 165), (float)Math.Max(2, 2 * (sayAccent is null ? 1 : 2) * k));
        using var ink = new SolidBrush(Color.FromArgb(230, 232, 240));
        e.Graphics.FillRectangle(plate, box);
        e.Graphics.DrawRectangle(edge, box.X, box.Y, box.Width, box.Height);
        e.Graphics.DrawString(notice, font, ink, box.X + (float)(18 * k), box.Y + (float)(10 * k));
    }

        public static double CardScale { get; set; } = 1;

        public static bool NewLayout { get; set; }

        static void StepBadge(Graphics g, float x, float y, int n, double k)
    {
        var r = (float)(22 * k);
        using var fill = new SolidBrush(Color.FromArgb(255, 214, 102));
        using var ring = new Pen(Color.FromArgb(20, 14, 6), (float)Math.Max(2, 3 * k));
        using var ink = new SolidBrush(Color.FromArgb(20, 14, 6));
        using var font = new Font("Segoe UI", (float)(26 * k), FontStyle.Bold, GraphicsUnit.Pixel);
        using var centre = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.FillEllipse(fill, x - r, y - r, 2 * r, 2 * r);
        g.DrawEllipse(ring, x - r, y - r, 2 * r, 2 * r);
        g.DrawString(n.ToString(System.Globalization.CultureInfo.InvariantCulture), font, ink, new RectangleF(x - r, y - r, 2 * r, 2 * r), centre);
    }

    public static void Draw(Graphics g, int height, List<FateMark> marks)
    {
        var k = height / 1440.0 * CardScale;
        g.SmoothingMode = SmoothingMode.None;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SingleBitPerPixelGridFit;
        var family = I18n.Family("Segoe UI");
        using var font = new Font(family, (float)(18 * k), FontStyle.Bold, GraphicsUnit.Pixel);
        using var big = new Font(family, (float)(19 * k), FontStyle.Bold, GraphicsUnit.Pixel);
        using var tagFont = new Font(family, (float)(20 * k), FontStyle.Bold, GraphicsUnit.Pixel);
        using var plate = new SolidBrush(Color.FromArgb(24, 18, 30));
        using var dark = new SolidBrush(Color.FromArgb(20, 14, 6));
        using var centre = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

        Color[] tiers = [Color.FromArgb(150, 152, 165), Color.FromArgb(96, 176, 255), Color.FromArgb(255, 214, 102)];
        Color[] dim = [Color.FromArgb(84, 86, 96), Color.FromArgb(48, 92, 140), Color.FromArgb(150, 120, 40)];

        var badges = new List<(float X, float Y, int N)>();

        var ordered = marks.Any(m => m.Step > 0);
        foreach (var m in marks)
        {
            if (ordered && m.Step == 0 && !m.Best && m.Lead != "Confirm")
            {

                float xx = (float)(m.X - (128 * k)), xy = (float)(m.Y - (180 * k)), xw = (float)(256 * k), xh = (float)(414 * k);
                using var xShade = new Pen(Color.FromArgb(20, 14, 6), (float)Math.Max(8, 12 * k));
                using var xInk = new Pen(Color.FromArgb(220, 70, 60), (float)Math.Max(4, 6 * k));
                float inset = (float)(30 * k);
                foreach (var pen in new[] { xShade, xInk })
                {
                    g.DrawLine(pen, xx + inset, xy + inset, xx + xw - inset, xy + xh - inset);
                    g.DrawLine(pen, xx + xw - inset, xy + inset, xx + inset, xy + xh - inset);
                }
                continue;
            }
            if (ordered && m.Lead == "Confirm" && marks.Any(o => o.Step > 0 && o.Lead != "Confirm"))
            {
                continue;
            }
            if (m.Lead == "Sample")
            {

                using var red = new Pen(Color.FromArgb(255, 72, 72), (float)Math.Max(4, 6 * k));
                using var redGlow = new Pen(Color.FromArgb(140, 30, 30), (float)Math.Max(2, 3 * k));
                using var redInk = new SolidBrush(Color.FromArgb(255, 90, 90));
                float sx = (float)(m.X - (128 * k)), sy = (float)(m.Y - (180 * k)), sw = (float)(256 * k), sh = (float)(414 * k);
                g.DrawRectangle(redGlow, sx - (float)(7 * k), sy - (float)(7 * k), sw + (float)(14 * k), sh + (float)(14 * k));
                g.DrawRectangle(red, sx, sy, sw, sh);
                var label = new RectangleF(sx, sy - (float)(46 * k), sw, (float)(38 * k));
                g.FillRectangle(plate, label);
                g.DrawRectangle(red, label.X, label.Y, label.Width, label.Height);
                g.DrawString(I18n.T("ov.fate.sample"), tagFont, redInk, label, centre);
                continue;
            }
            if (m.Lead == "Confirm")
            {

                using var gold = new Pen(tiers[2], (float)Math.Max(4, 5 * k));
                using var glow = new Pen(dim[2], (float)Math.Max(2, 3 * k));
                float bw = (float)(210 * k), bh = (float)(50 * k), bx = m.X - (bw / 2), by = m.Y - (bh / 2);

                g.DrawRectangle(glow, bx - (float)(6 * k), by - (float)(6 * k), bw + (float)(12 * k), bh + (float)(12 * k));
                g.DrawRectangle(gold, bx, by, bw, bh);
                continue;
            }
            if (OverlayLook.Studio)
            {
                FateStudio.Card(g, m, marks, k, family, badges);
                continue;
            }
            var tier = Math.Clamp(m.Tier, 0, 2);
            using var ink = new SolidBrush(tiers[tier]);
            using var thin = new Pen(tiers[tier], (float)Math.Max(2, 2 * k));
            using var thick = new Pen(tiers[tier], (float)Math.Max(4, 6 * k));
            using var halo = new Pen(dim[tier], (float)Math.Max(2, 3 * k));

            float fx = (float)(m.X - (128 * k)), fy = (float)(m.Y - (180 * k)), fw = (float)(256 * k), fh = (float)(414 * k);
            if (m.Best)
            {

                g.DrawRectangle(halo, fx - (float)(7 * k), fy - (float)(7 * k), fw + (float)(14 * k), fh + (float)(14 * k));
                g.DrawRectangle(thick, fx, fy, fw, fh);
            }

            if (tier == 2 && m.Best)
            {

                foreach (var (cx, cy) in new[] { (fx, fy), (fx + fw, fy), (fx, fy + fh), (fx + fw, fy + fh) })
                {
                    g.FillPolygon(ink, Spark(cx, cy, (float)(20 * k)));
                }
            }
            if (m.Step > 0)
            {

                if (!m.Best)
                {
                    using var later = new Pen(dim[2], (float)Math.Max(2, 3 * k));
                    g.DrawRectangle(later, fx, fy, fw, fh);
                }
                badges.Add((fx + (float)(36 * k), fy + (float)(36 * k), m.Step));
                if (!m.Best)
                {
                    continue;
                }
            }
            var text = (m.Best ? I18n.T("ov.fate.lead." + m.Lead.ToLowerInvariant()) + ": " : "") + m.Words;
            var size = g.MeasureString(text, m.Best ? big : font);
            var lines = text.Count(ch => ch == '\n') + 1;
            var valueSize = m.Value.Length > 0 ? g.MeasureString(m.Value, font) : SizeF.Empty;
            var w = Math.Max((float)(150 * k), Math.Min((float)(294 * k), Math.Max(size.Width, valueSize.Width) + (float)(22 * k)));

            var below = m.Y > 900 * k;

            var inside = m.Step > 0;
            if (inside)
            {
                w = Math.Min(w, (float)(248 * k));

                var wrapped = g.MeasureString(text, m.Best ? big : font, (int)w);
                lines = Math.Max(lines, (int)Math.Ceiling(wrapped.Height / (22 * k) - 0.2));
            }
            var boxY = inside ? m.Y + (float)(226 * k) - (float)(((22 * lines) + 44) * k) : (float)(below ? m.Y + (240 * k) : m.Y - ((196 + (22 * lines) + 34) * k));
            var box = new RectangleF(m.X - (w / 2), boxY, w, (float)(((22 * lines) + 44) * k));
            g.FillRectangle(plate, box);
            g.DrawRectangle(m.Best ? thick : halo, box.X, box.Y, box.Width, box.Height);

            if (m.Value.Length > 0)
            {
                using var oneLine = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, FormatFlags = StringFormatFlags.NoWrap };
                g.DrawString(m.Value, font, ink, new RectangleF(box.X, box.Y + (float)(4 * k), box.Width, (float)(26 * k)), oneLine);
            }
            g.DrawString(text, m.Best ? big : font, ink, new RectangleF(box.X, box.Y + (float)(30 * k), box.Width, box.Height - (float)(32 * k)), centre);
            if (m.Tag.Length > 0)
            {

                using var oneLine = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, FormatFlags = StringFormatFlags.NoWrap };
                using var quietFont = new Font(family, (float)(16 * k), FontStyle.Bold, GraphicsUnit.Pixel);
                var tagUse = m.Best ? tagFont : quietFont;
                var tw = g.MeasureString(m.Tag, tagUse, 4000, oneLine).Width + (float)(26 * k);
                if (inside)
                {
                    tw = Math.Min(tw, (float)(248 * k));
                }
                var th = (float)((m.Best ? 34 : 26) * k);
                var banner = new RectangleF(m.X - (tw / 2), below && !inside ? box.Bottom + (float)(6 * k) : box.Y - th - (float)(6 * k), tw, th);
                if (m.Best)
                {
                    g.FillRectangle(ink, banner);
                    g.DrawString(m.Tag, tagUse, dark, banner, oneLine);
                }
                else
                {
                    using var quiet = new SolidBrush(dim[tier]);
                    g.FillRectangle(plate, banner);
                    g.DrawRectangle(halo, banner.X, banner.Y, banner.Width, banner.Height);
                    g.DrawString(m.Tag, tagUse, quiet, banner, oneLine);
                }
            }
            if (m.Header.Length > 0 && !below)
            {

                using var oneLine = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Far, FormatFlags = StringFormatFlags.NoWrap };
                var top = box.Y - (float)((m.Tag.Length > 0 ? 34 + 12 : 6) * k);
                var hw = g.MeasureString(m.Header, font, 4000, oneLine).Width + (float)(24 * k);
                var hb = new RectangleF(m.X - (hw / 2), top - (float)(30 * k), hw, (float)(28 * k));
                g.FillRectangle(plate, hb);
                g.DrawRectangle(halo, hb.X, hb.Y, hb.Width, hb.Height);
                using var centreOne = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, FormatFlags = StringFormatFlags.NoWrap };
                g.DrawString(m.Header, font, ink, hb, centreOne);
            }
        }
        foreach (var (x, y, n) in badges)
        {
            StepBadge(g, x, y, n, k);
        }
    }

        static PointF[] Spark(float cx, float cy, float r)
    {
        var points = new PointF[8];
        for (var i = 0; i < 8; i++)
        {
            var a = i * Math.PI / 4;
            var d = i % 2 == 0 ? r : r * 0.28f;
            points[i] = new PointF(cx + (float)(d * Math.Cos(a)), cy + (float)(d * Math.Sin(a)));
        }
        return points;
    }
}
