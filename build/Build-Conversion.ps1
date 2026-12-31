param(
    [Parameter(Mandatory=$true)][string]$GameFolder,
    [Parameter(Mandatory=$true)][string]$HarmonyDll,
    [Parameter(Mandatory=$true)][string]$UIExtenderFolder,
    [Parameter(Mandatory=$true)][string]$StageFolder,
    [string]$ItemsRepo,
    [string]$ScenesRepo
)
$ErrorActionPreference = 'Stop'
$GameFolder = (Resolve-Path -LiteralPath $GameFolder).Path
$HarmonyDll = (Resolve-Path -LiteralPath $HarmonyDll).Path
$UIExtenderFolder = (Resolve-Path -LiteralPath $UIExtenderFolder).Path
$StageFolder = [IO.Path]::GetFullPath($StageFolder)
if (Test-Path -LiteralPath $StageFolder) { throw 'StageFolder must be a new directory.' }
if ($StageFolder.StartsWith($GameFolder.TrimEnd('\')+'\',[StringComparison]::OrdinalIgnoreCase)) { throw 'Stage outside the live game folder.' }
if ([bool]$ItemsRepo -ne [bool]$ScenesRepo) { throw 'Supply both asset repositories or neither.' }
$repo = Split-Path $PSScriptRoot -Parent
$meta = Get-Content (Join-Path $PSScriptRoot 'UnifiedModuleOrder.json') -Raw | ConvertFrom-Json
# Ordinary solution builds do not need asset checkouts. Packaging does.
$files = @{}
if ($ItemsRepo) {
    $ItemsRepo = (Resolve-Path -LiteralPath $ItemsRepo).Path
    $ScenesRepo = (Resolve-Path -LiteralPath $ScenesRepo).Path
    $roots = @{items=$ItemsRepo; scenes=$ScenesRepo}
    # These pre-existing standalone blaster/Droideka test fixtures are not part of the conversion.
    $testData = @('ModuleData/Abilities/swsc_abilitytemplates.xml','ModuleData/Abilities/swsc_triggeredeffects.xml',
        'ModuleData/Animations/droideka_monster_usage_sets.xml','ModuleData/Animations/droideka_skins.xml',
        'ModuleData/Droideka/droideka_items.xml','ModuleData/Droideka/droideka_monsters.xml',
        'ModuleData/NPCCharacters/droideka_test_npc.xml','ModuleData/action_sets.xml','ModuleData/action_types.xml',
        'ModuleData/full_movement_sets.xml','ModuleData/item_usage_sets.xml','ModuleData/movement_sets.xml',
        'ModuleData/swsc_blaster_qa_armor.xml','ModuleData/swsc_blaster_qa_troops.xml')
    foreach ($owner in 'items','scenes') {
        $root = $roots[$owner]
        $tracked = @(git -C $root -c core.quotepath=false ls-files -- Assets AssetSources RuntimeDataCache AssetPackages ModuleData GUI ModuleSounds Sounds Music Videos Shaders Prefabs SceneObj SceneEditData Atmospheres NavMeshPrefabs)
        if ($LASTEXITCODE -ne 0) { throw "Not a Git checkout: $root" }
        foreach ($relative in $tracked) {
            if ($relative -ieq 'ModuleData/project.mbproj' -or ($owner -eq 'items' -and $relative -in $testData)) { continue }
            if ($files.ContainsKey($relative)) { throw "Conflicting canonical asset path: $relative" }
            $source = Join-Path $root $relative
            if (!(Test-Path -LiteralPath $source -PathType Leaf)) { throw "Checkout is incomplete: $source" }
            $fi = Get-Item -LiteralPath $source
            if ($fi.Length -lt 200 -and $fi.Length -gt 0) {
                if ([IO.File]::ReadAllText($source).StartsWith('version https://git-lfs.github.com/spec/v1')) { throw "Git LFS object not hydrated: $source" }
            }
            $files[$relative] = $source
        }
    }
}
New-Item -ItemType Directory -Path (Join-Path $StageFolder 'Modules') -Force | Out-Null
New-Item -ItemType Junction -Path (Join-Path $StageFolder 'bin') -Target (Join-Path $GameFolder 'bin') | Out-Null
foreach ($name in 'Native','SandBox','SandBoxCore','CustomBattle','StoryMode','BirthAndDeath','Multiplayer') {
    $source = Join-Path $GameFolder ('Modules\'+$name)
    if (Test-Path $source) {
        New-Item -ItemType Junction -Path (Join-Path $StageFolder ('Modules\'+$name)) -Target $source | Out-Null
    }
}
$env:BANNERLORD_GAME_DIR = $StageFolder
$env:BANNERLORD_UIEXTENDER_DIR = $UIExtenderFolder
$solution = Join-Path $repo 'src\SeparatistCrisis.sln'
dotnet build $solution -c Release -f net472 "-p:GameFolder=$StageFolder" "-p:HarmonyDll=$HarmonyDll" "-p:UIExtenderFolder=$UIExtenderFolder" "-p:OverrideGameVersion=v1.5.8" --nologo
if ($LASTEXITCODE -ne 0) { throw "Build failed: $LASTEXITCODE" }
if (!$ItemsRepo) { Write-Host "Code build complete (not a playable conversion). Supply ItemsRepo and ScenesRepo to assemble the conversion."; return }
$modules = Join-Path $StageFolder 'Modules'
$target = Join-Path $modules 'SeparatistCrisis.Core'
$coreSource = Join-Path $repo 'src\Core\_Module'
if (!(Test-Path -LiteralPath "$target\bin\Win64_Shipping_Client\SeparatistCrisis.dll")) { throw 'Core build output missing.' }
foreach ($relative in $files.Keys) {
    $dest = Join-Path $target $relative
    if (Test-Path -LiteralPath $dest) { throw "Asset conflicts with Core source: $relative" }
    New-Item -ItemType Directory -Path (Split-Path $dest -Parent) -Force | Out-Null
    Copy-Item -LiteralPath $files[$relative] -Destination $dest
}
# Build the original unified module ID and registration order from canonical manifests.
$docs = @{}
foreach ($owner in 'code','items','scenes') {
    $kind = if ($owner -eq 'code') {'Core'} elseif ($owner -eq 'items') {'Items'} else {'Scenes'}
    [xml]$docs[$owner] = Get-Content (Join-Path $repo "src\$kind\_Module\SubModule.xml") -Raw
}
[xml]$unified = $docs.code.OuterXml
$unified.Module.Name.value = $meta.moduleName
$unified.Module.Id.value = $meta.moduleId
$unified.Module.Version.value = $meta.version
$deps = $unified.Module.SelectSingleNode('DependedModules'); $deps.RemoveAll()
foreach ($id in $meta.dependencies) {
    $dep = $unified.CreateElement('DependedModule'); $dep.SetAttribute('Id',$id); [void]$deps.AppendChild($dep)
}
$extra = $unified.Module.SelectSingleNode('DependedModuleMetadatas'); if ($extra) { [void]$unified.Module.RemoveChild($extra) }
$registrationDocs = @{code=$docs.code}
[xml]$registrationDocs.items = Get-Content "$ItemsRepo\SubModule.xml" -Raw
[xml]$registrationDocs.scenes = Get-Content "$ScenesRepo\SubModule.xml" -Raw
$xmls = $unified.Module.SelectSingleNode('Xmls'); $xmls.RemoveAll()
foreach ($entry in $meta.xmlOrder) {
    $node = @($registrationDocs[$entry.owner].Module.Xmls.XmlNode | Where-Object { $_.XmlName.id -eq $entry.id -and $_.XmlName.path -eq $entry.path })
    if ($node.Count -ne 1) { throw "Missing or ambiguous registration: $($entry.owner)/$($entry.id)/$($entry.path)" }
    [void]$xmls.AppendChild($unified.ImportNode($node[0],$true))
}
$subs = $unified.Module.SelectSingleNode('SubModules'); $subs.RemoveAll()
foreach ($class in $meta.submoduleOrder) {
    $node = @($docs.Values | ForEach-Object {$_.Module.SubModules.SubModule} | Where-Object {$_.SubModuleClassType.value -eq $class})
    if ($node.Count -ne 1) { throw "Missing or ambiguous submodule: $class" }
    $copy = $unified.ImportNode($node[0],$true)
    if ($copy.DLLName.value -eq '$modulename$.dll') { $copy.DLLName.value = switch ($class) { 'SeparatistCrisis.Items.SubModule' { 'SeparatistCrisis.Items.dll' } 'SeparatistCrisis.Scenes.SubModule' { 'SeparatistCrisis.Scenes.dll' } default { 'SeparatistCrisis.dll' } } }
    [void]$subs.AppendChild($copy)
}
foreach ($kind in 'Items','Scenes') {
    $name = "SeparatistCrisis.$kind"
    $source = Join-Path $modules $name
    $dll = Join-Path $source "bin\Win64_Shipping_Client\$name.dll"
    if (!(Test-Path -LiteralPath $dll)) { throw "Missing assembly $dll" }
    Copy-Item -LiteralPath $dll -Destination "$target\bin\Win64_Shipping_Client"
}
[xml]$project = Get-Content "$coreSource\ModuleData\project.mbproj" -Raw
foreach ($assetRoot in $ItemsRepo,$ScenesRepo) {
    [xml]$assetProject = Get-Content "$assetRoot\ModuleData\project.mbproj" -Raw
    foreach ($entry in $assetProject.base.file) { if ($entry) { [void]$project.base.AppendChild($project.ImportNode($entry,$true)) } }
}
$project.Save("$target\ModuleData\project.mbproj")
$unified.Save("$target\SubModule.xml")
# Separate intermediate code outputs must not appear as duplicate modules in the launcher.
foreach ($name in 'SeparatistCrisis.Items','SeparatistCrisis.Scenes') {
    Move-Item -LiteralPath (Join-Path $modules $name) -Destination (Join-Path $StageFolder $name)
}
Write-Host "Unified development conversion assembled: $target. Editor/runtime validation required."
