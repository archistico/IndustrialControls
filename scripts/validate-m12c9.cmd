@echo off
setlocal
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0validate-m12c9.ps1"
exit /b %ERRORLEVEL%
