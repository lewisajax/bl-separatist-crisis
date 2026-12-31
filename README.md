# Separatist Crisis
An unofficial Star Wars mod for [Bannerlord](https://www.taleworlds.com/en/games/bannerlord)

Discord - [https://discord.gg/SUS2ths](https://discord.gg/SUS2ths)\
Moddb - [https://www.moddb.com/mods/separatist-crisis](https://www.moddb.com/mods/separatist-crisis)\
Nexus - [https://www.nexusmods.com/mountandblade2bannerlord/mods/3488](https://www.nexusmods.com/mountandblade2bannerlord/mods/3488)

# How to contribute
When other people start contributing to this repo, we'll switch over to feature branching for assigned issues. Which will then be used with pull requests.

## Development status

**Bannerlord 1.5.8 (Steam PC), BurntUpChip development branch.** The solution at src/SeparatistCrisis.sln contains Core, Items and Scenes. New gameplay features live under src/Core/<Feature> in the SeparatistCrisis namespace. See AGENTS.md for repository conventions.

The Jedi Archives scene and quest are still in progress. The navmesh and NPC pathing need further changes and validation in the editor. Do not treat the Archives as release-ready.

This is a source-development branch, not a playable package. Core compilation against 1.5.8 passed; gameplay, existing saves, scene navigation and release packaging still require testing. Assets belong to bl-sc-items and bl-sc-scenes; preserve module resource paths and matching source/RDC files.

## Repository layout

- **Code:** `src/SeparatistCrisis.sln` and `src/Core/<Feature>`; gameplay XML, animation definitions and GUI layouts live in `src/Core/_Module`.
- **Items (`bl-sc-items`):** item assets, their source files and RDCs, item/audio/skin XML and GUI artwork in the module root. Its root `SubModule.xml` registers its own XML.
- **Scenes (`bl-sc-scenes`):** scene assets, their sources/RDCs, scenes, scene editor data and map XML in the module root. Its root `SubModule.xml` registers its own XML.

The old `integration/UnifiedModule` and nested Items `SeparatistCrisis.Core` were deployment snapshots, not source directories. Do not recreate them. Build normal C# changes through the solution. For a unified Steam development package, use the existing optional `build/Build-Conversion.ps1` with fully checked-out Items and Scenes repositories (`-ItemsRepo`, `-ScenesRepo`) and a new `-StageFolder` outside the live game. The build assembles the canonical sources into `Modules/SeparatistCrisis.Core`, retaining `SeparatistCrisis` as the module ID and the existing resource paths. The order file preserves the current XML/submodule registration order; update it when adding or removing registrations. With no asset checkout arguments, the wrapper builds code only, not a playable conversion.

Editor import names and asset metadata are not automatically rewritten. Keep each TPAC, matching source and RDC together, and validate material references and scene navmeshes in the editor before publishing.
See [Changelog](changelog.txt) for historical changes.

## Acknowledgement

Please see [Credits](CREDITS.md) for the full list of contributors and/or other factors.

[Diplomacy](https://github.com/DiplomacyTeam/Bannerlord.Diplomacy) was used as the base for this mod but we've stripped all the features out and only kept the config, utils and helpers. We'll probably try and re-add the features from Diplomacy later on down the line.

## License

License: [MIT License](LICENSE)
