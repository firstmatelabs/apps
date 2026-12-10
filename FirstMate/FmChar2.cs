// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Globalization;
using System.Text.RegularExpressions;

namespace LabMate;

sealed partial class MainForm
{
    [GeneratedRegex(@"\] : (?<name>[^\s:]+) \((?<cls>[^)]+)\) is now level (?<lvl>\d+)")]
    private static partial Regex Char2LevelLine();

    string? char2Name;
    int char2Level;

        bool char2Open = true;

    void Char2Line(string line)
    {

        if (line.Contains("***** LOG FILE OPENING *****", StringComparison.Ordinal)
            || (line.Contains("Async connecting to", StringComparison.Ordinal) && line.Contains("login.pathofexile", StringComparison.OrdinalIgnoreCase)))
        {
            char2Open = true;
            char2LoginZone = false;
            char2ListNames = [];
            char2Source = "";
            if (char2Sure && !poe2Tail)
            {
                char2Sure = false;
                Char2Post(false);
            }
            return;
        }
        if (Fm2ZoneMade().Match(line) is { Success: true } zm)
        {
            Char2ZoneCheck(zm.Groups[3].Value, poe2Tail);
        }
        if (line.Contains(" is now level ", StringComparison.Ordinal) && Char2LevelLine().Match(line) is { Success: true } lv
            && int.TryParse(lv.Groups["lvl"].Value, CultureInfo.InvariantCulture, out var level))
        {
            var who = lv.Groups["name"].Value;
            NameMet(who);
            if (poe2Tail && char2KeptAt > DateTime.MinValue && Char2LineTime(line) <= char2KeptAt)
            {
                return;
            }
            if (!string.IsNullOrEmpty(char2Name) && who != char2Name && !char2Open && !string.Equals(who, char2Name, StringComparison.OrdinalIgnoreCase) && !Char2LogOverScreen(who))
            {
                return;
            }
            if (who == char2Name && char2Source.Length > 0 && !poe2Tail && (level != char2Level + 1 && level != char2Level))
            {
                log.Write($"Character: the log says {who} is level {level}; {char2Source} said {char2Level}: the log wins");
            }
            if (!char2Sure && !poe2Tail)
            {
                log.Write($"Character: {who} levelled up: sure again");
            }
            char2Sure = true;
            char2Source = poe2Tail ? char2Source : "the log";
            char2Open = false;
            char2Name = who;
            char2Level = level;
            char2Class = lv.Groups["cls"].Value;
            if (!poe2Tail)
            {
                Char2Remember(true);
                Char2NowSave();
            }
            Char2Post(false, !poe2Tail);
            return;
        }
        if (!poe2Tail && here2Area is null && line.Contains("Generating level 1 area \"G1_1\"", StringComparison.Ordinal))
        {
            if (char2Source == "the character list" && char2Level <= 1 && !string.IsNullOrEmpty(char2Name))
            {
                log.Write($"Character: a new character's first zone; the list named it {char2Name}");
                return;
            }
            char2Name = "";
            char2Open = true;
            char2Level = 1;
            char2Class = "";
            Char2Post(true, true);
            return;
        }

        if (char2Name is null && !char2Looked && line.Contains("Generating level ", StringComparison.Ordinal))
        {
            char2Looked = true;
            if (Char2FromWholeLog(out var found, out var foundLevel, out var foundClass))
            {
                char2Name = found;
                NameMet(found);
                char2Level = foundLevel;
                char2Class = foundClass;
                char2Open = found.Length == 0;
                Char2Post(false);
            }
        }
    }

    bool char2Looked;
        string char2Class = "";

        void Char2FromTail(string[] lines)
    {
        var fromLog = Char2FromLines(lines, out var name, out var level, out var cls) || Char2FromWholeLog(out name, out level, out cls);
        var logAt = fromLog ? char2FoundAt : DateTime.MinValue;

        NameMet(name);
        if (Char2NowLoad() is { } kept && kept.Name.Length > 0 && kept.At > logAt)
        {
            char2Name = kept.Name;
            NameMet(char2Name);
            char2Level = Math.Max(kept.Level, fromLog && string.Equals(name, kept.Name, StringComparison.Ordinal) ? level : 0);
            char2Class = kept.Cls.Length > 0 ? kept.Cls : cls;
            char2Act = kept.Act;
            char2Source = kept.Source.Length > 0 ? kept.Source : "an earlier read";
            char2Sure = true;
            char2Open = false;
            char2KeptAt = kept.At;
            log.Write($"Character: at start, {char2Name} level {char2Level} {char2Class} from {char2Source} at {kept.At:HH:mm:ss} (saved), newer than the log's last level up" + (fromLog ? $" ({(name.Length > 0 ? name : "a new character")} at {logAt:HH:mm:ss})" : " (none)"));
            Char2Post(false);
            _ = Task.Run(Char2KnownAll);
            return;
        }
        if (!fromLog)
        {
            return;
        }
        char2Name = name;
        NameMet(name);
        char2Level = level;
        char2Class = cls;
        char2Open = name.Length == 0;
        log.Write($"Character: at start, {(name.Length > 0 ? name : "a new character")} level {level} {cls} from the log's last level up at {logAt:HH:mm:ss}");
        Char2Post(false);
        _ = Task.Run(Char2KnownAll);
    }

    static bool Char2Login(string l) => l.Contains("***** LOG FILE OPENING *****", StringComparison.Ordinal)
        || (l.Contains("Async connecting to", StringComparison.Ordinal) && l.Contains("login.pathofexile", StringComparison.OrdinalIgnoreCase));

        static DateTime char2FoundAt;

    static DateTime Char2LineTime(string l) => l.Length >= 19 && DateTime.TryParseExact(l[..19], "yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out var t) ? t : DateTime.MinValue;

    static bool Char2FromLines(IReadOnlyList<string> lines, out string name, out int level, out string cls)
    {
        char2FoundAt = DateTime.MinValue;
        name = "";
        level = 0;
        cls = "";
        for (var i = lines.Count - 1; i >= 0; i--)
        {
            var l = lines[i];
            if (l.Contains(" is now level ", StringComparison.Ordinal) && Char2LevelLine().Match(l) is { Success: true } lv
                && int.TryParse(lv.Groups["lvl"].Value, CultureInfo.InvariantCulture, out var n))
            {
                name = lv.Groups["name"].Value;
                level = n;
                cls = lv.Groups["cls"].Value;
                char2FoundAt = Char2LineTime(l);
                return true;
            }
            if (l.Contains("Generating level 1 area \"G1_1\"", StringComparison.Ordinal))
            {

                for (var j = i - 1; j >= 0; j--)
                {
                    if (lines[j].Contains("Generating level ", StringComparison.Ordinal))
                    {
                        break;
                    }
                    if (Char2Login(lines[j]))
                    {
                        level = 1;
                        char2FoundAt = Char2LineTime(l);
                        return true;
                    }
                }
            }
        }
        return false;
    }

        bool Char2FromWholeLog(out string name, out int level, out string cls)
    {
        name = "";
        level = 0;
        cls = "";
        if (poe2Log is null)
        {
            return false;
        }
        try
        {
            using var f = new FileStream(poe2Log, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            const int Piece = 1 << 20;
            var end = f.Length;
            var carry = "";
            for (var looked = 0L; end > 0 && looked < 256L * Piece; looked += Piece)
            {
                var start = Math.Max(0, end - Piece);
                var bytes = new byte[end - start];
                f.Seek(start, SeekOrigin.Begin);
                f.ReadExactly(bytes);
                var text = System.Text.Encoding.UTF8.GetString(bytes) + carry;
                var cut = start > 0 ? text.IndexOf('\n') : -1;
                carry = cut >= 0 ? text[..cut] : "";
                if (Char2FromLines(text[(cut + 1)..].Split('\n'), out name, out level, out cls))
                {
                    return true;
                }
                end = start;
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {

        }
        return false;
    }

    void Char2Post(bool fresh, bool live = false)
    {
        if (char2Name is null)
        {
            return;
        }
        Post(new { type = "fmchar2", name = char2Name, level = char2Level, cls = char2Class, act = char2Act, sure = char2Sure, source = char2Source, fresh, live, renamed = char2Renames.Count > 0 ? new Dictionary<string, string>(char2Renames) : null });
        if (char2Name != skillKeptTold)
        {
            SkillKeptTell();
        }
    }
}
