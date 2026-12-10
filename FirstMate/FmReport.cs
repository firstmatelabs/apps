// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace LabMate;

sealed partial class MainForm
{
    ReportForm? reportWindow;
    ReportTip? reportTip;
    string ReportsFolder => Path.Combine(root, "reports");

        void ReportStart()
    {
        var again = new System.Windows.Forms.Timer { Interval = 15000 };
        again.Tick += (_, _) => ReportSendWaiting();
        again.Start();
        FormClosed += (_, _) => { reportWindow?.Dispose(); reportTip?.Dispose(); again.Dispose(); };
        ReportsLeft();
    }

    bool ReportSends => Program.Official;
    DateTime reportSendAt = DateTime.UtcNow.AddSeconds(20), reportOthersAt = DateTime.MinValue;
    int reportMissed;
    bool reportSending;

    Task<bool> ReportSend(string folder) => ReportSender.Send(folder, feed.Api, FmToken, InstallId(), Version, log.Write);

    async void ReportSendWaiting()
    {
        if (reportSending || DateTime.UtcNow < reportSendAt || !ReportSends)
        {
            return;
        }
        reportSending = true;
        try
        {
            var ok = true;
            foreach (var d in ReportSender.Waiting(ReportsFolder))
            {
                ok = await ReportSend(d) && ok;
            }
            reportMissed = ok ? 0 : reportMissed + 1;
            reportSendAt = DateTime.UtcNow.AddSeconds(ok ? 60 : Math.Min(600, 30 * Math.Pow(2, Math.Min(5, reportMissed))));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            reportSendAt = DateTime.UtcNow.AddMinutes(5);
        }
        finally
        {
            reportSending = false;
        }
    }

        void ReportOthers(string line)
    {
        if ((line.Contains(" has joined the area", StringComparison.Ordinal) && !BossBarTown(here2Area)) || line.Contains("] %", StringComparison.Ordinal))
        {
            reportOthersAt = DateTime.UtcNow;
        }
    }

        void ReportSay(string words, Color color, double seconds) => (reportTip ??= new ReportTip()).Say(words, color, reportFlag, seconds);

    Rectangle reportFlag;

        void ReportSound()
    {
        var loud = voiceVolume / 100.0 * 0.45;
        _ = Task.Run(() =>
        {
            const int rate = 22050, n = rate * 38 / 100;
            using var m = new MemoryStream();
            using var w = new BinaryWriter(m);
            w.Write("RIFF"u8); w.Write(36 + (n * 2)); w.Write("WAVEfmt "u8); w.Write(16); w.Write((short)1); w.Write((short)1); w.Write(rate); w.Write(rate * 2); w.Write((short)2); w.Write((short)16); w.Write("data"u8); w.Write(n * 2);
            for (var i = 0; i < n; i++)
            {
                double t = i / (double)rate, u = t - 0.11, a = Math.Sin(2 * Math.PI * 659 * t) * Math.Exp(-t * 14) * Math.Min(1, t * 120), b = u > 0 ? Math.Sin(2 * Math.PI * 988 * u) * Math.Exp(-u * 12) * Math.Min(1, u * 120) : 0;
                w.Write((short)((a + b) * 0.7 * loud * 32767));
            }
            _ = FmPlaySound(m.ToArray(), IntPtr.Zero, 0x0004 | 0x0010 | 0x0002);
        });
    }

        Rectangle ReportBox(Rectangle g)
    {
        var i = guide2OptBoxes.FindIndex(b => b.Id == "report");
        var flag = i >= 0 && i < guide2OptForms.Count ? guide2OptForms[i].Bounds : new Rectangle(g.Left + g.Width / 3, g.Top + g.Height / 3, 44, 44);
        var right = cardOverlay is { ShownAt: not null, Visible: true } ? cardOverlay.Right : flag.Right;
        return new Rectangle(right + 6, flag.Top, 1, flag.Height);
    }

        void ReportPressed(bool app = false)
    {
        var g = Screen.FromControl(this).Bounds;

        if (reportWindow is not null || (!app && (!AsideGameFront() || !AsideGameRect(out g))))
        {
            return;
        }
        var fi = app ? -1 : guide2OptBoxes.FindIndex(b => b.Id == "report");
        reportFlag = fi >= 0 && fi < guide2OptForms.Count ? guide2OptForms[fi].Bounds : app ? new Rectangle(Cursor.Position.X - 16, Cursor.Position.Y - 16, 32, 32) : new Rectangle(g.Left + (g.Width / 3), g.Top + (g.Height / 3), 44, 44);
        reportTip?.Hide();
        var id = DateTime.Now.ToString("yyyyMMdd-HHmmss");
        var folder = Path.Combine(ReportsFolder, id);
        Bitmap? pic = null;
        var why = "";
        try
        {
            pic = app ? null : new Bitmap(g.Width, g.Height, PixelFormat.Format24bppRgb);
            if (pic is not null)
            {
            using var gg = Graphics.FromImage(pic);
            gg.CopyFromScreen(g.Location, Point.Empty, g.Size);
            }
        }
        catch (Exception e) when (e is ExternalException or ArgumentException or System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            why = e.Message;
            pic?.Dispose();
            pic = null;
        }
        var facts = new JsonObject
        {
            ["id"] = id, ["at"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), ["version"] = Version, ["game"] = zoneGame, ["zone"] = here2Area, ["seed"] = hereSeed,
            ["screen"] = g.Width + "x" + g.Height, ["picture"] = pic is not null, ["windows"] = string.Join(", ", asideOpen),
        };

        var sends = ReportSends;
        var no = !sends ? "" : pic is null ? (app ? "from the window" : "none") : BossBarTown(here2Area) ? "in a town" : DateTime.UtcNow - reportOthersAt < TimeSpan.FromMinutes(30) ? "another player about" : FmOverGame.Any(AsideForeground(), g) ? "another window over the game" : "";
        var ours = !sends || no.Length > 0 ? [] : Application.OpenForms.OfType<OverlayForm>().Select(o => (Pic: o.ShownCopy()!, At: new Rectangle(o.Left - g.Left, o.Top - g.Top, o.Width, o.Height))).Where(o => o.Pic is not null).ToList();
        if (app) { facts["from"] = "window"; }
        if (ReportArrow() is { } arrow) { facts["arrow"] = arrow; }
        if (no.Length > 0) { facts["noPicture"] = no; }
        var r = new Report(id, folder, facts);
        try
        {
            Directory.CreateDirectory(folder);
            r.Save();
            if (sends) { File.WriteAllText(Path.Combine(folder, "to-send.txt"), ""); }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            log.Write("Report a Problem: could not be saved, " + e.Message);
            pic?.Dispose();
            ReportSay("Not Sent", ReportTip.Bad, 5);
            return;
        }
        if (app) { ReportSay("Got It", ReportTip.Good, 60); }
        reportTip?.Update();
        log.Write("Report a Problem: " + id + " pressed" + (why.Length > 0 ? ", no picture: " + why : ""));
        reportNow = r;
        Post(new { type = "g3facts", id });
        var logFile = Path.Combine(root, "lab-mate.log");
        r.Saving = Task.Run(() =>
        {
            try
            {
                using (pic)
                {
                    if (pic is not null)
                    {
                        var jpg = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);
                        using var q = new EncoderParameters(1) { Param = [new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 90L)] };
                        pic.Save(Path.Combine(folder, "picture.jpg"), jpg, q);
                        if (sends && no.Length == 0) { ReportSender.Picture(pic, ours, Path.Combine(folder, "send.jpg")); }
                        foreach (var o in ours) { o.Pic.Dispose(); }
                    }
                }
                File.WriteAllText(Path.Combine(folder, "log.txt"), ReportLog(logFile, DateTime.Now.AddMinutes(-5)));
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or ExternalException or ArgumentException)
            {
                log.Write("Report a Problem: " + id + ", a part could not be saved: " + e.Message);
            }
        });
        var game = AsideForeground();
        var form = new ReportForm(g, app ? new Rectangle(reportFlag.Right + 6, reportFlag.Bottom + 6, 1, 1) : ReportBox(g), Path.Combine(folder, "voice.wav"), log.Write);
        reportWindow = form;
        form.FormClosed += (_, _) =>
        {
            reportWindow = null;
            r.Facts["choice"] = form.Choice;
            if (form.Choice == "No Arrow") { ArrowForce(); }
            r.Facts["text"] = form.Words;
            r.Facts["voice"] = form.Voice;
            if (form.Typed)
            {
                ReportFront(game);
            }
            BeginInvoke(form.Dispose);
            _ = ReportWhole(r);
        };
        form.Show();
    }

    Report? reportNow;

        void ReportFacts(JsonElement message)
    {
        if (reportNow is { } r && message.TryGetProperty("id", out var id) && id.GetString() == r.Id && message.TryGetProperty("facts", out var f) && f.ValueKind == JsonValueKind.Object)
        {
            r.Facts["guide"] = JsonNode.Parse(PathScrub.Clean(f.GetRawText()));
            try { r.Save(); } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
        }
    }

    async Task ReportWhole(Report r)
    {
        await r.Saving;
        try
        {
            r.Facts["whole"] = true;
            var ours = Path.Combine(r.Folder, "log.txt");
            if (File.Exists(ours)) { r.Facts["presses"] = ReportPresses(File.ReadAllText(ours)); }
            r.Save();
            if (File.Exists(Path.Combine(r.Folder, "to-send.txt")))
            {
                ReportLine(r.Folder, r.Facts);
                ReportSay("Sending", ReportTip.Good, 30);
                var go = ReportSend(r.Folder);
                var sent = await Task.WhenAny(go, Task.Delay(12000)) == go && await go;
                if (reportWindow is null) { ReportSay(sent ? "Sent. Thanks!" : "Saved, Will Send", ReportTip.Good, sent ? 3 : 5); }
                ReportSound();
                if (!sent) { reportMissed = 0; reportSendAt = DateTime.UtcNow.AddSeconds(30); }
            }
            else
            {
                ReportSay(Program.Official ? "Sent. Thanks!" : "Saved On This PC", ReportTip.Good, 3);
                ReportSound();
            }
            if (!File.Exists(Path.Combine(r.Folder, "to-send.txt")))
            {
                if (r.Facts["voice"]?.GetValue<bool>() == true)
                {
                    var t = DateTime.UtcNow;
                    r.Facts["said"] = await ReportHeard(Path.Combine(r.Folder, "voice.wav"));
                    r.Save();
                    log.Write(FormattableString.Invariant($"Report a Problem: {r.Id}, the voice note is {r.Facts["said"]!.ToString().Length} letters of text, {(DateTime.UtcNow - t).TotalSeconds:0.0} s"));
                }
                await Task.Delay(4000);
                ReportLine(r.Folder, r.Facts);
            }
            log.Write("Report a Problem: " + r.Id + " whole: " + (r.Facts["choice"]?.ToString() is { Length: > 0 } c ? c : "no choice") + (r.Facts["voice"]?.GetValue<bool>() == true ? ", voice" : "") + (r.Facts["text"]?.ToString() is { Length: > 0 } ? ", text" : ""));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            log.Write("Report a Problem: " + r.Id + " not finished, the next start does it: " + e.Message);
            if (!File.Exists(Path.Combine(r.Folder, "listed.txt"))) { ReportSay("Not Sent", ReportTip.Bad, 5); }
        }
    }

    void ReportLine(string folder, JsonObject f)
    {
        static string One(JsonNode? n) => Regex.Replace(n?.ToString() ?? "", @"\s+", " ").Trim();
        var step = One((f["guide"] as JsonObject)?["step"]);
        var list = Path.Combine(ReportsFolder, "reports.log");
        var same = File.Exists(list) ? ReportSame(File.ReadAllLines(list), step, One(f["choice"])) : 0;
        File.AppendAllText(list, $"{f["at"]} | {f["id"]} | {One(f["zone"])} | {step} | {One(f["choice"])} | {(One(f["voice"]) == "true" ? "voice" : "")} | {One(f["text"])}{(One(f["said"]) is { Length: > 0 } said ? "said: " + said : "")}{(same > 0 ? " | the same problem at this step: " + (same + 1) + " reports" : "")}{Environment.NewLine}");
        File.WriteAllText(Path.Combine(folder, "listed.txt"), "");
    }

        void ReportsLeft()
    {
        try
        {
            if (!Directory.Exists(ReportsFolder))
            {
                return;
            }
            foreach (var d in Directory.GetDirectories(ReportsFolder).Where(d => !File.Exists(Path.Combine(d, "listed.txt")) && File.Exists(Path.Combine(d, "report.json"))))
            {
                if (JsonNode.Parse(File.ReadAllText(Path.Combine(d, "report.json"))) is JsonObject f)
                {
                    ReportLine(d, f);
                    log.Write("Report a Problem: " + f["id"] + " left from before, listed");
                }
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException)
        {
            log.Write("Report a Problem: " + e.Message);
        }
    }

        static string ReportLog(string file, DateTime since)
    {
        using var s = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        s.Seek(-Math.Min(s.Length, 600_000), SeekOrigin.End);
        var from = since.ToString("yyyy-MM-dd HH:mm:ss");
        var keep = false;
        var b = new StringBuilder();
        foreach (var line in new StreamReader(s, Encoding.UTF8).ReadToEnd().Split('\n').Skip(1))
        {
            if (line.Length > 19 && line[4] == '-' && line[13] == ':')
            {
                keep = string.CompareOrdinal(line, 0, from, 0, 19) >= 0;
            }
            if (keep && !Regex.IsMatch(line, @"whisper|@from|@to\b|\bchat\b|trade|(joined|left) the area|\] [%&#$@]", RegexOptions.IgnoreCase))
            {
                b.Append(line.TrimEnd('\r')).Append('\n');
            }
        }
        return PathScrub.Clean(b.ToString());
    }

    [DllImport("user32.dll", EntryPoint = "SetForegroundWindow")]
    static extern bool ReportFront(IntPtr window);

    sealed class Report(string id, string folder, JsonObject facts)
    {
        public string Id => id;
        public string Folder => folder;
        public JsonObject Facts => facts;
        public Task Saving = Task.CompletedTask;

        public void Save()
        {
            var file = Path.Combine(folder, "report.json");
            File.WriteAllText(file + ".tmp", facts.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
            File.Move(file + ".tmp", file, true);
        }
    }
}

sealed class ReportForm : Form
{
    static readonly string[] Choices = ["Wrong Step", "Arrow Wrong", "No Arrow", "Voice Wrong", "Too Slow", "Other"];
    static readonly Color Back = Color.FromArgb(18, 14, 9), Row = Color.FromArgb(36, 27, 17), Over = Color.FromArgb(58, 44, 26), Edge = Color.FromArgb(125, 103, 62), Red = Color.FromArgb(168, 31, 25), Gold = Color.FromArgb(232, 184, 74), Words1 = Color.FromArgb(241, 231, 214);
    readonly System.Windows.Forms.Timer tick = new() { Interval = 60 };
    readonly Action<string> log;
    readonly string voiceFile;
    readonly float u;
    MicRecorder? mic;
    DateTime micAt, quietSince = DateTime.UtcNow, litAt;
    TextBox? box;
    bool starting;
    string lit = "", over = "";
    double level;

    public string Choice { get; private set; } = "";
    public string Words { get; private set; } = "";
    public bool Voice { get; private set; }
    public bool Typed { get; private set; }

    int S(float n) => Math.Max(1, (int)MathF.Round(n * u));
    Rectangle X => new(S(230), S(12), S(28), S(28));
    Rectangle At(int i) => new(S(12), S(52 + (i * 44)), S(246), S(38));

        IEnumerable<(string Name, Rectangle Box)> Buttons()
    {
        if (box is not null)
        {
            return [("Done", At(6)), ("Back", At(7))];
        }
        if (mic is not null)
        {
            return Choices.Append("Stop and Send").Append("Cancel").Select((n, i) => (n, At(i)));
        }
        return Choices.Append("Talk").Append("Type").Select((n, i) => (n, At(i)));
    }

    public ReportForm(Rectangle game, Rectangle button, string voiceFile, Action<string> log)
    {
        this.log = log;
        this.voiceFile = voiceFile;
        u = game.Height / 1440f;
        AutoScaleMode = AutoScaleMode.None;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        TopMost = true;
        DoubleBuffered = true;
        BackColor = Back;
        Text = "Report a Problem";
        var size = new Size(S(270), At(7).Bottom + S(12));
        Bounds = new Rectangle(new Point(Math.Max(game.Left, Math.Min(button.Left, game.Right - size.Width)), Math.Max(game.Top, Math.Min(button.Top, game.Bottom - size.Height))), size);
        MouseDown += (_, e) => { if (e.Button == MouseButtons.Left) { if (X.Contains(e.Location)) { Close(); } else if (Hit(e.Location) is { Length: > 0 } n) { Pressed(n); } } };
        MouseMove += (_, e) => { var n = Hit(e.Location); if (n != over) { over = n; Cursor = n.Length > 0 ? Cursors.Hand : Cursors.Default; Invalidate(); } };
        MouseLeave += (_, _) => { over = ""; Invalidate(); };
        tick.Tick += (_, _) => Tick();
        tick.Start();
        FormClosing += (_, _) => { tick.Stop(); MicStop(true); Words = box?.Text.Trim() ?? Words; };
    }

    string Hit(Point p) => Buttons().FirstOrDefault(b => b.Box.Contains(p)).Name ?? "";

    void Pressed(string name)
    {
        quietSince = DateTime.UtcNow;
        if (lit.Length > 0) { return; }
        switch (name)
        {
            case "Talk": _ = MicStart(); break;
            case "Cancel": MicStop(false); Choice = ""; Invalidate(); break;
            case "Type": TypeOpen(); break;
            case "Back": TypeShut(); break;
            case "Stop and Send" or "Done": Close(); break;
            case var _ when mic is not null: Choice = Choice == name ? "" : name; Invalidate(); break;
            default:
                Choice = lit = name;
                litAt = DateTime.UtcNow;
                MicStop(false);
                Invalidate();
                break;
        }
    }

    async Task MicStart()
    {
        if (starting) { return; }
        starting = true;
        Invalidate();
        var m = new MicRecorder();
        var ok = false;
        try { ok = await m.Start(); }
        catch (Exception e) when (e is not OutOfMemoryException) { log("Report a Problem: the microphone, " + e.Message); }
        starting = false;
        if (!ok || IsDisposed || !Visible || lit.Length > 0 || box is not null)
        {
            m.Dispose();
            if (!ok && !IsDisposed && Visible && lit.Length == 0) { log("Report a Problem: no microphone (" + m.Error + "), so Type"); TypeOpen(); }
            return;
        }
        mic = m;
        micAt = DateTime.UtcNow;
        Invalidate();
    }

    void MicStop(bool keep)
    {
        if (mic is null) { return; }
        var m = mic;
        mic = null;
        if (keep)
        {
            try { Voice = m.StopAndSave(voiceFile, true); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or COMException) { log("Report a Problem: the recording, " + e.Message); }
        }
        m.Dispose();
        quietSince = DateTime.UtcNow;
    }

    void TypeOpen()
    {
        if (box is not null) { return; }
        MicStop(false);
        Typed = true;
        SetWindowLong(Handle, -20, GetWindowLong(Handle, -20) & ~0x08000000);
        var at = Rectangle.Union(At(0), At(5));
        box = new TextBox { Multiline = true, MaxLength = 2000, BorderStyle = BorderStyle.FixedSingle, BackColor = Row, ForeColor = Words1, Font = new Font("Segoe UI", 18 * u, GraphicsUnit.Pixel), Bounds = at };
        box.TextChanged += (_, _) => quietSince = DateTime.UtcNow;
        box.KeyDown += (_, e) => { if (e.KeyCode is Keys.Enter or Keys.Escape) { e.SuppressKeyPress = true; BeginInvoke(e.KeyCode == Keys.Enter ? Close : TypeShut); } };
        Controls.Add(box);
        Invalidate();
        Activate();
        box.Focus();
    }

    void TypeShut()
    {
        box?.Dispose();
        box = null;
        quietSince = DateTime.UtcNow;
        Invalidate();
    }

    void Tick()
    {
        if (lit.Length > 0)
        {
            if ((DateTime.UtcNow - litAt).TotalMilliseconds > 350) { Close(); }
        }
        else if (mic is not null)
        {
            mic.Update(DateTime.UtcNow, 0);
            level = Math.Max(level * 0.8, Math.Clamp((20 * Math.Log10(Math.Max(mic.Current, 1e-5)) + 62) / 40, 0, 1));
            Invalidate();
            if ((DateTime.UtcNow - micAt).TotalSeconds >= 90) { Close(); }
        }
        else if (!starting && (DateTime.UtcNow - quietSince).TotalSeconds > (box is null ? 10 : 180))
        {
            Close();
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        using var edge = new Pen(Edge, S(1));
        using var bold = new Font("Segoe UI", 17 * u, FontStyle.Bold, GraphicsUnit.Pixel);
        using var font = new Font("Segoe UI", 15.5f * u, FontStyle.Bold, GraphicsUnit.Pixel);
        const TextFormatFlags mid = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
        void Fill(Rectangle r, Color c) { using var b = new SolidBrush(c); g.FillRectangle(b, r); }
        g.DrawRectangle(edge, 0, 0, Width - 1, Height - 1);
        Fill(new Rectangle(0, 0, Width, S(4)), Color.FromArgb(226, 58, 49));
        if (mic is null) { TextRenderer.DrawText(g, "What's Wrong?", bold, new Rectangle(S(12), S(12), S(200), S(28)), Color.White, TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding); }
        g.DrawRectangle(edge, X);
        using (var x = new Pen(Words1, Math.Max(1.5f, 2.4f * u)))
        {
            int a = S(9), l = X.Left + a, t = X.Top + a, r = X.Right - a, b = X.Bottom - a;
            g.DrawLine(x, l, t, r, b);
            g.DrawLine(x, r, t, l, b);
        }
        if (mic is not null)
        {
            var s = (int)(DateTime.UtcNow - micAt).TotalSeconds;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var dot = new SolidBrush(Color.FromArgb(240, 52, 42))) { g.FillEllipse(dot, S(12), S(18), S(16), S(16)); }
            TextRenderer.DrawText(g, "Recording", bold, new Rectangle(S(36), S(12), S(110), S(28)), Color.White, TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, s / 60 + ":" + (s % 60).ToString("00"), bold, new Rectangle(S(150), S(12), S(68), S(28)), Color.White, TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            var bar = new Rectangle(S(12), S(43), S(246), S(6));
            Fill(bar, Row);
            Fill(new Rectangle(bar.X, bar.Y, (int)(bar.Width * level), bar.Height), Color.FromArgb(70, 210, 110));
            g.DrawRectangle(edge, bar);
        }
        foreach (var (name, r) in Buttons())
        {
            var green = name == lit || (mic is not null && name == Choice);
            Fill(r, green ? Color.FromArgb(38, 150, 74) : name == "Stop and Send" ? Red : name == "Done" ? Gold : name == over ? Over : Row);
            g.DrawRectangle(edge, r);
            TextRenderer.DrawText(g, starting && name == "Talk" ? "Starting..." : name, font, r, green || name == "Stop and Send" ? Color.White : name == "Done" ? Color.FromArgb(25, 18, 7) : Words1, mid);
        }
    }

    protected override bool ShowWithoutActivation => true;

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == 0x21 && !Typed) { m.Result = 3; return; }
        base.WndProc(ref m);
    }

    protected override CreateParams CreateParams
    {
        get { var p = base.CreateParams; p.ExStyle |= 0x08000000 | 0x80 | 0x8; return p; }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { tick.Dispose(); mic?.Dispose(); }
        base.Dispose(disposing);
    }

    [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr w, int i);
    [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr w, int i, int v);
}

sealed class ReportTip : Form
{
    public static readonly Color Plain = Color.FromArgb(241, 231, 214), Good = Color.FromArgb(38, 150, 74), Bad = Color.FromArgb(190, 34, 28);
    readonly System.Windows.Forms.Timer end = new();
    Color color = Plain;

    public bool Busy => color != Plain;

    public ReportTip()
    {
        AutoScaleMode = AutoScaleMode.None;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        TopMost = true;
        DoubleBuffered = true;
        Opacity = 0.97;
        end.Tick += (_, _) => { end.Stop(); color = Plain; Hide(); };
    }

    public void Say(string words, Color c, Rectangle flag, double seconds)
    {
        end.Stop();
        color = c;
        Text = (c == Good ? "✓ " : c == Bad ? "✕ " : "") + words;
        BackColor = c == Plain ? Color.FromArgb(18, 14, 9) : c;
        var h = Math.Max(18, flag.Height * (c == Plain ? 26 : 38) / 44);
        using var f = Face(h);
        Bounds = new Rectangle(flag.Right + 1, flag.Top + ((flag.Height - h) / 2), TextRenderer.MeasureText(Text, f, Size.Empty, TextFormatFlags.NoPadding).Width + (h * 7 / 10), h);
        Show();
        Invalidate();
        if (seconds > 0) { end.Interval = (int)(seconds * 1000); end.Start(); }
    }

    static Font Face(int h) => new("Segoe UI", Math.Max(9, h * 0.54f), FontStyle.Bold, GraphicsUnit.Pixel);

    protected override void OnPaint(PaintEventArgs e)
    {
        using var font = Face(Height);
        using var pen = new Pen(color == Plain ? Color.FromArgb(150, 122, 74) : Color.White);
        e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
        TextRenderer.DrawText(e.Graphics, Text, font, ClientRectangle, color == Plain ? Plain : Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
    }

    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get { var p = base.CreateParams; p.ExStyle |= 0x08000000 | 0x80 | 0x8 | 0x20; return p; }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { end.Dispose(); }
        base.Dispose(disposing);
    }
}
