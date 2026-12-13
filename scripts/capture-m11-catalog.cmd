@echo off
setlocal
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0capture-m11-catalog.ps1"
exit /b %ERRORLEVEL%
