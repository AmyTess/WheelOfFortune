@echo off
setlocal
cd /d "%~dp0"

set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" (
  echo Der C#-Compiler von Windows wurde nicht gefunden.
  pause
  exit /b 1
)

"%CSC%" /nologo /target:winexe /out:Gluecksrad.exe /win32icon:Gluecksrad.ico ^
  /resource:index.html,index.html ^
  /resource:styles.css,styles.css ^
  /resource:app.js,app.js ^
  /optimize+ Launcher.cs
if errorlevel 1 (
  echo.
  echo Der Build ist fehlgeschlagen.
  pause
  exit /b 1
)

echo.
echo Gluecksrad.exe wurde neu gebaut.
pause
