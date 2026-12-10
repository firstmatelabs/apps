// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Drawing;
using System.Drawing.Imaging;
using System.Numerics;
using System.Runtime.InteropServices;

namespace LabMate;

static class FmMapFit
{
    public const int High = 536;
    const double Scale = 0.310, Squash = 0.798;
    const float Turn = 0.6f;
    public const double SureAt = 1.5, CarryAt = 1.25, NearAt = 1.15, Weight = 40;

    public readonly record struct Hit(double Score, double X, double Y);

    public sealed record Look(double Lines, List<Hit> Best)
    {
        public double Ratio => Best.Count < 1 ? 0 : Best.Count < 2 ? 99 : Best[0].Score / Math.Max(Best[1].Score, 0.001);
        public bool Sure(double need) => Best.Count > 0 && Ratio >= need && Best[0].Score * Lines >= Weight;
    }

        public sealed class Plan
    {
        public readonly int W, H, Gw, Gh;
        readonly sbyte[] cells;
        readonly bool[] floor;
        readonly int[] coarse;
        const int Pad = 8;

                public Plan(byte[] bits, int bw, int bh, int step, bool grow = false)
        {
            Gw = bw * step;
            Gh = bh * step;
            var w2 = Gw + 2;
            var m = new byte[w2 * (Gh + 2)];
            for (var y = 0; y < Gh; y++)
            {

                var row = Math.Min(bh - 1, (y + (step / 2)) / step) * bw;
                for (var x = 0; x < Gw; x++)
                {
                    var i = row + Math.Min(bw - 1, (x + (step / 2)) / step);
                    m[((y + 1) * w2) + x + 1] = (byte)(bits[i >> 3] >> (i & 7) & 1);
                }
            }
            if (grow)
            {
                var one = (byte[])m.Clone();
                for (var y = 1; y <= Gh; y++)
                {
                    for (var x = 1; x <= Gw; x++)
                    {
                        var c = (y * w2) + x;
                        m[c] = (byte)(one[c] | one[c - 1] | one[c + 1] | one[c - w2] | one[c + w2] | one[c - w2 - 1] | one[c - w2 + 1] | one[c + w2 - 1] | one[c + w2 + 1]);
                    }
                }
            }
            W = (int)((Gw + Gh) * Scale) + (2 * Pad);
            H = (int)((Gw + Gh) * Scale * Squash) + (2 * Pad);
            var n = new float[W * H];
            var re = new float[W * H];
            var im = new float[W * H];

            const int R = 7;
            var g = Gauss(2, R);
            for (var y = 1; y <= Gh; y++)
            {
                for (var x = 1; x <= Gw; x++)
                {
                    var c = (y * w2) + x;
                    if (m[c] == 0 || (m[c - 1] & m[c + 1] & m[c - w2] & m[c + w2] & m[c - w2 - 1] & m[c - w2 + 1] & m[c + w2 - 1] & m[c + w2 + 1]) == 1)
                    {
                        continue;
                    }
                    float gx = 0, gy = 0;
                    for (var dy = Math.Max(-R, -y); dy <= Math.Min(R, Gh + 1 - y); dy++)
                    {
                        for (var dx = Math.Max(-R, -x); dx <= Math.Min(R, Gw + 1 - x); dx++)
                        {
                            if (m[c + (dy * w2) + dx] != 0)
                            {
                                var k = g[dx + R] * g[dy + R];
                                gx += dx * k;
                                gy += dy * k;
                            }
                        }
                    }
                    var (u, v) = Px(x - 1, y - 1);
                    var i = (Math.Clamp((int)Math.Round(v), 0, H - 1) * W) + Math.Clamp((int)Math.Round(u), 0, W - 1);
                    double tu = -gy - gx, tv = (gy - gx) * Squash, l = (tu * tu) + (tv * tv) + 1e-12;
                    n[i]++;
                    re[i] += (float)(((tu * tu) - (tv * tv)) / l);
                    im[i] += (float)(2 * tu * tv / l);
                }
            }
            for (var i = 0; i < n.Length; i++)
            {
                if (n[i] > 0)
                {
                    re[i] /= n[i];
                    im[i] /= n[i];
                    n[i] = 1;
                }
            }
            var soft = Gauss(1, 4);
            n = Blur(n, W, H, soft);
            re = Blur(re, W, H, soft);
            im = Blur(im, W, H, soft);
            cells = new sbyte[W * H * 4];
            for (var i = 0; i < n.Length; i++)
            {
                if (n[i] > 0.004f)
                {
                    var e = Math.Min(n[i] / 0.39894f, 1);
                    cells[i * 4] = (sbyte)(e * 127);
                    cells[(i * 4) + 1] = (sbyte)Math.Clamp(e * re[i] / n[i] * 127, -127, 127);
                    cells[(i * 4) + 2] = (sbyte)Math.Clamp(e * im[i] / n[i] * 127, -127, 127);
                }
            }

            var on = new bool[W * H];
            for (var v = 0; v < H; v++)
            {
                for (var u = 0; u < W; u++)
                {
                    var (x, y) = Cell(u, v);
                    int cx = (int)Math.Floor(x) + 1, cy = (int)Math.Floor(y) + 1;
                    on[(v * W) + u] = cx >= 1 && cy >= 1 && cx <= Gw && cy <= Gh && m[(cy * w2) + cx] == 1;
                }
            }
            floor = new bool[W * H];
            var list = new List<int>();
            for (var v = 1; v < H - 1; v++)
            {
                for (var u = 1; u < W - 1; u++)
                {
                    var i = (v * W) + u;
                    floor[i] = on[i] || on[i - 1] || on[i + 1] || on[i - W] || on[i + W] || on[i - W - 1] || on[i - W + 1] || on[i + W - 1] || on[i + W + 1];
                    if (floor[i] && (u & 1) == 0 && (v & 1) == 0)
                    {
                        list.Add(i);
                    }
                }
            }
            coarse = [.. list];
        }

        (double U, double V) Px(double x, double y) => (((x - y + Gh) * Scale) + Pad, ((Gw + Gh - x - y) * Scale * Squash) + Pad);

        (double X, double Y) Cell(double u, double v)
        {
            double a = ((u - Pad) / Scale) - Gh, b = Gw + Gh - ((v - Pad) / (Scale * Squash));
            return ((a + b) / 2, (b - a) / 2);
        }

        float Score(Mark[] pts, int every, int cu, int cv, float total)
        {
            var s = 0f;
            var c = cells;
            for (var k = 0; k < pts.Length; k += every)
            {
                ref readonly var p = ref pts[k];
                int u = cu + p.X, v = cv + p.Y;
                if ((uint)u >= (uint)W || (uint)v >= (uint)H)
                {
                    continue;
                }
                var i = ((v * W) + u) * 4;
                if (c[i] != 0)
                {
                    s += (c[i] * p.E) + (c[i + 1] * p.C) + (c[i + 2] * p.S);
                }
            }
            return s / total;
        }

                internal List<Hit> Find(Mark[] pts, (double X, double Y)? near = null, double reach = 0)
        {

            int every = Math.Max(1, pts.Length / 400), ru = (int)(40 * Scale * 1.4) + 1, rv = (int)(40 * Scale * 1.4 * Squash) + 1;
            float part = 0, all = 0;
            for (var k = 0; k < pts.Length; k++)
            {
                all += pts[k].W;
                part += k % every == 0 ? pts[k].W : 0;
            }
            part *= 127;
            all *= 127;
            var (nu, nv) = near is { } q ? Px(q.X, q.Y) : (0, 0);
            bool In(int u, int v) => near is null || Math.Pow((u - nu) / Scale, 2) + Math.Pow((v - nv) / (Scale * Squash), 2) <= 2 * reach * reach;
            var first = new List<(float S, int I)>(coarse.Length);
            foreach (var i in coarse)
            {
                if (In(i % W, i / W))
                {
                    first.Add((Score(pts, every, i % W, i / W, part), i));
                }
            }
            first.Sort((a, b) => b.S.CompareTo(a.S));
            var best = new List<Hit>();
            var taken = new List<(int U, int V)>();
            bool Free(int u, int v) => taken.All(p => Math.Abs(p.U - u) > ru || Math.Abs(p.V - v) > rv);

            while (best.Count < 3)
            {
                var spots = new List<(int U, int V)>();
                (float S, int U, int V) top = (-9, 0, 0);
                foreach (var (_, i) in first)
                {
                    int u = i % W, v = i / W;
                    if (!Free(u, v) || spots.Any(p => Math.Abs(p.U - u) <= 4 && Math.Abs(p.V - v) <= 4))
                    {
                        continue;
                    }
                    spots.Add((u, v));
                    for (var y = Math.Max(0, v - 2); y <= Math.Min(H - 1, v + 2); y++)
                    {
                        for (var x = Math.Max(0, u - 2); x <= Math.Min(W - 1, u + 2); x++)
                        {
                            if (floor[(y * W) + x] && In(x, y) && Free(x, y) && Score(pts, 1, x, y, all) is var s && s > top.S)
                            {
                                top = (s, x, y);
                            }
                        }
                    }
                    if (spots.Count >= 8)
                    {
                        break;
                    }
                }
                if (spots.Count == 0 || top.S < -8)
                {
                    break;
                }
                taken.Add((top.U, top.V));
                var (cx, cy) = Cell(top.U, top.V);
                best.Add(new Hit(top.S, cx, cy));
            }
            return best;
        }
    }

        internal readonly record struct Mark(short X, short Y, float W, float E, float C, float S);

        internal static (Mark[] Points, double Lines) Lines(byte[] bgr, int w, int h, IReadOnlyList<Rectangle>? off = null, Rectangle? only = null)
    {
        const float Lo = 2.5f, Hi = 6f;

        int x0 = (int)(0.44 * h), x1 = w - (int)(0.02 * h), y0 = (int)(0.06 * h), y1 = (int)(0.955 * h), side = (int)(0.60 * h), low = (int)(0.70 * h), top = (int)(0.17 * h), corner = w - (int)(0.42 * h);
        if (only is { } part)
        {

            x0 = Math.Max(x0, part.Left + 8);
            x1 = Math.Min(x1, part.Right - 8);
            y0 = Math.Max(y0, part.Top + 8);
            y1 = Math.Min(y1, part.Bottom - 8);
        }

        int ox = Math.Max(0, x0 - 8), oy = Math.Max(0, y0 - 8), cw = Math.Min(w, x1 + 8) - ox, ch = Math.Min(h, y1 + 8) - oy;
        if (cw < 60 || ch < 60)
        {
            return ([], 0);
        }
        var b = new float[cw * ch];
        var g = new float[cw * ch];
        var r = new float[cw * ch];
        for (var y = 0; y < ch; y++)
        {
            for (int x = 0, i = (((y + oy) * w) + ox) * 3, o = y * cw; x < cw; x++, i += 3, o++)
            {
                b[o] = bgr[i];
                g[o] = bgr[i + 1];
                r[o] = bgr[i + 2];
            }
        }
        var k9 = Gauss(0.9, 4);
        float[] fb = Blur(b, cw, ch, k9), fg = Blur(g, cw, ch, k9), fr = Blur(r, cw, ch, k9), grey = new float[cw * ch], lilac = new float[cw * ch];
        for (var i = 0; i < grey.Length; i++)
        {
            grey[i] = (0.4f * fb[i]) + (0.35f * fg[i]) + (0.25f * fr[i]);
            lilac[i] = b[i] - r[i];
        }
        var st = new float[cw * ch];
        var ang = new float[cw * ch];
        for (var y = 1; y < ch - 1; y++)
        {
            for (var x = 1; x < cw - 1; x++)
            {
                var i = (y * cw) + x;
                var (xx, yy, xy) = Bend(grey, i, cw);
                float t = (xx + yy) / 2, d = MathF.Sqrt(((xx - yy) * (xx - yy) / 4) + (xy * xy)), s = d - t - MathF.Abs(t + d);
                if (s > 0.5f)
                {
                    st[i] = s;
                    ang[i] = s > Lo ? 0.5f * MathF.Atan2(2 * xy, xx - yy) : 0;
                }
            }
        }
        var k6 = Gauss(0.6, 2);
        float[] c6b = Blur(b, cw, ch, k6), c6g = Blur(g, cw, ch, k6), c6r = Blur(r, cw, ch, k6), l12 = Blur(lilac, cw, ch, Gauss(1.2, 5)), l17 = Blur(lilac, cw, ch, [.. Enumerable.Repeat(1 / 17f, 17)]);
        var on = new bool[cw * ch];
        var hit = new List<int>();
        for (var y = 2; y < ch - 2; y++)
        {
            var py = y + oy;
            if (py < y0 || py >= y1)
            {
                continue;
            }
            for (var x = 2; x < cw - 2; x++)
            {
                var i = (y * cw) + x;
                var px = x + ox;
                if (st[i] <= Lo || px < x0 || px >= x1 || (py >= low && (px < side || px >= w - side)) || (py < top && px >= corner))
                {
                    continue;
                }

                float a = ang[i] + (MathF.PI / 2), c = MathF.Cos(a), s = MathF.Sin(a);
                var step = ((int)MathF.Round(s) * cw) + (int)MathF.Round(c);
                if (st[i] < st[i + step] || st[i] <= st[i - step])
                {
                    continue;
                }
                float bb = MathF.Round(c6b[i]), gg = MathF.Round(c6g[i]), rr = MathF.Round(c6r[i]);
                if (l12[i] - l17[i] <= 2 || gg - rr >= 14 || bb < rr - 25 || bb <= 55 || bb < gg - 12 || (off is not null && off.Any(o => o.Contains(px, py))))
                {
                    continue;
                }
                var (bx, by, bz) = Bend(fb, i, cw);
                var (rx, ry, rz) = Bend(fr, i, cw);
                if (-((bx * c * c) + (2 * bz * c * s) + (by * s * s)) >= -0.85f * ((rx * c * c) + (2 * rz * c * s) + (ry * s * s)))
                {
                    on[i] = true;
                    hit.Add(i);
                }
            }
        }

        var seen = new bool[cw * ch];
        var marks = new List<Mark>();
        var piece = new List<int>();
        double lines = 0;
        int midX = (int)Math.Round((w / 2.0) - 0.5), midY = (int)Math.Round((h / 2.0) - (20 / 1440.0 * h) - 0.5);
        foreach (var start in hit)
        {
            if (seen[start])
            {
                continue;
            }
            piece.Clear();
            piece.Add(start);
            seen[start] = true;
            int l = cw, rr = 0, t = ch, bb = 0;
            var peak = 0f;
            for (var n = 0; n < piece.Count; n++)
            {
                int i = piece[n], x = i % cw, y = i / cw;
                l = Math.Min(l, x);
                rr = Math.Max(rr, x);
                t = Math.Min(t, y);
                bb = Math.Max(bb, y);
                peak = Math.Max(peak, st[i]);
                for (var dy = -2; dy <= 2; dy++)
                {
                    for (var dx = -2; dx <= 2; dx++)
                    {
                        var j = i + (dy * cw) + dx;
                        if (on[j] && !seen[j])
                        {
                            seen[j] = true;
                            piece.Add(j);
                        }
                    }
                }
            }
            if (peak <= Hi || Math.Sqrt(Math.Pow(rr - l + 2, 2) + Math.Pow(bb - t + 2, 2)) < 10 * h / (double)High)
            {
                continue;
            }
            foreach (var i in piece)
            {
                var weight = Math.Clamp(st[i] / Hi, 0.4f, 1);
                lines += weight;
                marks.Add(new Mark((short)((i % cw) + ox - midX), (short)((i / cw) + oy - midY), weight, weight * (1 - Turn), weight * Turn * MathF.Cos(2 * ang[i]), weight * Turn * MathF.Sin(2 * ang[i])));
            }
        }
        if (marks.Count > 1500)
        {
            var every = marks.Count / 1500.0;
            marks = [.. Enumerable.Range(0, 1500).Select(i => marks[(int)(i * every)])];
        }
        return ([.. marks], lines);
    }

    static (float Xx, float Yy, float Xy) Bend(float[] f, int i, int w)
    {
        const float K = 0.81f / 4;
        float a = f[i - w - 1], b = f[i - w], c = f[i - w + 1], d = f[i - 1], e = f[i], g = f[i + 1], h = f[i + w - 1], j = f[i + w], l = f[i + w + 1], sum = a + c + h + l;
        return (K * (sum + (2 * (d + g)) - (2 * (b + j)) - (4 * e)), K * (sum + (2 * (b + j)) - (2 * (d + g)) - (4 * e)), K * (a + l - c - h));
    }

    static float[] Gauss(double sigma, int r)
    {
        var k = Enumerable.Range(-r, (2 * r) + 1).Select(i => Math.Exp(-i * i / (2 * sigma * sigma))).ToArray();
        var sum = k.Sum();
        return [.. k.Select(v => (float)(v / sum))];
    }

    static float[] Blur(float[] f, int w, int h, float[] k)
    {
        var r = k.Length / 2;
        var t = new float[f.Length];
        var o = new float[f.Length];
        var n = Vector<float>.Count;
        for (var y = 0; y < h; y++)
        {
            var row = y * w;
            for (var x = 0; x < w;)
            {
                if (x >= r && x + n + r <= w)
                {
                    var s = Vector<float>.Zero;
                    for (var j = -r; j <= r; j++)
                    {
                        s += new Vector<float>(f, row + x + j) * k[j + r];
                    }
                    s.CopyTo(t, row + x);
                    x += n;
                    continue;
                }
                for (var j = -r; j <= r; j++)
                {
                    t[row + x] += k[j + r] * f[row + Math.Clamp(x + j, 0, w - 1)];
                }
                x++;
            }
        }
        for (var y = 0; y < h; y++)
        {
            for (var j = -r; j <= r; j++)
            {
                int from = Math.Clamp(y + j, 0, h - 1) * w, to = y * w, x = 0;
                for (; x + n <= w; x += n)
                {
                    (new Vector<float>(o, to + x) + (new Vector<float>(t, from + x) * k[j + r])).CopyTo(o, to + x);
                }
                for (; x < w; x++)
                {
                    o[to + x] += t[from + x] * k[j + r];
                }
            }
        }
        return o;
    }

        public static (byte[] Bgr, int W, int H) Shrink(Bitmap pic) => Shrink(pic, pic.Size, null);

        public static Rectangle Square(Size game)
    {
        int w = (int)Math.Round(game.Width * (double)High / game.Height), r = (int)(0.35 * High);
        return Rectangle.Intersect(new Rectangle(0, 0, w, High), new Rectangle((w / 2) - r, (High / 2) - (int)(20 / 1440.0 * High) - r, 2 * r, 2 * r));
    }

        public static Rectangle Big(Size game, Rectangle small)
    {
        double sx = game.Width / Math.Round(game.Width * (double)High / game.Height), sy = game.Height / (double)High;
        return Rectangle.Intersect(new Rectangle(Point.Empty, game), Rectangle.FromLTRB((int)(small.Left * sx), (int)(small.Top * sy), (int)Math.Ceiling(small.Right * sx) + 1, (int)Math.Ceiling(small.Bottom * sy) + 1));
    }

        public static (byte[] Bgr, int W, int H) Shrink(Bitmap pic, Size game, Rectangle? small)
    {
        int w = (int)Math.Round(game.Width * (double)High / game.Height), pw = game.Width, ph = game.Height;
        var part0 = small ?? new Rectangle(0, 0, w, High);
        var big = small is null ? new Rectangle(Point.Empty, game) : Big(game, part0);
        double sx = pw / (double)w, sy = ph / (double)High;
        var o = new byte[w * High * 3];

        var cols = Enumerable.Range(part0.Left, part0.Width).Select(x => (From: (int)(x * sx) - big.Left, Part: Parts(x * sx, Math.Min(pw, (x + 1) * sx)))).ToArray();
        var d = pic.LockBits(new Rectangle(0, 0, big.Width, big.Height), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
        try
        {
            var row = new byte[big.Width * 3];
            var line = new float[cols.Length * 3];
            var at = -1;
            for (var y = part0.Top; y < part0.Bottom; y++)
            {
                var sum = new float[cols.Length * 3];
                var from = (int)(y * sy) - big.Top;
                var parts = Parts(y * sy, Math.Min(ph, (y + 1) * sy));
                for (var v = 0; v < parts.Length; v++)
                {
                    if (from + v != at)
                    {
                        at = from + v;
                        Marshal.Copy(d.Scan0 + (at * d.Stride), row, 0, row.Length);
                        for (var x = 0; x < cols.Length; x++)
                        {
                            var (f, part) = cols[x];
                            float b = 0, g = 0, r = 0;
                            for (int j = 0, i = f * 3; j < part.Length; j++, i += 3)
                            {
                                b += row[i] * part[j];
                                g += row[i + 1] * part[j];
                                r += row[i + 2] * part[j];
                            }
                            line[x * 3] = b;
                            line[(x * 3) + 1] = g;
                            line[(x * 3) + 2] = r;
                        }
                    }
                    for (var x = 0; x < sum.Length; x++)
                    {
                        sum[x] += line[x] * parts[v];
                    }
                }
                for (var x = 0; x < sum.Length; x++)
                {
                    o[(((y * w) + part0.Left) * 3) + x] = (byte)Math.Min(255, sum[x] + 0.5f);
                }
            }
        }
        finally
        {
            pic.UnlockBits(d);
        }
        return (o, w, High);

        static float[] Parts(double a, double z)
        {
            var p = new List<float>();
            for (var v = (int)a; v < z - 0.001; v++)
            {
                p.Add((float)((Math.Min(z, v + 1) - Math.Max(a, v)) / (z - a)));
            }
            return [.. p];
        }
    }

        public sealed class Track(Plan plan)
    {
        (double T, double X, double Y)? last, pend;
                public bool Town { get; init; }

        bool firm;

                public void Start(double x, double y, double t)
        {
            last = (t, x, y);
            pend = null;
            firm = false;
        }

                public ((double X, double Y)? At, string Why, Look Seen) Near(byte[] bgr, int w, int h, double t, IReadOnlyList<Rectangle>? off, Rectangle only, (double X, double Y) guess, double reach)
        {
            var (pts, lines) = Lines(bgr, w, h, off, only);
            if (pts.Length < 40)
            {
                return (null, "no map on screen", new Look(lines, []));
            }
            var look = new Look(lines, plan.Find(pts, guess, reach));
            if (!look.Sure(NearAt))
            {
                return (null, "not sure near the guess", look);
            }
            pend = null;
            last = (t, look.Best[0].X, look.Best[0].Y);
            firm = true;
            return ((look.Best[0].X, look.Best[0].Y), "sure near the guess", look);
        }

                public ((double X, double Y)? At, string Why, Look Seen) Next(byte[] bgr, int w, int h, double t, IReadOnlyList<Rectangle>? off = null)
        {
            var (pts, lines) = Lines(bgr, w, h, off);
            if (pts.Length < 40)
            {
                return (null, "no map on screen", new Look(lines, []));
            }
            var look = new Look(lines, plan.Find(pts));
            if (look.Best.Count == 0)
            {
                return (null, "no place", look);
            }
            static double Far(Hit a, (double T, double X, double Y) b) => Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2));
            var dt = last is { } was ? t - was.T : 1e9;
            var reach = 40 + (60 * dt);
            var one = look.Best[0];
            if (look.Sure(SureAt))
            {
                if (firm && last is { } l && dt <= 30 && Far(one, l) > reach && !(pend is { } p && Far(one, p) <= 40 + (60 * (t - p.T))))
                {
                    pend = (t, one.X, one.Y);
                    return (null, "a jump, waits for a second look", look);
                }
                pend = null;
                last = (t, one.X, one.Y);
                firm = true;
                return ((one.X, one.Y), "sure", look);
            }
            if (last is { } o && dt <= 15)
            {
                var near = new Look(lines, plan.Find(pts, (o.X, o.Y), reach));
                if (near.Sure(Town ? 1.4 : CarryAt) && (!Town || (firm && dt <= 6)) && near.Best[0].Score >= 0.95 * one.Score)
                {
                    pend = null;
                    last = (t, near.Best[0].X, near.Best[0].Y);
                    return ((near.Best[0].X, near.Best[0].Y), "carried on", near);
                }

                var fit = near.Best.Where(b => b.Score >= 0.9 * one.Score && b.Score * lines >= Weight && Far(b, o) <= 300).ToList();
                if (fit.Count > 0 && !Town)
                {
                    var c = fit.MinBy(b => Far(b, o));
                    pend = null;
                    last = (t, c.X, c.Y);
                    firm = false;
                    return ((c.X, c.Y), "nearest", near);
                }
            }
            return (null, "not sure", look);
        }
    }
}
