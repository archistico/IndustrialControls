@echo off
setlocal
pushd "%~dp0.." || exit /b 1
dotnet run --project src\IndustrialControls.Avalonia.Demo -c Release -- --render-m12f4f2 artifacts\m12f4f2-operator-comparison
set "result=%ERRORLEVEL%"
popd
exit /b %result%
