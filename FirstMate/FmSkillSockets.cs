// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Drawing;
using System.Drawing.Imaging;
using System.Text.Json;

namespace LabMate;

static class FmSkillSockets
{
    public enum Kind { Empty, Locked, Filled, Unknown }

    public sealed record Socket(int Slot, Kind Kind, string[]? Names, double Score, double Margin, string? Guess = null);

    public sealed record Row(int Y, Socket[] Sockets);

    public sealed class Sigs
    {
        public int N { get; init; }
        public double Disc { get; init; }
        public List<(string[] Names, float[] Fp)> Icons { get; } = new();

                public void AddLearned(string file)
        {
            try
            {
                if (!File.Exists(file))
                {
                    return;
                }
                using var doc = JsonDocument.Parse(File.ReadAllText(file));
                foreach (var i in doc.RootElement.EnumerateArray())
                {
                    var fp = i.GetProperty("fp").EnumerateArray().Select(x => (float)x.GetDouble()).ToArray();
                    if (fp.Length == N * N * 3)
                    {
                        Icons.Add((i.GetProperty("names").EnumerateArray().Select(x => x.GetString() ?? "").ToArray(), fp));
                    }
                }
            }
            catch (Exception e) when (e is IOException or JsonException or KeyNotFoundException or InvalidOperationException or UnauthorizedAccessException)
            {
            }
        }

        public static Sigs? Load(string file)
        {
            try
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(file));
                var r = doc.RootElement;
                var s = new Sigs { N = r.GetProperty("n").GetInt32(), Disc = r.GetProperty("disc").GetDouble() };
                foreach (var i in r.GetProperty("icons").EnumerateArray())
                {
                    s.Icons.Add((i.GetProperty("names").EnumerateArray().Select(x => x.GetString() ?? "").ToArray(),
                        i.GetProperty("fp").EnumerateArray().Select(x => (float)x.GetDouble()).ToArray()));
                }
                return s.Icons.Count > 0 ? s : null;
            }
            catch (Exception e) when (e is IOException or JsonException or KeyNotFoundException or InvalidOperationException or UnauthorizedAccessException)
            {
                return null;
            }
        }
    }

    public const double SureScore = 0.80, SureMargin = 0.10;

        public static Rectangle PanelBox(Rectangle g)
    {
        var h = g.Height;
        return Rectangle.Intersect(new Rectangle(g.Left, g.Top + (int)(0.07 * h), (int)(0.52 * h), (int)(0.78 * h)), g);
    }

        public static Rectangle TitleBox(Rectangle g)
    {
        var h = g.Height;
        return Rectangle.Intersect(new Rectangle(g.Left + (int)(0.20 * h), g.Top + (int)(0.048 * h), Math.Max(4, (int)(0.22 * h)), Math.Max(3, (int)(0.030 * h))), g);
    }

    public const double TitleGoldMin = 0.35;

        public static double TitleGold(Bitmap pic)
    {
        var p = new Px(pic);
        int gold = 0, all = 0;
        for (var y = 0; y < p.H; y++)
        {
            for (var x = 0; x < p.W; x++)
            {
                var (r, g, b) = p.At(x, y);
                all++;
                if (r > 120 && r - b > 45 && g > 80)
                {
                    gold++;
                }
            }
        }
        return all == 0 ? 0 : (double)gold / all;
    }

        public static Rectangle BarBox(Rectangle g)
    {
        var h = g.Height;
        return Rectangle.Intersect(new Rectangle(g.Left + (int)(0.594 * h), g.Top + (int)(0.20 * h), (int)(0.009 * h) + 1, (int)(0.57 * h)), g);
    }

        public static (bool Top, bool Bottom)? Thumb(Bitmap bar, int h)
    {
        var col = new int[bar.Height];
        for (var y = 0; y < bar.Height; y++)
        {
            for (var x = 0; x < bar.Width; x++)
            {
                var c = bar.GetPixel(x, y);
                col[y] = Math.Max(col[y], (c.R + c.G + c.B) / 3);
            }
        }
        int bestA = -1, bestB = -1, a = -1;
        for (var y = 0; y <= bar.Height; y++)
        {
            var on = y < bar.Height && col[y] > 70;
            if (on && a < 0)
            {
                a = y;
            }
            if (!on && a >= 0)
            {
                if (y - a > bestB - bestA)
                {
                    (bestA, bestB) = (a, y);
                }
                a = -1;
            }
        }
        if (bestA < 0 || bestB - bestA < 0.03 * h)
        {
            return null;
        }

        return (bestA <= (0.019 + 0.007) * h, bestB >= (0.550 - 0.007) * h);
    }

        public static Rectangle SkillsInPanel(int h) => new((int)(0.14 * h), 0, (int)(0.27 * h), (int)(0.72 * h));

    sealed class Px
    {
        public readonly int W, H;
        readonly byte[] d;
        readonly int stride;

        public Px(Bitmap b)
        {
            W = b.Width;
            H = b.Height;
            var bd = b.LockBits(new Rectangle(0, 0, W, H), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            stride = bd.Stride;
            d = new byte[stride * H];
            System.Runtime.InteropServices.Marshal.Copy(bd.Scan0, d, 0, d.Length);
            b.UnlockBits(bd);
        }

        public bool In(int x, int y) => x >= 0 && y >= 0 && x < W && y < H;

        public (int R, int G, int B) At(int x, int y)
        {
            var i = (y * stride) + (x * 3);
            return (d[i + 2], d[i + 1], d[i]);
        }

        public double Gray(int x, int y)
        {
            var (r, g, b) = At(x, y);
            return (r * 0.299) + (g * 0.587) + (b * 0.114);
        }
    }

        public static List<Row> Read(Bitmap panel, int h, Sigs? sigs)
    {
        var p = new Px(panel);
        var rows = new List<Row>();
        var ys = RowYs(p, h);
        var gain = Gain(p, h, ys);
        foreach (var y in ys)
        {
            var socks = new Socket[5];
            for (var i = 0; i < 5; i++)
            {
                var cx = (0.196 * h) + (i * 0.0737 * h);
                socks[i] = Classify(p, h, cx, y, i, sigs, gain);
            }
            rows.Add(new Row(y, socks));
        }
        return rows;
    }

        public static List<float[]?> IconSigs(Bitmap panel, int h, IEnumerable<Row> rows)
    {
        var p = new Px(panel);
        return rows.Select(r => IconSig(p, h, r.Y)).ToList();
    }

    static float[]? IconSig(Px p, int h, int rowY)
    {
        var size = 0.034 * h;
        var cx = 0.113 * h;
        var cy = rowY - (0.052 * h);
        var x0 = (int)(cx - (size / 2));
        var y0 = (int)(cy - (size / 2));
        var s = (int)size;
        if (x0 < 0 || y0 < 0 || x0 + s >= p.W || y0 + s >= p.H || s < 8)
        {
            return null;
        }
        var v = new float[8 * 8 * 3];
        for (var gy = 0; gy < 8; gy++)
        {
            for (var gx = 0; gx < 8; gx++)
            {
                double r = 0, g = 0, b = 0;
                var n = 0;
                for (var yy = y0 + (gy * s / 8); yy < y0 + ((gy + 1) * s / 8); yy++)
                {
                    for (var xx = x0 + (gx * s / 8); xx < x0 + ((gx + 1) * s / 8); xx++)
                    {
                        var (pr, pg, pb) = p.At(xx, yy);
                        r += pr;
                        g += pg;
                        b += pb;
                        n++;
                    }
                }
                var i = ((gy * 8) + gx) * 3;
                v[i] = (float)(r / Math.Max(1, n));
                v[i + 1] = (float)(g / Math.Max(1, n));
                v[i + 2] = (float)(b / Math.Max(1, n));
            }
        }
        return v;
    }

        public static double IconDiff(float[] a, float[] b) => a.Zip(b, (x, y) => Math.Abs(x - y)).Average();

        public static int WindowRows(Bitmap panel, int h)
    {
        var rows = Read(panel, h, null);
        return rows.Count(r => r.Sockets.Count(x => x.Kind != Kind.Locked) >= 1);
    }

    static List<int> RowYs(Px p, int h)
    {
        var cx = 0.111 * h;
        var scored = new List<(int Y, double S)>();
        for (var y = (int)(0.08 * h); y < Math.Min(p.H, (int)(0.73 * h)); y++)
        {
            double sr = 0, sr2 = 0, so = 0;
            int nr = 0, no = 0;
            for (var k = 0; k < 48; k++)
            {
                var t = k * Math.PI / 24;
                foreach (var (r, ring) in new[] { (0.0285 * h, true), (0.029750 * h, true), (0.0365 * h, false) })
                {
                    var x = (int)Math.Round(cx + (r * Math.Cos(t)));
                    var yy = (int)Math.Round(y + (r * Math.Sin(t)));
                    if (!p.In(x, yy))
                    {
                        continue;
                    }
                    var v = p.Gray(x, yy);
                    if (ring)
                    {
                        sr += v;
                        sr2 += v * v;
                        nr++;
                    }
                    else
                    {
                        so += v;
                        no++;
                    }
                }
            }
            if (nr < 60 || no < 30)
            {
                continue;
            }
            var mean = sr / nr;
            var sd = Math.Sqrt(Math.Max(0, (sr2 / nr) - (mean * mean)));
            scored.Add((y, mean - (so / no) - (0.3 * sd)));
        }
        var outRows = new List<int>();
        foreach (var (y, s) in scored.OrderByDescending(t => t.S))
        {
            if (s < 25)
            {
                break;
            }

            if (outRows.All(o => Math.Abs(o - y) > 0.125 * h))
            {
                outRows.Add(y);
            }
        }

        return outRows.Where(y => y + (0.03 * h) < p.H).OrderBy(y => y).ToList();
    }

    const double GemR = 0.0118;

        public static double GainOf(Bitmap panel, int h)
    {
        var p = new Px(panel);
        var ys = RowYs(p, h);
        return ys.Count == 0 ? 0 : Gain(p, h, ys);
    }

        static double Gain(Px p, int h, List<int> ys)
    {
        var all = new List<double>();
        foreach (var y in ys)
        {
            var v = new List<double>();
            for (var k = 0; k < 96; k++)
            {
                var t = k * Math.PI / 48;
                foreach (var r in new[] { 0.0285 * h, 0.02975 * h })
                {
                    var x = (int)Math.Round((0.111 * h) + (r * Math.Cos(t)));
                    var yy = (int)Math.Round(y + (r * Math.Sin(t)));
                    if (p.In(x, yy))
                    {
                        v.Add(p.Gray(x, yy));
                    }
                }
            }
            if (v.Count > 0)
            {
                v.Sort();
                all.Add(v[v.Count / 2]);
            }
        }
        if (all.Count == 0)
        {
            return 1;
        }
        all.Sort();
        var g = Lin(all[all.Count / 2]) / Lin(57);
        return g < 1.45 ? 1 : Math.Min(g, 8);
    }

    static double Lin(double v) => v / 255 <= 0.04045 ? v / 255 / 12.92 : Math.Pow(((v / 255) + 0.055) / 1.055, 2.4);

        static float[] Curve(double gain)
    {
        var c = new float[256];
        for (var i = 0; i < 256; i++)
        {
            var l = Math.Min(1, Lin(i) * gain);
            c[i] = gain == 1 ? i : (float)(255 * (l <= 0.0031308 ? l * 12.92 : (1.055 * Math.Pow(l, 1 / 2.4)) - 0.055));
        }
        return c;
    }

    static float Cut(float v, double gain) => gain > 1 ? Math.Min(v, 250) : v;

        static (double X, double Y, bool Strong) RingAt(Px p, int h, double cx, int cy)
    {
        var u = h / 1440.0;
        var (bx, by, bs) = (0.0, 0.0, -999.0);
        for (var dy = -10; dy <= 3; dy++)
        {
            for (var dx = 0; dx <= 7; dx++)
            {
                double s = 0, s2 = 0;
                for (var k = 0; k < 48; k++)
                {
                    var t = k * Math.PI / 24;
                    var x = (int)Math.Round(cx + (dx * u) + (0.0167 * h * Math.Cos(t)));
                    var y = (int)Math.Round(cy + (dy * u) + (0.0167 * h * Math.Sin(t)));
                    double v = 0;
                    if (p.In(x, y))
                    {
                        var (r, _, b) = p.At(x, y);
                        v = Math.Clamp(r - b, -20, 80);
                    }
                    s += v;
                    s2 += v * v;
                }
                var mean = s / 48;
                var sc = mean - (0.5 * Math.Sqrt(Math.Max(0, (s2 / 48) - (mean * mean))));
                if (sc > bs)
                {
                    (bx, by, bs) = (dx, dy, sc);
                }
            }
        }
        return bs >= 35 ? (cx + (bx * u), cy + (by * u), true) : (cx + (3.5 * u), cy - (4 * u), false);
    }

    static Socket Classify(Px p, int h, double cx, int cy, int slot, Sigs? sigs, double gain)
    {
        double ring = 0, cen = 0, sat = 0;
        int nr = 0, nc = 0;
        var R = (int)(0.025 * h);
        var sdr = Curve(1 / gain);
        for (var dy = -R; dy < R; dy++)
        {
            for (var dx = -R; dx < R; dx++)
            {
                var x = (int)cx + dx;
                var y = cy + dy;
                if (!p.In(x, y))
                {
                    continue;
                }
                var rr = Math.Sqrt((dx * dx) + (dy * dy)) / h;
                var (r0, g0, b0) = p.At(x, y);
                var (r, g, b) = (sdr[r0], sdr[g0], sdr[b0]);
                var gray = (r * 0.299) + (g * 0.587) + (b * 0.114);
                if (rr > 0.0175 && rr < 0.021)
                {
                    ring += gray;
                    nr++;
                }
                else if (rr < 0.011)
                {
                    cen += gray;
                    sat += Math.Max(r, Math.Max(g, b)) - Math.Min(r, Math.Min(g, b));
                    nc++;
                }
            }
        }
        if (nr == 0 || nc == 0)
        {
            return new Socket(slot, Kind.Unknown, null, 0, 0);
        }
        ring /= nr;
        cen /= nc;
        sat /= nc;
        if (sat > 35 || cen > 50)
        {
            return Match(p, h, cx, cy, slot, sigs, gain);
        }

        if (ring >= 40 && ring - cen >= 25 && cen < 20)
        {
            return new Socket(slot, Kind.Empty, null, 0, 0);
        }
        if (ring < 30 && cen < 35)
        {
            return new Socket(slot, Kind.Locked, null, 0, 0);
        }

        if (sigs is not null && ring >= 40 && RingAt(p, h, cx, cy).Strong && Match(p, h, cx, cy, slot, sigs, gain) is { Names: not null } m)
        {
            return m;
        }
        return ring >= 40 && ring - cen >= 25 && cen < 35 ? new Socket(slot, Kind.Empty, null, 0, 0) : new Socket(slot, Kind.Unknown, null, 0, 0);
    }

    static Socket Match(Px p, int h, double cx, int cy, int slot, Sigs? sigs, double gain)
    {
        if (sigs is null)
        {
            return new Socket(slot, Kind.Filled, null, 0, 0);
        }
        var n = sigs.N;
        var mask = new bool[n * n * 3];
        for (var i = 0; i < mask.Length; i++)
        {
            var (yy, xx) = (i / 3 / n, i / 3 % n);
            mask[i] = Math.Pow(xx - ((n - 1) / 2.0), 2) + Math.Pow(yy - ((n - 1) / 2.0), 2) <= Math.Pow((n / 2.0) - 0.1, 2);
        }
        List<(string[] Names, float[] Fp)> icons;
        lock (sigs.Icons)
        {
            icons = [.. sigs.Icons];
        }
        var (mx, my, strong) = RingAt(p, h, cx, cy);
        var step = (strong ? 0.7 : 1.5) * h / 1440;
        var grids = new Dictionary<(int X, int Y), float[]>();
        var bright = Curve(gain);
        Socket Fit(bool grey)
        {
            var fps = icons.Select(i => (grey ? Greyed(i.Fp) : i.Fp).Select(v => Cut(bright[(int)Math.Clamp(Math.Round(v), 0, 255)], gain)).ToArray()).ToList();

            double[] best = [];
            var topAt = -9.0;
            var (bx, by) = (0, 0);
            void Try(int sx, int sy)
            {
                if (!grids.TryGetValue((sx, sy), out var v))
                {
                    grids[(sx, sy)] = v = Grid(p, mx + (sx * step), my + (sy * step), GemR * h, n);
                }
                var here = new double[fps.Count];
                for (var i = 0; i < fps.Count; i++)
                {
                    here[i] = Score(v, fps[i], mask);
                }
                var m = here.Max();
                if (m > topAt)
                {
                    topAt = m;
                    best = here;
                    (bx, by) = (sx, sy);
                }
            }

            foreach (var i in Enumerable.Range(0, 9))
            {
                Try(((i % 3) - 1) * 2, ((i / 3) - 1) * 2);
            }
            var (ox, oy) = (bx, by);
            foreach (var i in Enumerable.Range(0, 9).Where(i => i != 4))
            {
                Try(ox + (i % 3) - 1, oy + (i / 3) - 1);
            }
            var order = Enumerable.Range(0, best.Length).OrderByDescending(i => best[i]).ToArray();
            var names = icons[order[0]].Names;
            var top = best[order[0]];

            var next = order.Skip(1).Where(i => !icons[i].Names.SequenceEqual(names)).DefaultIfEmpty(-1).First();
            var margin = next >= 0 ? top - best[next] : 1;
            return top >= SureScore && margin >= SureMargin
                ? new Socket(slot, Kind.Filled, names, top, margin)
                : new Socket(slot, Kind.Filled, null, top, margin, FamilyName(names) + $" {top:0.00}" + (next >= 0 ? ", then " + FamilyName(icons[next].Names) + $" {best[next]:0.00}" : ""));
        }
        var s = Fit(false);
        if (s.Names is null && Fit(true) is { Names: not null } g)
        {
            s = g;
        }

        return s.Names is null && !strong ? s with { Kind = Kind.Unknown } : s;
    }

        static float[] Greyed(float[] fp)
    {
        var o = new float[fp.Length];
        for (var i = 0; i + 2 < fp.Length; i += 3)
        {
            var y = (0.3f * fp[i]) + (0.5f * fp[i + 1]) + (0.2f * fp[i + 2]);
            for (var c = 0; c < 3; c++)
            {
                o[i + c] = (0.22f * fp[i + c]) + (0.29f * y);
            }
        }
        return o;
    }

    static float[] Grid(Px p, double cx, double cy, double r, int n)
    {
        var v = new float[n * n * 3];
        var x0 = cx - r;
        var y0 = cy - r;
        var cell = 2 * r / n;
        for (var gy = 0; gy < n; gy++)
        {
            for (var gx = 0; gx < n; gx++)
            {
                double sr = 0, sg = 0, sb = 0;
                var cnt = 0;
                var xa = (int)Math.Round(x0 + (gx * cell));
                var xb = (int)Math.Round(x0 + ((gx + 1) * cell));
                var ya = (int)Math.Round(y0 + (gy * cell));
                var yb = (int)Math.Round(y0 + ((gy + 1) * cell));
                for (var y = ya; y < Math.Max(ya + 1, yb); y++)
                {
                    for (var x = xa; x < Math.Max(xa + 1, xb); x++)
                    {
                        if (!p.In(x, y))
                        {
                            continue;
                        }
                        var (r0, g0, b0) = p.At(x, y);
                        sr += r0;
                        sg += g0;
                        sb += b0;
                        cnt++;
                    }
                }
                var i = ((gy * n) + gx) * 3;
                if (cnt > 0)
                {
                    v[i] = (float)(sr / cnt);
                    v[i + 1] = (float)(sg / cnt);
                    v[i + 2] = (float)(sb / cnt);
                }
            }
        }
        return v;
    }

    static double Score(float[] a, float[] b, bool[] mask)
    {
        double ma = 0, mb = 0;
        var c = 0;
        for (var i = 0; i < a.Length; i++)
        {
            if (mask[i])
            {
                ma += a[i];
                mb += b[i];
                c++;
            }
        }
        ma /= c;
        mb /= c;
        double xy = 0, xx = 0, yy = 0, mad = 0;
        for (var i = 0; i < a.Length; i++)
        {
            if (!mask[i])
            {
                continue;
            }
            var x = a[i] - ma;
            var y = b[i] - mb;
            xy += x * y;
            xx += x * x;
            yy += y * y;
            mad += Math.Abs(a[i] - b[i]);
        }
        var d = Math.Sqrt(xx * yy);
        return (d > 0 ? xy / d : 0) - (0.5 * mad / c / 255);
    }

    public static string? SkillOf(Row row, IEnumerable<(string Name, int Level, int Y)> skills, int h, IEnumerable<Row>? rows = null) =>
        skills.Where(s => s.Y < row.Y && row.Y - s.Y > 0.035 * h && row.Y - s.Y < 0.32 * h && (rows is null || !rows.Any(o => o.Y > s.Y && o.Y < row.Y)))
            .OrderByDescending(s => s.Y).Select(s => s.Name).FirstOrDefault();

        public static string Say(Socket s) => s.Kind switch
    {
        Kind.Empty => "empty",
        Kind.Locked => "locked",
        Kind.Filled when s.Names is { Length: > 0 } nm => FamilyName(nm) + $" (sure {s.Score:0.00}, clear by {s.Margin:0.00})",
        Kind.Filled => $"unknown support (best {s.Score:0.00}, clear by {s.Margin:0.00}" + (s.Guess is { } gu ? $": {gu}" : "") + ")",
        _ => "unknown",
    };

        public static float[] FpAt(Bitmap panel, int h, int slot, int rowY, int n)
    {
        var p = new Px(panel);
        var gain = Gain(p, h, RowYs(p, h));
        var (x, y, _) = RingAt(p, h, (0.196 * h) + (slot * 0.0737 * h), rowY);
        var toSdr = Curve(1 / gain);
        return Grid(p, x, y, GemR * h, n).Select(v => toSdr[(int)Math.Clamp(Math.Round(v), 0, 255)]).ToArray();
    }

        public static string[]? NameIn(IReadOnlyList<string> lines, Sigs sigs)
    {
        static string Letters(string t) => new([.. t.ToLowerInvariant().Where(char.IsLetter)]);
        var by = new Dictionary<string, string[]>();
        lock (sigs.Icons)
        {
            foreach (var (names, _) in sigs.Icons)
            {
                foreach (var n in names.SelectMany(n => new[] { n, System.Text.RegularExpressions.Regex.Replace(n, @"\s+(I|II|III|IV|V)$", "") }))
                {
                    by.TryAdd(Letters(n), names);
                }
            }
        }
        string[]? Of(string line) => by.GetValueOrDefault(Letters(line))
            ?? by.GetValueOrDefault(Letters(System.Text.RegularExpressions.Regex.Replace(line.Trim(), @"\s+[IlL1|V!]{1,3}$", "")));
        for (var i = 1; i < lines.Count; i++)
        {
            if (Letters(lines[i]) == "support" && Of(lines[i - 1]) is { } above)
            {
                return above;
            }
        }
        return null;
    }

        public static (Row Row, int Slot)? SocketAt(IEnumerable<Row> rows, int h, int x, int y)
    {
        foreach (var r in rows)
        {
            for (var i = 0; i < 5; i++)
            {
                var dx = x - ((0.196 * h) + (i * 0.0737 * h));
                var dy = y - r.Y;
                if ((dx * dx) + (dy * dy) <= Math.Pow(0.03 * h, 2))
                {
                    return (r, i);
                }
            }
        }
        return null;
    }

        public static string FamilyName(string[] names) =>
        names.Length == 1 ? names[0] : System.Text.RegularExpressions.Regex.Replace(names.OrderBy(x => x.Length).First(), @"\s+(I|II|III|IV|V)$", "");
}

static class FmSkillList
{
    public sealed class Entry
    {
        public string Name = "";
        public int Level;
        public string[] Socks = [];
    }

    public static string SockSay(FmSkillSockets.Socket s) => s.Kind switch
    {
        FmSkillSockets.Kind.Empty => "empty",
        FmSkillSockets.Kind.Locked => "locked",
        FmSkillSockets.Kind.Filled when s.Names is { Length: > 0 } nm => FmSkillSockets.FamilyName(nm),
        FmSkillSockets.Kind.Filled => "filled",
        _ => "unknown",
    };

        public static bool AtTop(List<FmSkillSockets.Row> real, int h, int? firstNameY) =>
        real.Count > 0 && Math.Abs(real[0].Y - (0.1737 * h)) < 0.006 * h && (firstNameY is null || Math.Abs(firstNameY.Value - (0.1216 * h)) < 0.01 * h);

        public static bool EndShows(List<FmSkillSockets.Row> rows, List<FmSkillSockets.Row> real) =>
        real.Count > 0 && rows.Any(r => r.Y > real[^1].Y && r.Sockets.Length > 0 && r.Sockets.All(x => x.Kind == FmSkillSockets.Kind.Locked));

    public const double RowGap = 0.1376, CommandGap = 0.0427;

        public static bool NameOver(int d, int h) => Enumerable.Range(0, 5).Any(n => Math.Abs(d - ((0.052 + (n * CommandGap)) * h)) < 0.014 * h);

        public static bool NextTo(int gap, int h) => gap <= 1.2 * RowGap * h || Enumerable.Range(1, 4).Any(n => Math.Abs(gap - ((RowGap + (n * CommandGap)) * h)) < 0.0045 * h);

        public static bool Merge(List<Entry> k, List<FmSkillSockets.Row> real, string?[] names, int[] levels, bool atTop, bool atEnd, int h, List<FmSkillSockets.Row>? all = null, bool sure = false)
    {

        var span = (all ?? real).Where(r => real.Count > 0 && r.Y >= real[0].Y && r.Y <= real[^1].Y).ToList();
        for (var i = 1; i < span.Count; i++)
        {
            if (!NextTo(span[i].Y - span[i - 1].Y, h))
            {
                return false;
            }
        }
        var v = new List<Entry>();
        var gapInside = false;
        for (var i = 0; i < real.Count; i++)
        {
            if (names[i] is null)
            {
                if (v.Count > 0 && Enumerable.Range(i + 1, real.Count - i - 1).Any(j => names[j] is not null))
                {
                    gapInside = true;
                }
                continue;
            }
            v.Add(new Entry { Name = names[i]!, Level = levels[i], Socks = real[i].Sockets.Select(SockSay).ToArray() });
        }
        if (v.Count == 0)
        {
            return true;
        }

        var atBottom = atEnd && !gapInside && names[^1] is not null;
        {

            var match = new int[v.Count];
            for (var i = 0; i < v.Count; i++)
            {
                var copy = v.Take(i).Count(x => string.Equals(x.Name, v[i].Name, StringComparison.OrdinalIgnoreCase));
                match[i] = k.Select((r, j) => (r, j)).Where(t => string.Equals(t.r.Name, v[i].Name, StringComparison.OrdinalIgnoreCase))
                    .Select(t => t.j).Skip(copy).DefaultIfEmpty(-1).First();
                if (match[i] >= 0 && v[i].Level == 0)
                {
                    v[i].Level = k[match[i]].Level;
                }
                if (match[i] >= 0)
                {

                    var was = k[match[i]].Socks;
                    if (!sure && v[i].Socks.Where((x, j) => x == "unknown" && j < was.Length && was[j] == "locked").Any())
                    {
                        return false;
                    }

                    v[i].Socks = v[i].Socks.Select((x, j) => j < was.Length && ((x == "unknown" && was[j] != "unknown") || (x == "filled" && was[j] is not ("unknown" or "empty" or "locked"))) ? was[j] : x).ToArray();
                }
            }
            if (v.Any(r => r.Socks.Count(x => x != "locked") >= 3 && r.Socks.Where(x => x != "locked").All(x => x == "unknown")))
            {
                return false;
            }
            if (gapInside)
            {

                for (var i = 0; i < v.Count; i++)
                {
                    if (match[i] >= 0)
                    {
                        k[match[i]] = v[i];
                    }
                }
                return true;
            }
            var used = match.Where(x => x >= 0).ToHashSet();
            var hits = used.ToList();
            List<Entry> above, below, inside = [];
            if (hits.Count == 0)
            {

                above = [.. k];
                below = [];
            }
            else
            {
                var ka = hits.Min();
                var kb = hits.Max();
                above = [.. k.Take(ka).Where((r, j) => !used.Contains(j))];
                below = [.. k.Select((r, j) => (r, j)).Skip(kb + 1).Where(t => !used.Contains(t.j)).Select(t => t.r)];
                if (gapInside)
                {
                    inside = [.. k.Select((r, j) => (r, j)).Skip(ka).Take(kb - ka + 1).Where(t => !used.Contains(t.j)).Select(t => t.r)];
                }
            }
            if (atTop && !gapInside && (names[0] is not null || (sure && Enumerable.Range(0, 3).Any(n => Math.Abs((all ?? real)[0].Y - ((0.1737 + (n * CommandGap)) * h)) < 0.012 * h))))
            {
                above.Clear();
            }
            if (atBottom)
            {
                below.Clear();
            }
            var next = above.Concat(v).Concat(inside).Concat(below).ToList();
            k.Clear();
            k.AddRange(next);
        }
        return true;
    }

}
