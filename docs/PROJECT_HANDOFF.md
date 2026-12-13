# Project handoff

14/12/2026 — M12A7 R1: la compilazione cumulativa M12A7 (run `20261214-002623-cd00b503`, wrapper `20261214-002609-7fd65276`) si è interrotta con 2 errori xUnit2031 e 0 avvisi, secondo il log comunicato dall’utente. Nessun test cumulativo eseguito. Corrette esclusivamente le due chiamate `Assert.Single` in M12A6GaugeAvailabilityTests passando il predicato direttamente; stessi filtri e stessa cardinalità. Nessuna modifica produttiva, nessuna soppressione degli analyzer. Rieseguire `scripts\validate-m12a7.cmd` da una nuova estrazione R1; conservare le evidenze del run fallito. PNG reali del run non acquisiti; nessun nuovo PASS attribuito.


## Stato operativo corrente — M12A7 R1 (consolidamento)

M12A7 predisposto per il consolidamento; baseline applicativa invariata M12A6. M12A0: 13/13 automatici e W01–W04 4/4 PASS riferiti; A9/M2 non riprodotti nei casi verificati. A1–A3 R1: 49 casi previsti riferiti PASS dopo la correzione CS1061; A4–A6: 50 casi ancora pendenti (14+26+10). Totale mirato M12A: 112 casi previsti, 62 riferiti PASS. Log originali non acquisiti. Nessun nuovo PASS dedotto dal comando di continuare; gate cumulativo, catture e collaudo visivo A1–A6 pendenti.

L’utente approva tutte le otto decisioni sull’audit. [Registro M12](M12_AUDIT_DECISIONS.md), [ROADMAP](ROADMAP.md) e [registro M12A7](M12A_VALIDATION.md) prevalgono sulle istruzioni storiche. Eseguire `scripts\validate-m12a7.cmd`: cattura reale e gate cumulativo originale, senza ripetere separatamente i launcher A4–A6. M12B1 soltanto dopo accettazione M12A. H1 originali non bloccante; H2/H3/H4 aperti. Conservare legacy e default slider, unificare internamente allarmi, realizzare oscilloscope effettivo, centralizzare palette/testi con parità iniziale. Nessun nuovo strumento durante M12 o promozione automatica. CommandConfirmButton, KeySwitch, StackLight ed EquipmentIndicator approvati per la tranche post-M12H.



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
