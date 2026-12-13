@echo off
setlocal
set ROOT=%~dp0..
set SAMPLES=%~1
set CHANNELS=%~2
if not defined SAMPLES set SAMPLES=100000
if not defined CHANNELS set CHANNELS=1
pushd "%ROOT%"
dotnet run --project benchmarks\IndustrialControls.Avalonia.Benchmarks\IndustrialControls.Avalonia.Benchmarks.csproj -c Release -- --analysis-chart "%ROOT%\artifacts\analysis-chart-benchmark" %SAMPLES% %CHANNELS%
set CODE=%ERRORLEVEL%
popd
exit /b %CODE%
