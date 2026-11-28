@echo off
setlocal
set "UNITY_EDITOR=%ProgramFiles%\Unity\Hub\Editor\6000.6.11f1\Editor\Unity.exe"
if not exist "%UNITY_EDITOR%" (
    echo Unity 6000.6.11f1 est introuvable. Ouvre le dossier Unity depuis Unity Hub.
    pause
    exit /b 1
)
start "" "%UNITY_EDITOR%" -projectPath "%~dp0." -executeMethod PrisonMobile.OpenPrisonPreview.Launch -logFile "%~dp0Editor-preview.log"
