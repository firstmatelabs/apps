// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Globalization;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace LabMate;

sealed partial class FmProgressTracker
{
        public sealed record RewardQuest(string Quest, int Act, int HandAct, string Zone, string Where, int Points);

        public static readonly RewardQuest[] Quests =
    [
        new("The Dweller of the Deep", 1, 1, "1_1_4_0", "The Flooded Depths", 1),
        new("The Marooned Mariner", 1, 1, "1_1_9", "The Ship Graveyard", 1),
        new("The Way Forward", 2, 1, "1_2_9", "The Western Forest, then Bestel", 1),
        new("Through Sacred Ground", 2, 2, "1_2_5_2", "The Crypt", 1),
        new("Victario's Secrets", 3, 3, "1_3_10_1", "The Sewers", 1),
        new("Piety's Pets", 3, 3, "1_3_14_2", "The Lunaris Temple", 1),
        new("An Indomitable Spirit", 4, 4, "1_4_3_2", "The Mines", 1),
        new("In Service to Science", 5, 5, "1_5_2", "The Control Blocks", 1),
        new("Kitava's Torments", 5, 5, "1_5_7", "The Reliquary", 1),
        new("The Father of War", 6, 6, "2_6_5", "The Karui Fortress", 1),
        new("The Puppet Mistress", 6, 6, "2_6_11", "The Wetlands", 1),
        new("The Cloven One", 6, 6, "2_6_8", "Prisoner's Gate", 1),
        new("The Master of a Million Faces", 7, 7, "", "", 1),
        new("Queen of Despair", 7, 7, "2_7_9", "The Dread Thicket", 1),
        new("Kishara's Star", 7, 7, "2_7_10", "The Causeway", 1),
        new("Love is Dead", 8, 8, "2_8_8", "The Quay", 1),
        new("Reflection of Terror", 8, 8, "2_8_4", "The High Gardens", 1),
        new("The Gemling Legion", 8, 8, "2_8_9", "The Grain Gate", 1),
        new("Queen of the Sands", 9, 9, "2_9_4", "The Oasis", 1),
        new("The Ruler of Highgate", 9, 9, "2_9_8", "The Quarry", 1),
        new("Vilenta's Vengeance", 10, 10, "2_10_9", "The Ossuary", 1),
        new("An End to Hunger", 10, 10, "2_10_6", "The Feeding Trough", 2),
    ];
    public const string Bandits = "Deal with the Bandits";

        public const string AtlasFrom = "2026/11/13";

    public sealed class Char
    {
        public Dictionary<string, long> Seen { get; set; } = [];
        public List<string> Done { get; set; } = [];
        public Dictionary<int, int> Got { get; set; } = [];
        public int Wild { get; set; }
        public string Bandit { get; set; } = "";
        public bool Full { get; set; }
        public bool Known { get; set; }
        public int LastAct { get; set; }
        public long Seq { get; set; }
        public string LastArea { get; set; } = "";
    }

    public sealed class State
    {
        public long Offset { get; set; }
        public string? Cur { get; set; }
        public string? LastCur { get; set; }
        public Dictionary<string, Char> Chars { get; set; } = [];
        public Dictionary<string, string> Maps { get; set; } = [];
        [JsonIgnore] public bool NewRun { get; set; }
    }

    public State S { get; private set; } = new();
    readonly HashSet<string> party = [];
    readonly List<Action<Char>> waiting = [];
    List<(string Quest, int N)>? passives;
    bool afterLogin, curGuessed;
    public static Action<string>? Trace { get; set; }

    public FmProgressTracker(State? s = null)
    {
        S = s ?? new State();
    }

    [GeneratedRegex(@"\] : ([^\s:]+) \(([A-Za-z ]+)\) is now level (\d+)\s*$")]
    private static partial Regex LevelUp();
    [GeneratedRegex(@"\] : ([^\s:]+) has joined the area\.\s*$")]
    private static partial Regex Joined();
    [GeneratedRegex(@"Generating level (\d+) area ""([^""]+)""")]
    private static partial Regex Zone();
    [GeneratedRegex(@"\] : You have received (a|2) Passive Skill Points?\.\s*$")]
    private static partial Regex Point();
    [GeneratedRegex(@"\] : You have received (.+)\.\s*$")]
    private static partial Regex Received();
    [GeneratedRegex(@"\] : (\d+) Passive Skill Points from quests:\s*$")]
    private static partial Regex PassivesHead();
    [GeneratedRegex(@"\] : \((\d+) from (.+)\)\s*$")]
    private static partial Regex PassivesLine();
    [GeneratedRegex(@"^([12])_(\d+)_")]
    private static partial Regex ActArea();

        public static int ActOf(string area)
    {
        var m = ActArea().Match(area);
        if (!m.Success)
        {
            return 0;
        }
        var n = int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture);
        return m.Groups[1].Value == "1" ? (n <= 5 ? n : 0) : Math.Min(n, 10);
    }

        public Char? Current => (S.Cur ?? (S.NewRun ? null : S.LastCur)) is { } n && S.Chars.TryGetValue(n, out var c) ? c : null;

    public void Line(string line)
    {
        if (line.Contains("***** LOG FILE OPENING *****", StringComparison.Ordinal)
            || (line.Contains("Async connecting to", StringComparison.Ordinal) && line.Contains("login.pathofexile.com", StringComparison.OrdinalIgnoreCase)))
        {

            if (waiting.Count > 0 && !S.NewRun && S.LastCur is not null)
            {
                FlushTo(S.LastCur);
            }
            if (S.Cur is not null)
            {
                S.LastCur = S.Cur;
            }
            S.Cur = null;
            afterLogin = true;
            party.Clear();
            passives = null;
            return;
        }
        if (passives is not null)
        {
            if (PassivesLine().Match(line) is { Success: true } pl)
            {
                passives.Add((pl.Groups[2].Value.Trim(), int.Parse(pl.Groups[1].Value, CultureInfo.InvariantCulture)));
                return;
            }
            var list = passives;
            passives = null;
            ForCurrent(list);
        }
        if (!line.Contains("] : ", StringComparison.Ordinal) && !line.Contains("Generating level ", StringComparison.Ordinal))
        {
            return;
        }
        if (line.Contains("has joined the area", StringComparison.Ordinal) && Joined().Match(line) is { Success: true } j)
        {
            party.Add(j.Groups[1].Value);
            return;
        }
        if (line.Contains(" is now level ", StringComparison.Ordinal) && LevelUp().Match(line) is { Success: true } u)
        {
            var name = u.Groups[1].Value;

            if (!party.Contains(name) && (S.Cur is null || S.Cur == name || curGuessed))
            {
                SetCurrent(name);
            }
            return;
        }
        if (line.Contains("Generating level ", StringComparison.Ordinal) && Zone().Match(line) is { Success: true } z)
        {
            var area = z.Groups[2].Value;
            var level = int.Parse(z.Groups[1].Value, CultureInfo.InvariantCulture);
            if (area == "1_1_1" && level == 1 && S.Cur is null)
            {
                S.NewRun = true;
                waiting.Clear();
            }
            if (afterLogin && S.Cur is null && !S.NewRun)
            {

                var there = S.Chars.Where(kv => kv.Value.LastArea == area).Select(kv => kv.Key).ToList();
                var act = ActOf(area);
                if (there.Count == 0 && act > 0)
                {
                    there = S.Chars.Where(kv => ActOf(kv.Value.LastArea) == act).Select(kv => kv.Key).ToList();
                }
                if (there.Count == 1)
                {
                    SetCurrent(there[0]);
                    curGuessed = true;
                }
            }
            afterLogin = false;
            if (area.StartsWith("MapWorlds", StringComparison.Ordinal) && line.Length >= 10 && string.CompareOrdinal(line[..10], AtlasFrom) >= 0)
            {
                S.Maps.TryAdd(area, line[..19]);
            }
            Do(c =>
            {
                c.Seen[area] = ++c.Seq;
                c.LastArea = area;
                var act = ActOf(area);
                if (act > 0)
                {
                    c.LastAct = act;
                }
            });
            return;
        }
        if (line.Contains("Passive Skill Points from quests:", StringComparison.Ordinal) && PassivesHead().IsMatch(line))
        {
            passives = [];
            return;
        }
        if (!line.Contains("] : You have received ", StringComparison.Ordinal))
        {
            return;
        }
        if (Point().Match(line) is { Success: true } p)
        {
            var n = p.Groups[1].Value == "2" ? 2 : 1;
            Do(c => Credit(c, n));
            return;
        }
        if (Received().Match(line) is { Success: true } r)
        {
            var what = r.Groups[1].Value;
            if (!what.Contains("Passive", StringComparison.Ordinal) && !what.Contains("Atlas", StringComparison.Ordinal)
                && !what.Contains("Skill Point", StringComparison.Ordinal) && !what.Contains("Respec", StringComparison.Ordinal))
            {
                Do(c =>
                {
                    if (c.LastAct == 2 && c.Bandit.Length == 0)
                    {
                        c.Bandit = "helped";
                    }
                });
            }
        }
    }

        public void EndOfLog()
    {
        if (passives is { } list)
        {
            passives = null;
            ForCurrent(list);
        }
    }

        void ForCurrent(List<(string Quest, int N)> list)
    {
        if (S.Cur is { } n && S.Chars.TryGetValue(n, out var c))
        {
            ApplyPassives(c, list);
        }
    }

        public void Playing(string? name)
    {
        if (name is { Length: > 0 } && name != S.Cur && !S.NewRun)
        {
            SetCurrent(name);
        }
    }

    void SetCurrent(string name)
    {
        curGuessed = false;
        if (S.Cur == name)
        {
            return;
        }
        if (S.NewRun)
        {
            S.Chars[name] = new Char { Full = true };
            S.NewRun = false;
        }
        else if (!S.Chars.ContainsKey(name))
        {
            S.Chars[name] = new Char();
        }
        Trace?.Invoke($"now {name} (was {S.Cur ?? "?"}, {waiting.Count} kept aside)");
        S.Cur = name;
        S.LastCur = name;
        FlushTo(name);
    }

    void FlushTo(string name)
    {
        if (!S.Chars.TryGetValue(name, out var c))
        {
            S.Chars[name] = c = new Char();
        }
        foreach (var a in waiting)
        {
            a(c);
        }
        waiting.Clear();
    }

    void Do(Action<Char> a)
    {
        if (S.Cur is { } n && S.Chars.TryGetValue(n, out var c))
        {
            a(c);
        }
        else
        {
            waiting.Add(a);
        }
    }

        static void Credit(Char c, int n)
    {
        if (n == 2)
        {
            if (c.LastAct == 2 && c.Bandit.Length == 0)
            {
                c.Bandit = "killed";
                return;
            }
            var hunger = Quests.First(q => q.Points == 2);
            if (c.LastAct == hunger.HandAct && !c.Done.Contains(hunger.Quest))
            {
                c.Done.Add(hunger.Quest);
                return;
            }
        }
        if (!c.LastArea.Contains("town", StringComparison.OrdinalIgnoreCase) || c.LastAct == 0)
        {
            c.Wild += n;
            Trace?.Invoke($"point outside a town ({c.LastArea})");
        }
        else
        {
            c.Got[c.LastAct] = c.Got.GetValueOrDefault(c.LastAct) + n;
            Trace?.Invoke($"point in act {c.LastAct} ({c.LastArea})");
        }
    }

    static void ApplyPassives(Char c, List<(string Quest, int N)> list)
    {
        c.Done.Clear();
        foreach (var (quest, n) in list)
        {
            if (quest.Equals(Bandits, StringComparison.OrdinalIgnoreCase))
            {
                if (n >= 2)
                {
                    c.Bandit = "killed";
                }
                continue;
            }
            if (Quests.FirstOrDefault(q => q.Quest.Equals(quest, StringComparison.OrdinalIgnoreCase)) is not { } rq)
            {
                continue;
            }
            if (n > 0)
            {
                c.Done.Add(rq.Quest);
            }
        }
        c.Got.Clear();
        c.Wild = 0;
        c.Known = true;
    }

        public sealed record Miss(List<RewardQuest> Quests, int Count);

    public static (bool Known, List<Miss> Missing, bool BanditOpen) Missing(Char? c)
    {
        if (c is null || (!c.Full && !c.Known))
        {
            return (false, [], false);
        }
        var misses = new List<Miss>();
        foreach (var act in Quests.Select(q => q.HandAct).Distinct().Order())
        {
            var open = Quests.Where(q => q.HandAct == act && !c.Done.Contains(q.Quest) && q.Points == 1).ToList();
            var need = open.Count - c.Got.GetValueOrDefault(act);
            if (need > 0)
            {
                var never = open.Where(q => q.Zone.Length > 0 && !c.Seen.ContainsKey(q.Zone)).ToList();
                if (never.Count >= need)
                {
                    misses.AddRange(never.Take(need).Select(q => new Miss([q], 1)));
                }
                else
                {
                    misses.AddRange(never.Select(q => new Miss([q], 1)));
                    var rest = open.Except(never).ToList();
                    var left = need - never.Count;
                    if (left >= rest.Count)
                    {
                        misses.AddRange(rest.Select(q => new Miss([q], 1)));
                    }
                    else
                    {
                        misses.Add(new Miss(rest, left));
                    }
                }
            }

            misses.AddRange(Quests.Where(q => q.HandAct == act && q.Points == 2 && !c.Done.Contains(q.Quest)).Select(q => new Miss([q], 1)));
        }

        var past = misses.Where(m => m.Quests.All(q => q.Act <= c.LastAct)).ToList();
        var total = past.Sum(m => m.Count);
        if (c.Wild > 0 && total > 0)
        {
            var later = misses.Except(past).ToList();
            misses = total <= c.Wild ? later : [new Miss(past.SelectMany(m => m.Quests).ToList(), total - c.Wild), .. later];
        }
        return (true, misses.OrderBy(m => m.Quests.Min(q => q.Act)).ToList(), c.Full && c.Bandit.Length == 0);
    }
}
