// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Threading;
using System.Drawing;
using System.Runtime.InteropServices;

namespace LabMate;

sealed partial class MainForm
{
    DateTime screenSlainAt = DateTime.MinValue;
    bool deathScreenUp;

        bool DeathScreenUp => deathScreenUp && FmScreenRead.Engine is not null && (DateTime.UtcNow - screenSlainAt).TotalSeconds < 180;
        DateTime? screenPausedAt;
    string screenSelectName = "";
        static readonly bool ScreenSelectLive = true, ScreenRewardLive = false;
        static readonly bool ScreenSkillLive = true, ScreenVitalsLive = true, ScreenInvLive = true;
    static readonly bool ScreenResLive = true;
    DateTime screenSkillClickAt;

        void ScreenSkillByClick()
    {

        if (fmSelect2 || (DateTime.UtcNow - screenSkillClickAt).TotalSeconds < 1.5)
        {
            return;
        }
        screenSkillClickAt = DateTime.UtcNow;
        lookSkillsMaybe = true;
    }
    DateTime screenEscPressAt;

    void ScreenReadsStart()
    {
        RawKeys.Pressed += ScreenReadKey;
        FormClosed += (_, _) => RawKeys.Pressed -= ScreenReadKey;
        if (FmScreenRead.Engine is null)
        {
            log.Write("Screen reads: Windows has no English text reader here, so the Esc, death, reward and character reads are off");
        }
    }

        void ScreenReadLogLine(string line)
    {
        if (line.Contains(" has been slain.", StringComparison.Ordinal))
        {
            screenSlainAt = bossDiedAt = DateTime.UtcNow;
            BossFightSet(false, "he died");
            deathScreenUp = true;
            log.Write("Overlays: the death screen is up (the game's log: slain): every overlay hides until Resurrect or the next zone");
        }
        else if (deathScreenUp && line.Contains("Generating level ", StringComparison.Ordinal))
        {
            deathScreenUp = false;
            log.Write("Overlays: the death screen is gone (a new zone was made)");
        }
    }

    bool ScreenGame(out Rectangle g)
    {
        g = Rectangle.Empty;
        return FmScreenRead.Engine is not null && AsideGameFront() && AsideGameRect(out g) && AsideCheckSizeOk(g);
    }

        void ScreenReadKey(int vk)
    {
        if (InvokeRequired)
        {
            BeginInvoke(() => ScreenReadKey(vk));
            return;
        }
        if (!AsideGameFront())
        {
            return;
        }

        var wasPaused = ScreenUnpause("a key");
        if (vk == 0x1B && !wasPaused && !fmSelect2)
        {
            screenEscPressAt = DateTime.Now;
            LookWant(LookKind.Esc, 350);
        }
        if (!fmSelect2 && asideKeys.TryGetValue("open_character_panel", out var ck) && ck.Vk > 0 && ck.Vk == vk)
        {
            LookWant(LookKind.Res, 1000);
        }
        if (!fmSelect2 && asideKeys.TryGetValue("open_inventory_panel", out var ik) && ik.Vk > 0 && ik.Vk == vk)
        {
            LookWant(LookKind.Inv, 1000);
        }
        if (!fmSelect2 && asideKeys.TryGetValue("open_skill_panel", out var gk) && gk.Vk > 0 && gk.Vk == vk)
        {
            LookWant(LookKind.Skills, 400);
        }
        if (vk == 13 && fmSelect2)
        {
            LookWant(LookKind.CharList, 30);
        }
        if (ScreenSelectLive && vk == 13 && fmSelect2 && screenSelectName.Length > 0)
        {
            Post(new { type = "g3select", text = screenSelectName, go = true });
        }
    }

    DateTime screenHudSpiritAt;
    string screenHudSpiritLast = "";

        void ScreenHudSpiritLook()
    {
        if (fmSelect2 || !ScreenGame(out var g))
        {
            return;
        }
        screenHudSpiritAt = DateTime.UtcNow;
        var h = g.Height;
        ScreenReadWith(FmScreenRead.SpiritBox(g, FmHudCentred()), b => FmScreenRead.ReadSpirit(b, h), shown =>
        {
            if (shown is not { } s)
            {
                return;
            }
            var said = s.Used + "/" + s.Total;
            if (said != screenHudSpiritLast)
            {
                screenHudSpiritLast = said;
                log.Write("Screen read: HUD spirit " + said + " (" + s.Used + " left of " + s.Total + ")");
            }
            Post(new { type = "g3spirit", live = ScreenSkillLive, spirit = new { used = Math.Max(0, s.Total - s.Used), total = s.Total } });
        });
    }

    void ScreenEscLook()
    {
        if (screenPausedAt is not null || !ScreenGame(out var g))
        {
            return;
        }
        ScreenRead(FmScreenRead.PauseBox(g), lines =>
        {
            var text = string.Join(" ", lines.Select(l => l.Text));
            if (FmScreenRead.IsPause(text) && screenPausedAt is null)
            {
                screenPausedAt = screenEscPressAt > DateTime.Now.AddSeconds(-5) ? screenEscPressAt : DateTime.Now;
                log.Write("Screen read: Esc menu open, the run clock stops");
                Post(new { type = "g3pause", on = true });
                FmTellSplits2(true);
            }
        });
    }

        bool screenInvEmpty;

    void ScreenInvLook()
    {
        if (!ScreenGame(out var g))
        {
            return;
        }
        var h = g.Height;
        ScreenReadWith(FmScreenRead.InvBox(g), b => FmScreenRead.ReadInventory(b, h), read =>
        {
            if (read is not { } inv)
            {
                return;
            }
            var slots = inv.Slots;
            var empty = slots.Where(s => !s.Value).Select(s => s.Key).ToList();
            log.Write("Screen read: inventory " + (ScreenInvLive ? "" : "(log only until tested) ") + (empty.Count == 0 ? "nothing empty" : "empty: " + string.Join(", ", empty))
                + $"; {inv.Charms}; at {g.Width}x{g.Height}");
            if (ScreenInvLive)
            {
                screenInvEmpty = empty.Contains("charm1");
                Post(new { type = "g3inv", empty, charm = slots.TryGetValue("charm1", out var c1) && c1 });
            }
        });
    }

        void ScreenSkillLook()
    {
        if (!ScreenGame(out var g))
        {
            return;
        }
        var h = g.Height;
        var level = split2Tracker.Active?.Level ?? 0;
        var spiritPic = LookCut(FmScreenRead.SpiritBox(g, FmHudCentred()));
        ScreenReadWith(FmScreenRead.SkillsBox(g), b => FmScreenRead.ReadSkills(b, h), skills =>
        {
            if (skills is null)
            {
                spiritPic?.Dispose();
                return;
            }
            if (!asideOpen.Contains("open_skill_panel") && asideOpen.Contains("screen_left_panel") && !asideOpen.Contains("open_passive_skills_panel"))
            {
                asideOpen.Add("open_skill_panel");
                log.Write($"Step aside: Skills window seen on screen (no key, opened with the mouse) at {g.Width}x{g.Height}");
                StepAsideUpdate("Skills window seen on screen");
                SkillLook("open", DateTime.MinValue);
            }
            ScreenReadPic(spiritPic, b => FmScreenRead.ReadSpirit(b, h), spirit0 =>
            {

                var shown = spirit0 ?? (0, 0);
                var spirit = (Used: Math.Max(0, shown.Total - shown.Used), shown.Total);
                log.Write("Screen read: skills " + (ScreenSkillLive ? "" : "(log only until tested) ") + string.Join(", ", skills.Select(s => s.Name + " " + s.Level))
                    + "; spirit " + shown.Used + "/" + shown.Total + (spirit0 is null ? " (none shown)" : $" ({spirit.Used} reserved, {shown.Used} left)")
                    + (level > 0 ? "; character level " + level : ""));

                Post(new { type = "g3skills", live = ScreenSkillLive, skills = skills.Select(s => new { name = s.Name, level = s.Level }), spirit = new { used = spirit.Used, total = spirit.Total } });
            });
        });
    }

        void ScreenResLook()
    {
        if (!ScreenGame(out var g))
        {
            return;
        }
        var h = g.Height;
        ScreenSheetHeadLook();

        ScreenReadWith(FmScreenRead.VitalsBox(g), b => FmScreenRead.ReadVitals(b, h), vit =>
        {
            if (vit is not null)
            {
                log.Write("Screen read: character panel " + (ScreenVitalsLive ? "" : "(log only until tested) ") + string.Join(", ", FmScreenRead.VitalNames.Select(k => k + " " + (vit.TryGetValue(k, out var n) ? n.ToString(System.Globalization.CultureInfo.InvariantCulture) : "?"))));
                if (ScreenVitalsLive)
                {
                    Post(new { type = "g3vit", vals = vit });
                }
            }
        });

        ScreenReadWith(FmScreenRead.AttrBox(g), b => FmScreenRead.ReadAttributes(b, h), attr =>
        {
            if (attr is { Count: > 0 })
            {
                log.Write("Screen read: attributes " + string.Join(", ", FmScreenRead.AttrNames.Select(k => k + " " + (attr.TryGetValue(k, out var n) ? n.ToString(System.Globalization.CultureInfo.InvariantCulture) : "?"))));
                Post(new { type = "g3attr", vals = attr });
            }
        });
        ScreenReadWith(FmScreenRead.ResBox(g), b => FmScreenRead.ReadRes(b, h), vals =>
        {
            if (vals is null)
            {
                return;
            }
            var text = string.Join(", ", FmScreenRead.ResNames.Select(k => k + " " + vals[k]));
            log.Write("Screen read: resistances " + (ScreenResLive ? "" : "(log only until tested) ") + text);
            if (ScreenResLive)
            {
                var o = new Dictionary<string, object>();
                foreach (var (k, v) in vals)
                {
                    if (int.TryParse(v, out var n))
                    {
                        o[k] = n;
                    }
                    else if (v == "<0")
                    {
                        o[k] = v;
                    }
                }
                Post(new { type = "g3res", vals = o });
            }
        });
    }

        bool ScreenUnpause(string by)
    {
        if (screenPausedAt is null)
        {
            return false;
        }

        if (screenPauseSign && asideOn)
        {
            screenUnpauseBy ??= (DateTime.Now, by);
            return true;
        }
        return ScreenUnpaused(by, DateTime.Now);
    }

    bool screenPauseSign;
    (DateTime At, string By)? screenUnpauseBy;

    void ScreenUnpauseTick()
    {
        if (screenUnpauseBy is { } u && (DateTime.Now - u.At).TotalSeconds > 2.5)
        {
            ScreenUnpaused(u.By, u.At);
        }
    }

    bool ScreenUnpaused(string by, DateTime to)
    {
        screenUnpauseBy = null;
        screenPauseSign = false;
        if (screenPausedAt is not { } at)
        {
            return false;
        }
        screenPausedAt = null;
        var ms = Math.Max(0, (long)(to - at).TotalMilliseconds);
        split2Tracker.Paused(ms);
        log.Write($"Screen read: game resumed by {by} after {ms / 1000} s, the run clock goes on");
        Post(new { type = "g3pause", on = false, ms });
        FmTellSplits2(true);
        return true;
    }

        void ScreenClickLook(Point p)
    {
        if (!ScreenGame(out var g))
        {
            return;
        }
        if (fmSelect2)
        {

            var box = FmScreenRead.CursorBox(g, p);
            var h = g.Height;
            ScreenReadWith(box, b => FmScreenRead.SelectName(b, new Point(p.X - box.X, p.Y - box.Y), h), name =>
            {
                if (name.Length >= 2)
                {
                    screenSelectName = name;
                    screenSelectAt = DateTime.UtcNow;
                    NameMet(name);
                    log.Write("Screen read: character list, " + (ScreenSelectLive ? "picked" : "would have picked (log only until tested)") + " \"" + name + "\"");
                    if (ScreenSelectLive)
                    {
                        Post(new { type = "g3select", text = name, lines = new[] { name } });
                    }
                }
                else
                {
                    log.Write("Screen read: character list, the click was on no character's card");
                }
            });
            return;
        }
        if ((DateTime.UtcNow - screenSlainAt).TotalSeconds < 180)
        {

            ScreenRead(FmScreenRead.DeathBox(g), lines =>
            {
                if (FmScreenRead.IsDeath(string.Join(" ", lines.Select(l => l.Text))))
                {
                    screenSlainAt = DateTime.MinValue;
                    deathScreenUp = false;
                    log.Write("Screen read: Resurrect at Checkpoint in " + (here2Area ?? "?") + "; the overlays come back");
                    Post(new { type = "g3death", area = here2Area ?? "" });
                }
            });
            return;
        }

        var at = FmScreenRead.CursorBox(g, p);
        var asClicked = screenRewardUp;
        var atPic = asClicked && !(CaptureGuard.NoHide && CaptureGuard.Covered(at)) ? LookCut(at) : null;
        var winPic = RewardMaybe && !(CaptureGuard.NoHide && CaptureGuard.Covered(FmScreenRead.RewardBox(g))) ? LookCut(FmScreenRead.RewardBox(g)) : null;
        void Up(bool up)
        {
            if (!up)
            {
                screenRewardUp = false;
                atPic?.Dispose();
                return;
            }
            if (!screenRewardUp)
            {
                log.Write("Screen read: a reward window is up, the next click is looked at as it is clicked");
            }
            screenRewardUp = true;
            screenRewardUpAt = DateTime.UtcNow;
            if (atPic is null)
            {
                return;
            }
            screenRewardUp = false;
            ScreenReadPic(atPic, FmScreenRead.Lines, near =>
            {
                var words = near.Select(l => l.Text.Trim()).Where(t => t.Length >= 3).Take(6).ToArray();
                log.Write("Screen read: reward " + (ScreenRewardLive ? "taken: " : "would have taken (log only until tested): ") + ScreenWords(string.Join(" | ", words)));
                if (ScreenRewardLive)
                {
                    Post(new { type = "g3reward", lines = words });
                }
            });
        }
        ScreenRead(FmScreenRead.BannerBox(g), lines =>
        {
            var said = string.Join(" ", lines.Select(l => l.Text)).Trim();
            var banner = FmScreenRead.IsReward(said);
            QuestLine(said);
            if (banner || winPic is null)
            {
                winPic?.Dispose();
                Up(banner);
                return;
            }
            ScreenReadPic(winPic, FmScreenRead.Lines, win => Up(FmScreenRead.IsRewardWindow(string.Join(" ", win.Select(l => l.Text)))));
        });
    }

        bool RewardMaybe => asideOpen.Contains("open_inventory_panel") && (here2Area ?? "").Contains("town", StringComparison.OrdinalIgnoreCase);

    string questLine = "";
    DateTime questLineAt, questAgainAt;
    bool questClick, questAny;

        void QuestLineAgain()
    {
        if ((!questClick && here2Area is not ("G2_5_2" or "G2_4_1" or "G2_6")) || DateTime.UtcNow < questAgainAt)
        {
            return;
        }
        questAgainAt = DateTime.UtcNow.AddSeconds(1.6);
        questFrom = DateTime.UtcNow.AddSeconds(0.9);
        LookAsk(LookKind.Quest, "the quest line", 1600, spare: true);
    }

    DateTime questFrom;

        LookKind QuestMaybe() => questFrom != default && DateTime.UtcNow > questFrom && DateTime.UtcNow < questFrom.AddSeconds(5) ? LookKind.Quest : LookKind.None;

    void QuestLook()
    {
        if (AsideGameRect(out var g))
        {
            ScreenRead(FmScreenRead.BannerBox(g), lines => QuestLine(string.Join(" ", lines.Select(l => l.Text)).Trim()));
        }
    }

        void QuestLine(string text)
    {
        if (FmScreenRead.Squash(text).Length < 8)
        {
            return;
        }
        var at = here2Area ?? "";
        if (text != questLine || (DateTime.UtcNow - questLineAt).TotalSeconds > 6)
        {
            questLineAt = DateTime.UtcNow;
            BeginInvoke(() => Post(new { type = "g3quest", area = at, text }));
        }
        if (text == questLine)
        {
            return;
        }
        questLine = text;
        log.Write("Screen read: quest line \"" + ScreenWords(text) + "\" in " + (here2Area ?? "?"));
    }

        static string ScreenWords(string words)
    {
        return $"({words.Length} letters)";
    }

    DateTime coveredSaid;

        void FmCoveredSay(string what)
    {
        if (DateTime.UtcNow - coveredSaid < TimeSpan.FromMinutes(1))
        {
            return;
        }
        coveredSaid = DateTime.UtcNow;
        log.Write("Overlay: " + what + " skipped, an overlay covers that spot (overlays shown in recordings)");
    }

        void ScreenRead(Rectangle box, Action<List<(string Text, Rectangle Box)>> then) => ScreenReadWith(box, FmScreenRead.Lines, then);

        void ScreenReadWith<T>(Rectangle box, Func<Bitmap, Task<T>> read, Action<T> then)
    {
        if (box.Width < 8 || box.Height < 8)
        {
            return;
        }
        if (CaptureGuard.NoHide && CaptureGuard.Covered(box))
        {
            FmCoveredSay("a screen read");
            return;
        }

        ScreenReadPic(LookCut(box), read, then);
    }

        void ScreenReadPic<T>(Bitmap? grab, Func<Bitmap, Task<T>> read, Action<T> then)
    {
        if (grab is null)
        {
            return;
        }
        var kind = lookKindNow;
        lookBusy[kind] = lookBusy.GetValueOrDefault(kind) + 1;
        var sw = System.Diagnostics.Stopwatch.StartNew();
        _ = Task.Run(async () =>
        {
            T result = default!;
            var ok = false;
            var pri = Thread.CurrentThread.Priority;
            try
            {
                Thread.CurrentThread.Priority = ThreadPriority.BelowNormal;
                result = await read(grab);
                ok = true;
            }
            catch (Exception e) when (e is COMException or ArgumentException or InvalidOperationException or UnauthorizedAccessException)
            {
            }
            finally
            {
                grab.Dispose();
                try
                {
                    Thread.CurrentThread.Priority = pri;
                }
                catch (ThreadStateException)
                {
                }
            }
            try
            {
                BeginInvoke(() =>
                {
                    LookReadDone(kind, sw.Elapsed.TotalMilliseconds);
                    if (ok && AsideGameFront())
                    {
                        then(result);
                    }
                });
            }
            catch (InvalidOperationException)
            {

            }
        });
    }
}
