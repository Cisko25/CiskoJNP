# JackNPoy - Build and sign Android App Bundle (.aab) for Google Play Store
# Usage:
#   .\publish-playstore.ps1
#   .\publish-playstore.ps1 -StorePassword "your_keystore_password"

[CmdletBinding()]
param(
    [string]$KeystorePath = "jacknpoy-release.keystore",
    [string]$Alias = "jacknpoy",
    [string]$KeyPassword,
    [string]$StorePassword
)

$ErrorActionPreference = "Stop"

$scriptRoot   = Split-Path -Parent $MyInvocation.MyCommand.Definition
$envScript    = Join-Path $scriptRoot "build-env.ps1"
$projectPath  = Join-Path $scriptRoot "JackNPoy.csproj"
$targetFwk    = "net9.0-android"

if (-not (Test-Path $envScript))   { throw "build-env.ps1 not found at $envScript" }
if (-not (Test-Path $projectPath)) { throw "JackNPoy.csproj not found at $projectPath" }

Write-Host "Loading local build environment..." -ForegroundColor Cyan
. $envScript

$resolvedKeystore = if ([System.IO.Path]::IsPathRooted($KeystorePath)) { $KeystorePath } else { Join-Path $scriptRoot $KeystorePath }

if (-not (Test-Path $resolvedKeystore)) {
    throw "Keystore not found at $resolvedKeystore"
}

if (-not $StorePassword) {
    if ($env:KEYSTORE_PASSWORD) {
        $StorePassword = $env:KEYSTORE_PASSWORD
    } else {
        $secureStore = Read-Host "Enter keystore password" -AsSecureString
        $BSTR = [System.Runtime.InteropServices.Marshal]::SecureStringToBSTR($secureStore)
        $StorePassword = [System.Runtime.InteropServices.Marshal]::PtrToStringAuto($BSTR)
    }
}

if (-not $KeyPassword) {
    $KeyPassword = $StorePassword
}

$outputDir = Join-Path $scriptRoot "publish\playstore"
if (Test-Path $outputDir) {
    Remove-Item $outputDir -Recurse -Force -ErrorAction SilentlyContinue
}

Write-Host ""
Write-Host "Building signed Android App Bundle (.aab) for Google Play..." -ForegroundColor Cyan
Write-Host "  Target Framework : $targetFwk" -ForegroundColor DarkGray
Write-Host "  Configuration    : Release" -ForegroundColor DarkGray
Write-Host "  Keystore         : $resolvedKeystore" -ForegroundColor DarkGray
Write-Host "  Alias            : $Alias" -ForegroundColor DarkGray
Write-Host "  Target SDK       : API 36 (Android 16)" -ForegroundColor DarkGray
Write-Host ""

$publishArgs = @(
    "publish", $projectPath,
    "-f", $targetFwk,
    "-c", "Release",
    "-p:AndroidPackageFormat=aab",
    "-p:AndroidKeyStore=true",
    "-p:AndroidSigningKeyStore=$resolvedKeystore",
    "-p:AndroidSigningKeyAlias=$Alias",
    "-p:AndroidSigningKeyPass=$KeyPassword",
    "-p:AndroidSigningStorePass=$StorePassword",
    "-o", $outputDir,
    "-v", "minimal"
)

& dotnet @publishArgs
if ($LASTEXITCODE -ne 0) {
    throw "dotnet publish failed with exit code $LASTEXITCODE"
}

$aab = Get-ChildItem -Path (Join-Path $scriptRoot "bin\Release\$targetFwk") -Filter "*.aab" |
       Sort-Object LastWriteTime -Descending | Select-Object -First 1

if (-not $aab) {
    $aab = Get-ChildItem -Path $outputDir -Recurse -Filter "*.aab" | Select-Object -First 1
}

if ($aab) {
    $finalAabPath = Join-Path $outputDir "com.cisko.jacknpoy-Signed.aab"
    New-Item -ItemType Directory -Force -Path $outputDir | Out-Null
    Copy-Item $aab.FullName $finalAabPath -Force

    # Ensure bundle is signed with the release certificate
    & "$env:JAVA_HOME\bin\jarsigner.exe" -sigalg SHA384withRSA -digestalg SHA-256 `
        -keystore $resolvedKeystore -storepass $StorePassword -keypass $KeyPassword `
        $finalAabPath $Alias 2>&1 | Out-Null

    $finalFile = Get-Item $finalAabPath
    $sizeMb = [Math]::Round($finalFile.Length / 1MB, 2)
    Write-Host ""
    Write-Host "SUCCESS! Google Play Store package ready:" -ForegroundColor Green
    Write-Host "  Bundle: $($finalFile.FullName)" -ForegroundColor Green
    Write-Host "  Size  : $sizeMb MB" -ForegroundColor Green
    Write-Host ""
    Write-Host "Upload this .aab file to Google Play Console -> Production / Testing." -ForegroundColor Yellow
} else {
    Write-Host "Publish succeeded. Check bin\Release\$targetFwk for the .aab bundle." -ForegroundColor Yellow
}
