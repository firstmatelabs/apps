// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace LabMate;

sealed partial class MainForm
{
    System.Windows.Forms.Timer? arrowTimer;
    ArrowForm? arrowForm;
    bool arrowWant, arrowOn, arrowShown;
    string arrowKey = "", arrowName = "", arrowWhy = "";
    double arrowDeg, arrowDrawn, arrowLogged = 999, guessSpeed = 35;
    DateTime arrowTickAt, arrowLeftAt, arrowDownAt, arrowTapTo, guessPostAt, guessSkillAt, guessRollAt;
    double? arrowTapWay;
    bool arrowDown;
    (double X, double Y)[] arrowPath = [];
    (double X, double Y, string Name)? arrowEnd;
    (double X, double Y) guessPosted, guessLast;
    double guessWalkedFor, guessTurned;
    double? guessWay;
    bool guessBusy;
    bool arrowClear;
    DateTime arrowKeyAt;
    int arrowKeyWait;
    bool arrowStill;

        void ArrowKey(int vk)
    {
        if (!arrowWant)
        {
            return;
        }
        arrowKeyAt = DateTime.UtcNow;
        arrowKeyWait = vk == 0x1B ? 350 : 500;
        arrowClear = false;
        arrowStill = true;
        ArrowHide("a window key, " + (vk == 0x1B ? "Esc" : ((Keys)vk).ToString()));
    }

        void ArrowTalk(string who)
    {
        if (arrowWant && arrowShown && !ArrowWalking())
        {
            arrowStill = true;

            ArrowHide((PlayGameName(who) ?? "Someone") + " is talking, until he walks");
        }
    }

        void ArrowClear(bool sure, DateTime from)
    {
        if (!sure)
        {
            arrowClear = false;
            return;
        }
        if (arrowWant && sure && from > arrowKeyAt.AddMilliseconds(arrowKeyWait) && asideOpen.Count == 0 && !arrowClear)
        {
            arrowClear = true;
            log.Write("Arrow: the screen is clear, seen by a look");
        }
    }

        bool ArrowSafe => fmIn && arrowWant && arrowOn && arrowClear && !arrowStill && mapGuess is { Ready: true, Agree: > 0.93 } && (DateTime.UtcNow - guessSureAt).TotalSeconds < 4
        && asideOpen.Count == 0 && !bossFight && !bossSeen && !BossBadgeHeld && !LoadingHides && !DeathScreenUp && screenPausedAt is null;

    bool ArrowNeedsClear => arrowWant && !bossFight && !bossSeen && (arrowStill || !arrowClear || asideOpen.Count > 0);

    void ArrowFromPage(JsonElement m)
    {
        arrowWant = m.TryGetProperty("want", out var w) && w.GetBoolean();
        arrowOn = m.TryGetProperty("on", out var o) && o.GetBoolean();
        arrowKey = m.TryGetProperty("key", out var k) ? k.GetString() ?? "" : "";
        arrowWhy = m.TryGetProperty("why", out var y) ? y.GetString() ?? "" : "";
        arrowPath = arrowOn ? [.. m.GetProperty("path").EnumerateArray().Select(p => (p[0].GetDouble(), p[1].GetDouble()))] : [];
        arrowEnd = arrowOn ? (m.GetProperty("ex").GetDouble(), m.GetProperty("ey").GetDouble(), m.GetProperty("name").GetString() ?? "") : null;
        GuessLine();
        if (arrowTimer is null)
        {
            arrowTimer = new System.Windows.Forms.Timer { Interval = 40 };
            arrowTimer.Tick += (_, _) => ArrowTick();
            RawKeys.Pressed += ArrowSkill;
            FormClosed += (_, _) => { RawKeys.Pressed -= ArrowSkill; arrowTimer.Dispose(); arrowForm?.Dispose(); };
        }
        arrowTimer.Enabled = arrowWant;
        if (!arrowWant)
        {
            ArrowHide("switched off");
        }
    }

    void GuessLine()
    {
        if (zoneEntry is { } z && arrowKey == z.Area + "|" + z.Seed)
        {
            mapGuess?.Line(arrowPath);
        }
    }

        void GuessDoor()
    {
        if (mapGuess is { Ready: false } q && mapDoor is { } d && zoneEntry is { } z && d.Area == z.Area && d.Seed == z.Seed)
        {
            q.Put(d.X, d.Y, walkKeys.Length == 0, 8);
            guessWalkedFor = 0;
        }
    }

        void GuessSeen(double x, double y, string why)
    {
        if (mapGuess is not { } q)
        {
            return;
        }
        var soft = why == "nearest";
        var off = q.Ready ? Math.Sqrt(Math.Pow(q.X - x, 2) + Math.Pow(q.Y - y, 2)) : -1;
        if (soft && q.Ready && off > 90)
        {
            return;
        }
        if (q.Ready && guessSureAt != default)
        {
            double real = Math.Sqrt(Math.Pow(x - guessLast.X, 2) + Math.Pow(y - guessLast.Y, 2)), secs = (DateTime.UtcNow - guessSureAt).TotalSeconds;
            var turn = q.Dir(x, y, out _) is { } t && q.Agree > 0 ? Math.Abs(ArrowTurn(q.Way * 180 / Math.PI, t * 180 / Math.PI)) : -1;
            if (guessWalkedFor > 0.3 || off > 12)
            {
                log.Write(FormattableString.Invariant($"Arrow guess: {secs:0.0} s since the last look ({guessWalkedFor:0.0} s walked, {(walkKeys.Length == 0 ? "mouse" : "WASD")}), {off:0} cells off, the arrow {(turn < 0 ? "not compared" : $"{turn:0} degrees off")}, agreed {q.Agree:0.00}, speed {q.Speed:0}; {why}"));
            }

            if (!soft && !guessBusy && guessTurned < 0.1 && guessWalkedFor is > 0.6 and < 4 && real / guessWalkedFor is > 22 and < 75)
            {
                guessSpeed += 0.3 * ((real / guessWalkedFor) - guessSpeed);
                q.Speed = guessSpeed;
            }
        }
        q.Put(x, y, walkKeys.Length == 0, soft ? 10 : 2);
        guessLast = (x, y);
        guessPosted = (x, y);
        guessWalkedFor = guessTurned = 0;
        guessWay = null;
        guessBusy = false;
        if (!soft)
        {
            guessSureAt = DateTime.UtcNow;
        }
    }

        void ArrowSkill(int vk)
    {
        if (!arrowWant || walkKeys.Contains(vk) || !AsideGameFront())
        {
            return;
        }
        guessSkillAt = DateTime.UtcNow;
        guessBusy = true;
        if (vk == 0x20 && asideOpen.Count == 0 && (DateTime.UtcNow - guessRollAt).TotalMilliseconds > 400 && ArrowHeading() is { } a)
        {
            guessRollAt = DateTime.UtcNow;
            mapGuess?.Roll(a);
        }
    }

        double? ArrowHeading()
    {
        static bool Held(int vk) => (GetAsyncKeyState(vk) & 0x8000) != 0;
        if (walkKeys.Length == 4)
        {

            int up = (Held(walkKeys[0]) ? 1 : 0) - (Held(walkKeys[2]) ? 1 : 0), right = (Held(walkKeys[3]) ? 1 : 0) - (Held(walkKeys[1]) ? 1 : 0);
            return up == 0 && right == 0 ? null : Math.Atan2(up - right, up + right);
        }
        if (walkKeys.Length > 0 || !AsideGameRect(out var g))
        {
            return null;
        }
        if (!Held(1))
        {
            return DateTime.UtcNow < arrowTapTo ? arrowTapWay : null;
        }
        var p = Cursor.Position;
        double dx = p.X - (g.Left + (g.Width / 2.0)), dy = p.Y - (g.Top + (0.466 * g.Height));
        return Math.Abs(dx) + Math.Abs(dy) < 0.02 * g.Height ? null : FmGuess.OnFloor(dx, dy);
    }

    static double ArrowTurn(double from, double to) => ((((to - from) % 360) + 540) % 360) - 180;

    string arrowHidKind = "", arrowNot = "", arrowForceOver = "";
    bool arrowForce;

        void ArrowForce()
    {
        arrowForce = true;
        arrowStill = false;
        arrowForceOver = arrowNot is "a window is open" or "a boss fight" or "the death screen" or "the Esc menu" ? arrowNot : "";
        log.Write($"Arrow: forced on by No Arrow; it was {(arrowShown ? "shown" : "hidden (" + arrowHid + ")")}{(arrowForceOver.Length > 0 ? ", passing over: " + arrowForceOver : "")}{(arrowOn ? "" : "; the guide has no target: " + arrowWhy)}");
    }

    string arrowHid = "not shown yet";
    DateTime arrowHidAt = DateTime.UtcNow;

    void ArrowHide(string why)
    {

        var kind = why.Split(',')[0];
        if (arrowShown || kind != arrowHidKind)
        {
            PlayCount("arrow " + PlayArrowWhy(why));
        }
        if (!arrowShown && kind != arrowHidKind)
        {
            log.Write("Arrow: still hidden (" + why + ")");
        }
        arrowHidKind = kind;
        arrowHid = why;
        if (arrowShown)
        {
            arrowShown = false;
            arrowHidAt = DateTime.UtcNow;
            arrowForm?.Hide();
            log.Write("Arrow: hidden (" + why + ")");
        }
    }

        bool ArrowWalking()
    {
        static bool Held(int vk) => (GetAsyncKeyState(vk) & 0x8000) != 0;
        if (walkKeys.Any(Held))
        {
            return true;
        }
        if (walkKeys.Length > 0)
        {
            return false;
        }
        if (!Held(1))
        {
            arrowLeftAt = DateTime.UtcNow;
            return false;
        }
        return (DateTime.UtcNow - arrowLeftAt).TotalMilliseconds > 300;
    }

    void ArrowTick()
    {
        var now = DateTime.UtcNow;
        var dt = Math.Min(0.2, (now - arrowTickAt).TotalSeconds);
        arrowTickAt = now;
        if (!AsideGameFront() || !AsideGameRect(out var g))
        {
            arrowClear = false;
            ArrowHide("the game isn't in front");
            return;
        }

        var left = GetAsyncKeyState(1);
        var leftDown = (left & 0x8000) != 0;
        if (leftDown && !arrowDown)
        {
            arrowDownAt = now;
        }
        if (!leftDown && (arrowDown ? (now - arrowDownAt).TotalMilliseconds <= 300 : (left & 1) != 0) && arrowShown && (walkKeys.Length > 0 || BossBarTown(here2Area) || arrowName.Length > 0) && !walkKeys.Any(k => (GetAsyncKeyState(k) & 0x8000) != 0))
        {
            arrowStill = true;
            ArrowHide("a click " + (arrowName.Length > 0 ? "at " + arrowName : "while he stood still") + ", until he walks");
        }
        if (walkKeys.Length == 0 && arrowDown && !leftDown && (now - arrowDownAt).TotalMilliseconds <= 300 && asideOpen.Count == 0)
        {

            var p = Cursor.Position;
            double ax = p.X - (g.Left + (g.Width / 2.0)), ay = p.Y - (g.Top + (0.466 * g.Height));
            arrowTapWay = FmGuess.OnFloor(ax, ay);
            arrowTapTo = now.AddSeconds(Math.Min(1.5, 2.2 * Math.Sqrt((ax * ax) + (ay * ay)) / g.Height));
        }
        arrowDown = leftDown;
        var zone = zoneEntry is { } z ? z.Area + "|" + z.Seed : "";
        var not = !settings.Overlay ? "overlays off" : MapNoTown(here2Area) ? "town" : LoadingHides ? "loading" : DeathScreenUp ? "the death screen" : screenPausedAt is not null ? "the Esc menu"
            : asideOpen.Count > 0 ? "a window is open" : bossFight || bossSeen || BossBadgeHeld ? "a boss fight" : zone != arrowKey ? "another zone" : fmSelect2 ? "character select" : "";
        arrowNot = not;

        if (not is "loading" or "another zone" or "the death screen" or "character select")
        {
            mapGuess?.Lose();
        }
        else if (screenPausedAt is null)
        {
            GuessDoor();
            var way = asideOpen.Count > 0 && walkKeys.Length == 0 ? null : ArrowHeading();
            var busy = (now - guessSkillAt).TotalMilliseconds < 600 || (walkKeys.Length > 0 && leftDown) || (GetAsyncKeyState(2) & 0x8000) != 0;
            if (way is { } a)
            {
                guessWalkedFor += dt;
                guessBusy |= busy;
                guessTurned += guessWay is { } was ? Math.Abs(ArrowTurn(was * 180 / Math.PI, a * 180 / Math.PI)) * Math.PI / 180 : 0;
                guessWay = a;
            }
            else if (guessWalkedFor > 0)
            {
                guessTurned += dt;
            }
            mapGuess?.Tick(dt, way, busy);
        }
        if (not != arrowForceOver)
        {
            arrowForceOver = "";
        }
        else
        {
            not = "";
        }
        if (not.Length > 0)
        {
            arrowClear &= not is "a boss fight" or "town";
            arrowStill |= asideOpen.Count > 0;
            ArrowHide(not == "a window is open" ? "a window is open: " + string.Join(", ", asideOpen) : not);
            return;
        }
        if (arrowStill)
        {
            if (!ArrowWalking() || (now - arrowKeyAt).TotalMilliseconds < arrowKeyWait)
            {
                if (!arrowShown) { ArrowHide("a window, key or talk before, until he walks"); }
                return;
            }
            arrowStill = false;
            arrowClear = false;
        }
        if (!arrowClear && !arrowForce && asideOn && AsideCheckSizeOk(g))
        {
            ArrowHide("not sure the screen is clear");
            return;
        }
        if (!arrowOn || arrowEnd is not { } end || mapGuess is not { Ready: true } q)
        {
            ArrowHide(!arrowOn ? arrowWhy : "no place yet");
            return;
        }

        if (q.Spread < 45 && (now - guessPostAt).TotalMilliseconds > 900 && Math.Sqrt(Math.Pow(q.X - guessPosted.X, 2) + Math.Pow(q.Y - guessPosted.Y, 2)) is var gone && (gone > 60 || (gone > 15 && q.OffLine > 40)) && zoneEntry is { } ze)
        {
            guessPostAt = now;
            guessPosted = (q.X, q.Y);
            Post(new { type = "mapguess", area = ze.Area, seed = ze.Seed, x = Math.Round(q.X), y = Math.Round(q.Y) });
        }

        var near = Math.Sqrt(Math.Pow(end.X - q.X, 2) + Math.Pow(end.Y - q.Y, 2));
        arrowName = near <= 90 ? end.Name : "";
        if (near <= 40 || (!arrowForce && ((arrowName.Length == 0 && q.Agree < (arrowShown ? 0.85 : 0.88)) || q.Spread > 90)))
        {
            ArrowHide(near <= 40 ? "there" : q.OffLine > 60 ? "off the line" : FormattableString.Invariant($"not sure, agreed {q.Agree:0.00}, {(now - guessSureAt).TotalSeconds:0.0} s since the last look"));
            return;
        }
        arrowDeg = FmGuess.OnScreen(q.Way);
        if (Math.Abs(ArrowTurn(arrowLogged, arrowDeg)) > 25 || arrowLogged > 900)
        {
            arrowLogged = arrowDeg;
            log.Write(FormattableString.Invariant($"Arrow: {arrowDeg:0} degrees at {q.X:0},{q.Y:0}{(arrowName.Length > 0 ? ", near " + arrowName : "")}, agreed {q.Agree:0.00}, the last look {(now - guessSureAt).TotalSeconds:0.0} s ago"));
        }
        arrowForm ??= new ArrowForm();
        if (!arrowShown)
        {
            arrowShown = true;
            arrowDrawn = arrowDeg;
            PlayFirst("arrow");
            log.Write($"Arrow: shown, {arrowDeg:0} degrees");
        }
        arrowDrawn += ArrowTurn(arrowDrawn, arrowDeg) * Math.Min(1, dt * 9);

        arrowForm.Draw(g.Left + (g.Width / 2), g.Top + (int)(0.466 * g.Height), 0.062 * g.Height, arrowDrawn, arrowName, arrowName.Length > 0 ? 255 : (int)(110 + (145 * Math.Clamp((q.Agree - 0.85) / 0.11, 0, 1))) / 8 * 8);
    }
}

sealed class ArrowForm : Form
{
    (int X, int Y, int R, int Deg, string Name, int Light) last;

    internal ArrowForm()
    {
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
    }

    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            var p = base.CreateParams;
            p.ExStyle |= 0x80000 | 0x20 | 0x80 | 0x08000000 | 0x8;
            return p;
        }
    }

    internal static Bitmap Picture(double r, double deg, string name)
    {
        var w = (int)Math.Ceiling(r * 3.4);
        var h = (int)Math.Ceiling(r * 3.0);
        var bmp = new Bitmap(w, h, PixelFormat.Format32bppPArgb);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
        float cx = w / 2f, cy = h / 2f, rr = (float)r, flat = 0.75f, t = (float)(r / 30);
        using (var dark = new Pen(Color.FromArgb(90, 0, 0, 0), 3.2f * t))
        using (var ring = new Pen(Color.FromArgb(120, 255, 205, 60), 1.5f * t))
        {
            g.DrawEllipse(dark, cx - rr, cy - (rr * flat), 2 * rr, 2 * rr * flat);
            g.DrawEllipse(ring, cx - rr, cy - (rr * flat), 2 * rr, 2 * rr * flat);
        }
        if (name.Length > 0)
        {
            using var font = new Font("Segoe UI Semibold", Math.Max(12, rr * 0.36f), FontStyle.Regular, GraphicsUnit.Pixel);
            using var mid = new StringFormat(StringFormatFlags.NoWrap) { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
            using var path = new GraphicsPath();
            path.AddString(name, font.FontFamily, (int)font.Style, font.Size, new RectangleF(0, cy + (rr * flat) + (2 * t), w, rr * 0.6f), mid);
            using var edge = new Pen(Color.FromArgb(230, 0, 0, 0), 3.5f * t) { LineJoin = LineJoin.Round };
            using var ink = new SolidBrush(Color.FromArgb(255, 255, 222, 130));
            g.DrawPath(edge, path);
            g.FillPath(ink, path);
            return bmp;
        }

        double a = deg * Math.PI / 180, ux = Math.Cos(a), uy = Math.Sin(a) / flat, l = Math.Sqrt((ux * ux) + (uy * uy));
        (ux, uy) = (ux / l, uy / l);
        PointF At(double f, double s) => new(cx + (float)(rr * ((ux * f) - (uy * s))), cy + (float)(rr * flat * ((uy * f) + (ux * s))));
        using var head = new GraphicsPath();
        head.AddPolygon([At(1.46, 0), At(0.98, 0.34), At(1.1, 0), At(0.98, -0.34)]);
        using var line = new Pen(Color.FromArgb(220, 20, 14, 4), 2.6f * t) { LineJoin = LineJoin.Round };
        using var gold = new SolidBrush(Color.FromArgb(255, 255, 205, 60));
        g.DrawPath(line, head);
        g.FillPath(gold, head);
        return bmp;
    }

    internal void Draw(int x, int y, double r, double deg, string name, int light)
    {
        if (!Visible)
        {
            Show();
            FmRecordings.Register(Handle);
            last = default;
        }
        var key = (x, y, (int)r, (int)Math.Round(deg), name, light);
        if (key == last)
        {
            return;
        }
        last = key;
        using var bmp = Picture(r, deg, name);
        var screen = GetDC(IntPtr.Zero);
        var mem = CreateCompatibleDC(screen);
        var hb = bmp.GetHbitmap(Color.FromArgb(0));
        var old = SelectObject(mem, hb);
        try
        {
            var top = new Pt { X = x - (bmp.Width / 2), Y = y - (bmp.Height / 2) };
            var sz = new Pt { X = bmp.Width, Y = bmp.Height };
            var src = new Pt();
            var blend = new Blend { Alpha = (byte)light, Format = 1 };
            _ = UpdateLayeredWindow(Handle, screen, ref top, ref sz, mem, ref src, 0, ref blend, 2);
        }
        finally
        {
            _ = SelectObject(mem, old);
            _ = DeleteObject(hb);
            _ = DeleteDC(mem);
            _ = ReleaseDC(IntPtr.Zero, screen);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (IsHandleCreated)
        {
            CaptureGuard.Forget(Handle);
        }
        base.Dispose(disposing);
    }

    [StructLayout(LayoutKind.Sequential)]
    struct Pt { public int X, Y; }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct Blend { public byte Op, Flags, Alpha, Format; }

    [DllImport("user32.dll")] static extern IntPtr GetDC(IntPtr h);
    [DllImport("user32.dll")] static extern int ReleaseDC(IntPtr h, IntPtr dc);
    [DllImport("gdi32.dll")] static extern IntPtr CreateCompatibleDC(IntPtr dc);
    [DllImport("gdi32.dll")] static extern bool DeleteDC(IntPtr dc);
    [DllImport("gdi32.dll")] static extern IntPtr SelectObject(IntPtr dc, IntPtr o);
    [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr o);
    [DllImport("user32.dll", SetLastError = true)] static extern bool UpdateLayeredWindow(IntPtr h, IntPtr dst, ref Pt at, ref Pt size, IntPtr src, ref Pt from, int key, ref Blend blend, int flags);
}
