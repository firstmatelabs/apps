// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using LabMate;

namespace LabMate;

sealed partial class MainForm
{
    DateTime bossPressAt, bossShownAt, bossSeenAt, bossKilledAt;
    bool bossSeen;
    double bossHealth = 1, bossFirst = 1;
    int bossKillLooks;
    int bossLooks, bossNameTries, bossGone, bossTenth = -1;
    bool bossBackSaid;
    bool bossNaming;
    string bossArea = "", bossKilledArea = "", bossName = "";

    bool bossHide, bossWouldLogged;
    DateTime bossHideAt;
    System.Windows.Forms.Timer? bossTimer;
    readonly HashSet<int> bossKeys = [0x01, 0x02, 0x04, 0x20, 0x51, 0x57, 0x45, 0x52, 0x54, 0x46, 0x31, 0x32];
    DateTime bossKeysFileAt, bossKeysChecked;

    bool BossHides(OverlayForm form) => bossHide && asideOn && zoneGame == "poe2" && (ReferenceEquals(form, sideOverlay)
        || ReferenceEquals(form, warnOverlay) || ReferenceEquals(form, raceOverlay) || ReferenceEquals(form, badgeOverlay))
        || BossBadgeHeld && (ReferenceEquals(form, badgeOverlay) || ReferenceEquals(form, warnOverlay) || ReferenceEquals(form, gemChipOverlay))
        || BossPlanHeld && ReferenceEquals(form, sideOverlay);

    bool bossPlanWas;
    bool BossPlanHeld => bossFight && asideOn && zoneGame == "poe2" && (screenPausedAt is not null || (DateTime.UtcNow - bossSeenAt).TotalSeconds < 20);

    readonly List<string> bossRec = [];
    string bossRecArea = "";
    DateTime bossRecAt, bossRecEnd;
    int bossRecLast = -1;
    bool bossReName;

    void BossRecHealth(double hp, bool known)
    {
        var now = DateTime.UtcNow;
        if (bossRecArea != bossArea || (bossRec.Count == 0 && bossRecEnd == default) || (bossRecEnd != default && (now - bossRecEnd).TotalSeconds > 90))
        {
            bossRec.Clear();
            (bossRecArea, bossRecAt, bossRecLast) = (bossArea, now, -1);
        }
        else if (bossRecEnd != default)
        {
            bossRec.Add($"back {(now - bossRecEnd).TotalSeconds:0} s on");
            bossRecLast = -1;
        }
        else if ((now - bossSeenAt).TotalSeconds > 2.5)
        {
            bossRec.Add((bossGone > 0 ? "no bar " : "no look ") + $"{(now - bossSeenAt).TotalSeconds:0.0} s");
            bossRecLast = -1;
        }
        bossRecEnd = default;
        var pc = (int)Math.Round(hp * 100);
        if (bossRecLast < 0 || Math.Abs(pc - bossRecLast) >= 5 || (pc < 10 && pc != bossRecLast))
        {
            bossRec.Add($"{(now - bossRecAt).TotalSeconds:0}s {pc}%" + (known ? "" : "?"));
            bossRecLast = pc;
        }
    }

    void BossRecOver(string verdict)
    {
        bossRecEnd = DateTime.UtcNow;
        PlayBoss(verdict);
        var all = bossRec.Count > 70 ? bossRec.Take(10).Append("...").Concat(bossRec.TakeLast(60)) : bossRec;
        log.Write($"Boss fight record: {(bossName.Length > 0 ? ScreenWords(bossName) : "no name")} in {bossRecArea}: {verdict}. {string.Join(", ", all)}; last bar {Math.Round(bossHealth * 100)}%, {(bossRecEnd - bossSeenAt).TotalSeconds:0.0} s before the end, {bossLooks} looks with it");
    }

        void BossOver(string why)
    {
        if (!bossSeen || (DateTime.UtcNow - bossSeenAt).TotalSeconds < 1.5)
        {
            return;
        }
        bossSeen = false;
        BossRecOver("killed, by another proof (" + why + ")");
        BossFightSet(false, "the step is done: " + why);
    }

    DateTime bossBarLast;
    bool bossBadgeWas;
    bool BossBadgeHeld => zoneGame == "poe2" && (DateTime.UtcNow - bossBarLast).TotalSeconds < 15;

    bool bossFight;
    DateTime? restartHeldAt;

        partial void RestartHeld(ref bool held)
    {
        var now = DateTime.UtcNow;
        held = (bossFight && (now - bossSeenAt).TotalSeconds < 60) || (now - bossKilledAt).TotalSeconds < 5;
        if (!held)
        {
            if (restartHeldAt is { } from) { log.Write($"Update: the boss fight is over, {(now - from).TotalSeconds:0} s waited"); }
            restartHeldAt = null;
            return;
        }
        if (restartHeldAt is null)
        {
            restartHeldAt = now;
            log.Write("Update: a restart waits for the boss fight");
        }
        held = (now - restartHeldAt.Value).TotalMinutes < 15;
    }

    void BossFightSet(bool on, string why, bool again = false)
    {
        if (InvokeRequired)
        {
            BeginInvoke(() => BossFightSet(on, why, again));
            return;
        }
        if (bossFight == on && !again)
        {
            return;
        }
        if (bossFight != on)
        {
            log.Write("Boss fight: " + (on ? "on" : "over") + " (" + why + ")");
        }
        bossFight = on;
        Post(new { type = "g3bossfight", on, area = bossArea, name = bossName });
    }

    void BossBarStart()
    {
        bossTimer = new System.Windows.Forms.Timer { Interval = 300 };
        bossTimer.Tick += (_, _) => BossBarTick();
        bossTimer.Start();
        FormClosed += (_, _) => bossTimer?.Dispose();
    }

    void BossBarTick()
    {
        ScreenUnpauseTick();
        if (zoneGame != "poe2" || !asideOn)
        {
            BossHideSet(false, zoneGame != "poe2" ? "the other game" : "Step Aside off");
            return;
        }

        foreach (var (_, form) in AsideOverlays())
        {
            if (form.Visible && form.DrawnRect is { Width: > 0 } at)
            {
                asideAt[form] = at;
            }
        }
        if (bossBadgeWas != BossBadgeHeld)
        {
            bossBadgeWas = BossBadgeHeld;
            warnOverlay?.PlaceNow();
            badgeOverlay?.PlaceNow();
            gemChipOverlay?.PlaceNow();
        }
        if (bossPlanWas != BossPlanHeld)
        {
            bossPlanWas = BossPlanHeld;
            sideOverlay?.PlaceNow();
        }
        if (bossHide && (DateTime.UtcNow - bossPressAt).TotalSeconds >= 2)
        {
            BossHideSet(false, "no press for 2 s");
        }
    }

        bool BossBarOn() => zoneGame == "poe2" && asideOn && !fmSelect2 && !BossBarTown(here2Area);

        void BossBarKeysRead()
    {
        if (DateTime.UtcNow - bossKeysChecked < TimeSpan.FromSeconds(5))
        {
            return;
        }
        bossKeysChecked = DateTime.UtcNow;
        try
        {
            var file = AsideConfigFile;
            if (!File.Exists(file) || File.GetLastWriteTimeUtc(file) == bossKeysFileAt)
            {
                return;
            }
            bossKeysFileAt = File.GetLastWriteTimeUtc(file);
            HashSet<int> keys = [0x01, 0x02, 0x04];
            var inKeys = false;
            var lines = FmReadShared(file);
            var section = FmKeySection(lines);
            foreach (var raw in lines)
            {
                var line = raw.Trim();
                if (line.StartsWith('['))
                {
                    inKeys = line.Equals(section, StringComparison.OrdinalIgnoreCase);
                    continue;
                }
                var eq = line.IndexOf('=');
                if (!inKeys || eq <= 0)
                {
                    continue;
                }
                var name = line[..eq];
                if (!(name.StartsWith("use_bound_skill", StringComparison.Ordinal) || name.StartsWith("use_flask_in_slot", StringComparison.Ordinal)
                    || name.StartsWith("use_dodge_roll", StringComparison.Ordinal) || name.StartsWith("use_temporary_skill", StringComparison.Ordinal)))
                {
                    continue;
                }
                var parts = line[(eq + 1)..].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length > 0 && int.TryParse(parts[0], out var vk) && vk is > 0 and < 256)
                {
                    keys.Add(vk);
                }
            }
            if (keys.Count > 3)
            {
                bossKeys.Clear();
                bossKeys.UnionWith(keys);
                log.Write($"Boss bar: {keys.Count} fight keys from the game's settings");
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            log.Write("Boss bar: the game's keys could not be read (" + e.Message + ")");
        }
    }

    void BossHideSet(bool on, string why)
    {
        if (bossHide == on)
        {
            return;
        }
        bossHide = on;
        var secs = Math.Round((DateTime.UtcNow - bossHideAt).TotalSeconds);
        bossHideAt = DateTime.UtcNow;
        log.Write(on ? $"Boss bar: seen ({why}); overlays hidden" : $"Boss bar: gone ({why}) after {secs} s; overlays shown");
        cardOverlay?.PlaceNow();
        sideOverlay?.PlaceNow();
        badgeOverlay?.PlaceNow();
        warnOverlay?.PlaceNow();
        raceOverlay?.PlaceNow();
    }

    static bool BossBarTown(string? area) => area is null || area.EndsWith("_town", StringComparison.OrdinalIgnoreCase)
        || area.StartsWith("Hideout", StringComparison.OrdinalIgnoreCase);

        static bool BossBarLive(Rectangle g)
    {

        var aspect = g.Width / (double)g.Height;
        return aspect is > 1.5 and < 1.85 or > 2.3 and < 2.45;
    }

    DateTime bossDiedAt;
    string bossLastArea = "";
    DateTime bossLastAt;

        void BossBarZone(string to)
    {
        if (InvokeRequired)
        {
            BeginInvoke(() => BossBarZone(to));
            return;
        }
        BossHideSet(false, "a new zone");
        BossFightSet(false, "a new zone");
        if (bossSeen)
        {
            var died = bossDiedAt > bossShownAt;
            var again = bossFirst <= 0.35 && bossKilledArea == bossArea && (DateTime.UtcNow - bossKilledAt).TotalSeconds < 90;
            var killed = bossLive && FmBossRule.Left(bossHealth, bossLooks, bossGone, died, again, to == bossArea);
            log.Write($"Boss bar: left {bossArea} with the bar at {Math.Round(bossHealth * 100)}%, gone on {bossGone} looks: " + (killed ? "a kill" : died ? "he died, not a kill" : to == bossArea ? "a respawn, not a kill" : "not a kill"));
            BossRecOver(killed ? "killed (8% or less and the bar gone before he left)" : died ? "not a kill, he died" : to == bossArea ? "not a kill, a respawn" : $"not a kill, he left at {Math.Round(bossHealth * 100)}%");
            if (killed)
            {
                BossKill(bossArea);
            }
        }
        bossSeen = false;
    }

    bool bossLive;

    void BossKill(string area)
    {
        bossKilledAt = bossLastAt = DateTime.UtcNow;
        bossKillLooks = bossLooks;
        bossKilledArea = bossLastArea = area;
        if (bossLive)
        {
            Post(new { type = "g3bosskill", area, health = Math.Round(bossHealth, 2), name = bossName });
        }
    }

    bool BossMode => zoneGame == "poe2" && bossFight && bossSeen && asideOpen.Count == 0 && !fmSelect2 && !DeathScreenUp && !LoadingHides && screenPausedAt is null;

    DateTime bossCoverAt;
    bool BossCoverNow => (DateTime.UtcNow - bossCoverAt).TotalSeconds < 10;

        bool BossClick(string act)
    {
        if (!BossMode || BossCoverNow || (DateTime.UtcNow - bossSeenAt).TotalSeconds > 3 || screenRewardUp)
        {
            return false;
        }
        LookAsk(LookKind.Boss, act, 60);
        return true;
    }

        static bool BossCoverSign(FmWindowSigns.Sign s) => s.Name == "title" && (s.Win is 'R' or 'G' or 'E');

        string BossCovered(Rectangle g)
    {
        foreach (var s in FmWindowSigns.All.Where(BossCoverSign))
        {
            var b = FmWindowSigns.Box(s, g);
            if (CaptureGuard.NoHide && CaptureGuard.Covered(b))
            {
                continue;
            }
            using var cut = LookCut(b);
            if (cut is not null && FmWindowSigns.Score(cut, s) is var v and >= 0.65)
            {
                return FmWindowSigns.Name(s.Win) + " " + Num(v);
            }
        }
        return "";
    }

        void BossBarLook(string why)
    {
        if (zoneGame != "poe2" || fmSelect2 || BossBarTown(here2Area) || !AsideGameFront() || !AsideGameRect(out var g) || !AsideCheckSizeOk(g))
        {
            return;
        }
        bossLive = BossBarLive(g);
        var area = here2Area ?? "";
        if (area != bossArea)
        {
            bossArea = area;
            bossSeen = false;
            playBossFrom = default;
            BossFightSet(false, "a new zone");
        }
        var box = FmScreenRead.BossBarBox(g);
        var u = Math.Min(g.Width / 1920.0, g.Height / 1080.0);
        List<Rectangle> blank = [];
        if (CaptureGuard.NoHide)
        {
            blank = CaptureGuard.OverlaysOver(box).Select(k => new Rectangle(k.X - box.X, k.Y - box.Y, k.Width, k.Height)).ToList();
        }

        if (LookCut(box) is not { } grab)
        {
            return;
        }

        if (asideOpen.Any(a => AsideSide.TryGetValue(a, out var sd) && sd == "full") || asideOpen.Count >= 2 || DeathScreenUp || LoadingHides || screenPausedAt is not null)
        {
            if (bossSeen)
            {
                bossSeenAt = DateTime.UtcNow;
                bossGone = 0;
            }
            grab.Dispose();
            return;
        }

        var counted = bossKilledArea == area && (DateTime.UtcNow - bossKilledAt).TotalSeconds < 90;

        var look = FmScreenRead.BossLook(grab, u, blank, bossSeen || counted);
        var health = look.Health ?? (look.Up && bossSeen ? bossHealth : null);
        if (health is { } now10 && (int)(now10 * 10) != bossTenth)
        {
            bossTenth = (int)(now10 * 10);
            log.Write($"Boss bar: {Math.Round(now10 * 100)}%" + (look.Health is null ? " (last known, the bar's colour can't be read)" : ""));
        }
        if (health is { } hp)
        {

            if (bossSeen && bossDiedAt > bossShownAt && (DateTime.UtcNow - bossDiedAt).TotalSeconds > 6)
            {
                BossRecOver("not a kill, he died");
                bossSeen = false;
            }
            var carried = bossSeen;
            if (!bossSeen)
            {
                bossSeen = true;
                bossShownAt = DateTime.UtcNow;
                playBossFrom = playBossFrom == default ? bossShownAt : playBossFrom;
                bossFirst = hp;
                bossLooks = 0;
                bossBackSaid = false;
                bossName = "";
                bossReName = false;
                bossNameTries = 0;
                log.Write($"Boss bar: shown in {area} at {g.Width}x{g.Height}, health {Math.Round(hp * 100)}%" + (blank.Count > 0 ? ", an overlay blanked out of the look" : ""));
            }
            if (carried && bossGone >= 2 && hp > bossHealth + 0.3)
            {
                (bossReName, bossNameTries) = (true, 0);
            }
            BossRecHealth(hp, look.Health is not null);
            if (bossFight)
            {
                log.Write($"Press: {why} | boss fight | bar {Math.Round(hp * 100)}%" + (look.Health is null ? ", colour not read" : ""));
            }
            bossHealth = hp;
            bossCoverAt = default;
            bossSeenAt = DateTime.UtcNow;
            bossBarLast = DateTime.UtcNow;
            if (asideOn && BossBarLive(g))
            {
                BossHideSet(true, $"{area}, {Math.Round(hp * 100)}%");
            }
            else if (asideOn && !bossWouldLogged)
            {
                bossWouldLogged = true;
                log.Write($"Boss bar: would hide the overlays (log only at {g.Width}x{g.Height} until a real picture at this size passes)");
            }
            bossLooks++;
            bossGone = 0;
            if (bossLive && bossDiedAt <= bossShownAt)
            {
                if (bossLooks >= 2)
                {
                    BossFightSet(true, $"the bar in {area}, {Math.Round(hp * 100)}%");
                }
                else
                {
                    LookAsk(LookKind.Boss, "a new boss bar", 300);
                }
            }

            if (counted && !bossBackSaid && bossLooks >= 2 && bossFirst <= 0.4)
            {

                bossBackSaid = true;
                bossKilledArea = "";
                bossLooks += bossKillLooks;
                log.Write($"Boss bar: up again in {area} at {Math.Round(hp * 100)}%, so that was no kill");
                Post(new { type = "g3bossback", area });
            }

            if (bossLastArea == area && bossFirst > 0.4 && bossLooks >= 2 && bossName.Length > 0 && (DateTime.UtcNow - bossLastAt).TotalMinutes < 15)
            {
                bossLastArea = "";
                Post(new { type = "g3bossback", area, name = bossName, re = true });
            }

            if ((bossName.Length == 0 || bossReName) && !bossNaming && bossNameTries < 3 && blank.Count == 0 && FmScreenRead.Engine is not null)
            {
                bossNaming = true;
                bossNameTries++;
                var shot = grab;
                grab = null!;
                var at = bossShownAt;
                _ = Task.Run(async () =>
                {
                    var name = "";
                    try
                    {
                        name = await FmScreenRead.BossName(shot, u);
                    }
                    catch (Exception)
                    {

                    }
                    finally
                    {
                        shot.Dispose();
                    }
                    try
                    {
                        BeginInvoke(() =>
                        {
                            bossNaming = false;
                            if (at == bossShownAt && name.Length >= 4 && name.Count(char.IsLower) * 3 < name.Length)
                            {
                                bossName = name;
                                bossReName = false;
                                log.Write("Boss bar: the name reads \"" + ScreenWords(name) + "\"");
                                if (bossFight)
                                {
                                    BossFightSet(true, "the name", true);
                                }
                            }
                        });
                    }
                    catch (InvalidOperationException)
                    {

                    }
                });
            }
            grab?.Dispose();
            return;
        }
        grab.Dispose();
        if (BossMode && BossCovered(g) is { Length: > 0 } over)
        {
            log.Write($"Press: {why} | boss fight | no bar, {over} lies over it | not counted");
            bossSeenAt = bossCoverAt = DateTime.UtcNow;
            bossGone = 0;
            LookAsk(LookKind.Panels, "a window over the boss bar", 250, spare: true);
            return;
        }
        if (bossHide)
        {
            BossHideSet(false, "a press with no bar");
        }

        if (!bossSeen)
        {
            return;
        }
        bossGone++;
        if (bossFight)
        {
            log.Write($"Press: {why} | boss fight | no bar, look {bossGone}, last {Math.Round(bossHealth * 100)}% | " + (FmBossRule.Low(bossHealth, bossLooks) ? "dead if it stays gone" : "waits for it"));
        }
        var low = FmBossRule.Low(bossHealth, bossLooks);
        if (bossGone < 3)
        {
            if (low)
            {
                LookAsk(LookKind.Boss, "the boss bar is gone", 400);
            }
            return;
        }
        var gone = (DateTime.UtcNow - bossSeenAt).TotalSeconds;
        var died = bossDiedAt > bossShownAt;

        var again = bossFirst <= 0.35 && bossKilledArea == area && (DateTime.UtcNow - bossKilledAt).TotalSeconds < 90;
        if (FmBossRule.Gone(bossHealth, bossLooks, bossGone, gone, died, again) is not { } killed)
        {
            if (low && bossGone <= 5)
            {
                LookAsk(LookKind.Boss, "the boss bar is gone", 400);
            }
            else if (bossGone == 3)
            {
                log.Write($"Boss bar: gone at {Math.Round(bossHealth * 100)}%, over 8%, so no kill: the fight stays on");
            }
            return;
        }
        bossSeen = false;
        BossRecOver(killed ? "killed (last seen at 8% or less, then gone)" : died ? "not a kill, he died" : again ? "the same bar as the kill just counted" : bossLooks < 3 ? "not a kill, seen too few times" : $"not a kill, no bar for {gone:0} s but last seen over 8%");
        BossFightSet(false, killed ? "the boss is dead" : died ? "he died" : "the bar is gone");
        log.Write($"Boss bar: gone in {area} for {gone:0.0} s, health last seen {Math.Round(bossHealth * 100)}%" + (bossName.Length > 0 ? $" ({ScreenWords(bossName)})" : "") + ": " + (died ? "he died, not a kill" : again ? "the same bar as the kill just counted" : killed ? (bossLive ? "a kill" : "a kill (log only at this size)") : bossLooks < 3 ? "seen too few times to count" : "not a kill"));
        if (killed)
        {
            BossKill(area);
        }
    }
}
