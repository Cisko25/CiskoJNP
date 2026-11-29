# Jack N Poy - Run on Windows
$ErrorActionPreference = "Stop"

$scriptRoot  = Split-Path -Parent $MyInvocation.MyCommand.Definition
$envScript   = Join-Path $scriptRoot "build-env.ps1"
$projectPath = Join-Path $scriptRoot "JackNPoy.csproj"

if (-not (Test-Path $envScript)) { throw "build-env.ps1 not found at $envScript" }

Write-Host "Loading local build environment..." -ForegroundColor Cyan
. $envScript

dotnet build $projectPath -f net9.0-windows10.0.19041.0 -c Debug
if ($LASTEXITCODE -ne 0) { throw "Build failed with exit code $LASTEXITCODE" }

dotnet run --project $projectPath -f net9.0-windows10.0.19041.0 -c Debug
