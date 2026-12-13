@echo off
setlocal
set ROOT=%~dp0..
pushd "%ROOT%"
dotnet run --project src\IndustrialControls.Avalonia.Demo\IndustrialControls.Avalonia.Demo.csproj -c Release -- --benchmark-analysis-chart "%ROOT%\artifacts\analysis-chart-raster"
set CODE=%ERRORLEVEL%
popd
exit /b %CODE%
