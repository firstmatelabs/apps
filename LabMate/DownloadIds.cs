// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace LabMate;

static partial class DownloadIds
{
    [GeneratedRegex(@"^LabMate-Setup-([a-z0-9]{10})(?:\s?\(\d{1,3}\))?(?:\.(?:exe|zip))?$", RegexOptions.IgnoreCase)]
    private static partial Regex OurName();

        public static List<string> Find(IEnumerable<string> sent, Action<string>? log = null) => Look(sent, log).Ids;

        public static (List<string> Ids, string? Why) Look(IEnumerable<string> sent, Action<string>? log = null)
    {
        var found = new List<(string Id, DateTime At)>();
        var folders = new[] { DownloadsFolder(), DesktopFolder() }.Where(f => f is not null && Directory.Exists(f)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        if (folders.Count == 0)
        {
            return ([], "nofolder");
        }
        var failed = false;
        var alreadySent = false;
        var since = DateTime.UtcNow.AddDays(-30);
        var done = new HashSet<string>(sent, StringComparer.OrdinalIgnoreCase);
        foreach (var folder in folders)
        {
        try
        {
            foreach (var entry in Directory.EnumerateFileSystemEntries(folder!, "LabMate-Setup-*", SearchOption.TopDirectoryOnly))
            {
                var m = OurName().Match(Path.GetFileName(entry));
                if (!m.Success)
                {
                    continue;
                }
                var id = m.Groups[1].Value.ToLowerInvariant();
                var at = Directory.Exists(entry) ? Directory.GetCreationTimeUtc(entry) : File.GetLastWriteTimeUtc(entry);
                if (done.Contains(id))
                {
                    alreadySent = true;
                    continue;
                }
                if (at < since || found.Any(f => f.Id == id))
                {
                    continue;
                }
                found.Add((id, at));
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException)
        {
            failed = true;
            log?.Invoke("Download name check skipped: " + e.GetType().Name);
        }
        }
        var ids = found.OrderByDescending(f => f.At).Select(f => f.Id).Take(5).ToList();
        return (ids, ids.Count > 0 ? null : alreadySent ? "sent" : failed ? "error" : "none");
    }

    static string? DesktopFolder()
    {
        var desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
        return string.IsNullOrEmpty(desktop) ? null : desktop;
    }

    static readonly Guid DownloadsGuid = new("374DE290-123F-4565-9164-39C4925E467B");

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    static extern int SHGetKnownFolderPath(in Guid id, uint flags, IntPtr token, out IntPtr path);

        static string? DownloadsFolder()
    {
        try
        {
            if (SHGetKnownFolderPath(DownloadsGuid, 0, IntPtr.Zero, out var p) == 0)
            {
                try
                {
                    return Marshal.PtrToStringUni(p);
                }
                finally
                {
                    Marshal.FreeCoTaskMem(p);
                }
            }
        }
        catch (Exception e) when (e is DllNotFoundException or EntryPointNotFoundException)
        {
        }
        var profile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        return string.IsNullOrEmpty(profile) ? null : Path.Combine(profile, "Downloads");
    }
}
