# Roadmap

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

Release candidate corrente:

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

## Gate finale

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
| M10A–A1 | BitFieldIndicator | Implementato; correzione grafica utente; collaudo aperto |
| M10B1 | StateTimeline: modello temporale | Implementato; test predisposti |
| M10B2 | StateTimeline: renderer, assi e marcatori | Implementato; collaudo aperto |
| M10B3 | StateTimeline: cursore/zoom e durata | Implementato; collaudo aperto |
| M10B4 | StateTimeline: benchmark e demo | Implementato; benchmark e collaudo aperti |
| M10C | PermissivePanel | C1–C3 implementati; collaudo aperto |
| M10D | CounterDisplay | D1–D4 implementati; collaudo aperto |
| M10E1–E2 | AnalysisChart: dataset e indice | Implementati; collaudo aperto |
| M10E3 | AnalysisChart: renderer e navigazione | Implementato; collaudo aperto |
| M10E4 | AnalysisChart: cursori A/B e misure | Implementato; collaudo aperto |
| M10E5 | AnalysisChart: benchmark e regressioni | Implementato; benchmark e collaudo aperti |
| M10F1 | PidFaceplate: feedback, scale e autorizzazioni | Modello implementato; collaudo aperto |
| M10F2 | PidFaceplate: composizione Industrial90 | Implementato; collaudo aperto |
| M10F3 | PidFaceplate: richieste, pending e feedback | Implementato; collaudo aperto |
| M10F4 | PidFaceplate: mini trend, permissivi, demo e regressioni | Implementato; collaudo aperto |
| M10G | Consolidamento cumulativo | Catalogo e gate predisposti; audit runtime e accettazione aperti |

CircularBargraph, CompassDisplay, StackLight ed EquipmentIndicator restano nel
backlog insieme ai candidati secondari. Vedi [M10_RESEARCH.md](M10_RESEARCH.md)
per contratti, fonti, sottofasi proposte e gate. RC1 M9J4 archiviato, RC2 M9J4A è il candidato corrente;
M9J5 rimane aperto. Per richiesta utente di continuare senza poter testare,
M10A può iniziare come sviluppo separato, non come promozione di M9.
Identità 1.2.0-dev.1 adottata in M10A; M10B1–B4 implementati; collaudo aperto; M10C C1–C3 implementati, collaudo aperto; M10D D1–D4 implementati; collaudo aperto; M10E1–E5 implementati; benchmark e collaudo aperti; M10F1–F4 modello, composizione, richieste correlate, storico e permissivi PidFaceplate implementati, non collaudati; M10G gate predisposto, esecuzione aperta. Vedi docs/M10_PID_FACEPLATE.md. Vedi [M10_ANALYSIS_CHART.md](M10_ANALYSIS_CHART.md). Vedi [M10_COUNTER_DISPLAY.md](M10_COUNTER_DISPLAY.md). Vedi [M10_PERMISSIVE_PANEL.md](M10_PERMISSIVE_PANEL.md). Vedi [M10_STATE_TIMELINE.md](M10_STATE_TIMELINE.md).
M9J5 si esegue esclusivamente dalla RC2 archiviata. Vedi [M9_VALIDATION.md](M9_VALIDATION.md).

Gate operativo corrente: [M10_VALIDATION.md](M10_VALIDATION.md). M10G predisposizione effettuata, chiusura solo a seguito di collaudo, correzioni ed approvazione.
