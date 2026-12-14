@echo off
setlocal
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0validate-m12b6.ps1"
exit /b %ERRORLEVEL%
