param(
    [Parameter(Mandatory=$true)][string]$GameFolder,
    [Parameter(Mandatory=$true)][string]$HarmonyDll,
    [Parameter(Mandatory=$true)][string]$UIExtenderFolder,
    [Parameter(Mandatory=$true)][string]$StageFolder
)
$ErrorActionPreference = 'Stop'
$GameFolder = (Resolve-Path -LiteralPath $GameFolder).Path
$HarmonyDll = (Resolve-Path -LiteralPath $HarmonyDll).Path
$UIExtenderFolder = (Resolve-Path -LiteralPath $UIExtenderFolder).Path
$StageFolder = [IO.Path]::GetFullPath($StageFolder)
if (Test-Path -LiteralPath $StageFolder) { throw 'StageFolder must be a new directory.' }
if ($StageFolder.StartsWith($GameFolder.TrimEnd('\')+'\',[StringComparison]::OrdinalIgnoreCase)) { throw 'Stage outside the live game folder.' }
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
$solution = Join-Path (Split-Path $PSScriptRoot -Parent) 'src\SeparatistCrisis.sln'
dotnet build $solution -c Release "-p:GameFolder=$StageFolder" "-p:HarmonyDll=$HarmonyDll" "-p:UIExtenderFolder=$UIExtenderFolder" --nologo
if ($LASTEXITCODE -ne 0) { throw "Build failed: $LASTEXITCODE" }
Write-Host "Build complete. Separate module output: $StageFolder\Modules"