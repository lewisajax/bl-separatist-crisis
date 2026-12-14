# Combat runtime projects

Eight independent runtime projects for the BlasterTest combat module. These projects are included in `src/SeparatistCrisis.sln` and retain their existing assembly names. They use the local Bannerlord 1.5.7 managed assemblies rather than changing the existing Core, Items or Scenes projects.

Set the environment variable `BANNERLORD_GAME_DIR` to the Bannerlord installation directory before opening Visual Studio 2022 or running a build. Use the .NET SDK with the .NET Standard 2.1 reference pack installed. The default Harmony reference points to `Modules/Bannerlord.Harmony/bin/Win64_Shipping_Client/0Harmony.dll`; override the MSBuild property `HarmonyDll` if Harmony is installed elsewhere. Build the individual runtime projects in Release configuration. Outputs remain in their project bin folders; no game files are overwritten.

The runtime source snapshot corresponds to the item branch's existing combat release. The BARC test source is retained separately from its runtime compilation. Gameplay integration and testing with the main mod remain separate work.