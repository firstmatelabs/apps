// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace LabMate;

sealed record FmLogEvent(DateTime Wall, long Tick, string Kind, string Text = "", string Extra = "", double Number = 0);

static class FmRunLog
{
    static readonly Regex Head = new(@"^(?<t>\d{4}/\d\d/\d\d \d\d:\d\d:\d\d) (?<tick>\d+) [0-9a-fA-F]+ \[[A-Z]+ Client \d+\] (?<msg>.*)$", RegexOptions.Compiled);
    static readonly Regex Generating = new(@"^Generating level (?<lv>\d+) area ""(?<id>[^""]+)""", RegexOptions.Compiled);
    static readonly Regex LoadingScreen = new(@"^\[LOADING SCREEN\] \((?<zone>.*)\) Duration = (?<sec>[\d.]+) seconds", RegexOptions.Compiled);
    static readonly Regex LevelUp = new(@"^: (?<name>.+?) \((?<class>[^)]+)\) is now level (?<lv>\d+)", RegexOptions.Compiled);
    static readonly Regex Slain = new(@"^: (?<name>.+?) has been slain\.", RegexOptions.Compiled);
    static readonly Regex Presence = new(@"^: (?<name>.+?) has (?<what>joined|left) the area\.", RegexOptions.Compiled);

    const string SelectScreenLine = "[SCENE] Set Source [(unknown)]";
    const string GameClosingLine = "Closing game gracefully";
    const string GameOpeningLine = "***** LOG FILE OPENING *****";

        public static FmLogEvent? Parse(string line)
    {
        if (line.Length < 30 && !line.Contains(GameOpeningLine, StringComparison.Ordinal))
        {
            return null;
        }
        if (!(line.Contains("Generating level ", StringComparison.Ordinal) || line.Contains("You have entered ", StringComparison.Ordinal) || line.Contains("[LOADING SCREEN]", StringComparison.Ordinal)
            || line.Contains(" is now level ", StringComparison.Ordinal) || line.Contains(" has been slain.", StringComparison.Ordinal) || line.Contains(" the area.", StringComparison.Ordinal)
            || line.Contains("] Wounded Man: ", StringComparison.Ordinal)
            || line.Contains(SelectScreenLine, StringComparison.Ordinal) || line.Contains(GameClosingLine, StringComparison.Ordinal) || line.Contains(GameOpeningLine, StringComparison.Ordinal)))
        {
            return null;
        }
        if (line.Contains(GameOpeningLine, StringComparison.Ordinal))
        {
            return DateTime.TryParseExact(line[..19], "yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out var opened) ? new FmLogEvent(opened, -1, "select") : null;
        }
        var m = Head.Match(line.TrimEnd('\r', '\n'));
        if (!m.Success || !DateTime.TryParseExact(m.Groups["t"].Value, "yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out var wall))
        {
            return null;
        }
        var tick = long.Parse(m.Groups["tick"].Value, CultureInfo.InvariantCulture);
        var msg = m.Groups["msg"].Value;
        if (Generating.Match(msg) is { Success: true } g)
        {
            return new FmLogEvent(wall, tick, "generating", g.Groups["id"].Value, "", int.Parse(g.Groups["lv"].Value, CultureInfo.InvariantCulture));
        }
        if (msg.StartsWith(": You have entered ", StringComparison.Ordinal))
        {
            return new FmLogEvent(wall, tick, "entered", msg[": You have entered ".Length..].Trim().TrimEnd('.'));
        }
        if (LoadingScreen.Match(msg) is { Success: true } l)
        {
            return new FmLogEvent(wall, tick, "loading", l.Groups["zone"].Value, "", double.Parse(l.Groups["sec"].Value, CultureInfo.InvariantCulture));
        }
        if (LevelUp.Match(msg) is { Success: true } u)
        {
            return new FmLogEvent(wall, tick, "levelup", u.Groups["name"].Value, u.Groups["class"].Value, int.Parse(u.Groups["lv"].Value, CultureInfo.InvariantCulture));
        }
        if (msg.StartsWith("Wounded Man: ", StringComparison.Ordinal))
        {
            return new FmLogEvent(wall, tick, "play");
        }
        if (Slain.Match(msg) is { Success: true } s)
        {
            return new FmLogEvent(wall, tick, "slain", s.Groups["name"].Value);
        }
        if (Presence.Match(msg) is { Success: true } pr)
        {
            return new FmLogEvent(wall, tick, pr.Groups["what"].Value, pr.Groups["name"].Value);
        }
        return msg == SelectScreenLine || msg == GameClosingLine ? new FmLogEvent(wall, tick, "select") : null;
    }

        public static long Between(FmLogEvent a, FmLogEvent b)
    {
        var wall = (long)(b.Wall - a.Wall).TotalMilliseconds;
        var tick = b.Tick - a.Tick;
        return tick >= 0 && Math.Abs(tick - wall) < 3000 ? tick : Math.Max(0, wall);
    }

    static readonly Regex AreaAct = new(@"^(?<a>\d+)_(?<b>\d+)_", RegexOptions.Compiled);

        public static int ActOf(string areaId)
    {
        if (areaId.StartsWith("2_11_endgame", StringComparison.Ordinal))
        {
            return 11;
        }
        if (AreaAct.Match(areaId) is not { Success: true } m)
        {
            return 0;
        }
        var half = int.Parse(m.Groups["a"].Value, CultureInfo.InvariantCulture);
        var act = int.Parse(m.Groups["b"].Value, CultureInfo.InvariantCulture);
        return half is 1 or 2 && act is >= 1 and <= 10 ? act : 0;
    }

    static readonly Regex Poe2Act = new(@"^G(?<n>\d+)_", RegexOptions.Compiled);

        public static string Poe2Stage(string areaId)
    {
        if (Poe2Act.Match(areaId) is { Success: true } m)
        {
            return "G" + m.Groups["n"].Value;
        }
        if (Regex.IsMatch(areaId, @"^P\d+_"))
        {
            return "P";
        }
        return Regex.IsMatch(areaId, @"^Map[A-Z]") || areaId.Contains("endgame", StringComparison.OrdinalIgnoreCase) ? "end" : "";
    }

    public static bool IsTown(string areaId) => areaId.EndsWith("_town", StringComparison.Ordinal) || areaId.StartsWith("Hideout", StringComparison.Ordinal);

        public static readonly int[] MinLevels = [6, 10, 15, 20, 25, 30, 34, 38, 42, 46];
}

sealed class FmRunSegment
{
    public long RealMs { get; set; }
    public long GameMs { get; set; }
    public long SegRealMs { get; set; }
    public long SegGameMs { get; set; }
    public int Deaths { get; set; }
    public int Level { get; set; }
    public DateTime At { get; set; }
        [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public string? Key { get; set; }
}

sealed class FmRunZone
{
    public string Area { get; set; } = "";
    public long Ms { get; set; }
}

sealed class FmRunRecord
{
    public string Id { get; set; } = "";
    public string Character { get; set; } = "";
    public string Class { get; set; } = "";
    public DateTime StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
        public string State { get; set; } = "running";
    public List<FmRunSegment> Segments { get; set; } = [];
        public bool Group { get; set; }
    public long TotalRealMs { get; set; }
    public long TotalGameMs { get; set; }
    public int Deaths { get; set; }
    public int Level { get; set; }
        public List<FmRunZone> Zones { get; set; } = [];

    public FmRunRecord Clone() => JsonSerializer.Deserialize<FmRunRecord>(JsonSerializer.Serialize(this))!;
}

sealed class FmRunTracker(bool poe2 = false)
{
    readonly bool poe2 = poe2;
    string StartArea => poe2 ? "G1_1" : "1_1_1";
        const int GroupVisits = 5;
        public const long AwayGapMs = 30 * 60 * 1000;

    FmRunRecord? run;
    FmLogEvent? runStart, segStart, areaSince, lastStrand;
    string? genId;
    (string AreaId, FmLogEvent At)? pending;
    string areaId = "", character = "", verifyArea = "";
    long runLoad, segLoad, runAway, segAway, areaAway;
    int segDeaths, act, visitNo;
    DateTime progressed, lastWall = DateTime.MinValue;
    long lastTick = -1;
    bool unverified;
    readonly HashSet<int> visits = [];
        string stage = "";
    readonly HashSet<string> stagesSeen = [];

    public string Stage => stage;

    public FmRunRecord? Active => run;
    public FmLogEvent? RunStart => runStart;
        public bool Waiting => held;
        public FmLogEvent? RunBegan { get; private set; }
    public event Action<string>? Started;
    bool held;
    public FmLogEvent? SegmentStart => segStart;
    public long RunLoadMs => runLoad;
    public long SegmentLoadMs => segLoad;
    public long RunAwayMs => runAway;
    public long SegmentAwayMs => segAway;
    public FmLogEvent? Last { get; private set; }

        bool OffRun(string area) => !poe2 && area.Length > 0 && (FmRunLog.ActOf(area) >= 11 || (FmRunLog.ActOf(area) == 0 && !area.StartsWith("Hideout", StringComparison.Ordinal)));

    public bool InOffRunArea => run is not null && OffRun(areaId);

        public long OffRunNowMs => InOffRunArea && areaSince is { } since && Last is { } last ? Math.Max(0, FmRunLog.Between(since, last) - areaAway) : 0;

        public bool Unverified => run is not null && unverified;

    public event Action<FmRunRecord>? RunEnded;

    public void Feed(string line)
    {
        if (FmRunLog.Parse(line) is { } e)
        {
            Feed(e);
        }
    }

    public void Feed(FmLogEvent e)
    {
        if (e.Wall < lastWall || (e.Wall == lastWall && e.Tick <= lastTick && lastTick - e.Tick < 2000))
        {
            return;
        }
        if (e.Kind is not ("loading" or "joined" or "left"))
        {
            SettlePending(null);
        }
        if (run is not null && Last is { } before)
        {
            var silence = FmRunLog.Between(before, e);
            if (before.Kind == "select" || silence > AwayGapMs || unverified)
            {
                Away(silence);
            }
        }
        if (e.Kind == "select" && run is not null && !unverified)
        {
            unverified = true;
            verifyArea = areaId;
        }
        if (held && run is not null && (e.Kind is "play" or "levelup" || (e.Kind == "generating" && e.Text != StartArea)))
        {
            held = false;
            runStart = segStart = e;
            runLoad = segLoad = runAway = segAway = 0;
            Started?.Invoke(e.Kind == "play" ? "the Wounded Man spoke" : e.Kind == "levelup" ? "the first level" : "the next zone");
        }
        (lastWall, lastTick) = (e.Wall, e.Tick);
        Last = e;
        switch (e.Kind)
        {
            case "generating" when poe2:
                pending = (e.Text, e);
                visitNo++;
                break;
            case "generating":
                genId = e.Text;
                break;
            case "entered":
                pending = (genId ?? "", e);
                genId = null;
                visitNo++;
                break;
            case "joined" or "left":
                NotePresence(e);
                break;
            case "loading":
                if (pending is not null)
                {
                    SettlePending(e.Number * 1000);
                }
                break;
            case "levelup":
                LevelUp(e);
                break;
            case "slain":
                if (run is not null && (character.Length == 0 || string.Equals(e.Text, character, StringComparison.OrdinalIgnoreCase)))
                {
                    segDeaths++;
                    run.Deaths++;
                }
                break;
        }
    }

        public void Paused(long ms)
    {
        if (run is not null && ms > 0)
        {
            Away(ms);
        }
    }

    void Away(long ms)
    {
        runAway += ms;
        segAway += ms;
        areaAway += ms;
    }

    void LevelUp(FmLogEvent e)
    {
        if (run is null)
        {
            return;
        }
        if (character.Length == 0 && e.Number > 3)
        {
            Discard();
            return;
        }
        if (character.Length == 0)
        {
            character = e.Text;
            run.Character = e.Text;
            run.Class = e.Extra;
        }
        else if (run.Segments.Count == 0 && lastStrand is { } strand && runStart is { } began
            && (strand.Wall > began.Wall || (strand.Wall == began.Wall && strand.Tick > began.Tick))
            && (!string.Equals(e.Text, character, StringComparison.OrdinalIgnoreCase)
                || (run.Class.Length > 0 && !string.Equals(e.Extra, run.Class, StringComparison.OrdinalIgnoreCase))
                || (run.Level >= 2 && e.Number <= run.Level)))
        {

            StartRun(strand, silent: true);
            character = e.Text;
            run!.Character = e.Text;
            run.Class = e.Extra;
        }
        if (string.Equals(e.Text, character, StringComparison.OrdinalIgnoreCase))
        {
            run!.Level = (int)e.Number;
            unverified = false;
            progressed = e.Wall;
        }
    }

    void NotePresence(FmLogEvent e)
    {
        if (run is null)
        {
            return;
        }
        var area = pending?.AreaId ?? areaId;
        if (FmRunLog.ActOf(area) is < 1 or > 10 || FmRunLog.IsTown(area) || (character.Length > 0 && string.Equals(e.Text, character, StringComparison.OrdinalIgnoreCase)))
        {
            return;
        }
        visits.Add(visitNo);
        if (visits.Count >= GroupVisits)
        {
            run.Group = true;
        }
    }

        public void Flush() => SettlePending(null);

    public FmRunRecord? Discard()
    {
        var r = run;
        run = null;
        runStart = segStart = null;
        RunBegan = null;
        held = false;
        return r;
    }

        public void EndIfStale(DateTime now, TimeSpan quiet)
    {
        if (run is null || Last is null || now - progressed < quiet)
        {
            return;
        }
        SettlePending(null);
        if (run.Segments.Count == 0)
        {
            Discard();
            return;
        }
        End("incomplete", new FmLogEvent(progressed, Last.Tick, "x"));
    }

    void SettlePending(double? loadMs)
    {
        if (pending is not { } p)
        {
            return;
        }
        pending = null;
        Arrive(p.AreaId, p.At, (long)(loadMs ?? 0));
    }

    void Arrive(string area, FmLogEvent at, long loadMs)
    {
        if (unverified && area == verifyArea && verifyArea.Length > 0 && area != StartArea)
        {
            unverified = false;
        }
        if (run is not null)
        {
            runLoad += loadMs;
            segLoad += loadMs;
            if (areaSince is { } left && OffRun(areaId))
            {
                var off = Math.Max(0, FmRunLog.Between(left, at) - areaAway);
                runAway += off;
                segAway += off;
            }
        }
        var actHere = poe2 ? 0 : FmRunLog.ActOf(area);
        if (area == StartArea)
        {
            lastStrand = at;

            if (!(run is not null && areaId == StartArea && !unverified))
            {
                StartRun(at);
            }
        }
        else if (poe2)
        {
            Poe2Arrive(area, at);
        }
        else if (run is not null && actHere == act + 1 && actHere >= 2 && run.Level >= FmRunLog.MinLevels[act - 1])
        {
            CompleteSegment(at);
            act = actHere;
            if (actHere >= 11)
            {
                End("finished", at);
            }
        }
        if (run is not null && !unverified && !OffRun(area) && !FmRunLog.IsTown(area) && !run.Zones.Any(z => z.Area == area))
        {
            run.Zones.Add(new FmRunZone { Area = area, Ms = Math.Max(0, FmRunLog.Between(runStart!, at) - runAway) });
        }
        areaId = area;
        areaSince = at;
        areaAway = 0;
    }

        void Poe2Arrive(string area, FmLogEvent at)
    {
        var next = FmRunLog.Poe2Stage(area);
        if (run is null || next.Length == 0 || next == stage || character.Length == 0 || unverified)
        {
            return;
        }

        if (stagesSeen.Contains(next) || (next[0] == 'G' && stage.Length > 1 && stage[0] == 'G'
            && int.Parse(next[1..], CultureInfo.InvariantCulture) < int.Parse(stage[1..], CultureInfo.InvariantCulture)))
        {
            return;
        }
        CompleteSegment(at);
        if (next == "end")
        {
            End("finished", at);
            return;
        }
        stage = next;
        stagesSeen.Add(next);
        act++;
    }

    void StartRun(FmLogEvent at, bool silent = false)
    {
        if (run is not null && !silent)
        {
            if (run.Segments.Count == 0)
            {
                Discard();
            }
            else
            {
                End("incomplete", at);
            }
        }
        run = new FmRunRecord { Id = at.Wall.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture), StartedAt = at.Wall };
        runStart = segStart = at;
        RunBegan = at;
        runLoad = segLoad = runAway = segAway = 0;
        held = poe2;
        segDeaths = 0;
        visits.Clear();
        progressed = at.Wall;
        act = 1;
        stage = poe2 ? "G1" : "";
        stagesSeen.Clear();
        stagesSeen.Add(stage);
        character = "";
        unverified = false;
    }

    void CompleteSegment(FmLogEvent at)
    {
        var cumReal = Math.Max(0, FmRunLog.Between(runStart!, at) - runAway);
        var cumGame = Math.Max(0, cumReal - runLoad);
        var prevReal = run!.Segments.Count > 0 ? run.Segments[^1].RealMs : 0;
        var prevGame = run.Segments.Count > 0 ? run.Segments[^1].GameMs : 0;
        run.Segments.Add(new FmRunSegment
        {
            RealMs = cumReal, GameMs = cumGame, SegRealMs = Math.Max(0, cumReal - prevReal), SegGameMs = Math.Max(0, cumGame - prevGame),
            Deaths = segDeaths, Level = run.Level, At = at.Wall, Key = poe2 ? stage : null,
        });
        segStart = at;
        segAway = segLoad = 0;
        segDeaths = 0;
        progressed = at.Wall;
    }

    void End(string state, FmLogEvent at)
    {
        var r = run!;
        r.State = state;
        r.EndedAt = at.Wall;
        r.TotalRealMs = r.Segments.Count > 0 ? r.Segments[^1].RealMs : 0;
        r.TotalGameMs = r.Segments.Count > 0 ? r.Segments[^1].GameMs : 0;
        run = null;
        runStart = segStart = null;
        RunBegan = null;
        held = false;
        RunEnded?.Invoke(r.Clone());
    }
}

sealed class FmSplitStore
{
    sealed class FileData
    {
        public List<FmRunRecord> Runs { get; set; } = [];
        public List<string> Deleted { get; set; } = [];
    }

    readonly string path;
    readonly object gate = new();
    FileData data = new();

    public FmSplitStore(string path)
    {
        this.path = path;
        try
        {
            if (File.Exists(path))
            {
                data = JsonSerializer.Deserialize<FileData>(File.ReadAllText(path)) ?? new();
            }
        }
        catch (Exception e) when (e is JsonException or IOException or UnauthorizedAccessException)
        {
            data = new();
        }
    }

    public List<FmRunRecord> Runs { get { lock (gate) { return [.. data.Runs]; } } }

        public (int Count, string? LastId) Summary { get { lock (gate) { return (data.Runs.Count, data.Runs.Count > 0 ? data.Runs[^1].Id : null); } } }

    public bool IsDeleted(string id) { lock (gate) { return data.Deleted.Contains(id); } }

    public void Save(FmRunRecord run)
    {
        lock (gate)
        {
            if (data.Deleted.Contains(run.Id))
            {
                return;
            }
            data.Runs.RemoveAll(r => r.Id == run.Id);
            data.Runs.Add(run);
            data.Runs.Sort((a, b) => a.StartedAt.CompareTo(b.StartedAt));
            Write();
        }
    }

        public void Prune(DateTime from, HashSet<string> keep)
    {
        lock (gate)
        {
            if (data.Runs.RemoveAll(r => r.StartedAt >= from && !keep.Contains(r.Id)) > 0)
            {
                Write();
            }
        }
    }

    public void Delete(string id)
    {
        lock (gate)
        {
            data.Runs.RemoveAll(r => r.Id == id);
            if (!data.Deleted.Contains(id))
            {
                data.Deleted.Add(id);
            }
            Write();
        }
    }

    void Write()
    {
        try
        {
            File.WriteAllText(path + ".tmp", JsonSerializer.Serialize(data));
            File.Move(path + ".tmp", path, overwrite: true);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {

        }
    }
}

sealed partial class MainForm
{
    FmRunTracker splitTracker = new();
    FmSplitStore? splitStore;
    bool splitsReady, splitPending, splitGameUp = true;
    readonly List<string> splitWaiting = [];
    readonly HashSet<string> splitReadIds = [];
    readonly System.Windows.Forms.Timer splitTimer = new() { Interval = 1000 };
    DateTime splitFed = DateTime.MinValue, splitStaleAt = DateTime.MinValue, splitGameAt = DateTime.MinValue, splitSentAt = DateTime.MinValue;
    string splitSent = "";

    void StartSplits()
    {
        var store = new FmSplitStore(Path.Combine(root, "splits.json"));
        splitStore = store;
        var path = LogPath;
        var readFile = Path.Combine(root, "splits-read.json");
        FmLoadThen(() =>
        {
            var tracker = NewSplitTracker(store);
            var first = DateTime.MaxValue;
            SplitReadPlace? place = null;
            try
            {
                using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                var end = stream.Length;
                var head = SplitHead(stream);

                var from = SplitReadPlace.Load(readFile) is { } saved && saved.Offset <= end && saved.Head == head[..Math.Min(head.Length, saved.Head.Length)] ? saved.Offset : 0;
                var zones = new List<(DateTime Wall, long Tick, long Offset)>();
                var complete = FmReadLines(stream, from, end, (line, at) =>
                {
                    if (FmRunLog.Parse(line) is { } e)
                    {
                        if (e.Wall < first)
                        {
                            first = e.Wall;
                        }
                        if (e.Kind == "generating")
                        {
                            zones.Add((e.Wall, e.Tick, at));
                        }
                        tracker.Feed(e);
                    }
                });

                var resume = complete;
                if (zones.Count > 0)
                {
                    resume = Math.Min(resume, zones[^1].Offset);
                }
                if ((tracker.RunBegan ?? tracker.RunStart) is { } began)
                {
                    var at = zones.FindLastIndex(z => z.Wall < began.Wall || (z.Wall == began.Wall && z.Tick <= began.Tick));
                    resume = Math.Min(resume, at >= 0 ? zones[at].Offset : from);
                }
                place = new SplitReadPlace { Offset = resume, Head = head };
                log.Write($"Splits: read the log from {from / 1024} KB to {end / 1024} KB");
            }
            catch (Exception e)
            {
                log.Write("Splits: the log could not be read (" + e.Message + ")");
            }
            void Done()
            {
                place?.Save(readFile);
                splitTracker = tracker;
                foreach (var l in splitWaiting)
                {
                    splitTracker.Feed(l);
                }
                splitWaiting.Clear();
                splitTracker.EndIfStale(DateTime.Now, TimeSpan.FromHours(6));
                if (splitTracker.Active is { } a && store.IsDeleted(a.Id))
                {
                    splitTracker.Discard();
                }
                if (first != DateTime.MaxValue)
                {
                    store.Prune(first, splitReadIds);
                }
                splitsReady = true;
                log.Write($"Splits: {store.Runs.Count} runs" + (splitTracker.Active is { } run ? $", timing one in act {run.Segments.Count + 1}" : ""));
                FmTellSplits(force: true);
            }
            return Done;
        });
        splitTimer.Tick += (_, _) => SplitTick();
        splitTimer.Start();
        FormClosed += (_, _) => splitTimer.Dispose();
    }

        sealed class SplitReadPlace
    {
        public long Offset { get; set; }
        public string Head { get; set; } = "";

        public static SplitReadPlace? Load(string file)
        {
            try
            {
                return File.Exists(file) ? JsonSerializer.Deserialize<SplitReadPlace>(File.ReadAllText(file)) : null;
            }
            catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
            {
                return null;
            }
        }

        public void Save(string file)
        {
            try
            {
                File.WriteAllText(file, JsonSerializer.Serialize(this));
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
            }
        }
    }

        static string SplitHead(FileStream stream)
    {
        var b = new byte[(int)Math.Min(64, stream.Length)];
        stream.Seek(0, SeekOrigin.Begin);
        stream.ReadExactly(b);
        return Convert.ToHexString(b);
    }

        static long FmReadLines(FileStream stream, long from, long end, Action<string, long> line)
    {
        stream.Seek(from, SeekOrigin.Begin);
        var buffer = new byte[1 << 16];
        var part = new byte[4096];
        var partLength = 0;
        long pos = from, lineStart = from;
        while (pos < end)
        {
            var n = stream.Read(buffer, 0, (int)Math.Min(buffer.Length, end - pos));
            if (n <= 0)
            {
                break;
            }
            var i = 0;
            while (i < n)
            {
                var cut = buffer.AsSpan(i, n - i).IndexOf((byte)'\n');
                var take = cut < 0 ? n - i : cut;
                if (cut < 0 || partLength > 0)
                {
                    if (partLength + take > part.Length)
                    {
                        Array.Resize(ref part, Math.Max(part.Length * 2, partLength + take));
                    }
                    Buffer.BlockCopy(buffer, i, part, partLength, take);
                    partLength += take;
                }
                if (cut < 0)
                {
                    break;
                }
                var text = partLength > 0 ? Encoding.UTF8.GetString(part, 0, partLength) : Encoding.UTF8.GetString(buffer, i, take);
                partLength = 0;
                line(text.TrimEnd('\r'), lineStart);
                i += take + 1;
                lineStart = pos + i;
            }
            pos += n;
        }
        if (partLength > 0)
        {
            line(Encoding.UTF8.GetString(part, 0, partLength).TrimEnd('\r'), lineStart);
        }
        return lineStart;
    }

    FmRunTracker NewSplitTracker(FmSplitStore store)
    {
        var t = new FmRunTracker();
        t.RunEnded += r =>
        {
            lock (splitReadIds)
            {
                splitReadIds.Add(r.Id);
            }
            store.Save(r);
        };
        return t;
    }

        void FmSplitLine(string line)
    {
        if (catchingUp)
        {
            return;
        }
        if (!splitsReady)
        {
            splitWaiting.Add(line);
            return;
        }
        if (FmRunLog.Parse(line) is not { } e)
        {
            return;
        }
        splitTracker.Feed(e);
        splitFed = DateTime.UtcNow;
        splitPending = true;
        FmTellSplits();
    }

    void SplitTick()
    {
        if (!splitsReady)
        {
            return;
        }
        if (splitPending && (DateTime.UtcNow - splitFed).TotalMilliseconds > 1500)
        {
            splitTracker.Flush();
            splitPending = false;
        }
        if ((DateTime.UtcNow - splitStaleAt).TotalMinutes >= 1)
        {
            splitStaleAt = DateTime.UtcNow;
            splitTracker.EndIfStale(DateTime.Now, TimeSpan.FromHours(6));
        }
        if ((DateTime.UtcNow - splitGameAt).TotalSeconds >= 10)
        {
            splitGameAt = DateTime.UtcNow;
            splitGameUp = FmGameRunning();
        }
        FmTellSplits();
        Split2Tick();
    }

    bool SplitMessage(string type, JsonElement message)
    {
        switch (type)
        {
            case "fmsplitsget":
                FmTellSplits(force: true);
                FmTellSplits2(force: true);
                return true;
            case "fmsplitsdelete" when message.TryGetProperty("game", out var g) && g.GetString() == "poe2" && message.TryGetProperty("id", out var id2) && id2.GetString() is { Length: > 0 } runId2:
                if (split2Tracker.Active?.Id == runId2)
                {
                    split2Tracker.Discard();
                }
                split2Store?.Delete(runId2);
                FmTellSplits2(force: true);
                return true;
            case "fmsplitsdelete" when message.TryGetProperty("id", out var id) && id.GetString() is { Length: > 0 } runId:
                if (splitTracker.Active?.Id == runId)
                {
                    splitTracker.Discard();
                }
                splitStore?.Delete(runId);
                FmTellSplits(force: true);
                return true;
        }
        return false;
    }

        void FmTellSplits(bool force = false)
    {
        if (splitStore is null)
        {
            return;
        }
        var now = DateTime.Now;
        var t = splitTracker;
        var live = t.Active;

        if (live is not null && live.Character.Length > 0 && charStatus == "ok" && CharCurrent is { } who && !string.Equals(who.Name, live.Character, StringComparison.OrdinalIgnoreCase))
        {
            live = null;
        }
        var frozen = true;
        if (live is not null && t.RunStart is not null && !t.Waiting && t.Last is { } was)
        {
            frozen = was.Kind == "select" || !splitGameUp || t.InOffRunArea || t.Unverified
                || Math.Max(0, (long)(now - was.Wall).TotalMilliseconds) > FmRunTracker.AwayGapMs;
        }

        var (count, lastId) = splitStore.Summary;
        var key = $"{splitsReady}|{live?.Id}|{live?.Segments.Count}|{frozen}|{live?.Level}|{live?.Deaths}|{live?.Character}|{count}|{lastId}";
        if (!force && key == splitSent && (DateTime.UtcNow - splitSentAt).TotalSeconds < 15)
        {
            return;
        }
        splitSent = key;
        splitSentAt = DateTime.UtcNow;
        var active = live?.Clone();
        long real = 0, game = 0, segReal = 0, segGame = 0;
        if (active is not null && !t.Waiting && t.RunStart is { } start && t.Last is { } last)
        {
            frozen = last.Kind == "select" || !splitGameUp || t.InOffRunArea || t.Unverified;
            var since = frozen ? 0 : Math.Max(0, (long)(now - last.Wall).TotalMilliseconds);
            if (since > FmRunTracker.AwayGapMs)
            {
                since = 0;
                frozen = true;
            }
            var off = t.OffRunNowMs;
            real = Math.Max(0, FmRunLog.Between(start, last) - t.RunAwayMs - off) + since;
            game = Math.Max(0, real - t.RunLoadMs);
            segReal = t.SegmentStart is { } ss ? Math.Max(0, FmRunLog.Between(ss, last) - t.SegmentAwayMs - off) + since : 0;
            segGame = Math.Max(0, segReal - t.SegmentLoadMs);
        }
        var runs = splitStore.Runs;
        var group = active?.Group ?? false;
        var basis = runs.Where(r => r.Group == group).ToList();
        object Table(bool inGame)
        {
            long Cum(FmRunSegment s) => inGame ? s.GameMs : s.RealMs;
            long Seg(FmRunSegment s) => inGame ? s.SegGameMs : s.SegRealMs;
            var pb = basis.Where(r => r.State == "finished" && r.Segments.Count >= 10).OrderBy(r => inGame ? r.TotalGameMs : r.TotalRealMs).FirstOrDefault();
            var best = Enumerable.Range(0, 10).Select(i => basis.Where(r => r.Segments.Count > i).Select(r => Seg(r.Segments[i])).Where(x => x > 0).DefaultIfEmpty(0).Min()).ToArray();
            return new
            {
                pb = pb is null ? null : pb.Segments.Take(10).Select(Cum).ToArray(),
                pbSeg = pb is null ? null : pb.Segments.Take(10).Select(Seg).ToArray(),
                pbWho = pb?.Character ?? "",
                pbWhen = pb?.StartedAt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "",
                best,
                sumOfBest = best.All(x => x > 0) ? best.Sum() : (long?)null,
            };
        }
        var view = new
        {
            type = "fmsplits",
            ready = splitsReady,
            group,
            active = active is null ? null : new
            {
                id = active.Id, character = active.Character, cls = active.Class, level = active.Level, deaths = active.Deaths,
                act = Math.Min(active.Segments.Count + 1, 10), frozen, real, game, segReal, segGame,
                segments = active.Segments.Select(s => new { real = s.RealMs, game = s.GameMs, segReal = s.SegRealMs, segGame = s.SegGameMs, s.Level, s.Deaths }),
            },
            real = Table(false),
            game = Table(true),
            runs = runs.Where(r => r.Segments.Count > 0).OrderByDescending(r => r.StartedAt).Take(40).Select(r => new
            {
                id = r.Id, character = r.Character, cls = r.Class, started = r.StartedAt.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                state = r.State, acts = r.Segments.Count, real = r.TotalRealMs, game = r.TotalGameMs, r.Deaths, r.Group,
            }),
        };
        Post(view);
    }

    FmRunTracker split2Tracker = new(poe2: true);
    FmSplitStore? split2Store;
    bool splits2Ready, split2Pending;
    readonly List<string> split2Waiting = [];
    readonly HashSet<string> split2ReadIds = [];
    DateTime split2Fed = DateTime.MinValue, split2StaleAt = DateTime.MinValue, split2SentAt = DateTime.MinValue;
    string split2Sent = "";

        void StartSplits2(string path)
    {
        if (split2Store is not null)
        {
            return;
        }
        var store = new FmSplitStore(Path.Combine(root, "splits2.json"));
        split2Store = store;
        FmLoadThen(() =>
        {
            var tracker = new FmRunTracker(poe2: true);
            tracker.RunEnded += r =>
            {
                lock (split2ReadIds)
                {
                    split2ReadIds.Add(r.Id);
                }
                store.Save(r);
            };
            var first = DateTime.MaxValue;
            try
            {
                using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                using var reader = new StreamReader(stream, Encoding.UTF8, true, 1 << 16);
                string? line;
                while ((line = reader.ReadLine()) is not null)
                {
                    if (FmRunLog.Parse(line) is { } e)
                    {
                        if (e.Wall < first)
                        {
                            first = e.Wall;
                        }
                        tracker.Feed(e);
                    }
                }
            }
            catch (Exception e)
            {
                log.Write("Splits (PoE 2): the log could not be read (" + e.Message + ")");
            }
            void Done()
            {
                split2Tracker = tracker;
                tracker.Started += why => log.Write("Splits (Path of Exile 2): the run clock started at " + why + ", not at the Riverbank's loading");
                foreach (var l in split2Waiting)
                {
                    split2Tracker.Feed(l);
                }
                split2Waiting.Clear();
                split2Tracker.EndIfStale(DateTime.Now, TimeSpan.FromHours(6));
                if (split2Tracker.Active is { } a && store.IsDeleted(a.Id))
                {
                    split2Tracker.Discard();
                }
                if (first != DateTime.MaxValue)
                {
                    store.Prune(first, split2ReadIds);
                }
                splits2Ready = true;
                log.Write($"Splits (PoE 2): {store.Runs.Count} runs" + (split2Tracker.Active is not null ? $", timing one in {split2Tracker.Stage}" : ""));
                FmTellSplits2(force: true);
            }
            return Done;
        });
    }

        void FmSplit2Line(string line)
    {
        if (split2Store is null)
        {
            return;
        }
        if (!splits2Ready)
        {
            split2Waiting.Add(line);
            return;
        }
        if (FmRunLog.Parse(line) is not { } e)
        {
            return;
        }
        split2Tracker.Feed(e);
        split2Fed = DateTime.UtcNow;
        split2Pending = true;
        FmTellSplits2();
    }

    bool? g3FrontSaid;
    DateTime g3FrontAt;

    void Split2Tick()
    {

        var front = GameInFront();
        if (front != g3FrontSaid || (DateTime.UtcNow - g3FrontAt).TotalSeconds >= 15)
        {
            g3FrontSaid = front;
            g3FrontAt = DateTime.UtcNow;
            Post(new { type = "g3front", on = front });
        }
        if (!splits2Ready)
        {
            return;
        }
        if (split2Pending && (DateTime.UtcNow - split2Fed).TotalMilliseconds > 1500)
        {
            split2Tracker.Flush();
            split2Pending = false;
        }
        if ((DateTime.UtcNow - split2StaleAt).TotalMinutes >= 1)
        {
            split2StaleAt = DateTime.UtcNow;
            split2Tracker.EndIfStale(DateTime.Now, TimeSpan.FromHours(6));
        }
        FmTellSplits2();
    }

        static List<string> Split2Stages(IEnumerable<FmRunRecord> runs, FmRunRecord? active, string activeStage)
    {
        var order = new List<string>();
        foreach (var r in runs.Append(active).OfType<FmRunRecord>().OrderByDescending(r => r.Segments.Count))
        {
            foreach (var k in r.Segments.Select(s => s.Key ?? ""))
            {
                if (k.Length > 0 && !order.Contains(k))
                {
                    order.Add(k);
                }
            }
        }
        if (activeStage.Length > 0 && !order.Contains(activeStage))
        {
            order.Add(activeStage);
        }
        if (order.Count == 0)
        {
            order.Add("G1");
        }
        return order;
    }

        void FmTellSplits2(bool force = false)
    {
        if (split2Store is null)
        {
            return;
        }
        var now = DateTime.Now;
        var t = split2Tracker;
        var live = t.Active;
        var frozen = true;
        if (live is not null && t.RunStart is not null && !t.Waiting && t.Last is { } was)
        {
            frozen = was.Kind == "select" || !splitGameUp || t.Unverified || Math.Max(0, (long)(now - was.Wall).TotalMilliseconds) > FmRunTracker.AwayGapMs;
        }
        var (count, lastId) = split2Store.Summary;
        var key = $"{splits2Ready}|{live?.Id}|{live?.Segments.Count}|{frozen}|{screenPausedAt is not null}|{live?.Level}|{live?.Deaths}|{live?.Character}|{count}|{lastId}";
        if (!force && key == split2Sent && (DateTime.UtcNow - split2SentAt).TotalSeconds < 15)
        {
            return;
        }
        split2Sent = key;
        split2SentAt = DateTime.UtcNow;
        var active = live?.Clone();
        long real = 0, game = 0, segReal = 0, segGame = 0;
        if (active is not null && !t.Waiting && t.RunStart is { } start && t.Last is { } last)
        {
            frozen = last.Kind == "select" || !splitGameUp || t.Unverified;
            var since = frozen ? 0 : Math.Max(0, (long)(now - last.Wall).TotalMilliseconds);
            if (since > FmRunTracker.AwayGapMs)
            {
                since = 0;
                frozen = true;
            }

            if (!frozen && screenPausedAt is { } pausedAt)
            {
                since = Math.Max(0, (long)(pausedAt - last.Wall).TotalMilliseconds);
                frozen = true;
            }
            real = Math.Max(0, FmRunLog.Between(start, last) - t.RunAwayMs) + since;
            game = Math.Max(0, real - t.RunLoadMs);
            segReal = t.SegmentStart is { } ss ? Math.Max(0, FmRunLog.Between(ss, last) - t.SegmentAwayMs) + since : 0;
            segGame = Math.Max(0, segReal - t.SegmentLoadMs);
        }
        var runs = split2Store.Runs;
        var stages = Split2Stages(runs, active, active is null ? "" : t.Stage);
        object Table(bool inGame)
        {
            long Cum(FmRunSegment s) => inGame ? s.GameMs : s.RealMs;
            long Seg(FmRunSegment s) => inGame ? s.SegGameMs : s.SegRealMs;
            var pb = runs.Where(r => r.State == "finished" && r.Segments.Count > 0).OrderBy(r => inGame ? r.TotalGameMs : r.TotalRealMs).FirstOrDefault();
            long? PbAt(string k, Func<FmRunSegment, long> f) => pb?.Segments.FirstOrDefault(s => s.Key == k) is { } s ? f(s) : null;
            var best = stages.Select(k => runs.SelectMany(r => r.Segments).Where(s => s.Key == k).Select(Seg).Where(x => x > 0).DefaultIfEmpty(0).Min()).ToArray();
            return new
            {
                pb = pb is null ? null : stages.Select(k => PbAt(k, Cum)).ToArray(),
                pbSeg = pb is null ? null : stages.Select(k => PbAt(k, Seg)).ToArray(),
                pbTotal = pb is null ? (long?)null : inGame ? pb.TotalGameMs : pb.TotalRealMs,
                pbWho = pb?.Character ?? "",
                pbWhen = pb?.StartedAt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "",
                best,
                sumOfBest = pb is not null && best.All(x => x > 0) ? best.Sum() : (long?)null,
            };
        }
        var view = new
        {
            type = "fmsplits2",
            ready = splits2Ready,
            group = false,
            stages,
            active = active is null ? null : new
            {
                id = active.Id, character = active.Character, cls = active.Class, level = active.Level, deaths = active.Deaths,
                act = stages.IndexOf(t.Stage) + 1, stage = t.Stage, frozen, real, game, segReal, segGame,
                segments = active.Segments.Select(s => new { key = s.Key, real = s.RealMs, game = s.GameMs, segReal = s.SegRealMs, segGame = s.SegGameMs, s.Level, s.Deaths }),
            },
            real = Table(false),
            game = Table(true),
            runs = runs.Where(r => r.Segments.Count > 0).OrderByDescending(r => r.StartedAt).Take(40).Select(r => new
            {
                id = r.Id, character = r.Character, cls = r.Class, started = r.StartedAt.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                state = r.State, acts = r.Segments.Count, stage = r.Segments[^1].Key, real = r.TotalRealMs, game = r.TotalGameMs, r.Deaths, r.Group,
            }),

            race = runs.Where(r => r.Id != active?.Id && r.Zones.Count > 1 && !r.Group).Select(r => new
            {
                id = r.Id, character = r.Character, zones = r.Zones.Select(z => new object[] { z.Area, Math.Round(z.Ms / 1000.0, 1) }),
            }),
            activeZones = active?.Zones.Select(z => new object[] { z.Area, Math.Round(z.Ms / 1000.0, 1) }),
        };
        Post(view);
    }
}
