// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace LabMate;

public static partial class GameFinder
{
        public static string LogFile(string folder)
    {
        var kakao = Path.Combine(folder, "logs", "KakaoClient.txt");
        var plain = Path.Combine(folder, "logs", "Client.txt");
        return !File.Exists(plain) && File.Exists(kakao) ? kakao : plain;
    }

    public static bool Holds(string folder) => folder.Length > 0 && File.Exists(LogFile(folder));

    public static string? Find()
    {
        foreach (var folder in Candidates())
        {
            try
            {
                if (Holds(folder))
                {
                    return folder;
                }
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException)
            {
            }
        }
        return null;
    }

    static IEnumerable<string> Candidates()
    {
        string? fromRegistry = null;
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(@"Software\GrindingGearGames\Path of Exile");
            fromRegistry = key?.GetValue("InstallLocation") as string;
        }
        catch (Exception e) when (e is System.Security.SecurityException or UnauthorizedAccessException or IOException)
        {
        }
        if (!string.IsNullOrWhiteSpace(fromRegistry))
        {
            yield return fromRegistry.TrimEnd('\\');
        }
        var programs = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
        yield return Path.Combine(programs, "Grinding Gear Games", "Path of Exile");

        foreach (var epic in EpicInstalls())
        {
            yield return epic;
        }
        yield return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Epic Games", "PathOfExile");

        foreach (var drive in FixedDrives())
        {
            yield return Path.Combine(drive, "Kakaogames", "Path of Exile");
            yield return Path.Combine(drive, "Kakao Games", "Path of Exile");
            yield return Path.Combine(drive, "Daum Games", "Path of Exile");
        }
        var steam = Path.Combine(programs, "Steam");
        yield return Path.Combine(steam, "steamapps", "common", "Path of Exile");
        string list;
        try
        {
            list = File.ReadAllText(Path.Combine(steam, "steamapps", "libraryfolders.vdf"));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            yield break;
        }
        foreach (Match m in LibraryPath().Matches(list))
        {
            yield return Path.Combine(m.Groups[1].Value.Replace(@"\\", @"\"), "steamapps", "common", "Path of Exile");
        }
    }

        public static string? FromRunningGame(string? prefer = null)
    {
        string? first = null;
        foreach (var p in System.Diagnostics.Process.GetProcesses())
        {
            using (p)
            {
                if (!p.ProcessName.StartsWith("PathOfExile", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                var handle = OpenProcess(0x1000, false, p.Id);
                if (handle == IntPtr.Zero)
                {
                    continue;
                }
                try
                {
                    var buffer = new System.Text.StringBuilder(1024);
                    var size = buffer.Capacity;

                    if (QueryFullProcessImageName(handle, 0, buffer, ref size) && Path.GetDirectoryName(buffer.ToString()) is { } folder
                        && !folder.Replace(" ", "", StringComparison.Ordinal).Contains("PathofExile2", StringComparison.OrdinalIgnoreCase) && Holds(folder))
                    {

                        if (prefer is not null && string.Equals(folder.TrimEnd('\\'), prefer.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase))
                        {
                            return folder;
                        }
                        first ??= folder;
                    }
                }
                finally
                {
                    CloseHandle(handle);
                }
            }
        }
        return first;
    }

        public static bool GameElevatedOverUs()
    {
        if ((DateTime.UtcNow - elevatedAt).TotalSeconds < 10)
        {
            return elevated;
        }
        elevatedAt = DateTime.UtcNow;
        elevated = ElevatedNow();
        return elevated;
    }

    static DateTime elevatedAt;
    static bool elevated;

    static bool ElevatedNow()
    {
        try
        {
            using var me = System.Security.Principal.WindowsIdentity.GetCurrent();
            if (new System.Security.Principal.WindowsPrincipal(me).IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator))
            {
                return false;
            }
        }
        catch (System.Security.SecurityException)
        {
        }
        foreach (var p in System.Diagnostics.Process.GetProcesses())
        {
            using (p)
            {
                if (!p.ProcessName.StartsWith("PathOfExile", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                var handle = OpenProcess(0x1000, false, p.Id);
                if (handle == IntPtr.Zero)
                {
                    continue;
                }
                try
                {
                    if (!OpenProcessToken(handle, 0x0008, out var token))
                    {
                        return System.Runtime.InteropServices.Marshal.GetLastWin32Error() == 5;
                    }
                    CloseHandle(token);
                }
                finally
                {
                    CloseHandle(handle);
                }
            }
        }
        return false;
    }

    [System.Runtime.InteropServices.DllImport("advapi32.dll", SetLastError = true)]
    static extern bool OpenProcessToken(IntPtr process, int access, out IntPtr token);

    [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
    static extern IntPtr OpenProcess(int access, bool inherit, int id);

    [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true, CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
    static extern bool QueryFullProcessImageName(IntPtr process, int flags, System.Text.StringBuilder name, ref int size);

    [System.Runtime.InteropServices.DllImport("kernel32.dll")]
    static extern bool CloseHandle(IntPtr handle);

        static List<string> EpicInstalls()
    {
        var list = new List<string>();
        try
        {
            var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Epic", "EpicGamesLauncher", "Data", "Manifests");
            if (!Directory.Exists(folder))
            {
                return list;
            }
            foreach (var file in Directory.GetFiles(folder, "*.item"))
            {
                try
                {
                    using var doc = System.Text.Json.JsonDocument.Parse(File.ReadAllText(file));
                    var root = doc.RootElement;
                    var name = root.TryGetProperty("DisplayName", out var n) ? n.GetString() ?? "" : "";
                    if (name.StartsWith("Path of Exile", StringComparison.OrdinalIgnoreCase) && !name.Contains('2', StringComparison.Ordinal)
                        && root.TryGetProperty("InstallLocation", out var at) && at.GetString() is { Length: > 0 } where)
                    {
                        list.Add(where.TrimEnd('\\', '/'));
                    }
                }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException or System.Text.Json.JsonException)
                {
                }
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
        }
        return list;
    }

    static IEnumerable<string> FixedDrives()
    {
        var list = new List<string>();
        try
        {
            foreach (var d in DriveInfo.GetDrives())
            {
                if (d.DriveType == DriveType.Fixed && d.IsReady)
                {
                    list.Add(d.RootDirectory.FullName);
                }
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
        }
        return list;
    }

    [GeneratedRegex("\"path\"\\s+\"([^\"]+)\"")]
    private static partial Regex LibraryPath();
}
