@echo off
setlocal
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0validate-m12a2.ps1"
exit /b %ERRORLEVEL%
