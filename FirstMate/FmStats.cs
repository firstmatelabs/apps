// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace LabMate;

sealed class FmLogStats(bool poe2)
{
    const double MaxStayMinutes = 30;
    static readonly Regex Slain = new(@"\] : (?<name>\S+) has been slain\.", RegexOptions.Compiled);
    static readonly Regex AreaLine = new(@"Generating level (?<level>\d+) area ""(?<id>[^""]+)""", RegexOptions.Compiled);
    static readonly Regex LevelUpLine = new(@"\] : (?<name>\S+) \((?<class>[A-Za-z]+)\) is now level (?<level>\d+)", RegexOptions.Compiled);

    sealed class Day
    {
        public double Minutes, MapMinutes;
        public int Areas, Maps, Deaths, LevelUps;
        public readonly Dictionary<string, (double Minutes, int Visits)> Zones = [];
        public readonly Dictionary<string, CharDay> Chars = new(StringComparer.OrdinalIgnoreCase);
    }

    sealed class CharDay
    {
        public string Class = "";
        public int From = int.MaxValue, To, LevelUps, Deaths;
        public double Minutes;
    }

    readonly SortedDictionary<string, Day> days = new(StringComparer.Ordinal);
    readonly Dictionary<string, string> classOf = new(StringComparer.OrdinalIgnoreCase);
    string pendingId = "", lastCharacter = "";
    (DateTime At, string Name, string Id)? inZone;

    public DateTime LastLine { get; private set; } = DateTime.MinValue;

    static string Key(DateTime t) => t.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    Day DayOf(DateTime t)
    {
        var k = Key(t);
        if (!days.TryGetValue(k, out var d))
        {
            days[k] = d = new Day();
        }
        return d;
    }

    static bool IsMap(string id) => id.StartsWith("Map", StringComparison.OrdinalIgnoreCase);

    public void Feed(string line)
    {
        if (line.Length < 20)
        {
            return;
        }
        if (line.Contains("***** LOG FILE OPENING", StringComparison.Ordinal))
        {
            Leave(DateTime.MinValue);
            return;
        }
        if (!DateTime.TryParseExact(line.AsSpan(0, 19), "yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out var at))
        {
            return;
        }
        LastLine = at;
        if (line.Contains(" area \"", StringComparison.Ordinal) && AreaLine.Match(line) is { Success: true } a)
        {
            pendingId = a.Groups["id"].Value;
            return;
        }

        var marker = poe2 ? "[LOADING SCREEN] (" : "You have entered ";
        var j = line.IndexOf(marker, StringComparison.Ordinal);
        if (j >= 0)
        {
            var from = j + marker.Length;
            var to = poe2 ? line.IndexOf(')', from) : line.Length;
            if (to > from)
            {
                Enter(at, line[from..to].Trim().TrimEnd('.'));
            }
            return;
        }
        if (line.Contains(" is now level ", StringComparison.Ordinal) && LevelUpLine.Match(line) is { Success: true } m)
        {
            var name = m.Groups["name"].Value;
            var level = int.Parse(m.Groups["level"].Value, CultureInfo.InvariantCulture);
            lastCharacter = name;
            classOf[name] = m.Groups["class"].Value;
            var day = DayOf(at);
            day.LevelUps++;
            var c = CharOf(day, name);
            c.Class = m.Groups["class"].Value;
            c.LevelUps++;
            c.From = Math.Min(c.From, level - 1);
            c.To = Math.Max(c.To, level);
            return;
        }
        if (line.Contains(" has been slain.", StringComparison.Ordinal) && Slain.Match(line) is { Success: true } s)
        {
            lastCharacter = s.Groups["name"].Value;
            var day = DayOf(at);
            day.Deaths++;
            CharOf(day, lastCharacter).Deaths++;
        }
    }

    CharDay CharOf(Day day, string name)
    {
        if (!day.Chars.TryGetValue(name, out var c))
        {
            day.Chars[name] = c = new CharDay { Class = classOf.GetValueOrDefault(name, "") };
        }
        return c;
    }

    void Enter(DateTime at, string zone)
    {
        Leave(at);
        inZone = (at, zone, pendingId);
        var day = DayOf(at);
        day.Areas++;
        if (IsMap(pendingId))
        {
            day.Maps++;
        }
        pendingId = "";
    }

    void Leave(DateTime at)
    {
        if (inZone is not { } z)
        {
            return;
        }
        inZone = null;
        if (at == DateTime.MinValue || at < z.At)
        {
            return;
        }
        var minutes = Math.Min((at - z.At).TotalMinutes, MaxStayMinutes);
        var day = DayOf(z.At);
        day.Minutes += minutes;
        if (IsMap(z.Id))
        {
            day.MapMinutes += minutes;
        }
        day.Zones[z.Name] = day.Zones.TryGetValue(z.Name, out var old) ? (old.Minutes + minutes, old.Visits + 1) : (minutes, 1);
        if (lastCharacter.Length > 0)
        {
            CharOf(day, lastCharacter).Minutes += minutes;
        }
    }

        public object Summary(DateTime from, DateTime to)
    {
        var lo = Key(from);
        var hi = Key(to);
        var list = days.Where(kv => string.CompareOrdinal(kv.Key, lo) >= 0 && string.CompareOrdinal(kv.Key, hi) <= 0).Select(kv => kv.Value).ToList();
        var zones = new Dictionary<string, (double Minutes, int Visits)>();
        var chars = new Dictionary<string, (string Class, int From, int To, int Ups, int Deaths, double Minutes)>(StringComparer.OrdinalIgnoreCase);
        double minutes = 0, mapMinutes = 0;
        int areas = 0, maps = 0, deaths = 0, ups = 0;
        foreach (var d in list)
        {
            minutes += d.Minutes;
            mapMinutes += d.MapMinutes;
            areas += d.Areas;
            maps += d.Maps;
            deaths += d.Deaths;
            ups += d.LevelUps;
            foreach (var (name, v) in d.Zones)
            {
                zones[name] = zones.TryGetValue(name, out var o) ? (o.Minutes + v.Minutes, o.Visits + v.Visits) : v;
            }
            foreach (var (name, c) in d.Chars)
            {
                (string Class, int From, int To, int Ups, int Deaths, double Minutes) o = chars.TryGetValue(name, out var x) ? x : (c.Class, int.MaxValue, 0, 0, 0, 0.0);
                chars[name] = (c.Class.Length > 0 ? c.Class : o.Class, Math.Min(o.From, c.From), Math.Max(o.To, c.To), o.Ups + c.LevelUps, o.Deaths + c.Deaths, o.Minutes + c.Minutes);
            }
        }
        var hours = minutes / 60;
        return new
        {
            hours = Math.Round(hours, 2), areas, maps, mapMinutes = maps > 0 ? Math.Round(mapMinutes / maps, 1) : 0, deaths, levelUps = ups,
            levelsPerHour = hours > 0.05 ? Math.Round(ups / hours, 1) : 0,
            zones = zones.OrderByDescending(z => z.Value.Minutes).Take(8).Select(z => new { name = z.Key, minutes = Math.Round(z.Value.Minutes, 1), visits = z.Value.Visits }),
            characters = chars.Where(c => c.Value.Ups > 0 || c.Value.Minutes > 1 || c.Value.Deaths > 0).OrderByDescending(c => c.Value.Minutes).Take(12)
                .Select(c => new { name = c.Key, cls = c.Value.Class, from = c.Value.From == int.MaxValue ? 0 : c.Value.From, to = c.Value.To, ups = c.Value.Ups, deaths = c.Value.Deaths, hours = Math.Round(c.Value.Minutes / 60, 2) }),
        };
    }

        public object Days(DateTime last, int count) => Enumerable.Range(0, count).Select(i =>
    {
        var k = Key(last.Date.AddDays(i - count + 1));
        return days.TryGetValue(k, out var d) ? new { date = k, hours = Math.Round(d.Minutes / 60, 2), areas = d.Areas } : new { date = k, hours = 0.0, areas = 0 };
    }).ToArray();
}

sealed partial class MainForm
{
    sealed class StatsBook
    {
        public FmLogStats Stats = new(false);
        public string Path = "";
        public long Offset;
        public string Rest = "";
        public bool Loading, Ready;
    }

    readonly Dictionary<string, StatsBook> statsBooks = [];

        bool StatsMessage(string type, JsonElement message)
    {
        if (type != "fmstatsget")
        {
            return false;
        }
        var poe2 = message.TryGetProperty("game", out var g) && g.GetString() == "poe2";
        var game = poe2 ? "poe2" : "poe1";
        var path = poe2 ? (fm.Poe2 && FmSharing ? poe2Log ?? FindPoe2Log() : null) : LogPath;
        if (!statsBooks.TryGetValue(game, out var book))
        {
            statsBooks[game] = book = new StatsBook();
        }
        if (path is null || !File.Exists(path))
        {
            Post(new { type = "fmstats", game, ready = true, found = false });
            return true;
        }
        if (!string.Equals(book.Path, path, StringComparison.OrdinalIgnoreCase))
        {
            statsBooks[game] = book = new StatsBook { Path = path, Stats = new FmLogStats(poe2) };
        }
        if (book.Loading)
        {
            Post(new { type = "fmstats", game, ready = false, found = true });
            return true;
        }
        if (!book.Ready)
        {
            book.Stats = new FmLogStats(poe2);
            book.Loading = true;
            Post(new { type = "fmstats", game, ready = false, found = true });
            var stats = book.Stats;
            _ = Task.Run(() =>
            {
                long end = 0;
                var ok = true;
                try
                {
                    using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                    end = stream.Length;
                    using var reader = new StreamReader(new BoundedStream(stream, end), Encoding.UTF8, false, 1 << 20);
                    string? line;
                    while ((line = reader.ReadLine()) is not null)
                    {
                        stats.Feed(line);
                    }
                }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException)
                {
                    ok = false;
                }
                BeginInvoke(() =>
                {
                    book.Loading = false;
                    book.Ready = ok;
                    book.Offset = end;
                    if (ok)
                    {
                        PostStats(game, book);
                    }
                });
            });
            return true;
        }
        StatsCatchUp(book, poe2);
        PostStats(game, book);
        return true;
    }

    static void StatsCatchUp(StatsBook book, bool poe2)
    {
        try
        {
            using var stream = new FileStream(book.Path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            if (stream.Length < book.Offset)
            {
                book.Stats = new FmLogStats(poe2);
                book.Offset = 0;
                book.Rest = "";
            }
            if (stream.Length == book.Offset)
            {
                return;
            }
            stream.Seek(book.Offset, SeekOrigin.Begin);
            using var reader = new StreamReader(stream, Encoding.UTF8);
            var text = book.Rest + reader.ReadToEnd();
            book.Offset = stream.Length;
            var cut = text.LastIndexOf('\n');
            if (cut < 0)
            {
                book.Rest = text;
                return;
            }
            book.Rest = text[(cut + 1)..];
            foreach (var line in text[..cut].Split('\n'))
            {
                book.Stats.Feed(line.TrimEnd('\r'));
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
        }
    }

    void PostStats(string game, StatsBook book)
    {
        var now = DateTime.Now;
        var s = book.Stats;
        Post(new
        {
            type = "fmstats", game, ready = true, found = true,
            today = s.Summary(now.Date, now.Date),
            week = s.Summary(now.Date.AddDays(-6), now.Date),
            all = s.Summary(DateTime.MinValue.AddDays(1), now.Date.AddDays(1)),
            days = s.Days(now, 14),
            lastLine = s.LastLine == DateTime.MinValue ? "" : s.LastLine.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
        });
    }
}
