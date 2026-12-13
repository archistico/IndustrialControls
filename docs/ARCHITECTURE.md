# Architecture

## Obiettivo

`IndustrialControls.Avalonia` è una libreria UI autonoma. Non contiene logica applicativa, servizi, ViewModel specifici o dipendenze dalla demo.

## Regole

- I controlli riutilizzabili espongono proprietà Avalonia.
- Il comportamento e il rendering restano separati dall'applicazione ospitante.
- Il tema è caricato tramite `IndustrialControlsTheme`.
- La demo dipende dalla libreria; la libreria non dipende dalla demo.
- I controlli non dipendono da framework MVVM.
- Le API pubbliche devono restare coerenti fra le famiglie di controlli.
- I rendering ad alta densità useranno `DrawingContext`, non migliaia di elementi visuali.

## Direttive M12 approvate (da implementare)

Vedi [registro M12](M12_AUDIT_DECISIONS.md). Condividere internamente la macchina a stati degli allarmi mantenendo i due tipi pubblici, e il clock per dispatcher con ciclo di vita controllato. Separare proprietà host, richieste e feedback, preservare binding e contratti legacy; non introdurre logica PLC o safety. L'oscilloscopio richiede modello temporale esplicito, trigger effettivo e modalità legacy dichiarata. Palette/testi semantici inizialmente a parità grafica; cache vettoriali misurate. Queste direttive non descrivono funzionalità già implementate.


## Progetti

### IndustrialControls.Avalonia

Assembly distribuibile, risorse XAML, controlli e temi.

### IndustrialControls.Avalonia.Demo

Catalogo interattivo e progetto consumer reale.

### IndustrialControls.Avalonia.Tests

Contratti delle proprietà, logica e regressioni. La suite corrente aggiunge
`Avalonia.Headless` 12.0.5: `OperatorAndLifecycleTests` e
`PresentationRegressionTests` usano una sessione con dispatcher e finestre
headless. Da M11A5C l’intera assembly xUnit è non parallelizzata, evitando accessi concorrenti alla cache di metadata Avalonia anche dai test non Headless. Le fixture stabilizzano layout e rendering prima delle coordinate dei gesti; la serializzazione non riguarda la libreria produttiva. `InvalidInstrumentReadingTests`
copre i casi numerici. Il riferimento Headless appartiene ai test, non alla libreria.

## Consolidamento trasversale M10G

`InstrumentScale` è un helper interno: richiede un intervallo con ampiezza
finita e positiva; rifiuta letture non finite e limita il valore prima della
sottrazione per evitare coordinate non finite. Il valore di feedback resta
quello fornito dall'host; lo stato ne esprime la validità.

`OperatorCommand` centralizza il controllo `IsEffectivelyEnabled`, interlock e
`ICommand.CanExecute(CommandParameter)` per i pulsanti interessati. I metodi
operatore non equivalgono a un aggiornamento di proprietà da parte dell'host.
La disponibilità è osservata anche rispetto al comando e al parametro.

Il ritorno elastico viene rilasciato al termine del gesto originario o in caso
di interruzione (focus, capture, disabilitazione, rimozione). Le animazioni di
marquee, lampada e annunciatori seguono il ciclo di vita visuale. Le notifiche
del cursore sono reattive; le proprietà Automation fornite localmente o tramite
binding prevalgono sui valori generati. I contratti di dettaglio sono in
PUBLIC_API.md; i test e la matrice di accettazione in M10_VALIDATION.md.

Il catalogo demo è a due livelli (9 famiglie, 31 pagine). L'esportatore in
`MainWindow.Screenshots.cs` usa il vero albero visuale e i Tag degli esempi;
non appartiene all'API della libreria.

## Distribuzione

La libreria è predisposta per:

- `ProjectReference`;
- pacchetto NuGet locale;
- pacchetto NuGet pubblico o privato.


## M5 interaction model

I controlli operatore espongono proprietà Avalonia bindabili e metodi deterministici per i comandi:

- `TrySetValue`, `Increase`, `Decrease`;
- `Select`, `SelectNext`, `SelectPrevious`;
- `TryToggle`;
- `PressLeft`, `PressRight`, `Release`.

I metodi restituiscono `false` quando un interlock impedisce il comando. Questa separazione consente di testare la semantica senza dipendere dagli eventi grafici.


## M6 time-series architecture

`TimeSeriesControlBase` possiede soltanto buffer e contratti di visualizzazione. Non avvia thread, timer o acquisizioni autonome.

L'applicazione chiama esplicitamente:

- `AddSeries`;
- `AddSample`;
- `SetSeriesVisibility`;
- `ClearSamples`.

`TrendChart` e `StripChartRecorder` condividono il modello delle serie, ma mantengono renderer distinti. `OscilloscopeDisplay` usa un buffer a singola traccia ottimizzato per finestre dense.

La demo genera segnali sintetici tramite `DispatcherTimer`; questa dipendenza resta confinata nel progetto Demo.


## M7 alarm-state architecture

`BacklitAlarmIndicator` separa la condizione di processo dalla memoria dell'allarme:

- `IsConditionActive` descrive il processo;
- `IsAcknowledged` descrive l'azione operatore;
- `HasLatchedAlarm` descrive la memoria;
- `VisualState` è uno stato derivato per il renderer.

`AlarmIndicatorPanel` è un `Panel` di layout, non un archivio applicativo degli allarmi. Può ospitare indicatori dichiarati direttamente in XAML e offre operazioni collettive deterministiche.

`SafetyPlacard` e `BoltedDataPlate` sono controlli statici: non avviano timer e non contengono logica di processo.


## M7 dispatcher-independent collection

`AlarmIndicatorPanel` separa:

- `Indicators`, raccolta logica e testabile;
- `ItemsControl` interno, usato soltanto dal template per il rendering.

Questa separazione evita che test e logica applicativa dipendano da `ItemCollection`, che appartiene al dispatcher Avalonia.


## M8 release architecture

`IndustrialAutomationMetadata` centralizes Avalonia automation name, help text, automation ID and accessibility-view configuration.

The release gate separates:

- deterministic tests;
- visual/manual validation;
- diagnostic benchmark;
- package-content inspection.

The benchmark project has no third-party dependencies and is not a correctness gate.


## Final candidate API cleanup

`IndustrialToggleSwitch` and `IndustrialRockerSwitch` keep separate public
types and templates while sharing internal behavior through
`IndustrialBistableSwitchBehavior`. This avoids a new public base class before
the stable API lock.

The release gate now validates both package structure and actual package
consumption. A temporary standalone application restores the generated
candidate package, builds against its public API and executes a deterministic
smoke scenario.


## Stable 1.0 API lock

Version `1.0.0` promotes the validated RC6-D API without adding new public
control types or changing runtime behavior. Internal implementation helpers
remain internal, and the package-consumer gate validates the installed NuGet
surface rather than repository project references.

## Integrazioni consumer

La [verifica di integrazione con NuclearReactorSimulator](NUCLEAR_REACTOR_SIMULATOR_INTEGRATION_AUDIT.md)
documenta la compatibilità compilata, le differenze di contratto e il percorso
di migrazione della sala controllo.

La patch del pannello pilota è conservata come esperimento differito. Non è
applicata alla copia locale del simulatore: l'integrazione verrà svolta dal
progetto consumer in un secondo momento.

## Process and architecture diagrams

`IndustrialDiagram` disegna un `DiagramDocument` osservabile tramite
`DrawingContext`. Geometria, collegamenti, testo, stato operativo e allarmi
restano dati distinti. Il consumer applica snapshot sul thread UI con
`BeginUpdate`; selezione e viewport sopravvivono agli aggiornamenti del modello.
Il controllo non possiede memoria degli allarmi né logica di impianto.

La [guida del diagramma](PROCESS_DIAGRAM.md) descrive route, simboli,
estensione del renderer, interazione e formato JSON versione 1.


## M9F maintained-position switch

`IndustrialSwitchModel` defines detents and permission policy;
`IndustrialSwitch` owns styled properties, local selection/guard API,
metadata and native template-part input. `IndustrialSwitchDial` draws only.
Existing bistable and spring-return controls are unchanged. No animation timer
or plant command transport is included; the application owns feedback and safety.

## M9I2 acquisition contract

StripChartRecorder exposes atomic validated batch APIs. StripChartAcquisition
validates timestamps, ordering and quality. The existing TimeSeriesControlBase
internal append path publishes LatestTimeSeconds once and invalidates once.
BoundedSampleCollection supports a bulk tail copy when a block fills capacity;
SignalTraceSeries forwards the validated span. Other controls keep their legacy
acquisition path. StripChartDecimator splits temporal gaps before bucketing,
sharing diagnostics with drawing. Acquisition time and arrival time are not
interchangeable; origin and scheduling remain host responsibilities.

## M9I3 axes and range

StripChartAxes calculates window-only shared ranges, bounded numeric ticks and
finite normalized coordinates. StripChartRangeHold keeps optional contraction
state driven by observed acquisition time. StripChartRecorder calculates one
effective range per render, shared by grid/labels and traces; its override of
GetEffectiveRange is visible through the base API. The base implementation is
unchanged except for virtual dispatch. No changes to acquisition or M4.
Paper clipping, independent visibility flags, density-aware labels and
single-row legend preserve useful drawing area. UI rendering is not validated.

## M10C — Permissive diagnostics

PermissiveSnapshot → PermissivePanelModel (resolve → summarize → filter) → PermissivePanel → PermissivePanelDial / shared LedMatrixDisplay. Aggregate precedes visual filter. No control-system logic, no new dependencies.

## M10D — CounterDisplay

CounterSnapshot → CounterDisplayModel (decimal validation and formatting) → CounterDisplay → CounterDrumDial / SevenSegmentDial / original LedMatrixDisplay diagnostics. Native reset request → host (no local mutation). TimeSpan conversion is explicit integer arithmetic, no autonomous clock.

## M10E1–E2 — offline signal analysis

AnalysisChannelSource → AnalysisChartData (preflight and copies) →
AnalysisChannelSnapshot → AnalysisRangeIndex (256-sample leaves and pairwise
levels). Original timestamps and samples remain authoritative; summary indices
reference originals, preserving extrema and quality/break information. Renderer
and navigation belong to E3; cursor measurements to E4. See M10_ANALYSIS_CHART.md.

M10E4: AnalysisCursorPair → AnalysisMeasurements (binary lookup on original channels, gap checks) → immutable AnalysisMeasurementSnapshot → read-only property / raw-sample markers / host table. Cursor changes do not invalidate main or overview projections.

## M10F2 — PidFaceplate

PidSnapshot + PidFaceplateConfiguration → PidFaceplateModel.Read →
PidReadoutFrame → PidFaceplate direct presentation properties → Industrial90
template (SevenSegmentDial, LedMatrixDial, LedMatrixDisplay, IndustrialLamp).
PidFaceplateBars projects the same source through the F1 model, with shared
PV/SP scale and independent OUT scale. No algorithm, request dispatch or data
mutation in F2.

## M12A2 — Modello comune delle soglie gauge

`GaugeThresholds` è un valore interno condiviso: `Evaluate` conserva il contratto di GaugeBase, `GetOperatingBands` partiziona il dominio in intervalli di stato uniforme. `RadialGaugeDial` traduce esclusivamente gli stati in colori e archi. Il modello non decide disponibilità o qualità né modifica il dato dell'host. Verifiche .NET e visive pendenti.

## M12A3 — Separazione ottica degli annunciatori

BacklitAlarmIndicator conserva la macchina a stati, ma aggiorna il colore della legenda insieme a EffectiveOpacity, anche durante il tick. Il template Industrial90 separa `PART_AlarmLens` e `PART_AlarmLegend`. Il calcolo del contrasto assume il backing opaco #262B2E; sincronizzare tale riferimento con le risorse quando si centralizzerà la palette M12F4. La scelta del colore è esclusivamente di presentazione.

## M12A4 — Qualità dei permissivi

La disponibilità esplicita dell’host e la coerenza dei conteggi precedono la valutazione del consenso. La presentazione (`StatusText`, `CountText`, `DisplayReason`, `LampState`) non muta gli input. La modalità legacy inferisce validità da due conteggi ricevuti e coerenti con Required positivo; l’host può invalidarli esplicitamente. Il controllo non rileva da sé comunicazione persa né garantisce aggiornamento atomico o sicurezza di processo.

## M12A5 — Geometria della deviazione

`DeviationGauge` mantiene il contratto numerico: deviazione grezza e deviazione effettiva (deadband), stato e normalizzazione ereditati. `DeviationBarLayout` è un modello interno puro che proietta zero, estremi della deadband e deviazione effettiva su [0,1] con `InstrumentScale`, senza scrivere proprietà host. Il renderer vettoriale passivo `DeviationGaugeDial` usa tale geometria e il pennello di stato del gauge; la cornice resta nel tema. Scale senza zero non generano una barra riferita a un estremo artificiale. Nessun refactoring di GaugeBase anticipato.

## M12A6 — Disponibilità della misura

GaugeBase separates numerical validity from availability (`HasReading = valid && IsAvailable`). Numerical projections remain backward compatible; all Industrial90 gauge templates consume presentation availability instead of interpreting stored measurements as live. DeviationGauge masks its own formatted value and retains raw deviation; RadialGaugeDial gates only the needle, preserving scale; LinearGauge swaps the live bar for a NO DATA legend. Availability transitions refresh automation metadata immediately. No timestamp inference or process safety logic.
