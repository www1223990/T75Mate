@echo off
if not "%~1"=="--elev" (
  powershell -NoProfile -Command "Start-Process -FilePath '%~f0' -ArgumentList '--elev' -Verb RunAs"
  exit /b
)
taskkill /f /im T75Mate.exe >nul 2>&1
set SRC=%~dp0build\T75Mate.exe
set DST=C:\Program Files\T75Mate\T75Mate.exe
if not exist "%SRC%" (echo SOURCE NOT FOUND & pause & exit /b 1)
if exist "%DST%" copy /y "%DST%" "%DST%.bak-multikb" >nul
copy /y "%SRC%" "%DST%"
if errorlevel 1 (echo COPY FAILED & pause & exit /b 1)
echo INSTALL OK
timeout /t 2 >nul
