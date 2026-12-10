// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Graphics.Imaging;
using Windows.Media.Ocr;

namespace LabMate;

static class FmScreenRead
{
    static OcrEngine? engine;
    static readonly SemaphoreSlim ocrTurn = new(1, 1);
    static bool engineTried;

        public static OcrEngine? Engine
    {
        get
        {
            if (!engineTried)
            {
                engineTried = true;
                try
                {
                    engine = OcrEngine.TryCreateFromLanguage(new Windows.Globalization.Language("en-US")) ?? OcrEngine.TryCreateFromUserProfileLanguages();
                }
                catch (Exception e) when (e is COMException or ArgumentException or InvalidOperationException)
                {
                    engine = null;
                }
            }
            return engine;
        }
    }

    static Rectangle Mid(Rectangle g, double top, double height, double width)
    {
        var h = g.Height;
        var w = (int)(width * h);
        var r = new Rectangle(g.Left + g.Width / 2 - w / 2, g.Top + (int)(top * h), w, Math.Max(8, (int)(height * h)));
        return Rectangle.Intersect(r, g);
    }

        public static Rectangle PauseBox(Rectangle g) => Mid(g, 0.12, 0.42, 0.50);

        public static Rectangle EscMenuBox(Rectangle g) => new(g.X + g.Width / 2 - (int)(g.Height * 0.165), g.Y + (int)(g.Height * 0.15), (int)(g.Height * 0.33), (int)(g.Height * 0.40));

        public static Rectangle DeathBox(Rectangle g) => Mid(g, 0.63, 0.17, 0.60);

        public static Rectangle BannerBox(Rectangle g) => Mid(g, 0.74, 0.10, 0.60);

        public static Rectangle RewardBox(Rectangle g)
    {
        var h = g.Height;
        return Rectangle.Intersect(new Rectangle(g.Left + (int)((g.Width - (0.616 * h)) / 2) - (int)(0.2 * h), g.Top + (int)(0.33 * h), (int)(0.4 * h), (int)(0.10 * h)), g);
    }

        public static Rectangle CursorBox(Rectangle g, Point p)
    {
        var h = g.Height;
        var r = new Rectangle(p.X - (int)(0.28 * h), p.Y - (int)(0.11 * h), (int)(0.56 * h), (int)(0.14 * h));
        return Rectangle.Intersect(r, g);
    }

        static readonly HashSet<string> SelectNotNames = ["PLAY", "CREATE", "DELETE", "JOIN", "LOGIN", "LOG", "IN", "BACK", "OPTIONS", "EXIT", "LEVEL", "ACT", "RUNNING", "NOW", "ENDS", "WEEK", "WEEKS", "DAYS", "STANDARD", "HARDCORE", "CHARACTER", "CHARACTERS", "SELECT", "SORCERESS", "WITCH", "WARRIOR", "RANGER", "MONK", "MERCENARY", "HUNTRESS", "DRUID"];

        public static async Task<string> SelectName(Bitmap block, Point p, int h)
    {
        foreach (var k in new[] { 1.0, 2.0 })
        {
            List<(string Text, Rectangle Box)> lines;
            if (k == 1.0)
            {
                lines = await Lines(block);
            }
            else
            {
                using var big = new Bitmap((int)(block.Width * k), (int)(block.Height * k), PixelFormat.Format24bppRgb);
                using (var g = Graphics.FromImage(big))
                {
                    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    g.DrawImage(block, 0, 0, big.Width, big.Height);
                }
                lines = [.. (await Lines(big)).Select(l => (l.Text, new Rectangle((int)(l.Box.X / k), (int)(l.Box.Y / k), (int)(l.Box.Width / k), (int)(l.Box.Height / k))))];
            }

            var under = lines.Where(l => l.Box.Contains(p.X, Math.Clamp(p.Y, l.Box.Top, l.Box.Bottom - 1)) && Math.Abs(l.Box.Top + l.Box.Height / 2 - p.Y) < 0.012 * h).Select(l => Squash(l.Text)).FirstOrDefault() ?? "";
            if (under is "PLAY" or "CREATE" or "DELETE" or "JOIN" or "LOGIN")
            {
                return "";
            }
            var name = lines.Where(l =>
                {
                    var t = l.Text.Trim();
                    if (!System.Text.RegularExpressions.Regex.IsMatch(t, "^[A-Za-z][A-Za-z_]{2,23}$") || SelectNotNames.Contains(t.ToUpperInvariant()))
                    {
                        return false;
                    }
                    var mid = l.Box.Top + l.Box.Height / 2;

                    return mid <= p.Y + 0.015 * h && p.Y - mid <= 0.085 * h && p.X >= l.Box.Left - 0.03 * h && p.X <= l.Box.Left + 0.3 * h;
                })
                .OrderBy(l => p.Y - (l.Box.Top + l.Box.Height / 2))
                .Select(l => l.Text.Trim()).FirstOrDefault();
            if (name is not null)
            {
                return name;
            }
        }
        return "";
    }

        public static Rectangle SelectListBox(Rectangle g)
    {
        var h = g.Height;
        return Rectangle.Intersect(new Rectangle(g.Right - (int)(0.37 * h), g.Top + (int)(0.14 * h), (int)(0.355 * h), (int)(0.66 * h)), g);
    }

    public record SelectCard(string Name, int Level, string Class, int Act, string Area, int Y, double Lit);

        public static async Task<List<SelectCard>> SelectCards(Bitmap block, int h)
    {
        var cards = await SelectCardsAt(block, h, 2.0);

        if (cards.Count > 0 && cards.MaxBy(c => c.Lit) is { } lit && (lit.Level == 0 || lit.Act == 0))
        {
            var top = Math.Max(0, lit.Y - (int)(0.02 * h));
            var r = new Rectangle(0, top, block.Width, Math.Min(block.Height - top, (int)(0.105 * h)));
            if (r.Height > 8)
            {
                using var one = block.Clone(r, PixelFormat.Format24bppRgb);
                if ((await SelectCardsAt(one, h, 3.0)).FirstOrDefault() is { } again)
                {
                    var i = cards.IndexOf(lit);
                    cards[i] = lit with
                    {
                        Level = lit.Level > 0 ? lit.Level : again.Level,
                        Class = lit.Level > 0 ? lit.Class : again.Class,
                        Act = lit.Act > 0 ? lit.Act : again.Act,
                        Area = lit.Act > 0 ? lit.Area : again.Area,
                    };
                }
            }
        }
        return cards;
    }

    static async Task<List<SelectCard>> SelectCardsAt(Bitmap block, int h, double k)
    {
        List<(string Text, Rectangle Box)> lines;
        using (var big = new Bitmap((int)(block.Width * k), (int)(block.Height * k), PixelFormat.Format24bppRgb))
        {
            using (var gg = Graphics.FromImage(big))
            {
                gg.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                gg.DrawImage(block, 0, 0, big.Width, big.Height);
            }
            lines = [.. (await Lines(big)).Select(l => (l.Text, new Rectangle((int)(l.Box.X / k), (int)(l.Box.Y / k), (int)(l.Box.Width / k), (int)(l.Box.Height / k))))];
        }
        lines.Sort((a, b) => a.Box.Top.CompareTo(b.Box.Top));
        var cards = new List<SelectCard>();
        foreach (var (text, box) in lines)
        {
            var t = text.Trim();
            if (box.Left > 0.05 * h || !System.Text.RegularExpressions.Regex.IsMatch(t, "^[A-Za-z][A-Za-z_]{2,23}$") || SelectNotNames.Contains(t.ToUpperInvariant()))
            {
                continue;
            }
            var y = box.Top + (box.Height / 2);
            int level = 0, act = 0;
            string cls = "", area = "";
            foreach (var (t2, b2) in lines)
            {
                var y2 = b2.Top + (b2.Height / 2);
                if (y2 <= y + (0.005 * h) || y2 - y > 0.085 * h)
                {
                    continue;
                }
                if (level == 0 && System.Text.RegularExpressions.Regex.Match(t2, @"(?i)\bLe?ve?l\s*(\d{1,3})\s+([A-Za-z][A-Za-z ]+)") is { Success: true } lv)
                {
                    level = int.Parse(lv.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
                    cls = System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(lv.Groups[2].Value.Trim().ToLowerInvariant());
                }
                else if (act == 0 && System.Text.RegularExpressions.Regex.Match(t2, @"(?i)\bAct\s*(\d)\s*[:;.]?\s*(.*)$") is { Success: true } ac)
                {
                    act = ac.Groups[1].Value[0] - '0';
                    area = ac.Groups[2].Value.Trim();
                }
            }
            cards.Add(new SelectCard(t, level, cls, act, area, y, SelectLit(block, y, h)));
        }
        return cards;
    }

        static double SelectLit(Bitmap block, int y, int h)
    {
        int x0 = Math.Max(0, block.Width - (int)(0.185 * h)), x1 = Math.Max(x0 + 1, block.Width - (int)(0.055 * h));
        int y0 = Math.Max(0, y - (int)(0.01 * h)), y1 = Math.Min(block.Height, y + (int)(0.01 * h));
        double sum = 0;
        var n = 0;
        for (var yy = y0; yy < y1; yy += 2)
        {
            for (var xx = x0; xx < x1; xx += 2)
            {
                var c = block.GetPixel(xx, yy);
                sum += (c.R + c.G + c.B) / 3.0;
                n++;
            }
        }
        return n == 0 ? 0 : sum / n;
    }

        public static Rectangle SheetHeadBox(Rectangle g)
    {
        var h = g.Height;
        return Rectangle.Intersect(new Rectangle(g.Left + (int)(0.05 * h), g.Top + (int)(0.085 * h), (int)(0.35 * h), (int)(0.06 * h)), g);
    }

        public static async Task<(string Name, int Level, string Class)?> ReadSheetHead(Bitmap block, int h)
    {
        const double k = 2.0;
        List<(string Text, Rectangle Box)> lines;
        using (var big = new Bitmap((int)(block.Width * k), (int)(block.Height * k), PixelFormat.Format24bppRgb))
        {
            using (var gg = Graphics.FromImage(big))
            {
                gg.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                gg.DrawImage(block, 0, 0, big.Width, big.Height);
            }
            lines = await Lines(big);
        }
        string? name = null;
        int level = 0;
        var cls = "";
        foreach (var (text, _) in lines)
        {
            var t = text.Trim();
            if (System.Text.RegularExpressions.Regex.Match(t, @"(?i)\bLe?ve?l\s*(\d{1,3})\s+([A-Za-z][A-Za-z ]+)") is { Success: true } lv)
            {
                level = int.Parse(lv.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
                cls = System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(lv.Groups[2].Value.Trim().ToLowerInvariant());
            }
            else if (name is null && System.Text.RegularExpressions.Regex.IsMatch(t, "^[A-Za-z][A-Za-z_]{2,23}$") && !SelectNotNames.Contains(t.ToUpperInvariant()))
            {
                name = t;
            }
        }
        return name is not null && level > 0 ? (name, level, cls) : null;
    }

        public static Rectangle ResBox(Rectangle g)
    {
        var h = g.Height;
        return Rectangle.Intersect(new Rectangle(g.Left + (int)(0.04 * h), g.Top + (int)(0.40 * h), (int)(0.54 * h), (int)(0.13 * h)), g);
    }

    public static readonly string[] ResNames = ["fire", "cold", "lightning", "chaos"];

        public static Rectangle ResCell(int h, int i) => i switch
    {
        0 => R(h, 0.15, 0.040, 0.11, 0.026),
        1 => R(h, 0.41, 0.040, 0.115, 0.026),
        2 => R(h, 0.15, 0.093, 0.11, 0.026),
        3 => R(h, 0.41, 0.093, 0.115, 0.026),
        4 => R(h, 0.20, 0.0, 0.22, 0.03),
        5 => R(h, 0.0, 0.030, 0.54, 0.046),
        _ => R(h, 0.0, 0.083, 0.54, 0.046),
    };

    static Rectangle R(int h, double x, double y, double w, double hh) => new((int)(x * h), (int)(y * h), (int)(w * h), (int)(hh * h));

        public static async Task<Dictionary<string, string>?> ReadRes(Bitmap block, int h)
    {
        var found = false;
        foreach (var (px, gray) in new[] { (45.0, false), (30.0, true), (60.0, false) })
        {
            using var head = Plain(block, ResCell(h, 4), px / (0.014 * h), gray);
            var s = Squash(await Text(head));
            if (s.Contains("RESIST") || s.Contains("SISTANCES"))
            {
                found = true;
                break;
            }
        }
        if (!found)
        {
            return null;
        }
        var red = new bool[4];
        for (var i = 0; i < 4; i++)
        {
            using var cell = Cut(block, ResCell(h, i));
            red[i] = IsRed(cell);
        }
        var got = new int?[4];
        foreach (var (px, gray) in new[] { (45.0, false), (30.0, false), (45.0, true), (60.0, false), (30.0, true), (60.0, true) })
        {
            for (var row = 0; row < 2; row++)
            {
                if (got[row * 2] is not null && got[row * 2 + 1] is not null)
                {
                    continue;
                }
                var k = px / (0.014 * h);
                var mid = 20 + 0.31 * h * k;
                using var strip = Plain(block, ResCell(h, 5 + row), k, gray);
                foreach (var (text, box) in await Lines(strip))
                {
                    var v = ParseRes(System.Text.RegularExpressions.Regex.Replace(text, "[A-Za-z]{3,}", " "));
                    var col = row * 2 + (box.Left + box.Width / 2 > mid ? 1 : 0);
                    if (v is not null && got[col] is null)
                    {
                        got[col] = v;
                    }
                }
            }
            if (got.All(v => v is not null))
            {
                break;
            }
        }
        var vals = new Dictionary<string, string>();
        for (var i = 0; i < 4; i++)
        {
            var v = got[i];
            if (red[i] && v > 0)
            {
                v = -v;
            }
            vals[ResNames[i]] = v is { } n && (!red[i] || n < 0) ? n.ToString() : red[i] ? "<0" : "?";
        }
        return vals;
    }

        public static Rectangle VitalsBox(Rectangle g)
    {
        var h = g.Height;
        return Rectangle.Intersect(new Rectangle(g.Left + (int)(0.03 * h), g.Top + (int)(0.245 * h), (int)(0.56 * h), (int)(0.055 * h)), g);
    }

    public static readonly string[] VitalNames = ["life", "es", "mana", "spirit"];

        public static Rectangle AttrBox(Rectangle g)
    {
        var h = g.Height;
        return Rectangle.Intersect(new Rectangle(g.Left + (int)(0.36 * h), g.Top + (int)(0.095 * h), (int)(0.24 * h), (int)(0.11 * h)), g);
    }

    public static readonly string[] AttrNames = ["str", "dex", "int"];

        public static async Task<Dictionary<string, int>?> ReadAttributes(Bitmap block, int h)
    {
        var k = 45.0 / (0.014 * h);

        var rows = new Dictionary<string, double>();
        using (var labels = Plain(block, R(h, 0.0, 0.0, 0.13, 0.11), k, false))
        {
            foreach (var (text, box) in await Lines(labels))
            {
                var sq = Squash(text);
                var name = sq.Contains("STRENG") ? "str" : sq.Contains("DEXTER") ? "dex" : sq.Contains("INTELL") ? "int" : null;
                if (name is not null)
                {
                    rows.TryAdd(name, (box.Top + box.Height / 2.0 - 20) / k / h);
                }
            }
        }
        if (rows.Count == 0)
        {
            return null;
        }

        if (rows.Count == 2)
        {
            var (a0, b0) = (rows.ElementAt(0), rows.ElementAt(1));
            var gap = Math.Abs(b0.Value - a0.Value) / Math.Abs(Array.IndexOf(AttrNames, b0.Key) - Array.IndexOf(AttrNames, a0.Key));
            var lo = Array.IndexOf(AttrNames, a0.Key) < Array.IndexOf(AttrNames, b0.Key) ? a0 : b0;
            var miss = AttrNames.First(x => !rows.ContainsKey(x));
            rows[miss] = lo.Value + gap * (Array.IndexOf(AttrNames, miss) - Array.IndexOf(AttrNames, lo.Key));
        }
        var vals = new Dictionary<string, int>();
        foreach (var (name, mid) in rows.ToList())
        {
            if (mid < 0.012 || mid > 0.098)
            {
                continue;
            }
            foreach (var gray in new[] { false, true })
            {
                using var cell = Plain(block, R(h, 0.1, mid - 0.011, 0.11, 0.022), k, gray);
                var t = (await Text(cell)).Trim().Replace(" ", "");
                if (t is "O" or "o")
                {
                    t = "0";
                }
                if (System.Text.RegularExpressions.Regex.Match(t, @"^(\d{1,3})$") is { Success: true } m)
                {
                    vals[name] = int.Parse(m.Value, System.Globalization.CultureInfo.InvariantCulture);
                    break;
                }
                if (await WordedNumber(cell) is int d)
                {
                    vals[name] = d;
                    break;
                }
            }
        }
        return vals;
    }

        public static async Task<Dictionary<string, int>?> ReadVitals(Bitmap block, int h)
    {
        var k = 45.0 / (0.014 * h);
        using (var labels = Plain(block, R(h, 0.0, 0.0, 0.56, 0.026), k, false))
        {
            var s = Squash(await Text(labels));
            if (!s.Contains("LIFE") && !s.Contains("SPIRIT"))
            {
                return null;
            }
        }
        var vals = new Dictionary<string, int>();
        foreach (var gray in new[] { false, true })
        {
            using var row = Plain(block, R(h, 0.0, 0.022, 0.56, 0.03), k, gray);
            foreach (var (raw, box) in await Lines(row))
            {
                var text = raw.Trim() is "O" or "o" ? "0" : raw;
                foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(text, @"\b\d{1,5}\b"))
                {

                    var x = (box.Left + box.Width / 2.0 - 20) / k / h + 0.03;
                    var col = Math.Clamp((int)((x - 0.028) / 0.14), 0, 3);
                    if (text.Trim().Split(' ').Length > 1)
                    {
                        continue;
                    }
                    vals.TryAdd(VitalNames[col], int.Parse(m.Value, System.Globalization.CultureInfo.InvariantCulture));
                }
            }
            if (vals.Count == 4)
            {
                break;
            }
        }

        if (vals.Count < 4)
        {
            using var row = Plain(block, R(h, 0.0, 0.022, 0.56, 0.03), k, false);
            for (var col = 0; col < 4; col++)
            {
                if (vals.ContainsKey(VitalNames[col]))
                {
                    continue;
                }
                var cx = 20 + (0.028 + 0.14 * col + 0.07 - 0.03) * h * k;
                var cell = new Rectangle((int)(cx - 0.03 * h * k), 0, (int)(0.06 * h * k), row.Height);
                var v = await DigitAt(row, cell);
                if (v is null && IsZero(row, cell))
                {
                    v = 0;
                }
                if (v is { } n)
                {
                    vals[VitalNames[col]] = n;
                }
            }
        }
        return vals;
    }

        static bool IsZero(Bitmap big, Rectangle r)
    {
        r = Rectangle.Intersect(r, new Rectangle(0, 0, big.Width, big.Height));
        if (r.Width < 8 || r.Height < 8)
        {
            return false;
        }

        int W = r.Width, H = r.Height;
        var dark = new bool[W, H];
        for (var y = 0; y < H; y++)
        {
            for (var x = 0; x < W; x++)
            {
                dark[x, y] = big.GetPixel(r.Left + x, r.Top + y).R < 128;
            }
        }
        var lab = new int[W, H];
        int best = 0, bestN = 0, id = 0;
        for (var sy = 0; sy < H; sy++)
        {
            for (var sx = 0; sx < W; sx++)
            {
                if (!dark[sx, sy] || lab[sx, sy] != 0)
                {
                    continue;
                }
                id++;
                var st = new Stack<(int, int)>();
                st.Push((sx, sy)); lab[sx, sy] = id;
                int cnt = 0; var edge = false;
                while (st.Count > 0)
                {
                    var (x, y) = st.Pop();
                    cnt++;
                    if (x == 0 || y == 0 || x == W - 1 || y == H - 1)
                    {
                        edge = true;
                    }
                    foreach (var (nx, ny) in new[] { (x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1) })
                    {
                        if (nx >= 0 && ny >= 0 && nx < W && ny < H && dark[nx, ny] && lab[nx, ny] == 0)
                        {
                            lab[nx, ny] = id; st.Push((nx, ny));
                        }
                    }
                }
                if (!edge && cnt > bestN)
                {
                    best = id; bestN = cnt;
                }
            }
        }
        if (best == 0)
        {
            return false;
        }
        bool Dark(int x, int y) => lab[x - r.Left, y - r.Top] == best;
        int x0 = int.MaxValue, x1 = -1, y0 = int.MaxValue, y1 = -1, n = 0;
        for (var y = r.Top; y < r.Bottom; y++)
        {
            for (var x = r.Left; x < r.Right; x++)
            {
                if (Dark(x, y))
                {
                    n++;
                    x0 = Math.Min(x0, x); x1 = Math.Max(x1, x); y0 = Math.Min(y0, y); y1 = Math.Max(y1, y);
                }
            }
        }

        var sizes = new Dictionary<int, int>();
        for (var y = 0; y < H; y++)
        {
            for (var x = 0; x < W; x++)
            {
                if (lab[x, y] != 0 && lab[x, y] != best && x > 0 && y > 0 && x < W - 1 && y < H - 1)
                {
                    sizes[lab[x, y]] = sizes.GetValueOrDefault(lab[x, y]) + 1;
                }
            }
        }
        if (sizes.Values.Any(c => c > bestN / 5))
        {
            return false;
        }
        if (x1 < 0)
        {
            return false;
        }
        int w = x1 - x0 + 1, hh = y1 - y0 + 1;
        if (hh < r.Height * 0.15 || w > hh * 0.95 || w < hh * 0.4 || n < w * hh * 0.18 || n > w * hh * 0.6)
        {
            return false;
        }

        int hd = 0, ht = 0;
        for (var y = y0 + hh / 3; y < y1 - hh / 3; y++)
        {
            for (var x = x0 + w * 2 / 5; x <= x1 - w * 2 / 5; x++)
            {
                ht++;
                if (Dark(x, y))
                {
                    hd++;
                }
            }
        }
        if (ht == 0 || hd > ht * 0.05)
        {
            return false;
        }

        bool Any(int xa, int xb, int ya, int yb)
        {
            for (var y = ya; y <= yb; y++)
            {
                for (var x = xa; x <= xb; x++)
                {
                    if (Dark(x, y))
                    {
                        return true;
                    }
                }
            }
            return false;
        }
        int my = y0 + hh / 2, mx = x0 + w / 2;
        return Any(x0, x0 + w / 3, my - 1, my + 1) && Any(x1 - w / 3, x1, my - 1, my + 1)
            && Any(mx - 1, mx + 1, y0, y0 + hh / 4) && Any(mx - 1, mx + 1, y1 - hh / 4, y1);
    }

        public static Rectangle SkillsBox(Rectangle g)
    {
        var h = g.Height;
        return Rectangle.Intersect(new Rectangle(g.Left + (int)(0.14 * h), g.Top + (int)(0.07 * h), (int)(0.27 * h), (int)(0.72 * h)), g);
    }

        public static async Task<List<(string Name, int Level)>?> ReadSkills(Bitmap block, int h) =>
        await ReadSkillsAt(block, h) is { } at ? at.Select(x => (x.Name, x.Level)).ToList() : null;

        public static async Task<string> PlateWords(Bitmap title)
    {
        var all = "";
        foreach (var (tall, gray) in new[] { (90.0, false), (60.0, false), (90.0, true), (120.0, false) })
        {
            using var big = Plain(title, new Rectangle(0, 0, title.Width, title.Height), tall / title.Height, gray);
            var t = Squash(await Text(big));
            if (t.Contains("SKILL") || t.Contains("KILLS"))
            {
                return "SKILLS";
            }
            all = all.Length >= t.Length ? all : t;
        }
        return all;
    }

        public static async Task<List<(string Name, int Level, int Y)>?> ReadSkillsAt(Bitmap block, int h, bool needTitle = true)
    {
        var k = 30.0 / (0.014 * h);
        using var big = Plain(block, new Rectangle(0, 0, block.Width, block.Height), k, false);
        var lines = await Lines(big);
        if (needTitle && !lines.Any(l => Squash(l.Text).Contains("CAPACITY")))
        {
            return null;
        }
        var skills = new List<(string, int, int)>();
        var rx = System.Text.RegularExpressions.RegexOptions.IgnoreCase;
        string? NameAt(int mid) => lines.Where(l => l.Box.Right < big.Width * 0.62 && Math.Abs(l.Box.Top + l.Box.Height / 2 - mid) < 0.025 * h * k
                && System.Text.RegularExpressions.Regex.IsMatch(l.Text.Trim(), "^[A-Za-z',. -]{3,}$"))
            .OrderBy(l => Math.Abs(l.Box.Top + l.Box.Height / 2 - mid) + (l.Box.Top > mid ? 0.012 * h * k : 0))
            .Select(l => l.Text.Trim()).FirstOrDefault();
        var used = new HashSet<int>();

        foreach (var (text, box) in lines.Where(l => l.Box.Left > big.Width * 0.6 && l.Box.Left < big.Width * 0.8 && Squash(l.Text).StartsWith("LEVE", StringComparison.Ordinal)).ToList())
        {
            var mid = box.Top + box.Height / 2;
            int? lv = null;
            var inLine = System.Text.RegularExpressions.Regex.Match(text, @"(\d{1,2})\s*$");
            if (inLine.Success)
            {
                lv = int.Parse(inLine.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
            }
            for (var i = 0; lv is null && i < lines.Count; i++)
            {
                var (t2, b2) = lines[i];
                if (b2.Left > box.Right - 4 && b2.Left < box.Right + 0.05 * h * k && Math.Abs(b2.Top + b2.Height / 2 - mid) < 0.012 * h * k
                    && System.Text.RegularExpressions.Regex.Match(t2.Trim(), @"^(\d{1,2})$") is { Success: true } d)
                {
                    lv = int.Parse(d.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
                    used.Add(i);
                }
            }
            lv ??= await DigitAt(big, new Rectangle(box.Right + 2, box.Top - box.Height / 3, (int)(0.045 * h * k), box.Height * 5 / 3));
            if (lv is >= 1 and <= 40 && NameAt(mid) is { } name)
            {
                skills.Add((name, lv.Value, (int)Math.Round(mid / k)));
            }
        }

        for (var i = 0; i < lines.Count; i++)
        {
            var (text, box) = lines[i];
            var m = System.Text.RegularExpressions.Regex.Match(text.Trim(), @"^(\d{1,2})$", rx);
            var mid = box.Top + box.Height / 2;
            if (used.Contains(i) || !m.Success || box.Left < big.Width * 0.75
                || lines.Any(l => l.Box.Left > big.Width * 0.6 && l.Box.Left < big.Width * 0.8 && Squash(l.Text).StartsWith("LEVE", StringComparison.Ordinal) && Math.Abs(l.Box.Top + l.Box.Height / 2 - mid) < 0.012 * h * k))
            {
                continue;
            }
            var lv = int.Parse(m.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
            if (lv is >= 1 and <= 40 && NameAt(mid) is { } name)
            {
                skills.Add((name, lv, (int)Math.Round(mid / k)));
            }
        }
        return skills.OrderBy(x => lines.FirstOrDefault(l => l.Text.Trim() == x.Item1).Box.Top).ToList();
    }

        static async Task<int?> WordedNumber(Bitmap cell)
    {
        var fh = Math.Max(12, cell.Height * 0.45f);
        using var font = new Font("Arial", fh, FontStyle.Bold, GraphicsUnit.Pixel);
        var lead = (int)(fh * 4.2);
        using var both = new Bitmap(cell.Width + lead, cell.Height, PixelFormat.Format24bppRgb);
        using (var g = Graphics.FromImage(both))
        {
            g.Clear(Color.White);
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            g.DrawString("Value", font, Brushes.Black, 6, (cell.Height - fh * 1.15f) / 2);
            g.DrawImage(cell, lead, 0, cell.Width, cell.Height);
        }
        var t = (await Text(both)).Trim();
        var m = System.Text.RegularExpressions.Regex.Match(t, @"^Va\w*\s*[:.]?\s*(\d{1,3})$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        return m.Success ? int.Parse(m.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture) : null;
    }

        static async Task<int?> DigitAt(Bitmap big, Rectangle r)
    {
        r = Rectangle.Intersect(r, new Rectangle(0, 0, big.Width, big.Height));
        if (r.Width < 4 || r.Height < 4)
        {
            return null;
        }
        using var cut = Cut(big, r);
        using var bigger = new Bitmap(cut.Width * 3 + 60, cut.Height * 3 + 60, PixelFormat.Format24bppRgb);
        using (var g = Graphics.FromImage(bigger))
        {
            g.Clear(Color.White);
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            g.DrawImage(cut, 30, 30, cut.Width * 3, cut.Height * 3);
        }
        var t = (await Text(bigger)).Trim();
        if (System.Text.RegularExpressions.Regex.Match(t, @"^(\d{1,2})$") is { Success: true } m)
        {
            return int.Parse(m.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
        }
        if (t is "I" or "l" or "|" or "i")
        {
            return 1;
        }

        int x0 = int.MaxValue, x1 = -1, y0 = int.MaxValue, y1 = -1, n = 0;

        for (var y = 0; y < cut.Height; y++)
        {
            for (var x = 0; x < cut.Width * 4 / 5; x++)
            {
                var p = cut.GetPixel(x, y);
                if (p.R < 170)
                {
                    n++;
                    x0 = Math.Min(x0, x); x1 = Math.Max(x1, x); y0 = Math.Min(y0, y); y1 = Math.Max(y1, y);
                }
            }
        }
        if (n < 6 || x1 < 0)
        {
            return null;
        }
        double w = x1 - x0 + 1, hh = y1 - y0 + 1;

        return hh >= cut.Height * 0.35 && w <= hh * 0.6 && n >= w * hh * 0.3 && n <= w * hh * 0.6 ? 1 : null;
    }

        public static Rectangle SpiritBox(Rectangle g, bool centred = false)
    {
        var h = g.Height;
        var off = centred && g.Width > 1.85 * h ? (int)((g.Width - (h * 16 / 9.0)) / 2) : 0;
        return Rectangle.Intersect(new Rectangle(g.Right - off - (int)(0.19 * h), g.Top + (int)(0.75 * h), (int)(0.16 * h), (int)(0.055 * h)), g);
    }

        public static async Task<(int Used, int Total)?> ReadSpirit(Bitmap block, int h)
    {
        foreach (var gray in new[] { true, false })
        {
            using var big = Plain(block, new Rectangle(0, 0, block.Width, block.Height), 40.0 / (0.014 * h), gray);

            var rows = await Lines(big);
            var name = rows.FirstOrDefault(l => l.Text.Contains("Spirit", StringComparison.OrdinalIgnoreCase));
            if (name.Text is null || name.Text.Contains("Mana", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }
            int Mid(Rectangle r) => r.Top + (r.Height / 2);
            var t = name.Text.Replace(" ", "");
            if (!t.Contains('/'))
            {
                var right = rows.Where(l => l.Box.Left > name.Box.Left && l.Text.Contains('/') && Math.Abs(Mid(l.Box) - Mid(name.Box)) < 0.4 * name.Box.Height).ToList();
                t += right.Count == 1 ? right[0].Text.Replace(" ", "") : "";
            }
            var m = System.Text.RegularExpressions.Regex.Match(t, @"Spirit\D{0,3}(\d{1,4})/(\d{1,4})", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if (m.Success)
            {
                int u = int.Parse(m.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture), tot = int.Parse(m.Groups[2].Value, System.Globalization.CultureInfo.InvariantCulture);
                if (u <= tot)
                {
                    return (u, tot);
                }
            }
        }
        return null;
    }

        public static Rectangle InvBox(Rectangle g)
    {
        var h = g.Height;
        return Rectangle.Intersect(new Rectangle(g.Right - (int)(0.62 * h), g.Top, (int)(0.62 * h), (int)(0.56 * h)), g);
    }

    public static readonly string[] InvSlotNames = ["flask1", "flask2", "charm1", "charm2", "charm3"];

        static readonly (double R0, double R1, double Y0, double Y1)[] InvSlots =
        [(0.454, 0.398, 0.435, 0.528), (0.213, 0.157, 0.435, 0.528), (0.372, 0.336, 0.456, 0.489), (0.328, 0.291, 0.456, 0.489), (0.282, 0.245, 0.456, 0.489)];

        public static async Task<(Dictionary<string, bool> Slots, string Charms)?> ReadInventory(Bitmap block, int h)
    {
        using (var head = Plain(block, new Rectangle(0, 0, block.Width, (int)(0.12 * h)), 30.0 / (0.014 * h), false))
        {
            if (!Squash(await Text(head)).Contains("INVENTORY"))
            {
                return null;
            }
        }
        List<int> Light(double r0, double r1, double y0, double y1, int step)
        {
            var r = new Rectangle(block.Width - (int)(r0 * h), (int)(y0 * h), (int)((r0 - r1) * h), (int)((y1 - y0) * h));
            using var c = Cut(block, r);
            var v = new List<int>();
            for (var x = 0; x < c.Width; x += step)
            {
                for (var y = 0; y < c.Height; y += step)
                {
                    var p = c.GetPixel(x, y);
                    v.Add(Math.Max(p.R, Math.Max(p.G, p.B)));
                }
            }
            return v;
        }
        static bool Bright(List<int> v, double part) => v.Count > 0 && v.Count(x => x > 140) > v.Count * part;

        static string Look(List<int> v)
        {
            if (v.Count == 0)
            {
                return "unclear";
            }
            if (Bright(v, 0.04))
            {
                return "filled";
            }
            var mean = v.Average();
            var spread = Math.Sqrt(v.Average(x => (x - mean) * (x - mean)));
            return mean is > 10 and < 23 && spread < 6 ? "open" : mean is > 25 and < 40 && spread is > 8 and < 26 ? "closed" : "unclear";
        }
        var filled = new Dictionary<string, bool>();
        var looks = new List<string>();
        for (var i = 0; i < InvSlots.Length; i++)
        {
            var s = InvSlots[i];
            var v = Light(s.R0, s.R1, s.Y0, s.Y1, 2);
            if (i < 2)
            {
                filled[InvSlotNames[i]] = Bright(v, 0.015);
                continue;
            }
            looks.Add(Look(v));
            if (looks[^1] == "filled")
            {
                filled[InvSlotNames[i]] = true;
            }
        }

        var note = "";
        if (looks[0] == "open")
        {
            var cols = Light(0.386, 0.374, 0.456, 0.489, 1).Chunk(Math.Max(1, (int)((0.489 - 0.456) * h))).Select(c => c.Average()).ToList();
            var frame = cols.Count > 0 && cols.Max() > 35 && cols.Max() - cols.Min() > 20;
            if (frame && looks.Skip(1).All(l => l is "closed" or "filled"))
            {
                filled["charm1"] = false;
            }
            else
            {
                note = "; first slot not counted: " + (frame ? "the others aren't plainly closed or filled" : "no frame seen beside it");
            }
        }
        if (looks.Skip(1).Contains("open"))
        {
            note += "; an open second or third slot is not counted yet (no real picture)";
        }
        return (filled, "charm slots " + string.Join(", ", looks) + note);
    }

        public static int? ParseRes(string text)
    {
        var t = text.Replace('–', '-').Replace('—', '-').Replace(" ", "");
        t = System.Text.RegularExpressions.Regex.Replace(t, @"(?<![A-Za-z0-9])[Oo](?=%)", "0");
        var m = System.Text.RegularExpressions.Regex.Match(t, @"(-?\d{1,3})%");
        return m.Success && int.TryParse(m.Groups[1].Value, out var v) && v is >= -200 and <= 100 ? v : null;
    }

        static bool IsRed(Bitmap c)
    {
        var px = new List<Color>(c.Width * c.Height);
        for (var y = 0; y < c.Height; y++)
        {
            for (var x = 0; x < c.Width; x++)
            {
                px.Add(c.GetPixel(x, y));
            }
        }
        var ms = px.Select(p => (int)Math.Max(p.R, Math.Max(p.G, p.B))).OrderBy(v => v).ToList();
        int lo = ms[ms.Count / 2], top = ms[^1];
        if (top - lo < 40)
        {
            return false;
        }
        var bright = px.Where(p => Math.Max(p.R, Math.Max(p.G, p.B)) > lo + (top - lo) * 0.6).ToList();
        if (bright.Count < 10)
        {
            return false;
        }
        double r = bright.Average(p => p.R), g = bright.Average(p => p.G), b = bright.Average(p => p.B);
        return r > 1.6 * g && r > 1.6 * b;
    }

        public static Bitmap Plain(Bitmap whole, Rectangle r, double k, bool gray)
    {
        using var c = Cut(whole, r);
        var d = c.LockBits(new Rectangle(0, 0, c.Width, c.Height), ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
        try
        {
            var b = new byte[d.Stride * c.Height];
            Marshal.Copy(d.Scan0, b, 0, b.Length);
            var ms = new List<int>(c.Width * c.Height);
            for (var y = 0; y < c.Height; y++)
            {
                for (var x = 0; x < c.Width; x++)
                {
                    var o = y * d.Stride + x * 3;
                    ms.Add(Math.Max(b[o], Math.Max(b[o + 1], b[o + 2])));
                }
            }
            ms.Sort();
            int lo = ms[ms.Count / 2], top = Math.Max(lo + 20, ms[^1]);
            for (var y = 0; y < c.Height; y++)
            {
                for (var x = 0; x < c.Width; x++)
                {
                    var o = y * d.Stride + x * 3;
                    var m = Math.Max(b[o], Math.Max(b[o + 1], b[o + 2]));
                    b[o] = b[o + 1] = b[o + 2] = (byte)(gray ? m : 255 - Math.Clamp((m - lo) * 255 / (top - lo), 0, 255));
                }
            }
            Marshal.Copy(b, 0, d.Scan0, b.Length);
        }
        finally
        {
            c.UnlockBits(d);
        }
        int w = (int)(c.Width * k), hh = (int)(c.Height * k);
        var big = new Bitmap(Math.Min(w + 40, 9000), Math.Min(hh + 40, 9000), PixelFormat.Format24bppRgb);
        using (var g = Graphics.FromImage(big))
        {
            g.Clear(gray ? Color.Black : Color.White);
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            g.DrawImage(c, 20, 20, w, hh);
        }
        return big;
    }

    public static string Squash(string s) => new([.. s.ToUpperInvariant().Where(char.IsLetter)]);

    public static bool IsPause(string text) { var s = Squash(text); return s.Contains("GAMEPAUSED") || s.Contains("RESUMEGAME") || s.Contains("EXITTOCHARACTER"); }

    public static bool IsDeath(string text) => Squash(text).Contains("RESURRECT");

    public static bool IsRewardWindow(string text) => Squash(text).Contains("ONEREWARD");

    public static bool IsReward(string text) { var s = Squash(text); return s.Contains("TAKEAREWARD") || s.Contains("AREWARD"); }

        public static async Task<List<(string Text, Rectangle Box)>> Lines(Bitmap picture)
    {
        var e = Engine;
        var lines = new List<(string, Rectangle)>();
        if (e is null || picture.Width < 4 || picture.Height < 4)
        {
            return lines;
        }

        var k = picture.Height < 200 ? 2 : 1;
        var w = Math.Min(picture.Width * k, (int)OcrEngine.MaxImageDimension);
        var h = Math.Min(picture.Height * k, (int)OcrEngine.MaxImageDimension);
        using var big = new Bitmap(w, h, PixelFormat.Format32bppArgb);
        using (var gg = Graphics.FromImage(big))
        {
            gg.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            gg.DrawImage(picture, 0, 0, w, h);
        }
        var data = big.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        byte[] bytes;
        try
        {
            bytes = new byte[data.Stride * h];
            Marshal.Copy(data.Scan0, bytes, 0, bytes.Length);
        }
        finally
        {
            big.UnlockBits(data);
        }
        using var sb = SoftwareBitmap.CreateCopyFromBuffer(bytes.AsBuffer(), BitmapPixelFormat.Bgra8, w, h, BitmapAlphaMode.Premultiplied);

        Windows.Media.Ocr.OcrResult result;
        await ocrTurn.WaitAsync();
        try
        {
            result = await e.RecognizeAsync(sb);
        }
        finally
        {
            ocrTurn.Release();
        }
        foreach (var line in result.Lines)
        {
            var words = line.Words;
            if (words.Count == 0)
            {
                continue;
            }
            double x0 = words.Min(x => x.BoundingRect.X), y0 = words.Min(x => x.BoundingRect.Y);
            double x1 = words.Max(x => x.BoundingRect.X + x.BoundingRect.Width), y1 = words.Max(x => x.BoundingRect.Y + x.BoundingRect.Height);
            lines.Add((line.Text, new Rectangle((int)(x0 / k), (int)(y0 / k), (int)((x1 - x0) / k), (int)((y1 - y0) / k))));
        }
        return lines;
    }

        public static async Task<string> Text(Bitmap picture) => string.Join("\n", (await Lines(picture)).Select(l => l.Text));

        public static string LineAt(List<(string Text, Rectangle Box)> lines, Point p)
    {
        var best = lines.Where(l => l.Text.Trim().Length >= 2)
            .OrderBy(l => Math.Abs(l.Box.Top + l.Box.Height / 2 - p.Y) + (p.X < l.Box.Left ? l.Box.Left - p.X : p.X > l.Box.Right ? p.X - l.Box.Right : 0) * 0.25)
            .FirstOrDefault();
        return best.Text ?? "";
    }

        public static Bitmap Cut(Bitmap whole, Rectangle r)
    {
        r = Rectangle.Intersect(r, new Rectangle(0, 0, whole.Width, whole.Height));
        return whole.Clone(r, PixelFormat.Format24bppRgb);
    }

        public static Rectangle BossBarBox(Rectangle g)
    {
        var u = Math.Min(g.Width / 1920.0, g.Height / 1080.0);
        return Rectangle.FromLTRB(g.Left + (int)(g.Width / 2.0 - 380 * u), g.Top + (int)(25 * u), g.Left + (int)(g.Width / 2.0 + 380 * u), g.Top + (int)(95 * u));
    }

        public static double BossFrame(Bitmap b, double u, bool any = false, IReadOnlyList<Rectangle>? blank = null)
    {
        int w = b.Width, h = b.Height;
        var data = b.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
        var all = new byte[data.Stride * h];
        Marshal.Copy(data.Scan0, all, 0, all.Length);
        var stride = data.Stride;
        b.UnlockBits(data);

        (int Sum, bool Grey) Line(int x, int y0, int y1)
        {
            int best = -1, spread = 0;
            for (var y = Math.Max(0, y0); y <= y1 && y < h; y++)
            {
                var p = y * stride + x * 3;
                int bl = all[p], gr = all[p + 1], r = all[p + 2], sum = bl + gr + r;
                if (sum > best)
                {
                    best = sum;
                    spread = Math.Max(r, Math.Max(gr, bl)) - Math.Min(r, Math.Min(gr, bl));
                }
            }
            return (best, spread <= 26);
        }

        var top = 0.0;
        foreach (var k in new[] { 1.0, 10 / 9.0 })
        {
            int Y(double v) => (int)(((25 + v) * k - 25) * u);
            int ok = 0, of = 0, track = 0;
            var step = Math.Max(1, (int)(4 * u));
            for (var x = (int)(60 * u); x < (int)(700 * u) && x < w; x += step)
            {
                if (x >= (int)(240 * u) && x < (int)(520 * u))
                {
                    continue;
                }
                if (blank is not null && blank.Any(r => x >= r.Left && x < r.Right))
                {
                    continue;
                }
                of++;
                var t = Line(x, Y(11), Y(17));
                var d = Line(x, Y(47), Y(54));
                var lines = t.Grey && t.Sum is >= 150 and <= 390 && d.Grey && d.Sum is >= 75 and <= 300;
                if (!lines && (t.Sum < 150 || d.Sum < 110))
                {
                    continue;
                }
                int dark = 0, red = 0, green = 0, other = 0, n = 0;
                for (var y = Y(25); y < Y(43) && y < h; y++, n++)
                {
                    var p = y * stride + x * 3;
                    int bl = all[p], gr = all[p + 1], r = all[p + 2];
                    dark += Math.Max(r, Math.Max(gr, bl)) <= 14 ? 1 : 0;
                    red += r > 45 && r > 2 * gr && r > 1.5 * bl ? 1 : 0;
                    green += BossGreen(r, gr, bl, 40) ? 1 : 0;
                    other += Math.Max(r, Math.Max(gr, bl)) is > 40 and var hi && hi > 1.6 * Math.Min(r, Math.Min(gr, bl)) ? 1 : 0;
                }
                var plain = n > 0 && (dark >= 0.8 * n || red >= 0.8 * n || green >= 0.8 * n);
                ok += lines && n > 0 && (plain || (any && other >= 0.8 * n)) ? 1 : 0;
                track += plain && t.Sum >= 150 && d.Sum >= 110 ? 1 : 0;
            }
            top = Math.Max(top, of < (blank is { Count: > 0 } ? 12 : 1) ? 0 : track >= 0.8 * of ? track / (double)of : ok / (double)of);
        }
        return top;
    }

        static bool BossGreen(int r, int gr, int bl, int least) => gr > least && gr > 1.15 * r && gr > 2.2 * bl;

        public static (bool Up, double? Health) BossLook(Bitmap b, double u, IReadOnlyList<Rectangle>? blank, bool known)
    {

        if (BossBar(b, u, blank) is { } red && BossFrame(b, u, true, blank) >= (known ? 0.15 : 0.25))
        {
            return (true, red);
        }
        var green = BossBar(b, u, blank, true);
        if (green is null && !known)
        {
            return (false, null);
        }
        if (green is not null && BossFrame(b, u) >= 0.4)
        {
            return (true, green);
        }
        if (!known || BossFrame(b, u, true) < 0.4)
        {
            return (false, null);
        }

        int dark = 0, n = 0;
        for (var x = (int)(48 * u); x < (int)(60 * u) && x < b.Width; x++)
        {
            for (var y = (int)(29 * u); y < (int)(41 * u) && y < b.Height; y++, n++)
            {
                var p = b.GetPixel(x, y);
                dark += Math.Max(p.R, Math.Max(p.G, p.B)) <= 20 ? 1 : 0;
            }
        }
        return (true, (blank is null || blank.Count == 0) && n > 0 && dark >= 0.9 * n ? 0.02 : null);
    }

        public static double? BossBar(Bitmap b, double u, IReadOnlyList<Rectangle>? blank = null, bool green = false)
    {
        int w = b.Width, h = b.Height;
        var red = new bool[h, w];
        var data = b.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
        try
        {
            var row = new byte[data.Stride];
            for (var y = 0; y < h; y++)
            {
                Marshal.Copy(data.Scan0 + y * data.Stride, row, 0, data.Stride);
                for (var x = 0; x < w; x++)
                {
                    int bl = row[x * 3], gr = row[x * 3 + 1], r = row[x * 3 + 2];
                    red[y, x] = green ? BossGreen(r, gr, bl, 55) : r > 55 && r > 2.5 * gr && r > 1.8 * bl;
                }
            }
        }
        finally
        {
            b.UnlockBits(data);
        }
        var blanked = new bool[w];
        if (blank is not null)
        {
            foreach (var k in blank)
            {
                for (var x = Math.Max(0, k.Left); x < Math.Min(w, k.Right); x++)
                {
                    blanked[x] = true;
                    for (var y = Math.Max(0, k.Top); y < Math.Min(h, k.Bottom); y++)
                    {
                        red[y, x] = false;
                    }
                }
            }
        }
        var left = (int)(15 * u);
        var full = 730 * u;
        int bestRun = -1, bestY = 0;
        for (var y = 0; y < h; y++)
        {
            var start = -1;
            for (var x = Math.Max(0, left - (int)(12 * u)); x < Math.Min(w, left + (int)(14 * u)); x++)
            {
                if (red[y, x])
                {
                    start = x;
                    break;
                }
            }
            if (start < 0)
            {
                continue;
            }
            int end = start, gap = 0;
            for (var x = start; x < w; x++)
            {
                if (red[y, x])
                {
                    end = x;
                    gap = 0;
                }
                else if (!blanked[x] && ++gap > 40 * u)
                {
                    break;
                }
            }
            if (end - start > bestRun)
            {
                bestRun = end - start;
                bestY = y;
            }
        }
        if (bestRun < 0.03 * full)
        {
            return null;
        }

        var thick = 0;
        for (var yy = 0; yy < h; yy++)
        {
            int n = 0, of = 0;
            for (var x = left; x < Math.Min(w, left + (int)(30 * u)); x++, of++)
            {
                if (red[yy, x])
                {
                    n++;
                }
            }
            if (of > 0 && n > of / 2)
            {
                thick++;
            }
        }
        return thick < 7 * u || thick > (green ? 34 : 24) * u ? null : Math.Min(1.0, bestRun / full);
    }

        public static async Task<string> BossName(Bitmap box, double u)
    {
        var r = Rectangle.Intersect(new Rectangle((int)(box.Width / 2.0 - 240 * u), (int)(14 * u), (int)(480 * u), (int)(34 * u)), new Rectangle(0, 0, box.Width, box.Height));
        if (r.Width < 8 || r.Height < 8)
        {
            return "";
        }
        using var plain = Plain(box, r, 3.2 / u, false);
        return string.Join(" ", (await Lines(plain)).Select(l => l.Text.Trim())).Trim();
    }
}
