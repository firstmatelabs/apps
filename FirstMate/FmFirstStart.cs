// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Drawing.Drawing2D;
using System.Text.Json;

namespace LabMate;

static partial class Program
{
    static partial void Uninstalling()
    {
        FmStarting.Delete();
        try { if (Directory.Exists(DataHome)) { Directory.Delete(DataHome, true); } } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
    }

    static string DataHome => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FirstMateData");

        static partial void DataFolder(string install, ref string data)
    {
        try
        {
            if (!Directory.Exists(DataHome))
            {
                if (Directory.Exists(data))
                {
                    Directory.Move(data, DataHome);
                }
                else
                {
                    Directory.CreateDirectory(DataHome);
                }
            }
            data = DataHome;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
        }
    }

    static partial void OnlyWindow(string[] args, ref bool done)
    {
        if (args is [FmStarting.Arg])
        {
            done = true;
            FmStarting.Show();
        }
    }

    static partial void FirstStart(string root, string feed, string[] args, AppLog log)
    {
        FmFirstStart.FromLabMate(root, log);
        FmFirstStart.Run(root, feed, args, log);
        FmStarting.Tidy();
    }
}

static class FmFirstStart
{
    const int AnswerMs = 8000, StillMs = 60000;

        public static void FromLabMate(string root, AppLog log)
    {
        try
        {
            var mine = Path.Combine(root, "settings.json");
            var theirs = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "LabMate", "data", "settings.json");
            if (File.Exists(mine) || !File.Exists(theirs))
            {
                return;
            }
            var old = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(theirs)) ?? throw new InvalidDataException("empty file");
            new AppSettings
            {
                ShrineRoute = old.ShrineRoute, RoomNumbers = old.RoomNumbers, HiddenDoors = old.HiddenDoors, LabTimer = old.LabTimer,
                FontSkip = old.FontSkip, LabExtras = old.LabExtras, LabExtrasOff = old.LabExtrasOff ?? [], LootReminders = old.LootReminders,
                FateFlash = old.FateFlash, FateShutter = old.FateShutter, FateShutterDefaulted = old.FateShutterDefaulted, FateShutterOff102 = old.FateShutterOff102,
                Fates = old.Fates, FateKey = old.FateKey ?? "ControlKey", FateTrade = old.FateTrade, FateTradeDefaulted = old.FateTradeDefaulted,
                FateSsfCurrency = old.FateSsfCurrency, FateGold = old.FateGold, FateProfile = old.FateProfile, FateProfileRules = old.FateProfileRules,
                FateSlots = old.FateSlots, FateTeachSeen = old.FateTeachSeen, FateUsed = old.FateUsed,
                Language = old.Language ?? "auto", GameLanguage = old.GameLanguage, GameFolder = old.GameFolder ?? "",
                FirstMarkKind = "new",
            }.Save(mine);
            log.Write("First start: lab and Fate Cards settings taken from Lab Mate");
        }
        catch (Exception e) when (e is not OutOfMemoryException)
        {
            log.Write("First start: Lab Mate's settings not taken: " + e.Message);
        }
    }

    public static void Run(string root, string home, string[] args, AppLog log)
    {
        var install = Path.Combine(AppContext.BaseDirectory, "..");
        var done = Path.Combine(install, "first-start.done");
        if (File.Exists(done) || !File.Exists(Path.Combine(AppContext.BaseDirectory, "..", "Update.exe")))
        {
            return;
        }
        var starts = Path.Combine(install, "first-start.tries");
        try
        {
            File.AppendAllText(starts, ".");
            if (new FileInfo(starts).Length > 5)
            {
                return;
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
        }
        var state = "check";
        var percent = -1;
        var over = false;
        var moved = Environment.TickCount64;
        var began = moved;
        Task<bool>? copy = null;
        var feed = new Feed(home, root, Application.ProductVersion.Split('+')[0], log.Write)
        {
            Channel = MainForm.OpenLane,
            Progress = s =>
            {
                if (s.StartsWith("download:", StringComparison.Ordinal) && int.TryParse(s[9..], out var p))
                {
                    percent = Math.Max(percent, Math.Clamp(p, 0, 100));
                }
                state = s;
                moved = Environment.TickCount64;
            },
        };
        feed.BeforeUpdateExit = () => FmStarting.Start(copy, log);
        var tray = args.Contains("--tray");
        using var context = new ApplicationContext();
        using var timer = new System.Windows.Forms.Timer { Interval = 15 };
        FirstStartForm? window = null;
        Task? update = null;
        void Open(string why)
        {
            over = true;
            timer.Stop();
            log.Write("First start: " + why);
            if (copy is not null) { FmStarting.NotNow(); }
            window?.Close();
            context.ExitThread();
        }
        timer.Tick += (_, _) =>
        {
            try
            {
                update ??= feed.GetUpdate(() => !over, args);
                if (over)
                {
                    return;
                }
                if (percent >= 0 && copy is null && !tray)
                {
                    copy = Task.Run(() => FmStarting.Copy(log));
                }

                if (window is null && !tray && (percent >= 0 || (Environment.TickCount64 - began > 1500 && !FmStarting.Showing)))
                {
                    window = new FirstStartForm();
                    window.Show();
                }
                window?.To(percent);
                if (update.IsCompleted)
                {
                    if (state == "current")
                    {
                        File.WriteAllText(done, Application.ProductVersion);
                    }
                    Open(state == "current" ? "already the latest version" : "no update (" + state + "), the installed version opens");
                }
                else if (Environment.TickCount64 - moved > (percent < 0 ? AnswerMs : StillMs))
                {
                    Open("no answer in time (" + state + "), the installed version opens");
                }
            }
            catch (Exception e) when (e is not OutOfMemoryException)
            {
                Open("fault, the installed version opens: " + e.Message);
            }
        };
        timer.Start();
        Application.Run(context);
        window?.Dispose();
    }
}

static class FmStarting
{
    public const string Arg = "--starting-window";
    const string Up = "FirstMateLabs.FirstMate.StartingUp", Down = "FirstMateLabs.FirstMate.StartingDown";
    static readonly string Folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FirstMateStarting");

    public static bool Copy(AppLog log)
    {
        try
        {
            if (new DriveInfo(Path.GetPathRoot(Folder)!).AvailableFreeSpace < 2_000_000_000)
            {
                return false;
            }
            Directory.CreateDirectory(Folder);
            foreach (var f in Directory.EnumerateFiles(AppContext.BaseDirectory))
            {
                File.Copy(f, Path.Combine(Folder, Path.GetFileName(f)), true);
            }
            return true;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException)
        {
            log.Write("First start: no window for the update's last part: " + e.Message);
            Delete();
            return false;
        }
    }

    public static void Start(Task<bool>? copy, AppLog log)
    {
        try
        {
            if (copy is null || !copy.Wait(5000) || !copy.Result)
            {
                return;
            }
            using var up = new EventWaitHandle(false, EventResetMode.ManualReset, Up);
            using var p = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(Path.Combine(Folder, Path.GetFileName(Environment.ProcessPath!)), Arg) { UseShellExecute = false, WorkingDirectory = Folder });
            log.Write("First start: the window for the update's last part is " + (up.WaitOne(4000) ? "up" : "not up yet"));
        }
        catch (Exception e) when (e is not OutOfMemoryException)
        {
            log.Write("First start: no window for the update's last part: " + e.Message);
        }
    }

        public static bool Showing
    {
        get
        {
            if (!EventWaitHandle.TryOpenExisting(Down, out var down)) { return false; }
            down.Dispose();
            return true;
        }
    }

        public static void NotNow()
    {
        if (EventWaitHandle.TryOpenExisting(Down, out var down)) { using (down) { down.Set(); } }
    }

        public static void Show()
    {
        try
        {
            ApplicationConfiguration.Initialize();
            using var down = new EventWaitHandle(false, EventResetMode.ManualReset, Down);
            using var window = new FirstStartForm(true);
            using var timer = new System.Windows.Forms.Timer { Interval = 200 };
            var began = Environment.TickCount64;
            window.Shown += (_, _) =>
            {
                window.Update();
                if (EventWaitHandle.TryOpenExisting(Up, out var up)) { using (up) { up.Set(); } }
            };
            timer.Tick += (_, _) =>
            {
                if (Environment.TickCount64 - began > 45000 || down.WaitOne(0) || AppWindowUp())
                {
                    window.Close();
                }
            };
            timer.Start();
            Application.Run(window);
        }
        catch (Exception e) when (e is not OutOfMemoryException)
        {
        }
    }

    static bool AppWindowUp()
    {
        try
        {
            foreach (var p in System.Diagnostics.Process.GetProcessesByName(Path.GetFileNameWithoutExtension(Environment.ProcessPath!)))
            {
                using (p)
                {
                    try { if (p.Id != Environment.ProcessId && p.MainWindowTitle.StartsWith("First Mate ", StringComparison.Ordinal)) { return true; } } catch (InvalidOperationException) { }
                }
            }
            return false;
        }
        catch (Exception e) when (e is not OutOfMemoryException)
        {
            return true;
        }
    }

    public static void Tidy() => _ = Task.Run(async () =>
    {
        for (var i = 0; i < 5 && Directory.Exists(Folder); i++)
        {
            await Task.Delay(20000);
            Delete();
        }
    });

    public static void Delete()
    {
        try { if (Directory.Exists(Folder)) { Directory.Delete(Folder, true); } } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
    }
}

sealed class FirstStartForm : Form
{
    readonly Image back;
    readonly PointF[] points;
    readonly PointF from, to;
    readonly float scale;
    double shown;
    long last = Environment.TickCount64;

    public FirstStartForm(bool walked = false)
    {
        shown = walked ? 100 : 0;
        AutoScaleMode = AutoScaleMode.None;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        DoubleBuffered = true;
        Text = "First Mate";
        using (var ico = typeof(FirstStartForm).Assembly.GetManifestResourceStream("labmate.ico"))
        {
            if (ico is not null)
            {
                Icon = new Icon(ico);
            }
        }
        var screen = Screen.PrimaryScreen!.Bounds;
        Location = new Point(screen.X + screen.Width / 2, screen.Y + screen.Height / 2);
        _ = Handle;
        scale = DeviceDpi / 96f;
        ClientSize = new Size((int)(640 * scale), (int)(360 * scale));
        Location = new Point(screen.X + (screen.Width - Width) / 2, screen.Y + (screen.Height - Height) / 2);
        back = Image.FromStream(Resource(scale <= 1.05 ? "first-start-100.png" : scale <= 1.55 ? "first-start-150.png" : "first-start-200.png"));
        using var route = JsonDocument.Parse(Resource("route.json"));
        static PointF At(JsonElement e) => new(e[0].GetSingle(), e[1].GetSingle());
        points = [.. route.RootElement.GetProperty("points").EnumerateArray().Select(At)];
        from = At(route.RootElement.GetProperty("gradientFrom"));
        to = At(route.RootElement.GetProperty("gradientTo"));
    }

    static Stream Resource(string name) => typeof(FirstStartForm).Assembly.GetManifestResourceStream("first-start." + name) ?? throw new FileNotFoundException(name);

        public void To(int percent)
    {
        var now = Environment.TickCount64;
        var next = shown + Math.Max(0, percent - shown) * (1 - Math.Exp(-(now - last) / 70.0));
        last = now;
        if (next - shown > 0.01)
        {
            shown = next;
            Invalidate();
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.DrawImage(back, new Rectangle(Point.Empty, ClientSize));
        g.ScaleTransform(scale, scale);
        var whole = Math.Min((int)shown, points.Length - 1);
        var a = points[whole];
        var b = points[Math.Min(whole + 1, points.Length - 1)];
        var part = (float)(shown - whole);
        var dot = new PointF(a.X + (b.X - a.X) * part, a.Y + (b.Y - a.Y) * part);
        using (var colour = new LinearGradientBrush(from, to, Color.FromArgb(0x46, 0xD3, 0x6B), Color.FromArgb(0xFF, 0xE0, 0x40)) { WrapMode = WrapMode.TileFlipXY })
        using (var pen = new Pen(colour, 3.8f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
        {
            g.DrawLines(pen, [.. points.Take(whole + 1), dot]);
        }
        g.FillEllipse(Brushes.White, dot.X - 4.8f, dot.Y - 4.8f, 9.6f, 9.6f);
        using var edge = new Pen(Color.FromArgb(0x0E, 0x0B, 0x07), 1.8f);
        g.DrawEllipse(edge, dot.X - 4.8f, dot.Y - 4.8f, 9.6f, 9.6f);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            back.Dispose();
        }
        base.Dispose(disposing);
    }
}
