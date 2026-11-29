# Jack N Poy - Run on Android
# Usage:
#   .\run-android.ps1                          # build + deploy + launch on first attached device/emulator
#   .\run-android.ps1 -List                    # just list attached Android devices/emulators
#   .\run-android.ps1 -Device emulator-5554    # target a specific adb serial
#   .\run-android.ps1 -Configuration Release
#   .\run-android.ps1 -BuildOnly               # build APK only
#   .\run-android.ps1 -InstallOnly             # build + install, don't launch
#
# Works from any cwd. Dot-sources build-env.ps1 automatically so
# admin access is never required.

[CmdletBinding()]
param(
    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Debug",

    [string]$Device,

    [switch]$List,
    [switch]$BuildOnly,
    [switch]$InstallOnly
)

$ErrorActionPreference = "Stop"

$scriptRoot  = Split-Path -Parent $MyInvocation.MyCommand.Definition
$envScript   = Join-Path $scriptRoot "build-env.ps1"
$projectPath = Join-Path $scriptRoot "JackNPoy.csproj"
$targetFwk   = "net9.0-android"

if (-not (Test-Path $envScript))   { throw "build-env.ps1 not found at $envScript" }
if (-not (Test-Path $projectPath)) { throw "JackNPoy.csproj not found at $projectPath" }

Write-Host "Loading local build environment..." -ForegroundColor Cyan
. $envScript

$adb = Join-Path $env:ANDROID_HOME "platform-tools\adb.exe"
if (-not (Test-Path $adb)) {
    throw "adb not found at $adb. Make sure ANDROID_HOME is populated with platform-tools."
}

function Get-AttachedDevices {
    $lines = & $adb devices | Select-Object -Skip 1 | Where-Object { $_ -match "\S" }
    $devices = @()
    foreach ($line in $lines) {
        $parts = $line -split "\s+"
        if ($parts.Length -ge 2 -and $parts[1] -eq "device") {
            $devices += $parts[0]
        }
    }
    return ,$devices
}

if ($Device -and $Device -match ":\d+$") {
    Write-Host "Connecting to wireless device $Device..." -ForegroundColor Cyan
    & $adb connect $Device | Out-Null
} elseif ($env:ADB_WIFI_DEVICE) {
    & $adb connect $env:ADB_WIFI_DEVICE | Out-Null
}

# Disconnect any auto-discovered mDNS duplicate entries that cause ADB client stalls
$mdns = (& $adb devices) | Where-Object { $_ -match "_adb-tls-connect\._tcp" } | ForEach-Object { ($_ -split "\s+")[0] }
foreach ($m in $mdns) {
    & $adb disconnect $m | Out-Null
}

if ($List) {
    Write-Host "Attached Android devices:" -ForegroundColor Cyan
    & $adb devices
    return
}

$devices = Get-AttachedDevices
if (-not $BuildOnly) {
    if ($devices.Count -eq 0) {
        Write-Host "No Android devices detected." -ForegroundColor Yellow
        Write-Host "  * Plug in a phone with USB debugging enabled, or"
        Write-Host "  * Start an emulator (Android Studio -> Device Manager, or:"
        Write-Host "      & `"$env:ANDROID_HOME\emulator\emulator.exe`" -list-avds"
        Write-Host "      & `"$env:ANDROID_HOME\emulator\emulator.exe`" -avd <name>)"
        throw "Aborting: no adb devices in 'device' state."
    }

    if ($Device) {
        if ($devices -notcontains $Device) {
            throw "Requested device '$Device' is not attached. Attached: $($devices -join ', ')"
        }
        $target = $Device
    } elseif ($devices.Count -gt 1) {
        Write-Host "Multiple devices attached: $($devices -join ', ')" -ForegroundColor Yellow
        Write-Host "Pass -Device <serial> to pick one." -ForegroundColor Yellow
        throw "Aborting: ambiguous target."
    } else {
        $target = $devices[0]
    }

    Write-Host "Target device: $target" -ForegroundColor Green
}

$commonArgs = @(
    "build", $projectPath,
    "-f", $targetFwk,
    "-c", $Configuration,
    "-t:PackageForAndroid",
    "-v", "minimal"
)

Write-Host "Running: dotnet $($commonArgs -join ' ')" -ForegroundColor Cyan
& dotnet @commonArgs
if ($LASTEXITCODE -ne 0) { throw "dotnet failed with exit code $LASTEXITCODE" }

$apkPath = Get-ChildItem -Path (Join-Path $scriptRoot "bin\$Configuration\$targetFwk") -Recurse -Filter "*Signed.apk" |
           Sort-Object LastWriteTime -Descending | Select-Object -First 1 -ExpandProperty FullName

if (-not $apkPath) {
    throw "Build succeeded but no signed APK found under bin\$Configuration\$targetFwk"
}

if (-not $BuildOnly) {
    Write-Host "Installing APK to $target..." -ForegroundColor Cyan
    & $adb -s $target install -r $apkPath
    if ($LASTEXITCODE -ne 0) { throw "adb install failed with exit code $LASTEXITCODE" }

    if (-not $InstallOnly) {
        Write-Host "Launching Jack N Poy on $target..." -ForegroundColor Cyan
        & $adb -s $target shell monkey -p com.cisko.jacknpoy -c android.intent.category.LAUNCHER 1 | Out-Null
        Write-Host "Launched Jack N Poy on $target." -ForegroundColor Green
    } else {
        Write-Host "APK installed to $target. Not launched (-InstallOnly)." -ForegroundColor Green
    }
} else {
    Write-Host "APK built. Skipping install/launch (-BuildOnly)." -ForegroundColor Green
}
