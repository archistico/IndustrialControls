@echo off
setlocal
pushd "%~dp0.." || exit /b 1
dotnet run --project src\IndustrialControls.Avalonia.Demo -c Release -- --benchmark-oscilloscope "%CD%\artifacts\oscilloscope-benchmark"
set "result=%ERRORLEVEL%"
popd
exit /b %result%
