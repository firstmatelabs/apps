// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
namespace LabMate;

sealed partial class MainForm
{
        static Rectangle GemCutListBox(Rectangle game)
    {
        var h = game.Height;
        var mid = game.Left + (game.Width / 2);
        return Rectangle.FromLTRB(mid - (int)(0.482 * h), game.Top + (int)(0.125 * h), mid - (int)(0.332 * h), game.Top + (int)(0.70 * h));
    }

        static int GemCutRoom(Rectangle game) => (int)Math.Round((GemCutFrame(game).Left - game.Left - (0.012 * game.Height)) * 1440.0 / game.Height);

        static Rectangle GemCutWarnBox(Rectangle game)
    {
        var h = game.Height;
        var mid = game.Left + (game.Width / 2);
        return Rectangle.FromLTRB(mid - (int)(0.335 * h), game.Top + (int)(0.065 * h), mid + (int)(0.335 * h), game.Top + (int)(0.855 * h));
    }

        void GemCutWarnLook(Rectangle g)
    {
        ScreenReadWith(GemCutWarnBox(g), b => FmScreenRead.Lines(b), lines =>
        {
            var all = string.Join(" ", (lines ?? []).Select(x => x.Text));
            var m = System.Text.RegularExpressions.Regex.Match(all, @"Level\s+(\d{1,2})\s+Uncut\s+Gem", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            var k = System.Text.RegularExpressions.Regex.Match(all, @"\b(Support|Skill|Spirit)\s+Gems\b", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if (!m.Success || !k.Success || GemWindow() != "gemcutting")
            {
                return;
            }
            var kind = char.ToUpperInvariant(k.Groups[1].Value[0]) + k.Groups[1].Value[1..].ToLowerInvariant() + " Gem";
            var n = int.Parse(m.Groups[1].Value);
            log.Write($"Skills: Gemcutting says a Level {n} Uncut {kind} is needed: his is lower");
            Post(new { type = "g3gemlow", kind, n });
        });
    }

    string gemCutSaid = "";

    void GemCutListLook()
    {
        if (GemWindow() != "gemcutting" || !ScreenGame(out var g))
        {
            return;
        }
        GemCutWarnLook(g);
        var h = g.Height;
        var box = GemCutListBox(g);
        var frTop = GemCutFrame(g).Top;
        var room = GemCutRoom(g);
        var sw = System.Diagnostics.Stopwatch.StartNew();
        ScreenReadWith(box, b => FmScreenRead.Lines(b), lines =>
        {
            var rows = new List<(string Name, int Y)>();
            foreach (var (text, r) in lines ?? [])
            {
                if (SkillCanon(text) is not { } n)
                {
                    continue;
                }
                rows.Add((n, (int)Math.Round((box.Top + r.Top + (r.Height / 2.0) - frTop) * 1440.0 / h)));
            }
            rows.Sort((a, b) => a.Y.CompareTo(b.Y));
            rows = [.. rows.Where((x, i) => i == 0 || x.Y - rows[i - 1].Y >= 20)];
            var say = $"{rows.Count} skills at {g.Width}x{h}, room left {room} of 1440: " + string.Join(", ", rows.Select(x => x.Name + " " + x.Y));
            if (say != gemCutSaid)
            {
                gemCutSaid = say;
                log.Write($"Skills overlay: Gemcutting's list read in {sw.ElapsedMilliseconds} ms, {say}");
            }
            if (GemWindow() == "gemcutting")
            {
                Post(new { type = "g3gemcut", names = rows.Select(x => x.Name), ys = rows.Select(x => x.Y), room });
            }
        });
    }
}
