# Changelog

## Unreleased — M12A7 R1 (1.2.0-dev.1)

- Fix two xUnit2031 build errors in M12A6GaugeAvailabilityTests by using the predicate overload of Assert.Single. Same assertions, no analyzer suppression, no production or gate changes. User reported 2 errors and 0 warnings on the M12A7 cumulative build; no cumulative tests executed. Rerun M12A7 gate from fresh R1 extraction.

## Unreleased — M12A7 (1.2.0-dev.1)

- Prepare cumulative consolidation only: one launcher reuses actual Avalonia catalog capture and the unchanged full package gate, preserving child logs, manifest identities and exit codes. Add M12A validation record (112 expected targeted cases; 62 reported passed, 50 pending; V01–V18 visual acceptance pending). Production, demo, theme and tests identical to M12A6. No new runtime result, new instrument, screenshot or release promotion.

## Unreleased — M12A6 (1.2.0-dev.1)

- M11: distinguish a current reading from retained data. Add read-only GaugeBase.HasReading and RadialGaugeDial.IsAvailable; mask unavailable formatted values/deviation, hide radial needle and linear fill, show NO DATA in linear track, preserve numeric projections and existing IsAvailable default. Immediate automation refresh at availability transitions. Add eight demo examples and 10 targeted tests. A4–A6 tests pending, A1–A6 visual acceptance pending.

## Unreleased — M12A5 (1.2.0-dev.1)

- A7: signed deviation bar starts at actual normalized zero, shows clipped deadband and overflow chevron; scale without zero has explicit warning and no bar. Preserve numerical gauge contract and legacy raw formatting; add passive template renderer, six demo examples and 26 targeted tests. A4 remains pending (user asked to continue without reporting test results). A4/A5 runtime and A1–A5 visual acceptance pending.

## Unreleased — M12A4 (1.2.0-dev.1)

- A5/B8: missing permissive counts default to -1, UNKNOWN never permits; optional nullable IsAvailable can invalidate retained data; 0/0 requires explicit true. Preserve valid positive-count legacy integrations. DisplayReason hides stale reasons without writing host data. SignalQualityIndicator defaults to Unavailable and unknown enum values render unavailable. Observable default changes, no removed API. Add 14 targeted tests and demo examples. A1–A3 R1 targeted suites reported passed by user; raw logs and visual acceptance pending. A4 runtime pending.

## Unreleased — M12A3 R1 (1.2.0-dev.1)

- Fix missing `using Avalonia.Controls;` in IndustrialLamp for the boolean `PseudoClasses.Set` extension. All three targeted builds reported CS1061 (two errors each, no warnings) on Windows SDK 10.0.404; no A1–A3 tests executed. Keep all test cases, rendering, theme and dependencies unchanged. Subsequent R1 run reported all three targeted suites passed by user.

## Unreleased — M12A3 (1.2.0-dev.1)

- A3: isolate backlight opacity from the three alarm legends. Choose opaque contrasting ink for each phase, preserving lens colors, opacities, geometry, timer and alarm state transitions. Add two disabled demo examples and five targeted regression cases. A1–A3 validation and real screenshots pending; no public member changes.

## Unreleased — M12A2 (1.2.0-dev.1)

- A2: share gauge threshold evaluation and radial band partitioning; preserve Warning > Caution > Normal, inclusive status boundaries, NaN optional thresholds and existing availability/out-of-range rules. Fix lone upper thresholds, handle overlaps and preserve the original palette and public API. Add four single-threshold demo examples and 33 targeted test cases. M12A1 validation still pending; M12A2 implementation continued at user request. No .NET execution or new PNGs in this package.

## Unreleased — M12A1 (1.2.0-dev.1)

- M12A0 user-reported PASS: 13 targeted automated cases and four native Windows scenarios; A9/M2 not reproduced within the tested scope, no speculative fixes. Original logs not supplied.
- A1/B5: IndustrialLamp Fault/Unavailable dim the process lens and show distinct permanent vector markers; low-glow opacity mapping improves theoretical contrast, preserving defaults, normal nominal appearance, input range and blinking cadences. Observable presentation change; no public type/property removal. Add four demo examples and 11 targeted regression cases; compile/runtime/visual acceptance pending. Existing PNGs unchanged and pre-A1.

## Unreleased — M12A0 diagnostic preparation (1.2.0-dev.1)

- Approve CommandConfirmButton, KeySwitch, StackLight and EquipmentIndicator for the post-M12H tranche only. No new control implementation or version promotion.
- Add 13 targeted regression cases for audit M2 (ten one-way observable binding scenarios across both alarm types) and A9 (three Headless lifecycle scenarios). Add filtered Windows launcher with manifest check and original logs, and manual desktop deactivation procedure. Static evidence recorded; compilation and runtime results pending. Existing production, theme, demo, tests and screenshots unchanged. M2 assertions may intentionally expose failures on A5C; do not treat this as a release gate or weaken them.

## Unreleased — M12 PLAN R1 (1.2.0-dev.1)

- Record eight user-approved audit decisions, preserve the original external audit and map all 40 findings to M12A–M12H with verification criteria. Next: targeted A9/M2 reproductions (M12A0). Keep legacy controls, slider default, Industrial90 and host-owned process semantics. Plan only: no production, theme, demo, script, test or image changes; no new runtime result or release promotion. Original A5C local evidence remains outstanding.


## Unreleased — M11A5C HANDOFF R1 (1.2.0-dev.1)

- User confirms tests and cumulative validation passed on 13 December 2026. Final logs, exact counts and post-capture PNG not supplied; preserve the distinction between the locally validated checkout and this pre-capture documentation archive. Documentation and manifest only; visual acceptance, benchmarks and stable release decision remain open.

## Unreleased — M11A5C (1.2.0-dev.1)

- User-reported A5B Release build: zero warnings/errors; tests 1033/1038 passed, 5 failed, zero skipped. Disable test assembly parallelization to avoid shared Avalonia property metadata races. Stabilize Headless window geometry before pointer coordinates, assert capture and focus, strengthen PV/interlock gesture regression with real movement. No production code, theme, test case removal or assertion weakening. At this historical delivery the fixes had not been executed in .NET; subsequent user confirmation is recorded above.

## Unreleased — M11A5B (1.2.0-dev.1)

- Fix catalog capture and cumulative gate on hosts where Get-FileHash is unavailable. Shared streaming .NET SHA-256 helper; preserve all manifest comparisons, capture prerequisite, package checksums and prior evidence. User-reported capture blocked before export; runtime gate still pending. No runtime control or test changes.

## Unreleased — M11A5 (1.2.0-dev.1)

- Consolidate IndustrialKnob catalog, strict screenshot capture prerequisite, source-manifest evidence and cumulative validation instructions. Four regression cases prepared; existing controls and prior screenshots unchanged. Runtime, real capture and release approval pending.

## Unreleased — M11A4 (1.2.0-dev.1)

- Add optional independent PV marker and readout, signal quality for SP/PV, operator bounds preserving original detents, host interlock and explicit status. PV updates keep active/staged edits; SP quality, bounds and interlock changes cancel them. Reject outside-limit drag release; keyboard/wheel use authorized endpoints. Preserve 20 DIP SP readout gap. Add demo host controls, 24 xUnit cases including Headless and independent limit reference. No runtime gate yet.

## Unreleased — M11A3 (1.2.0-dev.1)

- Add opt-in relative mouse rotation, keyboard, focused wheel, continuous increments and directional detent steps. Optional SET stages a candidate; ValueRequested is an operator request only, never host acknowledgement. Preserve A2B readout spacing; acquired digits stay unchanged, preview pointer/ring amber with separate label. Cancel on context, focus or capture loss and guard reentrant request emission. Update three demo examples and prepare unit/Headless regressions; no runtime validation yet.

## Unreleased — M11A2B (1.2.0-dev.1)

- Separate the centered 184 × 40 DIP readout from the entire dial slot by 20 DIP for all three IndustrialKnob finishes. Keep the original display renderers, scale geometry and API. Add a 330° demo and three Headless layout cases (not run).

## Unreleased — M11A2 (1.2.0-dev.1)

- Add passive IndustrialKnob and original vector renderer with knurled, metal and grip finishes, independent scale ticks and detents, optional green segmented ring and shared seven-segment/5×7 diagnostic displays. Six previews; prior screenshots and RotaryKnob unchanged. 16 xUnit cases prepared including a Headless template test. No operator input until A3.

## Unreleased — M11A1 (1.2.0-dev.1)

- Add internal IndustrialKnob scale, configurable bounded geometry and single-use relative rotation preview. Continuous and discrete values, explicit dead zone, no wraparound or feedback mutation. 41 xUnit cases prepared and independent Python reference checks. Existing RotaryKnob, demo and theme unchanged; M10G runtime gate remains open.

## Unreleased — M10G2/G3 documentation consolidation (1.2.0-dev.1)

- Consolidate the user-provided 13 December 2026 source snapshot without changes to runtime, tests, scripts or images. Align handoff, roadmap, catalog and validation guidance with the current source.
- Record 9 demo families, 31 pages, 44 catalog PNGs, screenshot export, and 28 new regression cases including Avalonia.Headless. Existing eight historical PNGs retained.
- Regenerate the full source SHA-256 manifest. The nine historical evidence files absent from the user snapshot remain in the previous archive, not recreated. No runtime gate result or release promotion claimed.

## Unreleased — Presentation and alarm fixes (1.2.0-dev.1)

- Notify cursor bindings after sample, series and time window changes. Show consistent slider availability and accessible operator limits.
- Count only new alarm acknowledgements, preserve pending acknowledgements on latching changes and honor the annunciator panel column count.
- Preserve host automation values and bindings. Assign distinct IDs to repeated valve examples and cursor buttons.

## Unreleased — Instrument and operator fixes (1.2.0-dev.1)

- Report non-finite gauge readings and invalid scales as unavailable. Reject invalid knob requests and keep drawing coordinates finite.
- Return momentary switches to center when input is interrupted. Respect effective enablement and command availability across operator controls.
- Stop marquee and blinking timers on visual detachment and resume requested animations on reattachment.

## Unreleased — M10F4 / M10G gate preparation (1.2.0-dev.1)

- Compose opt-in passive AnalysisChart history and PermissivePanel diagnostics in PidFaceplate; independent immutable host data, explicit viewport, no automatic sampling or command authority. Add demo condition/history toggles, consumer smoke and seven prepared F4 xUnit cases.
- Add seven prepared M10 catalog/accessibility cases, include M9/M10 user contracts in the NuGet documentation, align package release notes and provide cumulative acceptance matrix. Runtime, benchmarks and acceptance not executed.

## Unreleased — M10F3 (1.2.0-dev.1)

- Add opt-in PID command section, one correlated pending request, explicit host acknowledgement, commit revalidation, reentrancy guards and separate target/status; never write feedback. Demo host controls, consumer smoke and 15 prepared xUnit cases; runtime gate open. F4 next.

## Unreleased — M10F2 (1.2.0-dev.1)

- Add passive PidFaceplate, three shared seven-segment readouts, LED diagnostics, independent PV/SP and OUT scales, SP reference, confirmed mode lamps, compact view, five demo examples and consumer smoke. 15 xUnit cases prepared; runtime gate open. F3 request workflow next.

## Unreleased — M10F1 (1.2.0-dev.1)

- Add immutable PID faceplate feedback model, independent scales and quality, explicit host grants and pure request assessment for confirmed modes. No controller, commands or UI yet. 34 xUnit cases prepared; runtime validation pending. F2 passive composition next.

## Unreleased — M10E5 (1.2.0-dev.1)

- Reuse contiguous AnalysisChart bucket bounds; preserve exact summaries and closed endpoints. Add five xUnit regression cases and independent partition comparison.
- Prepare opt-in console and detached raster benchmarks with unique output directories, memory preflight and CSV timing/allocation data. No .NET execution or timing certification; M10F next.

## Unreleased — M10E4 (1.2.0-dev.1)

- Add atomic A/B cursor pair, immutable per-channel raw measurements, exact signed time differences, nearest-sample offsets, explicit gap/quality/overflow states, keyboard and pointer navigation, actual-sample markers, demo measurement tables and consumer smoke. Eleven xUnit cases prepared; runtime validation pending. E5 benchmark next.

## Unreleased — M10E3 (1.2.0-dev.1)

- Add AnalysisChart vector renderer with independent lane scales, closed integer viewport, exact sparse and dense extrema projections, quality rail, cached overview and optional navigation. Two demo examples, consumer smoke and ten prepared xUnit cases. Runtime validation pending; E4 cursors next.

## Unreleased — M10E2 (1.2.0-dev.1)

- Add AnalysisChart E1–E2 offline immutable channel data, integer microsecond lookup, preflight payload budget, cancellation and exact hierarchical first/min/max/last index with quality and discontinuity flags. 13 xUnit cases prepared; Python reference checks separate from .NET. No renderer or demo yet; E3 next.

## Unreleased — M10D (1.2.0-dev.1)

- Add CounterDisplay D1–D4: exact decimal total/partial snapshot, host elapsed-hours helper, mechanical drums and shared SevenSegmentDial, explicit matrix diagnostics and authorized partial reset requests without local mutation. Seven demo instances, consumer smoke and 25 prepared regression cases; runtime acceptance pending. Next M10E.

## Unreleased — M10C (1.2.0-dev.1)

- Add PermissivePanel C1–C3, immutable host observations, independent startup/running diagnostics, required/advisory distinction, explicit unknown and host-reported bypass, visual-only filtering and original LED matrix summary. Three demo panels and consumer smoke; runtime acceptance pending. Next M10D.

## Unreleased — M10B4 (1.2.0-dev.1)

- Bound StateTimeline presentation by render columns; preserve exact sparse geometry and mark mixed dense columns explicitly. Cache bands/markers; stream exact durations and count dense event groups via binary searches.
- Add 100k-event demo, 14 regression cases, model and raster benchmarks. Runtime validation pending; M10C next.

## Unreleased — M10B3 (1.2.0-dev.1)

- Add opt-in StateTimeline navigation: exact integer cursor, anchored zoom, pan, raw event group inspection and visible durations. Extend demo, consumer and navigation tests; runtime validation pending.

## Unreleased — M10B2 (1.2.0-dev.1)

- Add passive StateTimeline renderer, immutable multichannel data and palette, atomic integer window, adaptive time axis, quality patterns and separate raw event rail.
- Two deterministic demo examples, 15 test cases and consumer smoke prepared. No compilation or runtime acceptance; next B3.

## Unreleased — M10A1 / M10B1 (1.2.0-dev.1)

- Remove per-lamp changing 0/1/? captions; enlarge the lens, retain fixed index and label, crossed amber unknown and separate optional register readouts.
- Add immutable StateTimeline channel snapshot, integer microseconds, half-open intervals, quality and exact durations; preserve simultaneous events in raw history.
- Model and structural tests prepared; renderer B2 next. No .NET execution or promotion.

## 1.2.0-dev.1 — M10A BitFieldIndicator (validation pending)

- Passive unsigned 1–64 bit readout, independent validity, MSB/LSB layout, labels, masked hexadecimal in the original LED font and optional binary.
- Six deterministic demo examples, regression and consumer tests prepared; no runtime validation. M9 RC2 remains frozen.

## 1.1.0-rc.2 — M9J4A dot matrix (validation pending)

- Replace ordinary TextBlock rendering in LedMatrixDisplay and LedMarqueeDisplay with original vector dot alphabet, red/green and existing palette, unlit diodes, brightness, and actual character spacing.
- Green product/version and red pending status in the release panel; glyph specimen in the LED tab. Seven-segment renderer unchanged.
- Preserve RC1 archive; new candidate identity, 17 additional test cases prepared, not executed. M9J5 remains pending; M10A next.

## 1.1.0-rc.1 — M9J4 source candidate (validation pending)

- Align package/runtime metadata and demo release label; keep assembly identity 1.0.0.0, file version 1.1.0.0.
- Full gate uses one PowerShell implementation with per-run logs, symbol inspection and package hashes; exact isolated consumer.
- Update version-specific tests and add four consistency cases. No control/theme changes.
- No compilation, test execution, packaging or publication. M9J5 deferred; M10 development on a separate candidate may continue.

## Unreleased — M9J3 catalog and validation gate

- Add no-pack development validation with per-run logs, M9 public API consumer and local source mapping.
- Add 12 catalog/metadata/gate test cases and manual evidence matrix; 84 demo instances retained.
- Mark historic screenshots; no runtime/theme/demo changes, no tests executed. M9J4 next.

## Unreleased — M9J2 consolidation

- Recheck switch and thumbwheel authorization/domain after synchronous property callbacks; prevent recursive operator commits.
- Cancel managed slider gesture on observable tick changes, compare snapshot before commit.
- Reject undefined signal quality and non-finite chart time windows; step-aware recorder labels and bounded dynamic gutter.
- Add consolidation regression cases; LevelMeter allocation strategy unchanged.
- No .NET execution or release promotion; M9J3 next.

## Unreleased — M10 priority selection (documentation)

- User selected BitFieldIndicator, StateTimeline, PermissivePanel, CounterDisplay, AnalysisChart and PidFaceplate as first tranche.
- Recorded proposed sequence and acceptance gates; other candidates retained in backlog.
- No runtime, tests, theme or release metadata changes; M9J2 remains next.

## Unreleased — M9J1 audit

- Static cross-control audit against M9I4 and original 1.0.0 source.
- Eight findings and closure plan in docs/M9J_AUDIT.md.
- Documentation only; runtime, tests, theme and metadata unchanged.
- No .NET validation or release promotion.

## Unreleased — M9I4 StripChartRecorder

- contiguous ring batch copies and stack/pooled microsecond conversion scratch;
- expanded acquisition, M4, range and separate desktop raster benchmarks;
- 11 xUnit cases prepared; 10,000 independent arithmetic ring transitions checked;
- no measured .NET performance or visual acceptance yet; M9J next.

## Unreleased — M9I3 StripChartRecorder

- numeric axes, shared window-only autoscale and opt-in acquisition-clock contraction hold;
- manual/adaptive bounded grid, independent grid/axes/legend, relative or acquisition-origin labels;
- two deterministic demos and 25 xUnit cases prepared; build, visual and benchmark gates pending.

## Unreleased — M9I2 StripChartRecorder

- atomic ordered single-series batch append, bounded ring eviction and retained time coverage;
- explicit relative microsecond API (bounded conversion to existing seconds storage);
- optional strict legacy ordering, configurable temporal gaps, opt-in invalid-quality nonfinite dropout markers;
- shared rendering diagnostics, bounded grid guard, deterministic batch demo and 29 xUnit cases prepared;
- build, UI and performance gates pending. Window autoscale and axes remain M9I3.

## Unreleased — M9I1 StripChartRecorder

- streaming M4 first/min/max/last per physical-width column and quality run;
- shared renderer/diagnostics traversal, explicit dropout and backwards-time breaks;
- static 10k sample spike/gap demo, migrated M8 budget and new deterministic tests;
- no public API or buffer changes; build, visual and benchmark gates pending.

## Unreleased — M9H3 IndustrialSlider

- opt-in staged pointer/keyboard input with separate operator limits and local ValueCommitted;
- preview does not write Value; cancellation, recovery and guarded automation requests;
- three additional demo examples and 47 xUnit model/API/automation peer cases prepared; runtime and cumulative gate pending.

## Unreleased — M9H1–H2 IndustrialSlider

- optional independent SP/PV feedback, quality and absolute deviation diagnostic;
- vector scale with distinct marks, native Track with vertical and reversed layouts;
- binding-preserving enabled-state coercion and read-only;
- ten demo examples and 37 xUnit cases prepared, not executed;
- operator limits and gesture commit added in subsequent M9H3; cumulative gate pending.

## Unreleased — M9G ThumbwheelSwitch

- added independent mechanical digit selectors, signed exact fixed-point decimal model;
- explicit or immediate local commit, operator limits, cancellation and interlock;
- eight demo examples and 41 xUnit cases prepared; M9C–M9G validation pending.

## Unreleased — M9F IndustrialSwitch

- added maintained lever/rocker, two or three stable detents, guard and independent feedback lamp;
- added gated operator selection, native position buttons and local commit event;
- eight demo examples and 49 xUnit cases prepared; M9C–M9F validation pending.

## Unreleased — M9E LevelMeter

- added passive vector multichannel bars, continuous/segmented and both orientations;
- independent quality, scale status, optional warning/overload and peak hold/decay;
- added four demo meters, xUnit cases and model/update benchmark; M9C–M9E validation pending.

## Unreleased — M9D ValveIndicator

- added passive vector valve symbols (gate, ball, butterfly, control);
- independent discrete state, position and quality, optional endpoint diagnostic;
- added demo matrix and contract tests; M9C/M9D cumulative validation pending.

## Unreleased — M9C TankDisplay

- added circular and rounded-rectangle level indicators, clipped vector fill,
  configurable aspect ratio and corner fraction, liquid/granular material;
- added atomic thresholds, independent hysteresis, signal quality and
  raw/normalized measurement separation;
- added Gauges demo and xUnit contracts; build and visual acceptance pending.

## Unreleased — M9B4 roadmap extension

- M9B tests and visual style accepted by user on 2026-12-13 (no log/count supplied);
- planned extensions to existing IndustrialSlider and StripChartRecorder;
- documentation only; consolidation moved to M9J.

## Unreleased — M9B SevenSegmentDisplay vector rendering

- added seven beveled vector bars, decimal point, signed numbers and separate units;
- added optional capacity enforcement (OF), invalid numeric status (Err),
  configurable bar thickness, slant and inactive segments;
- preserved the inherited API and formatted Text, with textual fallback and
  accessible readout; added demo samples and contract tests;
- accepted by user; not a published release.

## Unreleased — toggle switch visual refinement

- replaced the colored pin with a flat-color lever and hexagonal mounting nut;
- aligned the 9 px bolts, 4/1 px frame borders and 8 px lever stem with the
  existing Industrial90 controls, using the same solid gray palette;
- made the vector assembly scale uniformly, with a muted interlocked handle;
- preserved the toggle state, commands, bindings and interaction behavior;
- added an offscreen preview of ON/OFF and interlocked appearances.

## Unreleased — process and architecture diagrams

- added native `IndustrialDiagram` with observable nodes, groups, texts and
  routed connections, medium-specific colors and directional flow animation;
- added external operational/alarm state, selection, command-based details,
  zoom/pan, opt-in node positioning and keyboard navigation;
- added fourteen equipment symbols and a custom symbol-renderer extension;
- added batched host updates and validated schema-v1 JSON persistence;
- added a plant overview demo, reproducible PNG rendering and component guide;
- kept simulator integration deferred and restored the simulator working tree.

## 1.0.0 documentation update 1

### Screenshots

- added the seven complete demo-catalog screenshots under `screenshot/`;
- added a README gallery for Foundation, Lamps & LED, Gauges, Operator
  Controls, Trends & Screens, Alarm Indicators and Static & Release;
- included the screenshot gallery in the NuGet package;
- extended package validation and tests to require every PNG.


## 1.0.0

### Stable release

- first stable release of the reusable Avalonia industrial-control library;
- includes the complete Industrial90 theme and public control catalog;
- includes lamps, LED displays, alarm annunciators, gauges, operator controls,
  trends, oscilloscope, strip-chart recorder, industrial screens, alarm
  indicators, safety placards and bolted data plates;
- preserves deterministic interlock, acknowledgement, latching, reset and
  spring-return behavior;
- provides binding-safe Avalonia property handling and observable summary
  properties;
- uses bounded time-series storage, responsive marquee caching and
  pixel-decimated strip-chart rendering;
- includes accessibility metadata, keyboard operation and visible focus;
- ships with complete integration, API, accessibility, performance and release
  documentation;
- validated through Release build, the complete test suite, NuGet package
  inspection and standalone package-consumer execution.


## 1.0.0-rc.9 Hotfix 3

### Package-consumer gate

- disabled inherited Central Package Management in the generated standalone
  consumer project;
- the smoke project can now declare the exact candidate package version;
- library code, public API and package contents are unchanged.


## 1.0.0-rc.9 Hotfix 2

### Test contract

- removed the obsolete requirement for a `<c>TimeWindowSeconds</c>` XML-doc
  fragment;
- the strip-chart source test now checks the actual window and grid values used
  by the final header;
- production code and package contents are unchanged.


## 1.0.0-rc.9 Hotfix 1

### Test compilation

- escaped the XML attribute quotes in the package-consumer release-gate
  assertion;
- production code, package contents and release scripts are unchanged.


## 1.0.0-rc.9

### API cleanup

- removed release-candidate-only `StripChartRecorder.PaperSpeed`;
- strip-chart status now reports the actual time window and grid interval;
- retained the public toggle and rocker APIs while moving shared behavior to
  an internal helper;
- hardened automation-ID normalization and fallback behavior.

### Release gate

- package validation now targets the exact project version;
- package validation checks additional user and release documentation;
- added a standalone package-consumer restore, build and run gate;
- corrected the final validation label to `M8 RC6-D VALIDATION PASSED`.

### Documentation

- aligned README, package usage, public API, catalog, architecture, roadmap,
  handoff and release checklist with the final candidate.


## 1.0.0-rc.8 Hotfix 2

### Diagnostics

- strip-chart diagnostics now expose `QualityBreakCount`;
- strip-chart diagnostics now expose `UncertainPointCount`;
- the quality-decimation test verifies the deterministic 499-point,
  496-segment, two-break render plan;
- rendering behavior is unchanged.


## 1.0.0-rc.8

### Performance

- replaced shifting time-series lists with an O(1) circular buffer;
- added dictionary-backed series lookup and direct-series ingestion;
- made trend cursor readout lazy;
- removed LINQ allocations from range calculation and trend rendering;
- cached trace brushes, pens, gauge status brushes and numeric formats;
- coalesced high-frequency automation metadata updates;
- cached unchanged Avalonia automation attached properties;
- cached selector position labels.

### Diagnostics

- benchmark now includes warmup and bytes per operation;
- benchmark compares name lookup with direct-series ingestion;
- added optimized-path regression tests.



### Added

- release metadata through `IndustrialControlsRelease`;
- accessibility names, help text, automation IDs and live-region metadata;
- explicit keyboard contract for `SpringReturnSwitch`;
- shared Industrial90 focus adorner;
- public API and theme-coverage tests;
- bounded-buffer long-acquisition test;
- dependency-free benchmark smoke project;
- NuGet package content validation;
- release and integration documentation.

### Stabilized

- M0–M7 validated control families;
- deterministic capacity limits for time-series controls;
- Industrial90 theme inclusion contract;
- release packaging for `net10.0`.

### Release status

This is a release candidate. The stable `1.0.0` version is issued only after the local M8 gate and final manual validation.
