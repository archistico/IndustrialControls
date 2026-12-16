# Cronologia e registri storici consolidati

> Archivio storico: i nomi dei launcher descrivono il rispettivo run; dopo CRT11 FIX1 C1 i comandi correnti sono quelli di [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). Non eseguire i wrapper storici, non più distribuiti.


Questa pagina conserva informazioni storiche originariamente disperse in PROJECT_HANDOFF, ROADMAP e RELEASE_CHECKLIST. Le diciture current/next/pending e i comandi appartengono alle baseline citate, non sono istruzioni operative. Per stato e attività attuali usare [VALIDATION_STATUS.md](VALIDATION_STATUS.md), [ROADMAP.md](ROADMAP.md), [RELEASE_CHECKLIST.md](RELEASE_CHECKLIST.md).

## Cronologia dei candidati e provenienza

## Baseline sorgente — M11A5C / HANDOFF R1, 13/12/2026

Il 13/12/2026 l’utente conferma per M11A5C: «Test passati e validato.» Gate automatico cumulativo M10/M11 superato secondo conferma utente; log finali, conteggio effettivo, hash del manifest locale post-cattura e PNG IndustrialKnob non trasmessi. Non attribuire al run finale numeri del run A5B. Collaudo visivo, benchmark e approvazione della release stabile restano aperti.

- Identità: IndustrialControls.Avalonia 1.2.0-dev.1, .NET 10, Avalonia 12.0.5. Baseline stabile storica 1.0.0 (167 test riportati); RC2 M9 separata.
- Questo handoff conserva sorgenti produttivi, tema, demo, test, script e immagini preesistenti A5C; M12A0 aggiunge una suite e due launcher diagnostici. Il manifest è nuovo, non quello del run Windows.
- A5B: SHA-256 condiviso su stream .NET al posto di Get-FileHash. Run storico 20261213-220454-7c9aa2de: 1.033/1.038, 5 falliti, zero ignorati; build zero errori e avvisi. A5C serializza tutte le collection xUnit e stabilizza le coordinate Headless. Esito finale positivo riferito dall’utente, non rieseguito qui.
- M9, M10A–F4 e M11A1–A6C implementati; gate cumulativo riferito superato. IndustrialKnob conserva RotaryKnob, tre finiture, separazione 20 DIP, anteprima ambra, SET opzionale, feedback SP/PV, limiti e interlock.
- M10G5/M11 collaudo manuale e benchmark aperti; M10G6 release stabile solo con approvazione. Non introdurre nuovi controlli prima del consolidamento, salvo esplicita decisione utente.
- Leggere prima [RIPRESA_NUOVA_CHAT.md](RIPRESA_NUOVA_CHAT.md), [M11_VALIDATION_RECORD.md](M11_VALIDATION_RECORD.md), [ROADMAP.md](ROADMAP.md) e i documenti canonici indicati.

## Baseline precedente — M10G2/G3, 13/12/2026

- Fonte: `IndustrialControls-main.zip` fornito dall'utente, SHA-256 `106e81b930ee8d8dd405ee3e5e2555bdd03a1899fb66fd6d1d482464e4f9e5f8`.
- Identità invariata: `IndustrialControls.Avalonia 1.2.0-dev.1`, .NET 10 (global.json: 10.0.100, latestFeature), Avalonia 12.0.5.
- M10A–F4 presenti; ultimo avanzamento utente successivo a M10F4/M10G.
- Tutti i 318 file della fonte sono mantenuti; modifiche limitate alla documentazione e al manifest. Nessuna promozione, nessun cambio di API o sorgenti.
- Confronto con il precedente M10F4/M10G (277 file): 50 nuovi, 47 modificati, 9 rimossi, 221 identici (manifest incluso). Le nove rimozioni riguardano il materiale storico `evidence/`, non sorgenti o test; resta recuperabile dall'archivio precedente. Non ricreare evidenze mancanti come se fossero nuovi risultati.

### Stato storico alla consegna M10G2/G3 (non corrente)

| Area | Stato |
|---|---|
| M0–M8 / 1.0.0 | Baseline storica validata (167 test riportati nella documentazione originale) |
| M9 RC2 | Archivio 1.1.0-rc.2 congelato; M9J5 separato e aperto |
| M9/M10 nella linea di allora | Otto strumenti M9 e sei strumenti M10 implementati; gate cumulativo da dimostrare |
| Correzioni successive | Scale e letture non finite, comandi effettivamente abilitati, timer e focus, allarmi, cursori, accessibilità |
| Demo | 9 famiglie / 31 pagine, 44 PNG correnti + 8 PNG storici |
| Test | Tre nuove classi, 28 casi dichiarati, Avalonia.Headless; esiti non inclusi |
| M10G2/G3 | Documentazione e manifest allineati; nessuna modifica runtime |
| M10G4–G6 | Gate automatico, collaudo visivo/benchmark e decisione di release aperti |

### Riferimenti documentali (M10G2/G3)

1. [ROADMAP.md](ROADMAP.md): stato e sequenza delle prossime attività.
2. [M10_VALIDATION.md](M10_VALIDATION.md): gate automatico e matrice manuale.
3. [ARCHITECTURE.md](ARCHITECTURE.md), [PUBLIC_API.md](PUBLIC_API.md), [ACCESSIBILITY.md](ACCESSIBILITY.md): contratti e responsabilità.
4. [CONTROL_CATALOG.md](CONTROL_CATALOG.md), [DEMO_CATALOG.md](DEMO_CATALOG.md), [VISUAL_LANGUAGE.md](VISUAL_LANGUAGE.md), [LED_MATRIX_FONT.md](LED_MATRIX_FONT.md): strumenti, navigazione e stile.
5. [M9_INSTRUMENTS.md](M9_INSTRUMENTS.md), [M10_RESEARCH.md](M10_RESEARCH.md) e i sei dossier M10: specifiche e limiti.
6. [PERFORMANCE.md](PERFORMANCE.md), [RELEASE_CHECKLIST.md](RELEASE_CHECKLIST.md), [CHANGELOG.md](../CHANGELOG.md): benchmark, accettazione e cronologia.

### Regole da mantenere

Industrial90: strumenti fisici leggibili, lampade come indicatori di stato,
nessuna cifra 0/1 dinamica sotto i LED del registro, alfabeto matriciale 5×7
approvato. Distinguere comandi da feedback, qualità da valore, interlock HMI da
sicurezza dell'impianto. PidFaceplate non implementa il PID; dati storici e
permissivi non autorizzano comandi. IndustrialControls resta indipendente da
NuclearReactorSimulator e da qualsiasi applicazione host.

### Procedura corrente

Non ripetere il gate soltanto per il cambio chat. Usare preferibilmente la cartella A5C validata sul PC per i collaudi manuali e conservare PNG, manifest e log originali. Se si parte dal presente ZIP pre-cattura, usare `scripts\capture-m11-catalog.cmd` prima di `scripts\validate.cmd` quando occorre una nuova validazione. Non alterare o simulare evidenze. Ogni consegna è ZIP integrale, radice IndustrialControls-main, manifest aggiornato.

## Cronologia precedente (riferimento storico, non istruzioni operative)

Le sezioni seguenti descrivono i candidati alle rispettive date. Le indicazioni
«next», «current» e le versioni storiche non sostituiscono lo stato sopra.

## M8 RC1 Hotfix 1

Correzione di compilazione esclusivamente nel progetto di test:

- il riferimento `Avalonia.Media.Colors.Green` era risolto come
  `IndustrialControls.Avalonia.Media` a causa del namespace del test;
- il test usa ora il qualificatore globale
  `global::Avalonia.Media.Colors.Green`;
- la libreria e il contratto release restano invariati.


## M8 RC2

Optimization candidate based on RC1 Hotfix 1:

- no public API removals or renames;
- time-series storage is now a circular buffer;
- series lookup is dictionary-backed;
- direct-series ingestion is available;
- trend cursor text is generated only when read;
- gauge and selector accessibility updates are coalesced;
- stable brushes, pens, formats and selector labels are cached;
- benchmark output includes bytes per operation.

Validation requires the complete release gate and a new benchmark run on the same machine used for RC1.


## M8 RC3

Fixes the demo regression found after RC2:

- the focus adorner now uses Avalonia's `FocusAdornerTemplate`;
- startup failures are written to
  `%LOCALAPPDATA%\IndustrialControls.Avalonia.Demo\startup-error.log`;
- main-window construction failures show a fallback diagnostic window;
- the demo is a complete catalog with seven functional tabs;
- all high-level public controls from M0 through M7 are represented;
- dynamic M6 and M7 interaction examples are preserved.


## M8 RC4

Visual corrections requested from the complete demo catalog:

- `LedMarqueeDisplay` automatically fits its visible character count to the
  arranged width;
- a full blank viewport precedes every message cycle;
- resizing restarts the message from the real right edge;
- `AlarmAnnunciator` uses a neutral industrial enclosure;
- the legacy alarm lens is rendered with concentric `Ellipse` elements;
- priority colors are advisory blue, caution yellow, warning amber and
  critical red;
- clickable operator controls use the hand cursor.


## M8 RC4 Hotfix 1

Compile-only test correction:

- XML fragments embedded in C# assertions now escape internal double quotes;
- the corrected assertions cover the circular legacy lens, removed brown
  palette and hand-cursor theme setters;
- production code and visual output are unchanged.


## M8 RC5

The RC4 palette tests failed because `SolidColorBrush` is an Avalonia object
owned by a dispatcher thread. RC5 adds `AlarmAnnunciator.PriorityColor`, a
plain `Color` value suitable for tests and non-rendering logic. The existing
`PriorityBrush` and visual output remain unchanged.


## Documentation update after RC5 validation

The root README is now a user-facing integration guide. Historical milestone
status was removed from the README and remains available only in roadmap,
handoff and changelog documents.

The README now documents:

- package and project-reference installation;
- theme registration;
- every public control family;
- AXAML and C# examples;
- MVVM and binding;
- alarm sequencing;
- high-frequency trend acquisition;
- accessibility;
- keyboard interaction;
- performance;
- customization;
- demo and validation commands.


## M8 RC6-A candidate

Functional-safety candidate based on the validated RC5 baseline:

- gauge evaluation may use a derived engineering value;
- `DeviationGauge` uses deadband-adjusted deviation for scale and status;
- legacy alarm annunciators now retain transient alarms;
- spring-return input uses pointer capture;
- binding-driven interlock changes return the command to center;
- illuminated push buttons expose and enforce interlock state.

The next planned phase after validation is RC6-B, covering Avalonia property
coercion and reactive notification contracts.


## M8 RC6-A Hotfix 1

Compile-only correction:

- `SpringReturnSwitch` and `IlluminatedPushButton` now import
  `Avalonia.Styling`;
- this enables the `PseudoClasses.Set(...)` extension method;
- functional behavior and package version remain unchanged.


## M8 RC6-A Hotfix 2

Definitive pseudo-class compile correction:

- replaced `PseudoClasses.Set(name, bool)` with direct
  `IPseudoClasses.Add(name)` / `Remove(name)` calls;
- removed the incorrect `Avalonia.Styling` import;
- added a source-level regression test for both affected controls.


## M8 RC6-B candidate

Cumulative candidate based on RC6-A Hotfix 2:

- dynamic capacities and ranges are enforced through Avalonia-property
  handlers rather than CLR setters;
- `SetCurrentValue` preserves bindings and styles during normalization;
- alarm summary counts are observable;
- cosmetic alarm text changes preserve blink phase;
- cursor readout tracks time-window changes;
- accessibility metadata has a synchronous fallback;
- validation scripts fail on native command errors and use the Microsoft
  Testing Platform `--project` syntax.

After validation, the planned next phase is RC6-C rendering and performance
hardening.


## M8 RC6-B Hotfix 1

Compile-only test correction:

- escaped the trailing backslash in the validation-script regression test;
- production code and validation scripts are unchanged;
- package version remains `1.0.0-rc.8`.


## M8 RC6-C candidate

Cumulative candidate based on validated RC6-B:

- marquee source padding is cached and capacity has a single deterministic law;
- strip-chart rendering is decimated to a pixel-oriented budget;
- all strip-chart pens and brushes are reused;
- quality discontinuities remain explicit;
- `MajorGridSeconds` drives the time grid;
- direct-handle ingestion obeys recorder pause state;
- operator controls share an interlocked pseudo-class and amber status
  treatment;
- benchmark coverage includes marquee advancement and 100,000-sample strip
  planning.

The planned next phase after validation is RC6-D, the final API cleanup and
release gate before 1.0.0.


## M8 RC6-C Hotfix 1

Compile-only XML documentation correction:

- replaced unresolved inherited-property
  `<see cref="TimeWindowSeconds"/>` with
  `<c>TimeWindowSeconds</c>`;
- production behavior is unchanged;
- package version remains `1.0.0-rc.8`.


## M8 RC6-C Hotfix 2

The failing quality-decimation assertion expected at least 500 selected points.
The deterministic plan actually contains:

- 499 selected points;
- 496 rendered segments;
- 2 quality breaks (`Bad`, `Unavailable`);
- 1 uncertain point.

The renderer was already preserving the discontinuities. The internal
diagnostic contract now reports quality breaks and uncertain points directly,
and the regression test validates those values. Production rendering is
unchanged.


## M8 RC6-D candidate

Final release-candidate cleanup based on validated RC6-C Hotfix 2:

- removed `StripChartRecorder.PaperSpeed`, which was decorative and did not
  affect geometry;
- the strip-chart header now reports the actual time window and grid interval;
- toggle and rocker controls share internal bistable behavior without changing
  their public contracts;
- automation IDs now collapse separators and provide a deterministic fallback;
- package inspection validates the exact expected version and additional
  release documentation;
- a standalone consumer project restores, builds and runs against the generated
  package;
- PowerShell and CMD gates now end with `M8 RC6-D VALIDATION PASSED`.

After validation, the only planned code change is the stable-version promotion
from `1.0.0-rc.9` to `1.0.0`.


## M8 RC6-D Hotfix 1

Compile-only test correction:

- escaped the XML attribute quotes in the package-consumer source assertion;
- no production, package or release-gate behavior changed;
- package version remains `1.0.0-rc.9`.


## M8 RC6-D Hotfix 2

Test-contract correction:

- the old test required `<c>TimeWindowSeconds</c>`, which had legitimately
  disappeared when the decorative `PaperSpeed` XML comment was removed;
- the test now verifies that no unresolved `cref` exists and that the
  strip-chart header uses the actual `TimeWindowSeconds` and
  `MajorGridSeconds` values;
- production code and package version are unchanged.


## M8 RC6-D Hotfix 3

Package-consumer gate correction:

- the temporary consumer project is generated below the repository and was
  inheriting the parent `Directory.Packages.props`;
- the generated project now sets
  `<ManagePackageVersionsCentrally>false</ManagePackageVersionsCentrally>`;
- its explicit `PackageReference` version therefore validates the exact
  candidate package without conflicting with repository CPM;
- library, public API and package version are unchanged.


## IndustrialControls.Avalonia 1.0.0 stable release candidate

This candidate is a version-promotion-only release based on validated RC6-D
Hotfix 3.

Changes:

- package version changed from `1.0.0-rc.9` to `1.0.0`;
- runtime release metadata changed to `1.0.0`;
- README and package-usage examples target `1.0.0`;
- package, consumer and gate expectations target the stable version;
- gate label changed to `1.0.0 VALIDATION PASSED`;
- stable changelog and release-checklist entries added;
- no functional production behavior changed after the validated RC6-D
  baseline.

The stable baseline becomes official only after the complete local gate and
manual demo validation pass.


## IndustrialControls.Avalonia 1.0.0 Docs1

Documentation-only update based on the validated stable `1.0.0` candidate:

- seven user-provided PNG screenshots copied to the root `screenshot` folder;
- README gallery uses repository-relative image paths;
- images are included in the NuGet package;
- package validation requires all seven entries;
- a stable-release test verifies every README reference, file and PNG
  signature;
- production code and public API are unchanged.

Because the `.nupkg` contents changed, rerun the complete validation gate before
accepting Docs1 as the final archived stable baseline.


## M9A — Proposta di estensione del catalogo

Lavoro di progettazione, non release. Il piano [M9_INSTRUMENTS.md](M9_INSTRUMENTS.md)
è il riferimento per la prossima fase. Il runtime 1.0.0 è invariato. Eseguire
il gate locale prima del primo incremento produttivo; il conteggio storico
167 non certifica la copia corrente che include IndustrialDiagram.


## M9B — SevenSegmentDisplay

B1–B3 implementati e accettati dall’utente il 13/12/2026 (tutti i test passati, stile apprezzato; conteggio e log non forniti). Leggere il contratto realizzato in
[M9_INSTRUMENTS.md](M9_INSTRUMENTS.md). Eseguire `scripts\validate.cmd` oppure
`scripts/validate.ps1` su Windows con .NET 10 e verificare la sezione
VECTOR SEVEN-SEGMENT in Lamps & LED. Il gate stampa il label storico 1.0.0:
non significa che il candidato sia già la release stabile. Non pubblicare
il package generato con versione 1.0.0. La baseline M9A non è stata rieseguita
prima delle modifiche perché dotnet non è disponibile nell'ambiente. Nessun
esito indipendente di build, test o rendering runtime viene dichiarato dal preparatore.

## M9B4 — Piano esteso

M9H IndustrialSlider e M9I StripChartRecorder sono evoluzioni di tipi esistenti;
M9J consolida. M9C TankDisplay è implementato; M9D implementato con collaudo cumulativo differito su richiesta dell’utente. Vedi M9_INSTRUMENTS.md.
Runtime/test identici al pacchetto M9B; nessun nuovo collaudo eseguito.

## M9C — TankDisplay

Due sole forme richieste dall'utente: Circle e RoundedRectangle. Modello
TankLevelModel, controllo TankDisplay, renderer TankDial e tema Industrial90.
Soglie atomiche opzionali, isteresi, qualità, livello altezza e valore grezzo.
Demo Gauges; test M9TankDisplayTests. SDK non disponibile nel container,
quindi collaudo cumulativo e visuale aperto. Non pubblicare NuGet.

## M9D — ValveIndicator

Controllo passivo; quattro famiglie, cinque stati, orientamento, attuatore e
attacchi facoltativi. Feedback di stato e posizione con qualità indipendenti.
Controllo finecorsa disabilitato di default. Demo Gauges, M9ValveIndicatorTests.
M9C non collaudato: l’utente chiede di continuare. Nessuna build/test .NET nel
container; M9E è stato poi implementato, gate cumulativo ancora aperto. Non pubblicare NuGet.

## M9E — LevelMeter

Modello di scala/picco LevelMeterModel, canale bindabile LevelMeterChannel,
controllo LevelMeter, renderer LevelMeterDial. Mono/stereo/multicanale, barre
continue/segmentate, orientamento, qualità e picco indipendenti. Demo Gauges,
M9LevelMeterTests e benchmark smoke. M9C–M9E non ancora collaudati; SDK non
installato nel container. Prossimo M9F IndustrialSwitch. Non pubblicare NuGet.

## M9F — IndustrialSwitch

Nuovo controllo a leva/bilanciere mantenuto, due/tre posizioni, orientamento,
protezione, interlock, read-only e lampada indipendente. Input con pulsanti
nativi e tastiera; SelectionCommitted distingue azioni operatore da feedback.
Nessuna modifica ai controlli precedenti; otto esempi e 49 casi xUnit
predisposti. M9C–M9F non collaudati; prossimo M9G ThumbwheelSwitch.
Non pubblicare NuGet con metadati storici 1.0.0.

## M9G — ThumbwheelSwitch

Aggiunto selettore a tamburi indipendenti, modello intero scalato e API decimal.
Conferma esplicita di default, modalità immediata opzionale, limiti operatore,
segno, tastiera, interlock, annullamento su update applicativo. Otto demo,
40 casi xUnit predisposti, non eseguiti. Gate cumulativo M9C–M9G aperto.
Prossimo M9H: evolvere IndustrialSlider esistente secondo H1/H2/H3, preservando
Value, API legacy e comportamento di input preesistente. Non pubblicare NuGet.


## M9H1–H2 — IndustrialSlider (prima tranche)

Evoluzione del tipo esistente, non nuovo controllo: feedback opzionale con
qualità, valore grezzo, delta e stato; scala vettoriale passiva SP/PV,
orientamento verticale e inversione. Corretto il problema di IsEnabled
imposto localmente tramite coercizione; aggiunto IsReadOnly. Dieci demo,
37 casi xUnit predisposti, non eseguiti. Gate cumulativo M9C–M9H aperto.
M9H3 completato nel successivo incremento; vedi sotto. ValueChanged
non equivale a commit operatore. Non pubblicare NuGet con versione 1.0.0.


## M9H3 — IndustrialSlider (completamento candidato)

Modalità gestita opt-in, limiti operatore distinti dalla scala, anteprima locale
OneWay fino al rilascio, ValueCommitted e richieste esplicite/automation.
Legacy invariato per impostazione predefinita. Il modello non tocca Value in
anteprima; cancel su capture loss, focus, detach, update e interlock. Verifiche
strutturali soltanto, 47 casi xUnit predisposti, nessun build/test .NET eseguito. Test cumulativi e gate
visuale M9C–M9H restano aperti. Prossimo M9I — StripChartRecorder, con priorità
M4, qualità e interruzioni, poi M9J. Non pubblicare NuGet.

## M9I1 — StripChartRecorder M4 (candidato)

Motore streaming per colonne fisiche, first/min/max/last ordinati e
deduplicati, separazione per qualità e dropout, diagnostica condivisa con
rendering. Migrazione esplicita dei due gate numerici M8, nuovi test
M9StripChartDecimatorTests, demo statica 10k campioni. Nessuna modifica
all'API pubblica, al buffer, alla carta, alla griglia o a TrendChart.
L'ordine regressivo interrompe il tratto; validazione temporale, gap e batch
sono I2. API Avalonia TopLevel.RenderScaling per budget fisico;
DPI reale, build/test e benchmark non verificati. Prossimo M9I2.
M9C–M9I1 restano candidati, non pubblicare package 1.0.0.

## M9I2 — StripChartRecorder acquisition (candidato)

AddSamples e AddSamplesMicroseconds atomici per singola serie, timestamp
relativi e ordine non decrescente, capacità invariata, espulsioni e copertura.
API legacy invariata di default; controllo ordine e gap configurabili.
Storage resta double seconds; interi limitati a ±2^51 microsecondi.
29 casi xUnit predisposti, non eseguiti. Demo statica 80/70/10 e M4 ora batch.
Nessun nuovo thread, origine o coda implicita. M9I2 da collaudare;
vedi stato M9I3 qui sotto. Non pubblicare 1.0.0.

## M9I3 — StripChartRecorder presentation (candidate)

Window-only shared autoscale, optional acquisition-time hold, bounded 1–2–5
axes, manual density guard, independent grid/axis/legend flags, relative and
acquisition-origin labels. Two static demos, 25 new xUnit cases prepared.
Baseline M9I2 CRC and 181/181 hashes verified. Existing acquisition, M4 and
other controls unchanged; base GetEffectiveRange made virtual. No SDK here;
no .NET test, benchmark or visual gate passed. Next M9I4 benchmark and
consolidation, then M9J cumulative release gate. M9C–M9I3 remain unvalidated.

Controlli statici: 10 XML ben formati, altri sorgenti e test precedenti
immutati salvo recorder, demo e virtualizzazione del metodo base; verifica
aritmetica indipendente di 5.000 configurazioni ordinarie della griglia,
non esecuzione del codice C#.

## M9I4 — StripChartRecorder performance (candidate)

Bulk ring append and bounded stack/pooled microsecond scratch implemented;
API and visual identity unchanged. 11 additional xUnit cases prepared.
Independent FIFO arithmetic parity 10,000 transitions; not a C# execution.
Core benchmark extended, separate desktop raster diagnostic and artifact CSV/PNG
export prepared. See PERFORMANCE.md. SDK absent: build, tests, timings,
allocations and live DPI gate all pending. M9J next: consolidate and validate
all instruments from M9C onward; keep version 1.0.0 metadata until release
promotion is explicitly approved. Do not publish this candidate.

## M9J1 — audit trasversale (documentazione)

Baseline produttiva M9I4 invariata. Leggere `M9J_AUDIT.md` prima di M9J2:
8 rilievi (difformità statiche, rischi runtime e gate release); 407 casi M9
contati staticamente, non eseguiti. Priorità comandi post-binding, input
managed e metadata. Nessuna pubblicazione 1.0.0 o 1.1.0. M9J2 è il prossimo
incremento; collaudo cumulativo ancora differito.

## Ricerca M10 — priorità approvate (13/12/2026)

Prima tranche nell’ordine della lista utente: M10A BitFieldIndicator, M10B
StateTimeline, M10C PermissivePanel, M10D CounterDisplay, M10E AnalysisChart,
M10F PidFaceplate. M10G consolidamento proposto. Altri candidati nel backlog.
Vedi `M10_RESEARCH.md` per specifiche preliminari, fonti e gate proposti.
Nessuna implementazione M10.
SevenSegmentDisplay M9B è riferimento estetico accettato.


## M9J2 — consolidamento funzionale

Correzioni J1-01..05 inserite; J1-06 test aggiuntivo, nessuna ottimizzazione
senza misure. Leggere il registro aggiornato `M9J_AUDIT.md` per limiti e gate.
M9J3 è prossimo (demo, API/catalogo e gate sviluppo); M9J4 metadata prerelease,
M9J5 collaudo cumulativo. M9B accettato, tutto M9C–M9J2 ancora da collaudare.
M10A–F approvati in ordine, non iniziare prima della chiusura M9.
Non pubblicare o distribuire NuGet con identità stabile 1.0.0.

## M9J3 — gate and evidence

Read M9_VALIDATION.md before validation. `scripts\validate-m9.cmd` does not pack
and preserves logs; consumer expanded for eight instruments and local source
mapping. M9J4 next: version alignment, package and release tests. M9J5 actual
acceptance. 447 M9 test cases expected, no new executed tests. M10 order unchanged.

## M9J4 — candidate alignment and deferred acceptance

Package/runtime version 1.1.0-rc.1; FileVersion 1.1.0.0, AssemblyVersion
1.0.0.0 retained. Full gate now uses one PowerShell implementation (cmd
wrapper), per-run logs and package hashes. Exact local consumer and symbol
checks; 4 additional xUnit cases (451 M9 cases expected). No changes to
control implementation, theme or geometry; demo release text updated only.
No SDK/PowerShell available, no runtime tests or pack performed. M9J5 remains
pending on the frozen ZIP. M10A BitFieldIndicator next on a distinct development
baseline; proposed 1.2.0-dev.1 identity to be aligned before any packing.
M10 priorities and audit obligations remain unchanged.

## M9J4A — LED matrix alphabet

User requested real lit green/red LEDs in the information panel, uppercase,
numbers and basic symbols, nuclear-control-room aesthetic. Replaced static and
marquee TextBlock templates with LedMatrixDial and shared original 5×7 masks.
Retain separate RC1 archive; RC2 current, 17 new test cases not executed.
Next M10A, separate prerelease line; preserve M10 priorities and merge eventual
M9 fixes. See LED_MATRIX_FONT.md. SevenSegmentDisplay unchanged.

## M10F4 / M10G — candidato per validazione

Composizione opzionale history/conditions implementata, 14 nuovi casi xUnit predisposti (7 F4 + 7 catalogo). Consumer e metadati aggiornati; eseguire `scripts\validate.cmd` dal nuovo ZIP. Vedi M10_VALIDATION.md per log, scenari manuali e benchmark. Nessuna compilazione o pack eseguito in questo ambiente; M10G audit runtime aperto.


## Roadmap storica M0–M11

## M0 — Foundation

**VALIDATED**

## M1 — Industrial90 visual foundation

**VALIDATED**

## M2 — Lamps and illuminated buttons

**VALIDATED**

## M3 — LED displays and alarm systems

**VALIDATED**

## M4 — Gauges

**VALIDATED — HOTFIX 4**

## M5 — Operator controls

**VALIDATED — HOTFIX 3**

## M6 — Trends and screens

**VALIDATED — HOTFIX 2**

## M7 — Alarm Indicators & Static Panel Elements

**VALIDATED — HOTFIX 3**

## M8 — Stabilization and release

Release candidate storico:

- versione `1.0.0-rc.9`;
- contratto API pubblico;
- metadati di accessibilità;
- live region per allarmi;
- navigazione tastiera;
- focus adorner;
- test di copertura del tema;
- verifica long-run dei buffer;
- benchmark smoke;
- pack NuGet;
- ispezione automatica del pacchetto;
- documentazione di integrazione e rilascio.

Stato: **CANDIDATE — RC6-D**

## Gate finale storico M8

Dopo la validazione locale di RC6-D verrà preparata la release stabile `1.0.0`.


### RC2 — Allocation & update-path optimization

- buffer circolare O(1);
- lookup serie tramite dizionario;
- overload diretto con `SignalTraceSeries`;
- cursore trend lazy;
- cache di pennelli, formati e label;
- metadati di accessibilità coalescenti;
- benchmark con bytes/operazione.


### RC3 — Demo catalog & startup hardening

- `FocusAdornerTemplate` corretto;
- diagnostica di avvio;
- finestra di fallback;
- demo completa in sette schede;
- test di copertura del catalogo.


### RC4 — Lamps & LED visual refinement

- marquee adattivo alla larghezza;
- ingresso del testo dal bordo destro;
- annunciatori legacy con palette neutra;
- lente circolare esplicita;
- cursore a mano sui controlli cliccabili.


### RC5 — Dispatcher-independent alarm palette

- `AlarmAnnunciator.PriorityColor`;
- test palette non dipendente da `SolidColorBrush`;
- rendering legacy invariato.


### RC6-A — Functional safety fixes

- DeviationGauge basato sullo scostamento;
- deadband operativo;
- memoria latched per AlarmAnnunciator;
- pointer capture del SpringReturnSwitch;
- rilascio su interlock via binding;
- interlock completo del pulsante illuminato.

Stato: **CANDIDATE**


### RC6-A Hotfix 1

Correzione namespace `Avalonia.Styling` per le pseudo-classi.


### RC6-A Hotfix 2

Gestione pseudo-classi tramite `IPseudoClasses.Add/Remove`.


### RC6-B — Avalonia property and reactive contracts

- side effect spostati negli handler AvaloniaProperty;
- coercizione binding-safe di selettore e manopola;
- contatori allarmi osservabili;
- cursore trend correttamente invalidato;
- lampeggio non riavviato dai testi;
- fallback accessibilità senza SynchronizationContext;
- gate validate fail-fast e compatibile con MTP.

Stato: **VALIDATED**


### RC6-B Hotfix 1

Correzione literal C# nel test del gate di validazione.


### RC6-C — Rendering & Performance Hardening

- capacità marquee deterministica;
- sorgente marquee in cache;
- decimazione per pixel dello strip chart;
- risorse grafiche riutilizzate;
- griglia temporale basata su MajorGridSeconds;
- benchmark render-plan da 100.000 campioni;
- pseudo-classe interlocked comune.

Stato: **VALIDATED — HOTFIX 2**


### RC6-C Hotfix 1

Correzione `cref` XML della proprietà ereditata `TimeWindowSeconds`.


### RC6-C Hotfix 2

Diagnostica esplicita delle discontinuità e dei punti incerti nello strip chart.


### RC6-D — Final API Cleanup & Release Gate

- rimozione dell'API decorativa `PaperSpeed`;
- header strip-chart basato su finestra e griglia reali;
- comportamento bistabile condiviso internamente;
- normalizzazione robusta degli automation ID;
- validazione esatta del `.nupkg`;
- smoke test con applicazione consumer indipendente;
- checklist finale e documentazione API riallineate.

Stato: **VALIDATED — HOTFIX 3**


### RC6-D Hotfix 1

Correzione del literal C# nel test del `PackageReference` consumer.


### RC6-D Hotfix 2

Riallineamento del test XML-doc al contratto finale dello strip chart.


### RC6-D Hotfix 3

Isolamento del progetto consumer temporaneo dalla Central Package Management
del repository.


### IndustrialControls.Avalonia 1.0.0

- promozione della versione stabile;
- metadati NuGet e runtime allineati;
- changelog stabile;
- gate rinominato `1.0.0 VALIDATION PASSED`;
- package consumer configurato sulla versione stabile;
- checklist finale convertita in gate di accettazione della baseline.

Stato: **VALIDATED — 167 TESTS, PACKAGE AND CONSUMER GATES PASSED**


### IndustrialControls.Avalonia 1.0.0 Docs1

- cartella radice `screenshot`;
- sette schermate del catalogo demo;
- galleria visuale nel README;
- immagini incluse e verificate nel pacchetto NuGet.

Stato: **DOCUMENTATION CANDIDATE — PACKAGE REVALIDATION REQUIRED**


## M9 — Estensione del catalogo strumentale

**M9B1–B3 — test e stile approvati dall’utente (13/12/2026). M9B4 — piano esteso, solo documentazione.**

Otto strumenti: SevenSegmentDisplay, TankDisplay, ValveIndicator, LevelMeter,
IndustrialSwitch, ThumbwheelSwitch, IndustrialSlider e StripChartRecorder. Vedi [piano M9](M9_INSTRUMENTS.md) per
contratti, sequenza, criteri di accettazione e limiti della verifica corrente.

| Fase | Attività | Stato |
|---|---|---|
| M9A | Piano iniziale | Completato |
| M9B | SevenSegmentDisplay | Accettato dall’utente |
| M9B4 | Estensione del piano | Completato (documentazione) |
| M9C | TankDisplay (cerchio/rettangolo raccordato) | Implementato, da collaudare |
| M9D | ValveIndicator | Implementato, da collaudare |
| M9E | LevelMeter | Implementato, da collaudare |
| M9F | IndustrialSwitch | Implementato, da collaudare |
| M9G | ThumbwheelSwitch | Implementato, da collaudare |
| M9H1–H2 | IndustrialSlider: SP/PV, scala, verticale, interlock | Implementato, da collaudare |
| M9H3 | IndustrialSlider: limiti operatore e commit del gesto | Implementato, da collaudare |
| M9I1 | StripChartRecorder: M4, picchi e continuità | Implementato, da collaudare |
| M9I2 | StripChartRecorder: tempo, qualità, gap e batch | Implementato, da collaudare |
| M9I3 | StripChartRecorder: scala, legenda e autoscale | Implementato, da collaudare |
| M9I4 | StripChartRecorder: benchmark e consolidamento | Implementato, misure .NET da eseguire |
| M9J1 | Audit trasversale | Audit statico documentato; rilievi aperti |
| M9J2 | Correzioni mirate e uniformità | Implementate; gate runtime aperto |
| M9J3 | Demo, documentazione e gate cumulativo | Predisposto; gate runtime aperto |
| M9J4 | Candidato di release 1.1.0-rc.1 | Sorgenti e gate predisposti; pack non eseguito |
| M9J4A | Alfabeto LED e pannello informativo, 1.1.0-rc.2 | Implementato; da collaudare |
| M9J5 | Collaudo e promozione | Differito; nessuna promozione stabile |

Il consolidamento precedentemente M9H slitta a M9J. Nessuna modifica runtime
in M9B4; non pubblicare package M9 con metadati storici 1.0.0.

Collaudo M9C rinviato dall’utente il 13/12/2026; eseguire il gate cumulativo M9C–M9I prima della release.

Audit e criteri di chiusura: [M9J_AUDIT.md](M9J_AUDIT.md).

## M10 — Prima tranche prioritaria approvata

Selezione utente 13/12/2026. Specifiche e bozzetti da approfondire.

| Fase | Controllo | Stato |
|---|---|---|
| M10A–A1 | BitFieldIndicator | Implementato; correzione grafica utente; collaudo manuale aperto |
| M10B1 | StateTimeline: modello temporale | Implementato; test inclusi nel gate cumulativo riferito positivo |
| M10B2 | StateTimeline: renderer, assi e marcatori | Implementato; collaudo manuale aperto |
| M10B3 | StateTimeline: cursore/zoom e durata | Implementato; collaudo manuale aperto |
| M10B4 | StateTimeline: benchmark e demo | Implementato; benchmark e collaudo aperti |
| M10C | PermissivePanel | C1–C3 implementati; collaudo manuale aperto |
| M10D | CounterDisplay | D1–D4 implementati; collaudo manuale aperto |
| M10E1–E2 | AnalysisChart: dataset e indice | Implementati; collaudo manuale aperto |
| M10E3 | AnalysisChart: renderer e navigazione | Implementato; collaudo manuale aperto |
| M10E4 | AnalysisChart: cursori A/B e misure | Implementato; collaudo manuale aperto |
| M10E5 | AnalysisChart: benchmark e regressioni | Implementato; benchmark e collaudo aperti |
| M10F1 | PidFaceplate: feedback, scale e autorizzazioni | Modello implementato; collaudo manuale aperto |
| M10F2 | PidFaceplate: composizione Industrial90 | Implementato; collaudo manuale aperto |
| M10F3 | PidFaceplate: richieste, pending e feedback | Implementato; collaudo manuale aperto |
| M10F4 | PidFaceplate: mini trend, permissivi, demo e regressioni | Implementato; collaudo manuale aperto |
| M10G | Consolidamento cumulativo | Nuova baseline utente acquisita; dettagli G1–G6 sotto |

### M10G — consolidamento della baseline utente

| Fase | Attività | Stato |
|---|---|---|
| M10G1 | Confronto con M10F4/M10G e audit delle correzioni | Confronto statico effettuato; regressioni incluse nel gate riferito positivo; audit manuale aperto |
| M10G2 | Allineamento documentazione e cataloghi | Completato (solo documentazione) |
| M10G3 | Manifest e ZIP integrale | Completato per questa consegna documentale |
| M10G4 | Gate cumulativo automatico e eventuali correzioni | Superato sulla linea M11A5C (conferma utente; log finali non ricevuti) |
| M10G5 | Collaudo grafico, accessibilità e prestazioni | Aperto, coordinato con M12 e H2–H3 |
| M10G6 | Audit conclusivo e decisione release 1.2.0 | Aperto; richiede approvazione e gate della versione promossa |

I tre nuovi gruppi di regressioni coprono letture/scale, comandi/ciclo di vita e
presentazione/allarmi/accessibilità. La demo ha 9 famiglie, 31 pagine e 44 PNG nel presente ZIP pre-cattura; 45 attesi nella cartella locale post-cattura. Non sono stati ricevuti i log finali A5C. La versione rimane `1.2.0-dev.1`.

Gate operativo: [M10_VALIDATION.md](M10_VALIDATION.md). Contesto di ripresa:
[PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). M9J5 si esegue esclusivamente dalla
RC2 1.1.0-rc.2 archiviata, se richiesta; il gate M10 non la promuove.


## M11 — IndustrialKnob

Vedi [M11_INDUSTRIAL_KNOB.md](M11_INDUSTRIAL_KNOB.md).

| Fase | Attività | Stato |
|---|---|---|
| M11A1 | Contratto e geometria rotativa, scala e anteprima | Implementato; incluso nel gate riferito positivo |
| M11A2 | Varianti grafiche Industrial90 | Implementato; gate riferito positivo, grafica manuale aperta |
| M11A2B | Display numerico separato dalla scala | Implementato; gate riferito positivo, verifica visiva aperta |
| M11A3 | Interazione e conferma | Implementato; gate riferito positivo, verifica manuale aperta |
| M11A4 | Feedback e autorizzazioni | Implementato; gate riferito positivo, grafica manuale aperta |
| M11A5 | Test, demo, catalogo e gate | A5C gate superato secondo conferma utente; evidenze finali non ricevute |

Ordine operativo corrente: M12 secondo la sezione iniziale; acquisire in parallelo le evidenze originali quando disponibili; collaudi manuali M9–M12, benchmark comparativi e approvazione finale. Cattura e gate solo per una nuova estrazione da collaudare o per successive modifiche. Vedi M11_INDUSTRIAL_KNOB.md. Il gate sulla linea M11 include M10, ma non certifica retroattivamente gli ZIP archiviati. Nessuna promozione della versione.


## Gate e criteri storici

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

### M12C9 / historical preparation, automatic coverage acquired through E5

The current procedure and visual matrix are in [M12C_VALIDATION.md](M12C_VALIDATION.md). Historical targeted scripts remain available for diagnosis.

### M12D1 / historical preparation (automatic coverage acquired through E5)

- [ ] `scripts\validate-m12d1.cmd`: 21 new cases plus 24 M9 decimator, 29 M9 acquisition and 17 M6 regressions (91 executions).
- [ ] Dense trend demo: both single-sample extrema, temporal gap, isolated red/gray markers, amber run, narrow plot and DPI.
- [ ] Package consumer confirms nullable gap threshold and preserved out-of-order ingestion.
- [ ] Next cumulative gate includes all 21 cases in addition to C9 minimum (now 1,490 expected). Historical C9 wrapper retains its original M12A–C minima; do not treat it alone as D1 class coverage. C4–C8/D1 tests and C3–C8/D1 visual review open.

### M12D2 / historical preparation (automatic coverage acquired through E5)

- [ ] `scripts\validate-m12d2.cmd`: 28 new cases + 25 M9 axes + 17 M6 + 21 D1 = 91 executions.
- [ ] Demo TREND AUTOSCALE / WINDOW AND HOLD: old peak outside window, immediate vs held Y range, actual acquisition-time contraction; check fixed range unchanged, empty and invalid-only fallback, visible/hidden and Uncertain.
- [ ] Consumer smoke confirms AutoScaleHoldSeconds default and configuration, window range and original retained samples.
- [ ] D2 historical preparation minimum 1,518; superseded by D3 cumulative minimum below. No PASS claimed.

### M12D3 / historical preparation (automatic coverage acquired through E5)

- [ ] `scripts\validate-m12d3.cmd`: 26 new + 28 D2 + 21 D1 + 17 M6 + 6 M8 allocation + 11 M8 reactive + 8 presentation regression = 117 executions.
- [ ] Demo TREND PRESENTATION / CLIP AND LEGEND: narrow/wide and DPI, wrapped legend, +N, long names, title and labels, no drawing beyond frame/plot, edge chevrons, no flattened trace for out-of-range run, clock rollover, NO DATA for old channel, unmodified cursor raw value and quality. Test relative and acquisition seconds modes too.
- [ ] Consumer smoke M12D3, all existing tests unchanged. Full cumulative expected minimum 1,544, C4–C8/D1–D3 (180 new) outstanding, C3–C8/D1–D3 visual outstanding. No PASS claimed. E1 specification and E2–E4 implemented; continue E5 without requiring immediate Windows testing.

### M12E / oscilloscope gate (historical preparation; cumulative result below)

- [x] Specification and source characterization: [M12E_OSCILLOSCOPE_SPEC.md](M12E_OSCILLOSCOPE_SPEC.md). E1 docs only.
- [x] E2 acquisition implemented; 32 targeted cases prepared, no execution.
- [ ] `scripts\validate-m12e2.cmd`: 32 new + 17 M6 + 11 M8 reactive = 60 executions; minimum cumulative expected 1,576.
- [x] E3 trigger implemented; 55 targeted cases prepared, no execution.
- [ ] `scripts\validate-m12e3.cmd`: 55 new + 32 E2 + 17 M6 + 11 M8 = 115 executions; minimum cumulative expected 1,631; total deferred new cases 267, 735 targeted executions including repetitions.
- [x] E4 renderer implemented; 32 targeted cases prepared, no execution.
- [ ] `scripts\validate-m12e4.cmd`: 32 new + 55 E3 + 32 E2 + 17 M6 + 11 M8 = 147 executions; minimum cumulative expected 1,663; total deferred new cases 299, 882 targeted executions including repetitions.
- [x] E5 demo, 7 new acceptance cases, consumer and benchmark/gate prepared.
- [x] `scripts\validate-m12e5.cmd`: 1,670 PASS, zero failed/skipped, package/symbols/consumer, 47 PNGs and 33 benchmark scenarios reported in user baseline; 306 prior deferred cases recovered.
- [ ] E5 actual measurements, visual matrix and review of live DPI/software behavior; no promotion.
- [x] Prior C4–E5 automatic debt recovered by E5 cumulative gate; individual historical launcher entries above describe preparation, not a requirement to repeat those runs.
- [ ] F1 automatic/visual and final cumulative F–H gate; no release promotion.

## Note storiche non duplicate nei documenti attivi

<!-- Provenienza: PROJECT_HANDOFF -->
Il 14/12/2026 il [gate M12E5](M12E_VALIDATION.md) ha superato 1.670 test su 1.670, senza casi ignorati. Verificati pacchetto, simboli e consumer NuGet. Generati 47 PNG del catalogo e registrati 33 scenari di benchmark. Restano aperte la verifica grafica da M12C3 e la valutazione delle prestazioni. Versione 1.2.0-dev.1 invariata.

<!-- Provenienza: PROJECT_HANDOFF -->
M12F2 (storico di lotto, successivamente confermato PASS dall’utente; consolidamento M2/M3): `AlarmStateMachine` interna e senza stato duplicato con regole pure per fronti di condizione, memoria, ACK/RESET, rilascio dopo cambio latching, stato visuale, testo e lampeggio. I due tipi pubblici conservano le proprietà Avalonia, l’ordine delle scritture, i binding, le differenze di Activate ripetuto e le rispettive opacità. Nessuna modifica di tema, palette, demo, pannelli o clock F1. 12 nuovi casi e 214 regressioni (226 esecuzioni con `scripts\validate-m12f2.cmd`, incluso il launcher F1 per classi). Gate E5 1.670 PASS riportato dalla baseline locale; 31 nuovi casi F1–F2 pendenti, minimo cumulativo atteso 1.701. Grafica e prestazioni restano aperte. Prossimo F3 (metadata); nessuna promozione.

<!-- Provenienza: PROJECT_HANDOFF -->
M12F1 (storico di lotto, collaudo ancora aperto): un `SharedDispatcherClock` per dispatcher proprietario, un solo DispatcherTimer nativo attivo quando vi sono sottoscrizioni; `SharedControlTimer` conserva le cadenze nominali e l’eligibilità dei sette controlli. Lampade e due annunciatori condividono la fase a parità di intervallo, anche dopo attach differito; un nuovo lampeggio può quindi iniziare durante la fase attenuata. Tick monotoni, niente recupero a raffica, snapshot riutilizzato e verifica delle iscrizioni durante callback reentranti. Marquee, LevelMeter, IndustrialDiagram e PID conservano la propria semantica temporale; il TimeProvider del PID, i clock elapsed e il tempo di acquisizione dei grafici non sono sostituiti. Nessun cambio API pubblica, tema o demo. 19 nuovi casi, 156 regressioni (175 esecuzioni mirate) con `scripts\validate-m12f1.cmd`; minimo cumulativo atteso 1.689. Il gate E5 precedente (1.670 PASS, dichiarato nella baseline locale) resta acquisito; F1 resta pendente insieme ai successivi incrementi F. Nessuna promozione.

<!-- Provenienza: PROJECT_HANDOFF -->
M12E4 (storico di lotto) — renderer temporizzato implementato, non collaudato: selezione read-only del frame sincronizzato immutabile o della finestra Roll/Auto live ammessa; Normal/Single senza frame non mostrano una traccia libera. `ScopeTraceProjection` conserva primo/minimo/massimo/ultimo per colonna fisica e run di qualità, con bracketing ai bordi e adiacenza esatta degli indici long. Clipping orizzontale e verticale reale, chevron fuori scala, gap e qualità, punti isolati; Uncertain ambra, Bad/Unavailable globali mascherano la traccia. Marker verticale solo su frame, riferimento orizzontale fuori scala esplicito, stati HISTORY/GAP/QUALITY, metadata distinguono raw e frame. Legacy resta default per indice, dichiarato SAMPLE INDEX / NO TIMEBASE; clipping corretto anche in legacy. Nessuna modifica al modello E2/E3, API pubblica, tema o demo; niente timer o dipendenze. 32 nuovi casi + 115 regressioni = 147 esecuzioni con `scripts\validate-m12e4.cmd`, non eseguiti. Debito C4–C8/D1–D3/E2–E4: 299 nuovi casi, 882 esecuzioni mirate incluse ripetizioni, minimo cumulativo atteso 1.663. Grafica e collaudo aperti; E5 successivamente predisposto. Nessuna promozione.

<!-- Provenienza: PROJECT_HANDOFF -->
M12E3 (storico di lotto) — trigger reale implementato, non collaudato: `ScopeTriggerEngine` elabora ogni campione raw validato, crossing Rising/Falling tra Good consecutivi con interpolazione robusta; frame immutabile con indici long, pre/posttrigger, gap e qualità; `TriggerMode` Roll (default)/Auto/Normal/Single, `TriggerEdge`, `PretriggerFraction`, `CaptureState`, `CapturedFrame`, `Arm()`/`Disarm()`. Auto passa a finestra Roll libera dopo W di acquisizione, Normal riarmato automaticamente, Single congelato con raw indipendente. Reset configurazione annulla frame e disarma Single, qualità globale degradata annulla candidato e conserva eventuale storico; niente timer o dipendenze. Timed resta RENDER PENDING fino a E4; renderer legacy e demo invariati. 55 nuovi casi + 60 regressioni = 115 esecuzioni con `scripts\validate-m12e3.cmd`, non eseguiti. Debito C4–C8/D1–D3/E2–E3: 267 nuovi casi, 735 esecuzioni mirate incluse ripetizioni, minimo cumulativo atteso 1.631. Grafica C3–C8/D1–D3 aperta. E4 successivamente implementato; stato corrente nel riepilogo sopra. Nessuna promozione.

<!-- Provenienza: PROJECT_HANDOFF -->
M12E2 (storico di lotto) — modello temporale e ring implementati, non collaudati: LegacySampleIndex default, Timed opt-in con `ConfigureTimedAcquisition`, `ScopeSample` immutabile e indici long crescenti, qualità per campione, batch validato integralmente, reset espliciti, viste raw/TimedSamples in sola lettura. Finestra Roll e budget di capacità in coordinate relative; nessun trigger o renderer temporizzato ancora (E3/E4), il percorso Timed mostra RENDER PENDING, demo legacy invariata. 32 nuovi casi + 28 regressioni = 60 esecuzioni con `scripts\validate-m12e2.cmd`. Debito C4–C8/D1–D3/E2: 212 nuovi casi, 620 esecuzioni mirate incluse ripetizioni, minimo cumulativo atteso 1.576; grafica C3–C8/D1–D3 aperta. E3 successivamente implementato; stato corrente nel riepilogo sopra. Nessuna promozione.

<!-- Provenienza: PROJECT_HANDOFF -->
M12D3 (M9 e parte TrendChart di B13) implementato, non collaudato: legenda misurata prima del plot, più righe entro i bounds, almeno 20 DIP di plot, ellissi per nomi lunghi e +N per canali non rappresentabili. Clip di frame, plot, etichette e voci legenda; segmenti tagliati all’intersezione reale con la scala, nessun falso plateau, chevron sui vertici fuori scala mantenuti dalla decimazione e sui marker qualità fuori scala. Cursore cerca il campione originale più vicino nella finestra inclusiva, primo acquisito in caso di parità, NO DATA per canali senza campioni visibili; non interpola valori. `TimeLabelMode` (AcquisitionSeconds default, Relative, Clock) e `AcquisitionTimeOrigin` (DateTimeOffset? default null): orario solo da origine host, fallback in secondi se origine assente o fuori range; stesso formato griglia/cursore, offset fisso dell’origine, non conversione fuso/DST. 26 nuovi casi + 91 regressioni = 117 esecuzioni con `scripts\validate-m12d3.cmd`. C4–C8/D1–D3: 180 nuovi casi differiti, 560 esecuzioni mirate incluse ripetizioni, minimo cumulativo atteso 1.544 (non eseguito). Grafica C3–C8/D1–D3 aperta. D1–D3 implementati; nessuna promozione. M12E1 documentato, E2–E3 implementati; prossimo E4. B13 incrementi RotaryKnob resta M12G2.

<!-- Provenienza: PROJECT_HANDOFF -->
M12D2 (M8) implementato, non collaudato: TrendChart riusa `StripChartAxes.WindowRange` e `StripChartRangeHold`; solo campioni finiti Good/Uncertain di serie visibili nella finestra inclusiva [LatestTimeSeconds − TimeWindowSeconds, LatestTimeSeconds]. Margine 8% per lato, segnale costante ±max(1, 5% del valore assoluto). `AutoScaleHoldSeconds` (double finito ≥0, default 0) espande subito all’unione, contrae dopo l’intervallo di acquisizione trascorso dalla prima osservazione di restringimento; nessun timer, nessuna scansione completa ad ogni acquisizione. Finestra senza misure utilizzabili: scala manuale normalizzata immediata, hold azzerato. Reset anche per configurazione, serie/visibilità e ClearSamples. Proprietà host e campioni invariati. Base pubblica e comportamento StripChartRecorder invariati; overload interno segnala presenza di misure. 28 nuovi casi + 63 regressioni (M9 assi 25, M6 17, D1 21) = 91 esecuzioni con `scripts\validate-m12d2.cmd`. Conteggi del lotto D2 conservati; stato cumulativo nel riepilogo D3.

<!-- Provenienza: PROJECT_HANDOFF -->
M12D1 (M7) implementato, non collaudato: TrendChart usa il decimatore condiviso primo/minimo/massimo/ultimo per colonna fisica e run di qualità. Le acquisizioni fuori ordine legacy restano ammesse, ma il rendering interrompe il collegamento se il tempo retrocede. `MaximumGapSeconds` nullable (default null, positivo finito quando impostato) interrompe gli intervalli strettamente maggiori della soglia; nessuna cadenza presunta. Bad/Unavailable e qualità non riconosciuta interrompono le linee; marker isolati rossi/grigi per valori finiti, Uncertain in ambra. Buffer, API di acquisizione e ordine invariati; D2–D3 successivamente implementati. 21 nuovi casi + 70 regressioni storiche = 91 esecuzioni con `scripts\validate-m12d1.cmd`; Conteggi del lotto D1 conservati; stato cumulativo nel riepilogo D3.

<!-- Provenienza: PROJECT_HANDOFF -->
M12C9 (storico, sostituito dal gate M12E5 sulla baseline corrente) predisposto: [registro M12C](M12C_VALIDATION.md) e `scripts\validate-m12c9.cmd` (gate differito). C1–C8 implementati; 152 casi mirati M12C, 47 PASS riferiti C1–C3, 105 nuovi casi C4–C8 non ancora eseguiti; grafica C3–C8 aperta. Gate: almeno 1.469 casi cumulativi, zero falliti/ignorati, 430 mirati M12A–C inclusi, 46 PNG reali salvati solo in artifacts, senza sostituire i PNG del catalogo. Il debito di collaudo M12C resta aperto. Nessuna nuova funzionalità in C9.

<!-- Provenienza: PROJECT_HANDOFF -->
14/12/2026 — [M12B9](M12B_VALIDATION.md) ha superato la validazione automatica con 166/166 casi mirati inclusi nei 1.316 test riusciti, zero falliti e zero ignorati. Verificati pacchetto, simboli e consumer. M12C1 e M12C2 hanno superato rispettivamente 8 e 20 prove mirate. Il 14/12/2026 l’utente ha confermato il controllo grafico di M12B e M12C1–C2. M12C3 ha superato 19 prove mirate di adattamento del Marquee. Verifica visiva M12C3 aperta.

<!-- Provenienza: PROJECT_HANDOFF -->
M12B8 (B12): SP/OUT di PidFaceplate accettano punto o virgola come unico separatore decimale, indipendentemente dalla cultura. Nessun raggruppamento: 1,234 e 1.234 valgono entrambi 1.234 (non 1234); per il valore 1234 digitare 1234. Separatori misti/ripetuti, spazi interni, caratteri estranei e risultati non finiti rifiutati. Segno, spazi esterni e notazione scientifica legacy conservati. Placeholder, tooltip, nome accessibile e AttemptText aggiornati. Richieste numeriche programmatiche, limiti, autorizzazioni, GUID, timeout, feedback e formattazione delle letture invariati. Superati tutti i 48 casi, inclusi i sei test del template Headless.

<!-- Provenienza: PROJECT_HANDOFF -->
L’utente approva tutte le otto decisioni sull’audit. [Registro M12](M12_AUDIT_DECISIONS.md), [ROADMAP](ROADMAP.md) e [registro M12A7](M12A_VALIDATION.md) prevalgono sulle istruzioni storiche. M12A7 accettato. M12B9 automatico superato. Controllo grafico M12B confermato globalmente. H1 originali non bloccante; H2/H3/H4 aperti. Conservare legacy e default slider, unificare internamente allarmi, realizzare oscilloscope effettivo, centralizzare palette/testi con parità iniziale. Nessun nuovo strumento durante M12 o promozione automatica. CommandConfirmButton, KeySwitch, StackLight, EquipmentIndicator e CrtTerminal approvati per la tranche post-M12H.

<!-- Provenienza: README -->
14/12/2026 — M12B1–M12B8. Gli otto script hanno superato 166 test su 166. La suite completa ha superato 1.316 test, senza casi ignorati. In B4 i pennelli di stato di `IlluminatedPushButton` sono ora immutabili per consentire il rendering su un thread diverso da quello di inizializzazione. In B8 il caricamento di `IndustrialControlsTheme` nelle finestre Headless ha risolto i sei errori del [primo collaudo](evidence/M12B8/tests.log). Il [gate M12B9](M12B_VALIDATION.md) ha verificato anche pacchetto, simboli e consumer. Il 14/12/2026 l’utente ha confermato il controllo grafico di M12B e M12C1–C2.

<!-- Provenienza: README -->
La linea di sviluppo deriva dalla baseline A5C prima della cattura; il presente ZIP deriva da M12C3 ricevuto il 14/12/2026, con diagnostica M12A0 e correzioni IndustrialLamp M12A1, bande RadialGauge M12A2 leggibilità BacklitAlarmIndicator M12A3 e disponibilità indicatori M12A4, geometria DeviationGauge M12A5 e disponibilità GaugeBase M12A6. La cattura locale del 14/12/2026 ha aggiunto `IndustrialKnob.png` ai 44 PNG esistenti. Conservare la cartella validata locale e le evidenze. Il gate locale M12A7 è già accettato; per un futuro gate completo eseguire la cattura reale come descritto nei documenti canonici.

<!-- Provenienza: README -->
IndustrialKnob è completo: tre finiture, scala configurabile, display separato
20 DIP, trascinamento relativo, SET facoltativo, richieste senza scrittura del
feedback, PV indipendente, qualità, limiti e interlock. RotaryKnob: gestione rotella corretta in M12B1, altre interazioni invariate.
La demo ha nove famiglie e 31 pagine. Il catalogo comprende 47 PNG.
M9 e M10 sono inclusi nel gate cumulativo M11 e
le vecchie RC archiviate non sono promosse retroattivamente.

<!-- Provenienza: README -->
M12B8 (B12): SP/OUT di PidFaceplate accettano punto o virgola come unico separatore decimale, indipendentemente dalla cultura. Nessun raggruppamento: 1,234 e 1.234 valgono entrambi 1.234 (non 1234); per il valore 1234 digitare 1234. Separatori misti/ripetuti, spazi interni, caratteri estranei e risultati non finiti rifiutati. Segno, spazi esterni e notazione scientifica legacy conservati. Placeholder, tooltip, nome accessibile e AttemptText aggiornati. Richieste numeriche programmatiche, limiti, autorizzazioni, GUID, timeout, feedback e formattazione delle letture invariati. Sono passati tutti i 48 casi B8 (15 validi, 25 invalidi, 2 culture e 6 template Headless).

<!-- Provenienza: README -->
Il 13/12/2026 sono state approvate le otto decisioni sull’audit Claude. Il [registro M12](M12_AUDIT_DECISIONS.md) conserva i 40 rilievi e la [roadmap](ROADMAP.md) M12A–M12H. M12A7 accettato. I log degli otto script `scripts\validate-m12b1.cmd`–`scripts\validate-m12b8.cmd` si trovano in `artifacts\m12b*-validation`. Vedi [registro di collaudo M12A7](M12A_VALIDATION.md). CommandConfirmButton, KeySwitch, StackLight, EquipmentIndicator e CrtTerminal sono approvati esclusivamente per la tranche post-M12H. Default slider, controlli legacy e Industrial90 preservati. Le evidenze locali A5C restano da acquisire.

<!-- Provenienza: M12_AUDIT_DECISIONS -->
M12F4A implementato: [inventario e palette](M12F4A_INVENTORY_PALETTE.md), otto valori Color condivisi in otto sorgenti, 32 riferimenti a parità RGB; tema, renderer esclusi, demo e screenshot invariati. 19 nuovi test, launcher `scripts\validate-m12f4a.cmd` 348 esecuzioni attese. Utente 14/12/2026: «m12f2 test ok»; F2 confermato, F1 incluso nel launcher standard F2 ma comando/log non ricevuti (copertura da confermare). F3 13 + F4A 19 = 32 nuovi casi pendenti; eventuali 19 F1 da confermare. Minimo cumulativo atteso 1.733, non eseguito. Grafica e prestazioni aperte. Prossimo F4B; nessuna promozione.

<!-- Provenienza: M12_AUDIT_DECISIONS -->
M12C8 (B11) implementato, da collaudare: `DisplayStatusText` proietta ONLINE/OFFLINE senza riscrivere StatusText; il token esatto ONLINE è automatico, altri testi host (anche vuoti) sono preservati. Metadata generati coerenti. Scanline statiche nere al 10,2%, spessore 1 DIP e passo 4 DIP, overlay non interattivo, senza timer o nuove dipendenze. 15 nuovi casi + 17 regressioni M6 = 32 esecuzioni con `scripts\validate-m12c8.cmd`. C4–C8: 105 nuovi casi, 261 esecuzioni mirate pendenti; grafica C3–C8 aperta. M12C implementazione terminata, non validata cumulativamente. M12C9 predisposto; collaudo differito, prossimo sviluppo M12D1. Il 14/12/2026 l’utente approva CrtTerminal come quinto strumento post-M12H; specifica preliminare in `docs/CRT_TERMINAL_PLAN.md`, nessuna implementazione anticipata.
10. Approvare CrtTerminal per la tranche post-M12H (14/12/2026); [piano preliminare](CRT_TERMINAL_PLAN.md), nessuna interferenza o persistenza dei fosfori.

<!-- Provenienza: M12_AUDIT_DECISIONS -->
M12C7 (B9) implementato, da collaudare: soglie Tank indipendenti tramite `TankThresholds.CreateOptional`, proprietà nullable LowLowLimit/LowLimit/HighLimit/HighHighLimit; costruttore a quattro double, proprietà legacy, Deconstruct e with conservati. Null disabilita; NaN esplicito invalida. Ordine stretto tra soglie presenti, isteresi finita non negativa e al massimo metà del divario minimo fra soglie presenti adiacenti (senza vincolo di coppia con zero/una soglia). Marker soltanto per soglie configurate; nessuna modifica a FillBrush, scala, qualità, priorità degli stati o valore grezzo. 32 nuovi casi + 38 regressioni M9 = 70 esecuzioni con `scripts\validate-m12c7.cmd`; consumer NuGet esteso. Collaudi differiti C4–C7: 90 nuovi casi, 229 esecuzioni dei launcher; grafica C3–C7 aperta. All’epoca prossimo M12C8 (Screen).

<!-- Provenienza: M12_AUDIT_DECISIONS -->
14/12/2026 — M12B8 R1: il log originale M12B8 (`docs/evidence/M12B8/tests.log` dalla radice) riporta 48 totali, 42 riusciti, 6 falliti, 0 ignorati. I 42 casi parser/cultura sono PASS; tutti i 6 casi template falliscono prima dell’immissione, in Parts alla riga 99, per collezione visuale vuota. La preparazione dei due test ometteva IndustrialControlsTheme: R1 lo aggiunge alle due finestre Headless prima di creare PidFaceplate. Nessuna modifica produttiva, nessuna asserzione rimossa; R1 successivamente validato: secondo la documentazione della baseline M12C3, 48/48 B8 e 166/166 B1–B8, gate B9 1.316/1.316, grafica M12B approvata globalmente. I log finali non sono inclusi nella baseline ricevuta.

<!-- Provenienza: M12_AUDIT_DECISIONS -->
13/12/2026 — Baseline sorgente M11A5C, 1.2.0-dev.1. Audit esterno: [originale integrale](M12_AUDIT_CLAUDE_ORIGINAL.md). SHA-256 originale: `2b51c767ff34139ba2480fc6fb01d817adbba6574edc4722552aa2d19f96bcde`.

<!-- Provenienza: M12_AUDIT_DECISIONS -->
M12C6 (M17) implementato: NOTICE blu #1D5A8A con intestazione corsiva; altri quattro colori e testi preservati. Sei pittogrammi vettoriali nel tema Industrial90, IconGlyph legacy invariato per template personalizzati. Triangoli di avvertimento, fulmine e superficie calda, trifoglio radiazioni, informazione e obbligo generico in cerchio blu. Riferimenti ANSI Z535.4-2023 e ISO 7010 W012/W017 verificati nel significato, non certificazione delle geometrie o della segnaletica. 13 nuovi casi e 26 regressioni M7 (39 esecuzioni) con `scripts\validate-m12c6.cmd`. Unica aspettativa M7 modificata: colore NOTICE. Contrasto teorico intestazioni 4,53–13,49:1, non misura raster. Tavola [SAFETY_PLACARD_M12C6.svg](SAFETY_PLACARD_M12C6.svg) illustrativa; screenshot storico non aggiornato. Collaudi differiti C4 (68), C5 (52), C6 (39), 159 esecuzioni, 58 nuovi casi; grafica C3–C6 aperta. Prossimo M12C7 (Tank e soglie).

<!-- Provenienza: M12_AUDIT_DECISIONS -->
**Stato storico al lotto M12C6 (superato da M12C9).** M12A chiuso; M12B9 superato (1.316 test, 166 mirati) e approvato graficamente; M12C1–C2 test 8/8 e 20/20 e grafica approvati; M12C3 test 19/19, grafica aperta. Esiti B9–C3 riportati dai documenti ricevuti, non rieseguiti. M12C5 (M14) implementato in attesa di approvazione: cinque minuscole tecniche m, k, n, s, h e quattro simboli ², ³, ‰, €; µ/μ già presenti. Le 89 maschere originali sono identiche; le altre minuscole mantengono gli alias maiuscoli. Tavola comparativa deterministica in docs/LED_MATRIX_FONT_M12C5.svg (non cattura runtime). 16 nuovi casi; launcher `scripts\validate-m12c5.cmd` esegue anche 17 casi M9 e 19 C3 (52 totali). L’utente non può collaudare ora: C4 (68 casi) e C5 (52 casi) da eseguire successivamente; grafica C3–C5 aperta. M12C5 resta da validare.

<!-- Provenienza: M12_AUDIT_DECISIONS -->
M12B4 (M5/B3): IlluminatedPushButton mostra il latch meccanico Toggle con `:latched`, indipendente da IsLampOn; pressione transitoria senza reflow (cornice interna, traslazione 1/2 DIP), soppressa se CanInvoke=false. Title facoltativo per nome accessibile, fallback Content testuale o nome controllo; override host preservati. Comandi e proprietà esistenti invariati. Demo con due combinazioni opposte. Dieci nuovi casi, non eseguiti. B1 (13), B2 (27), B3 (5), B4 (10): 55 casi pendenti; eseguire i quattro launcher `scripts\validate-m12b1.cmd`–`scripts\validate-m12b4.cmd`. M12A7 R1 resta accettato.

<!-- Provenienza: M12_AUDIT_DECISIONS -->
M12A0 concluso: 13/13 test automatici (10 M2, 3 A9) e W01–W04 4/4 PASS riferiti dall’utente il 13/12/2026; log originali non ricevuti. A9 e M2 non riprodotti nei casi verificati; nessuna correzione anticipata. Conservare le regressioni e riesaminare i contratti nella revisione allarmi M12B3/F2. M12A1–A6: gate cumulativo e approvazione visiva confermati dall’utente il 14/12/2026. Gli altri rilievi restano aperti salvo esito esplicito nelle righe seguenti. La verifica statica non sostituisce il runtime; nessuna dichiarazione di conformità o safety certificata.

<!-- Provenienza: M12_AUDIT_DECISIONS -->
M12A7: [registro di collaudo](M12A_VALIDATION.md). M12A7 accettato; M12B9 successivamente superato, nessun lotto B pendente.

<!-- Provenienza: RELEASE_CHECKLIST -->
M12B9 passed the full suite (1,316 passed, zero failed or skipped), including 166 targeted tests. Package, symbols and consumer checks passed. Record manual results in [M12B validation](M12B_VALIDATION.md).

<!-- Provenienza: RELEASE_CHECKLIST -->
M12A–M12H approved; M12A0–A7 R1 accepted by user. A9/M2 not reproduced in tested scenarios. M12B1–B8 automated validation passed. Historical PNGs are not A1–A6 evidence. Post-M12H only: CommandConfirmButton, KeySwitch, StackLight, EquipmentIndicator and CrtTerminal approved for later development, not part of M12 release criteria. Close or explicitly disposition all 40 audit findings with evidence, run cumulative tests after changes, validate affected visual states and DPI, measure performance, audit public API and documentation. H1 original A5C evidence when available; H2 manual and H3 comparative benchmarks; H4 stable release requires explicit approval after M12. No prior PASS implies M12 PASS. See [ROADMAP](ROADMAP.md) and [M12 audit decisions](M12_AUDIT_DECISIONS.md).


## Provenienza dei collaudi M12F (registro consolidato precedente a M15B1)

Le annotazioni seguenti documentano lo stato alle rispettive consegne, non il debito corrente. Il registro VALIDATION_STATUS.md prevale per gli esiti successivi.

- M12E5: `scripts\validate-m12e5.cmd`, exit 0 riportato nella baseline locale `IndustrialControls-main(1).zip`. Vedi [registro E5](M12E_VALIDATION.md). Conservate le correzioni alle penne immutabili, ai dati xUnit nullable e la cattura Scope Lab. Non sono presenti i log/CSV originali del run.
- R1 F4B: il rebuild pulito ha eliminato i sei errori CS0117/CS1061, ma xUnit2031 ha bloccato i test. R2 corregge solo Assert.Single; l'utente ha riferito «test passati» il 14/12/2026. Non sono stati ricevuti log, totale eseguito, numero di ignorati o approvazione visiva.
- La copertura F1–F4B si ricava dal comando R2 `scripts\validate-m12f4b.cmd`: 34 classi, **minimo 556 esecuzioni** (90 nuovi casi unici rispetto a E5, 466 regressioni). La conferma è riferita, non un conteggio misurato qui. Nessun ulteriore debito mirato F1–F4B noto; resta il nuovo gate cumulativo.
- **1.873 era il minimo cumulativo atteso per R2**, 1.760 prima di F4C + 23 casi iniziali + 8 R3 + 9 F4D + 10 F4E R1 + 10 R2 + 15 F4F1 + 16 F4F2 + 22 F4F3. Il minimo precedente era 1.670 + 19 + 12 + 13 + 19 + 27 = 1.760; non è un nuovo PASS cumulativo. Il gate E5 da solo non certifica le modifiche successive. La revisione utente aggiunge 12 casi (minimo atteso 1.885); il registro ricevuto riporta 1.885/1.885 Release. Resta distinto il gate di packaging alla prossima milestone.
- F4C: baseline SHA-256 471/471, CRC e radice verificati. `scripts\validate-m12f4c.cmd`: 19 classi, minimo 377 esecuzioni; `scripts\capture-m12f4c.cmd` genera 48 PNG effettivi quando eseguito. Dopo il primo feedback grafico il layout dei tre gauge è stato corretto per portare l’unità dentro il display, aumentare il margine superiore del DeviationGauge e separare meglio il readout del LinearGauge verticale. R3: unità presente nel frame anche senza suffisso, test effettivo del frame e geometria (8 casi), due PNG originali selezionati conservati; catture non ricevute. R4 mantiene il codice produttivo R3 e aggiunge soltanto report geometrico e integrità del run nella demo; minimi dei test invariati. SDK .NET assente in ambiente di preparazione, nessun PASS eseguito qui né PNG R3 ricevuto. Due test preesistenti adeguati alla presentazione (A6/C2), non rimossi. Il dossier F4C è aggiunto al contratto package; gate package non eseguito. Vedi [contratto F4C](M12F4C_GAUGE_COMPARISON.md).
- F4D: l’utente autorizza il 14/12/2026 a proseguire senza collaudi immediati. Il successivo PASS mirato riferito su F4E R1 recupera il collaudo incluso nel suo launcher; nessun PASS cumulativo nuovo. RadialGauge esterno implementato, quadrante interno e RadialGaugeDial protetti. `validate-m12f4d.cmd` include F4C e regressioni radiali; le catture non sono state ricevute. Vedi [F4D](M12F4D_RADIAL_READOUT.md).
- F4E: tema esclusivo del pulsante, riuso IndustrialLamp, solo calotta mobile, legenda e ghiera fisse. R1: test passati e manuale OK riferiti il 14/12, con riserva sul pulsante. `validate-m12f4e.cmd` include F4C–D; nessun log/totale o nuove catture ricevuti. R2: solo tema del pulsante e convertitore ottico interno, regressioni e demo comparativa; test passati riferiti, ma l’utente richiede tre piccoli aggiustamenti estetici. R3: nessuna modifica ai minimi o ai lanciatori; luce centrata nella ghiera, ombra della luce rimossa, rientro simmetrico con scala 0,656. Grafica accettata per ora dall’utente; nessuna nuova conferma automatica esplicita per R3. Vedi [F4E](M12F4E_PUSHBUTTON_LENS.md).
- F4F1: nuovi template TankDisplay/ValveIndicator, 15 casi aggiunti, 108 regressioni specifiche incluse nel launcher cumulativo da 599 minimi. Corretto anche il report demo F4E R3 obsoleto; nessuna modifica al pulsante. SDK assente, nessun nuovo PASS. Vedi [F4F1](M12F4F1_VESSEL_READOUT.md).
- F4F2: letture RotaryKnob e IndustrialSlider, 16 nuovi casi, 125 regressioni preesistenti aggiunte al launcher F4F1; nessuna modifica a comando, feedback o preview. Test e catture F4F1–F2 differiti; vedi [F4F2](M12F4F2_OPERATOR_READOUT.md).
- F4F3: stati a matrice e fallback testuale integrale per testi non rappresentabili; dettaglio permissivi su tre righe. 22 nuovi casi e 55 regressioni aggiunte al launcher F4F2. F4F1–F3 collaudi differiti, incluse geometrie del pannello nel PidFaceplate; vedi [F4F3](M12F4F3_STATUS_READOUT.md).
- Handoff: sorgenti C#, AXAML, demo, benchmark e immagini invariati. Sono cambiati documenti e contratti di packaging/asset di test; non affermare che le modifiche al gate siano già state compilate o eseguite. Nessuna promozione o pubblicazione.

- Acquisizione R5: sorgente `IndustrialControls-main(2).zip`, SHA-256 `0a69dde98d377a77801c0d8245f8b17db8532360ba3864d8c8e5835fb056a194`, 511 file, 510/510 hash, CRC integro, radice unica, nessun output rigenerabile. Rispetto a R2: 39 file modificati (manifest incluso), 3 aggiunti, nessun rimosso. Rispetto a R4: 50 modificati (manifest incluso), 1 aggiunto, nessun rimosso. R3/R4 assistente respinte e sostituite dalla revisione utente; non applicare il piano di ripristino R5A–G. Il consolidamento R5 non altera codice, test, launcher o immagini ricevuti.

- F4F4: inventario residui e protezione dei cinque strumenti, nessuna nuova resa grafica. Vedi [F4F4](M12F4F4_READOUT_REVIEW.md).

- F4F5: due template circoscritti, nessuna modifica C# produttiva o demo. PASS riferito dall’utente il 15/12, senza log, comando o totale. Vedi [F4F5](M12F4F5_SWITCH_ALARM_READOUT.md).
- F4F6: solo testata IndustrialScreen e convertitore interno; quattro nuovi casi e 15 regressioni C8 nel launcher (50 classi, 990 minimi). Minimo cumulativo atteso 1.900; ultimo totale Release riportato resta 1.885 R5. Nessun nuovo run o cattura qui. Vedi [F4F6](M12F4F6_SCREEN_READOUT.md).

- F4F6: PASS riferito dall’utente il 15/12, senza comando, log o totale. F4G1: 22 diciture neutre + descrizione assistiva, 11 casi, nessun nuovo run .NET; localizzazione residua F4G2 e consolidamento F4G3 aperti. Vedi [F4G1](M12F4G1_READOUT_RESOURCES.md).

## Registro precedente al consolidamento CRT11 FIX1 — 15/12/2026

Le informazioni che seguono descrivono lo stato precedente alla conferma utente. Non sono gate correnti. Per la ripresa vale VALIDATION_STATUS.md.


**CRT11 — candidato (15/12/2026).** CRT11 candidato su CRT09 validata: pagina live Diagnostics / CRT terminal, consumer NuGet e gate unificato M13–M17 predisposti. Tre nuovi casi: 169 CRT attesi in 9 classi; 78 classi mirate / minimo 1.726, minimo cumulativo atteso 2.630. Eseguire `scripts/validate-crt11.cmd`. Nessun nuovo PASS; catture, misure, UIA, accettazione e import immagini aperti.

**15/12/2026 — CRT09, baseline di sviluppo validata dall’utente.** Pacchetto `IndustrialControls-main.zip` fornito dall’utente e da lui esplicitamente indicato come punto validato. Sorgenti, test e script acquisiti integralmente, senza modifiche. CRC e 662/662 hash del manifest originale verificati. La validazione è riferita globalmente alla baseline, non certifica un totale xUnit, uno specifico gate precedente o una release. Nessun log/CSV/PNG di esecuzione allegato; misure locali riportate nel documento PERFORMANCE.md.

CRT09 integra anticipatamente cursore, Blink, typewriter, input opzionale via richieste host, scrollback ancorato e 40 bordi Unicode; riusa raster, buffer BGRA e WriteableBitmap. Fast è il default effettivo (scanline 40%, curvatura e maschera 0); Vignette è opzionale (attenuazione angoli 18%). Clean/Classic/Retro restano disponibili, non sono il default. CRT07 è parzialmente realizzato (vignettatura); bloom/aberrazione/RGB e CRT08 (disturbi) restano da decidere, non prerequisiti per completare CRT10. Nessun nuovo effetto senza approvazione. CRT09 era interno; CRT10 pubblica l’API e CRT11 aggiunge la pagina live.

Set storico CRT09: 7 classi / 158 casi staticamente contati (63+27+15+9+22+13+9), soglia del launcher `scripts\validate-crt09.cmd`; 2 PNG attesi. Stima cumulativa 2.619 = minimo storico M16C2 2.461 + 158; non è un totale eseguito né una soglia già aggiornata in tutti i launcher. I vecchi minimi CRT06A rimangono storici. Benchmark mirato: 62 casi (27+22+13), 24 righe CSV, 3 setup e 3 PNG attesi. Monitor live `scripts\monitor-crt.cmd` separato.

**15/12/2026 — M16C2 candidata su M16C1 R2 / FIX1, versione 1.2.0-dev.1; baseline M15C2 R2 ancora aperta.** L’utente conferma test PASS e validazione visiva OK per M15C1 R2, dopo R1 6/7. Nessun comando, totale, log o PNG allegato al PASS; B2 senza esito separato. Gate unificato C2 predisposto, non eseguito qui (SDK .NET/PowerShell assenti). Segnalato crash di avvio in M15C2 (NullReferenceException, MainWindow riga 30); R2 corregge la composizione AXAML e aggiunge regressione sulla finestra reale. Nuovo run riferito: classe C1 7/8 (exit 2, zero ignorati), costruttore superato ma ricerca del pannello visuale fallita a riga 54. M16A2 R2 corregge la navigazione a due stadi e la cattura; la ricompilazione R2 riferita fallisce con CS0436 (exit 1, nessun test eseguito): i tre sorgenti demo sono inclusi nei test oltre al ProjectReference e diventano duplicati con InternalsVisibleTo. R3 rimuove i tre Compile Include, mantiene il riferimento all’assembly reale e verifica l’identità dei tipi nel test MainWindow. R3: compilazione riuscita, classe C1 7/8; selezione LAMPS & LED corretta ma contenuto non agganciato, bounds 0×0. R4: sessione headless isolata con la vera App (App.axaml caricato prima di MainWindow), senza temi locali tardivi; verifica SelectedContent/template e diagnostica dei presenter. R4 non modifica la navigazione o il renderer. FIX1 fornita dall’utente: risorse grafiche statiche di StackLightDial convertite in ImmutableSolidColorBrush e ImmutablePen, indipendenti dal dispatcher; colori, spessori, geometria e metodo Render invariati. Nessun nuovo esito numerico o visivo esplicito ricevuto; regressione C1, avvio desktop e gate completi da confermare. M16C1 R1: build utente fallita con due CS0234 in M16B1EquipmentFaceTests.cs (righe 114 e 116); nessun test eseguito. R2 qualifica entrambi i tipi Immutable con global::Avalonia, senza modificare le asserzioni, la libreria o la demo. Ricompilazione e runtime aperti. M16C2 anticipata su richiesta di continuare: gate unificato M13–M16 e consumer EquipmentIndicator predisposti, non eseguiti. Nessun PASS implicito. Nessuna promozione. Il registro prevale sulle diciture storiche.

CRT01: proposta documentale anticipata su M16C2, manifest verificato, tavola vettoriale 4:3 e contratto candidato nel [piano CRT](CRT_TERMINAL_PLAN.md). CRT02: modello interno e 63 casi predisposti su richiesta di continuare, nessun esito nuovo o approvazione grafica. CRT03: atlante bitmap originale MIT e framebuffer indicizzato con cache, 26 casi predisposti; tavola derivata dai dati, non cattura Avalonia. SDK assente. CRT04: cornice, geometria e faccia statica, 15 casi predisposti. CRT05: probe SkSL isolato nella demo, 9 casi predisposti. CRT06: ottica software, 22 casi predisposti; verifica numerica Python della formula su sei livelli (tutte le celle campionate), non esecuzione .NET. Minimi attesi 1.692 mirato e 2.596 cumulativo; nessuna cattura reale né esito runtime/benchmark.

CRT06A storico: lookup e benchmark iniziali con 11 casi. Nella baseline utente CRT06A conta 13 casi e CRT03 27; il preset Fast sostituisce Classic come default. Le misure locali sono riportate in PERFORMANCE.md, non rieseguite qui.

## Stato operativo e debito residuo

| Verifica | Stato corrente |
|---|---|
| StackLight M15A1–B1 | Bozzetto e renderer statico approvati dall’utente; test B1 riferiti PASS. Geometria/palette protette in B2; non ripetere il collaudo statico come prerequisito. |
| StackLight M15B2 | API pubblica, due cadenze condivise, lifecycle e metadata implementati. 38 casi predisposti; nessun esito B2 separato ricevuto. Verifica statica di parità dei sorgenti grafici protetti; nessun nuovo PASS o cattura. |
| StackLight M15C1 | Demo live, binding, riepiloghi testuali e cattura staging implementati; 7 casi: R1 6 PASS / 1 FAIL riferiti; **R2 test PASS e visivo OK riferiti**. PNG non ricevuti; UIA nativa non documentata. |
| Copertura mirata | `scripts\validate-m15c1.cmd`: 65 classi, minimo 1.369 (8 casi C1/R2); comprende B2, A2/B1 e precedenti regressioni. Il PASS B1 resta riferito senza comando o log; non attribuire PASS indipendenti ai singoli gate. |
| Totale Release | Ultimo totale numerico riportato 1.885/1.885 R5 (zero ignorati); minimo cumulativo atteso 2.630 (CRT11; non eseguito), M16C2 storico 2.461; gate storico M15C2 2.273. Nessun nuovo totale misurato o riferito. |
| M13C2 / M14C2 | Gate cumulativo completo, pack/consumer, 63 geometrie / 20 PNG, importazione di due PNG live, run registered e 24 prove manuali ancora aperti. Il PASS B1 non equivale a queste verifiche. Recupero nel gate congiunto corrente `scripts\validate-m16c2.cmd`, con StackLight ed EquipmentIndicator inclusi. |
| M15C2 | Gate unico predisposto: minimo cumulativo 2.273, 65 classi / minimo 1.369, consumer NuGet di tutti e tre i controlli, 77 geometrie / 27 PNG attesi (24 tavole + 3 live). Run, importazione PNG, registrazione e checklist aperti. |
| Avvio MainWindow M15C2 R2 / M16A2 R4 FIX1 | Crash iniziale riferito; nel nuovo run il costruttore e Show sono superati ma il test `MainWindowStartsAndShowsRealStackLightPage` fallisce nella ricerca del pannello (7/8, exit 2). Diagnosi probabile: materializzazione dei tab annidati; nuova navigazione condivisa con la cattura, controlli di attachment e bounds, diagnostica per stadio. R2: build fallita CS0436, exit 1, nessun nuovo run. R3: compilazione riuscita, classe C1 7/8; selezione LAMPS & LED corretta ma contenuto non agganciato, bounds 0×0. R4: sessione headless isolata con la vera App (App.axaml caricato prima di MainWindow), senza temi locali tardivi; verifica SelectedContent/template e diagnostica dei presenter. R4 non modifica la navigazione o il renderer. FIX1 fornita dall’utente: risorse grafiche statiche di StackLightDial convertite in ImmutableSolidColorBrush e ImmutablePen, indipendenti dal dispatcher; colori, spessori, geometria e metodo Render invariati. Nessun nuovo esito numerico o visivo esplicito ricevuto; regressione C1, avvio desktop e gate completi da confermare. |
| M15B1 evidenze | `scripts\capture-m15b1.cmd` predisposto (14 geometrie / 6 PNG); visivo OK riferito, nessun archivio ricevuto. Recuperare file reali se disponibili, senza riaprire l’approvazione statica; acquisizione riproducibile nel gate successivo. |
| M16A1 | Proposta documentale anticipata su baseline M15C2 R2, senza catture Avalonia. Approvazione grafica esplicita e gate C2 precedente aperti. |
| M16A2 | Modello interno candidato e 84 nuovi casi; `scripts\validate-m16a2.cmd`: 66 classi / minimo 1.453, cumulativo atteso 2.357. Nessun run .NET locale, nessun nuovo PASS; A2 senza renderer/API/animazione. |
| M16B1 | Renderer interno statico candidato, autorizzato dall’utente; 85 nuovi casi, `scripts\validate-m16b1.cmd`: 67 classi / minimo 1.538; cumulativo atteso 2.442. Cattura `scripts\capture-m16b1.cmd`: 9 geometrie / 3 PNG attesi. Nessun run locale, PNG o approvazione visiva reale. Nessuna API pubblica, animazione o integrazione catalogo nel lotto B1. |
| M16B2 | API pubblica statica candidata, anticipata su «continua», senza nuovo PASS o approvazione grafica; 12 nuovi casi, `scripts\validate-m16b2.cmd`: 68 classi / minimo 1.550; cumulativo atteso 2.454. Nessun run locale, nessuna animazione o integrazione live. |
| M16C1 | Demo live candidata in Diagnostics / Equipment, 7 nuovi casi; `scripts\validate-m16c1.cmd`: 69 classi / minimo 1.557; cumulativo atteso 2.461. `scripts\capture-m16c1.cmd`: 1 PNG reale atteso, non generato o registrato. Nessun run locale, nuovo PASS o approvazione; libreria B2 e FIX1 intatte. |
| M16C2 | Gate unico predisposto: `scripts\validate-m16c2.cmd`, minimo cumulativo 2.461, 69 classi / minimo 1.557, consumer pubblico M13–M16, 86 geometrie e 31 PNG attesi (27 tavole + 4 live). Nessun nuovo caso xUnit. R2/FIX1, desktop, runtime, catture, importazione PNG, registrazione, run registered, accettazione visiva e UIA nativa ancora aperti. Evidenza attesa `artifacts/m16c2-consolidation/<run>/m16c2-evidence.zip`. |
| CRT01 | Contratto candidato e bozzetto SVG predisposti; approvazione aperta, font/licenza e backend da verificare nei lotti previsti. M16C2 ancora aperto. Nessun nuovo caso xUnit. |
| CRT02 | Buffer interno, storia circolare, snapshot e notifiche implementati; `scripts\validate-crt02.cmd`: 70 classi / minimo 1.620, cumulativo 2.524 attesi (63 nuovi casi); nessun run .NET o PASS. Nessun cambiamento grafico. M16C2 aperto. |
| CRT03 | Atlante ASCII originale MIT, frame 640×480 e cache implementati; `scripts\validate-crt03.cmd`: 71 classi / minimo 1.646, cumulativo 2.550 attesi (26 nuovi casi); compilazione, test e approvazione estetica aperti. Nessun PASS .NET. |
| CRT04 | Faccia interna statica, scala uniforme, sei PNG attesi; `scripts\validate-crt04.cmd`: 72 classi / minimo 1.661, cumulativo 2.565 atteso. Compilazione, test, DPI e approvazione aperti. |
| CRT05 | Probe SkSL nella sola demo, fallback CRT04, 9 casi predisposti; `scripts\validate-crt05.cmd`: 73 classi / minimo 1.670, cumulativo 2.574 atteso. `probe-crt05.cmd` (4 PNG attesi) e `lab-crt05.cmd` (contesto live) non eseguiti. Build, backend e confronto GPU/CPU aperti. |
| CRT06 | Ottica software statica integrata, 22 casi predisposti; `scripts\validate-crt06.cmd`: 74 classi / minimo 1.692, cumulativo 2.596 atteso. `capture-crt06.cmd` (9 PNG attesi) non eseguito. Formula verificata separatamente in Python; build/test, catture, leggibilità e performance aperti. |
| CRT06A | 13 casi attuali; benchmark 62 casi, 24 misure + 3 setup, 3 PNG. Misure p95 locali riportate in PERFORMANCE.md; CSV originali non inclusi. |
| CRT09 | Baseline accettata dall’utente globalmente. 9 casi propri, 158 CRT complessivi attesi dal launcher; nessun riepilogo di esecuzione allegato. CRT07/08 residui da decidere; CRT10 candidato implementato, CRT11 aperto. |
| CRT10 | 8 nuovi casi, API e lifecycle predisposti; collaudo aperto. |
| CRT11 | 3 casi aggiunti, 169 CRT attesi; gate M13–M17, consumer, 34 PNG e 24 misure software predisposti; nessun esito runtime, UIA/import/accettazione aperti. |
| M12 residuo | Sospeso dopo F4G2A; riprendere F4G2B–H4 dopo M17/CRT11. Nessuna promozione. |

## Registro dei lotti (provenienza storica)

Le righe precedenti a M15C1 descrivono le singole consegne; non costituiscono richieste di rieseguire ogni launcher. Per il debito corrente vale la tabella sopra.

| Area | Esito automatico | Grafica / evidenza |
|---|---|---|
| M0–M8 / 1.0.0 | Storica, 167 test riportati | Baseline distinta |
| M9–M11 / M11A5C | PASS confermato dall'utente, totale finale non comunicato | Matrici manuali/benchmark da completare; non confondere con run A5B 1.033/1.038 |
| M12A0–A7 R1 | PASS riferito, 112 mirati inclusi nel gate | A approvata; A9/M2 non riprodotti, W01–W04 4/4 riferiti |
| M12B1–B9 | 166 mirati; gate 1.316/1.316, zero falliti/ignorati, consumer/simboli | Grafica B approvata globalmente |
| M12C1–C3 | 8 + 20 + 19 mirati PASS riferiti | C1–C2 approvate; C3 aperta |
| M12C4–E5 | Gate E5 1.670/1.670, zero falliti/ignorati; 306 casi differiti recuperati | C3–C8/D/E grafica aperta; 47 catture e 33 scenari prodotti localmente; CSV non ricevuti |
| M12F1 | PASS riferito tramite launcher F4B R2 (19 nuovi casi inclusi) | Fasi, lifecycle e prestazioni da valutare |
| M12F2 | PASS riferito esplicitamente «m12f2 test ok», confermato nel gruppo R2 (12 nuovi) | Parità grafica da verificare |
| M12F3 | PASS riferito tramite launcher F4B R2 (13 nuovi) | Accessibilità e prestazioni da valutare |
| M12F4A | PASS riferito tramite launcher F4B R2 (19 nuovi) | Parità RGB statica; pixel non approvati |
| M12F4B R2 | PASS riferito dall'utente «test passati» dopo R2 (27 nuovi) | Confronto grafico e DPI aperti |
| Handoff R1 | Verifiche documentali/statiche soltanto | Nessuna modifica runtime; packaging/test asset aggiornati, da eseguire nel prossimo gate |
| M12F4C iniziale | PASS riferito dall’utente «Test passati»; nessun log/totale | 48 PNG ricevuti; difetti segnalati, non approvato |
| M12F4C R2/R3 | R3 incluso nel launcher F4E R1; PASS riferito per il pacchetto F4E | Manuale OK riferito sul pacchetto; catture R3 non ricevute |
| M12F4C R4 | Solo demo/documentazione, incluso nella baseline F4E R1 | Report e catture R4 non ricevuti |
| M12F4D | 9 casi inclusi nel launcher F4E R1; PASS riferito per il pacchetto F4E | Manuale OK riferito sul pacchetto; catture radiali non ricevute |
| M12F4E R1 | PASS riferito, launcher 26 classi / minimo 466; nessun log o totale effettivo | Manuale OK salvo distinzione luce, disponibilità e posizione del pulsante |
| M12F4E R2 | 10 casi aggiunti; 26 classi / minimo 476; test passati riferiti, nessun log/totale | Tre piccole rifiniture richieste sulla calotta |
| M12F4E R3 | Minimi invariati (26 classi / 476); nessuna nuova conferma automatica esplicita | Utente: «illuminted button per ora ok»; catture non ricevute |
| M12F4F1 | 15 nuovi casi; 30 classi / minimo 599; non eseguito qui | 24 PNG e 16 righe geometriche previsti; da validare |
| M12F4F2 | 16 nuovi casi; 35 classi / minimo 740; non eseguito qui | 18 PNG e 12 righe geometriche previsti; da validare |
| M12F4F3 R1 | Build Windows riferita: libreria, benchmark e demo riusciti; test bloccati da CS0234 in M12F4F3StatusReadoutTests.cs:66 | Nessun esito test del launcher; catture da validare |
| M12F4F3 R2 | Qualificazione globale di Ellipse nel solo test; 22 casi, 39 classi / minimo 817 invariati; rebuild da eseguire | Grafica produttiva identica a R1 |
| M12F4F3 R5 — revisione utente 7×9 | 1.885/1.885 test Release, 0 ignorati, riportati nel registro incluso nello ZIP ricevuto; log non allegato, non rieseguiti qui. 12 casi nuovi; 40 classi / minimo 829 mirati. | Utente: «Ora sono a posto» riferito ai matrix display. Catture nuove non incluse; prestazioni live da misurare. |
| M12F4F4 | 5 nuovi casi, 41 classi / minimo 834; inclusi nel PASS F4F5 riferito, se eseguito il launcher previsto. Minimo cumulativo atteso 1.890. | Nessun cambiamento produttivo o demo; parità dei file con R5 verificata staticamente. |
| M12F4F5 | Utente: «test passati». Launcher previsto 48 classi / minimo 971; nessun log o totale comunicato. Cumulativo atteso 1.896, non misurato. | Solo template IndustrialSwitch e AlarmAnnunciator; grafica da verificare. |
| M12F4F6 | Utente: «test ok»; launcher previsto 50 classi / minimo 990; nessun log o totale. Cumulativo atteso 1.900. | Solo testata IndustrialScreen; catture da eseguire. |
| M12F4G1 | 11 nuovi casi; 51 classi / minimo 1.001; cumulativo atteso 1.911. Non eseguito qui. | Risorse neutre e chiarimento assistivo ACK; template invariati. |
| M12F4G1 R1, run riferito | M12F4F5SwitchAlarmReadoutTests: 5/6, 1 fallito, 0 ignorati; riga 56 IsVisible | Nessuna nuova evidenza grafica; il launcher non è PASS. |
| M12F4G1 R2 | Corretto e rafforzato lo stesso caso; minimi invariati; utente «Tutti i test sono passati» 15/12, nessun log o totale | Sorgenti produttivi, template e demo invariati. |
| M12F4G2A | 13 nuovi casi; 52 classi / minimo 1.014; cumulativo atteso 1.924. Non eseguito qui. | Tre binding tipizzati, 23 chiavi neutre; geometria R5 invariata. |
| M13A1 | Solo progetto; zero nuovi test, gate F4G2A aperto. | [Contratto e bozzetti](M13A1_COMMAND_CONFIRM_BUTTON.md) in revisione, nessun nuovo controllo o PNG. |
| M13A2 | 38 casi nuovi; 53 classi / minimo 1.052; cumulativo atteso 1.962; non eseguito qui | Solo modello interno, nessun template o PNG nuovo. |
| M13B1 | 8 nuovi casi e 6 regressioni preesistenti; 55 classi / minimo 1.066; cumulativo atteso 1.970; non eseguito qui | Faccia grafica non operativa; nove PNG previsti, nessuna cattura reale nuova; README utente 15 immagini. |
| M13B1 R1, run riferito | Classe M13B1CommandConfirmFaceTests: 3/8 riusciti, 5 falliti, 0 ignorati (riga 36, Focusable) | Cattura reale R1 a 280 DIP / 144 DPI ricevuta, nessuna approvazione esplicita. |
| M13B1 R2 | 5 casi aggiunti (13 B1), 55 classi / minimo 1.071, cumulativo atteso 1.975; utente «Test passati», nessun log/totale | Correzione focus/hit test e capienza per stato. Cattura R2 a 280 DIP: UNAVAILABLE/DISPATCHING ancora tipografici, rifiutati. |
| M13B1 R3 | 13 casi, minimi invariati; nessun PASS R3 riferito | Spaziatura caratteri 0 solo sulla nuova faccia per 11 celle a 280 DIP. |
| M13B2 | 22 nuovi casi, 56 classi / minimo 1.093; cumulativo atteso 1.997, non eseguito qui | Wrapper pubblico, modello e lifecycle; renderer R5 e catalogo invariati; collaudo grafico R3 e desktop aperti. |
| M13C1 | 5 nuovi casi, 57 classi / minimo 1.098; cumulativo atteso 2.002, non eseguito qui | Demo live e binding host; cattura dedicata in staging, 47 PNG preesistenti invariati; R3/B2/C1 gate aperti. |
| M13C2 | Gate cumulativo predisposto, minimi invariati; consumer NuGet esteso alla nuova API; nessun run eseguito qui | 18 geometrie, 10 PNG attesi, archivio evidenze; registrazione PNG e accettazione manuale aperte. Utente autorizza prosecuzione 15/12 senza poter verificare ora. |
| M14A1 | Solo progetto; zero nuovi test; minimi invariati 2.002 cumulativi / 1.098 mirati | [Contratto candidato KeySwitch](M14A1_KEY_SWITCH.md); nessun nuovo controllo o PNG. |
| M14A2 | 59 nuovi casi, 58 classi / minimo 1.157; cumulativo atteso 2.061; non eseguito qui | Modello interno e 9 risorse neutre; nessun template, API pubblica o PNG nuovo. M13C2 resta differito. |
| M14B1 | 39 nuovi casi, 59 classi / minimo 1.196; cumulativo atteso 2.100; non eseguito qui | Faccia passiva, nove stati in matrice al minimo 340 DIP, 45 geometrie e 9 PNG previsti; verifica reale aperta. Nessuna API pubblica nuova. |
| M14B2 | 24 nuovi casi, 60 classi / minimo 1.220; cumulativo atteso 2.124; non eseguito qui | API pubblica e interazioni implementate; gate runtime, touch/UIA e approvazione grafica aperti; M13C2 differito. |
| M14C1 | 6 nuovi casi, 61 classi / minimo 1.226; cumulativo atteso 2.130; non eseguito qui | Demo live, esempio MVVM e cattura dedicata predisposti; PNG reale non ricevuto; C2 e M13C2 aperti. |
| M14C2 | Gate predisposto, nessun nuovo xUnit; 2.130 cumulativi attesi, 61 classi / minimo 1.226; consumer KeySwitch aggiunto, non eseguito | Recupero automatico M13C2 incluso; 63 geometrie / 20 PNG attesi, due PNG live in staging; gate registered e checklist di entrambi aperti. |
| M15A1 | Solo progetto; zero nuovi test; minimo cumulativo atteso 2.130, 61 classi / 1.226 minimi | [Contratto StackLight](M15A1_STACK_LIGHT.md); niente nuovi sorgenti, API o PNG; bozzetto approvato successivamente, M13/M14 differiti |
| M15A2 | 59 nuovi casi, 62 classi / minimo 1.285; cumulativo atteso 2.189. Inclusi nel launcher B1; nessun esito A2 separato. | Modello puro, nessuna API pubblica o grafica; approvazione bozzetto A1 acquisita; M13/M14 differiti |
| M15B1 | **PASS riferito dall’utente**, 15/12. 38 nuovi casi; launcher previsto 63 classi / minimo 1.323, cumulativo atteso 2.227; comando e totale non comunicati. | **Validazione visiva OK riferita**; renderer statico approvato. 14 geometrie / 6 PNG previsti, report e immagini non ricevuti; nessuna API pubblica o timer. |
| M15B2 | 38 nuovi casi, 64 classi / minimo 1.361; cumulativo atteso 2.265. Nessun run .NET locale né esito utente al rilascio. | API, fase ottica e lifecycle; parità statica del metodo Render, faccia, clock, lampada e risorse; collaudo live B2 aperto. M13/M14 C2 invariati. |

| M15C1 / R2 | 7 casi; R1 6 PASS / 1 FAIL / 0 ignorati (exit 2), `ActualDemoButtonsChangeOnlyActiveHost` (Fault atteso, FlashFast effettivo). R2: FluentTheme locale, sincronizzazione input headless, verifica Click reale e controllo separato del ciclo modi; riesecuzione PASS riferita dall’utente il 15/12. 65 classi / minimo 1.368; cumulativo atteso 2.272. B2 senza esito separato. | Demo live 3/5/1, XML doc, cattura reale in staging predisposta (`capture-m15c1.cmd`); validazione visiva OK riferita; nessun PNG ricevuto o registrato. |
| M15C2 | Gate unificato predisposto; nessun nuovo xUnit, consumer pubblico esteso. Non eseguito qui. | 77 geometrie e 27 PNG attesi, registrazione e checklist aperte. |

## Riferimenti

Procedure e gate: [RELEASE_CHECKLIST.md](RELEASE_CHECKLIST.md). Provenienza dettagliata e conteggi storici: [DEVELOPMENT_HISTORY.md](DEVELOPMENT_HISTORY.md). Matrici specifiche nei dossier indicati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). Le cinque evidenze originali in `docs/evidence/` restano intatte; la galleria ha provenienza in [DEMO_CATALOG.md](DEMO_CATALOG.md).


### Checklist pre-FIX1 (storica)

Sequence revised by user on 15/12: focused F4G2A baseline gate → M13–M17 (each with its own acceptance gate) → resume remaining M12 localization and consolidation across the full catalog → explicit H4. No automatic release. Full M12H is no longer an entry prerequisite for the five approved controls.


- [x] M12A/B accepted; E5 cumulative gate reported PASS (1,670 tests).
- [x] F1–F4B targeted checks reported PASS via R2 (34 classes, minimum 556 executions, not a measured total).
- [ ] At the next consolidation run a fresh cumulative gate for all current changes, including documentation assets. Current planning estimate 2,619 (2,461 historical M16C2 + 158 current CRT cases); not yet a configured cumulative gate; latest reported numeric Release total 1,885. Use the actual count and zero failures/skips; package/consumer is separate.
- [ ] F4E R2 targeted PASS reported, R3 visual acceptance provisional. Run `scripts\validate-m12f4f1.cmd` (includes F4C–E and vessel regressions) and `scripts\capture-m12f4f1.cmd`; retain missing comparison evidence including `scripts\capture-m12f4e.cmd` for R3.
- [x] User matrix revision accepted visually (15/12); preserve its appearance and layout.
- [x] F4F5 tests reported passed by user (no log or count supplied; expected launcher 48 classes, minimum 971).
- [ ] Inspect maintained switches and legacy annunciators, including wrapped states and constrained hosts. Backlit lenses and renderer unchanged.
- [x] F4F6 tests reported OK by user (no log or count supplied; expected launcher 50 classes, minimum 990).
- [ ] Inspect screen header at narrow/wide sizes and after resize. All plot renderers unchanged.
- [x] F4G1 R2: user reports all tests passed (51 classes / 1,001 expected minimum; no actual count or log).
- [ ] F4G2A: focused coverage is included in M15B1; user reported PASS without command/count. Confirm vessel caption parity and recover any missing evidence in the next cumulative gate. Complete G2B–E and G3A–C after M17 per ROADMAP.md.
- [ ] Complete remaining C3–C8/D/E/F visual matrices, M9–M11 outstanding manual checks and Industrial90 comparisons before final consolidation; preserve protected controls and keep deferred conversion scoped.
- [ ] Assess real measurements in M12H; compare on the same hardware/runtime/backend.
- [ ] After M17, complete remaining F4C–G, F5, M12G and M12H across all controls; API review, explicit release decision H4. No automatic promotion or NuGet publication.

- [x] Initial README and full gallery refresh for M12F4G2A (47 user-supplied PNGs, 15 current README references, provenance in DEMO_CATALOG.md). No full visual acceptance implied.
- [ ] M13–M16 C2 combined: run `scripts\validate-m16c2.cmd` (minimum 2,461, 69 classes / 1,557 minimum; four public API consumer markers, 86 geometry rows, 31 PNGs). Review m16c2-evidence.zip, register four real live PNGs, rerun on registered source and complete M13–M16 manual checklists. Historical M15C2 gate is subsumed, no separate build needed.
- [x] M15B1: user reports test PASS and visual OK. Preserve static renderer, approved SVG, and optical geometry. No log/command/count or new PNG received; recover capture report when available.
- [ ] M15B2: implemented public API and opt-in animation/lifecycle on shared clock; run the B2 cases in `scripts\validate-m15c1.cmd` (65 focused classes, minimum 1,369). Verify no idle callbacks, stop/restart, independent phases, snapshot replacement and stable metadata; live review in C1/C2.
- [x] M15C1 R2: user reports test PASS and visual OK; no numeric result or PNG supplied.
- [ ] M16A2: focused model/regression launcher (66 classes / minimum 1,453); cumulative expected minimum 2,357, not measured. R4 FIX1 startup regression / desktop startup still open.
- [ ] M16B1: `scripts\validate-m16b1.cmd` (67 classes / 1,538 minimum), `scripts\capture-m16b1.cmd` (9 geometry rows / 3 PNGs expected); review three shapes, layout and contrast. Cumulative expected 2,442, not measured. B2 prepared without recording acceptance.
- [ ] M16B2: `scripts\validate-m16b2.cmd` (68 classes / 1,550 minimum), public wrapper, binding, metadata, lifecycle and no new clock handles; cumulative minimum 2,454, not measured.
- [ ] M16C1: `scripts\validate-m16c1.cmd` (69 classes / 1,557 minimum); real MainWindow, host isolation, actual mouse input, metadata and no new clock handles. `scripts\capture-m16c1.cmd`: review actual PNG and register only after acceptance; cumulative minimum 2,461, not measured.
- [ ] M15C2 R2: desktop startup and compiled MainWindow navigation regression; unified gate above; import actual PNGs, registered-source gate and native UIA/manual acceptance remain open.
- [ ] M16C2: verify real desktop startup, B1/C1 appearance, UIA and manual checklist in [Equipment contract](M16A1_EQUIPMENT_INDICATOR.md#k--m16c2-gate-unificato-predisposto); C1 R2 compile/runtime not yet confirmed. No new PASS.
- [ ] CRT02: `scripts\validate-crt02.cmd` (70 classes / 1,620 minimum), including 63 internal buffer cases; no measured results. Approve CRT01 contract/visual proposal. M16C2 gate remains separate.
- [ ] CRT03: `scripts\validate-crt03.cmd` (71 classes / 1,646 minimum); review the original MIT bitmap alphabet and reference atlas; verify .NET framebuffer tests, then proceed with geometry/DPI in CRT04. No new measured results.
- [ ] CRT04: `scripts\validate-crt04.cmd` (72 classes / 1,661 minimum); `scripts\capture-crt04.cmd` for six real PNGs and geometry report. Review legibility, actual DPI and scroll at bottom.
- [ ] CRT05: `scripts\validate-crt05.cmd` (73 classes / 1,670 minimum), `scripts\probe-crt05.cmd` (four expected PNGs, CPU raster report) and `scripts\lab-crt05.cmd` (close live window for context report); verify identity, invalid-shader fallback and actual backend. No GPU completion measurement yet; adoption gate open.
- [ ] CRT06: `scripts\validate-crt06.cmd` (74 classes / 1,692 minimum), `scripts\capture-crt06.cmd` (9 expected PNGs); review all palettes, distortion at edges, scanlines/mask, off and DPI. No measured .NET results or timing.
- [ ] CRT06A: preserve reported local measurements (PERFORMANCE.md); collect raw evidence at consolidation if needed. Benchmark expects 62 focused cases, 24 measurements, 3 setup rows and 3 PNGs. Fast default, vignette optional. Historical `validate-crt06a.cmd` minimum unchanged.
- [ ] CRT10: `scripts\validate-crt10.cmd` (8 CRT classes, 166 expected, 2 regression PNGs); verify public API, input, binding, metadata, clock and resource lifecycle. CRT11 incorporates this suite; native UIA remains open.
- [ ] CRT11: `scripts\validate-crt11.cmd`, 2,630 minimum cumulative, 78 focused classes / 1,726 minimum, 169 CRT expected; 34 real PNGs, 24 managed benchmark measurements, consumer. Inspect five staged panels, import approved PNGs and repeat registered-source gate. Native UIA/live performance separate.
- [ ] CRT09 (historical baseline): `scripts\validate-crt09.cmd` (7 CRT classes, 158 expected, 2 PNGs); `scripts\lab-crt09.cmd`; `scripts\monitor-crt.cmd` for separate live memory/CPU diagnostics. Global user acceptance recorded; precise results not supplied. Audit CRT10 and settle optional CRT07/08 before CRT11.
- [ ] Repeat screenshot refresh after M13–M17 and at M12H; visually review staging before applying.
