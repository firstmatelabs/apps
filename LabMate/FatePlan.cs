// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Diagnostics;

namespace LabMate;

static class FatePlan
{
        sealed class PCard
    {
        public required FateCard Card;
        public int Fate;
        public (int Key, bool Set)[] Lines = [];
        public bool Unknown;
    }

    static readonly Dictionary<string, int> fateIds = [], lineIds = [];
    static readonly List<string> lineNames = [];
    static readonly object gate = new();

    static int FateId(string fate)
    {
        lock (gate)
        {
            if (!fateIds.TryGetValue(fate, out var id))
            {
                id = fateIds.Count;
                fateIds[fate] = id;
            }
            return id;
        }
    }

    static int LineId(string reward)
    {
        lock (gate)
        {
            if (!lineIds.TryGetValue(reward, out var id))
            {
                id = lineNames.Count;
                lineIds[reward] = id;
                lineNames.Add(reward);
            }
            return id;
        }
    }

    static PCard Prep(FateCard c) => new()
    {
        Card = c,
        Fate = FateId(c.Fate),

        Lines = [.. c.Rewards.Select((r, i) => (LineId(r), (i < c.Combo.Length && c.Combo[i]) || FateValues.AlwaysSet(r)))],
        Unknown = c.Rewards.Any(r => r is "DivineOrb" or "AnnulmentOrb"),
    };

        sealed class Table
    {
        public double[] Plain = [], Set = [];
        public int[] Need = [];
        public bool[] Currency = [], Rarity = [];
    }

    static Table MakeTable(bool single)
    {
        bool trade = FateRules.Trade, maps = FateRules.InMaps;
        lock (gate)
        {
            var n = lineNames.Count;
            var t = new Table { Plain = new double[n], Set = new double[n], Need = new int[n], Currency = new bool[n], Rarity = new bool[n] };
            for (var i = 0; i < n; i++)
            {
                var name = lineNames[i] switch
                {
                    "DivineOrb" => single ? FateValues.DivineOne : FateValues.DivineMany,
                    "AnnulmentOrb" => single ? FateValues.AnnulOne : FateValues.AnnulMany,
                    var other => other,
                };
                t.Plain[i] = FateValues.Line(name, false, trade, maps).Chaos;
                (t.Set[i], t.Need[i]) = FateValues.Line(name, true, trade, maps);
                t.Currency[i] = FateValues.IsCurrency(name);
                t.Rarity[i] = FateValues.IsRarity(name);
            }
            return t;
        }
    }

        static double Eval(ReadOnlySpan<PCard> placed, Table t, Span<int> notches)
    {
        var maxCopies = FateValues.AllowTriples ? 3 : 2;
        double plain = 0, currency = 0;
        var rarity = false;
        notches.Clear();
        for (var i = 0; i < placed.Length; i++)
        {
            int copy = 0, group = 0;
            for (var j = 0; j < placed.Length; j++)
            {
                if (placed[j].Fate == placed[i].Fate)
                {
                    group++;
                    if (j < i)
                    {
                        copy++;
                    }
                }
            }
            if (group > maxCopies)
            {
                return double.NaN;
            }
            if (copy == 1)
            {
                continue;
            }
            var mult = group >= 2 ? 3 : 1;
            foreach (var (key, set) in placed[i].Lines)
            {
                if (set)
                {
                    notches[key] += mult;
                }
                else if (t.Currency[key])
                {
                    currency += t.Plain[key] * mult;
                }
                else
                {
                    plain += t.Plain[key] * mult;
                    rarity |= t.Rarity[key];
                }
            }
        }
        double sets = 0;
        for (var k = 0; k < notches.Length; k++)
        {
            if (notches[k] == 0)
            {
                continue;
            }
            var paid = notches[k] / t.Need[k];
            if (paid == 0)
            {
                continue;
            }
            if (t.Currency[k])
            {
                currency += paid * t.Set[k];
            }
            else
            {
                sets += paid * t.Set[k];
                rarity |= t.Rarity[k];
            }
        }
        return plain + sets + (currency * (rarity ? FateValues.RarityBoost : 1));
    }

        static double Value(ReadOnlySpan<PCard> placed, Table single, Table plural, Span<int> notches)
    {
        var unknown = false;
        foreach (var c in placed)
        {
            unknown |= c.Unknown;
        }
        var a = Eval(placed, single, notches);
        if (!unknown || double.IsNaN(a))
        {
            return a;
        }
        var s = FateValues.SingleShare;
        return (s * a) + ((1 - s) * Eval(placed, plural, notches));
    }

        static (PCard[] Order, double Value) BestOf(IReadOnlyList<PCard> cards, int slots, Table single, Table plural, int[] scratch)
    {
        var best = (Order: Array.Empty<PCard>(), Value: 0.0);
        var pick = new PCard[Math.Max(1, slots)];
        var used = new bool[cards.Count];
        void Try(int depth)
        {
            if (depth > 0)
            {
                var v = Value(pick.AsSpan(0, depth), single, plural, scratch);
                if (!double.IsNaN(v) && (v > best.Value + 1e-9 || (Math.Abs(v - best.Value) < 1e-9 && depth < best.Order.Length)))
                {
                    best = (pick[..depth], v);
                }
            }
            if (depth >= slots)
            {
                return;
            }
            for (var i = 0; i < cards.Count; i++)
            {
                if (!used[i])
                {
                    used[i] = true;
                    pick[depth] = cards[i];
                    Try(depth + 1);
                    used[i] = false;
                }
            }
        }
        Try(0);
        return best;
    }

    static int[] Scratch() => new int[Math.Max(64, lineNames.Count + 16)];

        public static (List<FateCard> Order, double Value) BestBoss(IReadOnlyList<FateCard> cards, int slots)
    {
        var prepared = cards.Select(Prep).ToList();
        var (order, value) = BestOf(prepared, slots, MakeTable(true), MakeTable(false), Scratch());
        return ([.. order.Select(p => p.Card)], value);
    }

        public static double BossValue(IReadOnlyList<FateCard> placed)
    {
        var prepared = placed.Select(Prep).ToArray();
        return Value(prepared, MakeTable(true), MakeTable(false), Scratch());
    }

        static readonly (int N, double P)[] MapCauldrons = [(1, 0.03), (2, 0.10), (3, 0.50), (4, 0.35), (5, 0.02)];
    static readonly (int N, double P)[] ActCauldrons = [(1, 0.35), (2, 0.40), (3, 0.25)];

        static readonly (int N, double P)[] PoolSizes = [(5, 0.15), (6, 0.30), (7, 0.30), (8, 0.25)];

    static readonly string[] AllFates = ["Alchemist", "Avalanche", "Black Frost", "Blood Moon", "Bloodthirsty", "Butcher", "Conjurer", "Crowkeeper",
        "Deathbringer", "Doomsayer", "Dryad", "Golemancer", "Gravewalker", "Houndmaster", "Incandescent", "Murderous", "Pestilent", "Rot",
        "Sadist", "Sanguine", "Savage", "Stormcaller", "Tempest", "Torchbearer", "Wildfire"];

        static readonly Lazy<(string[] Rewards, bool[] Combo, int Weight)[]> Pool = new(() => FateCardPool.Cards
        .Split(';', StringSplitOptions.RemoveEmptyEntries).Select(e =>
        {
            var at = e.LastIndexOf('=');
            var parts = e[..at].Split(',');
            return (parts.Select(p => p.TrimEnd('*')).ToArray(), parts.Select(p => p.EndsWith('*')).ToArray(), int.Parse(e[(at + 1)..], System.Globalization.CultureInfo.InvariantCulture));
        }).ToArray());

    static int Draw((int N, double P)[] table, Random r)
    {
        var x = r.NextDouble() * table.Sum(t => t.P);
        foreach (var (n, p) in table)
        {
            x -= p;
            if (x <= 0)
            {
                return n;
            }
        }
        return table[^1].N;
    }

        static int DrawLeft(int offerNumber, bool maps, Random r)
    {
        var table = (maps ? MapCauldrons : ActCauldrons).Where(t => t.N >= offerNumber).ToArray();
        return table.Length == 0 ? 0 : Draw(table, r) - offerNumber;
    }

        public sealed record Rated(FateCard Card, double Expected, double Now);

        public static List<Rated> RateOffer(IReadOnlyList<FateCard> offer, IReadOnlyList<FateCard> held, int slots, int offerNumber, int cauldronsLeft,
        IReadOnlyCollection<string> mapFates, int sims = -1, int budgetMs = -1, int seed = 1)
    {
        sims = sims < 0 ? Sims : sims;
        budgetMs = budgetMs < 0 ? BudgetMs : budgetMs;
        var clock = Stopwatch.StartNew();
        var maps = FateRules.InMaps;
        var heldP = held.Select(Prep).ToList();
        var offerP = offer.Select(Prep).ToList();
        var pool = Pool.Value;
        var weights = pool.Sum(p => p.Weight);

        foreach (var p in pool)
        {
            foreach (var r in p.Rewards)
            {
                LineId(r);
            }
        }
        var single = MakeTable(true);
        var plural = MakeTable(false);
        var scratch = Scratch();
        var now = offerP.Select(c => BestOf([.. heldP, c], slots, single, plural, scratch).Value).ToArray();
        var sum = new double[offerP.Count];
        var runs = 0;
        var rng = new Random(seed);
        var known = mapFates.Concat(held.Select(h => h.Fate)).Concat(offer.Select(o => o.Fate)).Distinct().ToList();

        PCard Card(List<string> fatePool, HashSet<string> taken, Random r)
        {
            string fate;
            var guard = 0;
            do
            {
                fate = fatePool[r.Next(fatePool.Count)];
            }
            while (taken.Contains(fate) && ++guard < 50);
            taken.Add(fate);
            var x = r.Next(weights);
            var i = 0;
            while (x >= pool[i].Weight)
            {
                x -= pool[i].Weight;
                i++;
            }
            return Prep(new FateCard(fate, 1, 0, 0, "choice", pool[i].Rewards, 1) { Combo = pool[i].Combo });
        }

        for (; runs < sims && (runs < 20 || clock.ElapsedMilliseconds < budgetMs) && clock.ElapsedMilliseconds < budgetMs * 3; runs++)
        {
            var r = new Random(rng.Next());
            var left = cauldronsLeft >= 0 ? cauldronsLeft : DrawLeft(offerNumber, maps, r);
            var poolSize = Math.Max(known.Count, Draw(PoolSizes, r));
            var fatePool = new List<string>(known);
            foreach (var f in AllFates.OrderBy(_ => r.Next()))
            {
                if (fatePool.Count >= poolSize)
                {
                    break;
                }
                if (!fatePool.Contains(f))
                {
                    fatePool.Add(f);
                }
            }

            var futures = new List<List<PCard>>();
            for (var k = 0; k < left; k++)
            {
                var taken = new HashSet<string>();
                var size = r.NextDouble() < 0.915 ? 3 : 4;
                futures.Add([.. Enumerable.Range(0, size).Select(_ => Card(fatePool, taken, r))]);
            }
            for (var c = 0; c < offerP.Count; c++)
            {
                var hand = new List<PCard>(heldP) { offerP[c] };
                for (var k = 0; k < futures.Count; k++)
                {

                    var more = futures.Count - k - 1 > 0;
                    PCard? take = null;
                    var takeScore = double.NegativeInfinity;
                    foreach (var f in futures[k])
                    {
                        var score = BestOf([.. hand, f], slots, single, plural, scratch).Value + (more ? Open(hand, f, single) : 0);
                        if (score > takeScore)
                        {
                            takeScore = score;
                            take = f;
                        }
                    }
                    hand.Add(take!);
                }
                sum[c] += BestOf(hand, slots, single, plural, scratch).Value;
            }
        }
        LastRuns = runs;
        LastMs = clock.ElapsedMilliseconds;
        return [.. offerP.Select((c, i) => new Rated(c.Card, runs == 0 ? now[i] : sum[i] / runs, now[i]))];
    }

        static double Open(List<PCard> hand, PCard card, Table t)
    {
        double v = 0;
        foreach (var (key, set) in card.Lines)
        {
            if (!set)
            {
                continue;
            }
            var have = 1;
            foreach (var h in hand)
            {
                foreach (var (k2, s2) in h.Lines)
                {
                    if (s2 && k2 == key)
                    {
                        have++;
                    }
                }
            }
            if (have % t.Need[key] != 0)
            {
                v += t.Set[key] * 0.25 * (have % t.Need[key]) / t.Need[key];
            }
        }
        return v;
    }

        public static int Sims { get; set; } = 1500;

    public static int BudgetMs { get; set; } = 120;

        public static int LastRuns { get; private set; }

    public static long LastMs { get; private set; }
}
