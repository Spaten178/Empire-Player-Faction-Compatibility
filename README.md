# Empire Player Faction Compatibility

Automatically restores normal Royalty Empire diplomacy for custom RimWorld player factions.

![RimWorld](https://img.shields.io/badge/RimWorld-1.6-informational)
![Release](https://img.shields.io/github/v/release/Spaten178/Empire-Player-Faction-Compatibility)
![Build](https://github.com/Spaten178/Empire-Player-Faction-Compatibility/actions/workflows/build.yml/badge.svg)
![License](https://img.shields.io/github/license/Spaten178/Empire-Player-Faction-Compatibility)

## The Problem

RimWorld's Royalty Empire uses a whitelist to determine which factions may have normal diplomatic relations with it.

Some modded starts create a custom player `FactionDef` that is not included in that whitelist.

If the Empire becomes hostile, the player can become permanently trapped at:

> Permanent hostile: -100 max

Gifts, quests, save edits, and Dev Mode relation changes cannot overcome that restriction.

## The Solution

Empire Player Faction Compatibility automatically:

- Detects every loaded player faction.
- Adds missing player factions to the Empire diplomacy whitelist.
- Preserves the Empire's normal behavior toward NPC factions.
- Works with existing saves.
- Supports future custom player-faction starts automatically.
- Avoids modifying Royalty game files or save files.

## Installation

1. Download the latest release ZIP.
2. Extract `Empire_Player_Faction_Compatibility`.
3. Place the folder inside:
4. Enable Empire Player Faction Compatibility.
5. Place it after Royalty and mods that add custom player factions.
6. Restart RimWorld.

The installed structure should be:

Empire_Player_Faction_Compatibility/
├── About/
│   └── About.xml
├── Assemblies/
│   └── EmpirePlayerFactionCompatibility.dll
└── README.md

## Existing Saves

The mod is safe to add to an existing save.

It removes the permanent diplomatic restriction, but it does not automatically replace the stored goodwill value.

For example, an Empire already at -100 will remain at -100, but relations can then be repaired normally through:

Gifts
Quests
Dev Mode
Other goodwill mechanics
Compatibility

Designed for:

RimWorld 1.6
Royalty
Vanilla Factions Expanded - Empire
GrimWorld
Custom scenarios
Custom player factions
Existing saves

The mod does not require Vanilla Factions Expanded - Empire. It fixes the underlying Royalty Empire faction definition.

## Limitations

This mod fixes permanent Empire hostility caused specifically by a missing custom player-faction whitelist entry.

It does not repair unrelated diplomacy problems caused by other mods, broken saves, quests, or faction events.

```text
README.md
CHANGELOG.md