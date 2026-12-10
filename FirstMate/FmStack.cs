// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
namespace LabMate;

sealed partial class MainForm
{
    const int SnapReach = 40;
    const double StackMargin = 14;
    bool planNear;
    string? stackLowAt;
    Point? cardHome;
    Rectangle stackCardAt;
    double stackScale;

        double CardTop => zoneGame != "poe2" ? 0.085 : Math.Max((here2Area ?? "").StartsWith("Sanctum_", StringComparison.Ordinal) ? 0.150 : 0.085, buffRows >= 3 ? 0.249 : buffRows == 2 && !(here2Area ?? "").StartsWith("Sanctum_", StringComparison.Ordinal) ? 0.167 : 0);

        void StackCard(OverlayForm card)
    {

        card.AnchorAt = (f, game, size) =>
        {
            Point? at = f.Kept.Corner ? new Point(game.Left - f.EdgeMargin, game.Top + (int)Math.Round(CardTop * game.Height) - f.EdgeMargin) : null;
            if (!bossFight)
            {
                cardHome = at ?? (f.DrawnRect is { Width: > 0 } d ? d.Location : cardHome);
                return at;
            }

            if ((at ?? cardHome) is not { } home)
            {
                return null;
            }

            var y = Math.Max(game.Top + (int)(Math.Max(CardTop, zoneGame == "poe2" ? 0.167 : 0) * game.Height) - f.EdgeMargin, Math.Min(home.Y, game.Top + (int)(0.75 * game.Height) - size.Height));
            return y == home.Y ? at : new Point(home.X, y);
        };
        card.DragStarted = f =>
        {
            if (f.Kept.Corner)
            {
                f.Unanchor();
                f.Kept.Corner = false;
            }
        };
        card.DragMoved = _ => sideOverlay?.PlaceNow();
        FmResizeAsOne(card);
        card.DragEnded = f =>
        {
            log.Write("Overlay: card moved" + (sideOverlay is { IsDisposed: false } p && p.Kept.Stack ? ", the zone plan with it" : ""));
        };
    }

        void FmSnapCorners(OverlayForm f, double m)
    {
        f.ShadowMargin = m;
        f.SnapCorners = true;
        OverlayForm.Log ??= (o, text) => log.Write("Overlay: " + FmOverlayName(o) + " " + text);
        f.SnapPeers = _ => new[] { clockOverlay, raceOverlay, warnOverlay, badgeOverlay }.Where(x => x is not null).Select(x => x!);
        f.PeerSnapped = (o, other) => log.Write("Overlay: " + FmOverlayName(o) + " lined up with the " + FmOverlayName(other));
        f.Snapped = (o, corner) =>
        {
            var which = FmOverlayName(o);
            if (o == cardOverlay && corner == "top left corner")
            {
                o.Kept.Corner = true;
            }
            log.Write("Overlay: " + which + " snapped to the game's " + corner);
            settings.Save(settingsFile);
        };
    }

    string FmOverlayName(OverlayForm o) => o == cardOverlay ? "card" : o == sideOverlay ? "zone plan" : o == clockOverlay ? "run clock" : o == badgeOverlay ? "badge" : o == raceOverlay ? "race bar" : o == warnOverlay ? "warning bar" : "overlay";

        Rectangle StackCardRect()
    {
        if (cardOverlay is { IsDisposed: false } card && card.DrawnRect is { Width: > 0 } c)
        {
            stackCardAt = c;
        }
        return cardOverlay is { IsDisposed: false } ? stackCardAt : Rectangle.Empty;
    }

        partial void SideMade(OverlayForm form, OverlayPlace place, bool fresh)
    {
        if (fresh)
        {
            place.Stack = true;
        }
        form.AnchorAt = (f, game, size) =>
        {
            if (!f.Kept.Stack || cardOverlay is not { IsDisposed: false } card || StackCardRect() is not { Width: > 0 } c)
            {
                return null;
            }

            var before = (f.Kept.Scale, card.Kept.Scale);
            if (Math.Abs(f.Kept.Scale - stackScale) > 0.0001 && Math.Abs(card.Kept.Scale - stackScale) <= 0.0001)
            {
                card.SetScale(f.Kept.Scale);
            }
            else
            {
                f.SetScale(card.Kept.Scale);
            }
            stackScale = card.Kept.Scale;
            if (before != (f.Kept.Scale, card.Kept.Scale))
            {
                settings.Save(settingsFile);
            }

            int cm = card.EdgeMargin, pm = f.EdgeMargin;

            if (zoneGame == "poe2" && f.Kept.Corner is false && card.Kept.Corner && c.Bottom - cm - 2 * pm + size.Height > game.Top + 0.75 * game.Height && stackLowAt != here2Area)
            {
                stackLowAt = here2Area;
                log.Write($"Overlay: the plan's foot is at {(c.Bottom - cm - 2.0 * pm + size.Height - game.Top) / game.Height:0.00} of the game's height, over the Life text (card {c.Height} high)");
            }
            return new Point(c.Right - cm + pm - size.Width, c.Bottom - cm - pm);
        };
        FmSnapCorners(form, 14);
        FmResizeAsOne(form);
        form.DragStarted = f =>
        {
            planNear = false;

            if (f.Kept.Stack)
            {
                f.Unanchor();
                f.Kept.Stack = false;
                log.Write("Overlay: zone plan pulled off the card");
            }
        };
        form.DragMoved = f =>
        {
            planNear = cardOverlay is { IsDisposed: false } card && card.DrawnRect is { Width: > 0 } c && f.DrawnRect is { Width: > 0 } p
                && Math.Abs(p.Right - c.Right) <= SnapReach && Math.Abs(p.Top - c.Bottom) <= SnapReach;
            if (cardOverlay is { IsDisposed: false } shownCard)
            {
                shownCard.SnapLine = planNear;
            }
        };
        form.DragEnded = f =>
        {
            if (planNear)
            {
                f.Kept.Stack = true;
                f.Kept.Off = false;
                log.Write("Overlay: zone plan docked back under the card");
            }
            else
            {
                log.Write("Overlay: zone plan moved on its own");
            }
            planNear = false;
            if (cardOverlay is { IsDisposed: false } shownCard)
            {
                shownCard.SnapLine = false;
            }
            settings.Save(settingsFile);
        };
    }

    Rectangle? FmXpLine(Rectangle g)
    {
        if (zoneGame != "poe2" || g.Height < 200)
        {
            return null;
        }
        var top = g.Bottom - (int)Math.Round(g.Height / 60.0);
        if (!FmHudCentred())
        {
            var inset = (int)(0.525 * g.Height);
            if (g.Width - (2 * inset) > (int)(0.548 * g.Height))
            {
                return new Rectangle(g.Left + inset, top, g.Width - (2 * inset), 1);
            }
        }
        return new Rectangle(g.Left + (g.Width / 2) - (int)(0.274 * g.Height), top, (int)(0.548 * g.Height), 1);
    }

        static string FmKeySection(string[] lines) =>
        lines.Any(l => l.Trim().Equals("user_input_mode=wasd", StringComparison.OrdinalIgnoreCase)) && lines.Any(l => l.Trim().Equals("[WASD_ACTION_KEYS]", StringComparison.OrdinalIgnoreCase))
            ? "[WASD_ACTION_KEYS]" : "[ACTION_KEYS]";

    static string[] FmReadShared(string file)
    {
        using var fs = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        using var rd = new StreamReader(fs);
        return rd.ReadToEnd().Split('\n');
    }

    bool hudCentred = true;
    DateTime hudFileAt, hudChecked;

    bool FmHudCentred()
    {
        if (DateTime.UtcNow - hudChecked < TimeSpan.FromSeconds(5))
        {
            return hudCentred;
        }
        hudChecked = DateTime.UtcNow;
        try
        {
            var file = AsideConfigFile;
            if (File.Exists(file) && File.GetLastWriteTimeUtc(file) != hudFileAt)
            {
                hudFileAt = File.GetLastWriteTimeUtc(file);
                var was = hudCentred;
                foreach (var raw in FmReadShared(file))
                {
                    var line = raw.Trim();
                    if (line.StartsWith("centre_widescreen_hud=", StringComparison.OrdinalIgnoreCase))
                    {
                        hudCentred = !line.EndsWith("=false", StringComparison.OrdinalIgnoreCase);
                        break;
                    }
                }
                if (was != hudCentred || hudFileAt != default)
                {
                    log.Write("Overlay: the game's Centred HUD is " + (hudCentred ? "on: bars snap to the middle experience bar" : "off: bars snap along the full-width experience bar"));
                }
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
        }
        return hudCentred;
    }

    void FmBottomBar(OverlayForm f) => f.SnapLineAt = FmXpLine;

    Rectangle barClockAt;
    OverlayForm? barDockedClock;
    bool raceNear;

    bool FmBarsBeside(Rectangle clock, Rectangle race, OverlayForm c, OverlayForm r) =>
        Math.Abs((race.Left + r.EdgeMargin) - (clock.Right - c.EdgeMargin)) <= SnapReach && Math.Abs(race.Top - clock.Top) <= SnapReach;

        void FmBarsLow(OverlayForm clock)
    {
        if (clock.AnchorAt is not null)
        {
            return;
        }
        var lowSaid = "";
        clock.AnchorAt = (f, game, size) =>
        {
            if (!f.Kept.Low)
            {
                return null;
            }
            var m = f.EdgeMargin;
            var w = size.Width - (2 * m);
            if (raceOverlay is { IsDisposed: false } race && race.Kept.Stack && race.DrawnRect is { Width: > 0 } rr)
            {
                w += rr.Width - (2 * race.EdgeMargin) - Math.Max(1, (int)Math.Round(race.ShownScale));
            }
            var line = FmXpLine(game);
            var bottom = line is { } ln ? ln.Top : game.Bottom;
            var said = $"{game.Width}x{game.Height} {(line is null ? "game's bottom edge" : FmHudCentred() ? "experience bar, Centred HUD" : "experience bar, HUD at the edges")}";
            if (said != lowSaid)
            {
                lowSaid = said;
                log.Write("Overlay: run clock and race bar centred at the bottom on the " + said);
            }
            return new Point(game.Left + (game.Width / 2) - (w / 2) - m, bottom - size.Height + m);
        };
        clock.DragStarted = c =>
        {
            if (c.Kept.Low)
            {
                c.Unanchor();
                c.Kept.Low = false;
                log.Write("Overlay: run clock moved off its first spot on the experience bar");
            }
        };
    }

        void FmWarnTop(OverlayForm warn)
    {
        var topSaid = "";
        warn.AnchorAt = (f, game, size) =>
        {
            if (!f.Kept.Top)
            {
                return null;
            }
            var m = f.EdgeMargin;
            var x = game.Left + (game.Width / 2) - (size.Width / 2);
            if (cardOverlay is { IsDisposed: false } card && card.DrawnRect is { Width: > 0 } cr && cr.Left > game.Left + (game.Width / 2))
            {
                var cardLeft = cr.Left + card.EdgeMargin;
                if (x + size.Width - m > cardLeft - 8)
                {
                    x = Math.Max(game.Left - m, cardLeft - 8 - size.Width + m);
                }
            }
            var said = $"{game.Width}x{game.Height}";
            if (said != topSaid)
            {
                topSaid = said;
                log.Write("Overlay: warning bar at the top of the game, centred (clear of the card) at " + said);
            }
            return new Point(x, game.Top - m);
        };
        warn.DragStarted = w =>
        {
            if (w.Kept.Top)
            {
                w.Unanchor();
                w.Kept.Top = false;
                log.Write("Overlay: warning bar moved off its first spot at the top");
            }
        };
    }

        void FmBadgeTop(OverlayForm badge)
    {
        var said = "";
        badge.AnchorAt = (f, game, size) =>
        {
            if (!f.Kept.Top)
            {
                return null;
            }
            var m = f.EdgeMargin;
            var x = game.Left + (game.Width / 2) - (size.Width / 2);
            var tree = asideOpen.Contains("open_passive_skills_panel");
            var panelTop = game.Top;
            var why = "top";
            if (tree)
            {
                panelTop = game.Top + (int)Math.Round(0.062 * game.Height);
                why = "under the passive tree's title";
            }
            else if (warnOverlay is { IsDisposed: false } w && w.DrawnRect is { Height: > 0 } wr)
            {
                panelTop = wr.Bottom - w.EdgeMargin + 4;
                why = "under the warning bar";
            }
            var now = $"{why} at {game.Width}x{game.Height}";
            if (now != said)
            {
                said = now;
                log.Write("Overlay: skill point chip centred at the " + now);
            }
            return new Point(x, panelTop - m);
        };
        badge.DragStarted = b =>
        {
            if (b.Kept.Top)
            {
                b.Unanchor();
                b.Kept.Top = false;
                log.Write("Overlay: skill point chip moved off its first spot at the top");
            }
        };
    }

    void FmBarDock()
    {
        if (clockOverlay is { IsDisposed: false } low)
        {
            FmBarsLow(low);
        }
        if (raceOverlay is not { IsDisposed: false } race)
        {
            return;
        }
        if (race.AnchorAt is null)
        {
            race.AnchorAt = (f, game, size) =>
            {
                if (!f.Kept.Stack)
                {
                    return null;
                }

                if (clockOverlay is { IsDisposed: false, Visible: true } ck && ck.DrawnRect is { Width: > 0 } c)
                {
                    barClockAt = c;
                    return new Point(c.Right - ck.EdgeMargin - f.EdgeMargin - Math.Max(1, (int)Math.Round(f.ShownScale)), c.Top);
                }

                var line = FmXpLine(game);
                var bottom = line is { } ln ? ln.Top : game.Bottom;
                return new Point(game.Left + (game.Width / 2) - (size.Width / 2), bottom - size.Height + f.EdgeMargin);
            };
            race.DragStarted = r =>
            {
                raceNear = false;
                if (r.Kept.Stack)
                {
                    r.Unanchor();
                    r.Kept.Stack = false;
                    log.Write("Overlay: race bar pulled off the run clock");
                }
            };
            race.DragMoved = r => raceNear = clockOverlay is { IsDisposed: false, Visible: true } ck && ck.DrawnRect is { Width: > 0 } c && r.DrawnRect is { Width: > 0 } p && FmBarsBeside(c, p, ck, r);
            race.DragEnded = r =>
            {
                if (raceNear)
                {
                    r.Kept.Stack = true;
                    r.Kept.Off = false;
                    log.Write("Overlay: race bar docked beside the run clock");
                    r.PlaceNow();
                }
                raceNear = false;
                settings.Save(settingsFile);
            };
        }
        if (clockOverlay is not { IsDisposed: false } clock || ReferenceEquals(barDockedClock, clock))
        {
            return;
        }
        barDockedClock = clock;
        clock.DragMoved = _ => race.PlaceNow();
        clock.DragEnded = c =>
        {
            if (!race.Kept.Stack && c.DrawnRect is { Width: > 0 } cr && race.DrawnRect is { Width: > 0 } rr
                && (FmBarsBeside(cr, rr, c, race) || (Math.Abs((cr.Left + c.EdgeMargin) - (rr.Right - race.EdgeMargin)) <= SnapReach && Math.Abs(rr.Top - cr.Top) <= SnapReach)))
            {
                race.Kept.Stack = true;
                race.Kept.Off = false;
                log.Write("Overlay: race bar docked beside the run clock");
                settings.Save(settingsFile);
            }
            race.PlaceNow();
        };
    }

        void StackReset()
    {
        if (settings.OverlayPlaces.TryGetValue("card", out var card))
        {
            card.Corner = true;
            card.Off = false;
        }
        if (settings.OverlayPlaces.TryGetValue("side", out var side))
        {
            side.Stack = true;
        }
        if (settings.OverlayPlaces.TryGetValue("warn", out var warnPlace))
        {
            warnPlace.Top = true;
            warnPlace.Off = false;
        }

        if (settings.OverlayPlaces.TryGetValue("clock", out var clockPlace))
        {
            clockPlace.Low = true;
            clockPlace.Off = false;
        }
        if (settings.OverlayPlaces.TryGetValue("race", out var racePlace))
        {
            racePlace.Stack = true;
            racePlace.Off = false;
        }
    }

        bool FmDocked() => sideOverlay is { IsDisposed: false } p && p.Kept.Stack && cardOverlay is { IsDisposed: false } c
        && c.PanelRect.Width > 0 && p.PanelRect.Width > 0;

    void FmResizeAsOne(OverlayForm f)
    {
        f.ResizeUnit = o => FmDocked() ? Rectangle.Union(cardOverlay!.PanelRect, sideOverlay!.PanelRect) : o.PanelRect;
        f.ResizeLead = o => FmDocked() ? cardOverlay! : o;
        f.ResizeScaled = o =>
        {
            if (!FmDocked())
            {
                return;
            }
            var other = o == cardOverlay ? sideOverlay! : cardOverlay!;
            other.SetScale(o.Kept.Scale);
            stackScale = o.Kept.Scale;
        };
        f.ResizePlaceAll = o =>
        {
            if (FmDocked())
            {
                cardOverlay!.PlaceNow();
                sideOverlay!.PlaceNow();
            }
            else
            {
                o.PlaceNow();
            }
        };
        f.ResizeWith = o => FmDocked() ? (o == cardOverlay ? ", the zone plan with it" : ", the card with it") + " at one width" : "";
    }

        void FmGripSides()
    {
        foreach (var (which, o) in new[] { ("card", cardOverlay), ("plan", sideOverlay) })
        {
            if (o is not { IsDisposed: false } || o.Resizing || o.PanelRect.Width <= 0)
            {
                continue;
            }
            var u = FmDocked() ? Rectangle.Union(cardOverlay!.PanelRect, sideOverlay!.PanelRect) : o.PanelRect;
            var g = o.GameRect;
            if (g.Width < 50)
            {
                continue;
            }
            var left = Math.Abs(u.Right - g.Right) <= 12;
            if (left != o.GripLeft || !fmGripTold.Contains(which))
            {
                o.GripLeft = left;
                o.GripTop = false;
                fmGripTold.Add(which);
                Post(new { type = "g2gripat", which, left, top = false });
                log.Write("Overlay: " + FmOverlayName(o) + " resize grip on its bottom " + (left ? "left" : "right") + " corner" + (left ? " (snapped to the right edge)" : ""));
            }
        }
    }

    readonly HashSet<string> fmGripTold = new();
}
