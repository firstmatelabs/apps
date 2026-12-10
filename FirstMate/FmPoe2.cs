// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace LabMate;

sealed partial class MainForm
{
    [GeneratedRegex(@"^\S+ \S+ \d+ ([0-9a-f]{6,16}) \[DEBUG Client \d+\] Generating level (\d+) area ""([^""]+)"" with seed (\d+)$")]
    private static partial Regex Fm2ZoneMade();

        string zoneGame = "poe1";
    string fmView = "poe2";
    bool poe2Tail;
        string zoneEntryGame = "poe1";
    string? zoneBuild, here2Area, cameFrom2, poe2Log;
    (string Area, uint Seed, int Level, string Build)? zonePending2;
    FileStream? log2File;
    readonly StringBuilder carry2 = new();

    readonly byte[] read2Bytes = new byte[65536];
    readonly char[] read2Chars = new char[Encoding.UTF8.GetMaxCharCount(65536)];
    readonly Decoder read2Text = Encoding.UTF8.GetDecoder();
    readonly System.Windows.Forms.Timer poe2Timer = new() { Interval = 500 };
    DateTime poe2Looked = DateTime.MinValue, poe2Asked = DateTime.UtcNow;

    void StartPoe2()
    {
        poe2Timer.Tick += (_, _) => ReadPoe2Log();
        poe2Timer.Start();
        FormClosed += (_, _) =>
        {
            poe2Timer.Dispose();
            log2File?.Dispose();
        };
    }

    void ClosePoe2Log()
    {
        log2File?.Dispose();
        log2File = null;
        carry2.Clear();
        read2Text.Reset();
        poe2Looked = DateTime.MinValue;
    }

        static string? FindPoe2Log()
    {
        var folders = Poe2Folders(out var toldLog);
        return toldLog ?? folders.Select(f =>
        {
            try { return Path.Combine(f, "logs", "Client.txt"); }
            catch (ArgumentException) { return ""; }
        }).FirstOrDefault(f => f.Length > 0 && File.Exists(f));
    }

        static List<string> Poe2Folders(out string? toldLog)
    {
        toldLog = null;
        var folders = new List<string>();

        try
        {
            var told = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FirstMateBeta", "data", "poe2-log.txt");
            if (!File.Exists(told))
            {
                told = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FirstMateData", "poe2-log.txt");
            }
            if (File.Exists(told))
            {
                var line = File.ReadAllText(told).Trim().Trim('"');
                if (line.EndsWith("Client.txt", StringComparison.OrdinalIgnoreCase) && File.Exists(line))
                {
                    toldLog = line;
                    return folders;
                }
                if (line.Length > 0)
                {
                    folders.Add(line);
                    folders.Add(Path.GetDirectoryName(line.TrimEnd('\\', '/')) ?? line);
                }
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
        }
        foreach (var proc in System.Diagnostics.Process.GetProcesses())
        {
            try
            {
                if (proc.ProcessName.StartsWith("PathOfExile", StringComparison.OrdinalIgnoreCase)
                    && proc.MainWindowTitle.Contains("Path of Exile 2", StringComparison.OrdinalIgnoreCase)
                    && proc.MainModule?.FileName is { } exe)
                {
                    folders.Add(Path.GetDirectoryName(exe)!);
                }
            }
            catch (Exception e) when (e is System.ComponentModel.Win32Exception or InvalidOperationException or UnauthorizedAccessException)
            {
            }
            finally
            {
                proc.Dispose();
            }
        }
        foreach (var hive in new[] { Microsoft.Win32.Registry.CurrentUser, Microsoft.Win32.Registry.LocalMachine })
        {
            try
            {
                using (var ggg = hive.OpenSubKey(@"Software\GrindingGearGames\Path of Exile 2"))
                {
                    if (ggg?.GetValue("InstallLocation") is string at && at.Length > 0)
                    {
                        folders.Add(at);
                    }
                }
                foreach (var un in new[] { @"Software\Microsoft\Windows\CurrentVersion\Uninstall", @"Software\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall" })
                {
                    using var list = hive.OpenSubKey(un);
                    if (list is null)
                    {
                        continue;
                    }
                    foreach (var name in list.GetSubKeyNames())
                    {
                        using var app = list.OpenSubKey(name);
                        if (app?.GetValue("DisplayName") is string shown && shown.StartsWith("Path of Exile 2", StringComparison.OrdinalIgnoreCase)
                            && app.GetValue("InstallLocation") is string place && place.Length > 0)
                        {
                            folders.Add(place.Trim('"'));
                        }
                    }
                }
            }
            catch (Exception e) when (e is System.Security.SecurityException or IOException or UnauthorizedAccessException)
            {
            }
        }
        var programs86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
        var steamRoots = new List<string>();
        try
        {
            if (Microsoft.Win32.Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam", "SteamPath", null) is string path && path.Length > 0)
            {
                steamRoots.Add(path.Replace('/', '\\'));
            }
        }
        catch (Exception e) when (e is System.Security.SecurityException or IOException or UnauthorizedAccessException)
        {
        }
        steamRoots.Add(Path.Combine(programs86, "Steam"));
        foreach (var root in steamRoots.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            folders.Add(Path.Combine(root, "steamapps", "common", "Path of Exile 2"));
            try
            {
                var vdf = Path.Combine(root, "steamapps", "libraryfolders.vdf");
                if (File.Exists(vdf))
                {
                    foreach (Match m in Regex.Matches(File.ReadAllText(vdf), "\"path\"\\s+\"([^\"]+)\""))
                    {
                        folders.Add(Path.Combine(m.Groups[1].Value.Replace(@"\\", @"\"), "steamapps", "common", "Path of Exile 2"));
                    }
                }
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
            }
        }
        folders.Add(Path.Combine(programs86, "Grinding Gear Games", "Path of Exile 2"));
        var programs = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
        folders.Add(Path.Combine(programs, "Grinding Gear Games", "Path of Exile 2"));
        folders.Add(Path.Combine(programs, "Epic Games", "PathOfExile2"));

        try
        {
            var epic = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Epic", "EpicGamesLauncher", "Data", "Manifests");
            if (Directory.Exists(epic))
            {
                foreach (var file in Directory.EnumerateFiles(epic, "*.item"))
                {
                    var text = File.ReadAllText(file);
                    if (Regex.IsMatch(text, "\"DisplayName\"\\s*:\\s*\"Path of Exile 2", RegexOptions.IgnoreCase)
                        && Regex.Match(text, "\"InstallLocation\"\\s*:\\s*\"([^\"]+)\"") is { Success: true } at)
                    {
                        folders.Add(at.Groups[1].Value.Replace(@"\\", @"\"));
                    }
                }
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
        }

        foreach (var ggg in new[] { Path.Combine(programs86, "Grinding Gear Games"), Path.Combine(programs, "Grinding Gear Games") })
        {
            try
            {
                if (Directory.Exists(ggg))
                {
                    folders.AddRange(Directory.GetDirectories(ggg, "Path of Exile 2*"));
                }
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
            }
        }
        foreach (var drive in DriveInfo.GetDrives())
        {
            try
            {
                if (drive.DriveType == DriveType.Fixed && drive.IsReady)
                {
                    folders.Add(Path.Combine(drive.RootDirectory.FullName, "Path of Exile 2"));
                    folders.Add(Path.Combine(drive.RootDirectory.FullName, "Games", "Path of Exile 2"));
                    folders.Add(Path.Combine(drive.RootDirectory.FullName, "Grinding Gear Games", "Path of Exile 2"));
                }
            }
            catch (IOException)
            {
            }
        }
        return folders;
    }

        partial void ExtraChecks(List<SetupCheck> list)
    {
        if (fmView == "poe1")
        {
            SelfChecks(list);
            return;
        }
        list.RemoveAll(c => c.Id is "game" or "log" or "lab" or "fates" or "stale" or "options");
        var found = Poe2LogNow();
        var folder = found is null ? null : Path.GetDirectoryName(Path.GetDirectoryName(found));
        list.Insert(0, folder is not null
            ? new SetupCheck("game2", "Path of Exile 2", "ok", "Found in " + folder)
            : new SetupCheck("game2", "Path of Exile 2", "fail", "Not found yet. Start Path of Exile 2 once"));
        list.Insert(1, found is not null
            ? new SetupCheck("log2", "Game log", "ok", "Client.txt found")
            : new SetupCheck("log2", "Game log", "fail", "Client.txt not found yet. The game makes it the first time it starts"));
        SelfChecks(list);
    }

    string? poe2LogSeen;
    DateTime poe2LogSeenAt = DateTime.MinValue;

        string? Poe2LogNow()
    {
        if (poe2Log is not null && File.Exists(poe2Log))
        {
            return poe2Log;
        }
        if ((DateTime.UtcNow - poe2LogSeenAt).TotalSeconds >= 15)
        {
            poe2LogSeenAt = DateTime.UtcNow;
            poe2LogSeen = FindPoe2Log();
        }
        return poe2LogSeen;
    }

        void FmDevGame()
    {
        var found = Poe2LogNow();
        var folder = found is null ? null : Path.GetDirectoryName(Path.GetDirectoryName(found));
        Post(new { type = "fmdevgame", folder, log = found is not null });
        FmDevOff(true);
    }

    bool? fmDevOffTold;

        void FmDevOff(bool always)
    {
        var off = settings.OverlayPlaces.Values.Any(p => p.Off);
        if (always || off != fmDevOffTold)
        {
            fmDevOffTold = off;
            Post(new { type = "fmdevoff", off });
        }
    }

    void ReadPoe2Log()
    {

        if ((DateTime.UtcNow - poe2Asked).TotalMinutes > (fm.MissDays > 0 ? 1 : 30))
        {
            poe2Asked = DateTime.UtcNow;
            _ = FmCheckAccount(true);
        }
        var open = fm.Poe2 && FmSharing;
        if (!open)
        {

            if (log2File is not null || zoneEntryGame == "poe2" && zoneEntry is not null)
            {
                ClosePoe2Log();
                zonePending2 = null;
                if (zoneGame == "poe2")
                {
                    zoneGame = "poe1";
                }
                if (zoneEntryGame == "poe2" && zoneEntry is not null)
                {
                    zoneEntryGame = "poe1";
                    ClearZone("The zone plan appears when you enter a zone");
                }
            }
            return;
        }
        if (log2File is null)
        {
            if ((DateTime.UtcNow - poe2Looked).TotalSeconds < 15)
            {
                return;
            }
            poe2Looked = DateTime.UtcNow;
            poe2Log ??= FindPoe2Log();
            if (poe2Log is null || !File.Exists(poe2Log))
            {
                poe2Log = null;
                return;
            }
            try
            {
                log2File = new FileStream(poe2Log, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                StartSplits2(poe2Log);
                FmDevGame();
                carry2.Clear();
                read2Text.Reset();
                var from = Math.Max(0, log2File.Length - 400_000);

                var lively = (DateTime.UtcNow - File.GetLastWriteTimeUtc(poe2Log)).TotalHours < 12
                    && (!File.Exists(LogPath) || File.GetLastWriteTimeUtc(poe2Log) >= File.GetLastWriteTimeUtc(LogPath));
                if (lively)
                {
                    log2File.Seek(from, SeekOrigin.Begin);
                    var tail = new byte[log2File.Length - from];
                    log2File.ReadExactly(tail);
                    var all = Encoding.UTF8.GetString(tail).Split('\n');
                    Char2FromTail(all);
                    Planner2FromTail(all);
                    var last = Array.FindLastIndex(all, l => l.Contains("Generating level ", StringComparison.Ordinal));

                    var before = last > 0 ? Array.FindLastIndex(all, last - 1, l => l.Contains("Generating level ", StringComparison.Ordinal)) : -1;
                    here2Area = before >= 0 && Fm2ZoneMade().Match(all[before].TrimEnd('\r')) is { Success: true } was ? was.Groups[3].Value : null;
                    if (before >= 0 && all.Skip(before + 1).Take(last - before - 1).Any(l => l.Contains("***** LOG FILE OPENING *****", StringComparison.Ordinal)
                        || (l.Contains("Async connecting to", StringComparison.Ordinal) && l.Contains("login.pathofexile", StringComparison.OrdinalIgnoreCase))))
                    {
                        here2Area = null;
                    }
                    poe2Tail = true;
                    foreach (var l in last < 0 ? [] : all.Skip(last))
                    {
                        Poe2Line(l.TrimEnd('\r'));
                    }
                    poe2Tail = false;
                    Guide2Said(all);
                }
                else
                {
                    log2File.Seek(0, SeekOrigin.End);
                }
                GameSetRead();
                NewPlayerCheck();
                UiScaleCheck();
                log.Write("Path of Exile 2's log is being followed" + (lively ? (zoneGame == "poe2" && zoneEntry is { } e ? $": in {e.Area}" : ": not in a zone") : ""));
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                log2File?.Dispose();
                log2File = null;
            }
            return;
        }
        try
        {
            var length = log2File.Length;
            if (length < log2File.Position)
            {
                log2File.Seek(0, SeekOrigin.Begin);
                carry2.Clear();
                read2Text.Reset();
            }
            if (length == log2File.Position)
            {
                return;
            }
            int n;
            while ((n = log2File.Read(read2Bytes, 0, read2Bytes.Length)) > 0)
            {
                carry2.Append(read2Chars, 0, read2Text.GetChars(read2Bytes, 0, n, read2Chars, 0));
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ObjectDisposedException)
        {
            ClosePoe2Log();
            return;
        }
        var text = carry2.ToString();
        var cut = text.LastIndexOf('\n');
        if (cut < 0)
        {
            return;
        }
        carry2.Clear();
        carry2.Append(text[(cut + 1)..]);
        foreach (var l in text[..cut].Split('\n'))
        {
            Poe2Line(l.TrimEnd('\r'));
        }
    }

        static readonly HashSet<string> Fm2TownsBuilt = new(StringComparer.Ordinal) { "G1_town", "G2_town", "G3_town", "G4_town" };

    void Poe2Line(string line)
    {

        if (line.Contains("Closing game gracefully", StringComparison.Ordinal))
        {
            here2Area = null;
            zonePending2 = null;
            if (zoneGame == "poe2")
            {
                zoneEntry = null;
                ClearZone("Waiting for a zone");
            }
            return;
        }
        ReportOthers(line);
        Char2Line(line);
        Guide2Line(line);
        if (!poe2Tail)
        {
            WhisperLine(line, "poe2");
        }
        FmSplit2Line(line);
        ScreenReadLogLine(line);
        if (line.Contains("***** LOG FILE OPENING *****", StringComparison.Ordinal)
            || (line.Contains("Async connecting to", StringComparison.Ordinal) && line.Contains("login.pathofexile", StringComparison.OrdinalIgnoreCase))
            || line.Contains("Abnormal disconnect", StringComparison.Ordinal))
        {
            fmSelect2 = true;
            zonePending2 = null;
            here2Area = null;
            if (zoneGame == "poe2")
            {
                ClearZone("At character select. The zone plan appears when you enter a zone");
            }
            return;
        }
        var m = Fm2ZoneMade().Match(line);
        if (m.Success && uint.TryParse(m.Groups[4].Value, CultureInfo.InvariantCulture, out var seed) && int.TryParse(m.Groups[2].Value, CultureInfo.InvariantCulture, out var level))
        {
            var area = m.Groups[3].Value;
            fmSelect2 = false;

            if (here2Area != area)
            {
                cameFrom2 = here2Area;
            }
            here2Area = area;
            zoneGame = "poe2";
            if (!poe2Tail)
            {
                FmPlayed("poe2");
            }
            zonePending = null;
            zonePending2 = null;

            BossBarZone(area);
            Post(new { type = "area", area, from = cameFrom2, game = "poe2", seed, level, live = !poe2Tail });
            StepAsideZone();
            if (!catchingUp) { PlayPathOut(); PlayFirst("zone"); PlayNote("zone", new { g = 2, area, seed, lvl = level, from = cameFrom2 ?? "", cls = char2Class }); }
            if (!catchingUp) { _ = GuideAsk(); }

            if (Fm2TownsBuilt.Contains(area) || (seed > 1 && !area.Contains("town", StringComparison.OrdinalIgnoreCase) && !area.Contains("hideout", StringComparison.OrdinalIgnoreCase)))
            {
                zonePending2 = (area, seed, level, m.Groups[1].Value);
            }
            else
            {
                ClearZone("In a town or hideout. The zone plan appears when you enter a zone");
            }
            return;
        }
        if (zonePending2 is { } z && zoneGame == "poe2" && FmZoneTile().Match(line) is { Success: true } hash
            && uint.TryParse(hash.Groups[1].Value, CultureInfo.InvariantCulture, out var tile))
        {
            zonePending2 = null;
            zoneBuild = z.Build;
            zoneEntry = (z.Area, z.Seed, z.Level, tile, cameFrom2 ?? "");
            zoneEntryGame = "poe2";
            zoneShown = 0;
        }
    }
}
