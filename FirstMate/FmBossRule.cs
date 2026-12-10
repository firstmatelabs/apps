// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
namespace LabMate;

static class FmBossRule
{
        public const double Hold = 60;

    public static bool Low(double health, int seen) => health < 0.085 && seen >= 3;

    public static double Wait(double health, int seen) => Low(health, seen) ? 0.7 : seen < 3 ? 8 : Hold;

        public static bool? Gone(double health, int seen, int gone, double secs, bool died, bool again) =>
        gone < 3 ? null : died ? false : secs < (again ? 8 : Wait(health, seen)) ? null : Low(health, seen) && !again;

        public static bool Left(double health, int seen, int gone, bool died, bool again, bool respawn) =>
        Low(health, seen) && gone >= 2 && !died && !again && !respawn;
}
