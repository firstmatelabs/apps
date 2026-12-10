// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Text.Json;

namespace LabMate;

sealed partial class MainForm
{

    OverlayForm? cardOverlay;

    void Guide2Card(JsonElement message)
    {
        byte[]? png = null;
        var scale = message.TryGetProperty("scale", out var sc) && sc.ValueKind == JsonValueKind.Number ? sc.GetDouble() : 1;
        if (settings.Overlay && message.TryGetProperty("png", out var p) && p.ValueKind == JsonValueKind.String
            && p.GetString() is { } dataUrl && dataUrl.IndexOf(',', StringComparison.Ordinal) is var cut and > 0)
        {
            try
            {
                png = Convert.FromBase64String(dataUrl[(cut + 1)..]);
            }
            catch (FormatException)
            {
            }
        }
        if (png is null && cardOverlay is null)
        {
            return;
        }
        if (cardOverlay is null)
        {
            if (!settings.OverlayPlaces.TryGetValue("card", out var place))
            {

                settings.OverlayPlaces["card"] = place = new OverlayPlace { Corner = true };
            }
            cardOverlay = new OverlayForm(place, () => settings.Save(settingsFile)) { TopAnchor = true };
            FmSnapCorners(cardOverlay, 14);
            StackCard(cardOverlay);
            cardOverlay.Resized = size => Post(new { type = "overlaysize", card = size });
            FormClosed += (_, _) => cardOverlay?.Dispose();
        }
        cardOverlay.SetPicture(png, settings.OverlayLeft, true, scale);
        Guide2GripSet("card", message, png is not null);

        guide2Box = null;
        if (png is not null && message.TryGetProperty("box", out var b) && b.ValueKind == JsonValueKind.Array && b.GetArrayLength() == 4)
        {
            var n = b.EnumerateArray().Select(x => x.ValueKind == JsonValueKind.Number ? x.GetInt32() : 0).ToArray();
            guide2Box = new Rectangle(n[0], n[1], n[2], n[3]);
        }

        guide2UndoBox = null;
        if (png is not null && message.TryGetProperty("undo", out var ub) && ub.ValueKind == JsonValueKind.Array && ub.GetArrayLength() == 4)
        {
            var n = ub.EnumerateArray().Select(x => x.ValueKind == JsonValueKind.Number ? x.GetInt32() : 0).ToArray();
            guide2UndoBox = new Rectangle(n[0], n[1], n[2], n[3]);
        }

        guide2OptBoxes.Clear();
        if (png is not null && message.TryGetProperty("opts", out var ob) && ob.ValueKind == JsonValueKind.Array)
        {
            foreach (var o in ob.EnumerateArray().Take(24))
            {
                if (o.ValueKind == JsonValueKind.Object && o.TryGetProperty("id", out var oid) && oid.ValueKind == JsonValueKind.String
                    && o.TryGetProperty("box", out var obox) && obox.ValueKind == JsonValueKind.Array && obox.GetArrayLength() == 4)
                {
                    var n = obox.EnumerateArray().Select(x => x.ValueKind == JsonValueKind.Number ? x.GetInt32() : 0).ToArray();
                    guide2OptBoxes.Add((oid.GetString() ?? "", new Rectangle(n[0], n[1], n[2], n[3])));
                }
            }
        }
        while (guide2OptForms.Count < guide2OptBoxes.Count)
        {
            var at = guide2OptForms.Count;
            guide2OptForms.Add(new Guide2TickForm(() =>
            {
                if (at < guide2OptBoxes.Count)
                {
                    if (guide2OptBoxes[at].Id == "report")
                    {
                        ReportPressed();
                        return;
                    }
                    Post(new { type = "g2opt", id = guide2OptBoxes[at].Id });
                }
            }));
            FormClosed += (_, _) => { foreach (var f in guide2OptForms) f.Dispose(); };
        }
        if (guide2Tick is null)
        {
            guide2Tick = new Guide2TickForm(() => Post(new { type = "g2tickbox" }));
            guide2Undo = new Guide2TickForm(() => Post(new { type = "g2undo" }));
            var place = new System.Windows.Forms.Timer { Interval = 100 };
            place.Tick += (_, _) => Guide2TickPlace();
            place.Start();
            FormClosed += (_, _) => { place.Dispose(); guide2Tick?.Dispose(); guide2Undo?.Dispose(); };
        }
        Guide2TickPlace();
    }

    readonly List<(string Id, Rectangle Box)> guide2OptBoxes = new();
    readonly List<Guide2TickForm> guide2OptForms = new();
    Rectangle? guide2Box;
    Guide2TickForm? guide2Tick;
    Rectangle? guide2UndoBox;
    Guide2TickForm? guide2Undo;

    OverlayForm? clockOverlay;

    void Guide2Clock(JsonElement message)
    {
        byte[]? png = null;
        var scale = message.TryGetProperty("scale", out var sc) && sc.ValueKind == JsonValueKind.Number ? sc.GetDouble() : 1;
        if (settings.Overlay && message.TryGetProperty("png", out var p) && p.ValueKind == JsonValueKind.String
            && p.GetString() is { } dataUrl && dataUrl.IndexOf(',', StringComparison.Ordinal) is var cut and > 0)
        {
            try
            {
                png = Convert.FromBase64String(dataUrl[(cut + 1)..]);
            }
            catch (FormatException)
            {
            }
        }
        if (png is null && clockOverlay is null)
        {
            return;
        }
        if (clockOverlay is null)
        {
            if (!settings.OverlayPlaces.TryGetValue("clock", out var place))
            {

                settings.OverlayPlaces["clock"] = place = new OverlayPlace { Low = true };
            }
            clockOverlay = new OverlayForm(place, () => settings.Save(settingsFile));
            FmSnapCorners(clockOverlay, 12);
            FmBottomBar(clockOverlay);
            clockOverlay.Resized = size => Post(new { type = "overlaysize", clock = size });
            FormClosed += (_, _) => clockOverlay?.Dispose();
        }
        FmBarDock();
        clockOverlay.SetPicture(png, settings.OverlayLeft, true, scale);
        Guide2GripSet("clock", message, png is not null);
    }

    OverlayForm? badgeOverlay;

    void Guide2Badge(JsonElement message)
    {
        byte[]? png = null;
        var scale = message.TryGetProperty("scale", out var sc) && sc.ValueKind == JsonValueKind.Number ? sc.GetDouble() : 1;
        if (settings.Overlay && message.TryGetProperty("png", out var p) && p.ValueKind == JsonValueKind.String
            && p.GetString() is { } dataUrl && dataUrl.IndexOf(',', StringComparison.Ordinal) is var cut and > 0)
        {
            try
            {
                png = Convert.FromBase64String(dataUrl[(cut + 1)..]);
            }
            catch (FormatException)
            {
            }
        }
        if (png is null && badgeOverlay is null)
        {
            return;
        }
        if (badgeOverlay is null)
        {
            if (!settings.OverlayPlaces.TryGetValue("badge", out var place))
            {

                settings.OverlayPlaces["badge"] = place = new OverlayPlace { Top = true };
            }
            else if (!place.Top && place.Dx == 0 && place.Dy == -520)
            {
                place.Top = true;
            }
            badgeOverlay = new OverlayForm(place, () => settings.Save(settingsFile));
            FmBadgeTop(badgeOverlay);
            FmSnapCorners(badgeOverlay, 12);
            badgeOverlay.Resized = size => Post(new { type = "overlaysize", badge = size });
            FormClosed += (_, _) => badgeOverlay?.Dispose();
        }
        badgeOverlay.SetPicture(png, settings.OverlayLeft, true, scale);
        Guide2GripSet("badge", message, png is not null);
    }

    OverlayForm? raceOverlay;

    void Guide3Race(JsonElement message)
    {
        byte[]? png = null;
        var scale = message.TryGetProperty("scale", out var sc) && sc.ValueKind == JsonValueKind.Number ? sc.GetDouble() : 1;
        if (settings.Overlay && message.TryGetProperty("png", out var p) && p.ValueKind == JsonValueKind.String
            && p.GetString() is { } dataUrl && dataUrl.IndexOf(',', StringComparison.Ordinal) is var cut and > 0)
        {
            try
            {
                png = Convert.FromBase64String(dataUrl[(cut + 1)..]);
            }
            catch (FormatException)
            {
            }
        }
        if (png is null && raceOverlay is null)
        {
            return;
        }
        if (raceOverlay is null)
        {
            if (!settings.OverlayPlaces.TryGetValue("race", out var place))
            {

                settings.OverlayPlaces["race"] = place = new OverlayPlace { Stack = true };
            }
            raceOverlay = new OverlayForm(place, () => settings.Save(settingsFile));
            FmSnapCorners(raceOverlay, 12);
            FmBottomBar(raceOverlay);
            raceOverlay.Resized = size => Post(new { type = "overlaysize", race = size });
            FormClosed += (_, _) => raceOverlay?.Dispose();
        }

        if (settings.OverlayPlaces.TryGetValue("clock", out var clockPlace) && clockPlace.Scale > 0)
        {
            raceOverlay.SetScale(clockPlace.Scale);
        }
        FmBarDock();
        raceOverlay.SetPicture(png, settings.OverlayLeft, true, scale);
        Guide2GripSet("race", message, png is not null);
    }

    OverlayForm? warnOverlay;
    readonly List<(string Key, Rectangle Box)> warnXBoxes = [];
    readonly List<Guide2TickForm> warnXForms = [];

    void Guide3Warn(JsonElement message)
    {
        byte[]? png = null;
        var scale = message.TryGetProperty("scale", out var sc) && sc.ValueKind == JsonValueKind.Number ? sc.GetDouble() : 1;
        if (settings.Overlay && message.TryGetProperty("png", out var p) && p.ValueKind == JsonValueKind.String
            && p.GetString() is { } dataUrl && dataUrl.IndexOf(',', StringComparison.Ordinal) is var cut and > 0)
        {
            try
            {
                png = Convert.FromBase64String(dataUrl[(cut + 1)..]);
            }
            catch (FormatException)
            {
            }
        }
        warnXBoxes.Clear();
        if (png is not null && message.TryGetProperty("xs", out var xs) && xs.ValueKind == JsonValueKind.Array)
        {
            foreach (var x in xs.EnumerateArray().Take(8))
            {
                if (x.ValueKind == JsonValueKind.Object && x.TryGetProperty("key", out var key) && key.ValueKind == JsonValueKind.String && Guide2Rect(x, "box") is { } box)
                {
                    warnXBoxes.Add((key.GetString() ?? "", box));
                }
            }
        }
        if (png is null && warnOverlay is null)
        {
            return;
        }
        if (warnOverlay is null)
        {
            if (!settings.OverlayPlaces.TryGetValue("warn", out var place))
            {

                settings.OverlayPlaces["warn"] = place = new OverlayPlace { Top = true };
            }
            warnOverlay = new OverlayForm(place, () => settings.Save(settingsFile));
            FmWarnTop(warnOverlay);
            FmSnapCorners(warnOverlay, 12);
            FmBottomBar(warnOverlay);
            warnOverlay.Resized = size => Post(new { type = "overlaysize", warn = size });
            FormClosed += (_, _) => { warnOverlay?.Dispose(); foreach (var f in warnXForms) f.Dispose(); };
        }
        warnOverlay.SetPicture(png, settings.OverlayLeft, true, scale);
        Guide2GripSet("warn", message, png is not null);
        while (warnXForms.Count < warnXBoxes.Count)
        {
            var at = warnXForms.Count;
            warnXForms.Add(new Guide2TickForm(() =>
            {
                if (at < warnXBoxes.Count)
                {
                    Post(new { type = "g3warnx", key = warnXBoxes[at].Key });
                }
            }));
        }
        Guide2TickPlace();
    }

    bool Guide2BadgeHeld(OverlayForm form) => false;

    sealed class Guide2Grip
    {
        public Rectangle? Box;
        public Guide2GripForm? Form;

        public Rectangle? CloseBox;
        public Guide2TickForm? CloseForm;

        public Rectangle? PinBox;
        public Guide2TickForm? PinForm;

        public Rectangle? SeeLessBox, SeeMoreBox;
        public Guide2TickForm? SeeLessForm, SeeMoreForm;

        public Rectangle? AreaBox;
        public Guide2PanForm? AreaForm;

        public Rectangle? ResizeBox;
        public Guide2GripForm? ResizeForm;
    }

    static Rectangle? Guide2Rect(JsonElement message, string name)
    {
        if (message.TryGetProperty(name, out var b) && b.ValueKind == JsonValueKind.Array && b.GetArrayLength() == 4)
        {
            var n = b.EnumerateArray().Select(x => x.ValueKind == JsonValueKind.Number ? (int)Math.Round(Math.Clamp(x.GetDouble(), 0, 20000)) : 0).ToArray();
            if (n[2] > 0 && n[3] > 0)
            {
                return new Rectangle(n[0], n[1], n[2], n[3]);
            }
        }
        return null;
    }

    readonly Dictionary<string, Guide2Grip> guide2Grips = [];
    System.Windows.Forms.Timer? guide2GripTimer;

    OverlayForm? Guide2GripOverlay(string which) => which == "card" ? cardOverlay : which == "clock" ? clockOverlay : which == "badge" ? badgeOverlay : which == "warn" ? warnOverlay : which == "race" ? raceOverlay : which == "gems" ? gemOverlay : which == "gemchip" ? gemChipOverlay : sideOverlay;

        void Guide2GripSet(string which, JsonElement message, bool shown)
    {
        var box = shown ? Guide2Rect(message, "grip") : null;
        var close = shown ? Guide2Rect(message, "close") : null;
        var pin = shown ? Guide2Rect(message, "pin") : null;
        var seeLess = shown ? Guide2Rect(message, "seeLess") : null;
        var seeMore = shown ? Guide2Rect(message, "seeMore") : null;
        var area = shown ? Guide2Rect(message, "area") : null;
        var resize = shown ? Guide2Rect(message, "resize") : null;
        if (!guide2Grips.TryGetValue(which, out var grip))
        {
            if (box is null && close is null)
            {
                return;
            }
            guide2Grips[which] = grip = new Guide2Grip();
            var mine = grip;
            grip.Form = new Guide2GripForm(
                () =>
                {
                    if (mine.Box is { } handle)
                    {
                        Guide2GripOverlay(which)?.GripDown(handle);
                    }
                },
                () =>
                {
                    Guide2GripOverlay(which)?.GripMove();
                    Guide2GripPlace();
                },
                () => Guide2GripOverlay(which)?.GripUp());

            grip.CloseForm = new Guide2TickForm(() => Post(new { type = "g2close", which = which == "side" ? "plan" : which }));
            FormClosed += (_, _) => { mine.Form?.Dispose(); mine.CloseForm?.Dispose(); mine.PinForm?.Dispose(); mine.SeeLessForm?.Dispose(); mine.SeeMoreForm?.Dispose(); mine.AreaForm?.Dispose(); mine.ResizeForm?.Dispose(); };
        }
        if (pin is not null && grip.PinForm is null)
        {
            grip.PinForm = new Guide2TickForm(() => Post(new { type = "g2pin" }));
            new ToolTip().SetToolTip(grip.PinForm, "Stay Up");
        }
        if (seeLess is not null && grip.SeeLessForm is null)
        {
            grip.SeeLessForm = new Guide2TickForm(() => Post(new { type = "g2see", d = -1 }));
            grip.SeeMoreForm = new Guide2TickForm(() => Post(new { type = "g2see", d = 1 }));
            new ToolTip().SetToolTip(grip.SeeLessForm, "More See-Through");
            new ToolTip().SetToolTip(grip.SeeMoreForm, "Less See-Through");
        }
        if (area is not null && grip.AreaForm is null)
        {
            var self = grip;
            double Ratio() => Guide2GripOverlay(which)?.ShownAt?.Ratio is { } r && r > 0 ? r : 1;
            grip.AreaForm = new Guide2PanForm(
                (delta, at) => Post(new { type = "g2planzoom", d = delta > 0 ? 1 : -1, n = Math.Abs(delta), x = Math.Round((self.AreaBox?.X ?? 0) + at.X / Ratio()), y = Math.Round((self.AreaBox?.Y ?? 0) + at.Y / Ratio()) }),
                (dx, dy) => Post(new { type = "g2planpan", dx = Math.Round(dx / Ratio(), 1), dy = Math.Round(dy / Ratio(), 1) }),
                at => Post(new { type = "g2planclick", x = Math.Round((self.AreaBox?.X ?? 0) + at.X / Ratio()), y = Math.Round((self.AreaBox?.Y ?? 0) + at.Y / Ratio()) }),
                () => Post(new { type = "g2planreset" }));
        }
        if (resize is not null && grip.ResizeForm is null)
        {
            grip.ResizeForm = new Guide2GripForm(
                () => Guide2GripOverlay(which)?.ResizeDown(),
                () =>
                {
                    Guide2GripOverlay(which)?.ResizeMove();
                    Guide2GripPlace();
                },
                () => Guide2GripOverlay(which)?.ResizeUp()) { Cursor = Cursors.SizeNWSE };
            new ToolTip().SetToolTip(grip.ResizeForm, "Drag To Resize");
        }
        grip.ResizeBox = resize;
        grip.AreaBox = area;
        grip.SeeLessBox = seeLess;
        grip.SeeMoreBox = seeMore;
        grip.Box = box;
        grip.CloseBox = close;
        grip.PinBox = pin;
        if (guide2GripTimer is null)
        {
            guide2GripTimer = new System.Windows.Forms.Timer { Interval = 100 };
            guide2GripTimer.Tick += (_, _) => Guide2GripPlace();
            guide2GripTimer.Start();
            FormClosed += (_, _) => guide2GripTimer?.Dispose();
        }
        Guide2GripPlace();
    }

        bool guide3AltSaid;

    void Guide2GripPlace()
    {
        FmGripSides();
        var alt = (GetAsyncKeyState(0x12) & 0x8000) != 0;
        if (alt != guide3AltSaid)
        {

            guide3AltSaid = alt;
            Post(new { type = "g3alt", on = alt });
        }
        foreach (var (which, grip) in guide2Grips)
        {
            if (grip.Form is not { IsDisposed: false } form)
            {
                continue;
            }
            var overlay = Guide2GripOverlay(which);
            void PlaceTarget(Form? t, Rectangle? tb)
            {
                if (t is not { IsDisposed: false })
                {
                    return;
                }
                if (!alt && tb is { } cb && overlay is { IsDisposed: false } && overlay.ShownAt is { } xat)
                {
                    var xr = xat.Ratio;
                    var xb = new Rectangle(xat.At.X + (int)(cb.X * xr), xat.At.Y + (int)(cb.Y * xr), Math.Max(12, (int)(cb.Width * xr)), Math.Max(12, (int)(cb.Height * xr)));
                    if (t.Bounds != xb)
                    {
                        t.Bounds = xb;
                    }
                    if (!t.Visible)
                    {
                        t.Show();
                    }
                }
                else if (t.Visible)
                {
                    t.Hide();
                }
            }
            PlaceTarget(grip.CloseForm, grip.CloseBox);
            PlaceTarget(grip.PinForm, grip.PinBox);
            PlaceTarget(grip.SeeLessForm, grip.SeeLessBox);
            PlaceTarget(grip.SeeMoreForm, grip.SeeMoreBox);
            if (grip.AreaForm is not { Held: true })
            {
                PlaceTarget(grip.AreaForm, grip.AreaBox);
            }
            if (grip.ResizeForm is { Held: true } held)
            {

                if (grip.ResizeBox is { } rb && overlay is { IsDisposed: false } && overlay.ShownAt is { } rat)
                {
                    held.Bounds = new Rectangle(rat.At.X + (int)(rb.X * rat.Ratio), rat.At.Y + (int)(rb.Y * rat.Ratio), Math.Max(12, (int)(rb.Width * rat.Ratio)), Math.Max(12, (int)(rb.Height * rat.Ratio)));
                }
            }
            else
            {
                if (grip.ResizeForm is { } rc && overlay is not null)
                {
                    var cur = overlay.GripLeft != overlay.GripTop ? Cursors.SizeNESW : Cursors.SizeNWSE;
                    if (rc.Cursor != cur)
                    {
                        rc.Cursor = cur;
                    }
                }
                var wasUp = grip.ResizeForm is { Visible: true };
                PlaceTarget(grip.ResizeForm, grip.ResizeBox);
                if (!wasUp && grip.ResizeForm is { Visible: true } rf)
                {
                    rf.BringToFront();
                }
            }
            if ((!alt || form.Held) && grip.Box is { } box && overlay is { IsDisposed: false } && overlay.ShownAt is { } at)
            {
                var r = at.Ratio;
                var bounds = new Rectangle(at.At.X + (int)(box.X * r), at.At.Y + (int)(box.Y * r), Math.Max(12, (int)(box.Width * r)), Math.Max(12, (int)(box.Height * r)));
                if (form.Bounds != bounds)
                {
                    form.Bounds = bounds;
                }
                if (!form.Visible)
                {
                    form.Show();
                }
            }
            else if (form.Visible)
            {
                form.Hide();
            }
        }
    }

        sealed class Guide2GripForm : Form
    {
        readonly Action up;

        public bool Held { get; private set; }

        public Guide2GripForm(Action down, Action move, Action up)
        {
            this.up = up;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            BackColor = Color.Black;
            Opacity = 0.02;
            Cursor = Cursors.SizeAll;
            MinimumSize = new Size(1, 1);
            MouseDown += (_, e) =>
            {
                if (e.Button == MouseButtons.Left && !Held)
                {
                    Held = true;
                    Capture = true;
                    down();
                }
            };
            MouseMove += (_, _) =>
            {
                if (Held)
                {
                    move();
                }
            };
            MouseUp += (_, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    LetGo();
                }
            };
            MouseCaptureChanged += (_, _) =>
            {
                if (!Capture)
                {
                    LetGo();
                }
            };
        }

        void LetGo()
        {
            if (Held)
            {
                Held = false;
                Capture = false;
                up();
            }
        }

        protected override bool ShowWithoutActivation => true;

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x21)
            {
                m.Result = 3;
                return;
            }
            base.WndProc(ref m);
        }

        protected override CreateParams CreateParams
        {
            get
            {
                var p = base.CreateParams;
                p.ExStyle |= 0x08000000 | 0x00000080 | 0x00000008;
                return p;
            }
        }
    }

        void Guide2TickPlace()
    {
        var alt = (GetAsyncKeyState(0x12) & 0x8000) != 0;
        Guide2ClickPlace(guide2Tick, alt ? null : guide2Box);
        Guide2ClickPlace(guide2Undo, alt ? null : guide2UndoBox);
        for (var i = 0; i < guide2OptForms.Count; i++)
        {
            Guide2ClickPlace(guide2OptForms[i], alt || i >= guide2OptBoxes.Count ? null : guide2OptBoxes[i].Box);
        }
        for (var i = 0; i < warnXForms.Count; i++)
        {
            Guide2ClickPlace(warnXForms[i], alt || i >= warnXBoxes.Count ? null : warnXBoxes[i].Box, warnOverlay);
        }
    }

    void Guide2ClickPlace(Guide2TickForm? form, Rectangle? box, OverlayForm? over = null)
    {
        over ??= cardOverlay;
        if (form is null)
        {
            return;
        }
        if (box is { } b && over?.ShownAt is { } at && over.Visible)
        {
            var r = at.Ratio;
            var bounds = new Rectangle(at.At.X + (int)(b.X * r), at.At.Y + (int)(b.Y * r), Math.Max(8, (int)(b.Width * r)), Math.Max(8, (int)(b.Height * r)));
            if (form.Bounds != bounds)
            {
                form.Bounds = bounds;
            }
            if (!form.Visible)
            {
                form.Show();
            }
        }
        else if (form.Visible)
        {
            form.Hide();
        }
    }

        sealed class Guide2PanForm : Form
    {
        Point? last;
        Point downAt;
        int moved;

        public bool Held => last is not null;

        int pendDx, pendDy, pendWheel;
        Point wheelAt;
        readonly System.Windows.Forms.Timer flush = new() { Interval = 33 };

        public Guide2PanForm(Action<int, Point> wheel, Action<int, int> pan, Action<Point>? click = null, Action? reset = null)
        {
            flush.Tick += (_, _) =>
            {
                flush.Stop();
                if (pendWheel != 0)
                {
                    wheel(pendWheel, wheelAt);
                    pendWheel = 0;
                }
                if (pendDx != 0 || pendDy != 0)
                {
                    pan(pendDx, pendDy);
                    pendDx = pendDy = 0;
                }
            };
            void Soon()
            {
                if (!flush.Enabled)
                {
                    flush.Start();
                }
            }
            Disposed += (_, _) => flush.Dispose();

            var skipUp = false;
            DoubleClick += (_, _) => { skipUp = true; reset?.Invoke(); };
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            BackColor = Color.Black;
            Opacity = 0.02;
            Cursor = Cursors.Hand;
            MinimumSize = new Size(1, 1);
            MouseWheel += (_, e) =>
            {
                pendWheel += e.Delta > 0 ? 1 : -1;
                wheelAt = e.Location;
                Soon();
            };
            MouseDown += (_, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    last = Cursor.Position;
                    downAt = e.Location;
                    moved = 0;
                    Capture = true;
                }
            };
            MouseMove += (_, _) =>
            {
                if (last is { } was)
                {
                    var now = Cursor.Position;
                    if (now != was)
                    {

                        var from = PointToScreen(downAt);
                        moved = Math.Max(moved, Math.Max(Math.Abs(now.X - from.X), Math.Abs(now.Y - from.Y)));
                        if (moved < 10)
                        {
                            return;
                        }
                        last = now;
                        pendDx += now.X - was.X;
                        pendDy += now.Y - was.Y;
                        Soon();
                    }
                }
            };
            MouseUp += (_, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    var was = last is not null;
                    last = null;
                    Capture = false;
                    flush.Stop();
                    if (pendWheel != 0)
                    {
                        wheel(pendWheel, wheelAt);
                        pendWheel = 0;
                    }
                    if (pendDx != 0 || pendDy != 0)
                    {
                        pan(pendDx, pendDy);
                        pendDx = pendDy = 0;
                    }
                    if (skipUp)
                    {
                        skipUp = false;
                    }
                    else if (was && moved < 10)
                    {
                        click?.Invoke(downAt);
                    }
                }
            };
            MouseCaptureChanged += (_, _) =>
            {
                if (!Capture)
                {
                    last = null;
                }
            };
        }

        protected override bool ShowWithoutActivation => true;

        protected override CreateParams CreateParams
        {
            get
            {
                var p = base.CreateParams;
                p.ExStyle |= 0x08000000 | 0x00000080 | 0x00000008;
                return p;
            }
        }
    }

    sealed class Guide2TickForm : Form
    {
        public Guide2TickForm(Action clicked)
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            BackColor = Color.Black;
            Opacity = 0.02;
            Cursor = Cursors.Hand;
            MouseDown += (_, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    clicked();
                }
            };
        }

        protected override bool ShowWithoutActivation => true;

        protected override CreateParams CreateParams
        {
            get
            {
                var p = base.CreateParams;
                p.ExStyle |= 0x08000000 | 0x00000080 | 0x00000008;
                return p;
            }
        }
    }

    sealed record Guide2Key(int Vk, int Mods, string Name);

    readonly Dictionary<string, Guide2Key> guide2Keys = new()
    {

        ["done"] = new(0xC0, 0, "~"),
        ["undo"] = new(0xC0, 2, "Shift+~"),
        ["hide"] = new(0x71, 0, "F2"),
    };
    readonly Dictionary<string, bool> guide2Down = [];
    System.Windows.Forms.Timer? guide2Timer;
    bool guide2KeysOn;

    string Guide2KeyFile => Path.Combine(root, "guide2-keys.json");

    void Guide2KeysLoad()
    {
        try
        {
            if (File.Exists(Guide2KeyFile))
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(Guide2KeyFile));
                Guide2KeysFrom(doc.RootElement);
            }
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
        {
            log.Write("Guide keys: " + e.Message);
        }
    }

    void Guide2KeysFrom(JsonElement keys)
    {
        if (keys.ValueKind != JsonValueKind.Object)
        {
            return;
        }
        foreach (var which in guide2Keys.Keys.ToArray())
        {
            if (keys.TryGetProperty(which, out var k) && k.ValueKind == JsonValueKind.Object
                && k.TryGetProperty("vk", out var vk) && vk.ValueKind == JsonValueKind.Number)
            {
                var name = k.TryGetProperty("name", out var n) && n.ValueKind == JsonValueKind.String ? n.GetString() ?? "" : "";
                var mods = k.TryGetProperty("mods", out var m) && m.ValueKind == JsonValueKind.Number ? m.GetInt32() & 7 : 0;
                var code = Math.Clamp(vk.GetInt32(), 0, 254);

                if (mods == 3 && code == (which == "done" ? 0x44 : which == "undo" ? 0x5A : 0x48))
                {
                    continue;
                }
                guide2Keys[which] = new(code, mods, name.Length > 24 ? name[..24] : name);
            }
        }
    }

    void Guide2KeysTell() => Post(new { type = "g2keys", keys = guide2Keys.ToDictionary(k => k.Key, k => new { vk = k.Value.Vk, mods = k.Value.Mods, name = k.Value.Name }) });

        void Guide2KeysWatch(bool on)
    {

        on = false;
        guide2KeysOn = on;
        if (on && guide2Timer is null)
        {
            guide2Timer = new System.Windows.Forms.Timer { Interval = 40 };
            guide2Timer.Tick += (_, _) => Guide2KeyTick();
            guide2Timer.Start();
            FormClosed += (_, _) => guide2Timer?.Dispose();
        }
        else if (!on && guide2Timer is not null)
        {
            guide2Timer.Stop();
            guide2Timer.Dispose();
            guide2Timer = null;
            guide2Down.Clear();
        }
    }

    void Guide2KeyTick()
    {
        if (!guide2KeysOn)
        {
            return;
        }
        static bool Held(int vk) => (GetAsyncKeyState(vk) & 0x8000) != 0;
        var mods = (Held(0x11) ? 1 : 0) | (Held(0x10) ? 2 : 0) | (Held(0x12) ? 4 : 0);
        var front = false;
        var asked = false;
        foreach (var (which, key) in guide2Keys)
        {
            var down = key.Vk > 0 && Held(key.Vk) && mods == key.Mods;
            var was = guide2Down.TryGetValue(which, out var w) && w;
            guide2Down[which] = down;
            if (down && !was)
            {
                if (!asked)
                {
                    asked = true;
                    front = FateGame(out _);
                }
                if (front)
                {
                    Post(new { type = "g2key", which });
                }
            }
        }
    }

    string Guide2StateDir => Path.Combine(root, "guide2-state");

    static string Guide2StateName(JsonElement message)
    {
        var name = message.TryGetProperty("name", out var n) && n.ValueKind == JsonValueKind.String ? n.GetString() ?? "" : "";
        var safe = new string([.. name.Where(c => char.IsLetterOrDigit(c) || c is '_' or '-').Take(40)]);
        return safe.Length == 0 ? "_new" : safe;
    }

    void Guide2Save(JsonElement message)
    {
        if (!message.TryGetProperty("state", out var state) || state.ValueKind != JsonValueKind.Object)
        {
            return;
        }
        var text = state.GetRawText();
        if (text.Length > 400_000)
        {
            return;
        }
        try
        {
            Directory.CreateDirectory(Guide2StateDir);
            var path = Path.Combine(Guide2StateDir, Guide2StateName(message) + ".json");
            File.WriteAllText(path + ".tmp", text);
            File.Move(path + ".tmp", path, true);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            log.Write("Guide state: " + e.Message);
        }
    }

    void Guide2Load(JsonElement message)
    {
        var name = Guide2StateName(message);
        try
        {
            var path = Path.Combine(Guide2StateDir, name + ".json");
            if (File.Exists(path))
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(path));
                Post(new { type = "g2state", name, state = doc.RootElement.Clone() });
                return;
            }
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
        {
            log.Write("Guide state: " + e.Message);
        }
        Post(new { type = "g2state", name, state = (object?)null });
    }

    System.Windows.Forms.Timer? guideTimer;
    bool guideBusy;
    int guideN;
    string guideWhy = "", guideMark = "";

    string GuideMasterFile => Path.Combine(root, "guide-master.json");

    bool GuideTake(string text, string from)
    {
        var (n, guide, why) = FmGuideMaster.Read(text, FmUpdateTrust.Key);
        guideMark = FmGuideMaster.Mark(text);
        if (guide is null || n < guideN)
        {
            why = guide is null ? why : "number " + n + " is older than " + guideN;
            if (why != guideWhy)
            {
                log.Write("Master guide from " + from + ": not used, " + why);
                guideWhy = why;
            }
            return false;
        }
        guideN = n;
        log.Write("Master guide from " + from + ": number " + n + ", our signature");
        using var doc = JsonDocument.Parse(guide);
        PlayPeopleFrom(doc.RootElement);
        Post(new { type = "g3guide", n, guide = doc.RootElement.Clone() });
        return true;
    }

    async Task GuideAsk()
    {
        if (guideBusy || !fm.Poe2)
        {
            return;
        }
        guideBusy = true;
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, feed.Api + "fm/guide?have=" + guideMark);
            if (FmToken is { } token)
            {
                request.Headers.Add("x-fm-token", token);
            }
            if (fm.Joined)
            {
                request.Headers.Add("x-fm-install", InstallId());
            }
            using var answer = await FmHttp.SendAsync(request);
            if (answer.StatusCode != System.Net.HttpStatusCode.OK)
            {
                return;
            }
            var text = await answer.Content.ReadAsStringAsync();
            if (GuideTake(text, "the server"))
            {
                File.WriteAllText(GuideMasterFile + ".tmp", text);
                File.Move(GuideMasterFile + ".tmp", GuideMasterFile, true);
            }
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException or IOException or UnauthorizedAccessException)
        {

        }
        finally
        {
            guideBusy = false;
        }
    }

    void GuideStart()
    {
        try
        {
            if (File.Exists(GuideMasterFile) && new FileInfo(GuideMasterFile).Length <= FmGuideMaster.Most * 2)
            {
                GuideTake(File.ReadAllText(GuideMasterFile), "this PC");
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
        }
        _ = GuideAsk();
        if (guideTimer is null)
        {
            guideTimer = new System.Windows.Forms.Timer { Interval = 30 * 60 * 1000 };
            guideTimer.Tick += (_, _) => _ = GuideAsk();
            guideTimer.Start();
            FormClosed += (_, _) => guideTimer?.Dispose();
        }
    }

    bool Guide2Message(string type, JsonElement message)
    {
        switch (type)
        {
            case "g2stepaside":
                asideOn = !(message.TryGetProperty("on", out var asideWant) && asideWant.ValueKind == JsonValueKind.False);
                if (!asideOn)
                {
                    asideOpen.Clear();
                    asideHideCard = asideHidePlan = false;
                    asideHidden.Clear();
                }
                return true;
            case "g2keepup":

                {
                    var keep = !(message.TryGetProperty("on", out var ku) && ku.ValueKind == JsonValueKind.False);
                    if (keep != OverlayForm.KeepUp)
                    {
                        log.Write("Stay Up: " + (keep ? "on" : "off"));
                    }
                    OverlayForm.KeepUp = keep;
                }
                return true;
            case "g2alpha":

                var seeThrough = message.TryGetProperty("value", out var av) && av.ValueKind == JsonValueKind.Number ? Math.Clamp(av.GetDouble(), 0, 70) : 0;
                OverlayForm.Alpha = (byte)Math.Round(255 * (1 - (seeThrough / 100)));
                return true;
            case "g2planscale":

                {
                    var step = message.TryGetProperty("step", out var st) && st.ValueKind == JsonValueKind.Number && st.GetDouble() > 0 ? 1 : -1;
                    if (sideOverlay is { IsDisposed: false } plan)
                    {
                        plan.StepScale(step);
                    }
                    else
                    {

                        if (!settings.OverlayPlaces.TryGetValue("side", out var kept))
                        {
                            settings.OverlayPlaces["side"] = kept = new OverlayPlace { Stack = true };
                        }
                        kept.Scale = Math.Clamp((kept.Scale <= 0 ? 1 : kept.Scale) * (step > 0 ? 1.1 : 1 / 1.1), 0.5, 3);
                        if (kept.Stack && settings.OverlayPlaces.TryGetValue("card", out var keptCardSize))
                        {
                            keptCardSize.Scale = kept.Scale;
                        }
                        settings.Save(settingsFile);
                    }
                }
                return true;
            case "g2planreset":

                if (sideOverlay is { IsDisposed: false } shownPlan)
                {
                    shownPlan.ResetPlace();
                }
                else if (settings.OverlayPlaces.TryGetValue("side", out var keptPlace))
                {
                    keptPlace.Dx = keptPlace.Dy = 0;
                    keptPlace.Scale = 1;
                    keptPlace.Off = false;
                }

                if (cardOverlay is { IsDisposed: false } shownCard)
                {
                    shownCard.ResetScale();
                }
                else if (settings.OverlayPlaces.TryGetValue("card", out var keptCard))
                {
                    keptCard.Scale = 1;
                }
                StackReset();
                settings.Save(settingsFile);
                return true;
            case "g2tree":
                FmTreeFromPage(message);
                break;
            case "g2gone":
                FmOverlaysFromPage(message);
                break;
            case "g2log":

                if (message.TryGetProperty("text", out var g3Text) && g3Text.ValueKind == JsonValueKind.String && g3Text.GetString() is { } g3Line)
                {
                    log.Write(g3Line.Length > 400 ? g3Line[..400] : g3Line);
                }
                break;
            case "g2trace":

                if (message.TryGetProperty("line", out var traceLine) && traceLine.ValueKind == JsonValueKind.Object && traceLine.GetRawText().Length < 2000)
                {
                    PlayGuide(traceLine);
                }
                return true;
            case "fmgameview":
                var view = message.TryGetProperty("game", out var vg) && vg.GetString() == "poe1" ? "poe1" : "poe2";
                if (view != fmView)
                {
                    fmView = view;
                    log.Write("The window shows " + view);
                    PushState();
                    _ = FmCheckOnline();
                }
                return true;
            case "g2routeget":
                GuideStart();
                NewPlayerPost();
                return true;
            case "g3played":
                NewPlayed("the page: " + (message.TryGetProperty("why", out var pw) && pw.ValueKind == JsonValueKind.String ? pw.GetString() : ""));
                return true;
            case "g3arrow":
                ArrowFromPage(message);
                return true;
            case "g3bossover":
                BossOver(message.TryGetProperty("why", out var overWhy) ? overWhy.GetString() ?? "" : "");
                return true;
            case "g3desert":
                DesertFromPage(message.GetProperty("to").GetString() ?? "", message.TryGetProperty("waypoint", out var byWp) && byWp.ValueKind == System.Text.Json.JsonValueKind.True);
                return true;
            case "g2card":
                Guide2Card(message);
                return true;
            case "g2clock":
                Guide2Clock(message);
                return true;
            case "g2badge":
                Guide2Badge(message);
                return true;
            case "g2gems":
                GemOverlayPicture(message);
                return true;
            case "g3gemtags":
                GemTagsSet(message);
                gemMarksSig = "";
                return true;
            case "reportopen":
                ReportPressed(true);
                return true;
            case "g3facts":
                ReportFacts(message);
                return true;
            case "mapstart":
                MapStart(message);
                return true;
            case "g3look":
                questClick = message.TryGetProperty("click", out var lc) && lc.ValueKind == JsonValueKind.True;
                questAny = message.TryGetProperty("any", out var la) && la.ValueKind == JsonValueKind.True;
                return true;
            case "g3marks":
                GemMarksSwitch(message);
                return true;
            case "g2gemchip":
                GemChipPicture(message);
                return true;
            case "g2pluswant":
                plusWant = message.TryGetProperty("on", out var plusOn) && plusOn.ValueKind == System.Text.Json.JsonValueKind.True;
                return true;
            case "fmgemfactsget":
                GemFactsPost();
                SkillKeptTell();
                return true;
            case "fmchar2get":

                if (string.IsNullOrEmpty(char2Name) && Char2FromWholeLog(out var askName, out var askLevel, out var askClass) && askName.Length > 0)
                {
                    char2Name = askName;
                    NameMet(askName);
                    char2Level = askLevel;
                    char2Class = askClass;
                    char2Open = false;
                }
                log.Write($"Skills page: the page asked for the character: {(string.IsNullOrEmpty(char2Name) ? "none known" : $"{char2Name} ({char2Class}) level {char2Level}")}");
                Char2Post(false);
                return true;
            case "g3warn":
                Guide3Warn(message);
                return true;
            case "g3race":
                Guide3Race(message);
                return true;
            case "g2on":
                Guide2KeysWatch(message.TryGetProperty("on", out var on) && on.ValueKind == JsonValueKind.True);
                Guide2KeysTell();
                return true;
            case "g2keysget":
                Guide2KeysTell();
                return true;
            case "g2keysset":
                if (message.TryGetProperty("keys", out var keys))
                {
                    Guide2KeysFrom(keys);
                    try
                    {
                        File.WriteAllText(Guide2KeyFile, JsonSerializer.Serialize(guide2Keys.ToDictionary(k => k.Key, k => new { vk = k.Value.Vk, mods = k.Value.Mods, name = k.Value.Name })));
                    }
                    catch (Exception e) when (e is IOException or UnauthorizedAccessException)
                    {
                        log.Write("Guide keys: " + e.Message);
                    }
                }
                Guide2KeysTell();
                return true;
            case "g2save":
                Guide2Save(message);
                return true;
            case "g2load":
                Guide2Load(message);
                return true;
        }
        return false;
    }

    readonly Dictionary<(string Area, uint Seed), string> fm2Plans = [];
    readonly Queue<(string, uint)> fm2PlanOrder = new();

    string? Fm2PlanFor(string area, uint seed) => fm2Plans.TryGetValue((area, seed), out var plan) ? plan : null;

    void Fm2KeepPlan(string area, uint seed, string plan)
    {
        var key = (area, seed);
        if (!fm2Plans.ContainsKey(key))
        {
            fm2PlanOrder.Enqueue(key);
        }
        fm2Plans[key] = plan;
        while (fm2PlanOrder.Count > 40)
        {
            fm2Plans.Remove(fm2PlanOrder.Dequeue());
        }
    }
}
