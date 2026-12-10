// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace LabMate;

public sealed class OverlayPlace
{
    public int Dx { get; set; }
    public int Dy { get; set; }
    public double Scale { get; set; } = 1;

    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public bool Off { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public int X { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public int Y { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public double OffFit { get; set; }

    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public bool Corner { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public bool Stack { get; set; }

    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public bool Low { get; set; }

    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public bool Top { get; set; }
}

sealed class OverlayForm : Form
{
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public bool KeepInside { get; set; }

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public double ShadowMargin { get; set; }

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public bool SnapCorners { get; set; }
#pragma warning disable CS0649
    internal Action<OverlayForm, string>? Snapped;
    internal Func<OverlayForm, IEnumerable<OverlayForm>>? SnapPeers;
    internal static Action<OverlayForm, string>? HiddenWhy;
        internal static Action<int, int>? GameSizeSeen;
        internal Func<Rectangle, Rectangle?>? SnapLineAt;
    internal Action<OverlayForm, OverlayForm>? PeerSnapped;
#pragma warning restore CS0649
    const int CornerReach = 48;
    const int BottomReach = 10;

        internal int EdgeMargin => (int)Math.Round(ShadowMargin * ShownScale);

        void SnapToCorner()
    {
        if (!SnapCorners || place.Off || shown is null || !Visible || gameRect.Right - gameRect.Left < 50)
        {
            return;
        }
        var m = EdgeMargin;
        int left = drawnX + m, top = drawnY + m, right = drawnX + shown.Width - m, bottom = drawnY + shown.Height - m;

        var nearL = Math.Abs(left - gameRect.Left) <= CornerReach;
        var nearR = !nearL && Math.Abs(right - gameRect.Right) <= CornerReach;
        var nearT = Math.Abs(top - gameRect.Top) <= CornerReach;
        var line = SnapLineAt?.Invoke(Rectangle.FromLTRB(gameRect.Left, gameRect.Top, gameRect.Right, gameRect.Bottom));
        var onLine = !nearT && line is { } ln && right > ln.Left && left < ln.Right && Math.Abs(bottom - ln.Top) <= CornerReach;
        var nearB = !nearT && !onLine && Math.Abs(bottom - gameRect.Bottom) <= BottomReach;

        int? peerTop = null;
        OverlayForm? peer = null;
        if (!nearT && !nearB && !onLine && SnapPeers?.Invoke(this) is { } peers)
        {
            foreach (var o in peers)
            {
                if (o == this || o.IsDisposed || !o.Visible || o.shown is null)
                {
                    continue;
                }
                var om = o.EdgeMargin;
                int oLeft = o.drawnX + om, oTop = o.drawnY + om, oRight = o.drawnX + o.shown.Width - om;
                var gap = left > oRight ? left - oRight : oLeft > right ? oLeft - right : 0;
                if (Math.Abs(top - oTop) <= BottomReach && gap <= 80)
                {
                    peerTop = oTop;
                    peer = o;
                    break;
                }
            }
        }
        if (!(nearL || nearR || nearT || nearB || onLine) && peerTop is null)
        {
            return;
        }
        var toX = nearL ? gameRect.Left - m : nearR ? gameRect.Right - shown.Width + m : drawnX;
        var toY = nearT ? gameRect.Top - m : onLine ? line!.Value.Top - shown.Height + m : nearB ? gameRect.Bottom - shown.Height + m : peerTop is { } pt ? pt - m : drawnY;
        place.Dx += toX - drawnX;
        place.Dy += toY - drawnY;
        Place();
        if (onLine)
        {
            Snapped?.Invoke(this, "experience bar (its top)");
        }
        var v = nearT ? "top" : nearB ? "bottom" : "";
        var hz = nearL ? "left" : nearR ? "right" : "";
        if (v != "" || hz != "")
        {
            Snapped?.Invoke(this, v != "" && hz != "" ? v + " " + hz + " corner" : (v + hz) + " edge");
        }
        if (peer is not null)
        {
            PeerSnapped?.Invoke(this, peer);
        }
    }

    const int WsExLayered = 0x80000, WsExTransparent = 0x20, WsExToolWindow = 0x80, WsExNoActivate = 0x08000000, WsExTopMost = 0x8;
    const int GwlExStyle = -20, VkAlt = 0x12;
    const double MinScale = 0.5, MaxScale = 3;

    Bitmap? picture;
    Bitmap? shown;
    bool onLeft, onCharacter, editing, dragging, unsaved, dirty = true;
    Point dragFrom, placeFrom, cornerFrom, lastAt = new(int.MinValue, 0);
    uint gameProcess;
    double drawnFor = 1;
    double fit = 1;
    readonly OverlayPlace place;
    readonly Action changed;
        internal Action<double>? Resized;
        public double ShownScale => place.Scale * fit;
    double toldScale;
    bool teach;
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public bool Teach
    {
        get => teach;
        set
        {
            teach = value;
            dirty = true;
        }
    }
    readonly System.Windows.Forms.Timer watch = new() { Interval = 60 };

    #pragma warning disable CS0649
    internal Func<OverlayForm, Rectangle, Size, Point?>? AnchorAt;

    (int Left, int Right)? gap;

        internal void SetGap((int Left, int Right)? g)
    {
        if (g != gap)
        {
            gap = g;
            dirty = true;
        }
    }
#pragma warning restore CS0649
    #pragma warning disable CS0649
    internal Action<OverlayForm>? DragStarted, DragMoved, DragEnded;
#pragma warning restore CS0649
        internal OverlayPlace Kept => place;
        internal bool Moving => dragging || gripHeld is not null;

    internal Rectangle DrawnRect => shown is null || !Visible ? Rectangle.Empty : new Rectangle(drawnX, drawnY, shown.Width, shown.Height);
    int baseX, baseY;

        internal void Unanchor()
    {
        place.Dx = drawnX - baseX;
        place.Dy = drawnY - baseY;
    }

        internal void PlaceNow()
    {
        if (!IsDisposed && IsHandleCreated)
        {
            Place();
        }
    }

        internal void SetScale(double scale)
    {
        scale = Math.Clamp(scale, MinScale, MaxScale);
        if (Math.Abs(scale - place.Scale) > 0.0001)
        {
            place.Scale = scale;
            dirty = true;
        }
    }

    bool snapLine;
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal bool SnapLine
    {
        get => snapLine;
        set
        {
            if (snapLine != value)
            {
                snapLine = value;
                dirty = true;
            }
        }
    }

    public OverlayForm(OverlayPlace place, Action changed)
    {
        this.place = place;
        this.changed = changed;
        place.Scale = Math.Clamp(place.Scale <= 0 ? 1 : place.Scale, MinScale, MaxScale);
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        Size = new Size(1, 1);
        watch.Tick += (_, _) => Place();
        watch.Start();
    }

    protected override bool ShowWithoutActivation => true;

        public static bool HideFromPictures { get; set; }

    [System.Runtime.InteropServices.DllImport("user32.dll", EntryPoint = "SetWindowDisplayAffinity")]
    static extern bool SetShownInPictures(IntPtr window, uint affinity);

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        if (!CaptureGuard.Register(Handle) && HideFromPictures)
        {
            _ = SetShownInPictures(Handle, 0x11);
        }
    }

    protected override CreateParams CreateParams
    {
        get
        {
            var p = base.CreateParams;
            p.ExStyle |= WsExLayered | WsExTransparent | WsExToolWindow | WsExNoActivate | WsExTopMost;
            return p;
        }
    }

        public void SetPicture(byte[]? png, bool left, bool character, double scale = 1)
    {
        drawnFor = scale > 0 ? scale : 1;
        onLeft = left;
        onCharacter = character;
        picture?.Dispose();
        picture = null;
        if (png is not null)
        {
            using var stream = new MemoryStream(png);
            using var loaded = new Bitmap(stream);
            picture = loaded.Clone(new Rectangle(0, 0, loaded.Width, loaded.Height), PixelFormat.Format32bppPArgb);
        }
        dirty = true;
        Place();
    }

        internal Bitmap? ShownCopy() => Visible && shown is not null ? new Bitmap(shown) : null;

        public void ResetPlace()
    {
        place.Dx = place.Dy = 0;
        place.Scale = 1;
        place.Off = false;
        dirty = true;
    }

        public void ResetScale()
    {
        place.Scale = 1;
        dirty = true;
    }

    DateTime moveUntil;

        public void AllowMove(TimeSpan forHowLong) => moveUntil = DateTime.UtcNow + forHowLong;

        public static bool KeepUp { get; set; }

    #pragma warning disable CS0649
    internal static Action<OverlayForm, string>? Log;
#pragma warning restore CS0649

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public bool TopAnchor { get; set; }

        public static Func<OverlayForm, IntPtr, bool>? Allowed { get; set; }

        public static bool OffGame { get; set; }

        public static bool HideOnlyWhenCovered { get; set; }

    static IntPtr coverSaid;

        bool CoversGame(IntPtr front, IntPtr game, RectStruct g)
    {
        var me = (uint)Environment.ProcessId;
        var decided = IntPtr.Zero;
        var said = "";
        for (var w = GetWindow(game, GwHwndPrev); w != IntPtr.Zero; w = GetWindow(w, GwHwndPrev))
        {
            if (!IsWindowVisible(w) || IsIconic(w) || !GetWindowRect(w, out var f))
            {
                continue;
            }
            if (DwmGetWindowAttribute(w, DwmaCloaked, out var cloaked, sizeof(int)) == 0 && cloaked != 0)
            {
                continue;
            }
            int fw = f.Right - f.Left, fh = f.Bottom - f.Top;
            int iw = Math.Min(f.Right, g.Right) - Math.Max(f.Left, g.Left), ih = Math.Min(f.Bottom, g.Bottom) - Math.Max(f.Top, g.Top);
            if (iw < 32 || ih < 32 || fw < 100 || fh < 100)
            {
                continue;
            }
            _ = GetWindowThreadProcessId(w, out var pid);
            if (pid == me && (fw < 400 || fh < 300 || CaptureGuard.AnyOverlayIs(w)))
            {
                continue;
            }
            if ((GetWindowLong(w, GwlExStyle) & WsExTransparent) != 0)
            {
                continue;
            }
            var cls = new System.Text.StringBuilder(64);
            _ = GetClassName(w, cls, cls.Capacity);
            var c = cls.ToString();
            if (c is "Progman" or "WorkerW" or "Shell_TrayWnd" or "Shell_SecondaryTrayWnd")
            {
                continue;
            }
            decided = w;
            said = c + " " + f.Left + "," + f.Top + "," + f.Right + "," + f.Bottom;
            break;
        }
        if (decided != coverSaid)
        {
            coverSaid = decided;
            Log?.Invoke(this, decided == IntPtr.Zero ? "No window above the game covers it: overlays stay up" : "A window above the game covers it (" + said + "): overlays hide");
        }
        return decided != IntPtr.Zero;
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    static extern int GetClassName(IntPtr window, System.Text.StringBuilder name, int size);

    Point? dragTo;
    RectStruct gameRect;

        public static byte Alpha { get; set; } = 255;

    byte drawnAlpha = 255;
    Rectangle? gripHeld;

        public void GripDown(Rectangle handle)
    {
        if (IsDisposed || shown is null || !Visible || dragging || gripHeld is not null)
        {
            return;
        }
        gripHeld = handle;
        DragBegin();
        dirty = true;
        Place();
    }

    public void GripMove()
    {
        if (!IsDisposed && gripHeld is not null)
        {
            DragFollow();
        }
    }

    public void GripUp()
    {
        if (gripHeld is null)
        {
            return;
        }
        gripHeld = null;
        if (IsDisposed)
        {
            return;
        }
        SnapToCorner();
        DragEnded?.Invoke(this);
        teach = false;
        dirty = true;
        changed();
        Place();
    }

        public void StepScale(int step)
    {
        var before = place.Scale;
        place.Scale = Math.Clamp(place.Scale * (step > 0 ? 1.1 : 1 / 1.1), MinScale, MaxScale);
        if (IsDisposed || Math.Abs(place.Scale - before) <= 0.0001)
        {
            return;
        }
        dirty = true;
        changed();
        Place();
    }

#pragma warning disable CS0649
    internal bool GripLeft, GripTop;
    internal Func<OverlayForm, Rectangle>? ResizeUnit;
    internal Func<OverlayForm, OverlayForm>? ResizeLead;
    internal Action<OverlayForm>? ResizeScaled, ResizePlaceAll;
    internal Func<OverlayForm, string>? ResizeWith;
#pragma warning restore CS0649
        internal Rectangle GameRect => Rectangle.FromLTRB(gameRect.Left, gameRect.Top, gameRect.Right, gameRect.Bottom);
    double resizeScale;
    Point resizeFrom, resizeFix;
    double resizeVx, resizeVy;
    bool resizing;
    internal bool Resizing => resizing;

        internal Rectangle PanelRect
    {
        get
        {
            var d = DrawnRect;
            if (d.Width <= 0)
            {
                return Rectangle.Empty;
            }
            var m = EdgeMargin;
            return new Rectangle(d.X + m, d.Y + m, Math.Max(1, d.Width - (2 * m)), Math.Max(1, d.Height - (2 * m)));
        }
    }

    Rectangle ResizeUnitNow() => ResizeUnit?.Invoke(this) is { Width: > 0 } u ? u : PanelRect;

    internal void ResizeDown()
    {
        if (shown is null || IsDisposed || PanelRect is not { Width: > 0 } p)
        {
            return;
        }
        var u = ResizeUnitNow();
        resizing = true;
        resizeScale = place.Scale;
        resizeFrom = Cursor.Position;
        resizeFix = new Point(GripLeft ? u.Right : u.Left, GripTop ? u.Bottom : u.Top);
        resizeVx = (GripLeft ? p.Left : p.Right) - resizeFix.X;
        resizeVy = (GripTop ? p.Top : p.Bottom) - resizeFix.Y;
        Log?.Invoke(this, "resize grip held (" + (GripTop ? "top" : "bottom") + " " + (GripLeft ? "left" : "right") + " corner, the "
            + (GripTop ? "bottom" : "top") + " " + (GripLeft ? "right" : "left") + " corner stays put)");
    }

    internal void ResizeMove()
    {
        if (!resizing || IsDisposed)
        {
            return;
        }

        var now = Cursor.Position;
        double dx = now.X - resizeFrom.X, dy = now.Y - resizeFrom.Y;
        var vv = Math.Max(1, (resizeVx * resizeVx) + (resizeVy * resizeVy));
        var grow = 1 + (((dx * resizeVx) + (dy * resizeVy)) / vv);
        var to = Math.Clamp(resizeScale * grow, MinScale, MaxScale);
        if (Math.Abs(to - place.Scale) <= 0.002)
        {
            return;
        }
        place.Scale = to;
        dirty = true;
        ResizeScaled?.Invoke(this);
        var lead = ResizeLead?.Invoke(this) ?? this;
        void PlaceAll()
        {
            if (ResizePlaceAll is { } all)
            {
                all(this);
            }
            else
            {
                Place();
            }
        }
        PlaceAll();
        var u = ResizeUnitNow();
        var fx = GripLeft ? u.Right : u.Left;
        var fy = GripTop ? u.Bottom : u.Top;
        if (u.Width > 0 && (fx != resizeFix.X || fy != resizeFix.Y))
        {
            lead.place.Dx += resizeFix.X - fx;
            lead.place.Dy += resizeFix.Y - fy;
            PlaceAll();
        }
    }

    internal void ResizeUp()
    {
        if (!resizing)
        {
            return;
        }
        resizing = false;
        if (IsDisposed)
        {
            return;
        }
        Log?.Invoke(this, "resized by its corner to " + Math.Round(place.Scale * 100) + "%" + (ResizeWith?.Invoke(this) ?? ""));
        dirty = true;
        changed();
        Place();
        SnapToCorner();
    }

    void DragBegin()
    {
        DragStarted?.Invoke(this);
        dragFrom = Cursor.Position;
        placeFrom = new Point(place.Dx, place.Dy);
        cornerFrom = new Point(drawnX, drawnY);
    }

    void DragFollow()
    {
        if (OffGame)
        {

            var at = new Point(cornerFrom.X + Cursor.Position.X - dragFrom.X, cornerFrom.Y + Cursor.Position.Y - dragFrom.Y);
            var w = shown?.Width ?? 0;
            var hh = shown?.Height ?? 0;
            var mx = at.X + (w / 2);
            var my = at.Y + (hh / 2);
            if (mx < gameRect.Left || mx >= gameRect.Right || my < gameRect.Top || my >= gameRect.Bottom)
            {
                if (!place.Off)
                {
                    place.OffFit = fit;
                }
                place.Off = true;
                place.X = at.X;
                place.Y = at.Y;
            }
            else
            {
                place.Off = false;
                dragTo = at;
            }
        }
        else
        {
            place.Dx = placeFrom.X + Cursor.Position.X - dragFrom.X;
            place.Dy = placeFrom.Y + Cursor.Position.Y - dragFrom.Y;
        }
        Place();
        DragMoved?.Invoke(this);
    }

        public void PutOnGame()
    {
        place.Off = false;
        dirty = true;
    }

        static bool OnAScreen(int x, int y) => Screen.AllScreens.Any((s) => s.Bounds.Contains(x + 16, y + 16));

    IntPtr keptWindow;
    DateTime keptLooked;

        static bool CoveredAbove(IntPtr game, Rectangle r)
    {
        var me = (uint)Environment.ProcessId;
        for (var w = GetWindow(game, GwHwndPrev); w != IntPtr.Zero; w = GetWindow(w, GwHwndPrev))
        {
            if (!IsWindowVisible(w) || IsIconic(w))
            {
                continue;
            }
            _ = GetWindowThreadProcessId(w, out var pid);

            if (pid == me && !(Control.FromHandle(w) is Form { ShowInTaskbar: true } own && own is not OverlayForm))
            {
                continue;
            }
            if (DwmGetWindowAttribute(w, DwmaCloaked, out var cloaked, sizeof(int)) == 0 && cloaked != 0)
            {
                continue;
            }

            if (GetWindowRect(w, out var wr) && wr.Right - wr.Left > 4 && wr.Bottom - wr.Top > 4
                && Rectangle.Intersect(new Rectangle(wr.Left, wr.Top, wr.Right - wr.Left, wr.Bottom - wr.Top), r) is { Width: > 24, Height: > 24 })
            {
                return true;
            }
        }
        return false;
    }

    const uint GwHwndPrev = 3;
    const int DwmaCloaked = 14;

    [DllImport("user32.dll")]
    static extern IntPtr GetWindow(IntPtr window, uint cmd);

    [DllImport("user32.dll")]
    static extern bool IsWindowVisible(IntPtr window);

    [DllImport("dwmapi.dll")]
    static extern int DwmGetWindowAttribute(IntPtr window, int attribute, out int value, int size);

        IntPtr GameWindowForKeepUp()
    {

        if ((DateTime.UtcNow - keptLooked).TotalSeconds < 2)
        {
            return keptWindow != IntPtr.Zero && IsWindow(keptWindow) && !IsIconic(keptWindow) ? keptWindow : IntPtr.Zero;
        }
        keptLooked = DateTime.UtcNow;
        keptWindow = IntPtr.Zero;
        foreach (var p in System.Diagnostics.Process.GetProcesses())
        {
            using (p)
            {
                try
                {
                    if (keptWindow == IntPtr.Zero && p.ProcessName.StartsWith("PathOfExile", StringComparison.OrdinalIgnoreCase) && p.MainWindowHandle != IntPtr.Zero
                        && (Allowed is null || Allowed(this, p.MainWindowHandle)))
                    {
                        keptWindow = p.MainWindowHandle;
                        gameProcess = (uint)p.Id;
                    }
                }
                catch (Exception e) when (e is InvalidOperationException or System.ComponentModel.Win32Exception or NotSupportedException)
                {
                }
            }
        }
        return keptWindow != IntPtr.Zero && !IsIconic(keptWindow) ? keptWindow : IntPtr.Zero;
    }

        void Place()
    {
        var front = GetForegroundWindow();

        if (front != IntPtr.Zero && GetWindowThreadProcessId(front, out var frontId) != 0 && frontId == Environment.ProcessId)
        {
            front = editing && GameWindowForKeepUp() is var gw && gw != IntPtr.Zero ? gw : IntPtr.Zero;
            if (front == IntPtr.Zero && KeepUp)
            {
                front = GetForegroundWindow();
            }
        }

        if (HideOnlyWhenCovered && picture is not null && (front == IntPtr.Zero || !IsGame(front)) && GameWindowForKeepUp() is var gw2 && gw2 != IntPtr.Zero
            && GetWindowRect(gw2, out var gr2) && !CoversGame(GetForegroundWindow(), gw2, gr2))
        {
            front = gw2;
        }
        var keptUp = false;
        if (KeepUp && picture is not null && (front == IntPtr.Zero || !IsGame(front)) && GameWindowForKeepUp() is var kept && kept != IntPtr.Zero)
        {
            front = kept;
            keptUp = true;
        }
        if (picture is null || front == IntPtr.Zero || !IsGame(front) || (Allowed is not null && !Allowed(this, front)) || !GetWindowRect(front, out var r))
        {
            if (Visible)
            {
                HideWhy(picture is null ? "nothing to show" : front == IntPtr.Zero ? "no game window" : !IsGame(front) ? "the game isn't in front" + (KeepUp ? " (Stay Up found no game)" : " (Stay Up off)") : "stepped aside (a game panel, the select screen or the card)");
                StopEditing();
                Hide();
            }
            return;
        }

        var alt = (GetAsyncKeyState(VkAlt) & 0x8000) != 0 || RawKeys.IsDown(0x12) || DateTime.UtcNow < moveUntil;
        if (alt != editing)
        {
            Log?.Invoke(this, "Alt " + (alt ? "down" : "up") + ": at " + Left + "," + Top + " " + Width + "x" + Height + ", game " + r.Left + "," + r.Top + "," + r.Right + "," + r.Bottom);
            editing = alt;

            var style = GetWindowLong(Handle, GwlExStyle);
            _ = SetWindowLong(Handle, GwlExStyle, alt ? style & ~WsExTransparent : style | WsExTransparent);
            if (!alt)
            {
                StopEditing();
            }
            dirty = true;
        }

        gameRect = r;
        if (GameSizeSeen is not null && !editing && !dragging && gripHeld is null && r.Right - r.Left >= 640 && r.Bottom - r.Top >= 360)
        {
            GameSizeSeen(r.Right - r.Left, r.Bottom - r.Top);
        }

        var off = OffGame && place.Off && OnAScreen(place.X, place.Y);
        var fitNow = off && place.OffFit > 0 ? Math.Clamp(place.OffFit, 0.55, 1.6) : Math.Clamp((r.Bottom - r.Top) / 1440.0, 0.55, 1.6);
        if (Math.Abs(fitNow - fit) > 0.01)
        {
            fit = fitNow;
            dirty = true;
        }
        if (Math.Abs(ShownScale - toldScale) > 0.005)
        {
            toldScale = ShownScale;
            Resized?.Invoke(ShownScale);
        }
        if (dirty || shown is null)
        {
            Render();
        }
        var w = shown!.Width;
        var h = shown.Height;

        var x = onLeft ? r.Left + 24 : r.Right - w - 24;
        var y = r.Top + ((r.Bottom - r.Top - h) / 2);
        if (onCharacter)
        {
            x = r.Left + ((r.Right - r.Left - w) / 2);
            y = r.Top + (int)((r.Bottom - r.Top) * 0.455) - (TopAnchor ? 0 : h / 2);
        }
        else if (TopAnchor)
        {
            y = r.Top + ((r.Bottom - r.Top) / 2);
        }
        if (dragTo is { } to)
        {

            place.Dx = to.X - x;
            place.Dy = to.Y - y;
            dragTo = null;
        }
        if (off)
        {
            x = place.X;
            y = place.Y;
        }
        else
        {

            baseX = x;
            baseY = y;
            x = Math.Clamp(x + place.Dx, r.Left - (w / 2), Math.Max(r.Left - (w / 2), r.Right - (w / 2)));
            y = TopAnchor
                ? Math.Clamp(y + place.Dy, r.Top - EdgeMargin, Math.Max(r.Top - EdgeMargin, r.Bottom - 60))
                : Math.Clamp(y + place.Dy, r.Top - (h / 2), Math.Max(r.Top - (h / 2), r.Bottom - (h / 2)));
        }
        if (!off && KeepInside)
        {

            var em = EdgeMargin;
            x = Math.Clamp(x, r.Left - em, Math.Max(r.Left - em, r.Right - w + em));
            y = Math.Clamp(y, r.Top - em, Math.Max(r.Top - em, r.Bottom - h + em));
        }

        if (!off && AnchorAt?.Invoke(this, new Rectangle(r.Left, r.Top, r.Right - r.Left, r.Bottom - r.Top), new Size(w, h)) is { } anchored)
        {
            x = anchored.X;
            y = anchored.Y;
        }
        if (dirty)
        {
            Render();
        }

        var em2 = EdgeMargin;
        if (keptUp && shown is not null && CoveredAbove(front, new Rectangle(x + em2, y + em2, Math.Max(1, shown.Width - (2 * em2)), Math.Max(1, shown.Height - (2 * em2)))))
        {
            if (Visible)
            {
                HideWhy("Stay Up: another window covers it");
                Hide();
            }
            return;
        }
        if (!Visible)
        {

            Draw(x, y);
            lastAt = new Point(x, y);
            dirty = false;
            Show();
            Draw(x, y);
            return;
        }
        if (dirty || lastAt != new Point(x, y) || drawnAlpha != Alpha)
        {
            Draw(x, y);
            lastAt = new Point(x, y);
            dirty = false;
        }
    }

    string? lastHideWhy;
    DateTime lastHideAt;

        void HideWhy(string why)
    {
        if (HiddenWhy is not null)
        {
            HiddenWhy(this, why);
            return;
        }
        if (picture is null || (why == lastHideWhy && (DateTime.UtcNow - lastHideAt).TotalSeconds < 60))
        {
            return;
        }
        lastHideWhy = why;
        lastHideAt = DateTime.UtcNow;
        Log?.Invoke(this, "hidden: " + why);
    }

    void StopEditing()
    {

        moveUntil = default;
        _ = SetWindowLong(Handle, GwlExStyle, GetWindowLong(Handle, GwlExStyle) | WsExTransparent);
        if (dragging)
        {
            dragging = false;
            dirty = true;
            Capture = false;
            unsaved = true;
        }

        if (unsaved)
        {
            unsaved = false;
            if (teach)
            {
                teach = false;
                dirty = true;
            }
            changed();
        }

        if (editing)
        {
            dirty = true;
        }
        editing = false;
    }

        void Render()
    {
        shown?.Dispose();

        var stretch = place.Scale * fit / drawnFor;
        var w = Math.Max(8, (int)Math.Round(picture!.Width * stretch));
        var h = Math.Max(8, (int)Math.Round(picture.Height * stretch));

        var tip = teach ? I18n.T(editing ? "ov.overlay.dragtip" : "ov.overlay.alttip") : null;
        using var tipFont = new Font(I18n.Family("Segoe UI Semibold"), (float)Math.Max(9, 14 * ShownScale), GraphicsUnit.Pixel);
        var tipSize = Size.Empty;
        if (tip is not null)
        {
            using var probe = Graphics.FromHwnd(IntPtr.Zero);
            var m = probe.MeasureString(tip, tipFont);
            tipSize = new Size((int)Math.Ceiling(m.Width) + (int)(24 * ShownScale), (int)Math.Ceiling(m.Height) + (int)(10 * ShownScale));
        }
        var gap = tip is null ? 0 : (int)(8 * ShownScale);
        var bw = Math.Max(w, tipSize.Width);
        shown = new Bitmap(bw, h + gap + tipSize.Height, PixelFormat.Format32bppPArgb);
        using var g = Graphics.FromImage(shown);
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        var px = (bw - w) / 2;
        if (editing)
        {
            using var wash = new SolidBrush(Color.FromArgb(0xC8, 0x12, 0x5A, 0x30));
            var em = EdgeMargin;
            g.FillRectangle(wash, px + em, em, Math.Max(1, w - (2 * em)), Math.Max(1, h - (2 * em)));
        }
        g.DrawImage(picture, new Rectangle(px, 0, w, h));
        if (gripHeld is { } grip && picture.Width > 0)
        {

            var s = (double)w / picture.Width;
            var u = s * grip.Width / 28.0;
            var cx = px + ((grip.X + (grip.Width / 2.0)) * s);
            var cy = (grip.Y + (grip.Height / 2.0)) * s;
            var rad = (float)Math.Max(1.5, 2.0 * u);
            using var green = new SolidBrush(Color.FromArgb(255, 0x46, 0xD2, 0x6E));
            for (var row = -1; row <= 1; row++)
            {
                for (var col = -1; col <= 1; col += 2)
                {
                    g.FillEllipse(green, (float)(cx + (col * 3 * u)) - rad, (float)(cy + (row * 6 * u)) - rad, rad * 2, rad * 2);
                }
            }
        }
        if (editing)
        {
            using var frame = new Pen(Color.FromArgb(255, 70, 230, 120), 3);
            var fm = EdgeMargin;
            g.DrawRectangle(frame, px + fm + 1, fm + 1, Math.Max(1, w - (2 * fm) - 3), Math.Max(1, h - (2 * fm) - 3));
        }
        if (snapLine)
        {
            using var gold = new SolidBrush(Color.FromArgb(255, 0xF2, 0xC1, 0x4E));
            g.FillRectangle(gold, px, h - 3, w, 3);
        }
        if (tip is not null)
        {
            var box = new Rectangle((bw - tipSize.Width) / 2, h + gap, tipSize.Width - 1, tipSize.Height - 1);
            using var path = new GraphicsPath();
            var d = box.Height;
            path.AddArc(box.Left, box.Top, d, d, 90, 180);
            path.AddArc(box.Right - d, box.Top, d, d, 270, 180);
            path.CloseFigure();
            using var fill = new SolidBrush(editing ? Color.FromArgb(235, 0x12, 0x5A, 0x30) : Color.FromArgb(225, 12, 14, 18));
            using var edge = new Pen(editing ? Color.FromArgb(255, 70, 230, 120) : Color.FromArgb(160, 255, 255, 255), 1.5f);
            g.FillPath(fill, path);
            g.DrawPath(edge, path);
            using var ink = new SolidBrush(Color.White);
            using var centre = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(tip, tipFont, ink, box, centre);
        }
    }

    protected override void WndProc(ref Message m)
    {
        const int WmMouseActivate = 0x21, WmMouseMove = 0x200, WmLeftDown = 0x201, WmLeftUp = 0x202, WmWheel = 0x20A;
        switch (m.Msg)
        {
            case WmMouseActivate:
                m.Result = 3;
                return;
            case WmLeftDown when editing:
                dragging = true;
                Capture = true;
                DragBegin();
                return;
            case WmMouseMove when dragging:
                DragFollow();
                return;
            case WmLeftUp when dragging:
                dragging = false;
                dirty = true;
                Capture = false;
                unsaved = true;
                SnapToCorner();
                DragEnded?.Invoke(this);
                return;
            case WmWheel when editing:
                var up = (short)((m.WParam.ToInt64() >> 16) & 0xFFFF) > 0;
                var before = place.Scale;
                place.Scale = Math.Clamp(place.Scale * (up ? 1.1 : 1 / 1.1), MinScale, MaxScale);
                if (Math.Abs(place.Scale - before) > 0.0001)
                {
                    dirty = true;
                    unsaved = true;
                    Place();
                }
                return;
        }
        base.WndProc(ref m);
    }

    bool IsGame(IntPtr window)
    {
        _ = GetWindowThreadProcessId(window, out var id);
        if (id == gameProcess)
        {
            return true;
        }
        if (id == Environment.ProcessId)
        {
            return false;
        }
        try
        {
            using var p = System.Diagnostics.Process.GetProcessById((int)id);
            if (p.ProcessName.StartsWith("PathOfExile", StringComparison.OrdinalIgnoreCase))
            {
                gameProcess = id;
                return true;
            }
        }
        catch (Exception e) when (e is ArgumentException or InvalidOperationException)
        {
        }
        return false;
    }

    int drawnX, drawnY;

        public (Bitmap Picture, Point At)? Snapshot() => shown is null || !Visible ? null : (new Bitmap(shown), new Point(drawnX, drawnY));

        public (Point At, double Ratio)? ShownAt => shown is null || picture is null || !Visible || picture.Width == 0 ? null : (new Point(drawnX, drawnY), (double)shown.Width / picture.Width);

    string lastCut = "";

    void Draw(int x, int y)
    {
        if (shown is null)
        {
            return;
        }
        drawnX = x;
        drawnY = y;
        var screen = GetDC(IntPtr.Zero);
        var memory = CreateCompatibleDC(screen);
        IntPtr handle;
        if (gap is { } gp && Math.Clamp(gp.Left - x, 0, shown.Width) is var gl && Math.Clamp(gp.Right - x, 0, shown.Width) is var gr && gr > gl)
        {

            using var cut = shown.Clone(new Rectangle(0, 0, shown.Width, shown.Height), PixelFormat.Format32bppPArgb);
            var data = cut.LockBits(new Rectangle(gl, 0, gr - gl, cut.Height), ImageLockMode.WriteOnly, PixelFormat.Format32bppPArgb);
            try
            {
                var row = new byte[(gr - gl) * 4];
                for (var yy = 0; yy < cut.Height; yy++)
                {
                    System.Runtime.InteropServices.Marshal.Copy(row, 0, data.Scan0 + (yy * data.Stride), row.Length);
                }
            }
            finally
            {
                cut.UnlockBits(data);
            }
            handle = cut.GetHbitmap(Color.FromArgb(0));
        }
        else
        {
            handle = shown.GetHbitmap(Color.FromArgb(0));
        }
        var old = SelectObject(memory, handle);
        try
        {
            var size = new SizeStruct { Width = shown.Width, Height = shown.Height };
            var source = new PointStruct { X = 0, Y = 0 };
            var top = new PointStruct { X = x, Y = y };

            if (SnapCorners && !dragging && !place.Off && gameRect.Right - gameRect.Left >= 50)
            {
                int cl = Math.Max(x, gameRect.Left), ct = Math.Max(y, gameRect.Top);
                int cr = Math.Min(x + shown.Width, gameRect.Right), cb = Math.Min(y + shown.Height, gameRect.Bottom);
                if (cr > cl && cb > ct && (cl != x || ct != y || cr != x + shown.Width || cb != y + shown.Height))
                {
                    source = new PointStruct { X = cl - x, Y = ct - y };
                    top = new PointStruct { X = cl, Y = ct };
                    size = new SizeStruct { Width = cr - cl, Height = cb - ct };
                }
                var cut = (cl != x ? " left" : "") + (ct != y ? " top" : "") + (cr != x + shown.Width ? " right" : "") + (cb != y + shown.Height ? " bottom" : "");
                if (cut != lastCut)
                {
                    lastCut = cut;
                    Log?.Invoke(this, cut == "" ? "wholly on the game" : "cut at the game's" + cut + " edge (nothing on another screen), panel at "
                        + (x + EdgeMargin) + "," + (y + EdgeMargin) + " in game " + gameRect.Left + "," + gameRect.Top + "," + gameRect.Right + "," + gameRect.Bottom);
                }
            }
            drawnAlpha = Alpha;
            var blend = new BlendFunction { BlendOp = 0, BlendFlags = 0, SourceConstantAlpha = drawnAlpha, AlphaFormat = 1 };
            _ = UpdateLayeredWindow(Handle, screen, ref top, ref size, memory, ref source, 0, ref blend, 2);
        }
        finally
        {
            _ = SelectObject(memory, old);
            _ = DeleteObject(handle);
            _ = DeleteDC(memory);
            _ = ReleaseDC(IntPtr.Zero, screen);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            watch.Dispose();
            picture?.Dispose();
            shown?.Dispose();
        }
        base.Dispose(disposing);
    }

    [StructLayout(LayoutKind.Sequential)]
    struct PointStruct
    {
        public int X, Y;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct SizeStruct
    {
        public int Width, Height;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct RectStruct
    {
        public int Left, Top, Right, Bottom;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct BlendFunction
    {
        public byte BlendOp, BlendFlags, SourceConstantAlpha, AlphaFormat;
    }

    [DllImport("user32.dll")]
    static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    static extern bool IsIconic(IntPtr window);

    [DllImport("user32.dll")]
    static extern bool IsWindow(IntPtr window);

    [DllImport("user32.dll")]
    static extern short GetAsyncKeyState(int key);

    [DllImport("user32.dll", EntryPoint = "GetWindowLongW")]
    static extern int GetWindowLong(IntPtr window, int index);

    [DllImport("user32.dll", EntryPoint = "SetWindowLongW")]
    static extern int SetWindowLong(IntPtr window, int index, int value);

    [DllImport("user32.dll")]
    static extern uint GetWindowThreadProcessId(IntPtr window, out uint processId);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    static extern bool GetWindowRect(IntPtr window, out RectStruct rect);

    [DllImport("user32.dll")]
    static extern IntPtr GetDC(IntPtr window);

    [DllImport("user32.dll")]
    static extern int ReleaseDC(IntPtr window, IntPtr dc);

    [DllImport("gdi32.dll")]
    static extern IntPtr CreateCompatibleDC(IntPtr dc);

    [DllImport("gdi32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    static extern bool DeleteDC(IntPtr dc);

    [DllImport("gdi32.dll")]
    static extern IntPtr SelectObject(IntPtr dc, IntPtr obj);

    [DllImport("gdi32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    static extern bool DeleteObject(IntPtr obj);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    static extern bool UpdateLayeredWindow(IntPtr window, IntPtr screenDc, ref PointStruct top, ref SizeStruct size, IntPtr sourceDc,
        ref PointStruct source, int colourKey, ref BlendFunction blend, int flags);
}
