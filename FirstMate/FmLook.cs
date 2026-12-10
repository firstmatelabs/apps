// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Threading;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace LabMate;

[Flags]
enum LookKind
{
    None = 0,
    Boss = 1,
    Panels = 2,
    Esc = 4,
    Inv = 8,
    Skills = 16,
    Res = 32,
    Spirit = 64,
    Click = 128,
    Tree = 256,
    Scroll = 512,
    GemList = 1024,
    CharList = 2048,
    Plus = 8192,
    Buffs = 32768,
    Map = 16384,
    Quest = 262144,
    Desert = 65536,
    SupportTip = 4096,
}

sealed partial class MainForm
{
    sealed class LookPending
    {
        public LookKind Kinds;
        public DateTime Due;
        public string Why = "";
        public Point Click;
        public LookPress? Pay;
        public LookKind Extra;
        public bool Push;
        public int Tries;
        public Func<bool>? Hold;
        public int After;
        public Func<bool>? Drop;
        public DateTime Asked = DateTime.UtcNow;
    }

    readonly List<LookPending> lookPending = [];
    System.Windows.Forms.Timer? lookTimer;
    DateTime lookFrameTime;
    int lookBossOnly, lookCount;
    DateTime lookCountSince = DateTime.UtcNow;
    Point lookClick;
    readonly HashSet<string> lookMissSaid = [];

    LookKind pressKinds;
    int pressMs;
    DateTime lookPressAt;

        void LookWant(LookKind kinds, int ms)
    {
        pressKinds |= kinds;
        pressMs = Math.Max(pressMs, ms);
    }

        void LookAsk(LookKind kinds, string why, int ms, bool push = false, Point click = default, bool spare = false, LookKind extra = LookKind.None, Func<bool>? hold = null, int after = 0, Func<bool>? drop = null)
    {
        FrontHookOn();
        if (kinds == LookKind.None)
        {
            return;
        }
        var press = spare ? null : pressNow;
        var due = DateTime.UtcNow.AddMilliseconds(ms);

        var p = press is null ? null : lookPending.FirstOrDefault(x => x.Pay == press);
        if (p is not null)
        {
            p.Due = due > p.Due ? due : p.Due;
        }
        else if (hold is null)
        {
            p = lookPending.FirstOrDefault(x => x.Hold is null && (Math.Abs((x.Due - due).TotalMilliseconds) <= 120 || (push && x.Push)));
        }
        if (p is null)
        {
            p = new LookPending { Due = due, Push = push };
            lookPending.Add(p);
        }
        else if (push && due > p.Due)
        {
            p.Due = due;
        }
        p.Pay ??= press;
        p.Extra |= extra;
        if (hold is not null)
        {
            (p.Hold, p.After, p.Drop) = (hold, after, drop);
        }
        p.Kinds |= kinds;
        if (!p.Why.Contains(why, StringComparison.Ordinal))
        {
            p.Why = p.Why.Length == 0 ? why : p.Why + ", " + why;
        }
        if ((kinds & LookKind.Click) != 0)
        {
            p.Click = click;
        }
        LookTimerSet();
    }

    void LookTimerSet()
    {
        if (lookTimer is null)
        {
            lookTimer = new System.Windows.Forms.Timer();
            lookTimer.Tick += (_, _) => LookTimerTick();
            FormClosed += (_, _) => lookTimer?.Dispose();
        }
        lookTimer.Stop();
        if (lookPending.Count == 0)
        {
            return;
        }
        var next = lookPending.Min(x => x.Due);
        lookTimer.Interval = Math.Max(1, (int)Math.Ceiling((next - DateTime.UtcNow).TotalMilliseconds));
        lookTimer.Start();
    }

    void LookTimerTick()
    {
        lookTimer?.Stop();
        var now = DateTime.UtcNow.AddMilliseconds(5);
        foreach (var h in lookPending.Where(x => x.Due <= now && x.Hold is not null).ToList())
        {
            if (h.Hold!() && (now - h.Asked).TotalSeconds < 8)
            {
                h.Due = now.AddMilliseconds(50);
                continue;
            }
            h.Hold = null;
            if (h.Drop?.Invoke() == true)
            {
                lookPending.Remove(h);
            }
            else if (h.After > 0)
            {
                h.Due = now.AddMilliseconds(h.After);
            }
        }
        var due = lookPending.Where(x => x.Due <= now).OrderBy(x => x.Due).ToList();
        foreach (var p in due)
        {
            lookPending.Remove(p);
        }

        if (due.Count > 0 && (DateTime.UtcNow - lookPressAt).TotalSeconds > 3)
        {
            log.Write("Look: left out, no press in the last 3 s (" + due[0].Why + ")");
            due.Clear();
        }

        if (due.Count > 0)
        {
            var one = due[0];
            foreach (var p in due.Skip(1))
            {
                one.Kinds |= p.Kinds;
                one.Extra |= p.Extra;
                one.Pay ??= p.Pay;
                one.Why += ", " + p.Why;
                if ((p.Kinds & LookKind.Click) != 0)
                {
                    one.Click = p.Click;
                }
            }
            LookFire(one);
        }
        LookTimerSet();
    }

        List<Rectangle> LookBoxes(LookKind k, Rectangle g, Point click)
    {
        List<Rectangle> b = [];
        if ((k & LookKind.Boss) != 0)
        {
            b.Add(FmScreenRead.BossBarBox(g));
            if (BossMode)
            {
                b.AddRange(FmWindowSigns.All.Where(BossCoverSign).Select(s => FmWindowSigns.Box(s, g)));
            }
        }
        if ((k & LookKind.Panels) != 0)
        {
            AsideBoxes(g, out var bagBox, out var treeBox, out var m);
            AsideMoreBoxes(g, out var leftBox, out var shopBox, out var gemBox);

            b.AddRange(new[] { bagBox, treeBox, leftBox, shopBox, gemBox }.Select(x => AsideAll(x, m)));
            b.Add(FmWaypointRead.Strip(g));
            b.Add(AsideAll(AsideChatBox(g), m));
            if (zoneGame == "poe2")
            {
                b.AddRange(FmWindowSigns.All.Select(s => FmWindowSigns.Box(s, g)));
            }
        }
        if ((k & LookKind.Esc) != 0) b.Add(FmScreenRead.PauseBox(g));
        if ((k & LookKind.Inv) != 0) b.Add(FmScreenRead.InvBox(g));
        if ((k & LookKind.Skills) != 0)
        {
            b.Add(FmScreenRead.SkillsBox(g));
            b.Add(FmScreenRead.SpiritBox(g, FmHudCentred()));
            b.Add(FmSkillSockets.PanelBox(g));
            b.Add(FmSkillSockets.BarBox(g));
            b.Add(FmSkillSockets.TitleBox(g));
        }
        if ((k & LookKind.Res) != 0)
        {
            b.Add(FmScreenRead.VitalsBox(g));
            b.Add(FmScreenRead.AttrBox(g));
            b.Add(FmScreenRead.ResBox(g));
            b.Add(FmScreenRead.SheetHeadBox(g));
        }
        if ((k & LookKind.Spirit) != 0) b.Add(FmScreenRead.SpiritBox(g, FmHudCentred()));
        if ((k & LookKind.Click) != 0)
        {

            if (fmSelect2)
            {
                b.Add(FmScreenRead.CursorBox(g, click));
            }
            else if ((DateTime.UtcNow - screenSlainAt).TotalSeconds < 180)
            {
                b.Add(FmScreenRead.DeathBox(g));
            }
            else
            {
                b.Add(FmScreenRead.BannerBox(g));
                if (RewardMaybe)
                {
                    b.Add(FmScreenRead.RewardBox(g));
                }
                if (screenRewardUp)
                {
                    b.Add(FmScreenRead.CursorBox(g, click));
                }
            }
        }
        if ((k & LookKind.Scroll) != 0)
        {
            b.Add(FmSkillSockets.PanelBox(g));
            b.Add(FmSkillSockets.BarBox(g));
            b.Add(FmSkillSockets.TitleBox(g));
            b.AddRange(FmWindowSigns.All.Where(s => s.Win == 'S').Select(s => FmWindowSigns.Box(s, g)));
        }
        if ((k & LookKind.Buffs) != 0) b.Add(FmBuffRead.Box(g));
        if ((k & LookKind.Plus) != 0) b.AddRange(FmPlus.Boxes(g));
        if ((k & LookKind.Tree) != 0) b.Add(g);
        if ((k & LookKind.GemList) != 0) { b.Add(GemCutListBox(g)); b.Add(GemCutWarnBox(g)); }
        if ((k & LookKind.Quest) != 0) b.Add(FmScreenRead.BannerBox(g));
        if ((k & LookKind.Desert) != 0) b.AddRange(DesertBoxes(g));
        if ((k & LookKind.CharList) != 0) b.Add(FmScreenRead.SelectListBox(g));
        if ((k & LookKind.SupportTip) != 0) b.Add(SupportTipBox(g));
        return [.. b.Where(x => x.Width > 0 && x.Height > 0)];
    }

    readonly List<(Rectangle At, Bitmap Pic)> lookGrabs = [];
    Rectangle lookScreen = SystemInformation.VirtualScreen;
    Rectangle LookOn(Rectangle b) => Rectangle.Intersect(b, lookScreen);
    readonly Dictionary<LookKind, int> lookBusy = [];
    readonly Dictionary<LookKind, Queue<double>> lookMs = [];
    readonly Dictionary<LookKind, DateTime> lookLastAt = [];
    readonly HashSet<LookKind> lookBackedOff = [];
    readonly Dictionary<LookKind, (double Ms, int N)> lookReadMs = [];
    LookKind lookKindNow;
    static readonly LookKind[] LookNeverBackOff = [];

    bool LookKindBusy(LookKind k) => k switch
    {
        LookKind.Panels => asideChecking,
        LookKind.Tree => treeBusy,
        LookKind.Scroll => false,
        _ => lookBusy.GetValueOrDefault(k) > 0,
    };

        void LookReadDone(LookKind k, double ms)
    {
        if (lookBusy.GetValueOrDefault(k) > 0)
        {
            lookBusy[k]--;
        }
        if (k == LookKind.None)
        {
            return;
        }
        var (t, n) = lookReadMs.TryGetValue(k, out var v) ? v : (0, 0);
        lookReadMs[k] = (t + ms, n + 1);
        loadRead.Add(ms);
    }

        void LookFire(LookPending p)
    {
        if (!AsideGameFront() || !AsideGameRect(out var g))
        {
            return;
        }
        if (DoorPay(p) is not { } pay)
        {
            DoorNoPay(p);
            return;
        }
        if (lookGrabbing)
        {
            if ((DateTime.UtcNow - p.Due).TotalMilliseconds < 400)
            {
                p.Hold = null;
                p.Tries++;
                p.Due = DateTime.UtcNow.AddMilliseconds(25);
                if (p.Tries < 16)
                {
                    lookPending.Add(p);
                }
            }
            return;
        }
        if (p.Pay is not null)
        {
            p.Kinds = (p.Kinds & ~LookKind.Map) | MapMaybe() | QuestMaybe();
        }

        if (LoadingHides)
        {
            return;
        }
        if (fmSelect2)
        {
            p.Kinds &= LookKind.Click | LookKind.CharList | (screenPausedAt is null ? LookKind.None : LookKind.Panels);
        }
        else if (DeathScreenUp)
        {
            p.Kinds &= ~(LookKind.Map | LookKind.Boss | LookKind.Buffs | LookKind.Plus | LookKind.Spirit | LookKind.Quest);
        }
        else if (BossMode)
        {

            p.Kinds = (p.Kinds & ~(LookKind.Map | LookKind.Buffs | LookKind.Plus | LookKind.Spirit)) | LookKind.Boss | (BossCoverNow ? LookKind.Panels : LookKind.None);
        }
        var kinds = LookKind.None;
        var skipped = new List<string>();
        foreach (var k in Enum.GetValues<LookKind>().Where(k => k != LookKind.None && p.Kinds.HasFlag(k)))
        {
            if (LookKindBusy(k) && k != LookKind.Map)
            {
                skipped.Add(k + " busy");
                continue;
            }
            if (lookBackedOff.Contains(k) && lookLastAt.TryGetValue(k, out var last) && (DateTime.UtcNow - last).TotalSeconds < 3)
            {
                skipped.Add(k + " backed off");
                continue;
            }
            kinds |= k;
        }
        if (kinds == LookKind.None)
        {
            return;
        }

        var screen = Screen.FromRectangle(g).Bounds is var own && own.Contains(g) ? own : SystemInformation.VirtualScreen;
        lookScreen = screen;
        var byKind = Enum.GetValues<LookKind>().Where(k => k != LookKind.None && kinds.HasFlag(k))
            .Select(k => (K: k, Boxes: LookBoxes(k, g, p.Click).Select(b => Rectangle.Intersect(b, screen)).Where(b => b.Width >= 4 && b.Height >= 4).Distinct().ToList()))
            .ToList();
        var allBoxes = byKind.SelectMany(x => x.Boxes).Concat(LookBoxes(p.Extra, g, p.Click).Select(b => Rectangle.Intersect(b, screen)).Where(b => b.Width >= 4 && b.Height >= 4)).Distinct().ToArray();
        byKind.Add((LookKind.None, [.. allBoxes]));

        if ((kinds & LookKind.Map) != 0 && !MapCan())
        {
            kinds &= ~LookKind.Map;
            byKind.RemoveAll(x => x.K == LookKind.Map);
        }
        var map = (kinds & LookKind.Map) != 0;
        if (allBoxes.Length == 0 && !map)
        {
            return;
        }
        var ours = map ? CaptureGuard.OverlaysOver(g) : [];
        Rectangle? part = map ? MapPart(g) : null;
        DoorTook(p, pay);
        lookGrabbing = true;
        var one = LookOneFrame();

        _ = Task.Run(() =>
        {
            List<(Rectangle At, Bitmap Pic)> grabs = [];
            List<(LookKind K, double Ms, int N)> times = [];
            var px = 0;
            var ok = true;
            Bitmap? mapPic = null;
            var mapMs = 0.0;
            var oneMs = 0.0;
            var oneWhy = "";
            var began = System.Diagnostics.Stopwatch.StartNew();
            var pri = Thread.CurrentThread.Priority;
            try
            {
                Thread.CurrentThread.Priority = ThreadPriority.BelowNormal;

                var tookOne = false;
                if (one)
                {
                    using (CaptureGuard.NoHide || allBoxes.Length == 0 ? null : CaptureGuard.HideOver(allBoxes))
                    {
                        var sw = System.Diagnostics.Stopwatch.StartNew();
                        var parts = LookClusters(allBoxes);
                        var spots = parts.Count;
                        if (map)
                        {
                            var big = part is { } sm ? FmMapFit.Big(g.Size, sm) : new Rectangle(Point.Empty, g.Size);
                            big.Offset(g.Location);
                            parts.Add(big);
                        }
                        if (FmGrab.Take(parts, out oneWhy) is { } pics)
                        {
                            for (var i = 0; i < spots; i++)
                            {
                                grabs.Add((parts[i], pics[i]));
                            }
                            mapPic = map ? pics[^1] : null;
                            px = parts.Sum(x => x.Width * x.Height);
                            mapMs = oneMs = sw.Elapsed.TotalMilliseconds;
                            tookOne = true;
                        }
                    }
                }
                if (one && !tookOne)
                {
                    ok = false;
                }
                else if (!tookOne)
                {
                    using (CaptureGuard.NoHide || allBoxes.Length == 0 ? null : CaptureGuard.HideOver(allBoxes))
                    {

                        var sw = System.Diagnostics.Stopwatch.StartNew();
                        var clusters = LookClusters(allBoxes);
                        Rectangle? mapAt = null;
                        if (map)
                        {
                            var big = part is { } sm ? FmMapFit.Big(g.Size, sm) : new Rectangle(Point.Empty, g.Size);
                            big.Offset(g.Location);
                            mapAt = big;
                        }
                        var all = clusters.Concat(mapAt is { } m0 ? [m0] : []).ToList();
                        if (all.Count > 0)
                        {
                            var box = all.Aggregate(Rectangle.Union);
                            using var whole = new Bitmap(box.Width, box.Height, PixelFormat.Format24bppRgb);
                            using (var gg = Graphics.FromImage(whole))
                            {
                                gg.CopyFromScreen(box.Location, Point.Empty, box.Size);
                            }
                            Bitmap Cut(Rectangle r) { r.Offset(-box.Left, -box.Top); return whole.Clone(r, PixelFormat.Format24bppRgb); }
                            foreach (var c in clusters)
                            {
                                grabs.Add((c, Cut(c)));
                                px += c.Width * c.Height;
                            }
                            if (mapAt is { } m)
                            {
                                mapPic = Cut(m);
                            }
                            mapMs = sw.Elapsed.TotalMilliseconds;
                        }
                    }
                }
            }
            catch (Exception e) when (e is ExternalException or ArgumentException or InvalidOperationException or System.ComponentModel.Win32Exception or OutOfMemoryException)
            {
                ok = false;
            }
            catch (Exception e)
            {
                ok = false;
                log.Write("Look: the picture failed, " + e.GetType().Name);
            }
            finally
            {
                Thread.CurrentThread.Priority = pri;
            }
            try
            {
                var took = began.Elapsed.TotalMilliseconds;
                BeginInvoke(() =>
                {
                    lookGrabbing = false;
                    LoadLook(took);
                    LookOneDone(one, oneMs, oneWhy);
                    if (!ok)
                    {
                        grabs.ForEach(x => x.Pic.Dispose());
                        mapPic?.Dispose();
                        return;
                    }
                    LookApply(p, kinds, byKind.Select(x => x.K).Where(k => k != LookKind.None).ToList(), grabs, times, px, skipped);
                    if (mapPic is not null)
                    {
                        MapLook(mapPic, g, ours, mapMs, part);
                    }
                });
            }
            catch (InvalidOperationException)
            {
                grabs.ForEach(x => x.Pic.Dispose());
                mapPic?.Dispose();
            }
        });
    }

    bool lookGrabbing;

        void LookApply(LookPending p, LookKind kinds, List<LookKind> kindList, List<(Rectangle At, Bitmap Pic)> grabs, List<(LookKind K, double Ms, int N)> times, int px, List<string> skipped)
    {
        foreach (var (_, pic) in lookGrabs)
        {
            pic.Dispose();
        }
        lookGrabs.Clear();
        lookGrabs.AddRange(grabs);
        foreach (var (k, ms, n) in times.Where(t => t.N > 0))
        {
            LookTimeKeep(k, ms / n);
        }
        lookFrameTime = DateTime.UtcNow;
        lookClick = p.Click;
        lookCount++;
        foreach (var k in kindList)
        {
            lookLastAt[k] = DateTime.UtcNow;
        }
        if ((kinds & ~LookKind.Map & ~LookKind.Buffs) is LookKind.Boss or LookKind.None)
        {
            lookBossOnly++;
        }
        else
        {
            log.Write($"Look: {p.Why} ({string.Join(", ", kindList)}), {lookGrabs.Count} part{(lookGrabs.Count == 1 ? "" : "s")} read, {px / 1000}k pixels"
                + (skipped.Count > 0 ? "; skipped: " + string.Join(", ", skipped) : ""));
        }
        if (DateTime.UtcNow - lookCountSince >= TimeSpan.FromMinutes(1))
        {
            log.Write($"Look: {lookCount} looks in the last {(DateTime.UtcNow - lookCountSince).TotalMinutes:0} min, {lookBossOnly} of them the boss bar only (one per game key press); grab ms "
                + string.Join(", ", lookMs.Where(x => x.Value.Count > 0).Select(x => $"{x.Key} {x.Value.Average():0.0}"))
                + (lookReadMs.Count > 0 ? "; read ms (below normal, off the window's thread) " + string.Join(", ", lookReadMs.Select(x => $"{x.Key} {x.Value.Ms / Math.Max(1, x.Value.N):0}")) : ""));
            lookCount = 0;
            lookBossOnly = 0;
            lookReadMs.Clear();
            lookCountSince = DateTime.UtcNow;
        }

        void Run(LookKind k, Action read)
        {
            if ((kinds & k) == 0)
            {
                return;
            }
            lookKindNow = k;
            try
            {
                read();
            }
            catch (Exception e) when (e is ArgumentException or InvalidOperationException or ExternalException)
            {
                log.Write($"Look: the {k} read failed ({e.Message})");
            }
            finally
            {
                lookKindNow = LookKind.None;
            }
        }
        Run(LookKind.Boss, () => BossBarLook(p.Why));
        Run(LookKind.Panels, () => StepAsideCheckBag(p.Why));
        Run(LookKind.Esc, ScreenEscLook);
        Run(LookKind.Inv, ScreenInvLook);
        Run(LookKind.Skills, () => { ScreenSkillLook(); SkillLook("open", p.Asked); });
        Run(LookKind.Res, ScreenResLook);
        Run(LookKind.Spirit, ScreenHudSpiritLook);
        Run(LookKind.Click, () => ScreenClickLook(p.Click));
        Run(LookKind.Tree, FmTreeTick);
        Run(LookKind.Scroll, () => SkillsWinCheck(p.Why, p.Asked));
        Run(LookKind.GemList, GemCutListLook);
        Run(LookKind.CharList, ScreenCharListLook);
        Run(LookKind.SupportTip, SupportTipLook);
        Run(LookKind.Plus, ScreenPlusLook);
        Run(LookKind.Buffs, BuffLook);
        Run(LookKind.Desert, DesertLook);
        Run(LookKind.Quest, QuestLook);
    }

        static List<Rectangle> LookClusters(Rectangle[] boxes)
    {
        var c = boxes.ToList();
        for (var merged = true; merged;)
        {
            merged = false;
            for (var i = 0; i < c.Count && !merged; i++)
            {
                for (var j = i + 1; j < c.Count && !merged; j++)
                {
                    var u = Rectangle.Union(c[i], c[j]);
                    if ((long)u.Width * u.Height <= (long)c[i].Width * c[i].Height + (long)c[j].Width * c[j].Height + 250_000)
                    {
                        c[i] = u;
                        c.RemoveAt(j);
                        merged = true;
                    }
                }
            }
        }
        return c;
    }

        void LookTimeKeep(LookKind k, double ms)
    {
        if (!lookMs.TryGetValue(k, out var q))
        {
            lookMs[k] = q = new Queue<double>();
        }
        q.Enqueue(ms);
        while (q.Count > 10)
        {
            q.Dequeue();
        }
        if (q.Count < 5 || LookNeverBackOff.Contains(k))
        {
            return;
        }
        var avg = q.Average();

        var limit = k is LookKind.Tree or LookKind.Map ? 60 : 30;
        if (avg > limit && lookBackedOff.Add(k))
        {
            loadBack++;
            PlayCount("look slow " + k);
            log.Write($"Look: {k} grabs average {avg:0} ms each on this PC: backed off to one look in 3 s so the game never lags");
        }
        else if (avg < limit * 2 / 3 && lookBackedOff.Remove(k))
        {
            log.Write($"Look: {k} grabs back to {avg:0} ms: one look per press again");
        }
    }

        Bitmap? LookCut(Rectangle box, bool raw = false)
    {
        if (lookGrabs.Count == 0 || DateTime.UtcNow - lookFrameTime > TimeSpan.FromSeconds(5) || box.Width < 1 || box.Height < 1)
        {
            return null;
        }
        var on = LookOn(box);
        var src = on.Width < 1 || on.Height < 1 ? default : lookGrabs.FirstOrDefault(x => x.At.Contains(on));
        if (src.Pic is null)
        {
            var key = box.Width + "x" + box.Height;
            if (lookMissSaid.Count < 20 && lookMissSaid.Add(key))
            {
                log.Write($"Look: a read wanted {box.Width}x{box.Height} at {box.X},{box.Y}, not in this look's grabs: read skipped");
            }
            return null;
        }
        try
        {
            var from = new Rectangle(on.X - src.At.X, on.Y - src.At.Y, on.Width, on.Height);
            Bitmap cut;
            if (on == box)
            {
                cut = src.Pic.Clone(from, PixelFormat.Format24bppRgb);
            }
            else
            {

                cut = new Bitmap(box.Width, box.Height, PixelFormat.Format24bppRgb);
                using var gg = Graphics.FromImage(cut);
                gg.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
                gg.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
                gg.DrawImage(src.Pic, new Rectangle(on.X - box.X, on.Y - box.Y, on.Width, on.Height), from, GraphicsUnit.Pixel);
            }
            if (!raw && HdrGain() is var gain and > 1)
            {
                FmHdr.Undo(cut, gain);
            }
            return cut;
        }
        catch (Exception e) when (e is ArgumentException or OutOfMemoryException or ExternalException)
        {
            return null;
        }
    }

        void LookSame(LookKind k, string why, int ms, Action read)
    {
        if (LookFresh(1.5) && AsideGameRect(out var g) && LookBoxes(k, g, lookClick) is { Count: > 0 } b && b.All(x => lookGrabs.Any(y => y.At.Contains(LookOn(x)))))
        {
            log.Write($"Look: {why}, read from the same picture");
            read();
            return;
        }
        LookAsk(k, why, ms, click: Cursor.Position, spare: true);
    }

        bool LookFresh(double seconds = 2) => lookGrabs.Count > 0 && DateTime.UtcNow - lookFrameTime <= TimeSpan.FromSeconds(seconds);

    void LookStart()
    {
        RawKeys.Pressed += LookKeyDone;
        FmRawMouse.Act += LookMouseHeard;
        FmRawMouse.Start();
        FormClosed += (_, _) => { RawKeys.Pressed -= LookKeyDone; FmRawMouse.Act -= LookMouseHeard; };
        log.Write("Look: at most one picture per key press, click or wheel click, counted (FmDoor): no press to pay, no picture");
    }

    DateTime lookSpiritAt;

    static string LookKeyName(int vk) => vk switch
    {
        0x1B => "Esc",
        0x20 => "Space",
        0x0D => "Enter",
        0x09 => "Tab",
        >= 0x30 and <= 0x39 or >= 0x41 and <= 0x5A => ((char)vk).ToString(),
        _ => ((Keys)vk).ToString(),
    };

        void GuideSkill()
    {
        if (zoneGame == "poe2" && asideOpen.Count == 0 && screenPausedAt is null && AsideGameFront())
        {
            Post(new { type = "g3skill" });
        }
    }

    void LookKeyDone(int vk)
    {
        if (vk is 'Q' or 'E' or 'R' or 'T' or 'F' && !walkKeys.Contains(vk))
        {
            GuideSkill();
        }
        LookKeyLast(vk);
        pressNow = null;
    }

    void LookKeyLast(int vk)
    {
        lookPressAt = DateTime.UtcNow;
        var kinds = pressKinds;
        var ms = pressMs;
        pressKinds = LookKind.None;
        pressMs = 0;
        if (!AsideGameFront() || asideChat || vk is (>= 0x10 and <= 0x12) or (>= 0xA0 and <= 0xA5) || pressNow is { Spent: true })
        {
            return;
        }
        kinds |= DesertPressed(false);
        bossPressAt = DateTime.UtcNow;
        if (BossBarOn())
        {
            kinds |= LookKind.Boss;
        }
        if (!fmSelect2 && (DateTime.UtcNow - lookSpiritAt).TotalSeconds >= 10 && (kinds & LookKind.Skills) == 0)
        {
            lookSpiritAt = DateTime.UtcNow;
            kinds |= LookKind.Spirit;
        }

        if (LookSkillsNear())
        {
            kinds |= LookKind.Scroll;
        }

        if (asideOn && !fmSelect2 && (asideOpen.Count > 0 || screenPausedAt is not null))
        {
            kinds |= LookKind.Panels;
            ms = Math.Max(ms, 250);
        }
        Func<bool>? hold = null, drop = null;
        if (walkKeys.Contains(vk))
        {
            if (ArrowNeedsClear && asideOn)
            {
                kinds |= LookKind.Panels;
                ms = Math.Max(Math.Max(ms, 90), (int)(arrowKeyAt.AddMilliseconds(arrowKeyWait + 30) - DateTime.UtcNow).TotalMilliseconds);
            }
            else if (ms == 0 && ArrowSafe)
            {

                hold = () => ArrowSafe && (GetAsyncKeyState(vk) & 0x8000) != 0;
                drop = () => ArrowSafe && lookLastAt.TryGetValue(LookKind.Boss, out var b) && (DateTime.UtcNow - b).TotalSeconds < 1.5;
            }
        }
        LookAsk(kinds | BuffMaybe() | LookSkillsMaybe() | PlusMaybe(3) | MapMaybe(ask: true), "key " + LookKeyName(vk), ms == 0 ? 60 : ms, hold: hold, drop: drop);
    }

        bool LookSkillsNear() => asideOpen.Contains("open_skill_panel") || asideOpen.Contains("screen_left_panel");

    DateTime lookMouseAt;

    void LookMouseHeard(string act)
    {
        var at = DateTime.UtcNow;
        try
        {
            BeginInvoke(() =>
            {
                lookMouseAt = at;
                LookMouse(act);
            });
        }
        catch (InvalidOperationException)
        {

        }
    }

    bool screenRewardUp, lookSkillsMaybe;

        LookKind LookSkillsMaybe()
    {
        if (!lookSkillsMaybe)
        {
            return LookKind.None;
        }
        lookSkillsMaybe = false;
        return asideOpen.Contains("screen_left_panel") && !asideOpen.Contains("open_skill_panel") ? LookKind.Skills : LookKind.None;
    }
    DateTime screenRewardUpAt;

        void LookMouse(string act)
    {
        pressNow = null;

        if (act == "left down" && guide2OptBoxes.FindIndex(b => b.Id == "report") is >= 0 and var f && f < guide2OptForms.Count && guide2OptForms[f] is { Visible: true } flag && flag.Bounds.Contains(Cursor.Position))
        {
            log.Write("Door: a click on the Report flag, no look");
            return;
        }
        if (!act.EndsWith(" up", StringComparison.Ordinal) || act.StartsWith("wheel", StringComparison.Ordinal))
        {
            if (AsideGameFront() || (act == "left down" && AsideGameRect(out var at) && at.Contains(Cursor.Position)))
            {
                DoorPress(act);
            }
        }
        try
        {
            LookMouseAct(act);
        }
        finally
        {
            pressNow = null;
        }
    }

        int LookReachMs(Point p)
    {
        var beside = false;
        beside = arrowName.Length > 0;
        if (zoneGame != "poe2" || asideOpen.Count > 0 || BossMode || !(BossBarTown(here2Area) || beside) || walkKeys.Any(k => (GetAsyncKeyState(k) & 0x8000) != 0) || !AsideGameRect(out var g))
        {
            return 0;
        }
        double x = p.X - (g.Left + (g.Width / 2.0)), y = p.Y - (g.Top + (0.466 * g.Height));
        var far = Math.Sqrt((x * x) + (y * y)) / g.Height;
        var ms = (int)Math.Min(2600, 450 + (2200 * Math.Max(0, far - 0.06)));
        log.Write(FormattableString.Invariant($"Press: a click {far:0.00} of a screen away, its look in {ms} ms, when he gets there"));
        return ms;
    }

    void LookMouseAct(string act)
    {
        lookPressAt = DateTime.UtcNow;
        if (!AsideGameFront())
        {
            return;
        }
        var desert = LookKind.None;
        if (act == "left down")
        {
            desert = DesertPressed(true);
        }
        if (act.StartsWith("wheel", StringComparison.Ordinal))
        {
            LookAsk(DesertPressed(false), act, 300, push: true);
            gemWheelAt = DateTime.UtcNow;
        }
        if (questAny && act != "left down" && act.EndsWith("down", StringComparison.Ordinal) && !act.StartsWith("wheel", StringComparison.Ordinal))
        {
            QuestLineAgain();
        }
        var p = Cursor.Position;
        var panels = asideOn ? LookKind.Panels : LookKind.None;
        var treeOpen = asideOpen.Contains("open_passive_skills_panel");
        var skillsOpen = LookSkillsNear();

        if (skillsOpen && !treeOpen)
        {

            if (act.StartsWith("wheel", StringComparison.Ordinal) || act == "left down" || act == "left up")
            {
                skillListMovedAt = DateTime.UtcNow;
                if (act.StartsWith("wheel", StringComparison.Ordinal))
                {

                    LookAsk(LookKind.Scroll, act, SkillSettleMs + 50, push: true);
                    LookAsk(LookKind.Scroll, "list stopped", SkillSettleMs + 500, spare: true);
                }
            }
        }
        switch (act)
        {
            case "left down":
            {
                bossPressAt = DateTime.UtcNow;

                if (asideOpen.Count == 0 && AsideGameRect(out var gr) && Math.Abs(p.X - (gr.Left + (gr.Width / 2))) < gr.Height * 0.4 && Math.Abs(p.Y - (gr.Top + (gr.Height / 2))) < gr.Height * 0.4)
                {
                    Post(new { type = "g3click" });
                }
                if (walkKeys.Length > 0) { GuideSkill(); }
                QuestLineAgain();
                supportClickAt = p;
                ScreenUnpause("a click");
                if (treeOpen)
                {
                    FmTreeHide();
                }
                StepAsideCorner(p);
                if (BossClick(act))
                {
                    break;
                }

                if (screenRewardUp && (DateTime.UtcNow - screenRewardUpAt).TotalMinutes > 2)
                {
                    screenRewardUp = false;
                }
                var now = fmSelect2 || screenRewardUp || (DateTime.UtcNow - screenSlainAt).TotalSeconds < 180;

                var hud = !now && asideOpen.Count == 0 && !BossMode && AsideGameRect(out var gh) && p.Y > gh.Top + (0.86 * gh.Height) && Math.Abs(p.X - (gh.Left + (gh.Width / 2))) > 0.25 * gh.Height;

                static bool Held() => (GetAsyncKeyState(1) & 0x8000) != 0;
                Func<bool>? hold = now ? null : treeOpen || skillsOpen || desert != 0 ? Held : null;
                var after = treeOpen ? 120 : skillsOpen ? SkillSettleMs + 50 : desert != 0 ? desertWasSeen ? 300 : 900 : 0;
                if (hold is null && !now && walkKeys.Length == 0 && ArrowSafe)
                {
                    hold = () => ArrowSafe && Held();
                }
                var reach = now || hud || desert != 0 || hold is not null ? 0 : LookReachMs(p);
                LookAsk(panels | desert | (treeOpen ? LookKind.Tree : skillsOpen ? LookKind.Scroll : LookKind.None) | BuffMaybe() | MapMaybe(ask: true) | LookKind.Click | PlusMaybe(treeOpen || asideOpen.Contains("open_passive_skills_panel") ? 0 : 3) | (BossBarOn() ? LookKind.Boss : LookKind.None) | LookSkillsMaybe() | (screenInvEmpty && asideOpen.Contains("open_inventory_panel") ? LookKind.Inv : LookKind.None) | (GemWindow() == "gemcutting" ? LookKind.GemList : LookKind.None) | (fmSelect2 ? LookKind.CharList : LookKind.None), reach > 0 ? act + " to reach it" : act, now ? 20 : Math.Max(400, reach), click: p, hold: hold, after: after,
                    extra: hud ? LookKind.Scroll : LookKind.None);
                if (desert != 0)
                {
                    LookAsk(desert, "the Desert Map or a Waypoint's map?", 2200, spare: true);
                }
                StepAsideWalkLook();
                break;
            }
            case "right down":
                bossPressAt = DateTime.UtcNow;
                GuideSkill();
                if (BossClick(act))
                {
                    break;
                }
                if (treeOpen)
                {
                    FmTreeHide();
                }

                LookAsk(panels | BuffMaybe() | MapMaybe(ask: true) | (BossBarOn() ? LookKind.Boss : LookKind.None), act, 700, extra: asideOpen.Contains("open_inventory_panel") ? LookKind.GemList : LookKind.None);
                break;
            case "middle down":
            case "x down":
                bossPressAt = DateTime.UtcNow;
                GuideSkill();
                if (BossBarOn())
                {
                    LookAsk(LookKind.Boss, act, 60);
                }
                break;
            case "left up":
                break;
            case "wheel up":
            case "wheel down":
                if (GemWindow() == "gemcutting")
                {
                    LookAsk(LookKind.GemList, "wheel in Gemcutting", 250, push: true);
                }
                if (treeOpen)
                {
                    FmTreeHide();
                    LookAsk(LookKind.Tree, "wheel", 250, push: true);
                }
                break;
        }
    }
}
