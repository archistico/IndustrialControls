# Roadmap

L4 · 22/12/2026. Corretto il bordo sinistro di TrendChart e StripChartRecorder. Aggiunta la modalità [StepHold per segnali registrati a variazione](CONTROL_GUIDE.md#trendchart). Build Release senza avvisi o errori e 2.948 test superati, inclusi 10 in TrendWindowBoundaryTests. Resta la verifica visiva sul display di destinazione.

M20A1–A2 · 22/12/2026. L9 corretto. [Inventario](M12F4G_TEXT_INVENTORY.md) aggiornato e [catalogo italiano](CONTROL_GUIDE.md#lingua-degli-stati) con 223 chiavi. Build Release senza avvisi o errori, 2.938 test superati con base inglese e prove multilingue dedicate. Verificati 110 testi con capacità definita e presenza del satellite italiano nel pacchetto locale. Restano aperte la revisione visiva, le stringhe esterne al catalogo e la guida dimensionale M20B2.

M21A1–A2 anticipati · 22/12/2026. L3 corretto nella libreria per BacklitAlarmIndicator e AlarmAnnunciator. [Istantanee e richieste](PUBLIC_API.md#alarmannunciator) disponibili anche con binding. Build Release senza avvisi o errori e 2.932 test superati su Windows, inclusi 8 in HostAlarmTests. Restano aperte la prova S2 nel simulatore e l’integrazione M21B–C.

M19A3 R5 · 22/12/2026. Corretto L5. Il terminale CRT permette di consultare lo storico anche in sola lettura. Build Release senza avvisi o errori e 2.924 test superati su Windows, inclusi 5 in CrtScrollbackTests.

M19A3 R4 · 22/12/2026. Corretto L6 con la tavolozza comune degli allarmi e quattro contorni nel sinottico. Build Release senza avvisi o errori e 2.919 test superati su Windows, inclusi 5 in AlarmPaletteTests. Resta da controllare la leggibilità dei simboli sul display di destinazione ai diversi livelli di zoom.

M19A3 R3 · 22/12/2026. Corretti L1, L2, L7 e L8. Suite Release su Windows superata con 2.914 casi, inclusi 13 in OperatorAuditTests. Restano da verificare su dispositivo fisico il touch e la resa del tooltip. M12H1B rimane aperto.

M12H1B4 FIX1 · 18/12/2026. L’utente riferisce 23 test H1 completati e 17/17 controlli Python superati su B4. Il comando quick si è fermato sull’alias Microsoft Store prima della raccolta. FIX1 condivide la ricerca di Python fra validazione e benchmark. Verifiche locali 17/17 e avvio Python isolato superati. Riprova Windows aperta con `.\scripts\run.cmd h1-charts check` e `.\scripts\run.cmd h1-charts quick`. [Dettagli](PERFORMANCE.md). Nessuna modifica C# o XAML. Minimi attesi 92 classi, 1.981 mirati e 2.885 cumulativi. Prossimo sviluppo L05.

M19A3 R2 · 17/12/2026. Pulsanti compatti da 56 DIP con bordo smussato, tre rilievi e corsa di 3 DIP. Revisione da compilare e verificare visivamente. M12H1B rimane aperto. [Guida](CONTROL_GUIDE.md#illuminatedpushbutton). Otto casi CompactPushButtonTests predisposti.

**M12H1B in corso, 16/12/2026.** [Prime misure diagnostiche M01–M03 e strumenti L00/L08](PERFORMANCE.md). Minimi storici M19A3 · 92 classi, 1.964 mirati e 2.868 cumulativi. I 2.850 PASS documentati precedono le ultime modifiche. Proseguire con M04–M05, R01–R05 e W01, aggiungere L05–L07 e acquisire sul banco controllato. H1C richiede risultati riproducibili.

**CRT11 FIX1 — baseline di sviluppo validata dall’utente il 15/12/2026.** Test PASS e visivo OK riferiti; minimo cumulativo atteso 2.844, 89 classi / 1.940 mirati. Nessun nuovo totale numerico; gate completo documentato e H4 distinti. Esiti nel [registro corrente](VALIDATION_STATUS.md).

I launcher citati nelle righe dei lotti precedenti sono riferimenti storici: dopo C1 usare `scripts/validate.cmd` e `scripts/run.cmd` secondo [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md#comandi-operativi-e-politica-degli-script-15122026). Le soglie storiche non sono trasferite come esiti del nuovo gate.

## Estensione proposta dopo il consolidamento M12

[Roadmap applicativa M18–M24](IndustrialControls_Roadmap_M18-M24.md) · HeatingPlantSim, interventi I01–I22, prove di integrazione e compatibilità Industrial90. Il prossimo passo è M12H1B. La proposta non modifica i gate aperti né la decisione separata di release.

## Ordine operativo vigente — decisione utente 15/12/2026

M12 riprende da H1B; M12G3C consolidato staticamente, accettazione G aperta; M12G3B focus/layout statico completato, confronto live aperto; M12G3A audit statico completato, UIA aperta; F5B1/B2 implementati, collaudo differito; F5A audit statico [inventario](M12F5_GRAPHICS_INVENTORY.md) completato; F4G3C consolidamento predisposto, B7 aperto; F4G3B audit statico contrasto e catture predisposte, evidenze aperte; F4G3A audit statico e regressioni predisposte; F4G2B/C/D implementati e [F4G2E inventario](M12F4G_TEXT_INVENTORY.md) completato staticamente, benchmark C1 differito su indicazione utente; non è accettato integralmente. La decisione del 15/12 di anticipare i cinque strumenti sostituisce **soltanto** il precedente vincolo «dopo M12H». Tutti gli altri vincoli rimangono. Sequenza: preparazione baseline → M13 → M14 → M15 → M16 → M17 → consolidamento matrici FIX1 C1 (benchmark e script) → ripresa M12F4G2B–E, F4G3, F5, G, H → H4 esplicito. Gli ID storici non vengono rinumerati. I controlli nuovi adottano subito le risorse neutre e il contratto grafico R5, senza aprire un lotto di traduzione globale durante lo sviluppo.

| Macro | Obiettivo | Stato / prerequisito |
|---|---|---|
| M12 | Baseline F4G2A | Implementata, gate mirato 52 classi / minimo 1.014 ancora aperto. Incluso nel launcher M15B1, PASS riferito senza comando/log/totale; nessun esito separato. Nessun gate finale M12H richiesto ora. |
| M13 | CommandConfirmButton | [M13C2 gate predisposto](M13C1_COMMAND_CONFIRM_DEMO.md#m13c2--gate-cumulativo-e-accettazione-preparato-il-15122026); R2 PASS riferito; esecuzione, nuova cattura e accettazione aperte |
| M14 | KeySwitch | [M14C2 gate predisposto](M14A1_KEY_SWITCH.md#j--m14c2-gate-unificato-e-accettazione), collaudo differito; recupero automatico M13C2 nello stesso launcher; M15 avviato (accettazioni aperte) |
| M15 | StackLight | [M15C1 demo live](M15A1_STACK_LIGHT.md#i--m15c1-demo-live-mvvm-e-cattura); B1 test PASS e visivo OK riferiti; C1 R2 PASS e visivo OK riferiti; B2 senza esito separato; C2 unificato predisposto, esecuzione e registrazione aperte |
| M16 | EquipmentIndicator | C2 predisposto su richiesta di continuare; recupera M13–M15, nessun gate ancora chiuso |
| M17 | CrtTerminal | CRT11 FIX1 validata globalmente; Fast default, vignettatura opzionale; CRT07/08 residui opzionali, evidenze gate ancora da acquisire |
| M12 (ripresa) | Localizzazione e consolidamento di tutti i controlli | Dopo consolidamento matrici FIX1; includere M13–M17 nei gate, inventari e catture |
| H4 | Decisione di release | Dopo M12H3B e approvazione esplicita, senza promozione automatica |

## M12 — Consolidamento approvato (13/12/2026), residui da riprendere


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
| F4G2 | [F4G2A tank/valvole](M12F4G2A_VESSEL_RESOURCES.md) e F4G2B permissivi/interlock, F4G2C PID e F4G2D operatore/contatori implementati; [E inventario](M12F4G_TEXT_INVENTORY.md) completato staticamente |
| F4G3 | Contrasto, glifi, parità grafica e gate di consolidamento |

Prima di F4C leggere [piano Industrial90](M12F4_INDUSTRIAL90.md), [inventario](M12F4A_INVENTORY_PALETTE.md), [SevenSegmentDisplay](M12F4B_SEVEN_SEGMENT.md). Mantenere scala/barra/soglie, misura e unità; finestre numeriche stabili, stato a matrice dove previsto, segno dello scostamento. Confrontare stessi valori, dimensioni e DPI 96/144/192; Il 14/12 l’utente autorizza il rinvio delle validazioni e la prosecuzione per lotti circoscritti. Nessuna approvazione implicita; mantenere il gate grafico prima del consolidamento. Non trasformare il rinvio in redesign globale.

## Piano esecutivo corrente — macro / meso / micro

Questo piano è la scomposizione operativa della sequenza già approvata; non aggiunge nuovi strumenti né autorizza redesign, deprecazioni o release. Gli ID già usati restano immutati. **Macro** = obiettivo di progetto (M12 consolidamento; M13–M17 nuovi strumenti). **Meso** = fase/lavorazione funzionale (F4G, F5, M12G, M12H; per F4G anche gruppi G2/G3). **Micro** = unità consegnabile con un solo perimetro, test e criterio di uscita. Le lettere finali sono sottolotti, Rn revisioni correttive dello stesso lotto. Le attività micro sono ordinate per dipendenza all’interno di ciascun macro. Le tabelle M12 residue seguenti riprendono dopo il consolidamento matrici FIX1; eventuali correzioni non saltano i gate. Non usare percentuali di avanzamento inventate. Gli esiti reali sono nel [registro](VALIDATION_STATUS.md); qui indicare separatamente implementazione e accettazione.

| Macro | Meso | Stato / gate di uscita |
|---|---|---|
| M12 | M12A–E | Implementati; gate storici acquisiti, evidenze manuali residue da recuperare in G3/H3 |
| M12 | M12F1–F3, F4A–F4F6 | Implementati, test riferiti; R5 utente protegge le matrici; catture residue aperte |
| M12 | M12F4G | Ripresa dopo A; localizzazione e parità; uscita G3C con gate cumulativo e dossier grafico |
| M12 | M12F5 | F5A audit statico completato, F5B1/B2 implementati, F5C consolidato staticamente; pulizia verificata, senza rimozione API/asset necessari |
| M12 | M12G | G1A audit sorgente; G1B implementato; G1C implementato; G2A audit statico; G2B implementato; G2C predisposto; G3A audit statico; G3B audit statico e criteri live predisposti; G3C consolidato staticamente; H1A definito, H1B prossimo; interazione, accessibilità e coerenza; verifiche manuali dei gesti e dei DPI |
| M12 | M12H | H1A definito, H1B aperto; misure, pacchetto consumer, audit finale e accettazione |
| M13–M17 | Cinque strumenti approvati | Precedenza sui residui M12; vedi piano dettagliato seguente; H4 separato |

### M12F4G — Localizzazione e consolidamento (B7)

| Micro | Attività / perimetro | Criterio di uscita | Stato |
|---|---|---|---|
| F4G1 R2 | 22 stati elementari, risorsa neutra e ACK; correzione visibilità | Launcher 51 classi / 1.001 minimi | PASS riferito 15/12, totale non comunicato |
| F4G2A | Tank e valvole: snapshot tipizzati, risorse stato esteso/compatto, qualità | Parità inglese e template a geometria invariata; 13 nuovi casi e launcher cumulativo mirato | Implementato; collaudo aperto |
| F4G2B | PermissivePanel: conteggi strutturati, fase, visibilità, abbreviazioni; InterlockIndicator: stato e conteggio indipendenti da motivo host | Zero/assente distinti; filtro/fase e bypass non alterati; conservare layout standalone/embedded, tutti i conteggi 0–256 | Implementato; collaudo differito, benchmark C1 aperto |
| F4G2C | PidFaceplate: PV/SP/OUT, qualità, modo, richiesta/ACK/timeout, testi di tentativo | Nessuna derivazione di autorizzazione da testo; richieste GUID, pending e parsing numerico invariati | Implementato; collaudo differito |
| F4G2D | Switch, selector, knob, slider e counter: separare stato/numero/feedback/host, inventario etichette residue | Nessun parser inglese nelle nuove letture; preview e feedback separati, overflow e placeholder invariati; proteggere distacco 20 DIP | Implementato; collaudo differito |
| F4G2E | Inventario residuo dei testi fissi, serigrafie, metadata e testi host dell’intero catalogo incluso M13–M17; chiavi/capacità e politica fallback | Tracciabilità completa del perimetro B7; traduzioni non validate non distribuite, nessun cambio cultura live implicito | Inventario statico completato; revisione dinamica e consumer G3A/G3B/G |
| F4G3A | Audit glifi/capacità e parità delle risorse, unità e simboli SI | Nessuna sostituzione ambigua; glifi R5 invariati; test su culture senza satellite e su testi non rappresentabili | Audit statico eseguito; 34 casi .NET predisposti, nessun satellite; limiti SI e fallback documentati nell’[inventario](M12F4G_TEXT_INVENTORY.md#g3a--audit-glifi-capacità-e-fallback) |
| F4G3B | Contrasto e confronto grafico reale, catalogo a 96/144/192 DPI e finestre vincolate | R5 preservata; nessun clipping/overlap, leggibilità e gerarchia; esiti per famiglia e difetti riaperti | Audit statico eseguito; sei configurazioni di cattura predisposte, acquisire Windows e revisione visiva ([G3B](M12F4G_TEXT_INVENTORY.md#g3b--contrasto-layout-e-dpi)) |
| F4G3C | Gate automatico cumulativo e package/consumer, riepilogo B7 | `scripts\validate.cmd` exit 0 e totale/log; grafiche approvate oppure difetti ancora espliciti da risolvere prima di chiusura | Consolidamento predisposto: oracoli Python nel gate completo e registro revisione per pagina/configurazione. B7 aperto; proseguire F5A con debito esplicito |

### M12F5 — Pulizia mirata

| Micro | Attività | Criterio di uscita |
|---|---|---|
| F5A | [Audit statico completato](M12F5_GRAPHICS_INVENTORY.md); inventario helper interni inutilizzati, duplicazioni, stili e asset; includere parser storici F4G2 e audit sistematico di tutte le risorse grafiche statiche mutabili M0–M17 (brush, pen, geometrie, immagini, cache/collezioni condivise, risorse XAML; AnalysisChart, IndustrialKnobDial, IndustrialSwitchDial, ValveDial, TankDisplay, CounterDrumDial e resto catalogo; verificare call site e affinità dispatcher) | Elenco con tipo, proprietà mutabili, ownership, dispatcher/thread, call site e motivazione; distinguere runtime, API legacy, demo, test ed evidenza; regressioni di rendering concorrente/isolato dove riproducibili |
| F5B1 | Risorse pubbliche Tank/Valve e brush/pen fissi di 11 quadranti: implementato | 16 regressioni predisposte; parità statica; build e visivo differiti |
| F5B2 | Grafici, geometrie, KeySwitch/StackLightFace, risorse XAML, helper residui: implementato | 14 regressioni predisposte; risorse fisse immutabili, geometrie ValveDial per istanza, risorse XAML dinamiche preservate, rimosso un convertitore interno senza consumer; .NET e parità pixel differiti |
| F5C | Consolidamento statico completato: guard inventario, docs, manifest e packaging; galleria reale preservata | Build, regressioni CLR, consumer, parità pixel e allocazioni ancora aperti; recuperare con gate generale e H1. Nessun output rigenerabile nello ZIP |

### M12G — Coerenza e accessibilità

| Micro | Attività | Criterio di uscita |
|---|---|---|
| G1A | IndustrialDiagram: caratterizzazione statica di scroll, zoom, click e drag (M16), [contratto](PROCESS_DIAGRAM.md#m12g1a--caratterizzazione-e-debito-interazione) | 12 casi Headless predisposti, non eseguiti; nessun restyling |
| G1B | Implementato: Ctrl+rotella zoom, tolleranza tap piattaforma o fallback 4 DIP, invalidazione tooltip; 21 casi Headless predisposti | Scroll non consumato dove appropriato, click/drag distinti e tooltip aggiornato; prova desktop |
| G1C | Implementato: identità nodo e capture, invalidazione su contesto/zoom, scala monitor verificata al movimento, selezione documento; 34 casi Headless totali | Gate CLR e desktop/DPI reali ancora aperti; comportamento host invariato, niente logica safety |
| G2A | [Inventario e caratterizzazione numerica B13](M9_INSTRUMENTS.md#m12g2a--inventario-incrementi-e-snap-b13), 16 casi predisposti | Audit statico completato: drift continuo, salto e quasi-duplicato tick uniforme; legacy preservato, CLR aperto |
| G2B | [Correzioni mirate degli incrementi e snap](M9_INSTRUMENTS.md#m12g2b--incrementi-stabili-e-snap-direzionale), 38 casi complessivi G2 | Implementato; 22 nuovi casi, CLR aperto. Legacy, detent e feedback preservati |
| G2C | [Correzioni mirate del ciclo di vita](M9_INSTRUMENTS.md#m12g2c--ciclo-di-vita-operatore), 8 casi Headless predisposti | CLR, Alt+Tab, focus/capture, interlock e gesti simultanei su desktop ancora aperti |
| G3A | [Inventario metadata, precedenza host, focus e input](ACCESSIBILITY.md#m12g3a--inventario-e-contratti-di-accessibilità) | 81 tipi censiti; 13 casi Headless predisposti; CLR, focus reale, UIA e screen reader aperti |
| G3B | [Audit Industrial90 per focus, contrasto, DPI e host stretti](ACCESSIBILITY.md#m12g3b--focus-leggibilità-e-host-vincolati) | Audit statico eseguito, criteri live predisposti; confronti reali e correzioni di eventuali difetti aperti, nessuna modifica preventiva |
| G3C | Consolidamento G1–G3, [registro manuale](M12G_INTERACTION_REVIEW.tsv) | Predisposto: 18 gruppi OPEN, 93 casi G nel gate, evidenze runtime ancora aperte |

### M12H — Prestazioni e consolidamento finale

| Micro | Attività | Criterio di uscita |
|---|---|---|
| H1A | [Protocollo definito](PERFORMANCE.md) e [20 scenari](M12H1_SCENARIOS.csv) | Parametri e metriche definiti. Ambiente reale e misure da acquisire in H1B |
| H1B | Eseguire benchmark modello/raster e live (marquee, clock, grafici, metadata, scope e nuovi controlli/CRT) | CSV/log reali; frame/latency/allocazioni con limiti delle misure espliciti; confronto significativo con baseline |
| H1C | Ottimizzazioni isolate solo se motivate da misure; nuova misura identica | Parità funzionale/grafica; beneficio misurato oppure rollback; niente budget arbitrario imposto |
| H2A | Audit API e contratti consumer, legacy, M13–M17, dipendenze, licenze e XML doc | Diff API e compatibilità documentati; niente rimozione non approvata |
| H2B | Gate cumulativo Release + pack + consumer smoke (`scripts\validate.cmd`) | Exit 0, totale reale >= minimo corrente, warning/errori registrati; manifest e package verificati |
| H2C | Consolidare evidenze, stato, changelog, guida, ZIP pulito | Documentazione canonica coerente, nessun duplicato inutile; ripresa riproducibile |
| H3A | Collaudi grafici/manuali residui C3–F4, M9–M11, M13–M17, Scope Lab e G | Matrice scenario/risultato e PNG reali; confronti Full HD/4K e DPI; nessuna approvazione presunta |
| H3B | Riesame difetti e gate finale M12H | Tutti i blocchi dell’intero catalogo M0–M17 risolti o accettati esplicitamente; accettazione utente prima di H4 |
| H4 storico | Decisione di release separata dal gate M12H | Esplicita approvazione versione/pubblicazione; fino ad allora 1.2.0-dev.1 |

## M13–M17 — Nuovi strumenti: piano macro / meso / micro

Ordine operativo scelto dalla lista approvata. M13A1 proposta utilizzata per A2; M13A2, B1, B2 e C1 implementati; C2 predisposto; gate cumulativo, grafica R3, registrazione della nuova cattura e accettazione aperti; API, bozzetti e parametri sono proposte da validare nel primo micro di ciascun controllo. Meso A = contratto/modello; B = presentazione e comportamento; C = demo e gate. I gate C2 verificano anche le regressioni precedenti, pack e consumer locale; non sono una promozione. Nessun comportamento PLC, safety o autorizzazione implicita. Ogni micro ha un unico perimetro e si chiude con verifiche reali e, se grafico, catture/accettazione. I difetti bloccanti vanno corretti nel lotto corrente. Le attività di localizzazione globale sono differite, ma i nuovi stati usano risorse inglesi neutre, semantica tipizzata e fallback coerente con R5.

### M13 — CommandConfirmButton

| Meso | Micro | Attività | Criterio di uscita |
|---|---|---|---|
| A — contratto | M13A1 | [Specifica e bozzetti Industrial90](M13A1_COMMAND_CONFIRM_BUTTON.md) predisposti; conferma deliberata, cancellazione e confini host | Prosecuzione autorizzata con «continua» per A2; approvazione visiva/API ancora aperta; gate F4G2A recuperato nel launcher A2; nessun ACK o accettazione processo simulata |
| A | M13A2 | [Modello interno implementato](M13A2_COMMAND_CONFIRM_MODEL.md); disponibilità, annullamento, scadenza monotona | 38 casi nuovi; gate 53 classi / 1.052 minimi aperto; nessuna emissione senza conferma |
| B — UI | M13B1 | [Faccia interna e stati visivi](M13B1_COMMAND_CONFIRM_FACE.md), implementati; nessuna interazione | 13 casi (8 R1 + 5 R2); 55 classi / minimo 1.071; catture a 280/360/480 DIP, tre DPI; R1 5 fallimenti focus, R2 PASS riferito con riserva grafica, R3 matrice 11 celle; catture R3 aperte |
| B | M13B2 | [Wrapper pubblico e interazioni implementati](M13B2_COMMAND_CONFIRM_BUTTON.md); pointer/tastiera, focus, detach, capture lost, timeout e interlock | 22 nuovi casi, 56 classi / 1.093 minimi; gate, catture R3 e desktop aperti. Un invio per conferma valida, nessun ACK di processo |
| C — gate | M13C1 | [Demo live, esempi MVVM e cattura in staging](M13C1_COMMAND_CONFIRM_DEMO.md), implementati | 5 nuovi casi, 57 classi / 1.098 minimi; cattura reale e verifica accessibilità aperte; registrare PNG e tag a C2 |
| C | M13C2 | Gate predisposto: `validate-m13c2.cmd`, suite cumulativa/pack/consumer, nove tavole e una cattura live; importazione PNG reale e registrazione target ancora aperte | Minimo 2.002, 0 falliti/ignorati, 57 classi coperte, 18 geometrie valide; gate su sorgente registrata e checklist manuale C2-01–12 con accettazione. Gate differito su richiesta utente; M14A1 autorizzato senza PASS. Recupero prima dell’accettazione M14C2 |

### M14 — KeySwitch

| Meso | Micro | Attività | Criterio di uscita |
|---|---|---|---|
| A — contratto | M14A1 | [Specifica e bozzetti candidati](M14A1_KEY_SWITCH.md), due/tre posizioni, osservazione indipendente, cambio modo ed estrazione richiesti all’host | Proposta predisposta; dettagli da approvare, chiave rappresentata non equivale ad autenticazione |
| A | M14A2 | Modello posizioni/limiti/permessi e feedback indipendente implementato; 59 casi, collaudo aperto | `validate-m14a2.cmd` 58 classi / minimo 1.157; posizioni valide/non valide, rifiuto, cambi host, revisione gesto, nessuna scrittura implicita |
| B — UI | M14B1 | Renderer chiave, legende e due matrici 7×9 implementati; faccia passiva, 39 nuovi casi | `validate-m14b1.cmd` (59 classi / minimo 1.196) e `capture-m14b1.cmd` (45 geometrie, 9 PNG); verifica reale e approvazione grafica aperte |
| B | M14B2 | API pubblica, gesti, focus, interlock, tastiera e lifecycle implementati; 24 nuovi casi | `validate-m14b2.cmd` (60 classi / minimo 1.220); verifica runtime ancora aperta |
| C — gate | M14C1 | Demo multi-posizione, metadata, XML doc e cattura live in staging predisposti; 6 casi nuovi | `validate-m14c1.cmd` (61 classi / minimo 1.226); `capture-m14c1.cmd`; PNG reale e verifica runtime aperti |
| C | M14C2 | Gate predisposto: `validate-m14c2.cmd`, suite completa e consumer di entrambi i controlli, 63 geometrie / 20 PNG | Minimo 2.130, 61 classi / 1.226 minimi, zero falliti/ignorati; importazione dei due PNG, gate registered e checklist M13/M14 ancora aperti. M15A1 predisposto; nessuna accettazione implicita |

### M15 — StackLight

| Meso | Micro | Attività | Criterio di uscita |
|---|---|---|---|
| A — contratto | M15A1 | [Specifica](M15A1_STACK_LIGHT.md) predisposta: 1–5 moduli, ordine, colori, qualità, orientamento; bozzetto approvato | Bozzetto approvato esplicitamente; rendering statico B1 validato dall’utente, stati host, nessuna logica safety |
| A | M15A2 | Modello moduli implementato, snapshot immutabili e qualità indipendenti; 59 nuovi casi | `validate-m15a2.cmd` (62 classi / 1.285 minimi; cumulativo atteso 2.189), incluso nel launcher B1; nessun esito A2 separato |
| B — UI | M15B1 | Renderer statico interno implementato, geometria e palette secondo bozzetto approvato; 38 casi | `validate-m15b1.cmd` (63 classi / 1.323 minimi; cumulativo atteso 2.227), `capture-m15b1.cmd` (14 geometrie / 6 PNG previsti); test PASS e visivo OK riferiti, report non ricevuti |
| B | M15B2 | API pubblica, animazione opt-in e lifecycle implementati; clock M12F1, 650/220 ms, massimo due handle logici, renderer B1 protetto; 38 nuovi casi | `validate-m15b2.cmd`: 64 classi / minimo 1.361, cumulativo atteso 2.265; esecuzione .NET aperta, test e verifica animazione da confermare |
| C — gate | M15C1 | Demo live 3/5/1 moduli, binding one-way, legenda, metadata, XML doc e launcher cattura predisposti | 7 casi C1; R1 6/7, R2 PASS e visivo OK riferiti; M15C2 R2 aggiunge test di avvio reale (8 casi, 65 classi / minimo 1.369, cumulativo atteso 2.273); PNG e nuovo runtime aperti |
| C | M15C2 R2 | Correzione avvio MainWindow e regressione compilata; `validate-m15c2.cmd` predisposto: regressioni, package/consumer, 77 geometrie / 27 PNG; recupero M13/M14 in unico run | M16A2: C1 7/8, test MainWindow fallisce alla ricerca del pannello; R3: compilazione riuscita, classe C1 7/8; selezione LAMPS & LED corretta ma contenuto non agganciato, bounds 0×0. R4: sessione headless isolata con la vera App (App.axaml caricato prima di MainWindow), senza temi locali tardivi; verifica SelectedContent/template e diagnostica dei presenter. R4 non modifica la navigazione o il renderer. FIX1 fornita dall’utente: risorse grafiche statiche di StackLightDial convertite in ImmutableSolidColorBrush e ImmutablePen, indipendenti dal dispatcher; colori, spessori, geometria e metodo Render invariati. Nessun nuovo esito numerico o visivo esplicito ricevuto; regressione C1, avvio desktop e gate completi da confermare. Esiti reali, recupero gate M13/M14 se aperti, PNG reali/registrazioni, checklist manuale e consumer; nessuna regressione bloccante; prossimo M16A1 |

### M16 — EquipmentIndicator

Progettazione A1 anticipata su baseline M15C2 R2 invariata; [contratto candidato e bozzetti](M16A1_EQUIPMENT_INDICATOR.md). A2 e B1 anticipati senza promuovere la baseline; l’utente autorizza B1 («ottimo, cominciamo»), non conferma numerica FIX1 o approvazione visiva reale. Gate M15C2 aperto.

| Meso | Micro | Attività | Criterio di uscita |
|---|---|---|---|
| A — contratto | M16A1 | Specifica indicatori passivi motore/pompa/ventilatore, stato e qualità; bozzetti | API/forme approvate; nessun comando o deduzione automatica del processo |
| A | M16A2 | Modello interno candidato implementato, qualità raw/effettiva, zero/assenza/overflow, marker semantici | 84 casi predisposti; `validate-m16a2.cmd` 66 classi / minimo 1.453; cumulativo atteso 2.357, non eseguito. B1 candidato autorizzato; riesecuzione FIX1 e verifica avvio ancora aperte |
| B — UI | M16B1 | Renderer interno statico implementato; 85 casi predisposti, `validate-m16b1.cmd` 67 classi / minimo 1.538; cumulativo atteso 2.442 | `capture-m16b1.cmd`: 9 geometrie e 3 PNG attesi, 96/144/192 DPI; leggibilità anche senza colore, proporzioni R5, test e review visiva aperti; B2 anticipata su richiesta di continuare |
| B | M16B2 | API pubblica, binding OneWay, metadata, sostituzione template; 12 casi predisposti | `validate-m16b2.cmd`: 68 classi / minimo 1.550; cumulativo atteso 2.454. Nessuna animazione/timer; runtime aperto |
| C — gate | M16C1 | Demo HMI implementata in Diagnostics / Equipment, tre host indipendenti e otto pulsanti di simulazione; 7 casi predisposti | `validate-m16c1.cmd`: 69 classi / minimo 1.557; cumulativo atteso 2.461; `capture-m16c1.cmd`: 1 PNG live in staging atteso. Runtime, cattura e visivo aperti |
| C | M16C2 | Gate unico M13–M16 predisposto: `validate-m16c2.cmd`, 69 classi / minimo 1.557, cumulativo atteso 2.461, consumer pubblico, 86 geometrie / 31 PNG | Esecuzione reale, avvio desktop, review B1/C1, importazione quattro PNG live, run registered, checklist e UIA; nessuna regressione bloccante; CRT01 documentale anticipato; accettazione M16C2 ancora necessaria |

### M17 — CrtTerminal

Il [piano CRT01–CRT11](CRT_TERMINAL_PLAN.md) resta canonico per i micro (nessuna rinumerazione). CRT01: contratto e tavola 4:3 verde/ambra/bianco predisposti, approvazione aperta. Su ulteriore richiesta di continuare è implementato CRT02 solo come modello interno; nessun codice pubblico o PASS M16C2 implicito. CRT03 atlante originale MIT e framebuffer indicizzato implementati, 26 casi predisposti; CRT04 cornice e geometria, 15 casi predisposti; CRT05 probe isolato nella demo, 9 casi predisposti; CRT06 palette/curvatura/scanline/maschera mono software, 22 casi predisposti; CRT06A originale aggiunge lookup e benchmark; la baseline utente successiva include il riuso dei buffer/bitmap, vignettatura e CRT09. CRT09 integra anticipatamente cursore, Blink, typewriter, input opzionale via richieste host, scrollback ancorato e 40 bordi Unicode; riusa raster, buffer BGRA e WriteableBitmap. Fast è il default effettivo (scanline 40%, curvatura e maschera 0); Vignette è opzionale (attenuazione angoli 18%). Clean/Classic/Retro restano disponibili, non sono il default. CRT07 è parzialmente realizzato (vignettatura); bloom/aberrazione/RGB e CRT08 (disturbi) restano da decidere, non prerequisiti per completare CRT10. Nessun nuovo effetto senza approvazione. CRT09 era interno; CRT10 esporta l’API, CRT11 integra la pagina live con import PNG ancora aperto. Il set CRT corrente è 169 casi attesi; gate e risultati nel registro. Meso e dipendenze:

| Meso | Micro | Perimetro / gate |
|---|---|---|
| M17A — contratto e buffer | CRT01, CRT02 | Contratto candidato e bozzetti; modello interno implementato, 63 casi predisposti, `validate-crt02.cmd` 70 classi / minimo 1.620, cumulativo 2.524 atteso; approvazione e runtime aperti |
| M17B — rendering base | CRT03, CRT04, CRT05 | CRT03 e CRT04 implementati; CRT05 probe isolato, fallback e misure predisposte (73 classi / minimo 1.670, cumulativo 2.574 atteso); fattibilità e confronto GPU/CPU aperti |
| M17C — effetti e interazione | CRT06, CRT06A, CRT07, CRT08, CRT09 | CRT06A e CRT09 acquisiti nella baseline utente; CRT07 vignettatura realizzata, altri effetti CRT07/08 opzionali da decidere; no glitch o persistenza |
| M17D — qualità e gate | CRT10, CRT11 | CRT10 e CRT11 acquisiti nella baseline FIX1 con PASS e visivo OK riferiti; gate unificato M13–M17 (minimo 2.636) predisposto; evidenze complete ancora da acquisire |

F4G2B/C/D implementati senza attendere il collaudo C1; F4G2E inventario statico M0–M17 completato; G3A statico eseguito e test predisposti; G3B predisposto; G3C consolidamento predisposto, B7 aperto; F5A completato staticamente; F5B1/B2 implementati, F5C consolidato staticamente (accettazione runtime aperta), G1A caratterizzato staticamente; G1B implementato, 21 casi Headless predisposti (12 precedenti + 9), G1C implementato (34 casi Headless totali), G2A audit statico e 16 casi predisposti; G2B implementato (+22 casi, CLR aperto); G2C correzioni circoscritte e 8 regressioni predisposte, desktop aperto; M12G3A inventario statico e 13 regressioni predisposte; M12G3B focus/layout statico completato, live aperto; M12G3C consolidato staticamente (18 gruppi manuali OPEN); prossimo M12H1B. F4G3, F5, G e H coprono l'intero catalogo, non soltanto M0–M12. Aggiornare minimo cumulativo atteso in base ai nuovi casi senza inventare esiti. La decisione di release H4 resta distinta. CircularBargraph, CompassDisplay, SixteenSegmentDisplay e gli altri candidati restano non approvati.

### Consolidamento CRT11 FIX1 C1 — predisposto, evidenze aperte

- C1: diagnostica comparativa offscreen sullo stesso input e sulle implementazioni raster/vettoriale reali; 1/10/50 display, cached/digit/marquee, 96/120/144/192 DPI espliciti, 72 misure e 24 PNG attesi. Nessuna modifica al renderer approvato. Metodologia in [PERFORMANCE.md](PERFORMANCE.md).
- C1: consolidamento script, 3 ingressi pubblici permanenti, massimo dieci brevi temporanei, nessun duplicato per milestone. Copertura dei 79 minimi invariata e raccolta completa nel gate generale. La modalità `validate.cmd matrix` è già integrata nel gate generale: nessun launcher temporaneo necessario.
- Uscita C1: acquisire il run mirato, confrontare CSV e PNG, verificare resize, passaggio al fallback, leggibilità e DPI reali quando disponibili. Non imporre soglie arbitrarie o identità pixel per pixel. Nessuna riscrittura preventiva, nessun obbligo di ripetere l'intero collaudo già confermato per riprendere. Gate completo e import PNG restano separati.
- M12F4G2B/C/D implementati con evidenze C1 differite; F4G2E inventario statico completato; G3A/G3B statici eseguiti e catture predisposte; G3C predisposto senza accettazione B7; F5A inventario statico completato, F5B1/B2 implementati, F5C consolidato staticamente (accettazione runtime aperta), G1A caratterizzato staticamente; G1B implementato, 21 casi Headless predisposti (12 precedenti + 9), G1C implementato (34 casi Headless totali), G2A audit statico e 16 casi predisposti; G2B implementato (+22 casi, CLR aperto); G2C correzioni circoscritte e 8 regressioni predisposte, desktop aperto; M12G3A inventario statico e 13 regressioni predisposte; M12G3B focus/layout statico completato, live aperto; M12G3C consolidato staticamente (18 gruppi manuali OPEN); prossimo M12H1B, approfondimenti prestazionali H1. Nessuna modifica alla numerazione M12/M13–M17.

### Aggiornamento README e galleria — preparazione prima di M13

README resta un abstract visuale con i 14 controlli richiesti e Scope Lab (15 immagini, secondo il README consegnato dall’utente in B1). Catalog.png resta nella guida generale. Il refresh usa il renderer Avalonia reale (`scripts\run.cmd refresh`, vedi [DEMO_CATALOG.md](DEMO_CATALOG.md)); cattura in staging e sostituzione solo dopo verifica visuale. Refresh iniziale completato il 15/12/2026: 47 PNG reali importati, 16 nel README; provenienza in DEMO_CATALOG.md. Le otto immagini di famiglia fuori dalla galleria restano storiche. Non è un gate M12H, non modifica la libreria e non sostituisce il collaudo grafico. Ripetere dopo nuovi controlli e a fine M12H.

### Regole di tracciamento per ogni micro

Registrare ID, obiettivo, prerequisito, file/contratti toccati e protetti, criteri di uscita, verifiche realmente eseguite, esito automatico, esito visuale, decisioni/residui e prossimo ID. Il report di esecuzione sta nel registro/dossier, non duplicato qui. Stati ammessi: da fare; implementato/da collaudare; PASS riferito; PASS con evidenza; accettato graficamente; bloccato; superato. Un PASS mirato non è il gate cumulativo e un manifest integro non è una compilazione. Se un micro fallisce, Rn del medesimo ID prima di passare al successivo. Nessuna espansione implicita di perimetro.
