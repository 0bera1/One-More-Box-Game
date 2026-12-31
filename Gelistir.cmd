@echo off
setlocal
cd /d "%~dp0"
set "engine=%LOCALAPPDATA%\OneMoreBox\Godot_v4.8-stable_mono_win64\Godot_v4.8-stable_mono_win64.exe"
if not exist "%engine%" goto setup
where dotnet >nul 2>&1 || goto setup
dotnet build OneMoreBox.csproj
if errorlevel 1 goto fail
start "" "%engine%" --path .
exit /b 0
:setup
echo Once bu klasorde PowerShell ile .\Kur.ps1 calistirin.
:fail
pause
exit /b 1
