// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
namespace LabMate;

sealed partial class MainForm
{
        bool FmUp => fmIn;

        const int FmMissMost = 3;

    bool FmTooLong => fm.MissDays > FmMissMost && FmToken is not null;

        void FmAnswered(bool yes)
    {
        if (yes)
        {
            if (fm.MissDays > 0)
            {
                fm.MissDays = 0;
                fm.MissDay = null;
                FmSave();
            }
            return;
        }
        var today = DateTime.Now.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        if (fm.MissDay == today)
        {
            return;
        }
        fm.MissDay = today;
        fm.MissDays++;
        FmSave();
        log.Write($"First Mate: no answer about the account, day {fm.MissDays} of {FmMissMost}");
        if (FmTooLong)
        {
            FmTellPage();
        }
    }

    Mutex? fmLockMark;

        void FmLockMark()
    {
        if (FmUp)
        {
            fmLockMark?.Dispose();
            fmLockMark = null;
            return;
        }
        try
        {
            fmLockMark ??= new Mutex(false, @"Local\FirstMateLabs.FirstMate.SignedOut");
        }
        catch (Exception e) when (e is UnauthorizedAccessException or IOException or WaitHandleCannotBeOpenedException)
        {
        }
    }

    partial void SayHeld(ref bool held) => held = !FmUp;

        void FmPlayed(string game)
    {
        if (fmIn && fm.LastGame != game)
        {
            fm.LastGame = game;
            FmSave();
        }
    }

    [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode, EntryPoint = "FindWindowExW")]
    static extern IntPtr FmNextWindow(IntPtr parent, IntPtr after, string className, string? title);

        void FmOpenGame()
    {
        var running = new HashSet<string>();
        for (var w = FmNextWindow(IntPtr.Zero, IntPtr.Zero, "POEWindowClass", null); w != IntPtr.Zero; w = FmNextWindow(IntPtr.Zero, w, "POEWindowClass", null))
        {
            if (FmWindowGame(w) is "poe1" or "poe2")
            {
                running.Add(FmWindowGame(w)!);
            }
        }
        if (running.Count == 0 && FmWindowGame(FmGameWindow()) is "poe1" or "poe2")
        {
            running.Add(FmWindowGame(FmGameWindow())!);
        }
        var last = fm.LastGame is "poe1" or "poe2" ? fm.LastGame : null;
        var (game, why) = running.Count == 1 ? (running.First(), "it is running")
            : running.Count == 2 ? (last ?? "poe2", "both are running")
            : last is not null ? (last, "played last")
            : FmOnlyPoe1() ? ("poe1", "the only one on this PC")
            : ("poe2", "nothing played yet");
        log.Write($"First Mate opens on {game}: {why}");
        Post(new { type = "fmopen", game });
    }

        bool FmOnlyPoe1()
    {
        if (!File.Exists(LogPath) && GameFinder.Find() is null)
        {
            return false;
        }
        foreach (var folder in Poe2Folders(out var told).Append(Path.GetDirectoryName(told) ?? ""))
        {
            try
            {
                if (folder.Length > 0 && Directory.Exists(folder) && (told is not null || File.Exists(Path.Combine(folder, "logs", "Client.txt")) || Directory.EnumerateFiles(folder, "PathOfExile*.exe").Any()))
                {
                    return false;
                }
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException)
            {
            }
        }
        return true;
    }
}
