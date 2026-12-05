@echo off
chcp 65001 >nul
cd /d "%~dp0"
set "ROOM_SWIPL=swipl.exe"
where swipl.exe >nul 2>&1
if not errorlevel 1 goto launch
if exist "%ProgramFiles%\swipl\bin\swipl.exe" (
  set "ROOM_SWIPL=%ProgramFiles%\swipl\bin\swipl.exe"
  goto launch
)
echo SWI-Prolog is required. Install it or add its bin directory to PATH.
goto finish
:launch
"%ROOM_SWIPL%" -q "bot\bot.pl"
:finish
pause
