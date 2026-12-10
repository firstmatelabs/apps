// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace LabMate;

sealed partial class MainForm
{
    const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";

    static readonly string RunName = AppName();

        static partial void TrayAllowed(ref bool on);

    static bool TrayOn()
    {
        var on = true;
        TrayAllowed(ref on);
        return on;
    }

        public static bool StartInTray { get; set; }

    NotifyIcon? tray;
    ToolStripMenuItem? trayStartItem, trayOpenItem, trayQuitItem;

        void TrayLanguage()
    {
        if (trayOpenItem is not null)
        {
            trayOpenItem.Text = I18n.T("app.tray.open");
        }
        if (trayStartItem is not null)
        {
            trayStartItem.Text = I18n.T("app.tray.startwithwindows");
        }
        if (trayQuitItem is not null)
        {
            trayQuitItem.Text = I18n.T("app.tray.quit");
        }
    }

        void SetTrayStart(bool on)
    {
        settings.StartWithWindows = on;
        settings.Save(settingsFile);
        if (Program.InstanceMark.Length == 0)
        {
            SetStartWithWindows(on);
        }
        if (trayStartItem is not null && trayStartItem.Checked != on)
        {
            trayStartItem.Checked = on;
        }
        PushState();
    }
    readonly System.Windows.Forms.Timer gameWatch = new() { Interval = 3000 };
    bool quitting, everShown, asleep = true, pageStarted, shownAtPlaza;
    EventWaitHandle? showSignal;

    [DllImport("user32.dll")]
    static extern bool ShowWindow(IntPtr hwnd, int cmd);

        void StartTray()
    {
        if (!TrayOn())
        {
            asleep = false;
            return;
        }
        var menu = new ContextMenuStrip();
        trayOpenItem = (ToolStripMenuItem)menu.Items.Add(I18n.T("app.tray.open"), null, (_, _) => OpenWindow());
        var startItem = new ToolStripMenuItem(I18n.T("app.tray.startwithwindows")) { Checked = settings.StartWithWindows, CheckOnClick = true };
        startItem.CheckedChanged += (_, _) => SetTrayStart(startItem.Checked);
        trayStartItem = startItem;
        menu.Items.Add(startItem);
        menu.Items.Add(new ToolStripSeparator());
        trayQuitItem = (ToolStripMenuItem)menu.Items.Add(I18n.T("app.tray.quit"), null, (_, _) => Quit());
        tray = new NotifyIcon { Icon = Icon, Text = AppName(), ContextMenuStrip = menu, Visible = true };
        tray.MouseClick += (_, e) =>
        {
            if (e.Button == MouseButtons.Left)
            {
                OpenWindow();
            }
        };

        if (!settings.TraySetUp)
        {
            settings.TraySetUp = true;
            settings.StartWithWindows = true;
            settings.Save(settingsFile);
        }
        if (Program.InstanceMark.Length == 0)
        {
            SetStartWithWindows(settings.StartWithWindows);
        }
        KeysHeard(false);

        try
        {
            showSignal = new EventWaitHandle(false, EventResetMode.AutoReset, Program.LockName + ".Show" + Program.InstanceMark);
            var signal = showSignal;
            new Thread(() =>
            {
                while (true)
                {
                    try
                    {
                        signal.WaitOne();
                    }
                    catch (ObjectDisposedException)
                    {
                        return;
                    }
                    if (IsHandleCreated && !IsDisposed)
                    {
                        BeginInvoke(OpenWindow);
                    }
                }
            }) { IsBackground = true, Name = "Lab Mate show signal" }.Start();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or WaitHandleCannotBeOpenedException)
        {
            log.Write("Tray: the open-again signal could not be made: " + e.Message);
        }
        gameWatch.Tick += (_, _) => WatchGame();
        gameWatch.Start();
        if (StartInTray)
        {

            if (!IsHandleCreated)
            {
                CreateHandle();
            }
            fetch.Start();
            _ = Fetch();
        }
        WatchGame();
    }

    bool showQuietly;

    protected override bool ShowWithoutActivation => showQuietly || base.ShowWithoutActivation;

    protected override void SetVisibleCore(bool value)
    {

        if (value && StartInTray && !everShown && TrayOn())
        {
            if (!IsHandleCreated)
            {
                CreateHandle();
            }
            value = false;
        }
        base.SetVisibleCore(value);
    }

        async void StartPage()
    {
        if (pageStarted)
        {
            return;
        }
        pageStarted = true;
        try
        {
            _ = web.Handle;
            await InitPageAsync();
        }

        catch (Exception ex) when (ex is Microsoft.Web.WebView2.Core.WebView2RuntimeNotFoundException or InvalidOperationException or COMException or BadImageFormatException or DllNotFoundException)
        {
            log.Write("WebView2 failed: " + ex.GetType().Name + ": " + ex.Message);
            if (Visible)
            {
                MessageBox.Show(this, I18n.T("app.webview.missing") + "\n\n" + ex.Message, WindowTitle);
            }
            Quit();
        }
    }

    void OpenWindow()
    {
        showQuietly = false;
        everShown = true;
        StartPage();
        ResumePage();
        if (pageReady && !slow.Enabled)
        {
            slow.Start();
        }
        Show();
        if (WindowState == FormWindowState.Minimized)
        {
            WindowState = FormWindowState.Normal;
        }
        Activate();
    }

    void Quit()
    {
        quitting = true;
        if (tray is not null)
        {
            tray.Visible = false;
        }
        Close();
    }

        bool GameRunningNow()
    {

        if (SleepsFor.Any(name => Process.GetProcessesByName(name).Length > 0))
        {
            return false;
        }
        foreach (var p in Process.GetProcesses())
        {
            using (p)
            {
                if (!p.ProcessName.StartsWith("PathOfExile", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                try
                {
                    var file = p.MainModule?.FileName ?? "";
                    if (file.Contains("Path of Exile 2", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }
                }
                catch (Exception e) when (e is System.ComponentModel.Win32Exception or InvalidOperationException)
                {

                }
                return true;
            }
        }
        return false;
    }

    void WatchGame()
    {
        var running = GameRunningNow();
        if (running && asleep)
        {
            Wake();
        }
        else if (!running && !asleep)
        {
            Sleep();
        }
        if (running)
        {
            ShowAtPlaza();
        }
    }

    void Wake()
    {
        asleep = false;
        log.Write("The game is running: Lab Mate is awake");
        KeysHeard(true);
        StartPage();
        ResumePage();
        if (pageReady)
        {
            OpenLog();
            tick.Start();
            slow.Start();
        }
        fetch.Start();
    }

    void Sleep()
    {
        asleep = true;
        log.Write("The game is closed: Lab Mate is asleep");
        KeysHeard(false);
        tick.Stop();
        if (!Visible)
        {
            slow.Stop();
        }
        logFile?.Dispose();
        logFile = null;
        sideOverlay?.SetPicture(null, settings.OverlayLeft, false);
        if (!Visible)
        {
            SuspendPage();
        }

        _ = feed.GetUpdate(() => true, RestartArgs());
    }

        string[] RestartArgs() => TrayOn() && (!Visible || !asleep) ? ["--tray"] : [];

    async void SuspendPage()
    {
        try
        {
            if (web.CoreWebView2 is { } core && !Visible)
            {
                _ = await core.TrySuspendAsync();
            }
        }
        catch (Exception e) when (e is InvalidOperationException or COMException)
        {
        }
    }

    void ResumePage()
    {
        try
        {
            if (web.CoreWebView2 is { IsSuspended: true } core)
            {
                core.Resume();
            }
        }
        catch (Exception e) when (e is InvalidOperationException or COMException)
        {
        }
    }

        void ShowAtPlaza()
    {
        var atPlaza = zoneArea == "Labyrinth_Airlock";
        if (!atPlaza)
        {
            shownAtPlaza = false;
            return;
        }
        if (shownAtPlaza || Visible || Screen.AllScreens.Length < 2 || settings.Window is not { } w)
        {
            return;
        }
        shownAtPlaza = true;
        var mine = Screen.FromRectangle(new Rectangle(w.X, w.Y, Math.Max(1, w.Width), Math.Max(1, w.Height)));
        if (!FateGame(out var game) || Screen.FromRectangle(game).DeviceName == mine.DeviceName)
        {
            return;
        }
        everShown = true;
        StartPage();
        ResumePage();
        showQuietly = true;
        ShowWindow(Handle, 4);
    }

        void KeysHeard(bool on)
    {
#if !FIRSTMATE_BETA
        if (rawKeys is { Failed: false } keys && !keys.Listen(on))
        {
            log.Write("Raw keyboard input could not be " + (on ? "started" : "stopped"));
        }
#endif
    }

    #if FIRSTMATE_BETA
    static readonly string[] SleepsFor = [];
#else
    static readonly string[] SleepsFor = ["FirstMateBeta"];
#endif

        void SetStartWithWindows(bool on)
    {

        if (!Program.Official || !Program.Installed)
        {
            return;
        }
        try
        {
            using var key = Registry.CurrentUser.CreateSubKey(RunKey);
            if (on)
            {
                key.SetValue(RunName, "\"" + LauncherPath() + "\" --tray");
            }
            else if (key.GetValue(RunName) is not null)
            {
                key.DeleteValue(RunName, false);
            }
        }
        catch (Exception e) when (e is UnauthorizedAccessException or IOException or System.Security.SecurityException)
        {
            log.Write("Tray: start with Windows could not be set: " + e.Message);
        }
    }

        static string LauncherPath()
    {
        var exe = Application.ExecutablePath;
        var here = new DirectoryInfo(Path.GetDirectoryName(exe)!);
        if (here.Name.Equals("current", StringComparison.OrdinalIgnoreCase) && here.Parent is not null)
        {
            var stub = Path.Combine(here.Parent.FullName, Path.GetFileName(exe));
            if (File.Exists(stub))
            {
                return stub;
            }
        }
        return exe;
    }

        public static void RemoveStartWithWindows()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey, writable: true);
            key?.DeleteValue(RunName, false);
        }
        catch (Exception e) when (e is UnauthorizedAccessException or IOException or System.Security.SecurityException)
        {
        }
    }

        bool CloseToTray(FormClosingEventArgs e) => tray is not null && !quitting && e.CloseReason == CloseReason.UserClosing;

    void DisposeTray()
    {
        gameWatch.Dispose();
        if (tray is not null)
        {
            tray.Visible = false;
            tray.Dispose();
        }
        showSignal?.Dispose();
    }
}
