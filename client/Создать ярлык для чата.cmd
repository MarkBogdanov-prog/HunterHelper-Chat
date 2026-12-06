@echo off
setlocal
set "HUNTERHELPER_TARGET=%~dp0Windows\HunterHelper.exe"
powershell.exe -NoProfile -Command "$ErrorActionPreference='Stop'; $target=$env:HUNTERHELPER_TARGET; if (-not (Test-Path -LiteralPath $target -PathType Leaf)) { throw 'Extract the whole archive before creating the shortcut.' }; $desktop=[Environment]::GetFolderPath('DesktopDirectory'); if (-not $desktop) { throw 'Windows Desktop folder was not found.' }; $shortcut=(New-Object -ComObject WScript.Shell).CreateShortcut((Join-Path $desktop 'HunterHelper Chat.lnk')); $shortcut.TargetPath=$target; $shortcut.WorkingDirectory=[IO.Path]::GetDirectoryName($target); $shortcut.IconLocation=$target+',0'; $shortcut.Description='HunterHelper Chat'; $shortcut.Save(); Write-Host 'HunterHelper shortcut created on the Desktop.'"
if errorlevel 1 (
  pause
  exit /b 1
)
pause
