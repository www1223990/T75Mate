@echo off
setlocal
set CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe
set OUT=%~dp0build\T75Mate.exe
if not exist "%~dp0build" mkdir "%~dp0build"
set SRC=
for /r "%~dp0src" %%f in (*.cs) do call set SRC=%%SRC%% "%%f"
"%CSC%" -nologo -target:winexe -out:"%OUT%" -r:System.Windows.Forms.dll -r:System.Drawing.dll -r:System.Web.Extensions.dll -r:System.Core.dll -r:C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF\UIAutomationClient.dll -r:C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF\UIAutomationTypes.dll -r:C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF\WindowsBase.dll %SRC%
if errorlevel 1 exit /b 1
echo BUILD OK: %OUT%
