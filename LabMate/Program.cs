// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using Velopack;

namespace LabMate;

static partial class Program
{
        static partial void Identity(ref string lockName, ref string feedHome);

        static partial void Marked(string what);
    static partial void Safety(string root, string[] args, AppLog log);
        static partial void FirstStart(string root, string feed, string[] args, AppLog log);
        static partial void OnlyWindow(string[] args, ref bool done);
    static partial void Uninstalling();
    static partial void DataFolder(string install, ref string data);
    static partial void Crashed(string root, AppLog log, object error);
    internal static void Mark(string what) => Marked(what);

        public static bool Official => false;

        public static bool Installed { get; } =
        new DirectoryInfo(AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar)).Name.Equals("current", StringComparison.OrdinalIgnoreCase);

        public const string UnofficialLine = "Unofficial build: zone layouts need the official build from firstmate.gg";

        public static string InstanceMark { get; private set; } = "";

        public static string LockName { get; private set; } = "FirstMateLabs.LabMate";

        public static string HomeAddress { get; private set; } = Feed.Home;

    [STAThread]
    static void Main(string[] args)
    {
        var done = false;
        OnlyWindow(args, ref done);
        if (done)
        {
            return;
        }
        Mark("main");

        VelopackApp.Build().OnBeforeUninstallFastCallback(_ => { MainForm.RemoveStartWithWindows(); Uninstalling(); }).Run();

        var rootArg = Array.IndexOf(args, "--root");
        var mark = rootArg >= 0 && rootArg + 1 < args.Length ? "." + Math.Abs(Path.GetFullPath(args[rootArg + 1]).ToUpperInvariant().GetHashCode(StringComparison.Ordinal)) : "";
        InstanceMark = mark;
        MainForm.StartInTray = args.Contains("--tray");
        var lockName = "FirstMateLabs.LabMate";
        var feedHome = Feed.Home;
        Identity(ref lockName, ref feedHome);
        if (!Official)
        {
            lockName += ".Unofficial";
        }
        LockName = lockName;
        HomeAddress = feedHome;
        using var one = new Mutex(true, lockName + mark, out var first);
        if (!first)
        {

            if (!MainForm.StartInTray && EventWaitHandle.TryOpenExisting(lockName + ".Show" + mark, out var show))
            {
                using (show)
                {
                    show.Set();
                }
            }
            return;
        }
        ApplicationConfiguration.Initialize();
        var root = FindRoot(args);
        Directory.CreateDirectory(root);
        var log = new AppLog(Path.Combine(root, "lab-mate.log"));
        Mark("log");
        Safety(root, args, log);
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) =>
        {
            log.Write("Fault in the window: " + e.Exception);
            var stack = PathScrub.Clean(e.Exception.StackTrace ?? "");
            MainForm.Current?.ReportProblem("crash", e.Exception.GetType().Name + ": " + e.Exception.Message, new { where = "window", stack = stack.Length > 2800 ? stack[..2800] : stack }, MainForm.CrashKey(e.Exception));
        };
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            log.Write("Fault: " + e.ExceptionObject);
            if (e.ExceptionObject is Exception x)
            {
                MainForm.SaveCrash(root, x);
            }
            Crashed(root, log, e.ExceptionObject);
        };
        var at = Array.IndexOf(args, "--feed");

        var feed = at >= 0 && at + 1 < args.Length && Uri.TryCreate(args[at + 1], UriKind.Absolute, out var test) && test.IsLoopback ? args[at + 1] : feedHome;
        FirstStart(root, feed, args, log);
        Application.Run(new MainForm(root, log, feed));
    }

        static string FindRoot(string[] args)
    {
        var found = FindOfficialRoot(args);

        return Official ? found : Path.Combine(found, "unofficial");
    }

    static string FindOfficialRoot(string[] args)
    {
        var at = Array.IndexOf(args, "--root");
        if (at >= 0 && at + 1 < args.Length)
        {
            return Path.GetFullPath(args[at + 1]);
        }
        var here = new DirectoryInfo(AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar));

        if (here.Name.Equals("current", StringComparison.OrdinalIgnoreCase) && here.Parent is not null)
        {
            var data = Path.Combine(here.Parent.FullName, "data");
            DataFolder(here.Parent.FullName, ref data);
            return data;
        }
        return Path.Combine(here.FullName, "data");
    }
}
