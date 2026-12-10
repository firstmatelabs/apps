// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Drawing.Imaging;
using System.Text.RegularExpressions;
using Windows.Graphics.Imaging;
using Windows.Media.Ocr;

namespace LabMate;

sealed record IncChain(string Key, string Architect, string[] Rooms, int Worth, bool TopOnly, string Gives);

sealed record IncRoom(string Name, IncChain? Chain, int Tier, int X, int Y)
{
    public bool Fixed => Name is "Entrance" or "Apex of Atzoatl";
}

sealed record IncArchitect(IncChain Chain, Rectangle Where, string Says);

sealed class IncTemple
{
    public List<IncRoom> Rooms = [];
    public HashSet<(int A, int B)> Doors = [];
    public HashSet<(int A, int B)> Next = [];
    public Rectangle Title;
    public List<(Point At, bool Open)> Seals = [];
    public Point SealCentre;
    public int Remaining = -1;
    public IncRoom? Offered;
    public List<IncArchitect> Architects = [];
    public bool Has(int a, int b) => Doors.Contains((Math.Min(a, b), Math.Max(a, b)));
}

static class IncursionData
{

    public static readonly IncChain[] Chains =
    [
        new("Corruption", "Paquate", ["Corruption Chamber", "Catalyst of Corruption", "Locus of Corruption"], 7, true, "Altar of Corruption: corrupts an already corrupted item a second time; makes Atziri harder, more Soul Cores"),
        new("Gems", "Zalatl", ["Gemcutter's Workshop", "Department of Thaumaturgy", "Doryani's Institute"], 6, true, "Lapidary Lens: corrupts an already corrupted gem a second time, and can destroy it"),
        new("Queen", "Xipocado", ["Cradle of Creation", "Cradle of Creation", "Cradle of Creation"], 10, false, "at any tier: level 84 temple, Uber Atziri, stronger rooms, upgraded temple uniques"),
        new("Sacrifice", "Ahuana", ["Sacrificial Chamber", "Hall of Offerings", "Apex of Ascension"], 7, false, "sacrifice a unique: tier 3 gives several back by its value"),
        new("Nexus", "Quipolatl", ["Shrine of Empowerment", "Sanctum of Unity", "Temple Nexus"], 7, false, "upgrades the rooms next to it when the temple opens; more Soul Cores"),
        new("Vault", "Estazunti", ["Vault", "Treasury", "Wealth of the Vaal"], 7, false, "currency chests"),
        new("Maps", "Uromoti", ["Surveyor's Study", "Office of Cartography", "Atlas of Worlds"], 7, false, "rare corrupted maps, a device that corrupts maps twice; tier 3: architects drop a Thread"),
        new("Legion", "Opiloti", ["Hall of Mettle", "Hall of Heroes", "Hall of Legends"], 6, false, "a Timeless Monolith"),
        new("Industry", "Jiquani", ["Workshop", "Engineering Department", "Factory"], 6, false, "20/40/60% more Atlas drops in the temple; more Soul Cores"),
        new("Breach", "Zilquapa", ["Anomaly Research Lab", "Breach Containment Chamber", "House of the Others"], 6, false, "Unstable Breaches, bigger and faster at tier 2 and 3"),
        new("Strongbox", "Zantipi", ["Strongbox Chamber", "Hall of Locks", "Court of Sealed Death"], 5, false, "strongboxes"),
        new("Hoard", "Juatalotli", ["Storage Room", "Warehouses", "Museum of Artefacts"], 5, false, "item chests; tier 3 can hold Soul Catcher"),
        new("Guild", "Azcapa", ["Jeweller's Workshop", "Jewellery Forge", "Glittering Halls"], 4, false, "jewellery chests, 12/24/36% rarity"),
        new("War", "Cholotl", ["Guardhouse", "Barracks", "Hall of War"], 5, false, "10/20/30% pack size"),
        new("Explosives", "Hayoxi", ["Explosives Room", "Demolition Lab", "Shrine of Unmaking"], 4, false, "kegs that open missed doors, sealed coffers"),
        new("Torment", "Tzamoto", ["Torment Cells", "Torture Cages", "Sadist's Den"], 4, false, "tormented spirits; the most extra Soul Cores, and a harder Atziri"),
        new("Iron", "Atmohua", ["Armourer's Workshop", "Armoury", "Chamber of Iron"], 3, false, "armour chests, tougher monsters"),
        new("Arena", "Ticaba", ["Sparring Room", "Arena of Valour", "Hall of Champions"], 3, false, "weapon chests, monster crits"),
        new("Swarm", "Citaqualotl", ["Hatchery", "Automaton Lab", "Hybridisation Chamber"], 2, false, "more monster damage"),
        new("Flesh", "Guatelitzi", ["Pools of Restoration", "Sanctum of Vitality", "Sanctum of Immortality"], 2, false, "monsters regenerate"),
        new("Fortifications", "Matatl", ["Trap Workshop", "Temple Defense Workshop", "Defense Research Lab"], 2, false, "traps"),
        new("Forge", "Puhuarte", ["Flame Workshop", "Royal Forge", "Crucible of Flame"], 2, false, "fire monsters and boss"),
        new("Power", "Xopec", ["Lightning Workshop", "Grand Reactor", "Conduit of Lightning"], 2, false, "lightning monsters and boss"),
        new("Toxins", "Tacati", ["Poison Garden", "Cultivar Chamber", "Toxic Grove"], 1, false, "caustic plants"),
        new("Storms", "Topotante", ["Tempest Generator", "Hurricane Engine", "Storm of Corruption"], 1, false, "tempests; at tier 3 they may corrupt Atziri's drops"),
    ];

    public static readonly string[] Plain = ["Entrance", "Apex of Atzoatl", "Antechamber", "Banquet Hall", "Cellar", "Chasm", "Cloister", "Halls", "Passageways", "Pits", "Tombs", "Tunnels"];

        public static string Norm(string s) =>
        new([.. s.ToUpperInvariant().Replace('0', 'O').Replace('1', 'I').Replace('5', 'S').Replace('8', 'B').Where(char.IsLetter)]);

    static int Distance(string a, string b)
    {
        var d = new int[a.Length + 1, b.Length + 1];
        for (var i = 0; i <= a.Length; i++) d[i, 0] = i;
        for (var j = 0; j <= b.Length; j++) d[0, j] = j;
        for (var i = 1; i <= a.Length; i++)
        {
            for (var j = 1; j <= b.Length; j++)
            {
                d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + (a[i - 1] == b[j - 1] ? 0 : 1));
            }
        }
        return d[a.Length, b.Length];
    }

        public static bool Like(string read, string name)
    {
        string r = Norm(read), n = Norm(name);
        return n.Length > 0 && Math.Abs(r.Length - n.Length) <= 2 && Distance(r, n) <= Math.Max(1, n.Length / 6);
    }

        public static (string Name, IncChain? Chain, int Tier)? Room(string read)
    {
        foreach (var c in Chains)
        {
            for (var t = 2; t >= 0; t--)
            {
                if (Like(read, c.Rooms[t]))
                {
                    return (c.Rooms[t], c, t + 1);
                }
            }
        }
        foreach (var p in Plain)
        {
            if (Like(read, p))
            {
                return (p, null, 0);
            }
        }
        return null;
    }

    public static IncChain? Architect(string read)
    {
        var first = read.Split(',', ' ')[0];

        return Like(first, "Mazcotl") ? Chains.First(c => c.Key == "Sacrifice") : Chains.FirstOrDefault(c => Like(first, c.Architect));
    }
}

static class IncursionReader
{
    static readonly OcrEngine? Engine = OcrEngine.TryCreateFromLanguage(new Windows.Globalization.Language("en-US")) ?? OcrEngine.TryCreateFromUserProfileLanguages();

    internal sealed record Line(string Text, Rectangle Box);

        internal static List<Line> Lines(Bitmap picture) => Engine is null ? [] : ReadLines(picture);

    static List<Line> ReadLines(Bitmap picture)
    {
        using var stream = new MemoryStream();
        picture.Save(stream, ImageFormat.Png);
        stream.Position = 0;
        var decoder = BitmapDecoder.CreateAsync(stream.AsRandomAccessStream()).AsTask().GetAwaiter().GetResult();
        using var soft = decoder.GetSoftwareBitmapAsync(BitmapPixelFormat.Bgra8, BitmapAlphaMode.Premultiplied).AsTask().GetAwaiter().GetResult();
        var result = Engine!.RecognizeAsync(soft).AsTask().GetAwaiter().GetResult();
        var lines = new List<Line>();
        foreach (var l in result.Lines)
        {
            double x0 = l.Words.Min(w => w.BoundingRect.X), y0 = l.Words.Min(w => w.BoundingRect.Y);
            double x1 = l.Words.Max(w => w.BoundingRect.X + w.BoundingRect.Width), y1 = l.Words.Max(w => w.BoundingRect.Y + w.BoundingRect.Height);
            lines.Add(new Line(l.Text, Rectangle.FromLTRB((int)x0, (int)y0, (int)x1, (int)y1)));
        }
        return lines;
    }

        public static IncTemple? Read(Bitmap window)
    {
        if (Engine is null || window.Height < 600)
        {
            return null;
        }

        var zoom = window.Height < 1300 ? 2 : 1;
        using var big = zoom == 1 ? null : new Bitmap(window, window.Width * zoom, window.Height * zoom);
        var lines = ReadLines(big ?? window).Select(l => l with { Box = new Rectangle(l.Box.X / zoom, l.Box.Y / zoom, l.Box.Width / zoom, l.Box.Height / zoom) }).ToList();
        var k = window.Height / 1440.0;
        var temple = new IncTemple();
        var named = new List<(string Name, IncChain? Chain, int Tier, Rectangle Box)>();
        var architects = new List<(IncChain Chain, Rectangle Box)>();
        var says = new List<(string What, Rectangle Box)>();
        foreach (var l in lines)
        {
            var up = l.Text.ToUpperInvariant();
            var left = Regex.Match(up, @"(\d+)\s+INCURSIONS?\s+REMAIN");
            if (left.Success)
            {
                temple.Remaining = int.Parse(left.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
                continue;
            }
            if (up.Contains("ARCHITECT", StringComparison.Ordinal))
            {
                if (IncursionData.Architect(l.Text) is { } who)
                {
                    architects.Add((who, l.Box));
                }
                continue;
            }
            if (up.Contains("UPGRADE", StringComparison.Ordinal) || up.Contains("CHANGE", StringComparison.Ordinal))
            {
                says.Add((up.Contains("UPGRADE", StringComparison.Ordinal) ? "upgrade" : "change", l.Box));
                continue;
            }
            if (IncursionData.Room(l.Text) is { } room)
            {
                named.Add((room.Name, room.Chain, room.Tier, l.Box));
            }
        }

        foreach (var g in named.GroupBy(n => n.Name))
        {
            var tile = g.OrderBy(n => n.Box.Height).First();

            var at = new IncRoom(tile.Name, tile.Chain, tile.Tier, tile.Box.X + (tile.Box.Width / 2), tile.Box.Y + (tile.Box.Height / 2) - (int)(35 * k));
            if (g.Count() > 1 && g.Max(n => n.Box.Height) >= tile.Box.Height * 1.25)
            {
                temple.Offered = at;
                temple.Title = g.OrderByDescending(n => n.Box.Height).First().Box;
            }
            temple.Rooms.Add(at);
        }
        if (temple.Remaining < 0 && temple.Rooms.Count < 8)
        {
            return null;
        }

        if (temple.Offered is null && architects.Count > 0)
        {
            var title = named.Where(n => n.Box.Height >= 26 * k).OrderByDescending(n => n.Box.Height).FirstOrDefault();
            if (title.Name is not null)
            {
                temple.Title = title.Box;
                temple.Offered = temple.Rooms.FirstOrDefault(r => r.Name == title.Name) ?? new IncRoom(title.Name, title.Chain, title.Tier, 0, 0);
            }
        }
        foreach (var (chain, box) in architects)
        {

            var say = says.Where(s => s.Box.Y > box.Y && s.Box.Y < box.Y + (70 * k) && Math.Abs((s.Box.X + (s.Box.Width / 2)) - (box.X + (box.Width / 2))) < 220 * k)
                .OrderBy(s => s.Box.Y).Select(s => s.What).FirstOrDefault() ?? "";
            temple.Architects.Add(new IncArchitect(chain, box, say));
        }
        Neighbours(temple, k);
        Doors(temple, window);
        Seals(temple, window, k);
        return temple;
    }

        static void Seals(IncTemple t, Bitmap window, double k)
    {
        if (t.Title.Width == 0)
        {
            return;
        }
        int cx = t.Title.X + (t.Title.Width / 2), cy = t.Title.Y + (t.Title.Height / 2) + (int)(200 * k);
        int rx = (int)(190 * k), ry = (int)(150 * k), step = Math.Max(1, (int)Math.Round(2 * k));
        var hits = new List<(int X, int Y, bool Green)>();
        for (var y = Math.Max(0, cy - ry); y < Math.Min(window.Height, cy + ry); y += step)
        {
            for (var x = Math.Max(0, cx - rx); x < Math.Min(window.Width, cx + rx); x += step)
            {
                var c = window.GetPixel(x, y);
                if (c.R > 170 && c.G < 70 && c.B < 70)
                {
                    hits.Add((x, y, false));
                }
                else if (c.G > 150 && c.R < 130 && c.B < 120 && c.G > c.R + 50)
                {
                    hits.Add((x, y, true));
                }
            }
        }

        var groups = new List<(double X, double Y, int N, int Green)>();
        foreach (var (x, y, green) in hits)
        {
            var i = groups.FindIndex(g => Math.Abs(g.X - x) < 14 * k && Math.Abs(g.Y - y) < 14 * k);
            if (i < 0)
            {
                groups.Add((x, y, 1, green ? 1 : 0));
            }
            else
            {
                var g = groups[i];
                groups[i] = (((g.X * g.N) + x) / (g.N + 1), ((g.Y * g.N) + y) / (g.N + 1), g.N + 1, g.Green + (green ? 1 : 0));
            }
        }

        var seals = groups.Where(g => g.N >= 6 && (g.Green * 10 <= g.N || g.Green * 10 >= g.N * 9)
            && !groups.Any(o => o != g && o.N >= 3 && (o.Green * 2 > o.N) != (g.Green * 2 > g.N) && Math.Abs(o.X - g.X) < 30 * k && Math.Abs(o.Y - g.Y) < 30 * k)
            && Math.Sqrt(Math.Pow(g.X - cx, 2) + Math.Pow(g.Y - cy, 2)) > 45 * k).ToList();
        if (seals.Count < 2)
        {
            return;
        }
        t.Seals = [.. seals.Select(g => (new Point((int)g.X, (int)g.Y), g.Green * 2 > g.N))];
        t.SealCentre = new Point((int)seals.Average(g => g.X), (int)seals.Average(g => g.Y));
    }

        static void Neighbours(IncTemple t, double k)
    {
        var p = 283 * k;
        for (var a = 0; a < t.Rooms.Count; a++)
        {
            for (var b = a + 1; b < t.Rooms.Count; b++)
            {
                double dx = Math.Abs(t.Rooms[a].X - t.Rooms[b].X), dy = Math.Abs(t.Rooms[a].Y - t.Rooms[b].Y);
                if ((dy < 0.3 * p && dx > 0.7 * p && dx < 1.3 * p) || (dy > 0.3 * p && dy < 0.75 * p && dx > 0.3 * p && dx < 0.7 * p))
                {
                    t.Next.Add((a, b));
                }
            }
        }
    }

        static void Doors(IncTemple t, Bitmap window)
    {
        foreach (var (a, b) in t.Next)
        {
            double ax = t.Rooms[a].X, ay = t.Rooms[a].Y, dx = t.Rooms[b].X - ax, dy = t.Rooms[b].Y - ay;
            var length = Math.Sqrt((dx * dx) + (dy * dy));
            double px = -dy / length, py = dx / length, best = 0;
            var reach = (int)(14 * window.Height / 1440.0);
            for (var o = -reach; o <= reach; o += 2)
            {
                int bright = 0, all = 0;
                for (var i = 44; i <= 56; i++)
                {
                    int x = (int)(ax + (dx * i / 100.0) + (px * o)), y = (int)(ay + (dy * i / 100.0) + (py * o));
                    if (x < 0 || y < 0 || x >= window.Width || y >= window.Height)
                    {
                        continue;
                    }
                    var c = window.GetPixel(x, y);
                    all++;
                    if (c.R > 190 && c.G > 150 && c.R > c.B + 40)
                    {
                        bright++;
                    }
                }
                best = Math.Max(best, all == 0 ? 0 : (double)bright / all);
            }
            if (best >= 0.6)
            {
                t.Doors.Add((a, b));
            }
        }
    }
}

sealed record IncOption(string Kill, string Result, double Score);

sealed record IncAdvice(string Headline, string Why, string Door, Rectangle KillBox, List<IncOption> Options)
{
        public Point[] DoorRooms { get; init; } = [];

        public Point DoorSeal { get; init; }
    public IncPlan? Plan { get; init; }
}

static class IncursionPlanner
{
    public static readonly Dictionary<string, int> Own = [];

    public static int Worth(IncChain c) => Own.TryGetValue(c.Key, out var w) ? w : c.Worth;

        public static int PowerStruggle => Own.TryGetValue("_powerStruggle", out var p) ? p : 1;

        public static int Up(int tier) => Math.Min(3, tier + (PowerStruggle == 1 ? 2 : 1));

        public static int Swap(int tier) => PowerStruggle == 2 ? Math.Clamp(tier, 1, 3) : 1;

        public static double Expect(IncChain c, int tier, int coming, int pool)
    {
        double w = Worth(c);
        double[] shape = c.TopOnly ? [0, 0.1, 0.25, 1] : [0, 0.4, 0.7, 1];
        if (c.Key == "Queen" || tier >= 3)
        {
            return w;
        }
        var q = 1.0 / Math.Max(1, pool);
        var once = 1 - Math.Pow(1 - q, coming);
        var twice = coming < 2 ? 0 : once - (coming * q * Math.Pow(1 - q, coming - 1));
        if (PowerStruggle == 1)
        {
            return (once * w * shape[3]) + ((1 - once) * w * shape[tier]);
        }
        return tier == 2
            ? (once * w * shape[3]) + ((1 - once) * w * shape[2])
            : (twice * w * shape[3]) + ((once - twice) * w * shape[2]) + ((1 - once) * w * shape[1]);
    }

    static readonly Dictionary<string, IncAdvice> Decided = [];

        public static IncAdvice? Advise(IncTemple t, ISet<string>? killedSoFar = null)
    {
        var killed = killedSoFar ?? new HashSet<string>();
        if (t.Offered is not { } room || t.Architects.Count < 2)
        {
            return null;
        }
        var key = string.Join(",", t.Rooms.Select(r => r.Name + r.Tier)) + "|" + room.Name + "|" + t.Remaining + "|" + string.Join(",", t.Architects.Select(a => a.Chain.Key))
            + "|" + string.Join(",", killed.OrderBy(x => x)) + "|" + PowerStruggle + "|" + string.Join(",", Own.OrderBy(o => o.Key).Select(o => o.Key + o.Value));
        lock (Decided)
        {
            if (Decided.TryGetValue(key, out var kept))
            {

                var box = t.Architects.FirstOrDefault(a => kept.Headline.StartsWith("Kill " + a.Chain.Architect, StringComparison.Ordinal))?.Where ?? kept.KillBox;
                return kept with { KillBox = box };
            }
        }
        var made = Decide(t, killed, room);
        if (made is not null)
        {
            lock (Decided)
            {
                if (Decided.Count > 40)
                {
                    Decided.Clear();
                }
                Decided[key] = made;
            }
        }
        return made;
    }

    static IncAdvice? Decide(IncTemple t, ISet<string> killed, IncRoom room)
    {
        var me = t.Rooms.IndexOf(room);
        int Index(IncChain c) => Array.IndexOf(IncursionData.Chains, c);

        var options = new List<(IncArchitect Kill, string Result, IncChain Becomes, int Tier)>();
        var resident = t.Architects.FirstOrDefault(a => a.Chain == room.Chain);
        if (room.Chain is not null && resident is not null)
        {
            var visitor = t.Architects.First(a => a != resident);
            int up = Up(room.Tier), swap = Swap(room.Tier);
            options.Add((visitor, $"upgrade to {room.Chain.Rooms[up - 1]} (tier {up})", room.Chain, up));
            options.Add((resident, $"change to {visitor.Chain.Rooms[swap - 1]} (tier {swap})", visitor.Chain, swap));
        }
        else
        {
            IncArchitect a = t.Architects[0], b = t.Architects[1];
            options.Add((a, $"build {b.Chain.Rooms[0]} (tier 1)", b.Chain, 1));
            options.Add((b, $"build {a.Chain.Rooms[0]} (tier 1)", a.Chain, 1));
        }

        var plan = me < 0 ? null : IncursionSim.Run(t, killed, [.. options.Select(o => (me, Index(o.Becomes), o.Tier, Index(o.Kill.Chain)))]);
        var scores = plan?.Values ?? [.. options.Select(o => Expect(o.Becomes, o.Tier, Math.Max(0, t.Remaining - 1), 8))];
        var bestAt = Array.IndexOf(scores, scores.Max());

        var close = Math.Abs(scores[0] - scores[1]) < Math.Max(0.5, 0.03 * scores.Max());
        if (close)
        {
            bestAt = Worth(options[0].Becomes) != Worth(options[1].Becomes) ? (Worth(options[0].Becomes) > Worth(options[1].Becomes) ? 0 : 1)
                : string.CompareOrdinal(options[0].Kill.Chain.Architect, options[1].Kill.Chain.Architect) <= 0 ? 0 : 1;
        }
        var best = options[bestAt];
        var other = options[1 - bestAt];
        var gap = Math.Round(scores[bestAt] - scores[1 - bestAt], 1);
        var why = best.Result.StartsWith("upgrade", StringComparison.Ordinal)
            ? $"{best.Becomes.Rooms[2]} line: {best.Becomes.Gives}. Played out to the end, the temple is worth {gap} more this way than with {other.Becomes.Rooms[0]}"
            : $"{best.Becomes.Rooms[2]} line: {best.Becomes.Gives}. Played out to the end, the temple is worth {gap} more than keeping {(room.Chain is null ? other.Becomes.Rooms[0] : room.Name)}";
        if (Worth(best.Kill.Chain) >= 8 && !t.Rooms.Any(r => r.Chain == best.Kill.Chain))
        {
            why += $". {best.Kill.Chain.Architect} ({best.Kill.Chain.Rooms[2]}) is then gone for this temple";
        }

        var risk = "";
        if (plan is { Joined.Length: > 0 } pj && Worth(best.Becomes) >= 6 && pj.Joined[bestAt] < 60)
        {
            risk = $"Risk: {best.Becomes.Rooms[Math.Max(0, best.Tier - 1)]} ends joined to the Entrance in only {pj.Joined[bestAt]}% of play-outs. Spend Stones of Passage on its doors";
            why += ". " + risk;
        }

        var tip = Worth(best.Becomes) >= 9 && best.Tier < 3 && best.Becomes.Key != "Queen"
            ? $"After this one, don't talk to Alva again in this map: {best.Becomes.Rooms[best.Tier - 1]} can't come up twice in one map, so save your other incursions for the next map"
            : "";
        var doorText = PlayedDoor(t, room, killed, (me, Index(best.Becomes), best.Tier, Index(best.Kill.Chain)));
        var doorTo = doorText.StartsWith("Stone of Passage", StringComparison.Ordinal)
            ? t.Rooms.FirstOrDefault(r => r != room && doorText.Contains(", to " + r.Name + " (", StringComparison.Ordinal) || doorText.EndsWith(", to " + r.Name, StringComparison.Ordinal))
            : null;
        Point[] doorRooms = doorTo is null ? [] : [new Point(room.X, room.Y), new Point(doorTo.X, doorTo.Y)];
        var doorSeal = doorTo is null ? Point.Empty : SealFor(t, room, doorTo);
        if (close)
        {
            why = Worth(best.Becomes) > Worth(other.Becomes)
                ? $"Either kill is fine: played out to the end, both leave the temple about the same. {best.Becomes.Rooms[Math.Max(0, best.Tier - 1)]} is picked because its line is worth more to you"
                : "Either kill is fine: played out to the end, both leave the temple about the same, and both rooms are worth the same to you";
        }
        return new IncAdvice($"Kill {best.Kill.Chain.Architect}: {best.Result}" + (close ? " (close call)" : ""), why, doorText, best.Kill.Where,
            [.. options.Select((o, i) => new IncOption(o.Kill.Chain.Architect, o.Result, Math.Round(scores[i], 1)))]) { Plan = plan is null ? null : plan with { Tip = tip }, DoorRooms = doorRooms, DoorSeal = doorSeal };
    }

    static readonly Dictionary<string, string> DoorKnown = [];

        static Point SealFor(IncTemple t, IncRoom room, IncRoom to)
    {
        var me = t.Rooms.IndexOf(room);
        if (t.Seals.Count < 2 || me < 0)
        {
            return Point.Empty;
        }
        var near = Enumerable.Range(0, t.Rooms.Count).Where(i => i != me && t.Next.Contains((Math.Min(i, me), Math.Max(i, me)))).ToList();
        if (near.Count != t.Seals.Count || !near.Contains(t.Rooms.IndexOf(to)))
        {
            return Point.Empty;
        }
        double halfStep = Math.Max(1, t.Rooms.Where(r => Math.Abs(r.Y - room.Y) > 40).Select(r => Math.Abs(r.X - room.X)).DefaultIfEmpty(141).Where(d => d > 40).DefaultIfEmpty(141).Min());
        double rowStep = Math.Max(1, t.Rooms.Select(r => Math.Abs(r.Y - room.Y)).Where(d => d > 40).DefaultIfEmpty(140).Min());
        double Slant(int i)
        {
            double bx = Math.Round((t.Rooms[i].X - room.X) / halfStep), by = Math.Round((t.Rooms[i].Y - room.Y) / rowStep);
            return Math.Atan2((-0.6653 * bx) + (1.2495 * by), (0.7467 * bx) + (1.4108 * by));
        }
        double Angle(Point p) => Math.Atan2(p.Y - t.SealCentre.Y, p.X - t.SealCentre.X);
        var n = near.OrderBy(Slant).ToList();
        var s = t.Seals.OrderBy(x => Angle(x.At)).ToList();
        var best = -1;
        var bestCost = double.MaxValue;
        for (var turn = 0; turn < s.Count; turn++)
        {
            double cost = 0;
            for (var i = 0; i < n.Count; i++)
            {
                var d = Math.Abs(Slant(n[i]) - Angle(s[(i + turn) % s.Count].At));
                cost += Math.Min(d, (2 * Math.PI) - d);
            }
            if (cost < bestCost)
            {
                bestCost = cost;
                best = turn;
            }
        }
        var at = n.IndexOf(t.Rooms.IndexOf(to));
        return best < 0 || bestCost / n.Count > 0.6 ? Point.Empty : s[(at + best) % s.Count].At;
    }

        static string PlayedDoor(IncTemple t, IncRoom room, ISet<string> killed, (int Room, int Chain, int Tier, int Dead) choice)
    {

        var key = string.Join(",", t.Rooms.Select(r => r.Name + r.Tier)) + "|" + t.Remaining + "|" + choice + "|" + string.Join(",", killed) + "|" + PowerStruggle;
        lock (DoorKnown)
        {
            if (DoorKnown.TryGetValue(key, out var have))
            {
                return have;
            }
        }
        var rule = Door(t, room);
        var tried = choice.Room < 0 ? [] : IncursionSim.CompareDoors(t, killed, choice, 1500).OrderByDescending(d => d.Mean).ToList();
        var answer = rule;
        if (tried.Count >= 2 && tried[0].Mean - tried[1].Mean > 3 * Math.Max(tried[0].Error, tried[1].Error))
        {
            var to = t.Rooms[tried[0].Door];
            answer = $"Stone of Passage: open the door {Way(t, room, tried[0].Door)} (played out, the temple ends {tried[0].Mean - tried[1].Mean:0.0} better than with any other door)";
        }
        lock (DoorKnown)
        {
            if (DoorKnown.Count > 50)
            {
                DoorKnown.Clear();
            }
            DoorKnown[key] = answer;
        }
        return answer;
    }

    static string Way(IncTemple t, IncRoom room, int to)
    {
        int dx = t.Rooms[to].X - room.X, dy = t.Rooms[to].Y - room.Y;
        var side = Math.Abs(dy) < Math.Abs(dx) / 3 ? (dx < 0 ? "left" : "right") : (dy < 0 ? "up" : "down") + (dx < 0 ? "-left" : "-right");
        return $"{side}, to {t.Rooms[to].Name}";
    }

        public static IncPlan Outlook(IncTemple t, ISet<string>? killed = null) => IncursionSim.Run(t, killed ?? new HashSet<string>(), []);

        static string Door(IncTemple t, IncRoom room)
    {
        var me = t.Rooms.IndexOf(room);
        var entrance = t.Rooms.FindIndex(r => r.Name == "Entrance");
        if (me < 0 || entrance < 0)
        {
            return "";
        }
        var reach = new HashSet<int> { entrance };
        var queue = new Queue<int>([entrance]);
        while (queue.Count > 0)
        {
            var at = queue.Dequeue();
            for (var i = 0; i < t.Rooms.Count; i++)
            {
                if (!reach.Contains(i) && t.Has(at, i))
                {
                    reach.Add(i);
                    queue.Enqueue(i);
                }
            }
        }
        bool Near(int a, int b) => t.Next.Contains((Math.Min(a, b), Math.Max(a, b)));
        string Way(int to)
        {
            int dx = t.Rooms[to].X - room.X, dy = t.Rooms[to].Y - room.Y;
            var side = Math.Abs(dy) < Math.Abs(dx) / 3 ? (dx < 0 ? "left" : "right") : (dy < 0 ? "up" : "down") + (dx < 0 ? "-left" : "-right");
            return $"{side}, to {t.Rooms[to].Name}";
        }
        var neighbours = Enumerable.Range(0, t.Rooms.Count).Where(i => i != me && Near(me, i) && !t.Has(me, i)).ToList();
        if (!reach.Contains(me))
        {

            var cost = Enumerable.Repeat(int.MaxValue, t.Rooms.Count).ToArray();
            var first = new int[t.Rooms.Count];
            cost[me] = 0;
            var todo = new PriorityQueue<int, int>();
            todo.Enqueue(me, 0);
            while (todo.Count > 0)
            {
                var at = todo.Dequeue();
                for (var i = 0; i < t.Rooms.Count; i++)
                {
                    if (i == at || !Near(at, i))
                    {
                        continue;
                    }
                    var c = cost[at] + (t.Has(at, i) ? 0 : 1);
                    if (c < cost[i])
                    {
                        cost[i] = c;
                        first[i] = at == me ? i : first[at];
                        todo.Enqueue(i, c);
                    }
                }
            }
            var home = reach.Where(i => cost[i] < int.MaxValue).OrderBy(i => cost[i]).ThenByDescending(i => t.Rooms[i].Y).Select(i => (int?)i).FirstOrDefault();
            if (home is not { } target)
            {
                return "";
            }
            var hop = first[target];
            var note = cost[target] <= 1 ? "that joins this room to the Entrance" : $"the first of {cost[target]} doors between this room and the Entrance";
            return t.Has(me, hop) ? $"This room is {cost[target]} more door(s) from the Entrance, past {t.Rooms[hop].Name}: no door to open from here"
                : $"Stone of Passage: open the door {Way(hop)} ({note})";
        }
        var want = neighbours.Where(i => !reach.Contains(i)).OrderByDescending(i => t.Rooms[i].Chain is { } c ? Worth(c) * 10 + t.Rooms[i].Tier : t.Rooms[i].Name == "Apex of Atzoatl" ? 55 : 0).ToList();
        return want.Count == 0 ? "" : $"Stone of Passage: open the door {Way(want[0])}";
    }
}
