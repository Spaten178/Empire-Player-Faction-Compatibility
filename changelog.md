# Changelog

All notable changes to Empire Player Faction Compatibility will be documented here.

## [1.0.0] - 2026-08-03

### Added

- Automatic detection of loaded player faction definitions.
- Automatic registration of custom player factions in the Royalty Empire diplomacy whitelist.
- Support for existing saves.
- Support for custom starts and modded player factions.
- Compatibility with RimWorld 1.6.
- Startup logging that reports detected and registered player factions.
- Automatic GitHub Actions compilation and drag-and-drop ZIP packaging.

### Fixed

- Custom player factions becoming permanently locked at:
  `Permanent hostile: -100 max`
- Gifts and Dev Mode relation changes failing to repair Empire relations because the custom player faction was missing from the Empire whitelist.

### Tested With

- RimWorld 1.6
- Royalty
- Vanilla Factions Expanded - Empire
- GrimWorld
- The custom player faction `GW_HOI_FaultyRecon`
- Existing heavily modded saves