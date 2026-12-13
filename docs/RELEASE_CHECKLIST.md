# IndustrialControls.Avalonia release checklist

14/12/2026 — M12A7 R1: la compilazione cumulativa M12A7 (run `20261214-002623-cd00b503`, wrapper `20261214-002609-7fd65276`) si è interrotta con 2 errori xUnit2031 e 0 avvisi, secondo il log comunicato dall’utente. Nessun test cumulativo eseguito. Corrette esclusivamente le due chiamate `Assert.Single` in M12A6GaugeAvailabilityTests passando il predicato direttamente; stessi filtri e stessa cardinalità. Nessuna modifica produttiva, nessuna soppressione degli analyzer. Rieseguire `scripts\validate-m12a7.cmd` da una nuova estrazione R1; conservare le evidenze del run fallito. PNG reali del run non acquisiti; nessun nuovo PASS attribuito.


M12A1–A3 R1: user reports all three targeted suites passed (49 expected cases); raw logs and visual acceptance pending. M12A4: 14 new targeted cases pending. M12A5: 26 new deviation geometry cases pending. M12A6: 10 gauge availability cases pending; no new PASS inferred.

The original 1.0.0 checklist below is historical; M9J4A (1.1.0-rc.2) remains archived for M9J5. Current development identity: 1.2.0-dev.1. Current M11A5C automated gate reported passed by the user on 13 December 2026; final raw evidence not supplied. See M11_VALIDATION_RECORD.md.

## M12A7 consolidation gate

Run `scripts\validate-m12a7.cmd` (genuine catalog capture followed by the unchanged full package gate). See [M12A validation record](M12A_VALIDATION.md) for all 112 expected targeted cases, the full-suite result and visual matrix V01–V18. A4–A6 remain pending; no automatic or manual PASS is inferred. M12B1 is blocked until M12A acceptance.

## M12 release prerequisites

M12A–M12H approved; M12A0 user-reported 13/13 automatic and 4/4 manual PASS; A9/M2 not reproduced in the tested scenarios. M12A1 IndustrialLamp, M12A2 radial bands and M12A3 backlit alarm legends implemented; 11, 33 and 5 targeted tests respectively reported passed; visual acceptance pending; A4 availability indicators, A5 deviation geometry and A6 gauge availability implemented with 14, 26 and 10 cases pending. Historical PNGs are not A1–A6 evidence. Post-M12H only: CommandConfirmButton, KeySwitch, StackLight and EquipmentIndicator approved for later development, not part of M12 release criteria. Close or explicitly disposition all 40 audit findings with evidence, run cumulative tests after changes, validate affected visual states and DPI, measure performance, audit public API and documentation. H1 original A5C evidence when available; H2 manual and H3 comparative benchmarks; H4 stable release requires explicit approval after M12. No prior PASS implies M12 PASS. See [ROADMAP](ROADMAP.md) and [M12 audit decisions](M12_AUDIT_DECISIONS.md).


## Automated stable-release gate

Run:

```powershell
.\scripts\validate.ps1
```

The gate must complete every step:

- clean restore;
- Release build with warnings treated as errors;
- complete Microsoft Testing Platform suite;
- NuGet and symbol-package creation;
- exact package-version and package-content inspection;
- standalone consumer restore from the generated `.nupkg`;
- standalone consumer build and execution.

Expected final lines for the stable release:

```text
PACKAGE CONTENT PASSED: IndustrialControls.Avalonia.1.0.0.nupkg
PACKAGE CONSUMER PASSED: 1.0.0
1.0.0 VALIDATION PASSED
```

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

Historical 1.0.0: verify the eight catalog tabs, including Architecture diagram. For the current M10G demo use the nine families / 31 pages in DEMO_CATALOG.md.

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

## Stable baseline acceptance

After this package passes every gate:

1. confirm the complete automated output;
2. repeat the manual demo gate;
3. record the benchmark output;
4. archive the complete validated ZIP as the official `1.0.0` baseline;
5. create any repository tag or publication only from that validated baseline.

## M9I3 manual gate (pending)

- [ ] WINDOW AUTOSCALE: old spike and hidden channel excluded; uncertain trace remains amber.
- [ ] ACQUISITION AXIS: acquisition seconds visible with grid/legend off; relative mode right edge zero.
- [ ] Toggle each ShowGrid/ShowAxes/ShowLegend independently, verify clipping and compact layouts.
- [ ] Manual steps and adaptive 1–2–5 at 100%, 150%, 200% DPI; no overlapping labels; verify actual grid header.
- [ ] Hold: expansion on spike, contraction after observed acquisition delay; pause freezes delay; reset on window/visibility/clear.
- [ ] Existing M4 extrema and dropout/gap demos remain intact; TrendChart/Oscilloscope unchanged.
- [ ] Run cumulative validation and I4 benchmark before release.

## M9I4 performance gate (pending)

- [ ] Run cumulative validation (no publication of candidate package).
- [ ] Run core benchmark in Release; archive console log with environment.
- [ ] Run raster benchmark; archive CSV, environment and PNGs.
- [ ] Inspect spike, dropout, labels and legend in raster output and live demo.
- [ ] Check live per-monitor DPI 100/150/200%, compact and normal sizes;
      bitmap DPI measurements alone are not a live DPI test.
- [ ] Compare allocation/timing on the same machine and runtime; record regressions.
- [ ] M9J: validate all M9 instruments and coordinate metadata before 1.1.0.

## M9J3 — cumulative development gate

Use `scripts\validate-m9.cmd` before version alignment: restore, non-incremental
Release build and tests, without pack. See [M9_VALIDATION.md](M9_VALIDATION.md)
for logs, manual matrix, benchmark and screenshot evidence. All M9J3 gates
are pending execution. The 1.0.0 lines above describe the historical stable
gate, not authorization to distribute this candidate.

## M9J4 — 1.1.0-rc.1 candidate gate (not executed)

- [ ] Extract the immutable M9J4 ZIP to a fresh folder and verify its manifest.
- [ ] Run `scripts\validate.cmd` (delegates to `validate.ps1`).
- [ ] Verify `artifacts/m9-package-validation/<run>/status.txt`, all logs and `packages.sha256`.
- [ ] Verify exact package and symbol package, consumer runtime version, assembly identity and eight instrument smoke checks.
- [ ] Run benchmark and raster commands and complete all manual scenarios in M9_VALIDATION.md.
- [ ] Resolve remaining audit items; explicit approval before stable promotion.

Expected final lines (examples, not observed):

```text
PACKAGE CONTENT PASSED: IndustrialControls.Avalonia.1.1.0-rc.1.nupkg
SYMBOL PACKAGE PASSED: IndustrialControls.Avalonia.1.1.0-rc.1.snupkg
PACKAGE CONSUMER PASSED: 1.1.0-rc.1
1.1.0-rc.1 VALIDATION PASSED
```

AssemblyVersion 1.0.0.0 retained; FileVersion 1.1.0.0; informational version
1.1.0-rc.1 (optional SDK source revision suffix). Package identity remains
IndustrialControls.Avalonia. No NuGet publication, stable promotion or runtime
validation is implied. M10 development may proceed from a separate candidate
baseline; validate M9 on the frozen M9J4 ZIP independently.

## M9J4A — 1.1.0-rc.2 archived candidate (not executed)

Use the preceding gate procedure on a fresh M9J4A extraction; retain RC1 separately.
Use M9_VALIDATION.md including UI-23 through UI-25. Expected final lines, not observed:

```text
PACKAGE CONTENT PASSED: IndustrialControls.Avalonia.1.1.0-rc.2.nupkg
SYMBOL PACKAGE PASSED: IndustrialControls.Avalonia.1.1.0-rc.2.snupkg
PACKAGE CONSUMER PASSED: 1.1.0-rc.2
1.1.0-rc.2 VALIDATION PASSED
```

AssemblyVersion and FileVersion unchanged. No promotion or publication.

## M10A development gate (not executed)

Use the M10A extraction, not the RC2. Expected package identity only after successful gate:

```text
IndustrialControls.Avalonia.1.2.0-dev.1.nupkg
PACKAGE CONSUMER PASSED: 1.2.0-dev.1
1.2.0-dev.1 VALIDATION PASSED
```

Not a stable release; no publication. Evidence path artifacts/m10-package-validation.

M10B2: verify StateTimeline consumer smoke, both deterministic demos, 15 added test cases, and B2 acceptance criteria in M10_STATE_TIMELINE.md. No successful gate is claimed; archived RC2 remains M9J5 source.

M10B3: verify navigation, exact event groups, duration totals, 13 additional test cases and demo/consumer. No successful gate is claimed; archived RC2 remains M9J5 source.

## Historical M10G2/G3 archive — no separate gate result

Run `scripts\validate.cmd` from a fresh extraction of the consolidated user baseline. Expected candidate `IndustrialControls.Avalonia.1.2.0-dev.1.nupkg`; `PACKAGE CONSUMER PASSED: 1.2.0-dev.1` and `1.2.0-dev.1 VALIDATION PASSED` only after successful execution. Full instructions and separate 21-scenario manual matrix: [M10_VALIDATION.md](M10_VALIDATION.md). M9J5 RC2 archive remains separate. No promotion or publication.

The three added regression classes (28 cases including Headless scenarios) and the 44 catalog PNGs must be included in the cumulative gate; see M10_VALIDATION.md. No successful log was supplied. Keep source manifest, run evidence and package hashes distinct.

## M11A5C — current cumulative candidate (user-reported PASS)

For a fresh pre-capture extraction requiring a new gate, run `scripts\capture-m11-catalog.cmd` then `scripts\validate.cmd` in the same extraction. Do not repeat the confirmed gate solely for handoff. The first command must produce the new real PNG, insert its README link and update the manifest. The second keeps the existing strict catalog tests and records source-manifest.sha256. Follow [M11_INDUSTRIAL_KNOB.md](M11_INDUSTRIAL_KNOB.md) for the manual matrix, then M10/M9 matrices and benchmarks. No promotion or publication.
