// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
namespace LabMate;

sealed partial class MainForm
{
    int buffRows = 1, buffClear, buffWeak;
    DateTime buffSeenAt, buffLookAt;

        LookKind BuffMaybe()
    {
        if (zoneGame != "poe2" || fmSelect2 || asideOpen.Count > 0 || DeathScreenUp || LoadingHides || cardOverlay is not { IsDisposed: false } card || !card.Kept.Corner || (DateTime.UtcNow - buffLookAt).TotalSeconds < 0.6)
        {
            return LookKind.None;
        }
        buffLookAt = DateTime.UtcNow;
        return LookKind.Buffs;
    }

        void BuffLook()
    {
        if (asideOpen.Count > 0 || DeathScreenUp || LoadingHides || !AsideGameRect(out var g) || LookCut(FmBuffRead.Box(g)) is not { } pic)
        {
            return;
        }
        using (pic)
        {
            var (two, three, why) = FmBuffRead.Read(pic);
            var weak = two is >= 0.95 and < 1.25;
            buffWeak = weak ? buffWeak + 1 : 0;
            var rows = two < 0.95 ? 1 : three >= 1.25 ? 3 : 2;
            if (rows >= buffRows)
            {
                buffClear = 0;
                if (rows > 1)
                {
                    buffSeenAt = DateTime.UtcNow;
                }
                if (rows == buffRows || (weak && buffWeak < 2))
                {
                    return;
                }
            }
            else if (++buffClear < 2 ? (DateTime.UtcNow - buffSeenAt).TotalSeconds < 5 : (DateTime.UtcNow - buffSeenAt).TotalSeconds < 2)
            {
                return;
            }
            log.Write($"Card: {buffRows} to {rows} rows of buffs, moves {(rows > buffRows ? "down" : "up")} ({why})");
            buffRows = rows;
            buffClear = 0;
            buffSeenAt = DateTime.UtcNow;
            cardOverlay?.PlaceNow();
            sideOverlay?.PlaceNow();
        }
    }
}
