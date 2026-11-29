# Quick signing utility for existing AAB bundle
param(
    [string]$StorePassword,
    [string]$KeystorePath = "jacknpoy-release.keystore",
    [string]$Alias = "jacknpoy"
)

$ErrorActionPreference = "Stop"

if (-not $StorePassword) {
    if ($env:KEYSTORE_PASSWORD) {
        $StorePassword = $env:KEYSTORE_PASSWORD
    } else {
        $secureStore = Read-Host "Enter keystore password" -AsSecureString
        $BSTR = [System.Runtime.InteropServices.Marshal]::SecureStringToBSTR($secureStore)
        $StorePassword = [System.Runtime.InteropServices.Marshal]::PtrToStringAuto($BSTR)
    }
}

$scriptRoot = Split-Path -Parent $MyInvocation.MyCommand.Definition
$envScript  = Join-Path $scriptRoot "build-env.ps1"
if (Test-Path $envScript) { . $envScript }

$jarsigner = if ($env:JAVA_HOME) { Join-Path $env:JAVA_HOME "bin\jarsigner.exe" } else { "C:\Program Files\Microsoft\jdk-21.0.13.102-hotspot\bin\jarsigner.exe" }
$sourceAab = Join-Path $scriptRoot "publish\playstore\com.cisko.jacknpoy.aab"
$targetAab = Join-Path $scriptRoot "publish\playstore\com.cisko.jacknpoy-Signed.aab"
$resolvedKeystore = if ([System.IO.Path]::IsPathRooted($KeystorePath)) { $KeystorePath } else { Join-Path $scriptRoot $KeystorePath }

if (-not (Test-Path $sourceAab)) {
    throw "Source bundle not found at $sourceAab"
}

Copy-Item $sourceAab $targetAab -Force

Write-Host "Signing $targetAab with alias '$Alias'..." -ForegroundColor Cyan
& $jarsigner -sigalg SHA384withRSA -digestalg SHA-256 -keystore $resolvedKeystore -storepass $StorePassword -keypass $StorePassword $targetAab $Alias

if ($LASTEXITCODE -eq 0) {
    $f = Get-Item $targetAab
    $mb = [Math]::Round($f.Length / 1MB, 2)
    Write-Host ""
    Write-Host "SUCCESS! Signed Google Play App Bundle ready:" -ForegroundColor Green
    Write-Host "  File: $($f.FullName)" -ForegroundColor Green
    Write-Host "  Size: $mb MB" -ForegroundColor Green
    Write-Host "Upload this file to Google Play Console!" -ForegroundColor Yellow
} else {
    Write-Error "Signing failed. Please verify your keystore password."
}
