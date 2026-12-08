param(
    [string]$GameDir = 'C:\Program Files (x86)\Steam\steamapps\common\AI Limit',
    [string]$Configuration = 'Release'
)

$ErrorActionPreference = 'Stop'
$localDotnet = Join-Path $env:LOCALAPPDATA 'Temp\opencode\ailimit-build\dotnet\dotnet.exe'
$dotnet = if (Test-Path $localDotnet) { $localDotnet } else { (Get-Command dotnet -ErrorAction Stop).Source }

& $dotnet build (Join-Path $PSScriptRoot 'UrsulaForm.csproj') `
    --configuration $Configuration `
    --nologo `
    -p:GameDir="$GameDir"

if ($LASTEXITCODE -ne 0) {
    throw "Build failed with exit code $LASTEXITCODE"
}
