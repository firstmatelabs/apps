// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
namespace LabMate;

sealed partial class MainForm
{
    DateTime? runStart;
    bool runDone, inLastRoom;
    int runTier;
    int fatePicksToSend;

    DateTime? runClockEnd;

    void RunStarted(DateTime local)
    {
        runStart = local;
        runDone = false;
        runTier = 0;
        runClockEnd = null;
        fontShrineDone = false;
        Post(new { type = "fontshrine", done = false });
        PostRunClock();
    }

        object RunClock() => new
    {
        start = runStart is { } s ? new DateTimeOffset(s).ToUnixTimeMilliseconds() : (long?)null,
        end = runClockEnd is { } e ? new DateTimeOffset(e).ToUnixTimeMilliseconds() : (long?)null,
        last = settings.LastRunSeconds,
    };

    void PostRunClock() => Post(new { type = "runclock", clock = RunClock() });

        void StopRunClock(DateTime end)
    {
        if (runStart is not { } start || runClockEnd is not null)
        {
            return;
        }
        runClockEnd = end;
        var seconds = (end - start).TotalSeconds;
        if (runTier > 0 && seconds is > 0 and < 4 * 3600)
        {
            settings.LastRunSeconds = (int)Math.Round(seconds);
            if (!catchingUp)
            {
                settings.Save(settingsFile);
            }
        }
        PostRunClock();
    }

    void RunArea(string area, DateTime local)
    {

        var t = area.StartsWith("1_", StringComparison.Ordinal) ? 1 : area.StartsWith("2_", StringComparison.Ordinal) ? 2
            : area.StartsWith("3_", StringComparison.Ordinal) ? 3 : area.StartsWith("EndGame_", StringComparison.Ordinal) ? 4 : 0;
        if (t > 0)
        {
            runTier = t;
        }

        inLastRoom = area.Contains("_Labyrinth_boss_", StringComparison.Ordinal) && area.Contains("_end", StringComparison.Ordinal);
        if (inLastRoom)
        {
            runDone = true;
            StopRunClock(local);
            if (!catchingUp)
            {
                ShowOverlay(null);
            }
        }
    }

        void RunEnded(DateTime? local)
    {
        if (runStart is not null)
        {
            StopRunClock(local ?? DateTime.Now);
        }
        var done = runDone;
        runDone = false;
        inLastRoom = false;
        if (runStart is not { } start)
        {
            return;
        }
        runStart = null;
        runClockEnd = null;
        PostRunClock();
        var minutes = ((local ?? DateTime.Now) - start).TotalMinutes;

        if (catchingUp || runTier == 0 || minutes < 0 || minutes > 240)
        {
            return;
        }
        var tier = runTier;
        _ = feed.PostJson("use", new { install = InstallId(), version = Version, kind = "lab", tier, minutes = Math.Round(minutes, 1), done });
        log.Write($"Lab run counted: tier {tier}, {minutes:0.0} minutes{(done ? ", finished" : "")}");
        if (done)
        {
            AfterRun();
        }
    }

        void FatePickCounted()
    {
        if (!catchingUp)
        {
            fatePicksToSend = Math.Min(fatePicksToSend + 1, 500);
        }
    }

    void SendFatePicks()
    {
        if (catchingUp || fatePicksToSend == 0)
        {
            return;
        }
        var n = fatePicksToSend;
        fatePicksToSend = 0;
        _ = feed.PostJson("use", new { install = InstallId(), version = Version, kind = "fates", n });
    }

        void AfterRun()
    {
        settings.RunsFinished++;
        var due = settings.RunsFinished == 1 || settings.RunsFinished % 10 == 0;
        var lastAsked = settings.RunAskedAt;
        if (due && (lastAsked is null || (DateTime.UtcNow - lastAsked.Value).TotalDays >= 7))
        {
            settings.RunAskedAt = DateTime.UtcNow;
            Post(new { type = "askrun" });
        }
        settings.Save(settingsFile);
    }
}
