// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace LabMate;

sealed partial class MainForm
{
    string treeNext = "", treeNextName = "";
    int treePoints = 1;
    string[] treeTaken = [];
    string[] treePlan = [];
    static TreeData? tree2;
    TreeRingForm? treeRing;
    System.Windows.Forms.Timer? treeTimer;
    bool treeBusy;
    string treeSaid = "";
    double treeLastScale;
    (int, int) treeSaidAt;
    int treeMisses, treeSeq;

    void FmTreeFromPage(JsonElement m)
    {
        var next = m.TryGetProperty("next", out var n) && n.ValueKind == JsonValueKind.String ? n.GetString() ?? "" : "";
        var name = m.TryGetProperty("name", out var nm) && nm.ValueKind == JsonValueKind.String ? nm.GetString() ?? "" : "";
        var taken = m.TryGetProperty("taken", out var t) && t.ValueKind == JsonValueKind.Array
            ? [.. t.EnumerateArray().Where(x => x.ValueKind == JsonValueKind.String).Select(x => x.GetString() ?? "").Where(x => x != "")]
            : Array.Empty<string>();
        treePlan = m.TryGetProperty("plan", out var pl) && pl.ValueKind == JsonValueKind.Array
            ? [.. pl.EnumerateArray().Where(x => x.ValueKind == JsonValueKind.String).Select(x => x.GetString() ?? "").Where(x => x != "")]
            : Array.Empty<string>();
        if (next != treeNext)
        {
            log.Write("Passive ring: next node " + (next == "" ? "none (no build order, or all taken)" : next + " (" + name + ")") + ", " + taken.Length + " taken");
        }
        var pts = m.TryGetProperty("points", out var pp) && pp.ValueKind == JsonValueKind.Number ? pp.GetInt32() : 1;
        if (pts != treePoints)
        {
            log.Write("Passive ring: " + pts + " unspent point" + (pts == 1 ? "" : "s"));
        }
        treePoints = pts;
        treeNext = next;
        treeNextName = name;
        treeTaken = taken;
        if (treeTimer is null)
        {

            treeTimer = new System.Windows.Forms.Timer { Interval = 250 };
            treeTimer.Tick += (_, _) =>
            {
                if (treeRing is { Visible: true } && (!asideOpen.Contains("open_passive_skills_panel") || !AsideGameFront()))
                {
                    FmTreeHide();
                }
            };
            treeTimer.Start();
            FormClosed += (_, _) => { treeTimer?.Dispose(); treeRing?.Dispose(); };
        }
    }

    void FmTreeSay(string what)
    {
        if (what != treeSaid)
        {
            treeSaid = what;
            log.Write("Passive ring: " + what);
        }
    }

    void FmTreeHide()
    {
        treeSeq++;
        treeMisses = 0;
        if (treeRing is { Visible: true })
        {
            treeRing.Hide();
        }
    }

    void FmTreeTick()
    {

        var ringWhy = FmOverlayRules.WhyNot("passive ring", new FmOverlayRules.State
        {
            Front = AsideGameFront(),
            Loading = LoadingHides,
            EscMenu = screenPausedAt is not null,
            Death = DeathScreenUp,
            Tree = asideOpen.Contains("open_passive_skills_panel"),
        });
        if (ringWhy is not null || !AsideGameRect(out var g))
        {
            if (ringWhy is not null && treeRing is { Visible: true })
            {
                log.Write("Passive ring: hidden (" + ringWhy + ")");
            }
            FmTreeHide();
            if (treeSaid != "" && !treeSaid.StartsWith("waiting", StringComparison.Ordinal))
            {
                FmTreeSay("waiting for the passive tree");
            }
            return;
        }
        if (treeNext == "")
        {
            FmTreeHide();
            FmTreeSay("tree open, no next node to ring");
            return;
        }
        if (treePoints <= 0)
        {
            FmTreeHide();
            FmTreeSay("tree open, no unspent points: no ring");
            return;
        }
        var r = (double)g.Width / g.Height;

        if (r < 1.55 || r > 2.45 || g.Height < 1440)
        {
            FmTreeHide();
            FmTreeSay($"off at {g.Width}x{g.Height}: tested at 1440 high and 4K (16:9, 16:10, 21:9) only, smaller screens need a real tree picture first");
            return;
        }
        if (treeBusy)
        {
            return;
        }
        var tree = FmTree2();
        if (tree is null || !tree.Index.TryGetValue(treeNext, out var nextI))
        {
            FmTreeHide();
            FmTreeSay("the tree's layout has no node " + treeNext);
            return;
        }
        var nextAt = tree.Pos[nextI];
        var taken = treeTaken.Where(tree.Index.ContainsKey).Select(k => tree.Index[k]).Take(60).ToArray();
        var plan = taken.Concat(treePlan.Where(tree.Index.ContainsKey).Select(k => tree.Index[k])).Distinct().Take(60).ToArray();
        if (plan.Length < 2)
        {
            FmTreeHide();
            FmTreeSay("tree open, fewer than 2 taken or planned nodes known: can't place the view");
            return;
        }

        if (WindowNow('R', g) is var plate and < FmWindowSigns.Gone)
        {
            FmTreeHide();
            FmTreeSay($"no tree in this picture (its plate {Num(plate)}): no ring");
            return;
        }
        if (LookCut(g, raw: true) is not { } shot)
        {
            return;
        }
        treeBusy = true;
        var want = treeNext;
        var seq = treeSeq;
        _ = Task.Run(() =>
        {
            TreeFit? fit = null;
            try
            {
                Thread.CurrentThread.Priority = ThreadPriority.BelowNormal;

                if (plan.Length > taken.Length)
                {
                    fit = TreeFitView(shot, plan, tree);
                }

                if (fit is null && taken.Length >= 6)
                {
                    fit = TreeFitView(shot, taken, tree);
                }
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
                    treeBusy = false;
                    if (seq != treeSeq)
                    {
                        return;
                    }
                    if (want != treeNext || !asideOpen.Contains("open_passive_skills_panel") || !AsideGameFront())
                    {
                        FmTreeHide();
                        return;
                    }
                    if (fit is not { } f)
                    {

                        if (treeRing is { Visible: true } && treeMisses < 2)
                        {
                            treeMisses++;
                            log.Write($"Passive ring: look {treeMisses} of 2 found no fit, ring kept where it was");
                            return;
                        }
                        treeMisses = 0;
                        FmTreeHide();
                        FmTreeSay(taken.Length < 6 && plan.Length <= taken.Length
                            ? "tree open, only " + taken.Length + " taken nodes and no build path known: no ring"
                            : "tree open, the build's nodes aren't on screen (or the path isn't loaded in the game's planner): no ring");
                        return;
                    }
                    treeMisses = 0;
                    var x = g.Left + f.Ox + (nextAt.X * f.Scale);
                    var y = g.Top + f.Oy + (nextAt.Y * f.Scale);
                    var rad = Math.Max(12, 52 * f.Scale);
                    if (x < g.Left - rad || y < g.Top - rad || x > g.Right + rad || y > g.Bottom + rad)
                    {
                        FmTreeHide();
                        FmTreeSay($"next node {want} is off screen (dragged away): no ring");
                        return;
                    }

                    if (f.Hits < 8 || f.Hits < 0.6 * f.Seen)
                    {
                        FmTreeHide();
                        FmTreeSay($"tree open, only {f.Hits} of {f.Seen} nodes on screen matched: no ring");
                        return;
                    }
                    treeRing ??= new TreeRingForm();
                    treeRing.ShowAt((int)Math.Round(x), (int)Math.Round(y), (int)Math.Round(rad));
                    if (Math.Abs(f.Scale - treeLastScale) > 0.01 || !treeSaid.StartsWith("ring on", StringComparison.Ordinal) || treeSaidAt != ((int)x / 8, (int)y / 8))
                    {
                        treeLastScale = f.Scale;
                        treeSaidAt = ((int)x / 8, (int)y / 8);
                        FmTreeSay($"ring on {want} ({treeNextName}) at {(int)x},{(int)y} (in the game {(int)(x - g.Left)},{(int)(y - g.Top)}), radius {(int)rad}, game {g.Width}x{g.Height} at {g.Left},{g.Top}, zoom {f.Scale:0.000} px per tree unit, view {f.Ox:0},{f.Oy:0}, {f.Hits} of {f.Seen} nodes on screen matched, {(plan.Length > taken.Length ? "by the build path" : "by taken nodes")}");
                    }
                });
            }
            catch (InvalidOperationException)
            {

            }
        });
    }

    internal sealed record TreeData(Dictionary<string, int> Index, PointF[] Pos, int[][] Adj);

    internal static TreeData? FmTree2(string? path = null)
    {
        if (tree2 is not null && path is null)
        {
            return tree2;
        }
        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(path ?? Path.Combine(AppContext.BaseDirectory, "gamedata", "tree2-0_5.json")));
            var index = new Dictionary<string, int>();
            var pos = new List<PointF>();
            var byGraph = new Dictionary<int, int>();
            foreach (var p in doc.RootElement.GetProperty("nodes").EnumerateObject())
            {
                byGraph[p.Value[2].GetInt32()] = pos.Count;
                index[p.Name] = pos.Count;
                pos.Add(new PointF(p.Value[0].GetSingle(), p.Value[1].GetSingle()));
            }
            var adj = new List<int>[pos.Count];
            for (var i = 0; i < adj.Length; i++)
            {
                adj[i] = [];
            }
            foreach (var e in doc.RootElement.GetProperty("edges").EnumerateArray())
            {
                if (byGraph.TryGetValue(e[0].GetInt32(), out var a) && byGraph.TryGetValue(e[1].GetInt32(), out var b))
                {
                    adj[a].Add(b);
                    adj[b].Add(a);
                }
            }
            var t = new TreeData(index, [.. pos], [.. adj.Select(x => x.ToArray())]);
            if (path is null)
            {
                tree2 = t;
            }
            return t;
        }
        catch (Exception e) when (e is IOException or JsonException or KeyNotFoundException or InvalidOperationException or UnauthorizedAccessException or IndexOutOfRangeException)
        {
            return null;
        }
    }

    internal readonly record struct TreeFit(double Scale, double Ox, double Oy, int Hits, int Seen);

        internal static TreeFit? TreeFitView(Bitmap shot, int[] takenI, TreeData tree)
    {

        if (shot.Height == 1440)
        {
            return TreeFitAt1440(shot, takenI, tree);
        }
        var k = 1440.0 / shot.Height;
        using var big = new Bitmap(Math.Max(1, (int)Math.Round(shot.Width * k)), 1440, PixelFormat.Format24bppRgb);
        using (var g = Graphics.FromImage(big))
        {
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.Bilinear;
            g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
            g.DrawImage(shot, 0, 0, big.Width, big.Height);
        }
        return TreeFitAt1440(big, takenI, tree) is { } f ? f with { Scale = f.Scale / k, Ox = f.Ox / k, Oy = f.Oy / k } : null;
    }

    static TreeFit? TreeFitAt1440(Bitmap shot, int[] takenI, TreeData tree)
    {
        int W = shot.Width, H = shot.Height;
        var mask = new byte[W * H];
        var bd = shot.LockBits(new Rectangle(0, 0, W, H), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
        try
        {
            var row = new byte[bd.Stride];
            for (var y = 0; y < H; y++)
            {
                Marshal.Copy(bd.Scan0 + (y * bd.Stride), row, 0, bd.Stride);
                for (var x = 0; x < W; x++)
                {
                    int b = row[x * 3], gr = row[(x * 3) + 1], r = row[(x * 3) + 2];

                    if (r < 70 && gr > 70 && b > 85 && gr > r + 50 && b > r + 60 && b * 10 <= gr * 16 && gr * 10 <= b * 12 && !(y > H * 0.70 && (x < H * 0.24 || x > W - (H * 0.24))))
                    {
                        mask[(y * W) + x] = 1;
                    }
                }
            }
        }
        finally
        {
            shot.UnlockBits(bd);
        }
        var taken = takenI.Select(i => tree.Pos[i]).ToArray();

        const int D = 8;
        int w2 = W / D, h2 = H / D;
        var grid = new int[w2 * h2];
        for (var cy = 0; cy < h2; cy++)
        {
            for (var cx = 0; cx < w2; cx++)
            {
                var s = 0;
                for (var yy = 0; yy < D; yy++)
                {
                    var o = ((cy * D) + yy) * W + (cx * D);
                    for (var xx = 0; xx < D; xx++)
                    {
                        s += mask[o + xx];
                    }
                }
                grid[(cy * w2) + cx] = Math.Min(s, 4);
            }
        }
        var cells = new List<(int X, int Y, int M)>();
        for (var k = 0; k < grid.Length; k++)
        {
            if (grid[k] > 0)
            {
                cells.Add((k % w2, k / w2, grid[k]));
            }
        }
        if (cells.Count < 3)
        {
            return null;
        }
        var hf = H / 1440.0;
        int aw = w2 * 3, ah = h2 * 3;
        var acc = new int[aw * ah];
        var cx0 = taken.Average(p => p.X);
        var cy0 = taken.Average(p => p.Y);
        var cands = new List<(int V, double S, int Tx, int Ty)>();
        for (var i = 0; i < 140; i++)
        {

            var s = hf * Math.Exp(Math.Log(0.06) + ((Math.Log(1.3) - Math.Log(0.06)) * i / 139.0));
            Array.Clear(acc);
            var rel = taken.Select(p => ((int)Math.Round((p.X - cx0) * s / D), (int)Math.Round((p.Y - cy0) * s / D))).Distinct().ToArray();
            foreach (var (x, y, m) in cells)
            {
                foreach (var (rx, ry) in rel)
                {
                    int tx = x - rx + w2, ty = y - ry + h2;
                    if ((uint)tx < (uint)aw && (uint)ty < (uint)ah)
                    {
                        acc[(ty * aw) + tx] += m;
                    }
                }
            }
            int bk = 0;
            for (var k = 1; k < acc.Length; k++)
            {
                if (acc[k] > acc[bk])
                {
                    bk = k;
                }
            }
            cands.Add((acc[bk], s, bk % aw, bk / aw));
        }
        var ii = new int[(W + 1) * (H + 1)];
        for (var y = 0; y < H; y++)
        {
            var run = 0;
            for (var x = 0; x < W; x++)
            {
                run += mask[(y * W) + x];
                ii[((y + 1) * (W + 1)) + x + 1] = ii[(y * (W + 1)) + x + 1] + run;
            }
        }
        int Box(double x, double y, double rr)
        {
            int x0 = Math.Max(0, (int)(x - rr)), x1 = Math.Min(W, (int)(x + rr)), y0 = Math.Max(0, (int)(y - rr)), y1 = Math.Min(H, (int)(y + rr));
            return x1 <= x0 || y1 <= y0 ? 0 : ii[(y1 * (W + 1)) + x1] - ii[(y0 * (W + 1)) + x1] - ii[(y1 * (W + 1)) + x0] + ii[(y0 * (W + 1)) + x0];
        }
        bool Lit(double x, double y, double s)
        {
            var hr = Math.Max(4, 58 * s);
            return x >= 0 && y >= 0 && x < W && y < H && Box(x, y, hr) >= Math.Max(3, hr * hr * 0.03);
        }
        TreeFit? best = null;
        var bestScore = double.MinValue;

        foreach (var c in cands.Select((c, i) => (c, i)).GroupBy(t => t.i / 10).SelectMany(g => g.OrderByDescending(t => t.c.V).Take(3)).Select(t => t.c))
        {
            double mx0 = ((c.Tx - w2) * D) + (D / 2.0), my0 = ((c.Ty - h2) * D) + (D / 2.0);
            double fineV = -1, fineS = c.S, fdx = 0, fdy = 0;
            for (var j = 0; j <= 32; j++)
            {
                var s = c.S * (0.94 + (0.12 * j / 32.0));
                var rr = Math.Max(4, 58 * s);
                for (var dx = -12; dx <= 12; dx += 2)
                {
                    for (var dy = -12; dy <= 12; dy += 2)
                    {
                        var v = 0;
                        foreach (var p in taken)
                        {
                            v += Box(mx0 + dx + ((p.X - cx0) * s), my0 + dy + ((p.Y - cy0) * s), rr);
                        }
                        if (v > fineV)
                        {
                            fineV = v;
                            fineS = s;
                            fdx = dx;
                            fdy = dy;
                        }
                    }
                }
            }
            double ox = mx0 + fdx - (cx0 * fineS), oy = my0 + fdy - (cy0 * fineS);
            int seen = 0, hits = 0;
            foreach (var p in taken)
            {
                double x = ox + (p.X * fineS), y = oy + (p.Y * fineS);
                if (x < 0 || y < 0 || x >= W || y >= H)
                {
                    continue;
                }
                seen++;
                if (Lit(x, y, fineS))
                {
                    hits++;
                }
            }
            if (seen < 2 || hits < Math.Min(3, takenI.Length) || hits < seen * 0.6)
            {
                continue;
            }

            int segAll = 0, segLit = 0;
            for (var u = 0; u < takenI.Length; u++)
            {
                foreach (var n in tree.Adj[takenI[u]])
                {
                    if (Array.IndexOf(takenI, n) <= u)
                    {
                        continue;
                    }
                    PointF pa = tree.Pos[takenI[u]], pb = tree.Pos[n];
                    foreach (var f in new[] { 0.35, 0.5, 0.65 })
                    {
                        double x = ox + ((pa.X + ((pb.X - pa.X) * f)) * fineS), y = oy + ((pa.Y + ((pb.Y - pa.Y) * f)) * fineS);
                        if (x < 0 || y < 0 || x >= W || y >= H)
                        {
                            continue;
                        }
                        segAll++;
                        var lr = Math.Max(3, 14 * fineS);
                        if (Box(x, y, lr) >= 2)
                        {
                            segLit++;
                        }
                    }
                }
            }
            var linkShare = segAll == 0 ? 0.5 : segLit / (double)segAll;
            if (segAll > 0 && linkShare < 0.6)
            {
                continue;
            }

            int nAll = 0, nLit = 0;
            foreach (var i in takenI)
            {
                foreach (var n in tree.Adj[i])
                {
                    if (Array.IndexOf(takenI, n) >= 0)
                    {
                        continue;
                    }
                    var p = tree.Pos[n];
                    double x = ox + (p.X * fineS), y = oy + (p.Y * fineS);
                    if (x < 0 || y < 0 || x >= W || y >= H)
                    {
                        continue;
                    }
                    nAll++;
                    if (Lit(x, y, fineS))
                    {
                        nLit++;
                    }
                }
            }
            var litOthers = nAll == 0 ? 0.5 : nLit / (double)nAll;
            var score = (hits / (double)seen) + linkShare - (1.5 * litOthers) + (fineS * 0.01);
            if (score > bestScore)
            {
                bestScore = score;
                best = new TreeFit(fineS, ox, oy, hits, seen);
            }
        }
        return best;
    }
}

sealed class TreeRingForm : Form
{
    const int WsExLayered = 0x80000, WsExTransparent = 0x20, WsExToolWindow = 0x80, WsExNoActivate = 0x08000000, WsExTopMost = 0x8;
    int lastX = int.MinValue, lastY, lastR;

    internal TreeRingForm()
    {
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
    }

    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            var p = base.CreateParams;
            p.ExStyle |= WsExLayered | WsExTransparent | WsExToolWindow | WsExNoActivate | WsExTopMost;
            return p;
        }
    }

    internal void ShowAt(int x, int y, int r)
    {
        if (!Visible)
        {
            Show();
            FmRecordings.Register(Handle);
        }
        if (x == lastX && y == lastY && r == lastR)
        {
            return;
        }
        (lastX, lastY, lastR) = (x, y, r);
        var pad = 10;
        var size = (2 * r) + (2 * pad);
        using var bmp = new Bitmap(size, size, PixelFormat.Format32bppPArgb);
        using (var g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);
            var w = Math.Max(3f, r / 7f);
            using var glow = new Pen(Color.FromArgb(90, 255, 200, 60), w * 2.4f);
            using var pen = new Pen(Color.FromArgb(255, 255, 205, 60), w);
            g.DrawEllipse(glow, pad, pad, 2 * r, 2 * r);
            g.DrawEllipse(pen, pad, pad, 2 * r, 2 * r);
        }
        Put(bmp, x - r - pad, y - r - pad);
    }

    void Put(Bitmap bmp, int left, int upper)
    {
        var screen = GetDC(IntPtr.Zero);
        var mem = CreateCompatibleDC(screen);
        var hb = bmp.GetHbitmap(Color.FromArgb(0));
        var old = SelectObject(mem, hb);
        try
        {
            var top = new Pt { X = left, Y = upper };
            var sz = new Sz { W = bmp.Width, H = bmp.Height };
            var src = new Pt();
            var blend = new Blend { Op = 0, Flags = 0, Alpha = 255, Format = 1 };
            _ = UpdateLayeredWindow(Handle, screen, ref top, ref sz, mem, ref src, 0, ref blend, 2);
        }
        finally
        {
            _ = SelectObject(mem, old);
            _ = DeleteObject(hb);
            _ = DeleteDC(mem);
            _ = ReleaseDC(IntPtr.Zero, screen);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (IsHandleCreated)
        {
            CaptureGuard.Forget(Handle);
        }
        base.Dispose(disposing);
    }

    [StructLayout(LayoutKind.Sequential)]
    struct Pt
    {
        public int X, Y;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct Sz
    {
        public int W, H;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct Blend
    {
        public byte Op, Flags, Alpha, Format;
    }

    [DllImport("user32.dll")]
    static extern IntPtr GetDC(IntPtr window);

    [DllImport("user32.dll")]
    static extern int ReleaseDC(IntPtr window, IntPtr dc);

    [DllImport("gdi32.dll")]
    static extern IntPtr CreateCompatibleDC(IntPtr dc);

    [DllImport("gdi32.dll")]
    static extern bool DeleteDC(IntPtr dc);

    [DllImport("gdi32.dll")]
    static extern IntPtr SelectObject(IntPtr dc, IntPtr obj);

    [DllImport("gdi32.dll")]
    static extern bool DeleteObject(IntPtr obj);

    [DllImport("user32.dll")]
    static extern bool UpdateLayeredWindow(IntPtr window, IntPtr screenDc, ref Pt top, ref Sz size, IntPtr sourceDc, ref Pt source, int key, ref Blend blend, int flags);
}
