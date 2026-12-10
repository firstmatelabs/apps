// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Text.RegularExpressions;

namespace LabMate;

sealed partial class MainForm
{
    static readonly Regex RuneSlotLine = new(@"^(Bonded:\s*)?([A-Z][A-Za-z ]{2,40}?):\s+(\S.*)$", RegexOptions.Compiled);
    static readonly string[] RuneWeaponWords = ["Weapon", "Wand", "Staff", "Staves", "Bow", "Sceptre", "Caster", "Mace", "Spear", "Quarterstaff", "Talisman", "Sword", "Axe", "Dagger", "Claw", "Flail"];
    static readonly string[] RuneArmourWords = ["Armour", "Helmet", "Glove", "Boot", "Shield", "Buckler", "Focus", "Foci"];

        static List<(string Text, Color Color)>? RuneLines(string text)
    {
        var sections = text.Replace("\r", "").Split("--------", StringSplitOptions.TrimEntries);
        if (sections.Length < 2)
        {
            return null;
        }
        var head = sections[0].Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var name = head.LastOrDefault(l => !l.StartsWith("Item Class:", StringComparison.Ordinal) && !l.StartsWith("Rarity:", StringComparison.Ordinal)) ?? "";
        var socketable = text.StartsWith("Item Class: Socketable", StringComparison.Ordinal)
            || name.EndsWith(" Rune", StringComparison.Ordinal) || name.Contains("Rune of", StringComparison.Ordinal) || name.Contains("Soul Core", StringComparison.Ordinal);
        if (!socketable)
        {
            return null;
        }
        List<string> weapon = [], armour = [], other = [];
        foreach (var section in sections.Skip(1))
        {
            foreach (var raw in section.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                var m = RuneSlotLine.Match(raw);
                if (!m.Success)
                {
                    continue;
                }
                var label = m.Groups[2].Value.Trim();
                var effect = m.Groups[3].Value.Trim() + (m.Groups[1].Success ? " (bonded)" : "");
                var isWeapon = RuneWeaponWords.Any(w => label.Contains(w, StringComparison.OrdinalIgnoreCase));
                var isArmour = RuneArmourWords.Any(w => label.Contains(w, StringComparison.OrdinalIgnoreCase));
                var all = label.Contains("Equipment", StringComparison.OrdinalIgnoreCase);
                if (all)
                {
                    other.Add("Any slot: " + effect);
                }
                else if (isWeapon && !isArmour)
                {
                    weapon.Add((label == "Martial Weapon" || label == "Martial Weapons" ? "" : label + ": ") + effect);
                }
                else if (isArmour && !isWeapon)
                {
                    armour.Add((label == "Armour" ? "" : label + ": ") + effect);
                }
            }
        }
        if (weapon.Count + armour.Count + other.Count == 0)
        {
            return null;
        }
        var white = FmLook.Main;
        var grey = FmLook.Second;
        var gold = FmLook.Head;
        var green = FmLook.Green;
        var lines = new List<(string, Color)> { (name, gold) };
        void Part(string title, List<string> items)
        {
            if (items.Count == 0)
            {
                return;
            }
            lines.Add((title, white));
            lines.AddRange(items.Take(6).Select(x => ("· " + x, green)));
        }
        Part("In a weapon", weapon);
        Part("In armour", armour);
        Part("Anywhere", other);
        if (weapon.Count == 0 || armour.Count == 0)
        {
            lines.Add((weapon.Count == 0 && armour.Count > 0 ? "Nothing in a weapon" : armour.Count == 0 && weapon.Count > 0 ? "Nothing in armour" : "Same in every slot", grey));
        }
        return lines;
    }
}
