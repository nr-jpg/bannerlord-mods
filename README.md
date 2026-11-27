# Overview

Mount & Blade II: Bannerlord modding.

Built and tested against game version: v1.5.7

## What GrindTweaks Does

The goal is to reduce the grind and speed up the game progression for faster playthroughs. Additional QOL changes are added for extra fun, full list below.

### Smithing

- **Reduced Smithing Stamina Cost**: All smithing actions (refining, smithing, smelting) use 50% less stamina
- **Smithing Stamina Regenerates Always**: Crafting stamina regenerates while moving in the world, not just inside settlements (+5 per hour, +10 with the Practical Smith perk)
- **Increased Smith Skill Gains**: Smithing experience is increased by 1.5x for refining, smelting, and crafting (free build and orders)
- **Faster Part Unlocks**: Smelting items grants part research progress at 4x the normal rate

### Character Progression

- **Level Cap Raised to 100**: Character level cap increased from vanilla 50 to 100
- **Smoother Level Progression**: Reduced skill requirements per level with ~12.5% early growth (vs vanilla's 20%) and capped at +75,000 skill per level for levels 40-99 to be realistically achievable
- **Battle Renown Doubled**: Winning parties earn double renown from battles
- **Tournament Rewards Increased**: Guaranteed minimum 8 renown reward from tournament victories

### Party Progression

- **Party Size Scales with Skills**: Leadership and Steward skills now increase maximum party size for mobile lord parties (30% of each skill's value, rounded); garrisons, patrols, caravans, and villager parties are unaffected
- **Non-Hero Troops XP Boosted**: All non-hero troops earn double combat XP from hits in battle
- **Non-Hero Troop Training XP Doubled**: Non-hero troops also earn 2x daily training and shared party experience
- **Mount Upgrades**: Horse requirements for troop upgrades are removed. To balance this, gold requirements are increased dramatically - 2x for normal horse or 8x for war/noble horse

### Combat

- **Two-Handed Slice-Through for All 2H Weapons**: Extends vanilla slice-through (axes only) to two-handed swords and two-handed polearms. Applies to swing attacks that aren't blocked, parried, or shrugged off while momentum remains; thrusts are unaffected

## Quick Install (No Build)

If you do not want to build from source, grab the precompiled `GrindTweaks` folder from `GrindTweaks\bin\Release\GrindTweaks\` and copy it directly into `Mount & Blade II Bannerlord\Modules\`.

## Requirements

- **Visual Studio 2026** (with .NET Framework 4.7.2 development workload)
- **Mount & Blade II: Bannerlord**

## Setup & Build

`GrindTweaks.csproj` resolves Bannerlord DLLs via a relative path (`..\..\bin\Win64_Shipping_Client`). For references to resolve automatically, the repo must be cloned directly as `ModulesDev` inside your Bannerlord root folder:

```text
Mount & Blade II Bannerlord\
├── bin\Win64_Shipping_Client\           <-- Game DLLs
├── Modules\
│   └── GrindTweaks\                     <-- Deployed mod output
└── ModulesDev\                          <-- Clone repo here
    ├── Modules.sln                      <-- Open this
    └── GrindTweaks\
        ├── GrindTweaks.csproj
        └── bin\
            └── Release\
                └── GrindTweaks\         <-- Staged mod build
```

Additionally, after build a custom step in the project copies over the files to the Bannerlord Modules folder. After build one can directly run the game to test the changes made.

1. Clone this repo directly as `ModulesDev` inside your Bannerlord root directory (`Mount & Blade II Bannerlord\ModulesDev`).
2. Open `ModulesDev\Modules.sln` in **Visual Studio 2026** and build (`Ctrl + Shift + B`).
3. Building stages the mod structure (`SubModule.xml` + `bin\Win64_Shipping_Client\GrindTweaks.dll`) into `GrindTweaks\bin\<Configuration>\GrindTweaks\` and copies it automatically into `Mount & Blade II Bannerlord\Modules\GrindTweaks\`.

> **Note:** If `TaleWorlds.*` references fail to resolve, verify `GrindTweaks.csproj` is nested **exactly two folders deep** under `Mount & Blade II Bannerlord\` (`ModulesDev\GrindTweaks\GrindTweaks.csproj`). Also check if there are any changes to assemblies from game updates and reflect them.