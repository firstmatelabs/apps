// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Text.Json;

namespace LabMate;

sealed partial class MainForm
{
    static readonly (string Speaker, string Name)[] FmSpeakers =
    [
        ("Niko, Master of the Depths:", "Niko"), ("Sister Cassia:", "Blight"), ("Jun, Veiled Master:", "Jun"),
        ("Einhar, Beastmaster:", "Einhar"), ("Alva, Master Explorer:", "Alva"), ("Tujen, the Harbourmaster:", "Expedition"),
        ("Rog, the Disenchanter:", "Expedition"), ("Dannig, the Blacksmith:", "Expedition"), ("Gwennen, the Gambler:", "Expedition"),
        ("Gwennen:", "Expedition"), ("The Trialmaster:", "Ultimatum"), ("Oshabi:", "Harvest"), ("Strange Voice:", "Delirium"),
        ("The Envoy:", "The Envoy"), ("Eagon Caeserius:", "Eagon's memory tear"),
    ];

    static readonly string[] FmShrineWords =
    [
        "None shall stop you.", "Open the eye of the storm.", "Turn your world to ice.", "Fear not the elements.", "Courage stands tall.",
        "Death doesn't wait.", "The past shall serve the present.", "Shroud your path in the fog of war.", "Restore that which was lost.",
        "Overpower, overrun, overcome.", "Hit hard. Hit once.",
    ];

    int fmShrines;
    readonly List<string> fmNotes = [];
    uint fmNotesSeed;

        void FmNotesLine(string line)
    {
        if (zoneEntry is not { } z || !line.Contains("[INFO Client ", StringComparison.Ordinal))
        {
            return;
        }

        var key = fmCard?.Seed ?? z.Seed;
        if (fmNotesSeed != key)
        {
            fmNotesSeed = key;
            fmNotes.Clear();
            fmShrines = 0;
            if (fmCard is { } back && back.Seed == key)
            {
                fmNotes.AddRange(back.Heard);
                fmShrines = back.Shrines;
            }
        }
        var say = line.IndexOf("] : ", StringComparison.Ordinal);
        if (say > 0 && z.Area.StartsWith("MapWorlds", StringComparison.Ordinal) && FmShrineWords.Any(w => line.EndsWith(w, StringComparison.Ordinal)))
        {
            fmShrines++;
            fmNotes.RemoveAll(n => n.StartsWith("Shrine", StringComparison.Ordinal));
            fmNotes.Add(fmShrines == 1 ? "Shrine" : $"Shrine x{fmShrines}");
            FmKeepHeard();
            FmTellNotes();
            FmCardAuto("Shrines: " + (fmShrines >= 5 ? "5+" : fmShrines.ToString(System.Globalization.CultureInfo.InvariantCulture)), "Shrines: ");
            FmNotesOut(z.Seed, z.Tile);
            return;
        }
        foreach (var (speaker, name) in FmSpeakers)
        {
            var at = line.IndexOf("] " + speaker, StringComparison.Ordinal);
            if (at < 0 || fmNotes.Contains(name))
            {
                continue;
            }
            fmNotes.Add(name);
            FmKeepHeard();
            FmTellNotes();
            if (FmCardTag.TryGetValue(name, out var tag))
            {
                FmCardAuto(tag);
            }
            FmNotesOut(z.Seed, z.Tile);
            return;
        }
    }

        void FmNotesOut(uint seed, uint tile)
    {
        if (fmCard is { } c)
        {

            if (c.Seed == seed && c.Tile == 0)
            {
                c.Tile = tile;
            }
            FmSendNotes(c);
        }
        else if (FmSharing)
        {
            _ = FmPost("fm/note", new { install = InstallId(), seed, tile, notes = fmNotes.ToArray() });
        }
    }

        void FmKeepHeard()
    {
        if (fmCard is { } c && c.Seed == fmNotesSeed)
        {
            c.Heard = [.. fmNotes];
            c.Shrines = fmShrines;
        }
    }

    void FmTellNotes() => Post(new { type = "fmnotes", seed = fmNotesSeed, notes = fmNotes.ToArray() });

    const string FmCleared = "Cleared the whole map: nothing else in it";
    const string FmNotCleared = "Not fully cleared";

    sealed class FmCard
    {
        public string Area = "";
        public uint Seed;
        public uint Tile;
        public bool Show;
        public List<string> Seen = [];
        public HashSet<string> Auto = [];
        public Dictionary<string, DateTime> AutoAt = [];
        public List<string> Heard = [];
        public int Shrines;
        public int Sending;
    }

    readonly Dictionary<uint, FmCard> fmCards = [];
    readonly Queue<uint> fmCardOrder = new();
    FmCard? fmCard;

        static readonly Dictionary<string, string> FmCardTag = new()
    {
        ["Niko"] = "Delve", ["Alva"] = "Incursion", ["Einhar"] = "Bestiary", ["Harvest"] = "Harvest", ["Delirium"] = "Delirium",
        ["Eagon's memory tear"] = "Eagon (memory tear)", ["Expedition"] = "Expedition", ["Ultimatum"] = "Ultimatum", ["Blight"] = "Blight",
    };

        void FmCardZone(string area, uint seed)
    {
        var home = area.Contains("Hideout", StringComparison.OrdinalIgnoreCase) || area.Contains("town", StringComparison.OrdinalIgnoreCase);
        if (fmCard is not null && !home && !area.StartsWith("MapWorlds", StringComparison.Ordinal))
        {
            return;
        }
        if (!area.StartsWith("MapWorlds", StringComparison.Ordinal) || seed <= 1)
        {
            if (fmCard is { Show: true } left && area.Contains("Hideout", StringComparison.OrdinalIgnoreCase)
                && !left.Seen.Contains(FmCleared) && !left.Seen.Contains(FmNotCleared))
            {
                Post(new { type = "mapleft", area = left.Area, seed = left.Seed });
            }
            fmCard = null;
            Post(new { type = "mapnotes", show = false });
            return;
        }
        if (!fmCards.TryGetValue(seed, out var card))
        {
            card = new FmCard { Area = area, Seed = seed };
            fmCards[seed] = card;
            fmCardOrder.Enqueue(seed);
            while (fmCardOrder.Count > 30)
            {
                fmCards.Remove(fmCardOrder.Dequeue());
            }
        }
        fmCard = card;
        FmCardPost();
    }

        void FmCardTile(uint seed, uint tile)
    {
        if (fmCard is { } c && c.Seed == seed)
        {
            c.Tile = tile;
        }
    }

        void FmCardAnswer(uint seed, bool exact)
    {
        if (fmCard is { } c && c.Seed == seed)
        {
            c.Show = !exact;
            FmCardPost();
        }
    }

    void FmCardPost()
    {
        if (fmCard is { Show: true } c)
        {
            Post(new { type = "mapnotes", show = true, area = c.Area, seed = c.Seed, seen = c.Seen, auto = c.Auto });
        }
        else
        {
            Post(new { type = "mapnotes", show = false });
        }
    }

        void FmCardAuto(string tag, string? replacePrefix = null)
    {
        if (fmCard is not { } c)
        {
            return;
        }
        if (replacePrefix is not null)
        {
            c.Seen.RemoveAll(t => t.StartsWith(replacePrefix, StringComparison.Ordinal));
            c.Auto.RemoveWhere(t => t.StartsWith(replacePrefix, StringComparison.Ordinal));
        }
        if (!c.Seen.Contains(tag))
        {
            c.Seen.Add(tag);
        }
        c.Auto.Add(tag);
        c.AutoAt[tag] = DateTime.UtcNow;
        FmCardPost();
    }

        bool FmCardMessage(string type, JsonElement msg)
    {
        if (type == "mapleftanswer")
        {
            var seed = msg.TryGetProperty("seed", out var sd) && sd.TryGetUInt32(out var v) ? v : 0;
            var answer = msg.TryGetProperty("answer", out var an) && an.ValueKind == JsonValueKind.String ? an.GetString() : null;
            if (seed > 0 && answer is "cleared" or "notcleared" && fmCards.TryGetValue(seed, out var left))
            {
                left.Seen.RemoveAll(t => t is FmCleared or FmNotCleared);
                left.Seen.Add(answer == "cleared" ? FmCleared : FmNotCleared);
                FmSendNotes(left);
            }
            return true;
        }
        if (type != "mapnotesset")
        {
            return false;
        }
        if (fmCard is { } c && msg.TryGetProperty("seen", out var s) && s.ValueKind == JsonValueKind.Array)
        {
            var page = s.EnumerateArray().Where(e => e.ValueKind == JsonValueKind.String).Select(e => e.GetString() ?? "")
                .Where(t => t.Length is > 1 and <= 60).Distinct().Take(60).ToList();

            var kept = false;
            foreach (var (tag, at) in c.AutoAt)
            {
                if ((DateTime.UtcNow - at).TotalSeconds < 5 && !page.Contains(tag) && c.Seen.Contains(tag))
                {
                    if (tag.StartsWith("Shrines: ", StringComparison.Ordinal))
                    {
                        page.RemoveAll(t => t.StartsWith("Shrines: ", StringComparison.Ordinal));
                    }
                    page.Add(tag);
                    kept = true;
                }
            }
            c.Seen = page;
            if (kept)
            {
                FmCardPost();
            }
            FmSendNotes(c);
        }
        return true;
    }

        void FmSendNotes(FmCard c)
    {
        if (!FmSharing || c.Tile == 0)
        {
            return;
        }

        var mine = ++c.Sending;
        _ = Task.Delay(2500).ContinueWith(_ => BeginInvoke(() =>
        {
            if (c.Sending == mine)
            {
                var all = c.Seen.Concat(c.Heard).Distinct().Take(60).ToArray();
                _ = FmPost("fm/note", new { install = InstallId(), seed = c.Seed, tile = c.Tile, notes = all });
            }
        }), TaskScheduler.Default);
    }
}
