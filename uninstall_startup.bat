@echo off
setlocal
reg delete "HKCU\SOFTWARE\Microsoft\Windows\CurrentVersion\Run" /v "MarmaladeDesktopCat" /f >nul 2>&1
if %errorlevel%==0 (
    echo Removed Marmalade from Windows startup.
) else (
    echo Marmalade was not registered in Windows startup; nothing to remove.
)
pause
