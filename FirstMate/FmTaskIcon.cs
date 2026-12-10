// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Runtime.InteropServices;

namespace LabMate;

sealed partial class MainForm
{
    [DllImport("shell32.dll", CharSet = CharSet.Unicode)] static extern void SHChangeNotify(int what, uint flags, string? a, IntPtr b);

    void FmTaskIcon()
    {
        var exe = Environment.ProcessPath ?? "";
        if (new DirectoryInfo(AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar)) is not { Name: "current", Parent: { } install })
        {
            return;
        }
        var ico = Path.Combine(root, "first-mate.ico");
        var th = new Thread(() =>
        {
            try
            {
                using (var from = typeof(MainForm).Assembly.GetManifestResourceStream("labmate.ico"))
                {
                    if (from is null)
                    {
                        return;
                    }
                    var bytes = new byte[from.Length];
                    from.ReadExactly(bytes);
                    if (!File.Exists(ico) || !File.ReadAllBytes(ico).AsSpan().SequenceEqual(bytes))
                    {
                        File.WriteAllBytes(ico, bytes);
                    }
                }
                var roaming = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                var links = new[] { Environment.GetFolderPath(Environment.SpecialFolder.Programs), Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
                    Path.Combine(roaming, @"Microsoft\Internet Explorer\Quick Launch\User Pinned\TaskBar") }
                    .Where(Directory.Exists).SelectMany(d => Directory.EnumerateFiles(d, "First Mate*.lnk")).ToList();
                if (links.Count == 0 || Type.GetTypeFromProgID("WScript.Shell") is not { } type || Activator.CreateInstance(type) is not { } made)
                {
                    return;
                }
                dynamic shell = made;
                var changed = 0;
                foreach (var file in links)
                {
                    dynamic link = shell.CreateShortcut(file);
                    string target = link.TargetPath, now = link.IconLocation;
                    if (!target.StartsWith(install.FullName + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) || now.Equals(ico + ",0", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }
                    link.IconLocation = ico + ",0";
                    link.Save();
                    changed++;
                    SHChangeNotify(0x2000, 0x0005, file, IntPtr.Zero);
                }
                SHChangeNotify(0x2000, 0x0005, exe, IntPtr.Zero);
                if (changed > 0)
                {
                    SHChangeNotify(0x08000000, 0, null, IntPtr.Zero);
                }
                log.Write($"Taskbar icon: {links.Count} shortcuts, {changed} changed");
            }
            catch (Exception e)
            {
                log.Write("Taskbar icon: " + e.GetType().Name + " " + e.Message);
            }
        }) { IsBackground = true, Name = "Taskbar icon" };
        th.SetApartmentState(ApartmentState.STA);
        th.Start();
    }
}
