// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Drawing;

namespace LabMate;

sealed partial class MainForm
{
    bool plusWant;
    DateTime plusAt;
    string plusSaid = "";

    LookKind PlusMaybe(double every)
    {
        if (!plusWant || fmSelect2 || (DateTime.UtcNow - plusAt).TotalSeconds < every)
        {
            return LookKind.None;
        }
        plusAt = DateTime.UtcNow;
        return LookKind.Plus;
    }

    void ScreenPlusLook()
    {
        if (!ScreenGame(out var g))
        {
            return;
        }
        foreach (var box in FmPlus.Boxes(g))
        {
            ScreenReadWith(box, b => Task.FromResult(FmPlus.Read(b, g.Height)), r =>
            {
                if (r.On is not { } on)
                {
                    return;
                }
                var said = on ? "there, number " + (r.Digit switch { 0 => "unclear", 3 => "not 1 or 2", var n => n.ToString() }) : "not there";
                if (said != plusSaid)
                {
                    plusSaid = said;
                    log.Write($"Screen read: the game's + button {said} ({r.Why}) at {g.Width}x{g.Height}");
                }
                Post(new { type = "g2plus", on, digit = r.Digit });
            });
        }
    }
}
