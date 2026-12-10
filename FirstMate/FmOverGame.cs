// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Runtime.InteropServices;

namespace LabMate;

static class FmOverGame
{
    [StructLayout(LayoutKind.Sequential)]
    struct Box { public int L, T, R, B; }

    [DllImport("user32.dll")] static extern IntPtr GetWindow(IntPtr w, uint cmd);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr w);
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr w);
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr w, out Box r);
    [DllImport("user32.dll", EntryPoint = "GetWindowLongW")] static extern int GetWindowLong(IntPtr w, int index);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr w, out uint pid);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr w, System.Text.StringBuilder name, int max);
    [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr w, int what, out int value, int size);

    internal static bool Any(IntPtr game, Rectangle g)
    {
        var name = new System.Text.StringBuilder(64);
        for (var w = GetWindow(game, 3); w != IntPtr.Zero; w = GetWindow(w, 3))
        {
            if (!IsWindowVisible(w) || IsIconic(w) || !GetWindowRect(w, out var r) || (GetWindowLong(w, -20) & 0x20) != 0
                || (DwmGetWindowAttribute(w, 14, out var cloaked, 4) == 0 && cloaked != 0))
            {
                continue;
            }
            var over = Rectangle.Intersect(g, Rectangle.FromLTRB(r.L, r.T, r.R, r.B));
            _ = GetWindowThreadProcessId(w, out var pid);
            if (over.Width < 32 || over.Height < 16 || pid == Environment.ProcessId)
            {
                continue;
            }
            _ = GetClassName(w, name, 64);
            if (name.ToString() is not ("Shell_TrayWnd" or "Shell_SecondaryTrayWnd" or "Progman" or "WorkerW"))
            {
                return true;
            }
        }
        return false;
    }
}
