// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Text.Json;

namespace LabMate;

sealed partial class MainForm
{
    OverlayForm? gemOverlay;
    readonly List<(string Id, Rectangle Box)> gemBtnBoxes = new();
    readonly List<Guide2TickForm> gemBtnForms = new();
    readonly List<(string Id, Rectangle Box)> gemTipBoxes = new();
    System.Windows.Forms.Timer? gemTipTimer;
    string gemTipAt = "";
    string gemWindowWas = "";

        string GemWindow() => asideOpen.Contains("screen_gemcutting") ? "gemcutting" : asideOpen.Contains("open_skill_panel") ? "skills" : "";

        void GemOverlayPanels(Rectangle game)
    {
        SkillScrollWatch();
        var w = GemWindow();
        if (w == gemWindowWas)
        {
            return;
        }
        log.Write("Skills overlay: " + (w.Length > 0 ? "open for the " + (w == "skills" ? "Skills window" : "Gemcutting window") : "closed (" + (gemWindowWas == "skills" ? "Skills window" : "Gemcutting window") + " gone)") + $" at {game.Width}x{game.Height}");

        if (gemOverlay is { } go && !go.Kept.Top)
        {
            go.Kept.Top = true;
            go.Kept.Dx = 0;
            go.Kept.Dy = 0;
            go.Kept.Off = false;
            settings.Save(settingsFile);
            log.Write("Skills overlay: back to its own spot (" + (w.Length > 0 ? w : "closed") + "): a drag holds only while its window is open");
        }
        gemWindowWas = w;
        if (w.Length == 0 && gemOverlay is not null)
        {

            gemOverlay.SetGap(null);
            gemOverlay.SetPicture(null, settings.OverlayLeft, true);
            gemLastPng = null;
        }
        Post(new { type = "g2gemwin", window = w });
        if (w == "gemcutting")
        {
            Post(new { type = "g3gemcut", names = Array.Empty<string>(), ys = Array.Empty<int>(), room = GemCutRoom(game) });
            LookSame(LookKind.GemList, "Gemcutting open", 150, GemCutListLook);
        }
    }

    void GemOverlayPicture(JsonElement message)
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
        if (png is null && gemOverlay is null)
        {
            return;
        }
        if (gemOverlay is null)
        {
            if (!settings.OverlayPlaces.TryGetValue("gems", out var place))
            {

                settings.OverlayPlaces["gems"] = place = new OverlayPlace { Top = true };
            }
            gemOverlay = new OverlayForm(place, () => settings.Save(settingsFile)) { KeepInside = true };
            GemOverlayAnchor(gemOverlay);
            gemOverlay.DragStarted = g =>
            {
                if (g.Kept.Top)
                {
                    g.Unanchor();
                    g.Kept.Top = false;
                    log.Write("Skills overlay: moved off its first spot beside the window");
                }
            };
            FormClosed += (_, _) => gemOverlay?.Dispose();
        }

        var rows = message.TryGetProperty("rows", out var rw) && rw.ValueKind == JsonValueKind.True;
        var card = message.TryGetProperty("card", out var cd) && cd.ValueKind == JsonValueKind.True;
        if (png is not null && card != gemCard)
        {
            gemCard = card;
            log.Write("Skills overlay: " + (card ? "the instruction card, bottom centre" : "the side panel"));
        }
        gemPanelW = message.TryGetProperty("panelW", out var pw) && pw.ValueKind == JsonValueKind.Number ? pw.GetInt32() : 0;
        if (png is not null && rows != gemRows)
        {
            gemRows = rows;
            log.Write("Skills overlay: " + (rows ? "9-row panel, sized by the open window" : "the old board"));
        }
        if (rows && gemOverlay.Kept.Scale != 1)
        {
            log.Write($"Skills overlay: its Alt size {gemOverlay.Kept.Scale:0.00} set aside while beside the game's window");
            gemOverlay.Kept.Scale = 1;
        }
        if (png is not null && !uiTipTold)
        {
            uiTipTold = true;
            UiTipTell();
        }
        gemLastPng = png;
        gemLastScale = scale > 0 ? scale : 1;
        gemShrink = GemShrinkFor(ScreenGameRect());
        gemOverlay.SetPicture(png, settings.OverlayLeft, true, gemLastScale / gemShrink);
        Guide2GripSet("gems", message, png is not null);
        GemBoxes(message, "btns", gemBtnBoxes, png is not null);
        GemBoxes(message, "tips", gemTipBoxes, png is not null);
        while (gemBtnForms.Count < gemBtnBoxes.Count)
        {
            var at = gemBtnForms.Count;
            gemBtnForms.Add(new Guide2TickForm(() =>
            {
                if (at < gemBtnBoxes.Count)
                {
                    var id = gemBtnBoxes[at].Id;
                    if (id.StartsWith("copy:", StringComparison.Ordinal))
                    {

                        var parts = id.Split(':', 3);
                        var name = parts.Length == 3 ? parts[2].Split('@')[0] : "";
                        try
                        {
                            if (name.Length > 0)
                            {
                                Clipboard.SetText(name);
                                log.Write($"Skills overlay: copied {name} to the clipboard ({parts[1]})");
                            }
                        }
                        catch (System.Runtime.InteropServices.ExternalException ex)
                        {
                            log.Write($"Skills overlay: couldn't copy {name}, the clipboard was busy ({ex.Message})");
                            return;
                        }
                    }
                    else
                    {
                        log.Write("Skills overlay: button " + id);
                    }
                    Post(new { type = "g2gembtn", id });
                }
            }));
        }
        if (gemTipTimer is null)
        {
            gemTipTimer = new System.Windows.Forms.Timer { Interval = 150 };
            gemTipTimer.Tick += (_, _) => GemTick();
            gemTipTimer.Start();
            FormClosed += (_, _) => { gemTipTimer?.Dispose(); foreach (var f in gemBtnForms) f.Dispose(); };
        }
        GemTick();
    }

    static void GemBoxes(JsonElement message, string key, List<(string Id, Rectangle Box)> into, bool shown)
    {
        into.Clear();
        if (!shown || !message.TryGetProperty(key, out var arr) || arr.ValueKind != JsonValueKind.Array)
        {
            return;
        }
        foreach (var o in arr.EnumerateArray().Take(100))
        {
            if (o.ValueKind == JsonValueKind.Object && o.TryGetProperty("id", out var id) && id.ValueKind == JsonValueKind.String
                && o.TryGetProperty("box", out var b) && b.ValueKind == JsonValueKind.Array && b.GetArrayLength() == 4)
            {
                var n = b.EnumerateArray().Select(x => x.ValueKind == JsonValueKind.Number ? x.GetInt32() : 0).ToArray();
                into.Add((id.GetString() ?? "", new Rectangle(n[0], n[1], n[2], n[3])));
            }
        }
    }

        void GemTick()
    {
        if (GemWindow() == "skills" && gemOverlay is not { Visible: true })
        {
            GemTooltipSpot();
        }
        GemMarksTick();
        for (var i = 0; i < gemBtnForms.Count; i++)
        {
            Guide2ClickPlace(gemBtnForms[i], i < gemBtnBoxes.Count ? gemBtnBoxes[i].Box : null, gemOverlay);
        }
        var over = "";
        if (gemOverlay is { Visible: true, ShownAt: { } at })
        {
            var m = Cursor.Position;
            foreach (var (id, b) in gemTipBoxes)
            {
                var r = new Rectangle(at.At.X + (int)(b.X * at.Ratio), at.At.Y + (int)(b.Y * at.Ratio), (int)(b.Width * at.Ratio), (int)(b.Height * at.Ratio));
                if (r.Contains(m))
                {
                    over = id;
                    break;
                }
            }
        }
        if (over != gemTipAt)
        {
            gemTipAt = over;
            Post(new { type = "g2gemtip", id = over });
        }
    }

    OverlayForm? gemChipOverlay;
    readonly OverlayPlace gemChipPlace = new();

    void GemChipPicture(JsonElement message)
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
        if (png is null && gemChipOverlay is null)
        {
            return;
        }
        if (gemChipOverlay is null)
        {
            gemChipOverlay = new OverlayForm(gemChipPlace, () => { });
            var said = "";
            gemChipOverlay.AnchorAt = (f, game, size) =>
            {
                var x = game.Left + (game.Width / 2) - (size.Width / 2);
                var top = game.Top;
                var why = "top";
                if (badgeOverlay is { IsDisposed: false, Visible: true } b && b.DrawnRect is { Height: > 0 } br)
                {

                    var padB = br.Height * 12 / 70;
                    var padG = size.Height * 12 / 70;
                    top = br.Bottom - b.EdgeMargin - padB - padG + (br.Height * 6 / 70);
                    x = br.Left + (br.Width / 2) - (size.Width / 2);
                    why = "under the skill point chip, stacked";
                }
                else if (warnOverlay is { IsDisposed: false, Visible: true } w && w.DrawnRect is { Height: > 0 } wr)
                {
                    top = wr.Bottom - w.EdgeMargin + 4;
                    why = "under the warning bar";
                }
                var now = $"{why} at {game.Width}x{game.Height}";
                if (now != said)
                {
                    said = now;
                    log.Write("Overlay: new gem chip centred at the " + now);
                }
                return new Point(x - f.EdgeMargin, top - f.EdgeMargin);
            };
            FormClosed += (_, _) => gemChipOverlay?.Dispose();
        }

        gemChipPlace.Scale = settings.OverlayPlaces.TryGetValue("badge", out var bp) ? bp.Scale : 1;
        gemChipOverlay.SetPicture(png, settings.OverlayLeft, true, scale);
        Guide2GripSet("gemchip", message, png is not null);
    }

        void GemFactsPost()
    {
        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "gamedata", "poe2-gem-facts.json")));
            Post(new { type = "fmgemfacts", gems = doc.RootElement.GetProperty("gems").Clone() });
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException or KeyNotFoundException or InvalidOperationException)
        {
            log.Write("Skills overlay: no skill facts (" + e.Message + "): Spirit, attribute needs and descriptions are left out");
        }
    }

    byte[]? gemLastPng;
    double gemLastScale = 1, gemShrink = 1;
    bool gemRows, gemCard;
    int gemPanelW;

        static int GemRowsLeft(Rectangle game) => game.Left + (int)Math.Round(884.0 * game.Height / 1440);

        int GemSkillsLeft(Rectangle game, out string note)
    {
        var h = game.Height;
        var f = UiTipFactor;
        var skillReach = (SkillTipIconX + (SkillTipWidth * f)) * h;
        var supReach = (0.196 + (4 * 0.0737) + 0.025 + (0.62 * f)) * h;
        var reach = game.Left + (int)Math.Round(Math.Max(skillReach, supReach) + (0.006 * h));
        var pw = (int)Math.Round(gemPanelW * h / 1440.0 * gemShrink);
        var most = game.Right - pw - (int)(0.006 * h);

        var x = GemRowsLeft(game);
        note = $"Tooltip Size {uiTipScale:0.##}, skill tooltips to {Math.Round(skillReach)}, support tooltips to {Math.Round(supReach)} (reach {reach - game.Left}), panel at x {x - game.Left}, joined to the Skills window";
        _ = most;
        return x;
    }

    const double SkillTipIconX = 0.111, SkillTipWidth = (912.0 / 1440) - 0.111;

        static Rectangle GemCutFrame(Rectangle game)
    {
        var h = game.Height;
        var mid = game.Left + (game.Width / 2);
        return Rectangle.FromLTRB(mid - (int)(0.528 * h), game.Top + (int)Math.Round(129.0 * h / 1440), mid + (int)Math.Round(505.0 * h / 1440), game.Top + (int)Math.Round(1247.0 * h / 1440));
    }

    Rectangle? ScreenGameRect() => ScreenGame(out var g) ? g : null;

        bool GemRightOpen() => asideOpen.Any(p => AsideSide.TryGetValue(p, out var side) && side == "right");

        double GemShrinkFor(Rectangle? game)
    {
        var win = GemWindow();
        if (gemCard || game is not { } g || !(win == "gemcutting" || (win == "skills" && GemRightOpen())) || gemOverlay is null || gemLastPng is not { Length: > 24 } png)
        {
            return 1;
        }
        if (gemRows && win == "gemcutting")
        {

            return gemPanelW <= 0 ? 1 : Math.Clamp((double)GemCutRoom(g) / gemPanelW, 0.6, 1);
        }
        if (gemRows && win == "skills")
        {

            var room = g.Right - Math.Min(g.Width, (int)(g.Height * 0.62)) - GemRowsLeft(g) - (int)(0.005 * g.Height);
            var panelShown = gemPanelW * g.Height / 1440.0;
            return panelShown <= 0 ? 1 : Math.Clamp(room / panelShown, 0.6, 1);
        }
        var pngW = (png[16] << 24) | (png[17] << 16) | (png[18] << 8) | png[19];
        var shown = pngW / gemLastScale * gemOverlay.ShownScale;
        var panel = Math.Min(g.Width, (int)(g.Height * 0.62));

        var gap = win == "gemcutting" ? g.Width / 2 - (int)(0.55 * g.Height) - (int)(0.03 * g.Height) : g.Width - 2 * panel - (int)(0.02 * g.Height);
        return shown <= 0 ? 1 : Math.Clamp(gap / shown, 0.6, 1);
    }

        void GemOverlayRefit(Rectangle game)
    {
        if (gemOverlay is null || gemLastPng is null)
        {
            return;
        }
        var want = GemShrinkFor(game);
        if (Math.Abs(want - gemShrink) < 0.01)
        {
            return;
        }
        gemShrink = want;
        log.Write($"Skills overlay: {(want < 1 ? $"drawn at {Math.Round(want * 100)}% to fit {(GemWindow() == "gemcutting" ? "left of Gemcutting" : "between the Skills window and the Inventory")}" : "back to its full size")} at {game.Width}x{game.Height}");
        gemOverlay.SetPicture(gemLastPng, settings.OverlayLeft, true, gemLastScale / gemShrink);
    }

        void GemOverlayAnchor(OverlayForm f)
    {
        var said = "";
        bool? rightHeld = null, rightLast = null;
        var rightSince = DateTime.Now;
        f.AnchorAt = (form, game, size) =>
        {
            if (!form.Kept.Top)
            {
                return null;
            }
            var w = GemWindow();
            bool GemRightSteady()
            {

                var r = GemRightOpen();
                if (r != rightLast)
                {
                    rightSince = DateTime.Now;
                }
                rightLast = r;
                if (rightHeld is null)
                {
                    rightHeld = r;
                }
                else if (r != rightHeld && DateTime.Now - rightSince > TimeSpan.FromSeconds(1.5))
                {
                    log.Write("Skills overlay: Inventory " + (r ? "open" : "closed") + " for 1.5 s of agreeing checks: the spot moves");
                    rightHeld = r;
                }
                return rightHeld.Value;
            }
            var h = game.Height;
            var pad = (int)(0.02 * h);
            var y = game.Top + (int)(0.07 * h);
            int x;
            string where;
            if (gemCard && w.Length > 0)
            {

                var reach = game.Left + (int)Math.Round((0.49 + (0.424 * UiTipFactor) + 0.012) * h);
                x = game.Left + ((game.Width - size.Width) / 2);
                where = "bottom centre";
                if (w == "skills" && x < reach)
                {
                    x = reach;
                    where = "bottom, just past the gem tooltips' reach";
                }
                x = Math.Max(game.Left, Math.Min(x, game.Right - size.Width));
                y = game.Top + (int)Math.Round(0.958 * h) - size.Height + form.EdgeMargin;
                var nowC = $"{where} at {game.Width}x{game.Height}: {x - game.Left},{y - game.Top} {size.Width}x{size.Height}";
                if (nowC != said)
                {
                    said = nowC;
                    log.Write("Skills card: placed " + nowC);
                }
                return new Point(x - form.EdgeMargin, y - form.EdgeMargin);
            }
            if (w == "skills" && gemRows)
            {

                x = GemSkillsLeft(game, out var tipNote);
                y = game.Top;
                where = "beside the Skills window (" + tipNote + ")";
                var nowR = $"{where} at {game.Width}x{game.Height}: {x - game.Left},{y - game.Top} {size.Width}x{size.Height}";
                if (nowR != said)
                {
                    said = nowR;
                    log.Write("Skills overlay: placed " + nowR);
                }
                GemRoomTell(game, x);
                return new Point(x - form.EdgeMargin, y - form.EdgeMargin);
            }
            if (w == "gemcutting" && gemRows)
            {

                var fr = GemCutFrame(game);
                x = fr.Left - (int)Math.Round(gemPanelW * h / 1440.0 * gemShrink) - (int)(0.004 * h);

                y = game.Top;
                where = "left of Gemcutting's frame";
                var nowG = $"{where} at {game.Width}x{game.Height}: {x - game.Left},{y - game.Top} {size.Width}x{size.Height}, {Math.Round(gemShrink * 100)}%";
                if (nowG != said)
                {
                    said = nowG;
                    log.Write("Skills overlay: placed " + nowG);
                }
                GemRoomTell(game, x);
                return new Point(x - form.EdgeMargin, y - form.EdgeMargin);
            }
            if (w == "gemcutting")
            {

                x = game.Right - size.Width - pad;
                where = "right, Gemcutting open";
            }
            else if (GemRightSteady())
            {

                var panel = Math.Min(game.Width, (int)(h * 0.62));
                var invLeft = game.Right - panel;
                x = Math.Min(game.Left + (game.Width - size.Width) / 2, invLeft - size.Width);
                where = "middle, Skills and Inventory open";
            }
            else
            {
                x = game.Right - size.Width - pad;
                where = "right, Skills open";
            }
            x = Math.Max(game.Left, Math.Min(x, game.Right - size.Width));
            y = Math.Max(game.Top, Math.Min(y, game.Bottom - size.Height));
            var now = $"{where} at {game.Width}x{game.Height}: {x - game.Left},{y - game.Top} {size.Width}x{size.Height}";
            if (now != said)
            {
                said = now;
                log.Write("Skills overlay: placed at the " + now);
            }
            return new Point(x - form.EdgeMargin, y - form.EdgeMargin);
        };
    }

    int gemRoomSaid = -1;

        void GemRoomTell(Rectangle game, int x)
    {
        var room = (int)Math.Round((game.Right - x) * 1440.0 / game.Height / Math.Max(0.1, gemShrink));
        if (Math.Abs(room - gemRoomSaid) > 4)
        {
            gemRoomSaid = room;
            BeginInvoke(() => Post(new { type = "g3gemroomr", room }));
        }
    }

    bool gemTipWas, gemCoverTold;

        void GemCoverCheck(double gemX, int slot, int h)
    {
        if (gemCoverTold || uiTipScale <= UiTipLowest + 0.001 || gemOverlay is not { Visible: true } ov)
        {
            return;
        }
        var f = UiTipFactor;
        var right = slot >= 0 ? gemX + ((0.025 + (0.62 * f)) * h) : gemX + (SkillTipWidth * f * h);
        if (right <= ov.Left + (ov.EdgeMargin * 2))
        {
            return;
        }
        gemCoverTold = true;
        log.Write($"Skills overlay: a popup at Popup Size {uiTipScale:0.##} reaches x {Math.Round(right)}, over the panel from {ov.Left}: the warning shows");
        Post(new { type = "g3uicover" });
    }
    Point gemRestPt;
    DateTime gemRestAt, gemTipSeen, gemWheelAt;

        bool GemTooltipSpot()
    {
        var w = GemWindow();
        var on = false;
        double gemX = 0;
        var gh = 0;
        if (w.Length > 0 && AsideGameRect(out var g))
        {
            var h = g.Height;
            var p = Cursor.Position;
            bool Near(double x, double y, double r) => Math.Abs(p.X - x) <= r && Math.Abs(p.Y - y) <= r;
            if (w == "skills")
            {

                gh = h;
                gemHoverSlot = -1;
                foreach (var y in skillHoverRows)
                {
                    var slot = Enumerable.Range(0, 5).FirstOrDefault(i => Near(g.Left + (0.196 * h) + (i * 0.0737 * h), y, 0.028 * h), -1);
                    var at = Near(g.Left + (0.111 * h), y, 0.032 * h) ? g.Left + (0.111 * h)
                        : Near(g.Left + (0.113 * h), y - (0.052 * h), 0.02 * h) ? g.Left + (0.113 * h)
                        : slot >= 0 ? g.Left + (0.196 * h) + (slot * 0.0737 * h) : -1;
                    if (at >= 0)
                    {
                        on = true;
                        gemX = at;
                        gemHoverSlot = slot;
                        gemHoverY = y;
                        gemHoverName = skillHoverNamed.FirstOrDefault(r => Math.Abs(r.Y - y) <= 2).Name ?? "";
                        break;
                    }
                }
            }

        }

        var now = DateTime.UtcNow;
        var cur = Cursor.Position;
        if (Math.Abs(cur.X - gemRestPt.X) > 3 || Math.Abs(cur.Y - gemRestPt.Y) > 3)
        {
            gemRestPt = cur;
            gemRestAt = now;
        }
        if (on && !gemTipWas && ((now - gemRestAt).TotalMilliseconds < 250 || (now - gemWheelAt).TotalMilliseconds < 500))
        {
            on = false;
        }
        {

            GemTagAt(on && gh > 0 ? (gemX, gemHoverY, gemHoverSlot, gemHoverName, gh) : null);
            GemMarksFade(on, gemX, gemHoverY, gemHoverSlot, gh);
            if (on && gh > 0)
            {
                GemCoverCheck(gemX, gemHoverSlot, gh);
            }
            gemOverlay?.SetGap(null);
            if (on != gemTipWas)
            {
                gemTipWas = on;
            }
            if (on)
            {
                gemTipSeen = now;
            }
            return false;
        }
    }
}
