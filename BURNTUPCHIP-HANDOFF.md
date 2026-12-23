# BurntUpChip conversion handoff
Authoritative live-module file inventory: BURNTUPCHIP-MODULE-FILES.txt (module relative path | repository relative path | bytes).
Assemble the module using the inventories from each of the three BurntUpChip branches; do not copy unrelated historical files from the repository roots.
- bl-separatist-crisis: src/AlphaRuntime is editable C# source; integration/UnifiedModule contains module XML, GUI, and compiled bins.
- bl-sc-items: SeparatistCrisis.Core contains assets, audio, video, shaders, runtime cache and precompiled asset packaging.
- bl-sc-scenes: scene files, atmosphere, navigation meshes and prefabs at their native module-relative paths.
Existing historical files outside the listed inventory are retained for team compatibility. Logs, local build intermediates and backups are excluded. The runtime cache is the exact local generated cache, not a guarantee of compatibility across game versions or GPUs. No game or editor was launched for this handoff.