# Unified conversion integration

The code solution is at `src/SeparatistCrisis.sln`. The Core, Items, Scenes and combat-runtime projects are editable C# projects. The `integration/UnifiedModule` directory contains the merged module descriptor, item, animation, equipment, campaign and GUI text configuration. It is an overlay for the installed unified conversion, not a standalone asset distribution. Models, textures, sounds, compiled scene assets and runtime caches are intentionally not duplicated here; retain the corresponding item and scene repository assets.

## Build safely

The team's existing build targets automatically copy output into the GameFolder's Modules directory, and can replace the existing binary directory. Do not point a full solution build at a live unified conversion. Use the staging build script:

```powershell
.\build\Build-Conversion.ps1 -GameFolder 'path to Bannerlord' -HarmonyDll 'path to 0Harmony.dll' -UIExtenderFolder 'path to UIExtenderEx module' -StageFolder 'path to a new staging directory'
```

The script uses junctions only for the game's dependencies, creates separate output module folders, and never installs them over the live conversion.

## Integration notes

- The custom blaster definitions supersede old weapon equipment references; old item IDs remain compatibility records.
- Character creation uses Worn Galactic Blaster. Rifle usage sets disallow mounted firing.
- SWScopedReticle keeps the targeting reticle visible for registered blasters regardless of ammunition or reload state, while honoring the reticle setting.
- The existing CloneTiming DLL remains a separate legacy dependency; its corresponding source project has not been located or rebuilt in this snapshot.
- Compile success is not an in-game regression test. Validate the reticle, mounted weapon restrictions, character creation, field battles and attacker/defender sieges before release.