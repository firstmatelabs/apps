// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Runtime.InteropServices;

namespace LabMate;

static class FmRecordings
{
    [DllImport("user32.dll")]
    static extern bool SetWindowDisplayAffinity(IntPtr window, uint affinity);

    static bool? hidden;

        internal static void Register(IntPtr window)
    {
        if (!CaptureGuard.Register(window))
        {
            _ = SetWindowDisplayAffinity(window, OverlayForm.HideFromPictures ? 0x11u : 0u);
        }
    }

        internal static void Sync(Action<string> log)
    {
        var hide = OverlayForm.HideFromPictures;
        if (CaptureGuard.Enabled || hidden == hide)
        {
            return;
        }
        hidden = hide;
        CaptureGuard.NoHide = !hide;
        foreach (var w in CaptureGuard.Registered)
        {
            _ = SetWindowDisplayAffinity(w, hide ? 0x11u : 0u);
        }
        log(hide ? "Overlay: left out of recordings; screen reads see the game beneath it" : "Overlay: shown in recordings; screen reads skip any spot an overlay covers");
    }
}
