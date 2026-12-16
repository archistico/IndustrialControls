@echo off
setlocal
set "PSModulePath="
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0internal\clean.ps1" %*
exit /b %ERRORLEVEL%
