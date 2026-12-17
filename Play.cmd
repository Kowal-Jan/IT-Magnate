@echo off
cd /d "%~dp0"
curl.exe -fsS http://127.0.0.1:8123/ -o nul 2>nul
if not errorlevel 1 (
start "" http://127.0.0.1:8123/
exit /b
)
node serve.cjs 8123 open
if errorlevel 1 pause
