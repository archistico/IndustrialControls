# M10B — StateTimeline

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


> Nota di stato HANDOFF R1 (13/12/2026): le indicazioni di gate aperto o test non eseguiti nelle sezioni storiche si riferiscono alla rispettiva consegna. L’utente ha confermato il gate automatico cumulativo M11A5C positivo; non certifica retroattivamente gli ZIP archiviati. Evidenze finali non ricevute. Collaudi manuali e benchmark restano aperti. Vedi [M11_VALIDATION_RECORD.md](M11_VALIDATION_RECORD.md).

Current increment B4: temporal model, renderer, axes, event rail, navigation/inspection and bounded dense presentation implemented; runtime validation remains pending. M10A1 requested by user: bit lamps show
state only through the lens; remove changing 0/1/? digits under each lamp.
Separate optional binary/hex readouts and automation metadata stay unchanged.

## B1 contract

- Passive, no PLC I/O, timer or event acquisition service. Host owns the observation
  horizon for each channel and supplies ordered history in a common time origin.
- `StateTimelineEvent(long TimestampMicroseconds, string? StateId, SignalQuality Quality = Good)`.
  StateId is a case-sensitive stable identifier, not a localized label or color.
  Good/Uncertain require a nonempty identifier; Bad/Unavailable may retain raw ID.
- `StateTimelineChannelSnapshot(string channelId, IEnumerable<StateTimelineEvent> events,
  long observedThroughMicroseconds)` copies inputs and rejects regressions, undefined
  quality, invalid usable identifiers and events beyond the observation horizon.
  No sorting, deduplication or inference of quality from elapsed time.
- `Events` exposes a read-only copy of raw input. Equal timestamps preserve input
  order; last event governs the positive-duration interval. Earlier events at the
  same instant remain in raw history for event inspection, not duration.
- `GetIntervals(start,end)` projects the requested positive half-open window [start,end).
  Retain the preceding event at the left boundary; exclude any event at the right
  boundary. Before first observation and at/after the horizon use Unavailable/null.
  Bad/Unavailable produce null state even when raw history has an identifier.
  Uncertain preserves the state but has separate quality. No implicit timeout: host
  must emit dropout or stop extending its confirmed observation horizon.
- `GetDurations(start,end)` groups by state and quality; uncovered duration is
  included in the denominator, not silently counted as STOP. Sum equals the entire
  requested window. Adjacent equal intervals may remain separate; no promise of
  maximal run merging. Exact decimal subtraction handles the whole signed long range.
- Projection O(log N + K), K events/intervals traversed, output memory O(K).
  Snapshot copies O(N); duration calculation currently materializes intervals.
  Not a benchmark result. No incremental ingestion, indexing beyond binary search,
  global multi-channel atomic snapshot or memory budget enforcement in B1.

## Example

Events (seconds for illustration; API microseconds): 0 STOP, 12 RUN, 27 FAULT,
27 RUN, 40 Unavailable, 50 STOP; observation horizon 60. Window [10,65):

| Interval | State | Duration s |
|---|---|---:|
| [10,12) | STOP | 2 |
| [12,27) | RUN | 15 |
| [27,40) | RUN | 13 |
| [40,50) | Unknown | 10 |
| [50,60) | STOP | 10 |
| [60,65) | Unknown | 5 |

Totals: STOP 12 s, RUN 28 s, Unknown 15 s, total 55 s. FAULT at 27 is
retained in Events but has no positive duration. No interpolation.

## B2–B4 plan

- B2: Industrial90 dark screen, stable channel labels, shared time axis and
  clipped colored state bands, text only where it fits, patterned unavailable
  regions, uncertain distinction and visible transition markers. Derive mapping
  using relative differences in integer time before conversion to pixels;
  never convert the full absolute long timestamp to double first. Reuse axis
  concepts of StripChartRecorder, not M4 analog decimation.
- B3: cursor inspection, zoom/pan, visible durations, coincident-event inspection;
  preserve very short transitions even if multiple events share a pixel. No
  assumption that one pixel can represent every transition separately.
- B4: deterministic multi-channel examples, quality, gap, simultaneous events,
  bounded rendering cost, DPI, accessibility and performance measurements.

## Validation

13 xUnit cases for the temporal model and one additional structural BitField
case prepared, not executed. Independent arithmetic checks are not .NET tests.
M9J5 remains pending on archived RC2. M10 development identity remains
1.2.0-dev.1; do not publish or promote this source increment.

## B2 presentation contract

- `StateTimeline : Control` renders its own Industrial90 dark metal frame, fixed channel labels, shared axis and colored interval bands. No ControlTheme, new font, timer or input handler. Existing themes and LED glyphs unchanged.
- `StateTimelineData(channels, definitions)` copies immutable channel snapshots and state definitions; duplicate channel IDs and duplicate/invalid definitions rejected. IDs are ordinal case-sensitive. `StateTimelineStateDefinition(StateId, Label, Tone)` uses the fixed palette Neutral/Green/Red/Amber/Blue/White. Missing definition means neutral with the original ID, not an inferred semantic state. All channels use one state-definition table; host uses distinct IDs where meanings differ.
- Styled `Data` (empty by default), `Window` (`StateTimelineWindow(0, 60_000_000)`), `Title` (STATE RECORDER), `ShowGrid`, `ShowAxes`, `ShowTransitions` (true), and `TimeLabelMode` (existing enum, Relative). `SetWindow(start,end)` sets endpoints together with SetCurrentValue; rejects nonpositive windows. Snapshot and window are separate properties; use UI thread. No automatic follow or extrapolation.
- Window projection cached by immutable data identity and window. Relative decimal difference before double pixel conversion; no conversion of absolute timestamps to floating point. Adaptive integer-microsecond 1–2–5 steps, at most 13 ticks, anchored to right edge. Relative labels count back from the right edge, acquisition labels use exact decimal seconds with up to 6 fractional digits. Overlapping axis labels are omitted; grid appears in exposed inter-band spaces.
- Good solid band; Uncertain same state plus amber diagonal hatch and (?) suffix; Bad red-brown crosshatch with BAD; Unavailable neutral hatch with GAP. Unknown is never STOP. Text only if it fits. No minimum width inflation of narrow positive-duration bands. At small sizes labels may be clipped/omitted.
- Separate upper event rail: group raw events by logical horizontal column (capped at 32768 columns); ivory single, blue multiple. Includes left, excludes right, retains event at observation horizon. Event rail marks occurrence, not duration or fault type. Zero-duration events remain in raw history. Subpixel bands may not be individually resolvable; exact inspection is B3. No analog interpolation or M4.
- Accessibility metadata exposes title, channel count/names and exact window; per-event screen-reader inspection is B3/B4. Passive, not focusable. No command interfaces.
- Rendering still visits every visible interval. Projection uses O(K) storage and raw event rail scans visible events; no measured latency or bounded rendering cost claim. B4 must address dense datasets and DPI.

### B2 demos and acceptance

TRENDS & SCREENS: EQUIPMENT STATE RECORDER (4 channels, 60 s, coincident FAULT/RUN at 27 s, explicit gap, uncertain quality, bad quality, different observation horizons and leading gap); MICROSECOND WINDOW / SIMULTANEOUS EVENTS (10 microseconds near 9e18 microseconds, absolute labels, grid off). Validate resize, clipped labels, distinct hatch patterns, true duration widths, separate markers, axes/grid options. Both snapshots deterministic, not live acquisition. 14 additional model/control xUnit cases plus 1 demo structural case prepared, none executed. Consumer smoke extended. M10B3 next; M9J5 remains pending on archived RC2.

## B3 navigation and inspection contract

- `IsNavigationEnabled` defaults false, preserving passive B2 behavior. Opt-in makes the control focusable and reserves a readout below the axis. `InspectionCursor` (nullable `StateTimelineCursor(ChannelId, TimestampMicroseconds)`) is a styled property; it can also be set by the host in passive mode. Inspection does not mutate data, send commands or alter quality.
- `Zoom(factor, anchorFraction = .5)` scales duration (factor < 1 zooms in), preserving the anchor to integer rounding except at signed timestamp boundaries. `Pan(long offsetMicroseconds)` preserves duration, saturating at long limits. `Window` remains atomic; programmatic operations use SetCurrentValue. Minimum duration 1 µs. No clipping to data extent; unobserved periods remain gaps. Cursor remains anchored to acquisition time when the viewport changes; if outside, readout explicitly says so. The right pixel selects end−1 µs, never the excluded endpoint.
- Left click a band to inspect its exact integer time; left click the event rail to retrieve all raw events in that logical column, with the cursor at the first event. `InspectedEvents` exposes the full ordered group, not only the final state. A subsequent cursor/data/window/navigation change clears the group and refreshes exact-time inspection. Resize alone leaves the last clicked group as a historical selection. `InspectionText` distinguishes interval state, quality, clipped duration, exact events and group count. `GetInspection(cursor)` uses binary searches for the interval and coincident raw events (O(log N + K)); `GetEventsInColumn(channelId,column,columns)` reconstructs the exact half-open integer column boundaries; `GetVisibleDurations(channelId)` returns exact totals on demand, not on every cursor move. Missing channel returns null/empty, out-of-window inspection null. No extrapolation beyond observation horizon.
- Ctrl+wheel zoom around pointer; Shift+wheel pan 10% of window. Ordinary wheel stays with parent scrolling. Click only (no drag capture); keyboard arrows move cursor (1% of viewport, minimum 1 µs) or choose channel, Home/End reach first/last included instant, Ctrl+Up/Down zoom, Shift+Left/Right pan, Escape clears cursor. No touch pinch, keyboard raw-group traversal or dedicated automation peer in B3. Host can use bindable readouts and public methods. Actual focus/input routing and Narrator require runtime testing.
- Demo: both existing timelines interactive; main timeline selects PUMP 01 at 27 s (FAULT then RUN). Inspection panel lists raw events; RESET WINDOW restores 0–60 s; VISIBLE DURATIONS computes a labeled snapshot for selected channel (not automatically refreshed). Large origin example starts at its simultaneous-event timestamp. Check ordinary wheel parent scrolling, right-edge selection, pan at signed boundaries, cursor outside view, quality, resize and raw group ordering.
- 13 new xUnit cases prepared (9 Facts, 4 InlineData), consumer extended; no .NET or raster execution in this environment. No new dependencies. B4 must address dense event groups, per-render projection/marker cost, accessibility and performance. M9J5 remains pending on archived RC2.

Independent Python arithmetic check: 10,000 seeded bucket membership and saturated-pan boundary scenarios passed. This checks integer formulas, not compiled C# or input routing.


## B4 dense presentation and performance

- Exact model and raw event history unchanged. `GetIntervals` still returns the exact clipped intervals; `GetDurations` now streams the same internal iterator and allocates only the state/quality dictionary and its result, not a full intermediate interval list.
- Render column count = ceil(plot width * live TopLevel.RenderScaling), bounded to 1..32768. Detached controls use scale 1. The input event rail uses the same calculation as rendering.
- Up to 2 × columns positive-duration intervals per channel: exact fractional geometry. Beyond that budget, rebuild into categorical columns. Each column includes every positive overlap of the original intervals; homogeneous state/quality keeps its category, differing state or quality is MIXED (blue crosshatch on neutral background). Adjacent equal categories merge into one band. Mixed does not assert a state, a duration, a fault count or a particular quality. Zoom restores exact geometry as soon as the threshold permits. The threshold is based on interval count, not the number of unique transitions.
- The dense title adds DENSE and a MIXED explanation; accessibility metadata explains that exact inspection is authoritative. The existing GAP/BAD/UNCERTAIN patterns remain distinct. Extremely narrow title/labels may be clipped; demo includes a persistent explanation. Mixed rendering is display-only, never an input to durations or inspection. A zero-duration event is still only in the raw event rail/history, not a mixed positive-duration interval.
- Event rail uses an exact half-open column partition. For more than 16 × columns visible raw events, count using lower bounds at integer ceiling boundaries; otherwise scan the visible event range. Marker counts and GetEventsInColumn agree; no events are dropped. Dense bin planning scans the original interval stream, with O(columns) auxiliary plan storage and O(K + columns) interval work for K traversed intervals/events, plus marker search cost (dense O(columns log N), sparse O(K + log N)). First pass is bounded to 2 × columns + 1 intervals; the immutable stream is revisited only when dense. No latency guarantee for rebuilding a plan on large viewport changes. Snapshot memory is still O(N). Inspecting a large group still copies all its raw events.
- One cache per control, keyed by immutable data identity, exact window, column count and ShowTransitions. Moving the cursor or toggling grid does not rebuild the plan. Drawing visits at most 2 × columns bands plus columns markers per channel, not counting axis text/hatching primitives. Hatch primitive counts have their own bounded step; this is a geometric budget, not a measured frame-time guarantee. Hidden event rail skips marker planning.
- Third deterministic demo: 100,000 observations over 100 s, stable STOP, alternating RUN/FAULT burst, 1 s Bad region, stable RUN; second reference channel contains explicit gap. Zoom into burst, inspect raw groups and compare original durations. Existing two demonstrations preserved. Runtime acceptance includes quality patterns, true zoom, marker click agreement at DPI 100/150/200%, cursor, focus and screen reader.
- Console benchmark `scripts/benchmark.cmd`: one/four channels × 100k observations, columns 900/1350/1800, cold plan versus cache hit, exact duration scan and 10-event zoom. Counts and duration coverage asserted; elapsed times and managed allocations are diagnostic. Raster benchmark `scripts/benchmark-state-timeline-raster.cmd`: 1/4 channels × 96/144/192 bitmap DPI × dense-cached/dense-pan/zoomed, 3 warmups + 10 measured renders; 18 PNGs, CSV and environment file. Detached bitmap DPI does not emulate live TopLevel.RenderScaling. No runtime timings or images measured here.
- 14 new xUnit cases prepared (7 Fact, 7 InlineData). Existing demo count assertion updated from two to three; existing behaviors retained. SDK unavailable; no C# tests, compilation or raster benchmark executed. M10C PermissivePanel next, M9J5 remains pending on archived RC2.

Independent B4 integer-reference validation: 10,000 seeded overlap/marker-partition scenarios passed, including full signed-long span. This validates the formulas, not compiled C#.
