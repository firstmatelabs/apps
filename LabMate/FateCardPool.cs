// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
namespace LabMate;

static class FateCardPool
{
    public const string Cards =
        "IncreasedRarityAffectedMonster=34;Gold=26;Belt=22;Gloves=19;Helmet=18;Currency=15;BodyArmour=15;Shield=14;Boots=13;Sword=11;" +
        "Gold,IncreasedRarityAffectedMonster*=11;Dagger=10;Threads=10;IncreasedRarityAffectedMonster,Currency*=9;Amulet=9;RareWeapon=8;Sceptre=7;Maps=7;Staff=7;" +
        "Currency,IncreasedRarityAffectedMonster*=7;Ring=6;Mace=6;UniqueWeapon=6;IncreasedRarityAffectedMonster,IncreasedRarityAffectedMonster*=6;Gold,Boots=6;" +
        "Divination=5;Gloves,Currency*=5;Belt,Gems*=5;Gold,Currency*=4;BodyArmour,Boots=4;BodyArmour,Currency*=4;RareWeapon,Currency*=4;Currency,Maps*=4;" +
        "Sword,IncreasedRarityAffectedMonster*=4;Wand=4;Gold,Sword=4;IncreasedRarityAffectedMonster,Maps*=4;Currency,Gold*=4;Axe,Gold*=4;Gold,Gold*=4;" +
        "Helmet,Gold*=4;Gold,Gloves=4;Gloves,IncreasedRarityAffectedMonster*=4;Currency,Currency*=4;Shield,IncreasedRarityAffectedMonster*=4;" +
        "Threads,Currency*=3;Maps,Currency*=3;IncreasedRarityAffectedMonster,Bow=3;Gloves,Gloves=3;Claw=3;Shield,Boots=3;Bow,Currency*=3;Belt,Gold*=3;" +
        "Belt,IncreasedRarityAffectedMonster*=3;Currency,Gloves=3;Bow=3;Belt,Mace=3;Dagger,Gold*=3;Belt,Currency*=3;Gloves,Staff=3;Shield,Belt=3;" +
        "Helmet,IncreasedRarityAffectedMonster*=3;Divination,Helmet=2;Claw,Currency*=2;Gems,IncreasedRarityAffectedMonster*=2;" +
        "IncreasedRarityAffectedMonster,Sword=2;Staff,Shield=2;Gold,Divination*=2;Boots,Divination*=2;IncreasedRarityAffectedMonster,Shield=2;Gold,Maps*=2;" +
        "Amulet,Currency*=2;Staff,Currency*=2;Threads,Gloves=2;Dagger,Ring=2;Currency,Sceptre=2;IncreasedRarityAffectedMonster,Boots=2;Boots,Currency*=2;" +
        "Maps,Bow=2;Dagger,Boots=2;Helmet,Gems*=2;Helmet,Currency*=2;RareWeapon,Gold*=2;Mace,Gold*=2;Helmet,Helmet=2;Boots,Belt=2;Amulet,Bow=2;Claw,Bow=2;" +
        "UniqueWeapon,Helmet=2;UniqueJewellery,Gold*=2;Gold,Claw=2;Belt,Boots=2;UniqueJewellery=2;Gloves,Gold*=2;Claw,Sword=2;" +
        "RareWeapon,IncreasedRarityAffectedMonster*=2;Currency,Boots=2;Shield,Amulet=2;Boots,Threads*=2;Wand,Gloves=2;Gold,Gems*=2;Currency,Gems*=2;" +
        "Amulet,IncreasedRarityAffectedMonster*=2;Belt,Gloves=2;Quiver=2;Staff,Gloves=2;Ring,Helmet=2;Helmet,BodyArmour=2;Gloves,Belt=2;Threads,Gold*=2;" +
        "Belt,Shield=2;Threads,Gems*=2;Wand,Gems*=2;UniqueWeapon,Currency*=2;Helmet,Gloves=2;Boots,IncreasedRarityAffectedMonster*=2;BodyArmour,Belt=2;" +
        "IncreasedRarityAffectedMonster,Gold*=2;Belt*,Amulet*=2;Sceptre,Amulet=2;Shield,IncreasedRarityAffectedMonster*,Gems*=2;Gloves,Boots=2;UniqueArmour=2;" +
        "Dagger,Currency*=2;BodyArmour,Maps*=2;BodyArmour,IncreasedRarityAffectedMonster*=2;RareWeapon,Sword=1;IncreasedRarityAffectedMonster,Amulet=1;" +
        "Shield,Claw=1;IncreasedRarityAffectedMonster,Sceptre=1;Threads,Gems*,IncreasedRarityAffectedMonster*=1;Sceptre,Ring,Currency*=1;Amulet,Gems*,Shield=1;" +
        "RareArmour,Currency*=1;RareArmour,IncreasedRarityAffectedMonster*=1;Divination,BodyArmour=1;Boots,Gold*,Maps*=1;" +
        "IncreasedRarityAffectedMonster,Maps*,Gold*=1;Boots,Sword,IncreasedRarityAffectedMonster*=1;Currency,Sword=1;" +
        "IncreasedRarityAffectedMonster,Ring,Sword=1;RareWeapon,Gloves,Maps*=1;Bow,Ring=1;Sword,Currency*=1;RareWeapon*,Currency*=1;Staff,Bow=1;" +
        "Currency*,Shield,Claw=1;Sceptre,Currency*=1;Boots,Gold*,Divination*=1;Staff,Amulet=1;Gold*=1;Gloves,Currency*,Gold*=1;Maps,Helmet=1;" +
        "Belt,Divination*,Staff=1;UniqueFlask,Sword=1;Helmet,Belt,Sword=1;Sword*,Divination*=1;Wand,Sword=1;IncreasedRarityAffectedMonster,Shield,Shield=1;" +
        "Gold,Helmet=1;Gloves,Gems*,Ring=1;Staff,Divination*=1;Gold,Gems*,Divination*=1;Gold,Gloves,Shield=1;UniqueWeapon,Gloves=1;Amulet,Helmet=1;" +
        "Boots,Belt,Ring=1;Bow,Threads*=1;UniqueWeapon,Threads*=1;Boots,Bow=1;Shield,Dagger=1;Boots,Amulet=1;Gold,UniqueAuguryItem*=1;" +
        "Boots,UniqueAuguryItem*,Gloves=1;IncreasedRarityAffectedMonster,Gloves=1;IncreasedRarityAffectedMonster,Helmet=1;Staff,Dagger=1;Belt,Divination*=1;" +
        "Gems=1;Sword,Divination=1;Gold,IncreasedRarityAffectedMonster*,Currency*=1;Boots,Dagger=1;" +
        "IncreasedRarityAffectedMonster,IncreasedRarityAffectedMonster*,Currency*=1;Staff,Helmet=1;Boots,Gold*,Gems*=1;Amulet,Gold*=1;Bow,Amulet,Shield=1;" +
        "Amulet,Axe=1;Shield,Gems*=1;Staff,Maps*=1;Shield,Maps*,Gems*=1;Gold*,Staff,Ring=1;Maps,Gold*,Viscera*=1;Bow,Shield,Boots=1;Gold*,Viscera*=1;" +
        "Divination,IncreasedRarityAffectedMonster*=1;Axe,IncreasedRarityAffectedMonster*=1;Sceptre,UniqueWeapon*=1;Shield,BodyArmour=1;" +
        "Maps,UniqueWeapon*,Ring=1;Axe,Belt,Helmet=1;Shield,Belt,Helmet=1;Gloves,BodyArmour=1;Dagger,Mace,Currency*=1;BodyArmour,RareWeapon=1;BodyArmour,Ring=1;" +
        "Dagger,Quiver=1;Bow,Maps*=1;Boots,Currency*,Shield=1;Staff,Boots=1;Threads,Belt=1;Dagger,Currency*,Belt=1;Claw,Helmet=1;Staff,Boots,Gloves=1;" +
        "Currency,Mace=1;Gold,Dagger=1;IncreasedRarityAffectedMonster,BodyArmour=1;Divination,Axe=1;Wand,Staff=1;Helmet,Shield=1;Claw,Claw=1;" +
        "UniqueArmour,IncreasedRarityAffectedMonster*=1;Staff,IncreasedRarityAffectedMonster*,Gems*=1;Shield,Gloves=1;Shield*=1;" +
        "Bow,IncreasedRarityAffectedMonster*=1;RareWeapon,Currency*,Gloves=1;Staff,IncreasedRarityAffectedMonster*=1;Gold,Belt,BodyArmour=1;" +
        "IncreasedRarityAffectedMonster,IncreasedRarityAffectedMonster*,Shield=1;Currency,Boots,Axe=1;" +
        "Amulet,IncreasedRarityAffectedMonster*,IncreasedRarityAffectedMonster*=1;Gloves,Shield=1;Dagger,IncreasedRarityAffectedMonster*=1;" +
        "IncreasedRarityAffectedMonster,Currency*,Shield=1;Boots,Axe=1;Belt,Claw=1;Gloves,Bow,Currency*=1;Staff,Gems*,Gloves=1;Amulet,UniqueArmour*=1;" +
        "Amulet,Gold*,UniqueArmour*=1;Divination,Gems*=1;UniqueJewellery,IncreasedRarityAffectedMonster*=1;Sword,Threads*=1;Divination,Threads*=1;" +
        "Sceptre,IncreasedRarityAffectedMonster*,Bow=1;Helmet,IncreasedRarityAffectedMonster*,Currency*=1;Boots,Bow,IncreasedRarityAffectedMonster*=1;" +
        "Divination,Currency*=1;Boots,Maps*=1;Helmet,Maps*=1;Wand,Currency*=1;RareWeapon,Gold*,BodyArmour=1;Belt,Threads*=1;Helmet,Shield,Threads*=1;" +
        "IncreasedRarityAffectedMonster,Divination*=1;Belt,Helmet,IncreasedRarityAffectedMonster*=1;Axe,Divination*=1;Shield,Currency*,Boots=1;" +
        "IncreasedRarityAffectedMonster,Boots,Boots=1;Helmet,Sceptre,Currency*=1;Claw,Dagger,Gems*=1;Gems,Gems*=1;Gold,Staff=1;Gloves,Divination*=1;" +
        "Currency,Divination*=1;Boots,Boots,Mace=1;Amulet,Currency*,Gold*=1;Quiver,Helmet,Ring=1;Ring,Gold*=1;Gold,BodyArmour=1;Staff,Staff=1;" +
        "Bow,Threads*,Quiver=1;Shield,Gloves,Gloves=1;Wand*,Currency*=1;RareWeapon,BodyArmour=1;Dagger,Gold*,Sword=1;BodyArmour*,Gold*=1;" +
        "Threads,IncreasedRarityAffectedMonster*,Belt=1;Currency,Dagger,Sword=1;Helmet,Gold*,IncreasedRarityAffectedMonster*=1;Shield,Amulet,Ring=1;" +
        "Boots,UniqueArmour*=1;Helmet,Wand=1;Gold,Gloves,Currency*=1;Gold,UniqueArmour*,Currency*=1;RareWeapon,Wand=1;Sceptre,Helmet,Helmet=1;" +
        "Helmet,RareWeapon=1;Bow,Gems*,Belt=1;Boots,Gold*,Currency*=1;Gems,Mace=1;UniqueJewellery,Axe=1;Gold,Currency*,Gems*=1;Shield,Gold*=1;" +
        "BodyArmour,IncreasedRarityAffectedMonster*,Helmet=1;Quiver,Helmet,Shield=1;RareWeapon,Divination*=1;Currency,Shield=1;Gold,UniqueJewellery*,Sword=1;" +
        "Gloves,Belt,Gloves=1;Gloves,UniqueJewellery*=1;Mace,Divination*=1;Ring,Staff=1;Helmet,Ring=1;Gold,Currency*,BodyArmour=1;Axe,Currency*=1;" +
        "Gold,Maps*,IncreasedRarityAffectedMonster*=1;Gold,Quiver=1;Mace,Gloves,Dagger=1;Gold,Axe=1;Sceptre,Dagger,IncreasedRarityAffectedMonster*=1;Axe=1;" +
        "Gloves,Helmet=1;Gold,Boots,RareWeapon=1;RareWeapon,Staff=1;Gold,Amulet=1;UniqueArmour,Shield=1;UniqueWeapon,Belt=1;" +
        "Divination,IncreasedRarityAffectedMonster*,Shield=1;Shield,Maps*=1;Axe,Gold*,Belt=1;Gold,Bow=1;Maps,Gold*=1;Maps,Dagger,Dagger=1;UniqueArmour,Gloves=1;" +
        "Dagger,Mace=1;Mace,IncreasedRarityAffectedMonster*,Wand=1;Quiver,IncreasedRarityAffectedMonster*,Boots=1;Amulet,Currency*,Currency*=1;Boots,Sceptre=1;" +
        "Sceptre,Helmet=1;UniqueArmour,Mace=1;Mace,UniqueArmour*=1;IncreasedRarityAffectedMonster,Axe,Belt=1;IncreasedRarityAffectedMonster,UniqueArmour*=1;" +
        "Bow*,Currency*=1;Threads,Mace=1;Shield,Helmet=1;Currency,Helmet=1;Gold,Ring=1;Ring,BodyArmour,BodyArmour=1;Sceptre,Gold*=1;Maps,Amulet=1;" +
        "Staff*,Quiver,Shield*=1;Shield,Threads*=1;Amulet,Gloves,Threads*=1;Amulet,BodyArmour=1;Helmet,Threads*=1;" +
        "Ring,IncreasedRarityAffectedMonster*,IncreasedRarityAffectedMonster*=1;Staff,Amulet,Shield=1;" +
        "IncreasedRarityAffectedMonster,Maps*,IncreasedRarityAffectedMonster*=1;Divination,Maps*=1;Shield,AnnulmentOrb*=1;Boots,BodyArmour=1;" +
        "UniqueJewellery,Currency*,Gold*=1;Helmet,AnnulmentOrb*=1;Dagger,Ring,AnnulmentOrb*=1;Currency,DivineOrb*=1;Staff,Gems*=1;Gold,DivineOrb*=1;" +
        "BodyArmour,Amulet*=1;Ring,Maps*=1;Belt,Helmet=1;Boots,Bow,Helmet=1;UniqueJewellery,Viscera*=1;Boots,Claw=1;UniqueArmour,Gold*=1;" +
        "IncreasedRarityAffectedMonster,Gold*,Viscera*=1;RareWeapon,Belt=1;Divination,IncreasedRarityAffectedMonster*,Currency*=1;FishingRod,Currency*=1;" +
        "Wand,IncreasedRarityAffectedMonster*=1;RareWeapon,AnnulmentOrb*=1;Dagger,AnnulmentOrb*=1;Boots,AnnulmentOrb*=1;BodyArmour,Staff=1;" +
        "IncreasedRarityAffectedMonster,RareWeapon=1;Shield*,Gold*=1;Divination,Claw=1;Claw,Boots=1;Ring,Currency*=1;IncreasedRarityAffectedMonster,Axe=1;" +
        "Amulet,Currency*,IncreasedRarityAffectedMonster*=1;Shield,Ring=1;Gold,Mace=1;Gold,Bow,Amulet=1;Sceptre,Quiver=1;BodyArmour,Mace=1;Shield,Staff,Gold*=1;" +
        "Staff,RareWeapon=1;Dagger,IncreasedRarityAffectedMonster*,Gems*=1;Gloves,Currency*,IncreasedRarityAffectedMonster*=1;Wand*,Boots*=1;Boots,RareWeapon=1;" +
        "Threads,Ring=1;Ring*,Currency*=1;Belt,Ring=1;Maps*,IncreasedRarityAffectedMonster*=1;Belt,Gloves*=1;Quiver,Gold*=1;BodyArmour,Ring,Gold*=1;" +
        "Sword,Belt,Gloves=1;Dagger,Gold*,Currency*=1;Currency,BodyArmour=1;Sword,Claw,IncreasedRarityAffectedMonster*=1;Mace,Claw=1;Gloves,Quiver,Maps*=1;" +
        "Helmet,Quiver=1;UniqueArmour,Bow=1;Shield*,Gloves,Amulet=1;Currency*,Belt=1;RareWeapon,Maps*,BodyArmour=1;Gems,Gloves=1;Gloves,Quiver,Sceptre=1;" +
        "IncreasedRarityAffectedMonster,Ring=1;Claw,Divination*=1;Threads,Threads*,Threads*=1;" +
        "IncreasedRarityAffectedMonster,Axe,IncreasedRarityAffectedMonster*=1;Staff,Gold*=1;Axe,Helmet=1;Belt,Threads*,IncreasedRarityAffectedMonster*=1;" +
        "BodyArmour,Shield,IncreasedRarityAffectedMonster*=1;Currency,Currency*,IncreasedRarityAffectedMonster*=1;Helmet,Belt=1;Currency,Belt=1;" +
        "Staff,UniqueWeapon*=1;Staff,Currency*,IncreasedRarityAffectedMonster*=1;";
}
