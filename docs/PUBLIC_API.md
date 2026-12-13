# Public API contract

## Release candidate

Version: `1.2.0-dev.1` (M12A6; A1–A3 targeted PASS reported, A4–A6 pending; historical M11A5C gate reported passed by user)

The following control families are release-gated:

1. Panel and framing controls
2. Lamps and illuminated commands
3. LED displays and annunciators
4. Gauges
5. Operator controls
6. Trends and screens
7. Alarm indicators
8. Static placards and data plates
9. Process and architecture diagrams (`IndustrialDiagram`, `Diagrams` model)

The [process-diagram guide](PROCESS_DIAGRAM.md) documents the scene model,
external alarm state, viewport APIs, custom symbols and versioned persistence.

## M12 approved consolidation constraints (planned, not implemented)

Preserve legacy control types and slider `DeferOperatorCommit=false`. AlarmAnnunciator and BacklitAlarmIndicator retain distinct public identities while sharing internal behavior. OscilloscopeDisplay requires real timebase and trigger with an explicitly documented legacy path. Do not silently remove public properties, change command semantics or replace bindings. Record observable corrections, compatible extensions and incompatible changes separately; explicit approval for incompatibilities. See [M12 audit decisions](M12_AUDIT_DECISIONS.md).


## IndustrialLamp M12A1 (validation pending)

`Fault` and `Unavailable` override lens opacity and add permanent distinct vector marks independently of `IsOn`, without writing process inputs. `Fault` is deliberately not a blinking ON lamp. `BlinkingSlow`/`BlinkingFast` keep their existing cadences and attachment behavior. `GlowIntensity` retains [0,1] and default 0.85; only the mapping below nominal glow changes. `EffectiveOpacity` is an observable visual output and may differ at low glow and Fault. Existing public names, defaults, types and colors unchanged.

## Compatibility policy

For stable `1.x` releases:

- existing public types will not be removed;
- existing public properties and methods will not be renamed;
- new optional properties may be added;
- visual corrections may be delivered without changing behavior;
- breaking changes require a new major version.

## Implementation renderers

Types ending in `Dial` are rendering helpers. They remain public in the first release candidate for XAML compatibility, but applications should use their corresponding high-level controls.

## Theme contract

The supported theme entry point is:

```csharp
IndustrialControls.Avalonia.Themes.IndustrialControlsTheme
```

Resource URI:

```text
avares://IndustrialControls.Avalonia/Themes/IndustrialControlsTheme.axaml
```


## High-frequency time-series API

The existing name-based overload remains supported:

```csharp
trend.AddSample("POWER", time, value);
```

For acquisition loops, applications may retain the series handle:

```csharp
var power = trend.AddSeries("POWER", "MWe", Colors.Green);
trend.AddSample(power, time, value);
```

The direct overload is additive and does not change the existing API contract.


## Legacy annunciator priority

`AlarmAnnunciator` exposes both:

- `PriorityColor`, a dispatcher-independent `Color`;
- `PriorityBrush`, the brush consumed by the Industrial90 template.

Use `PriorityColor` in tests and non-rendering logic.


## Shared instrument and operator contracts (RC6 through M10G)

### Numeric readings

`GaugeBase` keeps the supplied `Value`. A non-finite reading or evaluated
deviation, or a scale without a finite positive span, yields
`GaugeStatus.Unavailable` and a dash (—) instead of a numeric readout.
`NormalizedValue` and `Percentage` fall back to zero for invalid numerical inputs or scale.
M12A6: `HasReading` is a read-only direct property, true only when the host marks `IsAvailable` true and the value/evaluated quantity and scale are valid. Finite out-of-range readings remain available. When `IsAvailable=false`, the raw value, deviation and valid numerical projections remain intact, but `FormattedValue` and `FormattedDeviation` return —, and Industrial90 hides live needle/fill. Check `HasReading` in custom templates; no implicit last-known display. `RadialGaugeDial.IsAvailable` (default true) allows standalone dial consumers to hide the needle. GaugeBase `IsAvailable` default stays true; the host must set availability explicitly. Finite readings outside a valid scale still produce `OutOfRange`.

`RotaryKnob.TrySetValue` rejects non-finite requests and invalid scales
without changing the current value. Finite requests on a valid scale retain
the existing clamping behavior.

### Operator actions

The push button, toggle, rocker, knob, selector and spring-return switch
reject operator actions while interlocked or effectively disabled, including
through a parent. Buttons also check the associated command and parameter, including calls before attachment or after leaving the logical tree.
Host property updates remain possible while input is blocked.

`SpringReturnSwitch` returns to center on release of the initiating key or
pointer, lost focus, lost pointer capture, interlock, disable or visual
detachment. A second key cannot take over a held action.

### Animation lifetime

The marquee, lamp, backlit alarm and annunciator stop their animation
timers when detached from the visual tree. On attachment they resume
according to the current running, blinking or alarm state.

### DeviationGauge

- `Deviation`: raw `Value - Setpoint`;
- `EffectiveDeviation`: deadband-adjusted value used by scale and thresholds.
- M12A5: signed bar fills between normalized zero and effective deviation; `FormattedDeviation` remains raw. The deadband is clipped to the scale; a chevron marks effective overflow. A valid scale excluding zero retains its numeric contract but displays ZERO OUTSIDE SCALE instead of a misleading bar. Invalid scale / unavailable data have no fill. `DeviationGaugeDial` is a passive template renderer, not a catalog instrument; the existing gauge API is unchanged. M12A6 masks the raw formatted deviation when unavailable; raw numeric data are retained.

### AlarmAnnunciator

Both alarm families keep a returned, unacknowledged alarm pending if latching
is switched off after return. It clears on acknowledgement. A returned alarm
that was already acknowledged clears when latching is switched off.
`BacklitAlarmIndicator.Acknowledge()` and `AlarmAnnunciator.TryAcknowledge()`
return true only for a new acknowledgement. `AlarmIndicatorPanel.AcknowledgeAll()`
counts these transitions.

- `HasLatchedAlarm`;
- `VisualState`;
- `TryAcknowledge()`;
- `TryReset()`.

### IlluminatedPushButton

- `IsInterlocked`;
- `InterlockReason`;
- `CanInvoke`;
- `StatusText`;
- `TryInvoke()`.


## Reactive summary properties

`AlarmIndicatorPanel` exposes observable direct properties:

- `ActiveConditionCount`;
- `LatchedAlarmCount`;
- `UnacknowledgedCount`.

Bindings update when indicators are added, removed, activated, acknowledged,
returned or reset.


## Stable 1.0 API decisions

### StripChartRecorder

The visible time scale is controlled by:

- `TimeWindowSeconds`;
- `MajorGridSeconds`.

M9I1 replaces the internal periodic decimator with M4 first/min/max/last
per column and quality run. No new public properties, no acquisition or
capacity changes. `GetRenderDiagnostics` is internal and accepts optional
render scaling for deterministic tests; rendering uses the hosting TopLevel
scale. The existing per-series quality is retained; invalid samples break
paths, and an accepted backwards timestamp starts a new path rather than
sorting the history.

M9I2 adds optional `RejectOutOfOrderSamples` (bool, false) and
`MaximumGapSeconds` (double?, null; positive finite when set). New APIs:

```csharp
bool AddSampleMicroseconds(SignalTraceSeries series, long timestampMicroseconds,
    double value, SignalQuality quality = SignalQuality.Good);
StripChartBatchResult AddSamples(SignalTraceSeries series,
    ReadOnlySpan<SignalSample> samples, bool allowNonFiniteDropouts = false);
StripChartBatchResult AddSamplesMicroseconds(SignalTraceSeries series,
    ReadOnlySpan<MicrosecondSignalSample> samples, bool allowNonFiniteDropouts = false);
StripChartSeriesCoverage? GetSeriesCoverage(SignalTraceSeries series);
```

`MicrosecondSignalSample(long TimestampMicroseconds, double Value,
SignalQuality Quality = Good)` uses a host-defined shared origin, inclusive
range ±`MaxAbsoluteTimestampMicroseconds` (2^51). Internally normalized to
seconds, not stored as long. Adjacent integer microseconds remain distinct
within that range. Legacy `SignalSample` retains its existing three fields.
Batches validate all input before mutation and reject decreasing timestamps
relative to the latest acquired sample in the same series. Equal timestamps
are allowed. The legacy `AddSample` only rejects regressions when
`RejectOutOfOrderSamples` is true; enabling it does not repair earlier data.
New integer single calls always use the stricter batch contract.

`StripChartBatchResult` has Status, IsAccepted, AcceptedCount, EvictedCount
(long), RetainedCount and RejectedIndex (-1 for success or non-indexed
failure). Status: Accepted, Paused, UnknownSeries, InvalidTimestamp,
InvalidValue, InvalidQuality, OutOfOrder. Rejected blocks do not change the
history or clock; accepted empty blocks are no-ops when running. EvictedCount
counts previous and incoming samples displaced by capacity, not rejections.
Coverage returns retained count and nullable minimum/maximum acquisition time,
including dropout markers; null for an unregistered handle. SpanSeconds is
zero for an empty history. It is not a continuous-coverage metric.

`allowNonFiniteDropouts` is batch-only opt-in for Bad/Unavailable payloads
(NaN or infinity). Timestamp must always be finite. Legacy rejects all
nonfinite values. MaximumGapSeconds breaks paths only for adjacent valid,
visible samples with a strictly larger binary64 seconds interval. No synthetic
interpolation or placeholder samples are inserted. Internal diagnostics
TemporalBreakCount counts timestamp regressions and configured gaps separately
from QualityBreakCount. All acquisition calls are synchronous, UI-thread only;
caller must not mutate supplied spans during the call. No thread-safe queue.

M9I3 (candidate) adds:

| Property | Type | Default |
|---|---|---|
| `ShowAxes` | bool | true |
| `AdaptiveGrid` | bool | false |
| `TimeLabelMode` | StripChartTimeLabelMode | Relative |
| `AutoScaleHoldSeconds` | double | 0 |

`ShowGrid`, `ShowLegend`, `ShowAxes` are independent; compact layouts can omit
labels and legend. TimeLabelMode.Relative uses seconds relative to the right
edge; AcquisitionSeconds uses seconds from the common host-defined origin.
`MajorGridSeconds` must be positive finite; requested manual grid may be
coarsened by integer multiples for readability. Adaptive grid uses nice 1/2/5
steps. The vertical scale is shared, with no automatic unit conversion.
`GetEffectiveRange()` is now virtual on TimeSeriesControlBase; only the
recorder overrides it. AutoScale=true uses finite Good/Uncertain samples of
visible series within the inclusive window. The optional hold expands to the
union immediately and contracts after observed acquisition-time delay. It is
updated on GetEffectiveRange/render, not every incoming sample; no timer.
Zero hold disables stabilization. Configuration/visibility/clear reset hold.
Empty-window target is the configured range (subject to hold if enabled).
TrendChart and OscilloscopeDisplay retain existing behavior.

The earlier release-candidate-only `PaperSpeed` property was removed because it
did not affect rendering and could mislead applications into assuming a
physical millimetre-to-time conversion.

### Bistable switches

`IndustrialToggleSwitch` and `IndustrialRockerSwitch` retain their existing
public properties and methods. Their shared state, interlock and deterministic
toggle behavior is implemented by an internal helper and does not add a new
public base class.

### Automation IDs

Explicit local values and bindings override generated automation metadata.
Assign a unique ID when multiple controls share a label or when the label changes.

Automation IDs use the configured control prefix plus a normalized
alphanumeric name. Repeated separators are collapsed, leading and trailing
separators are discarded, and names without alphanumeric characters use the
stable `Control` fallback.


## SevenSegmentDisplay — M9B accepted additions (unreleased)

`ShowInactiveSegments` (bool), `SegmentThickness` (double 0.10–0.25),
`SegmentSlant` (double 0–0.25), `LimitToDigits` (bool, false by default),
`AccessibleReadout` (read-only string). Existing `Text`, numeric formatting
and inherited properties remain available. Limit counts sign and decimal
separator, not the unit. `SevenSegmentDial` follows the implementation
renderer convention; application code should use `SevenSegmentDisplay`.

## TankDisplay — M9C (unreleased)

Passive level indication. Styled properties: `Minimum`, `Maximum`, `Value`,
`Quality`, `Thresholds` (`TankThresholds?`), `Title`, `Unit`, `DecimalPlaces`,
`Shape`, `Material`, `AspectRatio`, `CornerFraction`, `FillBrush`.
Read-only observable properties: `Reading` (`TankReading`), `NormalizedLevel`,
`LevelState`, `FormattedValue`, `StatusText`, `StatusBrush`.
`NormalizedLevel` is 0–1 or NaN when no drawable measurement exists.
`TankDial` is a template renderer. See M9_INSTRUMENTS.md for alarm and quality semantics.

## ValveIndicator — M9D (unreleased)

Inputs: Title, Kind (Gate/Ball/Butterfly/Control), State (Unknown/Closed/Open/Transit/Fault), StateQuality, Position (percent, NaN default), PositionQuality, Orientation (Horizontal/Vertical), ShowPipes, ShowActuator, ShowPosition (all true), DecimalPlaces (1, 0–6), CheckEndPositions (false), EndpointTolerance (1, [0,50)). Read-only Reading, StatusText, PositionText, PositionStatusText, StatusBrush. ValveReading preserves the reported inputs; DisplayState and NormalizedPosition are derived. No command API; does not modify incoming values. ValveDial is a rendering helper.

## LevelMeter — M9E (unreleased)

Passive `LevelMeter`: `Title`, `Minimum`, `Maximum`, `WarningThreshold`,
`ErrorThreshold` (NaN disables), `Unit`, `DecimalPlaces`, `Orientation`,
`MeterStyle` (Segmented/Continuous), `SegmentCount`, `ShowInactiveSegments`,
`ShowPeak`, `PeakHoldSeconds`, `PeakDecayPerSecond`, `Channels`
(`LevelMeterChannelCollection?`, instance-local by default). `LevelMeterChannel`
exposes styled Label, Value, Quality. `Readings` is an observable read-only
snapshot of LevelMeterReading, with nullable Fraction and PeakFraction.
`AdvanceTime(TimeSpan)` is deterministic when detached; attached meters use
a dispatcher clock. No operator input. LevelMeterDial is a template renderer.


## IndustrialSwitch — M9F (unreleased)

`IndustrialSwitch : TemplatedControl`: `Title`, `Kind` (Lever/Rocker),
`PositionCount` (2/3), `Position` (Off/Center/On, TwoWay), `Orientation`
(Vertical/Horizontal), `OffCaption`, `CenterCaption`, `OnCaption`, `HasGuard`,
`IsGuardOpen` (TwoWay), `IsInterlocked`, `InterlockReason`, `IsReadOnly`,
`ShowLamp`, `IsLampOn`, `LampColor` (IndustrialLampColor).
Read-only: `CanSelectPosition`, `CanMoveGuard`, `HasCenterPosition`,
`IsPositionValid`, `StateText`, `StatusText`, `GuardText`, `LampText`.
`TrySelect`, `TrySelectNext`, `TrySelectPrevious`, `TrySetGuardOpen` return true
only on effective change. `SelectionCommitted` provides Previous/Position,
only from selection API. Programmatic updates are not operator commits.
Center with count 2 remains invalid until explicitly changed. Template parts
PART_Off, PART_Center, PART_On, PART_Guard are native Buttons.
`IndustrialSwitchDial` is a rendering helper, not a command surface.

## ThumbwheelSwitch — M9G (unreleased)

`ThumbwheelSwitch : TemplatedControl`. Styled properties: `Title` (THUMBWHEEL
SWITCH), `Value` (decimal, 0, TwoWay), `Digits` (4, range 1–9), `DecimalPlaces`
(1, range 0–8 and strictly less than Digits), `AllowNegative` (false),
`Minimum`/`Maximum` (nullable decimal, null = representable bound), `Unit`
(empty), `CommitMode` (`ThumbwheelCommitMode.Explicit`, or Immediate),
`IsReadOnly`, `IsInterlocked` (false), `InterlockReason`.
Read-only observable properties: `PendingValue`, `IsDirty`, `CanEdit`,
`CanCommit`, `CanCancel`, `IsExplicit`, `DisplayText`, `CommittedText`,
`StatusText`, `SelectedDigit`.

Operator methods: `TrySelectDigit(int index)`, `TrySetDigit(int index, int digit)`,
`TryStepDigit(int index, int direction)` (±1 magnitude), `TryToggleSign()`,
`TryCommit()`, `CancelEdit()`; bool return, zero-based left-to-right indices.
No carry, wrap, implicit rounding or negative zero. Pending edits in Explicit
may temporarily exceed operator limits but cannot be committed. Immediate
rejects such edits. Unrepresentable values are kept unchanged and block edits.
`ValueCommitted` emits `ThumbwheelValueCommittedEventArgs` with `Previous`
and `Value` decimal after a changed local operator commit only. Not a PLC ACK.
Effective host value/configuration/gate changes discard pending edits.
`PART_Wheels` is a dedicated StackPanel generated by the control, with
`PART_Apply` and `PART_Cancel` native buttons. Missing parts do not remove
programmatic operator methods; runtime custom-template validation pending.


## IndustrialSlider — M9H1–H3 (unreleased)

The existing Slider-derived type and Value property remain the setpoint.
Optional styled properties: ShowFeedback (false), FeedbackValue (double?,
null), FeedbackQuality (Good), DeviationThreshold (double?, null), ShowScale
(false), ScaleDivisions (4, range 1–20), IsReadOnly (false). Vertical orientation
and direction reversal use the inherited properties. Derived read-only
properties: FeedbackReading, FeedbackText, FeedbackStatusText,
ShowInstrumentScale, ShowLegacyEndpoints. The immutable reading has State,
RawValue, NormalizedSetpoint, NormalizedFeedback and AbsoluteDeviation.
Delta is an absolute engineering-unit difference, not percent of span.
Deviation is strictly greater than the optional threshold; unreliable signals
never assert deviation. Bad/Unavailable do not render a PV mark. A finite
out-of-range PV remains numerically intact. `IsEnabled` is coerced while
interlocked/read-only; host base value must survive release. UI/binding tests
pending. M9H3 adds `DeferOperatorCommit` (bool, false), `OperatorMinimum` and
`OperatorMaximum` (double?, null). Any limit enables managed input even if
DeferOperatorCommit is false. Read-only `PreviewValue`, `HasManagedInput`,
`IsOperatorGestureActive`, `OperatorStatusText`. `ValueCommitted` event carries
PreviousValue, Value, Origin (Pointer, Keyboard, Automation, Explicit).
`TryCommitOperatorValue(double)` validates an exact request and returns true
only for an effective authorized local commit; `CancelOperatorGesture()` cancels.
Legacy pointer/key input remains live and does not emit ValueCommitted.
Managed pointer/key input stages until release; no live Value update. Optional
limits constrain only operator requests; invalid limits fail closed. Native
ValueChanged/TwoWay Value do not distinguish application and operator changes.
Use ValueCommitted for local command routing and validate again at the host.
See M9_INSTRUMENTS.md and DEMO_CATALOG.md for cancellation and validation scope.


### M9J2 contract clarifications (pending runtime validation)

- `TankDisplay.Quality` and `IndustrialSlider.FeedbackQuality` reject undefined enum values, consistent with ValveIndicator and LevelMeterChannel.
- `TimeWindowSeconds` on both temporal charts must be finite and positive.
- Switch and thumbwheel commit events require the effective value, current authorization and current domain after synchronous callbacks. Nested operator requests are rejected during commit. A rejected event does not roll back a local or bound value.
- Managed slider snap gestures cancel on observable tick mutation; non-notifying lists are compared with the gesture snapshot at update/release. UI thread only.

## M9J4A — dot matrix

`LedMatrixDisplay` and `LedMarqueeDisplay` retain the public API and default
properties. `MatrixSize` and `CharacterSpacing` now affect rendering. `LedMatrixDial`
is a public template renderer, not a new instrument family. See LED_MATRIX_FONT.md
for the repertoire, explicit fallback, bounded layout and 7×9 padded-cell contract.
Text and DisplayText remain unmodified; visual lowercase is mapped to uppercase.
SevenSegmentDisplay retains its dedicated template.

## M10A — BitFieldIndicator

See [M10_BIT_FIELD.md](M10_BIT_FIELD.md) for all styled and derived properties, exact unsigned semantics and validity. No write APIs.

## M10B1 — StateTimeline temporal model

Public immutable data contract (B1), extended by the passive renderer in B2.
`StateTimelineEvent`, `StateTimelineInterval`, `StateTimelineDuration`,
`StateTimelineChannelSnapshot` expose integer-microsecond history, clipped half-open
intervals and exact decimal durations. See [M10_STATE_TIMELINE.md](M10_STATE_TIMELINE.md).

## M10B2 — StateTimeline

`StateTimeline : Control`, styled Title, Data, Window, ShowGrid, ShowAxes, ShowTransitions, TimeLabelMode (existing StripChartTimeLabelMode). `SetWindow(long startMicroseconds, long endMicroseconds)` updates the viewport atomically. `StateTimelineData`, `StateTimelineWindow`, `StateTimelineStateDefinition`, `StateTimelineTone` define immutable data and palette. No input or timer. See M10_STATE_TIMELINE.md for full contract and limitations.

## M10B3 — StateTimeline navigation

Styled `IsNavigationEnabled` (false), `InspectionCursor` (nullable StateTimelineCursor); read-only direct `InspectionText`, `InspectedEvents`. Public `Zoom(double factor, double anchorFraction = .5)`, `Pan(long offsetMicroseconds)`, `GetInspection(StateTimelineCursor)`, `GetEventsInColumn(string,int,int)`, `GetVisibleDurations(string)`. See M10_STATE_TIMELINE.md for input, half-open semantics and limitations.

## M10B4 — StateTimeline performance

No new public API. Dense display may aggregate mixed columns when more than twice the column budget of intervals is visible; raw events, exact inspection and duration semantics remain unchanged.

## M10C — PermissivePanel

`PermissivePanel : TemplatedControl`: styled Title, Data (`PermissiveSnapshot`), Phase (`PermissivePhase`), Filter (`PermissiveFilter`); read-only direct Summary (`PermissiveSummary`), Rows (`IReadOnlyList<PermissiveReading>`), SummaryText, SummaryColor, DetailText. Immutable `PermissiveCondition` and `PermissiveSnapshot` capture host data. No command events. See M10_PERMISSIVE_PANEL.md for validation, priority, counts and diagnostic-only semantics.

## M10D — CounterDisplay

`CounterDisplay : TemplatedControl`: styled Title, Unit, Data (`CounterSnapshot`), Channel (`CounterChannel` Total/Partial), Presentation (`CounterPresentation` Drums/SevenSegment), Digits (1–16), DecimalPlaces (0–15, less than Digits), ShowLeadingZeros, LedColor, IsResetEnabled, IsResetAuthorized. Read-only direct State (`CounterDisplayState`), DisplayText, StatusText, ShowDrums, ShowSegments, ShowStatus, ShowReset, CanRequestReset, LedBrush. `TryRequestReset()` and `ResetRequested` (`CounterResetRequestedEventArgs.Observation`) dispatch a partial-reset request only. `CounterReading` (nullable decimal and quality), `CounterSnapshot` (Total/Partial, Empty, HoursFromElapsed). See M10_COUNTER_DISPLAY.md.

## M10E1–E2 — AnalysisChart data and index

`AnalysisChartData`, `AnalysisChannelSource`, `AnalysisChannelSnapshot`,
`AnalysisSampleRange`, `AnalysisRangeSummary`, `AnalysisQualityMask` expose
immutable offline samples, closed timestamp lookup, half-open index queries,
nearest original sample and exact extrema. `EstimateChannelPayloadBytes(int)`
preflights retained array element memory; cancellation is supported during
construction. No Avalonia control or navigation API yet. See M10_ANALYSIS_CHART.md.

## M10E3 — AnalysisChart

`AnalysisChart : Control`: styled `Title`, `Data`, `Window` (`AnalysisChartWindow` closed, positive span), `ShowGrid`, `ShowOverview`, `IsNavigationEnabled` (false). `SetWindow(long,long)`, `FitData()`, `Zoom(double factor,double anchorFraction=.5)`, `Pan(long offsetMicroseconds)`. Independent visible extrema scales; navigation clamped to acquisition extent. See M10_ANALYSIS_CHART.md.

## M10E4 — AnalysisChart measurements

`Cursors` (`AnalysisCursorPair`, nullable A/B microseconds), `Measurements` (`AnalysisMeasurementSnapshot`, read-only), `SetCursors(long?,long?)`, `MeasureCursors(AnalysisCursorPair)`. Snapshot exposes `Cursors`, `Channels`, `Summary`; `AnalysisChannelMeasurement` exposes `A`, `B`, `SampleDeltaMicroseconds`, `DeltaValue`, `DeltaStatus`, `DisplayText`. `AnalysisCursorReading` exposes requested/raw sample timestamp, signed offset, original index/sample, status and nullable usable value. Requested delta is `Cursors.DeltaMicroseconds`. See M10_ANALYSIS_CHART.md for exact gap and viewport rules.

## M10F1 — PidFaceplate domain model

`PidSnapshot`, `PidReading`, `PidModeReading`, `PidOperatingMode`, `PidControlLocation`, `PidOperatorAccess`, `PidAllowedModes`, `PidRange`, `PidFaceplateConfiguration`, `PidReadingView`, `PidReadingState`, `PidRequestStatus`. Public pure `PidFaceplateModel.Read`, `GetOperatorRange`, `AssessSetpoint`, `AssessOutput`, `AssessMode`. Feedback is immutable, commands are only assessed, no request dispatch or GUI yet. See [M10_PID_FACEPLATE.md](M10_PID_FACEPLATE.md).

## M10F2 — PidFaceplate

`PidFaceplate : TemplatedControl`, styled Title, Data, Configuration, Digits
(1–16 formatted characters), DecimalPlaces (0–8), ShowBars. Read-only direct
Process/Setpoint/Output{Number,Diagnostic,HasDiagnostic,Status}, ProcessUnit,
OutputUnit, ManualOn, AutomaticOn, CascadeOn, SummaryText, SummaryColor,
LocationText. Passive, no request events. `PidFaceplateBars` is a template
renderer with Data and Configuration; prefer PidFaceplate in applications.
See M10_PID_FACEPLATE.md.


## M10F3 — PidFaceplate requests

`PidFaceplate.IsCommandEnabled` (false), `CommandRequested` (PidCommandRequest), `CommandProgress` (PidCommandProgress), `TryRequestMode`, `TryRequestSetpoint`, `TryRequestOutput`, `ResolveRequest(Guid,bool)`. Read-only `CanRequestManual/Automatic/Cascade/Setpoint/Output`, `RequestText`, `RequestDetail`, `AttemptText`, `RequestColor`, `ShowRequestStatus`. Explicit correlated acknowledgement only; Data remains host-owned. See M10_PID_FACEPLATE.md.

## M10F4 — PidFaceplate diagnostics

Styled `ShowHistory`, `HistoryData` (AnalysisChartData, ordered PV/SP/OUT IDs, optional subsets), `HistoryWindow` (closed), `ShowPermissives`, `PermissiveData`, `PermissivePhase`, `PermissiveFilter`; read-only `HistoryTitle`, `PermissivesTitle`. Both sections opt-in and passive; no implicit change to Data, grants or command progress. See M10_PID_FACEPLATE.md.

## M10G cross-cutting regressions

The current source additionally tests cursor notifications, invalid slider operator
limits, real annunciator column layout and host-owned automation metadata.
Cursor bindings are refreshed following sample, series and time-window changes;
invalid slider limits cancel preview and block visible and automation commands.
See ACCESSIBILITY.md and M10_VALIDATION.md for the headless and desktop gates.

### IndustrialKnob (M11A5C, sviluppo validato secondo conferma utente)

Controllo passivo di default con `Value`, `Minimum`, `Maximum`, `StartAngle`, `Sweep`,
`Clockwise`, `DetentCount`, `KnobStyle`, `MajorDivisions`, `MinorDivisions`,
`ShowScaleLabels`, `ShowRing`, `ShowDisplay`, `Digits`, `DecimalPlaces`, `Title`
e `Unit`. Le proprietà di presentazione sono di sola lettura. A3: `IsCommandEnabled` (false), `RequireSet` (false), `SmallChange` (1), `LargeChange` (10); `PreviewValue`, `DialPresentation`, `CanConfirm`, `OperatorStatusText` di sola lettura. `ValueRequested` emette una richiesta, non modifica Value. `TryRequestValue(double)`, `TryConfirm()`, `CancelOperatorEdit()`; tutto sul thread UI. A4: `ShowFeedback` (false), `FeedbackValue` (null), `FeedbackQuality` e `ValueQuality` (Good), `OperatorMinimum` / `OperatorMaximum` (null = limite scala), `IsInterlocked` (false), `InterlockReason`. PV è diagnostico e non autorizza comandi; `FeedbackPresentation`, `FeedbackNumber`, `FeedbackDiagnostic`, `HasFeedbackDiagnostic`, `FeedbackStatusText`, `LimitsText` sono di sola lettura. Vedi
[M11_INDUSTRIAL_KNOB.md](M11_INDUSTRIAL_KNOB.md).

## M12A2 — Gauge thresholds

No public API changes. RadialGauge operating bands now follow GaugeBase threshold comparisons, including a single upper warning or caution threshold. NaN disables a threshold; warning takes precedence over caution. Inclusive boundary status is retained, even for an endpoint-only state without angular extent. Invalid engineering scales produce no bands. Runtime validation pending.

## M12A3 — Backlit alarm presentation

`EffectiveOpacity` applies to the illuminated lens only in Industrial90. `DisplayForegroundBrush` is derived from priority, visual state and blink phase; opaque contrasting ink preserves readability. No new or removed public members, no change to alarm transitions, timer intervals, ACK or reset. Custom templates must separate the lens from the legend and account for their own backing color.

## M12A4 — Indicator availability

InterlockIndicator retains its existing public members. Both count defaults change from 3 to -1 (missing), with -1 now accepted as a reset-to-missing sentinel. Values below -1 remain invalid. `IsAvailable` (`bool?`, styled, default null): false forces UNKNOWN; true confirms availability only when both counts are coherent; null allows legacy inference with positive Required. Zero required/zero satisfied requires true. `DisplayReason` and `LampState` are read-only presentation properties. UNKNOWN always yields IsPermitted=false. `Reason` is not overwritten. Host must supply coherent inputs and invalidate on loss of data; separate property changes are not atomic, and IsPermitted is not a safety authorization. SignalQualityIndicator default changes from Good to Unavailable, unrecognized enum values present as Unavailable; prior explicit quality mappings preserved.
