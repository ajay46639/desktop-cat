@echo off
setlocal
title Building Minky Desktop Cat...

set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
set "FW=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319"

if not exist "%CSC%" (
    set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
    set "FW=%WINDIR%\Microsoft.NET\Framework\v4.0.30319"
)

if not exist "%CSC%" (
    echo [ERROR] Built-in Windows C# compiler csc.exe was not found.
    echo Enable ".NET Framework 4.8" in Windows Features and try again.
    pause
    exit /b 1
)

set "SPEECH_DLL=%FW%\WPF\System.Speech.dll"
if not exist "%SPEECH_DLL%" (
    for /f "delims=" %%F in ('dir /b /s /o-n "%WINDIR%\Microsoft.NET\assembly\GAC_MSIL\System.Speech\System.Speech.dll" 2^>nul') do (
        if not exist "%SPEECH_DLL%" set "SPEECH_DLL=%%F"
    )
)
if not exist "%SPEECH_DLL%" (
    for /f "delims=" %%F in ('dir /b /s /o-n "%WINDIR%\assembly\GAC_MSIL\System.Speech\System.Speech.dll" 2^>nul') do (
        if not exist "%SPEECH_DLL%" set "SPEECH_DLL=%%F"
    )
)
if not exist "%SPEECH_DLL%" (
    echo [ERROR] Built-in Windows System.Speech.dll was not found.
    echo Ensure ".NET Framework 4.8" is installed and try again.
    pause
    exit /b 1
)

set "WEB_EXT_DLL=%FW%\System.Web.Extensions.dll"
if not exist "%WEB_EXT_DLL%" (
    echo [ERROR] Built-in Windows System.Web.Extensions.dll was not found.
    echo Ensure ".NET Framework 4.8" is installed and try again.
    pause
    exit /b 1
)

echo Stopping any running DesktopCat.exe...
taskkill /IM DesktopCat.exe /F >nul 2>&1

echo Compiling DesktopCat.cs using:
echo   %CSC%
echo   %SPEECH_DLL%
echo   %WEB_EXT_DLL%
echo.

"%CSC%" /noconfig /target:winexe /optimize+ /platform:anycpu /codepage:65001 ^
    /r:"%FW%\System.dll" ^
    /r:"%FW%\System.Core.dll" ^
    /r:"%FW%\System.Drawing.dll" ^
    /r:"%FW%\System.Windows.Forms.dll" ^
    /r:"%SPEECH_DLL%" ^
    /r:"%WEB_EXT_DLL%" ^
    /out:"%~dp0DesktopCat.exe" ^
    "%~dp0DesktopCat.cs"

if errorlevel 1 (
    echo.
    echo [ERROR] Compilation failed. See messages above.
    pause
    exit /b 1
)

echo.
echo [OK] Built DesktopCat.exe successfully!
echo Launching Minky...
start "" "%~dp0DesktopCat.exe"
timeout /t 2 >nul
