@echo off
setlocal
pushd "%~dp0.." || exit /b 1
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.M12D1TrendDecimationTests --minimum-expected-tests 21
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.M9StripChartDecimatorTests --minimum-expected-tests 24
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.M9StripChartAcquisitionTests --minimum-expected-tests 29
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.M6TrendAndScreenContractTests --minimum-expected-tests 17
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
:done
popd
exit /b %result%
