@echo off
:: s00pro Mail Installer Launcher
:: Runs the PowerShell installer GUI from the working directory
setlocal enabledelayedexpansion

set "SCRIPT_DIR=%~dp0"
set "REPO_ROOT=%SCRIPT_DIR%..\..\.."

cd /d "%REPO_ROOT%"

:: Forward all arguments to the PowerShell installer
powershell.exe -ExecutionPolicy Bypass -File "%SCRIPT_DIR%\s00pro.Mail.Installer.ps1" %*

endlocal
