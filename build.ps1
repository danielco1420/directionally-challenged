param([string]$Game = 'C:\Program Files (x86)\Steam\steamapps\common\Rain World')
$ErrorActionPreference = 'Stop'
$managed = "$Game\RainWorld_Data\Managed"
$mod = "$Game\RainWorld_Data\StreamingAssets\mods\directionallychallenged"
New-Item -ItemType Directory -Force "$PSScriptRoot\plugins" | Out-Null

$refs = @(
    "$managed\mscorlib.dll", "$managed\netstandard.dll", "$managed\System.dll", "$managed\System.Core.dll",
    "$managed\UnityEngine.dll", "$managed\UnityEngine.CoreModule.dll", "$managed\UnityEngine.InputLegacyModule.dll", "$managed\UnityEngine.IMGUIModule.dll",
    "$Game\BepInEx\core\BepInEx.dll", "$managed\Rewired_Core.dll", "$managed\Rewired.Runtime.dll", "$Game\BepInEx\plugins\HOOKS-Assembly-CSharp.dll",
    "$Game\BepInEx\utils\PUBLIC-Assembly-CSharp.dll"
) | ForEach-Object { "/r:$_" }

& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /noconfig /nostdlib /target:library `
    "/out:$PSScriptRoot\plugins\ArrowSignals.dll" $refs "$PSScriptRoot\ArrowSignals.cs" "$PSScriptRoot\Logic.cs"
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }

New-Item -ItemType Directory -Force "$mod\plugins" | Out-Null
Copy-Item "$PSScriptRoot\modinfo.json" $mod -Force
if (Test-Path "$PSScriptRoot\thumbnail.png") { Copy-Item "$PSScriptRoot\thumbnail.png" $mod -Force }
Copy-Item "$PSScriptRoot\plugins\ArrowSignals.dll" "$mod\plugins" -Force
"Installed to $mod"
