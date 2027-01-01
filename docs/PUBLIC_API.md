# Public API contract

> Baseline M15C2 (StackLight API e demo implementate, renderer R5/B1 protetti). Lo stato dei test e le prossime attività sono in [VALIDATION_STATUS.md](VALIDATION_STATUS.md) e [ROADMAP.md](ROADMAP.md).

## CrtTerminal (M17, CRT10)

`CrtTerminal` è pubblico e costruibile da C# e AXAML senza template aggiuntivo; è un Grid con faccia interna posseduta dal controllo, non un contenitore per contenuti host (non alterare `Children`). `IndustrialScreen` resta distinto. La superficie software già validata è il percorso effettivo unico, indipendente da SkSL. Il probe CRT05 resta nella demo; nessun nuovo backend o dipendenza, nessun effetto residuo CRT07/08. Nessuna pretesa di UI Automation nativa certificata.

| Membro pubblico | Contratto |
|---|---|
| `Title` | string, default `CRT-640 / INDUSTRIAL90` |
| `Optics` | `CrtOptics` immutabile, default `CrtOptics.Fast()` (verde, scanline .40, resto 0); `Vignetted()` opzionale |
| `InputEnabled` | false; abilita richieste host, non echo o comandi |
| `ScrollbackEnabled` | true, abilita la navigazione locale dello storico con rotella e tastiera anche in sola lettura |
| `ShowCursor` / `CursorBlink` | true / false |
| `EnableAnimations` / `ReduceMotion` | false / false; clock condiviso; riduzione movimento conserva testo |
| `IsPowered` | true; off ferma clock, rilascia risorse bitmap e conserva buffer |
| `Buffer` | `CrtTerminalBuffer` autonomo per istanza, sola lettura (identità stabile), nessuna sostituzione |
| `AccessibleText` / `Offset` | direct property in sola lettura, testo esatto del viewport e offset dallo storico; aggiornati anche detached |
| `Pending` | numero di caratteri in coda, lettura CLR |
| `ScrollTo(int)` | clamp a [0, HistoryCount]; 0 = live |
| `Typewrite(string)` / `CancelTyping()` | coda limitata a 4096 caratteri, semantica CRT09 invariata |
| `InputRequested` / `CellRequested` | `Action<string>` / `Action<int,int>`; richieste, non scritture implicite |

Con `ScrollbackEnabled` attivo e righe nello storico, la rotella sposta la vista di 3 righe e PagSu/PagGiù di 29. Fine torna alla vista corrente. Gli eventi che non spostano la vista restano disponibili al contenitore. Il terminale può ricevere il focus quando è disponibile lo storico oppure quando `InputEnabled` è attivo. Un valore locale o binding host di `Focusable` ha precedenza. La navigazione richiede alimentazione, visibilità effettiva, abilitazione e collegamento all'albero visivo.

Disattivare `ScrollbackEnabled` conserva la posizione e lascia disponibile `ScrollTo`. Per tornare alla vista corrente da codice usare `ScrollTo(0)`. Testo, Invio, Backspace, richieste di cella ed Esc per annullare la digitazione richiedono `InputEnabled`.

Le nove styled property sono OneWay per default. Il buffer è un modello pubblico separato, con `Write`, `WriteLine`, `MoveCursor`, `Clear`, `Reset`, capacità storia, snapshot immutabili e evento Changed sincrono post-commit. Tipi pubblici: `CrtTerminalBuffer`, `CrtBufferSnapshot`, `CrtBufferChangedEventArgs`, `CrtCell`, `CrtCellAttributes`, `CrtOptics`, `CrtPhosphor`. Renderer, face, clock e font rimangono interni. I buffer autonomi richiedono serializzazione da parte dell'owner; il buffer del controllo richiede il dispatcher UI (scritture e snapshot verificati prima dell'operazione). Il testo accessibile resta indipendente da fase e alimentazione; metadata generati a priorità Style preservano override host. Input richiede opt-in, attachment, visibilità effettiva, alimentazione e abilitazione; l'host resta responsabile di autorizzazione e modifica. Disabilitare input o controllo non altera le osservazioni.

```csharp
var terminal = new CrtTerminal { Title = "NODE 04" };
terminal.Buffer.WriteLine("SYSTEM ONLINE");
terminal.Optics = CrtOptics.Vignetted(CrtPhosphor.Amber);
```

```xml
<industrial:CrtTerminal Title="NODE 04" Optics="{Binding TerminalOptics}"
                        InputEnabled="False" ScrollbackEnabled="True" EnableAnimations="False" />
```

Il controllo non supporta parsing ANSI, shell, font host o rete. Non promette un backend GPU o una API TextPattern nativa; consumer CRT11 predisposto; FIX1 test e visivo OK riferiti, evidenza specifica consumer e UIA aperta. Vedere [piano CRT](CRT_TERMINAL_PLAN.md) e [registro](VALIDATION_STATUS.md).

## Release candidate

Version: `1.2.0-dev.1` (development candidate; M15B1 static approval reported by the user, M15C1 R2 test and visual PASS reported, B2 has no separate result; cumulative validation state in VALIDATION_STATUS.md; legacy public member signatures unchanged; new M13–M15 controls tracked below, intentional seven-segment text-rendering migration).

M12F1: flashing controls of the same interval on the same dispatcher share the phase; an attached control can join during the dim phase. Detached controls do not subscribe. Nominal intervals, alarm semantics and host feedback ownership remain unchanged. The PID timeout still uses its request TimeProvider. See [M12F1 shared clock](M12F1_SHARED_CLOCK.md).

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

## OscilloscopeDisplay M12E2 (acquisition contract)

See [M12E specification](M12E_OSCILLOSCOPE_SPEC.md). Additive API in the development candidate:

```csharp
scope.ConfigureTimedAcquisition(sampleRateHz: 1000);
scope.TimebaseMilliseconds = 10;
scope.AddTimedSample(1000, -0.2, SignalQuality.Good);
scope.AddTimedSamples(new[] { new ScopeSample(1001, 0.2, SignalQuality.Uncertain) });
```

`AcquisitionMode` (`ScopeAcquisitionMode`, read-only direct property, default `LegacySampleIndex`) and `SampleRateHz` (`double?`, read-only direct property, null in legacy) describe the session. ConfigureTimedAcquisition throws ArgumentOutOfRangeException for invalid rates or reciprocal; every successful call starts a new session even if unchanged. `UseLegacyAcquisition()` starts an empty legacy session. `ClearSamples()` preserves mode and rate. `ScopeSample(long Index, double Value, SignalQuality Quality)` is immutable. Timed add methods return false for wrong mode, nonfinite value, undefined quality, negative, duplicate or regressive index; batch validates all before any append and processes every valid sample in order, even beyond capacity. Empty timed batch succeeds without publication; null enumerable throws. Legacy AddSample returns false in timed mode, SetSamples throws InvalidOperationException. Both raw `Samples` and `TimedSamples` are live read-only views, the latter empty in legacy; no thread safety or mutation during enumeration is guaranteed. MaxSamples trims immediately; SampleCount and LastValue refer to raw acquisition. Legacy SetSamples still discards nonfinite input and retains latest finite values; implementation now stages in bounded storage, including self-view input. E2/E3 intentionally deferred drawing the timed trace. E4 implements the separate timed renderer. UI-dispatcher mutation only; batch staging memory O(block length).

## OscilloscopeDisplay M12E4 (presentation contract)

No new public API. Legacy remains the default and maps by index, labels SAMPLE INDEX / NO TIMEBASE, and shows a level reference rather than a synchronized trigger. Timed selects the immutable synchronized frame when available; otherwise Roll and Auto Filling/FreeRun/BufferInsufficient may show the live window; Normal/Single without frame remain blank. Explicit CONFIG INVALID for invalid vertical scale or timed configuration. Displayed frame and raw acquisition are distinct; HISTORY marks retained frames during rearm/wait/capture or blocked state, GAP/QUALITY are frame diagnostics. Global Bad/Unavailable (or undefined) hide traces, Uncertain colors them amber. Per-sample Bad/Unavailable break lines; Good/Uncertain transition segments are amber. True time/voltage clipping, bracket samples and overflow chevrons preserve scale; the trigger time marker uses captured PretriggerFraction, never the number of plotted points. `LastValue` and `SampleCount` remain live. Labels clip to bounds at small sizes. No timers or dependency changes. Runtime and actual raster validation pending E5.

## OscilloscopeDisplay M12E3 (trigger contract)

| Property / method | Contract |
|---|---|
| `TriggerMode` | `ScopeTriggerMode` styled property: Roll default, Auto, Normal, Single; invalid enum rejected. Timed only. |
| `TriggerEdge` | `ScopeTriggerEdge` styled property: Rising default or Falling; invalid enum rejected. |
| `PretriggerFraction` | `double`, styled, finite 0–1 inclusive, default 0.5. |
| `CaptureState` | `ScopeCaptureState` read-only direct property; state after last processed sample/batch or configuration action. |
| `CapturedFrame` | `ScopeTriggerFrame?` read-only direct property; last complete synchronized snapshot, or null. |
| `Arm()` / `Disarm()` | bool, only effective in Timed Single; true if applicable, false otherwise. Arm starts a fresh search, Disarm cancels pending capture; both retain any completed frame. |

`ScopeTriggerFrame` exposes `TriggerIndex` (first index of crossing pair), `TriggerFraction` (fraction of interval from that index), `TriggerLevel`, `TriggerEdge`, `PretriggerFraction`, `SampleRateHz`, `DurationSeconds`, `Samples` (immutable read-only collection including boundary samples), `HasGaps`, `HasNonGoodQuality`, and `TryGetFraction(long index, out double fraction)` for local horizontal mapping (may lie outside [0,1]; false for invalid or nonfinite result). These are historical acquisition values; `Samples`, `TimedSamples`, `LastValue` and `SampleCount` on the control remain live raw data. Scope keeps only one captured frame, including after Single freezes. A complete window means temporal coverage, not necessarily every sample present or Good.

Rising requires v0 < level <= v1; Falling requires v0 > level >= v1. Both endpoints must be consecutive Good with global Good. Crossing interpolation is not waveform synthesis. The capture waits until the posttrigger edge is bracketed and requires prehistory and capacity ceil(W*fs)+2. Auto prefers valid crossing, waits for W of acquisition time after reset/last completion then switches to free-running Roll (clears old synchronized frame); no timeout while no new input. Normal/Auto automatically rearm. Single disarms after capture, retaining the frame until replaced by a new capture or invalidated by configuration/session reset; repeated Arm cancels pending search. Configuration changes (mode/edge/level/pretrigger/timebase/capacity) invalidate candidate and frame, disarm Single, and do not clear raw data; ClearSamples or explicit mode/rate session reset clear both. Global quality change cancels pending crossing, clears previous endpoint and restarts timeout; retains historical frame and Single arm/frozen state. Vertical range and trace color do not affect trigger. Invalid level in synchronized modes, unrepresentable timebase or insufficient capacity produce explicit states. `CaptureState` may be Capturing with a historical frame; never infer freshness from non-null frame. No trigger in legacy or Roll; E4 implements actual timebase/status/quality graphics. Batch publication is not a frame event stream, only the last snapshot/state is published. UI dispatcher mutation only.

```csharp
scope.ConfigureTimedAcquisition(1000);
scope.TimebaseMilliseconds = 1;
scope.TriggerMode = ScopeTriggerMode.Single;
scope.PretriggerFraction = 0.5;
scope.TriggerLevel = 0;
scope.Arm();
// AddTimedSample / AddTimedSamples from host.
// Inspect CaptureState and CapturedFrame independently of live LastValue.
```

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

M12B1: `RotaryKnob` accepts wheel input only when focused, effectively enabled, not interlocked and the vertical delta is finite and nonzero. A rejected request or unused event remains unhandled for parent scrolling. A valid wheel request retains the existing one-step/clamping contract, including at the end stops. Click, keyboard, programmatic API and modifier behavior are unchanged.

M12B2: `RotaryKnob.Value` and `SelectorSwitch.Position` are effective, coerced values. Host assignments through CLR setters, styled properties or OneWay bindings retain their uncoerced input across temporary range/count constraints. The effective value is recomputed when bounds/count change; it may return to the last supplied host value if the constraint is relaxed. CLR `Position` remains tolerant of integers outside 0–4 (clamped to that domain); styled validation still requires 0–4. `TrySetValue` and `Select` commit reachable values rather than latent out-of-range requests; interlock and disabled checks are unchanged. TwoWay binding can propagate effective values back to the model; retain a separate desired value in the host if that distinction matters. No new public properties or changes to binding-mode defaults.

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

M12F4C: the default DigitalGauge, LinearGauge and DeviationGauge templates render the fixed Unit inside the electronic readout window. `FormattedValue`, `FormattedDeviation`, `HasReading`, `Status`, numeric values and automation metadata are unchanged. Display capacity is presentation-only; OF does not imply a process limit. Host unavailable shows four dashes; invalid available input/scale shows Err. See [F4C](M12F4C_GAUGE_COMPARISON.md). Custom templates remain supported. F4D applies the same presentation only to the external RadialGauge readout; the original internal readout is selected by StartAngle=-135 and SweepAngle=270. See [F4D](M12F4D_RADIAL_READOUT.md).

### DeviationGauge

- `Deviation`: raw `Value - Setpoint`;
- `EffectiveDeviation`: deadband-adjusted value used by scale and thresholds.
- M12A5: signed bar fills between normalized zero and effective deviation; `FormattedDeviation` remains raw. The deadband is clipped to the scale; a chevron marks effective overflow. A valid scale excluding zero retains its numeric contract but displays ZERO OUTSIDE SCALE instead of a misleading bar. Invalid scale / unavailable data have no fill. `DeviationGaugeDial` is a passive template renderer, not a catalog instrument; the existing gauge API is unchanged. M12A6 masks the raw formatted deviation when unavailable; raw numeric data are retained.

### AlarmAnnunciator

#### Host-controlled alarms (M21A1–A2)

`BacklitAlarmIndicator` and `AlarmAnnunciator` accept a one-way binding to
`HostSnapshot` (nullable direct property). Apply updates on the UI thread.
`TryApplySnapshot(AlarmSnapshot?)` reports whether the update was accepted.
Assigning the property uses the same checks and silently ignores rejected updates.

- Use a stable, nonblank, case-sensitive `AlarmId`. Increase the nonnegative
  `OccurrenceId` for every new activation. Within an occurrence advance the
  nonnegative `Revision` for every change, including permissions. Duplicate
  or older updates and different alarm IDs are rejected. `OccurredAt` carries
  the occurrence time and does not determine ordering.
- The host supplies `Priority`, `Message`, `IsActive`, `HasLatchedAlarm`,
  `IsAcknowledged`, `CanAcknowledge` and `CanReset`. Publish a cleared snapshot
  to keep host ownership. Setting `HostSnapshot` to null restores local values,
  bindings and autonomous memory and resets the ordering check. Disconnect
  the previous feed before switching alarms or restarting the sequence.
- ACK and reset require an enabled control, a subscriber to `ActionRequested`,
  host permission and an eligible alarm state. Each successful call dispatches
  one `AlarmActionRequest` with alarm ID, occurrence ID, revision and action.
  The boolean result indicates dispatch. The host must validate the target,
  authorize and deduplicate requests, and publish the resulting snapshot.
  Rejection leaves the indicator unchanged. Updates emit no requests.
- Local activation and clearing are ignored for host-owned alarms. Panel ACK
  and reset totals include dispatched requests alongside autonomous transitions.
  A bulk operation skips targets removed or updated during earlier callbacks.

#### Autonomous alarms (default)

Both alarm families keep a returned, unacknowledged alarm pending if latching
is switched off after return. It clears on acknowledgement. A returned alarm
that was already acknowledged clears when latching is switched off.
`BacklitAlarmIndicator.Acknowledge()` and `AlarmAnnunciator.TryAcknowledge()`
return true only for a new acknowledgement. `AlarmIndicatorPanel.AcknowledgeAll()`
counts these transitions.

M12B3: `Activate`, `Clear` / `ClearCondition` and `AlarmIndicatorPanel.ClearAllConditions()`
are host/simulation condition operations, not ordinary operator commands. For live bound
indicators the host should publish authoritative condition updates. `ClearAllConditions()`
changes local condition values; it does not prove that the underlying process returned.
`AcknowledgeAll()` and `ResetAll()` preserve active conditions; reset requires return,
latched memory and acknowledgement. These APIs and their return values are unchanged.
Repeated `Activate()` on an active acknowledged legacy AlarmAnnunciator rearms acknowledgement;
BacklitAlarmIndicator sets the condition true and retains acknowledgement when already active.
M12F2 preserves this intentional legacy distinction. Both controls now delegate common decisions to the internal AlarmStateMachine without changing public properties, host operations, setter sequence, visual appearance or panel counts. The existing programmatic ACK/RESET eligibility is not gated by IsEnabled; Disabled masks presentation only. Host authorization remains external.

- `HasLatchedAlarm`;
- `VisualState`;
- `TryAcknowledge()`;
- `TryReset()`.

### IlluminatedPushButton

M12B4: optional styled `Title` (`string?`) names the control for automation
without changing visual `Content`. Generated name uses nonblank Title, then
string Content, then `IlluminatedPushButton`; explicit host automation metadata
still takes priority. Toggle help text includes mechanical latch state.
`IsLatched` renders an inset face only in Toggle mode, independently of
`IsLampOn` and `LampState`. Switching to Momentary does not clear IsLatched.
The press effect is render-only and suppressed when CanInvoke is false;
`TryInvoke`, Click, Command and existing property defaults are unchanged.
F4E restricts the moving surface to the illuminated circular cap, with a fixed bezel and caption plate; R2 adds a deeper visual inset, full optical range and separate command status without dimming the process lamp. No public property changes. See [F4E](M12F4E_PUSHBUTTON_LENS.md).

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
nonfinite values. MaximumGapSeconds breaks paths between adjacent valid
samples with a strictly larger binary64 seconds interval, including across
the left edge. No synthetic samples are inserted. Internal diagnostics
TemporalBreakCount counts timestamp regressions and configured gaps separately
from QualityBreakCount. All acquisition calls are synchronous, UI-thread only;
caller must not mutate supplied spans during the call. No thread-safe queue.

#### Window boundaries for TrendChart and StripChartRecorder

`bool SetSeriesInterpolation(string seriesName, TraceInterpolationMode mode)` returns false for an unknown series and throws `ArgumentOutOfRangeException` for an invalid mode. Read the setting via `SignalTraceSeries.InterpolationMode`. Changing it resets the scale hold.

- `Linear` (default) clips a valid incoming segment at the left edge and ends at the last measurement. Autoscale continues to use in-window measurements.
- `StepHold` draws horizontal plateaus and vertical changes between retained vertices. The final valid sample extends to the chart acquisition horizon unless its timestamp regressed behind a newer measurement. A configured gap caps that extension at sample time plus the limit. Autoscale includes a preceding value while its plateau intersects the window.

Both modes check the original interval before clipping. A gap above the threshold or an invalid endpoint leaves the interval disconnected. The renderer never searches past a dropout. Cursor lookup, history and M4 diagnostics use original samples only. Segment counts exclude boundary extensions and extra step corners.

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
`GetEffectiveRange()` is now virtual on TimeSeriesControlBase; the
recorder and (since M12D2) TrendChart override it. For the recorder, AutoScale=true uses finite Good/Uncertain samples of
visible series within the inclusive window. The optional hold expands to the
union immediately and contracts after observed acquisition-time delay. It is
updated on GetEffectiveRange/render, not every incoming sample; no timer.
Zero hold disables stabilization. Configuration/visibility/clear reset hold.
Empty-window target is the configured range (subject to hold if enabled).
At M9I3, TrendChart retained legacy autoscale; M12D2 replaces its override only. See TrendChart M12D2 contract below. The public base implementation remains unchanged. OscilloscopeDisplay has a separate acquisition path, extended in M12E2.

The earlier release-candidate-only `PaperSpeed` property was removed because it
did not affect rendering and could mislead applications into assuming a
physical millimetre-to-time conversion.

### Bistable switches

`IndustrialToggleSwitch` and `IndustrialRockerSwitch` retain their existing
public properties and methods. Their shared state, interlock and deterministic
toggle behavior is implemented by an internal helper and does not add a new
public base class.

M12B5: `IsIndeterminate` (read-only bool) is true for `IsChecked=null`.
`IsOn` remains false for null; do not use it to identify a known OFF state.
`StateText` is UNKNOWN for null, otherwise the configured OnCaption/OffCaption.
The two template dials add `IsIndeterminate` (bool, default false), preserving
standalone IsOn semantics. UNKNOWN does not assert a third mechanical position.

`TryToggle()` now requests the same native click as pointer/keyboard and the
inherited automation peer. It checks interlock, effective enabled state and
CanExecute, preserves binding via the native ToggleButton, raises Click and
allows the usual Command/CommandParameter execution. A handled Click suppresses
Command as in Avalonia. The return value reports acceptance for invocation,
not execution completion or process feedback. An ordinary IsChecked assignment
is a state update, not an operator command. Migration: callers that previously
used TryToggle for a silent local update must assign IsChecked (or update their
bound source) instead. With default IsThreeState=false the native cycle is
false -> true -> false; null -> false. With explicit IsThreeState=true it is
false -> true -> null -> false. This intentionally aligns the old API's
null -> true behavior and ignored IsThreeState with the existing click cycle.
Unknown alone is not an interlock: the host may set IsInterlocked to prohibit
operator requests while feedback is unknown. No new request/confirmation API.

`IndustrialRockerSwitch` adds `IsFaulted` (bool, false), `FaultReason` (string,
empty) and `ShowRedWhenOff` (bool, false). A fault prefixes `StatusText` and sets
`:faulted`; it does not block requests. `ShowRedWhenOff` affects only the
`compact` style class.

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

M12C4: with `ShowLeadingZeros=true` and `LimitToDigits=true`, a negative formatted value reserves a character for its sign by removing a padding zero when possible. No significant digits are truncated; genuine overflow remains OF, nonfinite values Err. Unrestricted legacy formatting is unchanged. Toggling the limit reformats generated text (identified by equality with the previous generated string); a distinct manual Text override stays intact. A dash in any position uses the middle segment; placeholder frames are distinct from numeric frames internally. A single decimal point must follow a digit and not end the string. The limit includes dash/sign and decimal point, excludes the matching Unit suffix. Other text retained its fallback at M12C4 (superseded by M12F4B). No fixed-cell layout or public API addition.

M12F4B: explicit leading `+` followed by a digit is supported by a dedicated vector sign cell; numeric Value formatting remains unchanged. Empty/null/whitespace input produces a blank numeric layer (`AccessibleReadout`: No data, original whitespace retained when present); dash placeholders remain segments. Explicit `Err` and `OF`, nonfinite and unrepresentable input have vector diagnostic glyphs independent of numeric capacity. Invalid input shows Err; actual overflow shows OF. The matching Unit suffix is the only typographic label in the dial. Original Text is not rewritten; HelpText is bound to AccessibleReadout by the unchanged theme. **Behavioral migration:** arbitrary messages such as STANDBY must use LedMatrixDisplay. No new public properties, no fixed-cell layout. See [F4B contract](M12F4B_SEVEN_SEGMENT.md).

## TankDisplay — M9C (unreleased)

Passive level indication. Styled properties: `Minimum`, `Maximum`, `Value`,
`Quality`, `Thresholds` (`TankThresholds?`), `Title`, `Unit`, `DecimalPlaces`,
`Shape`, `Material`, `AspectRatio`, `CornerFraction`, `FillBrush`.

F5B1: the default fill and TankDisplay/ValveIndicator status brushes are immutable shared values, with the same `IBrush` API and colors. Assign a host-owned brush to customize fill; the explicit brush reference is retained (not frozen or copied). Do not cast the default or status brush to mutable `SolidColorBrush`.
Read-only observable properties: `Reading` (`TankReading`), `NormalizedLevel`,
`LevelState`, `FormattedValue`, `StatusText`, `StatusBrush`.
`NormalizedLevel` is 0–1 or NaN when no drawable measurement exists.
`TankDial` is a template renderer. See M9_INSTRUMENTS.md for alarm and quality semantics.

### M12C7 — Optional tank thresholds

`TankThresholds.CreateOptional(double? lowLow = null, double? low = null, double? high = null, double? highHigh = null, double hysteresis = 0)` constructs a sparse configuration. Example:

```csharp
tank.Thresholds = TankThresholds.CreateOptional(high: 80, highHigh: 90, hysteresis: 2);
tank.Thresholds = tank.Thresholds! with { HighHighLimit = null };
```

`LowLowLimit`, `LowLimit`, `HighLimit`, `HighHighLimit` are nullable init-only properties. Null disables the limit. The legacy `TankThresholds(double LowLow, double Low, double High, double HighHigh, double Hysteresis = 0)` constructor, double init-only properties and five-double Deconstruct remain available. On sparse records, absent legacy projections are NaN; assigning NaN explicitly is still an invalid configured limit. Use nullable properties for new integrations; do not infer presence from the legacy projection. A legacy `with { High = 80 }` enables the limit; `with { HighLimit = null }` disables it. Replace the immutable record atomically. Record equality distinguishes missing from explicit NaN. No serialization format is introduced or guaranteed (the additional public properties and NaN projections can affect reflection-based serializers).

Only configured limits must be finite, in range and strictly ordered by LL/L/H/HH; no reorder. Hysteresis must be finite and nonnegative; at most half the smallest gap between adjacent configured limits when two or more exist. With zero or one configured limit there is no pairwise gap constraint. An excessively large single-limit hysteresis can require leaving the scale to clear; the host selects meaningful engineering values. Zero configured limits means no threshold alarms, not no measurement. Invalid configuration suppresses marks but preserves a drawable reading; range and quality semantics, alarm priority and FillBrush remain unchanged. The control is not a safety system.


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

`LedMatrixDisplay`, `LedMarqueeDisplay` and `LedMatrixDial` use `Font7x9`.
Legacy `Font5x7` assignments are coerced to `Font7x9`. Character spacing still applies.
Industrial90 reserves 80 DIP for standalone displays. Stacked readouts share a compact
frame with the same 3.2 DIP pitch. See [LED matrix contract](LED_MATRIX_FONT.md).
Text and DisplayText remain unmodified. M12C5 adds case-sensitive m/k/n/s/h and ²/³/‰/€; the other 21 ASCII lowercase letters still map visually to uppercase. Existing µ/μ aliases remain identical. No new public API or complete SI unit parser. See the comparative specimen in LED_MATRIX_FONT.md.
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

### M12B6 — Pending request recovery

`CancelPendingRequest(Guid)` returns true only for the current emitted pending ID and transitions to `PidCommandOutcome.NotConfirmed` (appended value 5; existing enum values unchanged). NotConfirmed means local waiting ended, not PLC rejection or transport cancellation. `PendingTimeout` (`TimeSpan`, styled, nonnegative, default `TimeSpan.Zero`) is captured at emission. Positive duration uses monotonic elapsed time; a correlated reply at or after the deadline is refused. No automatic retry or feedback write. Timer runs only while attached, and elapsed time is checked on reattachment, correlated resolution and a subsequent TryRequest. Detached controls do not autonomously publish timeout; the host can explicitly cancel. UI-thread API. Host must reconcile uncertain dispatch and control grants. See M10_PID_FACEPLATE.md.

### M12B8 — Decimal input (B12)

The built-in SP/OUT text entries accept one decimal point or comma, regardless of CurrentCulture. Both `1.234` and `1,234` mean 1.234, never 1234; enter 1234 without grouping for that value. Mixed/repeated separators, embedded whitespace, unrelated characters and nonfinite results are invalid. Leading sign, surrounding whitespace and scientific notation are retained. The input text stays on invalid parsing or rejected dispatch; `AttemptText` explains the error, and successful dispatch clears the draft as before. No new public API: programmatic double requests, readout formatting, range and grant checks, GUID, acknowledgement and Data ownership are unchanged.

## M10F4 — PidFaceplate diagnostics

Styled `ShowHistory`, `HistoryData` (AnalysisChartData, ordered PV/SP/OUT IDs, optional subsets), `HistoryWindow` (closed), `ShowPermissives`, `PermissiveData`, `PermissivePhase`, `PermissiveFilter`; read-only `HistoryTitle`, `PermissivesTitle`. Both sections opt-in and passive; no implicit change to Data, grants or command progress. See M10_PID_FACEPLATE.md.

### M12F4G2C — PID presentation resources

No public API changes. PID status/diagnostic/summary/location, request outcome/detail, attempt text and generated diagnostic titles use neutral resources; future satellites may change presentation labels. Use typed feedback, `CommandProgress.Outcome`, request IDs and assessment status rather than comparing localized strings. Numeric formatting/parsing, host labels/units and request snapshot ownership are unchanged. See [M10_PID_FACEPLATE.md](M10_PID_FACEPLATE.md).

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

### M12B7 — Configurable defaults and snap (B1)

No new public API. DeviationGauge retains Minimum=-100 and Maximum=100. IndustrialSlider retains Minimum=0, Maximum=100, SmallChange=1, LargeChange=10, Focusable=true, TickFrequency=1, IsSnapToTickEnabled=true and DeferOperatorCommit=false. Default values no longer mask style setters; bindings and local values have their normal Avalonia precedence. For a 0–1 range use an explicit fractional TickFrequency (e.g. 0.125), SmallChange and LargeChange, or set IsSnapToTickEnabled=false and choose suitable increments. Keeping the unchanged default frequency of 1 in a 0–1 range intentionally leaves only the endpoints as snap targets. No automatic scaling of increments. Host Value and exact TryCommitOperatorValue are not quantized by snap; native/managed gesture paths remain unchanged.

## M12C3 — Marquee capacity

Industrial90 measures the inner `LedMatrixDial` named `PART_Matrix`. Custom templates can use the same name to account for padding and borders. Otherwise the arranged control size provides the viewport. The window fits whole cells at the height-limited pitch, bounded to 4–200 characters. `VisibleCharacters` supplies the preferred width, pre-layout fallback and manual capacity. A capacity change restarts scrolling with a blank window.

## M12C2 — Compact dials and deviation precision

Below 210 DIP, `RadialGaugeDial` scales its drawing uniformly using the shorter dimension. Labels require at least 168 DIP and minor ticks require 100 DIP. A 360° sweep draws the minimum at the shared endpoint. Both endpoints retain their original numerical mapping. Industrial90 keeps the inset readout for the default start of −135° and sweep of 270°. Other arcs place it below the dial.

`DeviationGauge.FormattedDeviation` shows the raw signed difference at the requested precision. Exact and rounded zeros have no sign. The deadband still applies to the effective deviation used for the scale and status.

## M12C1 — Industrial90 layout

`LinearGauge.Orientation` defaults to horizontal. Vertical gauges fill from bottom to top. `ShowScale` defaults to true and controls both endpoint labels and ten equal intervals. Availability controls the reading independently of the scale.

`IndustrialPanel.Depth` selects a flat, raised (default) or recessed rim. `InstrumentBezel.Shape` selects a rectangular (default), rounded or circular rim. Circular frames center the instrument in a square area. Allow enough space for the diagonal of the padded content. Null, empty and whitespace-only subtitles, bezel titles and units collapse with their spacing.

### M12C6 — SafetyPlacard

`Title`, `Text`, `Level`, `Icon`, `ShowFasteners`, `IconGlyph`, `HeaderBrush`, `HeaderForegroundBrush` and `BodyBrush` retain their signatures and enum values. NOTICE now uses #1D5A8A and an italic heading in Industrial90. `IconGlyph` returns the legacy Unicode text, but Industrial90 renders `SafetyPlacardPictogram` (public template helper, not a catalog instrument). All icon/level combinations remain host-controlled. No automatic substitution of title or icon when level changes. The host must select meaningful hazard levels, icons and text; NOTICE is for non-injury messages. These are HMI graphics, not certified signs.

### M12C8 — IndustrialScreen

`StatusText` remains the host caption (default `ONLINE`). Read-only `DisplayStatusText` follows IsOnline when the exact caption is `ONLINE`, including explicit assignments of that token; all other captions remain unchanged. Bind custom templates to DisplayStatusText for automatic behavior. `StatusBrush` remains independent of custom caption. ShowScanlines default true. No change to content or input contracts. IndustrialScreenScanlines is a template helper, not a catalog instrument.

### M12D1 — TrendChart decimation and gaps

`MaximumGapSeconds` (`StyledProperty<double?>`, default null) is a positive finite acquisition-seconds threshold when set. An interval strictly greater than it starts a new path; equal intervals connect. Null does not infer a sampling cadence. A backward timestamp always starts a new path; equal timestamps retain acquisition order. Both existing AddSample overloads retain acceptance rules (including out-of-order timestamps). No data is reordered, dropped from storage, or rewritten.

Good and Uncertain runs are reduced per physical column to first/min/max/last source indices, deduplicated and emitted in source order. Uncertain segments and markers use amber. Bad/Unavailable and unknown quality disconnect the line; finite values retain isolated red/gray markers (unknown quality gray), not trustworthy readings. The marker count is not covered by the four-per-column bound. No cursor/autoscale/legend/clipping changes in D1. Host supplies the expected cadence or gap threshold, e.g. `MaximumGapSeconds=0.5`.

### M12D2 — TrendChart autoscale

`AutoScaleHoldSeconds` (`StyledProperty<double>`, default 0, finite nonnegative) controls the optional contraction delay. `AutoScale=false` retains configured `Minimum`/`Maximum`, normalized to (0,1) if invalid. `AutoScale=true` computes target bounds from all visible finite Good/Uncertain samples within the inclusive window `[LatestTimeSeconds - TimeWindowSeconds, LatestTimeSeconds]`, not decimated vertices. The common acquisition right edge remains unchanged, even if the latest sample is from a hidden or invalid-quality series. Margins: 8% on either side, or ±max(1, 5% of absolute low) when span < 1e-12; finite endpoints preserved if padding would overflow.

With positive hold, an observed expansion immediately unions old and target bounds; a narrower target starts a hold on the first observation by `GetEffectiveRange()`/render. Contraction at elapsed acquisition seconds >= hold, not wall time. Repeated reads at unchanged acquisition time do not advance it. New expansion resets the delay. Empty or invalid-only visible window immediately returns configured fallback and resets hold (unlike the recorder, whose existing fallback/hold behavior stays unchanged). ClearSamples, series membership/visibility, window, capacity, manual bounds, hold and AutoScale changes reset it. No timer, sorting, buffer mutations, or per-sample full range scan. Other control families and legacy base unchanged. D3 handles legend, clipping and cursor as specified below.

### M12D3 — TrendChart presentation

`TimeLabelMode` (`StyledProperty<TrendTimeLabelMode>`, default `AcquisitionSeconds`) is shared by the horizontal grid and `CursorReadout`. `Relative` subtracts LatestTimeSeconds; the right edge is zero. `Clock` requires `AcquisitionTimeOrigin` (`StyledProperty<DateTimeOffset?>`, default null), the host clock instant corresponding to acquisition timestamp zero. Uses that fixed offset, not system time, timezone conversion or DST inference. Grid HH:mm:ss.fff, cursor yyyy-MM-dd HH:mm:ss.fff zzz (7 fractional digits for very small intervals). Without a valid origin or representable resulting date, fall back to acquisition seconds. Seconds retain one decimal for ordinary windows and increase precision for small grid steps. Grid avoids overlapping horizontal labels. No changes to timestamp semantics.

The cursor chooses the nearest original sample in each visible channel inside the inclusive current window, first acquired wins ties (including out-of-order legacy histories); no interpolation, clamping of values, or inference of signal quality. A visible channel without a sample in that window reads NO DATA; if all channels are hidden or empty in-window, the entire readout is NO DATA. Unrecognized quality displays UNAVAILABLE. The nearest sample may be distant within the window; the readout is not an assertion that a sample was acquired at cursor time. Existing lazy/coalesced notification remains.

Legend measured before plot, wraps within bounds, reserves at least 20 DIP plot height; long labels are clipped with ellipsis, omitted visible channel count +N when rows run out. Hidden channels consume no rows. Chart title, legend, axis labels, traces, markers and cursor clipped to the relevant drawing areas. For finite samples outside Y range, connected trace is clipped to its true linear intersection, not flattened to the nearest edge; edge chevrons mark retained out-of-scale vertices and invalid-quality markers, in their trace/quality colors. Original buffer, raw cursor values, decimation and autoscale unchanged; no marker count guarantee for samples not retained by decimation.


### M12F4A — Internal palette

Eight shared state colors preserve the existing RGB values, brush types, public API and theme; no new public palette customization API. See [F4A](M12F4A_INVENTORY_PALETTE.md).

### M12F3 — Generated automation metadata

Existing attached AutomationProperties remain the public contract. Generated Name, HelpText, AutomationId, AccessibilityView and optional LiveSetting use one internal Style-priority binding each. Local values and local bindings retain priority, including null and empty strings. Host styles at equal priority obey Avalonia ordering; the registration is no longer reinserted on every measurement. Supply explicit persistent AutomationId keys for repeated or translated labels. No new public properties, no generated suffixes, no change to default ID format. See [accessibility](ACCESSIBILITY.md).

F4F1: TankDisplay and ValveIndicator convert the existing external readouts only. Numeric capacity and matrix rows are presentation-only. ValveIndicator minimum height is 190 DIP with ShowPosition enabled, 145 DIP otherwise. Models and API unchanged. See [F4F1](M12F4F1_VESSEL_READOUT.md).

F4F2: RotaryKnob and IndustrialSlider electronic readouts are presentation-only. Slider minimum height is 145 DIP (was 116); preserve the confirmed SP, independent PV and managed preview. See [F4F2](M12F4F2_OPERATOR_READOUT.md).

F4F3: no public API changes. Selector and quality state windows, interlock count/reason and permissive detail use scoped presentation. Minimum sizes change for InterlockIndicator (518×160), SignalQualityIndicator (338×126) and PermissivePanel (460×238 DIP); check constrained hosts. See [F4F3](M12F4F3_STATUS_READOUT.md).

F4G1: nessuna nuova API pubblica; l’inglese resta l’unico catalogo distribuito. Le future risorse satellite influiranno sulle diciture dei quattro gruppi, non sugli enum. Non usare confronti di stringa come logica di processo. Vedi [F4G1](M12F4G1_READOUT_RESOURCES.md).

F4G2A: nessuna API pubblica nuova. Tank/Valve conservano diciture inglesi, proprietà e semantica; i futuri satelliti possono localizzare le diciture. Usare Reading e gli enum per la logica host. [Contratto](M12F4G2A_VESSEL_RESOURCES.md).

### CommandConfirmButton (M13B2, development API)

`CommandConfirmButton : TemplatedControl`: Title, Command (ICommand?), CommandParameter, IsAuthorized (false), IsInterlocked (false), InterlockReason, ConfirmationTimeout (10 s, valid 1–60 s). Read-only State (CommandConfirmState: Unavailable/Ready/Armed/Dispatching), CanArm, CanExecuteConfirmation, StatusText; CancelConfirmation(). Separate ARM and EXECUTE gestures; local confirmation is single-use, cancels on context/lifecycle change and expiry. All notifications and operations on the UI thread; host owns authorization, real interlocks and actual feedback. No process acknowledgement or direct execution shortcut. See [B2](M13B2_COMMAND_CONFIRM_BUTTON.md). Demo C1 implemented; package consumer smoke prepared in C2, runtime execution and final acceptance pending.

M13C1: [esempio MVVM e demo live](M13C1_COMMAND_CONFIRM_DEMO.md), API B2 invariata. Il view model deve mantenere CanExecute e i gate aggiornati sul dispatcher UI; la ricezione del comando non aggiorna automaticamente l’osservazione del processo.


### KeySwitch (M14B2, development API)

`KeySwitch : TemplatedControl`: Title, Configuration (`KeySwitchConfiguration?`, default two positions LOCAL/REMOTE), Observation (`KeySwitchObservation`, Empty), IsAuthorized (false), IsInterlocked (false), InterlockReason, AllowedPositionsMask (0, nonnegative), IsKeyRemovalAuthorized (false), RequestCommand (`ICommand?`), RequestContext (`object?`). Read-only SelectedLabel (`string?`), StatusText, CanRemoveKey, AvailablePositionsMask. `RefreshRequestAvailability()` invalidates local gestures and reevaluates host gates. Configuration defensively copies two/three immutable `KeySwitchPosition(Label, Removable)` descriptors; Observation independently carries Position, PositionQuality, Presence (KeyPresence), KeyQuality. `KeySwitchRequest` carries Kind (SelectPosition/RemoveKey), ObservedPosition, Destination (nullable), Configuration and Context. Position and key presence never change as a consequence of a request; host validates and provides observation. UI thread only. [Contract and interactions](M14A1_KEY_SWITCH.md). Live demo and MVVM example in [M14C1](M14A1_KEY_SWITCH.md#i--m14c1-integrazione-live-mvvm-e-cattura); package and desktop acceptance pending C2.


### StackLight (M15B2)

Passive `TemplatedControl` in `IndustrialControls.Avalonia.Controls`. No operator command or autonomous process inference. Public styled properties:

| Property | Type | Default / contract |
|---|---|---|
| `Title` | `string` | empty; host legend/name |
| `Modules` | `StackLightSnapshot` | `StackLightSnapshot.Default`; non-null; replace the whole snapshot |
| `Orientation` | `Avalonia.Layout.Orientation` | `Vertical`; undefined values rejected |
| `EnableAnimation` | `bool` | `false`; Good flash modes steady when disabled |
| `ShowLegend` | `bool` | `true`; visual only |
| `StatusSummary` | read-only direct `string` | ordered labels, effective optical status and quality; no phase notifications |

`new StackLightModule(string id, string label, IndustrialLampColor color, StackLightMode mode, SignalQuality quality)` exposes immutable `Id`, `Label`, `Color`, `Mode`, `Quality`. Modes: `Off`, `Steady`, `FlashSlow`, `FlashFast`, `Fault`, `Unknown`. `new StackLightSnapshot(IEnumerable<StackLightModule> modules)` defensively copies 1–5 modules, validates nonempty ordinal unique IDs, nonempty labels and defined colors/modes, and exposes read-only `Modules` and `StatusSummary`. `Default` is a White/Off/Unavailable observation. Undefined quality is preserved raw and rendered unavailable. Direct null snapshot assignment is rejected; construct a valid replacement before publishing. Index 0 is the free-end module; orientation never reorders it.

```csharp
var tower = new StackLight
{
    Title = "LINE 1",
    EnableAnimation = true,
    Modules = new StackLightSnapshot([
        new("warning", "WARNING", IndustrialLampColor.Amber, StackLightMode.FlashSlow, SignalQuality.Good),
        new("run", "RUN", IndustrialLampColor.Green, StackLightMode.Steady, SignalQuality.Good)])
};
```

```xml
<industrial:StackLight Title="LINE 1" Modules="{Binding TowerModules}"
                       EnableAnimation="True" Orientation="Vertical" />
```

UI-thread updates; replace snapshots through one-way binding or direct assignment. Good FlashSlow/Fast use 650/220 ms shared-clock half periods with at most two handles; same cadence shares phase, different cadences independent. No scheduled callbacks when detached, hidden, static or without the face. `IsEnabled=false` does not suppress host indications; no optical attenuation is introduced. Fault and non-Good quality remain steady markers. Accessible name/help use M12F3 fallback metadata; host overrides take precedence. Live demo: Lamps & LED / Signal towers; `StackLightDemoHost` demonstrates one-way bindings and independent immutable observations. C1 R2 tests and visual validation reported OK; native UIA, cumulative packaging and capture registration pending. See [M15 contract](M15A1_STACK_LIGHT.md#h--m15b2-api-pubblica-e-lifecycle).

### EquipmentIndicator (M16B2 candidate)

Passive `TemplatedControl`, namespace `IndustrialControls.Avalonia.Controls`.

| Property | Type | Default / contract |
|---|---|---|
| `Title` | `string` | empty; host title/name |
| `Kind` | `EquipmentKind` | Motor; Pump/Fan also supported; undefined rejected |
| `Snapshot` | `EquipmentSnapshot` | `Default`; non-null; replace atomically |
| `ShowSpeed` | `bool` | true; affects only visual speed bands |
| `StatusSummary` | read-only direct `string` | independent state and speed quality, even without template |

`new EquipmentSnapshot(EquipmentState state, SignalQuality stateQuality, double? speedRpm, SignalQuality speedQuality)` has read-only raw properties, `StatusSummary` and static `Default` (Unknown/Unavailable/null/Unavailable). States: Unknown, Stopped, Starting, Running, Stopping, Fault. Undefined states and negative/nonfinite speed rejected. Foreign quality preserved raw and fails closed. Null is not zero; Good values round away from zero, overflow after 99999 is explicit. No inferred state, speed, direction, command or animation. All input properties default OneWay; use UI-thread updates.

```csharp
var motor = new EquipmentIndicator
{
    Title = "M-101", Kind = EquipmentKind.Motor,
    Snapshot = new EquipmentSnapshot(EquipmentState.Running, SignalQuality.Good, 1450, SignalQuality.Good)
};
```

```xml
<industrial:EquipmentIndicator Title="M-101" Kind="Motor"
    Snapshot="{Binding MotorObservation}" ShowSpeed="True" />
```

Generated accessible name/help uses M12F3; host overrides retain precedence. The renderer is unchanged from B1; no clock handle is registered. B1 visual acceptance and B2/C1 runtime verification remain open. Live demo: Diagnostics / Equipment; `EquipmentDemoHost` demonstrates OneWay snapshot replacement and independent state/speed quality; consumer and packaging gate in C2.

### M12F4G2B — PermissivePanel

Aggiunta compatibile: `DetailReading` è una proprietà direct read-only di tipo `PermissiveDetailReading` (record immutabile con `Summary`, `VisibleCount`, `PhaseCount`). `SummaryText` e `DetailText` restano proprietà testuali, non contratti da analizzare per ricavare dati. Il filtro modifica la visibilità ma non l’aggregato; fase e qualità mantengono le regole del modello. InterlockIndicator conserva tutte le API esistenti.

### M12F4G2D — Operator feedback presentation

`IndustrialSlider.FeedbackReadout` (read-only DirectProperty): formatted raw PV with host unit, or `----` when unavailable. It is independent of the localized PV caption and does not expose a preview or alter feedback/command state. `FeedbackText`, `FeedbackReading`, and existing commands remain available. No other public API addition in this lot. English neutral resource captions retain existing text; consumers must use typed state rather than compare localized labels.
