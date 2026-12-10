// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Runtime.InteropServices;

namespace LabMate;

sealed partial class MainForm
{
    delegate void FrontEvent(IntPtr hook, uint ev, IntPtr hwnd, int obj, int child, uint thread, uint time);

    [DllImport("user32.dll")]
    static extern IntPtr SetWinEventHook(uint min, uint max, IntPtr mod, FrontEvent proc, uint pid, uint tid, uint flags);

    [DllImport("user32.dll")]
    static extern bool UnhookWinEvent(IntPtr hook);

    FrontEvent? frontProc;
    IntPtr frontHook;
    bool frontGameWas = true;

        void FrontHookOn()
    {
        if (frontHook != IntPtr.Zero || IsDisposed)
        {
            return;
        }
        frontProc = (_, _, hwnd, _, _, _, _) => FrontChanged(hwnd);
        frontHook = SetWinEventHook(3, 3, IntPtr.Zero, frontProc, 0, 0, 0);
        if (frontHook != IntPtr.Zero)
        {
            FormClosed += (_, _) => UnhookWinEvent(frontHook);
        }
    }

    void FrontChanged(IntPtr hwnd)
    {
        var game = FmWindowGame(hwnd) == "poe2";
        if (game == frontGameWas)
        {
            return;
        }
        frontGameWas = game;
        if (!game)
        {
            return;
        }
    }
}
