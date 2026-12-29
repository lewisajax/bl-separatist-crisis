# BurntUpChip | Steam development handoff

Use the BurntUpChip branch in all three repositories. Each BURNTUPCHIP-MODULE-FILES.txt lists module path, checkout path and byte count separated by a vertical bar. Assemble a clean editor workspace using only these entries. Historical material outside the inventory is retained for reference. Run git lfs pull before copying files.

## Code and playable build

In bl-separatist-crisis, integration/UnifiedModule holds the live Steam binaries, configuration, GUI and module XML. SteamBuild contains the standalone player archive and instructions. Use the complete ZIP for play. It includes packaged assets and does not require the editor cache.

src/SteamDevelopment/Source/Recovered contains C# reconstructed from 47 live assemblies. All compiled in dependency order using Tools/Check-Code.ps1 under src/SteamDevelopment. Supply -Game with the Steam game root, -Framework with the .NET Framework 4.7.2 reference directory including Facades, and -Harmony and -UIExtender with the corresponding DLL paths. Use .NET SDK 10 and the installed Steam module's System.Numerics.Vectors.dll. The check writes to obj/check. Recompiled DLLs are not asserted to be identical to the live ones. BuildFolders contains ten projects with matching existing build outputs. Reference and Upstream contain earlier source material. For project browsing set SCReferences to your local assembly folder.

## Items and assets

In bl-sc-items, SeparatistCrisis.Core contains editor assets, cache, shaders, sound and video. Check the cache with Development/Tools/Check-Cache.ps1 -Cache ./SeparatistCrisis.Core/RuntimeDataCache. Development/Docs inventories all 9,148 live asset IDs, including the combined LAAT with inline geometry. There are 2,067 editor metadata differences also seen against the prior published baseline. Of 1,678 referenced FBX names, 505 were not found, three are candidates and two have unresolved variants held separately. Raw art is incomplete. The verified cache and editor data cover all 18,836 live data segments.

## Scenes

In bl-sc-scenes use the native scene, atmosphere, prefab and navigation paths. Development/Scenes.csv lists 71 scenes. Six have runtime terrain without verified editor terrain. A ModKit rebuild and in-game testing are still pending.
