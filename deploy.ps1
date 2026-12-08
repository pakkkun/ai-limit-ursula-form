param(
    [string]$GameDir = 'C:\Program Files (x86)\Steam\steamapps\common\AI Limit',
    [switch]$SkipBuild
)

$ErrorActionPreference = 'Stop'
$running = Get-Process -Name 'AI-LIMIT' -ErrorAction SilentlyContinue
if ($running) {
    $ids = ($running | ForEach-Object { $_.Id }) -join ', '
    throw "Close AI LIMIT before deploying. Running PID(s): $ids. No process was stopped."
}

if (-not $SkipBuild) {
    & (Join-Path $PSScriptRoot 'build.ps1') -GameDir $GameDir
}

$source = Join-Path $PSScriptRoot 'artifacts\UrsulaForm.dll'
if (-not (Test-Path $source)) {
    throw "Build output not found: $source"
}

$mods = Join-Path $GameDir 'Mods'
New-Item -ItemType Directory -Path $mods -Force | Out-Null
Copy-Item $source (Join-Path $mods 'UrsulaForm.dll') -Force
Write-Host "Deployed UrsulaForm.dll to $mods"
