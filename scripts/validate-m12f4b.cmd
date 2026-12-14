@echo off
setlocal
pushd "%~dp0.." || exit /b 1
echo [M12F4B R2] Checking source contract before rebuilding...
set "model=src\IndustrialControls.Avalonia\Controls\SevenSegmentModel.cs"
if not exist "%model%" goto incompatible
findstr /L /C:"internal enum SevenSegmentState { Numeric, Invalid, Overflow, Missing, Placeholder }" "%model%" >nul
if errorlevel 1 goto incompatible
findstr /L /C:"bool PositiveSign = false" "%model%" >nul
if errorlevel 1 goto incompatible
findstr /L /C:"internal static Point[] PositivePolygon(double thickness)" "%model%" >nul
if errorlevel 1 goto incompatible
echo [M12F4B R2] Cleaning Release build outputs...
dotnet clean tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
echo [M12F4B R2] Rebuilding library and tests without incremental compilation...
dotnet build tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-incremental
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
echo [M12F4B R2] Running all 34 test classes against the fresh build...
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12F4BSevenSegmentTests --minimum-expected-tests 27
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M9SevenSegmentTests --minimum-expected-tests 39
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12C4SevenSegmentTests --minimum-expected-tests 29
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12F3AutomationMetadataTests --minimum-expected-tests 13
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12B4IlluminatedPushButtonTests --minimum-expected-tests 10
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12A6GaugeAvailabilityTests --minimum-expected-tests 10
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12F2SharedAlarmStateTests --minimum-expected-tests 12
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12A0AuditReproductionTests --minimum-expected-tests 13
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M8FunctionalSafetyContractTests --minimum-expected-tests 12
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.PresentationRegressionTests --minimum-expected-tests 8
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M3ControlContractTests --minimum-expected-tests 6
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12F1SharedClockTests --minimum-expected-tests 19
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12A1IndustrialLampTests --minimum-expected-tests 11
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12A3BacklitAlarmTests --minimum-expected-tests 5
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M8ReactivePropertyContractTests --minimum-expected-tests 11
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests --minimum-expected-tests 8
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M7AlarmAndStaticPanelContractTests --minimum-expected-tests 26
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M8LampsAndLedVisualContractTests --minimum-expected-tests 8
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12B3AlarmOwnershipTests --minimum-expected-tests 5
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12B6PidPendingTests --minimum-expected-tests 17
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12C3MarqueeTests --minimum-expected-tests 19
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M9LevelMeterTests --minimum-expected-tests 30
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.IndustrialDiagramTests --minimum-expected-tests 16
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M8ReleaseContractTests --minimum-expected-tests 10
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12F4APaletteTests --minimum-expected-tests 19
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12C7OptionalTankThresholdTests --minimum-expected-tests 32
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12C8IndustrialScreenTests --minimum-expected-tests 15
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M4GaugeContractTests --minimum-expected-tests 13
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M9CatalogGateTests --minimum-expected-tests 13
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M10PidFaceplatePresentationTests --minimum-expected-tests 15
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M10CounterDisplayTests --minimum-expected-tests 25
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M11IndustrialKnobPresentationTests --minimum-expected-tests 19
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M11IndustrialKnobFeedbackTests --minimum-expected-tests 24
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M9LedMatrixFontTests --minimum-expected-tests 17
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
goto done
:incompatible
echo ERROR: SevenSegmentModel.cs is missing or does not match the M12F4B source contract.
echo Extract the full M12F4B R2 ZIP into a new empty directory; do not merge older sources.
set "result=2"
:done
popd
exit /b %result%
