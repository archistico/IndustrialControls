@echo off
setlocal
pushd "%~dp0.." || exit /b 1
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.M12E4ScopeRenderingTests --minimum-expected-tests 32
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.M12E3ScopeTriggerTests --minimum-expected-tests 55
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.M12E2ScopeAcquisitionTests --minimum-expected-tests 32
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.M6TrendAndScreenContractTests --minimum-expected-tests 17
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.M8ReactivePropertyContractTests --minimum-expected-tests 11
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
:done
popd
exit /b %result%
