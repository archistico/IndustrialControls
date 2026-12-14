# Performance and memory

> Baseline M12F4B R2. Lo stato dei test e le prossime attività sono in [VALIDATION_STATUS.md](VALIDATION_STATUS.md) e [ROADMAP.md](ROADMAP.md); i riferimenti di lotto qui conservano il contesto tecnico storico.

> Nota di stato HANDOFF R1 (13/12/2026): le indicazioni di gate aperto o test non eseguiti nelle sezioni storiche si riferiscono alla rispettiva consegna. L’utente ha confermato il gate automatico cumulativo M11A5C positivo; non certifica retroattivamente gli ZIP archiviati. Evidenze finali non ricevute. Collaudi manuali e benchmark restano aperti. Vedi [M11_VALIDATION_RECORD.md](M11_VALIDATION_RECORD.md).

## M12E5 — Oscilloscope diagnostic benchmark

The [M12E5 run](M12E_VALIDATION.md) on 14 December 2026 recorded all 33 configurations. Performance review is pending.

`scripts\benchmark-oscilloscope.cmd` (also part of the E5 gate): for 512/4096/65536 capacity, prefill and then overwrite one capacity of indexed samples, single versus batch, with identical pre-generated blocks. Stopwatch elapsed, per-sample cost and current-thread managed allocation include acquisition validation and metadata updates, not fixture generation. Raster: 960×420 DIP, 96/144/192 bitmap DPI, legacy/roll/single-hold, three warmup and ten measured renders per configuration; window contains capacity/2 sample intervals for timed paths. Output 6 acquisition CSV rows, 27 raster CSV rows, 27 PNGs and runtime environment, in artifacts only. Detached platform raster diagnostic, not live compositor, monitor DPI, GPU or end-to-end frame rate. Managed allocations exclude native/other-thread allocations. No timing threshold or speedup claim before real measurements. Rerun on the same machine and backend for comparison; review software and actual monitor scaling separately.

## M12E2 — Planned oscilloscope measurements

See [M12E specification](M12E_OSCILLOSCOPE_SPEC.md), T24. Pre-E2 oscilloscope used List.RemoveRange on a full buffer; E2 uses bounded ring append and batch metadata coalescing. Batch validation stages the entire block. Measure rather than assume faster. Compare single/batch ingestion and raster rendering for 512/4096/65536 samples on the same machine and runtime; report allocations, density, DPI/backend and frame cost. No new timing results in E2.

## Bounded buffers

`TrendChart` and `StripChartRecorder` retain at most `MaxSamplesPerSeries` samples for each series.

`OscilloscopeDisplay` retains at most `MaxSamples` values.

When a capacity is reduced, existing buffers are trimmed immediately.

## Rendering density

`TrendChart` decimates only the visual sample set when the visible density exceeds the available horizontal pixels. Stored data remains bounded by the configured capacity.

## Benchmark smoke suite

```powershell
.\scripts\benchmark.ps1
```

The suite measures:

- bounded trend-buffer ingestion;
- gauge state updates;
- selector state transitions.

The benchmark is diagnostic rather than a hard timing gate because timing varies by hardware and runtime environment.


## RC2 allocation optimization

The RC2 hot paths use:

- circular sample buffers with O(1) overwrite;
- dictionary-based series lookup;
- optional direct-series handles;
- lazy cursor readout generation until first access, followed by a single
  queued refresh for a burst of changes. Direct reads still return the latest
  value immediately. Bindings to `TrendChart.CursorReadout` need no polling.
- cached brushes and pens;
- cached selector labels;
- coalesced accessibility updates for rapidly changing values.

The benchmark reports both total allocation and allocation per operation. Results must be compared on the same machine, runtime and build configuration.


## RC6-C rendering hardening

### LED marquee

The marquee caches the complete scroll source. A timer tick:

- advances an integer offset;
- fills a reusable character buffer;
- creates only the new displayed string required by the Avalonia property.

Source padding is rebuilt only when text, visible capacity or end pause changes.

### Strip-chart recorder

Dense series are decimated according to plot width. The renderer:

- avoids LINQ;
- reuses frame, paper, grid and trace pens;
- preserves first/minimum/maximum/last per physical-width column and
  contiguous homogeneous-quality run, ordered by source index;
- retains quality transitions and never connects across bad/unavailable;
- limits an ordered, uninterrupted homogeneous series to at most four
  selected points per column, with duplicate indices removed.

Column budget is floor(logical plot width × render scaling), at least one;
no pixel-perfect equivalence is asserted for transformed/subpixel-offset
plots or nonzero stroke widths. M4 uses a streaming O(N) pass with O(1)
auxiliary state and no history-sized allocation; drawing uses one callback
per visible series. Repeated quality transitions or backwards timestamps
can increase the count above 4 × columns. Diagnostics and rendering use
the same traversal. Isolated samples are represented by a dot.

The M8 historical 1-point-per-pixel gate is explicitly migrated: for
100,000 ordered good samples and 900 columns, 1,800–3,600 selected points
are expected on the existing dense sinusoid; quality-break count and
segments-per-connected-run assertions remain. Benchmark timings/allocations
are pending execution on .NET; the previous stable baseline is not replaced.

The benchmark includes a 100,000-sample render-plan diagnostic.


### Quality-aware render diagnostics

`StripChartRenderDiagnostics` distinguishes:

- selected drawable points;
- estimated drawable segments;
- `Bad`/`Unavailable` quality breaks;
- uncertain points retained by the decimator (not all source uncertain points).

`EstimatedSegmentCount` counts lines only, not the initial dot of each path.
`QualityBreakCount` counts invalid visible samples, not the number of
contiguous dropout intervals.

This prevents point-count assumptions from being used as a proxy for trace
continuity.


## Final strip-chart scale contract

`TimeWindowSeconds` is the authoritative horizontal time span and
`MajorGridSeconds` is the requested manual grid interval (M9I3 may coarsen it
for density or select an adaptive step). No physical screen-millimetre
conversion is claimed by the control.


## Stable baseline measurement

The benchmark output produced from the validated `1.0.0` ZIP is the
authoritative stable performance baseline. Record it together with the
validation output before publication.

## M9E LevelMeter (candidate)

One dispatcher timer per attached meter runs only while a peak is above its
live value; no per-channel timer. Sample updates publish a read-only snapshot
and automation text, so allocations are not assumed negligible. Channel count
changes trigger measurement; value changes invalidate rendering. The benchmark
smoke suite includes two-channel sample + peak advancement without graphics.
Benchmark not executed in preparation environment; no throughput claim.

## M9I2 acquisition (candidate)

Single-series batch validation is O(N); a double-seconds block uses no extra
copy before insertion. Integer input stages at most
min(block length, capacity) normalized samples (stack/pool from I4); discarded prefix is still
validated. A full-size or oversized block replaces the ring tail directly,
with one clock publication (if changed) and one invalidate per nonempty
accepted block. Coverage scans O(retained). No new capacity or throughput
claim. Compare legacy single calls, double batches and microsecond batches
at 100k in I4, including memory and notification counts. Grid loop capped
at 10,000 vertical lines in I2; replaced by bounded axes in I3.

## M9I3 axes (candidate)

Window autoscale adds an O(retained samples) scan per GetEffectiveRange; no
history copy. Grid work is bounded to 120 ticks per axis; label measurement
and legend allocations are not assumed negligible. Benchmark I4 must measure
fixed vs window autoscale, hold on/off, adaptive/manual, axes and legend
on/off, 100k retained samples and multi-channel cases. Rendering cost and DPI
remain unmeasured; no latency or allocation claim.

## M9I4 targeted consolidation (candidate)

- Partial batches use at most two contiguous span copies into the ring,
  after caller validation. Full or oversized batches still copy only the tail.
- Microsecond batches stage up to 128 retained samples on the stack, otherwise
  rent scratch from `ArrayPool<SignalSample>` and return it in `finally`.
  The pool may rent a larger bucket and allocate on a miss; this is not a
  zero-allocation guarantee. No scratch storage is retained by any recorder.
- No change to ordering, atomic validation, retention, M4, axes, or public API.
- Deterministic xUnit coverage: 11 cases (ring parity, stack/pool threshold,
  oversized blocks, rejection in prefix/middle/tail, history isolation).
- Independent arithmetic ring model vs FIFO: 10,000/10,000 transitions passed;
  the C# tests, build and measurements have **not** been run here (no SDK).

### Run model and acquisition benchmarks

```powershell
.\scripts\benchmark.cmd
```

The new cases use pre-generated 100k inputs, warm ring capacity, and current-
thread managed allocations. They compare seconds single-sample, seconds and
microsecond blocks of 100/1,000/100,000, plus one-sample microsecond batches.
They assert exact retained sample parity, clock publication counts (not actual
render counts), and M4 geometric budgets. M4 uses 1 and 4 channels with
100k samples per channel, 900 logical columns, diagnostic scale 1/1.5/2;
range measurements compare fixed, window-only and held autoscale on a 60s
window. Hold measurement is steady-state, not a dynamic contraction test.
Each planning/range case repeats 100 times. Times are diagnostic, not fixed
thresholds. Stopwatch overhead and pool misses may contribute to allocation.

### Run actual off-screen bitmap render diagnostic on desktop

```powershell
.\scripts\benchmark-strip-chart-raster.cmd
```

Uses the existing desktop platform bootstrap, no new dependencies. Writes
`artifacts/strip-chart-raster/strip-chart-raster.csv`, `environment.txt` and
24 PNGs. 1/4 channels x 96/144/192 bitmap DPI x four modes (fixed full,
auto manual, auto adaptive hold, auto traces-only); 3 warmups and 10 measured
renders per case at 960 x 420 logical units. Includes explicit bad/uncertain
intervals and a single-sample spike. PNG export is excluded from measurement.
Current-thread allocation excludes native and other-thread allocation.
Detached controls use the existing render-scaling fallback; bitmap DPI
is not live TopLevel.RenderScaling. The live window, compositor, frame
cadence, UI latency, per-monitor DPI and visual acceptance must still be
verified separately at M9J. No benchmark or raster output is shipped as a
measured result until the commands have been run on a desktop.

## M10B4 StateTimeline

`./scripts/benchmark.cmd` includes cold plan, cache, exact durations and zoom with 1/4 channels × 100k events, at 900/1350/1800 columns. `scripts/benchmark-state-timeline-raster.cmd` produces 18 PNGs, a CSV and environment file under `artifacts/state-timeline-raster`. Detached raster DPI is not live monitor scaling. See M10_STATE_TIMELINE.md for budgets and acceptance; timings not yet measured.

## AnalysisChart offline benchmarks (M10E5)

Explicit opt-in: `scripts\benchmark-analysis-chart.cmd 100000 1` or
`1000000 4`; up to 10M samples/channel only with sufficient memory.
`scripts\benchmark-analysis-chart-raster.cmd` prepares 24 detached raster cases.
See [M10_ANALYSIS_CHART.md](M10_ANALYSIS_CHART.md#e5--performance-and-regression)
for metric definitions, limits, scenarios and output locations. All .NET
measurements remain pending; independent Python lookup counts are not timings.

## M10G current baseline

Marquee, lamp and both alarm families suspend animation timers on visual
detachment and resume according to the requested state on attachment. This
contract is covered by OperatorAndLifecycleTests (Headless scenarios). Cursor
notifications are reactive and coalesced in the presentation regression suite.
No actual latency, allocation or raster measurements are supplied for this
baseline. Use the existing benchmark commands and preserve run-specific CSV/PNG
evidence; see M10_VALIDATION.md.


### M12F3

Generated automation metadata retains one observable property-store registration per field instead of creating/discarding a style registration on each value change. Equal values are ignored; overridden values can be updated while not effective and replayed on resubscription. Existing semantic refresh timing and text formatting are retained (including scope acquisition); reduction in allocations and CPU cost has not been measured. Compare with E5 in M12H; do not infer runtime gains from the static change alone.
