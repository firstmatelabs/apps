// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Microsoft.Web.WebView2.Core;

namespace LabMate;

static partial class Program
{
    static partial void Identity(ref string lockName, ref string feedHome)
    {
        lockName = "FirstMateLabs.FirstMateBeta";
        feedHome = $"https://{FmAddress.Front}/download/beta/";

        OverlayLook.Studio = true;
    }
}

sealed partial class MainForm
{
    [GeneratedRegex(@"\[DEBUG Client \d+\] Generating level (\d+) area ""([^""]+)"" with seed (\d+)$")]
    private static partial Regex FmZoneMade();

    [GeneratedRegex(@"\[INFO Client \d+\] Tile hash: (\d+)$")]
    private static partial Regex FmZoneTile();

    [GeneratedRegex(@"\[DEBUG Client \d+\] \[SCENE\] Static Walkability Texture: (\d+) x (\d+)$")]
    private static partial Regex FmZoneSize();

        public const string OpenLane = "fmopen";

    static partial void Brand(ref string name) => name = "First Mate Beta";

        static partial void OverlayOutsideLab(ref bool allowed) => allowed = true;

        partial void LocalRoomsThere(ref bool there) => there = true;

    partial void LocalRoom(ref Task<string?>? answer, string date, string area, uint seed, int level, uint tile) =>
        answer = FmRoom(date, area, seed, level, tile);

    async Task<string?> FmRoom(string date, string area, uint seed, int level, uint tile)
    {
        if (!FmSharing)
        {
            return null;
        }
        var install = InstallId();
        var text = await FmPost("fm/zone", new { install, version = Version, area, lvl = level, seed, tile, kind = "room", day = date });
        try
        {
            var r = text is null ? default : JsonDocument.Parse(text).RootElement;
            if (text is null || !r.TryGetProperty("ok", out var ok) || !ok.GetBoolean())
            {
                return null;
            }
            if (r.GetProperty("status").GetString() == "done")
            {
                return r.GetProperty("data").GetRawText();
            }
            var id = r.GetProperty("id").GetString()!;
            for (var tries = 0; tries < 80; tries++)
            {
                await Task.Delay(tries < 10 ? 300 : 500);
                if (lastEntry?.Seed != seed)
                {
                    return null;
                }
                var poll = await FmPoll(id, install);
                if (poll is null)
                {
                    continue;
                }
                var p = JsonDocument.Parse(poll).RootElement;
                var status = p.GetProperty("status").GetString();
                if (status is "done" or "miss")
                {
                    return p.TryGetProperty("data", out var d) && d.ValueKind == JsonValueKind.Object ? d.GetRawText() : null;
                }
                if (status == "expired")
                {
                    break;
                }
            }
        }
        catch (Exception e) when (e is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            log.Write("First Mate Beta: a lab room's answer could not be read");
        }
        return null;
    }

        static partial void TrayAllowed(ref bool on) => on = false;

    (uint Seed, int W, int H)? zoneSize;
    (string Area, uint Seed, int Level)? zonePending;
    (string Area, uint Seed, int Level, uint Tile, string From)? zoneEntry;
    uint zoneShown, hereSeed;
    int hereLevel;
    string? hereArea, cameFrom, zoneMessage;
    readonly System.Windows.Forms.Timer zoneTimer = new() { Interval = 400 };
    FmState fm = new();
    bool fmOnline, labMateOpen;

    sealed class FmState
    {
        public bool Agreed { get; set; }
        public bool Joined { get; set; }
                public string? Pass { get; set; }
        public string? Name { get; set; }
        public bool Beta { get; set; }
                public bool Poe2 { get; set; }
                public bool Play { get; set; }
        public string? PlayVersion { get; set; }
        public string[]? PlayFirsts { get; set; }
        public DateTime? PlayFrom { get; set; }
                public string? LastGame { get; set; }
                public int MissDays { get; set; }
        public string? MissDay { get; set; }
    }

    string? FmToken
    {
        get
        {

            if (!Program.Official || string.IsNullOrEmpty(fm.Pass))
            {
                return null;
            }
            try
            {
                return System.Text.Encoding.UTF8.GetString(System.Security.Cryptography.ProtectedData.Unprotect(Convert.FromBase64String(fm.Pass), null, System.Security.Cryptography.DataProtectionScope.CurrentUser));
            }
            catch (Exception e) when (e is System.Security.Cryptography.CryptographicException or FormatException)
            {
                return null;
            }
        }
        set => fm.Pass = value is null || !Program.Official ? null : Convert.ToBase64String(System.Security.Cryptography.ProtectedData.Protect(System.Text.Encoding.UTF8.GetBytes(value), null, System.Security.Cryptography.DataProtectionScope.CurrentUser));
    }

        partial void SignInPass(ref string? pass) => pass = FmToken;

    string FmFile => Path.Combine(root, "first-mate-beta.json");

        bool FmSharing => Program.Official && fm.Beta && FmToken is not null && !FmTooLong;

        void FmLoadThen(Func<Action> work)
    {
        var made = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        if (IsHandleCreated)
        {
            made.TrySetResult();
        }
        else
        {
            void Made(object? sender, EventArgs e)
            {
                HandleCreated -= Made;
                made.TrySetResult();
            }
            HandleCreated += Made;
        }
        var job = Task.Run(work);
        _ = Task.WhenAll(job, made.Task).ContinueWith(_ =>
        {
            if (job.Status != TaskStatus.RanToCompletion)
            {
                log.Write("A start-up read failed: " + job.Exception?.GetBaseException().Message);
                return;
            }
            try
            {
                if (!IsDisposed)
                {
                    BeginInvoke(job.Result);
                }
            }
            catch (InvalidOperationException)
            {

            }
        }, TaskScheduler.Default);
    }

    partial void Started()
    {
        FmTaskIcon();
        SkillSigsWarm();
        try
        {
            if (File.Exists(FmFile))
            {
                fm = JsonSerializer.Deserialize<FmState>(File.ReadAllText(FmFile)) ?? new();
            }
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
        {
            fm = new();
        }
        fmIn = FmSharing || !Program.Official;
        FmLockMark();
        if (!Program.Official)
        {
            log.Write(Program.UnofficialLine);
        }
        log.Write($"First Mate Beta: zone sharing {(fm.Agreed ? "on" : "off")}, invite code {(fm.Joined ? "entered" : "not entered")}");
        Text = FmWindowTitle;

        feed.Channel = OpenLane;

        feed.Progress = s => { if (IsHandleCreated) BeginInvoke(() => Post(new { type = "updateprogress", s })); };

        if (settings.SeenWhatsNew != Version)
        {
            settings.SeenWhatsNew = Version;
            settings.Save(settingsFile);
        }

        if (!settings.ExactRooms)
        {
            settings.ExactRooms = true;
            settings.Save(settingsFile);
        }

        if (IsHandleCreated)
        {
            StartCharacters();
        }
        else
        {
            HandleCreated += (_, _) => StartCharacters();
        }
        var lastLabMateLook = DateTime.MinValue;
        zoneTimer.Tick += (_, _) =>
        {
            FmRecordings.Sync(t => log.Write(t));

            if ((DateTime.UtcNow - lastLabMateLook).TotalSeconds > 10)
            {
                lastLabMateLook = DateTime.UtcNow;
                var found = System.Diagnostics.Process.GetProcessesByName("LabMate");
                var both = found.Length > 0;
                foreach (var p in found)
                {
                    p.Dispose();
                }
                if (both != labMateOpen)
                {
                    labMateOpen = both;
                    FmTellPage();
                }
            }
            if (!catchingUp && zoneEntry is { } z && z.Seed != zoneShown)
            {
                zoneShown = z.Seed;
                _ = ShowZone();
            }
        };
        zoneTimer.Start();
        FormClosed += (_, _) => zoneTimer.Dispose();
        StartItemCheck();
        StartSplits();
        StartOverlayGame();
        IncursionLoad();
        _ = FmCheckOnline();
        _ = FmCheckAccount();
        StartPoe2();
        GuideKeyStart();
        ReportStart();
        Guide2KeysLoad();
        ScreenReadsStart();
        BossBarStart();
        try
        {
            if (File.Exists(Char2KnownFile) && JsonNode.Parse(File.ReadAllText(Char2KnownFile)) is JsonObject met)
            {
                foreach (var k in met)
                {
                    NameMet(k.Key);
                }
            }
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException or InvalidOperationException or ArgumentException)
        {
        }
        StepAsideStart();
    }

        partial void KeyLook(Rectangle window)
    {
        keyPictureWanted = true;
        incHide ??= new System.Windows.Forms.Timer { Interval = 30000 };
        incHide.Stop();
        incHide.Tick -= IncHideTick;
        incHide.Tick += IncHideTick;
        incHide.Start();
    }

    partial void KeyLookPicture(Bitmap picture, Rectangle window) => IncursionLook(picture, window);

    System.Windows.Forms.Timer? incHide;

    void IncHideTick(object? sender, EventArgs e)
    {
        incHide?.Stop();
        IncursionClosed();
    }

    void FmSave()
    {
        try
        {
            File.WriteAllText(FmFile + ".tmp", JsonSerializer.Serialize(fm));
            File.Move(FmFile + ".tmp", FmFile, true);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            log.Write("First Mate Beta: settings not saved (" + e.Message + ")");
        }
    }

    bool playTold;

        bool fmIn = true;

    void FmTellPage(string? error = null)
    {
        var wasIn = fmIn;

        fmIn = FmSharing || !Program.Official;
        FmLockMark();
        if (fmIn != wasIn)
        {
            log.Write(fmIn ? "First Mate: signed in, everything is on" : "First Mate: not signed in, or not in our Discord: everything is off until a sign-in");
        }
        if (FmTooLong)
        {
            error ??= "First Mate couldn't reach our server for days. Check your connection, then sign in again";
        }
        playTold = fm.Play;
        Post(new
        {
            type = "fmstate", agreed = true, joined = FmSharing, signedIn = FmToken is not null, tooLong = FmTooLong, name = fm.Name, beta = fm.Beta,
            signingIn = fmSigningIn, online = fmOnline, labMate = labMateOpen, error, poe2 = fm.Poe2, play = fm.Play,
            unofficial = Program.Official ? null : Program.UnofficialLine,
        });
        if (fmIn && !wasIn)
        {
            zoneShown = 0;
            FmOpenGame();
        }
        FmDevGame();

        if (CaptureGuard.Enabled && !CaptureGuard.NoHide)
        {
            CaptureGuard.NoHide = true;
            CaptureGuard.Enabled = CaptureGuard.Enabled;
            log.Write("Overlay: always shown in streams and recordings, never blinked out; screen reads skip any spot an overlay covers");
        }
    }

    bool fmSigningIn;
    CancellationTokenSource? fmSignInStop;

        async Task FmSignIn()
    {
        if (!Program.Official)
        {
            FmTellPage(Program.UnofficialLine);
            return;
        }

        fmSignInStop?.Cancel();
        using var cancel = new CancellationTokenSource(TimeSpan.FromMinutes(10));
        fmSignInStop = cancel;
        var state = Convert.ToHexStringLower(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32));
        var verifier = Convert.ToHexStringLower(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32));
        var challenge = Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.ASCII.GetBytes(verifier)));
        fmSigningIn = true;
        using var listener = new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback, 0);
        string? error = "Sign-in took too long. Click Sign In With Discord to try again";
        try
        {
            listener.Start();
            var port = ((System.Net.IPEndPoint)listener.LocalEndpoint).Port;
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(await FmAddress.Open($"{feed.Api}fm/auth/start?state={state}&port={port}&challenge={challenge}")) { UseShellExecute = true });
            FmTellPage();
            while (fmSigningIn && !cancel.IsCancellationRequested)
            {
                using var client = await listener.AcceptTcpClientAsync(cancel.Token);
                using var stream = client.GetStream();
                var buffer = new byte[4096];
                int read;
                using (var soon = CancellationTokenSource.CreateLinkedTokenSource(cancel.Token))
                {
                    soon.CancelAfter(5000);
                    try { read = await stream.ReadAsync(buffer, soon.Token); }
                    catch (Exception e) when (!cancel.IsCancellationRequested && e is OperationCanceledException or IOException) { continue; }
                }
                if (read == 0)
                {
                    continue;
                }
                var first = System.Text.Encoding.ASCII.GetString(buffer, 0, read).Split("\r\n")[0];
                var m = Regex.Match(first, @"^GET /fm-signin\?state=([0-9a-f]{64})&(?:grant=([0-9a-f]{64})|full=1|(fail=1|why=limit|why=banned)) HTTP");
                var mine = m.Success && m.Groups[1].Value == state;
                var html = FmDonePage.Replace("{words}", mine ? m.Groups[2].Success ? "<h1>You're signed in</h1><p>Close this page and go back to First Mate</p>" : "<h1>Not signed in yet</h1><p>Close this page. First Mate says why</p>" : "<h1>This isn't a First Mate sign-in</h1>", StringComparison.Ordinal);
                var body = System.Text.Encoding.UTF8.GetBytes(html);
                var head = System.Text.Encoding.ASCII.GetBytes($"HTTP/1.1 200 OK\r\nContent-Type: text/html; charset=utf-8\r\nContent-Length: {body.Length}\r\nConnection: close\r\nCache-Control: no-store\r\n\r\n");
                try
                {
                    await stream.WriteAsync(head, cancel.Token);
                    await stream.WriteAsync(body, cancel.Token);
                }
                catch (IOException)
                {

                }
                if (!mine)
                {
                    continue;
                }
                if (m.Groups[3].Success)
                {
                    error = m.Groups[3].Value switch
                    {
                        "why=limit" => "You're in as many Discord servers as Discord allows. Leave one, then sign in again",
                        "why=banned" => "This Discord account can't join the First Mate Labs server",
                        _ => "Discord didn't sign you in. Click Sign In With Discord to try again",
                    };
                    log.Write("First Mate Beta: Discord sign-in did not go through");
                    break;
                }
                if (!m.Groups[2].Success)
                {
                    error = "First Mate opens very soon";
                    log.Write("First Mate Beta: sign-up is not open yet");
                    break;
                }
                var text = await feed.PostText("fm/auth/redeem", new { state, grant = m.Groups[2].Value, verifier });
                var r = text is null ? default : JsonDocument.Parse(text).RootElement;
                if (text is not null && r.TryGetProperty("ok", out var ok) && ok.GetBoolean())
                {
                    FmToken = r.GetProperty("token").GetString();
                    fm.Name = r.TryGetProperty("name", out var n) ? n.GetString() : null;
                    fm.Beta = r.TryGetProperty("beta", out var bt) && bt.GetBoolean();
                    FmAnswered(true);
                    FmSave();
                    log.Write(fm.Beta ? "First Mate Beta: signed in with Discord (beta tester)" : "First Mate Beta: signed in with Discord (no beta role)");
                    error = fm.Beta ? null : "You're not in our Discord yet. Click Sign In With Discord to try again";
                    zoneShown = 0;
                    _ = FmCheckAccount(true);
                }
                else
                {
                    error = "That sign-in didn't work. Click Sign In With Discord to try again";
                }
                break;
            }
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception e) when (e is System.Net.Sockets.SocketException or IOException or System.ComponentModel.Win32Exception or InvalidOperationException or JsonException or KeyNotFoundException)
        {
            log.Write("First Mate Beta: sign-in failed (" + e.GetType().Name + ")");
            error = "Sign-in didn't work. Click Sign In With Discord to try again";
        }
        finally
        {
            listener.Stop();
        }
        if (fmSignInStop != cancel && error is not null)
        {
            return;
        }
        var newer = fmSignInStop;
        fmSignInStop = null;
        if (newer != cancel)
        {
            newer?.Cancel();
        }
        fmSigningIn = false;
        FmTellPage(error);
    }

        bool fmStartChecked;

    async Task FmCheckAccount(bool quiet = false)
    {
        var before = (FmToken is null, fm.Name, fm.Beta, fm.Poe2);
        if (FmToken is not { } token)
        {
            return;
        }
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, feed.Api + (fmStartChecked ? "fm/auth/me?live=1" : "fm/auth/me?start=1"));
            request.Headers.Add("x-fm-token", token);
            request.Headers.UserAgent.ParseAdd("LabMate/" + Version);
            using var answer = await FmHttp.SendAsync(request);
            if (FmToken != token)
            {
                return;
            }
            if (!answer.IsSuccessStatusCode)
            {
                FmAnswered(false);
                return;
            }
            var r = JsonDocument.Parse(await answer.Content.ReadAsStringAsync()).RootElement;
            var still = r.GetProperty("signedIn").GetBoolean();
            fmStartChecked = true;
            var wasTooLong = FmTooLong;
            FmAnswered(true);
            quiet &= !wasTooLong;
            if (!still)
            {
                FmToken = null;
                fm.Beta = false;
                fm.Poe2 = false;
                fm.Play = false;
            }
            else
            {
                fm.Name = r.GetProperty("name").GetString();
                fm.Beta = r.GetProperty("beta").GetBoolean();
                fm.Play = r.TryGetProperty("play", out var pl) && pl.ValueKind == JsonValueKind.True;
                var had = fm.Poe2;
                fm.Poe2 = r.TryGetProperty("poe2", out var p2) && p2.ValueKind == JsonValueKind.True;
                if (fm.Poe2 != had)
                {
                    log.Write("Path of Exile 2 zone plans: " + (fm.Poe2 ? "on for this account" : "off for this account"));
                }
            }
            PlaySwitch();
            if (quiet && before == (FmToken is null, fm.Name, fm.Beta, fm.Poe2) && playTold == fm.Play)
            {
                return;
            }
            FmSave();
            FmTellPage();
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException or JsonException or KeyNotFoundException or InvalidOperationException)
        {
            if (FmToken == token)
            {
                FmAnswered(false);
            }
        }
    }

    async Task FmSignOut()
    {
        var token = FmToken;
        var waiting = fmSignInStop;
        fmSignInStop = null;
        waiting?.Cancel();
        fmSigningIn = false;
        FmToken = null;
        fm.Name = null;
        fm.Beta = false;
        fm.Poe2 = false;
        fm.Play = false;
        PlaySwitch();
        FmSave();
        FmTellPage();
        log.Write("First Mate Beta: signed out");
        if (token is null)
        {
            return;
        }
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, feed.Api + "fm/auth/signout") { Content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json") };
            request.Headers.Add("x-fm-token", token);
            using var answer = await FmHttp.SendAsync(request);
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException or InvalidOperationException)
        {
        }
    }

    async Task FmCheckOnline()
    {
        if (!Program.Official)
        {
            fmOnline = false;
            FmTellPage();
            return;
        }

        string? text = null;
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, feed.Api + "fm/status");
            if (FmToken is { } token)
            {
                request.Headers.Add("x-fm-token", token);
            }
            request.Headers.Add("x-fm-install", InstallId());
            using var answer = await FmHttp.SendAsync(request);
            text = answer.IsSuccessStatusCode ? await answer.Content.ReadAsStringAsync() : null;
            if (text is null)
            {
                log.Write($"Could not send to fm/status: the server answered {(int)answer.StatusCode}");
            }
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException or InvalidOperationException)
        {
            text = null;
            var why = e.Message;
            for (var inner = e.InnerException; inner is not null; inner = inner.InnerException)
            {
                why += " / " + inner.GetType().Name + ": " + inner.Message;
            }
            log.Write("Could not send to fm/status: " + why);
        }
        fmServerReached = text is not null;
        try
        {

            fmOnline = text is not null && JsonDocument.Parse(text).RootElement.TryGetProperty(fmView == "poe1" ? "online" : "poe2", out var o) && o.GetBoolean();
        }
        catch (JsonException)
        {
            fmOnline = false;
        }
        FmTellPage();
    }

        partial void PageReady(CoreWebView2 core)
    {
        _ = core.AddScriptToExecuteOnDocumentCreatedAsync(
            "window.addEventListener('DOMContentLoaded', () => { const c = document.createElement('link'); c.rel = 'stylesheet'; c.href = 'extra/extra.css'; document.head.append(c);" +

            (File.Exists(Path.Combine(AppContext.BaseDirectory, "wwwroot", "extra", "extra-data.js"))
                ? " const d = document.createElement('script'); d.src = 'extra/extra-data.js'; d.async = false; document.body.append(d);" : "") +
            " const s = document.createElement('script'); s.src = 'extra/extra.js'; s.async = false; document.body.append(s);" +

            (File.Exists(Path.Combine(AppContext.BaseDirectory, "wwwroot", "extra", "themes", "gilded.css"))
                ? " try { let n = 'gilded'; try { const k = (JSON.parse(localStorage.getItem('fmLook') || '{}') || {}).theme; if (k === 'classic' || k === 'clear-game' || k === 'game') n = k; } catch (e) { }" +
                  " if (n !== 'classic') { const t = document.createElement('link'); t.rel = 'stylesheet'; t.id = 'fm-theme'; t.dataset.fmTheme = n; t.href = 'extra/themes/' + n + '.css'; document.head.append(t); } } catch (e) { }" : "") +
            " });");

        core.DocumentTitleChanged += (_, _) => BeginInvoke(() => Text = FmWindowTitle);
    }

    string FmWindowTitle => "First Mate " + Version;

    partial void ExtraLine(string line, ref bool handled)
    {
        var charWas = chars.Current;
        CharLine(line);
        FmInstanceLog(line);
        FmSplitLine(line);
        FmAtlasLogLine(line);
        if (!catchingUp)
        {
            WhisperLine(line, "poe1");
            FmNotesLine(line);
            PlayLine1(line, charWas);
        }
        if (line.Contains("***** LOG FILE OPENING *****", StringComparison.Ordinal)
            || (line.Contains("Async connecting to", StringComparison.Ordinal) && line.Contains("login.pathofexile.com", StringComparison.OrdinalIgnoreCase))
            || line.Contains("Abnormal disconnect", StringComparison.Ordinal))
        {
            fmSelect1 = true;
            if (!catchingUp)
            {
                ClearZone("At character select. The zone plan appears when you enter a zone");
            }
            hereArea = null;
            return;
        }
        var m = FmZoneMade().Match(line);
        if (m.Success && uint.TryParse(m.Groups[3].Value, CultureInfo.InvariantCulture, out var seed) && int.TryParse(m.Groups[1].Value, CultureInfo.InvariantCulture, out var level))
        {
            var area = m.Groups[2].Value;
            fmSelect1 = false;
            if (!catchingUp)
            {
                zoneGame = "poe1";
                if (!poe1Tail)
                {
                    FmPlayed("poe1");
                }
                zonePending2 = null;
            }
            else if (zoneGame == "poe2")
            {
                return;
            }
            FmInstanceZone(area);
            cameFrom = hereArea;
            hereArea = area;
            hereSeed = seed;
            hereLevel = level;
            zonePending = null;
            if (!catchingUp)
            {
                PlayPathOut();
                if (!poe1Tail) PlayNote("zone", new { g = 1, area, seed, lvl = level, from = cameFrom ?? "" });
                Post(new { type = "area", area, from = cameFrom, game = "poe1", live = !poe1Tail });
                FmCardZone(area, seed);
            }
            if (area.Contains("Labyrinth", StringComparison.Ordinal))
            {
                ClearZone("In the lab. The zone plan appears when you enter a zone outside it");
            }
            else if (seed > 1 && !area.Contains("town", StringComparison.OrdinalIgnoreCase) && !area.Contains("Hideout", StringComparison.OrdinalIgnoreCase) && !FmSafePlace(area))
            {
                zonePending = (area, seed, level);
            }
            else
            {
                ClearZone("In a town or hideout. The zone plan appears when you enter a zone");
            }
            return;
        }
        if (zonePending is { } z && FmZoneTile().Match(line) is { Success: true } hash && uint.TryParse(hash.Groups[1].Value, CultureInfo.InvariantCulture, out var tile))
        {
            zonePending = null;
            zoneEntry = (z.Area, z.Seed, z.Level, tile, cameFrom ?? "");
            zoneEntryGame = "poe1";
            FmCardTile(z.Seed, tile);
            return;
        }
        if (zoneEntry is { } entered && FmZoneSize().Match(line) is { Success: true } size
            && int.TryParse(size.Groups[1].Value, CultureInfo.InvariantCulture, out var sw) && int.TryParse(size.Groups[2].Value, CultureInfo.InvariantCulture, out var sh))
        {
            zoneSize = (entered.Seed, sw, sh);
        }
    }

        bool poe1Tail;

    partial void ExtraTail(string[] lastLines)
    {
        poe1Tail = true;
        try
        {
            FmTailRead(lastLines);
        }
        finally
        {
            poe1Tail = false;
        }
    }

    void FmTailRead(string[] lastLines)
    {

        ClosePoe2Log();
        var last = Array.FindLastIndex(lastLines, l => l.Contains("Generating level ", StringComparison.Ordinal));
        if (last < 0)
        {
            return;
        }
        var before = Array.FindLastIndex(lastLines, last - 1 < 0 ? 0 : last - 1, l => l.Contains("Generating level ", StringComparison.Ordinal));
        if (last > 0)
        {
            FmInstanceLog(lastLines[last - 1].TrimEnd('\r'));
        }
        var ignored = false;
        if (before >= 0 && before < last)
        {
            ExtraLine(lastLines[before].TrimEnd('\r'), ref ignored);
        }
        foreach (var line in lastLines.Skip(last))
        {
            ExtraLine(line.TrimEnd('\r'), ref ignored);
        }
        log.Write($"Log tail read: {(zoneEntry is { } e ? $"in {e.Area}" : "not in a zone")}");
    }

    partial void ExtraMessage(string type, JsonElement message, ref bool handled)
    {
        if (CharacterMessage(type, message) || FmCardMessage(type, message) || SplitMessage(type, message) || StatsMessage(type, message) || FmAtlasMessage(type, message) || FmAtlasTargetMessage(type, message)
            || LookupMessage(type, message) || BuildMessage(type, message)
            || FollowMessage(type, message) || WhisperMessage(type, message) || LevelTipsMessage(type, message) || PlannerMessage(type, message) || GuideKeyMessage(type, message) || Guide2Message(type, message) || Guide2HistoryMessage(type, message))
        {
            handled = true;
            return;
        }
        switch (type)
        {
            case "ready":
                log.Write("Page ready");
                BeginInvoke(PostZone);
                BeginInvoke(() =>
                {
                    FmTellPage();
                    Char2Post(false);
                });
                break;
            case "incursionget" or "incursionworth":
                handled = IncursionMessage(type, message);
                break;
            case "fmhello":

                FmOpenGame();
                FmTellPage();
                if (zoneGame == "poe2" && here2Area is not null)
                {
                    Post(new { type = "area", area = here2Area, from = cameFrom2, game = "poe2" });
                }
                else if (hereArea is not null)
                {
                    Post(new { type = "area", area = hereArea, from = cameFrom, game = "poe1" });
                }
                FmTellDecks();
                FmTellProgress(force: true);
                FmTellNotes();
                PostZone();
                FmCardPost();
                handled = true;
                break;
            case "fmagree":
                fm.Agreed = message.TryGetProperty("value", out var v) && v.ValueKind == JsonValueKind.True;
                FmSave();
                FmTellPage();
                log.Write(fm.Agreed ? "First Mate Beta: zone sharing agreed" : "First Mate Beta: zone sharing turned off");
                if (!fm.Agreed && zoneEntry is not null)
                {
                    ClearZone("Zone plans are off. Turn on zone sharing on the Zones page to see them");
                }
                if (fm.Agreed && fm.Joined && zoneEntry is not null)
                {
                    zoneShown = 0;
                }
                handled = true;
                break;
            case "fmdiscord":
                try
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("https://discord.com/channels/1564828488358297721") { UseShellExecute = true });
                }
                catch (Exception e) when (e is System.ComponentModel.Win32Exception or InvalidOperationException)
                {
                    log.Write("Could not open Discord: " + e.Message);
                }
                handled = true;
                break;
            case "fmsignin":
                _ = FmSignIn();
                handled = true;
                break;
            case "fmsignout":
                _ = FmSignOut();
                handled = true;
                break;
            case "fmzoneget":
                if (message.TryGetProperty("game", out var zg) && zg.GetString() == zoneEntryGame && zoneEntry is not null)
                {
                    BeginInvoke(PostZone);
                }
                handled = true;
                break;
            case "problemflag":
                FmProblemFlag(message);
                handled = true;
                break;
            case "setting" when message.TryGetProperty("name", out var sn) && sn.GetString() == "exactRooms" && settings.ExactRooms:
                handled = true;
                break;
            case "fmovback":
                FmOverlaysBackOnGame();
                handled = true;
                break;
            case "overlay":

                Guide2GripSet("side", message, message.TryGetProperty("png", out var sidePng) && sidePng.ValueKind == JsonValueKind.String);
                var hasPlace = settings.OverlayPlaces.TryGetValue("side", out var placed);
                Post(new
                {
                    type = "fmovplace",
                    scale = hasPlace && placed!.Scale > 0 ? placed.Scale : 1.0,
                    dy = hasPlace && !placed!.Off ? Math.Round(placed.Dy / (double)(FateGame(out var gameNow) && gameNow.Height > 0 ? gameNow.Height : 1440), 3) : 0.0,
                });
                FmDevOff(false);
                break;
        }
    }

        static bool FmInstalled => File.Exists(Path.Combine(AppContext.BaseDirectory, "..", "Update.exe"));

    const string FmSignInWord = "Sign in with Discord to see zone plans";

    bool fmServerReached;

        static bool FmSafePlace(string area) =>
        area.StartsWith("KalguuranSettlersLeague", StringComparison.OrdinalIgnoreCase) || area.StartsWith("HeistHub", StringComparison.OrdinalIgnoreCase)
        || area.StartsWith("Menagerie", StringComparison.OrdinalIgnoreCase);

    void ClearZone(string text, bool miss = false)
    {
        zoneEntry = null;
        zoneMessage = null;
        zoneShown = 0;
        Post(new { type = "zoneidle", text, miss });
    }

    void PostZone()
    {
        if (zoneMessage is not null && pageReady && web.CoreWebView2 is { } core)
        {
            core.PostWebMessageAsJson(PathScrub.ToPage(zoneMessage));
        }
    }

        async Task ShowZone()
    {
        if (zoneEntry is not { } z)
        {
            return;
        }
        if (!FmSharing)
        {
            Post(new { type = "zoneidle", text = "Sign in with Discord to see zone plans", miss = false });
            return;
        }
        if (!FmSharing)
        {
            ClearZone(FmSignInWord);
            return;
        }
        var game = zoneEntryGame;
        if (game == "poe2" && !fm.Poe2)
        {
            return;
        }
        if ((game == "poe1" ? FmPlanFor(z.Seed) : Fm2PlanFor(z.Area, z.Seed)) is { } again)
        {

            zoneData = again;
            FmCardAnswer(z.Seed, again.Contains("\"matched\":true", StringComparison.Ordinal));
            zoneMessage = "{\"type\":\"zone\",\"game\":\"" + game + "\",\"again\":true,\"from\":" + JsonSerializer.Serialize(z.From) + ",\"seed\":" + z.Seed.ToString(CultureInfo.InvariantCulture) + ",\"quiet\":false,\"data\":" + again + "}";
            PostZone();
            return;
        }
        Post(new { type = "zoneidle", text = "Building the plan for this zone", miss = false });

        for (var waited = 0; game == "poe1" && waited < 1500 && zoneSize?.Seed != z.Seed; waited += 100)
        {
            await Task.Delay(100);
        }
        var sized = game == "poe1" && zoneSize is { } s && s.Seed == z.Seed ? s : default((uint, int, int)?);
        if (!FmSharing || zoneEntry is not { } still || still.Seed != z.Seed)
        {
            return;
        }
        var asked = DateTime.UtcNow;
        var answer = await FmAsk(z, sized, game);
        var secs = (DateTime.UtcNow - asked).TotalSeconds;
        if (zoneEntry is not { } now || now.Seed != z.Seed)
        {
            return;
        }
        if (answer.Error is { } error)
        {
            log.Write($"Zone {z.Area}: no plan ({error})");
            if (z.Area.Contains("town", StringComparison.OrdinalIgnoreCase))
            {
                ClearZone("In a town or hideout. The zone plan appears when you enter a zone");
            }
            else
            {
                ClearZone(error, true);
            }
            FmCardAnswer(z.Seed, false);
            return;
        }
        var data = answer.Data is { } raw ? FmShape(raw, answer.Partial, game) : null;
        log.Write($"Zone {z.Area}: {(data is null ? "no plan" : !answer.Matched ? "not matched, best guess shown" : answer.Partial is null ? "exact" : "exact except Alva's rooms")} in {secs:0.0} s");
        FmCardAnswer(z.Seed, data is not null && answer.Matched && answer.Partial is null);
        if (data is null)
        {
            ClearZone(z.Area.Contains("town", StringComparison.OrdinalIgnoreCase) ? "In a town or hideout. The zone plan appears when you enter a zone"
                : z.Area.StartsWith("Expedition", StringComparison.Ordinal)
                ? "Logbooks aren't mapped yet. We're working on them"
                : "No plan for this zone yet: its layout couldn't be matched to the game's. It's been sent to us to fix", true);
            return;
        }
        if (answer.Partial is null && game == "poe1")
        {
            FmKeepPlan(z.Seed, data);
        }
        else if (game == "poe2" && answer.Matched)
        {
            Fm2KeepPlan(z.Area, z.Seed, data);
            log.Write($"Zone {z.Area}: route floor {RoadSaid(data)}");
            if (RoadOf(data) is null && answer.Id is { } rid)
            {
                _ = FmWatchRoad(z, rid);
            }
        }
        if (answer.Partial is { } part && (part.Contains("wildwood", StringComparison.OrdinalIgnoreCase) || part.Contains("betrayal", StringComparison.OrdinalIgnoreCase)) && answer.Id is { } wid)
        {
            _ = FmWatchWildwood(z, wid);
        }
        PlayNote("plan", new { g = game == "poe2" ? 2 : 1, area = z.Area, seed = z.Seed, tile = z.Tile, ok = data.Contains("\"matched\":true", StringComparison.Ordinal) ? 1 : 0 });
        PlayFirst("plan");
        zoneData = data;
        zoneMessage = "{\"type\":\"zone\",\"game\":\"" + game + "\",\"from\":" + JsonSerializer.Serialize(z.From) + ",\"seed\":" + z.Seed.ToString(CultureInfo.InvariantCulture) + ",\"quiet\":false,\"data\":" + data + "}";
        PostZone();
    }

    string? zoneData;

        static string? RoadOf(string data) => JsonNode.Parse(data)?["road"]?.GetValue<string>();

    static string RoadSaid(string data) => RoadOf(data) switch { null => "not in yet, the drawn floor is used", "" => "none for this zone, the drawn floor is used", _ => "used (huts and wagons closed)" };

        async Task FmWatchRoad((string Area, uint Seed, int Level, uint Tile, string From) z, string id)
    {
        for (var tries = 0; tries < 12; tries++)
        {
            await Task.Delay(1000);
            if (zoneEntry is not { } here || here.Seed != z.Seed || here.Area != z.Area)
            {
                return;
            }
            try
            {
                if (await FmPoll(id, InstallId()) is { } poll && JsonNode.Parse(poll)?["data"] is JsonObject d && d["road"] is not null && FmShape(d.ToJsonString(), null, "poe2") is { } full
                    && zoneEntry is { } still && still.Seed == z.Seed && still.Area == z.Area)
                {
                    log.Write($"Zone {z.Area}: route floor came after the plan, {RoadSaid(full)}");
                    Fm2KeepPlan(z.Area, z.Seed, full);
                    zoneData = full;
                    zoneMessage = "{\"type\":\"zone\",\"game\":\"poe2\",\"from\":" + JsonSerializer.Serialize(z.From) + ",\"seed\":" + z.Seed.ToString(CultureInfo.InvariantCulture) + ",\"quiet\":true,\"data\":" + full + "}";
                    PostZone();
                    return;
                }
            }
            catch (Exception e) when (e is JsonException or InvalidOperationException)
            {
            }
        }
        log.Write($"Zone {z.Area}: no route floor came, the drawn floor is used");
    }

    readonly record struct FmAnswer(string? Data, string? Partial, string? Error, string? Id = null, bool Matched = true);

        async Task FmWatchWildwood((string Area, uint Seed, int Level, uint Tile, string From) z, string id)
    {
        for (var tries = 0; tries < 45; tries++)
        {
            await Task.Delay(20000);
            if (zoneEntry is not { } here || here.Seed != z.Seed)
            {
                return;
            }
            var poll = await FmPoll(id, InstallId());
            if (poll is null)
            {
                continue;
            }
            try
            {
                var p = JsonDocument.Parse(poll).RootElement;

                var stillPartial = p.TryGetProperty("partial", out var pt) && pt.ValueKind == JsonValueKind.String && pt.GetString()!.Length > 0;
                if (!stillPartial && p.TryGetProperty("matched", out var mt) && mt.ValueKind == JsonValueKind.True && p.TryGetProperty("data", out var d) && d.ValueKind == JsonValueKind.Object
                    && FmShape(d.GetRawText(), null) is { } full)
                {
                    log.Write($"Zone {z.Area}: the missing rooms are in");
                    FmKeepPlan(z.Seed, full);
                    zoneData = full;
                    zoneMessage = "{\"type\":\"zone\",\"from\":" + JsonSerializer.Serialize(z.From) + ",\"seed\":" + z.Seed.ToString(CultureInfo.InvariantCulture) + ",\"quiet\":true,\"data\":" + full + "}";
                    PostZone();
                    return;
                }
            }
            catch (JsonException)
            {
            }
        }
    }

    async Task<FmAnswer> FmAsk((string Area, uint Seed, int Level, uint Tile, string From) z, (uint Seed, int W, int H)? size, string game = "poe1")
    {
        if (!Program.Official)
        {
            return new(null, null, Program.UnofficialLine);
        }
        var install = InstallId();

        var text = game == "poe2"
            ? await FmPost("fm/zone", new { install, version = Version, game, area = z.Area, lvl = z.Level, seed = z.Seed, tile = z.Tile, build = zoneBuild, road = 1 })
            : await FmPost("fm/zone", new { install, version = Version, area = z.Area, lvl = z.Level, seed = z.Seed, tile = z.Tile, w = size?.W, h = size?.H });
        if (text is null)
        {
            return new(null, null, "Our server can't be reached right now, so there's no zone plan");
        }
        try
        {
            var r = JsonDocument.Parse(text).RootElement;
            if (!r.TryGetProperty("ok", out var ok) || !ok.GetBoolean())
            {
                var why = r.TryGetProperty("error", out var e) ? e.GetString() ?? "" : "";
                if (why.Contains("Path of Exile 2", StringComparison.Ordinal))
                {
                    fm.Poe2 = false;
                    FmSave();
                    return new(null, null, "Path of Exile 2 zone plans aren't open for this account yet");
                }
                if (why.Contains("signed in", StringComparison.Ordinal) || why.Contains("invite", StringComparison.Ordinal))
                {
                    if (why.Contains("tester role", StringComparison.Ordinal))
                    {
                        fm.Beta = false;
                    }
                    else
                    {
                        fm.Joined = false;
                        _ = FmCheckAccount(true);
                    }
                    FmSave();
                    FmTellPage();
                    return new(null, null, FmSignInWord);
                }
                return new(null, null, "No plan for this zone: " + why);
            }
            if (r.GetProperty("status").GetString() == "done")
            {
                return new(r.GetProperty("data").GetRawText(), null, null);
            }
            if (r.TryGetProperty("online", out var on) && on.ValueKind == JsonValueKind.False)
            {
                fmOnline = false;
                FmTellPage();
                if (game == "poe2")
                {
                    return new(null, null, "Our Path of Exile 2 layout server is offline right now, so there's no zone plan");
                }
                return new(null, null, "Our layout server is offline right now, so there's no zone plan. The lab works as usual");
            }
            var id = r.GetProperty("id").GetString();
            for (var tries = 0; tries < 110; tries++)
            {
                await Task.Delay(tries < 10 ? 300 : 500);
                if (!FmSharing || zoneEntry is not { } still || still.Seed != z.Seed)
                {
                    return new(null, null, null);
                }
                var poll = await FmPoll(id!, install);
                if (poll is null)
                {
                    continue;
                }
                var p = JsonDocument.Parse(poll).RootElement;
                var status = p.GetProperty("status").GetString();
                if (status is "done" or "miss")
                {
                    var partial = p.TryGetProperty("partial", out var pt) && pt.ValueKind == JsonValueKind.String ? pt.GetString() : null;

                    var hit = p.TryGetProperty("matched", out var mh) && mh.ValueKind == JsonValueKind.True;
                    return p.TryGetProperty("data", out var d) && d.ValueKind == JsonValueKind.Object ? new(d.GetRawText(), partial, null, id, hit || partial is not null) : new(null, null, null);
                }
                if (status == "expired")
                {
                    break;
                }
            }
            return new(null, null, "The zone plan took too long to build. It's been noted for us to look at");
        }
        catch (Exception e) when (e is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            log.Write("First Mate Beta: the answer could not be read (" + e.Message + ")");
            return new(null, null, "The zone plan couldn't be read");
        }
    }

    static readonly HttpClient FmHttp = FmClient();

        static HttpClient FmClient()
    {
        var client = new HttpClient(new OfficialOnly(FastConnect.Handler()), true) { Timeout = TimeSpan.FromSeconds(15) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("LabMate/" + (typeof(MainForm).Assembly.GetName().Version?.ToString(3) ?? "0"));
        return client;
    }

    sealed class OfficialOnly(HttpMessageHandler inner) : DelegatingHandler(inner)
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Program.Official ? base.SendAsync(request, cancellationToken) : throw new HttpRequestException(Program.UnofficialLine);
    }

        async Task<string?> FmPost(string path, object body)
    {
        if (!Program.Official)
        {
            return null;
        }
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, feed.Api + path)
            {
                Content = new StringContent(JsonSerializer.Serialize(body), System.Text.Encoding.UTF8, "application/json"),
            };
            if (FmToken is { } token)
            {
                request.Headers.Add("x-fm-token", token);
            }
            request.Headers.UserAgent.ParseAdd("LabMate/" + Version);
            using var answer = await FmHttp.SendAsync(request);
            return await answer.Content.ReadAsStringAsync();
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException or InvalidOperationException)
        {
            log.Write("Could not send to " + path + ": " + e.Message);
            return null;
        }
    }

        async Task<string?> FmPoll(string id, string install)
    {
        if (!Program.Official)
        {
            return null;
        }
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, feed.Api + "fm/zone?id=" + Uri.EscapeDataString(id));
            request.Headers.Add("x-install", install);
            request.Headers.UserAgent.ParseAdd("LabMate/" + Version);
            using var answer = await FmHttp.SendAsync(request);
            return answer.IsSuccessStatusCode ? await answer.Content.ReadAsStringAsync() : null;
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException or InvalidOperationException)
        {
            return null;
        }
    }

        string? FmShape(string raw, string? partial, string game = "poe1")
    {
        try
        {
            var o = JsonNode.Parse(raw)!.AsObject();
            if (o["floor"] is null)
            {
                return null;
            }

            o["how"] = partial is null ? "" : partial.Contains("wildwood", StringComparison.OrdinalIgnoreCase) ? "all but the Wildwood clearings" : partial.Contains("betrayal", StringComparison.OrdinalIgnoreCase) ? "all but the Syndicate rooms" : "all but Alva's rooms";
            o["engine"] = "";
            o.Remove("setting");
            o["doorsUnsure"] = false;
            var exits = new JsonArray();
            var seen = new List<(string To, double X, double Y)>();
            foreach (var x in o["exits"]?.AsArray() ?? [])
            {
                var to = x?["to"]?.GetValue<string>() ?? "";
                double px = x?["x"]?.GetValue<double>() ?? 0, py = x?["y"]?.GetValue<double>() ?? 0;
                if (to.Length == 0 || seen.Any(s => s.To == to && Math.Abs(s.X - px) + Math.Abs(s.Y - py) < 120))
                {
                    continue;
                }
                seen.Add((to, px, py));
                exits.Add(new JsonObject
                {
                    ["n"] = x?["n"]?.GetValue<int>() ?? 0, ["kind"] = "Entrance", ["on"] = x?["on"]?.GetValue<bool>() ?? true, ["label"] = null, ["words"] = "", ["type"] = "",
                    ["x"] = px, ["y"] = py, ["to"] = to, ["toName"] = x?["name"]?.GetValue<string>() ?? "",
                });
            }
            o["exits"] = exits;
            var marks = new JsonArray();
            var n = 100;
            foreach (var p in o["pieces"]?.AsArray() ?? [])
            {
                var label = (p?["kind"]?.GetValue<string>() ?? "") switch { "waypoint" => "Waypoint", "shrine" => "Shrine", "sidearea" => "Vaal side area", "strongbox" => "Strongbox", _ => "" };
                if (label.Length > 0 && !marks.Any(m => m?["name"]?.GetValue<string>() == label))
                {
                    marks.Add(new JsonObject { ["n"] = n++, ["name"] = label, ["x"] = p?["x"]?.GetValue<double>() ?? 0, ["y"] = p?["y"]?.GetValue<double>() ?? 0 });
                }
            }
            if (o["marks"] is JsonArray own && own.Count > 0)
            {
                foreach (var extra in marks.ToArray())
                {
                    marks.Remove(extra);
                    if (!own.Any(m => m?["name"]?.GetValue<string>() == extra?["name"]?.GetValue<string>()))
                    {
                        own.Add(extra);
                    }
                }
            }
            else
            {
                o["marks"] = marks;
            }
            if (o["ways"] is JsonArray ways)
            {
                foreach (var w in ways)
                {
                    exits.Add(new JsonObject
                    {
                        ["n"] = w?["n"]?.GetValue<int>() ?? 0, ["kind"] = w?["kind"]?.GetValue<string>() ?? "Teleport", ["on"] = w?["on"]?.GetValue<bool>() ?? true, ["label"] = null,
                        ["words"] = w?["words"]?.GetValue<string>() ?? "", ["type"] = "", ["x"] = w?["x"]?.GetValue<double>() ?? 0, ["y"] = w?["y"]?.GetValue<double>() ?? 0, ["to"] = "", ["toName"] = "",
                    });
                }
            }
            o["starts"] ??= new JsonArray();
            return o.ToJsonString();
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException or FormatException)
        {
            log.Write("First Mate Beta: the zone plan could not be read (" + ex.Message + ")");
            return null;
        }
    }

        void FmProblemFlag(JsonElement message)
    {
        var kind = message.TryGetProperty("kind", out var k) ? k.GetString() ?? "" : "";
        if (!FmSharing || kind is not ("dot" or "exit" or "layout" or "other"))
        {
            return;
        }
        var words = message.TryGetProperty("words", out var w) ? (w.GetString() ?? "").Trim() : "";
        if (words.Length > 300)
        {
            words = words[..300];
        }
        var z = zoneEntry;
        ReportProblem("fm-layout-" + kind, $"Zone plan: {kind} in {z?.Area ?? hereArea}", new
        {
            area = z?.Area ?? hereArea ?? "",
            seed = z?.Seed ?? hereSeed,
            level = z?.Level ?? hereLevel,
            tile = z?.Tile,
            from = z?.From ?? cameFrom ?? "",
            game = z is null ? zoneGame : zoneEntryGame,
            words,
        }, $"{kind}|{z?.Seed ?? hereSeed}");
        log.Write($"Zone plan problem sent: {kind}, {z?.Area ?? hereArea}");
    }
}
