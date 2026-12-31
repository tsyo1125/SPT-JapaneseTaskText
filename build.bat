@echo off
dotnet build "%~dp0server\JapaneseTaskText\JapaneseTaskText.csproj" -c Release
if errorlevel 1 goto end
echo Server mod built under server\JapaneseTaskText\bin\Release\
echo For the client plugin, run client\JapaneseTaskTextOriginal\build.bat
:end
pause
