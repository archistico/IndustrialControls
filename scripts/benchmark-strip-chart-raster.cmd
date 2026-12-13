@echo off
setlocal
set ROOT=%~dp0..
pushd "%ROOT%"
dotnet run --project src\IndustrialControls.Avalonia.Demo\IndustrialControls.Avalonia.Demo.csproj -c Release -- --benchmark-strip-chart "%ROOT%\artifacts\strip-chart-raster"
set CODE=%ERRORLEVEL%
popd
exit /b %CODE%
