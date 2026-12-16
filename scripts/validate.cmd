@echo off
setlocal
set "PSModulePath="
if /I "%~1"=="matrix" goto matrix
if /I "%~1"=="tests" goto tests
if /I "%~1"=="package" goto package
if /I "%~1"=="reference" goto reference
if not "%~1"=="" goto usage
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0internal\validate-evidence.ps1"
exit /b %ERRORLEVEL%
:matrix
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0internal\validate-evidence.ps1" -MatrixOnly
exit /b %ERRORLEVEL%
:tests
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0internal\validate-development.ps1"
exit /b %ERRORLEVEL%
:package
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0internal\validate.ps1" -DetailedTests
exit /b %ERRORLEVEL%
:reference
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0internal\validate-evidence.ps1" -ReferenceOnly
exit /b %ERRORLEVEL%
:usage
echo Usage: validate.cmd [tests^|package^|matrix^|reference]
exit /b 2
