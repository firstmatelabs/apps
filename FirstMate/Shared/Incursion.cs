// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Drawing.Drawing2D;
using System.Text.Json;

namespace LabMate;

sealed partial class MainForm
{
    IncursionOverlay? incOverlay;
    bool incBusy;
    string incSaid = "", incTipSaid = "";
    object? incLast;
        void IncursionLook(Bitmap given, Rectangle window)
    {
        if (incBusy || window.Width < 400 || window.Height < 600)
        {
            given.Dispose();
            return;
        }
        incBusy = true;
        _ = Task.Run(() =>
        {
            IncTemple? temple = null;
            IncAdvice? advice = null;
            IncPlan? outlook = null;
            try
            {
                using var picture = given;
                temple = IncursionReader.Read(picture);
                if (temple is not null)
                {
                    lock (incKilled)
                    {
                        IncursionNote(temple);
                        advice = IncursionPlanner.Advise(temple, incKilled);
                        outlook = advice?.Plan ?? IncursionPlanner.Outlook(temple, incKilled);
                    }
                }
            }
            catch (Exception e) when (e is not OutOfMemoryException)
            {
                log.Write("Incursion look failed: " + e.Message);
            }
            BeginInvoke(() =>
            {
                incBusy = false;
                if (temple is null)
                {
                    incOverlay?.Hide();
                    return;
                }
                incOverlay ??= new IncursionOverlay();
                incOverlay.Show(window, advice);
                if (advice?.Plan is { } p && p.Tip.Length > 0 && advice.Headline + p.Tip != incTipSaid) { incTipSaid = advice.Headline + p.Tip; log.Write("Incursion tip: " + p.Tip); }
                var said = temple.Remaining + "|" + (temple.Offered?.Name ?? "") + "|" + (advice?.Headline ?? "") + "|" + string.Join(",", temple.Rooms.Select(r => r.Name));
                if (said == incSaid)
                {
                    return;
                }
                incSaid = said;
                log.Write(advice is null
                    ? $"Incursion temple read: {temple.Rooms.Count} rooms, {temple.Doors.Count} open doors, {temple.Remaining} incursions left, no room on offer"
                    : $"Incursion: {temple.Offered!.Name}, {temple.Remaining} left -> {advice.Headline}. {advice.Door}");
                incLast = new
                {
                    type = "incursion",
                    at = DateTime.Now.ToString("HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture),
                    remaining = temple.Remaining,
                    offered = temple.Offered?.Name ?? "",
                    rooms = temple.Rooms.Select((r, i) => new
                    {
                        name = r.Name, tier = r.Tier, x = r.X - window.Width / 2, y = r.Y, chain = r.Chain?.Key ?? "", architect = r.Chain?.Architect ?? "",
                        worth = r.Chain is null ? 0 : IncursionPlanner.Worth(r.Chain), top = r.Chain?.Rooms[2] ?? "", gives = r.Chain?.Gives ?? "",
                    }).ToArray(),
                    doors = temple.Doors.Select(d => new[] { d.A, d.B }).ToArray(),
                    scale = window.Height / 1440.0,
                    headline = advice?.Headline ?? "",
                    why = advice?.Why ?? "",
                    door = advice?.Door ?? "",
                    options = (advice?.Options ?? []).Select(o => new { kill = o.Kill, result = o.Result, score = o.Score }).ToArray(),
                    tip = outlook?.Tip ?? "",
                    expected = Math.Round(outlook?.Expected ?? 0, 1),
                    odds = (outlook?.Odds ?? []).Select(o => new { room = o.Room, percent = o.Percent }).ToArray(),
                    protect = outlook?.Protect ?? [],
                    doorsNeeded = outlook?.Doors ?? [],
                    killed = incKilledNames,
                };
                Post(incLast);
            });
        });
    }

    readonly HashSet<string> incKilled = [];
    string[] incKilledNames = [];
    (string Offered, int X, int Y, string Chain, int Tier, string[] Architects, int Remaining)? incBefore;

    void IncursionNote(IncTemple t)
    {
        if (incBefore is { } was && t.Remaining > was.Remaining && t.Remaining >= 11)
        {
            incKilled.Clear();
            incBefore = null;
        }
        if (incBefore is { } b && t.Remaining == b.Remaining - 1 && b.Architects.Length == 2)
        {

            var now = t.Rooms.OrderBy(r => Math.Abs(r.X - b.X) + Math.Abs(r.Y - b.Y)).FirstOrDefault();
            if (now is not null && Math.Abs(now.X - b.X) + Math.Abs(now.Y - b.Y) < 80 && now.Chain is not null && (now.Chain.Key != b.Chain || now.Tier != b.Tier))
            {

                var dead = b.Architects.FirstOrDefault(a => a != now.Chain.Key);
                if (dead is not null && b.Architects.Contains(now.Chain.Key))
                {
                    incKilled.Add(dead);
                }
            }
        }
        if (t.Offered is { } o && t.Architects.Count == 2)
        {
            incBefore = (o.Name, o.X, o.Y, o.Chain?.Key ?? "", o.Tier, [.. t.Architects.Select(a => a.Chain.Key)], t.Remaining);
        }
        incKilledNames = [.. IncursionData.Chains.Where(c => incKilled.Contains(c.Key)).Select(c => $"{c.Architect} ({c.Rooms[2]})")];
        try
        {
            File.WriteAllText(Path.Combine(root, "incursion-state.json"), JsonSerializer.Serialize(new { killed = incKilled.ToArray(), remaining = t.Remaining }));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {

        }
    }

    void IncursionClosed()
    {
        incOverlay?.Hide();
    }

    bool IncursionMessage(string type, JsonElement message)
    {
        if (type == "incursionget")
        {
            Post(incLast ?? new { type = "incursion", remaining = -1 });
            Post(new { type = "incursionworth", chains = IncursionData.Chains.Select(c => new { key = c.Key, architect = c.Architect, rooms = c.Rooms, worth = IncursionPlanner.Worth(c), gives = c.Gives }).ToArray(), powerStruggle = IncursionPlanner.PowerStruggle });
            return true;
        }
        if (type == "incursionworth" && message.TryGetProperty("key", out var key) && message.TryGetProperty("worth", out var worth) && worth.TryGetInt32(out var w))
        {
            IncursionPlanner.Own[key.GetString() ?? ""] = Math.Clamp(w, 0, 10);
            IncursionSave();
            if (key.GetString() == "_powerStruggle") { log.Write("Incursion: Power Struggle choice set to " + w); }
            incSaid = "";
            return true;
        }
        return false;
    }

    string IncursionFile => Path.Combine(root, "incursion-worth.json");

    void IncursionLoad()
    {
        try
        {
            var state = Path.Combine(root, "incursion-state.json");
            if (File.Exists(state))
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(state));
                if (doc.RootElement.TryGetProperty("killed", out var k) && k.ValueKind == JsonValueKind.Array)
                {
                    foreach (var e in k.EnumerateArray())
                    {
                        incKilled.Add(e.GetString() ?? "");
                    }
                }
            }
            if (File.Exists(IncursionFile) && JsonSerializer.Deserialize<Dictionary<string, int>>(File.ReadAllText(IncursionFile)) is { } own)
            {
                foreach (var (k, v) in own)
                {
                    IncursionPlanner.Own[k] = Math.Clamp(v, 0, 10);
                }
            }
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
        {

        }
    }

    void IncursionSave()
    {
        try
        {
            File.WriteAllText(IncursionFile, JsonSerializer.Serialize(IncursionPlanner.Own));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {

        }
    }
}

sealed class IncursionOverlay : Form
{
    static readonly Color Clear = Color.FromArgb(1, 2, 3);
    IncAdvice? advice;
    string drawn = "";

    public IncursionOverlay()
    {
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        BackColor = Clear;
        TransparencyKey = Clear;
        TopMost = true;
        DoubleBuffered = true;
    }

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    static extern bool SetWindowDisplayAffinity(IntPtr window, uint affinity);

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        if (!CaptureGuard.Register(Handle))
        {
            _ = SetWindowDisplayAffinity(Handle, 0x11u);
        }
    }

    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            var p = base.CreateParams;
            p.ExStyle |= 0x80000 | 0x20 | 0x80 | 0x8000000 | 0x8;
            return p;
        }
    }

    public void Show(Rectangle window, IncAdvice? show)
    {
        var key = window + (show?.Headline ?? "") + (show?.Door ?? "") + (show?.KillBox.ToString() ?? "") + string.Join(",", show?.DoorRooms ?? []) + (show?.DoorSeal.ToString() ?? "");
        if (key == drawn && Visible)
        {
            return;
        }
        drawn = key;
        advice = show;
        Bounds = window;
        Invalidate();
        if (show is null)
        {
            Hide();
            return;
        }
        if (!Visible)
        {
            Show();
            Update();
        }
    }

    public new void Hide()
    {
        if (!Visible)
        {
            return;
        }
        advice = null;
        drawn = "";
        Invalidate();
        Update();
        base.Hide();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (advice is not { } a)
        {
            return;
        }
        var g = e.Graphics;
        var k = Height / 1440.0;
        g.SmoothingMode = SmoothingMode.None;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SingleBitPerPixelGridFit;
        Color gold = Color.FromArgb(255, 214, 102), dark = Color.FromArgb(24, 18, 12);

        if (a.KillBox.Width > 0)
        {
            var box = RectangleF.FromLTRB(a.KillBox.Left - (float)(70 * k), a.KillBox.Top - (float)(12 * k), a.KillBox.Right + (float)(70 * k), a.KillBox.Bottom + (float)(64 * k));
            using var pen = new Pen(gold, (float)Math.Max(3, 5 * k));
            using var glow = new Pen(Color.FromArgb(120, 80, 20), (float)Math.Max(2, 3 * k));
            g.DrawRectangle(glow, box.X - (float)(5 * k), box.Y - (float)(5 * k), box.Width + (float)(10 * k), box.Height + (float)(10 * k));
            g.DrawRectangle(pen, box.X, box.Y, box.Width, box.Height);
            using var tagFont = new Font("Segoe UI", (float)Math.Max(13, 20 * k), FontStyle.Bold, GraphicsUnit.Pixel);
            var tag = "KILL THIS ONE";
            var size = g.MeasureString(tag, tagFont);
            var plate = new RectangleF(box.X + ((box.Width - size.Width) / 2) - (float)(10 * k), box.Y - size.Height - (float)(12 * k), size.Width + (float)(20 * k), size.Height + (float)(6 * k));
            using var fill = new SolidBrush(gold);
            using var ink = new SolidBrush(dark);
            g.FillRectangle(fill, plate);
            g.DrawString(tag, tagFont, ink, plate.X + (float)(10 * k), plate.Y + (float)(3 * k));
        }

        if (a.DoorRooms.Length == 2)
        {
            float mx = (a.DoorRooms[0].X + a.DoorRooms[1].X) / 2f, my = (a.DoorRooms[0].Y + a.DoorRooms[1].Y) / 2f;
            float r = (float)(30 * k);
            Color blueRing = Color.FromArgb(90, 190, 255);
            using var ring = new Pen(blueRing, (float)Math.Max(3, 6 * k));
            using var shade = new Pen(Color.FromArgb(10, 40, 70), (float)Math.Max(2, 3 * k));
            g.DrawEllipse(shade, mx - r - (float)(4 * k), my - r - (float)(4 * k), (2 * r) + (float)(8 * k), (2 * r) + (float)(8 * k));
            g.DrawEllipse(ring, mx - r, my - r, 2 * r, 2 * r);
            using var tagFont = new Font("Segoe UI", (float)Math.Max(12, 17 * k), FontStyle.Bold, GraphicsUnit.Pixel);
            var tag = "OPEN";
            var size = g.MeasureString(tag, tagFont);
            var plate = new RectangleF(mx - (size.Width / 2) - (float)(6 * k), my - r - size.Height - (float)(10 * k), size.Width + (float)(12 * k), size.Height + (float)(4 * k));
            using var fill = new SolidBrush(blueRing);
            using var ink = new SolidBrush(Color.FromArgb(10, 20, 30));
            g.FillRectangle(fill, plate);
            g.DrawString(tag, tagFont, ink, plate.X + (float)(6 * k), plate.Y + (float)(2 * k));
        }

        if (a.DoorSeal != Point.Empty)
        {
            float r2 = (float)(17 * k);
            using var ring2 = new Pen(Color.FromArgb(90, 190, 255), (float)Math.Max(3, 5 * k));
            using var shade2 = new Pen(Color.FromArgb(10, 40, 70), (float)Math.Max(2, 3 * k));
            g.DrawEllipse(shade2, a.DoorSeal.X - r2 - (float)(4 * k), a.DoorSeal.Y - r2 - (float)(4 * k), (2 * r2) + (float)(8 * k), (2 * r2) + (float)(8 * k));
            g.DrawEllipse(ring2, a.DoorSeal.X - r2, a.DoorSeal.Y - r2, 2 * r2, 2 * r2);
        }

        using var head = new Font("Segoe UI", (float)Math.Max(15, 26 * k), FontStyle.Bold, GraphicsUnit.Pixel);
        using var body = new Font("Segoe UI", (float)Math.Max(13, 20 * k), FontStyle.Bold, GraphicsUnit.Pixel);
        var lines = new List<(string Text, Font Font, Color Colour)> { (a.Headline, head, gold), (a.Why, body, Color.FromArgb(232, 234, 238)) };
        if (a.Door.Length > 0)
        {
            lines.Add((a.Door, body, Color.FromArgb(140, 200, 255)));
        }
        if (a.Plan is { Tip.Length: > 0 } plan)
        {
            lines.Add((plan.Tip, body, Color.FromArgb(255, 170, 90)));
        }
        var wide = (float)Math.Min(Width * 0.6, 1500 * k);
        var sizes = lines.Select(l => g.MeasureString(l.Text, l.Font, (int)wide)).ToList();
        float w = sizes.Max(s => s.Width) + (float)(44 * k), h = sizes.Sum(s => s.Height) + (float)(28 * k);
        var panel = new RectangleF((Width - w) / 2, (float)(1095 * k), w, h);
        using var back = new SolidBrush(Color.FromArgb(20, 16, 12));
        using var edge = new Pen(gold, (float)Math.Max(2, 3 * k));
        g.FillRectangle(back, panel);
        g.DrawRectangle(edge, panel.X, panel.Y, panel.Width, panel.Height);
        var y = panel.Y + (float)(14 * k);
        for (var i = 0; i < lines.Count; i++)
        {
            using var brush = new SolidBrush(lines[i].Colour);
            g.DrawString(lines[i].Text, lines[i].Font, brush, new RectangleF(panel.X + (float)(22 * k), y, wide, sizes[i].Height));
            y += sizes[i].Height;
        }
    }
}
