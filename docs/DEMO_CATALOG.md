# Demo catalog

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


Current functional baseline: CRT11 FIX1 C1, 1.2.0-dev.1. User reports test PASS and visual OK. The catalog starts centered and maximized with native window controls. F11 toggles fullscreen and Escape restores the previous window state. Annunciators shows both the standard and compact layouts. Gallery: 46 registered tags plus Catalog.png (47 PNGs refreshed 15/12/2026), eight historical family images, five new live panels still staged. Import authentic captures only; see [validation status](VALIDATION_STATUS.md) and [full visual guide](CONTROL_GUIDE.md).

## Catalog navigation

The first row selects a family. The second row selects a page within that family.
Each example page scrolls independently. The diagram uses its own zoom and pan controls.

| Family | Pages |
| --- | --- |
| Diagram | Live plant diagram with selection, animated flows, editing, synthetic fault, ACK and layout reload |
| Foundation | Panels & labels · Instrument bezels |
| Lamps & LED | Lamps & buttons · Signal towers · Matrix & marquee · Seven-segment · Counters |
| Diagnostics | Bit fields · Permissives · Equipment · CRT terminal · PID faceplates |
| Gauges | Radial · Linear, digital & deviation · Tanks · Valves · Level meters |
| Operator Controls | Sliders & knob · Slider feedback · Operator commit (including CommandConfirmButton) · Switches & interlocks · Maintained switches · Thumbwheels |
| Trends & Screens | Live signals · Scope lab · Recorder samples · Scale & axes · State timeline · Signal analysis |
| Alarm Indicators | Alarm sequence · Annunciators |
| Static & Release | Safety placards · Data plates · Build info |

The interlock buttons on **Switches & interlocks** also affect **Sliders & knob**
and the START button on **Lamps & buttons**. The trend controls and live recorder
share **Live signals**.

## M12F4C comparison

Run `scripts\run.cmd --render-m12f4c artifacts/m12f4c-preview` for paired real Avalonia captures at 96/144/192 raster DPI. Classic F4B and Industrial90 F4C have identical data and DIP dimensions; the four configurations and 12 scenarios are defined in [F4C](M12F4C_GAUGE_COMPARISON.md). R4 additionally writes 48 layout rows, a summary with assembly hashes, and a 52-entry evidence manifest (53 files including the manifest). Layout flags are diagnostic only. Output stays in artifacts, not the historical gallery. Live monitor scaling and visual approval are separate. Run `scripts\run.cmd --render-m12f4d artifacts/m12f4d-preview` for the separate radial comparison (48 PNG and 48 layout rows); see [F4D](M12F4D_RADIAL_READOUT.md). Run `scripts\run.cmd --render-m12f4e artifacts/m12f4e-preview` for 18 paired pushbutton PNGs and 18 layout rows (R3 geometry); see [F4E](M12F4E_PUSHBUTTON_LENS.md). Run `scripts\run.cmd --render-m12f4f1 artifacts/m12f4f1-preview` for 24 tank/valve PNGs and 16 layout rows; see [F4F1](M12F4F1_VESSEL_READOUT.md). Run `scripts\run.cmd --render-m12f4f2 artifacts/m12f4f2-preview` for 18 paired rotary/slider PNGs and 12 layout rows; see [F4F2](M12F4F2_OPERATOR_READOUT.md). Run `scripts\run.cmd --render-m12f4f3 artifacts/m12f4f3-preview` for 24 paired status PNGs and 16 layout rows; see [F4F3](M12F4F3_STATUS_READOUT.md).

## Catalog screenshots

### README refresh (15/12/2026)

The user-supplied README in M13B1 links to 15 PNGs: Scope Lab and the 14 requested controls. Catalog.png is still in the full control guide and is still captured. The complete gallery and README were refreshed on 15/12/2026 (see import record below). For future updates, capture from the current source, not a previous revision. The following Windows procedure replaces only the PNGs referenced by README.md after visual review (currently 15). R2 derives this selection directly from the Markdown image references rather than maintaining a second list. Preflight checks duplicate names, exact demo targets, tracked PNGs, source hashes and unexpected project files; `scripts\run.cmd refresh -CheckOnly` runs only these checks and lists the selected images. Capture and import compare file sets independent of order. It does not modify any renderer or demo source. Use a fresh extraction and .NET 10; do not overlay older source packages.

```powershell
.\scripts\run.cmd refresh
```

This runs the existing real Avalonia exporter into a new `artifacts/readme-capture/<run>/controls` directory at 96 raster DPI, verifies the exact set of 46 tags plus Catalog, decodes PNGs to check dimensions and records their SHA-256 hashes and the input source manifest hash. The command prints the absolute run path and creates `readme-captures.zip` with the selected images and hashes for review/sharing. No source file or screenshot is replaced during capture. Inspect the 15 selected captures, including compact matrix rows, layout, clipping and colors. If satisfactory, apply **that exact run**:

```powershell
.\scripts\run.cmd refresh -Apply "artifacts/readme-capture/<run>"
```

Replace `<run>` with the actual directory printed by capture. Apply verifies the source manifest and the capture hashes again, refuses stale or incomplete runs, backs up the old PNGs and README under the run's `backup` directory, copies just the README images, updates the README caption and regenerates the source manifest. This local apply command updates only README images; for a full gallery refresh also provide the entire controls export for verified integration, as recorded below. The eight family screenshots outside screenshot/controls are historical and remain unchanged. Repeat the full catalog refresh after new controls and at M12H. Visual acceptance, actual monitor DPI, 4K performance and manual interaction remain separate. If a capture is defective, do not apply it; provide the run ZIP and observations. After import, keep the modified source package or send the capture ZIP for consolidation in the next handoff.

### Complete gallery import — 15/12/2026

- Source: M12F4G2A ROADMAP README R2, `1.2.0-dev.1`. Input `SHA256SUMS.txt` SHA-256: `f0cf97be79c85097ceb2999117542c1beff88ce01be99c9ac2b3d5405f7ef5e0`; exact match to `input-manifest.sha256` supplied in the review ZIP.
- `readme-captures.zip` SHA-256: `82e11302e33979d8aa20c7720f8d020638794de14f7dd36e53753793515d21c9`. Verified CRC, 16/16 supplied capture hashes and exact equality to the corresponding PNGs in the full export.
- `controls.zip` SHA-256: `6139202190c24030c801bc953babbe5f9a8ecf413de18bd87ee70cea9681e017`. Verified CRC, exact 47-file catalog set (46 tags + Catalog), PNG decoding and dimensions, and visual thumbnail inspection. The 31 additional PNGs have no separately supplied capture manifest; their hashes are recorded in the new package manifest.
- Replaced all 47 tracked `screenshot/controls/*.png` byte for byte with the received captures; README (16 references) and CONTROL_GUIDE (47 references) share these files. All 47 differ from the prior gallery. No recompression, synthetic screenshots or modifications to the renderer/demo. Eight historical family images retained.
- Imported at the user's request; not a new local .NET test run, multi-DPI comparison, performance measurement or explicit acceptance of every control. The F4G2A focused gate remains open and is included in M13B1. The original import had 16 README references; the user subsequently removed the introductory Catalog.png from README only.

### Raw catalog exporter (historical / technical)

`capture-m11-catalog.cmd` is retained for its original IndustrialKnob-only import. For deliberate raw export, use a staging directory, not the tracked screenshot directory:

```powershell
dotnet run --project src/IndustrialControls.Avalonia.Demo -c Release -- --render-controls artifacts/catalog-preview
```

The exporter selects each page in an off-screen window, populates the live trend and captures the example marked by each `Tag` in `MainWindow.axaml`. A tag on an enclosing panel captures related variants together. Catalog.png is generated separately. The current gallery contains 46 unique tags plus Catalog.png (47 PNGs); OperatorCommit.png is tagged. The full gallery is CONTROL_GUIDE.md. The raw exporter does not update the manifest or certify visual acceptance.

## Startup diagnostics

Unexpected startup failures are written to:

```text
%LOCALAPPDATA%\IndustrialControls.Avalonia.Demo\startup-error.log
```

If application initialization succeeds but the main catalog window cannot be
constructed, the demo opens a fallback diagnostic window instead of silently
terminating.

## Acceptance gate

- open all nine families, all 31 nested pages and the direct Diagram view (32 views);
- verify scrolling and resizing;
- operate keyboard-focusable controls;
- apply and clear operator interlocks;
- pause and resume the recorder;
- cycle signal quality;
- raise, acknowledge, clear and reset alarms.


## Lamps, buttons and annunciators

- resize the window while the marquee is running;
- verify that the next message enters from the right LED edge;
- open Alarm Indicators / Annunciators and verify that the lenses remain circular;
- verify the neutral grey/black annunciator palette;
- move the pointer over buttons, knobs and switches and verify the hand cursor.
- M12B4: Lamps & LED / Lamps & buttons / MECHANICAL STATE / PROCESS LAMP: initial latch with lamp off and release with lamp on. Toggle each and ensure the lamp does not change; compare bounds of the control and neighboring elements during press/release, including START when interlocked. Check 100%, 125% and 150% DPI; inspect accessible name of the complex Content example (Remote selection). Historical PNGs are not M12B4 evidence.


## M9B — vector seven-segment (visual style accepted by user)

In Lamps & LED, VECTOR SEVEN-SEGMENT shows 888.8, signed zero padding,
upright thin bars, OF, dimmed white, Err, legacy text and a narrow layout.
Check resize, DPI 100/125/150/200%, segment geometry, unit spacing, brightness,
status legibility, live binding and the unchanged matrix/marquee.

## M9C — TankDisplay (visual acceptance pending)

M12C7: Gauges → Tanks → OPTIONAL LEVEL LIMITS adds H/HH only, LL only and no limits. Existing capture tag remains unchanged; compare the new examples manually.

Gauges / TANK DISPLAYS: circle, vertical rounded rectangle, horizontal granular
rounded rectangle, shared level slider; empty, full, uncertain and unavailable.
Move level through threshold entry/exit in both directions. Check circularity,
rounded clipping at 0/1/99/100%, scale/marker readability and DPI/resizing.

## M9D — ValveIndicator (visual acceptance pending)

Gauges / VALVE INDICATORS: 20 examples (4 kinds × 5 states), seven special cases for partial opening, vertical orientation, endpoint mismatch, invalid position, lost state, hidden position and uncertainty/bad feedback.

## M9E — LevelMeter (visual acceptance pending)

Gauges / LEVEL METERS: four meters, nine channels total. Single channel with
interactive slider and peak hold, stereo dB, continuous flow, horizontal
five-channel bank including over-range, uncertain, bad and unavailable.


## M9F — IndustrialSwitch (visual acceptance pending)

Operator Controls / MAINTAINED INDUSTRIAL SWITCHES: eight examples, including
2/3 stable detents, horizontal rocker, closed guard with independent lamp,
open guard under interlock, read-only, disabled, invalid center/recovery.
Check native buttons with pointer, Tab/Space/Enter, arrows/Home/End when
parent focused, guard closure without state changes, parent disabled, binding
updates and template replacement. Verify DPI/resize and screen reader.

## M9G — ThumbwheelSwitch (visual acceptance pending)

Operator Controls / THUMBWHEEL SELECTORS: flow setpoint, signed temperature
offset, immediate calibrator, outside-limit recovery, interlocked, read-only,
unrepresentable value and host-disabled examples. Try native digit buttons,
keyboard entry, APPLY/CANCEL and explicit recovery of 999 to <=250.


## M9H1–H2 — IndustrialSlider (visual acceptance pending)

Operator Controls / Slider feedback: independent simulated PV slider,
normal, missing, out-of-range, uncertain, read-only, host-disabled, vertical,
reversed vertical and scale-only (10 instruments). Check PV changes do not
change SP; check both orientations, endpoint alignment, resize, DPI, interlock,
host-disabled and keyboard input. Legacy examples unchanged in markup.


## M9H3 — IndustrialSlider operator commit (runtime acceptance pending)

Operator Controls / OPERATOR COMMIT: SP 54, PV 43, limits 20–80; reversed
vertical and invalid limits. Command counter, host update to 95, interlock
button and explicit PV copy. Runtime acceptance matrix (not executed):

| Action | Expected |
|---|---|
| Drag or track press and hold | Thumb preview and PENDING; Value/SP unchanged; no event |
| Release after effective change | Value changes once; one Pointer commit |
| Press and release stationary thumb | No change, no event |
| Hold arrow/Page key | Preview accumulates; one Keyboard commit on key-up |
| Escape while editing | Preview reset; no event; held command key suppressed until release |
| Capture loss/focus loss/detach/retemplate | Cancel; no event |
| Host Value update during drag or key hold | Preview resets to new Value; no stale commit |
| Enable interlock/read-only or disable parent | Cancel; no event; app updates allowed |
| Change range, limits or tick settings during gesture | Cancel |
| Move past operator limits | Preview stays inside effective interval |
| Host update to 95; gesture downwards | 95 visible before edit; recovery commit <=80 |
| Invalid limits | Status INVALID OPERATOR LIMITS; no command |
| Automation request within limits / locked / outside | one Automation commit / rejected / rejected |
| Wheel and native legacy input | No new wheel command; legacy live behavior retained |
| Reverse direction, resize, DPI, touch and keyboard | Correct thumb geometry, no unexpected commits |
| TwoWay binding and disabled host | No lost binding; host disabled survives interlock release |

Use a debugger or a dedicated host test to change Value/permissions while
pointer is captured; demo buttons may first cause focus loss. UI automation,
keyboard routing and platform gesture tests remain manual pending runtime.

## M9I1 — M4 peak preservation

In Trends & Screens / Recorder samples, the static M4 PEAK PRESERVATION recorder contains
10,000 samples at 1 ms spacing with baseline 50%, single-sample extrema
95% at 2.517 s and 5% at 7.523 s, uncertain quality from 4.000 to 4.499 s
and Bad quality from 6.000 to 6.399 s. It is paused after initialization
and separate from the live recorder. Verify both spikes, amber section,
blank dropout, resize and DPI 100/125/150/200%. No runtime screenshot yet.

## M9I2 — Batch acquisition

New static BATCH ACQUISITION recorder: two blocks of 40 samples, retained
capacity 70, 10 evictions, retained acquisition time 1.0–9.9 s.
Gap from 3.9 to 6.0 s exceeds MaximumGapSeconds=0.5; second block contains
Unavailable/NaN at 7.5 s, explicitly accepted as dropout. Verify both
interruptions, no bridging even at reduced width, and pause after initialization.
M4 demo now uses a single microsecond batch. No runtime screenshots yet.

## M9I3 — Axes and window scale

Trends & screens: live thermal recorder enables adaptive grid. WINDOW AUTOSCALE
contains FEED and RETURN in bar, an old 1000 bar spike outside the visible 10 s
and a hidden 2000 bar series; both must be excluded from the scale. An uncertain
interval remains amber. ACQUISITION AXIS displays 100–110 elapsed seconds from
an application-defined origin; numeric axes remain visible while grid and
legend are disabled. Both examples pause after deterministic acquisition.
For hold verification, set AutoScaleHoldSeconds=2 on a running autoscaled
recorder and observe expansion on an entering spike and delayed contraction
once the spike leaves. Stop acquisition; hold must not expire in wall time.

## M9J3 — catalog coverage

Historical M9J3 count (before M10 and the catalog redesign): 84 instances: SevenSegmentDisplay 10 (1 Foundation, 9 Lamps & LED),
TankDisplay 7, ValveIndicator 27, LevelMeter 4, IndustrialSwitch 8,
ThumbwheelSwitch 8, IndustrialSlider 15, StripChartRecorder 5. `M9CatalogGateTests`
checks public types, XML tab placement and seven ControlThemes (recorder
is custom-rendered). See [M9_VALIDATION.md](M9_VALIDATION.md) for UI evidence.

## Dot matrix — Industrial90

Lamps & LED / DOT MATRIX ALPHABET: seven rows, upper-case alphabet, digits and
ambiguous pairs, punctuation, engineering and accented symbols, 7×9 standard
cell, 35% brightness. Static & release: green version line and red VALIDATION
PENDING line; both are dot matrices. Verify marquee movement, resizing and DPI.
The model specimen in LED_MATRIX_FONT.png is not an Avalonia screenshot.

## M10A — register diagnostics

Six deterministic examples in Diagnostics / Bit fields: 16-bit partial validity, 8-bit LSB labels/red, 32-bit endpoints, 64-bit endpoints, all unknown, valid zero without hex. M10A1: inspect fixed index/label with only the lamp changing; unknown remains crossed amber. No extra digit below each lamp.

## M10B2 — state history

Trends & Screens / State timeline: two original deterministic StateTimeline instances (four-channel 60-second history and a 10-microsecond window at a large acquisition origin). Inspect quality patterns, event rail, axes, label clipping and observation gaps. B3 cursor/zoom and B4 runtime captures pending.

## M10B3 — state history inspection

Both timeline examples opt in to navigation. Main timeline includes raw event list, reset and on-demand visible duration summary. Large origin example selects coincident events. See M10_STATE_TIMELINE.md.

## M10B4 — StateTimeline dense demo

Third example `100K EVENTS / ZOOM TO RESOLVE`: alternating states between stable regions, explicit bad-quality segment and reference channel with a gap. Zoom into the burst and inspect original grouped events. No generated runtime screenshots yet.

## M10C — Permissive diagnostics

Diagnostics / Permissives has three panels (startup, running with reported bypass, empty). Simulated host update cycles blocked/satisfied/unknown. All/Attention/Required filter buttons only affect display. Validate labels, matrix summary, counts, scroll, resize and DPI. No actual plant actions.

## M10D — Counters and hour meters

Lamps & LED / Counters has seven counters covering drums, exact 16-digit electronic value, fractional hours, partial request/host confirmation, overflow, precision, valid zero and unavailable. Verify reset does not change either reading until simulated host confirms. Restore and authorization controls are demo-only.

## M10E3 — AnalysisChart

Trends & Screens / Signal analysis: 100k observations per channel (pressure in bar and valve position in %), isolated extrema, unavailable/uncertain pressure; overview click, Fit Data, Zoom In. Second example: 10 µs window at large timestamp, configured gap. Input verification pending.

M10E4: existing two AnalysisChart examples now expose requested times and per-channel original sample readings. Reference cursors start at the two pressure extrema; precision example A is in the configured gap, B is the final sample. Click A, Shift+click B, A/B keys select, arrows move, Esc clears.

## M10F2 — PidFaceplate

Diagnostics / PID faceplates has five examples. AUTO with external
snapshot updates, MAN with zero OUT, CAS compact, independent feedback anomalies,
empty feedback. Buttons outside the control are test-host inputs only.


## M10F3 — PidFaceplate requests

TIC-102: enable requests, simulate grants, revoke pending grants, acknowledge only, acknowledge with separate new feedback, reject. Four other faceplates retain passive examples. M12B6: HOST STOP WAITING (local GUID cancellation), NEXT REQUEST TIMEOUT: OFF / 5 S (applies to next emission). Check NOT CONFIRMED independently of mode/feedback; see M10_PID_FACEPLATE.md for manual procedure. Runtime verification pending.

## M10F4 / G

TIC-102 has three recorded lanes and a diagnostic-only conditions panel; host buttons toggle the visibility and a required observation. TIC-105 exposes empty history and conditions. Five PID examples retained. M10 catalog coverage: 6 BitFieldIndicator, 3 StateTimeline, 3 PermissivePanel, 7 CounterDisplay, 2 AnalysisChart, 5 PidFaceplate (26 standalone examples, excluding nested template components). See M10_VALIDATION.md.

### IndustrialKnob — M11A5

La pagina esistente **Operator Controls / Sliders & knob** include sei
IndustrialKnob: tre operativi (SPEED SETPOINT con SET, VOLTAGE REFERENCE con rilascio diretto, DISCRETE SELECTOR a scatti) e tre diagnostici passivi. La checkbox HOST SIMULATOR consente di applicare o ignorare le richieste, con log testuale. In A2B il display è separato dalla scala e SPEED SETPOINT usa un arco di 330° per la verifica visiva. Il pannello dei sei esempi ha Tag="IndustrialKnob". Restano 31 pagine; 44 immagini M10 presenti, 45 attese dopo la cattura A5.

A4: SPEED SETPOINT mostra PV indipendente e limiti 10–90%; UPDATE PV, CYCLE PV QUALITY, CYCLE SP QUALITY e TOGGLE INTERLOCK simulano input host. DISCRETE SELECTOR limita gli scatti a 1–3. Cattura locale implicata dal gate positivo riferito; PNG non ricevuto nel presente handoff. Per A5 il launcher storico `scripts\capture-m11-catalog.cmd` esportava tutte le immagini in evidenze e importava IndustrialKnob.png. Ora ritirato; usare refresh/staging e gate generale. Non sovrascrivere le immagini M10 durante questa fase.

M12C5: Lamps & LED → Matrix & marquee → TECHNICAL GLYPHS / CASE COMPARISON. Confrontare mA/MA, mW/MW, k/K, n/N, s/S, h/H, m², m³/h, μ/µ, ‰, € in 7×9 e marquee. Grafica in attesa di approvazione; PNG storici invariati.

M12C6: Static & Release → Safety placards. Compare six vector icons, all five header levels, NOTICE blue/italic, visible textual labels and the unchanged fastener/layout behavior. Three added examples (NOTICE, general warning, general instruction). Visual review pending; demo subtitle identifies HMI pictograms as not certified signage.

### M12D1 — Dense trend

Trends & Screens / Live signals: pannello DENSE TREND / PEAKS AND DROPOUTS, 2.000 campioni, picchi 95 e 5 a 4,13 e 6,27 s, vuoto fra 9,99 e 35 s, soglia 0,5 s, run incerto ambra e marker Bad/Unavailable isolati. Verificare che nessuna linea attraversi il vuoto, che entrambi i picchi restino visibili e che la qualità sia distinguibile anche restringendo la finestra o variando DPI. Esempio non taggato per non alterare il set di cattura catalogo; verifica manuale pendente.

## Scope lab (M12E5)

Synthetic 1,000 Sa/s. Apply/reset commits selections and starts a fresh session; Single requires ARM SINGLE after reset. Feed 40/600 advances only sample indices. DC uses a constant +0.2 (choose it before Apply); faults omit ten indices per 200, mark Uncertain/Bad runs, and insert a spike. The legacy panel intentionally displays the same retained raw values without timing/quality. Initial fixture is 25 Hz, amplitude 0.8, 10 ms/div, rising, level 0, 50% pretrigger, Single Hold. Original Live signals scope remains legacy and its header no longer claims a trigger.

## Verifica delle matrici nella demo

Nei misuratori di livello verticali ogni canale occupa una colonna con scala, barra,
valore e stato. La demo lascia vuoti i nomi dei canali verticali. Nei misuratori
orizzontali il nome appare sopra la barra e i riquadri delle letture sono allineati.

Dopo la build Release, eseguire dalla radice del progetto

```powershell
dotnet .\src\IndustrialControls.Avalonia.Demo\bin\Release\net10.0\IndustrialControls.Avalonia.Demo.dll --render-readouts artifacts\matrix-review\full-hd 1920 96
dotnet .\src\IndustrialControls.Avalonia.Demo\bin\Release\net10.0\IndustrialControls.Avalonia.Demo.dll --render-readouts artifacts\matrix-review\4k 1920 192
```

Gli ultimi argomenti indicano la larghezza della finestra in DIP e i DPI del raster.
Ogni cartella contiene le schermate complete, le catture dei singoli strumenti in `controls`
e il rapporto `geometry.tsv`. Il rapporto controlla la capienza dei testi e i limiti della pagina.
La verifica grafica e le misure di fluidità durante lo scorrimento restano distinte.

### M13B1 R3 / B2 — dedicated non-operational face preview

Run `scripts\run.cmd --render-m13b1 artifacts/m13b1-preview` for the six fixtures at three widths and three raster DPIs; see [B1](M13B1_COMMAND_CONFIRM_FACE.md). This separate exporter does not change the 46 catalog tags or the 47 imported PNGs. Main demo integration and new catalog target are reserved for M13C1.

R1 user evidence: [280 DIP / 144 DPI](evidence/M13B1/CommandConfirmButton-280dip-144dpi-R1.webp). R2 fixes preview focus and chooses matrix by individual state width. The current gallery remains unchanged; repeat dedicated capture before B2.

B2 introduces the public wrapper and isolated simulated-request lab (`scripts\run.cmd --lab-m13b2`), but not a live catalog sample (C1). The separate preview remains inert; the geometry report now requires a complete matrix at every standard width. No changes to the 47 imported gallery PNGs or README.

### M13C1 — Command confirmation live

**Operator Controls / Operator commit**, first panel, three real controls (READY, BLOCKED, UNAVAILABLE) with an independent simulated host. Request count and observed feedback remain separate. The named panel is deliberately not yet a registered `Tag`: capture with `scripts\run.cmd --render-m13c1 artifacts/m13c1-live` and review the staged PNG before registration. Existing full-catalog exporter remains 47 images; no placeholder or broken gallery link. The current unified `scripts\validate.cmd` also captures the nine preview sheets and the live panel, and packages them with the cumulative gate evidence. Review and import the live PNG before the final registered-source gate. See [C1/C2](M13C1_COMMAND_CONFIRM_DEMO.md).

### M14C1 — KeySwitch live

**Operator Controls / Maintained switches**, first panel. Three real instances at 340 DIP: three positions READY, two positions BLOCKED, three positions KEY OUT. The active synthetic host has one pending request; host APPLY and REJECT are explicit, independent observation and gate changes invalidate pending requests. `scripts\run.cmd --render-m14c1 artifacts/m14c1-live` exports the real panel; use the full gate for geometry checks and hashed evidence. The named panel is not yet a registered Tag. Review/import the real PNG before C2 acceptance; the existing 46 tags + Catalog, 47 images and README remain unchanged. The current full gate includes both live PNGs and preview sheets. [Contract, MVVM and capture](M14A1_KEY_SWITCH.md#i--m14c1-integrazione-live-mvvm-e-cattura).


### M15C1 — StackLight live

**Lamps & LED / Signal towers**. Three public instances: 3 vertical modules with both flash modes, 5 horizontal with diagnostics, and one unavailable module without a face legend. Each has a separate textual status/quality summary. The synthetic host publishes immutable snapshots via one-way bindings; external buttons change observations and display options. Initial animation OFF for reproducible capture; toggle it for live review. `scripts\run.cmd --render-m15c1 artifacts/m15c1-live` exports the real panel as `StackLight.png` in staging (full gate provides hashed evidence). C1 R2 tests and visual validation reported OK; no PNG has been received or generated here, no new capture Tag or README change. The current full gate includes all three live PNGs and preview sheets. [Contract, MVVM and capture](M15A1_STACK_LIGHT.md#i--m15c1-demo-live-mvvm-e-cattura).

### M16C1 — EquipmentIndicator live

**Diagnostics / Equipment**. Three public static indicators at 392 DIP: motor RUNNING / 1450 rpm, pump FAULT / valid zero rpm, fan RUNNING with uncertain state quality / missing speed. The separate synthetic motor host exposes eight simulation buttons (state and both qualities, four speed scenarios, speed visibility); the pump and fan observations never change. The summary remains available even when speed is hidden. `scripts\run.cmd --render-m16c1 artifacts/m16c1-live` exports the real panel `EquipmentIndicator.png` in staging; no registered Tag or new screenshot until review/import. The existing 46 tags plus Catalog and all gallery assets are unchanged. [Contract and capture](M16A1_EQUIPMENT_INDICATOR.md#j--m16c1-demo-live-e-cattura).

The current unified `scripts\validate.cmd` captures all five staged panels plus previews and CRT09 (86 geometry rows / 34 PNGs M13–M17 expected) and includes matrix diagnostics separately. No registered tags or new gallery PNGs are added by the gate. See the [C2 contract and manual checklist](M16A1_EQUIPMENT_INDICATOR.md#k--m16c2-gate-unificato-predisposto).

### CRT11 — CrtTerminal live

**Diagnostics / CRT terminal**. A full fixed-grid local sample with Unicode table and immediate row scroll; seven external buttons for append, history/live, phosphor, vignette, power and sample reset. Static Fast default; lab CRT09 remains the interactive input/typewriter sample. Capture via `--render-crt11` or the unified `scripts\validate.cmd` gate. Screenshot staged, no registered Tag until authentic PNG review.
