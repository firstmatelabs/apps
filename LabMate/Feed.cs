// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using Velopack;
using Velopack.Sources;

namespace LabMate;

sealed class Feed : IDisposable
{
    public const string Home = "https://labmate.gg/download/beta/";

    readonly string home, dailyFolder;
    readonly Action<string> log;
    readonly HttpClient http;
    readonly SemaphoreSlim gate = new(1, 1);

        public string Status => I18n.En(statusKey, statusVars);

        public string StatusPage => I18n.T(statusKey, statusVars);

    string statusKey = "app.feed.notchecked";
    (string Name, object? Value)[] statusVars = [];

    void SetStatus(string key, params (string Name, object? Value)[] vars)
    {
        statusKey = key;
        statusVars = vars;
    }
    public bool Online { get; private set; }
        public string? Waiting { get; private set; }
    public DateTime LastCheck { get; private set; }
        public TimeSpan? ClockOff { get; private set; }

        public string? FirstMark { get; set; }
    public Action? FirstMarkSent { get; set; }
        public volatile List<string>? DownloadIdsToSend;
        public bool DownloadFresh { get; set; }
    public Action<List<string>>? DownloadIdsSent { get; set; }
        public volatile string? DownloadWhy;
    public Action? DownloadWhySent { get; set; }

        public async Task SendDownloadNow()
    {
        if (!Program.Official)
        {
            return;
        }
        await gate.WaitAsync();
        try
        {
            var ids = DownloadIdsToSend;
            var why = DownloadWhy;
            var query = new List<string>();
            if (ids is { Count: > 0 })
            {
                query.Add("dl=" + string.Join(",", ids));
            }
            else if (why is not null && DownloadFresh)
            {
                query.Add("dlnone=" + why);
            }
            else
            {
                return;
            }
            if (DownloadFresh)
            {
                query.Add("fresh=1");
            }
            using var answer = await http.GetAsync(home + "daily/index.json?" + string.Join("&", query));
            answer.EnsureSuccessStatusCode();
            if (ids is { Count: > 0 })
            {
                DownloadIdsToSend = null;
                DownloadIdsSent?.Invoke(ids);
            }
            else
            {
                DownloadWhy = null;
                DownloadWhySent?.Invoke();
            }
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException)
        {

        }
        finally
        {
            gate.Release();
        }
    }

    public Feed(string home, string dailyFolder, string version, Action<string> log)
    {
        this.home = home.EndsWith('/') ? home : home + "/";
        this.dailyFolder = dailyFolder;
        this.log = log;
        http = FastConnect.Client(TimeSpan.FromSeconds(40));
        http.DefaultRequestHeaders.UserAgent.ParseAdd("LabMate/" + version);
    }

        public async Task<bool> GetDays(string wanted)
    {
        if (!Program.Official)
        {

            Online = false;
            SetStatus("app.feed.unofficial");
            return false;
        }
        await gate.WaitAsync();
        try
        {
            LastCheck = DateTime.UtcNow;
            var today = DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            var mark = FirstMark;
            var ids = DownloadIdsToSend;
            var why = ids is { Count: > 0 } || !DownloadFresh ? null : DownloadWhy;
            var query = new List<string>();
            if (mark is not null)
            {
                query.Add("first=" + mark);
            }
            if (ids is { Count: > 0 })
            {
                query.Add("dl=" + string.Join(",", ids));
                if (DownloadFresh && mark is null)
                {
                    query.Add("fresh=1");
                }
            }
            else if (why is not null)
            {
                query.Add("dlnone=" + why);
                query.Add("fresh=1");
            }
            using var answer = await http.GetAsync(home + "daily/index.json" + (query.Count == 0 ? "" : "?" + string.Join("&", query)));
            answer.EnsureSuccessStatusCode();
            if (mark is not null)
            {
                FirstMark = null;
                FirstMarkSent?.Invoke();
            }
            if (ids is { Count: > 0 })
            {
                DownloadIdsToSend = null;
                DownloadIdsSent?.Invoke(ids);
            }
            else if (why is not null)
            {
                DownloadWhy = null;
                DownloadWhySent?.Invoke();
            }
            if (answer.Headers.Date is { } siteTime)
            {
                ClockOff = DateTimeOffset.UtcNow - siteTime;
            }
            using var index = JsonDocument.Parse(await answer.Content.ReadAsStringAsync());
            var fresh = false;
            var held = 0;
            Directory.CreateDirectory(dailyFolder);
            foreach (var day in index.RootElement.GetProperty("days").EnumerateObject())
            {
                var date = day.Name;
                if (date.Length != 10 || !DateTime.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _) ||
                    (date != today && date != wanted))
                {
                    continue;
                }
                var file = Path.Combine(dailyFolder, date + ".json");
                var sha = day.Value.GetString() ?? "";
                if (File.Exists(file) && Sha(await File.ReadAllBytesAsync(file)) == sha)
                {
                    held++;
                    continue;
                }
                var bytes = await http.GetByteArrayAsync(home + "daily/" + date + ".json");
                if (Sha(bytes) != sha)
                {
                    log($"Lab file for {date} did not match the list; not used");
                    continue;
                }
                using (JsonDocument.Parse(bytes))
                {
                }
                await File.WriteAllBytesAsync(file, bytes);
                held++;
                fresh |= date == wanted;
                log($"Lab file for {date} downloaded");
            }
            Online = true;
            SetStatus(File.Exists(Path.Combine(dailyFolder, today + ".json")) ? "app.feed.ready" : "app.feed.notyet", ("time", DateTime.Now.ToString("HH:mm", CultureInfo.InvariantCulture)));
            return fresh;
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException or JsonException or IOException or UnauthorizedAccessException or KeyNotFoundException or InvalidOperationException)
        {
            Online = false;
            SetStatus("app.feed.offline", ("time", DateTime.Now.ToString("HH:mm", CultureInfo.InvariantCulture)));
            log("Lab files could not be fetched: " + e.Message);
            return false;
        }
        finally
        {
            gate.Release();
        }
    }

        public Action? BeforeUpdateExit { get; set; }

        public string? Channel { get; set; }

    UpdateManager Manager() => new(new SimpleWebSource(home, new FastConnect.Downloader()), Channel is null ? null : new UpdateOptions { ExplicitChannel = Channel });

    void ApplySilently(UpdateManager manager, VelopackAsset asset, string[]? restartArgs)
    {
        manager.WaitExitThenApplyUpdates(asset, silent: true, restart: true, restartArgs ?? []);
        try
        {
            BeforeUpdateExit?.Invoke();
        }
        catch (Exception e) when (e is InvalidOperationException or ObjectDisposedException)
        {
        }
        Environment.Exit(0);
    }

        public bool ApplyNow(string[]? restartArgs)
    {
        try
        {
            var manager = Manager();
            if (!manager.IsInstalled || manager.UpdatePendingRestart is not { } ready)
            {
                return false;
            }
            if (!Trusted(ready))
            {
                return false;
            }
            log($"Restarting into Lab Mate {ready.Version} (Restart now)");
            ApplySilently(manager, ready, restartArgs);
            return true;
        }
        catch (Exception e) when (e is not OutOfMemoryException)
        {
            log("Update failed: " + e.Message);
            return false;
        }
    }

    #pragma warning disable CS0649
    public Action<string>? Progress;
#pragma warning restore CS0649

    public async Task GetUpdate(Func<bool>? canApply = null, string[]? restartArgs = null)
    {
        if (!Program.Official)
        {
            Progress?.Invoke("notinstalled");
            return;
        }
        try
        {
            var manager = Manager();
            var asked = canApply;
            canApply = () => asked?.Invoke() == true && MayTry(Waiting ?? "");
            if (!manager.IsInstalled)
            {
                Progress?.Invoke("notinstalled");
                return;
            }
            Progress?.Invoke("check");

            var found = await manager.CheckForUpdatesAsync();
            if (found is null)
            {
                if (manager.UpdatePendingRestart is null)
                {
                    Progress?.Invoke("current");
                }
                if (manager.UpdatePendingRestart is { } ready)
                {
                    if (!Trusted(ready))
                    {
                        Progress?.Invoke("failed:The update was not signed by First Mate Labs, so it was left out");
                        return;
                    }
                    Waiting = ready.Version.ToString();
                    Progress?.Invoke("ready:" + Waiting);
                    if (canApply?.Invoke() == true)
                    {
                        log($"Restarting into Lab Mate {Waiting}");
                        ApplySilently(manager, ready, restartArgs);
                    }
                }
                return;
            }
            if (await Allowed(manager, found) is not { } allowed)
            {
                Progress?.Invoke("failed:The update was not signed by First Mate Labs, so it was left out");
                return;
            }
            found = allowed;
            Progress?.Invoke("download:0");
            await manager.DownloadUpdatesAsync(found, p => Progress?.Invoke("download:" + p));
            if (PackageFile(found.TargetFullRelease) is { } got)
            {
                FmUpdateTrust.Passed(got);
            }
            Waiting = found.TargetFullRelease.Version.ToString();
            Progress?.Invoke("ready:" + Waiting);
            if (canApply?.Invoke() == true)
            {
                log($"Lab Mate {Waiting} downloaded, restarting into it");
                ApplySilently(manager, found.TargetFullRelease, restartArgs);
                return;
            }
            log($"Lab Mate {Waiting} downloaded. It will be used the next time Lab Mate starts");
        }
        catch (Exception e) when (e is not OutOfMemoryException)
        {
            log("Update check failed: " + e.Message);
            Progress?.Invoke("failed:" + e.Message);
        }
    }

        async Task<UpdateInfo?> Allowed(UpdateManager manager, UpdateInfo found)
    {
        var full = found.TargetFullRelease;
        var why = found.IsDowngrade || (manager.CurrentVersion is { } now && full.Version <= now) ? "not newer than this copy"
            : full.Type != VelopackAssetType.Full ? "not a full package" : await SignedByUs(full);
        if (why is not null)
        {
            log("Update " + full.Version + " refused, nothing downloaded: " + why);
            return null;
        }
        log("Update " + full.Version + ": signed with our key");
        if (PackageFile(full) is { } file && File.Exists(file) && !FmUpdateTrust.DidPass(file))
        {
            Remove(file);
            if (File.Exists(file))
            {
                log("Update " + full.Version + " refused: an unchecked file is in the way");
                return null;
            }
        }
        foreach (var d in found.DeltasToTarget)
        {
            if (d.Type != VelopackAssetType.Delta || await SignedByUs(d) is not null)
            {
                log("Update " + full.Version + ": a small update is not signed, so the full package is used");
                return new UpdateInfo(full, false);
            }
        }
        return found;
    }

    async Task<string?> SignedByUs(VelopackAsset asset)
    {
        string? signature = null;
        try
        {
            signature = await http.GetStringAsync(home + Uri.EscapeDataString(asset.FileName) + ".sig.txt");
        }
        catch (HttpRequestException e) when (e.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
        }
        return FmUpdateTrust.Check(asset, Channel ?? "win", signature);
    }

        bool MayTry(string version)
    {
        try
        {
            var file = Path.Combine(AppContext.BaseDirectory, "..", "update-tries.txt");
            var was = File.Exists(file) && DateTime.UtcNow - File.GetLastWriteTimeUtc(file) < TimeSpan.FromHours(6) ? File.ReadAllText(file).Split(' ') : [];
            var tries = was.Length == 2 && was[0] == version && int.TryParse(was[1], out var n) ? n : 0;
            if (tries >= 2)
            {
                log($"Update {version} could not be put in twice: left for later");
                return false;
            }
            File.WriteAllText(file, $"{version} {tries + 1}");
            return true;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            log("Update not put in by itself, its tries can't be counted: " + e.Message);
            return false;
        }
    }

    static string? PackageFile(VelopackAsset asset) =>
        Directory.GetParent(AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar))?.FullName is { } root ? Path.Combine(root, "packages", Path.GetFileName(asset.FileName)) : null;

    static void Remove(string file)
    {
        try { File.Delete(file); } catch (IOException) { } catch (UnauthorizedAccessException) { }
    }

        bool Trusted(VelopackAsset asset)
    {
        if (PackageFile(asset) is not { } file || !File.Exists(file))
        {
            log("Update " + asset.Version + " not applied: its package was not found");
            return false;
        }
        if (FmUpdateTrust.DidPass(file))
        {
            return true;
        }
        log("Update " + asset.Version + " refused and deleted: it never passed the check");
        Remove(file);
        return false;
    }

        public string Api => new Uri(home).GetLeftPart(UriPartial.Authority) + "/api/";

        HttpRequestMessage Request(HttpMethod how, string path, object? body, string? signIn)
    {
        var request = new HttpRequestMessage(how, Api + path);
        if (body is not null)
        {
            request.Content = new StringContent(System.Text.Json.JsonSerializer.Serialize(body), System.Text.Encoding.UTF8, "application/json");
        }
        if (!string.IsNullOrEmpty(signIn))
        {
            request.Headers.Add("x-fm-token", signIn);
        }
        return request;
    }

        public async Task<bool> PostJson(string path, object body, string? signIn = null)
    {
        if (!Program.Official)
        {
            return false;
        }
        try
        {
            using var request = Request(HttpMethod.Post, path, body, signIn);
            using var answer = await http.SendAsync(request);
            return answer.IsSuccessStatusCode;
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException or InvalidOperationException)
        {
            log($"Could not send to {path}: " + e.Message);
            return false;
        }
    }

        public async Task<string?> PostText(string path, object body, string? signIn = null)
    {
        if (!Program.Official)
        {
            return null;
        }
        try
        {
            using var request = Request(HttpMethod.Post, path, body, signIn);
            using var cancel = new CancellationTokenSource(TimeSpan.FromSeconds(60));
            using var answer = await http.SendAsync(request, cancel.Token);
            var text = await answer.Content.ReadAsStringAsync(cancel.Token);
            if (!answer.IsSuccessStatusCode)
            {

                log($"{path}: the server answered {(int)answer.StatusCode}: " + Shorten(text));
            }
            return text;
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException or InvalidOperationException)
        {

            var why = e.Message;
            for (var inner = e.InnerException; inner is not null; inner = inner.InnerException)
            {
                why += " / " + inner.GetType().Name + ": " + inner.Message;
            }
            log($"Could not send to {path} ({Api}): " + why);
            return null;
        }
    }

    static string Shorten(string text)
    {
        var one = System.Text.RegularExpressions.Regex.Replace(text ?? "", @"\s+", " ").Trim();
        return one.Length > 200 ? one[..200] : one;
    }

        public async Task<string?> GetText(string path, string? signIn = null)
    {
        if (!Program.Official)
        {
            return null;
        }
        try
        {
            using var request = Request(HttpMethod.Get, path, null, signIn);
            using var answer = await http.SendAsync(request);
            return answer.IsSuccessStatusCode ? await answer.Content.ReadAsStringAsync() : null;
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException or InvalidOperationException)
        {
            return null;
        }
    }

    static string Sha(byte[] bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes));

    public void Dispose()
    {
        http.Dispose();
        gate.Dispose();
    }
}
