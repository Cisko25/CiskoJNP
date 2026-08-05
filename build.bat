@echo off
setlocal
set DOTNET_ROOT=%USERPROFILE%\.dotnet-local
set PATH=%DOTNET_ROOT%;%USERPROFILE%\.android-sdk\platform-tools;%PATH%

if "%~1"=="android" (
    echo Building for Android (debug)...
    dotnet build -f net9.0-android36.0
    echo.
    echo APK location: bin\Debug\net9.0-android36.0\com.cisko.jacknpoy-Signed.apk
) else if "%~1"=="release" (
    echo Building RELEASE AAB for Google Play...
    if "%KEYSTORE_PASSWORD%"=="" (
        echo ERROR: Set KEYSTORE_PASSWORD environment variable first.
        echo   set KEYSTORE_PASSWORD=your_password
        exit /b 1
    )
    dotnet publish -f net9.0-android36.0 -c Release
    echo.
    echo AAB location: bin\Release\net9.0-android36.0\publish\com.cisko.jacknpoy-Signed.aab
    echo Upload this file to Google Play Console.
) else if "%~1"=="install" (
    echo Building and installing to connected Android device...
    dotnet build -f net9.0-android36.0 -t:Install
) else if "%~1"=="run-android" (
    echo Building and running on connected Android device...
    dotnet build -f net9.0-android36.0 -t:Run
) else if "%~1"=="windows" (
    dotnet build -f net9.0-windows10.0.19041.0
) else if "%~1"=="run" (
    dotnet run -f net9.0-windows10.0.19041.0
) else if "%~1"=="" (
    dotnet build -f net9.0-windows10.0.19041.0
) else (
    dotnet %*
)
endlocal
