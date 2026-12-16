# M10E — AnalysisChart

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


> Nota di stato HANDOFF R1 (13/12/2026): le indicazioni di gate aperto o test non eseguiti nelle sezioni storiche si riferiscono alla rispettiva consegna. L’utente ha confermato il gate automatico cumulativo M11A5C positivo; non certifica retroattivamente gli ZIP archiviati. Evidenze finali non ricevute. Collaudi manuali e benchmark restano aperti. Vedi [M11_VALIDATION_RECORD.md](M11_VALIDATION_RECORD.md).

Status E1–E5 implemented in source, runtime acceptance pending. The Avalonia
control, two demo instances and consumer smoke are now present. Baseline M10E5;
version 1.2.0-dev.1 remains a development candidate. M9J5 remains deferred.

## E1 — Offline data contract

Unlike the live bounded StripChartRecorder, the chart receives an immutable
finite dataset from the host. No acquisition, persistence, timer, interpolation
or extrapolation is supplied. Every channel has a unique ordinal ID, a label,
a unit, an optional positive maximum gap in microseconds, and raw
`MicrosecondSignalSample` observations. The same application-defined time
origin must be used across channels. The host chooses how to handle duplicate
analog timestamps before import: input must be strictly increasing within each
channel, duplicates and regressions are rejected, never silently sorted or
collapsed. StateTimeline's simultaneous discrete-event semantics are unchanged.

Good and Uncertain values must be finite. Bad and Unavailable values, including
NaN/infinities, are retained as raw observations but excluded from extrema.
Undefined quality is rejected. Zero is a valid observation. A trace break
occurs at the first sample, at invalid samples, after invalid samples, or when
the gap between adjacent timestamps exceeds the explicitly supplied threshold.
With no threshold, no automatic temporal-gap heuristic is applied.

`FindRange` accepts closed timestamp bounds (including long.MaxValue); its
returned index range and `Summarize` use half-open index bounds. Nearest raw
sample selection uses binary search, exact timestamp differences, earlier
sample on ties, no extrapolation outside acquisition extent. Selection may
return an invalid-quality sample: E4 cursor logic exposes its quality and
provenance, never a valid numeric reading. E4 rejects snapping across a gap.

The source uses ReadOnlyMemory; callers must not mutate its backing storage
during construction. Dataset copies all samples, exposes read-only lists,
and retains no source sample-buffer references. Empty datasets and channels,
and single-point channels, are valid. Construction is synchronous, supports
cancellation (before allocation, periodically during validation/index build,
and before returning; a single array copy is not interruptible). Build on a
worker thread before assigning the future control on the UI thread.

## Memory contract

Limits chosen provisionally: 64 channels, 10,000,000 samples per channel,
1 GiB default retained payload budget (configurable). All descriptors and
aggregate payload sizes are checked before allocating the sample/index arrays.
`EstimateChannelPayloadBytes` allows host preflight before source allocation.
Budget is the sum of sample and summary array element sizes via Unsafe.SizeOf,
not total managed heap, OS working set, GC pressure, array headers, caller
buffers, labels, rendering cache or concurrently retained datasets. The caller
must budget separately for those, including old and new datasets during reload.
No guarantee that the maximum supported count can be allocated on every system.

Illustrative estimate assuming 24-byte samples and 28-byte summary elements
(actual sizes are obtained from the CLR): 10M samples = 240,000,000 B,
78,134 summary elements = 2,187,752 B, approximately 231 MiB per channel.
Four channels ≈ 924 MiB retained array payload alone; source buffers can add
another ~916 MiB. No benchmark or allocation guarantee is inferred.

## E2 — Exact multiresolution index

Leaves summarize up to 256 original samples; higher levels merge adjacent pairs,
including odd final nodes. Every summary records raw sample count, original
indices of first/last usable and min/max usable, union of observed quality flags
and presence of a discontinuity. Ties retain the earlier original index;
-1 means no usable index. HasDiscontinuity includes a break before the first
sample of the queried range (conservative for joining adjacent columns).
No raw sample is changed, reordered or replaced by an average. For empty ranges,
use the canonical Empty summary. The renderer must use quality flags and break
information, never connect endpoints blindly across mixed/gap buckets.

Example: 1025 observations → 5 leaves → 3 → 2 → 1. A range is resolved by
scanning up to 255 samples at each unaligned edge and selecting aligned powers
of two between them. Build O(N), index space O(ceil(N/256)), range queries use
bounded edge scans and logarithmic number of summary merges (level selection
also searches levels). Timestamp lookup O(log N). No per-query list allocation.

## E3 — Renderer and navigation

`AnalysisChart : Control` uses stacked independent visible-extrema scales (one
lane per channel), shared time axis in acquisition seconds, and a first-nonempty-
channel overview. Labels show unit and numerical scale endpoints; narrow labels
may use explicitly approximate `~` notation or omit values. Constant values
use a centered trace. No implicit common scale or conversion between units.
Increase control height for many channels; there is no internal lane virtualization.

`AnalysisChartWindow` is a closed sample window with positive geometric span.
Both endpoints are included, including long.MaxValue. Reuses only the geometric
navigation helpers from StateTimeline, not its half-open interval semantics.
`SetWindow` is explicit and may extend outside acquisition; `FitData`, `Zoom`
(factor < 1 zooms in), `Pan` clamp navigation to the dataset extent. Empty data
fits [0,1]; single timestamp gets a one-microsecond span. Assigning a new dataset
does not silently change a bound window; call FitData explicitly if desired.

Sparse mode (<= 2 samples per column) plots raw samples in time order; dense
mode queries each nonempty integer bucket for first/min/max/last and draws those
in original order. Bucket intervals exactly partition closed timestamps, using
ceil of (duration + 1) times column fraction, not float absolute times. Up to
4096 physical columns. First raw usable sample is a start, not a dropout;
its initial break is removed only in presentation. If a bucket contains a
break, extrema are isolated points, not connected within the bucket; adjacent
buckets connect only when their original usable endpoints are consecutive and
there is no break in the new bucket. No connection across invalid quality or
configured excessive gap. Dense geometry is a summary, not reconstructed raw
waveform. Uncertain traces use amber; the upper rail marks bad (pink), break or
unavailable (gray), or uncertain (amber), in that priority order. Raw flags
remain in the index. No samples outside the viewport are used to extrapolate;
no-samples and no-usable-samples are distinct. Overview uses the same algorithm
and its own cached full extent, with the current viewport highlighted.

Opt-in navigation (default passive): Ctrl+wheel zoom anchored on pointer,
Shift+wheel pan, Ctrl+Up/Down zoom, Shift+Left/Right pan, Home fit; overview
click centers the current span. Normal wheel remains with parent. No drag,
multitouch, external interpolation or autonomous acquisition. E4 adds A/B below.
Main and overview projections cache dataset identity, viewport and column count;
there is no per-frame raw scan. Reprojection costs up to a range query per
nonempty column per channel; benchmark in E5 before claiming timing.

Demo: 100k observations per channel (pressure and valve, extrema and quality
changes), and 10 µs window at 9e18 µs with a configured gap. Consumer covers
fit, zoom and pan. Ten xUnit cases prepared, not executed. Independent Python
reference verifies 10,000 integer partition cases (not C# execution); see
`evidence/M10E3-render-reference.txt` (previous M10 archive only) and the current `tests/reference/check-analysis-render-reference.py`.

## E4 — Cursors and measurements

`AnalysisCursorPair` stores two nullable requested acquisition timestamps, in one
styled property `Cursors`. `SetCursors(long?,long?)` replaces the pair atomically.
`Measurements` is a single immutable read-only direct property with requested
time delta and per-channel readings. `MeasureCursors(pair)` evaluates without
changing the selection. Requested cursor delta B-A and observed sample delta B-A
are exact decimal microseconds (including full signed-long domain). The value
delta is B-A in the original channel unit, using finite double arithmetic; an
overflow is explicit. Good and Uncertain endpoints produce a numeric delta;
Uncertain propagates to the result. No delta value for invalid/missing endpoints.
The sample time difference remains available for two raw observations even if one
is invalid: it describes timestamp separation, not a valid signal difference.
No cross-channel subtraction or implicit unit conversion; no interpolation.

Each channel uses binary search on original samples. Exact observation wins,
including Bad/Unavailable, which keep provenance but have no usable Value.
Between observations, reject any segment break (invalid neighboring sample or
configured excessive gap); otherwise choose nearest raw sample, earlier on ties.
No extrapolation outside acquisition extent, no snap to a sample outside the
closed viewport (OutsideVisibleSamples); do not substitute a different sample.
Expose requested time, actual sample time, signed offset, index, quality/status
and usable value. Cursors stay at absolute requested timestamps across pan/zoom
and data replacement; measurements refresh on each data/window/pair change.
Application can clear them explicitly. No source modification.

Click plot places A; Shift+click places B; A/B keys select active cursor and
initialize it at center if absent; unmodified Left/Right moves active cursor
by 1% of visible span (rounded to at least 1 µs); Esc clears both. Existing
navigation shortcuts unchanged. Pointer time is rounded relative to window
origin; both endpoints eligible. Passive by default; host-set cursors visible
without enabling operator navigation. A yellow, B ivory, separate label rows;
markers locate usable original observations at their actual snapped times.
Measurements do not invalidate cached trace plans. Two demo examples expose
measurement rows and summary, including a gap and large origin. 11 xUnit cases
prepared (10 methods, one two-case Theory); independent Python reference script
and evidence included. No .NET execution or raster validation.

## E5 — Performance and regression

Dense projection reuses the previous nonempty bucket's exclusive sample bound;
integer timestamp buckets are contiguous even when empty. The initial visible
range supplies the first and final bounds. Each intermediate nonempty integer
bucket requires at most one upper-bound lookup instead of two searches; once
all visible samples have been consumed the loop exits. Geometry, summaries,
quality, raw indices and closed endpoint semantics are unchanged. This reduces
lookup count, not necessarily total latency: summary edge scans, allocations,
labels and native drawing still have costs. Existing cache behavior unchanged.
Five xUnit cases prepared (three theory rows and two facts). The independent
Python comparison of old and new partitions passed 10,000 scenarios; see
`evidence/M10E5-performance-reference.txt` (previous M10 archive only; current script `tests/reference/check-analysis-performance-reference.py`). It is not a C# execution.

### Console benchmark (one dataset per process)

```powershell
.\scripts\benchmark-analysis-chart.cmd 100000 1
.\scripts\benchmark-analysis-chart.cmd 1000000 4
# Optional large cases, run individually after reviewing memory headroom:
.\scripts\benchmark-analysis-chart.cmd 10000000 1
.\scripts\benchmark-analysis-chart.cmd 10000000 4
```

Defaults 100k/1; accepts 10k–10M samples/channel, 1–4 channels. No change to
the no-argument legacy benchmark suite. Separate explicit invocation prevents
large allocations in normal validation. Preflight uses the retained payload
budget and an advisory GC-reported available-memory check (twice payload plus
256 MiB headroom); neither guarantees allocation success. At 4×10M, allow for
both original and copied buffers, CLR overhead and other processes. Run on a
64-bit system with adequate physical memory; the test may still fail. Source
generation and copy/validation/index construction are measured separately;
small warmup only, each large construction measured once. Record approximate
managed heap after source release and collection, actual retained array payload,
process lifetime peak working set (not isolated phase peak), GC counts and
current-thread allocations (not total native/managed allocation).

CSV records total, mean, p50, p95 and max time; per-operation allocation;
heap before/after; GC collections. Scenarios: range query, cold full/sparse
plan, cache hit, A/B updates including automation metadata, pan and zoom with
reprojection. Columns 900/1350/1800/4096. Assertions verify original extrema,
coverage, dense budget, sparse recovery, cache identity. Cache-hit timings
include assertion and stopwatch overhead; one-operation construction has no
statistical percentile meaning. No performance threshold or speedup certified.
Results under `artifacts/analysis-chart-benchmark/<UTC-run-id>/`.

### Detached raster benchmark

```powershell
.\scripts\benchmark-analysis-chart-raster.cmd
```

1 and 4 channels × 100k samples; 960×640 DIP; 96/144/192 bitmap DPI;
4 modes: cached, cursor, pan, sparse. Three warmup frames and 20 measured
frames per case; 24 PNGs, CSV with elapsed/mean/p95/max, current-thread
allocations and environment in `artifacts/analysis-chart-raster/<UTC-run-id>/`.
Detached bitmap uses fallback render scaling of 1; DPI changes output pixel
size, not attached TopLevel column scale. Native memory, compositor, monitor
scaling, keyboard/pointer routing and visual acceptance require a real desktop.
Do not treat these diagnostics as evidence until executed; no screenshots or
runtime timings included. E5 source complete; M10F1 follows in M10_PID_FACEPLATE.md; M10G gate open.

## Verification

Prepared M10AnalysisChartDataTests: 13 xUnit cases (12 methods, one two-case
Theory). Random range scan oracle, cross-block extrema and ties, invalid data,
quality, discontinuities, exact timestamp boundaries, copy isolation, budget,
cancellation and empty ranges. Runtime .NET tests not executed in this environment.
Independent Python reference verification is not execution of C#; see
`evidence/M10E2-index-reference.txt` in the previous M10F4/M10G archive for its historical result; the log and E2 reference script are not present in the current user snapshot. No theme, existing
controls or previous tests modified. No package publication.
