@echo off
setlocal
set ROOT=%~dp0..
pushd "%ROOT%"
dotnet run --project src\IndustrialControls.Avalonia.Demo\IndustrialControls.Avalonia.Demo.csproj -c Release -- --benchmark-state-timeline "%ROOT%\artifacts\state-timeline-raster"
set CODE=%ERRORLEVEL%
popd
exit /b %CODE%
