@echo off
set "SPT=C:\Games\SPT"
dotnet build "%~dp0JapaneseTaskTextOriginal.csproj" -c Release -p:SPTPath="%SPT%"
if errorlevel 1 goto end
if not exist "%SPT%\BepInEx\plugins\tsyo-JapaneseTaskText" mkdir "%SPT%\BepInEx\plugins\tsyo-JapaneseTaskText"
copy /y "%~dp0bin\Release\net10.0\JapaneseTaskTextOriginal.dll" "%SPT%\BepInEx\plugins\tsyo-JapaneseTaskText\"
echo Installed to %SPT%\BepInEx\plugins\tsyo-JapaneseTaskText
:end
pause
