// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
namespace LabMate;

sealed record IncPlan(double[] Values, List<(string Room, int Percent)> Odds, List<string> Protect, List<string> Doors, string Tip, double Expected)
{
        public int[] Joined { get; init; } = [];
}

static class IncursionSim
{
    const double OneStone = 0.7, TwoStones = 0.2;
    const double ApexWorth = 8;

    sealed class State
    {
        public int[] Chain = [], Tier = [];
        public bool[,] Door = new bool[0, 0];
        public bool[] Killed = [];
        public State Copy() => new() { Chain = (int[])Chain.Clone(), Tier = (int[])Tier.Clone(), Door = (bool[,])Door.Clone(), Killed = (bool[])Killed.Clone() };
    }

    sealed class Temple
    {
        public int N, Entrance, Apex;
        public bool[] Fixed = [];
        public bool[,] Near = new bool[0, 0];
        public int[] Y = [];
        public double[] Worth = [];
    }

    static double Shape(int chain, int tier) =>
        chain < 0 || tier <= 0 ? 0 : IncursionData.Chains[chain].Key == "Queen" ? 1
        : (IncursionData.Chains[chain].TopOnly ? new[] { 0, 0.1, 0.25, 1 } : [0, 0.4, 0.7, 1])[Math.Min(3, tier)];

    static bool[] Reach(Temple t, State s)
    {
        var seen = new bool[t.N];
        if (t.Entrance < 0)
        {
            return seen;
        }
        var stack = new Stack<int>();
        stack.Push(t.Entrance);
        seen[t.Entrance] = true;
        while (stack.Count > 0)
        {
            var at = stack.Pop();
            for (var i = 0; i < t.N; i++)
            {
                if (!seen[i] && s.Door[at, i])
                {
                    seen[i] = true;
                    stack.Push(i);
                }
            }
        }
        return seen;
    }

    static double RoomValue(Temple t, State s, int i) => i == t.Apex ? ApexWorth : s.Chain[i] < 0 ? 0 : t.Worth[s.Chain[i]] * Shape(s.Chain[i], s.Tier[i]);

        static int BestDoor(Temple t, State s, int me)
    {
        var reach = Reach(t, s);
        if (!reach[me])
        {
            var cost = new int[t.N];
            var first = new int[t.N];
            Array.Fill(cost, int.MaxValue);
            cost[me] = 0;
            var todo = new PriorityQueue<int, int>();
            todo.Enqueue(me, 0);
            while (todo.Count > 0)
            {
                var at = todo.Dequeue();
                for (var i = 0; i < t.N; i++)
                {
                    if (i == at || !t.Near[at, i])
                    {
                        continue;
                    }
                    var c = cost[at] + (s.Door[at, i] ? 0 : 1);
                    if (c < cost[i])
                    {
                        cost[i] = c;
                        first[i] = at == me ? i : first[at];
                        todo.Enqueue(i, c);
                    }
                }
            }
            int home = -1;
            for (var i = 0; i < t.N; i++)
            {
                if (reach[i] && cost[i] < int.MaxValue && (home < 0 || cost[i] < cost[home] || (cost[i] == cost[home] && t.Y[i] > t.Y[home])))
                {
                    home = i;
                }
            }
            return home < 0 || s.Door[me, first[home]] ? -1 : first[home];
        }
        int best = -1;
        double bestValue = -1;
        for (var i = 0; i < t.N; i++)
        {
            if (i != me && t.Near[me, i] && !s.Door[me, i] && !reach[i])
            {
                var v = i == t.Apex ? (ApexWorth * 10) + 5 : s.Chain[i] < 0 ? 0.5 : (t.Worth[s.Chain[i]] * 10) + s.Tier[i];
                if (v > bestValue)
                {
                    bestValue = v;
                    best = i;
                }
            }
        }
        return best;
    }

    static void SpendStones(Temple t, State s, int me, Random rng)
    {
        var roll = rng.NextDouble();
        var stones = roll < TwoStones ? 2 : roll < TwoStones + OneStone ? 1 : 0;
        for (var k = 0; k < stones; k++)
        {
            var door = BestDoor(t, s, me);
            if (door < 0)
            {
                return;
            }
            s.Door[me, door] = s.Door[door, me] = true;
        }
    }

        static double Final(Temple t, State s, Random rng, bool[]? topReached)
    {
        for (var i = 0; i < t.N; i++)
        {
            if (s.Chain[i] < 0 || IncursionData.Chains[s.Chain[i]].Key != "Nexus")
            {
                continue;
            }
            var around = Enumerable.Range(0, t.N).Where(j => j != i && t.Near[i, j] && s.Chain[j] >= 0 && s.Tier[j] < 3 && (s.Tier[i] >= 3 || s.Door[i, j])).ToList();
            var count = s.Tier[i] >= 3 ? around.Count : Math.Min(around.Count, s.Tier[i]);
            foreach (var j in around.OrderBy(_ => rng.Next()).Take(count))
            {
                s.Tier[j]++;
            }
        }
        var reach = Reach(t, s);
        for (var i = 0; i < t.N; i++)
        {
            if (!reach[i] || s.Chain[i] < 0 || IncursionData.Chains[s.Chain[i]].Key != "Explosives")
            {
                continue;
            }
            for (var keg = 0; keg < s.Tier[i]; keg++)
            {
                int from = -1, to = -1;
                double bestValue = 0;
                for (var a = 0; a < t.N; a++)
                {
                    for (var b = 0; b < t.N; b++)
                    {
                        if (reach[a] && !reach[b] && t.Near[a, b] && RoomValue(t, s, b) > bestValue)
                        {
                            bestValue = RoomValue(t, s, b);
                            from = a;
                            to = b;
                        }
                    }
                }
                if (to < 0)
                {
                    break;
                }
                s.Door[from, to] = s.Door[to, from] = true;
                reach = Reach(t, s);
            }
        }
        double total = 0;
        for (var i = 0; i < t.N; i++)
        {
            if (reach[i])
            {
                total += RoomValue(t, s, i);
                if (topReached is not null && s.Chain[i] >= 0 && s.Tier[i] >= 3)
                {
                    topReached[s.Chain[i]] = true;
                }
            }
        }
        return total;
    }

        static int Step(Temple t, State s, Random rng, int coming, HashSet<int> thisMap)
    {

        var open = Enumerable.Range(0, t.N).Where(i => !t.Fixed[i] && s.Tier[i] < 3 && !thisMap.Contains(i)).ToList();
        if (open.Count == 0)
        {
            return -1;
        }
        var me = open[rng.Next(open.Count)];
        var resident = new bool[IncursionData.Chains.Length];
        for (var i = 0; i < t.N; i++)
        {
            if (s.Chain[i] >= 0)
            {
                resident[s.Chain[i]] = true;
            }
        }
        var visitors = Enumerable.Range(0, IncursionData.Chains.Length).Where(c => !resident[c] && !s.Killed[c] && IncursionData.Chains[c].Key != "Queen").ToList();
        if (visitors.Count == 0)
        {
            return me;
        }
        var pool = open.Count;
        double Later(int c, int tier) => t.Worth[c] <= 0 ? 0 : IncursionPlanner.Expect(IncursionData.Chains[c], tier, coming, pool) * t.Worth[c] / Math.Max(1, IncursionPlanner.Worth(IncursionData.Chains[c]));
        if (s.Chain[me] >= 0)
        {
            var visitor = visitors[rng.Next(visitors.Count)];
            int up = IncursionPlanner.Up(s.Tier[me]), swap = IncursionPlanner.Swap(s.Tier[me]);
            if (Later(s.Chain[me], up) + (up == 3 ? 0.25 : 0) >= Later(visitor, swap))
            {
                s.Tier[me] = up;
                s.Killed[visitor] = true;
            }
            else
            {
                s.Killed[s.Chain[me]] = true;
                s.Chain[me] = visitor;
                s.Tier[me] = swap;
            }
        }
        else if (visitors.Count >= 2)
        {
            var a = visitors[rng.Next(visitors.Count)];
            int b;
            do
            {
                b = visitors[rng.Next(visitors.Count)];
            }
            while (b == a);
            var keep = Later(a, 1) >= Later(b, 1) ? a : b;
            s.Killed[keep == a ? b : a] = true;
            s.Chain[me] = keep;
            s.Tier[me] = 1;
        }
        SpendStones(t, s, me, rng);
        return me;
    }

        public static IncPlan Run(IncTemple temple, ISet<string> killed, List<(int Room, int Chain, int Tier, int Dead)> choices, int plays = 1500)
    {
        var chains = IncursionData.Chains;
        var t = new Temple
        {
            N = temple.Rooms.Count,
            Entrance = temple.Rooms.FindIndex(r => r.Name == "Entrance"),
            Apex = temple.Rooms.FindIndex(r => r.Name == "Apex of Atzoatl"),
            Fixed = [.. temple.Rooms.Select(r => r.Fixed)],
            Y = [.. temple.Rooms.Select(r => r.Y)],
            Worth = [.. chains.Select(c => (double)IncursionPlanner.Worth(c))],
        };
        t.Near = new bool[t.N, t.N];
        var start = new State { Chain = [.. temple.Rooms.Select(r => r.Chain is null ? -1 : Array.IndexOf(chains, r.Chain))], Tier = [.. temple.Rooms.Select(r => r.Tier)], Door = new bool[t.N, t.N], Killed = [.. chains.Select(c => killed.Contains(c.Key))] };
        foreach (var (a, b) in temple.Next)
        {
            t.Near[a, b] = t.Near[b, a] = true;
        }
        foreach (var (a, b) in temple.Doors)
        {
            start.Door[a, b] = start.Door[b, a] = true;
        }
        var left = temple.Remaining < 0 ? 12 : temple.Remaining;
        var rng = new Random(12345);

        var perMap = IncursionPlanner.Own.TryGetValue("_perMap", out var pm) && pm is 3 or 4 ? pm : 4;
        var joined = new int[choices.Count];
        var values = new double[choices.Count];
        var topCount = new int[choices.Count][];
        for (var c = 0; c < choices.Count; c++)
        {
            topCount[c] = new int[chains.Length];
            double sum = 0;
            for (var p = 0; p < plays; p++)
            {
                var s = start.Copy();
                var (room, chain, tier, dead) = choices[c];
                s.Chain[room] = chain;
                s.Tier[room] = tier;
                if (dead >= 0)
                {
                    s.Killed[dead] = true;
                }
                SpendStones(t, s, room, rng);
                var thisMap = new HashSet<int> { room };
                for (var i = left - 1; i > 0; i--)
                {
                    if ((12 - i) % perMap == 0)
                    {
                        thisMap.Clear();
                    }
                    thisMap.Add(Step(t, s, rng, i - 1, thisMap));
                }
                var top = new bool[chains.Length];
                sum += Final(t, s, rng, top);
                if (Reach(t, s)[room])
                {
                    joined[c]++;
                }
                for (var k = 0; k < chains.Length; k++)
                {
                    if (top[k])
                    {
                        topCount[c][k]++;
                    }
                }
            }
            values[c] = sum / plays;
        }
        var best = choices.Count == 0 ? -1 : Array.IndexOf(values, values.Max());

        double expected = best >= 0 ? values[best] : 0;
        var counts = best >= 0 ? topCount[best] : new int[chains.Length];
        if (best < 0)
        {
            double sum = 0;
            for (var p = 0; p < plays; p++)
            {
                var s = start.Copy();
                var thisMap = new HashSet<int>();
                for (var i = left; i > 0; i--)
                {
                    if ((12 - i) % perMap == 0)
                    {
                        thisMap.Clear();
                    }
                    thisMap.Add(Step(t, s, rng, i - 1, thisMap));
                }
                var top = new bool[chains.Length];
                sum += Final(t, s, rng, top);
                for (var k = 0; k < chains.Length; k++)
                {
                    if (top[k])
                    {
                        counts[k]++;
                    }
                }
            }
            expected = sum / plays;
        }
        var odds = Enumerable.Range(0, chains.Length).Where(k => counts[k] * 100 / plays >= 3 && t.Worth[k] >= 5)
            .OrderByDescending(k => t.Worth[k]).ThenByDescending(k => counts[k]).Take(7).Select(k => (chains[k].Rooms[2], counts[k] * 100 / plays)).ToList();

        var here = temple.Rooms.Where(r => r.Chain is not null).Select(r => r.Chain!.Key).ToHashSet();
        var protect = chains.Where(c => IncursionPlanner.Worth(c) >= 8 && c.Key != "Queen" && !here.Contains(c.Key) && !killed.Contains(c.Key))
            .Select(c => $"{c.Architect} ({c.Rooms[2]})").ToList();
        return new IncPlan(values, odds, protect, DoorsNeeded(temple, t, start), "", expected) { Joined = [.. joined.Select(n => n * 100 / Math.Max(1, plays))] };
    }

        internal static List<(int Door, double Mean, double Error)> CompareDoors(IncTemple temple, ISet<string> killed, (int Room, int Chain, int Tier, int Dead) choice, int plays = 3000)
    {
        var chains = IncursionData.Chains;
        var t = new Temple
        {
            N = temple.Rooms.Count,
            Entrance = temple.Rooms.FindIndex(r => r.Name == "Entrance"),
            Apex = temple.Rooms.FindIndex(r => r.Name == "Apex of Atzoatl"),
            Fixed = [.. temple.Rooms.Select(r => r.Fixed)],
            Y = [.. temple.Rooms.Select(r => r.Y)],
            Worth = [.. chains.Select(c => (double)IncursionPlanner.Worth(c))],
        };
        t.Near = new bool[t.N, t.N];
        var start = new State { Chain = [.. temple.Rooms.Select(r => r.Chain is null ? -1 : Array.IndexOf(chains, r.Chain))], Tier = [.. temple.Rooms.Select(r => r.Tier)], Door = new bool[t.N, t.N], Killed = [.. chains.Select(c => killed.Contains(c.Key))] };
        foreach (var (a, b) in temple.Next) { t.Near[a, b] = t.Near[b, a] = true; }
        foreach (var (a, b) in temple.Doors) { start.Door[a, b] = start.Door[b, a] = true; }
        var left = temple.Remaining < 0 ? 12 : temple.Remaining;
        var result = new List<(int, double, double)>();
        for (var d = 0; d < t.N; d++)
        {
            if (d == choice.Room || !t.Near[choice.Room, d] || start.Door[choice.Room, d])
            {
                continue;
            }
            var rng = new Random(777);
            double sum = 0, sq = 0;
            for (var p = 0; p < plays; p++)
            {
                var s = start.Copy();
                s.Chain[choice.Room] = choice.Chain;
                s.Tier[choice.Room] = choice.Tier;
                if (choice.Dead >= 0) { s.Killed[choice.Dead] = true; }
                s.Door[choice.Room, d] = s.Door[d, choice.Room] = true;
                var thisMap = new HashSet<int> { choice.Room };
                for (var i = left - 1; i > 0; i--)
                {
                    if ((12 - i) % 4 == 0) { thisMap.Clear(); }
                    thisMap.Add(Step(t, s, rng, i - 1, thisMap));
                }
                var v = Final(t, s, rng, null);
                sum += v;
                sq += v * v;
            }
            var mean = sum / plays;
            result.Add((d, mean, Math.Sqrt(Math.Max(0, (sq / plays) - (mean * mean)) / plays)));
        }
        return result;
    }

        static List<string> DoorsNeeded(IncTemple temple, Temple t, State s)
    {
        if (t.Entrance < 0)
        {
            return [];
        }
        var cost = new int[t.N];
        var from = new int[t.N];
        Array.Fill(cost, int.MaxValue);
        Array.Fill(from, -1);
        cost[t.Entrance] = 0;
        var todo = new PriorityQueue<int, int>();
        todo.Enqueue(t.Entrance, 0);
        while (todo.Count > 0)
        {
            var at = todo.Dequeue();
            for (var i = 0; i < t.N; i++)
            {
                if (i == at || !t.Near[at, i])
                {
                    continue;
                }
                var c = cost[at] + (s.Door[at, i] ? 0 : 1);
                if (c < cost[i])
                {
                    cost[i] = c;
                    from[i] = at;
                    todo.Enqueue(i, c);
                }
            }
        }
        var uses = new Dictionary<(int, int), double>();
        for (var i = 0; i < t.N; i++)
        {
            var value = i == t.Apex ? ApexWorth : s.Chain[i] < 0 ? 0 : t.Worth[s.Chain[i]];
            if (value < 5 && i != t.Apex)
            {
                continue;
            }
            for (var at = i; from[at] >= 0; at = from[at])
            {
                if (!s.Door[at, from[at]])
                {
                    var key = (Math.Min(at, from[at]), Math.Max(at, from[at]));
                    uses[key] = uses.GetValueOrDefault(key) + value;
                }
            }
        }
        return [.. uses.OrderByDescending(u => u.Value).Take(6).Select(u => $"{temple.Rooms[u.Key.Item1].Name} to {temple.Rooms[u.Key.Item2].Name}")];
    }
}
