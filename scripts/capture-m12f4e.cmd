@echo off
setlocal
pushd "%~dp0.." || exit /b 1
dotnet run --project src\IndustrialControls.Avalonia.Demo -c Release -- --render-m12f4e artifacts\m12f4e-pushbutton-comparison
set "result=%ERRORLEVEL%"
popd
exit /b %result%
