# IndustrialControls.Avalonia — Release checklist

Current candidate `1.2.0-dev.1`, M12F4G2A (R5 renderer preserved). This is the operational checklist, not a release approval. Results: [VALIDATION_STATUS.md](VALIDATION_STATUS.md). Historical criteria and gate records are in the individual dossiers and the source chronology.

## Current prerequisites

Sequence revised by user on 15/12: focused F4G2A baseline gate → M13–M17 (each with its own acceptance gate) → resume remaining M12 localization and consolidation across the full catalog → explicit H4. No automatic release. Full M12H is no longer an entry prerequisite for the five approved controls.


- [x] M12A/B accepted; E5 cumulative gate reported PASS (1,670 tests).
- [x] F1–F4B targeted checks reported PASS via R2 (34 classes, minimum 556 executions, not a measured total).
- [ ] At the next consolidation, run a fresh cumulative gate for all current changes, including the reorganized documentation assets. Minimum expected 1,924 (1,885 R5 + 5 F4F4 + 6 F4F5 + 4 F4F6 + 11 F4G1 + 13 F4G2A cases). Received validation register reports 1,885 Release tests passed, zero skipped; original log not attached. Full package gate remains separate.
- [ ] F4E R2 targeted PASS reported, R3 visual acceptance provisional. Run `scripts\validate-m12f4f1.cmd` (includes F4C–E and vessel regressions) and `scripts\capture-m12f4f1.cmd`; retain missing comparison evidence including `scripts\capture-m12f4e.cmd` for R3.
- [x] User matrix revision accepted visually (15/12); preserve its appearance and layout.
- [x] F4F5 tests reported passed by user (no log or count supplied; expected launcher 48 classes, minimum 971).
- [ ] Inspect maintained switches and legacy annunciators, including wrapped states and constrained hosts. Backlit lenses and renderer unchanged.
- [x] F4F6 tests reported OK by user (no log or count supplied; expected launcher 50 classes, minimum 990).
- [ ] Inspect screen header at narrow/wide sizes and after resize. All plot renderers unchanged.
- [x] F4G1 R2: user reports all tests passed (51 classes / 1,001 expected minimum; no actual count or log).
- [ ] F4G2A: run `scripts\validate-m12f4g2a.cmd` (52 classes, minimum 1,014), confirm vessel caption parity. Complete G2B–E and G3A–C after M17 per ROADMAP.md before closing B7; baseline focused gate precedes M13A1.
- [ ] Complete remaining C3–C8/D/E/F visual matrices, M9–M11 outstanding manual checks and Industrial90 comparisons before final consolidation; preserve protected controls and keep deferred conversion scoped.
- [ ] Assess real measurements in M12H; compare on the same hardware/runtime/backend.
- [ ] After M17, complete remaining F4C–G, F5, M12G and M12H across all controls; API review, explicit release decision H4. No automatic promotion or NuGet publication.

- [x] Initial README and full gallery refresh for M12F4G2A (47 user-supplied PNGs, 16 README references, provenance in DEMO_CATALOG.md). No full visual acceptance implied.
- [ ] Repeat screenshot refresh after M13–M17 and at M12H; visually review staging before applying.

## Automated candidate gate

Run in a fresh source extraction with .NET 10, Windows PowerShell, and the same-version local package isolated:

```powershell
.\scripts\validate.ps1
```

Require restore, non-incremental Release build (warnings treated as errors), complete Microsoft Testing Platform suite, package and symbols, exact package contents and version, independent consumer restore/build/run. Check the actual total, failures and skipped tests; preserve logs, source and package hashes. Expected success markers, only after actual execution:

```text
PACKAGE CONTENT PASSED: IndustrialControls.Avalonia.1.2.0-dev.1.nupkg
PACKAGE CONSUMER PASSED: 1.2.0-dev.1
1.2.0-dev.1 VALIDATION PASSED
```

The E5 wrapper is a historical gate with its original minimum; use the current general gate and the current expected count, plus the visual/benchmark steps, not the historical wrapper alone as proof of F–H coverage. The complete screenshot contract belongs to [CONTROL_GUIDE.md](CONTROL_GUIDE.md); README is an abstract. The gate must verify all tagged PNGs and package contents, not only README images.

## Performance gate

Run:

```powershell
.\scripts\benchmark.ps1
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

Run:

```powershell
dotnet run --project .\src\IndustrialControls.Avalonia.Demo\
```

Verify the current nine families, 31 nested pages and the direct Diagram view (32 views); see [DEMO_CATALOG.md](DEMO_CATALOG.md).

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
2. install `IndustrialControls.Avalonia` version `1.0.0`;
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
