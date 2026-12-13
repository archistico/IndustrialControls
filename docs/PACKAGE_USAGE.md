# Package usage

## Install

```powershell
dotnet add package IndustrialControls.Avalonia --version 1.2.0-dev.1
```

## Include the theme

```xml
<Application
    xmlns="https://github.com/avaloniaui"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    xmlns:industrialTheme="using:IndustrialControls.Avalonia.Themes">
  <Application.Styles>
    <FluentTheme />
    <industrialTheme:IndustrialControlsTheme />
  </Application.Styles>
</Application>
```

## Use a control

```xml
<Window
    xmlns="https://github.com/avaloniaui"
    xmlns:industrial="using:IndustrialControls.Avalonia.Controls">

  <industrial:RadialGauge
      Title="STEAM PRESSURE"
      Minimum="0"
      Maximum="8"
      Value="6.85"
      Unit="MPa"
      CautionHigh="7.2"
      WarningHigh="7.6" />
</Window>
```

## Accessibility

Set meaningful visible properties such as `Title`, `Text`, `SignalName` and `AlarmId`. Interactive and diagnostic controls derive their automation metadata from these properties.

Explicit application-specific metadata can still be supplied with Avalonia `AutomationProperties`.

## Time-series memory

Always choose `MaxSamplesPerSeries` or `MaxSamples` according to the acquisition frequency and required history. Buffers are bounded and discard their oldest samples when full.


## High-frequency acquisition

Retain the `SignalTraceSeries` handle returned by `AddSeries`:

```csharp
var powerSeries =
    trend.AddSeries("POWER", "MWe", Colors.Green);

trend.AddSample(
    powerSeries,
    timestampSeconds,
    measuredPower);
```

This avoids repeated name lookup and is the preferred path for dense acquisition.


## Package-consumer smoke gate

The repository validates the generated package through:

```powershell
.\scripts\validate-package-consumer.ps1
```

The script creates a temporary standalone `.NET 10` application, restores
`IndustrialControls.Avalonia` from `artifacts\packages`, builds it and runs a
small public-API scenario. This confirms that the package is consumable without
a project reference.

M9J3 extends the generated consumer to all eight M9 instruments while retaining
its existing gauge, switch and diagram checks. Exact package source mapping
selects IndustrialControls.Avalonia from the local source and other packages
from NuGet.org; the isolated package cache is recreated. These are public-API
checks, not a window/rendering test. M9J4 aligns the version to 1.1.0-rc.1, pins the consumer to the exact package
version and checks assembly, file and informational versions. Run the full
gate locally; no package has been generated or approved yet. AssemblyVersion
remains 1.0.0.0 for identity continuity, not a proof of binary compatibility.

## M10D — CounterDisplay

Bind a CounterSnapshot to Data (two independent CounterReading values) and choose Channel and Presentation. Set Digits and DecimalPlaces for the exact range. Set IsResetEnabled/IsResetAuthorized only for a host-handled partial reset; handle ResetRequested and update Data only when a new observation is available. See M10_COUNTER_DISPLAY.md.
