@echo off
chcp 65001 >nul
cd /d "%~dp0"
set "ROOM_HOST=%~1"
if not defined ROOM_HOST set "ROOM_HOST=127.0.0.1"
where java.exe >nul 2>&1
if errorlevel 1 goto nojava
java -Dfile.encoding=UTF-8 -cp "server\src;server\lib\*" clojure.main -m hunter-room.server 4781 "%ROOM_HOST%"
goto finish
:nojava
echo Java 17 or newer is required. Install it and reopen this window.
:finish
pause
