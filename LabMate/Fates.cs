// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Runtime.InteropServices;
using System.Text.Json;

namespace LabMate;

sealed partial class MainForm
{
        const int FateShownFor = 6;

        int ShownFor => (DateTime.UtcNow - fateVirtualUntil).TotalSeconds < 10 ? 3 : FateShownFor;

    [DllImport("user32.dll", EntryPoint = "GetForegroundWindow")]
    static extern IntPtr FateFront();

    [DllImport("user32.dll", EntryPoint = "GetWindowThreadProcessId")]
    static extern uint FateWindowProcess(IntPtr window, out uint processId);

    [DllImport("user32.dll", EntryPoint = "GetClientRect")]
    [return: MarshalAs(UnmanagedType.Bool)]
    static extern bool FateClientRect(IntPtr window, out Rectangle rect);

    [DllImport("user32.dll", EntryPoint = "ClientToScreen")]
    [return: MarshalAs(UnmanagedType.Bool)]
    static extern bool FateClientToScreen(IntPtr window, ref Point point);

        string FateKeyName => FateKeyWords(false);

        string FateKeyWords(bool english) => settings.FateKey == "Oem3" ? (english ? I18n.En("app.fatekey.tilde") : I18n.T("app.fatekey.tilde")) : FateKeyIsCtrl ? "Ctrl" : settings.FateKey;

    bool FateKeyIsCtrl => settings.FateKey is "ControlKey" or "LControlKey" or "RControlKey";

        SetupCheck FateCheck() =>
        !settings.Fates ? SetupCheck.Of("fates", "app.check.fates.name", "ok", "app.check.fates.off")
        : fateReader is not { Ready: true } ? SetupCheck.Of("fates", "app.check.fates.name", "warn", "app.check.fates.nopictures")
        : !settings.Overlay ? SetupCheck.Of("fates", "app.check.fates.name", "warn", "app.check.fates.nooverlay")
        : new SetupCheck("fates", I18n.En("app.check.fates.name"), "ok", I18n.En("app.check.fates.ready", ("key", FateKeyWords(true))))
        {
            PageName = I18n.T("app.check.fates.name"),
            PageText = I18n.T("app.check.fates.ready", ("key", FateKeyWords(false))),
        };

    [DllImport("user32.dll")]
    static extern short GetAsyncKeyState(int key);

    [DllImport("user32.dll", EntryPoint = "GetCursorPos")]
    [return: MarshalAs(UnmanagedType.Bool)]
    static extern bool FatePointer(out Point point);

        partial void KeyLook(Rectangle window);
        bool keyPictureWanted;
        partial void KeyLookPicture(Bitmap picture, Rectangle window);
        partial void FateFrontAllowed(ref bool front);

        bool FateKeyHeldNow() => Enum.TryParse<Keys>(settings.FateKey, out var k) && FateVkDown((int)k);

    RawKeys? rawKeys;
    bool rawOnlyLogged;

        bool FateVkDown(int vkey)
    {
        if (DateTime.UtcNow < fateVirtualUntil)
        {
            return true;
        }
        var state = (GetAsyncKeyState(vkey) & 0x8000) != 0;
        if (state)
        {
            return true;
        }
        if (!RawKeys.IsDown(vkey))
        {
            return false;
        }
        if (!rawOnlyLogged)
        {
            rawOnlyLogged = true;
            log.Write("Fate key seen by raw keyboard input only: the key-state check is blocked on this PC");
        }
        return true;
    }

    FateReader? fateReader;
    FateOverlay? fateOverlay;
    readonly System.Windows.Forms.Timer fateTimer = new() { Interval = 700 };
    bool fateBusy;
    int fateOpen = -1, fateFree = -1;
    List<FateCard> fateSeen = [];
    string fateLast = "";
    DateTime fateShownUntil, fateKeyAt;
    readonly System.Windows.Forms.Timer fateKeyTimer = new() { Interval = 30 };
    bool fateKeyDown, fateMouseDown, fateKeyLooked;
    int fateEmptyPresses;
    DateTime fateEmptyAt;

    void StartFates()
    {
        try
        {
            fateReader = new FateReader(Path.Combine(AppContext.BaseDirectory, "wwwroot", "fates"));
        }
        catch (Exception e) when (e is IOException or ArgumentException or UnauthorizedAccessException)
        {
            log.Write("Fate cards: the card pictures could not be loaded: " + e.Message);
            return;
        }
        if (!fateReader.Ready)
        {
            log.Write("Fate cards: no card pictures found, so cards are not read");
            return;
        }
        FateRules.Load(Path.Combine(root, "fate-worth.json"));

        FateValues.LoadPriceCache(Path.Combine(root, "fate-prices.json"));
        FateValues.ApplyOverrides(FateValueOverrides());
        FatePricesCheck();

        if (settings.FateProfileRules != FateRules.ProfileRules)
        {
            ApplySavedProfile();
            settings.FateProfileRules = FateRules.ProfileRules;
            settings.Save(settingsFile);
        }
        FateRules.Trade = settings.FateTrade;
        FateRules.SsfCurrency = settings.FateSsfCurrency;
        FateRules.GoldGoal = settings.FateGold;
        if (tradeJustDefaulted)
        {
            ApplySavedProfile();
        }
        FateRules.Slots = Math.Clamp(settings.FateSlots, 2, 3);
        FateOverlay.HideFromPictures = settings.HideFromRecordings;
        fateTimer.Tick += (_, _) => FateTick();
        try
        {
            rawKeys = new RawKeys();
            if (rawKeys.Failed)
            {
                log.Write("Raw keyboard input could not be set up; only the key-state check is used");
            }
        }
        catch (Exception e) when (e is InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            log.Write("Raw keyboard input could not be set up: " + e.Message);
        }
        fateTimer.Start();
        fateKeyTimer.Tick += (_, _) => FateKeyTick();
        FormClosed += (_, _) =>
        {
            fateTimer.Dispose();
            fateKeyTimer.Dispose();
            rawKeys?.Dispose();
            fateButton?.Dispose();
            fateOverlay?.Dispose();
        };
    }

        void FatePricesCheck()
    {
        if (FateValues.PricesStale)
        {
            _ = FateValues.RefreshPrices(path => feed.GetText(path), Path.Combine(root, "fate-prices.json"), log.Write).ContinueWith(_ => FateRules.ValuesChanged(), TaskScheduler.Default);
        }
    }

        partial void FlagsArrived()
    {
        FateValues.ApplyOverrides(FateValueOverrides());
        FateRules.ValuesChanged();
        fateLast = "";
    }

        void ApplySavedProfile()
    {
        if (string.IsNullOrEmpty(settings.FateProfile) || settings.FateProfile == "skip")
        {
            return;
        }
        try
        {
            using var doc = JsonDocument.Parse(settings.FateProfile);
            var p = doc.RootElement;
            string[] Arr(string n) => p.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.Array ? [.. v.EnumerateArray().Select(e => e.GetString() ?? "")] : [];
            var weapons = Arr("weapons");
            if (weapons.Length == 0 && p.TryGetProperty("weapon", out var one) && one.ValueKind == JsonValueKind.String) { weapons = [one.GetString() ?? ""]; }
            var offhand = p.TryGetProperty("offhand", out var o) && o.ValueKind == JsonValueKind.String ? o.GetString() ?? "any" : "any";
            FateRules.SetProfile(Path.Combine(root, "fate-worth.json"), FateRules.ProfileWorths(weapons, offhand, Arr("slots"), Arr("damage"), Arr("defence"), settings.FateTrade));
        }
        catch (JsonException)
        {

        }
    }

        void FateLessonOnZone(string area)
    {
        if (!settings.Fates || settings.FateUsed || settings.FateZoneSeen || !settings.Welcomed
            || area.Contains("town", StringComparison.OrdinalIgnoreCase) || area.Contains("Hideout", StringComparison.OrdinalIgnoreCase) || area.Contains("Labyrinth", StringComparison.Ordinal))
        {
            return;
        }
        settings.FateZoneSeen = true;
        settings.Save(settingsFile);
        PushState();
        var tip = new System.Windows.Forms.Timer { Interval = 2500 };
        tip.Tick += (_, _) =>
        {
            tip.Stop();
            tip.Dispose();
            if (FateGame(out var window))
            {
                fateOverlay ??= new FateOverlay();
                fateOverlay.Say(window, I18n.T("ov.fate.tip", ("key", FateKeyName)));
                var hide = new System.Windows.Forms.Timer { Interval = 10000 };
                hide.Tick += (_, _) => { hide.Stop(); hide.Dispose(); if (!fateKeyDown) { fateOverlay?.Hide(); } };
                hide.Start();
            }
        };
        tip.Start();
    }

        bool FateMessage(string type, JsonElement msg)
    {
        var file = Path.Combine(root, "fate-worth.json");
        switch (type)
        {
            case "fateworthask":
                if (fateReader is { Ready: true } r)
                {
                    Post(new { type = "fateworth", list = FateRules.WorthList(r.Rewards) });
                }
                return true;
            case "fateworthset":
                if (msg.TryGetProperty("id", out var id) && id.GetString() is { Length: > 0 } reward && msg.TryGetProperty("worth", out var w) && w.ValueKind == JsonValueKind.Number)
                {
                    FateRules.SetWorth(file, reward, w.GetInt32());
                    fateLast = "";
                }
                return true;
            case "fateprofile":
                {
                    string Pick(string name) => msg.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";
                    string[] Picks(string name) => msg.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Array ? [.. v.EnumerateArray().Where(e => e.ValueKind == JsonValueKind.String).Select(e => e.GetString() ?? "")] : [];
                    if (Pick("skip") == "yes")
                    {
                        settings.FateProfile = "skip";
                    }
                    else
                    {
                        var offhand = Pick("offhand");
                        string[] weapons = Picks("weapons"), slots = Picks("slots"), damage = Picks("damage"), defence = Picks("defence");
                        FateRules.SetProfile(file, FateRules.ProfileWorths(weapons, offhand, slots, damage, defence, settings.FateTrade));
                        settings.FateProfile = System.Text.Json.JsonSerializer.Serialize(new { weapons, offhand, slots, damage, defence });
                        settings.FateProfileRules = FateRules.ProfileRules;
                        log.Write($"Fate Cards tuned to the build: weapons {string.Join("/", weapons)}, off-hand {offhand}, gear {string.Join("/", slots)}, damage {string.Join("/", damage)}, defence {string.Join("/", defence)}");
                        fateLast = "";
                        if (fateReader is { Ready: true } rr)
                        {
                            Post(new { type = "fateworth", list = FateRules.WorthList(rr.Rewards) });
                        }
                    }
                    settings.Save(settingsFile);
                    PushState();
                }
                return true;
            case "fatekey":
                if (msg.TryGetProperty("key", out var key) && key.GetString() is { Length: > 0 } name && Enum.TryParse<Keys>(name, out _))
                {
                    settings.FateKey = name;
                    settings.Save(settingsFile);
                    fateKeyDown = FateKeyHeldNow();
                    if (!fateKeyDown) FateLootRelease();
                    PushState();
                }
                return true;
            default:
                return false;
        }
    }

        static string FateWhyNotFront()
    {
        var front = FateFront();
        if (front == IntPtr.Zero)
        {
            return "no window in front";
        }
        _ = FateWindowProcess(front, out var id);
        var name = "?";
        try
        {
            using var process = System.Diagnostics.Process.GetProcessById((int)id);
            name = process.ProcessName;
        }
        catch (Exception e) when (e is ArgumentException or InvalidOperationException)
        {
        }
        var corner = Point.Empty;
        var size = FateClientRect(front, out var r) && FateClientToScreen(front, ref corner) ? $"{r.Width}x{r.Height} at {corner.X},{corner.Y}" : "size unknown";
        return FateGame(out _) ? "game in front (" + name + ", " + size + ")" : "window in front is " + name + ", " + size;
    }

    static readonly object fateFrontGate = new();
    static long fateFrontAt = long.MinValue / 2, fateNameAt = long.MinValue / 2;
    static bool fateFrontWas, fateNameIsGame;
    static Rectangle fateFrontWindow;
    static IntPtr fateNameWindow;
    static uint fateNamePid;

        static bool FateIsGameWindow(IntPtr window)
    {
        if (window == IntPtr.Zero)
        {
            return false;
        }
        _ = FateWindowProcess(window, out var id);
        var now = Environment.TickCount64;
        lock (fateFrontGate)
        {
            if (window == fateNameWindow && id == fateNamePid && now - fateNameAt < 30_000)
            {
                return fateNameIsGame;
            }
        }
        bool isGame;
        try
        {
            using var process = System.Diagnostics.Process.GetProcessById((int)id);
            isGame = process.ProcessName.StartsWith("PathOfExile", StringComparison.OrdinalIgnoreCase);
        }
        catch (Exception e) when (e is ArgumentException or InvalidOperationException)
        {
            isGame = false;
        }
        lock (fateFrontGate)
        {
            (fateNameWindow, fateNamePid, fateNameIsGame, fateNameAt) = (window, id, isGame, now);
        }
        return isGame;
    }

    static bool FateGame(out Rectangle window)
    {
        var now = Environment.TickCount64;
        lock (fateFrontGate)
        {
            if (now - fateFrontAt < 60)
            {
                window = fateFrontWindow;
                return fateFrontWas;
            }
        }
        var found = FateGameNow(out window);
        lock (fateFrontGate)
        {
            (fateFrontAt, fateFrontWas, fateFrontWindow) = (now, found, window);
        }
        return found;
    }

    static bool FateGameNow(out Rectangle window)
    {
        window = default;
        var game = FateFront();

        var corner = Point.Empty;
        if (game == IntPtr.Zero || !FateClientRect(game, out var r) || !FateClientToScreen(game, ref corner))
        {
            return false;
        }
        if (!FateIsGameWindow(game))
        {
            return false;
        }

        window = new Rectangle(corner.X, corner.Y, r.Width, r.Height);
        return window.Width >= 800 && window.Height >= 600;
    }

        FateButton? fateButton;
    DateTime fateVirtualUntil, fateButtonLastTick;
    double fateFrontQuietSeconds;
    readonly Queue<DateTime> fateFrontKeyTimes = new();
    Point fateLastPointer;
    DateTime fateLastCountedEvent;
    bool fateKeysBlocked, fateKeysSeenInGame;

        void FateButtonPressed() => fateVirtualUntil = DateTime.UtcNow.AddMilliseconds(200);

        void FateButtonMoved(double[] spot)
    {
        settings.FateButtonAt = spot;
        settings.Save(settingsFile);
    }

        void FateButtonTick(bool front, Rectangle window)
    {
        var now = DateTime.UtcNow;
        var dt = fateButtonLastTick == default ? 0 : Math.Min(2, (now - fateButtonLastTick).TotalSeconds);
        fateButtonLastTick = now;
        if (fateKeysSeenInGame || rawKeys is not { Failed: false })
        {
            fateKeysBlocked = false;
        }
        else if (front)
        {
            if (RawKeys.LastEvent > now.AddSeconds(-dt - 0.05) && RawKeys.LastEvent != default && RawKeys.LastEvent != fateLastCountedEvent)
            {

                fateLastCountedEvent = RawKeys.LastEvent;
                fateFrontQuietSeconds = 0;
                fateFrontKeyTimes.Enqueue(now);
                while (fateFrontKeyTimes.Count > 0 && (now - fateFrontKeyTimes.Peek()).TotalSeconds > 60)
                {
                    fateFrontKeyTimes.Dequeue();
                }
                if (fateFrontKeyTimes.Count >= 20)
                {
                    fateKeysSeenInGame = true;
                    if (fateKeysBlocked)
                    {
                        log.Write("Fate Cards: key presses reach Lab Mate; the Fate Cards button is hidden");
                    }
                    fateKeysBlocked = false;
                }
            }
            else if (!fateKeysSeenInGame && !InQuietZone && !loading && zoneArea.Length > 0 && FatePointer(out var pointer) && pointer != fateLastPointer)
            {

                fateLastPointer = pointer;
                fateFrontQuietSeconds += dt;
                if (!fateKeysBlocked && fateFrontQuietSeconds > 180)
                {
                    fateKeysBlocked = true;
                    log.Write("Fate Cards: no key presses reach Lab Mate while the game is in front; showing the Fate Cards button to click instead");
                }
            }
        }
        var show = fateKeysBlocked && front && settings.Fates && settings.Overlay && !loading && !InQuietZone && zoneArea.Length > 0;
        if (show)
        {
            fateButton ??= new FateButton(FateButtonPressed, FateButtonMoved) { Spot = settings.FateButtonAt };
            fateButton.Place(window);
            if (!fateButton.Visible)
            {
                fateButton.Show();
            }
        }
        else if (fateButton is { Visible: true })
        {
            fateButton.Hide();
        }
    }

    void FateTick()
    {
        var front = FateGame(out var frontWindow);
        FateFrontAllowed(ref front);
        FateButtonTick(front, frontWindow);
        var watch = settings.Fates && settings.Overlay && front && fateReader is { Ready: true };
        if (!watch && settings.Fates && FateKeyHeldNow() && (DateTime.UtcNow - fateNoLookLogged).TotalSeconds > 20)
        {

            fateNoLookLogged = DateTime.UtcNow;
            log.Write("Fate key pressed, not watched: " + FateWhyNotFront() + $"; overlay {(settings.Overlay ? "on" : "off")}, card pictures {(fateReader is { Ready: true } ? "ready" : "missing")}");
        }
        if (watch != fateKeyTimer.Enabled)
        {
            fateKeyTimer.Enabled = watch;
            if (watch)
            {
                fateKeyDown = FateKeyHeldNow();
                if (!fateKeyDown) FateLootRelease();
            }
            else
            {
                fateKeyDown = FateKeyHeldNow();
                if (!fateKeyDown) FateLootRelease();
                fateMouseDown = false;
            }
        }
        if (!settings.Fates || !settings.Overlay || loading)
        {
            ShowFates(null, default);
            return;
        }
        if (!front || (!fateKeyDown && DateTime.UtcNow > fateShownUntil))
        {
            ShowFates(null, default);
        }
    }

        static bool FatePointerOnCards(Rectangle window)
    {
        if (!FatePointer(out var at))
        {
            return true;
        }
        var k = window.Height / 1440.0;
        return Math.Abs(at.X - (window.Left + (window.Width / 2))) < 800 * k && at.Y > window.Top + (0.12 * window.Height) && at.Y < window.Top + (0.92 * window.Height);
    }

        DateTime fateNoLookLogged;

    void FateKeyTick()
    {
        if (!Enum.TryParse<Keys>(settings.FateKey, out var key) || loading || asleep)
        {
            if ((loading || asleep) && FateKeyHeldNow() && (DateTime.UtcNow - fateNoLookLogged).TotalSeconds > 20)
            {
                fateNoLookLogged = DateTime.UtcNow;
                log.Write("Fate key pressed, skipped: " + (asleep ? "Lab Mate is asleep (it thinks the game is closed)" : "a loading screen is on"));
            }
            return;
        }
        var now = DateTime.UtcNow;
        var down = FateVkDown((int)key);
        if (fateKeyDown && !fateKeyCombo && FateOtherKeyDown((int)key, fateKeysAtPress))
        {
            fateKeyCombo = true;
        }
        if (down && !fateKeyDown)
        {
            fateKeyDown = true;

            fateKeyCombo = DateTime.UtcNow < fateComboUntil;
            fateKeysAtPress = FateKeysDown((int)key);
            fateLootPending = null;
            fateKeyAt = now;
            fateMouseDown = (GetAsyncKeyState(0x01) & 0x8000) != 0;
            fateKeyLooked = !InQuietZone && FateGame(out var window) && (!FateKeyIsCtrl || now < fateVirtualUntil || FatePointerOnCards(window) || (now - fateBossSeen).TotalMinutes < 2);
            if (!fateKeyLooked && (now - fateNoLookLogged).TotalSeconds > 20)
            {

                fateNoLookLogged = now;
                var why = InQuietZone ? "in town or a hideout (" + zoneArea + ")"
                    : !FateGame(out var w2) ? "the game window was not found in front"
                    : FatePointer(out var at) ? $"pointer at {at.X},{at.Y}, away from the cards in the window {w2.X},{w2.Y} {w2.Width}x{w2.Height}" : "pointer not read";
                log.Write("Fate key pressed, no look: " + why);
            }
            if (fateKeyLooked && fateSteps is not null && fateOverlay is { Visible: true })
            {

                fateKeyLooked = false;
                fateShownUntil = now.AddSeconds(8);
                log.Write("Fate key pressed with the boss order up: the order is kept");
                return;
            }
            if (fateKeyLooked && FateLootDue())
            {
                LootHintPressed();
            }
            if (fateKeyLooked && FeaturePaused("fates", out var pausedNote) && FateGame(out var pausedWindow))
            {

                fateKeyLooked = false;
                fateShownUntil = now.AddSeconds(4);
                fateOverlay ??= new FateOverlay();
                fateSteps = null;
                fateOverlay.Say(pausedWindow, pausedNote.Length > 0 ? pausedNote : I18n.T("ov.fate.paused"));
                return;
            }
            if (fateKeyLooked)
            {
                FatePricesCheck();
                FateLook();
            }
            return;
        }
        if (fateBusy && fateSteps is null)
        {

            var busyClick = (GetAsyncKeyState(0x01) & 0x8000) != 0;
            if (busyClick && !fateBusyMouse)
            {
                fateClicksInLook.Add(Cursor.Position);
            }
            fateBusyMouse = busyClick;
        }
        if (fateSteps is not null)
        {

            if ((GetAsyncKeyState(0x1B) & 0x8000) != 0)
            {
                ShowFates(null, default);
                return;
            }
            var stepClick = (GetAsyncKeyState(0x01) & 0x8000) != 0;
            if (stepClick && !fateMouseDown)
            {
                FateStepClick(Cursor.Position);
            }
            fateMouseDown = stepClick;
            if (!down && fateKeyDown)
            {
                fateKeyDown = false;
                FateLootRelease();
            }
            return;
        }
        if (down)
        {
            var click = (GetAsyncKeyState(0x01) & 0x8000) != 0;

                if (!fateMouseDown && click && fateKeyLooked)
                {
                    ShowFates(null, default);
                }
                fateMouseDown = click;
                return;
        }
        if (fateKeyDown)
        {
            fateKeyDown = false;
            FateLootRelease();

            if ((now - fateKeyAt).TotalMilliseconds > 450)
            {
                fateShownUntil = now;
                ShowFates(null, default);
            }
            else if (fateKeyLooked)
            {
                fateShownUntil = now.AddSeconds(ShownFor);
            }
        }
    }

    bool fateKeyCombo;
    Dictionary<string, int>? fateLootPending;
    Rectangle fateLootPendingWindow;

    void FateLootRelease()
    {
        if (fateKeyCombo)
        {
            fateComboUntil = DateTime.UtcNow.AddMilliseconds(700);
        }
        if (fateLootPending is not { } pending)
        {
            return;
        }
        fateLootPending = null;
        if (fateKeyCombo)
        {
            fateComboUntil = DateTime.UtcNow.AddMilliseconds(700);
            log.Write("Fate loot: not noted, the key was part of a shortcut");
            return;
        }
        FateLootPress(pending, fateLootPendingWindow);
    }

    DateTime fateComboUntil;
    HashSet<int> fateKeysAtPress = [];

    static bool FateSkipKey(int vk, int fateKey) =>
        vk == fateKey || vk is 0x10 or 0x11 or 0x12 or >= 0xA0 and <= 0xA5 or 0x5B or 0x5C or 0x14 or 0x90 or 0x91;

        static HashSet<int> FateKeysDown(int fateKey)
    {
        var held = new HashSet<int>();
        for (var vk = 0x08; vk <= 0xFE; vk++)
        {
            if (!FateSkipKey(vk, fateKey) && (GetAsyncKeyState(vk) & 0x8000) != 0)
            {
                held.Add(vk);
            }
        }
        return held;
    }

        static bool FateOtherKeyDown(int fateKey, HashSet<int> heldAtPress)
    {
        for (var vk = 0x08; vk <= 0xFE; vk++)
        {
            if (FateSkipKey(vk, fateKey) || heldAtPress.Contains(vk))
            {
                continue;
            }
            if ((GetAsyncKeyState(vk) & 0x8000) != 0)
            {
                return true;
            }
        }
        return false;
    }

    bool fateLookQueued;
    DateTime fateBossSeen;
    long fatePlanMs, fateShotMs, fateReadMs, fateWordsMs, fatePrepMs;
    string zoneArea = "";

        bool InQuietZone => zoneArea.Contains("_town", StringComparison.OrdinalIgnoreCase) || zoneArea.StartsWith("Hideout", StringComparison.OrdinalIgnoreCase)
        || zoneArea == "Labyrinth_Airlock";

        void FateLook()
    {
        if (fateBusy)
        {
            fateLookQueued = true;
            return;
        }
        if (fateBusy || fateReader is not { Ready: true } reader)
        {
            return;
        }
        var fateFront = FateGame(out var window);
        FateFrontAllowed(ref fateFront);
        if (!fateFront)
        {
            ShowFates(null, default);
            return;
        }
        fateBusy = true;
        keyPictureWanted = false;
        {
            KeyLook(window);
            fateSteps = null;
            fateClicksInLook.Clear();
            fateBusyMouse = (GetAsyncKeyState(0x01) & 0x8000) != 0;
        }

        var wasShown = fateOverlay is { Visible: true };
        if (wasShown)
        {
            fateOverlay!.Hide();
        }
        var lookClock = System.Diagnostics.Stopwatch.StartNew();
        var lootDue = FateLootDue();
        var keyIsCtrl = FateKeyIsCtrl;
        var pictureWanted = keyPictureWanted;
        _ = Task.Run(() =>
        {

            var before = Thread.CurrentThread.Priority;
            Thread.CurrentThread.Priority = ThreadPriority.AboveNormal;
            try
            {
            try
            {
                if (wasShown)
                {
                    Thread.Sleep(80);
                }

                var half = window.Width / 2;
                var left = (window.Width / 2) - half;
                using var picture = new Bitmap(2 * half, window.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                var pointer = Cursor.Position;
                using (CaptureGuard.Hide())
                using (var g = Graphics.FromImage(picture))
                {
                    g.CopyFromScreen(window.Left + left, window.Top, 0, 0, picture.Size);
                }
                fateShotMs = lookClock.ElapsedMilliseconds;
                if (pictureWanted)
                {

                    var copy = (Bitmap)picture.Clone();
                    BeginInvoke(() => KeyLookPicture(copy, window));
                }

                if ((settings.FateFlash || settings.FateShutter) && zoneArea.Length > 0 && !InQuietZone && !zoneArea.Contains("Hideout", StringComparison.OrdinalIgnoreCase))
                {
                    var flash = settings.FateFlash;
                    var click = settings.FateShutter;
                    BeginInvoke(() =>
                    {
                        if (flash) FateFlash.Run(window);
                        if (click) FateFlash.Shutter();
                    });
                }
                reader.TryOtherSizes = true;
                var read = reader.Read(picture, window.Width, left);
                fateReadMs = lookClock.ElapsedMilliseconds;
                FateOverlay.CardScale = reader.LastScale * reader.SizeFix;
                FateOverlay.NewLayout = reader.LastScale > 1;

                FateMapNote(read);
                read = FateWordings(read, picture, new Point(pointer.X - window.Left - left, pointer.Y - window.Top));
                fateWordsMs = lookClock.ElapsedMilliseconds;
                if (read.Count > 0)
                {
                    FateRules.Prepare(read, reader.OpenSlots);
                }
                fatePrepMs = lookClock.ElapsedMilliseconds;

                Dictionary<string, int>? loot = null;
                if (read.Count == 0 && lootDue)
                {
                    loot = FateLoot.Read(picture);
                    if (loot.Count > 0)
                    {
                        LootThumb(picture);
                    }
                }

                return (read, reader.OpenSlots, reader.FreeSlots, loot);
            }
            catch (Exception e) when (e is System.ComponentModel.Win32Exception or ArgumentException or InvalidOperationException or System.Runtime.InteropServices.COMException)
            {
                return (new List<FateCard>(), -1, -1, (Dictionary<string, int>?)null);
            }
            }
            finally
            {
                Thread.CurrentThread.Priority = before;
            }
        }).ContinueWith(t =>
        {
            fateBusy = false;
            if (IsDisposed)
            {
                return;
            }
            if (fateLookQueued)
            {
                fateLookQueued = false;
                BeginInvoke(FateLook);
            }
            var (cards, open, free, loot) = t.IsCompletedSuccessfully ? t.Result : ([], -1, -1, null);
            fateOpen = open;
            fateFree = free;
            {

                var tapKept = DateTime.UtcNow <= fateShownUntil;

                fateSeen = cards;
                fateShownUntil = DateTime.UtcNow.AddSeconds(ShownFor);

                if (cards.Count > 0)
                {
                    fateEmptyPresses = 0;
                }
                if (cards.Count == 0 && loot is not null)
                {

                    if (fateKeyDown)
                    {
                        fateLootPending = loot;
                        fateLootPendingWindow = window;
                    }
                    else if (!fateKeyCombo)
                    {
                        FateLootPress(loot, window);
                    }
                    else
                    {
                        log.Write("Fate loot: not noted, the key was part of a shortcut");
                    }
                    return;
                }

                if (cards.Count == 0 && loot is null)
                {
                    fateEmptyPresses = DateTime.UtcNow - fateEmptyAt < TimeSpan.FromMinutes(3) ? fateEmptyPresses + 1 : 1;
                    fateEmptyAt = DateTime.UtcNow;
                }

                if (cards.Count == 0 && !keyIsCtrl && !wasShown && fateEmptyPresses >= 3 && !zoneArea.Contains("Labyrinth", StringComparison.Ordinal))
                {

                    ReportProblem("fate-nocards", "A Fate Cards key press found no Fate cards", new { window = $"{window.Width}x{window.Height}", key = settings.FateKey, area = zoneArea });
                }
                if (cards.Count == 0 && wasShown)
                {

                    ShowFates(null, default);
                    return;
                }
                if (cards.Count == 0 && FateKeyIsCtrl)
                {
                    ShowFates(null, default);
                    return;
                }
                if (cards.Count == 0)
                {

                    log.Write($"Fate card key pressed: no Fate cards seen on the screen (game window {window.Width} x {window.Height}, screen scale {DeviceDpi * 100 / 96}%)");
                    fateShownUntil = DateTime.UtcNow.AddSeconds(4);
                    fateOverlay ??= new FateOverlay();
                    fateOverlay.Say(window, I18n.T("ov.fate.nocards"));
                    return;
                }

                var bossLook = cards.Any(c => c.Row is "bosshand" or "slot");
                if (FateKeyIsCtrl && ((!fateKeyDown && !tapKept) || (!bossLook && (GetAsyncKeyState(0x01) & 0x8000) != 0)))
                {
                    ShowFates(null, default);
                    log.Write("Fate look: dropped, the key was let go (or the button pressed) before it finished");
                    return;
                }
                FatePickCounted();
                ShowFates(cards, window);
                log.Write($"Fate look: {cards.Count} cards framed in {lookClock.ElapsedMilliseconds} ms (screenshot {fateShotMs}, read {fateReadMs} [{reader.Times}], wordings {fateWordsMs}, prepare {fatePrepMs}, plan {fatePlanMs})");
                return;
            }
        }, TaskScheduler.FromCurrentSynchronizationContext());
    }

    void ShowFates(List<FateCard>? cards, Rectangle window)
    {
        var clicksInLook = fateClicksInLook.ToList();
        fateClicksInLook.Clear();
        FateRules.LookScale = window.Height / 1440.0;
        FateRules.AskSamples = false;
        FateRules.LookMid = window.Width / 2;
        var wasPriority = Thread.CurrentThread.Priority;
        Thread.CurrentThread.Priority = ThreadPriority.AboveNormal;
        (List<FateMark> marks, string said, bool offer) planned;
        try
        {
            var planClock = System.Diagnostics.Stopwatch.StartNew();
            planned = FateRules.Marks(cards ?? [], fateOpen, fateFree);
            fatePlanMs = planClock.ElapsedMilliseconds;
        }
        finally
        {
            Thread.CurrentThread.Priority = wasPriority;
        }
        var (marks, said, offer) = planned;
        if (marks.Any(m => m.Step > 0))
        {

            var keep = DateTime.UtcNow.AddSeconds((DateTime.UtcNow - fateVirtualUntil).TotalSeconds < 10 ? 4 : 8);
            if (keep > fateShownUntil)
            {
                fateShownUntil = keep;
            }
        }
        if (FateRules.Slots > settings.FateSlots)
        {
            settings.FateSlots = FateRules.Slots;
            settings.Save(settingsFile);
        }
        if (marks.Count == 0)
        {
            fateSteps = null;
            fateOverlay?.Hide();
            if (fateLast != "key taken")
            {
                fateLast = "";
            }
            return;
        }
        if (said != fateLast || fateKeyDown)
        {
            fateLast = said;
            log.Write((offer ? "Fates offered: " : "Fates held at the boss cauldron: ") + said);
            if (!offer)
            {
                FateLootBoss(cards ?? []);
                fateBossSeen = DateTime.UtcNow;
                FateRunBoss(cards ?? []);
            }
        }
        if (!settings.FateUsed)
        {
            settings.FateUsed = true;
            settings.Save(settingsFile);
        }
        fateOverlay ??= new FateOverlay();
        fateOverlay.Show(window, marks);
        fateSteps = marks.Any(m => m.Step > 0) ? [.. marks] : null;
        fateStepsWindow = window;
        fateTaken.Clear();
        fateSlotsHeld = [.. (cards ?? []).Where(c => c.Row == "slot").Select(c => c.X)];
        if (fateSteps is not null && clicksInLook.Count > 0)
        {
            foreach (var p in clicksInLook)
            {
                FateStepClick(p);
            }
        }
        fateMouseDown = (GetAsyncKeyState(0x01) & 0x8000) != 0;
    }

    List<FateMark>? fateSteps;
    readonly List<Point> fateClicksInLook = [];
    bool fateBusyMouse;
    Rectangle fateStepsWindow;
    readonly List<FateMark> fateTaken = [];
    List<int> fateSlotsHeld = [];

        void FateStepClick(Point at)
    {
        if (fateSteps is not { } steps)
        {
            return;
        }
        var w = fateStepsWindow;
        var k = w.Height / 1440.0 * FateOverlay.CardScale;
        int x = at.X - w.Left, y = at.Y - w.Top;

        bool OnConfirm(FateMark m) => m.Lead == "Confirm" && Math.Abs(x - m.X) < 130 * k && Math.Abs(y - m.Y) < 45 * k;
        bool OnCard(FateMark m) => m.Lead != "Confirm" && m.Step > 0 && Math.Abs(x - m.X) < 135 * k && y > m.Y - (180 * k) && y < m.Y + (240 * k);

        bool OnButton(FateMark m) => m.Lead == "Confirm" && Math.Abs(x - m.X) < 105 * k && Math.Abs(y - m.Y) < 25 * k;
        var button = steps.FirstOrDefault(OnButton);
        var card = steps.FirstOrDefault(OnCard);
        var hit = button is not null && (card is null || y < button.Y + (12 * k)) ? button
            : steps.Any(m => m.Lead != "Confirm" && m.Step > 0)
            ? card ?? steps.FirstOrDefault(OnConfirm)
            : steps.FirstOrDefault(OnConfirm);

        if (hit is null && fateTaken.Count > 0 && false && OnSlotRow())
        {

            var back = fateTaken[^1];
            fateTaken.RemoveAt(fateTaken.Count - 1);
            steps.Add(back);
            log.Write($"Fate order: card {back.Step} taken back");
            fateShownUntil = DateTime.UtcNow.AddSeconds(8);
            fateOverlay?.Show(w, [.. steps]);
            return;
        }

        bool OnSlotRow()
        {
            var h = w.Height / 1440.0;
            var mid = w.Width / 2.0;
            if (y < 160 * h || y > 680 * h || Math.Abs(x - mid) > (492 + 160) * h)
            {
                return false;
            }
            return !fateSlotsHeld.Any(sx => Math.Abs(x - sx) < 150 * h);
        }
        if (hit is null)
        {

            if (!steps.Any(m => m.Step > 0 && m.Lead != "Confirm"))
            {
                fateSteps = null;
                fateShownUntil = DateTime.UtcNow;
                fateOverlay?.Hide();
            }
            return;
        }
        if (hit.Lead == "Confirm")
        {
            log.Write("Fate order: Confirm clicked");
            fateSteps = null;
            fateShownUntil = DateTime.UtcNow;
            fateOverlay?.Hide();
            return;
        }
        steps.Remove(hit);
        fateTaken.Add(hit);
        log.Write($"Fate order: card {hit.Step} clicked");

        fateShownUntil = DateTime.UtcNow.AddSeconds(steps.Any(m => m.Step > 0 && m.Lead != "Confirm") ? 8 : 4);

        fateOverlay?.Show(w, [.. steps]);
    }
}
