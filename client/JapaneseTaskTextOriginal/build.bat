@echo off
set "SPT=C:\Games\SPT"
dotnet build "%~dp0JapaneseTaskTextOriginal.csproj" -c Release -p:SPTPath="%SPT%"
if errorlevel 1 goto end
if not exist "%SPT%\BepInEx\plugins\tsyo-JapaneseTaskTextOriginal" mkdir "%SPT%\BepInEx\plugins\tsyo-JapaneseTaskTextOriginal"
copy /y "%~dp0bin\Release\net10.0\JapaneseTaskTextOriginal.dll" "%SPT%\BepInEx\plugins\tsyo-JapaneseTaskTextOriginal\"
copy /y "%~dp0originals.json" "%SPT%\BepInEx\plugins\tsyo-JapaneseTaskTextOriginal\"
echo Installed to %SPT%\BepInEx\plugins\tsyo-JapaneseTaskTextOriginal
:end
pause
