// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace LabMate;

sealed partial class MainForm
{
        void CharLog(string withNames, string plain) => log.Write(plain);

    sealed class CharInfo
    {
        public string Name { get; set; } = "";
        public string Class { get; set; } = "";
        public int Level { get; set; }
        public string LastArea { get; set; } = "";
        public int LastAreaLevel { get; set; }
        public string LastSeen { get; set; } = "";
        public bool Picked { get; set; }
                public string League { get; set; } = "";
        public string LeagueName { get; set; } = "";
                public string PassivesAt { get; set; } = "";
        public int QuestPoints { get; set; }
        public List<string> QuestsMissing { get; set; } = [];
    }

    sealed class CharState
    {
        public List<CharInfo> Characters { get; set; } = [];
        public string? Current { get; set; }
        public string ScannedTo { get; set; } = "";
                public int Version { get; set; }
    }

    CharState chars = new();
    (string Area, int Level, int Stage)? charScanFirstZone;
    bool charReady, charLoginPending;
    string charStatus = "ok", charNote = "";
    List<string> charAsk = [];
    readonly HashSet<string> charParty = new(StringComparer.Ordinal);
    bool charReading;

    string CharFile => Path.Combine(root, "characters.json");

    [GeneratedRegex(@"^(\d{4}/\d\d/\d\d \d\d:\d\d:\d\d)")]
    private static partial Regex CharTime();
    [GeneratedRegex(@"\] : ([^\s:]+) \(([A-Za-z ]+)\) is now level (\d+)\s*$")]
    private static partial Regex CharLevelUp();
    [GeneratedRegex(@"\] : ([^\s:]+) has been slain\.\s*$")]
    private static partial Regex CharSlain();
    [GeneratedRegex(@"\] : ([^\s:]+) has joined the area\.\s*$")]
    private static partial Regex CharJoined();
    [GeneratedRegex(@"Generating level (\d+) area ""([^""]+)""")]
    private static partial Regex CharZone();

    static bool CharIsLogin(string line) =>
        line.Contains("***** LOG FILE OPENING *****", StringComparison.Ordinal)
        || (line.Contains("Async connecting to", StringComparison.Ordinal) && line.Contains("login.pathofexile.com", StringComparison.OrdinalIgnoreCase));

        static int? CharStage(string area, int level)
    {
        if (area.StartsWith("Hideout", StringComparison.Ordinal) || area.StartsWith("MapWorlds", StringComparison.Ordinal)
            || area.Contains("endgame", StringComparison.OrdinalIgnoreCase))
        {
            return 100;
        }
        var m = Regex.Match(area, @"^([12])_(\d+)_");
        if (m.Success)
        {
            var act = int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture);
            return m.Groups[1].Value == "1" ? act : act >= 6 ? act : act + 5;
        }
        return level >= 68 && !area.Contains("Labyrinth", StringComparison.Ordinal) ? 100 : null;
    }

        static int? CharStage(CharInfo c)
    {
        if (c.LastArea.StartsWith("Hideout", StringComparison.Ordinal))
        {
            return c.Level >= 68 ? 100 : null;
        }
        return c.LastArea.Length > 0 ? CharStage(c.LastArea, c.LastAreaLevel) : c.Level >= 68 ? 100 : null;
    }

    CharInfo CharGet(string name)
    {
        var c = chars.Characters.FirstOrDefault(x => x.Name == name);
        if (c is null)
        {
            c = new CharInfo { Name = name };
            chars.Characters.Add(c);
        }
        return c;
    }

    CharInfo? CharCurrent => chars.Current is { } n ? chars.Characters.FirstOrDefault(c => c.Name == n) : null;

    void StartCharacters()
    {
        try
        {
            if (File.Exists(CharFile))
            {
                chars = JsonSerializer.Deserialize<CharState>(File.ReadAllText(CharFile)) ?? new CharState();
                if (chars.Version < 2)
                {
                    chars = new CharState();
                }
            }
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
        {
            log.Write("characters.json could not be read: " + e.Message);
        }
        var path = LogPath;
        _ = Task.Run(() =>
        {
            try
            {
                if (path.Length > 0)
                {
                    CharScan(path);
                }
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                log.Write("Character scan: " + e.Message);
            }
            BeginInvoke(() =>
            {
                charReady = true;

                if (charScanFirstZone is { } fz)
                {
                    CharAfterLogin(fz.Area, fz.Level, fz.Stage);
                }
                CharSave();
                CharPost();
                CharLog($"Characters: {chars.Characters.Count} known, playing as {chars.Current ?? "(unknown)"}", $"Characters: {chars.Characters.Count} known");
            });
        });
    }

        void CharScan(string path)
    {
        var known = chars.ScannedTo;
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        using var reader = new StreamReader(stream, Encoding.UTF8);
        string? who = null, lastArea = null, lastTime = "";
        var lastLevel = 0;
        var party = new HashSet<string>(StringComparer.Ordinal);
        var sessionStart = "";
        (string Area, int Level, int Stage)? firstZone = null;
        void Close()
        {
            if (who is not null && lastArea is not null)
            {
                var c = CharGet(who);
                if (string.CompareOrdinal(lastTime, c.LastSeen) >= 0)
                {
                    c.LastArea = lastArea;
                    c.LastAreaLevel = lastLevel;
                    c.LastSeen = lastTime;
                }
            }
        }
        string? line;
        while ((line = reader.ReadLine()) is not null)
        {
            var t = CharTime().Match(line);
            if (!t.Success)
            {
                continue;
            }
            var time = t.Groups[1].Value;

            if (known.Length > 0 && string.CompareOrdinal(time, known) <= 0)
            {
                continue;
            }
            if (CharIsLogin(line))
            {
                Close();
                who = null;
                lastArea = null;
                party.Clear();
                sessionStart = time;
                firstZone = null;
                continue;
            }
            if (CharJoined().Match(line) is { Success: true } j)
            {
                party.Add(j.Groups[1].Value);
                continue;
            }
            if (CharLevelUp().Match(line) is { Success: true } u && !party.Contains(u.Groups[1].Value))
            {
                who = u.Groups[1].Value;
                var lvl = int.Parse(u.Groups[3].Value, CultureInfo.InvariantCulture);
                var c = CharGet(who);
                if (CharIsReuse(c, u.Groups[2].Value, lvl))
                {
                    CharRetire(c, time);
                    CharReclaim(who, u.Groups[2].Value, lvl);
                    c = CharGet(who);
                }
                c.Class = u.Groups[2].Value;
                c.Level = lvl;
                continue;
            }
            if (CharSlain().Match(line) is { Success: true } s && !party.Contains(s.Groups[1].Value))
            {
                who = s.Groups[1].Value;
                _ = CharGet(who);
                continue;
            }
            if (CharZone().Match(line) is { Success: true } z)
            {
                var area = z.Groups[2].Value;
                var level = int.Parse(z.Groups[1].Value, CultureInfo.InvariantCulture);
                if (CharStage(area, level) is { } st)
                {
                    firstZone ??= (area, level, st);
                    lastArea = area;
                    lastLevel = level;
                    lastTime = time;
                }
            }
        }
        Close();

        if (who is not null)
        {
            chars.Current = who;
        }
        charScanFirstZone = who is null ? firstZone : null;
        chars.ScannedTo = lastTime.Length > 0 ? lastTime : known;
        chars.Version = 2;
    }

        void CharLine(string line)
    {
        if (!charReady || catchingUp)
        {
            return;
        }
        var t = CharTime().Match(line);
        if (!t.Success || string.CompareOrdinal(t.Groups[1].Value, chars.ScannedTo) <= 0)
        {
            return;
        }
        var time = t.Groups[1].Value;
        if (CharPassivesLine(line, time))
        {
            return;
        }
        if (CharIsLogin(line))
        {
            charLoginPending = true;
            charParty.Clear();
            return;
        }
        if (CharJoined().Match(line) is { Success: true } j)
        {
            charParty.Add(j.Groups[1].Value);
            return;
        }
        if (CharLevelUp().Match(line) is { Success: true } u && !charParty.Contains(u.Groups[1].Value))
        {
            var name = u.Groups[1].Value;
            var cls = u.Groups[2].Value;
            var lvl = int.Parse(u.Groups[3].Value, CultureInfo.InvariantCulture);
            CharLevelSeen(name, cls, lvl, time);
            return;
        }
        if (CharSlain().Match(line) is { Success: true } s && !charParty.Contains(s.Groups[1].Value))
        {
            CharSwitch(s.Groups[1].Value, "seen in the log");
            return;
        }
        if (CharZone().Match(line) is not { Success: true } z)
        {
            return;
        }
        var area = z.Groups[2].Value;
        var level = int.Parse(z.Groups[1].Value, CultureInfo.InvariantCulture);
        var stage = CharStage(area, level);
        if (charLoginPending && stage is not null)
        {
            charLoginPending = false;
            CharAfterLogin(area, level, stage.Value);
        }
        if (stage is not null && CharCurrent is { } cur)
        {
            cur.LastArea = area;
            cur.LastAreaLevel = level;
            cur.LastSeen = time;
        }
        chars.ScannedTo = time;
        CharSave();
    }

        void CharAfterLogin(string area, int level, int stage)
    {
        var cur = CharCurrent;

        if (area == "1_1_1" && level <= 2 && (cur is null || cur.Level > 2 || cur.LastArea != "1_1_1"))
        {
            CharNewPending();
            return;
        }

        bool Fits(CharInfo c) => !c.Name.Contains(" (earlier, ", StringComparison.Ordinal) && (c.LastArea == area || CharStage(c) == stage);
        if (cur is not null && Fits(cur))
        {
            charStatus = "ok";
            charNote = "";
            CharPost();
            return;
        }
        var fits = chars.Characters.Where(c => c.Name != chars.Current && Fits(c))
            .OrderByDescending(c => c.LastArea == area).ThenByDescending(c => c.LastSeen, StringComparer.Ordinal).ToList();
        if (fits.Count == 1 || (fits.Count > 1 && fits[0].LastArea == area && fits[1].LastArea != area))
        {
            CharSwitch(fits[0].Name, "this zone fits " + fits[0].Name);
            return;
        }
        if (fits.Count > 1)
        {
            chars.Current = fits[0].Name;
            CharAskNow("Which character is this?", fits.Select(c => c.Name).ToList());
            return;
        }
        CharAskNow("Which character is this?", chars.Characters.Where(c => !c.Name.Contains(" (earlier, ", StringComparison.Ordinal)).OrderByDescending(c => c.LastSeen, StringComparer.Ordinal).Select(c => c.Name).Take(6).ToList());
    }

    void CharSwitch(string name, string why)
    {
        var c = CharGet(name);
        if (chars.Current == c.Name && charStatus == "ok")
        {
            return;
        }
        var changed = chars.Current != c.Name;
        chars.Current = c.Name;
        charStatus = changed ? "switched" : "ok";
        charNote = changed ? why : "";
        charAsk = [];
        CharLog($"Character: now {c.Name} ({why})", "Character: changed");
        CharSave();
        CharPost();
    }

    void CharAskNow(string question, List<string> names)
    {
        charStatus = "ask";
        charNote = question;
        charAsk = names;
        CharLog("Character: asking (" + question + ")", "Character: asking which one");
        CharSave();
        CharPost();
    }

    void CharSave()
    {
        try
        {
            File.WriteAllText(CharFile, JsonSerializer.Serialize(chars, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            log.Write("characters.json could not be saved: " + e.Message);
        }
    }

    void CharPost()
    {
        var cur = CharCurrent;
        Post(new
        {
            type = "character",
            status = charStatus,
            note = charNote,
            ask = charAsk,
            current = cur is null ? null : new { name = cur.Name, cls = cur.Class, level = cur.Level, area = cur.LastArea, league = cur.League,
                passivesAt = cur.PassivesAt, questPoints = cur.QuestPoints, questsMissing = cur.QuestsMissing.Select(q => new { quest = q, act = CharQuestAct(q) }) },
            list = chars.Characters.OrderByDescending(c => c.LastSeen, StringComparer.Ordinal)
                .Select(c => new { name = c.Name, cls = c.Class, level = c.Level, area = c.LastArea, seen = c.LastSeen, league = c.League }).Take(30),
        });
    }

    bool CharacterMessage(string type, JsonElement message)
    {
        if (type == "charpick" && message.TryGetProperty("name", out var n) && n.GetString() is { Length: > 0 } name)
        {
            CharGet(name).Picked = true;
            charStatus = "ok";
            charNote = "";
            charAsk = [];
            chars.Current = name;
            CharLog("Character: picked " + name, "Character: picked");
            CharSave();
            CharPost();
            return true;
        }
        if (type == "charadd" && message.TryGetProperty("name", out var an) && an.GetString()?.Trim() is { Length: > 0 } added)
        {
            var c = CharGet(added);
            if (message.TryGetProperty("cls", out var cl) && cl.GetString()?.Trim() is { Length: > 0 } cls)
            {
                c.Class = cls;
            }
            if (message.TryGetProperty("level", out var lv) && lv.ValueKind == JsonValueKind.Number)
            {
                c.Level = lv.GetInt32();
            }
            if (message.TryGetProperty("league", out var lg) && lg.GetString() is { Length: > 0 } league)
            {
                c.League = league;
            }
            c.Picked = true;
            chars.Current = c.Name;
            charStatus = "ok";
            charNote = "";
            charAsk = [];
            CharLog("Character: added " + added, "Character: added");
            CharSave();
            CharPost();
            return true;
        }
        if (type == "charleague" && message.TryGetProperty("league", out var cl2) && cl2.GetString() is { } lgSet && CharCurrent is { } curL)
        {
            curL.League = lgSet;
            CharLog($"Character: {curL.Name} league set to {lgSet}", $"Character: league set to {lgSet}");
            CharSave();
            CharPost();
            return true;
        }
        if (type == "charforget" && message.TryGetProperty("name", out var fn) && fn.GetString() is { Length: > 0 } forget)
        {
            chars.Characters.RemoveAll(c => c.Name == forget);
            if (chars.Current == forget)
            {
                chars.Current = null;
            }
            CharSave();
            CharPost();
            return true;
        }
        if (type == "ready")
        {
            BeginInvoke(CharPost);
        }
        return false;
    }

        void CharReadStart()
    {
        if (charReading || !FateGame(out var window))
        {
            return;
        }
        charReading = true;
        _ = Task.Run(() =>
        {
            string result;
            try
            {
                result = CharRead(window);
            }
            catch (Exception e) when (e is not OutOfMemoryException)
            {
                result = "read failed: " + e.Message;
            }
            BeginInvoke(() =>
            {
                charReading = false;
                CharLog("Character key read: " + result, "Character key read");
            });
        });
    }

    [GeneratedRegex(@"^Level\s+(\d{1,3})\s+([A-Za-z][A-Za-z ]+?)\s*$")]
    private static partial Regex CharLevelLine();

        string CharRead(Rectangle window)
    {
        using var picture = new Bitmap(window.Width, window.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
        using (CaptureGuard.Hide())
        using (var g = Graphics.FromImage(picture))
        {
            g.CopyFromScreen(window.Left, window.Top, 0, 0, picture.Size);
        }
        var lines = FateText.Read(picture, new Rectangle(0, 0, picture.Width, picture.Height));
        foreach (var l in lines)
        {
            var m = CharLevelLine().Match(l.Text.Trim());
            if (!m.Success)
            {
                continue;
            }

            var name = lines.Where(o => o.Box.Bottom <= l.Box.Top + 4 && l.Box.Top - o.Box.Bottom < l.Box.Height * 3
                    && Math.Abs((o.Box.Left + (o.Box.Width / 2)) - (l.Box.Left + (l.Box.Width / 2))) < Math.Max(l.Box.Width, 200)
                    && Regex.IsMatch(o.Text.Trim(), @"^[A-Za-z0-9_]{3,23}$"))
                .OrderBy(o => l.Box.Top - o.Box.Bottom).Select(o => o.Text.Trim()).FirstOrDefault();
            var level = int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
            var cls = m.Groups[2].Value.Trim();

            var leagueText = lines.Where(o => o != l && Math.Abs(o.Box.Top - l.Box.Top) < l.Box.Height * 3
                    && Math.Abs(o.Box.Left - l.Box.Left) < Math.Max(l.Box.Width, 260))
                .Select(o => o.Text.Trim()).FirstOrDefault(CharLooksLikeLeague);
            if (name is null)
            {
                return $"level {level} {cls} found, no name above it";
            }

            var known = chars.Characters.FirstOrDefault(c => string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase))
                ?? chars.Characters.FirstOrDefault(c => c.Name.Length == name.Length && c.Name.Zip(name).Count(p => char.ToLowerInvariant(p.First) != char.ToLowerInvariant(p.Second)) <= 1);
            var final = known?.Name ?? name;
            BeginInvoke(() =>
            {
                var c = CharGet(final);
                c.Level = level;
                c.Class = cls;
                if (leagueText is not null)
                {
                    c.LeagueName = leagueText;
                    c.League = CharLeagueKind(leagueText);
                }
                c.Picked = true;
                CharSwitch(final, "read from the screen");
                charStatus = "ok";
                CharPost();
            });
            return $"{final} (level {level} {cls}{(leagueText is null ? "" : ", " + leagueText)})";
        }
        return "no \"Level N Class\" line on screen";
    }
        static readonly Dictionary<string, string[]> CharAscend = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Marauder"] = ["Juggernaut", "Berserker", "Chieftain"],
        ["Ranger"] = ["Raider", "Deadeye", "Pathfinder", "Warden"],
        ["Witch"] = ["Occultist", "Elementalist", "Necromancer"],
        ["Duelist"] = ["Slayer", "Gladiator", "Champion"],
        ["Templar"] = ["Inquisitor", "Hierophant", "Guardian"],
        ["Shadow"] = ["Assassin", "Trickster", "Saboteur"],
        ["Scion"] = ["Ascendant", "Reliquarian"],
    };

    static string CharBase(string cls) =>
        CharAscend.FirstOrDefault(kv => kv.Key.Equals(cls, StringComparison.OrdinalIgnoreCase) || kv.Value.Contains(cls, StringComparer.OrdinalIgnoreCase)).Key ?? cls;

        static bool CharIsReuse(CharInfo c, string cls, int level) =>
        (c.Level > 0 && level < c.Level)

        || (c.Class.Length > 0 && CharKnown(c.Class) && CharKnown(cls) && !CharBase(c.Class).Equals(CharBase(cls), StringComparison.OrdinalIgnoreCase));

    static bool CharKnown(string cls) =>
        CharAscend.Any(kv => kv.Key.Equals(cls, StringComparison.OrdinalIgnoreCase) || kv.Value.Contains(cls, StringComparer.OrdinalIgnoreCase));

        void CharRetire(CharInfo c, string time)
    {
        var old = $"{c.Name} (earlier, {c.Class} {c.Level})".Replace("  ", " ");
        if (chars.Characters.Any(x => x.Name == old))
        {
            old += " " + time[..10];
        }
        if (chars.Current == c.Name)
        {
            chars.Current = old;
        }
        c.Name = old;
    }

        void CharLevelSeen(string name, string cls, int level, string time)
    {
        var pending = chars.Current is { } p && p.StartsWith("New character", StringComparison.Ordinal) ? CharCurrent : null;
        var known = chars.Characters.FirstOrDefault(x => x.Name == name);
        if (known is not null && CharIsReuse(known, cls, level))
        {
            CharRetire(known, time);
            CharReclaim(name, cls, level);
            known = chars.Characters.FirstOrDefault(x => x.Name == name);
        }
        if (known is null && pending is not null)
        {
            pending.Name = name;
            chars.Current = name;
        }
        var c = CharGet(name);
        c.Class = cls;
        c.Level = level;
        c.LastSeen = time;
        CharSwitch(name, pending is not null ? "new character" : "seen in the log");
    }

        void CharNewPending()
    {
        var label = "New character";
        chars.Characters.RemoveAll(x => x.Name == label);
        chars.Characters.Add(new CharInfo { Name = label, Level = 1, LastArea = "1_1_1", LastAreaLevel = 1 });
        chars.Current = label;
        charStatus = "switched";
        charNote = "new character, name follows at its first level-up";
        charAsk = [];
        log.Write("Character: new character on the Twilight Strand");
        CharSave();
        CharPost();
    }

        void CharReclaim(string name, string cls, int level)
    {
        if (chars.Characters.Any(x => x.Name == name))
        {
            return;
        }
        var prefix = name + " (earlier, ";
        var back = chars.Characters.Where(x => x.Name.StartsWith(prefix, StringComparison.Ordinal)
                && x.Level <= level && (!CharKnown(x.Class) || !CharKnown(cls) || CharBase(x.Class).Equals(CharBase(cls), StringComparison.OrdinalIgnoreCase)))
            .OrderByDescending(x => x.Level).FirstOrDefault();
        if (back is not null && level - back.Level <= 3)
        {
            back.Name = name;
        }
    }

        static bool CharLooksLikeLeague(string text) =>
        !text.StartsWith("Level ", StringComparison.OrdinalIgnoreCase) && text.Length is > 3 and < 60
        && (Regex.IsMatch(text, @"\b(Standard|Hardcore|Ruthless|SSF|Solo Self-Found|League)\b", RegexOptions.IgnoreCase)
            || Regex.IsMatch(text, @"\(PL\d+\)") || text.Contains("Covens of Umbra", StringComparison.OrdinalIgnoreCase));

    static string CharLeagueKind(string text)
    {
        var t = text.ToLowerInvariant();
        if (Regex.IsMatch(text, @"\(PL\d+\)")) return "Private";
        var ssf = t.Contains("ssf") || t.Contains("solo self-found");
        var hc = t.Contains("hardcore") || Regex.IsMatch(t, @"\bhc\b");
        if (t.Contains("ruthless")) return "Ruthless";
        if (hc && ssf) return "HC SSF";
        if (hc) return "Hardcore";
        if (ssf) return "SSF";
        return t.Contains("standard") ? "Standard" : "Trade";
    }

        static readonly Dictionary<string, int> CharQuestActs = new(StringComparer.OrdinalIgnoreCase)
    {
        ["The Dweller of the Deep"] = 1, ["The Marooned Mariner"] = 1, ["The Way Forward"] = 2, ["Through Sacred Ground"] = 2,
        ["Deal with the Bandits"] = 2, ["Victario's Secrets"] = 3, ["Piety's Pets"] = 3, ["An Indomitable Spirit"] = 4,
        ["In Service to Science"] = 5, ["Kitava's Torments"] = 5, ["The Father of War"] = 6, ["The Puppet Mistress"] = 6,
        ["The Cloven One"] = 6, ["The Master of a Million Faces"] = 7, ["Queen of Despair"] = 7, ["Kishara's Star"] = 7,
        ["Love is Dead"] = 8, ["Reflection of Terror"] = 8, ["The Gemling Legion"] = 8, ["Queen of the Sands"] = 9,
        ["The Ruler of Highgate"] = 9, ["Vilenta's Vengeance"] = 10, ["An End to Hunger"] = 10,
    };

    static int CharQuestAct(string quest) => CharQuestActs.TryGetValue(quest, out var a) ? a : 0;

    [GeneratedRegex(@"\] : (\d+) Passive Skill Points from quests:\s*$")]
    private static partial Regex CharQuestHeader();
    [GeneratedRegex(@"\] : \((\d+) from (.+)\)\s*$")]
    private static partial Regex CharQuestLine();

    int charQuestTotal = -1;
    readonly List<string> charQuestMissing = [];

        bool CharPassivesLine(string line, string time)
    {
        if (CharQuestHeader().Match(line) is { Success: true } h)
        {
            charQuestTotal = int.Parse(h.Groups[1].Value, CultureInfo.InvariantCulture);
            charQuestMissing.Clear();
            return true;
        }
        if (charQuestTotal < 0)
        {
            return false;
        }
        if (CharQuestLine().Match(line) is { Success: true } q)
        {
            var quest = q.Groups[2].Value.Trim();
            if (q.Groups[1].Value == "0" && !quest.Equals("Deal with the Bandits", StringComparison.OrdinalIgnoreCase))
            {
                charQuestMissing.Add(quest);
            }
            return true;
        }

        if (CharCurrent is { } c)
        {
            c.PassivesAt = time;
            c.QuestPoints = charQuestTotal;
            c.QuestsMissing = charQuestMissing.ToList();
            CharLog($"Character: /passives for {c.Name}: {charQuestTotal} quest points, missing {(charQuestMissing.Count == 0 ? "none" : string.Join(", ", charQuestMissing))}", $"Character: /passives read, {charQuestMissing.Count} quest points missing");
            CharSave();
            CharPost();
        }
        charQuestTotal = -1;
        return false;
    }
}
