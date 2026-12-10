// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Text.Json;

namespace LabMate;

sealed partial class MainForm
{
        static readonly (string Area, string Name, int Tier)[] Atlas330 =
    [
        ("MapWorldsMalformation", "Malformation", 1),
        ("MapWorldsMarshes", "Marshes", 1),
        ("MapWorldsPit", "Pit", 1),
        ("MapWorldsSilo", "Silo", 1),
        ("MapWorldsColosseum", "Colosseum", 2),
        ("MapWorldsTribunal", "Crater", 2),
        ("MapWorldsGeode", "Geode", 2),
        ("MapWorldsJungleValley", "Jungle Valley", 2),
        ("MapWorldsLavaLake", "Lava Lake", 2),
        ("MapWorldsMudGeyser", "Mud Geyser", 2),
        ("MapWorldsOvergrownRuin", "Overgrown Ruin", 2),
        ("MapWorldsShrine", "Shrine", 2),
        ("MapWorldsCrimsonTemple", "Crimson Temple", 3),
        ("MapWorldsDefiledCathedral", "Defiled Cathedral", 3),
        ("MapWorldsIceberg", "Iceberg", 3),
        ("MapWorldsMausoleum", "Mausoleum", 3),
        ("MapWorldsPeninsula", "Peninsula", 3),
        ("MapWorldsStrand", "Strand", 3),
        ("MapWorldsArcade", "Arcade", 4),
        ("MapWorldsDig", "Dig", 4),
        ("MapWorldsMesa", "Mesa", 4),
        ("MapWorldsResidence", "Residence", 4),
        ("MapWorldsSpiderLair", "Spider Lair", 4),
        ("MapWorldsUndergroundSea", "Underground Sea", 4),
        ("MapWorldsAcademy", "Academy", 5),
        ("MapWorldsBarrows", "Barrows", 5),
        ("MapWorldsCage", "Cage", 5),
        ("MapWorldsFields", "Fields", 5),
        ("MapWorldsInfestedValley", "Infested Valley", 5),
        ("MapWorldsLookout", "Lookout", 5),
        ("MapWorldsOvergrownShrine", "Overgrown Shrine", 5),
        ("MapWorldsVolcano", "Volcano", 5),
        ("MapWorldsBelfry", "Belfry", 6),
        ("MapWorldsBurialChambers", "Burial Chambers", 6),
        ("MapWorldsCore", "Core", 6),
        ("MapWorldsCrystalOre", "Crystal Ore", 6),
        ("MapWorldsGrotto", "Grotto", 6),
        ("MapWorldsShore", "Shore", 6),
        ("MapWorldsBasilica", "Basilica", 7),
        ("MapWorldsCitySquare", "City Square", 7),
        ("MapWorldsPalace", "Palace", 7),
        ("MapWorldsRamparts", "Ramparts", 7),
        ("MapWorldsRelicChambers", "Relic Chambers", 7),
        ("MapWorldsTower", "Tower", 7),
        ("MapWorldsCemetery", "Cemetery", 8),
        ("MapWorldsCoves", "Coves", 8),
        ("MapWorldsSprings", "Fungal Hollow", 8),
        ("MapWorldsGraveyard", "Graveyard", 8),
        ("MapWorldsTerrace", "Terrace", 8),
        ("MapWorldsWastePool", "Waste Pool", 8),
        ("MapWorldsAncientCity", "Ancient City", 9),
        ("MapWorldsBoneCrypt", "Bone Crypt", 9),
        ("MapWorldsCaldera", "Caldera", 9),
        ("MapWorldsChannel", "Channel", 9),
        ("MapWorldsMineralPools", "Mineral Pools", 9),
        ("MapWorldsVilla", "Villa", 9),
        ("MapWorldsCarcass", "Carcass", 10),
        ("MapWorldsDunes", "Dunes", 10),
        ("MapWorldsPromenade", "Promenade", 10),
        ("MapWorldsRacecourse_", "Racecourse", 10),
        ("MapWorldsScriptorium", "Scriptorium", 10),
        ("MapWorldsSiege", "Siege", 10),
        ("MapWorldsSpiderForest", "Spider Forest", 10),
        ("MapWorldsUndergroundRiver", "Underground River", 10),
        ("MapWorldsArmoury", "Armoury", 11),
        ("MapWorldsColdRiver_", "Cold River", 11),
        ("MapWorldsColonnade", "Colonnade", 11),
        ("MapWorldsDesertSpring", "Desert Spring", 11),
        ("MapWorldsMaze", "Maze", 11),
        ("MapWorldsPen", "Pen", 11),
        ("MapWorldsArachnidNest", "Arachnid Nest", 12),
        ("MapWorldsExcavation", "Excavation", 12),
        ("MapWorldsFactory", "Factory", 12),
        ("MapWorldsSepulchre", "Sepulchre", 12),
        ("MapWorldsTemple", "Temple", 12),
        ("MapWorldsTropicalIsland", "Tropical Island", 12),
        ("MapWorldsConservatory", "Conservatory", 13),
        ("MapWorldsMoonTemple", "Moon Temple", 13),
        ("MapWorldsNecropolis", "Necropolis", 13),
        ("MapWorldsPark", "Park", 13),
        ("MapWorldsPlateau", "Plateau", 13),
        ("MapWorldsSummit", "Summit", 13),
        ("MapWorldsCastleRuins", "Castle Ruins", 14),
        ("MapWorldsCursedCrypt", "Cursed Crypt", 14),
        ("MapWorldsDesert", "Desert", 14),
        ("MapWorldsMuseum", "Museum", 14),
        ("MapWorldsPrimordialPool", "Primordial Pool", 14),
        ("MapWorldsReef", "Reef", 14),
        ("MapWorldsSulphurVents", "Sulphur Vents", 14),
        ("MapWorldsSunkenCity", "Sunken City", 14),
        ("MapWorldsAridLake", "Arid Lake", 15),
        ("MapWorldsCoralRuins", "Coral Ruins", 15),
        ("MapWorldsDungeon", "Dungeon", 15),
        ("MapWorldsGraveTrough", "Grave Trough", 15),
        ("MapWorldsVaalPyramid", "Vaal Pyramid", 15),
        ("MapWorldsWasteland", "Wasteland", 15),
        ("MapWorldsAbomination", "Abomination", 16),
        ("MapWorldsCitadel", "Citadel", 16),
        ("MapWorldsPhoenix", "Forge of the Phoenix", 16),
        ("MapWorldsFortress", "Fortress", 16),
        ("MapWorldsHauntedMansion", "Haunted Mansion", 16),
        ("MapWorldsHydra", "Lair of the Hydra", 16),
        ("MapWorldsMinotaur", "Maze of the Minotaur", 16),
        ("MapWorldsPhantasmagoria", "Phantasmagoria", 16),
        ("MapWorldsChimera", "Pit of the Chimera", 16),
        ("MapWorldsPort", "Port", 16),
        ("MapWorldsSanctuary", "Sanctuary", 16),
        ("MapWorldsThicket", "Thicket", 16),
        ("MapWorldsVaalTemple", "Vaal Temple", 16),
        ("MapWorldsZiggurat", "Ziggurat", 16),
    ];

    FmProgressTracker fmProg = new();
    bool fmProgReady;
    readonly List<string> fmProgWaiting = [];
    string fmProgSent = "";

    string FmProgFile => Path.Combine(root, "progress.json");

    void StartProgress()
    {
        FmProgressTracker.State? saved = null;
        try
        {
            if (File.Exists(FmProgFile))
            {
                saved = JsonSerializer.Deserialize<FmProgressTracker.State>(File.ReadAllText(FmProgFile));
            }
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
        {
            saved = null;
        }
        var tracker = new FmProgressTracker(saved);
        var path = LogPath;
        var from = tracker.S.Offset;
        FmLoadThen(() =>
        {
            long end = from;
            try
            {
                using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                end = stream.Length;
                if (from > end)
                {
                    from = 0;
                }
                stream.Seek(from, SeekOrigin.Begin);
                using var reader = new StreamReader(new BoundedStream(stream, end - from));
                string? line;
                while ((line = reader.ReadLine()) is not null)
                {
                    tracker.Line(line);
                }
                tracker.EndOfLog();
            }
            catch (Exception e)
            {
                log.Write("Progress: the log could not be read (" + e.Message + ")");
            }
            void Done()
            {
                tracker.S.Offset = end;
                fmProg = tracker;
                fmProgReady = true;
                foreach (var l in fmProgWaiting)
                {
                    fmProg.Line(l);
                }
                fmProgWaiting.Clear();
                FmSaveProgress();
                FmTellProgress(force: true);
                log.Write($"Progress: {fmProg.S.Chars.Count} characters, {fmProg.S.Maps.Count} atlas maps run this league");
            }
            return Done;
        });
    }

        void FmProgressLine(string line)
    {
        if (catchingUp)
        {
            return;
        }
        if (!fmProgReady)
        {
            fmProgWaiting.Add(line);
            return;
        }
        var zone = line.Contains("Generating level ", StringComparison.Ordinal);
        if (zone && charStatus == "ok" && CharCurrent is { } who)
        {
            fmProg.Playing(who.Name);
        }
        fmProg.Line(line);
        if (line.Contains("] : (", StringComparison.Ordinal) || line.Contains("Passive Skill Points from quests:", StringComparison.Ordinal))
        {

            _ = Task.Delay(500).ContinueWith(_ => BeginInvoke(() =>
            {
                fmProg.EndOfLog();
                FmSaveProgress();
                FmTellProgress();
            }), TaskScheduler.Default);
            return;
        }
        if (zone || line.Contains("] : You have received ", StringComparison.Ordinal))
        {
            FmSaveProgress();
            FmTellProgress();
        }
    }

    void FmSaveProgress()
    {
        try
        {
            if (fmProgReady && File.Exists(LogPath))
            {
                fmProg.S.Offset = new FileInfo(LogPath).Length;
            }
            File.WriteAllText(FmProgFile, JsonSerializer.Serialize(fmProg.S));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
        }
    }

        void FmTellProgress(bool force = false)
    {
        var c = fmProg.Current;
        var (known, missing, bandit) = FmProgressTracker.Missing(c);
        var rewards = new
        {
            type = "fmrewards",
            ready = fmProgReady,
            known,
            bandit,
            missing = missing.Select(m => new { count = m.Count, quests = m.Quests.Select(q => new { quest = q.Quest, act = q.Act, where = q.Where }) }),
        };
        var done = Atlas330.Count(m => fmProg.S.Maps.ContainsKey(m.Area));
        var atlas = new
        {
            type = "fmatlas",
            ready = fmProgReady,
            total = Atlas330.Length,
            done,
            tiers = Atlas330.GroupBy(m => m.Tier).OrderBy(g => g.Key)
                .Select(g => new { tier = g.Key, all = g.Count(), left = g.Where(m => !fmProg.S.Maps.ContainsKey(m.Area)).Select(m => m.Name).ToArray() }),
        };
        var key = JsonSerializer.Serialize(rewards) + JsonSerializer.Serialize(atlas);
        if (!force && key == fmProgSent)
        {
            return;
        }
        fmProgSent = key;
        Post(rewards);
        Post(atlas);
    }
}
