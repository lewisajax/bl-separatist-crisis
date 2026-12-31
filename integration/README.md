# Unified conversion integration

The source solution is src/SeparatistCrisis.sln. Core gameplay features compile into SeparatistCrisis.dll; the two remaining asset-module projects are Items and Scenes. The UnifiedModule directory is a text configuration overlay, not a complete mod or an installer.

Items owns GUI source images. Scenes owns scene resources. Assemble the corresponding asset repositories with the existing module IDs and relative resource paths intact; do not move TPAC or RDC data between module folders. A small set of conflicting GUI variants remains in the code overlay until their intended versions are reviewed.

Use the normal solution and a separate staging game folder for development builds. The existing optional Build-Conversion.ps1 wrapper is for staged builds only. Never point full solution deployment at the working Steam installation. For a source-only compile check, run dotnet msbuild on each project using /t:Compile, /p:TargetFramework=net472 and /p:OverrideGameVersion=v1.5.8 with the correct GameFolder and UIExtender folder properties.

The consolidated source and XML declarations are a development candidate. Do not distribute the old compiled DLLs or deploy this overlay as a release. Validate new and existing saves, character creation, battles, sieges, bounty and execution behavior, Jedi Archives NPC pathing, and the merged assets before packaging.
