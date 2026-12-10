// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;

namespace LabMate;

static partial class Program
{
    static readonly Stopwatch since = Stopwatch.StartNew();
    static readonly List<(string What, long Ms)> marks = [];
    static string crashRoot = "";

    static partial void Marked(string what)
    {
        lock (marks)
        {
            marks.Add((what, since.ElapsedMilliseconds));
        }
    }

        internal static void StartupReport(AppLog log)
    {
        try
        {
            string phases;
            lock (marks)
            {
                phases = string.Join(", ", marks.Select(m => $"{m.What} {m.Ms} ms"));
            }
            using var me = Process.GetCurrentProcess();
            var beforeMain = Math.Max(0, (long)(DateTime.Now - me.StartTime).TotalMilliseconds - since.ElapsedMilliseconds);
            log.Write(FmHdr.Say());
            log.Write($"Startup: process to Main {beforeMain} ms; from Main: {phases}; first screen at {beforeMain + since.ElapsedMilliseconds} ms; memory {me.WorkingSet64 / 1048576} MB (private {me.PrivateMemorySize64 / 1048576} MB)");
        }
        catch (Exception e) when (e is InvalidOperationException or System.ComponentModel.Win32Exception or NotSupportedException)
        {
            log.Write("Startup: timing not available: " + e.Message);
        }
    }

    [DllImport("kernel32.dll")]
    static extern int RegisterApplicationRestart([MarshalAs(UnmanagedType.LPWStr)] string? commandLine, int flags);

    [DllImport("kernel32.dll")]
    static extern int UnregisterApplicationRestart();

    const int RestartNoPatch = 4;
    const int RestartNoReboot = 8;

    static string Quoted(string a) => a.Length > 0 && a.IndexOfAny([' ', '\t', '"']) < 0 ? a : "\"" + a.Replace("\"", "\\\"") + "\"";

    static string CrashMark => Path.Combine(crashRoot, "crash-restart.txt");

    static partial void Safety(string root, string[] args, AppLog log)
    {
        FmAddress.Log = log.Write;
        crashRoot = root;
        try
        {
            if (args.Contains("--restarted"))
            {
                log.Write("Started again after a crash");
            }

            var command = string.Join(" ", args.Where(a => a != "--restarted").Select(Quoted).Append("--restarted"));
            var hr = RegisterApplicationRestart(command, RestartNoPatch | RestartNoReboot);
            log.Write(hr == 0 ? "Crash restart: set up (Windows starts First Mate again after a crash or hang)" : $"Crash restart: not set up (0x{hr:X8})");
        }
        catch (Exception e) when (e is DllNotFoundException or EntryPointNotFoundException or ArgumentException)
        {
            log.Write("Crash restart: not set up: " + e.Message);
        }
    }

    static partial void Crashed(string root, AppLog log, object error)
    {
        try
        {
            var what = error is Exception x ? x.GetType().Name + ": " + x.Message : error?.ToString() ?? "unknown";
            MainForm.SaveStateNow();
            using var me = Process.GetCurrentProcess();
            var ranFor = DateTime.Now - me.StartTime;
            var lastAsked = File.Exists(CrashMark) && long.TryParse(File.ReadAllText(CrashMark).Trim(), out var ticks) ? new DateTime(ticks, DateTimeKind.Utc) : DateTime.MinValue;
            if (ranFor.TotalSeconds < 60 || (DateTime.UtcNow - lastAsked).TotalSeconds < 60)
            {
                UnregisterApplicationRestart();
                log.Write($"Crash: {what}; no restart asked (the last start or restart was less than 60 seconds ago)");
                return;
            }
            File.WriteAllText(CrashMark, DateTime.UtcNow.Ticks.ToString());
            log.Write($"Crash: {what}; restart asked (Windows starts First Mate again in a few seconds)");
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidOperationException or System.ComponentModel.Win32Exception or FormatException)
        {
            log.Write("Crash: " + e.Message);
        }
    }
}

sealed partial class MainForm
{

    partial void PageCacheCheck(ref bool kept) => kept = settings.PageCacheFor == Version;

    partial void PageCacheMark()
    {
        settings.PageCacheFor = Version;
        settings.Save(settingsFile);
    }

    partial void StartupDone()
    {
        Program.StartupReport(log);

        if (web.CoreWebView2 is { } core)
        {
            void Trim()
            {
                try
                {
                    core.MemoryUsageTargetLevel = !Visible || WindowState == FormWindowState.Minimized
                        ? Microsoft.Web.WebView2.Core.CoreWebView2MemoryUsageTargetLevel.Low
                        : Microsoft.Web.WebView2.Core.CoreWebView2MemoryUsageTargetLevel.Normal;
                }
                catch (Exception e) when (e is InvalidOperationException or COMException or ObjectDisposedException or NotImplementedException)
                {
                }
            }
            VisibleChanged += (_, _) => Trim();
            Resize += (_, _) => Trim();
            Trim();
        }
        _ = Task.Run(async () =>
        {
            for (var n = 0; ; n++)
            {
            await Task.Delay(n == 0 ? 30000 : 600000);
            try
            {
                using var me = Process.GetCurrentProcess();
                log.Write($"Memory {(n == 0 ? "30 seconds after the first screen" : n * 10 + " minutes on")}: {me.WorkingSet64 / 1048576} MB (private {me.PrivateMemorySize64 / 1048576} MB), {me.HandleCount} handles, {GC.CollectionCount(2)} full clean-ups");
            }
            catch (Exception e) when (e is InvalidOperationException or System.ComponentModel.Win32Exception)
            {
            }
            }
        });
    }

        internal static void SaveStateNow()
    {
        try
        {
            if (Current is { } m)
            {
                m.settings.Save(m.settingsFile);
            }
        }
        catch (Exception e) when (e is InvalidOperationException or ArgumentException or IOException)
        {
        }
    }

    string? spotsKey;
    string? spotsPending;
    long spotsSince;

        static readonly string[] SpotFields = ["Dx", "Dy", "Scale", "Corner", "Stack", "Low", "Top"];

        static readonly Dictionary<string, string> SpotAnchors = new()
    {
        ["side"] = "Stack", ["card"] = "Corner", ["clock"] = "Low", ["race"] = "Stack", ["warn"] = "Top", ["badge"] = "Top", ["gems"] = "Top",
    };

    partial void SpotsInit() => OverlayForm.GameSizeSeen = SpotsSizeSeen;

    static PropertyInfo[] PlaceFields(IEnumerable<string>? only) =>
        typeof(OverlayPlace).GetProperties(BindingFlags.Public | BindingFlags.Instance).Where(p => p.CanRead && p.CanWrite && (only is null || only.Contains(p.Name))).ToArray();

    static OverlayPlace ClonePlace(OverlayPlace from)
    {
        var copy = new OverlayPlace();
        foreach (var p in PlaceFields(null))
        {
            p.SetValue(copy, p.GetValue(from));
        }
        return copy;
    }

        void SpotsSizeSeen(int width, int height)
    {
        var key = $"{width}x{height}";
        if (key == spotsKey)
        {
            spotsPending = null;
            return;
        }
        if (spotsKey is null)
        {
            spotsKey = settings.OverlaySpotSize;
            if (spotsKey is null)
            {

                settings.OverlaySpotSize = spotsKey = key;
                settings.Save(settingsFile);
                log.Write($"Overlay spots: using the {key} set");
                return;
            }
            if (key == spotsKey)
            {
                log.Write($"Overlay spots: using the {key} set");
                return;
            }
        }
        var now = Environment.TickCount64;
        if (spotsPending != key)
        {
            spotsPending = key;
            spotsSince = now;
            return;
        }
        if (now - spotsSince < 2000)
        {
            return;
        }
        spotsPending = null;
        var sets = settings.OverlaySpotSets ??= [];

        sets[spotsKey!] = settings.OverlayPlaces.ToDictionary(kv => kv.Key, kv => ClonePlace(kv.Value));
        var known = sets.Remove(key, out var saved);
        var fields = PlaceFields(SpotFields);
        var spotsKeyWas = spotsKey!;
        var was2 = spotsKeyWas.Split('x');
        var fromW = was2.Length == 2 && int.TryParse(was2[0], out var fw) ? fw : 0;
        var fromH = was2.Length == 2 && int.TryParse(was2[1], out var fh) ? fh : 0;

        var shape = fromW > 0 && fromH > 0 ? (double)width / height / ((double)fromW / fromH) : 1;
        foreach (var (name, live) in settings.OverlayPlaces)
        {
            if (known && saved!.TryGetValue(name, out var was))
            {
                foreach (var f in fields)
                {
                    f.SetValue(live, f.GetValue(was));
                }
            }
            else if (fromW > 0 && fromH > 0 && Math.Abs(shape - 1) > 0.02 && name is "clock" or "race" && !known && !live.Off)
            {

                live.Dx = live.Dy = 0;
                live.Low = name == "clock";
                live.Stack = name == "race";
            }
            else if (fromW > 0 && fromH > 0 && name == "card" && !live.Off)
            {

                double Fit(int h) => Math.Clamp(h / 1440.0, 0.55, 1.6);
                var m = cardOverlay?.ShadowMargin ?? 0;
                var wide = cardOverlay is { IsDisposed: false } co && co.DrawnRect is { Width: > 0 } cr ? cr.Width / co.ShownScale : 548;
                double was1 = live.Scale * Fit(fromH), scale = Math.Min(live.Scale, Math.Max(Math.Min(live.Scale, 0.9), live.Scale * shape)), now1 = scale * Fit(height);
                double panel0 = (wide - 2 * m) * was1, panel1 = (wide - 2 * m) * now1;
                var left0 = (fromW - panel0) / 2 + live.Dx;
                var room0 = fromW - panel0;
                var left1 = room0 <= 0 ? 0 : Math.Clamp(left0 / room0, 0, 1) * Math.Max(0, width - panel1);
                live.Dx = (int)Math.Round(left1 - (width - panel1) / 2);
                live.Dy = (int)Math.Round(live.Dy * (double)height / fromH);
                cardOverlay?.SetScale(scale);
                live.Scale = scale;
            }
            else if (fromW > 0 && fromH > 0)
            {

                live.Dx = (int)Math.Round(live.Dx * (double)width / fromW);
                live.Dy = (int)Math.Round(live.Dy * (double)height / fromH);
            }
            else
            {
                live.Dx = live.Dy = 0;
                if (SpotAnchors.TryGetValue(name, out var anchor))
                {
                    typeof(OverlayPlace).GetProperty(anchor)?.SetValue(live, true);
                }
            }
        }
        if (known)
        {
            foreach (var (name, was) in saved!.Where(kv => !settings.OverlayPlaces.ContainsKey(kv.Key)))
            {
                settings.OverlayPlaces[name] = ClonePlace(was);
            }
        }
        while (sets.Count > 12)
        {
            sets.Remove(sets.Keys.First(k => k != spotsKey));
        }
        spotsKey = key;
        settings.OverlaySpotSize = key;
        settings.Save(settingsFile);
        log.Write($"Overlay spots: using the {key} set" + (known ? "" : fromW > 0 && fromH > 0 ? $" (a new size: the {spotsKeyWas} spots, scaled)" : " (a new size: default spots)"));
    }
}
