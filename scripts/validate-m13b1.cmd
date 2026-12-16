@echo off
setlocal
pushd "%~dp0.." || exit /b 1
echo [M13B1 R2] Clean non-incremental Release build...
dotnet clean IndustrialControls.Avalonia.sln -c Release
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet build IndustrialControls.Avalonia.sln -c Release --no-incremental
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
echo [M13B1 R2] 55 focused classes, at least 1071 executions (includes F4G2A)...
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12F4CGaugeReadoutTests --minimum-expected-tests 31
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12A5DeviationGaugeTests --minimum-expected-tests 26
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12A6GaugeAvailabilityTests --minimum-expected-tests 10
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12C1VisualContractTests --minimum-expected-tests 8
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12C2GaugeTests --minimum-expected-tests 20
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M4GaugeContractTests --minimum-expected-tests 13
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12F4BSevenSegmentTests --minimum-expected-tests 27
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M9SevenSegmentTests --minimum-expected-tests 39
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12C4SevenSegmentTests --minimum-expected-tests 29
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12F4APaletteTests --minimum-expected-tests 19
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12F3AutomationMetadataTests --minimum-expected-tests 13
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M10PidFaceplatePresentationTests --minimum-expected-tests 15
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
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.IndustrialDiagramTests --minimum-expected-tests 16
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M10CounterDisplayTests --minimum-expected-tests 25
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12C5TechnicalGlyphTests --minimum-expected-tests 16
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M8ReleaseContractTests --minimum-expected-tests 10
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12F4DRadialReadoutTests --minimum-expected-tests 9
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12A2RadialGaugeBandsTests --minimum-expected-tests 33
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12F4EPushButtonLensTests --minimum-expected-tests 20
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12B4IlluminatedPushButtonTests --minimum-expected-tests 10
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12A1IndustrialLampTests --minimum-expected-tests 11
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests --minimum-expected-tests 8
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M8LampsAndLedVisualContractTests --minimum-expected-tests 8
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M9TankDisplayTests --minimum-expected-tests 38
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M9ValveIndicatorTests --minimum-expected-tests 38
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12C7OptionalTankThresholdTests --minimum-expected-tests 32
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12F4F1VesselReadoutTests --minimum-expected-tests 15
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M9IndustrialSliderTests --minimum-expected-tests 37
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M9IndustrialSliderCommandTests --minimum-expected-tests 47
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12B2OperatorCoercionTests --minimum-expected-tests 27
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M5OperatorControlContractTests --minimum-expected-tests 14
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12F4F2OperatorReadoutTests --minimum-expected-tests 16
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12A4IndicatorAvailabilityTests --minimum-expected-tests 14
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M10PermissivePanelTests --minimum-expected-tests 24
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M6TrendAndScreenContractTests --minimum-expected-tests 17
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12F4F3StatusReadoutTests --minimum-expected-tests 22
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12F4F3StandardMatrixTests --minimum-expected-tests 12
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12F4F4ReadoutProtectionTests --minimum-expected-tests 5
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M9IndustrialSwitchTests --minimum-expected-tests 49
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12B5BistableSwitchTests --minimum-expected-tests 34
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12F2SharedAlarmStateTests --minimum-expected-tests 12
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12A3BacklitAlarmTests --minimum-expected-tests 5
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12B3AlarmOwnershipTests --minimum-expected-tests 5
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M7AlarmAndStaticPanelContractTests --minimum-expected-tests 26
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12F4F5SwitchAlarmReadoutTests --minimum-expected-tests 6
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12C8IndustrialScreenTests --minimum-expected-tests 15
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12F4F6ScreenReadoutTests --minimum-expected-tests 4
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12F4G1ReadoutResourcesTests --minimum-expected-tests 11
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M12F4G2AVesselResourcesTests --minimum-expected-tests 13
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M13A2CommandConfirmModelTests --minimum-expected-tests 38
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.M13B1CommandConfirmFaceTests --minimum-expected-tests 13
set "result=%ERRORLEVEL%"
if not "%result%"=="0" goto done
dotnet test --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.StableReleaseContractTests --minimum-expected-tests 6
set "result=%ERRORLEVEL%"
:done
popd
exit /b %result%
