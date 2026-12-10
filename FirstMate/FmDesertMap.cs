// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace LabMate;

sealed partial class MainForm
{
    System.Windows.Forms.Timer? desertTimer;
    string desertTo = "";
    bool desertWp;
    bool desertBusy, desertSeen, desertWasSeen;
    int desertTurn, desertSlid;
    string desertSaid = "";
    TreeRingForm? desertRing;

        void DesertFromPage(string to, bool waypoint)
    {
        desertTo = to;
        desertWp = waypoint;
        if (to != "" && desertSeen)
        {
            desertTurn++;
            desertSaid = "";
            LookAsk(LookKind.Desert, "the step moved on with the map up", 60, spare: true);
        }
        else
        {
            desertRing?.Hide();
        }
        if (desertTimer is null)
        {
            desertTimer = new System.Windows.Forms.Timer { Interval = 150 };
            desertTimer.Tick += (_, _) => DesertTick();
            FormClosed += (_, _) => { desertTimer.Dispose(); desertRing?.Dispose(); };
        }
        desertTimer.Enabled = to != "";
    }

    LookKind DesertPressed(bool click)
    {
        if (desertTo == "" || (desertWp && !click && !desertSeen && here2Area?.EndsWith("_town", StringComparison.Ordinal) != true))
        {
            return LookKind.None;
        }
        if (click && desertSeen && !desertWp && AsideGameRect(out var g))
        {
            var p = Cursor.Position;
            var on = FmDesertRead.Clicked(g, p, desertSlid);
            if (on != "")
            {
                BeginInvoke(() => Post(new { type = "g3wheel", clicked = on }));
            }
            log.Write($"Desert Map: clicked {(on == "" ? "no wheel" : on)}, slid {desertSlid}, at {(p.X - g.Left - (g.Width / 2)) * 536.0 / g.Height:0},{(p.Y - g.Top) * 536.0 / g.Height:0} from the top middle (536 high), the card goes to {desertTo}");
        }
        desertRing?.Hide();
        desertWasSeen = desertSeen;
        desertSeen = false;
        desertSaid = "";
        desertTurn++;

        return (click || desertWasSeen) && DesertCan(out _) ? LookKind.Desert : LookKind.None;
    }

    bool DesertCan(out Rectangle g)
    {
        g = Rectangle.Empty;
        return desertTo != "" && (desertWp || here2Area == "G2_town") && AsideGameFront() && !LoadingHides && !DeathScreenUp && screenPausedAt is null && AsideGameRect(out g) && g.Height >= 700;
    }

        List<Rectangle> DesertBoxes(Rectangle g)
    {
        List<Rectangle> b = [.. FmWaypointRead.Plate(g), .. FmDesertRead.Boxes(g), .. desertWp ? FmWaypointRead.Boxes(g) : []];
        if (!desertWp && FmDesertRead.MarkerBox(g, desertTo, -48) is { } top)
        {
            b.Add(Rectangle.Intersect(g, Rectangle.Union(top, FmDesertRead.MarkerBox(g, desertTo, 70) ?? top)));
        }
        return [.. b.Select(x => Rectangle.Intersect(g, x)).Where(x => x.Width > 3 && x.Height > 3)];
    }

    void DesertTick()
    {
        if (!DesertCan(out _))
        {
            desertRing?.Hide();
            desertSeen = false;
        }
    }

        void DesertLook()
    {
        if (desertBusy || !DesertCan(out var g))
        {
            return;
        }
        var wp = desertWp;
        Rectangle[] boxes = [.. FmWaypointRead.Plate(g), .. FmDesertRead.Boxes(g), .. wp ? FmWaypointRead.Boxes(g) : []];
        if (CaptureGuard.NoHide && CaptureGuard.Covered(boxes))
        {
            return;
        }
        desertBusy = true;
        var turn = desertTurn;

        var pics = boxes.Select(b => g.Contains(b) ? LookCut(b) : null).ToArray();
        var marks = Enumerable.Range(-48, 119).Select(s => FmDesertRead.MarkerBox(g, desertTo, s)).ToArray();
        var markAll = wp ? Rectangle.Empty : DesertBoxes(g)[^1];
        var markPic = wp || markAll.IsEmpty ? null : LookCut(markAll);
        _ = Task.Run(() =>
        {
            var open = false;
            var slid = 0;
            bool? deshar = null;
            var caravan = "";
            var dest = desertTo;
            var why = "";
            (Point P, double R)? spot = null;
            try
            {
                var blue = FmWaypointRead.Blue(pics[..2]);
                if (blue == wp)
                {
                    (open, slid, deshar, why) = FmDesertRead.Read(pics[2..5]);
                    if (open && !wp && slid is >= -48 and <= 70 && marks[slid + 48] is { } mb && markPic is not null && markAll.Contains(mb))
                    {
                        using var green = markPic.Clone(new Rectangle(mb.X - markAll.X, mb.Y - markAll.Y, mb.Width, mb.Height), PixelFormat.Format24bppRgb);
                        caravan = FmDesertRead.Marker(green) ? dest : "";
                    }
                    if (wp)
                    {
                        var one = FmWaypointRead.Read(pics[5..]);
                        why += ", " + one.Why;
                        var act = open ? 2 : one.Open ? 1 : 0;
                        slid = open ? slid : one.Slid;
                        open = act > 0;
                        spot = open ? FmWaypointRead.Circle(g, desertTo, act, slid, one.Buttons) : null;
                        why += $", Act {act}'s map";
                    }
                }
            }
            catch (Exception e) when (e is ExternalException or ArgumentException or InvalidOperationException or System.ComponentModel.Win32Exception or OutOfMemoryException)
            {
                why = e.GetType().Name;
            }
            finally
            {
                markPic?.Dispose();
                foreach (var b in pics)
                {
                    b?.Dispose();
                }
            }
            try
            {
                BeginInvoke(() =>
                {
                    desertBusy = false;
                    if (turn != desertTurn || desertTo == "" || !AsideGameFront())
                    {
                        return;
                    }
                    if (!open)
                    {
                        desertRing?.Hide();
                        desertSeen = false;
                        desertSaid = "";
                        return;
                    }
                    desertSeen = true;
                    desertSlid = slid;
                    if (!asideOpen.Contains("screen_map"))
                    {
                        asideSigned.Add("screen_map");
                        StepAsideApply("screen_map", 0.9, 0.7);
                    }
                    if (wp)
                    {
                        if (desertSaid == $"{desertTo} {slid} {spot?.P}")
                        {
                            return;
                        }
                        desertSaid = $"{desertTo} {slid} {spot?.P}";
                        log.Write($"Waypoint map: open ({why}), " + (spot is { } s ? $"circle for {desertTo} at {s.P.X - g.Left},{s.P.Y - g.Top} of {g.Width}x{g.Height}" : $"no circle, the place of {desertTo} is not known on it"));
                        if (spot is { } c)
                        {
                            desertRing ??= new TreeRingForm();
                            desertRing.ShowAt(c.P.X, c.P.Y, (int)Math.Round(c.R * g.Height));
                        }
                        else
                        {
                            desertRing?.Hide();
                        }
                        return;
                    }

                    var to = desertTo == "G2_2" && deshar == true ? "G2_8" : desertTo == "G2_8" && deshar == false ? "G2_2" : desertTo;
                    if (deshar == true)
                    {
                        Post(new { type = "g3wheel", there = "G2_8" });
                    }
                    if (caravan.Length > 0 && caravan == desertTo)
                    {
                        desertRing?.Hide();
                        if (desertSaid != "there " + caravan)
                        {
                            desertSaid = "there " + caravan;
                            log.Write($"Desert Map: open, the caravan's marker is at {caravan} already: no circle");
                            Post(new { type = "g3wheel", at = caravan });
                        }
                        return;
                    }
                    var at = FmDesertRead.At(g, to, slid);
                    var said = $"{to} {slid}";
                    if (said == desertSaid)
                    {
                        return;
                    }
                    desertSaid = said;
                    log.Write($"Desert Map: open ({why}), " + (at is { } a ? $"circle on {to} at {a.X - g.Left},{a.Y - g.Top} of {g.Width}x{g.Height}" : $"no circle, the place of {to} is not known yet"));
                    if (at is { } p)
                    {
                        desertRing ??= new TreeRingForm();
                        desertRing.ShowAt(p.X, p.Y, (int)Math.Round(0.04 * g.Height));
                    }
                });
            }
            catch (InvalidOperationException)
            {

            }
        });
    }
}
