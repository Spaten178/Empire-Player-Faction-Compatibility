# Empire Player Faction Compatibility

A RimWorld 1.6 compatibility mod that automatically adds every loaded player
`FactionDef` to the Royalty Empire's `permanentEnemyToEveryoneExcept` whitelist.

## What it fixes

Custom player factions can become permanently trapped at:

> Permanent hostile: -100 max

This mod detects player factions automatically and allows normal Empire
goodwill, peace, neutrality, alliances, quests, honor, and titles.

NPC faction diplomacy remains unchanged.

## Installation

1. Open the latest successful GitHub Actions build.
2. Download the `Empire-Player-Faction-Compatibility` artifact.
3. Extract `Empire_Player_Faction_Compatibility.zip`.
4. Move the mod folder into `RimWorld/Mods`.
5. Enable it after Royalty and Vanilla Factions Expanded - Empire.
6. Restart RimWorld.

## Building

The repository uses
[`Krafs.Rimworld.Ref`](https://www.nuget.org/packages/Krafs.Rimworld.Ref)
reference assemblies. No copyrighted RimWorld game DLLs are stored here.

GitHub Actions automatically builds a drag-and-drop mod ZIP after each push.

## Testing

After loading RimWorld, `Player.log` should contain a message like:

```text
[Empire Player Faction Compatibility] Added player faction 'GW_HOI_FaultyRecon' to the Empire diplomacy whitelist.
```

## License

MIT
