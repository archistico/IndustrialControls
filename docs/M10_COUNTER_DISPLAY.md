# M10D — CounterDisplay (D1–D4)

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


> Nota di stato HANDOFF R1 (13/12/2026): le indicazioni di gate aperto o test non eseguiti nelle sezioni storiche si riferiscono alla rispettiva consegna. L’utente ha confermato il gate automatico cumulativo M11A5C positivo; non certifica retroattivamente gli ZIP archiviati. Evidenze finali non ricevute. Collaudi manuali e benchmark restano aperti. Vedi [M11_VALIDATION_RECORD.md](M11_VALIDATION_RECORD.md).

Source baseline M10C, 1.2.0-dev.1. M9J5 remains open on archived RC2. No runtime acceptance or publication. No new package dependencies.

## D1 — Exact numeric domain

`CounterSnapshot` is an immutable pair of `CounterReading` values (nullable decimal, SignalQuality). Total and partial have independent quality. Replace Data on the UI thread; Channel selects a reading without changing either value. No inferred relationship between the readings, autonomous counting, elapsed clock, persistence, rollover or reset of the plant. Unit and title describe host semantics (event counter, totalizer, hour meter). All values are nonnegative; negative inputs are diagnostic errors. DecimalPlaces counts fractional digits, Digits counts all numeric digits, not the decimal separator. Allowed Digits 1–16 and DecimalPlaces 0–15, strictly less than Digits. Default 7 digits, zero decimals, leading zeros enabled.

| State | Visible text | Meaning |
|---|---|---|
| Numeric | exact invariant decimal | Good quality, present, nonnegative, representable |
| InvalidConfiguration | CONFIG ERROR | places >= digits |
| Unavailable | NO DATA | null reading or Unavailable quality |
| InvalidQuality | BAD QUALITY | Uncertain, Bad or unknown enum with nonnull value |
| Negative | NEGATIVE | raw value < 0 |
| Overflow | OVERFLOW | value >= 10^(digits-places) |
| Precision | PRECISION | extra nonzero fractional digits within magnitude range |

Table order after configuration check is the priority. Zero is numeric when quality Good. Trailing zero fractions are acceptable; no silent rounding, wrap, clipping or use of double. For hour meters the host may call `CounterSnapshot.HoursFromElapsed(elapsed, places)`, which computes floor(ticks × 10^places / ticks-per-hour) with BigInteger and returns decimal hours. This is explicit truncation of elapsed time to completed resolution; it does not round up and is not an acquisition clock. Negative durations and places outside 0–15 are rejected. The result can still overflow the chosen display width.

## D2 — Two presentations, one exact frame

Drums: recessed ivory windows, 36×44 nominal cell geometry and 3-unit gap following ThumbwheelSwitch; fractional wheels red with ivory digits, separate decimal point. No animation or operator digit edit; blanks on the left when leading zeros disabled. SevenSegment: directly reuse SevenSegmentDial with exact decimal string, without SevenSegmentDisplay.Value (double) or its legacy character-count limit. Color follows the existing LED palette. With leading zeros disabled the electronic glyph group is centered at its natural width. Both hide numeric rendering on any diagnostic state and instead show the original red 5×7 LED matrix message, with visible status text for redundancy. Unit remains separately labeled. No edits to existing renderers, existing control templates or approved font glyphs; one new CounterDisplay theme. Small widths with 16 digits may reduce legibility; verify at runtime.

## D3 — Partial reset request

`IsResetEnabled` exposes a native reset request button only for Partial. `IsResetAuthorized` is an independent host-supplied permission, false by default. `CanRequestReset` requires both flags, Partial selected, effective enabled state, Good quality, a present nonnegative partial reading and a subscriber. Formatting errors (including overflow) do not themselves block a request if the host observation and authorization are valid. Host should deny authorization if a formatted value is necessary for its policy. No total reset. `TryRequestReset()` checks the current conditions again, emits `ResetRequested` synchronously with the observed snapshot, and never modifies Data; true means dispatched, not accepted. Reentrant requests are rejected while handlers execute. Exceptions propagate and release the guard. No in-flight state or timeout across separate requests; host must handle duplicate requests, stale observations, confirmation, rejection, authorization changes, and actual reset semantics. The button does not claim confirmation. Both snapshot input and derived properties have independent Avalonia notifications; not a plant transaction.

```csharp
var snapshot = new CounterSnapshot(new CounterReading(9007199254740993m), new CounterReading(123m));
counter.Data = snapshot;
counter.Channel = CounterChannel.Partial;
counter.IsResetEnabled = true;
counter.IsResetAuthorized = true;
counter.ResetRequested += (_, e) => { /* host validates e.Observation and handles request */ };
// Only a new host observation changes the displayed number.
```

## D4 — Integration and pending validation

Seven demo instances in Lamps & LED / Counters (COUNTERS & HOUR METERS): total hours, 16-digit production total above 2^53, shift partial with host request/confirmation, overflow, excess precision, valid zero and no observation. Demo host uses explicit confirmation and checks the requested observation and current authorization before replacing both shared snapshots; no automatic confirmation. Restore and authorization controls are demo-only. Consumer exercises the exact large integer and separate request/update. Prepared 25 xUnit cases for numeric formatting, precision, range, quality, elapsed ticks, presentation, request guards, accessibility and template. Runtime gate pending: `scripts\validate-m9.cmd`, local consumer if appropriate, inspect 100/150/200% DPI, 16-digit readability, zero suppression, decimal placement, both presentations, error messages, keyboard focus, disabled/unauthorized behavior, retemplate and real bindings; verify reset dispatch does not change observation until host confirmation. Next M10E AnalysisChart.

## F4G2D — Risorse diagnostiche

Le sei diagnostiche non numeriche di `CounterDisplayState` usano risorse neutre con capacità logica di 12 celle; TOTAL/PARTIAL e VALID provengono dalle risorse. Priorità, `decimal` esatto, leading zero, qualità e guardie della richiesta reset non cambiano. Pulsante fisso e metadata residui sono nel perimetro G2E. Collaudo differito, vedi [VALIDATION_STATUS.md](VALIDATION_STATUS.md).
