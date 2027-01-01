# Changelog

## IndustrialRockerSwitch · Compact illuminated style

- Add the `compact` style class: a rocker lit green, yellow or red by state, without an LED display. OFF is unlit by default or steady red with `ShowRedWhenOff`. Add host-reported `IsFaulted` and `FaultReason` to both styles.

## LED matrix · Single-row messages

- Scroll long text on one row in LedMatrixDisplay and in every embedded LED matrix, including PidFaceplate, instead of wrapping it onto extra lines. Text that fits stays still.

## L4 · Trend window boundaries

- Clip the incoming line at the left edge in TrendChart and StripChartRecorder. Add per-series StepHold for signals recorded on change, with optional expiry via MaximumGapSeconds.

## M20A1–A2 · Italian readouts

- Ship Italian resources for 223 state and diagnostic keys with English fallback. Localize push button status, tooltip and mechanical state descriptions, and default interlock reasons across ten operator controls. Preserve host-provided labels and reasons.

## M21A1–A2 · Host-controlled alarm indicators

- Add optional versioned alarm snapshots and occurrence-specific ACK and reset requests to both alarm indicators. Preserve autonomous mode by default.
- Skip replaced or removed targets during bulk ACK and reset. Ignore late responses for previous occurrences.

## M19A3 R5 · Read-only CRT history

- Enable local wheel and keyboard history navigation independently of host input. Set `ScrollbackEnabled` to false to reserve scrolling for application code. Leave wheel events available to the parent when the viewport cannot move.

## M19A3 R4 · Alarm priorities

- Align diagram alarm colors with both alarm indicators. Use a circle, square, diamond and double circle to distinguish priorities independently of color. Preserve fluid colors, acknowledgment symbols and blink behavior.

## M19A3 R3 · Operator input and status

- Ignore right, middle and mixed mouse presses on rotary knobs and selectors.
- Preserve blank selector captions, including the center of a spring-return switch.
- Omit cleared alarm details from diagram accessibility text.
- Show the compact push button interlock reason in a tooltip while preserving local host overrides.

## M12H1B4 FIX1 · Windows Python discovery

- Share interpreter lookup between validation and both H1 runners. Add a no-build startup check and support isolated Python script imports.

## M12H1B4 · Live chart diagnostics

- Add four L04 workloads, targeted H1 validation, quick and replicated chart runs with verified evidence archives. Desktop and .NET runs pending.

## M12H1B3 · Marquee and shared clock diagnostics

- Add nine visible-window variants with per-instance timing, raster and phase counts, and a five-second detach observation. Production controls unchanged. Desktop measurements pending.

## M12H1B2 · CRT and scope collection, L03 metadata probe

- Add h1-series to the existing runner, synthetic integrity checks, and three live DigitalGauge variants. Windows acquisition and desktop validation remain open.

## M19A3 R2 · Raised compact buttons

- Increase default compact bezel to 56 DIP. Add three grip ribs, a bevel and 3 DIP cap travel over a stationary skirt. Keep explicit sizes and standard templates unchanged.

## M19A3 · Compact IlluminatedPushButton

- Add opt-in square and round bezels, four live caption positions, configurable local illumination and four demo examples. Keep the standard template and host feedback independent.

## Annunciator and PID layouts

- Allow `compact lamp-left` to place the alarm lamp before the label. Align the three PID readout borders and use small lower-right units matching the active digit or matrix color.

## Horizontal selector

- Add a compact horizontal SelectorSwitch with two to five fixed positions, a selection light, pointer preview and release to commit. The demo shows three examples under Operator Controls → Switches & interlocks.

## Demo and alarm annunciators

- Start the catalog centered and maximized. Restore the previous window state when exiting fullscreen.
- Reduce annunciator spacing, extend the priority strip to the full inner height and add the optional `compact` class for label and lamp only.

## M12H1B — Initial performance diagnostics

- Add the L00 empty-window and L08 synthetic diagram probes to the demo, with six tests. Record the first three local M01–M03 runs per scenario and their limitations. Physical display and controlled baseline measurements remain open.

## M12H1A — Reproducible performance protocol

- Define 20 scenarios, including nine visible-window profiles pending instrumentation and a synthetic 10 Hz diagram. Keep runtime code and launchers unchanged. Measurements follow in H1B.

## M12G3C — Interaction and accessibility consolidation

- Consolidate 18 manual scenario groups and source-bound review register in unified gate; 15 Python reference checks, 93 prepared G cases included in unchanged 89 classes / 1,940 targeted / 2,844 cumulative expected. No production changes. Runtime and desktop acceptance open.

## M12G3B — Focus and layout review

- Audit all 48 ControlTheme declarations, shared focus geometry, opaque candidate contrast and direct minimum sizes. Extend existing review rows with live focus, action reachability, narrow host and non-color state criteria; no new captures or production changes. Fourteen Python checks passed; 89 classes / 1,940 targeted / 2,844 cumulative expected unchanged. Desktop evidence open.

## M12G3A — Accessibility inventory

- Review 81 visual types (48 catalog surfaces, 33 support types), metadata routing, host precedence and focus roles. Add reproducible inventory, 13 Headless cases and native UIA/keyboard checklist. No production changes. 89 classes / 1,940 targeted / 2,844 cumulative expected; thirteen Python checks in the gate. Runtime and visual acceptance open; next G3B.

## M12G2C — Operator gesture lifecycle

- Cancel pending slider/knob/momentary interactions on window deactivation or ancestor hiding; guard managed slider release against synchronous context invalidation and reentrant commit. Eight Headless cases prepared; 88 classes / 1,927 targeted / 2,831 cumulative expected. Twelve Python references passed; CLR and native desktop checks deferred. Next G3A.

## M12G2B — Operator increment and directional snap fixes

- Internal guarded decimal round-trip relative increment for RotaryKnob, continuous KnobScale and managed slider keyboard; preserve binary fallback and native legacy mode. Search represented uniform ticks directionally without merging explicit ticks or changing acquisition/drag. Retain all G2A cases, correct nine legacy assertions and add 22 (38 total); 87 classes / 1,919 targeted / 2,823 cumulative expected. Twelve Python references passed, CLR/input and performance deferred; next G2C.

## M12G2A — Operator increment characterization

- Inventory B13: continuous binary64 drift, uniform slider tick backward jump and near-duplicate; preserve native slider legacy mode, fixed-point digits and detents. 16 cases prepared (9 legacy characterization, 7 invariant), 87 classes / 1,897 targeted / 2,801 cumulative expected. Twelve Python checks executed; CLR and desktop deferred. No production changes. Next G2B.

## M12G1C — Diagram input lifecycle

- Preserve capture ownership, cancel invalidated gestures on node replacement/removal, disabled/hidden context, zoom and changed render scale at next move; guard selection callback reentrancy. 13 new Headless cases (34 total), 86 classes / 1,881 targeted / 2,785 cumulative expected. Eleven Python checks executed; CLR and desktop validation deferred. No renderer or demo changes. Next G2A.

## M12G1B — Diagram input corrections

- Ctrl+vertical wheel zoom, ordinary/horizontal wheel bubbles, platform tap tolerance with 4 DIP fallback, sticky drag threshold, hover tooltip refresh on model/viewport changes and invalidation on exit/replacement/detach. Retain G1A coverage and add nine Headless cases (21 total). 86 classes / 1,868 targeted / 2,772 cumulative expected. No renderer changes; demo instruction text updated. Runtime validation deferred; next G1C.

## M12G1A — Diagram input characterization

- Document current wheel, drag and tooltip paths; prepare 12 Headless input cases (including legacy defect characterization to update in G1B). No production or demo changes. 86 classes / 1,859 targeted / 2,763 cumulative expected. Eleven reference checks passed directly; CLR and desktop evidence remain deferred.

## M12F5C — Static graphics consolidation

- Enforce the reviewed zero-candidate lexical guard even on inventory regeneration; extend source completeness checks to docs, screenshots and integrations. Keep production, demo, CLR tests and gallery unchanged. F5 runtime acceptance, B7 and C1 remain open; next M12G1A. Expected counts unchanged.

## M12F5B2 — Remaining fixed resources and conservative cleanup

- Convert fixed chart and face resources to immutable equivalents; ValveDial lazy per-instance geometry cache with unchanged vertices. Keep dynamic theme resources and series-owned brushes/pens; remove an unused internal slider converter, retain regression parsers, correct DiagramJson limit diagnostic. Fourteen CLR cases prepared; 85 classes / 1,847 targeted / 2,751 cumulative expected. Eleven reference checks passed directly; CLR, visual and performance evidence deferred. Next F5C.

## M12F5B1 — Fixed graphics resources

- Make TankDisplay default fill and TankDisplay/ValveIndicator status brushes immutable; convert fixed brushes/pens of 11 dials. No palette, geometry, host brush, theme, raster or CRT changes. 16 CLR regression cases prepared, 84 classes / 1,833 targeted / 2,737 cumulative expected. Eleven reference checks passed directly; CLR and visual gate deferred. F5B2 covers remaining charts, geometry, XAML and helper review.

## M12F5A — Graphics ownership inventory (15/12/2026)

- Static lexical inventory of graphics and related resource declarations across M0–M17, risk classification, helper/asset review and F5B regression plan. No runtime, demo or CLR test changes. Eleven Python checks passed directly; CLR, PowerShell and visual evidence remain deferred. Expected counts unchanged.

## M12F4G3C — Localization gate consolidation (15/12/2026)

- Integrate the existing Python reference suite into the full evidence gate; shared reference-only path, per-check logs, fail-fast. Add pending page/configuration review index to catalog evidence. Align canonical checklist and handoff with 83 classes / 1,817 targeted / 2,721 cumulative expected. Ten Python checks passed directly; no CLR, PowerShell or visual run. B7 remains open; next F5A.

## M12F4G3B — Contrast and catalog capture audit (15/12/2026)

- Static opaque palette audit (8 text pairs and 8 candidate state pairs); no production changes. Add catalog capture diagnostic to existing demo and unified evidence gate: 35 pages, two nominal sizes, three raster densities, 414 expected PNGs and layout TSV. Ten Python checks passed; no new CLR test cases, build or graphic evidence. G3C next, B7 remains open.

## M12F4G3A — Matrix resource audit (15/12/2026)

- Static audit of 98 glyph masks, 216 neutral keys and 110 bounded captions; retain documented SI aliases, no font or runtime changes. 34 CLR regression cases prepared, 83 classes / 1,817 targeted / 2,721 cumulative expected. Nine Python checks; CLR and visual evidence deferred. Next G3B.

## M12F4G2E — Text inventory (15/12/2026)

- Static M0–M17 inventory: 189 source files, 216 neutral resource keys, 2,787 candidate source lines. Classify host text, fixed legends, UI actions, assistive metadata and legacy language contracts; no runtime changes or satellites.
- Deterministic reference check added to existing reference mode. 8/8 Python checks passed; no new .NET cases or runtime evidence. Next F4G3A; counts remain 1,783 targeted / 2,687 cumulative expected.

## M12F4G2D — Operator and counter presentation (15/12/2026)

- 70 neutral resource keys; state-derived switch/selector/knob/slider/counter captions, unchanged host captions. Knob contexts and slider PV readout no longer parse English status text. One new read-only slider property and one binding; no renderer or layout change.
- 24 regression cases prepared: 82 classes, 1,783 targeted / 2,687 cumulative expected. Runtime, visual and C1 benchmark evidence deferred; next F4G2E.

## M12F4G2C — PID presentation (15/12/2026)

- 42 neutral resource keys; preserve readout values, host text, request correlation and feedback/ACK independence. No AXAML, renderer or public API changes.
- 15 regression cases integrated into the unified gate: 81 classes, 1,759 targeted / 2,663 cumulative expected. Runtime, visual and C1 benchmark evidence deferred; next F4G2D.

## M12F4G2B — permissivi e interlock (15/12/2026)

- Conteggi tipizzati e risorse neutre; sostituiti cinque binding di dettaglio, nessuna variazione geometrica o del modello.
- 12 casi nuovi integrati nel gate esistente: 80 classi, 1.744 mirati / 2.648 cumulativi attesi; collaudo C1 e B differito su indicazione utente. Prossimo F4G2C.

## CRT11 FIX1 C1 — consolidamento matrix e script (15/12/2026)

- Baseline FIX1 confermata dall’utente: test PASS e visivo OK riferiti. Libreria, asserzioni di test, font e asset invariati.
- Benchmark diagnostico raster/vettoriale predisposto nella demo: 72 misure e 24 PNG attesi, nessun risultato .NET o visivo acquisito.
- Tre ingressi pubblici clean/run/validate, modalità mirata matrix integrata senza wrapper temporaneo; 79 minimi mirati preservati nel gate generale. Oracoli Python conservati in tests/reference.
- Roadmap M12F4G2B invariata, F5 esteso all’audit sistematico delle risorse grafiche statiche mutabili. Versione 1.2.0-dev.1 invariata.


## Unreleased — CRT11 FIX1 HANDOFF R1 (1.2.0-dev.1)

- Adopt user FIX1 with reported test PASS and visual OK (15/12/2026). Preserve incremental matrix raster, marquee Span reuse, seven-segment leading blanks, immutable drawing resources, fullscreen shortcuts, package script output fix and all six new test cases. Update unified gate coverage to 79 classes / 1,732 targeted and 2,636 cumulative expected; no new runtime count or release promotion. Consolidate current documentation, retain historical validation records and plan dedicated matrix benchmark then M12F4G2B. No production, demo, test, benchmark or screenshot changes in handoff.

## Unreleased — CRT11 candidate (1.2.0-dev.1)

- Add declarative CRT live catalog page, host-only sample actions, actual-window capture and 3 regression cases (169 CRT expected; cumulative minimum 2,630). Extend independent NuGet consumer and add unified M13–M17 gate: 34 staged PNGs, 86 previous geometry rows and 24 managed benchmark measurements. Preserve all library and prior test bytes. No runtime result or release promotion.

## Unreleased — CRT10 candidate (1.2.0-dev.1)

- Export CrtTerminal and data contracts from the validated CRT09 baseline; OneWay styled properties, read-only accessible text and offset, explicit input permission, guarded owned buffer, weak owner subscription, host metadata precedence. Preserve software renderer, default Fast, font and scroll semantics. Add 8 proposed cases (166 CRT expected; cumulative estimate 2,627), update CRT02 visibility assertions and add validation launcher. No SDK run or release promotion.

## Unreleased — CRT09 user-validated development baseline (1.2.0-dev.1)

- Adopt user-supplied `IndustrialControls-main.zip` as the validated development baseline (15/12/2026); preserve all source, test and script bytes. Fast default (40% scanline), optional 18% vignette, revised glyphs and 40 box-drawing characters, reusable raster/BGRA/bitmap, internal CRT09 terminal with cursor, Blink, bounded typewriter, host-mediated input and anchored scrollback. Add CRT09 lab, 7-class/158-case CRT validation launcher, continuous monitor and cleanup scripts. Reported local p95 managed timings documented in PERFORMANCE.md; no raw run evidence or new cumulative test result supplied. No release promotion. CRT10 audit/API next proposed; residual CRT07/08 optional.

## Unreleased — CRT06A candidate (1.2.0-dev.1)

- Add per-face optical lookup, retain CRT06 reference for byte-exact comparison, candidate Fast/Classic/Retro presets with unchanged defaults. Add 11 proposed cases; 75 classes / 1,703 targeted, 2,607 cumulative expected. Add one-command benchmark with CPU timings, allocations, setup and five expected Avalonia PNGs. No measured results, no new API, shader or animations.

## Unreleased — CRT06 candidate (1.2.0-dev.1)

- Add static software optical compositor and immutable normalized settings: three phosphor palettes, bounded inverse curvature, alternating scanlines and monochrome mask. CrtFace retains neutral green by default and caches its bitmap by frame/settings; CRT05 probe stays isolated. Add 22 proposed cases and nine expected Avalonia captures; minimum 1,692 targeted / 2,596 cumulative, not measured. No public API, package or animation changes.

## Unreleased — CRT05 candidate (1.2.0-dev.1)

- Add isolated demo SkSL probe with identity/alternating-line test, unchanged CRT04 fallback and local native resource scope. Explicit demo references to existing desktop dependencies Avalonia.Skia 12.0.5 and SkiaSharp 3.119.4. Add 9 proposed tests and launchers for raster captures, CPU timings and live backend diagnostics. Minimum 1,670 targeted / 2,574 cumulative, not measured. No production source, API, theme, clock or geometry changes; shader adoption and GPU/CPU gate open.

## Unreleased — CRT04 candidate (1.2.0-dev.1)

- Add internal static CRT face, uniform geometry, metal frame and cached BGRA bitmap from CRT03; preserve all cells, immediate row scroll at bottom, no new public API or effects. Add 15 proposed cases, focused launcher and isolated capture route (six PNGs expected). Minimum 1,661 targeted / 2,565 cumulative, not measured. Previous runtime gates open.

## Unreleased — CRT03 candidate (1.2.0-dev.1)

- Add original MIT ASCII bitmap alphabet, immutable indexed 640×480 framebuffer, per-owner content-based cache and static Intense/Inverse/Blink semantics. Reference atlas generated from bitmap masks (not Avalonia). Add 26 proposed cases and focused launcher (71 classes, 1,646 minimum; cumulative minimum 2,550). No public API, native rendering resources, effects, clock, dependencies or changes to prior source/test/demo assets. Runtime and visual gates open.

## Unreleased — CRT02 candidate (1.2.0-dev.1)

- Implement the internal 80×30 ASCII buffer, combined cell attributes, deferred wrap, bounded circular history, immutable viewport/history snapshots and synchronous post-commit notifications. Add 63 proposed test cases and focused regression launcher (70 classes, 1,620 minimum; cumulative minimum 2,524). No public API, graphics, font, clock, dependencies or changes to prior source/test/demo assets. .NET execution and previous gates remain open.

## Unreleased — CRT01 proposal (1.2.0-dev.1)

- Extend the canonical CRT plan in place with a candidate 80×30 / 640×480 contract, bounded buffer, API, optical effects, fallback and lifecycle, plus vector reference in three phosphor colors. Documentary proposal only, M16C2 gate open. All production/demo/test/script/gallery files preserved; no new tests, runtime evidence, font or dependency.

## Unreleased — M16C2 candidate (1.2.0-dev.1)

- Prepare one cumulative M13–M16 Release/package/consumer gate, 69 focused classes / minimum 1,557 and cumulative minimum 2,461; verify 86 geometry rows and 31 real PNGs, stage four catalog captures, preserve detailed logs and source/package hashes. Extend public consumer with EquipmentIndicator passive defaults and independent zero/missing/overflow observations. No source, xUnit, registered screenshot or release-version changes; R2/FIX1 runtime, visual review, registration and manual acceptance remain open.

## Unreleased — M16C1 R2 (1.2.0-dev.1)

- User reports two CS0234 build errors in M16B1EquipmentFaceTests (lines 114 and 116). Explicit global::Avalonia qualification for both immutable drawing resource type assertions. No assertion, production, demo, launcher or expected-count changes; build and tests pending.

## Unreleased — M16C1 candidate (1.2.0-dev.1)

- Add EquipmentIndicator live catalog page in Diagnostics / Equipment, three independent MVVM hosts, eight external observation/display simulation buttons and staged real PNG capture. Add seven proposed integration cases including real MainWindow navigation and mouse input. Entire library, prior tests and gallery preserved. No new runtime or visual acceptance; C2 remains open.

## Unreleased — M16B2 candidate (1.2.0-dev.1)

- Publish passive EquipmentIndicator, EquipmentKind/State and immutable EquipmentSnapshot, OneWay styled properties, read-only summary, shared metadata and default theme hosting the unchanged B1 face. Add 12 proposed regressions and update historical internality assertion to public API contract. No animation, timers, live catalog or release promotion. Runtime, FIX1 and B1 visual gates remain open.

## Unreleased — M16B1 candidate (1.2.0-dev.1)

- Add internal static EquipmentFace/EquipmentDial/EquipmentPilotDial for Motor, Pump and Fan, independent state/quality/speed, existing seven-segment and 7×9 renderers, immutable static drawing resources. Add standalone real preview CLI and 85 proposed test cases; no public API, live catalog or timer. M15 FIX1 and all existing library renderers preserved. Runtime, captures, visual acceptance and M15C2 gate open.

## Unreleased — M16A2 R4 FIX1 (1.2.0-dev.1)

- Integrate the user-supplied FIX1 verbatim: replace shared mutable StackLightDial drawing resources with immutable brushes and pens, independent of the UI dispatcher. Drawing parameters, Render body, geometry, all other sources, tests and scripts unchanged. Regenerate the stale manifest and reconcile canonical documentation. No explicit new runtime counts or visual result supplied; no gate promotion.

## Unreleased — M16A2 R4 (1.2.0-dev.1)

- R3 compiles; C1 7/8, outer tab selected but its content is detached with zero bounds. Run the existing MainWindow regression in a dedicated per-test headless session initialized with the real Demo.App and its compiled App.axaml, not late window-local themes. Preserve assembly, visual-tree, visibility and geometry assertions; add selected-content/template assertions and diagnostic presenter details. No navigation behavior, AXAML, library, renderer, other test or count changes. R4 runtime and desktop startup remain open.

## Unreleased — M16A2 R3 (1.2.0-dev.1)

- User reports R2 build failure CS0436 (exit 1, no new tests executed). Remove three duplicate linked demo source files from test project; retain the compiled demo project reference and existing friend-assembly access. Assert identity of all three factory/host pairs and StackLightDemoView in the existing real MainWindow regression. No warning suppression, production changes, navigation changes or count changes. Build and runtime remain pending.

## Unreleased — M16A2 R2 (1.2.0-dev.1)

- User reports 7/8 C1 cases (exit 2), with real MainWindow navigation failing at the visual panel lookup, not at construction. Separate outer and inner tab realization; share navigation with live StackLight capture and keep independent visual-tree, visibility and geometry assertions. Bounded dispatcher/layout passes with diagnostic failures; no synthetic content or relaxed tests. Library, AXAML, EquipmentIndicator model and test counts unchanged; runtime confirmation pending.

## Unreleased — M16A2 candidate (1.2.0-dev.1)

- Internal EquipmentIndicator observation model, independent raw/effective quality and speed, five-digit rounding/overflow, marker semantics and additive neutral resources. 84 new cases; 66 focused classes / minimum 1,453; cumulative expected 2,357. No public API, renderer, animation or demo change. M15C2 R2 startup and unified gate remain open; no runtime result.

## Unreleased — M16A1 design preview (1.2.0-dev.1)

- Candidate EquipmentIndicator contract and Industrial90 vector reference for motor, pump and fan. Design only, production/test/script parity with M15C2 R2. Startup and unified gate remain open; no acceptance or new runtime result.

## Unreleased — M15C2 R2 (1.2.0-dev.1)

- User reports startup NullReferenceException in MainWindow constructor, line 30 (StackLight demo content assignment). Compose the demo via a declarative AXAML host with standard ContentControl styling, remove the generated-name dereference, resolve the visible panel during capture, add a real compiled MainWindow startup/navigation test. Library, renderer and gallery unchanged; runtime confirmation pending. Focused minimum 1,369 / 65 classes; cumulative minimum 2,273.

## Unreleased — M15C2 (1.2.0-dev.1)

- User confirms M15C1 R2 tests and visual validation OK; no numeric log or PNG supplied. Unified M13–M15 cumulative/package/consumer/capture gate prepared (2,272 minimum, 65 classes / 1,368 minimum, 77 geometries / 27 PNGs expected). Public StackLight package smoke added. Production, xUnit tests and artwork unchanged. Runtime execution, real PNG import, registered gate and remaining manual checks open.

## Unreleased — M15C1 R2 (1.2.0-dev.1)

- User reports 6/7 C1 cases passed, one actual-button test failed (expected Fault, actual FlashFast). Align the input fixture with Demo/App.axaml (Fluent Dark + Industrial90), drain pending headless resize/layout before pointer input and assert a real Click; check mode cycling separately. Test-only changes, no runtime verification here; production code, screenshots and expected counts unchanged.

## Unreleased — M15C1 (1.2.0-dev.1)

- Live StackLight demo in Lamps & LED / Signal towers: 3/5/1 modules, one-way MVVM inputs, independent host observations and text summaries, external simulation controls. XML docs and staged real capture launcher; no PNG generated here. 7 new cases, 65 focused classes / minimum 1,368, cumulative expected 2,272. B2/C1 runtime and M13/M14 C2 open; renderer, clock, README/gallery unchanged.

## Unreleased — M15B2 (1.2.0-dev.1)

- Public StackLight API and immutable snapshots, opt-in 650/220 ms shared-clock phases, lifecycle cleanup, phase-independent accessible summary and host overrides. Preserved B1 renderer/geometry/palette; no demo, screenshots or clock changes. 38 new cases, 64 focused classes / minimum 1,361, cumulative expected 2,265; no .NET run here. M13/M14 C2 and M15C1/C2 remain open.

## Unreleased — M15B1 HANDOFF R1 (1.2.0-dev.1)

- User reports M15B1 tests passed and visual validation OK. No command, measured count, log or additional PNG received. Consolidate current status and entry instructions; preserve static renderer, all sources, tests, scripts, README and assets. Historical provenance retained in existing history, redundant operational recaps removed. M13/M14 C2 still open; next M15B2.

## Unreleased — M15B1 (1.2.0-dev.1)

- Static internal StackLight Industrial90 renderer: approved fixed geometry, ribbed lenses, shared existing lamp palette, horizontal/vertical orientation, shape-coded diagnostics and wrapped legends. 38 new cases; 63 focused classes / minimum 1,323; cumulative expected 2,227. Capture launcher prepared for 14 layouts / 6 real PNGs, not executed. No public API or timers, no change to README/gallery.

## Unreleased — M15A2 (1.2.0-dev.1)

- Internal immutable StackLight module/snapshot model, independent raw quality and mode, fail-closed optical presentation, neutral captions and phase-independent summary. 59 new cases; 62 focused classes / minimum 1,285; cumulative expected 2,189. User approved A1 Industrial90 concept; preserve it in B1. Runtime tests deferred; no public API, renderer, timer, README or gallery change.

## Unreleased — M15A1 (1.2.0-dev.1)

- Specify StackLight candidate API and immutable ordered 1–5 module snapshot, independent host optical modes/quality, vertical/horizontal geometry, accessible legend and opt-in shared-clock animation plan. Documentation only; M13/M14 gates deferred; no new tests or runtime changes.

## Unreleased — M14C2 (1.2.0-dev.1)

- Prepared combined M13/M14 cumulative Release/package/consumer gate, minimum 2,130, 61 focused classes / 1,226 minimum, 63 geometry rows and 20 real PNGs expected. Public KeySwitch consumer smoke; staged/registered catalog states tracked separately, both manual checklists pending. No new xUnit cases, runtime changes or screenshots; no executed gate.

## Unreleased — M14C1 (1.2.0-dev.1)

- Live KeySwitch examples and one-way MVVM synthetic host with separate receipt, apply/reject and independent observation; public XML documentation and staged real-capture exporter. Six new cases, 61 focused classes / minimum 1,226, cumulative minimum 2,130. No runtime logic/renderer change or new gallery PNG; tests and captures deferred.

## Unreleased — M14B2 (1.2.0-dev.1)

- Public KeySwitch and immutable request/observation/configuration contracts; explicit detent/legend selection, separate removal, keyboard adjacency, single-use gesture revisions, lifecycle and command cleanup, generated metadata. Same B1 renderer and layout; 24 new cases, 60 focused classes / minimum 1,220, cumulative minimum 2,124. Runtime tests deferred; no new screenshots, demo or promotion. M13C2 remains deferred.

## Unreleased — M14B1 (1.2.0-dev.1)

- Passive KeySwitch vector dial and internal Industrial90 face. Two or three observed positions, independent confirmed key presence, fixed 104 DIP bezel, two standard 7×9 rows, full neutral captions at 340 DIP; custom label fallback preserves host text. 39 new cases; 59 focused classes / minimum 1,196; cumulative minimum 2,100. Capture launcher prepares 45 geometry rows and nine PNGs, not executed here. No public API or host dispatch; M13C2 still deferred.

## Unreleased — M14A2 (1.2.0-dev.1)

- Internal KeySwitch model with immutable position configuration, independent observed mode/key quality, fail-closed host gates, per-action availability, single-use gesture revisions, reentrancy protection and distinct select/remove requests. Nine neutral captions, 59 new cases, 58 focused classes / minimum 1,157, cumulative minimum 2,061; execution pending. No public API, template, renderer, demo or gallery changes; M13C2 remains deferred.

## Unreleased — M14A1 (1.2.0-dev.1)

- KeySwitch candidate specification and schematic: two/three maintained positions, host-owned observed mode and key presence, distinct select/remove requests, default deny and R5 display contract. M13C2 validation deferred at user request; recovery gate retained. Documentation only; no new runtime, public API, tests, screenshots or PASS.

## Unreleased — M13C2 (1.2.0-dev.1)

- Prepare cumulative Release gate (minimum 2,002; 57 focused classes / 1,098 minimum), extend local NuGet consumer smoke to CommandConfirmButton, verify nine real preview PNGs / 18 geometry rows and one live catalog capture, archive evidence with source/package hashes. Staged and registered catalog states distinguished; real PNG import and manual acceptance pending. Update package release notes without version change. No new xUnit cases, runtime, renderer, demo, README or gallery changes; no new PASS.

## Unreleased — M13C1 (1.2.0-dev.1)

- Live CommandConfirmButton sample under Operator commit, three initial states, host MVVM bindings and independent observed feedback; 5 new cases, 57 focused classes / minimum 1,098, cumulative minimum 2,002. XML API comments, staged real catalog capture with source and PNG hashes; final tag/PNG registration pending C2. Preserve all 47 current images and user README. No runtime logic or template changes; no new PASS.

## Unreleased — M13B2 (1.2.0-dev.1)

- Public CommandConfirmButton and CommandConfirmState, reusing the R3 face: separate release gestures, host gates, focus/lifecycle cancellation, one logical shared timer while armed, command subscription cleanup and revalidation after dispatch-state notification. 22 new integration cases, 56 focused classes / minimum 1,093, cumulative minimum 1,997. R2 PASS reported; R3/B2 validation pending. Correct B1 narrow-host regression with explicit 270 DIP override; update preview diagnostics to require matrix at all standard widths. No renderer, other controls, README or gallery changes; isolated simulated-request lab available, live catalog demo and package acceptance remain C1/C2.

## Unreleased — M13B1 R2–R3 (1.2.0-dev.1)

- R3: use zero additional character spacing only on the confirmation face so all five standard statuses fit at 280 DIP; preserve pitch and geometry. R2 tests reported passed; new R3 capture and run pending.
- R2: fix five reported Focusable failures by setting local focus/hit-test values on the three preview parts at template application. Select matrix by actual state width (short states fit at 280 DIP); keep fixed geometry, standard pitch and complete fallback. Five added cases: 13 B1, 55 focused classes / minimum 1,071, cumulative minimum 1,975. Preserve original R1 user screenshot separately; new gate and captures pending. No changes to existing controls, model, template, README or gallery.

## Unreleased — M13B1 (1.2.0-dev.1)

- Internal non-operational confirmation face with two 74-DIP optical buttons, amber local-arm indication, compact R5 status and narrow-host text fallback. Five neutral resource keys; existing public templates and A2 model unchanged. 8 new cases; 55 focused classes / 1,066 minimum including A2/F4G2A and 6 existing release-contract cases; cumulative minimum 1,970. Dedicated 9-PNG capture pending. Replace README verbatim with user version (15 images; Catalog retained in guide), adapt its existing screenshot-selection contract without dropping complete gallery coverage. No new runtime PASS or visual acceptance.

## Unreleased — M13A2 (1.2.0-dev.1)

- Internal confirmation model with explicit host gates, single-use ARM/EXECUTE, monotonic expiry, context invalidation and reentrancy/exception protection. 38 deterministic cases; 53 focused classes / 1,052 minimum including pending F4G2A gate; cumulative minimum 1,962. No public API, templates, timers or gallery changes; runtime validation pending.

## Unreleased — M13A1 (design only; 1.2.0-dev.1)

- Draft CommandConfirmButton contract, state transitions, cancellation, candidate API and Industrial90 sketches. Two distinct ARM/EXECUTE gestures, separate CANCEL, host authorization and feedback boundaries. Approval and F4G2A focused gate required before M13A2. No production, demo, tests or gallery changes; cumulative minimum remains 1,924.

## Unreleased — Roadmap revision / M12F4G2A (1.2.0-dev.1)

- Gallery refresh: import 47 real M12F4G2A demo PNGs provided by the user, including 16/16 verified README captures; record source identity and validation limits. Preserve code, templates, tests, scripts, roadmap sequence and eight historical family screenshots.

- README refresh R2: fix reported selection preflight failure by deriving image names directly from README.md, explicitly checking exact demo targets and capture file sets. Optional `-CheckOnly`; dynamic image count. No runtime, demo, test, roadmap or PNG changes.

- User prioritizes the five approved new controls M13–M17 before resuming the remaining M12 localization and full-catalog consolidation. Preserve existing IDs and explicit H4 decision; focused F4G2A baseline gate still pending. Expand README to 16 real-capture references and add staged capture/import script; existing PNGs remain historical until actual refresh. Production, demo sources, and tests unchanged.

## Unreleased — M12F4G2A (1.2.0-dev.1)

- F4G1 R2 all tests reported passed, no log/count. Vessel captions from typed readings rather than English string parsing; 23 neutral keys, three template bindings only, no geometry change. 13 new cases; 52 focused classes / 1,014 minimum, cumulative minimum 1,924. Roadmap expanded into macro/meso/micro with dependencies and exit gates. Runtime validation pending.

## Unreleased — M12F4G1 R2 (1.2.0-dev.1)

- Reported F4F5 class failure (5/6): test checked local visibility on a dial hidden by its parent. Assert effective visibility and verify fallback/matrix/fallback transition without changing production or case counts. Re-run pending.

## Unreleased — M12F4G1 (1.2.0-dev.1)

- F4F6 tests reported OK by user, no log/count. Embedded neutral English resources for 22 elemental state captions; clarify returned alarm acknowledgement in automation help, no changes to templates, enum, renderer or mechanics. 11 new cases, 51 focused classes / 1,001 minimum, cumulative minimum 1,911. F4G2 composite strings and F4G3 visual/package gate remain open. No .NET run here.

## Unreleased — M12F4F6 (1.2.0-dev.1)

- F4F5 tests reported passed by user; no log or actual count. F4F6 changes only IndustrialScreen header status with width-aware short 7x9 caption and full text fallback. Chart renderers and R5 matrix renderer unchanged. Four new cases, 50 focused classes / 990 minimum, cumulative minimum 1,900. Runtime and visual validation pending.

## Unreleased — M12F4F5 (1.2.0-dev.1)

- Maintained switch state/status and legacy annunciator state use compact R5 7×9 matrix rows. Only two production themes changed; preserve backlit alarm lenses, all mechanics, renderer, demo and existing tests. Six new cases, 48 focused classes / 971 minimum, cumulative minimum 1,896; runtime and graphic review pending. Next F4F6.

## Unreleased — M12F4F4 (1.2.0-dev.1)

- Conservative review of IndustrialKnob, PidFaceplate, BitFieldIndicator, CounterDisplay and LevelMeter; retain user R5 production and demo byte-for-byte. Five protection cases (three source composition checks, two headless UI checks), 41 focused classes / 834 minimum, 1,890 cumulative minimum. No new runtime results. Next F4F5.

## Unreleased — M12F4F3 R5 (1.2.0-dev.1)

- Adopt user-supplied 7×9 matrix revision, visually accepted on 15/12/2026; supersedes assistant R3/R4. Compact embedded rows, fixed pitch, adaptive permissive details, channel-aligned level readouts, radial half/full dial-only and capture audit. Received register reports 1,885/1,885 Release tests, zero skipped; original log not attached. Focused launcher: 40 classes / 829 minimum. This handoff changes documentation and manifest only; all user code, tests, scripts and images preserved.

## Unreleased — M12F4F3 R2 (1.2.0-dev.1)

- Fix reported CS0234 in M12F4F3StatusReadoutTests.cs:66 using `global::Avalonia.Controls.Shapes.Ellipse`. The three-ellipse assertion remains intact. Windows build of library, benchmarks and demo succeeded in R1; test build failed. R2 rebuild pending; production and demo sources, launchers and test counts unchanged (817 focused / 1,873 cumulative minimum).

## Unreleased — M12F4F3 (1.2.0-dev.1)

- Selector, interlock and quality matrix readouts with full-text fallback for unsupported/long host labels. Permissive counts split into three complete lines, existing lamps and aggregate preserved. 22 new cases, 39 focused classes / minimum 817 executions; cumulative minimum 1,873. 24 planned comparison PNGs. Runtime and visual validation pending.

## Unreleased — M12F4F2 (1.2.0-dev.1)

- RotaryKnob and IndustrialSlider: scoped segmented readouts, illuminated units and distinct confirmed SP/PV; unchanged mechanics, models and commands. Long composite messages retained. Slider minimum height 145 DIP. 16 new cases, 35 focused classes / 740 minimum, 1,851 cumulative minimum. 18 paired PNGs planned; F4F1–F2 validation pending.

## Unreleased — M12F4F1 (1.2.0-dev.1)

- F4E R3 visual acceptance provisional per user; no new explicit R3 test result. Tank/Valve external segmented readouts and two-line matrix status, preserve symbols, model and independent quality/feedback. 15 new cases; 30 classes / 599 minimum, 1,835 cumulative minimum. 24 planned comparison PNGs; F4E report corrected to R3 geometry. No runtime executed here.

## Unreleased — M12F4E R3 (1.2.0-dev.1)

- User reported tests passed on F4E R2 and requested three small visual refinements: centered lens in the light-gray bezel, no light shadow, and an additional 20% symmetric reduction when pressed/latched.
- Pushbutton lens keeps the same launcher/test counts as R2 (26 focused classes / 476 minimum; cumulative minimum still 1,820). Runtime not executed here.

## Unreleased — M12F4E R2 (1.2.0-dev.1)

- R1 user-reported targeted tests and manual validation OK except pushbutton state visibility. R2 isolates optical full range, recessed cap/shadow and command status, without changing domain semantics or standalone lamps. Ten added cases, 476 targeted / 1,820 cumulative minimum; 18 comparison PNGs planned. R2 runtime pending.

## Unreleased — M12F4E (1.2.0-dev.1)

- IlluminatedPushButton: circular 56 DIP cap, stationary 74 DIP bezel and caption plate, existing lamp palette/clock/diagnostics and M12B4 command semantics. Ten new cases, 26 focused classes / 466 minimum executions, 1,810 cumulative minimum; 12 planned comparison PNGs. Validation deferred, no new PASS.

## Unreleased — M12F4D (1.2.0-dev.1)

- External radial readout only: segmented value, illuminated unit and matrix status; legacy internal readout preserved by the existing arc rule. Nine new cases, 21 focused classes / 419 minimum executions, 1,800 cumulative minimum. Separate radial capture with internal reference. User authorized deferring F4C–D validations; no new PASS or visual approval.

## Unreleased — M12F4C R4 (1.2.0-dev.1)

- Demo-only capture diagnostics: 48 arranged-layout rows, flags, assembly fingerprints and 52-entry manifest. R3 library, test suite and existing images unchanged. No new runtime results; 377 targeted / 1,791 cumulative minimum unchanged. Visual approval pending.

## Unreleased — M12F4C R3 (1.2.0-dev.1)

- Fix gauge-only unit frame (numeric adapter strips suffix); preserve autonomous renderer behavior. Constrain display width, reserve DeviationGauge margin and isolate LinearGauge track. Eight new geometric tests at minimum/capture dimensions; 31 F4C cases, 377 targeted minimum, 1,791 cumulative minimum. Initial F4C tests passed per user; 48 captures received, two original evidence images retained. R2/R3 runtime and visual approval pending. No change outside the three gauge themes and scoped segment path.

## Unreleased — M12F4C R2 (1.2.0-dev.1)

- Ported gauge units inside the electronic readout window for DigitalGauge, LinearGauge and DeviationGauge.
- Increased DeviationGauge header spacing to restore top margin above the segmented readout.
- Adjusted LinearGauge vertical readout placement to avoid overlap with the track area.
- Updated targeted tests and canonical documentation for the revised visual contract.

- F4C: separate numeric segment windows and fixed Unit for three gauges; DigitalGauge status matrix. Classic baseline templates retained in demo only, real comparison launcher (48 expected PNG), same data/DIP sizes. No model/API or excluded template changes. 23 new cases, 19 focused classes / minimum 369 executions; cumulative minimum 1,783. SDK absent in preparation environment; runtime and graphic approval pending.

## Unreleased — M12F4B R2 HANDOFF R1 (1.2.0-dev.1)

- 14/12/2026: utente conferma «test passati» dopo R2; il launcher include F1–F4B, 34 classi, minimo 556 esecuzioni. Non disponibili log e totale effettivo. E5 resta ultimo gate cumulativo riferito (1.670); minimo atteso 1.760. Nessuna approvazione grafica implicita.
- README ridotto ad abstract con immagini reali; galleria completa ed esempi in docs/CONTROL_GUIDE.md, guida in PACKAGE_USAGE.md, stato unico in VALIDATION_STATUS.md, vecchi riepiloghi consolidati nella cronologia. Contratti di package/test asset e cattura adeguati, senza riduzione dei casi. Nessun cambiamento runtime; collaudo del nuovo packaging pendente. Prossimo F4C.

*Le voci sottostanti descrivono lo stato dei singoli incrementi alle rispettive consegne; per quello corrente consultare docs/VALIDATION_STATUS.md.*

## Unreleased — M12F4B R2 (1.2.0-dev.1)

- User R1 log: source checks, Release clean and production library build succeeded; test compilation failed on xUnit2031, with no tests run. Replace the single filtered Assert.Single call with its predicate overload; no assertion removed, no analyzer suppression, no production changes. Retain the R1 clean rebuild launcher (34 classes, 556 executions). R2 runtime pending, expected cumulative minimum 1,760.

## Unreleased — M12F4B R1 (1.2.0-dev.1)

- R1: user-reported CS0117/CS1061 before tests. Source archive contains all three members; local cause unconfirmed. Launcher checks declarations, cleans Release outputs, forces a non-incremental build of the test project and its project reference, then runs the same 34 classes with `--no-build` (segment suites first). No production or test changes. Fresh extraction recommended; runtime gate remains open, no new PASS.

## Unreleased — M12F4B (1.2.0-dev.1)

- SevenSegmentDisplay/Dial: replace typography fallback with vector Err; blank remains blank (PID/knob overlay), preserve dash masks, explicit Err/OF and opt-in capacity. A dedicated vector plus cell accepts explicit leading +; original Text and accessible diagnostic remain available. No public member removed; arbitrary messages migrate to LedMatrixDisplay. Demo and consumer extended; M9/C4 expectations updated, no cases deleted. 27 new cases, 556 targeted executions expected, cumulative minimum 1,760. Runtime and visual approval pending; F2 user-reported PASS.

## Unreleased — M12F4A (1.2.0-dev.1)

- Inventory of fixed legends and electronic readouts; F4A–G sequence recorded. Eight internal Industrial90 state colors, identical RGB and brush semantics. 19 new cases, no runtime result. F2 user-reported PASS; F1 coverage not independently confirmed; F3 pending. Expected cumulative minimum 1,733.

## Unreleased — M12F3 (1.2.0-dev.1)

- B6: stable generated automation bindings at Style priority, replay latest hidden value, skip equal changes, guard nested refreshes. Local values and local bindings remain authoritative; ordinary host styles applied after construction covered by regression, same-priority ordering not redefined. Generated ID spelling unchanged and not guaranteed unique; explicit persistent host IDs recommended. No visual or public API changes. 13 new cases; F3 launcher 269 executions including 256 regressions. F1–F3 pending: 44 new cases; expected cumulative minimum 1,714. E5 reported PASS retained. No release promotion.

## Unreleased — M12F2 (1.2.0-dev.1)

- Shared internal pure alarm state rules for AlarmAnnunciator and BacklitAlarmIndicator, preserving their public API, property publication order, host condition ownership, ACK/RESET, repeated Activate difference and separate appearance. Clock, panels, palette and theme unchanged. 12 new tests, 214 regression executions (226 total in F2 launcher). At F2 delivery: 31 new cases pending; subsequently F2 tests OK reported by user, minimum expected cumulative 1,701. User E5 PASS preserved. No release promotion.

## Unreleased — M12F1 (1.2.0-dev.1)

- M4: one shared deadline scheduler per owning dispatcher, seven logical timers, same-interval blink synchronization, monotonic phase, idle native driver stopped, no catch-up bursts. Existing nominal intervals and PID TimeProvider preserved. Four historical white-box test classes adapted; 19 new cases, 156 regression executions, no runtime result yet. E5 user-baseline PASS preserved; no release promotion.

## Unreleased — M12E5 (1.2.0-dev.1)

- Scope lab: deterministic indexed feed, configurable mode and waveform, explicit arm/disarm, raw Legacy comparison, DC/gaps/quality/spikes. Independent NuGet consumer exercises frozen Single and explicit legacy reset. Seven new acceptance cases. Unified gate expects at least 1,670 tests, 631 targeted across 30 classes, 47 catalog PNGs; benchmark records six ingestion and 27 detached raster configurations. Original E5 delivery changed no library production code. User local baseline subsequently corrected immutable OscilloscopeDisplay pens and nullable xUnit data; documented gate passed 1,670 tests, zero failed/skipped; 47 catalog captures and 33 benchmark scenarios. Visual and performance review remain open; no release promotion.

## Unreleased — M12E4 (1.2.0-dev.1)

- A6 timed rendering: fixed time window and immutable synchronized frames, true clipping in both axes, integer-adjacent physical-column first/min/max/last decimation with boundary samples, quality runs, overflow and actual trigger marker, explicit legacy index/reference labels and live/history metadata. No changes to acquisition, trigger, public API, demo or theme. 32 targeted cases and 115 regressions, runtime deferred; minimum cumulative expected 1,663.

## Unreleased — M12E3 (1.2.0-dev.1)

- A6 trigger state machine on each validated raw indexed sample: Rising/Falling, exact fractional crossing, bounded immutable synchronized window with pre/posttrigger and gap/quality flags. Roll default; Auto acquisition-time free run, Normal automatic rearm, Single explicit arm/disarm and frozen frame. Configuration/session and quality transitions reset candidate; preserve raw acquisition. Timed rendering remains pending E4, legacy renderer and demo unchanged. 55 new cases and 60 regression executions; runtime deferred. Minimum cumulative expected 1,631.

## Unreleased — M12E2 (1.2.0-dev.1)

- A6 acquisition foundation: bounded circular storage for both paths, explicit timed sessions, indexed immutable samples and quality, atomic validation of blocks, local timebase and Roll window. Legacy renderer unchanged; timed drawing deliberately pending E4, trigger pending E3. 32 targeted cases and 28 regression executions, runtime deferred.

## Unreleased — M12E1 (1.2.0-dev.1)

- A6 specification only: timed and sample-index legacy paths, host-declared frequency/index, real timebase, trigger modes, capacity, gap/quality and bounded acquisition/frame contract. 24 planned acceptance scenarios; no production, demo, script or test changes. Deferred runtime count unchanged (minimum cumulative 1,544). Next E2.

## Unreleased — M12D3 (1.2.0-dev.1)

- M9/B13 (TrendChart portion): measured multiline legend with +N overflow and text ellipsis, real clipped intersections and edge chevrons instead of clamped plateaus. Cursor restricted to visible-window raw samples, explicit per-channel NO DATA, configurable acquisition/relative/host-anchored clock labels. 26 new cases, 91 regression executions, consumer smoke and demo. Runtime/visual validation deferred; next E1. RotaryKnob increment portion remains G2.

## Unreleased — M12D2 (1.2.0-dev.1)

- M8: TrendChart window-only autoscale and optional acquisition-time contraction hold (default zero), sharing the recorder range helpers without changing its behavior or the base contract. Empty/invalid-only window immediately uses configured fallback and resets hold. Safe vertical mapping for extreme finite endpoints, demo comparison, 28 new cases and 63 regressions, consumer smoke. C4–C8/D1–D2 runtime and C3–C8/D1–D2 visual reviews deferred; next D3.

## Unreleased — M12D1 (1.2.0-dev.1)

- M7: reuse physical-column first/min/max/last decimation in TrendChart; preserve peaks and acquisition order, split backward time and optional explicit temporal gaps. Retain disconnected invalid-quality markers, uncertain runs and singleton points. Add MaximumGapSeconds (null default), dense demo, 21 targeted cases and 70 historical regressions in launcher; package consumer smoke extended. M12C/D1 validation deferred; autoscale, clipping, legend and cursor follow in D2/D3.

## Unreleased — M12C9 (1.2.0-dev.1)

- Consolidation only: add cumulative gate and visual matrix; capture 46 PNGs into local evidence without overwriting tracked catalog images, require at least 1,469 successful tests and all 430 targeted M12A–C cases. No runtime or test source changes. C4–C8 tests and C3–C8 visual review deferred; next M12D1, no release promotion.

## Unreleased — M12C8 (1.2.0-dev.1)

- B11: add DisplayStatusText; the legacy ONLINE token follows IsOnline without writing host bindings. Preserve custom captions and status colors. Replace uniform veil with static noninteractive scanlines. Three demo examples and 15 targeted cases; 17 M6 regressions retained. Record approved post-M12H CrtTerminal plan, no new terminal implementation. C4–C8 runtime and C3–C8 visual checks deferred.

## Unreleased — M12C7 (1.2.0-dev.1)

- B9: independent optional tank limits through additive nullable factory and properties. Preserve legacy constructor, double properties and deconstruction; explicit NaN remains invalid. Validate only present limits and their gaps, draw only configured marks, preserve fill and quality semantics. Add three demo examples, 32 tests and package consumer coverage. C4–C7 runtime and C3–C7 visual checks deferred.

## Unreleased — M12C6 (1.2.0-dev.1)

- M17: change NOTICE header to blue and italic, render all six placard icons with passive vector geometry instead of font glyphs. Preserve IconGlyph legacy and host-owned title, text, level and icon. Add three demo examples, 13 new tests and update one historical NOTICE palette expectation; 26 M7 regressions retained. HMI-only symbols, not certified signage. C4–C6 runtime and C3–C6 visual review deferred.

## Unreleased — M12C5 (1.2.0-dev.1)

- M14: add separate 5×7 masks for m/k/n/s/h and ²/³/‰/€; preserve all 89 original masks, µ/μ aliases, remaining uppercase aliases and 7×9 padded-cell geometry. Add comparative SVG, five demo examples and 16 new tests; adapt the historical ASCII alias assertion without removing coverage. C4–C5 runtime and C3–C5 visual approval deferred.

## Unreleased — M12C4 (1.2.0-dev.1)

- M13: reserve sign capacity only when leading zeros and LimitToDigits are enabled; remove padding only, preserve significant digits and unrestricted legacy formatting. Render dash placeholders as vector segments, retain decimal and unit capacity rules, fallback text and Err/OF. Add 29 targeted cases, reclassify one historical single-dash vector without reducing test count, add four demo examples. C4 runtime and C3–C4 visual approval pending. Exclude generated artifacts from delivery archives.

## Unreleased — M12C3 (1.2.0-dev.1)

- Fit the marquee window to the matrix viewport, cell dimensions and spacing. Keep intrinsic width independent of the scrolling window.

## Unreleased — M12C2 (1.2.0-dev.1)

- Scale compact radial dials, omit the repeated full-circle endpoint and move the readout below custom arcs. Preserve decimal precision for zero and near-zero deviations.

## Unreleased — M12C1 (1.2.0-dev.1)

- Implement LinearGauge orientation and optional ticks, panel depth and bezel geometry in Industrial90. Collapse blank panel subtitles and bezel titles and units.

## Unreleased — M12B9 (1.2.0-dev.1)

- Use immutable status brushes for IlluminatedPushButton across dispatchers. Include the IndustrialKnob capture and verify cumulative MTP counts and PID package consumer results with `scripts/validate-m12b9.cmd`.

## Unreleased — M12B8 R1 (1.2.0-dev.1)

- B8 run: 42/48 passed, 6 template failures, 0 skipped. Load IndustrialControlsTheme in both Headless fixtures before creating PidFaceplate; production code and assertions unchanged. Original log retained in docs/evidence/M12B8/tests.log; R1 rerun pending.

## Unreleased — M12B8 (1.2.0-dev.1)

- B12: SP/OUT text accepts either decimal separator with one culture-independent meaning, never grouping. Reject mixed/repeated separators, internal whitespace, malformed/nonfinite input. Preserve sign, exponent, numeric API and request/feedback contracts. Update input hints, accessible names and diagnostic; retain invalid drafts. 48 targeted cases prepared; B1–B8 pending (166 cases).

## Unreleased — M12B7 (1.2.0-dev.1)

- B1: move DeviationGauge limits and IndustrialSlider snap defaults to Avalonia metadata; inherit unchanged RangeBase and Slider defaults. Styles and bindings can override constructor defaults; local values retain priority. No automatic snap resolution, input rewrite or change to DeferOperatorCommit=false. Add fractional styled demo and 12 targeted cases. B1–B7 pending (118 cases).

## Unreleased — M12B6 (1.2.0-dev.1)

- M15: add CancelPendingRequest(Guid), NotConfirmed and optional PendingTimeout (zero by default). Preserve numeric enum values and exact correlation, feedback ownership, existing acknowledgement semantics before the deadline and host-side grants. Capture duration at emission, check monotonic elapsed time, stop dispatcher timer on detach or completion; reattach checks elapsed time. No transport cancellation, automatic retry or inferred rejection. Add 17 targeted tests, consumer smoke and two demo host actions. B1–B6 pending (106 cases).

## Unreleased — M12B5 (1.2.0-dev.1)

- M6: Toggle/Rocker TryToggle now uses native OnClick, including inherited IsThreeState cycle, routed Click and Command. Null becomes UNKNOWN, with neutral dial and no asserted lever position. New read-only IsIndeterminate; IsOn remains false for null. Intentional behavior change: null -> false in the native cycle, rather than null -> true in the old TryToggle; Command may now execute. Host assignments remain non-command updates. Preserve native handled-click suppression. Existing internal-helper regression adapted to the public method, preserving assertions. 34 targeted cases and two demo examples. B1–B5 pending (89 cases).

## Unreleased — M12B4 (1.2.0-dev.1)

- M5/B3: independent mechanical Toggle latch rendered as an inset face; transient press uses the same fixed render transform without Padding changes and is suppressed when CanInvoke is false. Add optional Title for accessible name, retain text Content fallback and host overrides. Existing command semantics and lamp feedback unchanged. Two demo examples and ten targeted regressions. B1–B4 runtime pending (55 cases).

## Unreleased — M12B3 (1.2.0-dev.1)

- M2 not reproduced in A0; preserve executable behavior and existing binding tests. M3: document host/simulation ownership of alarm condition methods and distinguish demo RAISE/CLEAR from ACK/RESET with SIMULATE captions. Preserve API and templates. Add five targeted tests including legacy/backlit repeated activation characterization for M12F2. B1–B3 validation pending (45 cases).

## Unreleased — M12B2 (1.2.0-dev.1)

- M1: RotaryKnob and SelectorSwitch use native Avalonia coercion instead of destructive normalization; host assignments can recover after temporary constraints, operator actions still commit only reachable values. Preserve CLR selector tolerance and existing styled validation. A TwoWay binding can write effective values back to the host. Add 27 targeted cases; B1 and B2 runtime validation pending. No theme, demo or public signature changes.

## Unreleased — M12B1 (1.2.0-dev.1)

- M12A7 R1 cumulative gate reported passed (run 20261214-002817-3abf59d7, wrapper 20261214-002808-fdb461be); explicit global visual approval received. Raw logs, counts, skip summary and real PNGs not supplied.
- A4: RotaryKnob wheel requires focus, finite nonzero vertical delta, effective enabled state, no interlock and an accepted request; otherwise leave event unhandled. Preserve legacy step/clamp, click, keyboard and public API. Add 13 targeted Headless cases and validation launcher; runtime and manual interaction pending. No theme or demo changes.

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
