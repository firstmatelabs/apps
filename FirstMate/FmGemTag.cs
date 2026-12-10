// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Text.Json;

namespace LabMate;

sealed partial class MainForm
{
    readonly Dictionary<string, (string Text, string Kind)> gemTags = new(StringComparer.OrdinalIgnoreCase);
    OverlayForm? gemTagOverlay;
    readonly OverlayPlace gemTagPlace = new();
    int gemHoverSlot = -1, gemHoverY;
    string gemHoverName = "";
    string gemTagShown = "";
    DateTime gemTagAt;
    Point gemTagSpot;

    void GemTagsSet(JsonElement message)
    {
        gemTags.Clear();
        if (message.TryGetProperty("tags", out var arr) && arr.ValueKind == JsonValueKind.Array)
        {
            foreach (var t in arr.EnumerateArray())
            {
                var skill = t.TryGetProperty("skill", out var s) ? s.GetString() ?? "" : "";
                var slot = t.TryGetProperty("slot", out var n) && n.ValueKind == JsonValueKind.Number ? n.GetInt32() : -2;
                if (skill.Length > 0 && slot >= -1)
                {
                    gemTags[GemTagKey(skill, slot)] = (t.GetProperty("text").GetString() ?? "", t.TryGetProperty("kind", out var k) ? k.GetString() ?? "" : "");
                }
            }
        }
    }

    static string GemTagKey(string skill, int slot) => new string([.. skill.ToLowerInvariant().Where(char.IsLetter)]) + "|" + slot;

        void GemTagAt((double X, int Y, int Slot, string Skill, int H)? at)
    {
        string key = "", text = "", kind = "";
        if (at is { } a && gemTags.TryGetValue(GemTagKey(a.Skill, a.Slot), out var tg))
        {
            key = $"{a.Skill}|{a.Slot}";
            (text, kind) = tg;
            gemTagAt = DateTime.UtcNow;
            gemTagSpot = new Point((int)Math.Round(a.X), a.Y + (int)Math.Round(0.032 * a.H));
        }
        else if (gemTagShown.Length > 0 && (DateTime.UtcNow - gemTagAt).TotalMilliseconds < 350)
        {
            return;
        }
        if (key == gemTagShown)
        {
            return;
        }
        gemTagShown = key;
        if (key.Length == 0)
        {
            gemTagOverlay?.SetPicture(null, settings.OverlayLeft, true);
            log.Write("Skills tag: hidden");
            return;
        }
        if (gemTagOverlay is null)
        {
            gemTagOverlay = new OverlayForm(gemTagPlace, () => { });
            gemTagOverlay.AnchorAt = (f, game, size) =>
            {
                var x = gemTagSpot.X - (size.Width / 2);
                x = Math.Max(game.Left, Math.Min(x, game.Right - size.Width));
                return new Point(x - f.EdgeMargin, gemTagSpot.Y - f.EdgeMargin);
            };
            FormClosed += (_, _) => gemTagOverlay?.Dispose();
        }
        gemTagOverlay.SetPicture(GemTagPng(text, kind), settings.OverlayLeft, true);
        log.Write($"Skills tag: \"{text}\" under {at!.Value.Skill}'s socket {at.Value.Slot + 1} at {gemTagSpot.X},{gemTagSpot.Y}");
    }

        static byte[] GemTagPng(string text, string kind)
    {
        var edge = kind switch
        {
            "keep" => Color.FromArgb(70, 210, 110),
            "put" => Color.FromArgb(245, 197, 66),
            "swap" or "remove" => Color.FromArgb(240, 85, 90),
            "upgrade" or "tier" => Color.FromArgb(126, 182, 255),
            _ => Color.FromArgb(168, 153, 127),
        };
        using var font = new Font(I18n.Family("Segoe UI Semibold"), 17, FontStyle.Bold, GraphicsUnit.Pixel);
        Size sz;
        using (var probe = new Bitmap(1, 1))
        using (var pg = Graphics.FromImage(probe))
        {
            sz = Size.Ceiling(pg.MeasureString(text, font));
        }
        var w = sz.Width + 26;
        var h = 34;
        using var bmp = new Bitmap(w, h, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            using var path = new GraphicsPath();
            var r = new Rectangle(1, 1, w - 3, h - 3);
            var d = 14;
            path.AddArc(r.Left, r.Top, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Top, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            using var fill = new SolidBrush(Color.FromArgb(240, 18, 14, 10));
            g.FillPath(fill, path);
            using var pen = new Pen(edge, 2);
            g.DrawPath(pen, path);
            using var ink = new SolidBrush(kind == "keep" ? edge : Color.FromArgb(241, 231, 214));
            g.DrawString(text, font, ink, 13, (h - sz.Height) / 2f);
        }
        using var ms = new MemoryStream();
        bmp.Save(ms, ImageFormat.Png);
        return ms.ToArray();
    }
}
