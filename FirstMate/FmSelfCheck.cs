// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Globalization;

namespace LabMate;

sealed partial class MainForm
{
    readonly Dictionary<string, string> gameSet = new(StringComparer.Ordinal);
    DateTime gameSetFileAt, gameSetAt;
    int[] walkKeys = [0x57, 0x41, 0x53, 0x44];
    string gameSetSaid = "", selfSaid = "";
    int selfNone;
    bool? selfOnNow;
    bool selfOnRead;

        bool? selfOn
    {
        get
        {
            if (!selfOnRead)
            {
                selfOnRead = true;
                try { selfOnNow = File.Exists(SelfStateFile) ? File.ReadAllText(SelfStateFile).Trim() switch { "on" => true, "off" => false, _ => null } : null; }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException) { selfOnNow = null; }
            }
            return selfOnNow;
        }
        set
        {
            if (value == selfOn)
            {
                return;
            }
            selfOnNow = value;
            try { File.WriteAllText(SelfStateFile, value switch { true => "on", false => "off", null => "" }); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) {  }
        }
    }

    string SelfStateFile => Path.Combine(root, "map-state.txt");
    bool? selfMapOk;

    string SelfFile => Path.Combine(root, "map-checked.txt");

    bool SelfMapOk => selfMapOk ??= File.Exists(SelfFile);

    void GameSetRead()
    {
        if ((DateTime.UtcNow - gameSetAt).TotalSeconds < 5)
        {
            return;
        }
        gameSetAt = DateTime.UtcNow;
        try
        {
            var f = AsideConfigFile;
            if (!File.Exists(f) || File.GetLastWriteTimeUtc(f) == gameSetFileAt)
            {
                return;
            }
            var at = File.GetLastWriteTimeUtc(f);
            var keys = false;
            var got = new Dictionary<string, string>(StringComparer.Ordinal);
            var lines = FmReadShared(f);
            var section = FmKeySection(lines);
            foreach (var raw in lines)
            {
                var l = raw.Trim();
                if (l.StartsWith('['))
                {
                    keys = l.Equals(section, StringComparison.OrdinalIgnoreCase);
                    continue;
                }
                var i = l.IndexOf('=');
                if (i > 0 && (keys ? l.StartsWith("move_", StringComparison.Ordinal) || l.StartsWith("open_map=", StringComparison.Ordinal)
                    : l.StartsWith("minimap_", StringComparison.Ordinal) || l.StartsWith("hdr=", StringComparison.Ordinal)))
                {
                    got[l[..i]] = l[(i + 1)..];
                }
            }
            gameSetFileAt = at;
            gameSet.Clear();
            foreach (var (k, v) in got)
            {
                gameSet[k] = v;
            }
            static int Key(string? v) => int.TryParse((v ?? "").Split(' ')[0], out var n) ? n : 0;
            if (gameSet.ContainsKey("move_up"))
            {
                walkKeys = [.. new[] { "move_up", "move_left", "move_down", "move_right" }.Select(k => Key(gameSet.GetValueOrDefault(k))).Where(k => k > 4)];
            }
            var say = $"Setup: walking {(walkKeys.Length == 0 ? "with the mouse" : "with " + string.Join(" ", walkKeys.Select(k => (Keys)k)))}, map key {MapKeyName}, map zoom {gameSet.GetValueOrDefault("minimap_zoom", "?")}, "
                + $"walkable {gameSet.GetValueOrDefault("minimap_walkability_alpha", "?")}, landscape {gameSet.GetValueOrDefault("minimap_geometry_alpha", "?")}, the game's HDR {gameSet.GetValueOrDefault("hdr", "?")}, Centred HUD {(FmHudCentred() ? "on" : "off")}";
            if (say != gameSetSaid)
            {
                gameSetSaid = say;
                log.Write(say);
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {

        }
    }

        string MapKeyName => int.TryParse(gameSet.GetValueOrDefault("open_map", "9").Split(' ')[0], out var k) && k > 0 ? ((Keys)k).ToString() : "Tab";

        bool MapZoomOk()
    {
        GameSetRead();
        return !double.TryParse(gameSet.GetValueOrDefault("minimap_zoom", "0"), NumberStyles.Float, CultureInfo.InvariantCulture, out var z) || Math.Abs(z) < 0.001;
    }

        void SelfCheckMap(bool sure, string why, string area, uint seed)
    {
        if (sure)
        {
            selfOn = true;
            selfNone = 0;
            SelfTell("", "a sure place");
            if (!SelfMapOk)
            {
                selfMapOk = true;
                try
                {
                    File.WriteAllText(SelfFile, DateTime.Now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) + " " + area);
                }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException)
                {

                }
                log.Write("Setup: the overlay map is read on this PC, in " + area);
            }
            return;
        }
        if (BossBarTown(area) || !arrowWant)
        {
            return;
        }
        var need = selfOn switch { true => 40, false => 4, null => 20 };
        if (++selfNone >= need && selfSaid.Length == 0)
        {
            PlayCount("map warning");
            SelfTell(MapKeyName, $"{selfNone} looks with no sure place in {area} (map {(selfOn switch { true => "was on", false => "turned off by its key", null => "not seen yet" })}, last: {why})");
        }
    }

        void SelfMapKey(int vk)
    {
        if (vk != (int.TryParse(gameSet.GetValueOrDefault("open_map", "9").Split(' ')[0], out var k) && k > 0 ? k : 9))
        {
            return;
        }
        selfOn = selfOn == true ? false : null;
        selfNone = 0;
        SelfTell("", "the map key");
    }

    void SelfTell(string key, string why)
    {
        if (key == selfSaid)
        {
            return;
        }
        selfSaid = key;
        log.Write(key.Length > 0 ? "Map warning: show, " + why : "Map warning: gone, " + why);
        Post(new { type = "fmmapask", key });
    }

    void SelfChecks(List<SetupCheck> list)
    {
        GameSetRead();
        list.Add(SelfMapOk ? new SetupCheck("map2", "Overlay map", "ok", "Read in your game")
            : new SetupCheck("map2", "Overlay map", "ok", "Checks itself in your first zone"));
        if (!MapZoomOk())
        {
            list.Add(new SetupCheck("zoom2", "Map zoom", "fail",
                "The arrow needs the game's Map Zoom at its lowest"
                ));
        }
    }
}
