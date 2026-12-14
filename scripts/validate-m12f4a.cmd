@echo off
setlocal
pushd "%~dp0.." || exit /b 1
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.M12F3AutomationMetadataTests --minimum-expected-tests 13
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.M12B4IlluminatedPushButtonTests --minimum-expected-tests 10
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.M12A6GaugeAvailabilityTests --minimum-expected-tests 10
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.M12F2SharedAlarmStateTests --minimum-expected-tests 12
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.M12A0AuditReproductionTests --minimum-expected-tests 13
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.M8FunctionalSafetyContractTests --minimum-expected-tests 12
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.PresentationRegressionTests --minimum-expected-tests 8
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.M3ControlContractTests --minimum-expected-tests 6
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.M12F1SharedClockTests --minimum-expected-tests 19
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.M12A1IndustrialLampTests --minimum-expected-tests 11
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.M12A3BacklitAlarmTests --minimum-expected-tests 5
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.M8ReactivePropertyContractTests --minimum-expected-tests 11
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests --minimum-expected-tests 8
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.M7AlarmAndStaticPanelContractTests --minimum-expected-tests 26
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.M8LampsAndLedVisualContractTests --minimum-expected-tests 8
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.M12B3AlarmOwnershipTests --minimum-expected-tests 5
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.M12B6PidPendingTests --minimum-expected-tests 17
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.M12C3MarqueeTests --minimum-expected-tests 19
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.M9LevelMeterTests --minimum-expected-tests 30
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.IndustrialDiagramTests --minimum-expected-tests 16
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.M8ReleaseContractTests --minimum-expected-tests 10
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.M12F4APaletteTests --minimum-expected-tests 19
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.M12C7OptionalTankThresholdTests --minimum-expected-tests 32
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.M12C8IndustrialScreenTests --minimum-expected-tests 15
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.M4GaugeContractTests --minimum-expected-tests 13
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
:done
popd
exit /b %result%
