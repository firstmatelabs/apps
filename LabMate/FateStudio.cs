// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Drawing.Drawing2D;

namespace LabMate;

static class OverlayLook
{
    public static bool Studio { get; set; }
}

static class FateStudio
{
    static readonly Color Gold = Color.FromArgb(232, 184, 74);
    static readonly Color GoldMid = Color.FromArgb(150, 118, 48);
    static readonly Color GoldDim = Color.FromArgb(84, 66, 28);
    static readonly Color GoldText = Color.FromArgb(255, 210, 90);
    static readonly Color Plate = Color.FromArgb(10, 12, 16);
    static readonly Color Edge = Color.FromArgb(64, 67, 74);
    static readonly Color White = Color.FromArgb(240, 242, 246);
    static readonly Color Main = Color.FromArgb(226, 230, 236);
    static readonly Color Reason = Color.FromArgb(200, 205, 214);
    static readonly Color Kinds = Color.FromArgb(170, 178, 190);
    static readonly Color Warning = Color.FromArgb(255, 138, 128);
    static readonly Color Dark = Color.FromArgb(26, 18, 4);

        static string Say(string key, string english, params (string Name, object? Value)[] vars)
    {
        var s = I18n.Or(key, english, vars);
        foreach (var (name, value) in vars)
        {
            s = s.Replace("{" + name + "}", Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }
        return s;
    }

    static Font Semi(string family, double px) => family == "Segoe UI"
        ? new Font("Segoe UI Semibold", (float)px, FontStyle.Regular, GraphicsUnit.Pixel)
        : new Font(family, (float)px, FontStyle.Bold, GraphicsUnit.Pixel);

    static GraphicsPath Round(RectangleF r, float radius)
    {
        var p = new GraphicsPath();
        var d = Math.Max(1, Math.Min(radius * 2, Math.Min(r.Width, r.Height)));
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }

    static void Box(Graphics g, RectangleF r, float radius, Color fill, Color? edge, float edgeWidth)
    {
        using var path = Round(r, radius);
        using var brush = new SolidBrush(fill);
        g.FillPath(brush, path);
        if (edge is { } e)
        {
            using var pen = new Pen(e, edgeWidth);
            g.DrawPath(pen, path);
        }
    }

    static void Line(Graphics g, string text, Font font, Color colour, RectangleF r)
    {
        using var ink = new SolidBrush(colour);
        using var centre = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, FormatFlags = StringFormatFlags.NoWrap, Trimming = StringTrimming.EllipsisCharacter };
        g.DrawString(text, font, ink, r, centre);
    }

        static string Plain(string tag)
    {
        var t = string.Join(" ", tag.Split(' ', StringSplitOptions.RemoveEmptyEntries)).ToLowerInvariant();
        return t.Length == 0 ? t : char.ToUpperInvariant(t[0]) + t[1..];
    }

        static RectangleF CardOf(FateMark m, double k) => new((float)(m.X - (128 * k)), (float)(m.Y - (180 * k)), (float)(256 * k), (float)(414 * k));

        static RectangleF ValueBox(FateMark m, double k, float extra)
    {
        var c = CardOf(m, k);
        var h = (float)(64 * k) + extra;
        var below = m.Y > 900 * k;
        return new RectangleF(c.X + (float)(10 * k), below ? c.Bottom + (float)(10 * k) : c.Y - (float)(10 * k) - h, c.Width - (float)(20 * k), h);
    }

    public static void Card(Graphics g, FateMark m, List<FateMark> marks, double k, string family, List<(float X, float Y, int N)> badges)
    {
        var card = CardOf(m, k);
        if (m.Step > 0)
        {

            using var frame = new Pen(Gold, (float)Math.Max(2, (m.Best ? 5 : 3) * k));
            g.DrawRectangle(frame, card.X, card.Y, card.Width, card.Height);
            badges.Add((card.X + (float)(36 * k), card.Y + (float)(36 * k), m.Step));
            if (!m.Best)
            {
                return;
            }
        }
        if (m.Lead == "Place")
        {
            if (m.Step == 0)
            {
                using var frame = new Pen(Gold, (float)Math.Max(3, 5 * k));
                g.DrawRectangle(frame, card.X, card.Y, card.Width, card.Height);
            }
            BossHelp(g, m, k, family, card);
            return;
        }
        if (m.Best)
        {

            var f = RectangleF.Inflate(card, (float)(7 * k), (float)(7 * k));
            using (var glow2 = new Pen(GoldDim, (float)Math.Max(2, 3 * k)))
            using (var glow1 = new Pen(GoldMid, (float)Math.Max(2, 3 * k)))
            using (var gold = new Pen(Gold, (float)Math.Max(3, 5 * k)))
            {
                using var p2 = Round(RectangleF.Inflate(f, (float)(9 * k), (float)(9 * k)), (float)(22 * k));
                using var p1 = Round(RectangleF.Inflate(f, (float)(5 * k), (float)(5 * k)), (float)(18 * k));
                using var p0 = Round(f, (float)(14 * k));
                g.DrawPath(glow2, p2);
                g.DrawPath(glow1, p1);
                g.DrawPath(gold, p0);
            }
            using var tagFont = new Font(family, (float)(17 * k), FontStyle.Bold, GraphicsUnit.Pixel);
            var word = Say("ov.fate.studio.best", "BEST PICK");
            var tw = g.MeasureString(word, tagFont).Width + (float)(24 * k);
            var tag = new RectangleF(card.X + (card.Width / 2) - (tw / 2), f.Bottom - (float)(14 * k), tw, (float)(28 * k));
            Box(g, tag, (float)(8 * k), Gold, null, 0);
            Line(g, word, tagFont, Dark, tag);
        }
        var reasons = (m.Tag.Length > 0 ? new[] { Plain(m.Tag) } : []).Concat(m.Reasons).Distinct().Take(2).ToList();
        var warn = m.Warn.Length > 0 ? m.Warn : "";
        using var valueFont = new Font(family, (float)(28 * k), FontStyle.Bold, GraphicsUnit.Pixel);
        using var reasonFont = Semi(family, 16 * k);
        using var mainFont = Semi(family, 18 * k);
        using var warnFont = Semi(family, 15 * k);
        if (m.Value.Length == 0)
        {

            var quiet = ValueBox(m, k, (float)((warn.Length > 0 ? 18 : -24) * k));
            Box(g, quiet, (float)(9 * k), Plate, Edge, (float)Math.Max(1, k));
            Line(g, string.Join(" · ", reasons), mainFont, Main, new RectangleF(quiet.X + (float)(4 * k), quiet.Y + (float)(6 * k), quiet.Width - (float)(8 * k), (float)(28 * k)));
            if (warn.Length > 0)
            {
                Line(g, warn, warnFont, Warning, new RectangleF(quiet.X + (float)(4 * k), quiet.Y + (float)(34 * k), quiet.Width - (float)(8 * k), (float)(22 * k)));
            }
            return;
        }
        var box = ValueBox(m, k, warn.Length > 0 ? (float)(22 * k) : 0);
        Box(g, box, (float)(9 * k), Plate, m.Best ? Gold : Edge, (float)Math.Max(1, (m.Best ? 3 : 1) * k));
        Line(g, m.Value, valueFont, m.Best ? GoldText : White, new RectangleF(box.X, box.Y + (float)(2 * k), box.Width, (float)(36 * k)));
        if (reasons.Count > 0)
        {
            Line(g, string.Join(" · ", reasons), reasonFont, Reason, new RectangleF(box.X + (float)(4 * k), box.Y + (float)(36 * k), box.Width - (float)(8 * k), (float)(22 * k)));
        }
        if (warn.Length > 0)
        {
            Line(g, warn, warnFont, Warning, new RectangleF(box.X + (float)(4 * k), box.Y + (float)(58 * k), box.Width - (float)(8 * k), (float)(22 * k)));
        }
        if (m.Header.Length > 0 && !(m.Y > 900 * k))
        {

            var first = marks.Where(o => o.Lead is "" or "Pick" && !(o.Y > 900 * k)).OrderBy(o => o.X).FirstOrDefault() ?? m;
            var firstBox = ValueBox(first, k, 0);
            using var pillFont = Semi(family, 15 * k);
            var pw = g.MeasureString(m.Header, pillFont).Width + (float)(20 * k);
            var ph = (float)(30 * k);
            var pill = new RectangleF(Math.Max(2, firstBox.X - pw - (float)(12 * k)), firstBox.Y + ((firstBox.Height - ph) / 2), pw, ph);
            Box(g, pill, (float)(8 * k), Plate, Edge, (float)Math.Max(1, k));
            Line(g, m.Header, pillFont, Reason, pill);
        }
    }

        static void BossHelp(Graphics g, FateMark m, double k, string family, RectangleF card)
    {
        using var head = new Font(family, (float)(22 * k), FontStyle.Bold, GraphicsUnit.Pixel);
        using var body = Semi(family, 16 * k);
        var worth = m.Worth.Length > 0 ? m.Worth : m.Value;
        var middle = m.Tag == I18n.T("ov.fate.tag.middle");
        var triple = m.Tag == I18n.T("ov.fate.tag.triple");
        var second = m.Others > 0 ? Say("ov.fate.studio.pairs", "Pairs with the other {n} for {worth}", ("n", m.Others), ("worth", worth))
            : middle ? Say("ov.fate.studio.middle", "The middle copy: its own rewards don't count")
            : triple ? Say("ov.fate.studio.triple", "Triples its rewards, {worth}", ("worth", worth))
            : m.Tag == I18n.T("ov.fate.tag.twin") ? Say("ov.fate.studio.twin", "Joins its twin, {worth}", ("worth", worth))
            : worth;
        var lines = new List<(string Text, Font Font, Color Colour, float H)>
        {
            (Say("ov.fate.studio.placefirst", "Place first"), head, GoldText, (float)(30 * k)),
            (second, body, Main, (float)(26 * k)),
        };
        if (m.Reasons.Length > 0)
        {
            lines.Add((string.Join(" · ", m.Reasons), body, Kinds, (float)(26 * k)));
        }
        if (m.Warn.Length > 0)
        {
            lines.Add((m.Warn, body, Warning, (float)(26 * k)));
        }
        var h = lines.Sum(l => l.H) + (float)(14 * k);

        var bw = Math.Max(card.Width - (float)(20 * k), lines.Max(l => g.MeasureString(l.Text, l.Font).Width) + (float)(24 * k));
        var box = new RectangleF(Math.Max(2, card.X + (card.Width / 2) - (bw / 2)), card.Y - (float)(10 * k) - h, bw, h);
        Box(g, box, (float)(9 * k), Plate, Gold, (float)Math.Max(1, 2 * k));
        var y = box.Y + (float)(6 * k);
        foreach (var (text, font, colour, lh) in lines)
        {
            Line(g, text, font, colour, new RectangleF(box.X + (float)(6 * k), y, box.Width - (float)(12 * k), lh));
            y += lh;
        }
    }

        public static void Notice(Graphics g, int width, int height, string text, Color? accent)
    {
        var k = height / 1440.0;
        g.SmoothingMode = SmoothingMode.None;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SingleBitPerPixelGridFit;
        using var font = new Font(I18n.Family("Segoe UI"), (float)Math.Max(15, 26 * k), FontStyle.Bold, GraphicsUnit.Pixel);
        var size = g.MeasureString(text, font);
        var pad = (float)(14 * k);
        var box = new RectangleF((width - size.Width) / 2 - pad, (float)(height * 0.2), size.Width + (2 * pad), size.Height + (2 * pad));
        Box(g, box, (float)(12 * k), Color.FromArgb(8, 10, 14), null, 0);
        using var ink = new SolidBrush(accent ?? White);
        g.DrawString(text, font, ink, box.X + pad, box.Y + pad);
    }
}
