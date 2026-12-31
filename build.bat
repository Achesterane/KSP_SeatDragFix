@echo off
setlocal
cd /d "%~dp0"
set VERSION=1.0.0
set KSP_DIR=D:\steam\SteamApps\common\Kerbal Space Program
set CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe
set MANAGED=%KSP_DIR%\KSP_x64_Data\Managed
set OUT=GameData\SeatDragFix\SeatDragFix.dll

if not exist GameData\SeatDragFix mkdir GameData\SeatDragFix
if not exist dist mkdir dist

"%CSC%" -nologo -optimize+ -target:library -out:"%OUT%" ^
  -r:"%MANAGED%\Assembly-CSharp.dll" ^
  -r:"%MANAGED%\UnityEngine.CoreModule.dll" ^
  -r:"%MANAGED%\UnityEngine.dll" ^
  -r:"%MANAGED%\UnityEngine.UI.dll" ^
  -r:"%MANAGED%\UnityEngine.UIModule.dll" ^
  -r:"%MANAGED%\UnityEngine.IMGUIModule.dll" ^
  -r:"%KSP_DIR%\GameData\000_Harmony\0Harmony.dll" ^
  src\SeatDragFix.cs src\AssemblyInfo.cs
if errorlevel 1 exit /b 1

copy /y LICENSE GameData\SeatDragFix\LICENSE.txt >nul
copy /y README.md GameData\SeatDragFix\README.md >nul

if exist "dist\SeatDragFix-%VERSION%.zip" del "dist\SeatDragFix-%VERSION%.zip"
powershell -NoProfile -Command "Compress-Archive -Path 'GameData' -DestinationPath 'dist\SeatDragFix-%VERSION%.zip' -Force"
echo Built dist\SeatDragFix-%VERSION%.zip
endlocal
