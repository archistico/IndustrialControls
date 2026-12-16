@echo off
setlocal
pushd "%~dp0.." || exit /b 1
if /I "%~1"=="refresh" goto refresh
if /I "%~1"=="benchmark" goto benchmark
if /I "%~1"=="monitor" goto monitor
rem No arguments: maximized catalog. Other arguments: native demo diagnostics.
dotnet run --project src\IndustrialControls.Avalonia.Demo -c Release -- %*
goto done
:refresh
set "PSModulePath="
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0internal\refresh-readme.ps1" %2 %3
goto done
:benchmark
rem Optional arguments for managed benchmark, e.g. --analysis-chart OUTPUT SAMPLES CHANNELS.
dotnet run --project benchmarks\IndustrialControls.Avalonia.Benchmarks -c Release -- %2 %3 %4 %5
goto done
:monitor
set "PSModulePath="
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0internal\monitor-crt.ps1"
:done
set "result=%ERRORLEVEL%"
popd
exit /b %result%
