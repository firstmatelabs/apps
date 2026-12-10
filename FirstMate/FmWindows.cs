// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Globalization;

namespace LabMate;

partial class MainForm
{
    readonly HashSet<string> asideSigned = [];
    readonly HashSet<string> asideGoneNow = [];

    List<(FmWindowSigns.Sign S, Bitmap Cut)> WindowCuts(Rectangle g)
    {
        List<(FmWindowSigns.Sign, Bitmap)> cuts = [];
        foreach (var s in FmWindowSigns.All)
        {
            var b = FmWindowSigns.Box(s, g);
            if (!(CaptureGuard.NoHide && CaptureGuard.Covered(b)) && LookCut(b) is { } cut)
            {
                cuts.Add((s, cut));
            }
        }
        return cuts;
    }

    static Dictionary<char, (double Best, bool All)> WindowScores(List<(FmWindowSigns.Sign S, Bitmap Cut)> cuts) =>
        FmWindowSigns.All.GroupBy(s => s.Win).ToDictionary(w => w.Key, w =>
        {
            var read = cuts.Where(c => c.S.Win == w.Key).Select(c => FmWindowSigns.Score(c.Cut, c.S)).ToList();
            return (read.Count > 0 ? read.Max() : double.NaN, read.Count == w.Count());
        });

        double WindowJoin(string panel, double shape, double closed, Dictionary<char, (double Best, bool All)> signs, string wins)
    {
        var seen = wins.Any(w => signs.TryGetValue(w, out var s) && s.Best >= FmWindowSigns.Open(w) && (w != 'R' || shape >= 0.6));
        var gone = wins.All(w => signs.TryGetValue(w, out var s) && s.All && s.Best < FmWindowSigns.Gone);
        if (seen)
        {
            asideSigned.Add(panel);
            if (!(shape >= 0.85))
            {
                log.Write($"Windows: {panel} open by its words, the older sign says {Num(shape)}");
            }
            return double.IsNaN(shape) ? 0.9 : Math.Max(shape, 0.9);
        }
        if (gone && shape < closed)
        {
            asideGoneNow.Add(panel);
        }
        else if (gone && shape >= 0.85 && asideSigned.Contains(panel))
        {
            log.Write($"Windows: {panel} gone by its words, the older sign still says {Num(shape)}: kept open");
        }
        return shape;
    }

        bool WindowSkills(double left, Dictionary<char, (double Best, bool All)> signs, string why, DateTime asked)
    {
        if (signs.Count == 0)
        {
            return false;
        }
        bool Seen(char w) => signs.TryGetValue(w, out var s) && s.Best >= FmWindowSigns.Open(w);
        var open = asideOpen.Contains("open_skill_panel");
        var other = "CTO".Where(Seen).Select(FmWindowSigns.Name).FirstOrDefault();
        if (Seen('S') && other is null)
        {
            if (open || asideOpen.Contains("open_passive_skills_panel"))
            {
                return true;
            }
            SkillsWinSeen(0, why, 1, "its words " + Num(signs['S'].Best));
            LookSame(LookKind.Scroll, "the Skills list", 20, () => SkillsWinCheck(why, asked));
            return true;
        }
        if (open && signs['S'] is { All: true, Best: < FmWindowSigns.Gone } && (other is not null || left < 0.7))
        {
            SkillsWinSeen(0, why + (other is null ? ", its words are gone" : ", " + other + " is there"), 0);
            return true;
        }
        return other is not null;
    }

        double WindowNow(char win, Rectangle g)
    {
        var best = double.NaN;
        foreach (var s in FmWindowSigns.All.Where(s => s.Win == win))
        {
            var b = FmWindowSigns.Box(s, g);
            if (CaptureGuard.NoHide && CaptureGuard.Covered(b))
            {
                continue;
            }
            using var cut = LookCut(b);
            if (cut is not null)
            {
                best = double.IsNaN(best) ? FmWindowSigns.Score(cut, s) : Math.Max(best, FmWindowSigns.Score(cut, s));
            }
        }
        return best;
    }

    static string Num(double v) => double.IsNaN(v) ? "not read" : v.ToString("0.00", CultureInfo.InvariantCulture);

        void WindowEsc((double Best, bool All) esc)
    {
        var up = esc.Best >= FmWindowSigns.Open('E');
        if (screenPausedAt is not null)
        {
            if (up)
            {
                screenPauseSign = true;
                screenUnpauseBy = null;
            }
            else if (screenPauseSign && esc is { All: true, Best: < FmWindowSigns.Gone })
            {
                var u = screenUnpauseBy ?? (DateTime.Now, "the menu gone from the screen");
                ScreenUnpaused(u.Item2, u.Item1);
            }
            return;
        }
        if (fmSelect2 || zoneGame != "poe2" || !up)
        {
            return;
        }
        screenPauseSign = true;
        screenPausedAt = screenEscPressAt > DateTime.Now.AddSeconds(-5) ? screenEscPressAt : DateTime.Now;
        log.Write($"Screen read: Esc menu open by its sign ({Num(esc.Best)}), the run clock stops");
        Post(new { type = "g3pause", on = true });
        FmTellSplits2(true);
    }

        void WindowTravel(bool was)
    {
        var open = asideOpen.Contains("screen_map");
        if (open && desertTo != "" && !desertSeen && DesertCan(out _))
        {
            LookSame(LookKind.Desert, "a travel map is up", 60, DesertLook);
        }
        else if (was && !open && desertSeen)
        {
            desertRing?.Hide();
            desertSeen = false;
            desertSaid = "";
        }
    }

        string LookMode() =>
        LoadingHides ? "loading" : fmSelect2 ? "character select" : DeathScreenUp ? "dead" : screenPausedAt is not null ? "paused"
        :
        asideOpen.Contains("screen_map") ? "travel map" : screenRewardUp ? "choosing a reward" : asideOpen.Contains("screen_gemcutting") ? "Gemcutting" : asideOpen.Contains("open_skill_panel") ? "Skills"
        : asideOpen.Contains("open_passive_skills_panel") ? "tree" : asideOpen.Contains("screen_shop") ? "shop" : asideOpen.Count > 0 ? "window" : bossFight ? "boss fight" : here2Area?.StartsWith("Sanctum_", StringComparison.Ordinal) == true ? "Trial" : BossBarTown(here2Area) ? "town" : "walking";

        void WindowSay(string why, Dictionary<char, (double Best, bool All)> signs)
    {
        var saw = string.Join(", ", signs.Where(s => s.Value.Best >= FmWindowSigns.Gone).Select(s => FmWindowSigns.Name(s.Key) + " " + Num(s.Value.Best)));
        var open = string.Join(", ", asideOpen.OrderBy(x => x));
        log.Write($"Press: {why} | {LookMode()} | saw {(saw.Length > 0 ? saw : "no window")} | {(open.Length > 0 ? "open: " + open : "clear")}");
    }
}
