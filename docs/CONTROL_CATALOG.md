# Control catalog

> Baseline M13C2 (gate predisposto; renderer R5 protetto; risorse testuali elementari). Lo stato dei test e le prossime attività sono in [VALIDATION_STATUS.md](VALIDATION_STATUS.md) e [ROADMAP.md](ROADMAP.md); i riferimenti di lotto qui conservano il contesto tecnico storico.

## IndustrialDiagram

Sinottico vettoriale con nodi, gruppi, testi, connessioni configurabili, flussi
animati e allarmi forniti dall'host. Supporta zoom/pan, selezione, simboli
industriali estendibili, editing delle posizioni e persistenza JSON.
Vedi [PROCESS_DIAGRAM.md](PROCESS_DIAGRAM.md).

## IndustrialPanel

Contenitore con intestazione, sottotitolo, fissaggi e superficie industriale.

## InstrumentBezel

Cornice da incasso per strumenti e display.

## EngravedLabel

Targhetta industriale con varianti nera, rossa e alluminio.

## IndustrialLamp

Spia industriale con:

- stato acceso separato dal colore;
- sei colori funzionali;
- quattro forme;
- intensità;
- etichetta;
- lampeggio lento o veloce;
- stato guasto;
- stato indisponibile.

## IlluminatedPushButton

Pulsante industriale con:

- lampada incorporata;
- stato lampada separato dallo stato meccanico;
- da M12B4 faccia incassata persistente in Toggle/IsLatched, pressione senza reflow e Title accessibile facoltativo;
- modalità momentanea;
- modalità toggle;
- testo principale;
- testo secondario;
- `Command` e `CommandParameter` ereditati da `Button`.

## Organizzazione della demo attuale

Le nove famiglie, le 31 sottopagine e la vista diretta Diagram sono elencate in [DEMO_CATALOG.md](DEMO_CATALOG.md).
Tutti i controlli descritti sotto sono presenti nella baseline sorgente; il
gate automatico cumulativo è superato secondo conferma utente M11A5C; collaudo visivo e benchmark restano aperti. Le proposte non ancora implementate sono in
M10_RESEARCH.md (backlog).

## LedMatrixDisplay

Display testuale industriale a riga singola, con scorrimento automatico dei testi più larghi della finestra, a diodi circolari, alfabeto 5×7 originale esteso in M12C5 con m/k/n/s/h e ²/³/‰/€, colore LED, luminosità e spaziatura effettiva. La cella standard 7×9 a passo fisso di 3,2 DIP contiene il glifo 5×7 con bordo spento. Vedi LED_MATRIX_FONT.md.

## LedMarqueeDisplay

Display LED con finestra di caratteri e scorrimento temporizzato; usa lo stesso renderer matriciale di LedMatrixDisplay.

## SevenSegmentDisplay

Display numerico con numero di cifre, decimali, zeri iniziali e unità ingegneristica.
M9B (accettato dall’utente): sette segmenti vettoriali, spessore/inclinazione, barre spente,
capienza opzionale, stati OF/Err. M12C4 riserva il segno con limite attivo e zeri iniziali, rappresenta i trattini come barre centrali e conserva il layout variabile. M12F4B: segno + vettoriale esplicito, blank distinto da Err e OF; messaggi arbitrari su LedMatrixDisplay. Vedi [contratto F4B](M12F4B_SEVEN_SEGMENT.md) e `docs/M9_INSTRUMENTS.md` nel repository.

## AlarmAnnunciator

Tessera di allarme con priorità, stato attivo, riconoscimento, memorizzazione e ripristino.

## AlarmAnnunciatorPanel

Contenitore industriale per matrici di annunciatori.


## GaugeBase

Contratto comune per strumenti analogici e digitali: campo, valore, unità, formattazione, normalizzazione e soglie operative.

## RadialGauge

Strumento circolare vettoriale con:

- lancetta ancorata al centro;
- tacche maggiori e minori;
- etichette numeriche;
- bande operative verde, gialla e rossa;
- soglie condivise con `GaugeBase`;
- scala e densità delle tacche configurabili.

## LinearGauge

Barra industriale per livelli, portate e posizioni.

## DigitalGauge

Indicatore numerico ad alta leggibilità con unità e stato.

## DeviationGauge

Indicatore bidirezionale riferito allo zero effettivo della scala di deviazione, anche asimmetrica; deadband visibile, indicazione di fuori scala. Il valore numerico conserva lo scostamento grezzo. M12A5 da collaudare.


## IndustrialSlider

Slider industriale per valori di riferimento e comandi analogici. Mostra titolo, valore formattato, unità, estremi del campo e stato di interlock. M9H1–H2 aggiunge feedback opzionale, scala vettoriale SP/PV, orientamento verticale e sola lettura. M9H3 aggiunge limiti operatore e commit differito opzionali (vedi M9_INSTRUMENTS.md).

## IndustrialKnob

Bounded rotary setpoint instrument with Knurled, Metal and Grip finishes;
continuous or discrete positions, independent ticks and detents, configurable
arc/direction, optional segmented ring and separate SP/PV readouts. Relative
mouse movement, keyboard and wheel requests are opt-in. SET can stage a local
candidate. Host-owned Value and FeedbackValue never change automatically.
SP quality, operator limits and interlock govern requests; PV is diagnostic.
See [M11_INDUSTRIAL_KNOB.md](M11_INDUSTRIAL_KNOB.md). A5C cumulative gate reported passed by the user; actual new PNG and final logs not supplied. Manual acceptance pending.

## RotaryKnob

Manopola rotativa vettoriale con campo numerico, incremento discreto, indicatore angolare e supporto per click, rotella e tastiera.

## SelectorSwitch

Selettore rotativo configurabile da due a cinque posizioni, con etichette e blocco interlock.

## IndustrialToggleSwitch

Interruttore a leva bistabile con didascalie ON/OFF personalizzabili e comando impedito quando interbloccato.

## SpringReturnSwitch

Comando momentaneo a tre posizioni sinistra-centro-destra. Al rilascio ritorna sempre nella posizione centrale.

## InterlockIndicator

Indicatore centralizzato di permissivi soddisfatti, stato consentito/interbloccato e motivo operativo. M12A4: UNKNOWN senza conteggi coerenti/disponibili, mai consenso; IsAvailable consente invalidazione host, DisplayReason separato da Reason.


## IndustrialRockerSwitch

Interruttore ON/OFF a bilanciere in stile pannello industriale, con simbologia `I / O`, stato bistabile, interlock e guasto. Variante `compact` con bilanciere luminoso, senza display LED.


## TrendChart

Trend multicanale con finestra temporale, griglia, legenda, cursore, auto-scaling e qualità dei campioni. M12D1: decimazione condivisa per colonna fisica con conservazione degli estremi, interruzione per regressioni temporali e `MaximumGapSeconds` opzionale; qualità non valida senza collegamento. Autoscale, legenda e cursore restano legacy fino a D2/D3.

## OscilloscopeDisplay

Oscilloscopio a singola traccia. M12E2: acquisizione legacy per indice (default) e nuova acquisizione temporizzata con frequenza host, indice long, qualità per campione e ring limitato. Trigger e renderer temporizzato in E3/E4; il percorso legacy conserva il riferimento grafico originale.

## StripChartRecorder

Registratore multicanale a carta continua. Accetta nuovi campioni solo quando `IsRunning` è attivo, mostra la finestra configurata da `TimeWindowSeconds`, usa `MajorGridSeconds` per la griglia e decima le serie dense in funzione della larghezza del plot. M9I1 introduce decimazione M4 con estremi e continuità per qualità; M9I2 aggiunge gap temporali opzionali, batch e timestamp relativi in microsecondi; M9I3 introduce assi numerici, legenda, griglia adattiva opzionale e autoscale sulla finestra visibile (vedi M9_INSTRUMENTS.md).

## SignalQualityIndicator

Indicatore visuale per stati `Good`, `Uncertain`, `Bad` e `Unavailable` (default M12A4).

## IndustrialScreen

Cornice riutilizzabile per monitor operativi, con titolo, stato online e sovrapposizione scanline opzionale.

## TimeSeriesControlBase

Contratto comune per serie temporali, capacità, range, auto-scaling, visibilità e gestione dei campioni.


## Alarm indicators e targhette statiche (M7)

## BacklitAlarmIndicator

Indicatore rettangolare retroilluminato con priorità, lampeggio, ACK, rientro, memoria latched e RESET.

## AlarmIndicatorPanel

Pannello industriale multicolonna con cornice, intestazione, fissaggi e comandi collettivi per ACK, rientro e RESET.

## SafetyPlacard

Pannello statico HMI con livello, icona, testo e fissaggi agli angoli. M12C6: NOTICE blu con titolo corsivo; sei pittogrammi vettoriali, indipendenti dal font. IconGlyph legacy preservato. [Tavola illustrativa](SAFETY_PLACARD_M12C6.svg); cattura catalogo precedente. Non segnaletica certificata.

## BoltedDataPlate

Targhetta dati con contenuto libero, titolo, identificativo, materiale e quattro viti.


# M8 release services

## IndustrialControlsRelease

Static release metadata containing the candidate version and supported theme resource URI.

## Industrial90.FocusAdorner

Shared keyboard-focus visual used by interactive controls.

## TankDisplay (M9C candidate)

Indicatore passivo di altezza: cerchio o rettangolo raccordato, proporzioni
configurabili, scala, soglie LL/L/H/HH facoltative singolarmente (M12C7), isteresi, qualità, valore e unità.
Non calcola il volume e non comanda attuatori.

## ValveIndicator (M9D candidate)

Passive independent discrete and analog feedback, four symbol families, five states, two orientations. Optional end-position comparison for applications with full-travel feedback. Does not replace IndustrialDiagram symbols; no P&ID standards certification.

## LevelMeter (M9E candidate)

Passive shared-scale mono/stereo/multichannel indicator. Continuous or segmented
vector bars, horizontal or vertical, independent live value, signal quality
and peak marker. Optional warning/overload thresholds in engineering units.
Missing readings are visibly marked, not treated as zero.


## IndustrialSwitch (M9F candidate)

Maintained lever or rocker; two or three stable positions, both orientations,
optional mechanical guard, independent feedback lamp, interlock and read-only.
Distinct from the existing toggle/rocker and momentary SpringReturnSwitch.
Use native position buttons or keyboard; the mechanical illustration is passive.

## ThumbwheelSwitch (M9G candidate)

Mechanical numeric setpoint selector. Independent ivory digit windows with
increment/decrement buttons, fixed decimal separator and optional sign module.
Exact decimal value, up to nine digits, operator limits, explicit confirmation
or immediate local commit, cancellation, interlock, read-only and keyboard.
Unlike SevenSegmentDisplay this is an operator input, not a passive LED readout.

## M9J3 — acceptance index

The eight M9 instrument families are covered by the demo and candidate package
consumer. See [DEMO_CATALOG.md](DEMO_CATALOG.md), [PUBLIC_API.md](PUBLIC_API.md)
and [M9_VALIDATION.md](M9_VALIDATION.md). Catalog coverage does not establish
rendered appearance or runtime compatibility.

## M10A — BitFieldIndicator

Passive 1–64 bit register, circular lenses with fixed index/label only (no changing digit below the lens), independent validity, LED hexadecimal, optional binary. See [contract](M10_BIT_FIELD.md).

## M10B2 — StateTimeline

Passive multichannel state history: exact half-open intervals, independent horizons, dark Industrial90 state bands, quality hatching, event rail and shared adaptive time axis. Distinct from analog TrendChart and StripChartRecorder. B3 inspection/navigation pending. See [contract](M10_STATE_TIMELINE.md).

## M10B3 — StateTimeline navigation

Optional cursor, zoom/pan, exact raw event inspection and on-demand duration totals. Passive default unchanged.

## M10B4 — StateTimeline dense view

Exact sparse intervals, bounded categorical dense bands, distinct blue crosshatch for mixed state/quality, raw event rail preserved; zoom to inspect original events.

## M10C — PermissivePanel

Passive startup/running condition diagnosis. Recessed round lamps, fixed row labels, state words, crossed unknown/barred bypass, 7×9 LED summary and three count windows, host snapshot and visual-only filters. Required and advisory observations distinguished. Not a safety or authorization system. See M10_PERMISSIVE_PANEL.md.

## M10D — CounterDisplay

Exact host-supplied totalizer, shift/partial counter or elapsed-hour meter. Recessed ivory/red drums or shared seven-segment graphics; independent quality and explicit red matrix diagnostics for unavailable/invalid/unrepresentable readings. Optional authorized partial reset request; no local counting or mutation. See M10_COUNTER_DISPLAY.md.

## M10E3 — AnalysisChart

Offline analog history analysis: independent channel lanes, exact sparse paths, dense original extrema, quality and gap rail, shared integer time window, overview and optional zoom/pan. A/B cursors in E4. See M10_ANALYSIS_CHART.md.

M10E4 adds A/B cursor pair and raw per-channel measurements, signed time/value deltas and explicit gap/quality states.

## M10F2 — PidFaceplate

Passive Industrial90 controller feedback, three seven-segment readouts,
independent quality, two segmented bars with SP reference on the PV scale,
fixed mode lamps, LED diagnostic summary and compact option. No command
buttons or controller algorithm. See M10_PID_FACEPLATE.md.


## M10F3 — PidFaceplate requests

Optional operator request section, separate from fixed mode lamps and three feedback readouts. One correlated host request pending at a time; no optimistic feedback or safety logic. Native buttons, independent SP/OUT target fields, original LED summary. M12B6 adds correlated local cancellation and optional deadline (default off), showing NOT CONFIRMED without changing feedback or asserting rejection.

## M10F4 — PidFaceplate recorded history and conditions

Optional host-fed AnalysisChart history (independent PV/SP/OUT lanes) and PermissivePanel, separate from live feedback and commands. No autonomous sampling or safety logic. See M10_PID_FACEPLATE.md.

## Regressioni trasversali della baseline corrente

Per letture non finite, scale non valide, disponibilità dei comandi, timer, ACK,
cursori e metadati consultare PUBLIC_API.md e M10_VALIDATION.md. Queste correzioni
non aggiungono nuovi tipi di controllo al catalogo.

### M12C8 — IndustrialScreen

Static scanlines replace the uniform veil, DisplayStatusText projects the default ONLINE token into ONLINE/OFFLINE without modifying host captions. CrtTerminal now has a public API (CRT10), separate from IndustrialScreen; live catalog page implemented in CRT11, screenshot registration pending.

## CommandConfirmButton

Comando con conferma locale deliberata ARM → EXECUTE, CANCEL, timeout monotono e veto host. Unica invocazione per conferma, nessun ACK o feedback implicito. Demo e binding MVVM: [M13C1](M13C1_COMMAND_CONFIRM_DEMO.md).

## KeySwitch (development, M14C1)

Selettore mantenuto a due/tre posizioni; chiave e posizione osservate indipendenti, richiesta di rotazione ed estrazione separate, autorizzazioni host e nessun feedback implicito. Renderer Industrial90 e due matrici 7×9. Demo live in Operator Controls → Maintained switches; cattura reale da acquisire e registrare. [Contratto e demo MVVM](M14A1_KEY_SWITCH.md).

## StackLight (development, M15C1)

Torretta passiva da 1–5 moduli ordinati, verticale/orizzontale, snapshot immutabile e qualità indipendenti, animazione opt-in sul clock comune. API pubblica implementata, resa statica B1 approvata; demo live in Lamps & LED / Signal towers; collaudi B2/C1 e cattura reale aperti. [API](PUBLIC_API.md#stacklight-m15b2).

## EquipmentIndicator (development, M16C1)

Indicatore passivo per motore, pompa centrifuga e ventilatore. Simboli statici Industrial90, pilot separato, cinque cifre rpm, matrici 7×9 per stato/qualità. Snapshot immutabile con qualità indipendenti; API pubblica candidata, nessuna animazione o comando. Preview B1 predisposta; demo live in Diagnostics / Equipment predisposta in C1 e accettazione ancora aperta. [API](PUBLIC_API.md#equipmentindicator-m16b2-candidate).
