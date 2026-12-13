# Roadmap

14/12/2026 — M12A7 R1: la compilazione cumulativa M12A7 (run `20261214-002623-cd00b503`, wrapper `20261214-002609-7fd65276`) si è interrotta con 2 errori xUnit2031 e 0 avvisi, secondo il log comunicato dall’utente. Nessun test cumulativo eseguito. Corrette esclusivamente le due chiamate `Assert.Single` in M12A6GaugeAvailabilityTests passando il predicato direttamente; stessi filtri e stessa cardinalità. Nessuna modifica produttiva, nessuna soppressione degli analyzer. Rieseguire `scripts\validate-m12a7.cmd` da una nuova estrazione R1; conservare le evidenze del run fallito. PNG reali del run non acquisiti; nessun nuovo PASS attribuito.


**Stato corrente: M12A7 R1 — build precedente fallita, gate da rieseguire e collaudo visivo pendente; baseline applicativa M12A6, 1.2.0-dev.1.**

Il 13/12/2026 l’utente conferma per M11A5C: «Test passati e validato.» Gate automatico cumulativo M10/M11 superato secondo conferma utente; log finali, conteggio effettivo, hash del manifest locale post-cattura e PNG IndustrialKnob non trasmessi. Non attribuire al run finale numeri del run A5B. Collaudo visivo, benchmark e approvazione della release stabile restano aperti.

Le fasi M0–M9 sono storiche. Le tabelle M10/M11 sotto distinguono l'implementazione dal gate cumulativo della linea corrente, che non valida retroattivamente i singoli ZIP archiviati.

## M12 — Consolidamento approvato (13/12/2026)

M12A7 predisposto per il consolidamento; baseline applicativa invariata M12A6. M12A0: 13/13 automatici e W01–W04 4/4 PASS riferiti; A9/M2 non riprodotti nei casi verificati. A1–A3 R1: 49 casi previsti riferiti PASS dopo la correzione CS1061; A4–A6: 50 casi ancora pendenti (14+26+10). Totale mirato M12A: 112 casi previsti, 62 riferiti PASS. Log originali non acquisiti. Nessun nuovo PASS dedotto dal comando di continuare; gate cumulativo, catture e collaudo visivo A1–A6 pendenti.

Riferimenti canonici: [registro M12](M12_AUDIT_DECISIONS.md), [audit originale Claude](M12_AUDIT_CLAUDE_ORIGINAL.md), [registro di collaudo M12A7](M12A_VALIDATION.md).

| Fase | Obiettivo | Incrementi / perimetro |
|---|---|---|
| M12A | Correttezza rappresentazione | A0: prove mirate A9/M2; A1 lampada; A2 soglie radiali; A3 finestra allarme; A4 qualità/interlock; A5 deviazione; A6 disponibilità GaugeBase; A7 gate e controllo grafico |
| M12B | Affidabilità comandi | B1 rotella; B2 lifecycle spring return; B3 normalizzazione/default; B4 binding e panel allarmi; B5 latched/toggle/automazione; B6 pending PID e parsing |
| M12C | Contratti grafici | C1 proprietà senza effetto e layout; C2 dial radiale e formati; C3 marquee; C4 sette segmenti; C5 glifi tecnici; C6 placard; C7 soglie Tank; C8 screen |
| M12D | TrendChart | D1 decimazione, gap e qualità; D2 autoscale; D3 legenda, clipping e cursore |
| M12E | OscilloscopeDisplay | E1 specifica campionamento e modalità legacy; E2 modello temporale e buffer; E3 trigger; E4 renderer; E5 demo, regressioni e misure |
| M12F | Infrastruttura comune | F1 clock; F2 macchina allarmi condivisa; F3 metadata; F4 palette e testi (parità iniziale); F5 pulizia mirata |
| M12G | Coerenza e accessibilità | G1 diagramma; G2 interazione e incrementi; G3 revisione mirata Industrial90, testi, focus, accessibilità e DPI |
| M12H | Prestazioni e consolidamento | H1 misure comparabili e ottimizzazioni dimostrate; H2 audit API/documentazione e gate cumulativo; H3 collaudo grafico e preparazione H4 storico (decisione release) |

I sottolotti oltre M12A7 sono una scomposizione operativa della roadmap approvata. Eseguire `scripts\validate-m12a7.cmd`: cattura reale e gate cumulativo originale, senza ripetere separatamente i launcher A4–A6. Registrare esiti e PNG reali secondo M12A_VALIDATION.md. M12B1 resta sospeso fino alla chiusura M12A.

### Regole di avanzamento

- Per ogni lotto: caratterizzare il contratto attuale, definire test di regressione, implementare solo il perimetro, eseguire verifiche disponibili e distinguere test preparati da test realmente passati; consegnare ZIP integrale con unica radice e manifest.
- Per modifiche visive, catture effettive prima/dopo e approvazione utente; non rigenerare evidenze fittizie. Preservare tutte le varianti Industrial90, i 20 DIP di IndustrialKnob e gli alfabeti approvati.
- Non eliminare API legacy o cambiare il default dello slider; eventuali incompatibilità motivate richiedono decisione esplicita. Non indebolire i test. Non aggiungere logica PLC/safety implicita.
- Conservare H1–H4 di consolidamento originario come attività di evidenza e release, non confonderle con i sottolotti M12H: H1 acquisizione originali quando disponibili (non blocca M12); H2 collaudi manuali M9–M11 e regressioni M12; H3 misure prima delle ottimizzazioni e confronto a fine lavori; H4 decisione stabile solo dopo M12, gate ed esplicita approvazione.
- Nessun nuovo controllo durante M12. Solo i quattro strumenti della tranche post-M12H sono approvati per sviluppo successivo; gli altri candidati e le estensioni opzionali rimangono non approvati. Nessuna pubblicazione NuGet o promozione di versione.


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

## Backlog dopo il consolidamento

### Tranche post-M12H — approvata dall’utente il 13/12/2026

| Controllo | Perimetro preliminare (da specificare) | Stato |
|---|---|---|
| CommandConfirmButton | Richiesta operatore con conferma deliberata; autorizzazione e feedback dell'host | Approvato, differito |
| KeySwitch | Selettore a chiave con posizioni e autorizzazioni fornite dall'host | Approvato, differito |
| StackLight | Torretta luminosa modulare e stati forniti dall'host | Approvato, differito |
| EquipmentIndicator | Indicatore passivo per motori, pompe e ventilatori; stato/qualità host | Approvato, differito |

Prerequisito comune: completamento e accettazione del consolidamento finale M12H. Nessun avvio anticipato durante M12; la sequenza qui riportata segue la lista utente, non costituisce un ordine di implementazione vincolante. Identificativi, specifiche, API, bozzetti Industrial90 e test saranno definiti dopo M12H. H4 storico (decisione release) resta distinto: nessuna promozione automatica. CircularBargraph, CompassDisplay e tutti gli altri candidati in [M10_RESEARCH.md](M10_RESEARCH.md) o nel registro audit rimangono proposte non approvate.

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
