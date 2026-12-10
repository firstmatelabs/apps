// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Runtime.InteropServices;
using System.Text.Json;

namespace LabMate;

sealed partial class MainForm
{

    static readonly string[] FmGameNames = ["PathOfExile_x64Steam", "PathOfExileSteam", "PathOfExile_x64", "PathOfExile", "PathOfExile_x64_KG", "PathOfExile_KG", "PathOfExile_x64EGS", "PathOfExileEGS"];
    static string fmGameName = FmGameNames[0];

        static IntPtr FmGameWindow()
    {
        var w = FindWindowW("POEWindowClass", null);
        if (w != IntPtr.Zero)
        {
            return w;
        }
        foreach (var name in FmGameNames.Prepend(fmGameName).Distinct())
        {
            var found = System.Diagnostics.Process.GetProcessesByName(name);
            var window = IntPtr.Zero;
            foreach (var p in found)
            {
                try
                {
                    if (window == IntPtr.Zero && p.MainWindowHandle != IntPtr.Zero)
                    {
                        window = p.MainWindowHandle;
                    }
                }
                catch (Exception e) when (e is InvalidOperationException or System.ComponentModel.Win32Exception or NotSupportedException)
                {
                }
                finally
                {
                    p.Dispose();
                }
            }
            if (found.Length > 0)
            {
                fmGameName = name;
                return window;
            }
        }
        return IntPtr.Zero;
    }

        static bool FmGameRunning()
    {
        if (FindWindowW("POEWindowClass", null) != IntPtr.Zero)
        {
            return true;
        }
        foreach (var name in FmGameNames.Prepend(fmGameName).Distinct())
        {
            var found = System.Diagnostics.Process.GetProcessesByName(name);
            foreach (var p in found)
            {
                p.Dispose();
            }
            if (found.Length > 0)
            {
                fmGameName = name;
                return true;
            }
        }
        return false;
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    static extern IntPtr FindWindowW(string className, string? windowName);

        static bool FollowMessage(string type, JsonElement msg) => type is
        "fmarrow" or
        "track" or "followtune" or "roomfloor" or "trackstop"
        || (type == "overlay" && msg.TryGetProperty("character", out var ch) && ch.ValueKind == JsonValueKind.True);
}
