// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using FirstMate.Core;

namespace LabMate;

sealed partial class MainForm
{
    ClipboardWatch? clipWatch;
    ItemChecker? itemChecker;
    UniqueSources? uniqueSources;
    PriceBook? itemPrices;
    DateTime itemPricesAt;
    ItemPanel? itemPanel;

    void StartItemCheck()
    {
        try
        {
            var dir = Path.Combine(AppContext.BaseDirectory, "gamedata");
            var list = UniqueList.FromJson(File.ReadAllText(Path.Combine(dir, "uniques.json")));
            Dictionary<string, double>? dust = null;
            using (var doc = System.Text.Json.JsonDocument.Parse(File.ReadAllText(Path.Combine(dir, "dust-values.json"))))
            {
                if (doc.RootElement.TryGetProperty("values", out var v))
                {
                    dust = v.EnumerateObject().Where(p => p.Value.ValueKind == System.Text.Json.JsonValueKind.Number).ToDictionary(p => p.Name, p => p.Value.GetDouble(), StringComparer.OrdinalIgnoreCase);
                }
            }
            uniqueSources = UniqueSources.FromJson(File.ReadAllText(Path.Combine(dir, "sources.json")));
            uniqueList = list;
            uniqueDust = dust;
            itemChecker = new ItemChecker(list, () => dust, _ => "", null, () => itemPrices);
        }
        catch (Exception e) when (e is IOException or System.Text.Json.JsonException or UnauthorizedAccessException)
        {
            log.Write("Item check: its lists could not be read (" + e.Message + ")");
            return;
        }
        clipWatch = new ClipboardWatch(OnClipboard);
        FormClosed += (_, _) => { clipWatch?.Dispose(); itemPanel?.Dispose(); };
        _ = RefreshItemPrices();
    }

        async Task RefreshItemPrices()
    {
        if ((DateTime.UtcNow - itemPricesAt).TotalMinutes < 30)
        {
            return;
        }
        itemPricesAt = DateTime.UtcNow;
        var currency = await feed.GetText("prices");
        var book = PriceBook.FromCurrencyJson(currency);
        if (book is null)
        {
            return;
        }
        var uniques = await feed.GetText("prices/uniques");
        var lines = new List<(string Name, PriceLine Line)>();
        PriceBook.AddUniquesFromOverview(uniques, lines);
        if (lines.Count > 0)
        {
            book.SetUniques(lines);
        }
        itemPrices = book;
        FmTellDecks();
    }

    void OnClipboard()
    {
        if (itemChecker is null || !FmUp || !GameInFront())
        {
            return;
        }
        string? text = null;
        try
        {
            if (Clipboard.ContainsText())
            {
                text = Clipboard.GetText();
            }
        }
        catch (ExternalException)
        {
            return;
        }
        if (text is null || !(text.StartsWith("Item Class:", StringComparison.Ordinal) || text.StartsWith("Rarity:", StringComparison.Ordinal)))
        {
            return;
        }
        FmDustCopied(text);
        if (UncutGemLines(text) is { } uncut)
        {
            itemPanel ??= new ItemPanel();
            itemPanel.ShowAt(Cursor.Position, uncut);
            return;
        }
        if (RuneLines(text) is { } rune)
        {
            itemPanel ??= new ItemPanel();
            itemPanel.ShowAt(Cursor.Position, rune);
            return;
        }
        _ = RefreshItemPrices();
        var r = itemChecker.Check(text);
        var lines = ItemLines(r);
        lines.AddRange(LevelTipLines(text, lines.Count == 0));
        if (lines.Count == 0)
        {
            return;
        }
        itemPanel ??= new ItemPanel();
        itemPanel.ShowAt(Cursor.Position, lines);
    }

    static bool GameInFront() => FateIsGameWindow(GetForegroundWindow());

        List<(string Text, Color Color)> ItemLines(ItemCheckResult r)
    {
        var white = FmLook.Main;
        var grey = FmLook.Second;
        var gold = FmLook.Amber;
        var lines = new List<(string, Color)>();
        string Chaos(double c) => c >= 10 ? c.ToString("0", CultureInfo.InvariantCulture) : c.ToString("0.#", CultureInfo.InvariantCulture);
        string PriceWords(PriceInfo p)
        {
            if (p.Each <= 0)
            {
                return p.Note;
            }
            var words = p.High > p.Each ? $"{Chaos(p.Each)} to {Chaos(p.High)} chaos" : $"{Chaos(p.Each)} chaos";
            if (p.Stack > 1)
            {
                words = $"{Chaos(p.Total)} chaos for {p.Stack} ({Chaos(p.Each)} each)";
            }
            if (p.Divine > 0 && p.Total >= p.Divine * 0.5)
            {
                words += $" · {(p.Total / p.Divine).ToString("0.#", CultureInfo.InvariantCulture)} divine";
            }
            return words;
        }
        if (r.Map is { } m)
        {
            lines.Add(((m.Tier > 0 ? $"Tier {m.Tier} {m.Kind}" : char.ToUpperInvariant(m.Kind[0]) + m.Kind[1..]) + ": " + m.Summary, m.Dangers > 0 ? FmLook.Warn : m.Warnings > 0 ? gold : FmLook.Green));
            foreach (var mod in m.Mods.OrderBy(x => x.Rating switch { ModRating.Danger => 0, ModRating.Warning => 1, ModRating.Good => 2, _ => 3 }))
            {
                var c = mod.Rating switch { ModRating.Danger => FmLook.Warn, ModRating.Warning => gold, ModRating.Good => FmLook.Green, _ => grey };
                lines.Add(((mod.Rating == ModRating.Danger ? "✕ " : mod.Rating == ModRating.Warning ? "! " : mod.Rating == ModRating.Good ? "✓ " : "· ") + mod.Text, c));
            }
            return lines;
        }
        if (r.Kind == "unique")
        {
            lines.Add((r.Name + (r.Tier.Length > 0 ? "  ·  " + r.Tier : ""), FmLook.Head));
            if (r.Price is { } p)
            {
                lines.Add(("Price: " + PriceWords(p), white));
            }
            if (r.Dust is { } dust)
            {
                lines.Add(($"Dust: {dust.ToString("N0", CultureInfo.InvariantCulture)}" + (r.DustNote.Length > 0 ? " (" + r.DustNote + ")" : ""), white));
            }
            if (r.Damage is { } d && d.Total > 0)
            {
                lines.Add(($"Damage: {d.Total:0} per second ({d.Physical:0} physical, {d.Elemental:0} elemental{(d.Chaos > 0 ? $", {d.Chaos:0} chaos" : "")})", white));
            }
            if (uniqueSources?.Find(r.Name) is { } src)
            {
                foreach (var card in src.Cards.Take(3))
                {
                    lines.Add(($"From {card.Card} ({card.Stack} for a set)" + (card.Places.Count > 0 ? ": " + string.Join(", ", card.Places.Take(3)) : ""), grey));
                }
                foreach (var boss in src.Bosses.Take(2))
                {
                    lines.Add(("Dropped by " + boss.Boss, grey));
                }
            }
            if (r.Note.Length > 0 && lines.Count == 1)
            {
                lines.Add((r.Note, grey));
            }
            return lines;
        }
        if (r.Damage is { } dmg && dmg.Total > 0)
        {
            lines.Add((r.Name.Length > 0 ? r.Name : r.BaseType, white));
            lines.Add(($"Damage: {dmg.Total:0} per second ({dmg.Physical:0} physical, {dmg.Elemental:0} elemental{(dmg.Chaos > 0 ? $", {dmg.Chaos:0} chaos" : "")})", white));
        }
        if (r.Price is { Each: > 0 } price)
        {
            if (lines.Count == 0)
            {
                lines.Add((r.Name.Length > 0 ? r.Name : r.BaseType, white));
            }
            lines.Add(("Price: " + PriceWords(price), white));
        }
        return lines;
    }

    [DllImport("user32.dll")]
    static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    static extern uint GetWindowThreadProcessId(IntPtr window, out uint processId);
}

sealed class ClipboardWatch : NativeWindow, IDisposable
{
    const int WmClipboardUpdate = 0x031D;
    readonly Action changed;

    public ClipboardWatch(Action changed)
    {
        this.changed = changed;
        CreateHandle(new CreateParams { Parent = new IntPtr(-3) });
        AddClipboardFormatListener(Handle);
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WmClipboardUpdate)
        {
            try
            {
                changed();
            }
            catch (Exception e) when (e is InvalidOperationException or ExternalException)
            {
            }
        }
        base.WndProc(ref m);
    }

    public void Dispose()
    {
        RemoveClipboardFormatListener(Handle);
        DestroyHandle();
    }

    [DllImport("user32.dll", SetLastError = true)]
    static extern bool AddClipboardFormatListener(IntPtr window);

    [DllImport("user32.dll", SetLastError = true)]
    static extern bool RemoveClipboardFormatListener(IntPtr window);
}

static class FmLook
{
    public static readonly Color Back = Color.FromArgb(8, 10, 14);
    public static readonly Color Head = Color.FromArgb(0xFF, 0xFF, 0xFF);
    public static readonly Color Main = Color.FromArgb(0xE2, 0xE6, 0xEC);
    public static readonly Color Second = Color.FromArgb(0xB4, 0xBA, 0xC4);
    public static readonly Color Gold = Color.FromArgb(0xE8, 0xB8, 0x4A);
    public static readonly Color Green = Color.FromArgb(0x46, 0xD2, 0x6E);
    public static readonly Color Warn = Color.FromArgb(0xFF, 0x8A, 0x80);
    public static readonly Color Amber = Color.FromArgb(0xFF, 0xC4, 0x5C);

    public static float Px(double size, double k) => (float)Math.Max(15, size * k);

    public static Font HeadFont(double k) => new(I18n.Family("Segoe UI"), Px(26, k), FontStyle.Bold, GraphicsUnit.Pixel);

    public static Font MainFont(double k) => I18n.Family("Segoe UI") == "Segoe UI"
        ? new Font("Segoe UI Semibold", Px(19, k), FontStyle.Regular, GraphicsUnit.Pixel)
        : new Font(I18n.Family("Segoe UI"), Px(19, k), FontStyle.Bold, GraphicsUnit.Pixel);

    public static Font SecondFont(double k) => new(I18n.Family("Segoe UI"), Px(16, k), FontStyle.Regular, GraphicsUnit.Pixel);

    public static System.Drawing.Drawing2D.GraphicsPath Round(RectangleF r, float radius)
    {
        var p = new System.Drawing.Drawing2D.GraphicsPath();
        var d = Math.Max(1, Math.Min(radius * 2, Math.Min(r.Width, r.Height)));
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }
}

sealed class ItemPanel : Form
{
    List<(string Text, Color Color)> lines = [];
    readonly System.Windows.Forms.Timer timer = new() { Interval = 200 };
    Point at;
    DateTime shown;
    double k = 1;

    public ItemPanel()
    {
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        TopMost = true;
        StartPosition = FormStartPosition.Manual;
        BackColor = FmLook.Back;
        DoubleBuffered = true;
        timer.Tick += (_, _) =>
        {
            var p = Cursor.Position;
            if ((DateTime.Now - shown).TotalSeconds > 8 || Math.Abs(p.X - at.X) + Math.Abs(p.Y - at.Y) > 260 * k)
            {
                timer.Stop();
                Hide();
            }
        };
    }

    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            var cp = base.CreateParams;
            cp.ExStyle |= 0x08000000 | 0x00000080 | 0x00000020 | 0x00080000;
            return cp;
        }
    }

    Font FontOf(int i) => i == 0 ? FmLook.HeadFont(k) : lines[i].Color == FmLook.Second ? FmLook.SecondFont(k) : FmLook.MainFont(k);

    public void ShowAt(Point cursor, List<(string Text, Color Color)> what)
    {
        lines = what;
        at = cursor;
        shown = DateTime.Now;
        var screen = Screen.FromPoint(cursor);
        k = screen.Bounds.Height / 1440.0;
        var pad = (int)Math.Round(14 * k);
        using var g = CreateGraphics();
        var width = 0;
        var height = pad * 2;
        for (var i = 0; i < lines.Count; i++)
        {
            using var font = FontOf(i);
            var size = TextRenderer.MeasureText(g, lines[i].Text, font, Size.Empty, TextFormatFlags.NoPadding);
            width = Math.Max(width, size.Width);
            height += size.Height + (int)Math.Round(4 * k);
        }
        Size = new Size(Math.Min((int)(760 * k), width + (pad * 2)), height);
        using (var path = FmLook.Round(new RectangleF(0, 0, Width, Height), (float)(12 * k)))
        {
            var old = Region;
            Region = new Region(path);
            old?.Dispose();
        }
        var area = screen.WorkingArea;
        var x = cursor.X + (int)(28 * k);
        if (x + Width > area.Right)
        {
            x = cursor.X - Width - (int)(28 * k);
        }
        var y = Math.Max(area.Top, Math.Min(cursor.Y - (int)(20 * k), area.Bottom - Height));
        Location = new Point(Math.Max(area.Left, x), y);
        Opacity = 0.9;
        if (!Visible)
        {
            Show();
        }
        Invalidate();
        timer.Start();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var pad = (int)Math.Round(14 * k);
        var y = pad;
        for (var i = 0; i < lines.Count; i++)
        {
            using var font = FontOf(i);
            TextRenderer.DrawText(e.Graphics, lines[i].Text, font, new Point(pad, y), lines[i].Color, TextFormatFlags.NoPadding);
            y += TextRenderer.MeasureText(e.Graphics, lines[i].Text, font, Size.Empty, TextFormatFlags.NoPadding).Height + (int)Math.Round(4 * k);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            timer.Dispose();
        }
        base.Dispose(disposing);
    }
}
