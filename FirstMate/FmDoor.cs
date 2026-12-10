// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
namespace LabMate;

sealed partial class MainForm
{
    sealed class LookPress(string name)
    {
        public readonly string Name = name;
        public readonly DateTime At = DateTime.UtcNow;
        public bool Spent;
    }

    readonly List<LookPress> doorPresses = [];
    LookPress? pressNow;
    int doorPressed, doorPaid, doorSpare, doorLeft;
    DateTime doorSince = DateTime.UtcNow;
    readonly Dictionary<string, int> doorLeftWhy = [];

    void DoorPress(string name)
    {
        doorPresses.RemoveAll(p => p.Spent || ((DateTime.UtcNow - p.At).TotalSeconds > 4 && !lookPending.Any(x => x.Pay == p)));
        pressNow = new LookPress(name);
        doorPresses.Add(pressNow);
        doorPressed++;
        DoorSay();
    }

        void DoorKey(int vk)
    {
        pressNow = null;
        if (AsideGameFront() || vk == 0x09)
        {
            DoorPress("key " + LookKeyName(vk));
        }
    }

        void CharKey(int vk)
    {
        if (vk != 0x43 || settings.FateKey == "C" || (GetAsyncKeyState(0x11) & 0x8000) == 0 || (GetAsyncKeyState(0x10) & 0x8000) == 0)
        {
            return;
        }
        if (pressNow is { } press)
        {
            if (press.Spent)
            {
                return;
            }
            press.Spent = true;
            doorPaid++;
        }
        CharReadStart();
    }

        LookPress? DoorPay(LookPending p) => p.Pay is { Spent: false } own ? own
        : doorPresses.FirstOrDefault(x => !x.Spent && (DateTime.UtcNow - x.At).TotalSeconds <= 3 && !lookPending.Any(q => q.Pay == x));

    void DoorNoPay(LookPending p)
    {
        doorLeft++;
        doorLeftWhy[p.Why] = doorLeftWhy.GetValueOrDefault(p.Why) + 1;
    }

    void DoorTook(LookPending p, LookPress pay)
    {
        pay.Spent = true;
        doorPaid++;
        doorSpare += p.Pay == pay ? 0 : 1;
    }

    void DoorSay()
    {
        if ((DateTime.UtcNow - doorSince).TotalMinutes < 1)
        {
            return;
        }
        log.Write($"Door: {doorPaid} looks, {doorPressed} presses in {(DateTime.UtcNow - doorSince).TotalMinutes:0} min ({doorSpare} looks paid by a spare press)"
            + (doorLeft > 0 ? $"; {doorLeft} looks left out, no press to pay: {string.Join(", ", doorLeftWhy.OrderByDescending(x => x.Value).Take(5).Select(x => $"{x.Key} {x.Value}"))}" : ""));
        doorPressed = doorPaid = doorSpare = doorLeft = 0;
        doorLeftWhy.Clear();
        doorSince = DateTime.UtcNow;
    }
}
