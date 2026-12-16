# M10F — PidFaceplate

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


> Nota di stato HANDOFF R1 (13/12/2026): le indicazioni di gate aperto o test non eseguiti nelle sezioni storiche si riferiscono alla rispettiva consegna. L’utente ha confermato il gate automatico cumulativo M11A5C positivo; non certifica retroattivamente gli ZIP archiviati. Evidenze finali non ricevute. Collaudi manuali e benchmark restano aperti. Vedi [M11_VALIDATION_RECORD.md](M11_VALIDATION_RECORD.md).

## F1: domain and feedback contract

The faceplate is an HMI presentation and request surface, not a controller. The
host owns the PID algorithm, tuning, interlocks, write access, acknowledgement,
acquisition, timestamps and freshness. No PLC transport, internal loop, timer,
automatic tracking, anti-windup or bumpless-transfer algorithm is introduced.
F1 implements the pure public model only; F2 introduces the passive Avalonia
control and F3 will add operator requests. M9 RC2 remains frozen; development version
1.2.0-dev.1 remains unvalidated.

### Observed data

- `PidSnapshot`: immutable record, PV (`ProcessValue`), SP (`Setpoint`), OUT
  (`Output`), `Mode`, `Access`, `Location`. `Empty` is unavailable and denies
  every request. Host may supply a new snapshot as one observation; it must not
  combine asynchronous readings as though they were simultaneous unless justified.
- `PidReading`: nullable double and existing `SignalQuality`. Missing is not zero.
  Good/Uncertain finite values can be displayed. Uncertain must remain marked;
  Bad, Unavailable, undefined quality and non-finite numbers have no numeric
  display or marker. Raw observation is preserved. No freshness inferred.
- `PidModeReading`: nullable raw mode and independent quality; `EffectiveMode`
  exists only for a defined mode with Good quality. No active mode is inferred
  from PV, SP, OUT or requests. Unknown or uncertain mode is not AUTO or MAN.
- `PidControlLocation`: Unknown/Local/Remote, informational. It is not a grant
  of access. The host resolves the station-specific meaning of Local/Remote.

### Scales and limits

`PidFaceplateConfiguration` contains `ProcessScale` (PV and SP in the same
engineering unit), `OutputScale` (OUT in its own unit, default %), unit labels,
optional `SetpointLimits` and `OutputLimits`. Display scale requires finite
ordered endpoints, strictly positive finite span. Operator limits may specify a
single point; the effective interval is their closed intersection with the
corresponding display scale. Null limits mean the full display scale, never
unbounded access. Invalid/disjoint limits disable that request family.

`PidFaceplateModel.Read` returns `PidReadingView`: raw `Reading`, status,
nullable `DisplayValue` and nullable normalized `Fraction`. In-range good or
uncertain readings produce a fraction in [0,1]. Out-of-scale finite readings
remain numerically visible with `OutsideScale` and no marker, never clamped to a
valid boundary. Invalid scale retains a usable raw numeric reading but no marker.
When both scale and quality are anomalous, raw quality is still independent.
`PidReadingState` defaults to Unavailable; `PidRequestStatus` defaults to
Unauthorized. No format/rounding policy yet; F2 defines seven-segment precision
and explicit overflow presentation.

### Candidate requests (pure assessment, no dispatch in F1)

| Actual confirmed mode | Local SP request | Local OUT request | PV |
|---|---|---|---|
| Manual | denied | possible with host grant | read-only |
| Automatic | possible with host grant | denied | read-only |
| Cascade | denied | denied | read-only |
| Missing/uncertain/bad | denied | denied | read-only |

`PidOperatorAccess` holds independent `AllowSetpoint`, `AllowOutput` and
`AllowedModes` destination mask. All default to deny. The table is a conservative
first-version local-edit contract; no editing remote cascade target and no
preloading/tracking SP in Manual. F1 does not infer a process safety policy
from measurement quality or permissive diagnostics. The host must withdraw
access for every unsafe or unauthorized circumstance, including faults in
other measurements, stale data and station ownership. A grant is necessary,
not sufficient; the host must revalidate requests when actually received.

`AssessSetpoint` / `AssessOutput` check, in order: explicit authorization,
confirmed current mode, correct mode, valid effective range, Good finite
feedback of the affected parameter, finite target, target inside the effective
range, and no-op. No target is clamped, rounded or written. Existing feedback
outside limits does not prevent requesting an in-range recovery target.
Other readings retain independent quality and do not silently override grants.

`AssessMode` requires a defined destination, valid explicit mask containing
that destination, confirmed source mode and a different destination. Invalid
mask bits deny the request. This is not a controller transition policy: the
host can remove individual destinations at any time. Assessments return a
`PidRequestStatus`; `Allowed` means only eligible to request, never dispatched,
accepted or achieved. No mutation of snapshot or configuration occurs.

### Example of the F1 public model

```csharp
var configuration = new PidFaceplateConfiguration(
    new PidRange(-50, 150), new PidRange(0, 100), "°C", "%",
    SetpointLimits: new PidRange(10, 90));
var snapshot = new PidSnapshot(
    new PidReading(65.2), new PidReading(70), new PidReading(42.8),
    new PidModeReading(PidOperatingMode.Automatic),
    new PidOperatorAccess(AllowSetpoint: true,
        AllowedModes: PidAllowedModes.Manual), PidControlLocation.Remote);
var pv = PidFaceplateModel.Read(snapshot.ProcessValue, configuration.ProcessScale);
var status = PidFaceplateModel.AssessSetpoint(snapshot, configuration, 75);
// Allowed; SP feedback remains 70. No request is emitted by this call.
```

### Following increments and gates

- F2 (implemented, runtime gate open): passive `PidFaceplate`, Industrial90, independent quality on three
  numeric readouts; PV and SP use common engineering scale, OUT uses own scale.
  Reuse SevenSegmentDisplay/Dial, segmented bars and original LED matrix status;
  never use animated numeric captions below mode lamps. Actual mode lamp only
  reflects confirmed feedback. Compact and expanded layout, focus/accessibility
  and deterministic demo scenarios. Do not bind a UI editor to actual feedback.
- F3: request-only events and explicit host-owned pending/rejected/accepted
  state with request correlation; no optimistic feedback mutation. Recheck
  authorization, mode, ranges, quality, snapshot and effective enablement at
  commit; guard reentrancy; do not infer acceptance from equality or timeout.
  Host must validate again; no implicit PLC commands. Pending policy to be
  specified before implementing it.
- F4: optional host-fed mini trend and PermissivePanel integration; diagnostics
  never substitute for safety logic; demo, consumer and integration tests.
- M10G: cumulative compile/test/package, UI/DPI/accessibility and benchmark gates.

### F1 verification

34 xUnit cases prepared for independent ranges, quality, finite values, mode
permissions, request boundaries, empty/default state and immutable feedback.
Independent Python reference checks exercise numerical ranges and authorization
matrix; see `evidence/M10F1-reference.txt` (previous M10 archive; current script `tests/reference/check-pid-faceplate-reference.py`). They are not C# tests. No SDK or
PowerShell in the current environment; no build, test, pack or runtime UI
validation. Existing controls, theme, demo and prior tests remain unchanged.


## F2: passive Industrial90 composition (historical increment)

`PidFaceplate : TemplatedControl` is passive/non-focusable. Styled properties:
`Title`, `Data` (PidSnapshot.Empty), `Configuration` (Default), `Digits` (6,
1–16 formatted characters including sign and decimal point), `DecimalPlaces`
(1, 0–8) and `ShowBars` (true). The compact layout hides the bar column only.
Each of Process/Setpoint/Output has read-only direct `Number`, `Diagnostic`,
`HasDiagnostic`, `Status` properties with the respective prefix. `ProcessUnit`,
`OutputUnit`, `ManualOn`, `AutomaticOn`, `CascadeOn`, `SummaryText`,
`SummaryColor`, `LocationText` are read-only direct properties.

- Numbers are formatted with invariant fixed-point precision using .NET's
  numeric formatting (rounding is visual only, ties to even). No feedback
  mutation. Capacity overflow produces OVERFLOW, never clipped numeric digits.
- Reuse SevenSegmentDial (green PV/OUT, red SP), LedMatrixDial for nonnumeric
  diagnostics and LedMatrixDisplay for the summary; never overlay the inactive
  matrix on the numeric display. All use the original shared renderers.
- Keep the PV/SP process unit and the OUT output unit inside each display.
  SevenSegmentDial draws the small suffix in the digit color at the lower right.
  Matrix messages use a matching red suffix in a 36 DIP slot at the lower right. The frame has
  a 34 DIP minimum height and grows when the matrix requires multiple lines.
- The bar renderer uses the same Industrial90 segmented geometry conventions
  as LevelMeter, with two independently scaled 25-segment columns. PV and SP
  use ProcessScale, OUT uses OutputScale. The SP reference marker is separate
  from the PV fill; no marker for an invalid/out-of-scale reading. Invalid PV
  or OUT bars carry a cross instead of a misleading zero or saturated bar.
  Uncertain fill/marker is amber; numerical status is always separately visible.
  Scale endpoints use G5 labels; the configuration retains the exact doubles.
- Three fixed-label IndustrialLamp controls report only confirmed actual mode.
  Unknown or uncertain mode turns all three off. No mode or numeric edit
  button is present. Existing lamp timers are not started (Normal state).
- Summary is MODE UNKNOWN, CHECK FEEDBACK, or FEEDBACK OK (green only when all
  three numerical presentations are normal and mode is confirmed). This does
  not mean the process is safe or a request is authorized. Location is separate.
  Authorization grants do not alter any lamp or reading. No new active timer.
- Automation help exposes each formatted observation, units, status, mode
  and location. Derived property notifications are separate; a guarded refresh
  repeats if a source changes reentrantly. It is not an atomic notification
  transaction. Use Data and Configuration for original observations/scales.

Five deterministic demo instances: AUTO with external mode/quality simulation,
MAN with valid zero output, CAS compact, independent out-of-scale/uncertain/
missing/bad observations, empty data. Buttons are outside the faceplate and
replace snapshots only. No controller, process simulation or operator requests.

F2 checks: 15 xUnit cases prepared (format, quality, overflow, mode, reactive
projection and theme). Consumer smoke updated; F1 Python reference rerun and
static XML/template binding checks documented in `evidence/M10F2-static.txt` in the previous M10 archive, not in this user snapshot.
.NET SDK and PowerShell unavailable; no build, xUnit, pack or real raster.
Minimum themed width 300 DIP; use wider sizes for long values/unit labels.
Long diagnostics may abbreviate in the LED recess; the full status text and
Automation HelpText remain available. No DPI acceptance until actual runtime.
F3 extends the passive default with opt-in request-only dispatch; see below.

## F3: opt-in operator requests (current increment)

`IsCommandEnabled` defaults to false. Passive F2 faceplates retain their original
layout. The command section uses five native buttons (REQ MAN/AUTO/CAS, REQ SP,
REQ OUT), separate target text entries (M12B8 accepts either decimal point or comma; see below),
and the shared LED matrix for acknowledgement status. The readouts and mode
lamps remain independent of requests. The status/target stay visible after
command disablement if a request has been made. There is no draft binding to Data.

One in-flight request per faceplate, across all command families. `CommandRequested`
requires a host subscriber and emits `PidCommandRequest` with unique Guid, kind,
mode/value, original immutable observation and configuration. One dispatch handler
per faceplate is recommended; the library does not broker duplicate consumers.
`TryRequestMode`, `TryRequestSetpoint`, `TryRequestOutput` return true only if
dispatch was invoked and returned normally, not if the host accepted or applied it.
`CommandProgress` is an immutable pair (request, outcome). Outcomes: Idle, Pending,
Accepted, Rejected, NotDispatched, plus NotConfirmed since M12B6. The command section is blocked while pending;
new Data, disablement, missing handler and access revocation do not clear pending.
`ResolveRequest(Guid, bool)` accepts only the current emitted pending ID, once, before an optional deadline.
It can be called synchronously from the host callback or later on the UI thread.
An accepted acknowledgement only acknowledges the host request; it does not assert
that the requested mode/value is effective. Only independently assigned Data
changes actual readouts/lamps. No implicit acceptance on equality or timeout.
After explicit acknowledgement the host remains responsible for blocking further
requests when an operation is not ready. M12B6 adds local cancellation and optional deadline; no transport cancellation protocol, persistence or retry. A callback exception propagates, leaving pending if not
already resolved; the host must reconcile uncertain dispatch before acknowledging.

Dispatch assesses F1 contract, opt-in, effective enabled state, handler, no pending
and reentrancy. Pending is published before dispatch so observers can inspect the
request. A second assessment then checks exact observation/configuration identity,
handler and effective enablement, refusing a changed commit context (`NotDispatched`).
Acknowledgements before emission are refused. Derived properties and progress
notifications are not an atomic transaction; read CommandProgress/Data for source
state. All methods and host updates must run on the Avalonia UI thread. Host must
independently revalidate authority and interlocks at receipt and before application;
F3 is a request interface, not a safety subsystem. A pending request does not revoke
or cancel an operation at the host; withdrawal of permissions must be handled there.

Demo TIC-102 enables requests and provides simulated host grant toggle, independent
mode/quality updates, rejection, acknowledgement only, and acknowledgement plus
feedback. The demo host revalidates the original observation/configuration identity
and current F1 assessment before applying any simulated feedback. Other four
instances remain passive. No PID loop, transport, tuning or automatic reset.
15 new xUnit cases prepared; one historical F2 theme assertion adapted to verify
all new buttons are confined to the opt-in section while retaining renderer counts.
Consumer smoke extended. Static verification only; .NET/PowerShell not available.
F4 follows below: optional host-fed mini trend and permissive diagnostics.

## M12B6 — Local recovery of uncertain requests

`CancelPendingRequest(Guid)` is an explicit host-side local operation: true only for the current emitted Pending ID, leaving the original request in progress with `NotConfirmed`. Both cancellation and timeout show NOT CONFIRMED in amber, distinct from ACK REJECTED. Late replies cannot resolve a terminal or subsequent request. No Data, mode lamps, history or conditions are written by this operation. Existing grants are still assessed for new requests. A transport exception may leave a request uncertain; the host must reconcile it and revoke grants when a further operation would be unsafe.

`PendingTimeout` is a nonnegative `TimeSpan`, zero by default; changing it affects only subsequent emissions. Positive durations use elapsed monotonic time from dispatch, not wall-clock time. At or after the deadline a matching acknowledgement is refused and progress becomes NotConfirmed, even before a dispatcher tick. The lazy dispatcher timer checks at intervals bounded to 1–1000 ms, while attached and waiting; scheduling delays can postpone the visible change. Detach stops the timer; reattach checks elapsed time, including detached time. Detached controls do not autonomously publish expiry; an explicit cancellation, matching acknowledgement or new TryRequest can resolve the wait. No real-time or PLC deadline guarantee. No automatic retry. APIs and host updates remain UI-thread operations.

Manual validation (Diagnostics / PID faceplates, TIC-102):
1. With NEXT REQUEST TIMEOUT: OFF, request another mode or SP. Leave pending, verify feedback stays unchanged, then HOST STOP WAITING. Check NOT CONFIRMED and request detail; verify a different subsequent request can be sent if grants allow it.
2. Select NEXT REQUEST TIMEOUT: 5 S before emission. Issue a valid request, wait without ACK; verify automatic NOT CONFIRMED, unchanged feedback and no automatic request. Toggle timeout while pending; current duration does not change.
3. Send a new request and use HOST ACK ONLY before its deadline; verify ACK ACCEPTED and unchanged feedback. HOST REJECT is distinct from NotConfirmed. Toggle grants and verify no new request when revoked. Late/duplicate GUID handling is covered by targeted tests.
4. Check label fit, status contrast, keyboard focus and actual automation help. Historical PNGs are not M12B6 evidence.

17 targeted cases prepared; deterministic clock tests and Headless attach/detach tests, plus consumer smoke. Actual timer delivery, compilation and visual acceptance pending.

## M12B8 — Decimal target entry (B12)

SP and OUT share one internal parser. One decimal point or comma is accepted independently of UI culture. No thousands/grouping separators are supported; a single separator always denotes a decimal (1,234 = 1.234, not 1234). Enter 1234 without grouping. Mixed/repeated separators, internal whitespace (including NBSP), foreign symbols, incomplete syntax and nonfinite results are rejected. Leading sign, outer whitespace and scientific notation remain supported; existing double precision and readout formatting are not changed.

Both template entries advertise the two separators with placeholders, tooltips and accessible names. Invalid input sets `AttemptText` to `INVALID INPUT (DECIMAL . OR ,; NO GROUPING)` without dispatch, and retains the draft. Parsed targets still use the existing range, quality, actual mode, authorization, reentrancy and pending checks. No request or feedback mutation occurs on invalid parsing; rejected dispatch retains its existing semantics. Successful dispatch clears the draft.

Manual validation (Diagnostics / PID faceplates, TIC-102): in confirmed AUTO submit SP with 75,5, then resolve/cancel the request without changing feedback and try 75.5; verify the target is equivalent. In confirmed MAN repeat with OUT 55,5 and 55.5. Verify mixed/grouped text (e.g. 1.234,56) is rejected with draft retained, and a parsed target beyond operator limits remains rejected. Confirm placeholders, tooltip, accessible names and error text fit. Do not treat ACK as new feedback.

48 targeted tests: 15 valid, 25 invalid, 2 cultures and 6 Headless routed template Click tests. Initial runtime result: 42/48 passed (parser and culture), 6 Headless failures before text entry, 0 skipped. R1 loads IndustrialControlsTheme in both fixtures, without changing production or assertions. Rerun and manual acceptance pending; use `scripts\validate-m12b8.cmd`. Original log: [M12B8 tests.log](evidence/M12B8/tests.log).

## F4 — Optional recorded history and condition diagnostics

`ShowHistory` and `ShowPermissives` default false. `HistoryData` is an immutable `AnalysisChartData` with zero to three channels whose IDs are PV, SP, OUT in canonical order (subsets permitted). `HistoryWindow` is an explicit closed `AnalysisChartWindow` (default 0–60 s); no automatic fit or sampling. The nested passive AnalysisChart (300 DIP height, no overview) retains each channel's historical units, own visible extrema scale and standard palette by channel order, not necessarily the same colors/scales as live readouts. Host labels and historical units must match its recorded data; they are not silently derived from current Configuration. SP is rendered as analog observations, not reconstructed held states. `PermissiveData` (empty by default), `PermissivePhase` (Running), `PermissiveFilter` (All) are passed unchanged to a separate 220 DIP diagnostic panel. Neither the condition summary nor filtering grants/revokes authorization; the host must set Access consistently with its real interlocks. No implicit coupling to Data, command progress, timestamps, or ACK. Child titles incorporate the parent title. Host updates on UI thread; history can be constructed off thread. Existing renderers unchanged. TIC-102 includes recorded PV/SP/OUT, bad/uncertain PV, independent condition and history toggles; TIC-105 shows absent history/conditions. Seven F4 tests prepared; runtime validation open. See M10_VALIDATION.md.


## M12F4G2C — risorse della presentazione PID (15/12/2026)

42 chiavi `Pid.*` nel catalogo neutro inglese `ReadoutStrings.resx`; `PidReadoutStrings` seleziona le didascalie a partire da stati tipizzati, mai dal testo visualizzato. `PidReadoutFrame` conserva i numeri invariant, capacità inclusiva di segno/punto, diagnostica overflow e qualità indipendente. Limiti logici delle traduzioni: 13 celle per stato elementare, 9 per UNCERTAIN, 8 per OVERFLOW, 14 per summary, 13 per outcome; la diagnostica composta può arrivare a 25 celle come prima. La verifica fisica del testo nei diversi DPI rimane G3. Caption non rappresentabili/oltre capacità ricadono sull'inglese neutro. Testi estesi, titoli e dettagli usano il fallback testuale esistente.

Il riepilogo di feedback non deriva dall'ACK. `RequestDetail` usa modo/target/configurazione originali del `PidCommandRequest` e mantiene unità e valori host letterali. `AttemptText` conserva i codici di rifiuto inglesi e l'errore del parser B8; il testo di tentativo è acquisito quando avviene l'azione. ID correlato, pending, timeout monotono, NOT SENT, NOT CONFIRMED, ACK ACCEPTED/REJECTED mantengono le semantiche precedenti. Nessuna modifica a dominio, API, input numerico, AXAML, serigrafie, barre, lampade o renderer. Titolo host, unità, ID PV/SP/OUT della storia non sono risorse da tradurre. Default del titolo, didascalie statiche dei pulsanti, placeholder, tooltip e nomi accessibili fissi del template rimangono invariati e rientrano nell'inventario G2E. Nessun satellite o cambio cultura live. Le stringhe di presentazione possono dipendere dalla cultura futura: usare enum e dati strutturati nei consumer.

15 nuovi casi predisposti nel gate generale; minimi 1.759/2.663, 81 classi. Verifica statica e oracoli indipendenti non equivalgono a PASS .NET/visivo; collaudo differito. Prossimo M12F4G2D.
