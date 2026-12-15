# Roadmap

**Baseline M12F4G2A (renderer R5 protetto; F4G1 R2 PASS riferito) · revisione utente 7×9 approvata graficamente; 1.885/1.885 test Release riportati nel pacchetto ricevuto.** F4E R3 accettazione grafica provvisoria. Prestazioni live e gate package ancora aperti. Minimo cumulativo atteso 1.924; esiti in [registro corrente](VALIDATION_STATUS.md). M0–M11 sono in [cronologia](DEVELOPMENT_HISTORY.md); non promuovere gli ZIP storici.

## Ordine operativo vigente — decisione utente 15/12/2026

M12 è sospeso dopo F4G2A, non annullato né accettato integralmente. La decisione del 15/12 di anticipare i cinque strumenti sostituisce **soltanto** il precedente vincolo «dopo M12H». Tutti gli altri vincoli rimangono. Sequenza: preparazione baseline → M13 → M14 → M15 → M16 → M17 → ripresa M12F4G2B–E, F4G3, F5, G, H → H4 esplicito. Gli ID storici non vengono rinumerati. I controlli nuovi adottano subito le risorse neutre e il contratto grafico R5, senza aprire un lotto di traduzione globale durante lo sviluppo.

| Macro | Obiettivo | Stato / prerequisito |
|---|---|---|
| M12 | Baseline F4G2A | Implementata, gate mirato 52 classi / minimo 1.014 aperto; prima di M13A1 eseguire il launcher e acquisire esito. Nessun gate finale M12H richiesto ora. |
| M13 | CommandConfirmButton | Prossimo, dopo gate baseline |
| M14 | KeySwitch | Dopo gate M13C2 |
| M15 | StackLight | Dopo gate M14C2 |
| M16 | EquipmentIndicator | Dopo gate M15C2 |
| M17 | CrtTerminal | Dopo gate M16C2; micro CRT01–CRT11 |
| M12 (ripresa) | Localizzazione e consolidamento di tutti i controlli | Dopo CRT11; includere M13–M17 nei gate, inventari e catture |
| H4 | Decisione di release | Dopo M12H3B e approvazione esplicita, senza promozione automatica |

## M12 — Consolidamento approvato (13/12/2026), residui sospesi


Riferimenti canonici: [registro M12](M12_AUDIT_DECISIONS.md), [audit originale Claude](M12_AUDIT_CLAUDE_ORIGINAL.md), [registro di collaudo M12A7](M12A_VALIDATION.md).

| Fase | Obiettivo | Incrementi / perimetro |
|---|---|---|
| M12A | Correttezza rappresentazione | A0: prove mirate A9/M2; A1 lampada; A2 soglie radiali; A3 finestra allarme; A4 qualità/interlock; A5 deviazione; A6 disponibilità GaugeBase; A7 gate e controllo grafico |
| M12B | Affidabilità comandi | B1 rotella; B2 normalizzazione; B3 binding e panel allarmi; B4 latched/automazione pulsante; B5 toggle/rocker; B6 pending PID; B7 default/snap; B8 parsing; B9 gate |
| M12C | Contratti grafici | C1 proprietà senza effetto e layout; C2 dial radiale e formati; C3 marquee; C4 sette segmenti; C5 glifi tecnici; C6 placard; C7 soglie Tank; C8 screen; C9 sostituito dal gate M12E5 |
| M12D | TrendChart | D1 decimazione, gap e qualità; D2 autoscale; D3 legenda, clipping e cursore |
| M12E | OscilloscopeDisplay | E1 specifica campionamento e modalità legacy; E2 modello temporale e buffer; E3 trigger; E4 renderer; E5 demo e benchmark eseguiti, gate automatico superato |
| M12F | Infrastruttura comune | F1 clock; F2 macchina allarmi condivisa; F3 metadata (F1–F3 PASS riferito tramite R2); [F4 palette, localizzazione, display e pulsanti](M12F4_INDUSTRIAL90.md); F4A–B PASS riferito, F4C–E R1 collaudo riferito; R2 pulsante aperto; F5 pulizia mirata |
| M12G | Coerenza e accessibilità | G1 diagramma; G2 interazione e incrementi; G3 revisione mirata Industrial90, testi, focus, accessibilità e DPI |
| M12H | Prestazioni e consolidamento | H1 misure comparabili e ottimizzazioni dimostrate; H2 audit API/documentazione e gate cumulativo; H3 collaudo grafico e preparazione H4 storico (decisione release) |

I sottolotti oltre M12A7 sono una scomposizione operativa della roadmap approvata. M12A7 accettato. M12B9 automatico superato. Registrare esiti e PNG reali secondo M12A_VALIDATION.md. Controllo grafico M12B confermato globalmente.

### Dettaglio M12B — sequenza aggiornata dopo accettazione M12A7

| Lotto | Rilievo | Stato / perimetro |
|---|---|---|
| M12B1 | A4 | Implementato; 13 casi superati; grafica M12B approvata globalmente |
| M12B2 | M1 | Implementato; coercizione nativa, 27 casi superati |
| M12B3 | M2, M3 | Contratto host documentato; demo esplicita, 5 regressioni superate; nessuna correzione preventiva M2 |
| M12B4 | M5, B3 | Implementato; stato latched, pressione senza reflow, Title e metadata, 10 casi superati, grafica approvata |
| M12B5 | M6 | Implementato; TryToggle/Click/Command, null UNKNOWN, 34 casi superati, grafica approvata |
| M12B6 | M15 | Implementato; cancellazione GUID, timeout opt-in, 17 casi e smoke consumer superati; grafica M12B approvata globalmente |
| M12B7 | B1 | Implementato; default metadata e stili frazionari, 12 casi superati; grafica M12B approvata globalmente |
| M12B8 | B12 | 48/48 superati dopo R1; grafica M12B approvata globalmente |
| M12B9 | Gate | Gate automatico superato, controllo grafico approvato |

A9: non riprodotto in M12A0 (W01–W04 PASS); nessun lotto di correzione dedicato. Conservare regressioni; riaprire se emerge un difetto. La numerazione M12B è allineata alla sequenza presentata dopo il gate M12A7, senza cambiare il perimetro approvato.

### Regole di avanzamento

- Per ogni lotto: caratterizzare il contratto attuale, definire test di regressione, implementare solo il perimetro, eseguire verifiche disponibili e distinguere test preparati da test realmente passati; consegnare ZIP integrale con unica radice e manifest.
- Per modifiche visive, catture effettive prima/dopo e approvazione utente; non rigenerare evidenze fittizie. Preservare tutte le varianti Industrial90, i 20 DIP di IndustrialKnob e gli alfabeti approvati.
- Non eliminare API legacy o cambiare il default dello slider; eventuali incompatibilità motivate richiedono decisione esplicita. Non indebolire i test. Non aggiungere logica PLC/safety implicita.
- Conservare H1–H4 di consolidamento originario come attività di evidenza e release, non confonderle con i sottolotti M12H: H1 acquisizione originali quando disponibili (non blocca M12); H2 collaudi manuali M9–M11 e regressioni M12; H3 misure prima delle ottimizzazioni e confronto a fine lavori; H4 decisione stabile solo dopo M12, gate ed esplicita approvazione.
- Solo i cinque strumenti M13–M17 sono autorizzati prima della ripresa M12; gli altri candidati ed estensioni rimangono non approvati. Nessuna pubblicazione NuGet o promozione di versione.



## M12F4 — Sequenza operativa Industrial90

| Lotto | Stato / obiettivo |
|---|---|
| F4A | Inventario e palette a parità RGB, implementato / PASS riferito |
| F4B R2 | SevenSegmentDisplay: segno +, Err/OF/blank, niente fallback tipografico, PASS riferito |
| F4C | [Primo confronto DigitalGauge, LinearGauge e DeviationGauge](M12F4C_GAUGE_COMPARISON.md), correzioni R3 e diagnostica R4; incluso nel PASS F4E R1 riferito |
| F4D | [RadialGauge solo lettura esterna](M12F4D_RADIAL_READOUT.md), incluso nel PASS F4E R1 riferito; quadranti interni e RadialGaugeDial protetti |
| F4E | [IlluminatedPushButton](M12F4E_PUSHBUTTON_LENS.md), R3 accettato graficamente per ora; test R3 da recuperare |
| F4F1 | [TankDisplay e ValveIndicator](M12F4F1_VESSEL_READOUT.md), implementati; collaudo aperto |
| F4F2 | [RotaryKnob e IndustrialSlider](M12F4F2_OPERATOR_READOUT.md), comando/feedback separati; collaudo aperto |
| **F4F3 R5** | [Revisione utente 7×9](M12F4F3_STATUS_READOUT.md): nuova baseline grafica; PASS Release riportato; misure live aperte |
| F4F4 | [Verifica conservativa dei cinque strumenti](M12F4F4_READOUT_REVIEW.md) completata staticamente; nessuna modifica produttiva; 5 regressioni incluse nel launcher F4F5 |
| F4F5 | [Stati residui di switch e allarmi](M12F4F5_SWITCH_ALARM_READOUT.md), due template aggiornati; PASS riferito, grafica aperta |
| F4F6 | [Cornice IndustrialScreen](M12F4F6_SCREEN_READOUT.md), soli stati brevi in matrice; renderer grafici protetti; test OK riferiti |
| F4G1 | [Risorse testuali elementari](M12F4G1_READOUT_RESOURCES.md), implementato; R2 corregge il test di visibilità F4F5, PASS riferito 15/12 |
| F4G2 | [F4G2A tank/valvole](M12F4G2A_VESSEL_RESOURCES.md) implementato; B–E da fare secondo piano esecutivo |
| F4G3 | Contrasto, glifi, parità grafica e gate di consolidamento |

Prima di F4C leggere [piano Industrial90](M12F4_INDUSTRIAL90.md), [inventario](M12F4A_INVENTORY_PALETTE.md), [SevenSegmentDisplay](M12F4B_SEVEN_SEGMENT.md). Mantenere scala/barra/soglie, misura e unità; finestre numeriche stabili, stato a matrice dove previsto, segno dello scostamento. Confrontare stessi valori, dimensioni e DPI 96/144/192; Il 14/12 l’utente autorizza il rinvio delle validazioni e la prosecuzione per lotti circoscritti. Nessuna approvazione implicita; mantenere il gate grafico prima del consolidamento. Non trasformare il rinvio in redesign globale.

## Piano esecutivo corrente — macro / meso / micro

Questo piano è la scomposizione operativa della sequenza già approvata; non aggiunge nuovi strumenti né autorizza redesign, deprecazioni o release. Gli ID già usati restano immutati. **Macro** = obiettivo di progetto (M12 consolidamento; M13–M17 nuovi strumenti). **Meso** = fase/lavorazione funzionale (F4G, F5, M12G, M12H; per F4G anche gruppi G2/G3). **Micro** = unità consegnabile con un solo perimetro, test e criterio di uscita. Le lettere finali sono sottolotti, Rn revisioni correttive dello stesso lotto. Le attività micro sono ordinate per dipendenza all’interno di ciascun macro. Le tabelle M12 residue seguenti sono sospese fino a CRT11; eventuali correzioni non saltano i gate. Non usare percentuali di avanzamento inventate. Gli esiti reali sono nel [registro](VALIDATION_STATUS.md); qui indicare separatamente implementazione e accettazione.

| Macro | Meso | Stato / gate di uscita |
|---|---|---|
| M12 | M12A–E | Implementati; gate storici acquisiti, evidenze manuali residue da recuperare in G3/H3 |
| M12 | M12F1–F3, F4A–F4F6 | Implementati, test riferiti; R5 utente protegge le matrici; catture residue aperte |
| M12 | M12F4G | Sospeso dopo A; localizzazione e parità; uscita G3C con gate cumulativo e dossier grafico |
| M12 | M12F5 | Sospeso; pulizia verificata, senza rimozione API/asset necessari |
| M12 | M12G | Sospeso; interazione, accessibilità e coerenza; verifiche manuali dei gesti e dei DPI |
| M12 | M12H | Sospeso; misure, pacchetto consumer, audit finale e accettazione |
| M13–M17 | Cinque strumenti approvati | Precedenza sui residui M12; vedi piano dettagliato seguente; H4 separato |

### M12F4G — Localizzazione e consolidamento (B7)

| Micro | Attività / perimetro | Criterio di uscita | Stato |
|---|---|---|---|
| F4G1 R2 | 22 stati elementari, risorsa neutra e ACK; correzione visibilità | Launcher 51 classi / 1.001 minimi | PASS riferito 15/12, totale non comunicato |
| F4G2A | Tank e valvole: snapshot tipizzati, risorse stato esteso/compatto, qualità | Parità inglese e template a geometria invariata; 13 nuovi casi e launcher cumulativo mirato | Implementato; collaudo aperto |
| F4G2B | PermissivePanel: conteggi strutturati, fase, visibilità, abbreviazioni; InterlockIndicator: stato e conteggio indipendenti da motivo host | Zero/assente distinti; filtro/fase e bypass non alterati; conservare layout standalone/embedded, tutti i conteggi 0–256 | Sospeso fino a CRT11; A da collaudare |
| F4G2C | PidFaceplate: PV/SP/OUT, qualità, modo, richiesta/ACK/timeout, testi di tentativo | Nessuna derivazione di autorizzazione da testo; richieste GUID, pending e parsing numerico invariati | Dopo B |
| F4G2D | Switch, selector, knob, slider e counter: separare stato/numero/feedback/host, inventario etichette residue | Nessun parser inglese nelle nuove letture; preview e feedback separati, overflow e placeholder invariati; proteggere distacco 20 DIP | Dopo C |
| F4G2E | Inventario residuo dei testi fissi, serigrafie, metadata e testi host dell’intero catalogo incluso M13–M17; chiavi/capacità e politica fallback | Tracciabilità completa del perimetro B7; traduzioni non validate non distribuite, nessun cambio cultura live implicito | Dopo D |
| F4G3A | Audit glifi/capacità e parità delle risorse, unità e simboli SI | Nessuna sostituzione ambigua; glifi R5 invariati; test su culture senza satellite e su testi non rappresentabili | Dopo G2E |
| F4G3B | Contrasto e confronto grafico reale, catalogo a 96/144/192 DPI e finestre vincolate | R5 preservata; nessun clipping/overlap, leggibilità e gerarchia; esiti per famiglia e difetti riaperti | Dopo G3A; acquisire Windows |
| F4G3C | Gate automatico cumulativo e package/consumer, riepilogo B7 | `scripts\validate.cmd` exit 0 e totale/log; grafiche approvate oppure difetti ancora espliciti da risolvere prima di chiusura | Dopo G3B |

### M12F5 — Pulizia mirata

| Micro | Attività | Criterio di uscita |
|---|---|---|
| F5A | Inventario helper interni inutilizzati, duplicazioni, stili e asset; includere parser storici F4G2 | Elenco con call site e motivazione; distinguere runtime, API legacy, demo, test ed evidenza |
| F5B | Rimozione esclusivamente di codice/risorse dimostrati inutilizzati; unificazioni con parità | Nessuna API rimossa; test precedenti conservati o sostituiti con copertura equivalente motivata; diff ristretto |
| F5C | Allineare docs, packaging, README visuale e manifest; gate mirato | Nessun collegamento rotto; galleria storica reale conservata, build e test di regressione; nessun output rigenerabile nello ZIP |

### M12G — Coerenza e accessibilità

| Micro | Attività | Criterio di uscita |
|---|---|---|
| G1A | IndustrialDiagram: caratterizzare scroll, zoom, click e drag (M16) | Regressioni su comportamento corrente, riproduzione difetti; nessun restyling |
| G1B | Ctrl+rotella zoom, threshold piattaforma o fallback 4 DIP, invalidazione tooltip | Scroll non consumato dove appropriato, click/drag distinti e tooltip aggiornato; prova desktop |
| G1C | Verifica diagramma a scale/DPI, selezione, cattura e distacco | Gate interazione, comportamento host invariato, niente logica safety |
| G2A | Inventario incrementi e ripetizioni decimali (B13), range/snap, tastiera e rotella | Contratti espliciti per ogni controllo, inclusa modalità slider legacy |
| G2B | Correzioni mirate dei soli difetti riprodotti | Nessun rollover o snap indesiderato, indipendenza richiesta/feedback e coercizione invariata; test ai limiti |
| G2C | Prove reali focus, capture lost, Alt+Tab, interlock, gesti simultanei | Percorsi release senza duplicazioni; log/esiti manuali oltre Headless |
| G3A | Metadata e precedenza host, focus, tastiera, contenuti passivi/attivi | Nomi, ID e help text verificati; nessuna interazione aggiunta ai passivi |
| G3B | Audit Industrial90 per contrasto, DPI e host stretti, recupero difetti grafici documentati | Confronti reali, nessuna modifica preventiva ai controlli approvati; eventuale correzione con approvazione |
| G3C | Consolidamento G1–G3 | Gate automatico + checklist manuale; aperti espliciti, nessuna promozione |

### M12H — Prestazioni e consolidamento finale

| Micro | Attività | Criterio di uscita |
|---|---|---|
| H1A | Definire scenari ripetibili su stesso hardware/runtime/backend; baseline prima di ottimizzare | Ambiente, dataset, DPI, warmup/ripetizioni e metriche registrati; Full HD/4K distinti da raster |
| H1B | Eseguire benchmark modello/raster e live (marquee, clock, grafici, metadata, scope e nuovi controlli/CRT) | CSV/log reali; frame/latency/allocazioni con limiti delle misure espliciti; confronto significativo con baseline |
| H1C | Ottimizzazioni isolate solo se motivate da misure; nuova misura identica | Parità funzionale/grafica; beneficio misurato oppure rollback; niente budget arbitrario imposto |
| H2A | Audit API e contratti consumer, legacy, M13–M17, dipendenze, licenze e XML doc | Diff API e compatibilità documentati; niente rimozione non approvata |
| H2B | Gate cumulativo Release + pack + consumer smoke (`scripts\validate.cmd`) | Exit 0, totale reale >= minimo corrente, warning/errori registrati; manifest e package verificati |
| H2C | Consolidare evidenze, stato, changelog, guida, ZIP pulito | Documentazione canonica coerente, nessun duplicato inutile; ripresa riproducibile |
| H3A | Collaudi grafici/manuali residui C3–F4, M9–M11, M13–M17, Scope Lab e G | Matrice scenario/risultato e PNG reali; confronti Full HD/4K e DPI; nessuna approvazione presunta |
| H3B | Riesame difetti e gate finale M12H | Tutti i blocchi dell’intero catalogo M0–M17 risolti o accettati esplicitamente; accettazione utente prima di H4 |
| H4 storico | Decisione di release separata dal gate M12H | Esplicita approvazione versione/pubblicazione; fino ad allora 1.2.0-dev.1 |

## M13–M17 — Nuovi strumenti: piano macro / meso / micro

Ordine operativo scelto dalla lista approvata. Tutti i micro qui sotto sono da fare; API, bozzetti e parametri sono proposte da validare nel primo micro di ciascun controllo. Meso A = contratto/modello; B = presentazione e comportamento; C = demo e gate. I gate C2 verificano anche le regressioni precedenti, pack e consumer locale; non sono una promozione. Nessun comportamento PLC, safety o autorizzazione implicita. Ogni micro ha un unico perimetro e si chiude con verifiche reali e, se grafico, catture/accettazione. I difetti bloccanti vanno corretti nel lotto corrente. Le attività di localizzazione globale sono differite, ma i nuovi stati usano risorse inglesi neutre, semantica tipizzata e fallback coerente con R5.

### M13 — CommandConfirmButton

| Meso | Micro | Attività | Criterio di uscita |
|---|---|---|---|
| A — contratto | M13A1 | Specifica e bozzetti Industrial90; conferma deliberata, cancellazione e confini host | API/bozzetti approvati; nessun ACK o accettazione processo simulata |
| A | M13A2 | Modello richiesta/conferma; disponibilità, annullamento, scadenza se approvata | Test di transizioni, riarmo, doppio invio, cambi autorizzazione; nessuna emissione senza conferma |
| B — UI | M13B1 | Template e stati visivi, feedback separato dalla pressione | Catture reali dei modi approvati, nessun reflow e resa R5 |
| B | M13B2 | Pointer/tastiera, focus, detach, capture lost e interlock durante conferma | Un'unica richiesta per conferma valida; annullamento sicuro e test lifecycle |
| C — gate | M13C1 | Demo, esempi MVVM, metadata, XML doc e screenshot | Scenari positivo/negativo e host ack separato; catalogo e accessibilità |
| C | M13C2 | Gate regressioni, package/consumer, accettazione grafica | Esiti e log registrati; nessuna regressione nota bloccante; prossimo M14A1 |

### M14 — KeySwitch

| Meso | Micro | Attività | Criterio di uscita |
|---|---|---|---|
| A — contratto | M14A1 | Specifica, posizioni, modalità di richiesta e bozzetti; chiave e abilitazioni host | API/bozzetti approvati; chiave rappresentata non equivale ad autenticazione |
| A | M14A2 | Modello posizioni/limiti/permessi e feedback indipendente | Test posizioni valide/non valide, rifiuto, cambi host, nessuna scrittura implicita |
| B — UI | M14B1 | Renderer chiave, legenda e stato elettronico | Geometria, contrasto, DPI e posizioni verificati visivamente |
| B | M14B2 | Gesti, focus, interlock, tastiera e lifecycle | Nessun comando non autorizzato o duplicato; test di fine corsa e detach |
| C — gate | M14C1 | Demo multi-posizione, metadata, XML doc e screenshot | Scenari richiesta/rifiuto/feedback indipendenti riproducibili |
| C | M14C2 | Gate regressioni, package/consumer e accettazione | Esiti reali, nessuna regressione bloccante; prossimo M15A1 |

### M15 — StackLight

| Meso | Micro | Attività | Criterio di uscita |
|---|---|---|---|
| A — contratto | M15A1 | Specifica moduli, ordine, colori, stati ottici, orientamento e bozzetti | API e forme approvate; stati provengono dall'host, nessuna logica safety |
| A | M15A2 | Modello moduli e validazione della collezione; aggiornamenti, stati sconosciuti | Test di ordine, variazione numero moduli, stati e qualità; limiti espliciti |
| B — UI | M15B1 | Renderer torretta, lenti, separatori e base | Catture spento/acceso/varianti e DPI; riuso palette/lenti approvate |
| B | M15B2 | Animazioni opt-in e lifecycle; usare clock comune se necessario | Nessun timer per stato statico o detached; indipendenza dei moduli e contrasto |
| C — gate | M15C1 | Demo, legenda accessibile non basata solo sul colore, XML doc e screenshot | Scenari multipli e nome/stato dei moduli disponibili |
| C | M15C2 | Gate regressioni, package/consumer e accettazione | Esiti reali, nessuna regressione bloccante; prossimo M16A1 |

### M16 — EquipmentIndicator

| Meso | Micro | Attività | Criterio di uscita |
|---|---|---|---|
| A — contratto | M16A1 | Specifica indicatori passivi motore/pompa/ventilatore, stato e qualità; bozzetti | API/forme approvate; nessun comando o deduzione automatica del processo |
| A | M16A2 | Modello stato discreto e qualità, fallback per dati mancanti | Test zero/assente, guasto, sconosciuto, stato e qualità indipendenti |
| B — UI | M16B1 | Renderer delle tre famiglie, serigrafie e letture | Catture per famiglia/stato, leggibilità anche senza colore; proporzioni R5 |
| B | M16B2 | Aggiornamenti host e animazione opzionale solo se approvata | Controllo passivo; risorse e clock arrestati quando non necessari |
| C — gate | M16C1 | Demo HMI, esempi, metadata, XML doc e screenshot | Scenari indipendenti riproducibili; integrazione catalogo |
| C | M16C2 | Gate regressioni, package/consumer e accettazione | Esiti reali, nessuna regressione bloccante; prossimo CRT01 |

### M17 — CrtTerminal

Il [piano CRT01–CRT11](CRT_TERMINAL_PLAN.md) resta canonico per i micro (nessuna rinumerazione). Meso e dipendenze:

| Meso | Micro | Perimetro / gate |
|---|---|---|
| M17A — contratto e buffer | CRT01, CRT02 | Specifica/bozzetti/API approvati; buffer testuale limitato e test di scrittura/wrap/reset |
| M17B — rendering base | CRT03, CRT04, CRT05 | Font con licenza, 640×480 e cornice 4:3; prototipo shader isolato, fallback e misure |
| M17C — effetti e interazione | CRT06, CRT07, CRT08, CRT09 | Curvatura e scanline, fosfori, bloom e disturbi opzionali, cursore/typewriter/input se approvati; no glitch o persistenza |
| M17D — qualità e gate | CRT10, CRT11 | Fallback, accessibilità, lifecycle e disposal, demo/catture, benchmark, gate cumulativo e consumer, accettazione |

Dopo CRT11 riprendere M12F4G2B; F4G2E include anche i nuovi controlli. F4G3, F5, G e H coprono l'intero catalogo, non soltanto M0–M12. Aggiornare minimo cumulativo atteso in base ai nuovi casi senza inventare esiti. La decisione di release H4 resta distinta. CircularBargraph, CompassDisplay, SixteenSegmentDisplay e gli altri candidati restano non approvati.

### Aggiornamento README e galleria — preparazione prima di M13

README resta un abstract visuale con Catalog, i 14 controlli richiesti e Scope Lab. Il refresh usa il renderer Avalonia reale (`scripts\refresh-readme.cmd`, vedi [DEMO_CATALOG.md](DEMO_CATALOG.md)); cattura in staging e sostituzione solo dopo verifica visuale. Refresh iniziale completato il 15/12/2026: 47 PNG reali importati, 16 nel README; provenienza in DEMO_CATALOG.md. Le otto immagini di famiglia fuori dalla galleria restano storiche. Non è un gate M12H, non modifica la libreria e non sostituisce il collaudo grafico. Ripetere dopo nuovi controlli e a fine M12H.

### Regole di tracciamento per ogni micro

Registrare ID, obiettivo, prerequisito, file/contratti toccati e protetti, criteri di uscita, verifiche realmente eseguite, esito automatico, esito visuale, decisioni/residui e prossimo ID. Il report di esecuzione sta nel registro/dossier, non duplicato qui. Stati ammessi: da fare; implementato/da collaudare; PASS riferito; PASS con evidenza; accettato graficamente; bloccato; superato. Un PASS mirato non è il gate cumulativo e un manifest integro non è una compilazione. Se un micro fallisce, Rn del medesimo ID prima di passare al successivo. Nessuna espansione implicita di perimetro.
