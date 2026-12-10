// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Drawing;
using System.Runtime.InteropServices;

namespace LabMate;

sealed partial class MainForm
{
    bool grabOne;
    string? grabSaid;
    int grabFails, grabCount;
    double grabSum, grabMost;
    DateTime grabSince = DateTime.UtcNow, grabOffUntil, grabAskedAt;

    bool LookOneFrame()
    {
        if ((DateTime.UtcNow - grabAskedAt).TotalSeconds < 20 && DateTime.UtcNow >= grabOffUntil)
        {
            return grabOne;
        }
        var gain = HdrGain();
        bool on;
        try
        {
            on = gain > 1 || (ScreenGame(out var g) && Screen.FromRectangle(g).DeviceName is var n && FmHdr.Read().Any(x => x.Screen == n && x.On));
        }
        catch (Exception e) when (e is ExternalException or ArgumentException)
        {
            on = true;
        }
        var one = DateTime.UtcNow >= grabOffUntil && !on;
        var say = one ? "Look: one frame a press, everything cut from it" : "Look: the older small grabs (" + (DateTime.UtcNow < grabOffUntil ? "the one frame failed 5 times running" : "an HDR screen") + ")";
        if (say != grabSaid)
        {
            log.Write(grabSaid = say);
        }
        (grabOne, grabAskedAt) = (one, DateTime.UtcNow);
        return one;
    }

    void LookOneDone(bool one, double ms, string why)
    {
        if (!one)
        {
            return;
        }
        if (ms <= 0)
        {
            log.Write("Look: no frame (" + why + "), this look skipped");
            if (++grabFails >= 5)
            {
                (grabFails, grabOffUntil) = (0, DateTime.UtcNow.AddMinutes(5));
            }
            return;
        }
        grabFails = 0;
        grabCount++;
        grabSum += ms;
        grabMost = Math.Max(grabMost, ms);
        if ((DateTime.UtcNow - grabSince).TotalSeconds >= 60)
        {
            log.Write($"Look: one frame, {grabCount} times, {grabSum / grabCount:0.0} ms each, slowest {grabMost:0.0}");
            (grabCount, grabSum, grabMost, grabSince) = (0, 0, 0, DateTime.UtcNow);
        }
    }

}
