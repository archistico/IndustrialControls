# M10 — Ricognizione del catalogo strumentale (selezione prioritaria approvata)

> Nota di stato HANDOFF R1 (13/12/2026): le indicazioni di gate aperto o test non eseguiti nelle sezioni storiche si riferiscono alla rispettiva consegna. L’utente ha confermato il gate automatico cumulativo M11A5C positivo; non certifica retroattivamente gli ZIP archiviati. Evidenze finali non ricevute. Collaudi manuali e benchmark restano aperti. Vedi [M11_VALIDATION_RECORD.md](M11_VALIDATION_RECORD.md).

Data: 13/12/2026. Baseline: M9J1, 189 file, manifest 188/188 verificato.
Stato: sei controlli prioritari selezionati dall’utente; specifiche da approfondire. Nessuna
modifica al runtime. M9J2–J5 restano la priorità e il gate di M9 rimane aperto.

## Metodo e perimetro

Confronto del catalogo (`CONTROL_CATALOG.md`), delle classi in `Controls/`,
del contratto del sinottico (`PROCESS_DIAGRAM.md`) e di `VISUAL_LANGUAGE.md`
con documentazione pubblica di toolkit e sistemi HMI. Non è un audit completo
dei sorgenti o delle licenze di terze parti. Le API e i nomi sotto sono proposte
originali C#/Avalonia; nessun codice o asset esterno importato.

Le classi esistenti coprono gauge radiali, lineari, digitali e di deviazione;
LED, matrici, lampade e annunciatori; manopole, selettori, interruttori e slider;
trend, oscilloscopio e strip recorder; tank e valve. IndustrialDiagram include
simboli Pump, Valve, Tank, SteamDrum, HeatExchanger, Turbine, Generator,
Condenser, ElectricalBus, Sensor, Controller, Junction, Equipment e Reactor.
InterlockIndicator espone conteggio e motivo sintetico, non una raccolta di
singole condizioni. Evitare duplicazioni di tali strumenti.

## Riferimenti consultati

| ID | Fonte | Interesse |
|---|---|---|
| S1 | https://github.com/paolosereno/QtIndustrialWidgets/blob/main/docs/widgets.md | Compass, CircularBargraph, AnalysisChart: direzione periodica, arco segmentato, analisi offline. |
| S2 | https://github.com/paolosereno/QtQuickIndustrialWidget | Suite QML dello stesso autore; riferimento complementare. |
| S3 | https://qwt.sourceforge.io/hierarchy.html | QwtCompass, QwtThermo, dial. |
| S4 | https://control-system-studio.readthedocs.io/en/latest/app/display/editor/doc/widgets.html | Separazione monitor, input, grafici, struttura. |
| S5 | https://caqtdm.github.io/documentation.html | Diagnostica Byte Monitor. |
| S6 | https://www.htmlelements.com/smart-industrial/ | Catalogo HMI, diagnostica e strumentazione analitica; riferimento funzionale, non dipendenza. |
| S7 | https://docs.inductiveautomation.com/docs/8.3/appendix/components/perspective-components/perspective-display-palette | Tabelle di allarmi e stato. |
| S8 | https://docs.inductiveautomation.com/docs/8.3/appendix/components/vision-components/charts/status-chart | Timeline di stati. |
| S9 | https://www.rockwellautomation.com/en-gb/docs/studio-5000-logix-designer/38-03/contents-ditamap/instruction-set/plantpax-instructions.html | Funzioni di processo, motore, regolazione, contatori, permissivi. |
| S10 | https://github.com/jsgorana/node-red-dashboard-2-scada-kit | Faceplate di apparecchiature e simboli. |
| S11 | https://www.ni.com/docs/en-US/bundle/labview/page/digital-waveform-graphs.html | Visualizzazione digitale temporale. |
| S12 | https://www.ni.com/docs/gd-GB/bundle/labview/page/graph-and-chart-controls-and-indicators.html | Grafici XY, intensità e segnali misti. |
| S13 | https://www.docs.inductiveautomation.com/docs/8.3/ignition-modules/vision/historian-in-vision/other-vision-trending-charts | Sparkline e range desiderato. |

## Shortlist M10 (ricerca originale, non ordine operativo)

| ID | Candidato | Tipo | Riuso | Fonte | Priorità |
|---|---|---|---|---|---|
| A | CircularBargraph | Nuovo renderer/variante | LevelMeter: zone e picchi | S1 | Alta |
| B | CompassDisplay | Nuovo indicatore angolare | RadialGauge: geometria e tacche | S1,S3 | Alta |
| C | BitFieldIndicator | Nuovo monitor discreto | IndustrialLamp, SignalQuality | S5,S6 | Alta |
| D | StackLight | Nuovo aggregato | IndustrialLamp | S6 | Alta |
| E | CounterDisplay | Nuovo modello di totalizzatore/contaore | SevenSegmentDisplay, finestre Thumbwheel | S9 | Alta |
| F | EquipmentIndicator | Famiglia passiva motore/pompa/ventilatore | IndustrialDiagram, ValveIndicator | S6,S9,S10 | Alta |
| G | PermissivePanel | Nuovo dettaglio di condizioni | InterlockIndicator | S6,S9 | Alta |
| H | PidFaceplate | Composizione | slider, gauge, trend, permissivi | S6,S9,S10 | Alta |
| I | StateTimeline | Nuovo grafico discreto | assi, tempo e buffer M9I | S8 | Alta |
| L | AnalysisChart | Nuovo grafico offline | M4 e assi, non buffer live | S1 | Alta, costo elevato |

Le lettere sono gli identificativi della ricognizione originale. Per la nuova
numerazione operativa e le priorità approvate si veda la prima tranche seguente.
Non iniziare lo sviluppo prima della chiusura M9 o di una decisione esplicita
dell’utente.

## Prima tranche approvata — 13/12/2026

L’utente ha selezionato questi sei strumenti da realizzare per primi, nel
seguente ordine di pianificazione (ordine adottato dalla lista utente):

| Fase | Controllo | Obiettivo e sottofasi proposte |
|---|---|---|
| M10A | BitFieldIndicator | A1 contratto word/validità; A2 renderer e layout; A3 demo e regressioni |
| M10B | StateTimeline | B1 intervalli e transizioni; B2 assi e finestra; B3 cursore/zoom e durata; B4 benchmark e demo |
| M10C | PermissivePanel | C1 stati e condizioni; C2 pannello e riepilogo; C3 filtri, accessibilità e demo |
| M10D | CounterDisplay | D1 precisione e formati; D2 tamburi/LED; D3 parziale/totale e richiesta reset opzionale; D4 test/demo |
| M10E | AnalysisChart | E1 dataset e budget memoria; E2 indice min/max multirisoluzione; E3 rendering e navigazione; E4 cursori e misure; E5 benchmark e regressioni |
| M10F | PidFaceplate | F1 contratto PV/SP/OUT/modi implementato (vedi M10_PID_FACEPLATE.md); F2 composizione Industrial90 implementata (gate aperto); F3 richieste, pending e feedback implementati; F4 trend/permissivi e test predisposti, gate aperto |
| M10G | Consolidamento | Audit trasversale, demo, documentazione, test, gate visuale e prestazionale |

I sei nomi e la loro precedenza rispetto al resto della shortlist sono approvati.
Le sottofasi, le API, i dettagli grafici e i criteri numerici sono proposte da
approfondire, non decisioni già approvate. CircularBargraph, CompassDisplay,
StackLight ed EquipmentIndicator restano nel backlog, non cancellati. Aggiornamento 13/12/2026: approvati esplicitamente insieme a CommandConfirmButton e KeySwitch, originariamente dopo M12H; il 15/12 sono stati anticipati a M13–M17. La roadmap corrente prevale; gli altri candidati restano non approvati.
Gli ID della shortlist originale sono storici e non sono gli ID della roadmap.

**Prerequisito:** M9J2–J5 e accettazione cumulativa M9. La selezione non avvia
implementazione M10, non chiude i rilievi M9J1 e non modifica i metadati release.
Seguire VISUAL_LANGUAGE.md e il SevenSegmentDisplay M9B accettato. Prima di ogni
controllo definire contratto, bozzetti Industrial90, riuso, limiti e test.

### Gate specifici proposti

- M10A: word 8/16/32/64 bit, bit 0 e 63, MSB/LSB, maschera validità e zero distinto da ignoto; sola lettura.
- M10B: intervalli semiaperti, eventi simultanei, gap/qualità, durata nella finestra, nessuna interpolazione analogica. Conservare transizioni significative anche a basso zoom; non riusare M4 analogico alla cieca.
- M10C: stati soddisfatto/non soddisfatto/ignoto/bypass da host, separazione permissivi/interlock, filtri che non falsino il riepilogo; nessun comando bypass.
- M10D: interi/decimal senza accumulo floating-point; TimeSpan o snapshot host per contaore; overflow e zero distinti, reset richiesto non confermato.
- M10E: dataset offline immutabile, timestamp interi, zoom/pan, cursori A/B, estremi e gap; misurare memoria, indicizzazione e latenza prima di fissare soglie di performance.
- M10F: PV/SP nelle unità di processo, OUT con scala propria; modo richiesto distinto dal feedback, richieste autorizzate e post-binding/reentrancy, qualità indipendente; nessun algoritmo PID o comando PLC implicito.

### Contratti funzionali proposti

- CircularBargraph: arco configurabile, barra/punto, minimo/massimo, zona,
  segmenti spenti, picco, lettura centrale. Nessun input; modello LevelMeter
  da estrarre/riusare senza introdurre dipendenza fra renderer. Distinto dalla
  lancetta RadialGauge. Verifiche: 0/100%, arco 180/270/360, direzione, qualità,
  spessori, contenimento testo e picco.
- CompassDisplay: heading in gradi normalizzato modulo 360, target opzionale,
  differenza angolare minima con convenzione documentata per 180°, modalità
  card fissa/rotante. Applicazioni: azimuth, antenna, gru, posizionamento,
  vento. Qualità non valida non deve rappresentare nord. Prima versione passiva;
  eventuale target interattivo con autorizzazione e commit separati.
- BitFieldIndicator: valore unsigned fino a 64 bit, maschera di validità,
  ordine MSB/LSB esplicito, label per bit, lettura binaria/esadecimale facoltativa.
  Stato ignoto separato da zero. Prima versione read-only; eventuale editor
  futuro separato e non associato a scritture PLC implicite.
- StackLight: torretta verticale/orizzontale, 1–5 moduli, colore e stato
  indipendenti, testo/icone per ridondanza. Riutilizzare lampade e loro ciclo
  di lampeggio; evitare timer per modulo se possibile. Non codificare una
  semantica universale dei colori.
- CounterDisplay: totalizzatore intero/decimal esatto e contaore alimentato da
  TimeSpan o snapshot dell'host; separare valore cumulativo e parziale; overflow
  visibile, zeri iniziali, modulo opzionale solo su richiesta. Nessun conteggio
  autonomo persistente, orologio di impianto o azzeramento implicito. Eventuale
  ResetRequested non implica reset riuscito. Test precisione e limiti.
- EquipmentIndicator: simbolo motore, pompa, ventilatore (poi compressore e
  trasportatore); stato operativo e qualità separati da velocità, feedback,
  direzione e modalità locale/remota. Non inferire RUN da rpm, non inferire
  flusso da RUN. Eventuale EquipmentFaceplate successivo usa componenti passivi
  e richieste esplicite; no simulazione automatica delle macchine.
- PermissivePanel: elenco di condizioni con ID, descrizione, stato soddisfatto,
  non soddisfatto, ignoto, bypass segnalato dall'host; separare permissivi di
  avviamento e interlock durante marcia. Non azionare bypass o calcolare la
  sicurezza dell'impianto. Pannello leggibile e filtrabile, riepilogo esistente.
- PidFaceplate: PV, SP, OUT e qualità; feedback di modo AUTO/MAN/CASCADE,
  limiti e richieste di comando; riuso di slider, readout, mini trend e pannello
  permissivi. Nessun algoritmo PID o autotuning nel widget; l'host possiede la
  regolazione, decide autorizzazioni e aggiorna feedback. Richiesta distinta
  dalla conferma impianto, rifiuto e pending. Prerequisito: consolidamento M9J2.
- StateTimeline: intervalli discreti e transizioni, timestamp, qualità e
  durata; niente interpolazione analogica, gap espliciti, righe per canale.
  Zoom e cursore temporale riutilizzabili. Test per eventi simultanei, sequenze
  non ordinate, finestra e intervalli aperti.
- AnalysisChart: dataset offline immutabile a timestamp interi, zoom/pan,
  cursori A/B, delta t/y, snapping, scala e serie. S1 descrive un indice
  min/max e un obiettivo di performance non ancora raggiunto (4 x 10M campioni,
  16,7 ms); non assumere che sia garantito. Valutare strutture multirisoluzione,
  memoria, cancellazione e latenza; misurare prima di dichiarare obiettivi.
  Separato da StripChartRecorder che usa finestra live limitata.

## Backlog secondario

| Candidato | Decisione |
|---|---|
| Thermometer | Variante di LinearGauge; bulbo e colonna non richiedono un secondo modello. |
| MultiNeedleGauge / dual scale | Estensione RadialGauge (unità e assi chiaramente espliciti). |
| MultiStateIndicator | Generalizzare IndustrialLamp o creare control solo se stati configurabili superano il contratto attuale. |
| NumericKeypad / NumericEntry | Valutare controllo di immissione in composizione con Thumbwheel, con limiti e commit. |
| MiniTrend | Variante compatta TrendChart, bande di riferimento e quality. |
| AlarmSummary / AlarmJournal | Nuovo elenco attivo/storico alimentato dall'host, senza motore di allarmi. |
| CircuitBreakerIndicator / DisconnectIndicator | Famiglia elettrica da distinguere da ValveIndicator; stato, posizione, trip e qualità. |
| PhasorDisplay / Synchroscope | Solo dopo contratto specifico di fase e frequenza; indicatore passivo, nessuna autorizzazione alla chiusura. |
| XYPlot / PolarPlot | Nuove rappresentazioni, da valutare dopo nucleo offline. |
| LogicAnalyzerDisplay | Tracce digitali e bus, distinguere da StateTimeline; niente acquisizione hardware. |
| SpectrumDisplay / BodePlot / Waterfall | Ingresso dati già elaborati; DSP/FFT opzionale in modulo separato futuro. |
| ControlChart (SPC) | Valutare separazione calcolo statistico e rappresentazione; non introdurre regole implicite. |
| IndustrialDiagram symbols | Espandere famiglia esistente, non costruire un editor parallelo. |
| Recipe/SCADA historian/PLC protocols | Fuori dal perimetro della libreria di controlli, responsabilità host. |

## Industrial90: style lock e gate

Usare `VISUAL_LANGUAGE.md` come riferimento. Cornici metalliche e plastiche
scure, contorni marcati, raggi contenuti, viti solo se coerenti con il bezel,
texture ridotte, nessun neon/gradiente ornamentale, colori funzionali con
ridondanza forma/testo. Carta avorio e griglia verde per recorder analogico;
vetro scuro e reticolo sobrio per analisi digitale, riuso risorse tema.
SevenSegmentDisplay M9B è riferimento accettato, senza modifica retroattiva.
Prima di implementare ciascuna famiglia: bozzetti, confronto con controlli
esistenti, proprietà, stati e qualità, dimensione minima, esempi d'uso, test.
Comandi: binding applicativo e richieste operatore distinti, reentrancy e
post-binding, nessuna logica safety implicita. Test headless/visuali e gate
cumulativo, DPI 100/150/200%, tastiera e accessibilità. Nessuna dipendenza
esterna senza approvazione; licenze da verificare prima di ogni riuso.

## Chiusura

Ricerca bibliografica e confronto statico, non test o certificazione dei
prodotti esterni. Nessun numero di prestazione presunto. M9J4 congelato come candidato 1.1.0-rc.1; gate M9J5 aperto. L'utente chiede di
continuare senza poter testare: M10A prossimo incremento di sviluppo separato,
non promozione. Prima del pack M10, allineare una diversa identità prerelease
(proposta 1.2.0-dev.1). La prima tranche è selezionata, i contratti dettagliati
restano da definire.

M9J4A: before M10A, LED matrix font requested and implemented; current M9
candidate is 1.1.0-rc.2, RC1 archived. Approved six M10 priorities unchanged.

## M10A implementation

Implemented on 1.2.0-dev.1, RC2 archived. Details in M10_BIT_FIELD.md. M10A1 removes per-lamp dynamic numeric captions on user request. M10B1–B4 implemented (model, renderer, navigation, dense rendering and benchmark preparation); M10C C1–C3 implemented, runtime acceptance pending; M10D CounterDisplay D1–D4 implemented; runtime acceptance pending. M10E1–E5 dataset, index, renderer, navigation, measurements and benchmark preparation implemented; M10F1–F4 complete at source level, M10G gate preparation done, runtime acceptance pending. See M10_VALIDATION.md. See M10_ANALYSIS_CHART.md. See M10_COUNTER_DISPLAY.md. See M10_PERMISSIVE_PANEL.md. See M10_STATE_TIMELINE.md.

## Current M10G consolidation

The 13 December 2026 user snapshot supersedes the earlier M10F4/M10G source
archive. All six approved controls are implemented. The current roadmap is
ROADMAP.md; M10_VALIDATION.md defines the cumulative gate, including new
Headless regression scenarios. The secondary shortlist remains backlog only.
