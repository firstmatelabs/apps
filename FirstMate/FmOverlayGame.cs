// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Runtime.InteropServices;
using System.Text;

namespace LabMate;

sealed partial class MainForm
{
        volatile bool fmSelect1, fmSelect2;
    static readonly Dictionary<uint, (string? Game, long At)> fmWindowGames = [];

    void StartOverlayGame()
    {

        OverlayForm.OffGame = true;
        OverlayForm.HideOnlyWhenCovered = true;
        FmHoverStart();
        OverlayForm.Allowed = (form, window) =>
        {

            var why = FmOverlayWhyNot(form, window);
            if (why is not null)
            {
                fmOvWhy[form] = why;
                fmOvRuleWhys.Add(why);
            }
            else if (fmOvWhy.TryGetValue(form, out var was) && fmOvRuleWhys.Contains(was))
            {
                fmOvWhy.Remove(form);
            }
            return why is null;
        };
        StartOverlayManager();
    }

        void FmOverlaysBackOnGame()
    {
        foreach (var place in settings.OverlayPlaces.Values)
        {
            place.Off = false;
        }
        sideOverlay?.PutOnGame();
        settings.Save(settingsFile);
        log.Write("Overlays put back on the game");
    }

        partial void FateFrontAllowed(ref bool front) => front = front && FmPoe1Front();

        bool FmPoe1Front() => FmUp && !fmSelect1 && FmWindowGame(FateFront()) == "poe1";

        static string? FmWindowGame(IntPtr window)
    {
        if (window == IntPtr.Zero || FmWindowPid(window, out var pid) == 0 || pid == 0)
        {
            return null;
        }
        if (pid == Environment.ProcessId)
        {
            return "self";
        }
        var now = Environment.TickCount64;
        lock (fmWindowGames)
        {
            if (fmWindowGames.TryGetValue(pid, out var kept) && now - kept.At < 5000)
            {
                return kept.Game;
            }
        }
        string? game = null;
        var handle = FmOpenProcess(0x1000, false, pid);
        if (handle != IntPtr.Zero)
        {
            try
            {
                var text = new StringBuilder(1024);
                var size = text.Capacity;
                if (FmImageName(handle, 0, text, ref size))
                {
                    var path = text.ToString();
                    var name = Path.GetFileName(path);
                    if (name.StartsWith("PathOfExile", StringComparison.OrdinalIgnoreCase))
                    {
                        game = path.Replace(" ", "", StringComparison.Ordinal).Contains("PathOfExile2", StringComparison.OrdinalIgnoreCase) ? "poe2" : "poe1";
                    }
                }
            }
            finally
            {
                _ = FmCloseHandle(handle);
            }
        }
        lock (fmWindowGames)
        {
            if (fmWindowGames.Count > 64)
            {
                fmWindowGames.Clear();
            }
            fmWindowGames[pid] = (game, now);
        }
        return game;
    }

    [DllImport("user32.dll", EntryPoint = "GetWindowThreadProcessId")]
    static extern uint FmWindowPid(IntPtr window, out uint processId);

    [DllImport("kernel32.dll", EntryPoint = "OpenProcess")]
    static extern IntPtr FmOpenProcess(uint access, bool inherit, uint processId);

    [DllImport("kernel32.dll", EntryPoint = "QueryFullProcessImageNameW", CharSet = CharSet.Unicode)]
    [return: MarshalAs(UnmanagedType.Bool)]
    static extern bool FmImageName(IntPtr process, int flags, StringBuilder name, ref int size);

    [DllImport("kernel32.dll", EntryPoint = "CloseHandle")]
    [return: MarshalAs(UnmanagedType.Bool)]
    static extern bool FmCloseHandle(IntPtr handle);
}
