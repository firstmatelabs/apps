// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Text.RegularExpressions;

namespace LabMate;

sealed partial class MainForm
{
    [GeneratedRegex(@"\] : [^\s:]+ \([^)]+\) is now level (?<n>\d+)")]
    private static partial Regex NewLevel();

    [GeneratedRegex(@"Generating level \d+ area ""(G[2-9]_|C_|P[1-9]_|Map|Hideout|Sanctum)")]
    private static partial Regex NewFar();

    bool newAsked, newPost;

    string NewFile => Path.Combine(root, "played-before.txt");

    void NewPlayerCheck()
    {
        if (newAsked || poe2Log is not { } two)
        {
            return;
        }
        newAsked = true;
        if (File.Exists(NewFile))
        {
            return;
        }
        var one = LogPath;
        var t = new Thread(() =>
        {
            var why = NewSeen(two, 12, true) ?? (File.Exists(one) && !string.Equals(one, two, StringComparison.OrdinalIgnoreCase) ? NewSeen(one, 20, false) : null);
            try
            {
                BeginInvoke(() =>
                {
                    if (why is not null)
                    {
                        NewPlayed(why);
                        return;
                    }
                    if (File.Exists(NewFile))
                    {
                        return;
                    }
                    log.Write("First-time player: nothing played before in the game's log, help on the first steps");
                    newPost = true;
                    NewPlayerPost();
                });
            }
            catch (InvalidOperationException)
            {

            }
        }) { IsBackground = true, Priority = ThreadPriority.BelowNormal };
        t.Start();
    }

        void NewPlayerPost()
    {
        GameSetRead();
        Post(new { type = "g3newplayer", on = newPost, walk = walkKeys.Length == 4 ? string.Join(" ", walkKeys.Select(k => ((Keys)k).ToString())) : "", map = MapKeyName });
    }

    void NewPlayed(string why)
    {
        if (File.Exists(NewFile))
        {
            return;
        }
        log.Write("First-time player: no, " + why);
        try
        {
            File.WriteAllText(NewFile, why);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {

        }
        if (newPost)
        {
            newPost = false;
            NewPlayerPost();
        }
    }

        static string? NewSeen(string path, int level, bool zones)
    {
        try
        {
            using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using var rd = new StreamReader(fs);
            while (rd.ReadLine() is { } l)
            {
                if (l.Contains(" is now level ", StringComparison.Ordinal) && NewLevel().Match(l) is { Success: true } m && int.TryParse(m.Groups["n"].Value, out var n) && n >= level)
                {
                    return "level " + n + (zones ? "" : " in Path of Exile 1");
                }
                if (zones && l.Contains("Generating level ", StringComparison.Ordinal) && NewFar().IsMatch(l))
                {
                    return "past Act 1";
                }
            }
            return null;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }
}
