// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
namespace LabMate;

sealed partial class MainForm
{
    string fateMapArea = "", fateMapLastOffer = "";
    int fateMapOffers;
    bool fateMapBossSeen;
    readonly HashSet<string> fateMapFates = [];
    readonly Dictionary<string, string[]> fateWordings = [];

    string fateZoneSeed = "";

        void FateZoneEntered(string area, string seed)
    {
        FateRunZone(area, seed);

        if (!area.StartsWith("MapWorlds", StringComparison.Ordinal))
        {
            return;
        }
        if (area == fateMapArea && seed == fateZoneSeed)
        {
            return;
        }
        fateZoneSeed = seed;
        FateMapReset();
        fateMapArea = area;
        if (area != fateLootArea || seed != fateLootSeed)
        {
            fateLootFates = [];
        }
    }

    void FateMapReset()
    {
        fateMapArea = zoneArea;
        fateMapLastOffer = "";
        fateMapOffers = 0;
        fateMapBossSeen = false;
        lock (fateMapFates)
        {
            fateMapFates.Clear();
        }
        lock (fateWordings)
        {
            fateWordings.Clear();
        }
    }

        void FateMapNote(List<FateCard> read)
    {
        if (zoneArea != fateMapArea)
        {
            FateMapReset();
        }
        var offered = read.Where(c => c.Row == "choice").OrderBy(c => c.X).ToList();
        if (offered.Count >= 2)
        {
            if (fateMapBossSeen)
            {
                FateMapReset();
            }
            var sig = string.Join("|", offered.Select(c => c.Fate + ":" + string.Join(",", c.Rewards)));
            if (sig != fateMapLastOffer)
            {
                fateMapOffers++;
                fateMapLastOffer = sig;
            }
        }
        else if (read.Any(c => c.Row is "bosshand" or "slot"))
        {
            fateMapBossSeen = true;
        }
        lock (fateMapFates)
        {
            foreach (var c in read.Where(c => c.Row is "choice" or "hand"))
            {
                fateMapFates.Add(c.Fate);
            }
            FateRules.MapFates = [.. fateMapFates];
        }
        FateRules.OfferNumber = Math.Max(1, fateMapOffers);
        FateRules.CauldronsLeft = -1;
    }

    static string WordingKey(FateCard c) => c.Fate + "|" + string.Join(",", c.Rewards.Select(FateValues.Icon));

        List<FateCard> FateWordings(List<FateCard> read, Bitmap picture, Point pointer)
    {
        static bool Unknown(FateCard c) => c.Rewards.Any(r => r is "DivineOrb" or "AnnulmentOrb");
        if (!read.Any(Unknown))
        {
            return read;
        }
        FateCard Known(FateCard c)
        {
            lock (fateWordings)
            {
                return fateWordings.TryGetValue(WordingKey(c), out var rewards) && rewards.Length == c.Rewards.Length ? c with { Rewards = rewards } : c;
            }
        }
        read = [.. read.Select(Known)];
        var open = read.Where(Unknown).ToList();

        if (open.Count == 0 || !FateText.Ready)
        {
            return read;
        }
        List<FateText.Line> lines;
        try
        {

            var k = picture.Height / 1440.0;
            var bottom = (int)Math.Min(picture.Height, read.Max(c => c.Y) + (420 * k));
            lines = FateText.Read(picture, new Rectangle(0, 0, picture.Width, bottom));
        }
        catch (Exception e) when (e is not OutOfMemoryException)
        {
            log.Write("Fate Cards: the reward text could not be read: " + e.Message);
            return read;
        }
        foreach (var icon in new[] { "DivineOrb", "AnnulmentOrb" })
        {
            var holders = open.Where(c => c.Rewards.Contains(icon)).ToList();
            if (holders.Count == 0 || FateText.Wording(lines, icon) is not { } wording)
            {
                continue;
            }

            var kk = picture.Height / 1440.0 * FateOverlay.CardScale;
            var owner = holders.Count == 1 ? holders[0]
                : holders.Where(c => Math.Abs(c.X - pointer.X) < 150 * kk && pointer.Y > c.Y - (200 * kk) && pointer.Y < c.Y + (340 * kk)).OrderBy(c => Math.Abs(c.X - pointer.X)).FirstOrDefault();
            if (owner is null)
            {
                continue;
            }
            var named = owner.Rewards.Select(r => r == icon ? wording : r).ToArray();
            lock (fateWordings)
            {
                fateWordings[WordingKey(owner)] = named;
            }
            log.Write($"Fate Cards: {owner.Fate}'s {FateRules.FateWord(icon)} line reads as {FateRules.FateWord(wording)}");
        }
        return [.. read.Select(Known)];
    }

    string fateLootArea = "", fateLootLast = "", fateLootSeed = "";
    string[] fateLootFates = [];
    DateTime fateLootUntil;
    int fateLootSent;

        void FateLootBoss(List<FateCard> cards)
    {
        if (!FateRules.InMaps)
        {
            return;
        }
        var fates = cards.Where(c => c.Row is "bosshand" or "slot").Select(c => c.Fate).ToList();
        if (fates.Count == 0)
        {
            return;
        }
        if (fateLootArea != zoneArea || DateTime.UtcNow > fateLootUntil)
        {
            fateLootArea = zoneArea;
            fateLootSeed = fateZoneSeed;
            fateLootFates = [];
            fateLootSent = 0;
            fateLootLast = "";
        }
        fateLootFates = [.. fateLootFates.Concat(fates).Distinct()];
        fateLootUntil = DateTime.UtcNow.AddMinutes(20);
    }

    bool FateLootDue()
    {

        if (fateLootFates.Length == 0 && FateRunToResume() is { } run)
        {
            fateLootArea = zoneArea;
            fateLootFates = [.. run.Fates];
            fateLootUntil = run.End.ToUniversalTime().AddMinutes(20);
            fateLootSent = 0;
            fateRunNow ??= run;
        }
        return FateLootDueNow();
    }

    bool FateLootDueNow() => fateLootFates.Length > 0 && fateLootArea == zoneArea && DateTime.UtcNow < fateLootUntil && FateText.Ready;

        void FateLootPress(Dictionary<string, int> drops, Rectangle window)
    {
        FateRunLoot(drops);
        var words = string.Join(", ", drops.OrderByDescending(d => d.Value).ThenBy(d => d.Key).Select(d => d.Value + "x " + d.Key));
        log.Write($"Fate loot: {fateLootArea}, Fates {string.Join("/", fateLootFates)}: " + (drops.Count == 0 ? "no currency labels read" : words));
        if (drops.Count > 0 && words != fateLootLast && fateLootSent < 6)
        {
            fateLootLast = words;
            fateLootSent++;

            var run = fateRunNow is { } r ? new { expected = Math.Round(r.Expected, 1), real = Math.Round(Math.Max(0, r.Real), 1), minutes = Math.Round(Math.Max(0, (r.End - r.Start).TotalMinutes), 1) } : null;
            _ = feed.PostJson("loot", new { install = InstallId(), version = Version, area = fateLootArea, fates = fateLootFates, drops, run });
        }

        if (drops.Count > 0 || !FateKeyIsCtrl)
        {
            var top = drops.OrderByDescending(d => d.Value * Math.Max(1, FateValues.Price(d.Key))).Take(2).Select(d => d.Value + " " + d.Key).ToList();
            var more = drops.Count > 2 ? I18n.T("ov.loot.more", ("n", drops.Count - 2)) : "";
            var worth = drops.Sum(d => d.Value * FateValues.Price(d.Key));
            fateShownUntil = DateTime.UtcNow.AddSeconds(4);
            fateOverlay ??= new FateOverlay();
            fateOverlay.Say(window, drops.Count == 0 ? I18n.T("ov.loot.nothing") : I18n.T("ov.loot.noted", ("n", Math.Round(worth)), ("list", string.Join(", ", top) + more)));
        }
    }
}
