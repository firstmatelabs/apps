// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
namespace LabMate;

static class FmOverlayRules
{
        public static readonly string[] All = ["card", "plan", "timer", "race bar", "warning bar", "badge", "Skills panel", "gem chip", "gem tag", "Skills marks", "passive ring"];

    public sealed record State
    {
        public bool Front { get; init; } = true;
        public bool OtherGame { get; init; }
        public bool Select { get; init; }
        public bool Loading { get; init; }
        public bool EscMenu { get; init; }
        public bool EscOver { get; init; }
        public bool Death { get; init; }
        public string? FullScreen { get; init; }
        public bool Tree { get; init; }
        public bool SkillsSeen { get; init; }
        public bool GemcuttingSeen { get; init; }
        public bool SideOver { get; init; }
        public string SideWhy { get; init; } = "a game panel";
        public bool Boss { get; init; }
        public bool CardUp { get; init; }
    }

        public static string? WhyNot(string overlay, State s)
    {
        if (!s.Front)
        {
            return "the game isn't in front";
        }
        if (s.OtherGame)
        {
            return "the other game is in front";
        }
        if (s.Select)
        {
            return "Log In or character select";
        }
        if (s.Loading)
        {
            return "a loading screen";
        }

        if (s.EscMenu && (s.EscOver || overlay is "passive ring" or "Skills panel" or "gem tag" or "Skills marks"))
        {
            return "the Esc menu";
        }
        if (s.Death)
        {
            return "the death screen";
        }
        if (overlay == "passive ring")
        {
            return s.Tree ? null : "no passive tree";
        }
        if (s.FullScreen is { } full)
        {
            return full;
        }
        switch (overlay)
        {
            case "Skills panel":
                return s.SkillsSeen || s.GemcuttingSeen ? null : "no Skills or Gemcutting window";
            case "gem tag":
            case "Skills marks":
                return s.SkillsSeen ? null : "no Skills window";
        }
        if (s.SideOver)
        {
            return s.SideWhy;
        }
        if (s.Boss)
        {
            return "a boss fight";
        }
        if (s.CardUp)
        {
            return "the card is up";
        }
        return null;
    }
}
