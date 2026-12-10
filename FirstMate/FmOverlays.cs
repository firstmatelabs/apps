// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
namespace LabMate;

sealed partial class MainForm
{
    bool fmOvMaster;
    readonly HashSet<string> fmOvClosed = [];
    readonly Dictionary<OverlayForm, string> fmOvWhy = [];
    readonly HashSet<string> fmOvRuleWhys = [];
    string fmOvSaid = "", fmOvSeen = "";
    long fmOvSeenAt;
    System.Windows.Forms.Timer? fmOvTimer;

        IEnumerable<(string Key, string Name, OverlayForm? Form)> FmOverlayList() =>
    [
        ("card", "card", cardOverlay),
        ("plan", "plan", sideOverlay),
        ("clock", "timer", clockOverlay),
        ("race", "race bar", raceOverlay),
        ("warn", "warning bar", warnOverlay),
        ("badge", "badge", badgeOverlay),
    ];

    System.Windows.Forms.Timer? fmHoverTimer;
    bool fmHover;

        bool Guide2PanHeld() => guide2Grips.Values.Any(g => g.AreaForm is { Held: true });

    int fmHoverOffTicks;

    void FmHoverStart()
    {
        if (fmHoverTimer is not null)
        {
            return;
        }
        fmHoverTimer = new System.Windows.Forms.Timer { Interval = 200 };
        fmHoverTimer.Tick += (_, _) =>
        {
            var at = Cursor.Position;

            var over = FmOverlayList().Any(o => o.Form is { IsDisposed: false, Visible: true } f && f.DrawnRect.Contains(at))
                || FmOverlayList().Any(o => o.Form is { IsDisposed: false } f && f.Moving)
                || Guide2PanHeld();
            if (over == fmHover)
            {
                fmHoverOffTicks = 0;
                return;
            }

            if (!over && ++fmHoverOffTicks < 2)
            {
                return;
            }
            fmHoverOffTicks = 0;
            fmHover = over;
            Post(new { type = "g2hover", on = over });
        };
        fmHoverTimer.Start();
        FormClosed += (_, _) => fmHoverTimer?.Dispose();
    }

        string? FmOverlayWhyNot(OverlayForm form, IntPtr window)
    {
        if (!fmIn)
        {
            return "not signed in";
        }
        var game = FmWindowGame(window);
        if (game == "self")
        {
            return null;
        }
        if (game is null)
        {
            return "the game isn't in front";
        }
        if (game != zoneGame)
        {
            return "the other game is in front";
        }
        if (form == gemOverlay && GemWindow().Length > 0)
        {
            GemTooltipSpot();
        }
        return FmOverlayRules.WhyNot(FmOverlayRuleName(form), FmOverlayState(form));
    }

        string FmOverlayRuleName(OverlayForm form) =>
        form == cardOverlay ? "card" : form == sideOverlay ? "plan" : form == clockOverlay ? "timer" : form == raceOverlay ? "race bar"
        : form == warnOverlay ? "warning bar" : form == badgeOverlay ? "badge" : form == gemOverlay ? "Skills panel" : form == gemChipOverlay ? "gem chip"
        : form == gemTagOverlay ? "gem tag" : form == gemMarksOverlay ? "Skills marks" : "other";

        FmOverlayRules.State FmOverlayState(OverlayForm form)
    {
        var full = asideOn ? asideOpen.FirstOrDefault(a => AsideSide.TryGetValue(a, out var sd) && sd == "full") : null;
        return new FmOverlayRules.State
        {
            Select = zoneGame == "poe2" ? fmSelect2 : fmSelect1,
            Loading = LoadingHides,
            EscMenu = screenPausedAt is not null,
            EscOver = screenPausedAt is not null && AsideGameRect(out var gr) && FmScreenRead.EscMenuBox(gr).IntersectsWith(form.Visible || !asideAt.TryGetValue(form, out var was) ? form.Bounds : was),
            Death = DeathScreenUp,
            FullScreen = full is null ? null : FmAsideWhy(),
            Tree = full == "open_passive_skills_panel",
            SkillsSeen = GemWindow() == "skills",
            GemcuttingSeen = GemWindow() == "gemcutting",
            SideOver = StepAsideHides(form),
            SideWhy = FmAsideWhy(),
            Boss = BossHides(form),
            CardUp = Guide2BadgeHeld(form),
        };
    }

    string FmAsideWhy()
    {
        static string Nice(string a) => a switch
        {
            "open_inventory_panel" => "bag",
            "open_character_panel" => "character",
            "open_skill_panel" => "Skills",
            "open_passive_skills_panel" => "passive tree",
            "open_world_panel" => "world map",
            "open_atlas_passives_screen" => "atlas",
            "open_microtransaction_panel" or "screen_shop" => "shop",
            "screen_left_panel" => "left-hand",
            "open_options" => "Options",
            "open_social_panel" => "Social",
            _ => a.Replace("open_", "").Replace("_panel", ""),
        };
        var open = asideOpen.ToList();
        var sides = open.Select(a => AsideSide.TryGetValue(a, out var s) ? s : "").Distinct().ToList();
        var where = sides.Contains("full") ? "full screen" : string.Join(", ", sides);
        return open.Count == 0 ? "a game panel" : string.Join(", ", open.Select(Nice)) + " panel, " + where;
    }

    void StartOverlayManager()
    {
        OverlayForm.HiddenWhy = (form, why) =>
        {

            if (!why.StartsWith("stepped aside", StringComparison.Ordinal) || !fmOvWhy.ContainsKey(form))
            {
                fmOvWhy[form] = why.StartsWith("no game window", StringComparison.Ordinal) ? "the game isn't running" : why;
            }
        };
        fmOvTimer = new System.Windows.Forms.Timer { Interval = 250 };
        fmOvTimer.Tick += (_, _) => FmOverlaysSay();
        fmOvTimer.Start();
        FormClosed += (_, _) => fmOvTimer?.Dispose();
    }

        void FmOverlaysFromPage(System.Text.Json.JsonElement message)
    {
        fmOvMaster = message.TryGetProperty("hidden", out var h) && h.ValueKind == System.Text.Json.JsonValueKind.True;
        fmOvClosed.Clear();
        if (message.TryGetProperty("closed", out var c) && c.ValueKind == System.Text.Json.JsonValueKind.Array)
        {
            foreach (var x in c.EnumerateArray())
            {
                if (x.GetString() is { } k)
                {
                    fmOvClosed.Add(k);
                }
            }
        }
    }

        void FmOverlaysSay()
    {
        var groups = new List<(string State, List<string> Names)>();
        var hiddenWhys = new HashSet<string>();
        var shown = 0;

        foreach (var (key, name, form) in FmOverlayList().Concat([("gems", "Skills panel", gemOverlay), ("gemchip", "gem chip", gemChipOverlay), ("gemtag", "gem tag", gemTagOverlay), ("marks", "Skills marks", gemMarksOverlay)]))
        {
            if (form is not { IsDisposed: false })
            {
                continue;
            }
            string state;
            if (form.Visible)
            {
                state = "shown";
                shown++;
            }
            else if (fmOvMaster)
            {
                state = "hidden (Hide Overlays)";
            }
            else if (fmOvClosed.Contains(key))
            {
                state = "hidden (closed by its X)";
            }
            else if (FmOverlayWhyNot(form, AsideForeground()) is { } live)
            {
                state = "hidden (" + live + ")";
            }
            else if (fmOvWhy.TryGetValue(form, out var why) && why != "nothing to show" && !fmOvRuleWhys.Contains(why))
            {
                state = "hidden (" + why + ")";
            }
            else
            {
                state = "off";
            }
            if (state.StartsWith("hidden", StringComparison.Ordinal))
            {
                hiddenWhys.Add(state);
            }
            var g = groups.FindIndex(x => x.State == state);
            if (g < 0)
            {
                groups.Add((state, [name]));
            }
            else
            {
                groups[g].Names.Add(name);
            }
        }
        if (groups.Count == 0)
        {
            return;
        }
        if (arrowWant && arrowShown)
        {
            shown++;
            if (groups.FindIndex(x => x.State == "shown") is >= 0 and var on) { groups[on].Names.Add("arrow"); } else { groups.Add(("shown", ["arrow"])); }
        }
        var line = shown == 0 && hiddenWhys.Count == 1
            ? "Overlays: all hidden " + hiddenWhys.First()["hidden ".Length..]
            : "Overlays: " + string.Join("; ", groups.OrderBy(x => x.State == "off" ? 2 : x.State == "shown" ? 1 : 0).Select(x => string.Join(", ", x.Names) + " " + x.State));
        var now = Environment.TickCount64;
        if (line != fmOvSeen)
        {
            fmOvSeen = line;
            fmOvSeenAt = now;
            return;
        }
        if (line != fmOvSaid && now - fmOvSeenAt >= 400)
        {
            fmOvSaid = line;
            log.Write(line);
        }
    }
}
