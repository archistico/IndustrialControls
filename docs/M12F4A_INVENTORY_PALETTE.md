# M12F4A — Inventario e palette Industrial90

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


**Stato corrente 14/12/2026:** PASS riferito tramite il launcher M12F4B R2, che include questo lotto. Verifiche grafiche/prestazionali ancora aperte. Vedi [registro corrente](VALIDATION_STATUS.md). I conteggi e gli esiti di preparazione riportati sotto sono storici.

## Baseline e stato

Baseline M12F3, 461/461 hash verificati. L'utente ha riferito «m12f2 test ok» il 14/12/2026. Gate E5 1.670 PASS riportato dalla baseline locale. Alla consegna F4A era confermato il solo F2; la successiva conferma R2 comprende F1–F4B. Nessuna approvazione grafica implicita.

## Inventario operativo

Classificazione secondo il piano [Industrial90](M12F4_INDUSTRIAL90.md): fisso rispetto all'alimentazione significa serigrafia anche se configurabile dall'host. La tabella indica la sede attuale e la destinazione proposta, non un template già convertito. Fonte: Industrial90.axaml, controlli e renderer C# della baseline M12F3. Non classificare dal titolo della demo.

| Controllo | Serigrafia / elementi invarianti | Elettronica attuale da valutare | Destinazione / lotto |
|---|---|---|---|
| DigitalGauge | Title, Unit (oggi unita al FormattedValue) | FormattedValue e Status, due TextBlock nella finestra | Numero a segmenti, unità esterna fissa, stato matrice; F4C |
| LinearGauge | Title, Unit, PART_Minimum/Maximum, tacche, barra e orientamento | FormattedValue nel header, NO DATA sulla barra | Numero a segmenti; nessun duplicato di stato se non previsto, F4C |
| DeviationGauge | Title, Unit, SETPOINT/NEG/POS, scala e deadband | PART_DeviationReadout / FormattedDeviation | Numero con segno e unità, F4C; verificare segno positivo in F4B |
| RadialGauge | Title, tacche e bande, quadrante invariato | PART_RadialReadout (FormattedValue, Status) | F4D solo lettura esterna; stile StartAngle=-135/SweepAngle=270 sposta il readout nel quadrante: preservarlo |
| TankDisplay | Title, scala, recipiente, soglie, unità fissa | FormattedValue, StatusText | F4F separare valore e stato, nessun cambio colore liquido |
| ValveIndicator | Title, simbolo | StatusText, PositionText, PositionStatusText | F4F conservare assenza posizione e riscontro |
| RotaryKnob | Titolo, tacche, posizioni | Valore e stato variabili | F4F non cambiare meccanica |
| IndustrialSlider | Title, scala, unità | FormattedValue, FeedbackText, FeedbackStatusText, OperatorStatusText | F4F, comando/feedback separati |
| SelectorSwitch | Titolo e legende posizione | Selezione/stato, se testo variabile | F4F, non duplicare posizione fisica |
| InterlockIndicator | Titolo | StatusText, CountText, DisplayReason | F4F matrice, motivi e conteggi distinti |
| SignalQualityIndicator | SignalName, Source se identificatore fisso | QualityText | F4F matrice; mantenere lampada |
| PermissivePanel | Title, etichette delle condizioni | SummaryText già LedMatrixDisplay, motivi variabili | F4F soltanto residui, non sostituire matrice esistente |
| IndustrialKnob | Titolo, Unit, 20 DIP, meccanica | DisplayNumber/FeedbackNumber già SevenSegmentDial, diagnostica già LedMatrixDial, StatusText e FeedbackStatusText | F4F solo residui, conservare gap 20 DIP |
| PidFaceplate | Tag, unità fisse, legende dei comandi | PV/SP/OUT, modalità, richieste e diagnostica | F4F preservare display già dedicati, non cambiare input o protocollo |
| BitFieldIndicator | Titolo, indice dei bit | HexText già matrice, eventuali residui | F4F |
| CounterDisplay | Titolo, meccanica a tamburi | Conteggio e residui testuali | F4F preservare tamburi |
| LevelMeter | Titolo, scala, barra, soglie | Valori e diagnostica residui | F4F senza duplicare misura |
| IndustrialSwitch, IndustrialToggleSwitch, IndustrialRockerSwitch, SpringReturnSwitch | Leva, posizioni, legenda fissa | Solo eventuale stato testuale variabile | F4F, niente redesign |
| IlluminatedPushButton | Legenda, ghiera | Calotta/lampada, StatusText | F4E prototipo, separazione lampada/aggancio/pressione |
| AlarmAnnunciator, BacklitAlarmIndicator, AlarmAnnunciatorPanel | Legende, lente, titoli | Stato variabile, conteggi | F4F/G, contrasto sul backing effettivo, nessuna modifica ACK/RESET |
| IndustrialScreen, TrendChart, AnalysisChart, OscilloscopeDisplay, StripChartRecorder, StateTimeline | Titolo cornice | Solo letture esterne al plot/carta | F4F eventuali residui, assi/cursori/legende/renderer invariati |
| Esclusioni | IndustrialDiagram, RadialGaugeDial, quadranti con valore interno, lampade autonome, targhe/cartelli/pannelli/cornici, ThumbwheelSwitch, LedMatrixDisplay, LedMarqueeDisplay | Nessuna conversione grafica | Preservare |

## Palette — primo consolidamento

Valori Color immutabili in `Industrial90Palette` (interno). Nessuna nuova risorsa XAML e nessuna condivisione aggiuntiva di brush mutabili. I cinque brush di stato di `GaugeBase` e i quattro di priorità di `AlarmAnnunciator` sono statici e immutabili. Questo consente di leggerli anche da un thread diverso da quello che li ha creati. Le proprietà pubbliche restano di tipo `IBrush`. Non accorpare giallo, ambra allarme e ambra segnale. Palette di processo, non colore semantico universale: rosso ha significati distinti secondo il controllo. I colori meccanici, gradienti, lens backing e contrasto restano quelli originali; i colori XAML, le risorse host, i renderer esclusi e il resto della palette restano da valutare in F4G. Nessun redesign e nessun cambio di testo.

| Token | ARGB opaco | Uso attuale |
|---|---|---|
| Green | #FF58D46C | Normal / Good / Permitted / Online |
| Yellow | #FFF2DD4B | Caution |
| Red | #FFF14C4C | Warning / Critical / Bad / Offline |
| Magenta | #FFD04ADF | Gauge OutOfRange |
| UnavailableGray | #FF7B7F80 | Unavailable / Unknown |
| Blue | #FF57A8E8 | Alarm Advisory |
| AlarmAmber | #FFFFB238 | Alarm Warning |
| SignalAmber | #FFE3C83B | Uncertain / Tank Caution |

Migrazione: `GaugeBase` (5), `AlarmAnnunciator` (4), `BacklitAlarmIndicator` (5), `SignalQualityIndicator` (5), `InterlockIndicator` (4), `IndustrialScreen` (3), `TankDisplay` (3), `ValveIndicator` (3). Totale 32 riferimenti.

## Sequenza F4 e gate di estensione

| Lotto | Deliverable |
|---|---|
| F4A | Inventario e palette a parità RGB (questo lotto) |
| F4B | [SevenSegmentDisplay](M12F4B_SEVEN_SEGMENT.md): implementato, PASS mirato riferito; Err vs blank/trattini vs OF, segno positivo, migrazione STANDBY su matrice |
| F4C | [Primo confronto DigitalGauge, LinearGauge e DeviationGauge](M12F4C_GAUGE_COMPARISON.md), implementato / validazione aperta |
| F4D | [RadialGauge solo readout esterno](M12F4D_RADIAL_READOUT.md), incluso nel collaudo F4E R1 riferito |
| F4E | [IlluminatedPushButton](M12F4E_PUSHBUTTON_LENS.md), R3 grafica accettata per ora |
| F4F | [F4F1 Tank/Valve](M12F4F1_VESSEL_READOUT.md) [F4F2 Rotary/Slider](M12F4F2_OPERATOR_READOUT.md) e [F4F3](M12F4F3_STATUS_READOUT.md) implementati; R5 utente accettata, [F4F4](M12F4F4_READOUT_REVIEW.md) e [F4F5](M12F4F5_SWITCH_ALARM_READOUT.md) predisposti; prossimo F4F6 |
| F4G1 | [Risorse testuali elementari](M12F4G1_READOUT_RESOURCES.md), implementato |
| F4G2–G3 | Testi composti, contrasto, glifi e gate |

Catture a 96/144/192 DPI con uguali dati, dimensioni e configurazioni, negative/positive, zero, assente, errore, overflow, stati lunghi. Conservare output in artifacts locale; non sostituire PNG storici. Controlli di riferimento: quadrante interno e IndustrialDiagram. Il gate grafico resta aperto.

19 nuovi casi F4A, launcher `scripts\validate-m12f4a.cmd` 348 esecuzioni attese incluse regressioni F3/F2/F1 e palette gauge/tank/screen. Minimo cumulativo storico 1.733 (= 1.714 + 19). Tutti i test preesistenti invariati. I 19 casi F4A sono inclusi nella conferma R2; nessun conteggio effettivo o nuovo gate cumulativo ricevuto.
