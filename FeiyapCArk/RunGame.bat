@echo off
cd /d "%~dp0"
dotnet build FeiyapCArk.csproj --nologo
if errorlevel 1 pause & exit /b 1
"F:\FeiyapSts\Godot_v4.5.1-stable_mono_win64\Godot_v4.5.1-stable_mono_win64.exe" --path "%~dp0"
