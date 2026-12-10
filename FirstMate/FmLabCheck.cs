// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
namespace LabMate;

sealed partial class MainForm
{
    partial void LabChecked(int tier, bool fits)
    {
        log.Write(fits ? $"Lab check: tier {tier} fits the day's file" : $"Lab check: tier {tier} does NOT fit the day's file");
        Post(new { type = "labchecked", tier, fits });
    }
}
