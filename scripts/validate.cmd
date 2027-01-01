@echo off
setlocal
if /I "%~1"=="h1" goto h1
set "PSModulePath="
if /I "%~1"=="matrix" goto matrix
if /I "%~1"=="tests" goto tests
if /I "%~1"=="package" goto package
if /I "%~1"=="reference" goto reference
if not "%~1"=="" goto usage
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0internal\validate-evidence.ps1"
exit /b %ERRORLEVEL%
:h1
pushd "%~dp0.." || exit /b 1
dotnet test --project tests/IndustrialControls.Avalonia.Tests/IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.M12H1LiveProbeTests --minimum-expected-tests 23 --output Detailed
set "result=%ERRORLEVEL%"
popd
exit /b %result%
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
echo Usage: validate.cmd [h1^|tests^|package^|matrix^|reference]
exit /b 2
