// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Text.Json;

namespace LabMate;

sealed partial class MainForm
{
    sealed class Char2Known
    {
        public string Cls { get; set; } = "";
        public int Level { get; set; }
        public int Act { get; set; }
        public string At { get; set; } = "";
        public bool Log { get; set; }
    }

        readonly Dictionary<string, string> char2Renames = new(StringComparer.Ordinal);

    Dictionary<string, Char2Known>? char2Known;
    readonly object char2KnownLock = new();
    string[] char2ListNames = [];
    string char2Source = "";
    bool char2Sure = true;
    int char2Act;
    bool char2LoginZone;

        sealed record Char2NowRec(string Name, string Cls, int Level, int Act, string Source, DateTime At);

    DateTime char2KeptAt = DateTime.MinValue;

    string Char2NowFile => Path.Combine(Path.GetDirectoryName(settingsFile) ?? ".", "char2-now.json");

    void Char2NowSave()
    {
        if (string.IsNullOrEmpty(char2Name))
        {
            return;
        }
        try
        {
            File.WriteAllText(Char2NowFile, JsonSerializer.Serialize(new Char2NowRec(char2Name, char2Class, char2Level, char2Act, char2Source, DateTime.Now)));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
        }
    }

    Char2NowRec? Char2NowLoad()
    {
        try
        {
            return File.Exists(Char2NowFile) ? JsonSerializer.Deserialize<Char2NowRec>(File.ReadAllText(Char2NowFile)) : null;
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException or NotSupportedException)
        {
            return null;
        }
    }

    string Char2KnownFile => Path.Combine(Path.GetDirectoryName(settingsFile) ?? ".", "chars2.json");

        Dictionary<string, Char2Known> Char2KnownAll()
    {
        lock (char2KnownLock)
        {
            if (char2Known is not null)
            {
                return char2Known;
            }
            char2Known = new(StringComparer.Ordinal);
            try
            {
                if (File.Exists(Char2KnownFile))
                {
                    char2Known = JsonSerializer.Deserialize<Dictionary<string, Char2Known>>(File.ReadAllText(Char2KnownFile)) ?? char2Known;
                    foreach (var k in char2Known.Keys)
                    {
                        NameMet(k);
                    }
                }
            }
            catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
            {
            }
            if (!char2Known.Values.Any(v => v.Log) && poe2Log is { } path)
            {

                try
                {
                    var pri = Thread.CurrentThread.Priority;
                    Thread.CurrentThread.Priority = ThreadPriority.BelowNormal;
                    using var f = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                    using var r = new StreamReader(f);
                    while (r.ReadLine() is { } l)
                    {
                        if (l.Contains(" is now level ", StringComparison.Ordinal) && Char2LevelLine().Match(l) is { Success: true } lv
                            && int.TryParse(lv.Groups["lvl"].Value, System.Globalization.CultureInfo.InvariantCulture, out var n))
                        {
                            var nm = lv.Groups["name"].Value;
                            NameMet(nm);
                            if (char2Known.TryGetValue(nm, out var had))
                            {
                                had.Log = true;
                                had.Level = Math.Max(had.Level, n);
                                had.Cls = lv.Groups["cls"].Value;
                            }
                            else
                            {
                                char2Known[nm] = new Char2Known { Cls = lv.Groups["cls"].Value, Level = n, Log = true };
                            }
                        }
                    }
                    Thread.CurrentThread.Priority = pri;
                    log.Write($"Character: {char2Known.Count(k => k.Value.Log)} characters named in the log so far");
                    try
                    {
                        File.WriteAllText(Char2KnownFile, JsonSerializer.Serialize(char2Known));
                    }
                    catch (Exception e) when (e is IOException or UnauthorizedAccessException)
                    {
                    }
                }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException)
                {
                }
            }
            Char2DropLostSpellings();
            return char2Known;
        }
    }

        void Char2DropLostSpellings()
    {
        if (char2Known is null)
        {
            return;
        }
        var logNames = char2Known.Where(k => k.Value.Log).Select(k => k.Key).ToList();
        var changed = false;
        foreach (var name in char2Known.Where(k => !k.Value.Log).Select(k => k.Key).ToList())
        {
            var to = FmCharNames.Canon(name, logNames);
            if (to == name)
            {
                continue;
            }
            var ghost = char2Known[name];
            var real = char2Known[to];
            real.Act = Math.Max(real.Act, ghost.Act);
            real.Level = Math.Max(real.Level, ghost.Level);
            char2Known.Remove(name);
            char2Renames[name] = to;
            changed = true;
            log.Write($"Character: {name} was {to} read off the screen with its spelling lost: one character, {to} (the log's spelling)");
        }
        if (changed)
        {
            try
            {
                File.WriteAllText(Char2KnownFile, JsonSerializer.Serialize(char2Known));
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
            }
        }
        if (char2Renames.Count > 0 && IsHandleCreated)
        {
            BeginInvoke(() =>
            {
                if (char2Name is { Length: > 0 } now && char2Renames.TryGetValue(now, out var fixedName))
                {
                    char2Name = fixedName;
                    log.Write($"Character: the character played now is {fixedName} (was saved as {now})");
                    Char2NowSave();
                }
                Char2Post(false);
            });
        }
    }

        IReadOnlyDictionary<string, Char2Known> Char2KnownNow()
    {
        var k = char2Known;
        if (k is not null)
        {
            return k;
        }
        _ = Task.Run(Char2KnownAll);
        return new Dictionary<string, Char2Known>();
    }

        void Char2Remember(bool fromLog = false)
    {
        if (string.IsNullOrEmpty(char2Name))
        {
            return;
        }
        var all = Char2KnownAll();
        lock (char2KnownLock)
        {
            var had = all.TryGetValue(char2Name, out var k) ? k : null;
            all[char2Name] = new Char2Known { Cls = char2Class, Level = char2Level, Act = char2Act > 0 ? char2Act : had?.Act ?? 0, At = DateTime.Now.ToString("s"), Log = (had?.Log ?? false) || fromLog };
            try
            {
                File.WriteAllText(Char2KnownFile, JsonSerializer.Serialize(all));
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
            }
        }
    }

        static void NameMet(string? name)
    {
        PathScrub.Name(name);
    }

        string Char2Spell(string read)
    {
        var known = Char2KnownNow();
        var logNames = known.Where(k => k.Value.Log).Select(k => k.Key).ToList();
        var others = known.Where(k => !k.Value.Log).Select(k => k.Key).ToList();
        var name = FmCharNames.FromScreen(read, logNames, others, char2Name);
        NameMet(read.Trim());
        NameMet(name);
        if (!string.Equals(name, FmCharNames.Clean(read), StringComparison.OrdinalIgnoreCase))
        {
            log.Write($"Character: read {read} on screen: {name}, the name the log spells");
        }
        return name;
    }

    static readonly string[] Char2Classes = ["Witch", "Sorceress", "Ranger", "Huntress", "Warrior", "Mercenary", "Monk", "Druid",
        "Infernalist", "Blood Mage", "Lich", "Abyssal Lich", "Stormweaver", "Chronomancer", "Disciple of Varashta", "Deadeye", "Pathfinder",
        "Amazon", "Ritualist", "Titan", "Warbringer", "Smith of Kitava", "Witchhunter", "Gemling Legionnaire", "Tactician", "Invoker",
        "Acolyte of Chayula", "Oracle", "Shaman"];

        static string Char2ClassOf(string read)
    {
        static string L(string s) => new([.. s.ToLowerInvariant().Where(char.IsLetter)]);
        var r = L(read);
        if (r.Length < 3)
        {
            return "";
        }
        static int Dist(string a, string b)
        {
            var d = new int[b.Length + 1];
            for (var j = 0; j <= b.Length; j++) d[j] = j;
            for (var i = 1; i <= a.Length; i++)
            {
                var prev = d[0];
                d[0] = i;
                for (var j = 1; j <= b.Length; j++)
                {
                    var t = d[j];
                    d[j] = Math.Min(Math.Min(d[j] + 1, d[j - 1] + 1), prev + (a[i - 1] == b[j - 1] ? 0 : 1));
                    prev = t;
                }
            }
            return d[b.Length];
        }
        var best = Char2Classes.Select(c => (c, D: Dist(r, L(c)))).OrderBy(x => x.D).First();
        return best.D <= 3 ? best.c : "";
    }

    DateTime screenSelectAt;

        void ScreenCharListLook()
    {
        if (!fmSelect2 || !ScreenGame(out var g))
        {
            return;
        }
        var h = g.Height;
        ScreenReadWith(FmScreenRead.SelectListBox(g), b => FmScreenRead.SelectCards(b, h), cards =>
        {
            if (cards is not { Count: > 0 })
            {
                log.Write("Character: the character list read no cards (the screen may have moved on)");
                return;
            }
            char2ListNames = [.. cards.Select(c => Char2Spell(c.Name))];
            if (cards.Count > 1 || cards.Any(c => c.Level >= 12))
            {
                NewPlayed("the character list");
            }
            var lits = cards.Select(c => c.Lit).Order().ToList();
            var median = lits[lits.Count / 2];
            var lit = cards.MaxBy(c => c.Lit)!;
            if (lit.Lit < 15 || (cards.Count > 1 && lit.Lit < 2 * Math.Max(median, cards.Where(c => c != lit).Max(c => c.Lit))))
            {
                log.Write($"Character: the character list shows {cards.Count} characters ({string.Join(", ", char2ListNames)}), none lit: no pick");

                var want = (DateTime.UtcNow - screenSelectAt).TotalSeconds < 3 ? FmCharNames.Clean(screenSelectName ?? "") : "";
                var hit = want.Length < 3 ? [] : cards.Where(c => string.Equals(FmCharNames.Clean(c.Name), want, StringComparison.OrdinalIgnoreCase)).ToList();
                if (hit.Count == 1)
                {
                    Char2FromScreen(Char2Spell(hit[0].Name), hit[0].Level, Char2ClassOf(hit[0].Class), hit[0].Act, "the character list");
                }
                return;
            }
            var name = Char2Spell(lit.Name);
            var cls = Char2ClassOf(lit.Class);
            log.Write($"Character: the character list shows {cards.Count} characters ({string.Join(", ", char2ListNames)}); lit: {name}" + (lit.Level > 0 ? $" level {lit.Level}" : "") + (cls.Length > 0 ? " " + cls : "") + (lit.Act > 0 ? $", act {lit.Act} ({lit.Area})" : ""));
            Char2FromScreen(name, lit.Level, cls, lit.Act, "the character list");
        });
    }

        void ScreenSheetHeadLook()
    {
        if (fmSelect2 || zoneGame != "poe2" || !ScreenGame(out var g))
        {
            return;
        }
        var h = g.Height;
        ScreenReadWith(FmScreenRead.SheetHeadBox(g), b => FmScreenRead.ReadSheetHead(b, h), head =>
        {
            if (head is not { } x)
            {
                return;
            }
            var name = Char2Spell(x.Name);
            var cls = Char2ClassOf(x.Class);
            log.Write($"Character: the character panel says {name} level {x.Level} {cls}");
            Char2FromScreen(name, x.Level, cls, 0, "the character panel (C)");
        });
    }

        void Char2FromScreen(string name, int level, string cls, int act, string source)
    {
        var known = Char2KnownNow().TryGetValue(name, out var k) ? k : null;
        var same = string.Equals(name, char2Name, StringComparison.Ordinal);
        var newLevel = level > 0 ? level : same ? char2Level : known?.Level ?? 0;
        var newCls = cls.Length > 0 ? cls : same ? char2Class : known?.Cls ?? "";
        var wasSure = char2Sure;
        if (same && newLevel == char2Level && newCls == char2Class && char2Sure)
        {
            log.Write($"Character: {source} agrees: {name} level {newLevel} {newCls}");
            if (act > 0)
            {
                char2Act = act;
            }
            return;
        }
        log.Write($"Character: {name} level {newLevel} {newCls} from {source}" + (same ? "" : " (was " + (string.IsNullOrEmpty(char2Name) ? "not known" : char2Name) + ")") + (wasSure ? "" : ", sure again"));
        char2Name = name;
        char2Level = newLevel;
        char2Class = newCls;
        char2Act = act > 0 ? act : same ? char2Act : known?.Act ?? 0;
        char2Open = false;
        char2Source = source;
        char2Sure = true;
        char2LoginZone = source == "the character list";
        _ = Task.Run(() => Char2Remember());
        Char2NowSave();
        Char2Post(false, true);
    }

        bool Char2LogOverScreen(string who)
    {
        if (char2Source.Length == 0 || !char2ListNames.Contains(who, StringComparer.OrdinalIgnoreCase))
        {
            return false;
        }
        log.Write($"Character: the log says {who} levelled up, not {char2Name} ({char2Source}): the log wins");
        return true;
    }

        void Char2ZoneCheck(string area, bool tail = false)
    {
        var m = System.Text.RegularExpressions.Regex.Match(area, @"^(?:C_)?G(\d)_");
        if (tail || !char2LoginZone)
        {

            if (m.Success && char2Sure && m.Groups[1].Value[0] - '0' is var za && za != char2Act)
            {
                char2Act = za;
                if (!tail)
                {
                    log.Write($"Character: {char2Name} is in act {za} ({area})");
                    Char2Post(false);
                    Char2NowSave();
                }
            }
            return;
        }
        char2LoginZone = false;
        if (char2Act <= 0 || !m.Success)
        {
            if (m.Success)
            {
                char2Act = m.Groups[1].Value[0] - '0';
                Char2Post(false);
            }
            return;
        }
        var act = m.Groups[1].Value[0] - '0';
        if (act != char2Act)
        {
            char2Sure = false;
            log.Write($"Character: the first zone {area} is act {act}, but {char2Name} was in act {char2Act} on the list: Checking… until C or a level up");
            Char2Post(false);
        }
        else
        {
            log.Write($"Character: the first zone {area} fits {char2Name}'s act {char2Act}");
        }
    }
}
