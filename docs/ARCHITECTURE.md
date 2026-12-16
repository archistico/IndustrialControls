# Architecture

> Baseline M15C1 (StackLight demo, public wrapper and shared-clock optical phases; B1 user-reported visual acceptance; R5 preserved). Current test status and next activities: [VALIDATION_STATUS.md](VALIDATION_STATUS.md) and [ROADMAP.md](ROADMAP.md).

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

## Direttive M12 e componenti condivisi

Vedi [registro M12](M12_AUDIT_DECISIONS.md). Separare proprietà host, richieste e feedback, preservare binding e contratti legacy; non introdurre logica PLC o safety. Clock, macchina allarmi, metadata e modello temporale dell'oscilloscopio sono implementati; la revisione Industrial90 prosegue per lotti, palette e testi semantici inizialmente a parità grafica, cache vettoriali misurate. Lo stato corrente non è duplicato qui: vedi VALIDATION_STATUS.md.

## M12F5 — Ownership delle risorse grafiche

Vedi [inventario F5A](M12F5_GRAPHICS_INVENTORY.md). `static readonly` non rende immutabile un oggetto; preferire risorse immutabili per costanti grafiche, preservare brush host e cache di istanza, non condividere bitmap mutabili globali. Il censimento non prova sicurezza multithread; le correzioni e regressioni F5B devono rispettare il dispatcher titolare e la parità grafica.

## M12F4E — Pushbutton lens

Tema interno dedicato alla calotta, riuso IndustrialLamp e del clock esistente. Ghiera e targhetta fisse; trasformazione M12B4 solo sulla calotta, scala e ombra R2. Convertitore ottico interno limitato al tema della calotta; StatusText visibile indipendentemente dalla luce. Nessuna modifica alle classi di dominio. Vedi [F4E](M12F4E_PUSHBUTTON_LENS.md).

## M12F4C — Gauge readout

Tre ControlTheme F4C e la lettura esterna del RadialGauge F4D usano un adattatore interno (`GaugeReadoutPresentation`) e il percorso riservato di SevenSegmentDial. Le proprietà di dominio e le geometrie delle barre sono immutate; la capacità del display è separata dai limiti di processo. Confronto con template F4B congelati nella demo, non nella libreria. Vedi [contratto F4C](M12F4C_GAUGE_COMPARISON.md) e [F4D](M12F4D_RADIAL_READOUT.md).

## M12F4B R2 — Segment readout and palette

[SevenSegmentDisplay](M12F4B_SEVEN_SEGMENT.md) usa un modello vettoriale senza fallback tipografico della misura: Err per sintassi non supportata e non finiti, OF per overflow, blank per testo assente (overlay PID/IndustrialKnob), maschere a trattini preservate, segno + in cella dedicata. `Text` e `AccessibleReadout` conservano il dato. Per messaggi usare LedMatrixDisplay; nessun cambio delle firme pubbliche. [Palette F4A](M12F4A_INVENTORY_PALETTE.md): otto valori Color, 32 riferimenti a parità RGB. I brush statici di `GaugeBase` e `AlarmAnnunciator` sono immutabili. Tema e renderer esclusi preservati. La geometria delle finestre dei gauge è descritta nel dossier F4C.

## M12F3 — Metadata di automazione

`IndustrialAutomationMetadata` conserva una sola registrazione osservabile per proprietà a priorità Style, pubblica solo valori cambiati e ripropone l’ultimo valore dopo la rimozione di un override; protezione da refresh annidati. Valori locali e binding locali mantengono precedenza; nessuna garanzia assoluta fra valori alla stessa priorità Style. Gli ID generati restano non univoci per titoli uguali: host assegna chiavi stabili esplicite. Nessun nuovo timer o API. Vedi [contratto F3](M12F3_AUTOMATION_METADATA.md).

## M12F2 — Macchina a stati allarmi condivisa

`AlarmStateMachine` è un insieme interno di regole pure: input di condizione/ACK/latching/enable → transizione memoria o stato derivato. Le proprietà Avalonia sono l’unica fonte dello stato; ciascun adattatore conserva il precedente valore della condizione e pubblica gli effetti nello stesso ordine del codice F1. Non è introdotto un secondo modello mutable. Nessuna modifica dei setter, delle chiamate host, della politica di Activate ripetuto, dei pannelli, delle opacità o dello scheduler. Vedi [contratto F2](M12F2_ALARM_STATE.md).

## M12F1 — Clock condiviso

`SharedDispatcherClock`: un solo DispatcherTimer nativo per dispatcher quando vi sono sottoscrizioni; `SharedControlTimer` conserva le cadenze nominali e l’eligibilità dei sette controlli. Lampade e due annunciatori condividono la fase a parità di intervallo anche dopo attach differito: un nuovo lampeggio può iniziare attenuato. Tick monotoni, niente recupero a raffica, snapshot riutilizzato e verifica delle iscrizioni durante callback reentranti. Marquee, LevelMeter, IndustrialDiagram e PID conservano la propria semantica temporale; TimeProvider del PID, clock elapsed e tempo acquisizione restano distinti. Non vi sono riferimenti attivi del clock ai controlli dopo Stop/Detach. Vedi [contratto F1](M12F1_SHARED_CLOCK.md).

## M12E5 — Oscilloscopio: integrazione e collaudo

La demo usa soltanto API pubbliche e input sintetico indicizzato sul dispatcher UI; nessun nuovo timer né dipendenza produttiva. Il benchmark separa acquisizione completa (incluso metadata refresh) e raster detached; i due costi non sono sommabili come FPS live. Consumer indipendente verifica cattura immutabile e reset esplicito legacy. Vedi [registro E5](M12E_VALIDATION.md).

## M12E4 — Oscilloscopio: renderer

`GetTimedPresentation` seleziona in sola lettura frame, finestra live ammessa o vista vuota. `ScopeTraceProjection` riusa `StripChartDecimator.ColumnCount` e `StripChartAxes.Fraction`, ma richiede un walk specifico con adiacenza long esatta e campioni di bracketing fuori finestra; non modifica gli algoritmi condivisi. Walk O(N), scratch O(1), primo/min/max/ultimo per colonna e run omogeneo, due bucket distinti per i bordi. Clipping temporale prima di quello verticale, interpolazione solo tra vertici collegabili; penne cache con brush immutabili, nessuna allocazione di collezioni per campione. Il renderer non aggiorna la macchina a stati; legenda di acquisizione e metadata distinguono storico e live. Legacy conserva X per indice, corregge clipping e non dichiara ms/div. Gate E5 PASS riferito; verifica visiva e misure aperte.

## M12E3 — Oscilloscopio: trigger

`ScopeTriggerEngine` è una macchina indipendente dal renderer, chiamata dopo l'append raw per ogni campione validato (anche in batch più lunghi del ring). `ScopeTriggerSettings` è una configurazione value-type letta una volta per batch. Crossing su coppie consecutive Good, con differenza di indice long e interpolazione normalizzata solo quando la differenza di valori eccede double. Per campione O(1), salvo completamento della cattura: ricerca binaria dei bordi del ring O(log N) e copia dei soli campioni necessari O(N) al massimo. Un solo `ScopeTriggerFrame` interno immutabile (array protetto da vista read-only), snapshot indipendente dal ring con campioni di bracketing, qualità e gap. Nessun timer, nessun accesso al renderer, nessuna ricostruzione retroattiva. Il controllo pubblica lo stato e l'ultimo frame una volta per append/batch insieme ai metadata; eventuali frame precedenti non pubblicati nello stesso batch non sono eventi garantiti. `CaptureState` separa la sincronizzazione dalla qualità globale. Il renderer E4 sceglie frame o Roll, applica clipping e decimazione e distingue HOLD da cattura corrente. I frame trattenuti da un consumer esterno restano validi; la libreria mantiene un solo snapshot oltre al ring. Vedi contratto E3 nella [specifica](M12E_OSCILLOSCOPE_SPEC.md).

## M12E2 — Oscilloscopio: acquisizione

[Specifica M12E](M12E_OSCILLOSCOPE_SPEC.md): separare acquisizione, buffer indicizzato, macchina trigger, frame immutabile e renderer; tempo relativo calcolato prima della conversione a double. Trigger sui campioni originali, non sul rendering. E2 implementa `ScopeRing<T>` dedicato a entrambe le modalità, vista raw live, `ScopeSample`, `ScopeTimebase`/`ScopeTimeWindow` con riferimento long locale. Append O(1) a capacità stabile, resize O(N), batch O(N) con staging di validazione O(N) e un solo aggiornamento metadata/render. Il modello non tocca `BoundedSampleCollection` o gli altri controlli. `AppendTimedValidated` integra ora E3 per ogni campione accettato. E4 renderer implementato, E5 demo e gate. Timed non usa il renderer legacy.

## M12B8 — Parsing degli input PID

`PidFaceplate.TryParseTarget` è un helper interno puro per i due campi di testo: entrambi i separatori sono esclusivamente decimali, nessun raggruppamento e nessuna interpretazione dipendente dalla cultura. Accetta la sintassi float legacy (segno, esponente, spazi esterni) con token ASCII e risultato finito. Non esegue il comando né valuta i limiti: SubmitEntry passa il valore al medesimo percorso TryRequest, che conserva tutte le verifiche di autorizzazione, range e correlazione. I readout restano invariant e Data rimane host-owned.

## M12B7 — Default e precedenza degli stili

I default di range di DeviationGauge e quelli di snap di IndustrialSlider sono metadata delle styled property; non vengono scritti come valori locali dal costruttore. Lo slider eredita i default RangeBase/Slider invariati. Configurazioni host tramite stile, binding o valore locale seguono le normali priorità Avalonia. Nessun algoritmo di snap adattivo; input gestito e nativo invariati.

## M12B6 — Ciclo di vita richieste PID

PidFaceplate mantiene una sola richiesta emessa in attesa. Il terminale NotConfirmed libera l'attesa locale senza scrivere Data o asserire un esito PLC. CancelPendingRequest e ResolveRequest verificano il GUID corrente; il controllo non cancella il trasporto, non ritenta e non concede permessi. La durata PendingTimeout viene acquisita all'emissione; TimeProvider.GetElapsedTime evita dipendenze dall'orologio civile. DispatcherTimer lazy e solo in visual tree; arresto su completamento e detach, verifica elapsed su attach, ACK corrispondente e nuovo TryRequest. Il clock manuale interno consente test deterministici; futura condivisione del clock resta M12F1.

## M12B5 — Bistabili: stato e comando

IndustrialBistableSwitchBehavior calcola IsOn, IsIndeterminate, StateText e StatusText. Il helper TryToggle riceve il delegate OnClick del controllo, usa OperatorCommand e lascia ad Avalonia il ciclo IsChecked, il routed Click e Command. Il peer ereditato usa il medesimo OnClick; non duplicare RaiseEvent/Execute. Assegnazioni host restano aggiornamenti di stato. Null è sconosciuto, non OFF; i dial distinguono la condizione con una barra diagonale e senza posizione meccanica asserita. Il contratto IsThreeState resta quello ereditato, nessuna posizione meccanica aggiuntiva. Dettagli di migrazione in PUBLIC_API.

## M12B4 — Stato meccanico pulsante

IlluminatedPushButton separa il latch meccanico (Toggle e IsLatched, pseudo-classe `:latched`), la pressione transitoria (`:pressed` ammesso solo con CanInvoke), e la lampada di processo. In F4E R3 il template mantiene la faccia/lampada centrata nella ghiera e rende la pressione tramite una riduzione simmetrica della calotta con RenderTransform, senza cambiare layout. `Title` alimenta IndustrialAutomationMetadata senza sovrascrivere metadata host; non viene usato come contenuto visuale. Nessuna modifica al percorso TryInvoke.

## M12B2 — Coercizione non distruttiva

RotaryKnob e SelectorSwitch delegano al property store Avalonia la separazione fra input host e valore effettivo. Il change handler dei limiti richiama CoerceValue e aggiorna la rappresentazione anche quando il valore non cambia. Le azioni operatore conservano il clamp immediato per evitare richieste latenti al fine corsa. Non duplicare il valore host in campi privati né sostituire i binding con scritture locali. Un binding TwoWay rimane bidirezionale e può propagare i valori effettivi.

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

Il catalogo demo è a due livelli (9 famiglie, 31 sottopagine più la pagina diretta Diagram). L'esportatore in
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

`TrendChart` e `StripChartRecorder` condividono il modello delle serie e, da M12D1, il percorso di decimazione `StripChartDecimator.Walk`, mantenendo renderer distinti. `OscilloscopeDisplay` usa un buffer a singola traccia ottimizzato per finestre dense.

La demo genera segnali sintetici tramite `DispatcherTimer`; questa dipendenza resta confinata nel progetto Demo.


## M7 alarm-state architecture

`BacklitAlarmIndicator` separa la condizione di processo dalla memoria dell'allarme:

- `IsConditionActive` descrive il processo;
- `IsAcknowledged` descrive l'azione operatore;
- `HasLatchedAlarm` descrive la memoria;
- `VisualState` è uno stato derivato per il renderer.

`AlarmIndicatorPanel` è un `Panel` di layout, non un archivio applicativo degli allarmi. Può ospitare indicatori dichiarati direttamente in XAML e offre operazioni collettive deterministiche.

M12B3 — ownership: il panel aggrega condizioni, memoria e ACK; non comanda il PLC.
`Activate` e `ClearAllConditions` sono operazioni host/simulazione; in un impianto reale
l'host pubblica i rientri effettivi. ACK e RESET non cancellano condizioni attive.
Una scrittura locale può alterare la condizione visualizzata anche se il valore sorgente
OneWay non cambia: preservare il binding non equivale a garantire il dato di processo.
Da M12F2 le regole comuni sono condivise, ma i due tipi pubblici restano distinti; la riattivazione ripetuta a condizione
attiva già riconosciuta conserva la semantica diversa (vedi PUBLIC_API e registro M12).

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

### M12F4G2C — PID readout text

`PidReadoutStrings` maps typed reading/mode/location/outcome/assessment to `ReadoutStrings` neutral resources. `PidReadoutFrame` retains numeric formatting and state decisions; the command lifecycle only consumes typed assessments and GUIDs. Request detail uses the captured configuration, not current display units. No new parser or renderer.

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

### M12C4 — SevenSegmentDisplay

`SevenSegmentDisplay.FormatText` mantiene il formato invariant legacy; solo con limite e padding attivi rimuove uno zero iniziale non significativo per riservare il segno. `SevenSegmentModel.Create` distingue internamente `Placeholder` da `Numeric`, senza attribuire una lettura a un trattino. Il renderer esistente usa le maschere vettoriali in entrambi i casi; nessuna modifica a geometria, cache o template. CounterDisplay, PID e IndustrialKnob conservano i contratti numerici.

### M12C5 — Technical dot-matrix glyphs

Only the internal `LedMatrixFont.Glyph` repertoire changes. Nine masks extend the original 89 without changing any existing mask. Both matrix controls share the unchanged dial, layout and 7×9 padding; `Text`/`DisplayText`, scrolling and auto-fit remain unchanged. See [comparative specimen](LED_MATRIX_FONT.md).

### M12C6 — SafetyPlacard pictograms

`SafetyPlacardPictogram` renders six icons in normalized 62×62 geometry, fitted and centered within bounds. AffectsRender on Icon, no timer or input. Shapes and marks use vector geometry and immutable brushes; no glyph lookup. Unsupported enum values fall back to general warning, as before. Industrial90 binds Icon directly, preserves the 62 DIP slot, title, body and fasteners. The legacy IconGlyph property remains independent of the renderer for custom templates.

### M12C7 — Sparse Tank thresholds

`TankThresholds` keeps one nullable backing value per limit; legacy double projections and the nullable init properties share storage. `TankLevelModel` validates present thresholds in canonical order, evaluates only present alarm bits, and returns the same coherent `TankReading`. `TankDial.ThresholdMarks` filters absent limits and preserves descending marker order; the empty case returns before label placement. FillBrush is host-owned and unchanged.

### M12C8 — Screen overlay

IndustrialScreen remains a ContentControl. DisplayStatusText is a derived direct property; host caption binding is not rewritten. IndustrialScreenScanlines draws bounded rectangles over the content area, never intercepting pointer input. No timers, shaders, Skia dependency or raster cache. Future CrtTerminal remains separate: [CRT candidate contract and roadmap](CRT_TERMINAL_PLAN.md). CRT02 implements the internal, UI-independent fixed-grid buffer with bounded circular history, copy-on-write rows, immutable snapshots and synchronous post-commit notifications. CRT03 adds an internal original bitmap alphabet and indexed immutable 640×480 text frame, with per-owner single-frame cache keyed by effective cell contents. CRT04 adds a separate internal static CrtFace and uniform CrtGeometry. It caches a copied BGRA bitmap per indexed frame and releases it on change, power off or detach; immutable static brushes and pens. Final palette, effects, cursor/Blink compositing and buffer event integration remain downstream. CRT05 isolates the SkSL experiment in the demo (explicit Avalonia.Skia 12.0.5 and SkiaSharp 3.119.4 references already transitively used by desktop). A custom draw operation overlays the unchanged CRT04 face only with a valid Skia lease and shader; local native resources, no clock, no production dependency or API. CPU raster and live-context submission diagnostics are separate, not a measured GPU benchmark. CRT06 adds immutable normalized optical settings and a backend-independent static software compositor. The indexed frame remains untouched; phosphor palette, bounded inverse sampling, scanline and monochrome mask are applied to a new BGRA image, and the face invalidates only its native bitmap when optics change. Neutral green preserves CRT04 and CRT05 probe behavior; no shader adopted or animation added. CRT06A replaces repeated optical arithmetic with an owner-scoped immutable sampling/color plan. One plan per face, released on change/off/detach; managed read-only frame span, original CRT06 loop retained as parity oracle. No shared native cache or new shader. Existing IndustrialScreen unchanged. CRT09 user baseline adds internal CrtTerminal hosting CrtFace with a per-instance buffer and immediate scroll, anchored history, host-mediated input, shared logical timers for cursor/Blink and bounded typewriter, and 40 box-drawing glyphs. Per-face raster/BGRA storage and WriteableBitmap are reused; Fast scanlines 40% default, vignette optional. Public API and lifecycle/accessibility audit remain CRT10; shader adoption not implied.

### M12D1 — Decimazione condivisa

Il walker lavora sul buffer bounded senza copiare né ordinare la storia: finestra inclusiva, colonne fisiche da larghezza DIP × RenderScaling, primo/min/max/ultimo per bucket e run omogeneo, indici in ordine di acquisizione. Il callback di discontinuità qualità è facoltativo e separato dal callback delle linee; StripChartRecorder non lo usa e conserva il contratto originario. TrendChart lo usa per marker Bad/Unavailable finiti, con fallback grigio per enum non riconosciute. I gap temporali espliciti e le regressioni di timestamp interrompono prima del bucket; qualità Uncertain resta ambra. Complessità O(N), memoria ausiliaria O(1), fino a quattro vertici per colonna per run, non limite globale in presenza di molte discontinuità. Nessuna nuova dipendenza o modifica alla base.

### M12D2 — Autoscale condiviso, contratto circoscritto

TrendChart ridefinisce GetEffectiveRange senza modificare TimeSeriesControlBase. Condivide WindowRange (overload interno con presenza di misure) e StripChartRangeHold con StripChartRecorder; l’overload precedente delega al nuovo senza mutare il comportamento del recorder. Il range è calcolato prima della decimazione, con una scansione O(N), memoria ausiliaria O(1), sul buffer originale; non si calcola per ogni acquisizione. La proiezione Y usa Fraction e l’interpolazione delle etichette evita overflow per estremi finiti opposti. La contrazione ritardata è opt-in e avanza solo con LatestTimeSeconds. Finestra senza misure utilizzabili: fallback manuale immediato in TrendChart, azzeramento hold. Nessun timer o dipendenza aggiuntiva.

### M12D3 — Presentazione TrendChart

`BuildLegend` misura testi, pianifica righe e +N prima di costruire il plot; il rendering riusa il piano e applica clip locali. `TryClipSegment` calcola l’intersezione Y sui valori originali, con frazione normalizzata robusta agli estremi finiti; due endpoint fuori dallo stesso lato non generano linea al bordo. Chevron sui vertici conservati e marker qualità fuori scala; penne riutilizzate. `NearestVisibleSample` usa scansione lineare sul buffer non ordinato (compatibilità D1); nessuna copia o interpolazione. `FormatTime` condivide il formato griglia/cursore, origine esplicita, senza timer. Restano da misurare costi di layout e renderer in H1. Nessuna modifica alle classi base o StripChartRecorder.

### M12F4G1 — Testi di stato

ReadoutStrings risolve le chiavi di quattro famiglie enum con ResourceManager e catalogo neutro. I caption non determinano transizioni di processo. Nessun cambio dei renderer; per perimetro e fallback vedere [F4G1](M12F4G1_READOUT_RESOURCES.md).

### M12F4G2A — Stati vessel tipizzati

Tre TemplateBinding leggono gli snapshot TankReading/ValveReading invece dei testi completi. Risorse per stato esteso e abbreviazioni, con qualità indipendente; nessuna modifica al modello. [Contratto](M12F4G2A_VESSEL_RESOURCES.md).

### M13A2 — Conferma locale

Modello interno `CommandConfirmModel` con contesto tipizzato, clock monotono iniettabile, consumo dell’armamento prima di Execute e guard di rientranza. Nessun timer o dipendenza UI. Integrazione e notifiche riservate a B2; [contratto](M13A2_COMMAND_CONFIRM_MODEL.md).

### M13B1 — Faccia grafica interna

`CommandConfirmFace` presenta fixture tipizzate, senza comando o handler di attivazione. R2 disabilita localmente focus e hit test delle tre parti in OnApplyTemplate e verifica la capienza del singolo stato; renderer e geometria invariati. Due temi privati, cinque risorse neutre, R5 invariato. Il wrapper B2 dovrà collegare i gate del modello A2 senza esporre lo stato di anteprima al consumer. [Contratto B1](M13B1_COMMAND_CONFIRM_FACE.md).

### M13B2 — Wrapper pubblico e lifecycle

`CommandConfirmButton` owns the internal face only while attached. Its typed model controls availability and consumes confirmation before host invocation. One logical shared-clock subscription while armed; UI publication during dispatch is followed by revalidation. The existing controls and matrix renderer are unchanged. See [B2](M13B2_COMMAND_CONFIRM_BUTTON.md).

M13C1: `CommandConfirmDemoHost` è un view model esclusivamente dimostrativo; binding OneWay, ICommand host e feedback osservato separati. Il codice della demo è riutilizzato nei test, non referenziato dalla libreria. La faccia e il modello B2 non cambiano.

M14A2: `KeySwitchModel` is UI-independent and internal, with immutable configuration/observation/request snapshots and per-gesture revision. Host `CanExecute` is rechecked immediately before dispatch; no optimistic feedback or retry. B1 adds the passive `KeySwitchFace` and `KeySwitchDial`: the face receives a presentation snapshot, never a request command, and the renderer derives its angle only from a confirmed observation. Two standard 7×9 rows use the existing renderer without changes. Public Avalonia integration and lifecycle were added in B2 (below). See [contract](M14A1_KEY_SWITCH.md).

`KeySwitch` owns a passive B1 face only while attached. The A2 model validates explicit destination or removal requests using a single-use gesture revision. Observations remain host-owned; pointer and keyboard dispatch share the model, with no timer. See [M14](M14A1_KEY_SWITCH.md#h--m14b2-controllo-pubblico-e-interazioni).


### M15B2 — StackLight

Public `StackLightSnapshot` and `StackLightModule` preserve ordered immutable host observations. `StackLight` owns styled input properties, the read-only summary, a single template face and at most two phase-aligned `SharedControlTimer` registrations (650/220 ms). `StackLightFace` owns the passive `StackLightDial`; geometry, palette and rendering code are unchanged. Only the optical gate is animated. Template loss, detach, hidden ancestors, opt-out and loss of the corresponding Good flash mode stop registrations. The wrapper subscribes to ancestor visibility only while attached; on reattach phase follows the clock epoch. Disabled is not a process veto. Optical callbacks never rebuild the face or update metadata; snapshot publication handles synchronous reentrant observers. See [StackLight contract](M15A1_STACK_LIGHT.md) and [shared clock](M12F1_SHARED_CLOCK.md).


### M16B1 — EquipmentIndicator (internal candidate)

`EquipmentSnapshot` is independent of UI. `EquipmentFace` consumes a complete snapshot, composes a static `EquipmentDial` (Motor/Pump/Fan) and separate `EquipmentPilotDial`, plus existing seven-segment and 7×9 matrix renderers. No inference, commands, timers, public wrapper or live catalog entry. Drawing resources shared across UI sessions are immutable; local gradients/geometries are not shared. Only B1 preview CLI and internal tests are added. See [contract](M16A1_EQUIPMENT_INDICATOR.md#h--implementazione-candidata-m16b1).

### M16B2 — EquipmentIndicator (public static candidate)

The public wrapper hosts the unchanged B1 face via `PART_Face`. Its immutable snapshot and kind/state types are public; presentation types remain internal. One-way styled properties publish on the UI thread, with reentrant publication replay and generated metadata at existing style priority. `StatusSummary` is read-only and available without the face. Template replacement clears the old reference. No timer, animation, ancestor subscriptions, process logic or live demo entry. See the [contract](M16A1_EQUIPMENT_INDICATOR.md#i--implementazione-candidata-m16b2).

### M16C1 — EquipmentIndicator live catalog

`EquipmentDemoView` is a demo-only ContentControl created by compiled AXAML. Its three `EquipmentDemoHost` instances own immutable observations and implement INotifyPropertyChanged; explicit OneWay bindings update the unchanged B2 wrapper. External buttons mutate only the motor host, never infer state from speed. Summary binding remains independent of ShowSpeed. No library changes, animation, timer, direct source inclusion in tests or registered screenshot tag. Real window navigation and capture share the existing two-stage tab realization contract.

## CrtTerminal CRT10

API pubblica su Grid con faccia interna, modello buffer autonomo (dispatcher UI per owner visuale), snapshot immutabili. Renderer software CRT03–CRT06A/09 invariati. Il buffer non radica il controllo attraverso la notifica; metadata esatti aggiornati anche detached, rendering al riattacco. Due handle condivisi CRT09, nessuna nuova dipendenza o timer. Vedere [contratto pubblico](PUBLIC_API.md) e [piano](CRT_TERMINAL_PLAN.md).

CRT11: `CrtCatalogView` demo-only host with declared AXAML content, shared two-stage navigation and capture from the actual MainWindow. No production renderer or API changes.

CRT11 FIX1: `LedMatrixRaster` is the single-row fixed-pitch incremental bitmap path of `LedMatrixDial` (precomputed coverage, premultiplied palette, XOR glyph deltas, reusable WriteableBitmap, full dirty upload). Oversized surfaces retain vector fallback; detach releases the bitmap. Marquee reuses its visible window via spans. Preserve font/geometry and immutable shared resources; benchmark and DPI validation debt tracked in PERFORMANCE.md and VALIDATION_STATUS.md.
