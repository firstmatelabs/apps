// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace LabMate;

sealed partial class MainForm : Form
{
    const string PageHost = "labmate.app";
    const string Waiting = "app.idle.waiting";
    static readonly string Version = typeof(MainForm).Assembly.GetName().Version?.ToString(3) ?? "0";
        static readonly string SentVersion = typeof(MainForm).Assembly.GetName().Name == "FirstMateBeta" ? Version + "+fm" : Version;
    static readonly string WindowTitle = Title();

    static partial void Brand(ref string name);
    partial void Started();
    bool readyMarked;

    partial void SpotsInit();
    partial void StartupDone();
    bool PageCacheKept() { var kept = false; PageCacheCheck(ref kept); return kept; }
    partial void PageCacheCheck(ref bool kept);
    void PageCacheDone() => PageCacheMark();
    partial void PageCacheMark();
    partial void LabChecked(int tier, bool fits);
    static partial void OverlayOutsideLab(ref bool allowed);

    static bool LabOverlayOnly()
    {
        var allowed = false;
        OverlayOutsideLab(ref allowed);
        return !allowed;
    }
    partial void PageReady(CoreWebView2 core);
    partial void LocalRoomsThere(ref bool there);
    partial void LocalRoom(ref Task<string?>? answer, string date, string area, uint seed, int level, uint tile);
    partial void ExtraLine(string line, ref bool handled);
    partial void ExtraChecks(List<SetupCheck> list);
        partial void SideMade(OverlayForm form, OverlayPlace place, bool fresh);
    partial void ExtraTail(string[] lastLines);
    partial void ExtraMessage(string type, JsonElement message, ref bool handled);
    partial void SayHeld(ref bool held);

    static string Title() => AppName() + " " + Version;

        static string AppName()
    {
        var name = "Lab Mate";
        Brand(ref name);
        return name;
    }

    bool RoomsThere()
    {
        var there = false;
        LocalRoomsThere(ref there);
        return there;
    }
    static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    readonly string root;
    readonly string settingsFile;
    readonly AppLog log;
    readonly AppSettings settings;
    readonly Feed feed;
    readonly GameSetup setup = new();
    readonly WebView2 web = new() { Dock = DockStyle.Fill, DefaultBackgroundColor = Color.FromArgb(0x0E, 0x11, 0x16) };
    readonly System.Windows.Forms.Timer tick = new() { Interval = 100 };
    readonly System.Windows.Forms.Timer slow = new() { Interval = 3000 };
    readonly System.Windows.Forms.Timer fetch = new() { Interval = 10 * 60 * 1000 };
    bool pageReady;

    FileStream? logFile;
    readonly StringBuilder carry = new();
    string LogPath => GameFinder.LogFile(settings.GameFolder);

    string? labDate;
    (string Area, uint Seed)? pending;
    int pendingLevel, entryLevel;
    uint entryTile;
    (string Area, uint Seed)? lastEntry;
    readonly HashSet<uint> shrinesUsed = [];
    int tier, node = -1, previous = -1;
    readonly HashSet<int> visited = [];

    int headTier = -1, headFrom = -1, headTo = -1;

    static int IntOf(JsonElement msg, string name) =>
        msg.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out var n) ? n : -1;
    string? roomJson;
    string idle = I18n.En(Waiting);
    string idleKey = Waiting;
    (string Name, object? Value)[] idleVars = [];

        void SetIdle(string key, params (string Name, object? Value)[] vars)
    {
        idleKey = key;
        idleVars = vars;
        idle = I18n.En(key, vars);
    }

    string IdlePage => I18n.T(idleKey, idleVars);
    bool busy, catchingUp;
    readonly Queue<string> lines = new();

    string? dayDate, dayJson, daySource;
    readonly Dictionary<int, string> doorsJson = [];
    readonly Dictionary<int, string> guideJson = [];
    readonly Dictionary<int, List<(int I, string Area, int[] Links)>> dayNodes = [];
    readonly HashSet<(int Tier, int Node)> shrineRooms = [];
    string? notice;
    bool waitingForDay;
    bool discordLater;
    int fits, misses;
    bool tradeJustDefaulted;

    public MainForm(string root, AppLog log, string feedHome)
    {
        Program.Mark("ctor");
        this.root = root;
        this.log = log;
        settingsFile = Path.Combine(root, "settings.json");
        var freshInstall = !File.Exists(settingsFile);
        settings = AppSettings.Load(settingsFile);
        I18n.SetLanguage(I18n.Resolve(settings.Language, settings.GameLanguage));
        if (!settings.FateShutterOff102)
        {
            settings.FateShutter = false;
            settings.FateShutterDefaulted = true;
            settings.FateShutterOff102 = true;
            settings.Save(settingsFile);
        }
        if (!settings.FateTradeDefaulted)
        {
            tradeJustDefaulted = settings.FateTrade == false;
            settings.FateTrade = true;
            settings.FateTradeDefaulted = true;
            settings.Save(settingsFile);
        }

        var justMade = File.Exists(settingsFile) && (DateTime.UtcNow - File.GetCreationTimeUtc(settingsFile)).TotalMinutes < 15 && settings.LabRuns == 0;
        if ((freshInstall || justMade) && !settings.StartCounted && settings.FirstMarkKind is null)
        {
            settings.FirstMarkKind = "new";
            settings.Save(settingsFile);
        }

        if (!settings.WelcomeCurrent)
        {
            var oldWelcome = settings.Welcomed && settings.SeenWhatsNew is { } seenAt && seenAt.StartsWith("0.8.", StringComparison.Ordinal);
            var newCopy = File.Exists(settingsFile) && (DateTime.UtcNow - File.GetCreationTimeUtc(settingsFile)).TotalHours < 24 && settings.LabRuns == 0;
            if (oldWelcome && newCopy)
            {
                settings.Welcomed = false;
                log.Write("Showing today's welcome once more: the first one came from the installer's older build");
            }
            settings.WelcomeCurrent = true;
            settings.Save(settingsFile);
        }
        if (!GameFinder.Holds(settings.GameFolder) && GameFinder.Find() is { } found)
        {
            settings.GameFolder = found;
            settings.Save(settingsFile);
        }
        feed = new Feed(feedHome, Path.Combine(root, "daily"), Version, log.Write);
        feed.BeforeUpdateExit = () => { if (InvokeRequired) { Invoke(DisposeTray); } else { DisposeTray(); } };
        if (!settings.StartCounted)
        {
            feed.FirstMark = settings.FirstMarkKind ?? "seen";
            feed.FirstMarkSent = () => BeginInvoke(() => { settings.StartCounted = true; settings.Save(settingsFile); });
        }

#if !FIRSTMATE_BETA
        if (Program.Official)
        {
        var freshCopy = (freshInstall || justMade || settings.FirstMarkKind == "new") && File.Exists(settingsFile) &&
            (DateTime.UtcNow - File.GetCreationTimeUtc(settingsFile)).TotalHours < 24 && settings.LabRuns == 0;
        var alreadySent = settings.SentDownloadIds.ToList();
        var askWhy = freshCopy && !settings.DownloadReported;
        _ = Task.Run(async () =>
        {
            var (downloadIds, why) = DownloadIds.Look(alreadySent, log.Write);

            for (var waited = 0; !IsHandleCreated && !IsDisposed && waited < 600; waited++)
            {
                await Task.Delay(100);
            }
            if (downloadIds.Count == 0)
            {
                if (why == "sent")
                {
                    OnUi(() => { settings.DownloadReported = true; settings.Save(settingsFile); });
                }

                else if (askWhy && why is not null)
                {
                    feed.DownloadFresh = true;
                    feed.DownloadWhySent = () => OnUi(() => { settings.DownloadReported = true; settings.Save(settingsFile); });
                    feed.DownloadWhy = why;
                    await feed.SendDownloadNow();
                }
                return;
            }
            feed.DownloadFresh = freshCopy;
            feed.DownloadIdsSent = sent => OnUi(() =>
            {
                settings.SentDownloadIds.AddRange(sent.Where(id => !settings.SentDownloadIds.Contains(id)));
                if (settings.SentDownloadIds.Count > 20)
                {
                    settings.SentDownloadIds.RemoveRange(0, settings.SentDownloadIds.Count - 20);
                }
                settings.DownloadReported = true;
                settings.Save(settingsFile);
            });
            feed.DownloadIdsToSend = downloadIds;
            await feed.SendDownloadNow();
        });
        }
#endif
        setup.Refresh();
        Text = WindowTitle;
        using (var icon = typeof(MainForm).Assembly.GetManifestResourceStream("labmate.ico"))
        {
            if (icon is not null)
            {
                Icon = new Icon(icon);
            }
        }
        BackColor = Color.FromArgb(0x0E, 0x11, 0x16);
        MinimumSize = new Size(WindowPlacement.MinWidth, WindowPlacement.MinHeight);
        StartPosition = FormStartPosition.Manual;
        Size = new Size(1180, 940);
        if (WindowPlacement.Restore(settings.Window, Screen.AllScreens.Select(s => s.WorkingArea)) is { } bounds)
        {
            Bounds = bounds;
            if (settings.Window!.Maximized)
            {
                WindowState = FormWindowState.Maximized;
            }
        }
        else
        {
            var area = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1920, 1080);

            Size = new Size(Math.Max(Width, Math.Min(1720, (int)(area.Width * 0.8))), Math.Max(Height, (int)(area.Height * 0.9)));
            Location = new Point(area.X + Math.Max(0, (area.Width - Width) / 2), area.Y + Math.Max(0, (area.Height - Height) / 2));
        }
        Program.Mark("window");
        Controls.Add(web);
        tick.Tick += (_, _) => ReadLog();
        slow.Tick += (_, _) =>
        {
            if (loading && (DateTime.UtcNow - loadingSince).TotalSeconds > 25)
            {
                EndLoading();
            }
            FollowRunningGame();
            setup.Refresh();
            PushState();

            if ((labDate is null || !zoneArea.StartsWith("Labyrinth", StringComparison.Ordinal)) && dayDate is not null && dayDate != Today() && (DateTime.UtcNow - lastDayAsk).TotalSeconds > 20)
            {
                lastDayAsk = DateTime.UtcNow;
                _ = Fetch();
            }
        };
        fetch.Tick += (_, _) => _ = Fetch();
        StartVoicePack(feedHome);
        StartFates();
        OverlayForm.HideFromPictures = settings.HideFromRecordings;
        Program.Mark("services");
        Started();
        Program.Mark("started");
        SpotsInit();
        Current = this;
        StartTray();
        SendSavedCrash();
        StartRequests();
    }

    [DllImport("dwmapi.dll")]
    static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);

        var dark = 1;
        _ = DwmSetWindowAttribute(Handle, 20, ref dark, sizeof(int));
        var caption = 0x0016110E;
        _ = DwmSetWindowAttribute(Handle, 35, ref caption, sizeof(int));
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        log.Write($"{WindowTitle} started");
        Program.Mark("load");
        everShown = true;
        StartPage();
        await Task.CompletedTask;
    }

    async Task InitPageAsync()
    {
        var env = await CoreWebView2Environment.CreateAsync(null, Path.Combine(root, "WebView2"));
        Program.Mark("env");
        await web.EnsureCoreWebView2Async(env);
        Program.Mark("webview");
        var core = web.CoreWebView2;
        var s = core.Settings;
        s.AreDevToolsEnabled = false;
        s.AreDefaultContextMenusEnabled = false;
        s.IsStatusBarEnabled = false;
        s.IsZoomControlEnabled = false;
        s.IsPasswordAutosaveEnabled = false;
        s.IsGeneralAutofillEnabled = false;
        core.SetVirtualHostNameToFolderMapping(PageHost, Path.Combine(AppContext.BaseDirectory, "wwwroot"), CoreWebView2HostResourceAccessKind.Deny);

        core.AddWebResourceRequestedFilter("*", CoreWebView2WebResourceContext.All);
        core.WebResourceRequested += (_, e) =>
        {
            if (!IsOwnPage(e.Request.Uri))
            {
                e.Response = core.Environment.CreateWebResourceResponse(null, 403, "Blocked", "");
            }
        };
        core.NavigationStarting += (_, e) => e.Cancel = !IsOwnPage(e.Uri);
        core.NewWindowRequested += (_, e) => e.Handled = true;
        core.WebMessageReceived += (_, e) => OnPageMessage(e.WebMessageAsJson);
        PageReady(core);
        await SetPageLanguage(core);
        core.DocumentTitleChanged += (_, _) => Text = WindowTitle;

        if (!PageCacheKept())
        {
            try
            {
                await core.Profile.ClearBrowsingDataAsync(CoreWebView2BrowsingDataKinds.DiskCache);
                PageCacheDone();
            }
            catch (Exception e) when (e is InvalidOperationException or System.Runtime.InteropServices.COMException)
            {
                log.Write("Page cache could not be cleared: " + e.Message);
            }
        }
        Program.Mark("navigate");
        core.Navigate($"https://{PageHost}/index.html");
    }

    DateTime? updateWaitingSince;

        partial void RestartHeld(ref bool held);

        bool UpdateMayGoIn()
    {
        var held = false;
        RestartHeld(ref held);
        if (labDate is not null || catchingUp || held)
        {
            return false;
        }
        if (!TrayOn() || asleep)
        {
            return true;
        }
        updateWaitingSince ??= DateTime.UtcNow;
        return (DateTime.UtcNow - updateWaitingSince.Value).TotalHours >= 3;
    }

    static bool IsOwnPage(string uri) =>
        Uri.TryCreate(uri, UriKind.Absolute, out var u) && u.Scheme == Uri.UriSchemeHttps &&
        string.Equals(u.Host, PageHost, StringComparison.OrdinalIgnoreCase);

    void Post(object message)
    {
        if (pageReady && web.CoreWebView2 is { } core)
        {
            core.PostWebMessageAsJson(PathScrub.ToPage(JsonSerializer.Serialize(message, Json)));
        }
    }

    void PostRaw(string type, string json)
    {
        if (pageReady && web.CoreWebView2 is { } core)
        {
            core.PostWebMessageAsJson(PathScrub.ToPage($"{{\"type\":\"{type}\",\"data\":{json}}}"));
        }
    }

    void OnPageMessage(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var msg = doc.RootElement;
        var extra = false;

        if (msg.ValueKind != JsonValueKind.Object || !msg.TryGetProperty("type", out var fateKind) || fateKind.ValueKind != JsonValueKind.String)
        {
            return;
        }
        if (!readyMarked && fateKind.GetString() == "ready")
        {
            readyMarked = true;
            Program.Mark("ready");
            StartupDone();
        }
        if (FateMessage(fateKind.GetString() ?? "", msg))
        {
            return;
        }
        if (VoiceMessage(fateKind.GetString() ?? "", msg))
        {
            return;
        }
        if (FeedbackMessage(fateKind.GetString() ?? "", msg))
        {
            return;
        }
        if (HelpMessage(fateKind.GetString() ?? "", msg))
        {
            return;
        }
        var hush = false;
        SayHeld(ref hush);
        if (hush && fateKind.GetString() == "say")
        {
            return;
        }
        if (fateKind.GetString() == "say" && NaturalSay(msg.TryGetProperty("text", out var spoken) ? spoken.GetString() : null))
        {
            return;
        }
        ExtraMessage(msg.TryGetProperty("type", out var kind) ? kind.GetString() ?? "" : "", msg, ref extra);
        if (extra)
        {
            return;
        }
        switch (msg.TryGetProperty("type", out var t) ? t.GetString() : null)
        {
            case "fateruns":
                PostFateRuns();
                break;
            case "fateruns-delete":
                DeleteFateRun(msg.TryGetProperty("id", out var runId) ? runId.GetString() : null);
                break;
            case "ready":
                pageReady = true;
                if (!requestsChecked)
                {
                    requestsChecked = true;
                    _ = CheckRequests(false);
                }
                PushState();
                PostFateRuns();
                fetch.Start();
                if (!asleep)
                {
                    OpenLog();
                    tick.Start();
                    slow.Start();
                }
                _ = Fetch();
                break;
            case "overlay":
                ShowOverlay(msg.TryGetProperty("png", out var png) && png.ValueKind == JsonValueKind.String ? png.GetString() : null,
                    msg.TryGetProperty("scale", out var drawn) && drawn.ValueKind == JsonValueKind.Number ? drawn.GetDouble() : 1);
                break;
            case "say":
                Say(msg.TryGetProperty("text", out var words) ? words.GetString() : null);
                break;
            case "rewelcome":
                settings.Welcomed = false;
                settings.OverlayTaught = false;
#if !FIRSTMATE_BETA
                if (sideOverlay is not null)
                {
                    sideOverlay.Teach = true;
                }
#endif
                settings.Save(settingsFile);
                PushState();
                break;
            case "helpasked":

                if (msg.TryGetProperty("open", out var openHelp) && openHelp.ValueKind == JsonValueKind.True)
                {
                    try
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("https://labmate.gg/help/") { UseShellExecute = true });
                    }
                    catch (Exception e) when (e is System.ComponentModel.Win32Exception or InvalidOperationException)
                    {
                        log.Write("Could not open the help page: " + e.Message);
                    }
                }
                settings.HelpAsked = true;
                settings.Save(settingsFile);
                PushState();
                break;
            case "discordlater":
                discordLater = true;
                PushState();
                break;
            case "discordasked":
                settings.DiscordAsked = true;
                settings.DiscordJoined = true;
                settings.Save(settingsFile);
                PushState();
                break;
            case "fateteachseen":
                settings.FateTeachSeen = true;
                settings.Save(settingsFile);
                PushState();
                break;
            case "updatenow":

                if (labDate is not null || catchingUp)
                {
                    Post(new { type = "updatelater" });
                }
                else if (!feed.ApplyNow([]))
                {
                    Post(new { type = "updatelater", failed = true });
                }
                break;
            case "whatsnewseen":
                settings.SeenWhatsNew = Version;
                settings.Save(settingsFile);
                PushState();
                break;
            case "firstmatebanner":
                if (msg.TryGetProperty("open", out var bannerOpen) && bannerOpen.ValueKind == JsonValueKind.True)
                {
                    try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("https://firstmate.gg/?utm_source=labmate&utm_medium=app&utm_campaign=today") { UseShellExecute = true }); }
                    catch (Exception e) when (e is System.ComponentModel.Win32Exception or InvalidOperationException) { log.Write("Could not open First Mate's page: " + e.Message); }
                    break;
                }
                settings.FirstMateBannerClosed = true;
                settings.Save(settingsFile);
                PushState();
                break;
            case "firstmatecard":
                settings.SeenFirstMateCard = true;
                settings.Save(settingsFile);
                if (msg.TryGetProperty("open", out var fmOpen) && fmOpen.ValueKind == JsonValueKind.True && FirstMateLink() is { } fmLink)
                {
                    try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(fmLink) { UseShellExecute = true }); }
                    catch (Exception e) when (e is System.ComponentModel.Win32Exception or InvalidOperationException) { log.Write("Could not open First Mate's page: " + e.Message); }
                }
                PushState();
                break;
            case "welcomed":
                settings.Welcomed = true;
                settings.SeenWhatsNew = Version;
                settings.Save(settingsFile);
                PushState();
                break;
            case "moveoverlays":
                sideOverlay?.AllowMove(TimeSpan.FromSeconds(30));
                log.Write("Move overlay: on for 30 seconds without Alt");
                break;
            case "resetoverlays":
                settings.OverlayPlaces.Clear();
                sideOverlay?.Dispose();
                sideOverlay = null;
                settings.Save(settingsFile);
                Post(new { type = "redraw" });
                break;
            case "choosefolder":
                ChooseGameFolder();
                break;
            case "savemap":
                SaveMap(msg.GetProperty("png").GetString() ?? "", msg.GetProperty("name").GetString() ?? "lab");
                break;
            case "heading":
                headTier = IntOf(msg, "tier");
                headFrom = IntOf(msg, "from");
                headTo = IntOf(msg, "to");
                break;
            case "report":
                CopyReport();
                break;
            case "checknow":
                _ = CheckNow();
                break;
            case "language":
                settings.Language = msg.TryGetProperty("value", out var language) && language.GetString() is { Length: > 0 } code ? code : "auto";
                settings.Save(settingsFile);
                ApplyLanguage();
                break;
            case "setting":
                var name = msg.GetProperty("name").GetString();
                var on = msg.GetProperty("value").GetBoolean();
                switch (name)
                {
                    case "shrineRoute": settings.ShrineRoute = on; break;
                    case "hiddenDoors": settings.HiddenDoors = on; break;
                    case "labTimer": settings.LabTimer = on; break;
                    case "fontSkip": settings.FontSkip = on; break;
                    case "fateFlash": settings.FateFlash = on; break;
                    case "fateGold": settings.FateGold = on; FateRules.GoldGoal = on; fateLast = ""; break;
                    case "fateShutter": settings.FateShutter = on; break;
                    case "lootReminders": settings.LootReminders = on; if (!on) { lootHint?.Hide(); } break;
                    case "startWithWindows": SetTrayStart(on); break;
                    case "labExtras": settings.LabExtras = on; break;
                    case string extraKind when extraKind.StartsWith("extra:", StringComparison.Ordinal):
                        settings.LabExtrasOff.Remove(extraKind[6..]);
                        if (!on)
                        {
                            settings.LabExtrasOff.Add(extraKind[6..]);
                        }
                        break;
                    case "exactRooms":
                        settings.ExactRooms = on;
                        if (on)
                        {
                            _ = AskExactRoom();
                        }
                        break;
                    case "roomNumbers": settings.RoomNumbers = on; break;
                    case "hideFromRecordings":

                        settings.HideFromRecordings = on;
                        OverlayForm.HideFromPictures = on;
                        FateOverlay.HideFromPictures = on;
                        sideOverlay?.Dispose();
                        sideOverlay = null;
                        fateOverlay?.Dispose();
                        fateOverlay = null;
                        Post(new { type = "redraw" });
                        break;
                    case "planner": settings.Planner = on; break;
                    case "overlay":
                        settings.Overlay = on;
                        if (!on)
                        {
                            ShowOverlay(null);
                        }
                        break;
                    case "overlayGuide": settings.OverlayGuide = on; break;
                    case "overlayLeft": settings.OverlayLeft = on; break;
                    case "voice":
                        settings.Voice = on;
                        VoiceWanted();
                        break;
                    case "fates": settings.Fates = on; break;
                    case "fateSsfCurrency":
                        settings.FateSsfCurrency = on;
                        FateRules.SsfCurrency = on;
                        fateLast = "";
                        if (fateReader is { Ready: true } fc)
                        {
                            Post(new { type = "fateworth", list = FateRules.WorthList(fc.Rewards) });
                        }
                        break;
                    case "fateTrade":
                        settings.FateTrade = on;
                        FateRules.Trade = on;
                        ApplySavedProfile();
                        fateLast = "";
                        if (fateReader is { Ready: true } fr)
                        {
                            Post(new { type = "fateworth", list = FateRules.WorthList(fr.Rewards) });
                        }
                        break;
                }
                settings.Save(settingsFile);
                PushState();
                break;
        }
    }

    void PushState()
    {
        var checks = Checks();
        PushState(checks);
    }

    void PushState(List<SetupCheck> checks) => Post(new
    {
        type = "state", version = Version,
        game = System.Diagnostics.Process.GetProcesses().Any(p => p.ProcessName.StartsWith("PathOfExile", StringComparison.OrdinalIgnoreCase)),
        log = File.Exists(LogPath),
        exactRooms = settings.ExactRooms, exactThere = RoomsThere(),
        startWithWindows = settings.StartWithWindows, tray = TrayOn(),
        shrineRoute = settings.ShrineRoute, roomNumbers = settings.RoomNumbers, hideFromRecordings = settings.HideFromRecordings, hiddenDoors = settings.HiddenDoors, lootReminders = settings.LootReminders, fateFlash = settings.FateFlash, fateShutter = settings.FateShutter, mapBeta = MapBetaOpen(), firstMateCard = FirstMateCard(), firstMateBanner = FirstMateBanner(), missedLootMaps = settings.MissedLootMaps, labExtras = settings.LabExtras, labExtrasOff = settings.LabExtrasOff, planner = settings.Planner,
        overlay = settings.Overlay, overlayGuide = settings.OverlayGuide, overlayLeft = settings.OverlayLeft, voice = settings.Voice,
        fates = settings.Fates, fateKey = settings.FateKey, fateTrade = settings.FateTrade, fateSsfCurrency = settings.FateSsfCurrency, fateGold = settings.FateGold, fateProfile = settings.FateProfile,
        voiceReady = VoiceThere, voiceNote = VoiceNotePage,
        gameFolder = settings.GameFolder, gameFound = GameFinder.Holds(settings.GameFolder),
        files = new { settings = settingsFile, log = log.File, client = LogPath },
        idle = IdlePage, labDate, notice = notice is null ? null : I18n.T(NoticeKey),
        online = feed.Online, feed = feed.StatusPage, waiting = feed.Waiting,
        confirmed = fits > 0 && misses == 0,
        welcomed = settings.Welcomed, askDiscord = settings.Welcomed && !settings.DiscordJoined && !discordLater,
        askHelp = settings.Welcomed && (settings.DiscordJoined || discordLater) && !settings.HelpAsked && settings.LabRuns >= 5,
        whatsNew = settings.Welcomed && settings.SeenWhatsNew != Version, seenWhatsNew = settings.SeenWhatsNew ?? "",
        fateTeach = settings.Welcomed && settings.Fates && settings.FateZoneSeen && !settings.FateTeachSeen && !settings.FateUsed, checks, setupNotice = checks.FirstOrDefault(c => c.State == "fail") is { } failed ? failed.PageText ?? failed.Text : null,
        altHighlight = setup.HighlightIsAlt,
        labTimer = settings.LabTimer, fontSkip = settings.FontSkip, runClock = RunClock(),
        language = settings.Language, lang = I18n.Lang, gameLanguage = settings.GameLanguage,
    });

    string? pageLanguageScript;

        async Task SetPageLanguage(CoreWebView2 core)
    {
        try
        {
            if (pageLanguageScript is not null)
            {
                core.RemoveScriptToExecuteOnDocumentCreated(pageLanguageScript);
            }
            pageLanguageScript = await core.AddScriptToExecuteOnDocumentCreatedAsync($"window.LM_LANG = \"{I18n.Lang}\";");
        }
        catch (Exception e) when (e is InvalidOperationException or System.Runtime.InteropServices.COMException)
        {
            log.Write("Page language could not be set: " + e.Message);
        }
    }

        void ApplyLanguage()
    {
        var was = I18n.Lang;
        I18n.SetLanguage(I18n.Resolve(settings.Language, settings.GameLanguage));
        if (I18n.Lang == was)
        {
            PushState();
            return;
        }
        TrayLanguage();
        log.Write("Language: " + I18n.Lang + " (setting " + settings.Language + ", game " + (settings.GameLanguage ?? "not seen") + ")");
        if (web.CoreWebView2 is { } core)
        {
            _ = SetPageLanguage(core);
        }

        fateOverlay?.Hide();
        lootHint?.Hide();
        fateButton?.Invalidate();
        sideOverlay?.Invalidate();
        PushState();
        Post(new { type = "redraw" });
    }

        List<SetupCheck> Checks()
    {
        var list = new List<SetupCheck>
        {
            GameFinder.Holds(settings.GameFolder)
                ? SetupCheck.Of("game", "app.check.game.name", "ok", "app.check.found")
                : SetupCheck.Of("game", "app.check.game.name", "fail", "app.check.game.missing"),
            File.Exists(LogPath)
                ? SetupCheck.Of("log", "app.check.log.name", "ok", "app.check.found")
                : SetupCheck.Of("log", "app.check.log.name", "fail", "app.check.log.missing"),
            dayJson is not null
                ? SetupCheck.Of("lab", "app.check.lab.name", "ok", "app.check.lab.ready")
                : SetupCheck.Of("lab", "app.check.lab.name", feed.Online ? "warn" : "fail", feed.Online ? "app.check.lab.waiting" : "app.check.lab.offline"),
        };
        if (feed.ClockOff is { } off)
        {
            list.Add(Math.Abs(off.TotalMinutes) > 5
                ? SetupCheck.Of("clock", "app.check.clock.name", "warn", off.TotalMinutes > 0 ? "app.check.clock.fast" : "app.check.clock.slow", ("n", Math.Abs(off.TotalMinutes).ToString("0", CultureInfo.InvariantCulture)))
                : SetupCheck.Of("clock", "app.check.clock.name", "ok", "app.check.clock.right"));
        }

        try
        {
            if (File.Exists(LogPath) && (DateTime.Now - File.GetLastWriteTime(LogPath)).TotalMinutes > 10
                && GameFinder.FromRunningGame() is not null)
            {
                list.Add(SetupCheck.Of("stale", "app.check.log.name", "warn", "app.check.log.stale", ("path", LogPath)));
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
        }

        if (GameFinder.GameElevatedOverUs())
        {
            list.Add(SetupCheck.Of("admin", "app.check.admin.name", "fail", "app.check.admin.text"));
        }
        list.AddRange(setup.Checks());
        list.Add(FateCheck());
        ExtraChecks(list);
        return list;
    }

    OverlayForm? sideOverlay;
    bool loading;
        bool Covered { get; set; }
    DateTime loadingSince;

        void StartLoading()
    {
        loading = true;
        loadingSince = DateTime.UtcNow;
        sideOverlay?.SetPicture(null, settings.OverlayLeft, false);
    }

        void EndLoading()
    {
        if (!loading)
        {
            return;
        }
        loading = false;
        Post(new { type = "redraw" });
    }

        void ShowOverlay(string? dataUrl, double scale = 1)
    {
        byte[]? png = null;

        var outsideLab = LabOverlayOnly() && labDate is null;

        var wanted = !loading && !Covered && settings.Overlay && !outsideLab && !inLastRoom;
        if (wanted && dataUrl is not null && dataUrl.IndexOf(',', StringComparison.Ordinal) is var cut and > 0)
        {
            try
            {
                png = Convert.FromBase64String(dataUrl[(cut + 1)..]);
            }
            catch (FormatException)
            {
            }
        }
        if (png is null && sideOverlay is null)
        {
            return;
        }
        if (sideOverlay is null)
        {
            var fresh = !settings.OverlayPlaces.TryGetValue("side", out var found);
            var place = found ?? new OverlayPlace();
            if (fresh)
            {
                settings.OverlayPlaces["side"] = place;
            }
            OverlayForm? made = null;
            made = new OverlayForm(place, () =>
            {
                settings.OverlayTaught |= made is { Teach: false };
                settings.Save(settingsFile);
            });

#if FIRSTMATE_BETA

            made.Teach = false;
#else
            made.Teach = !settings.OverlayTaught && place.Dx == 0 && place.Dy == 0 && Math.Abs(place.Scale - 1) < 0.001;
#endif
            sideOverlay = made;

            sideOverlay.Resized = size => Post(new { type = "overlaysize", side = size });
            SideMade(made, place, fresh);
        }
        sideOverlay.SetPicture(png, settings.OverlayLeft, false, scale);
    }

    object? voice;

        void Say(string? text)
    {
        if (string.IsNullOrWhiteSpace(text) || !settings.Voice)
        {
            return;
        }
        try
        {
            voice ??= Type.GetTypeFromProgID("SAPI.SpVoice") is { } kind ? Activator.CreateInstance(kind) : null;
            if (voice is null)
            {
                return;
            }
            dynamic speaker = voice;
            speaker.Volume = 80;
            speaker.Speak(text, 3);
        }
        catch (Exception e) when (e is COMException or InvalidOperationException or Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
        {
            log.Write("Voice failed: " + e.Message);
        }
    }

    bool fetching;

        async Task Fetch()
    {
        if (fetching)
        {
            return;
        }
        fetching = true;
        try
        {
            var date = labDate ?? Today();
            var fresh = await feed.GetDays(date);
            if (fresh || dayJson is null || dayDate != date)
            {
                await LoadDay(reload: fresh);
            }

            await feed.GetUpdate(UpdateMayGoIn, RestartArgs());
            await GetFlags();
            PushState();
        }
        finally
        {
            fetching = false;
        }
    }

        async Task CheckNow()
    {
        var started = DateTime.UtcNow;
        await Fetch();

        var shown = DateTime.UtcNow - started;
        if (shown < TimeSpan.FromMilliseconds(700))
        {
            await Task.Delay(TimeSpan.FromMilliseconds(700) - shown);
        }
        PushState();
        Post(new { type = "checked" });
    }

    static string Today() => DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        void OpenLog()
    {
        try
        {
            logFile?.Dispose();
            logFile = null;
            carry.Clear();
            logFile = new FileStream(LogPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            var from = Math.Max(0, logFile.Length - 3_000_000);
            logFile.Seek(from, SeekOrigin.Begin);
            var tail = new byte[logFile.Length - from];
            logFile.ReadExactly(tail);
            var all = Encoding.UTF8.GetString(tail).Split('\n');
            var last = Array.FindLastIndex(all, l => l.Contains("area \"Labyrinth_Airlock\"", StringComparison.Ordinal));

            var zoneIn = Array.FindLastIndex(all, l => l.Contains("Generating level ", StringComparison.Ordinal));

            if (zoneIn >= 0 && !all.Skip(zoneIn + 1).Any(IsLoginConnect) && Generating().Match(all[zoneIn]) is { Success: true } zm && zoneArea.Length == 0)
            {
                zoneArea = zm.Groups[8].Value;
            }
            if (zoneIn >= 0 && !all[zoneIn].Contains("Labyrinth", StringComparison.Ordinal))
            {
                last = -1;
            }
            ExtraTail(all);
            if (last >= 0)
            {
                foreach (var l in all.Skip(last))
                {
                    lines.Enqueue(l.TrimEnd('\r'));
                }
            }
            if (lines.Count == 0)
            {
                _ = LoadDay();
            }
            _ = CatchUp();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            log.Write("Client.txt could not be opened: " + e.Message);
            _ = LoadDay();
        }
    }

        void ReplayRun()
    {
        if (logFile is null)
        {
            return;
        }
        try
        {
            using var again = new FileStream(LogPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            var end = Math.Min(logFile.Position, again.Length);
            var from = Math.Max(0, end - 3_000_000);
            again.Seek(from, SeekOrigin.Begin);
            var tail = new byte[end - from];
            again.ReadExactly(tail);
            var all = Encoding.UTF8.GetString(tail).Split('\n');
            var last = Array.FindLastIndex(all, l => l.Contains("area \"Labyrinth_Airlock\"", StringComparison.Ordinal));
            if (last < 0)
            {
                node = previous;
                ShowRoom();
                return;
            }
            foreach (var l in all.Skip(last))
            {
                lines.Enqueue(l.TrimEnd('\r'));
            }
            log.Write("Today's lab arrived during a run: the run is replayed from the plaza");
            _ = CatchUp();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            node = previous;
            ShowRoom();
        }
    }

        async Task CatchUp()
    {
        catchingUp = true;
        try
        {
            await Drain();
        }
        finally
        {
            catchingUp = false;
        }
        _ = AskExactRoom();
    }

    DateTime lastOpenTry;

    void ReadLog()
    {
        if (logFile is null)
        {

            if ((DateTime.UtcNow - lastOpenTry).TotalSeconds > 10)
            {
                lastOpenTry = DateTime.UtcNow;

                if (!GameFinder.Holds(settings.GameFolder) && GameFinder.FromRunningGame() is { } running)
                {
                    settings.GameFolder = running;
                    settings.Save(settingsFile);
                    log.Write("Game folder found from the running game");
                    PushState();
                }
                if (File.Exists(LogPath))
                {
                    OpenLog();
                }
            }
            return;
        }
        try
        {
            var buffer = new byte[65536];
            int n;
            while ((n = logFile.Read(buffer, 0, buffer.Length)) > 0)
            {
                carry.Append(Encoding.UTF8.GetString(buffer, 0, n));
            }
        }
        catch (IOException)
        {
            return;
        }
        var text = carry.ToString();
        var cut = text.LastIndexOf('\n');
        if (cut < 0)
        {
            return;
        }
        carry.Clear();
        carry.Append(text[(cut + 1)..]);
        foreach (var l in text[..cut].Split('\n'))
        {
            lines.Enqueue(l.TrimEnd('\r'));
        }
        _ = Drain();
    }

    [GeneratedRegex(@"^(\d{4})/(\d\d)/(\d\d) (\d\d):(\d\d):(\d\d) .*Generating level (\d+) area ""([^""]+)"" with seed (\d+)")]
    private static partial Regex Generating();

    [GeneratedRegex(@"Tile hash: (\d+)")]
    private static partial Regex TileHash();

    [GeneratedRegex(@"^\d{4}/\d\d/\d\d (\d\d):(\d\d):(\d\d) .*\[INFO Client \d+\] (: |Izaro: )(.*)$")]
    private static partial Regex GameSays();

    readonly List<(int Seconds, string Text)> lastSystem = [];
    int? lastIzaro;
    string lastShrineText = "";
    bool fontShrineDone;

        bool ShrineUsed(string line)
    {
        var m = GameSays().Match(line);
        if (!m.Success)
        {
            return false;
        }
        var seconds = (int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture) * 3600) + (int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture) * 60)
            + int.Parse(m.Groups[3].Value, CultureInfo.InvariantCulture);
        if (m.Groups[4].Value == "Izaro: ")
        {
            lastIzaro = seconds;
            return false;
        }
        var text = m.Groups[5].Value;
        var used = !LangLines.IsLocked(text) && !LangLines.IsEntered(text)
            && shrineRooms.Contains((tier, node))
            && lastSystem.Any(x => x.Text == text && seconds - x.Seconds is >= 0 and <= 2);
        lastSystem.RemoveAll(x => seconds - x.Seconds is < 0 or > 2);
        lastSystem.Add((seconds, text));
        if (used)
        {
            lastShrineText = text;
        }
        return used;
    }

    DateTime lastFollowCheck;

        void FollowRunningGame()
    {
        if ((DateTime.UtcNow - lastFollowCheck).TotalSeconds < 15 || labDate is not null)
        {
            return;
        }
        lastFollowCheck = DateTime.UtcNow;
        if (GameFinder.FromRunningGame(settings.GameFolder) is not { } running || string.Equals(running.TrimEnd('\\'), settings.GameFolder.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase))
        {
            return;
        }
        log.Write("The running game is in another folder: reading its log now");
        settings.GameFolder = running;
        settings.Save(settingsFile);
        OpenLog();
        PushState();
    }

        static bool IsLoginConnect(string line)
    {
        var at = line.IndexOf("Async connecting to ", StringComparison.Ordinal);
        if (at < 0)
        {
            return false;
        }
        var host = line[(at + 20)..].Split(':', ' ')[0];
        return host.StartsWith("login.", StringComparison.OrdinalIgnoreCase) || host.Contains(".login.", StringComparison.OrdinalIgnoreCase);
    }

        async Task Drain()
    {
        if (busy)
        {
            return;
        }
        busy = true;
        try
        {
            while (lines.Count > 0)
            {
                await OnLine(lines.Dequeue());
            }
        }
        finally
        {
            busy = false;
        }
    }

    async Task OnLine(string line)
    {
        var taken = false;
        ExtraLine(line, ref taken);
        if (taken)
        {
            return;
        }

        if (IsLoginConnect(line))
        {
            pending = null;
            zoneArea = "";
            if (!catchingUp)
            {
                sideOverlay?.SetPicture(null, settings.OverlayLeft, false);
            }
            RunEnded(null);
            if (labDate is not null)
            {
                labDate = null;
                plazaAt = default;
                Reset("app.idle.notinlab");
                await LoadDay();
            }
            return;
        }

        if (!catchingUp)
        {
            if (line.Contains("Got Instance Details from login server", StringComparison.Ordinal) || line.Contains("] Connecting to instance server", StringComparison.Ordinal))
            {
                StartLoading();
            }
            else if (line.Contains("[LOADING SCREEN]", StringComparison.Ordinal))
            {
                EndLoading();
            }
        }
        var said = line.IndexOf("] : ", StringComparison.Ordinal);
        if (said >= 0 && LangLines.IsAtlasPoint(line[(said + 4)..]))
        {
            FateBossDown();
        }
        if (said >= 0 && LangLines.EnteredLanguage(line[(said + 4)..]) is { } clientLanguage && clientLanguage != settings.GameLanguage)
        {
            settings.GameLanguage = clientLanguage;
            settings.Save(settingsFile);
            ApplyLanguage();
        }
        var m = Generating().Match(line);
        if (m.Success)
        {
            var local = new DateTime(int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture), int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture),
                int.Parse(m.Groups[3].Value, CultureInfo.InvariantCulture), int.Parse(m.Groups[4].Value, CultureInfo.InvariantCulture),
                int.Parse(m.Groups[5].Value, CultureInfo.InvariantCulture), int.Parse(m.Groups[6].Value, CultureInfo.InvariantCulture), DateTimeKind.Local);
            var utcDay = local.ToUniversalTime().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            var area = m.Groups[8].Value;
            zoneArea = area;
            SendFatePicks();
            FateZoneEntered(area, m.Groups[9].Value);
            if (!catchingUp && area.StartsWith("MapWorlds", StringComparison.Ordinal))
            {
                Post(new { type = "inmap" });
            }
            FateRules.BossHeldMost.Clear();

            FateRules.InMaps = int.Parse(m.Groups[7].Value, CultureInfo.InvariantCulture) >= 68;

            FateRules.BossWarning = area switch
            {
                "MapWorldsZiggurat" => "ov.boss.ziggurat",
                "MapWorldsShrine" => "ov.boss.shrine",

                "MapWorldsPen" => "ov.boss.pen",
                "MapWorldsDesertSpring" => "ov.boss.desertspring",
                "MapWorldsAbomination" => "ov.boss.abomination",
                "2_6_15" => "ov.boss.brineking",
                "1_2_9" or "1_2_4" => "ov.boss.portal",

                "AuguryLeagueBoss" => "ov.boss.covenqueen",
                "AtlasExilesBoss4" or "AtlasExilesBoss4Uber" => "ov.boss.drox",
                _ => "",
            };
            if (!catchingUp)
            {
                FateLessonOnZone(area);
            }
            if (area == "Labyrinth_Airlock")
            {
                plazaAt = local;
                labDate = dayOverride is { } moved && moved.At == local ? moved.Day : utcDay;
                RunEnded(local);
                RunStarted(local);
                Reset("app.idle.plaza", ("date", labDate));
                await LoadDay();
                if (!catchingUp)
                {
                    Post(new { type = "plaza" });
                }
                return;
            }

            if (area.Contains("_Labyrinth_", StringComparison.Ordinal) && !area.Contains("Labyrinth_trials", StringComparison.Ordinal))
            {
                labDate ??= utcDay;
                RunArea(area, local);
                pending = (area, uint.Parse(m.Groups[9].Value, CultureInfo.InvariantCulture));
                pendingLevel = int.Parse(m.Groups[7].Value, CultureInfo.InvariantCulture);
                return;
            }
            pending = null;
            RunEnded(local);
            if (labDate is not null)
            {
                labDate = null;
                plazaAt = default;
                if (!catchingUp && (!settings.DiscordAsked || !settings.HelpAsked))
                {
                    settings.LabRuns++;
                    settings.Save(settingsFile);
                    PushState();
                }
                Reset("app.idle.notinlab");
                await LoadDay();
            }
            return;
        }
        if (lastEntry is { } inRoom && labDate is not null && node >= 0 && ShrineUsed(line))
        {
            shrinesUsed.Add(inRoom.Seed);
            log.Write("A dark shrine was used in this room");
            Post(new { type = "shrineused", seed = inRoom.Seed });
            if (LangLines.IsFontShrine(lastShrineText) && !fontShrineDone)
            {

                fontShrineDone = true;
                Post(new { type = "fontshrine", done = true });
            }
            return;
        }
        if (TileHash().Match(line) is { Success: true } hash && pending is { } p && labDate is not null)
        {
            pending = null;
            entryLevel = pendingLevel;
            entryTile = uint.TryParse(hash.Groups[1].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var tileHash) ? tileHash : 0;
            if (dayJson is null || dayDate != labDate)
            {
                await LoadDay();
            }
            lastEntry = p;
            ShowRoom();
            if (!catchingUp)
            {
                _ = AskExactRoom();
            }
        }
    }

    async Task AskExactRoom()
    {
        if (!settings.ExactRooms || lastEntry is not { } p || labDate is null || entryTile == 0)
        {
            return;
        }
        var started = DateTime.UtcNow;
        Task<string?>? local = null;
        LocalRoom(ref local, labDate, p.Area, p.Seed, entryLevel, entryTile);
        if (local is null)
        {
            return;
        }
        var made = await local ?? "";
        log.Write($"Exact room plan: answer in {(DateTime.UtcNow - started).TotalSeconds:0.0} s, {made.Length} characters");
        Post(new { type = "exact", seed = p.Seed, json = made });
    }

        void OnUi(Action act)
    {
        try
        {
            if (IsHandleCreated && !IsDisposed)
            {
                BeginInvoke(act);
                return;
            }
        }
        catch (Exception e) when (e is InvalidOperationException or ObjectDisposedException)
        {
        }
        try
        {
            act();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            log.Write("Could not save the settings: " + e.Message);
        }
    }

    static int TierOf(string area) => area.StartsWith("EndGame_", StringComparison.Ordinal) ? 4
        : area.Length > 1 && area[1] == '_' && area[0] is >= '1' and <= '3' ? area[0] - '0' : 0;

        void ShowRoom()
    {
        if (lastEntry is not { } p || labDate is null)
        {
            return;
        }
        var t = TierOf(p.Area);
        var from = t == tier ? node : -1;
        var same = dayNodes.GetValueOrDefault(t)?.Where(n => n.Area == p.Area).ToList() ?? [];
        if (same.Count == 0 && dayJson is null)
        {

            waitingForDay = true;
            SetIdle("app.idle.gettinglab");
            roomJson = null;
            Post(new { type = "idle", text = IdlePage, inLab = true });
            PushState();
            return;
        }
        if (same.Count == 0 && TryTodaysLab())
        {
            return;
        }
        if (same.Count == 0)
        {

            misses++;
            Unconfirmed(dayJson is null ? "no lab file" : "a room that is not in the lab file");
            if (dayJson is null)
            {
                SetIdle("app.idle.nolabyet", ("date", labDate));
            }
            else
            {
                SetIdle("app.idle.roomnotinlab");
            }
            roomJson = null;
            Post(new { type = "idle", text = IdlePage, inLab = true });
            PushState();
            return;
        }
        bool Seen(int i) => t == tier && visited.Contains(i);
        var joined = same.Where(n => from >= 0 && n.Links.Contains(from)).ToList();
        var pick = joined.FirstOrDefault(n => t == headTier && from == headFrom && n.I == headTo && !Seen(n.I));
        if (pick.Area is null)
        {
            pick = joined.FirstOrDefault(n => !Seen(n.I));
        }
        if (pick.Area is null && joined.Count > 0)
        {
            pick = joined[0];
        }
        var fitted = pick.Area is not null || (from < 0 && same.Any(n => n.I == 0));
        if (pick.Area is null)
        {
            pick = same.FirstOrDefault(n => !Seen(n.I));
        }
        if (pick.Area is null)
        {
            pick = same[0];
        }
        if (!catchingUp || fitted)
        {
            if (fitted)
            {
                fits++;
                if (!catchingUp && fits == 2 && misses == 0)
                {
                    LabChecked(t, true);
                }
                if (misses == 0 && notice is not null)
                {
                    notice = null;
                    log.Write("Today's lab is confirmed by the run");
                }
            }
            else if (from >= 0 && ++misses >= 2)
            {

                if (TryTodaysLab())
                {
                    return;
                }
                Unconfirmed("rooms that do not join as the lab file says");
            }
        }
        if (t != tier)
        {
            visited.Clear();
            node = -1;
        }
        previous = node;
        tier = t;
        node = pick.I;
        visited.Add(node);
        roomJson = JsonSerializer.Serialize(new { tier = t, seed = p.Seed, node }, Json);
        PostRoom();
    }

    DateTime lastUnconfirmedFetch;
        DateTime plazaAt;
    (DateTime At, string Day)? dayOverride;
    DateTime lastDayAsk;

        bool TryTodaysLab()
    {
        var today = Today();
        if (dayJson is null || labDate is null || labDate == today || plazaAt == default || dayOverride?.At == plazaAt)
        {
            return false;
        }
        log.Write($"A room isn't in {labDate}'s lab: the run likely started before the daily reset, so it is tried on {today}'s lab");
        dayOverride = (plazaAt, today);
        labDate = today;

        node = previous = -1;
        tier = 0;
        misses = 0;
        visited.Clear();
        headTier = headFrom = headTo = -1;
        waitingForDay = true;
        SetIdle("app.idle.gettinglab");
        roomJson = null;
        Post(new { type = "idle", text = IdlePage });
        PushState();
        BeginInvoke(async () =>
        {
            try
            {
                await feed.GetDays(today);
            }
            catch (Exception e) when (e is not OutOfMemoryException)
            {
                log.Write("Today's lab could not be fetched yet: " + e.Message);
            }
            try
            {

                waitingForDay = false;
                await LoadDay(reload: true);
                while (busy)
                {
                    await Task.Delay(50);
                }
                if (dayJson is not null && dayDate == today)
                {
                    ReplayRun();
                }
                else
                {
                    waitingForDay = true;
                }
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidOperationException)
            {
                log.Write("Today's lab could not be tried: " + e.Message);
            }
        });
        return true;
    }

        void Unconfirmed(string why)
    {
        if (notice is null)
        {

            var retried = dayOverride is { } moved && moved.At == plazaAt;
            if (!catchingUp || retried)
            {
                LabChecked(tier, false);
            }
            log.Write($"Today's lab is not confirmed: {why} (lab day {labDate}, file {daySource ?? "none"})");
            if ((!catchingUp || retried) && dayJson is not null)
            {
                ReportProblem("lab-misfit", why, new { labDay = labDate, file = daySource ?? "none", tier, area = pending?.Area ?? "",
                    plazaDay = retried ? plazaAt.ToUniversalTime().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : null });
            }
        }
        notice = I18n.En(NoticeKey);
        if ((DateTime.UtcNow - lastUnconfirmedFetch).TotalMinutes > 3)
        {
            lastUnconfirmedFetch = DateTime.UtcNow;
            _ = Fetch();
        }
    }

        const string NoticeKey = "app.notice.unconfirmed";

    void Reset(string key, params (string Name, object? Value)[] vars)
    {
        SetIdle(key, vars);
        node = previous = -1;
        tier = 0;
        fits = misses = 0;
        waitingForDay = false;
        shrinesUsed.Clear();
        visited.Clear();
        headTier = headFrom = headTo = -1;
        roomJson = null;
        Post(new { type = "idle", text = IdlePage });
        PushState();
    }

        async Task LoadDay(bool reload = false)
    {
        var date = labDate ?? Today();
        if (!reload && dayJson is not null && dayDate == date)
        {
            PushState();
            return;
        }
        string? text = null;
        foreach (var (file, source) in new[] { (Path.Combine(root, "daily", date + ".json"), "downloaded"), (Path.Combine(AppContext.BaseDirectory, "daily", date + ".json"), "came with the program") })
        {
            try
            {
                if (File.Exists(file))
                {
                    text = await File.ReadAllTextAsync(file);
                    daySource = source;
                    break;
                }
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
            }
        }
        dayJson = null;
        dayDate = date;
        doorsJson.Clear();
        guideJson.Clear();
        dayNodes.Clear();
        shrineRooms.Clear();
        if (text is not null)
        {
            try
            {
                using var doc = JsonDocument.Parse(text);
                var day = doc.RootElement.GetProperty("day");
                foreach (var tierEl in day.GetProperty("tiers").EnumerateArray())
                {
                    foreach (var n in tierEl.GetProperty("nodes").EnumerateArray())
                    {
                        if (n.GetProperty("s").EnumerateArray().Any(x => x.GetString() == "Hidden"))
                        {
                            shrineRooms.Add((tierEl.GetProperty("tier").GetInt32(), n.GetProperty("i").GetInt32()));
                        }
                    }
                    dayNodes[tierEl.GetProperty("tier").GetInt32()] = [.. tierEl.GetProperty("nodes").EnumerateArray().Select(n =>
                        (n.GetProperty("i").GetInt32(), n.GetProperty("area").GetString() ?? "", n.GetProperty("links").EnumerateArray().Select(l => l.GetInt32()).ToArray()))];
                }
                dayJson = day.GetRawText();
                foreach (var d in doc.RootElement.GetProperty("doors").EnumerateObject())
                {
                    doorsJson[int.Parse(d.Name, CultureInfo.InvariantCulture)] = d.Value.GetRawText();
                }
                foreach (var d in doc.RootElement.GetProperty("guide").EnumerateObject())
                {
                    guideJson[int.Parse(d.Name, CultureInfo.InvariantCulture)] = d.Value.GetRawText();
                }
            }
            catch (Exception e) when (e is JsonException or KeyNotFoundException or InvalidOperationException or FormatException)
            {
                log.Write($"The lab file for {date} could not be read: {e.Message}");
                dayJson = null;
                daySource = null;
            }
        }
        if (dayJson is null)
        {
            daySource = null;
            if (labDate is null)
            {
                SetIdle("app.idle.nolabkeepchecking", ("date", date));
            }
            Post(new { type = "noday", date });

            if ((DateTime.UtcNow - lastDayAsk).TotalSeconds > 60)
            {
                lastDayAsk = DateTime.UtcNow;
                _ = Fetch();
            }
        }
        else
        {
            if (labDate is null)
            {
                SetIdle(Waiting);
            }
            log.Write($"Lab for {date} loaded ({daySource})");
            PostDay();
            ClearOldDayFiles();
            if (lastEntry is not null && waitingForDay && !busy)
            {

                waitingForDay = false;
                ReplayRun();
            }
            else if (lastEntry is not null && ((roomJson is not null && reload) || waitingForDay))
            {
                waitingForDay = false;

                node = previous;
                ShowRoom();
            }
        }
        PushState();
    }

    void PostDay()
    {
        if (dayJson is null)
        {
            return;
        }
        PostRaw("day", dayJson);
        foreach (var d in doorsJson.Values)
        {
            PostRaw("doors", d);
        }
        foreach (var d in guideJson.Values)
        {
            PostRaw("guide", d);
        }
    }

    void PostRoom()
    {
        if (roomJson is null)
        {
            return;
        }
        PostDay();
        Post(new { type = "run", tier, node, previous, visited, quiet = catchingUp });
        PostRaw("room", roomJson);
        if (lastEntry is { } now && shrinesUsed.Contains(now.Seed))
        {
            Post(new { type = "shrineused", seed = now.Seed });
        }
        PushState();
    }

        void ClearOldDayFiles()
    {
        try
        {
            var keep = DateTime.UtcNow.AddDays(-1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            foreach (var file in Directory.EnumerateFiles(Path.Combine(root, "daily"), "*.json"))
            {
                var name = Path.GetFileName(file);

                if (name.Length >= 10 && (string.CompareOrdinal(name[..10], keep) < 0 || string.CompareOrdinal(name[..10], Today()) > 0))
                {
                    File.Delete(file);
                }
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
        }
    }

        void ChooseGameFolder()
    {
        using var dialog = new FolderBrowserDialog { Description = I18n.T("app.folder.choose"), UseDescriptionForTitle = true, SelectedPath = settings.GameFolder };
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }
        var folder = dialog.SelectedPath.TrimEnd('\\');
        if (!GameFinder.Holds(folder) && Path.GetFileName(folder).Equals("logs", StringComparison.OrdinalIgnoreCase) && Path.GetDirectoryName(folder) is { } up)
        {
            folder = up;
        }
        if (!GameFinder.Holds(folder))
        {
            MessageBox.Show(this, I18n.T("app.folder.nolog"), WindowTitle);
            return;
        }
        var changed = !string.Equals(folder.TrimEnd('\\'), settings.GameFolder.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase);
        settings.GameFolder = folder;
        settings.Save(settingsFile);
        log.Write("Game folder chosen");
        if (logFile is null || changed)
        {
            OpenLog();
        }
        PushState();
    }

        void SaveMap(string dataUrl, string name)
    {
        string? file = null;
        try
        {
            var comma = dataUrl.IndexOf(',', StringComparison.Ordinal);
            if (comma < 0 || !dataUrl.StartsWith("data:image/png", StringComparison.Ordinal))
            {
                throw new FormatException("not a picture from the page");
            }
            var safe = new string([.. name.Where(ch => char.IsLetterOrDigit(ch) || ch is '-' or '_')]);
            var folder = Path.Combine(root, "pictures");
            Directory.CreateDirectory(folder);
            file = Path.Combine(folder, $"lab_{safe}.png");
            File.WriteAllBytes(file, Convert.FromBase64String(dataUrl[(comma + 1)..]));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or FormatException)
        {
            log.Write("Map picture could not be saved: " + e.Message);
            file = null;
        }
        Post(new { type = "saved", file = file is null ? null : PathScrub.Clean(file) });
    }

        void CopyReport()
    {
        var report = new StringBuilder();
        report.AppendLine("Lab Mate report");
        report.AppendLine(CultureInfo.InvariantCulture, $"Version: {Version}");
        report.AppendLine(CultureInfo.InvariantCulture, $"Windows: {Environment.OSVersion.Version}, {(Environment.Is64BitOperatingSystem ? "64-bit" : "32-bit")}");
        report.AppendLine(CultureInfo.InvariantCulture, $"Time: {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC");
        report.AppendLine(CultureInfo.InvariantCulture, $"Game folder found: {(GameFinder.Holds(settings.GameFolder) ? "yes" : "no")}; Client.txt found: {(File.Exists(LogPath) ? "yes" : "no")}");
        report.AppendLine(CultureInfo.InvariantCulture, $"Lab day: {labDate ?? "not in a run"}; lab file: {(dayJson is null ? "missing" : dayDate + ", " + daySource)}");
        report.AppendLine(CultureInfo.InvariantCulture, $"This run: {fits} rooms fitted, {misses} did not; lab {tier}, room index {node}");
        report.AppendLine(CultureInfo.InvariantCulture, $"Notice shown: {notice ?? "none"}");
        report.AppendLine(CultureInfo.InvariantCulture, $"labmate.gg: {feed.Status}; update waiting: {feed.Waiting ?? "none"}");
        report.AppendLine(CultureInfo.InvariantCulture, $"Switches: dark shrine route {settings.ShrineRoute}, hidden doors {settings.HiddenDoors}");
        report.AppendLine();
        report.AppendLine("Setup check:");
        foreach (var c in Checks())
        {
            report.AppendLine(CultureInfo.InvariantCulture, $"  [{c.State}] {c.Name}: {c.Text}");
        }
        report.AppendLine();
        report.AppendLine("Last lines of Lab Mate's own log:");
        foreach (var l in log.Tail(60))
        {
            report.AppendLine(l);
        }
        var ok = true;
        try
        {
            Clipboard.SetText(PathScrub.Clean(report.ToString()));
        }
        catch (Exception e) when (e is ExternalException or ThreadStateException)
        {
            ok = false;
            log.Write("The report could not be copied: " + e.Message);
        }
        Post(new { type = "reported", ok });
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (CloseToTray(e))
        {

            e.Cancel = true;
            var shown = WindowState == FormWindowState.Normal ? Bounds : RestoreBounds;
            settings.Window = new WindowBounds { X = shown.X, Y = shown.Y, Width = shown.Width, Height = shown.Height, Maximized = WindowState == FormWindowState.Maximized };
            settings.Save(settingsFile);
            Hide();
            if (asleep)
            {
                SuspendPage();
            }
            return;
        }
        tick.Stop();
        slow.Stop();
        fetch.Stop();
        var b = WindowState == FormWindowState.Normal ? Bounds : RestoreBounds;
        settings.Window = new WindowBounds { X = b.X, Y = b.Y, Width = b.Width, Height = b.Height, Maximized = WindowState == FormWindowState.Maximized };
        settings.Save(settingsFile);
        log.Write("Window closed");
        base.OnFormClosing(e);
    }

    FormWindowState windowStateKept = FormWindowState.Normal;

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        if (WindowState == FormWindowState.Minimized || WindowState == windowStateKept)
        {
            return;
        }
        windowStateKept = WindowState;
        if (!IsHandleCreated || !Visible)
        {
            return;
        }
        var b = WindowState == FormWindowState.Normal ? Bounds : RestoreBounds;
        settings.Window = new WindowBounds { X = b.X, Y = b.Y, Width = b.Width, Height = b.Height, Maximized = WindowState == FormWindowState.Maximized };
        settings.Save(settingsFile);
    }

    protected override void OnResizeEnd(EventArgs e)
    {
        base.OnResizeEnd(e);
        if (WindowState == FormWindowState.Normal)
        {
            settings.Window = new WindowBounds { X = Bounds.X, Y = Bounds.Y, Width = Bounds.Width, Height = Bounds.Height };
            settings.Save(settingsFile);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            DisposeTray();
            tick.Dispose();
            slow.Dispose();
            fetch.Dispose();
            sideOverlay?.Dispose();
            logFile?.Dispose();
            feed.Dispose();
            web.Dispose();
        }
        base.Dispose(disposing);
    }
}
