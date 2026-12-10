// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
namespace LabMate;

sealed partial class MainForm
{
    bool loadingHide;
    DateTime loadingAt;
    System.Windows.Forms.Timer? loadingTimer;

        void LoadingLine(string line)
    {
        if (line.Contains("Got Instance Details from login server", StringComparison.Ordinal)
            || line.Contains("Connecting to instance server", StringComparison.Ordinal)
            || line.Contains("] Generating level ", StringComparison.Ordinal))
        {
            LoadingSet(true, "the log's zone change");
        }
        else if (line.Contains("[LOADING SCREEN] (", StringComparison.Ordinal) && line.Contains("Duration =", StringComparison.Ordinal))
        {
            LoadingSet(false, "the loading screen's end");
        }
        else if (line.Contains("] : You have entered ", StringComparison.Ordinal))
        {
            LoadingSet(false, "You have entered");
        }
    }

        bool LoadingHides => loadingHide;

    void LoadingSet(bool on, string why)
    {
        if (on)
        {

            loadingTimer ??= MakeLoadingTimer();
            loadingTimer.Stop();
            loadingTimer.Start();
        }
        else
        {
            loadingTimer?.Stop();
        }
        if (loadingHide == on)
        {
            return;
        }
        loadingHide = on;
        var secs = (DateTime.UtcNow - loadingAt).TotalSeconds;
        loadingAt = DateTime.UtcNow;
        log.Write(on ? $"Loading: hidden ({why})" : $"Loading: shown ({why}, {secs:0.0} s)");
        foreach (var f in new[] { cardOverlay, sideOverlay, badgeOverlay, warnOverlay, raceOverlay, clockOverlay, gemOverlay, gemChipOverlay, gemTagOverlay, gemMarksOverlay })
        {
            f?.PlaceNow();
        }
    }

    System.Windows.Forms.Timer MakeLoadingTimer()
    {
        var t = new System.Windows.Forms.Timer { Interval = 20000 };
        t.Tick += (_, _) => LoadingSet(false, "20 s safety, no end line came");
        FormClosed += (_, _) => t.Dispose();
        return t;
    }
}
