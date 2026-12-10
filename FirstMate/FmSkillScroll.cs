// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;
using System.Text.Json;

namespace LabMate;

sealed partial class MainForm
{
    volatile bool skillSessionOn;
    string skillNotOpenSaid = "";
    int skillTitleMiss;
    float[]? skillTitleProved;
    bool skillProofBusy;
    bool skillWorking;
    bool skillRetried;
    Rectangle skillBox;
    int skillGameH;
    Rectangle skillBarBox;
    volatile (int Y, string Name)[] skillHoverNamed = [];
    volatile int[] skillHoverRows = [];

    volatile (int Y, string Name)[] skillMarkRows = [];
    DateTime skillMarkRowsAt;
    DateTime skillListMovedAt;
    (int Y, string Name)[]? skillMarkPending;
    internal const int SkillSettleMs = 400;
    readonly Queue<(Bitmap Pic, string Why, int H, DateTime At, DateTime Asked, (bool Top, bool Bottom)? Bar)> skillQueue = new();
    float[]? skillLastSig;
    int skillReads, skillSkipped, skillLooks, skillTextReads;
    volatile FmSkillSockets.Sigs? skillSigs;
    int skillSigsTried;

    readonly List<FmSkillList.Entry> skillOrder = [];
    readonly object skillOrderLock = new();
    string skillOrderWho = "";
    readonly List<(float[] Sig, string Name)> skillIcons = [];

        void SkillSigsWarm()
    {
        if (Interlocked.Exchange(ref skillSigsTried, 1) == 1)
        {
            return;
        }
        _ = Task.Run(() =>
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            var sigs = FmSkillSockets.Sigs.Load(Path.Combine(AppContext.BaseDirectory, "gamedata", "poe2-support-sigs.json"));
            sigs?.AddLearned(SupportLearnedFile);
            skillSigs = sigs;
            log.Write("Skills scroll: support icons " + (sigs is null ? "not found: supports stay unknown" : $"{sigs.Icons.Count} loaded in the background in {sw.ElapsedMilliseconds} ms"));
        });
    }

        void SkillScrollWatch()
    {
        SkillSigsWarm();
        var open = asideOpen.Contains("open_skill_panel");
        if (open && ScreenGame(out var g))
        {
            skillBox = FmSkillSockets.PanelBox(g);
            skillBarBox = FmSkillSockets.BarBox(g);
            skillGameH = g.Height;
        }
        if (open == skillSessionOn)
        {
            return;
        }
        if (open)
        {
            SkillSessionStart();
        }
        else
        {
            SkillSessionEnd();
        }
    }

        void SkillKept(string who)
    {
        NameMet(who);
        lock (skillOrderLock)
        {
            if (who != skillOrderWho)
            {
                skillOrder.Clear();
                skillIcons.Clear();
                skillOrderWho = who;
                SkillOrderLoad(who);
            }
        }
    }

        void SkillKeptTell()
    {
        if (skillSessionOn || string.IsNullOrEmpty(char2Name))
        {
            return;
        }
        SkillKept(char2Name);
        int n;
        lock (skillOrderLock)
        {
            n = skillOrder.Count;
        }
        if (skillKeptTold != char2Name)
        {
            skillKeptTold = char2Name;
            log.Write($"Skills: {n} kept for {char2Name}" + (n > 0 ? " and told to the page" : ""));
        }
        if (n == 0)
        {
            return;
        }
        SkillPost(DateTime.MinValue, "start");
    }

    string skillKeptTold = "";

    void SkillSessionStart()
    {
        if (skillBox.Width < 40 || skillBox.Height < 40)
        {
            return;
        }
        skillMarkRows = [];
        skillMarkPending = null;

        var who = !string.IsNullOrEmpty(char2Name) ? char2Name : split2Tracker.Active?.Character ?? "";
        SkillKept(who);
        skillReads = 0;
        skillSkipped = 0;
        skillLooks = 0;
        skillTextReads = 0;
        skillLastSig = null;
        skillRetried = false;
        skillSessionOn = true;
        log.Write($"Skills scroll: window open at {skillBox.Width}x{skillBox.Height}; a look at once on every wheel click, mouse button and key while it's open"
            + (skillOrder.Count > 0 ? $"; {skillOrder.Count} skills kept for {who}: {string.Join(", ", skillOrder.Select(r => r.Name))}" : ""));
        SkillPost(DateTime.MinValue, "kept");
    }

    void SkillSessionEnd()
    {
        skillSessionOn = false;
        List<FmSkillList.Entry> order;
        List<(float[] Sig, string Name)> iconsKept;
        lock (skillOrderLock)
        {
            order = skillOrder.Select(r => new FmSkillList.Entry { Name = r.Name, Level = r.Level, Socks = r.Socks }).ToList();
            iconsKept = [.. skillIcons];
        }
        var who = skillOrderWho;
        if (who == char2Name)
        {
            PlaySkills(order);
        }
        log.Write($"Skills scroll: window closed after {skillReads} reads ({skillLooks} looks, {skillTextReads} with the names read as text, {skillSkipped} the same as the one before): "
            + (order.Count == 0 ? "no skills seen" : order.Count + " skills: " + string.Join("; ", order.Select(r => r.Name + " " + r.Level + " = " + string.Join(", ", r.Socks)))));
        if (who.Length > 0 && order.Count > 0)
        {
            _ = Task.Run(() =>
            {
                try
                {
                    var file = Path.Combine(Path.GetDirectoryName(settingsFile) ?? ".", "skills-seen.json");
                    var all = File.Exists(file) ? JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(File.ReadAllText(file)) ?? new() : new();
                    all[who] = JsonSerializer.SerializeToElement(new
                    {
                        at = DateTime.Now.ToString("s"),
                        order = order.Select(r => new { name = r.Name, level = r.Level, sockets = r.Socks }),

                        icons = iconsKept.Select(x => new { name = x.Name, sig = x.Sig }),
                    });
                    File.WriteAllText(file, JsonSerializer.Serialize(all));
                }
                catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
                {
                }
            });
        }
    }

        void SkillOrderLoad(string who)
    {
        if (who.Length == 0)
        {
            return;
        }
        try
        {
            var file = Path.Combine(Path.GetDirectoryName(settingsFile) ?? ".", "skills-seen.json");
            if (!File.Exists(file))
            {
                return;
            }
            using var doc = JsonDocument.Parse(File.ReadAllText(file));
            if (!doc.RootElement.TryGetProperty(who, out var me) || !me.TryGetProperty("order", out var order) || order.ValueKind != JsonValueKind.Array)
            {
                return;
            }
            foreach (var r in order.EnumerateArray())
            {
                skillOrder.Add(new FmSkillList.Entry
                {
                    Name = r.GetProperty("name").GetString() ?? "",
                    Level = r.TryGetProperty("level", out var lv) && lv.ValueKind == JsonValueKind.Number ? lv.GetInt32() : 0,
                    Socks = r.TryGetProperty("sockets", out var sk) && sk.ValueKind == JsonValueKind.Array ? sk.EnumerateArray().Select(x => x.GetString() ?? "unknown").ToArray() : [],
                });
            }
            skillOrder.RemoveAll(r => r.Name.Length == 0);
            if (me.TryGetProperty("icons", out var ic) && ic.ValueKind == JsonValueKind.Array)
            {
                foreach (var x in ic.EnumerateArray())
                {
                    var n = x.GetProperty("name").GetString() ?? "";
                    var sig = x.GetProperty("sig").EnumerateArray().Select(v => v.GetSingle()).ToArray();
                    if (n.Length > 0 && sig.Length > 0)
                    {
                        skillIcons.Add((sig, n));
                    }
                }
            }
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException or KeyNotFoundException or InvalidOperationException or FormatException)
        {
        }
    }

        void SkillsWinCheck(string why, DateTime asked)
    {
        if (skillSessionOn)
        {
            SkillLook(why, asked);
            return;
        }
        if (!ScreenGame(out var g))
        {
            return;
        }
        var h = g.Height;
        if (LookCut(FmSkillSockets.PanelBox(g)) is not { } pic)
        {
            return;
        }
        var titlePic = LookCut(FmSkillSockets.TitleBox(g));
        var treeUp = asideOpen.Contains("open_passive_skills_panel");
        var words7 = WindowNow('S', g);
        _ = Task.Run(async () =>
        {
            int n;
            var gold = titlePic is null ? 0 : FmSkillSockets.TitleGold(titlePic);
            var proof = "";
            float[]? plate = null;
            var pri = Thread.CurrentThread.Priority;
            try
            {
                Thread.CurrentThread.Priority = ThreadPriority.BelowNormal;
                n = FmSkillSockets.WindowRows(pic, h);
            }
            catch (Exception e) when (e is ArgumentException or InvalidOperationException or ExternalException)
            {
                n = 0;
            }
            finally
            {
                Thread.CurrentThread.Priority = pri;
            }

            try
            {
                if (gold >= FmSkillSockets.TitleGoldMin && !treeUp && titlePic is not null)
                {

                    var words = words7 >= FmWindowSigns.Open('S') ? "SKILLS" : await FmScreenRead.PlateWords(titlePic);
                    if (words == "SKILLS" && words7 < FmWindowSigns.Gone)
                    {
                        log.Write($"Windows: the plate reads SKILLS, its picture says {Num(words7)}");
                    }
                    if (words == "SKILLS")
                    {
                        proof = "the title reads SKILLS";
                        plate = SkillSig(titlePic);
                    }
                    else if (n > 0 && (words.Length < 4 || !SkillOtherPlate(words)))
                    {
                        using var namePic = FmScreenRead.Cut(pic, FmSkillSockets.SkillsInPanel(h));
                        var named = (await FmScreenRead.ReadSkillsAt(namePic, h, needTitle: false) ?? []).Select(t => SkillCanon(t.Name)).FirstOrDefault(x => x is not null);
                        proof = named is null ? "" : "a skill's name is there: " + named;
                    }
                    skillPlateSaid = words;
                }
            }
            catch (Exception e) when (e is COMException or ArgumentException or InvalidOperationException)
            {
            }
            finally
            {
                titlePic?.Dispose();
                pic.Dispose();
            }
            try
            {
                BeginInvoke(() =>
                {
                    if (proof.Length > 0)
                    {
                        skillTitleProved = plate;
                    }
                    SkillsWinSeen(n, why, gold, proof);
                    if ((n > 0 || plate is not null) && skillSessionOn)
                    {
                        SkillLook("open", asked);
                    }
                });
            }
            catch (InvalidOperationException)
            {
            }
        });
    }

        void SkillsWinSeen(int rows, string why, double gold = 1, string proof = "")
    {

        var tree = asideOpen.Contains("open_passive_skills_panel");
        var titled = gold >= FmSkillSockets.TitleGoldMin;

        var open = titled && !tree && proof.Length > 0;
        if (rows > 0 && !open)
        {
            var no = tree ? "the passive tree is open" : !titled ? $"no Skills title plate (gold {gold:0.00})" : $"no proof it's the Skills window (the title reads \"{ScreenWords(skillPlateSaid)}\", no skill name read)";
            if (no != skillNotOpenSaid)
            {
                skillNotOpenSaid = no;
                log.Write($"Skills window: not open: {rows} socket-like rows but {no} ({why})");
            }
        }
        else if (open)
        {
            skillNotOpenSaid = "";
        }
        var was = asideOpen.Contains("open_skill_panel");
        if (open == was)
        {
            return;
        }
        if (open)
        {
            asideOpen.Add("open_skill_panel");
        }
        else
        {
            asideOpen.Remove("open_skill_panel");
            asideByKey.Remove("open_skill_panel");
        }
        log.Write($"Skills window: {(open ? "open" : "closed")} on screen ({rows} socket rows{(open ? "; proof: " + proof : "")}; {why})");
        StepAsideUpdate("Skills window " + (open ? "seen" : "gone") + " on screen");
    }

    volatile string skillPlateSaid = "";
    volatile bool skillTitleUp;
    string skillOdd = "";

    static bool SkillOtherPlate(string words) => words.Contains("STASH") || words.Contains("CHARACTER") || words.Contains("OPTIONS") || words.Contains("ALTAR") || words.Contains("GEMCUT");

        void SkillPlateAgain(Bitmap title, string why)
    {
        if (skillProofBusy)
        {
            title.Dispose();
            return;
        }
        skillProofBusy = true;
        _ = Task.Run(async () =>
        {
            var words = "";
            float[]? plate = null;
            try
            {
                words = await FmScreenRead.PlateWords(title);
                plate = SkillSig(title);
            }
            catch (Exception e) when (e is COMException or ArgumentException or InvalidOperationException)
            {
            }
            finally
            {
                title.Dispose();
            }
            try
            {
                BeginInvoke(() =>
                {
                    skillProofBusy = false;
                    if (words == "SKILLS")
                    {
                        skillTitleProved = plate;
                    }
                    else if (words.Length >= 4 && skillSessionOn && gemFadeBox is null)
                    {
                        SkillsWinSeen(0, $"{why}: the title now reads \"{ScreenWords(words)}\"");
                    }
                });
            }
            catch (InvalidOperationException)
            {
            }
        });
    }

        void SkillLook(string why, DateTime asked)
    {
        if (!skillSessionOn || skillBox.Width < 40 || skillBox.Height < 40)
        {
            return;
        }
        if (CaptureGuard.NoHide && CaptureGuard.Covered(skillBox))
        {
            FmCoveredSay("the Skills window's list");
            return;
        }
        if (asideOpen.Contains("open_passive_skills_panel"))
        {
            SkillsWinSeen(0, why + ": the passive tree is open");
            return;
        }
        if (ScreenGame(out var tg) && LookCut(FmSkillSockets.TitleBox(tg)) is { } tp)
        {
            double gold;
            using (tp)
            {
                gold = FmSkillSockets.TitleGold(tp);
                skillTitleUp = gold >= FmSkillSockets.TitleGoldMin && skillTitleProved is not null && SkillSame(SkillSig(tp), skillTitleProved);
                if (gold >= FmSkillSockets.TitleGoldMin && !skillTitleUp)
                {
                    SkillPlateAgain(new Bitmap(tp), why);
                }
            }

            if (gold < FmSkillSockets.TitleGoldMin && gemFadeBox is null && ++skillTitleMiss >= 2)
            {
                skillTitleMiss = 0;
                SkillsWinSeen(0, why + $": the Skills title plate is gone (gold {gold:0.00}, two looks)");
                return;
            }
            if (gold >= FmSkillSockets.TitleGoldMin)
            {
                skillTitleMiss = 0;
            }
        }
        if (LookCut(skillBox, raw: true) is not { } pic)
        {
            return;
        }
        skillLooks++;
        var sig = SkillSig(pic);
        if (why != "open" && skillLastSig is not null && SkillSame(sig, skillLastSig))
        {
            if ((DateTime.UtcNow - skillListMovedAt).TotalMilliseconds >= SkillSettleMs && skillMarkRowsAt < skillListMovedAt.AddMilliseconds(SkillSettleMs)
                && skillMarkPending is { } waiting)
            {
                skillMarkRows = waiting;
                skillMarkRowsAt = DateTime.UtcNow;
            }
            skillSkipped++;
            pic.Dispose();
            return;
        }
        skillLastSig = sig;

        (bool Top, bool Bottom)? bar = null;
        if (LookCut(skillBarBox) is { } barPic)
        {
            using (barPic)
            {
                bar = FmSkillSockets.Thumb(barPic, skillGameH);
            }
        }
        lock (skillQueue)
        {

            while (skillQueue.Count > 0)
            {
                skillQueue.Dequeue().Pic.Dispose();
            }
            skillQueue.Enqueue((pic, why, skillGameH, DateTime.Now, asked, bar));
        }
        SkillPump();
    }

    static bool SkillSame(float[] a, float[] b)
    {
        var d = a.Zip(b, (x, y) => Math.Abs(x - y)).ToArray();
        return d.Average() < 2.0 && d.Max() < 25;
    }

    void SkillPump()
    {
        lock (skillQueue)
        {
            if (skillWorking || skillQueue.Count == 0)
            {
                return;
            }
            skillWorking = true;
        }
        _ = Task.Run(async () =>
        {
            Thread.CurrentThread.Priority = ThreadPriority.BelowNormal;
            for (;;)
            {
                (Bitmap Pic, string Why, int H, DateTime At, DateTime Asked, (bool Top, bool Bottom)? Bar) job;
                lock (skillQueue)
                {
                    if (skillQueue.Count == 0)
                    {
                        skillWorking = false;
                        Thread.CurrentThread.Priority = ThreadPriority.Normal;
                        return;
                    }
                    job = skillQueue.Dequeue();
                }
                try
                {
                    await SkillRead(job.Pic, job.Why, job.H, job.At, job.Asked, job.Bar);
                }
                catch (Exception e) when (e is COMException or ArgumentException or InvalidOperationException or UnauthorizedAccessException or IOException)
                {
                    log.Write("Skills scroll: a read failed (" + e.GetType().Name + ")");
                }
                finally
                {
                    job.Pic.Dispose();
                }
            }
        });
    }

    static float[] SkillSig(Bitmap b)
    {
        using var s = new Bitmap(b, 32, 48);
        var v = new float[32 * 48];
        for (var y = 0; y < 48; y++)
        {
            for (var x = 0; x < 32; x++)
            {
                var c = s.GetPixel(x, y);
                v[(y * 32) + x] = (c.R + c.G + c.B) / 3f;
            }
        }
        return v;
    }

    static string SockSay(FmSkillSockets.Socket s) => s.Kind switch
    {
        FmSkillSockets.Kind.Empty => "empty",
        FmSkillSockets.Kind.Locked => "locked",
        FmSkillSockets.Kind.Filled when s.Names is { Length: > 0 } nm => FmSkillSockets.FamilyName(nm),
        _ => "unknown",
    };

    async Task SkillRead(Bitmap pic, string why, int h, DateTime at, DateTime asked, (bool Top, bool Bottom)? bar)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();

        var rows = FmSkillSockets.Read(pic, h, skillSigs);
        var real = rows.Where(r => r.Sockets.Any(x => x.Kind != FmSkillSockets.Kind.Locked)).ToList();

        if (hdrGain > 1 && !real.Any(r => r.Sockets.Any(x => x.Kind is FmSkillSockets.Kind.Empty or FmSkillSockets.Kind.Filled)))
        {
            real.Clear();
        }
        skillHoverRows = [.. rows.Select(r => skillBox.Top + r.Y)];
        if (real.Count == 0 && skillTitleUp)
        {
            log.Write($"Skills scroll: read {why}: no socket rows, but the title still reads SKILLS: the window stays open ({rows.Count} empty slots)");
            skillLastSig = null;
            return;
        }
        if (real.Count == 0)
        {
            log.Write($"Skills scroll: read {why}: no socket rows, the window has closed ({sw.ElapsedMilliseconds} ms)");
            try
            {
                BeginInvoke(() => SkillsWinSeen(0, "a list read found no rows"));
            }
            catch (InvalidOperationException)
            {
            }
            return;
        }
        skillReads++;
        HdrSeen(FmSkillSockets.GainOf(pic, h));
        SupportLearnCheck(pic, h, rows, why);

        var sigs = FmSkillSockets.IconSigs(pic, h, real);
        var byIcon = new string?[real.Count];
        List<(float[] Sig, string Name)> icons;
        lock (skillOrderLock)
        {
            icons = [.. skillIcons];
        }
        for (var i = 0; i < real.Count; i++)
        {
            if (sigs[i] is not { } s || icons.Count == 0)
            {
                continue;
            }
            var best = icons.Select(x => (x.Name, D: FmSkillSockets.IconDiff(s, x.Sig))).OrderBy(x => x.D).ToList();
            var other = best.FirstOrDefault(x => !string.Equals(x.Name, best[0].Name, StringComparison.OrdinalIgnoreCase));
            if (best[0].D < 9 && (other.Name is null || other.D - best[0].D > 6))
            {
                byIcon[i] = best[0].Name;
            }
        }

        if (real.Any(r => r.Sockets.Count(x => x.Kind != FmSkillSockets.Kind.Locked) >= 3 && r.Sockets.Where(x => x.Kind != FmSkillSockets.Kind.Locked).All(x => x.Kind == FmSkillSockets.Kind.Unknown)))
        {
            log.Write($"Skills scroll: read {why}: the game's tooltip covers the list: nothing changed ({sw.ElapsedMilliseconds} ms)");
            return;
        }
        var whole = Enumerable.Range(0, real.Count).Where(i => sigs[i] is not null).ToList();

        bool Covered(int i) => real[i].Sockets.Where(x => x.Kind != FmSkillSockets.Kind.Locked).All(x => x.Kind == FmSkillSockets.Kind.Unknown);
        var unknownMiddle = whole.Any(i => byIcon[i] is null && i < whole[^1] && !Covered(i));
        var needText = whole.Count == 0 || unknownMiddle || byIcon.All(n => n is null) || skillReads % 6 == 1;
        var names = (string?[])byIcon.Clone();
        var levels = new int[real.Count];
        bool atTop;
        if (!needText)
        {

            atTop = bar?.Top == true;
            if (!SkillMerge(real, names, levels, atTop, bar?.Bottom == true || FmSkillList.EndShows(rows, real), why, h, rows, pic, at))
            {
                return;
            }
            SkillPost(asked, why);
            SkillMarkRowsSet(real, names, sigs, at, why);
            log.Write($"Skills scroll: read {why} #{skillReads} by icon in {sw.ElapsedMilliseconds} ms{SkillPressSay(asked)}: "
                + SkillSay(real, names) + BarSay(bar));
            return;
        }

        skillTextReads++;
        using var namePic = FmScreenRead.Cut(pic, FmSkillSockets.SkillsInPanel(h));
        var text = await FmScreenRead.ReadSkillsAt(namePic, h, needTitle: false) ?? [];
        var known = text.Select(t => (Name: SkillCanon(t.Name), t.Level, t.Y)).Where(t => t.Name is not null).Select(t => (Name: t.Name!, t.Level, t.Y)).ToList();
        for (var i = 0; i < real.Count; i++)
        {
            var r = real[i];
            var match = known.Where(s => s.Y < r.Y && FmSkillList.NameOver(r.Y - s.Y, h) && !rows.Any(o => o.Y > s.Y && o.Y < r.Y))
                .OrderByDescending(s => s.Y).FirstOrDefault();
            if (match.Name is null)
            {
                continue;
            }
            names[i] = match.Name;
            levels[i] = match.Level;

            if (sigs[i] is { } s && Enumerable.Range(0, 5).Any(n => Math.Abs(r.Y - match.Y - ((0.052 + (n * FmSkillList.CommandGap)) * h)) < 0.012 * h))
            {
                lock (skillOrderLock)
                {
                    skillIcons.RemoveAll(x => string.Equals(x.Name, match.Name, StringComparison.OrdinalIgnoreCase) && FmSkillSockets.IconDiff(x.Sig, s) < 9);
                    skillIcons.Add((s, match.Name));
                    if (skillIcons.Count(x => string.Equals(x.Name, match.Name, StringComparison.OrdinalIgnoreCase)) > 3)
                    {
                        skillIcons.Remove(skillIcons.First(x => string.Equals(x.Name, match.Name, StringComparison.OrdinalIgnoreCase)));
                    }
                }
            }
        }
        if (names.All(n => n is null))
        {
            log.Write($"Skills scroll: read {why}: socket rows but no names read ({sw.ElapsedMilliseconds} ms)");
            skillLastSig = null;
            if (!skillRetried)
            {
                skillRetried = true;
                try
                {
                    BeginInvoke(() => LookAsk(LookKind.Scroll, "retry", 300));
                }
                catch (InvalidOperationException)
                {
                }
            }
            return;
        }
        skillRetried = false;
        atTop = bar?.Top == true;
        if (!SkillMerge(real, names, levels, atTop, bar?.Bottom == true || FmSkillList.EndShows(rows, real), why, h, rows, pic, at))
        {
            return;
        }
        SkillPost(asked, why);
        SkillMarkRowsSet(real, names, sigs, at, why);
        int iconsKnown;
        lock (skillOrderLock)
        {
            iconsKnown = skillIcons.Count;
        }
        log.Write($"Skills scroll: read {why} #{skillReads} with the names as text in {sw.ElapsedMilliseconds} ms{SkillPressSay(asked)}: "
            + SkillSay(real, names) + BarSay(bar) + $"; {iconsKnown} icons known");
    }

        void SkillMarkRowsSet(List<FmSkillSockets.Row> real, string?[] names, List<float[]?> sigs, DateTime at, string why)
    {
        List<(float[] Sig, string Name)> icons;
        lock (skillOrderLock)
        {
            icons = [.. skillIcons];
        }
        var ok = new List<(int Y, string Name)>();
        for (var i = 0; i < real.Count; i++)
        {
            if (names[i] is not { Length: > 0 } n || sigs[i] is not { } s)
            {
                continue;
            }
            if (icons.Any(x => string.Equals(x.Name, n, StringComparison.OrdinalIgnoreCase) && FmSkillSockets.IconDiff(s, x.Sig) < 9))
            {
                ok.Add((skillBox.Top + real[i].Y, n));
            }
        }
        var taken = at.ToUniversalTime();
        skillMarkPending = [.. ok];
        if ((taken - skillListMovedAt).TotalMilliseconds >= SkillSettleMs)
        {
            skillMarkRows = [.. ok];
            skillMarkRowsAt = taken;
        }
        else
        {
            log.Write($"Skills marks: read {why} was taken while the list was still moving: the marks wait for the look after it stops");
        }
    }

    static string SkillPressSay(DateTime asked) => asked == DateTime.MinValue ? "" : $", {(DateTime.UtcNow - asked).TotalMilliseconds:0} ms from the press to the redraw";

    static string SkillSay(List<FmSkillSockets.Row> real, string?[] names) =>
        string.Join(" | ", real.Select((r, i) => (names[i] ?? "(not named)") + ": " + string.Join(", ", r.Sockets.Select(FmSkillSockets.Say).Where(x => x != "locked"))));

    static string BarSay((bool Top, bool Bottom)? bar) => bar is not { } b ? "; no scroll bar seen" : b.Top ? "; the list's top" : b.Bottom ? "; the list's end" : "";

    bool SkillMerge(List<FmSkillSockets.Row> real, string?[] names, int[] levels, bool atTop, bool atEnd, string why, int h, List<FmSkillSockets.Row> all, Bitmap pic, DateTime at)
    {
        skillHoverNamed = [.. real.Select((r, i) => (skillBox.Top + r.Y, names[i] ?? ""))];
        bool ok, again;
        lock (skillOrderLock)
        {

            var shows = atTop + SkillSay(real, names);
            var clear = skillTitleUp && gemFadeBox is null;
            var sure = clear && shows == skillOdd;
            var before = string.Join(", ", skillOrder.Select(r => r.Name));
            ok = FmSkillList.Merge(skillOrder, real, names, levels, atTop, atEnd, h, all, sure);
            var odd = !ok || (atTop && names[0] is null);
            if (ok && sure)
            {
                var after = string.Join(", ", skillOrder.Select(r => r.Name));
                if (after != before)
                {
                    log.Write($"Skills scroll: the kept list didn't fit the screen, put right after two looks that agree: kept {before}; now {after}");
                }
            }
            again = odd && clear && shows != skillOdd;
            skillOdd = odd ? shows : "";
        }
        if (again)
        {
            skillLastSig = null;
            try
            {
                BeginInvoke(() => LookAsk(LookKind.Scroll, "check", 300));
            }
            catch (InvalidOperationException)
            {
            }
        }
        if (!ok)
        {
            log.Write($"Skills scroll: read {why}: not taken (a row hidden, or a locked socket not read; title {(skillTitleUp ? "up" : "not sure")}, tooltip {(gemFadeBox is null ? "none" : "up")}), rows at {string.Join(" ", all.Select(r => r.Y))}: nothing changed; " + SkillSay(real, names));
        }
        return ok;
    }

        void SkillPost(DateTime asked, string why)
    {
        List<FmSkillList.Entry> order;
        lock (skillOrderLock)
        {

            order = skillOrder.Select(r => new FmSkillList.Entry { Name = r.Name, Level = r.Level, Socks = [.. r.Socks.Select(x => x == "filled" ? "unknown" : x)] }).ToList();
        }
        var seen = order.Select(g => new { name = g.Name, level = g.Level }).ToList();
        var sockets = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
        foreach (var r in order)
        {
            sockets.TryAdd(r.Name, r.Socks);
        }
        var lift = SkillLift(skillOrderWho, order.Select(r => (r.Name, r.Level)).ToList());
        var names = order.Select(r => r.Name).ToList();
        var rowSocks = order.Select(r => r.Socks).ToList();
        try
        {
            BeginInvoke(() => Post(new { type = "g3skills", live = ScreenSkillLive, skills = seen, lift, sockets, order = names, rowSocks, why }));
        }
        catch (InvalidOperationException)
        {
        }
    }

        static string? SkillCanon(string name)
    {
        var known = SkillNames.Value;
        var l = PlannerLetters(name);
        if (known.Count == 0)
        {
            return name;
        }
        if (known.TryGetValue(l, out var exact))
        {
            return exact;
        }
        if (l.Length >= 5)
        {
            var holding = known.Where(k => k.Key.Contains(l, StringComparison.Ordinal)).Take(2).ToList();
            if (holding.Count == 1)
            {
                return holding[0].Value;
            }
        }
        if (l.Length >= 6)
        {
            var near = known.Where(k => k.Key.Length == l.Length && k.Key.Zip(l).Count(p => p.First != p.Second) <= 1).Take(2).ToList();
            if (near.Count == 1)
            {
                return near[0].Value;
            }
        }
        return null;
    }

    static readonly Lazy<Dictionary<string, string>> SkillNames = new(() =>
    {
        var out_ = new Dictionary<string, string>(StringComparer.Ordinal);
        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "gamedata", "poe2-skill-names.json")));
            foreach (var n in doc.RootElement.GetProperty("names").EnumerateArray())
            {
                if (n.GetString() is { Length: > 0 } s)
                {
                    out_.TryAdd(PlannerLetters(s), s);
                }
            }
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException or KeyNotFoundException or InvalidOperationException)
        {

        }
        return out_;
    });

}
