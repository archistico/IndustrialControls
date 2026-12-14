@echo off
setlocal
pushd "%~dp0.." || exit /b 1
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.M12C2GaugeTests --minimum-expected-tests 20
set "result=%ERRORLEVEL%"
popd
exit /b %result%
