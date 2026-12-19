@echo off
setlocal
reg delete "HKCU\SOFTWARE\Microsoft\Windows\CurrentVersion\Run" /v "MinkyDesktopCat" /f >nul 2>&1
set "RES=%errorlevel%"
reg delete "HKCU\SOFTWARE\Microsoft\Windows\CurrentVersion\Run" /v "MarmaladeDesktopCat" /f >nul 2>&1
if %errorlevel%==0 set "RES=0"
if %RES%==0 (
    echo Removed Minky from Windows startup.
) else (
    echo Minky was not registered in Windows startup; nothing to remove.
)
pause
