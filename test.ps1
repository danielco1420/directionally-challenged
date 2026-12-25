# Runs the tests. Needs only Windows; the game does not have to be installed.
$ErrorActionPreference = 'Stop'
$failed = $false

# 1. Code tests
$exe = Join-Path ([IO.Path]::GetTempPath()) "arrowsignals-tests-$PID.exe"
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo "/out:$exe" `
    "$PSScriptRoot\Logic.cs" "$PSScriptRoot\tests\Tests.cs"
if ($LASTEXITCODE -ne 0) { Write-Host 'Tests did not compile'; exit 1 }
& $exe
if ($LASTEXITCODE -ne 0) { $failed = $true }
Remove-Item $exe

# 2. Mod file tests (the same rules the Workshop uploader checks, plus our own)
function Check($name, $ok) {
    if (-not $ok) { Write-Host "FAIL: $name"; $script:failed = $true }
}
$info = Get-Content "$PSScriptRoot\modinfo.json" -Raw | ConvertFrom-Json
$code = Get-Content "$PSScriptRoot\ArrowSignals.cs" -Raw
foreach ($field in 'id', 'name', 'version', 'target_game_version', 'authors', 'description') {
    Check "modinfo.json has '$field'" $info.$field
}
Check 'the ID matches the code' ($code -cmatch ('string Id = "' + [regex]::Escape($info.id) + '"'))
Check 'the version matches the code' ($code -match ('"' + [regex]::Escape($info.version) + '\.0"\)\]'))
Check "the game version starts with 'v'" ($info.target_game_version -cmatch '^v')

$thumbnail = "$PSScriptRoot\thumbnail.png"
Check 'the thumbnail is under 1,000,000 bytes' ((Get-Item $thumbnail).Length -lt 1000000)
Add-Type -AssemblyName System.Drawing
$image = [System.Drawing.Image]::FromFile($thumbnail)
$ratio = $image.Height / $image.Width
$image.Dispose()
Check 'the thumbnail is 16:9' ($ratio -ge 0.5616 -and $ratio -le 0.5634)

if ($failed) { Write-Host 'TESTS FAILED'; exit 1 }
Write-Host 'All tests passed'
