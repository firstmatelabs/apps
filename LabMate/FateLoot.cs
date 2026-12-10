// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Text.RegularExpressions;

namespace LabMate;

static class FateLoot
{
        static readonly string[] Names = (
        "Stacked Deck|Aberrant Fossil|Abrasive Catalyst|Abyssal Delirium Orb|Abyssal Incubator|Accelerating Catalyst|Aetheric Fossil|Afarud Enshrouding Crystal|" +
        "Albino Crab Claw|Albino Rhoa Feather|Alchemy Shard|Alteration Shard|Amber Oil|Amplifying Power Core|Ancestral Tattoo of Bloodlines|" +
        "Ancient Orb|Ancient Shard|Annulment Shard|Apprentice Cartographer's Seal|Armour Recombinator|Armourer's Scrap|Armoursmith's Delirium Orb|" +
        "Astragali|Augmentation Implant|Augmenting Power Core|Awakened Sextant|Azure Oil|Bestiary Orb|Binding Shard|Black Oil|" +
        "Blacksmith's Delirium Orb|Blacksmith's Whetstone|Blessed Orb|Blessing of Chayula|Blessing of Esh|Blessing of Tul|Blessing of Uul-Netol|" +
        "Blessing of Xoph|Blighted Delirium Orb|Blighted Incubator|Blighted Scouting Report|Bloodstained Fossil|Bound Fossil|Bound Rune|Bounty Rune|" +
        "Broken Mirror of Kalandra|Burial Medallion|Cartographer's Chisel|Cartographer's Delirium Orb|Cartographer's Incubator|" +
        "Celestial Armoursmith's Incubator|Celestial Blacksmith's Incubator|Celestial Jeweller's Incubator|Challenging Delirium Orb|" +
        "Challenging Incubator|Chaos Orb|Chaos Shard|Chaotic Astrolabe|Charged Compass|Chromatic Orb|Clear Oil|Coin of Desecration|" +
        "Coin of Restoration|Comprehensive Scouting Report|Corroded Fossil|Corrupt|Crimson Oil|Cryptic Astrolabe|Crystalline Geode|" +
        "Crystallised Rancour|Dead Man's Sulphur|Deafening Essence of Anger|Deafening Essence of Anguish|Deafening Essence of Contempt|" +
        "Deafening Essence of Doubt|Deafening Essence of Dread|Deafening Essence of Envy|Deafening Essence of Fear|Deafening Essence of Greed|" +
        "Deafening Essence of Hatred|Deafening Essence of Loathing|Deafening Essence of Misery|Deafening Essence of Rage|Deafening Essence of Scorn|" +
        "Deafening Essence of Sorrow|Deafening Essence of Spite|Deafening Essence of Suffering|Deafening Essence of Torment|Deafening Essence of Woe|" +
        "Deafening Essence of Wrath|Deafening Essence of Zeal|Deceptive Astrolabe|Deft Fossil|Delirious Scouting Report|Delirium Orb|Dense Fossil|" +
        "Deregulation Scroll|Dextral Catalyst|Divine Orb|Diviner's Delirium Orb|Diviner's Incubator|Djinn-Touched Vaal Orb|Elder's Exalted Orb|" +
        "Eldritch Chaos Orb|Eldritch Exalted Orb|Eldritch Incubator|Eldritch Orb of Annulment|Electroshock Scroll|Elevated Sextant|Empty Coffin|" +
        "Enchant|Enchanted Incubator|Engineer's Orb|Engineer's Shard|Enkindling Orb|Essence of Delirium|Essence of Desolation|Essence of Horror|" +
        "Essence of Hysteria|Essence of Insanity|Essence of Trickery|Eternal Orb|Exalted Implant|Exalted Orb|Exalted Shard|" +
        "Exceptional Eldritch Ember|Exceptional Eldritch Ichor|Exotic Coinage|Explorer's Scouting Report|Faceted Fossil|Facetor's Lens|" +
        "Fading Reflecting Mist|Feral Astrolabe|Feral Incubator|Fertile Catalyst|Filled Coffin|Fine Delirium Orb|Fine Incubator|Flesh of Xesht|" +
        "Forbidden Tattoo of the Duelist|Forbidden Tattoo of the Marauder|Forbidden Tattoo of the Ranger|Forbidden Tattoo of the Scion|" +
        "Forbidden Tattoo of the Shadow|Forbidden Tattoo of the Templar|Forbidden Tattoo of the Witch|Foreboding Incubator|Fossilised Delirium Orb|" +
        "Fossilised Incubator|Foulborn Exalted Orb|Foulborn Orb of Augmentation|Foulborn Regal Orb|Fractured Fossil|Fracturing Orb|Fracturing Shard|" +
        "Fragmentation Scroll|Fragmented Delirium Orb|Fragmented Incubator|Frayed Thread|Frigid Fossil|Fruiting Astrolabe|Fundamental Fossil|" +
        "Fungal Astrolabe|Gemcutter's Incubator|Gemcutter's Prism|Gemcutters Lens|Geomancer's Incubator|Gilded Fossil|Glassblower's Bauble|" +
        "Glyphic Fossil|Gold|Golden Oil|Grand Eldritch Ember|Grand Eldritch Ichor|Grasping Astrolabe|Greater Eldritch Ember|Greater Eldritch Ichor|" +
        "Haemocombustion Scroll|Harbinger's Orb|Harbinger's Shard|Hinekora's Lock|Hollow Fossil|Honoured Incubator|Honoured Tattoo of the Barbarian|" +
        "Honoured Tattoo of the Berserker|Honoured Tattoo of the Dove|Honoured Tattoo of the Flock|Honoured Tattoo of the Flood|" +
        "Honoured Tattoo of the Hatungo|Honoured Tattoo of the Hunter|Honoured Tattoo of the Makanga|Honoured Tattoo of the Mountain|" +
        "Honoured Tattoo of the Oak|Honoured Tattoo of the Pa|Honoured Tattoo of the Pillager|Honoured Tattoo of the Sky|" +
        "Honoured Tattoo of the Storm|Honoured Tattoo of the Tuatara|Honoured Tattoo of the Turtle|Honoured Tattoo of the Warlord|" +
        "Honoured Tattoo of the Wise|Horizon Shard|Igneous Geode|Imbued Catalyst|Immortal Astrolabe|Imperial Delirium Orb|" +
        "Imperial Enshrouding Crystal|Imprint|Imprinted Bestiary Orb|Indigo Oil|Influenced Scouting Report|Infused Engineer's Orb|Infused Incubator|" +
        "Instilling Orb|Intrinsic Catalyst|Jagged Fossil|Jeweller's Delirium Orb|Jeweller's Orb|Jewellery Recombinator|Journey Rune|" +
        "Journey Tattoo of Makanui|Journey Tattoo of the Body|Journey Tattoo of the Mind|Journey Tattoo of the Soul|Journeyman Cartographer's Seal|" +
        "Kalguuran Delirium Orb|Kalguuran Incubator|Karui Enshrouding Crystal|Lesser Eldritch Ember|Lesser Eldritch Ichor|Life Rune|" +
        "Lightless Astrolabe|Loyalty Tattoo of Ahuana|Loyalty Tattoo of Akoya|Loyalty Tattoo of Ikiaho|Loyalty Tattoo of Kahuturoa|" +
        "Loyalty Tattoo of Kaom|Loyalty Tattoo of Kiloava|Loyalty Tattoo of Maata|Loyalty Tattoo of Rakiata|Loyalty Tattoo of Tawhanuku|" +
        "Loyalty Tattoo of Utula|Lucent Fossil|Lycia's Invocation of Acrobatics|Lycia's Invocation of Ancestral Bond|" +
        "Lycia's Invocation of Arrow Dancing|Lycia's Invocation of Avatar of Fire|Lycia's Invocation of Blood Magic|" +
        "Lycia's Invocation of Call to Arms|Lycia's Invocation of Conduit|Lycia's Invocation of Crimson Dance|Lycia's Invocation of Divine Shield|" +
        "Lycia's Invocation of Eldritch Battery|Lycia's Invocation of Elemental Equilibrium|Lycia's Invocation of Elemental Overload|" +
        "Lycia's Invocation of Eternal Youth|Lycia's Invocation of Ghost Dance|Lycia's Invocation of Ghost Reaver|" +
        "Lycia's Invocation of Glancing Blows|Lycia's Invocation of Hex Master|Lycia's Invocation of Imbalanced Guard|" +
        "Lycia's Invocation of Iron Grip|Lycia's Invocation of Iron Reflexes|Lycia's Invocation of Iron Will|Lycia's Invocation of Lethe Shade|" +
        "Lycia's Invocation of Magebane|Lycia's Invocation of Mind over Matter|Lycia's Invocation of Minion Instability|" +
        "Lycia's Invocation of Pain Attunement|Lycia's Invocation of Perfect Agony|Lycia's Invocation of Point Blank|" +
        "Lycia's Invocation of Precise Technique|Lycia's Invocation of Resolute Technique|Lycia's Invocation of Runebinder|" +
        "Lycia's Invocation of Solipsism|Lycia's Invocation of Supreme Ego|Lycia's Invocation of Unwavering Stance|Lycia's Invocation of Vaal Pact|" +
        "Lycia's Invocation of Versatile Combatant|Lycia's Invocation of Wicked Ward|Lycia's Invocation of Wind Dancer|" +
        "Lycia's Invocation of Zealot's Oath|Lycia's Invocation of the Agnostic|Lycia's Invocation of the Impaler|Maddening Incubator|Magmatic Ore|" +
        "Maraketh Enshrouding Crystal|Master Cartographer's Seal|Maven's Chisel of Avarice|Maven's Chisel of Divination|" +
        "Maven's Chisel of Procurement|Maven's Chisel of Proliferation|Maven's Chisel of Threads|Memory of Loneliness|Memory of Reverence|" +
        "Memory of Trauma|Metallic Fossil|Miraged Incubator|Mirror Shard|Mirror of Kalandra|Mountain Rune|Muttering Essence of Anger|" +
        "Muttering Essence of Contempt|Muttering Essence of Fear|Muttering Essence of Greed|Muttering Essence of Hatred|Muttering Essence of Sorrow|" +
        "Muttering Essence of Torment|Muttering Essence of Woe|Mysterious Incubator|Nameless Astrolabe|Necromancy Net|Noxious Catalyst|" +
        "Obscured Delirium Orb|Obscured Incubator|Oil Extractor|Omen of Acceleration|Omen of Adrenaline|Omen of Amelioration|Omen of Bequeathal|" +
        "Omen of Brilliance|Omen of Connections|Omen of Death's Door|Omen of Death-dancing|Omen of Fortune|Omen of Refreshment|Omen of Resurgence|" +
        "Omen of Return|Omen of Revenge|Omen of Trichromatism|Omen of the Jeweller|Omen of the Soul Devourer|Opalescent Oil|" +
        "Operative's Scouting Report|Opulent Fossil|Orb of Alchemy|Orb of Alteration|Orb of Annulment|Orb of Augmentation|Orb of Binding|" +
        "Orb of Chance|Orb of Conflict|Orb of Dominance|Orb of Fusing|Orb of Horizons|Orb of Intention|Orb of Regret|Orb of Remembrance|" +
        "Orb of Scouring|Orb of Transmutation|Orb of Unmaking|Orb of Unravelling|Originator's Exalted Orb|Ornate Incubator|Otherworldly Incubator|" +
        "Otherworldly Scouting Report|Perandus Coin|Portal Scroll|Power Core|Power Rune|Primal Crystallised Lifeforce|Primal Delirium Orb|" +
        "Primal Incubator|Prime Regrading Lens|Prime Sextant|Primordial Exalted Orb|Prismatic Catalyst|Prismatic Fossil|Prismatic Oil|" +
        "Pristine Fossil|Prophecy|Prospecting Astrolabe|Reflecting Mist|Reflective Oil|Refracting Fog|Regal Implant|Regal Orb|Regal Shard|" +
        "Reinforced Iron Net|Reinforced Rope Net|Reinforced Steel Net|Remnant of Corruption|Ritual Splinter|Ritual Vessel|River Rune|Royal Astrolabe|" +
        "Runegraft of Bellows|Runegraft of Blasphemy|Runegraft of Connection|Runegraft of Consecration|Runegraft of Fury|Runegraft of Gemcraft|" +
        "Runegraft of Loyalty|Runegraft of Quaffing|Runegraft of Rallying|Runegraft of Refraction|Runegraft of Restitching|Runegraft of Resurgence|" +
        "Runegraft of Rotblood|Runegraft of Stability|Runegraft of Suffering|Runegraft of Time|Runegraft of Treachery|Runegraft of the Agile|" +
        "Runegraft of the Angler|Runegraft of the Bound|Runegraft of the Combatant|Runegraft of the Fortress|Runegraft of the Gauche|" +
        "Runegraft of the Imbued|Runegraft of the Jeweller|Runegraft of the Novamark|Runegraft of the River|Runegraft of the Sinistral|" +
        "Runegraft of the Soulwick|Runegraft of the Spellbound|Runegraft of the Warp|Runegraft of the Witchmark|Runic Astrolabe|" +
        "Sacred Crystallised Lifeforce|Sacred Incubator|Sacred Orb|Sanctified Fossil|Scorched Fossil|Scrap Metal|Screaming Essence of Anger|" +
        "Screaming Essence of Anguish|Screaming Essence of Contempt|Screaming Essence of Doubt|Screaming Essence of Dread|Screaming Essence of Envy|" +
        "Screaming Essence of Fear|Screaming Essence of Greed|Screaming Essence of Hatred|Screaming Essence of Loathing|Screaming Essence of Misery|" +
        "Screaming Essence of Rage|Screaming Essence of Scorn|Screaming Essence of Sorrow|Screaming Essence of Spite|Screaming Essence of Suffering|" +
        "Screaming Essence of Torment|Screaming Essence of Woe|Screaming Essence of Wrath|Screaming Essence of Zeal|Scroll Fragment|Scroll of Wisdom|" +
        "Scrying Orb|Secondary Regrading Lens|Sepia Oil|Serrated Fossil|Shaper's Exalted Orb|Shrieking Essence of Anger|Shrieking Essence of Anguish|" +
        "Shrieking Essence of Contempt|Shrieking Essence of Doubt|Shrieking Essence of Dread|Shrieking Essence of Envy|Shrieking Essence of Fear|" +
        "Shrieking Essence of Greed|Shrieking Essence of Hatred|Shrieking Essence of Loathing|Shrieking Essence of Misery|Shrieking Essence of Rage|" +
        "Shrieking Essence of Scorn|Shrieking Essence of Sorrow|Shrieking Essence of Spite|Shrieking Essence of Suffering|" +
        "Shrieking Essence of Torment|Shrieking Essence of Woe|Shrieking Essence of Wrath|Shrieking Essence of Zeal|Shuddering Fossil|Silver Coin|" +
        "Silver Oil|Simple Iron Net|Simple Rope Net|Simple Sextant|Simple Steel Net|Simulacrum Splinter|Singular Delirium Orb|Singular Incubator|" +
        "Singular Scouting Report|Sinistral Catalyst|Skittering Incubator|Soul Core of Finesse|Soul Core of Instability|Soul Core of Intellect|" +
        "Soul Core of Might|Specularity Scroll|Splinter of Chayula|Splinter of Esh|Splinter of Tul|Splinter of Uul-Netol|Splinter of Xoph|" +
        "Strong Iron Net|Strong Rope Net|Strong Steel Net|Sun Rune|Surveyor's Compass|Tailoring Orb|Tainted Armourer's Scrap|" +
        "Tainted Blacksmith's Whetstone|Tainted Blessing|Tainted Catalyst|Tainted Chaos Orb|Tainted Chromatic Orb|Tainted Divine Teardrop|" +
        "Tainted Exalted Orb|Tainted Jeweller's Orb|Tainted Mythic Orb|Tainted Oil|Tainted Orb of Fusing|Tangled Fossil|" +
        "Tattoo of the Arohongui Makanga|Tattoo of the Arohongui Moonwarden|Tattoo of the Arohongui Scout|Tattoo of the Arohongui Shaman|" +
        "Tattoo of the Arohongui Warmonger|Tattoo of the Arohongui Warrior|Tattoo of the Hinekora Deathwarden|Tattoo of the Hinekora Makanga|" +
        "Tattoo of the Hinekora Shaman|Tattoo of the Hinekora Storyteller|Tattoo of the Hinekora Warmonger|Tattoo of the Hinekora Warrior|" +
        "Tattoo of the Kitava Blood Drinker|Tattoo of the Kitava Heart Eater|Tattoo of the Kitava Makanga|Tattoo of the Kitava Rebel|" +
        "Tattoo of the Kitava Shaman|Tattoo of the Kitava Warrior|Tattoo of the Ngamahu Firewalker|Tattoo of the Ngamahu Makanga|" +
        "Tattoo of the Ngamahu Shaman|Tattoo of the Ngamahu Warmonger|Tattoo of the Ngamahu Warrior|Tattoo of the Ngamahu Woodcarver|" +
        "Tattoo of the Ramako Archer|Tattoo of the Ramako Fleetfoot|Tattoo of the Ramako Makanga|Tattoo of the Ramako Scout|" +
        "Tattoo of the Ramako Shaman|Tattoo of the Ramako Sniper|Tattoo of the Rongokurai Brute|Tattoo of the Rongokurai Goliath|" +
        "Tattoo of the Rongokurai Guard|Tattoo of the Rongokurai Makanga|Tattoo of the Rongokurai Turtle|Tattoo of the Rongokurai Warrior|" +
        "Tattoo of the Tasalio Bladedancer|Tattoo of the Tasalio Makanga|Tattoo of the Tasalio Scout|Tattoo of the Tasalio Shaman|" +
        "Tattoo of the Tasalio Tideshifter|Tattoo of the Tasalio Warrior|Tattoo of the Tawhoa Herbalist|Tattoo of the Tawhoa Makanga|" +
        "Tattoo of the Tawhoa Naturalist|Tattoo of the Tawhoa Scout|Tattoo of the Tawhoa Shaman|Tattoo of the Tawhoa Warrior|" +
        "Tattoo of the Tukohama Brawler|Tattoo of the Tukohama Makanga|Tattoo of the Tukohama Shaman|Tattoo of the Tukohama Warcaller|" +
        "Tattoo of the Tukohama Warmonger|Tattoo of the Tukohama Warrior|Tattoo of the Valako Makanga|Tattoo of the Valako Scout|" +
        "Tattoo of the Valako Shaman|Tattoo of the Valako Shieldbearer|Tattoo of the Valako Stormrider|Tattoo of the Valako Warrior|Teal Oil|" +
        "Tempering Catalyst|Tempering Orb|Templar Astrolabe|Templar Enshrouding Crystal|Thaumaturge's Delirium Orb|Thaumaturge's Incubator|" +
        "Thaumaturgical Net|Threaded Delirium Orb|Time Rune|Time-Lost Incubator|Time-light Scroll|Timeless Astrolabe|Timeless Delirium Orb|" +
        "Timeless Eternal Empire Splinter|Timeless Karui Splinter|Timeless Maraketh Splinter|Timeless Templar Splinter|Timeless Vaal Splinter|" +
        "Transforming Power Core|Transmutation Shard|Turbulent Catalyst|Uncarved Gemstone|Unshaping Orb|Unstable Catalyst|Unstable Implant|" +
        "Vaal Enshrouding Crystal|Vaal Orb|Vaal Scouting Report|Valdo's Puzzle Box|Veiled Chaos Orb|Veiled Exalted Orb|Veiled Scarab|Verdant Oil|" +
        "Vial of Awakening|Vial of Consequence|Vial of Dominance|Vial of Fate|Vial of Sacrifice|Vial of Summoning|Vial of Transcendence|" +
        "Vial of the Ghost|Vial of the Ritual|Violet Oil|Vivid Crystallised Lifeforce|Volatile Vaal Orb|Wailing Essence of Anger|" +
        "Wailing Essence of Anguish|Wailing Essence of Contempt|Wailing Essence of Doubt|Wailing Essence of Fear|Wailing Essence of Greed|" +
        "Wailing Essence of Hatred|Wailing Essence of Loathing|Wailing Essence of Rage|Wailing Essence of Sorrow|Wailing Essence of Spite|" +
        "Wailing Essence of Suffering|Wailing Essence of Torment|Wailing Essence of Woe|Wailing Essence of Wrath|Wailing Essence of Zeal|War Rune|" +
        "Weapon Recombinator|Weeping Essence of Anger|Weeping Essence of Contempt|Weeping Essence of Doubt|Weeping Essence of Fear|" +
        "Weeping Essence of Greed|Weeping Essence of Hatred|Weeping Essence of Rage|Weeping Essence of Sorrow|Weeping Essence of Suffering|" +
        "Weeping Essence of Torment|Weeping Essence of Woe|Weeping Essence of Wrath|Whispering Delirium Orb|Whispering Essence of Contempt|" +
        "Whispering Essence of Greed|Whispering Essence of Hatred|Whispering Essence of Woe|Whispering Incubator|Wild Crystallised Lifeforce|").Split('|', StringSplitOptions.RemoveEmptyEntries);

        static int StackSize(string read) => Math.Max(1, int.Parse(read.Replace('O', '0').Replace('o', '0').Replace('I', '1').Replace('l', '1'), System.Globalization.CultureInfo.InvariantCulture));

    static readonly Regex LeadCount = new(@"^((?:[0-9][0-9OoIl]{0,2}|[IlO][0-9OoIl]{1,2}))\s*[xX×]", RegexOptions.CultureInvariant);

        static int? StackCount(Bitmap picture, Rectangle box, double[]? zooms = null)
    {
        var pad = Math.Max(4, box.Height / 2);
        var area = Rectangle.FromLTRB(box.Left - box.Height * 2, box.Top - pad, box.Right + pad, box.Bottom + pad);
        foreach (var zoom in zooms ?? [2.0, 3.0, 1.5, 2.5])
        {
            foreach (var l in FateText.Read(picture, area, zoom))
            {
                var m = LeadCount.Match(l.Text.Trim());
                if (m.Success && StackSize(m.Groups[1].Value) is var n and >= 2)
                {
                    return n;
                }
            }
        }
        return null;
    }

    static readonly Regex InnerStack = new(@"(?<![0-9A-Za-z])(?:[0-9][0-9OoIl]{0,2}|[IlO][0-9OoIl]{1,2})\s*[xX×]\s+[A-Za-z]", RegexOptions.CultureInvariant);
    static readonly Regex LoneX =new(@"^[xX×]\s+(.{4,45})$", RegexOptions.CultureInvariant);
    static readonly Regex TailCount = new(@"(?:^|[^0-9])([0-9]{1,3})\s*$", RegexOptions.CultureInvariant);
    static readonly Regex Label =new(@"^(?:((?:[0-9][0-9OoIl]{0,2}|[IlO][0-9OoIl]{1,2}))\s*[xX×]\s+)?(.{4,45})$", RegexOptions.CultureInvariant);
    static readonly Regex TrailingCount = new(@"[\s\-–]*[0-9]{1,3}\s*$", RegexOptions.CultureInvariant);

    sealed record Found(string Name, int Count, bool HasCount, Rectangle Box);

        static Rectangle ChatArea(Bitmap p) => Rectangle.FromLTRB(0, (int)(p.Height * 0.25), (int)(p.Height * 0.68), (int)(p.Height * 0.83));

        static bool OnPlate(Bitmap p, Rectangle box)
    {
        var gap = Math.Max(1, box.Height / 10);
        foreach (var y in new[] { box.Top - gap, box.Bottom + gap })
        {
            if (y < 0 || y >= p.Height)
            {
                return false;
            }
            double sum = 0, squares = 0;
            var n = 0;
            for (var x = Math.Max(0, box.Left + (box.Width / 4)); x < Math.Min(p.Width, box.Right - (box.Width / 8)); x += Math.Max(1, box.Width / 60))
            {
                var c = p.GetPixel(x, y);
                var v = (c.R + c.G + c.B) / 3.0;
                sum += v;
                squares += v * v;
                n++;
            }
            if (n < 5 || (squares / n) - (sum / n * (sum / n)) > 64)
            {
                return false;
            }
        }
        return true;
    }

    static bool SameRow(Rectangle a, Rectangle b) => a.Top < b.Bottom && b.Top < a.Bottom;

        public static Dictionary<string, int> Read(Bitmap picture)
    {
        var zoom = picture.Height < 1300 ? 2 : 1;
        var lines = FateText.Read(picture, new Rectangle(0, 0, picture.Width, picture.Height), zoom).ToList();
        var all = Names.Concat(FateValues.PricedNames()).ToArray();
        var reads = new List<Found>();
        var chat = ChatArea(picture);

        var chatRows = lines.Where(l => chat.Contains(l.Box.Left, l.Box.Top) && l.Box.Left < picture.Height * 0.03).Select(l => l.Box).ToList();
        FateText.Line? before = null;
        for (var i = 0; i < lines.Count; i++)
        {
            var line = lines[i];
            var said = line.Text.Trim();
            var inChat = chat.Contains(line.Box.Left, line.Box.Top + (line.Box.Height / 2));
            if (inChat && (chatRows.Any(r => SameRow(r, line.Box)) || !OnPlate(picture, line.Box)))
            {
                before = null;
                continue;
            }
            var above = before;
            before = line;

            if (InnerStack.Match(said) is { Success: true } inner && inner.Index > 0)
            {
                said = said[inner.Index..].TrimStart(' ', '-', '•', '·', ',');
            }
            said = said.TrimEnd(',', '.', '!', '\'', ' ');
            var m = Label.Match(said);
            if (!m.Success)
            {
                continue;
            }
            var text = m.Groups[2].Value.Trim();
            int? split = null;
            if (!m.Groups[1].Success)
            {

                var lone = LoneX.Match(text);
                if (lone.Success)
                {
                    text = lone.Groups[1].Value.Trim();

                    var tail = above is { } a && a.Box.Left < line.Box.Right && line.Box.Left < a.Box.Right
                        && line.Box.Top >= a.Box.Top && line.Box.Top - a.Box.Bottom < Math.Max(8, line.Box.Height * 3 / 2)
                        ? TailCount.Match(a.Text.Trim()) : Match.Empty;
                    if (tail.Success && int.Parse(tail.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture) is var t and >= 2)
                    {
                        split = t;
                    }
                    else
                    {

                        split = StackCount(picture, line.Box) ?? 2;
                    }
                }
            }

            var name = Array.Find(Names, n => FateText.Like(text, n)) ?? Array.Find(FateValues.PricedNames(), n => FateText.Like(text, n));

            int? endCount = null;
            var fromEnd = false;
            for (var cut = text.IndexOf(' ', StringComparison.Ordinal); name is null && cut > 0; cut = text.IndexOf(' ', cut + 1))
            {
                var end = text[(cut + 1)..].TrimStart('-', '•', '·', ' ');
                var em = Label.Match(end);
                var endText = em.Success ? em.Groups[2].Value.Trim() : end;
                if (endText.Length >= 8)
                {
                    name = Array.Find(Names, n => FateText.Like(endText, n)) ?? Array.Find(FateValues.PricedNames(), n => FateText.Like(endText, n));
                    if (name is not null)
                    {
                        fromEnd = true;
                        endCount = em.Success && em.Groups[1].Success ? StackSize(em.Groups[1].Value) : null;
                    }
                }
            }
            if (name is null or "Gold")
            {
                continue;
            }
            var box = line.Box;

            if (i + 1 < lines.Count)
            {
                var next = lines[i + 1];
                var beside = SameRow(box, next.Box) && next.Box.Left >= box.Left && next.Box.Left - box.Right < box.Height * 2;
                var under = next.Box.Top >= box.Top && next.Box.Top - box.Bottom < Math.Max(8, box.Height * 3 / 2)
                    && next.Box.Left < box.Right && box.Left < next.Box.Right;
                var rest = TrailingCount.Replace(next.Text.Trim().TrimEnd(',', '.', '!', '\'', ' '), "");
                var longer = (beside || under) ? all.FirstOrDefault(n => n.Length > name.Length + 1 && n.StartsWith(name + " ", StringComparison.Ordinal)
                    && FateText.Like(rest, n[(name.Length + 1)..])) : null;
                if (longer is not null)
                {
                    name = longer;
                    i++;
                    before = lines[i];
                }
            }

            if (!fromEnd && !m.Groups[1].Success && split is null)
            {
                split = StackCount(picture, line.Box, [2.0]);
            }
            if (fromEnd)
            {
                reads.Add(new Found(name, endCount ?? 1, endCount is not null, box));
                continue;
            }
            var has = m.Groups[1].Success || split is not null;
            reads.Add(new Found(name, m.Groups[1].Success ? StackSize(m.Groups[1].Value) : split ?? 1, has, box));
        }

        for (var k = reads.Count - 1; k >= 0; k--)
        {
            var part = reads[k];
            var whole = reads.FindIndex(w => !ReferenceEquals(w, part) && w.Name.Length > part.Name.Length + 1
                && w.Name.StartsWith(part.Name + " ", StringComparison.Ordinal) && SameRow(w.Box, part.Box)
                && w.Box.Left < part.Box.Right && part.Box.Left < w.Box.Right);
            if (whole >= 0)
            {
                if (part.HasCount && !reads[whole].HasCount)
                {
                    reads[whole] = reads[whole] with { Count = part.Count, HasCount = true };
                }
                reads.RemoveAt(k);
            }
        }

        for (var k = reads.Count - 1; k >= 0; k--)
        {
            var twin = reads.FindIndex(w => !ReferenceEquals(w, reads[k]) && w.Name == reads[k].Name && SameRow(w.Box, reads[k].Box)
                && w.Box.Left < reads[k].Box.Right && reads[k].Box.Left < w.Box.Right);
            if (twin >= 0)
            {
                if (reads[k].Count > reads[twin].Count)
                {
                    reads[twin] = reads[twin] with { Count = reads[k].Count, HasCount = true };
                }
                reads.RemoveAt(k);
            }
        }
        var found = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var r in reads)
        {
            found[r.Name] = found.GetValueOrDefault(r.Name) + r.Count;
        }
        return found;
    }
}
