// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace LabMate;

sealed record FateCard(string Fate, double Sure, int X, int Y, string Row, string[] Rewards, double RewardSure)
{
        public double[] Under { get; init; } = [];

        public bool[] Combo { get; init; } = [];
}

sealed class FateReader
{
    const int D = 8;
    public const double ComboBright = 0.02;
    const double Scale = 0.88;
    readonly List<(string Name, Bitmap Picture)> cardArt = [], iconArt = [];
    Bitmap? confirmArt;
    Bitmap? confirmBigArt;
    Bitmap? lockedArt, openArt;
    readonly Dictionary<int, (Template Locked, Template Open)> slotSized = [];
    readonly Dictionary<int, Template> confirmSized = [];
    readonly Dictionary<int, (List<Template> Cards, List<Template> Icons)> sized = [];

    sealed record Template(string Name, float[] T, bool[] Mask, int W, int H, int Count);

        public double ConfirmSure { get; private set; }

        public int OpenSlots { get; private set; } = -1;

    public int FreeSlots { get; private set; } = -1;

        public IEnumerable<string> Rewards => iconArt.Select(i => i.Name);

    public bool Ready => cardArt.Count > 0 && iconArt.Count > 0;

        public FateReader(string folder)
    {
        foreach (var (sub, into) in new[] { ("cards", cardArt), ("icons", iconArt) })
        {
            var dir = Path.Combine(folder, sub);
            if (!Directory.Exists(dir))
            {
                continue;
            }
            foreach (var file in Directory.GetFiles(dir, "*.png"))
            {
                using var read = new Bitmap(file);
                into.Add((Path.GetFileNameWithoutExtension(file), new Bitmap(read)));
            }
        }
        foreach (var (file, set) in new (string, Action<Bitmap>)[] { ("slot_locked.png", b => lockedArt = b), ("slot_open.png", b => openArt = b) })
        {
            var path = Path.Combine(folder, "other", file);
            if (File.Exists(path))
            {
                using var read = new Bitmap(path);
                set(new Bitmap(read));
            }
        }
        var confirmBig = Path.Combine(folder, "other", "confirm_big.png");
        if (File.Exists(confirmBig))
        {
            using var read = new Bitmap(confirmBig);
            confirmBigArt = new Bitmap(read);
        }
        var confirm = Path.Combine(folder, "other", "confirm.png");
        if (File.Exists(confirm))
        {
            using var read = new Bitmap(confirm);
            confirmArt = new Bitmap(read);
        }
    }

    static Template Make(string name, Bitmap picture, int w, int h)
    {
        using var small = new Bitmap(w, h, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(small))
        {
            g.InterpolationMode = InterpolationMode.HighQualityBilinear;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.DrawImage(picture, new Rectangle(0, 0, w, h), 0, 0, picture.Width, picture.Height, GraphicsUnit.Pixel);
        }
        var bytes = Bytes(small);
        var t = new float[w * h * 3];
        var mask = new bool[w * h];
        double sum = 0;
        var count = 0;
        for (var i = 0; i < w * h; i++)
        {
            if (bytes[(i * 4) + 3] > 127)
            {
                mask[i] = true;
                count += 3;
                sum += bytes[(i * 4) + 2] + bytes[(i * 4) + 1] + bytes[i * 4];
            }
        }
        var mean = count == 0 ? 0 : sum / count;
        double norm = 0;
        for (var i = 0; i < w * h; i++)
        {
            if (!mask[i])
            {
                continue;
            }
            for (var c = 0; c < 3; c++)
            {
                var v = (float)(bytes[(i * 4) + 2 - c] - mean);
                t[(i * 3) + c] = v;
                norm += v * v;
            }
        }
        var scale = (float)(1 / (Math.Sqrt(norm) + 1e-6));
        for (var i = 0; i < t.Length; i++)
        {
            t[i] *= scale;
        }
        return new Template(name, t, mask, w, h, count);
    }

    static byte[] Bytes(Bitmap b)
    {
        var data = b.LockBits(new Rectangle(0, 0, b.Width, b.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        try
        {
            var bytes = new byte[data.Stride * b.Height];
            Marshal.Copy(data.Scan0, bytes, 0, bytes.Length);
            if (data.Stride == b.Width * 4)
            {
                return bytes;
            }
            var tight = new byte[b.Width * 4 * b.Height];
            for (var y = 0; y < b.Height; y++)
            {
                Buffer.BlockCopy(bytes, y * data.Stride, tight, y * b.Width * 4, b.Width * 4);
            }
            return tight;
        }
        finally
        {
            b.UnlockBits(data);
        }
    }

        static float[] Shrink(byte[] bytes, int w, int h, int by, out int sw, out int sh)
    {
        sw = w / by;
        sh = h / by;
        var o = new float[sw * sh * 3];
        var area = by * by;
        for (var y = 0; y < sh; y++)
        {
            for (var x = 0; x < sw; x++)
            {
                int r = 0, g = 0, b = 0;
                for (var yy = 0; yy < by; yy++)
                {
                    var at = ((((y * by) + yy) * w) + (x * by)) * 4;
                    for (var xx = 0; xx < by; xx++, at += 4)
                    {
                        b += bytes[at];
                        g += bytes[at + 1];
                        r += bytes[at + 2];
                    }
                }
                var i = ((y * sw) + x) * 3;
                o[i] = r / (float)area;
                o[i + 1] = g / (float)area;
                o[i + 2] = b / (float)area;
            }
        }
        return o;
    }

        static double Fit(float[] img, int iw, int ih, Template t, int x, int y)
    {
        if (x < 0 || y < 0 || x + t.W > iw || y + t.H > ih)
        {
            return -1;
        }
        double sum = 0, sq = 0, dot = 0;
        for (var yy = 0; yy < t.H; yy++)
        {
            var row = (((y + yy) * iw) + x) * 3;
            var trow = yy * t.W;
            for (var xx = 0; xx < t.W; xx++)
            {
                if (!t.Mask[trow + xx])
                {
                    continue;
                }
                var a = row + (xx * 3);
                var b = (trow + xx) * 3;
                float p0 = img[a], p1 = img[a + 1], p2 = img[a + 2];
                sum += p0 + p1 + p2;
                sq += (p0 * p0) + (p1 * p1) + (p2 * p2);
                dot += (p0 * t.T[b]) + (p1 * t.T[b + 1]) + (p2 * t.T[b + 2]);
            }
        }
        var varr = sq - (sum * sum / t.Count);

        return varr < 1 ? 0 : dot / Math.Sqrt(varr);
    }

        double kMul = 1, lastMul = 1;

        public bool TryOtherSizes { get; set; } = true;

        public List<FateCard> Read(Bitmap window, int fullWidth = 0, int left = 0)
    {

        kMul = 1;
        SizeFix = 1;
        var cards = ReadAt(window, fullWidth, left);
        if ((cards.Any(f => f.Row == "choice") && !ConfirmMissed) || cards.Any(f => f.Row is "bosshand" or "slot"))
        {
            return cards;
        }

        var wide = fullWidth > 0 ? fullWidth : window.Width;
        var tries = new List<double>();
        if (lastMul != 1)
        {
            tries.Add(lastMul);
        }
        if (TryOtherSizes)
        {
            if (wide < window.Height * 16.0 / 9 - 2)
            {
                tries.Add(wide / 2560.0 / (window.Height / 1440.0));
            }
            tries.AddRange([0.9, 1.1, 0.8, 1.2]);
        }
        var kept = (OpenSlots, FreeSlots, ConfirmSure, ConfirmMissed, LastScale, bigLast);
        foreach (var m in tries.Select(m => Math.Round(m, 3)).Where(m => m != 1).Distinct())
        {
            kMul = m;
            var offer = ReadBig(window, left);
            if (offer.Any(f => f.Row == "choice") && !ConfirmMissed)
            {
                var found = ReadAt(window, fullWidth, left);
                if (found.Any(f => f.Row == "choice") && !ConfirmMissed)
                {
                    lastMul = m;
                    SizeFix = m;
                    kMul = 1;
                    return found;
                }
            }
        }

        if (TryOtherSizes)
        {
            lastMul = 1;
        }
        kMul = 1;
        (OpenSlots, FreeSlots, ConfirmSure, ConfirmMissed, LastScale, bigLast) = kept;
        return cards;
    }

        public double SizeFix { get; private set; } = 1;

    List<FateCard> ReadAt(Bitmap window, int fullWidth, int left)
    {

        var now = ReadBig(window, left);
        if (now.Count > 0 && now.Any(f => f.Row == "choice") && !ConfirmMissed)
        {
            LastScale = BigCard;
            return now;
        }
        if (now.Count > 0)
        {

            var missed = ConfirmMissed;
            var slots = ReadOld(window, fullWidth, left, BigBoss);
            ConfirmMissed = missed;

            if (now.All(f => f.Y > 850 * window.Height / 1440.0) && (OpenSlots >= 0 || FreeSlots >= 0 || slots.Any(f => f.Row == "slot")))
            {
                LastScale = BigBoss;
                var placed = slots.Where(f => f.Row == "slot").ToList();
                ConfirmMissed = false;
                return [.. placed, .. now.Select(f => f with { Row = "bosshand" })];
            }
            LastScale = BigCard;
            return now;
        }

        var boss = ReadOld(window, fullWidth, left, BigBoss);
        if (boss.Count > 0 || OpenSlots >= 0 || FreeSlots >= 0)
        {
            LastScale = BigBoss;
            return boss;
        }
        var old = ReadOld(window, fullWidth, left);
        if (old.Count > 0)
        {
            LastScale = 1;
        }
        return old;
    }

        public double LastScale { get; private set; } = 1;

    const double BigCard = 1.18;
    const double BigBoss = 1.18;
    const double BigIcon = 1.16;
    const int BigIconY = 256;
    static readonly int[] BigIconX = [-34, 0, 34, -68, 68];
    const int BigConfirmY = 331;
    const int BigSame = 120;
    const int BigRows = 180;
    const int BossSlotY = 396;
    const int BossHandY = 1052;
    readonly Dictionary<int, (List<Template> Cards, List<Template> Icons, Template? Confirm)> bigSized = [];
    List<(double Sure, int X, int Y)> bigLast = [];

        List<FateCard> ReadBig(Bitmap window, int left)
    {
        var found = new List<FateCard>();
        OpenSlots = -1;
        FreeSlots = -1;
        ConfirmSure = 0;
        ConfirmMissed = false;
        if (!Ready || window.Height < 600)
        {
            return found;
        }
        int w = window.Width, h = window.Height;
        var k = h / 1440.0 * kMul;
        var bigKey = HashCode.Combine(h, Math.Round(kMul * 1000));
        if (!bigSized.TryGetValue(bigKey, out var set))
        {
            int cw = (int)(211 * Scale * BigCard * k / D), ch = (int)(197 * Scale * BigCard * k / D);
            int iw = (int)Math.Round(44 * BigIcon * k / 2), ih = (int)Math.Round(41 * BigIcon * k / 2);
            Template? confirm = confirmBigArt is null ? null : Make("confirm", confirmBigArt, (int)Math.Round(confirmBigArt.Width * k / 2), (int)Math.Round(confirmBigArt.Height * k / 2));
            set = ([.. cardArt.Select(c => Make(c.Name, c.Picture, cw, ch))], [.. iconArt.Select(c => Make(c.Name, c.Picture, iw, ih))], confirm);
            bigSized[bigKey] = set;
        }
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var bytes = Bytes(window);
        var eighth = Shrink(bytes, w, h, D, out var ew, out var eh);
        var half = Shrink(bytes, w, h, 2, out var hw, out var hh);
        int tw = set.Cards[0].W, th = set.Cards[0].H;
        Times = "prep " + clock.ElapsedMilliseconds;

        List<(double Sure, int X, int Y)> Search()
        {
            var ys = Enumerable.Range(0, eh - th).Where(y => y % 4 == 0 && y * D >= 120 * k && y * D <= 1150 * k).ToArray();
            var xs = Enumerable.Range(0, ew - tw).Where(x => x % 4 == 0).ToArray();
            var coarse = new (double Sure, int X, int Y)[ys.Length * xs.Length];
            Parallel.For(0, coarse.Length, i =>
            {
                int x = xs[i % xs.Length], y = ys[i / xs.Length];
                double best = 0;
                foreach (var t in set.Cards)
                {
                    best = Math.Max(best, Fit(eighth, ew, eh, t, x, y));
                }
                coarse[i] = (best, x, y);
            });
            var found0 = new List<(double Sure, int X, int Y)>();
            foreach (var c in coarse.Where(c => c.Sure >= 0.38).OrderByDescending(c => c.Sure))
            {
                if (found0.Count >= 10)
                {
                    break;
                }
                if (!found0.Any(p => Math.Abs(p.X - c.X) < tw * 0.8 && Math.Abs(p.Y - c.Y) < th * 0.8))
                {
                    found0.Add(c);
                }
            }
            return found0;
        }
        (double Sure, string Fate, int X, int Y)[] Refine(List<(double Sure, int X, int Y)> picks)
        {
            var seen = new (double Sure, string Fate, int X, int Y)[picks.Count];
            Parallel.For(0, picks.Count, i =>
            {
                (double Sure, string Fate, int X, int Y) best = (0, "", 0, 0);
                for (var dy = -4; dy <= 4; dy++)
                {
                    for (var dx = -4; dx <= 4; dx++)
                    {
                        int px = picks[i].X + dx, py = picks[i].Y + dy;
                        foreach (var t in set.Cards)
                        {
                            var fit = Fit(eighth, ew, eh, t, px, py);
                            if (fit > best.Sure)
                            {
                                best = (fit, t.Name, (int)((px + (tw / 2.0)) * D), (int)((py + (th / 2.0)) * D));
                            }
                        }
                    }
                }
                seen[i] = best;
            });
            return seen;
        }

        var seen = Refine(Search());
        Times += " refine " + clock.ElapsedMilliseconds;
        var cardsAt = new List<(double Sure, string Fate, int X, int Y)>();
        foreach (var s in seen.Where(s => s.Sure >= 0.5).OrderByDescending(s => s.Sure))
        {
            if (!cardsAt.Any(f => Math.Abs(f.X - s.X) < BigSame * k && Math.Abs(f.Y - s.Y) < BigSame * k))
            {
                cardsAt.Add(s);
            }
        }

        var strongRow = cardsAt.Where(c => c.Sure >= 0.8).ToList();
        if (strongRow.Count >= 1)
        {
            var rowY = strongRow.OrderBy(c => c.Y).First().Y;

            var inRow = cardsAt.Where(c => c.Sure >= 0.8 && Math.Abs(c.Y - rowY) < 60 * k).ToList();
            var gap = 344 * k / 2;
            var lo = inRow.Min(c => c.X) - (gap * 4);
            var hi = inRow.Max(c => c.X) + (gap * 4);
            var tries = new List<(int X, int Y)>();
            for (var x = inRow.Min(c => c.X) % gap; x <= hi; x += gap)
            {
                if (x >= lo && x > tw * D / 2 && x < w - (tw * D / 2) && !cardsAt.Any(c => c.Sure >= 0.8 && Math.Abs(c.X - x) < 120 * k && Math.Abs(c.Y - rowY) < 120 * k))
                {
                    tries.Add(((int)Math.Round((x / D) - (tw / 2.0)), (int)Math.Round((rowY / (double)D) - (th / 2.0))));
                }
            }
            var more = Refine([.. tries.Select(t => (0.0, t.X, t.Y))]);
            foreach (var m in more.Where(m => m.Sure >= 0.42 && Math.Abs(m.Y - rowY) < 40 * k).OrderByDescending(m => m.Sure))
            {
                bool Near((double Sure, string Fate, int X, int Y) c) => Math.Abs(c.X - m.X) < BigSame * k && Math.Abs(c.Y - m.Y) < BigSame * k;
                if (!cardsAt.Any(c => Near(c) && c.Sure >= m.Sure))
                {
                    cardsAt.RemoveAll(Near);
                    cardsAt.Add(m);
                }
            }
        }

        if (cardsAt.Any(c => c.Sure >= 0.8 && Math.Abs(c.Y - (BossSlotY * k)) < 40 * k))
        {
            var handY = BossHandY * k;
            var tries = new List<(int X, int Y)>();
            for (var n = -4; n <= 4; n++)
            {
                var x = (w / 2.0) + (n * 172 * k);
                if (x > tw * D / 2 && x < w - (tw * D / 2) && !cardsAt.Any(c => Math.Abs(c.X - x) < 120 * k && Math.Abs(c.Y - handY) < 120 * k))
                {
                    tries.Add(((int)Math.Round((x / D) - (tw / 2.0)), (int)Math.Round((handY / D) - (th / 2.0))));
                }
            }
            var more = Refine([.. tries.Select(t => (0.0, t.X, t.Y))]);
            foreach (var m in more.Where(m => m.Sure >= 0.42 && Math.Abs(m.Y - handY) < 40 * k).OrderByDescending(m => m.Sure))
            {
                if (!cardsAt.Any(c => Math.Abs(c.X - m.X) < BigSame * k && Math.Abs(c.Y - m.Y) < BigSame * k))
                {
                    cardsAt.Add(m);
                }
            }
        }

        var read = new FateCard?[cardsAt.Count];
        Parallel.For(0, cardsAt.Count, n =>
        {
            var s = cardsAt[n];
            var got = new (double Sure, string Name, int Dx, int Dy)[5];
            var offsets = BigIconX;
            int iw = set.Icons[0].W, ih = set.Icons[0].H;
            Parallel.For(0, 5, o =>
            {
                for (var dy = -5; dy <= 5; dy++)
                {
                    for (var dx = -3; dx <= 3; dx++)
                    {
                        int px = (int)Math.Round(((s.X + (offsets[o] * k)) / 2) - (iw / 2.0)) + dx, py = (int)Math.Round(((s.Y + (BigIconY * k)) / 2) - (ih / 2.0)) + dy;
                        foreach (var t in set.Icons)
                        {
                            var fit = Fit(half, hw, hh, t, px, py);
                            if (fit > got[o].Sure)
                            {
                                got[o] = (fit, t.Name, dx * 2, dy * 2);
                            }
                        }
                    }
                }
            });
            var two = Math.Max(got[0].Sure, got[2].Sure);
            var three = got[3].Sure >= 0.75 && got[4].Sure >= 0.75 && got[1].Sure >= 0.75;
            var chosen = three ? [got[3], got[1], got[4]] : got[1].Sure > two + 0.05 ? new[] { got[1] } : [got[0], got[2]];
            var places = three ? new[] { BigIconX[3], 0, BigIconX[4] } : chosen.Length == 1 ? [0] : new[] { BigIconX[0], BigIconX[2] };
            var keep = Enumerable.Range(0, chosen.Length).Where(i => chosen[i].Sure >= 0.6).ToArray();
            var strong = keep.Select(i => chosen[i]).ToArray();
            if (strong.Length == 0 || strong.Max(c => c.Sure) < 0.8)
            {
                return;
            }

            var under = keep.Select(i =>
            {
                int ix = (int)Math.Round(s.X + (places[i] * k)) + chosen[i].Dx, iy = (int)Math.Round(s.Y + (BigIconY * k)) + chosen[i].Dy;
                int bright = 0, all = 0;
                for (var y = iy + (int)(BigUnderTop * k); y <= iy + (int)(BigUnderBottom * k); y++)
                {
                    for (var x = ix - (int)(BigUnderSide * k); x <= ix + (int)(BigUnderSide * k); x++)
                    {
                        if (x < 0 || y < 0 || x >= w || y >= h)
                        {
                            continue;
                        }
                        var at = ((y * w) + x) * 4;
                        int b = bytes[at], g = bytes[at + 1], r = bytes[at + 2];
                        all++;
                        if (Math.Max(r, Math.Max(g, b)) > 100 && b >= r - 12)
                        {
                            bright++;
                        }
                    }
                }
                return all == 0 ? 0 : bright / (double)all;
            }).ToArray();
            read[n] = new FateCard(s.Fate, s.Sure, s.X, s.Y, "choice", [.. strong.Select(c => c.Name)], strong.Max(c => c.Sure)) { Under = under, Combo = [.. under.Select(u => u >= BigComboBright)] };
        });
        found = [.. read.Where(c => c is not null).Select(c => c!)];

        if (found.Count > 0)
        {
            var top = found.Min(f => f.Y);
            found = [.. found.Select(f => f.Y > top + (BigRows * k) ? f with { Row = "hand" } : f)];
        }
        Times += " icons " + clock.ElapsedMilliseconds;

        if (found.Count > 0 && set.Confirm is { } button)
        {
            var row = found.Where(f => f.Row == "choice").ToList();
            var bx = w / 2.0;
            var by = row.Average(f => f.Y) + (BigConfirmY * k);
            double best = 0;
            for (var dy = -26; dy <= 26; dy++)
            {
                for (var dx = -10; dx <= 10; dx++)
                {
                    best = Math.Max(best, Fit(half, hw, hh, button, (int)Math.Round((bx / 2) - (button.W / 2.0)) + dx, (int)Math.Round((by / 2) - (button.H / 2.0)) + dy));
                }
            }
            ConfirmSure = best;

            ConfirmMissed = best < 0.55;
        }

        var offerNow = found.Where(f => f.Row == "choice").ToList();
        bigLast = offerNow.Count >= 2 ? [.. offerNow.Select(f => (f.Sure, (int)Math.Round((f.X / (double)D) - (tw / 2.0)), (int)Math.Round((f.Y / (double)D) - (th / 2.0))))] : [];
        return [.. found.OrderBy(f => f.X).Select(f => f with { X = f.X + left })];
    }

        public bool ConfirmMissed { get; private set; }

        public string Times { get; private set; } = "";

    public static int BigUnderTop = 24, BigUnderBottom = 39, BigUnderSide = 25;
    public static double BigComboBright = 0.02;

    List<FateCard> ReadOld(Bitmap window, int fullWidth, int left, double u = 1)
    {
        var found = new List<FateCard>();
        if (!Ready || window.Height < 600)
        {
            return found;
        }
        int w = window.Width, h = window.Height;
        var mid = ((fullWidth > 0 ? fullWidth : w) / 2.0) - left;
        var k = h / 1440.0 * kMul;
        var key = HashCode.Combine(h, Math.Round(u * 100), Math.Round(kMul * 1000));
        if (!sized.TryGetValue(key, out var set))
        {
            int cw = (int)(211 * Scale * k * u / D), ch = (int)(197 * Scale * k * u / D);
            int iw = (int)Math.Round(44 * Scale * k * u / 2), ih = (int)Math.Round(41 * Scale * k * u / 2);
            set = ([.. cardArt.Select(c => Make(c.Name, c.Picture, cw, ch))], [.. iconArt.Select(c => Make(c.Name, c.Picture, iw, ih))]);
            sized[key] = set;
        }
        var bytes = Bytes(window);
        var eighth = Shrink(bytes, w, h, D, out var ew, out var eh);
        var half = Shrink(bytes, w, h, 2, out var hw, out var hh);
        int tw = set.Cards[0].W, th = set.Cards[0].H;

        var steps = new[] { -600, -450, -300, -150, 0, 150, 300, 450, 600 };
        var rows = new (string Row, int Y, int[] Columns, bool Icons)[]
        {
            ("choice", 690, steps, true),
            ("choice", 482, steps, true),
            ("hand", 1030, steps, true),
            ("bosshand", 958, steps, true),
            ("slot", 400, [-417, 0, 417], false),
        };

        var spots = rows.SelectMany(r => r.Columns.Select(c => (r.Row, r.Y, Column: c, r.Icons))).ToArray();
        var hits = new (double Sure, string Fate, int X, int Y, string Row, bool Icons)?[spots.Length];
        Parallel.For(0, spots.Length, i =>
        {
            var (row, y, column, icons) = spots[i];
            {
                var cx = mid + (column * k * u);
                var cy = y * k;
                (double Sure, string Fate, int X, int Y) best = (0, "", 0, 0);
                for (var dy = -3; dy <= 3; dy++)
                {
                    for (var dx = -1; dx <= 1; dx++)
                    {
                        int px = (int)Math.Round((cx / D) - (tw / 2.0)) + dx, py = (int)Math.Round((cy / D) - (th / 2.0)) + dy;
                        foreach (var t in set.Cards)
                        {
                            var fit = Fit(eighth, ew, eh, t, px, py);
                            if (fit > best.Sure)
                            {
                                best = (fit, t.Name, (int)(((px + (tw / 2.0)) * D)), (int)((py + (th / 2.0)) * D));
                            }
                        }
                    }
                }
                if (best.Sure >= 0.55)
                {
                    hits[i] = (best.Sure, best.Fate, best.X, best.Y, row, icons);
                }
            }
        });
        var seen = hits.Where(x => x is not null).Select(x => x!.Value).ToList();
        foreach (var s in seen.OrderByDescending(s => s.Sure))
        {
            if (found.Any(f => Math.Abs(f.X - s.X) < 100 * k * u && Math.Abs(f.Y - s.Y) < 100 * k * u))
            {
                continue;
            }
            if (!s.Icons)
            {

                if (s.Sure >= 0.6)
                {
                    found.Add(new FateCard(s.Fate, s.Sure, s.X, s.Y, s.Row, [], 0));
                }
                continue;
            }

            var got = new (double Sure, string Name, int Dx, int Dy)[5];
            var offsets = new[] { -28, 0, 28, -53, 53 };
            int iw = set.Icons[0].W, ih = set.Icons[0].H;
            Parallel.For(0, 5, o =>
            {
                for (var dy = -5; dy <= 5; dy++)
                {
                    for (var dx = -3; dx <= 3; dx++)
                    {
                        int px = (int)Math.Round(((s.X + (offsets[o] * k * u)) / 2) - (iw / 2.0)) + dx, py = (int)Math.Round(((s.Y + (205 * k * u)) / 2) - (ih / 2.0)) + dy;
                        foreach (var t in set.Icons)
                        {
                            var fit = Fit(half, hw, hh, t, px, py);
                            if (fit > got[o].Sure)
                            {
                                got[o] = (fit, t.Name, dx * 2, dy * 2);
                            }
                        }
                    }
                }
            });
            var two = Math.Max(got[0].Sure, got[2].Sure);
            var three = got[3].Sure >= 0.75 && got[4].Sure >= 0.75 && got[1].Sure >= 0.75;
            var chosen = three ? [got[3], got[1], got[4]] : got[1].Sure > two + 0.05 ? new[] { got[1] } : [got[0], got[2]];
            var places = three ? new[] { -53, 0, 53 } : chosen.Length == 1 ? [0] : new[] { -28, 28 };
            var keep = Enumerable.Range(0, chosen.Length).Where(i => chosen[i].Sure >= 0.6).ToArray();
            var strong = keep.Select(i => chosen[i]).ToArray();
            if (strong.Length == 0 || strong.Max(c => c.Sure) < 0.82)
            {
                continue;
            }

            var under = keep.Select(i =>
            {
                int ix = (int)Math.Round(s.X + (places[i] * k * u)) + chosen[i].Dx, iy = (int)Math.Round(s.Y + (205 * k * u)) + chosen[i].Dy;
                int bright = 0, all = 0;
                for (var y = iy + (int)(19 * k * u); y <= iy + (int)(31 * k * u); y++)
                {
                    for (var x = ix - (int)(20 * k * u); x <= ix + (int)(20 * k * u); x++)
                    {
                        if (x < 0 || y < 0 || x >= w || y >= h)
                        {
                            continue;
                        }
                        var at = ((y * w) + x) * 4;
                        int b = bytes[at], g = bytes[at + 1], r = bytes[at + 2];
                        all++;
                        if (Math.Max(r, Math.Max(g, b)) > 100 && b >= r - 12)
                        {
                            bright++;
                        }
                    }
                }
                return all == 0 ? 0 : bright / (double)all;
            }).ToArray();
            found.Add(new FateCard(s.Fate, s.Sure, s.X, s.Y, s.Row, [.. strong.Select(c => c.Name)], strong.Max(c => c.Sure)) { Under = under, Combo = [.. under.Select(u => u >= ComboBright)] });
        }

        OpenSlots = -1;
        FreeSlots = -1;
        if (lockedArt is not null && openArt is not null)
        {
            if (!slotSized.TryGetValue(key, out var slot))
            {
                int sw2 = (int)Math.Round(lockedArt.Width * k * u / D), sh2 = (int)Math.Round(lockedArt.Height * k * u / D);
                slot = (Make("locked", lockedArt, sw2, sh2), Make("open", openArt, sw2, sh2));
                slotSized[key] = slot;
            }
            int open = 0, free = 0, known = 0, unsure = 0;
            foreach (var column in new[] { -417, 0, 417 })
            {
                var sx = mid + (column * k * u);
                double locked = 0, empty = 0;
                for (var dy = -3; dy <= 3; dy++)
                {
                    for (var dx = -2; dx <= 2; dx++)
                    {
                        int px = (int)Math.Round((sx / D) - (slot.Locked.W / 2.0)) + dx, py = (int)Math.Round((400 * k / D) - (slot.Locked.H / 2.0)) + dy;
                        locked = Math.Max(locked, Fit(eighth, ew, eh, slot.Locked, px, py));
                        empty = Math.Max(empty, Fit(eighth, ew, eh, slot.Open, px, py));
                    }
                }
                var inSlot = found.FirstOrDefault(f => f.Row == "slot" && Math.Abs(f.X - sx) < 150 * k * u);
                if (locked >= 0.7 || empty >= 0.7)
                {

                    if (inSlot is not null && inSlot.Sure < 0.8)
                    {
                        found.Remove(inSlot);
                    }
                    known++;
                    if (locked < 0.7)
                    {
                        open++;
                        free++;
                    }
                }
                else if (inSlot is not null)
                {
                    open++;
                    known++;
                }
                else
                {
                    unsure++;
                }
            }

            if (known > 0)
            {

                OpenSlots = unsure == 0 ? open : -1;
                FreeSlots = free;
            }
            if (!found.Any(f => f.Row is "bosshand") && known < 3)
            {
                found.RemoveAll(f => f.Row == "slot" && f.Sure < 0.8);
            }
        }

        var offered = found.Where(f => f.Row == "choice").ToList();
        if (offered.Count > 0 && confirmArt is not null)
        {
            if (!confirmSized.TryGetValue(key, out var button))
            {
                button = Make("confirm", confirmArt, (int)Math.Round(confirmArt.Width * k * u / 2), (int)Math.Round(confirmArt.Height * k * u / 2));
                confirmSized[key] = button;
            }
            var by = offered.Average(f => f.Y) + (291 * k * u);
            double best = 0;
            for (var dy = -12; dy <= 12; dy++)
            {
                for (var dx = -4; dx <= 4; dx++)
                {
                    best = Math.Max(best, Fit(half, hw, hh, button, (int)Math.Round((mid / 2) - (button.W / 2.0)) + dx, (int)Math.Round((by / 2) - (button.H / 2.0)) + dy));
                }
            }
            ConfirmSure = best;
            if (best < 0.6)
            {
                found = [.. found.Select(f => f.Row == "choice" ? f with { Row = "collected" } : f)];
            }
        }
        return [.. found.OrderBy(f => f.Row is "slot" ? 0 : f.Row is "choice" ? 1 : 2).ThenBy(f => f.X).Select(f => f with { X = f.X + left })];
    }
}
