@echo off
setlocal
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0validate-m12b5.ps1"
exit /b %ERRORLEVEL%
