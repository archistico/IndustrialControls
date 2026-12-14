@echo off
setlocal
pushd "%~dp0.." || exit /b 1
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.M12C1VisualContractTests --minimum-expected-tests 8
set "result=%ERRORLEVEL%"
popd
exit /b %result%
