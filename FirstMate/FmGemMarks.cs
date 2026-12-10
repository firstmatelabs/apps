// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Text.Json;

namespace LabMate;

sealed partial class MainForm
{
    OverlayForm? gemMarksOverlay;
    readonly OverlayPlace gemMarksPlace = new();
    bool gemMarksOn = true;
    string gemMarksSig = "";
    Rectangle gemMarksGame;
    (double X0, double X1, double Y1)? gemFadeBox;
    string gemFadeSaid = "";

    void GemMarksSwitch(JsonElement message)
    {
        var on = !message.TryGetProperty("on", out var o) || o.ValueKind != JsonValueKind.False;
        if (on != gemMarksOn)
        {
            gemMarksOn = on;
            gemMarksSig = "";
            log.Write("Skills marks: " + (on ? "on" : "off") + " (the Skills page's switch)");
        }
    }

        void GemMarksFade(bool on, double gemX, int gemY, int slot, int h)
    {
        (double, double, double)? box = null;
        if (on && h > 0)
        {
            var f = UiTipFactor;
            var x0 = slot >= 0 ? gemX - (0.03 * h) : gemX - (0.04 * h);
            var x1 = slot >= 0 ? gemX + ((0.025 + (0.62 * f)) * h) : gemX + (SkillTipWidth * f * h);
            box = (x0, x1, gemY - (0.02 * h));
        }
        gemFadeBox = box;
    }

        void GemMarksTick()
    {
        var g = Rectangle.Empty;
        var show = gemMarksOn && GemWindow() == "skills" && AsideGameRect(out g) && skillMarkRowsAt >= skillListMovedAt.AddMilliseconds(SkillSettleMs);
        if (!show)
        {
            if (gemMarksSig.Length > 0 && gemMarksSig != "off")
            {
                gemMarksOverlay?.SetPicture(null, settings.OverlayLeft, true);
                log.Write("Skills marks: hidden (" + (!gemMarksOn ? "switched off" : GemWindow() != "skills" ? "Skills window closed" : "the list moved, waiting for it to stop") + ")");
            }
            gemMarksSig = gemMarksSig.Length > 0 ? "off" : "";
            return;
        }
        var h = g.Height;
        var rows = skillMarkRows;
        var marks = new List<(double X, int Y, string Word, string Kind, bool Faded)>();
        foreach (var (y, name) in rows)
        {
            if (name.Length == 0)
            {
                continue;
            }
            for (var slot = -1; slot < 5; slot++)
            {
                if (!gemTags.TryGetValue(GemTagKey(name, slot), out var tg))
                {
                    continue;
                }

                var word = tg.Kind switch { "keep" => "Keep", "put" => "Add", "swap" => "Swap", "remove" => "Remove", "upgrade" => "Upgrade", "tier" => TierWord(tg.Text), _ => "" };
                if (word.Length == 0)
                {
                    continue;
                }
                var x = g.Left + ((slot >= 0 ? 0.196 + (slot * 0.0737) : 0.111) * h);
                var under = gemFadeBox is { } fb && x >= fb.X0 && x <= fb.X1 && y <= fb.Y1;
                marks.Add((x, y, word, tg.Kind, under));
            }
        }
        var sig = $"{g}|{string.Join(";", marks.Select(m => $"{Math.Round(m.X)},{m.Y},{m.Word},{m.Faded}"))}";
        if (sig == gemMarksSig)
        {
            return;
        }
        gemMarksSig = sig;
        gemMarksGame = g;
        var faded = marks.Count(m => m.Faded);
        var fadeNow = faded > 0 ? $"{faded} faded under a popup" : "";
        if (fadeNow != gemFadeSaid)
        {
            gemFadeSaid = fadeNow;
            log.Write("Skills marks: " + (faded > 0 ? fadeNow : "back, the mouse left the gem"));
        }
        if (gemMarksOverlay is null)
        {
            gemMarksOverlay = new OverlayForm(gemMarksPlace, () => { });
            gemMarksOverlay.AnchorAt = (f, game, size) => new Point(game.Left - f.EdgeMargin, game.Top - f.EdgeMargin);
            FormClosed += (_, _) => gemMarksOverlay?.Dispose();
        }
        gemMarksOverlay.SetPicture(marks.Count == 0 ? null : GemMarksPng(g, marks), settings.OverlayLeft, true);
        log.Write($"Skills marks: {marks.Count - faded} drawn (placed from the look at {skillMarkRowsAt.ToLocalTime():HH:mm:ss.fff}, after the list stopped)" + (faded > 0 ? $", {faded} faded" : "") + $" at {g.Width}x{h}: "
            + string.Join(", ", marks.Where(m => !m.Faded).Select(m => $"{m.Word} {Math.Round((m.X - g.Left) * 1440.0 / h)},{Math.Round((m.Y - g.Top) * 1440.0 / h)}")));
    }

        static string TierWord(string text)
    {
        var m = System.Text.RegularExpressions.Regex.Match(text, @" (V|IV|III|II|I) \(");
        return m.Success ? m.Groups[1].Value : "Tier";
    }

        static byte[] GemMarksPng(Rectangle g, List<(double X, int Y, string Word, string Kind, bool Faded)> marks)
    {
        var k = 1440.0 / g.Height;
        var w = (int)Math.Ceiling(0.65 * 1440);
        using var bmp = new Bitmap(w, 1440, PixelFormat.Format32bppArgb);
        using (var gr = Graphics.FromImage(bmp))
        {
            gr.SmoothingMode = SmoothingMode.AntiAlias;
            gr.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            using var font = new Font(I18n.Family("Segoe UI Semibold"), 13, FontStyle.Bold, GraphicsUnit.Pixel);
            foreach (var m in marks.Where(m => !m.Faded))
            {
                var col = m.Kind switch
                {
                    "keep" => Color.FromArgb(70, 210, 110),
                    "put" => Color.FromArgb(245, 197, 66),
                    "upgrade" or "tier" => Color.FromArgb(126, 182, 255),
                    _ => Color.FromArgb(240, 85, 90),
                };
                var cx = (float)((m.X - g.Left) * k);
                var cy = (float)((m.Y - g.Top) * k);
                const float r = 33;
                using (var shade = new Pen(Color.FromArgb(150, 0, 0, 0), 5))
                {
                    gr.DrawEllipse(shade, cx - r, cy - r, 2 * r, 2 * r);
                }
                using (var pen = new Pen(col, 2.5f))
                {
                    gr.DrawEllipse(pen, cx - r, cy - r, 2 * r, 2 * r);
                }
                var sz = gr.MeasureString(m.Word, font);
                var pw = sz.Width + 12;
                var ph = 20f;
                var px = cx - (pw / 2);
                var py = cy + r - 6;
                using var path = new GraphicsPath();
                path.AddArc(px, py, ph, ph, 90, 180);
                path.AddArc(px + pw - ph, py, ph, ph, 270, 180);
                path.CloseFigure();
                using var fill = new SolidBrush(Color.FromArgb(235, 14, 11, 8));
                gr.FillPath(fill, path);
                using var edge = new Pen(col, 1.5f);
                gr.DrawPath(edge, path);
                using var ink = new SolidBrush(col);
                gr.DrawString(m.Word, font, ink, px + 6, py + ((ph - sz.Height) / 2) + 0.5f);
            }
        }
        using var ms = new MemoryStream();
        bmp.Save(ms, ImageFormat.Png);
        return ms.ToArray();
    }
}
