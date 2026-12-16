# IndustrialControls.Avalonia — Release checklist

Current development baseline: CRT11 FIX1, development M12G3C, `1.2.0-dev.1`. User reports test PASS and visual OK on 15/12/2026. This is not a release approval. See [VALIDATION_STATUS.md](VALIDATION_STATUS.md) for evidence and [DEVELOPMENT_HISTORY.md](DEVELOPMENT_HISTORY.md) for historical per-lot checklists.

## Current prerequisites

- [x] User acceptance of CRT11 FIX1 (tests and visual); no repeat required to resume development.
- [x] Static archive integrity and source preservation; updated gate coverage includes 6 MatrixRenderingTests.
- [ ] Execute prepared C1 matrix benchmark and controlled DPI/live comparison (see PERFORMANCE.md); preserve approved visuals.
- [x] G2E static text inventory ([scope and limits](M12F4G_TEXT_INVENTORY.md)).
- [x] F5 static audit, corrective implementation and lexical guard ([inventory](M12F5_GRAPHICS_INVENTORY.md)).
- [ ] Recover F4G3/B7 and F5 runtime acceptance (including both F5B regression classes, theme overrides, pixel parity and allocation review); complete G and H per ROADMAP.
- [ ] Recover unified gate evidence with `scripts\validate.cmd`: minimum 2,844 cumulative, 89 classes / 1,940 targeted, 169 CRT expected; 86 geometry rows, 34 real PNGs, 24 managed CRT measurements, 72 matrix measurements, 24 matrix PNGs, NuGet consumer, fifteen Python reference checks, 18 pending M12G manual scenario groups, six catalog audit configurations (414 PNGs expected and 210 pending review rows). Record actual totals and no failed/skipped. No separate rerun of historical launchers required.
- [ ] Import five authentic live PNGs with Tag/guide/manifest in sync, then registered-source gate. Preserve existing gallery until actual images received.
- [x] M12G3A static accessibility inventory and 13 Headless cases prepared ([contract](ACCESSIBILITY.md#m12g3a--inventario-e-contratti-di-accessibilità)); runtime acceptance open.
- [x] M12G3B static focus/layout audit and extended review register prepared ([contract](ACCESSIBILITY.md#m12g3b--focus-leggibilità-e-host-vincolati)); activated desktop evidence open.
- [x] M12G3C static consolidation and source-bound manual review plan prepared; all 18 scenario groups OPEN.
- [ ] Recover manual/UIA/DPI/desktop/performance evidence across full catalog M0–M17; keep previously accepted visuals, resolve only observed defects. H4 explicit approval remains required.

## Automated candidate gate

Run in a fresh source extraction with .NET 10, Windows PowerShell, Python 3 available as `python`, and the same-version local package isolated:

```powershell
.\scripts\validate.cmd
```

Require the reference suite (separate Python logs), restore, non-incremental Release build (warnings treated as errors), complete Microsoft Testing Platform suite, package and symbols, exact package contents and version, independent consumer restore/build/run. Check the actual total, failures and skipped tests; preserve logs, source and package hashes. Expected success markers, only after actual execution:

```text
PACKAGE CONTENT PASSED: IndustrialControls.Avalonia.1.2.0-dev.1.nupkg
PACKAGE CONSUMER PASSED: 1.2.0-dev.1
1.2.0-dev.1 VALIDATION PASSED
```

The E5 wrapper is a historical gate with its original minimum; use the current general gate and the current expected count, plus the visual/benchmark steps, not the historical wrapper alone as proof of F–H coverage. The complete screenshot contract belongs to [CONTROL_GUIDE.md](CONTROL_GUIDE.md); README is an abstract. The gate must verify all tagged PNGs and package contents, not only README images.

## Performance gate

Run:

```powershell
.\scripts\run.cmd benchmark
```

Record:

- name-lookup and direct-handle trend timings;
- gauge allocations per operation;
- selector allocations per operation;
- marquee source rebuild count during measurement;
- strip-chart selected-point and segment counts;
- strip-chart render-plan timing and allocations.

The marquee must report zero source rebuilds during the measured advance loop.
The 100,000-sample strip-chart scenario must remain within the M4 budget
of up to four selected points per physical column for ordered homogeneous
continuous traces; quality and gap boundaries take precedence.

## Manual demo gate

B7 remains open after G3C preparation. Review a copy of the archived `industrial90-audit/review.tsv` (all 210 rows initially OPEN), record reviewer, defects and outcomes, retain the original hashed evidence. Follow the [G3C closure criteria](M12F4G_TEXT_INVENTORY.md#g3c--consolidamento-e-debito-b7); actual Windows scaling and interaction are separate from raster captures.

Run:

```powershell
.\scripts\run.cmd
```

Verify all 35 current catalog pages (34 nested pages and direct Diagram view); see [DEMO_CATALOG.md](DEMO_CATALOG.md).

### Foundation and static controls

- panel depth and borders are readable;
- bezels, engraved labels, safety placards and data plates render correctly;
- resizing does not clip essential text.

### Lamps, LED and annunciators

- marquee text enters from the right edge;
- resizing recalculates the visible capacity;
- legacy alarm lenses remain circular;
- alarm priority colors and state text are distinguishable;
- ACK, return and RESET sequences remain correct.

### Gauges

- radial needles remain centered;
- linear, digital and deviation gauges show coherent ranges;
- `DeviationGauge` uses `Value - Setpoint`;
- the deadband centers small deviations without changing the raw displayed
  deviation.

### Operator controls

- every clickable control shows the hand cursor;
- keyboard focus is visible;
- interlocked controls use the common amber treatment;
- commands do not execute while interlocked;
- the spring-return switch returns to center after releasing outside the
  control.

### Trends and screens

- trend cursor line and text remain synchronized;
- strip-chart pause blocks both name-based and direct-handle acquisition;
- strip-chart header shows the time window and grid interval;
- bad and unavailable quality create visible discontinuities;
- oscilloscope capacity changes trim existing samples.

## Separate application integration gate

In a separate Avalonia application:

1. add the local package source;
2. install `IndustrialControls.Avalonia` version `1.2.0-dev.1` (current local candidate);
3. add `IndustrialControlsTheme` after the application theme;
4. render at least one gauge, one operator control and one alarm indicator;
5. confirm keyboard focus and automation metadata;
6. confirm no project reference to the library repository exists.

The automated package-consumer smoke covers compilation and basic runtime use;
this manual gate covers actual AXAML theme integration.

The generated smoke project explicitly disables inherited Central Package
Management so that its `PackageReference` pins the exact candidate version.

## API lock review

For the stable `1.0.0` API lock, confirm:

- no public property is decorative or behaviorless;
- `PaperSpeed` is absent;
- toggle and rocker public contracts remain unchanged;
- implementation-only helpers are internal;
- public API documentation matches the assembly;
- all package documentation uses the final candidate version.


## Matrici specifiche ancora utili

- C3–C8: [M12C_VALIDATION.md](M12C_VALIDATION.md).
- Trend D1: dense trace, single-sample extrema, gaps, Bad/Unavailable markers, amber run, narrow plot and DPI.
- Trend D2: window-only autoscale, old peak outside window, immediate vs held Y range, acquisition-time contraction; fixed range, empty/invalid-only fallback, hidden series, Uncertain.
- Trend D3: narrow/wide and DPI, wrapped legend, +N, long labels, frame/plot clipping, chevrons, no flattened trace, clock rollover, NO DATA, unchanged raw cursor value and quality; relative/acquisition time modes.
- Scope: [M12E_VALIDATION.md](M12E_VALIDATION.md), E-V01–E-V10 and 33 benchmark configurations.
- Clock, alarms, automation and palette/segments: consult the F1–F4B dossiers and Industrial90 plan in the source documentation.
- M9, M10, M11: retain the dedicated manual and benchmark matrices in the original dossiers. Historical commands are not instructions to repeat every gate.


- New controls: use the combined C2 gate above and the manual checklists in the [M13 dossier](M13C1_COMMAND_CONFIRM_DEMO.md) and [M14 dossier](M14A1_KEY_SWITCH.md). M15 acceptance criteria are in [StackLight](M15A1_STACK_LIGHT.md).
