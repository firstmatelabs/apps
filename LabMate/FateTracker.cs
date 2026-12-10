// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Runtime.InteropServices;
using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace LabMate;

sealed partial class MainForm
{
    sealed class FateRun
    {
        public string Id { get; set; } = "";
        public string Area { get; set; } = "";
        public string Map { get; set; } = "";
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public List<string> Fates { get; set; } = [];
        public double Expected { get; set; }
        public double Real { get; set; } = -1;
        public Dictionary<string, int> Loot { get; set; } = [];
    }

    readonly List<FateRun> fateRuns = [];
    byte[]? lootThumbNow;

    string LootPictures => Path.Combine(root, "fate-loot");

        void LootThumb(Bitmap picture)
    {
        try
        {
            var crop = Rectangle.FromLTRB(picture.Width / 6, picture.Height / 8, picture.Width * 5 / 6, picture.Height * 7 / 8);
            var w = 640;
            var h = Math.Max(1, crop.Height * w / Math.Max(1, crop.Width));
            using var small = new Bitmap(w, h);
            using (var g = Graphics.FromImage(small))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(picture, new Rectangle(0, 0, w, h), crop, GraphicsUnit.Pixel);
            }
            using var jpg = new MemoryStream();
            var codec = System.Drawing.Imaging.ImageCodecInfo.GetImageEncoders().First(c => c.MimeType == "image/jpeg");
            using var quality = new System.Drawing.Imaging.EncoderParameters(1);
            quality.Param[0] = new System.Drawing.Imaging.EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 70L);
            small.Save(jpg, codec, quality);
            lootThumbNow = jpg.ToArray();
        }
        catch (Exception e) when (e is ArgumentException or ExternalException or InvalidOperationException)
        {
        }
    }
    FateRun? fateRunNow;
    DateTime fateRunEnteredAt;
    string fateRunEnteredArea = "", fateRunEnteredSeed = "";
    bool fateRunsLoaded;
    static readonly JsonSerializerOptions RunJson = new(JsonSerializerDefaults.Web);

    string FateRunsFile => Path.Combine(root, "fate-runs.json");

    LootHint? lootHint;
    System.Windows.Forms.Timer? lootHintTimer;
    DateTime lootHintUntil;
    string lootHintArea = "";

    void StartLootHint()
    {
        if (!settings.LootReminders)
        {
            return;
        }
        lootHintUntil = DateTime.UtcNow.AddMinutes(90);
        lootHintArea = zoneArea;
        if (lootHintTimer is null)
        {
            lootHintTimer = new System.Windows.Forms.Timer { Interval = 500 };
            lootHintTimer.Tick += (_, _) => LootHintTick();
            FormClosed += (_, _) => { lootHintTimer.Dispose(); lootHint?.Dispose(); };
        }
        lootHintTimer.Start();
    }

        void LootHintPressed()
    {
        if (lootHint is { Visible: true })
        {
            lootHint.Busy(true);
            lootHintBusyUntil = DateTime.UtcNow.AddSeconds(3);
        }
    }

    DateTime lootHintBusyUntil, lootHintReadyAt = DateTime.MaxValue;
    bool bossDown;

        void FateBossDown()
    {
        log.Write($"Map complete (Atlas skill point): loot reminder {(fateRunNow is { Real: < 0 } ? "shown" : fateRunNow is null ? "skipped, no Fate boss this map" : "skipped, loot already logged")}");
        if (fateRunNow is { Real: < 0 } && settings.LootReminders && !catchingUp)
        {
            bossDown = true;
            lootHintReadyAt = DateTime.UtcNow;
            StartLootHint();
        }
    }

    void LootHintTick()
    {
        if (lootHint is not null && DateTime.UtcNow > lootHintBusyUntil)
        {
            lootHint.Busy(false);
        }
        var wanted = settings.LootReminders && DateTime.UtcNow < lootHintUntil && DateTime.UtcNow >= lootHintReadyAt && zoneArea == lootHintArea && fateRunNow is { Real: < 0 } && !loading;
        if (!wanted)
        {
            lootHint?.Hide();

            if (DateTime.UtcNow >= lootHintUntil || fateRunNow is not { Real: < 0 })
            {
                lootHintTimer?.Stop();
            }
            return;
        }

        var front = FateGame(out var game);
        FateFrontAllowed(ref front);
        if (!front || fateOverlay is { Visible: true })
        {
            lootHint?.Hide();
            return;
        }
        var key = settings.FateKey == "ControlKey" ? "Ctrl" : settings.FateKey == "Oem3" ? "~" : settings.FateKey;
        lootHint ??= new LootHint();
        lootHint.ShowOver(game, I18n.T(bossDown ? "ov.loot.bossdown" : "ov.loot.bossmaybe", ("key", key)), bossDown);
    }

    void LoadFateRuns()
    {
        if (fateRunsLoaded)
        {
            return;
        }
        fateRunsLoaded = true;
        try
        {
            if (File.Exists(FateRunsFile) && JsonSerializer.Deserialize<List<FateRun>>(File.ReadAllText(FateRunsFile), RunJson) is { } saved)
            {

                foreach (var r in saved)
                {
                    var before = fateRuns.LastOrDefault();
                    if (r.Start.Year < 2000 && before is not null && before.Area == r.Area && (r.End - before.End).TotalMinutes < 30)
                    {
                        before.Fates = [.. before.Fates.Union(r.Fates)];
                        before.Expected = Math.Max(before.Expected, r.Expected);
                        if (r.Real > before.Real) { before.Real = r.Real; before.Loot = r.Loot; }
                        before.End = r.End > before.End ? r.End : before.End;
                        continue;
                    }
                    if (r.Start.Year < 2000)
                    {
                        r.Start = r.End;
                    }
                    fateRuns.Add(r);
                }
            }
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
        {
        }
    }

    void SaveFateRuns()
    {
        try
        {
            var kept = fateRuns.TakeLast(300).ToList();
            File.WriteAllText(FateRunsFile, JsonSerializer.Serialize(kept, RunJson));

            if (Directory.Exists(LootPictures))
            {
                var keep = kept.Select(r => SafeName(r.Id) + ".jpg").ToHashSet(StringComparer.OrdinalIgnoreCase);
                foreach (var f in Directory.GetFiles(LootPictures, "*.jpg").Where(f => !keep.Contains(Path.GetFileName(f))))
                {
                    try { File.Delete(f); } catch (IOException) { }
                }
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
        }
    }

        static readonly HashSet<string> CurrencyLines = ["Currency", "DivineOrb", "DivineOrbOne", "DivineOrbs", "AnnulmentOrb", "AnnulmentOrbOne", "AnnulmentOrbs",
        "HinekorasLock", "MirrorShard", "FracturingOrb", "ReflectiveMist", "SacredOrb", "Divination", "Essences", "Threads"];

        static FateCard OnlyCurrency(FateCard c)
    {
        var keep = Enumerable.Range(0, c.Rewards.Length).Where(i => CurrencyLines.Contains(c.Rewards[i])).ToArray();
        return c with
        {
            Rewards = [.. keep.Select(i => c.Rewards[i])],
            Combo = c.Combo.Length == 0 ? [] : [.. keep.Select(i => i < c.Combo.Length && c.Combo[i])],
            Under = c.Under.Length == 0 ? [] : [.. keep.Select(i => i < c.Under.Length ? c.Under[i] : 0)],
        };
    }

        FateRun? FateRunToResume()
    {
        if (!zoneArea.StartsWith("MapWorlds", StringComparison.Ordinal))
        {
            return null;
        }
        LoadFateRuns();
        return fateRuns.LastOrDefault(r => SameMapNow(r) && r.Real < 0 && r.Fates.Count > 0 && (DateTime.Now - r.End).TotalMinutes < 20);
    }

        bool SameMapNow(FateRun r) =>
        fateRunEnteredSeed.Length > 0 && fateRunEnteredArea == zoneArea
            ? r.Id.StartsWith(zoneArea + ":" + fateRunEnteredSeed + ":", StringComparison.Ordinal)
            : r.Area == zoneArea;

        static string MapName(string area) =>
        Regex.Replace(area.StartsWith("MapWorlds", StringComparison.Ordinal) ? area[9..] : area, "(?<=[a-z])(?=[A-Z])", " ");

        void FateRunZone(string area, string seed)
    {
        if (!area.StartsWith("MapWorlds", StringComparison.Ordinal))
        {
            return;
        }
        if (area == fateRunEnteredArea && seed == fateRunEnteredSeed)
        {
            return;
        }

        if (fateRunNow is { Real: < 0 } && fateRunNow.Fates.Count > 0 && !catchingUp)
        {
            settings.MissedLootMaps++;
            settings.Save(settingsFile);
            PushState();
        }
        fateRunEnteredArea = area;
        fateRunEnteredSeed = seed;
        fateRunEnteredAt = DateTime.Now;
        fateRunNow = null;
        bossDown = false;
    }

        void FateRunBoss(List<FateCard> cards)
    {
        if (!FateRules.InMaps || !zoneArea.StartsWith("MapWorlds", StringComparison.Ordinal))
        {
            return;
        }
        var boss = cards.Where(c => c.Row is "bosshand" or "slot").ToList();
        if (boss.Count == 0)
        {
            return;
        }
        LoadFateRuns();

        fateRunNow ??= fateRuns.LastOrDefault(r => SameMapNow(r) && (DateTime.Now - r.End).TotalMinutes < 30);
        if (fateRunNow is null)
        {
            var start = fateRunEnteredAt == default ? DateTime.Now : fateRunEnteredAt;
            fateRunNow = new FateRun
            {
                Id = zoneArea + ":" + fateRunEnteredSeed + ":" + start.Ticks.ToString(CultureInfo.InvariantCulture),
                Area = zoneArea,
                Map = MapName(zoneArea),
                Start = start,
            };
            fateRuns.Add(fateRunNow);
        }
        foreach (var f in boss.Select(c => c.Fate))
        {
            if (!fateRunNow.Fates.Contains(f))
            {
                fateRunNow.Fates.Add(f);
            }
        }

        var expected = FatePlan.BestBoss([.. boss.Select(OnlyCurrency)], FateRules.Slots).Value;
        fateRunNow.Expected = Math.Max(fateRunNow.Expected, expected);
        if (fateRunNow.Real < 0)
        {

            var allPlaced = !cards.Any(c => c.Row == "bosshand") || cards.Count(c => c.Row == "slot") >= Math.Max(1, FateRules.Slots);
            lootHintReadyAt = allPlaced ? DateTime.UtcNow : DateTime.MaxValue;
            StartLootHint();
        }
        fateRunNow.End = DateTime.Now;
        SaveFateRuns();
        PostFateRuns();
    }

        void FateRunLoot(Dictionary<string, int> drops)
    {
        if (settings.MissedLootMaps != 0)
        {
            settings.MissedLootMaps = 0;
            settings.Save(settingsFile);
            PushState();
        }
        if (fateRunNow is null || drops.Count == 0)
        {
            return;
        }
        lootHint?.Busy(false);
        var worth = drops.Sum(d => d.Value * FateValues.Price(d.Key));
        if (fateRunNow.Real < 0)
        {
            fateRunNow.Real = 0;
        }
        if (worth > fateRunNow.Real)
        {
            fateRunNow.Real = worth;
            fateRunNow.Loot = new Dictionary<string, int>(drops);
            if (lootThumbNow is { } jpg)
            {
                try
                {
                    Directory.CreateDirectory(LootPictures);
                    File.WriteAllBytes(Path.Combine(LootPictures, SafeName(fateRunNow.Id) + ".jpg"), jpg);
                }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException)
                {
                }
            }
        }
        lootThumbNow = null;
        fateRunNow.End = DateTime.Now;
        SaveFateRuns();
        PostFateRuns();
    }

    static string SafeName(string id) => string.Concat(id.Select(ch => char.IsLetterOrDigit(ch) ? ch : '_'));

        readonly Dictionary<string, (DateTime At, string Data)> lootPictureCache = [];

    string? LootPicture(string id)
    {
        try
        {
            var file = Path.Combine(LootPictures, SafeName(id) + ".jpg");
            if (!File.Exists(file))
            {
                return null;
            }
            var at = File.GetLastWriteTimeUtc(file);
            if (lootPictureCache.TryGetValue(id, out var hit) && hit.At == at)
            {
                return hit.Data;
            }
            var data = "data:image/jpeg;base64," + Convert.ToBase64String(File.ReadAllBytes(file));
            lootPictureCache[id] = (at, data);
            return data;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

        void DeleteFateRun(string? id)
    {
        if (string.IsNullOrEmpty(id))
        {
            return;
        }
        LoadFateRuns();
        if (fateRunNow?.Id == id)
        {
            fateRunNow = null;
            lootHint?.Hide();
        }
        if (fateRuns.RemoveAll(r => r.Id == id) > 0)
        {
            SaveFateRuns();
            log.Write("Loot tracker: a map was removed by the player");
        }
        PostFateRuns();
    }

    void PostFateRuns()
    {
        LoadFateRuns();
        var list = fateRuns.TakeLast(50).Reverse().Select((r, n) => new
        {
            id = r.Id,
            map = r.Map,
            at = r.Start.ToString("ddd HH:mm", I18n.Culture),
            start = new DateTimeOffset(r.Start).ToUnixTimeMilliseconds(),
            minutes = Math.Max(0, Math.Round((r.End - r.Start).TotalMinutes, 1)),
            fates = r.Fates,
            expected = Math.Round(r.Expected),
            real = r.Real < 0 ? -1 : Math.Round(r.Real),
            loot = r.Loot.OrderByDescending(d => d.Value).Select(d => d.Value + " " + d.Key).ToList(),
            picture = n < 20 ? LootPicture(r.Id) : null,
        }).ToList();
        Post(new { type = "fateruns", runs = list, prices = FateValues.PriceSource });
    }
}
