@echo off
setlocal
cd /d "%~dp0"
call build.cmd
if errorlevel 1 (
  echo Build failed. See README.md
  pause
  exit /b 1
)
start "" "%~dp0ClaudeTelemetryInspector.exe" %1
