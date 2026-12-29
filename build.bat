@echo off
setlocal
cd /d "%~dp0"
set "MOD=%~1"
if "%MOD%"=="" set "MOD=ToyBox"
if "%PPG_DIR%"=="" set "PPG_DIR=Your_PPG_location"

if not exist "%PPG_DIR%\ThearPPG\ThearPPG.dll" (echo ThearPPG.dll not found in "%PPG_DIR%". Set PPG_DIR. & goto fail)
dotnet build "%MOD%\%MOD%.csproj" -c Release "-p:GameDir=%PPG_DIR%" || goto fail

if not exist dist mkdir dist
powershell -NoProfile -Command "$ErrorActionPreference='Stop'; Compress-Archive -Force -Path '%MOD%\manifest.json','%MOD%\bin\Release\net472\%MOD%.dll' -DestinationPath 'dist\%MOD%.zip'; Move-Item -Force 'dist\%MOD%.zip' 'dist\%MOD%.tppg'" || goto fail
if not exist "%PPG_DIR%\Mods" mkdir "%PPG_DIR%\Mods"
copy /y "dist\%MOD%.tppg" "%PPG_DIR%\Mods\" >nul || goto fail
echo OK: %MOD%.tppg installed. Restart the game.
pause
exit /b 0

:fail
echo BUILD FAILED
pause
exit /b 1
