# JackNPoy - Build environment (standard system-wide install)
# Dot-source this before building:  . .\build-env.ps1
# Uses: system .NET SDK (C:\Program Files\dotnet), Microsoft OpenJDK 21,
#       Android SDK at %LOCALAPPDATA%\Android\Sdk (Android Studio default).

$ErrorActionPreference = "Stop"

if (-not $env:ANDROID_HOME -or -not (Test-Path $env:ANDROID_HOME)) {
    $env:ANDROID_HOME = Join-Path $env:LOCALAPPDATA "Android\Sdk"
}
$env:ANDROID_SDK_ROOT = $env:ANDROID_HOME

if (-not $env:JAVA_HOME -or -not (Test-Path $env:JAVA_HOME)) {
    $jdk = Get-ChildItem "C:\Program Files\Microsoft" -Directory -Filter "jdk-21*" -EA SilentlyContinue |
           Sort-Object Name -Descending | Select-Object -First 1
    if ($jdk) { $env:JAVA_HOME = $jdk.FullName }
}

$env:DOTNET_CLI_TELEMETRY_OPTOUT      = "1"
$env:DOTNET_NOLOGO                    = "1"
$env:DOTNET_SKIP_FIRST_TIME_EXPERIENCE = "1"

$prepend = @(
    (Join-Path $env:JAVA_HOME "bin")
    (Join-Path $env:ANDROID_HOME "platform-tools")
    (Join-Path $env:ANDROID_HOME "emulator")
    (Join-Path $env:ANDROID_HOME "cmdline-tools\latest\bin")
) -join ";"
$env:PATH = "$prepend;$env:PATH"

Write-Host "JackNPoy build env ready:" -ForegroundColor Cyan
Write-Host ("  JAVA_HOME     = " + $env:JAVA_HOME)
Write-Host ("  ANDROID_HOME  = " + $env:ANDROID_HOME)
Write-Host ("  dotnet        = " + (Get-Command dotnet).Source)
