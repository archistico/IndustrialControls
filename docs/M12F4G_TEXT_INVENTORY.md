# M12F4G2E — Inventario testuale M0–M17

15/12/2026, baseline G2D. Lotto di inventario, non traduzione e non modifica del runtime. La [roadmap](ROADMAP.md) e il [registro](VALIDATION_STATUS.md) restano le fonti della sequenza e degli esiti. Riferimento risorse: [G1](M12F4G1_READOUT_RESOURCES.md).

## Perimetro e riproducibilità

Il [registro tabulare TSV](M12F4G_TEXT_INVENTORY.tsv) contiene 3.192 righe dati: 189 file di ambito, 216 chiavi RESX neutre e 2.787 righe sorgente candidate (C#/AXAML). Comprende la libreria completa, inclusi Diagrams, Controls/Crt e temi; esclude demo, test, benchmark e documentazione, che non sono superfici della libreria distribuita. Le righe tecniche e i commenti sono mantenuti deliberatamente per non nascondere candidati. Le categorie sono instradamenti di revisione, non conteggi di traduzioni. `source` e `line` identificano la riga (0 indica file o chiave RESX); `resource_key` identifica la risorsa. Il campo finale conserva il testo o la riga sorgente e, per le risorse, indica la capacità nota per famiglia o richiede verifica al consumer.

Il controllo indipendente `python tests/reference/check-localization-inventory.py` rigenera in memoria il registro e verifica la corrispondenza byte per byte; è incluso automaticamente in `scripts/validate.cmd reference`. Dopo una modifica, revisionare il diff e aggiornare esplicitamente con `--write`. Non introdurre Python come prerequisito del gate .NET Windows. La scansione è lessicale per righe con virgolette (e Value AXAML), non analisi Roslyn: non dimostra l'uso effettivo, non trova automaticamente ogni testo derivato da enum, concatenazioni, char, binding o proprietà host. Le decisioni semantiche sottostanti completano la scansione per famiglie; non dichiarano ogni singola stringa già traducibile o ogni percorso dinamico provato.

## Classificazione e politica

| Classe | Politica | Esempi |
|---|---|---|
| Stato/diagnostica generati | Chiavi neutre per stato tipizzato; futura localizzazione solo dopo test delle capacità e dei fallback | `Gauge.*`, `Pid.Reading.*`, `Operator.*` |
| Azioni e istruzioni UI | Candidate a risorse distinte da stati, mai ricavate dal testo dei pulsanti; conservare testo inglese e azioni correnti fino al lotto autorizzato | SET, REQUEST PARTIAL RESET, REQ SP, REMOVE KEY |
| Serigrafia e simboli | Identità grafica Industrial90 protetta; revisione individuale, nessuna sostituzione globale | PV, SP, OUT, PID, NEG/POS, frecce, CRT-640, 640 x 480 / 4:3 |
| Contenuto host e default configurabili | Conservare proprietà, valori espliciti, unità, etichette, motivi e contenuto senza traduzione automatica; i default pubblici hanno anche rilevanza di compatibilità | Title, Label, Unit, Source, InterlockReason, configurazioni posizioni e moduli |
| Metadata assistivi | Nomi e help text generati candidati a localizzazione; AutomationId, PART_*, chiavi, simboli e precedenze host non traducibili | Increase digit, Requested setpoint, AutomationId |
| Codici tecnici, serializzazione, formato e diagnostica sviluppatore | Esclusi dal catalogo UI; eventuale messaggio visualizzato dall'host rimane responsabilità del chiamante | Err, OF, G6/F/G17, nomi parti, eccezioni, chiavi enum/JSON |

## Revisione per famiglia

| Superficie (sorgenti Controls/ salvo indicazione) | Inventario residuo e decisione |
|---|---|
| IndustrialPanel, InstrumentBezel, EngravedLabel, IndustrialLamp, IlluminatedPushButton | Titoli, sottotitoli, label, content e testo secondario sono host; eventuali default e metadata generati da rivedere senza cambiare la serigrafia o la lente. |
| SafetyPlacard, BoltedDataPlate | Testi di targa e sicurezza host, default `WARNING` da conservare. Non tradurre automaticamente targhe o pittogrammi. |
| IndustrialDiagram e Diagrams | Testi/nodi/connessioni e AlarmText host; `ACK`/`UNACK` in IndustrialDiagram.Input e PID in Symbols distinti da chiavi/ID/serializzazione. Didascalie assistive da rivedere in G3/G. |
| LedMatrixDisplay, LedMarqueeDisplay | Contenuto host, non risorse di stato. Nessuna traslitterazione o mutazione del testo o del font; verificare supporto e fallback dei consumer. |
| SevenSegmentDisplay, GaugeBase, DigitalGauge, RadialGauge, LinearGauge, DeviationGauge | Risorse Gauge; formati/codici Err/OF e unità invarianti. DeviationGaugeDial: ZERO OUTSIDE SCALE, INVALID SCALE, NO DATA candidati diagnostici; SETPOINT, NEG/POS serigrafia. Template NO DATA fisso. |
| AlarmAnnunciator, AlarmAnnunciatorPanel, BacklitAlarmIndicator, AlarmIndicatorPanel, SignalQualityIndicator | Alarm/Quality risorse; titoli SIGNAL/ALARM INDICATOR PANEL configurabili. `Quality ...; source ...` in SignalQualityIndicator: metadata da separare da Source host. ACK/RESET e semantica RETURNED conservati. |
| TankDisplay, ValveIndicator, LevelMeter | Risorse Tank, Valve, ValvePosition, Level, Quality; titoli, unità, canali host. LevelMeterDial: NO CHANNELS diagnostica non centralizzata. |
| InterlockIndicator, PermissivePanel, PermissiveDetailPanel | G2B stato/conteggi tipizzati; ragioni, etichette condizioni e titoli host. Verificare composizione e capacità delle tre righe, senza reintrodurre parsing. |
| IndustrialSwitch, IndustrialToggleSwitch, IndustrialRockerSwitch, SpringReturnSwitch, SelectorSwitch | G2D risorse Operator, posizioni configurabili host, metadata e default preservati. Nomi parti e posizione effettiva non dipendono da traduzione. |
| RotaryKnob, IndustrialKnob, IndustrialSlider | G2D risorse Operator/Knob/Slider; PV/SP numerici indipendenti, serigrafia e template SP / HOST FEEDBACK, INTERLOCKED, SET residui. Host Unit e ragioni non riscritti. |
| ThumbwheelSwitch, CounterDisplay | Stati centralizzati G2D; LOCAL VALUE, APPLY, CANCEL, REQUEST PARTIAL RESET nel tema; Change sign / Increase digit / Decrease digit in ThumbwheelSwitch assistivi. Simboli ±/▲/▼ e precisione decimal invariati. |
| PidFaceplate | G2C risorse Pid; PV/SP/OUT serigrafie. OPERATOR REQUESTS / HOST ACK, REQ MAN/AUTO/CAS/SP/OUT, due placeholder, nomi accessibili e tooltip numerici in tema: candidati UI/metadata, non cambiare parser né feedback. |
| TrendChart, StripChartRecorder, OscilloscopeDisplay, TimeSeriesControlBase | NO DATA, NO VISIBLE CHANNELS, RUN/PAUSE, stati scope (CONFIG INVALID, SINGLE HOLD, FREE RUN, BUFFER INSUFFICIENT, QUALITY BLOCKED, FILLING, NO TIMEBASE), testi di assi/cursori; numeri, ms/div, canali host invarianti. Risorse dedicate future, senza cambiare campioni o clock. |
| BitFieldIndicator, StateTimeline, AnalysisChart | Titoli configurabili STATUS WORD, STATE RECORDER, PROCESS SIGNAL ANALYZER; bit/state/channel label host. NO CHANNELS, MIXED/BAD/GAP, NO SAMPLES/NO USABLE SAMPLES/NO OVERVIEW DATA/SCALE candidati diagnostici; legenda e assi da valutare senza ridisegno. |
| IndustrialScreen | ONLINE/OFFLINE automatici e metadata, contratto legacy sotto; titolo e status esplicito host, fallback testuale preservato. |
| M13 CommandConfirmButton/Face | Confirmation risorse; ARM/EXECUTE/CANCEL nel template e metadata di CommandConfirmFace. Titolo e motivo host; azioni identificate da parti, non etichette. |
| M14 KeySwitch/Face/Model | KeySwitch risorse; REMOVE KEY template e metadata, posizioni LOCAL/REMOTE configurabili. Non tradurre configurazioni host né cambiare permessi di rimozione. |
| M15 StackLight/Face/Model | StackLight risorse; MODULE 1 default configurabile, indice e label host; nessuna modifica alle lenti o alla loro animazione. |
| M16 EquipmentIndicator/Face/Model | Equipment risorse; SPEED, STATE, STATE QUALITY, SPEED QUALITY in EquipmentFace serigrafia/etichette candidate, unità e feedback host. |
| M17 Controls/Crt | CRT-640 / INDUSTRIAL90 (default titolo), DIAGNOSTIC TERMINAL e 640 x 480 / 4:3 (CrtFace) serigrafie; buffer, input, bordi Unicode, caratteri e messaggi host non tradurre. Eccezioni API non UI. |

## Capacità e fallback da verificare in G3A

| Consumer | Capacità logica in celle / comportamento attuale |
|---|---|
| ReadoutStrings.Gauge / Quality / Alarm / Level | 12 / 11 / 14 / 13 |
| Tank / Valve / ValvePosition | 14 / 7 / 12 compact, 20 full |
| Confirmation / KeySwitch / StackLight / Equipment | 11 per stato |
| PermissiveReadoutPresentation | summary 22, dettagli 16 / 16 / 12; fallback testo completo se le righe non entrano |
| Interlock e mantenuti | stato 11 o 16 secondo binding; conteggio 18, ragione 40; fallback TextBlock |
| PidReadoutStrings | reading 13 (Overflow 8, Uncertain 9), summary 14, outcome 13; composizioni da verificare per intero |
| IndustrialKnobPresentation / CounterDisplayModel | diagnostica 11 / 12 (non il valore numerico) |
| IndustrialScreen | 7, solo testo uppercase rappresentabile e larghezza almeno 360 DIP; altrimenti testo ordinario |

`Caption` restituisce il neutro se la traduzione non è rappresentabile o non entra; `Text` verifica presenza/non vuoto, non la capacità. Le righe composte e i singoli template possono avere vincoli ulteriori: G3A verifica l'intero consumer e G3B misura il layout reale. Il fallback host deve conservare il testo originale, non sostituirlo con `?` o troncarlo arbitrariamente. Nessuna cultura live né satellite consegnato; non cambiare glifi, formati numerici invarianti o simboli SI.

## Dipendenze testuali e rischi espliciti

| Riferimento | Rischio / seguito |
|---|---|
| `IndustrialScreen.RefreshState` | `StatusText == "ONLINE"` è il sentinel legacy pubblico, segue IsOnline. Non localizzare il sentinel. Se si introduce una nuova risorsa di presentazione, preservare esattamente il contratto di input e il fallback; testare ONLINE, OFFLINE esplicito, case differente e host custom. Nessun fix in E. |
| `ThemeConverters.ScreenStatusConverter` | Maiuscole invarianti, 7 celle e larghezza 360 DIP governano il percorso matrix/testo; test culture e fallback in G3A. |
| `OperatorReadoutPresentation.RotaryNumber`, `SevenSegmentModel`, `CounterDrumDial` | Placeholder e codici numerici convenzionali (`—`, Err, OF, punto) fanno parte del contratto numerico: non trattarli come traduzioni. |
| `VesselReadoutPresentation`, `StatusReadoutPresentation.Detail*`, `OperatorReadoutPresentation.FeedbackNumber` | Parser inglesi storici conservati per regressione. Template produttivi G2A/B/D usano dati tipizzati; verificare callsite prima di qualsiasi rimozione in F5, non cancellarli in E. |
| `IndustrialAutomationMetadata` | ID generato dal nome normalizzato: tradurre il nome può cambiare ID derivato. Non localizzare ID espliciti; preservare precedenze di stile/binding, nomi host e stabilità del contratto; raccomandare ID host persistenti. Audit G3/G. |
| `ReadoutStrings.Caption`, `AlarmDescription`, `ReadoutStrings.Text` | Limiti e politiche fallback diversi; verificare chiavi dinamiche, enum invalidi, padding, risorsa assente e testo non rappresentabile in G3A. |

## Esito e uscita

Inventario e snapshot verificati staticamente; nessun nuovo test .NET, nessuna variazione al codice produttivo, API, temi, demo, font, screenshot, benchmark o risorse. 216 chiavi neutre; nessun satellite. Non è un audit semantico automatico di ogni ramo, non dimostra parità grafica. I residui sono classificati per famiglia, con revisione dei singoli candidati e dei consumer durante G3A/G3B/G e pulizia dei soli adattatori dimostrati inutilizzati in F5. G3A e G3B predisposti; accettazione B7 solo dopo G3C e relativi collaudi. F5 include l'audit sistematico delle risorse grafiche statiche mutabili M0–M17.


## G3A — Audit glifi, capacità e fallback

Baseline G2E, 543/543 hash e CRC verificati. Nessun cambiamento produttivo o satellite distribuito. `tests/reference/check-matrix-resource-reference.py` legge le maschere canoniche e il RESX reale; verifica 98 maschere distinte da 35 bit, 216 chiavi non vuote, 110 didascalie con limite esplicito, 10 riepiloghi permissivi composti (22 celle), composizioni PID fino a 25 celle e casi di alias/fallback. Il test statico non implementa l'intera semantica Unicode .NET. La matrice dei limiti è replicata nelle regressioni CLR; modificare i due controlli insieme dopo revisione.

| Riscontro | Decisione |
|---|---|
| `mA`/`MA`, `kW`/`KW`, `m³/h`/`M³/H` | Maschere distinte, preservate. |
| `pA`/`PA`, `Pa`/`PA`, `Hz`/`HZ` | Alias di maiuscole già presenti; `Fits` verifica rappresentabilità e capacità, non equivalenza semantica. Non certificare supporto SI completo. Usare testo ordinario per unità in cui la distinzione è indispensabile; eventuale estensione del font solo con approvazione. Nessuna sostituzione automatica del testo host. |
| `μ`/`µ`, `−`/`-` | Alias intenzionali documentati. |
| `位置`, emoji, accento combinante, tab/newline | Non ammessi da `StatusReadoutPresentation.Fits`; il display matrix standalone ha invece il proprio contratto di glifo `?`/spazio. Non confondere i due percorsi. |
| ValvePosition.Uncertain / Mismatch | 18/17 celle nel testo esteso (limite 20); il percorso compatto usa Quality.Uncertain / CompactMismatch, non la didascalia lunga. |
| IndustrialScreen | 7 celle, maiuscole invarianti, larghezza finita >=360 DIP; convertitori complementari. Sentinel ONLINE invariato. |
| Permissive | Riepilogo composto ricade sul neutro; dettagli usano `Fits` sulle tre righe, fallback ordinario. G2B conserva i conteggi. |
| PID | Stati singoli e suffisso UNCERTAIN verificati logicamente; 25 celle non equivalgono a una garanzia di spazio fisico. |
| Risorse | Nessun satellite installato/distribuito. I cinque test culturali predisposti coprono tutte le chiavi e i limiti, non simulano traduzioni inadatte. `Caption` restituisce il neutro per traduzione vuota, non rappresentabile o troppo lunga; `Text` controlla solo non vuoto. `AlarmDescription` ha fallback per null, non per stringa vuota: da verificare prima di introdurre satelliti. Nessuna traduzione implicita di unità, motivi o metadata host. |

34 casi .NET predisposti in `M12F4G3AMatrixResourceAuditTests`: 5 culture senza satellite, chiave mancante, 12 casi fit/padding, 8 confronti maschere, 8 casi convertitori screen (due culture). Mantengono le regressioni precedenti. Il ramo di satellite presente ma inadatto non è eseguito; richiederà fixture di risorse isolate prima di distribuire una traduzione, non un satellite nella libreria produttiva. Nessun nuovo PASS .NET o test visivo. G3B: contrasto e catture reali 96/144/192 DPI, clipping e fallback fisico; G3C: gate e accettazione B7. Le ambiguità SI e le etichette residue restano esplicite; non dichiarare localizzazione completa.


## G3B — Contrasto, layout e DPI

Audit statico eseguito; acquisizione reale predisposta, non eseguita. Nessuna variazione alla libreria, alla palette, ai font, ai template o ai PNG storici. Il riferimento `tests/reference/check-industrial90-contrast.py` legge i colori opachi effettivi e usa luminanza relativa sRGB. I rapporti sono teorici, non misure dei pixel del controllo. 4,5:1 è una soglia di screening scelta per testo ordinario, non un criterio universale di accettazione per lampade, marcature, scale o segmenti. GlassColor traslucido, gradienti, dimming, risorse host, stato off e compositing richiedono l'effettivo backing.

| Coppia | Rapporto | Riscontro |
|---|---:|---|
| Text / PanelDark | 11,24 | Header IndustrialPanel |
| MutedText / PanelDark | 6,16 | Subtitle IndustrialPanel |
| Text / Panel | 7,18 | Candidato, verificare backing |
| MutedText / Panel | 3,93 | Candidato da rivedere |
| Text / PanelLight | 4,14 | Candidato da rivedere |
| MutedText / PanelLight | 2,27 | Candidato da rivedere |
| MutedText / LabelBlack | 8,16 | SecondaryCaption IlluminatedPushButton |
| Text / Recess | 14,81 | Candidato per finestre scure |

Gli otto colori di stato sono confrontati con Recess (4,57–13,40); sono campioni, non verdetti sul contrasto delle lampade. Non cambiare significato/colore e non dedurre la qualità dal colore soltanto.

### Acquisizione G3B

La demo riutilizza il percorso `RenderControls` con l'opzione diagnostica `--audit-catalog OUTPUT WIDTH HEIGHT DPI`. Non altera il percorso fullscreen normale. Usa il catalogo reale, senza introdurre nuovi controlli, e registra 35 pagine, 34 delle quali con ScrollViewer diretto. Per ogni configurazione sono attesi 35 PNG viewport e 34 PNG contenuto scrollabile (69; 414 in sei configurazioni). Dimensioni nominali 1520×980 e 1180×760 DIP (default e minimi dichiarati della finestra); densità raster 96/144/192 DPI tramite SaveScreenshot esistente, non DPI effettivi del monitor. Ogni configurazione è un processo distinto. `pages.tsv` registra intestazione, file, dimensione effettiva del target, pixel, dimensione client e RenderScaling reale; `parts.tsv` registra bounds e DesiredSize di TextBlock, LedMatrixDial, SevenSegmentDial e target con Tag visibili, con posizione relativa al contenuto e testo ove disponibile. Le coordinate non costituiscono un algoritmo di clipping: scroll, sovrapposizioni volute, trasformazioni, virtualizzazione e custom rendering richiedono esame visivo. Non si presume che Windows conceda le dimensioni nominali. Non tutti gli stati interattivi o le righe virtualizzate sono catturati.

Il gate `scripts/validate.cmd` richiama tutte e sei le configurazioni dopo i gate esistenti, controlla il set atteso derivato da AXAML, le intestazioni, la densità richiesta, i PNG decodificabili, le dimensioni dichiarate e i riferimenti dei record. Le catture rimangono in `artifacts/crt11-consolidation/<run>/industrial90-audit/`, incluse nel manifest delle evidenze. Per una singola acquisizione senza gate completo: `scripts\run.cmd --audit-catalog artifacts/g3b-1180-96 1180 760 96`. Usare un output nuovo. Nessun launcher nuovo. Il confronto con PNG R5/FIX1 è manuale e significativo solo a parità di contenuto/scala; non applicare una soglia pixel globale.

### Checklist di revisione (tutte aperte)

| Famiglia | Elementi da controllare nelle catture e prove live |
|---|---|
| Diagram / Foundation / Static | Sinottico invariato; titoli, targhe, serigrafie, legenda su fondo reale; bordi, viti, contrasto e leggibilità a finestra minima |
| Lamps & LED | Ghiera e lente invariati; on/off, pressione, lampade indipendenti; matrix/marquee, segmenti, unità, overflow, celle iniziali vuote e tamburi; margini 7×9 |
| Diagnostics | Bit field, permissivi (conteggi, tre righe, fallback, bypass), PID PV/SP/OUT e richieste; EquipmentIndicator e CRT Fast/vignette, scroll e fallback |
| Gauges | Radial interno invariato, margini Digital/Linear/Deviation, segno, dato assente, unità, Tank/Valve/Level, qualità separata |
| Operator controls | Knob 20 DIP, PV/preview/SET indipendenti, slider raw fuori scala, selector/switch, thumbwheel, interlock; CommandConfirmButton/KeySwitch e didascalie host lunghe |
| Trends & screens | Plot e assi non tagliati, status IndustrialScreen fallback, oscilloscope, recorder, timeline, analysis; host stretto e scroll |
| Alarm indicators | BacklitAlarmIndicator su backing reale; priorità e ACK indipendenti, titolo, stato off e diciture lunghe |

Per ogni famiglia annotare scenario, dimensione effettiva, scala monitor, file e difetto o accettazione. Provare esplicitamente Windows a 100/150/200% e passaggio tra monitor, anche con testo lungo/non rappresentabile e stati zero/assente/negativo/overflow; verificare scroll, clipping, overlap, contrasto e gerarchia. La densità raster non sostituisce tali prove. Confrontare anche le catture specialistiche già previste dal gate M13–M17. Ogni difetto riprodotto riapre G3B con correzione circoscritta; nessuna riprogettazione preventiva. G3C predisporrà il consolidamento, non chiuderà B7 senza esiti reali.

## G3C — Consolidamento e debito B7

Consolidamento predisposto senza dichiarare accettato B7. I sorgenti C#/AXAML/RESX, test .NET, demo, font, screenshot e benchmark sono invariati rispetto a G3B. Non si introduce alcuna traduzione o correzione grafica preventiva.

Il gate completo `scripts\validate.cmd` richiama ora anche la stessa suite Python di `scripts\validate.cmd reference` (Python 3 disponibile come `python`), prima della pipeline .NET. I controlli sono scoperti in `tests/reference/check-*.py`, ordinati, con minimo dieci; `-E -B` evita ottimizzazioni da variabili Python e cache bytecode. Ogni errore interrompe il gate, con log in `reference/` e riepilogo solo a suite completa. Gli esiti Python non incrementano i conteggi .NET. Le modalità tests/package/matrix conservano i perimetri distinti.

Dopo l'acquisizione G3B il gate produce `industrial90-audit/review.tsv`: 210 righe attese (una per viewport, con riferimento al contenuto completo quando presente). Dimensioni reali, scala monitor e densità raster sono registrate separatamente. Contrasto, clipping/overlap, gerarchia, glifi/fallback e parità sono tutti inizializzati OPEN. M12G3B aggiunge focus, raggiungibilità, host stretto e stato indipendente dal colore (criteri live OPEN, vedi [ACCESSIBILITY.md](ACCESSIBILITY.md#m12g3b--focus-leggibilità-e-host-vincolati)); le catture a riposo non sostituiscono le prove desktop. Il file è un indice di revisione, non un test visivo automatico. Conservare il file originale nel manifest delle evidenze e annotare gli esiti in una copia, con revisore, note e difetti riproducibili; il gate non importa automaticamente screenshot né approva le immagini.

| Debito | Condizione di chiusura |
|---|---|
| C1 matrix | 72 misure e 24 PNG, log/hash, confronto a parità di contenuto; prove live distinte |
| B7 automatico | Gate completo exit 0, log MTP con minimo 2.721, 83 classi/minimo 1.817, nessun fail/skip, package e consumer, reference |
| B7 grafico | 414 PNG attesi, revisione per pagina/configurazione, difetti risolti e approvazione esplicita; prove a DPI reali e resize |
| Limiti di localizzazione | Aliasing SI documentato, risorse host e sentinella ONLINE preservate; fixture satellite inadatto prima di distribuire traduzioni; residui accessibili in G |
| Galleria M13–M17 | Cinque catture live autentiche da approvare/importare e gate registered-source |

Proseguire F5A senza attendere la disponibilità dell'utente per il collaudo; nessuna chiusura implicita di B7 né promozione prima di H4. I minimi e gli esiti effettivi hanno sede in [VALIDATION_STATUS.md](VALIDATION_STATUS.md).
