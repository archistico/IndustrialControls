@echo off
setlocal
pushd "%~dp0.." || exit /b 1
dotnet run --project src\IndustrialControls.Avalonia.Demo -c Release -- --render-m13b1 artifacts\m13b1-command-confirm-preview
set "result=%ERRORLEVEL%"
popd
exit /b %result%
