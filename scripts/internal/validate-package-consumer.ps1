$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$projectPath = Join-Path $root 'src\IndustrialControls.Avalonia\IndustrialControls.Avalonia.csproj'
$packageDirectory = Join-Path $root 'artifacts\packages'
$smokeRoot = Join-Path $root 'artifacts\package-consumer-smoke'
$smokeProject = Join-Path $smokeRoot 'PackageConsumerSmoke.csproj'
$nugetConfig = Join-Path $smokeRoot 'NuGet.Config'
$programPath = Join-Path $smokeRoot 'Program.cs'
$packagesCache = Join-Path $smokeRoot '.packages'

function Invoke-DotNet {
    param(
        [Parameter(Mandatory = $true)]
        [string[]] $Arguments
    )

    & dotnet @Arguments

    if ($LASTEXITCODE -ne 0) {
        throw "dotnet $($Arguments -join ' ') failed with exit code $LASTEXITCODE."
    }
}

$versionNode = Select-Xml `
    -Path $projectPath `
    -XPath '/Project/PropertyGroup/Version' |
    Select-Object -First 1

if ($null -eq $versionNode) {
    throw 'Package version not found.'
}

$expectedVersion = $versionNode.Node.InnerText
$escapedPackageDirectory =
    [System.Security.SecurityElement]::Escape(
        $packageDirectory)

if (Test-Path -LiteralPath $smokeRoot) {
    Remove-Item `
        -LiteralPath $smokeRoot `
        -Recurse `
        -Force
}

New-Item `
    -ItemType Directory `
    -Path $smokeRoot `
    -Force |
    Out-Null

$projectSource = @"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
    <ManagePackageVersionsCentrally>false</ManagePackageVersionsCentrally>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="IndustrialControls.Avalonia"
                      Version="[$expectedVersion]" />
  </ItemGroup>
</Project>
"@

$configSource = @"
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <packageSources>
    <clear />
    <add key="IndustrialControls.Local"
         value="$escapedPackageDirectory" />
    <add key="NuGet.org"
         value="https://api.nuget.org/v3/index.json"
         protocolVersion="3" />
  </packageSources>
  <packageSourceMapping>
    <packageSource key="IndustrialControls.Local">
      <package pattern="IndustrialControls.Avalonia" />
    </packageSource>
    <packageSource key="NuGet.org">
      <package pattern="*" />
    </packageSource>
  </packageSourceMapping>
</configuration>
"@

$programSource = @"
using System.Reflection;
using IndustrialControls.Avalonia;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Diagrams;
using Avalonia.Media;

var assembly = typeof(IndustrialControlsRelease).Assembly;
if (assembly.GetName().Version != new Version(1, 0, 0, 0)) return 22;
if (assembly.GetCustomAttribute<AssemblyFileVersionAttribute>()?.Version != "1.2.0.0") return 23;
var infoVersion = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
if (infoVersion is null || infoVersion.Split('+')[0] != "$expectedVersion") return 24;

var gauge = new DigitalGauge
{
    Title = "PACKAGE SMOKE",
    Minimum = 0,
    Maximum = 10,
    Value = 5,
    Unit = "MWe"
};

var switchControl = new IndustrialToggleSwitch
{
    Title = "BREAKER",
    IsInterlocked = true
};

if (!string.Equals(
        IndustrialControlsRelease.Version,
        "$expectedVersion",
        StringComparison.Ordinal))
{
    return 2;
}

if (!string.Equals(
        gauge.FormattedValue,
        "5.0 MWe",
        StringComparison.Ordinal))
{
    return 3;
}

if (switchControl.TryToggle())
{
    return 4;
}

var diagramDocument = new DiagramDocument();
diagramDocument.Nodes.Add(new DiagramNode("pump") { Symbol = DiagramSymbol.Pump });
diagramDocument.Nodes.Add(new DiagramNode("tank") { Symbol = DiagramSymbol.Tank, X = 360 });
var connection = new DiagramConnection("flow") { SourceId = "pump", TargetId = "tank" };
connection.Waypoints.Add(new DiagramPoint(250, 100));
diagramDocument.Connections.Add(connection);
var restoredDiagram = DiagramJson.Deserialize(DiagramJson.Serialize(diagramDocument));
var diagram = new IndustrialDiagram { Document = restoredDiagram };
if (!diagram.SelectElement("pump") || diagram.GetConnectionRoute("flow").Count != 3)
{
    return 5;
}

// M9: exercise every new or extended instrument through the packaged public API.
var digits = new SevenSegmentDisplay { Value = 12.5, Unit = "V" };
if (!digits.AccessibleReadout.Contains("12.5", StringComparison.Ordinal)) return 10;
digits.Text = "+12.5 V";
if (digits.AccessibleReadout != "+12.5 V") return 96;
digits.Text = "STANDBY";
if (digits.Text != "STANDBY" || digits.AccessibleReadout != "Invalid numeric value: STANDBY") return 97;
digits.Text = "";
if (digits.AccessibleReadout != "No data") return 98;
var tank = new TankDisplay { Minimum = 0, Maximum = 100, Value = 50 };
if (tank.NormalizedLevel != .5) return 11;
tank.Thresholds = TankThresholds.CreateOptional(high: 80, highHigh: 90, hysteresis: 2);
tank.Value = 85;
if (tank.LevelState != TankLevelState.High || tank.Thresholds?.LowLimit != null) return 50;
tank.Thresholds = new TankThresholds(10, 20, 80, 90, 2);
if (tank.LevelState != TankLevelState.High) return 51;
var valve = new ValveIndicator { State = ValveState.Open, Position = 100 };
if (valve.Reading.DisplayState != ValveState.Open) return 12;
valve.StateQuality = SignalQuality.Unavailable;
if (valve.Reading.DisplayState != ValveState.Unknown) return 13;
var channel = new LevelMeterChannel { Value = 50 };
var meter = new LevelMeter { Minimum = 0, Maximum = 100, Channels = new() { channel } };
if (meter.Readings.Count != 1 || meter.Readings[0].Fraction != .5) return 14;
var maintained = new IndustrialSwitch { IsInterlocked = true };
if (maintained.TrySelect(IndustrialSwitchPosition.On)) return 15;
maintained.IsInterlocked = false;
if (!maintained.TrySelect(IndustrialSwitchPosition.On)) return 16;
var thumbwheel = new ThumbwheelSwitch { Value = 12.5m, Digits = 4, DecimalPlaces = 1 };
if (!thumbwheel.TryStepDigit(3, 1) || thumbwheel.Value != 12.5m ||
    !thumbwheel.TryCommit() || thumbwheel.Value != 12.6m) return 17;
var slider = new IndustrialSlider { Minimum = 0, Maximum = 100, Value = 54,
    ShowFeedback = true, FeedbackValue = 43, DeferOperatorCommit = true,
    OperatorMinimum = 20, OperatorMaximum = 80 };
var commits = 0;
slider.ValueCommitted += (_, _) => commits++;
if (!slider.TryCommitOperatorValue(60) || slider.Value != 60 || commits != 1 ||
    slider.FeedbackValue != 43) return 18;
slider.IsInterlocked = true;
if (slider.TryCommitOperatorValue(65) || commits != 1) return 19;
var recorder = new StripChartRecorder { MaximumGapSeconds = .5, AdaptiveGrid = true };
var trace = recorder.AddSeries("PRESSURE", "bar", Colors.Green);
var batch = recorder.AddSamplesMicroseconds(trace,
    new MicrosecondSignalSample[] { new(0, 40), new(100_000, 42) });
if (!batch.IsAccepted || batch.RetainedCount != 2 || trace.Samples.Count != 2) return 20;
if (recorder.AddSamplesMicroseconds(trace, new MicrosecondSignalSample[] { new(0, 99) }).IsAccepted ||
    trace.Samples.Count != 2) return 21;
Console.WriteLine("M9 PUBLIC API SMOKE PASSED: 8 instruments");
var trendGap = new TrendChart();
if (trendGap.MaximumGapSeconds != null) return 80;
trendGap.MaximumGapSeconds = .5;
var trendTrace = trendGap.AddSeries("FLOW", "%", Colors.Green);
if (!trendGap.AddSample(trendTrace, 2, 20) || !trendGap.AddSample("FLOW", 1, 10) ||
    trendTrace.Samples.Count != 2 || trendGap.LatestTimeSeconds != 2 || trendGap.MaximumGapSeconds != .5) return 81;
trendGap.MaximumGapSeconds = null;
if (trendGap.MaximumGapSeconds != null || trendTrace.Samples.Count != 2) return 82;
Console.WriteLine("M12D1 PUBLIC API SMOKE PASSED: TrendChart gap configuration");
var trendAuto = new TrendChart { AutoScale = true, TimeWindowSeconds = 10 };
var autoTrace = trendAuto.AddSeries("AUTO", "%", Colors.Green);
if (trendAuto.AutoScaleHoldSeconds != 0) return 83;
trendAuto.AddSample(autoTrace, 0, 1000);
trendAuto.AddSample(autoTrace, 11, 50);
if (trendAuto.GetEffectiveRange() != (47.5, 52.5)) return 84;
trendAuto.AutoScaleHoldSeconds = 5;
if (trendAuto.AutoScaleHoldSeconds != 5 || autoTrace.Samples.Count != 2) return 85;
Console.WriteLine("M12D2 PUBLIC API SMOKE PASSED: TrendChart window autoscale and hold");
if (trendAuto.TimeLabelMode != TrendTimeLabelMode.AcquisitionSeconds || trendAuto.AcquisitionTimeOrigin != null) return 86;
trendAuto.CursorFraction = 0;
trendAuto.TimeLabelMode = TrendTimeLabelMode.Relative;
if (!trendAuto.CursorReadout.StartsWith("-10.0 s", StringComparison.Ordinal) || !trendAuto.CursorReadout.Contains("AUTO: 50 %")) return 87;
trendAuto.TimeLabelMode = TrendTimeLabelMode.Clock;
trendAuto.AcquisitionTimeOrigin = new DateTimeOffset(2026, 12, 14, 23, 59, 59, TimeSpan.Zero);
if (!trendAuto.CursorReadout.StartsWith("2026-12-15 00:00:00.000 +00:00", StringComparison.Ordinal) || autoTrace.Samples.Count != 2) return 88;
Console.WriteLine("M12D3 PUBLIC API SMOKE PASSED: TrendChart cursor window and explicit clock origin");
var scopeSmoke = new OscilloscopeDisplay { TimebaseMilliseconds = 1, MaxSamples = 16 };
if (scopeSmoke.AcquisitionMode != ScopeAcquisitionMode.LegacySampleIndex || !scopeSmoke.AddSample(.25)) return 89;
scopeSmoke.ConfigureTimedAcquisition(1000);
scopeSmoke.TriggerMode = ScopeTriggerMode.Single;
if (!scopeSmoke.Arm() || scopeSmoke.AddSample(1)) return 90;
for (var i = 0; i < 17; i++)
    if (!scopeSmoke.AddTimedSample(i, i < 11 ? -1 : 1, SignalQuality.Good)) return 91;
var scopeFrame = scopeSmoke.CapturedFrame;
if (scopeFrame is null || scopeSmoke.CaptureState != ScopeCaptureState.SingleHold || scopeFrame.TriggerIndex != 10 || scopeFrame.TriggerFraction != .5 || !scopeFrame.TryGetFraction(10, out var scopeFraction) || Math.Abs(scopeFraction - .45) > 1e-12) return 92;
for (var i = 17; i < 50; i++) if (!scopeSmoke.AddTimedSample(i, 2)) return 93;
if (!ReferenceEquals(scopeFrame, scopeSmoke.CapturedFrame) || scopeSmoke.LastValue != 2 || scopeSmoke.SampleCount != 16 || scopeSmoke.TimedSamples[0].Index != 34) return 94;
scopeSmoke.UseLegacyAcquisition();
if (scopeSmoke.SampleCount != 0 || scopeSmoke.CapturedFrame != null || scopeSmoke.SampleRateHz != null) return 95;
Console.WriteLine("M12E5 PUBLIC API SMOKE PASSED: Oscilloscope timed Single and legacy");
var bits = new BitFieldIndicator { BitCount = 64, Value = (1UL << 63) | 1UL, ValidMask = ulong.MaxValue };
if (bits.HexText != "0x8000000000000001" || bits.Readings[0].State != BitFieldState.On) return 25;
bits.ValidMask &= ~(1UL << 63);
if (bits.HexText != "0x?000000000000001" || bits.Readings[0].State != BitFieldState.Unknown) return 26;
Console.WriteLine("M10A PUBLIC API SMOKE PASSED: BitFieldIndicator");
var timeline = new StateTimeline
{
    Data = new StateTimelineData(new StateTimelineChannelSnapshot[]
    {
        new("PUMP", new StateTimelineEvent[] { new(0, "RUN"), new(10, "STOP") }, 20)
    }, new StateTimelineStateDefinition[] { new("RUN", "RUN", StateTimelineTone.Green) })
};
timeline.SetWindow(5, 25);
var intervals = timeline.Data.Channels[0].GetIntervals(timeline.Window.StartMicroseconds, timeline.Window.EndMicroseconds);
if (intervals.Count != 3 || intervals[0].StateId != "RUN" || intervals[2].Quality != SignalQuality.Unavailable || timeline.Focusable) return 27;
timeline.IsNavigationEnabled = true;
timeline.InspectionCursor = new StateTimelineCursor("PUMP", 10);
if (!timeline.Focusable || timeline.GetInspection(new StateTimelineCursor("PUMP", 10))?.Interval.StateId != "STOP" || timeline.InspectedEvents.Count != 1) return 28;
timeline.Zoom(.5, 0);
timeline.Pan(2);
if (timeline.Window != new StateTimelineWindow(7, 17) || timeline.GetVisibleDurations("PUMP").Sum(d => d.DurationMicroseconds) != 10m) return 29;
Console.WriteLine("M10B3 PUBLIC API SMOKE PASSED: StateTimeline");
var permissives = new PermissivePanel
{
    Data = new PermissiveSnapshot(new PermissiveCondition[]
    {
        new("OIL", "OIL PRESSURE", PermissivePhase.Startup, true),
        new("VALVE", "VALVE OPEN", PermissivePhase.Startup, false),
        new("RUN", "RUN CONDITION", PermissivePhase.Running, true)
    })
};
permissives.Filter = PermissiveFilter.Attention;
if (permissives.Summary.State != PermissiveSummaryState.Blocked || permissives.Summary.RequiredCount != 2 || permissives.Rows.Count != 1) return 30;
permissives.Phase = PermissivePhase.Running;
if (permissives.Summary.State != PermissiveSummaryState.Satisfied || permissives.Rows.Count != 0) return 31;
Console.WriteLine("M10C PUBLIC API SMOKE PASSED: PermissivePanel");
var counterData = new CounterSnapshot(new CounterReading(9007199254740993m), new CounterReading(123m));
var counter = new CounterDisplay { Data = counterData, Digits = 16, Presentation = CounterPresentation.SevenSegment };
if (counter.DisplayText != "9007199254740993" || counter.State != CounterDisplayState.Numeric) return 32;
counter.Channel = CounterChannel.Partial;
counter.IsResetEnabled = true;
counter.IsResetAuthorized = true;
var resetRequests = 0;
counter.ResetRequested += (_, _) => resetRequests++;
if (!counter.TryRequestReset() || resetRequests != 1 || !ReferenceEquals(counterData, counter.Data)) return 33;
counter.Data = counterData with { Partial = new CounterReading(0m) };
if (counter.DisplayText != "0000000000000000") return 34;
Console.WriteLine("M10D PUBLIC API SMOKE PASSED: CounterDisplay");

var analysis = new AnalysisChart
{
    Data = new AnalysisChartData(new AnalysisChannelSource[]
    {
        new("PV", "PRESSURE", "bar", new MicrosecondSignalSample[] { new(0, 2), new(100, 9) })
    }),
    IsNavigationEnabled = true
};
analysis.FitData();
if (!analysis.Focusable || analysis.Window != new AnalysisChartWindow(0, 100)) return 35;
analysis.Zoom(.5);
if (analysis.Window != new AnalysisChartWindow(25, 75)) return 36;
analysis.Pan(100);
if (analysis.Window != new AnalysisChartWindow(50, 100)) return 37;
Console.WriteLine("M10E3 PUBLIC API SMOKE PASSED: AnalysisChart");
analysis.FitData();
analysis.SetCursors(0, 100);
var measurement = analysis.Measurements.Channels[0];
if (measurement.DeltaValue != 7 || measurement.SampleDeltaMicroseconds != 100m || analysis.Measurements.Cursors.DeltaMicroseconds != 100m) return 38;
analysis.SetCursors(50, 100);
if (analysis.Measurements.Channels[0].A.SampleMicroseconds != 0) return 39;
Console.WriteLine("M10E4 PUBLIC API SMOKE PASSED: AnalysisChart A/B");

var pid = new PidFaceplate
{
    Configuration = new PidFaceplateConfiguration(new(-50, 150), new(0, 100), "°C", "%"),
    Data = new PidSnapshot(new(65.2), new(70), new(42.8), new(PidOperatingMode.Automatic))
};
if (!pid.AutomaticOn || pid.ManualOn || pid.CascadeOn || pid.ProcessNumber != "65.2" || pid.SummaryColor != LedDisplayColor.Green) return 40;
pid.Data = pid.Data with { Mode = new(PidOperatingMode.Manual, SignalQuality.Uncertain), Output = new(null) };
if (pid.ManualOn || pid.AutomaticOn || pid.CascadeOn || !pid.OutputHasDiagnostic || pid.SummaryText != "MODE UNKNOWN") return 41;
Console.WriteLine("M10F2 PUBLIC API SMOKE PASSED: PidFaceplate");
pid.Data = new PidSnapshot(new(65.2), new(70), new(42.8), new(PidOperatingMode.Automatic), new(true, true, PidAllowedModes.All));
pid.IsCommandEnabled = true;
pid.CommandRequested += (_, _) => { };
if (!pid.TryRequestMode(PidOperatingMode.Manual) || !pid.AutomaticOn || pid.ManualOn || pid.CommandProgress.Outcome != PidCommandOutcome.Pending) return 42;
if (!pid.ResolveRequest(pid.CommandProgress.Request!.Id, true) || !pid.AutomaticOn || pid.CommandProgress.Outcome != PidCommandOutcome.Accepted) return 43;
Console.WriteLine("M10F3 PUBLIC API SMOKE PASSED: PID request/feedback separation");
var pidFeedback = pid.Data;
var pidProgress = pid.CommandProgress;
pid.HistoryData = analysis.Data; // PV channel, immutable source; no copy or sampling.
pid.HistoryWindow = new(0, 100);
pid.PermissiveData = permissives.Data;
pid.PermissivePhase = PermissivePhase.Startup;
pid.ShowHistory = pid.ShowPermissives = true;
if (!ReferenceEquals(pid.HistoryData, analysis.Data) || !ReferenceEquals(pid.PermissiveData, permissives.Data) ||
    !ReferenceEquals(pidFeedback, pid.Data) || pidProgress != pid.CommandProgress || !pid.AutomaticOn) return 44;
Console.WriteLine("M10F4 PUBLIC API SMOKE PASSED: PID history and diagnostic separation");
if (pid.PendingTimeout != System.TimeSpan.Zero || !pid.TryRequestMode(PidOperatingMode.Manual)) return 48;
var cancelledPidId = pid.CommandProgress.Request!.Id;
if (!pid.CancelPendingRequest(cancelledPidId) || pid.CommandProgress.Outcome != PidCommandOutcome.NotConfirmed ||
    pid.ResolveRequest(cancelledPidId, true) || !ReferenceEquals(pidFeedback, pid.Data) || !pid.AutomaticOn || !pid.CanRequestManual) return 49;
Console.WriteLine("M12B6 PUBLIC API SMOKE PASSED: PID local cancellation");

var industrialKnob = new IndustrialKnob
{
    Value = 65, ShowFeedback = true, FeedbackValue = 58.4,
    OperatorMinimum = 10, OperatorMaximum = 90, IsCommandEnabled = true, RequireSet = true
};
var knobRequests = 0;
industrialKnob.ValueRequested += (_, _) => knobRequests++;
if (industrialKnob.FeedbackNumber != "58.4" || industrialKnob.TryRequestValue(95) || !industrialKnob.TryRequestValue(75)) return 45;
industrialKnob.FeedbackValue = 60;
if (industrialKnob.PreviewValue != 75 || !industrialKnob.TryConfirm() || knobRequests != 1 || industrialKnob.Value != 65) return 46;
industrialKnob.IsInterlocked = true;
if (industrialKnob.TryRequestValue(80) || industrialKnob.CanConfirm) return 47;
Console.WriteLine("M11A4 PUBLIC API SMOKE PASSED: IndustrialKnob");

// M13: use only the public package API. Detached and unauthorized controls
// cannot dispatch, even if a host supplies a command which is executable.
var confirmCommand = new ConfirmSmokeCommand();
var confirm = new CommandConfirmButton { Title = "PACKAGE REQUEST", Command = confirmCommand };
if (confirm.IsAuthorized || confirm.IsInterlocked || confirm.State != CommandConfirmState.Unavailable ||
    confirm.CanArm || confirm.CanExecuteConfirmation || confirm.ConfirmationTimeout != TimeSpan.FromSeconds(10)) return 99;
confirm.CommandParameter = "PUMP A";
confirm.ConfirmationTimeout = TimeSpan.FromSeconds(5);
confirm.IsAuthorized = true;
if (confirm.State != CommandConfirmState.Unavailable || confirm.CanArm || confirm.CanExecuteConfirmation) return 100;
confirm.IsInterlocked = true;
if (confirm.StatusText != "BLOCKED" || confirm.CanArm || confirm.CanExecuteConfirmation) return 101;
confirm.CancelConfirmation();
confirm.IsInterlocked = false;
confirm.IsAuthorized = false;
confirm.Command = null;
if (confirmCommand.Invocations != 0 || confirmCommand.Subscribers != 0 ||
    confirm.State != CommandConfirmState.Unavailable || confirm.StatusText != "UNAVAILABLE") return 102;
Console.WriteLine("M13C2 PUBLIC API SMOKE PASSED: CommandConfirmButton");

// M14: public contracts and detached fail-closed behavior, no process feedback mutation.
var keyCommand = new ConfirmSmokeCommand();
var keyConfiguration = new KeySwitchConfiguration(new KeySwitchPosition[]
    { new("LOCAL", true), new("MAINT", false), new("REMOTE", false) });
var keyObservation = new KeySwitchObservation(0, SignalQuality.Good, KeyPresence.Inserted, SignalQuality.Good);
var keyContext = new object();
var keySelector = new KeySwitch { Title = "PACKAGE MODE", Configuration = keyConfiguration, RequestCommand = keyCommand };
if (keySelector.IsAuthorized || keySelector.IsKeyRemovalAuthorized || keySelector.AllowedPositionsMask != 0 ||
    keySelector.Observation != KeySwitchObservation.Empty || keySelector.AvailablePositionsMask != 0 || keySelector.CanRemoveKey) return 103;
keySelector.Observation = keyObservation;
if (keySelector.SelectedLabel != "LOCAL" || keySelector.StatusText != "NO AUTH") return 104;
keySelector.IsAuthorized = true; keySelector.AllowedPositionsMask = 7; keySelector.IsKeyRemovalAuthorized = true;
keySelector.RequestContext = keyContext; keySelector.RefreshRequestAvailability();
if (keySelector.StatusText != "UNAVAILABLE" || keySelector.CanRemoveKey || keySelector.AvailablePositionsMask != 0 || keySelector.Observation != keyObservation) return 105;
keySelector.IsInterlocked = true;
if (keySelector.StatusText != "BLOCKED" || keySelector.SelectedLabel != "LOCAL" || keySelector.CanRemoveKey) return 106;
var keyRequest = new KeySwitchRequest(KeySwitchRequestKind.RemoveKey, 0, null, keyConfiguration, keyContext);
if (keyRequest.Destination != null || keyRequest.ObservedPosition != 0 || !ReferenceEquals(keyRequest.Configuration, keyConfiguration) || !ReferenceEquals(keyRequest.Context, keyContext)) return 107;
keySelector.IsInterlocked = false;
keySelector.Observation = keyObservation with { Presence = KeyPresence.Absent };
if (keySelector.StatusText != "KEY OUT" || keySelector.CanRemoveKey || keySelector.SelectedLabel != "LOCAL") return 108;
keySelector.RequestCommand = null;
if (keyCommand.Invocations != 0 || keyCommand.Subscribers != 0 || keySelector.AvailablePositionsMask != 0) return 109;
Console.WriteLine("M14C2 PUBLIC API SMOKE PASSED: KeySwitch");

// M15: consume only the public package API, with immutable observations.
var tower = new StackLight();
if (tower.EnableAnimation || !tower.ShowLegend || tower.Focusable || tower.IsHitTestVisible ||
    tower.Orientation != Avalonia.Layout.Orientation.Vertical || tower.Modules.Modules.Count != 1 ||
    tower.Modules.Modules[0].Quality != SignalQuality.Unavailable) return 110;
var lenses = new StackLightModule[] {
    new("trip", "TRIP", IndustrialLampColor.Red, StackLightMode.FlashFast, SignalQuality.Good),
    new("warn", "WARN", IndustrialLampColor.Amber, StackLightMode.FlashSlow, SignalQuality.Good),
    new("run", "RUN", IndustrialLampColor.Green, StackLightMode.Steady, SignalQuality.Good) };
var towerSnapshot = new StackLightSnapshot(lenses);
lenses[0] = lenses[1]; // Snapshot owns its ordered copy.
tower.Title = "PACKAGE TOWER"; tower.Modules = towerSnapshot;
if (!ReferenceEquals(tower.Modules, towerSnapshot) || tower.Modules.Modules[0].Id != "trip" ||
    tower.Modules.Modules[0].Mode != StackLightMode.FlashFast || tower.StatusSummary != towerSnapshot.StatusSummary) return 111;
var towerSummary = tower.StatusSummary;
tower.EnableAnimation = true; tower.ShowLegend = false; tower.Orientation = Avalonia.Layout.Orientation.Horizontal;
if (tower.StatusSummary != towerSummary || !ReferenceEquals(tower.Modules, towerSnapshot)) return 112;
tower.Modules = StackLightSnapshot.Default;
if (tower.StatusSummary == towerSummary || tower.Modules.Modules.Count != 1) return 113;
Console.WriteLine("M15C2 PUBLIC API SMOKE PASSED: StackLight");

// M16: public passive API, independent observations and display-only settings.
var equipment = new EquipmentIndicator();
if (equipment.Focusable || equipment.IsHitTestVisible || !equipment.ShowSpeed ||
    equipment.Kind != EquipmentKind.Motor || !ReferenceEquals(equipment.Snapshot, EquipmentSnapshot.Default) ||
    equipment.Snapshot.State != EquipmentState.Unknown || equipment.Snapshot.SpeedRpm != null ||
    equipment.StatusSummary != equipment.Snapshot.StatusSummary) return 114;
var zeroObservation = new EquipmentSnapshot(EquipmentState.Fault, SignalQuality.Good, 0, SignalQuality.Good);
equipment.Title = "PACKAGE PUMP"; equipment.Kind = EquipmentKind.Pump; equipment.Snapshot = zeroObservation;
if (!ReferenceEquals(equipment.Snapshot, zeroObservation) || equipment.Snapshot.SpeedRpm != 0 ||
    equipment.StatusSummary != zeroObservation.StatusSummary || !equipment.StatusSummary.Contains("SPEED: 0 rpm;")) return 115;
var zeroSummary = equipment.StatusSummary;
equipment.ShowSpeed = false; equipment.IsEnabled = false; equipment.Kind = EquipmentKind.Fan;
if (equipment.StatusSummary != zeroSummary || !ReferenceEquals(equipment.Snapshot, zeroObservation)) return 116;
var missingObservation = new EquipmentSnapshot(EquipmentState.Running, SignalQuality.Uncertain, null, SignalQuality.Good);
equipment.Snapshot = missingObservation;
if (equipment.Snapshot.State != EquipmentState.Running || equipment.Snapshot.StateQuality != SignalQuality.Uncertain ||
    equipment.Snapshot.SpeedQuality != SignalQuality.Good || equipment.Snapshot.SpeedRpm != null ||
    equipment.StatusSummary == zeroSummary || equipment.StatusSummary != missingObservation.StatusSummary ||
    !equipment.StatusSummary.Contains("SPEED: UNAVAILABLE;")) return 117;
var overflowObservation = new EquipmentSnapshot(EquipmentState.Stopped, SignalQuality.Good, 100000, SignalQuality.Good);
equipment.Snapshot = overflowObservation;
if (equipment.Snapshot.SpeedRpm != 100000 || equipment.StatusSummary != overflowObservation.StatusSummary ||
    !equipment.StatusSummary.Contains("OVERFLOW") || !equipment.StatusSummary.Contains("100000 rpm")) return 118;
Console.WriteLine("M16C2 PUBLIC API SMOKE PASSED: EquipmentIndicator");

// CRT11: exercise only public API of the packaged assembly, without any demo reference.
var crt = new CrtTerminal { Title = "PACKAGE CRT" };
var otherCrt = new CrtTerminal();
if (ReferenceEquals(crt.Buffer, otherCrt.Buffer) || crt.Optics != CrtOptics.Fast() ||
    crt.InputEnabled || crt.EnableAnimations || !crt.IsPowered || !crt.ShowCursor) return 170;
crt.Buffer.Write("0808\u256c", CrtCellAttributes.Intense);
var crtSnapshot = crt.Buffer.GetViewportSnapshot();
if (crtSnapshot[4, 0].Character != '\u256c' || !crt.AccessibleText.StartsWith("0808\u256c", StringComparison.Ordinal)) return 171;
crt.Buffer.WriteLine("");
for (int i = 0; i < 30; i++) crt.Buffer.WriteLine($"ROW {i:D2}");
if (crt.Buffer.HistoryCount != 2 || crt.Buffer.CursorRow != 29 || crtSnapshot[0, 0].Character != '0') return 172;
crt.ScrollTo(1);
var crtHistory = crt.AccessibleText;
crt.Buffer.WriteLine("NEXT");
if (crt.Offset != 2 || crt.AccessibleText != crtHistory) return 173;
crt.Optics = CrtOptics.Vignetted(CrtPhosphor.Amber);
crt.IsPowered = false;
if (crt.AccessibleText != crtHistory || crt.Optics.Scanline != .4 || otherCrt.Buffer.Revision != 0) return 174;
crt.Buffer.Reset();
if (crt.Offset != 0 || crt.Buffer.HistoryCount != 0 || crt.AccessibleText.Length != 2429) return 175;
Console.WriteLine("CRT11 PUBLIC API SMOKE PASSED: CrtTerminal");


Console.WriteLine(
    "PACKAGE CONSUMER PASSED: " +
    IndustrialControlsRelease.Version);

return 0;

sealed class ConfirmSmokeCommand : System.Windows.Input.ICommand
{
    public int Invocations { get; private set; }
    public int Subscribers { get; private set; }
    public event EventHandler? CanExecuteChanged
    {
        add { Subscribers++; }
        remove { Subscribers--; }
    }
    public bool CanExecute(object? parameter) => true;
    public void Execute(object? parameter) => Invocations++;
}
"@

Set-Content `
    -LiteralPath $smokeProject `
    -Value $projectSource `
    -Encoding UTF8

Set-Content `
    -LiteralPath $nugetConfig `
    -Value $configSource `
    -Encoding UTF8

Set-Content `
    -LiteralPath $programPath `
    -Value $programSource `
    -Encoding UTF8

Invoke-DotNet -Arguments @(
    'restore',
    $smokeProject,
    '--configfile',
    $nugetConfig,
    '--packages',
    $packagesCache
)

Invoke-DotNet -Arguments @(
    'build',
    $smokeProject,
    '-c',
    'Release',
    '--no-restore'
)

Invoke-DotNet -Arguments @(
    'run',
    '--project',
    $smokeProject,
    '-c',
    'Release',
    '--no-build'
)
