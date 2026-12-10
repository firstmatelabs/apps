// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace LabMate;

sealed partial class MainForm
{
    FmMapFit.Track? mapTrack;
    string? mapFrom;
    string mapZone = "", mapState = "";
    uint mapSeed;
    bool mapBusy, mapMaking;
    DateTime mapAskedAt;
    int mapLooks, mapSure;
    double mapMsSum;
    readonly HashSet<string> mapSizeSaid = [];
    (string Area, uint Seed, double X, double Y)? mapDoor;
    bool mapDoorIn;

        void MapStart(JsonElement m)
    {
        double N(string k) => m.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetDouble() : 0;
        var area = m.TryGetProperty("area", out var a) ? a.GetString() ?? "" : "";
        mapDoor = (area, (uint)N("seed"), N("x"), N("y"));
        mapDoorIn = false;
        GuessDoor();
        log.Write($"Map spot: from the door, {(m.TryGetProperty("why", out var w) ? w.GetString() : "")}, at {N("x"):0},{N("y"):0} in {area}");
    }

    FmGuess? mapGuess;
    bool mapNearMiss;
    DateTime mapWholeAt;
    DateTime guessSureAt;

        Rectangle? MapPart(Rectangle g) => mapGuess is { Ready: true } q && !mapNearMiss && guessSureAt != default && (DateTime.UtcNow - mapWholeAt).TotalSeconds < 12 && q.Spread < 60 && (DateTime.UtcNow - guessSureAt).TotalSeconds < 60 ? FmMapFit.Square(g.Size) : null;

        void GuessNew(string data)
    {
        mapGuess = null;
        mapNearMiss = false;
        guessSureAt = default;
        if (mapTrack is null)
        {
            return;
        }
        try
        {
            var o = JsonNode.Parse(data)!;
            mapGuess = new FmGuess(Convert.FromBase64String(o["floor"]!.GetValue<string>()), o["bw"]!.GetValue<int>(), o["bh"]!.GetValue<int>(), o["step"]!.GetValue<int>()) { Speed = guessSpeed };
            GuessDoor();
            GuessLine();
        }
        catch (Exception e) when (e is JsonException or FormatException or InvalidOperationException or NullReferenceException)
        {
            log.Write("Arrow: no floor to guess on (" + e.GetType().Name + ")");
        }
    }

        bool MapCan() => zoneGame == "poe2" && !fmSelect2 && !mapBusy && asideOpen.Count == 0 && !bossSeen && !DeathScreenUp && !LoadingHides && screenPausedAt is null
        && zoneEntry is { } z && !MapNoTown(z.Area) && !MapNoTown(here2Area);

        static bool MapNoTown(string? area) => BossBarTown(area) && !(area is not null && Fm2TownsBuilt.Contains(area));

        LookKind MapMaybe(bool ask = false)
    {
        if (!MapCan() || (!ask && (DateTime.UtcNow - mapAskedAt).TotalMilliseconds < 400) || !AsideGameRect(out var g) || !MapSizeOk(g) || !MapReady())
        {
            return LookKind.None;
        }
        if (!ask)
        {
            mapAskedAt = DateTime.UtcNow;
        }
        return LookKind.Map;
    }

        static IEnumerable<Rectangle> MapHudIn(Rectangle g)
    {
        int inset = (int)((g.Width - (g.Height * 16 / 9.0)) / 2), wide = inset + (int)(0.60 * g.Height), low = (int)(0.70 * g.Height), corner = inset + (int)(0.42 * g.Height);
        return inset < 40 ? [] : [new(g.Left, g.Top + low, wide, g.Height - low), new(g.Right - wide, g.Top + low, wide, g.Height - low), new(g.Right - corner, g.Top, corner, (int)(0.30 * g.Height))];
    }

    bool MapSizeOk(Rectangle g)
    {

        var shape = g.Height == 0 ? 0 : g.Width / (double)g.Height;
        var tested = (g.Width, g.Height) is (3440, 1440) or (2560, 1600) or (2560, 1440);
        if (g.Height < 300)
        {
            return false;
        }
        if (!tested && mapSizeSaid.Add($"{g.Width}x{g.Height}"))
        {
            PlayCount($"arrow untested size {g.Width}x{g.Height}");
            log.Write(FormattableString.Invariant($"Map spot: on at {g.Width}x{g.Height}, a size not tested yet (shape {shape:0.00})"));
        }
        if (!MapZoomOk())
        {
            if (mapSizeSaid.Add("zoom"))
            {
                PlayCount("arrow off, map zoom");
                log.Write("Map spot: off, the game's map zoom isn't the tested one");
            }
            return false;
        }
        return true;
    }

        bool MapReady()
    {
        if (zoneData is not { } data || zoneEntry is not { } z)
        {
            return false;
        }
        if (ReferenceEquals(data, mapFrom))
        {
            return mapTrack is not null;
        }
        if (mapMaking)
        {
            return false;
        }
        mapMaking = true;
        _ = Task.Run(() =>
        {
            FmMapFit.Track? made = null;
            var say = "";
            var seed = 0u;
            try
            {
                var sw = System.Diagnostics.Stopwatch.StartNew();
                var o = JsonNode.Parse(data)!;
                seed = (uint)(o["seed"]?.GetValue<long>() ?? 0);
                var road = o["road"]?.GetValue<string>() ?? "";
                var floor = road.Length > 0 ? road : o["floor"]?.GetValue<string>() ?? "";
                int bw = o["bw"]?.GetValue<int>() ?? 0, bh = o["bh"]?.GetValue<int>() ?? 0, step = o["step"]?.GetValue<int>() ?? 0;
                var bits = Convert.FromBase64String(floor);
                if (o["matched"]?.GetValue<bool>() == true && bw > 0 && bh > 0 && step > 0 && bits.Length * 8 >= bw * bh && (long)bw * step * bh * step < 60_000_000)
                {
                    made = new FmMapFit.Track(new FmMapFit.Plan(bits, bw, bh, step, grow: true)) { Town = BossBarTown(z.Area) };
                    say = $"floor ready in {sw.ElapsedMilliseconds} ms ({(road.Length > 0 ? "the route floor" : "the drawn floor")})";
                }
                else
                {
                    say = "off here, no matched floor";
                }
            }
            catch (Exception e) when (e is JsonException or FormatException or InvalidOperationException or OutOfMemoryException or OverflowException)
            {
                say = "off here, the floor could not be read (" + e.GetType().Name + ")";
            }
            try
            {
                BeginInvoke(() =>
                {
                    mapMaking = false;
                    if (zoneEntry is not { } now || now.Seed != z.Seed || now.Area != z.Area)
                    {
                        return;
                    }
                    if (made is not null && seed != z.Seed)
                    {
                        return;
                    }
                    mapFrom = data;
                    mapTrack = made;
                    mapZone = z.Area;
                    mapSeed = z.Seed;
                    mapState = "";
                    GuessNew(data);
                    log.Write($"Map spot: {z.Area} {say}");
                });
            }
            catch (InvalidOperationException)
            {

            }
        });
        return false;
    }

        void MapLook(Bitmap pic, Rectangle g, List<Rectangle> ours, double grabMs, Rectangle? part)
    {
        if (mapTrack is not { } track || zoneEntry is not { } z || z.Seed != mapSeed || z.Area != mapZone || !MapCan())
        {
            pic.Dispose();
            return;
        }
        if (mapDoor is { } door && !mapDoorIn && door.Area == z.Area && door.Seed == z.Seed)
        {
            mapDoorIn = true;
            track.Start(door.X, door.Y, Environment.TickCount64 / 1000.0);
        }
        if (FmHudCentred())
        {
            ours = [.. ours, .. MapHudIn(g)];
        }
        mapBusy = true;
        var gain = HdrGain();
        var guess = mapGuess is { Ready: true } q ? (q.X, q.Y, Reach: 90 + Math.Min(60, q.Spread)) : default;
        _ = Task.Run(() =>
        {
            (double X, double Y)? at = null;
            var why = "failed";
            FmMapFit.Look? seen = null;
            var sw = System.Diagnostics.Stopwatch.StartNew();
            var pri = Thread.CurrentThread.Priority;
            try
            {
                Thread.CurrentThread.Priority = ThreadPriority.BelowNormal;
                if (gain > 1)
                {
                    FmHdr.Undo(pic, gain);
                }
                var (px, w, h) = FmMapFit.Shrink(pic, g.Size, part);
                var k = (double)FmMapFit.High / g.Height;

                var off = ours.Where(r => (long)r.Width * r.Height < (long)g.Width * g.Height / 4)
                    .Select(r => Rectangle.FromLTRB((int)((r.Left - g.Left) * k) - 2, (int)((r.Top - g.Top) * k) - 2, (int)((r.Right - g.Left) * k) + 3, (int)((r.Bottom - g.Top) * k) + 3)).ToList();
                (at, why, seen) = part is { } sq ? track.Near(px, w, h, Environment.TickCount64 / 1000.0, off, sq, (guess.X, guess.Y), guess.Reach) : track.Next(px, w, h, Environment.TickCount64 / 1000.0, off);
            }
            catch (Exception e) when (e is ExternalException or ArgumentException or InvalidOperationException or OutOfMemoryException or IndexOutOfRangeException)
            {
                why = "failed (" + e.GetType().Name + ")";
            }
            finally
            {
                Thread.CurrentThread.Priority = pri;
                pic.Dispose();
            }
            var ms = sw.Elapsed.TotalMilliseconds;
            try
            {
                BeginInvoke(() => MapSeen(z.Area, z.Seed, at, why, seen, ms, grabMs));
            }
            catch (InvalidOperationException)
            {

            }
        });
    }

    void MapSeen(string area, uint seed, (double X, double Y)? at, string why, FmMapFit.Look? seen, double ms, double grabMs)
    {
        mapBusy = false;
        loadRead.Add(ms);
        if (zoneEntry is not { } z || z.Seed != seed || z.Area != area)
        {
            return;
        }
        if (!why.Contains("near the guess", StringComparison.Ordinal) && at is not null)
        {
            mapWholeAt = DateTime.UtcNow;
        }
        mapNearMiss = why.StartsWith("not sure near", StringComparison.Ordinal);
        mapLooks++;
        mapSure += at is null ? 0 : 1;
        mapMsSum += ms;
        SelfCheckMap(why.StartsWith("sure", StringComparison.Ordinal), why, area, seed);
        if (why.StartsWith("sure", StringComparison.Ordinal) && at is { } first && mapDoor is { } door && door.Area == area && door.Seed == seed)
        {
            log.Write($"Map spot: from the door, the first sure look is {Math.Sqrt(Math.Pow(first.X - door.X, 2) + Math.Pow(first.Y - door.Y, 2)):0} from it");
            mapDoor = null;
        }
        var now = at is null ? why : why == "nearest" ? why : "sure";
        if (now != mapState || mapLooks >= 60)
        {
            log.Write(FormattableString.Invariant($"Map spot: {(at is { } p ? $"{why} at {p.X:0},{p.Y:0}" : why)} in {area} (ratio {seen?.Ratio ?? 0:0.00}, lines {seen?.Lines ?? 0:0}, {ms:0} ms + grab {grabMs:0} ms); since the last line {mapSure} of {mapLooks} looks sure, {mapMsSum / mapLooks:0} ms each"));
            mapState = now;
            mapLooks = mapSure = 0;
            mapMsSum = 0;
        }
        if (at is { } s)
        {
            if (why != "nearest")
            {
                PlayPlace(area, seed, s.X, s.Y);
            }
            GuessSeen(s.X, s.Y, why);
            Post(new { type = "mapspot", area, seed, x = Math.Round(s.X), y = Math.Round(s.Y), soft = why == "nearest" });
        }
    }
}
