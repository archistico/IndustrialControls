# Registro decisioni audit M12

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


Fonte integrale [audit originale Claude](M12_AUDIT_CLAUDE_ORIGINAL.md), SHA-256 `2b51c767ff34139ba2480fc6fb01d817adbba6574edc4722552aa2d19f96bcde`. Stato effettivo in [VALIDATION_STATUS.md](VALIDATION_STATUS.md), sequenza in [ROADMAP.md](ROADMAP.md). Le sezioni di implementazione in fondo descrivono i rispettivi lotti storici; non sono richieste di ripetizione del gate.

## Decisioni approvate esplicitamente dall’utente

1. Accogliere le correzioni dell’audit, con le riserve e verifiche della valutazione.
2. Preservare Industrial90; nessun redesign generalizzato.
3. Conservare tutti i controlli legacy, nessuna deprecazione automatica.
4. Unificare internamente gli allarmi; AlarmAnnunciator e BacklitAlarmIndicator restano separati come API e identità grafica.
5. Realizzare un vero OscilloscopeDisplay, con base temporale e trigger effettivi.
6. Conservare il default dello slider (`DeferOperatorCommit=false`); modalità differita opzionale.
7. Centralizzare palette e testi, inizialmente con parità grafica; inglese default.
8. Adottare M12A–M12H; nessun nuovo strumento prima del consolidamento.
9. Approvare CommandConfirmButton, KeySwitch, StackLight ed EquipmentIndicator per la tranche successiva alla chiusura M12H (13/12/2026); dettagli e ordine da definire, nessuna implementazione anticipata.
10. Approvare CrtTerminal per la tranche post-M12H (14/12/2026); [piano preliminare](CRT_TERMINAL_PLAN.md), nessuna interferenza o persistenza dei fosfori.


11. Decisione utente 15/12/2026: anticipare i cinque controlli già approvati (M13–M17) e sospendere M12 dopo F4G2A; riprendere localizzazione e consolidamento di tutto il catalogo dopo M17. Questa modifica sostituisce il solo vincolo temporale delle decisioni 8–10; perimetro, sicurezza, stile e gate H4 invariati. Sequenza e micro nel [piano vigente](ROADMAP.md).
12. Decisione utente 15/12/2026: non può verificare ora M13C2, autorizza la prosecuzione. Collaudo differito, non superato; recuperare prima dell’accettazione M14C2, nessuna modifica ai criteri di collaudo o H4.

## Stato delle verifiche

M12A–B accettati; gate E5 cumulativo PASS riferito; F1–F4B R2 mirati PASS riferiti; F4C–E R1 test/manuale OK riferiti salvo pulsante; F4E R3 grafica accettata per ora; F4F1 da validare. Grafica da C3 e prestazioni aperte. Le 40 righe sottostanti mantengono rilievi, vincoli e criteri originali.

## Registro puntuale

| ID | Fase | Decisione | Perimetro / vincolo | Criteri di verifica (da eseguire) |
|---|---|---|---|---|
| A1 | M12A1 | Gate e visivo approvati (M12A7 R1) | Fault distinto da ON/OFF anche senza colore; lampeggio eventuale, nessuna cifra 0/1 sotto LED. | Stati ON/OFF/Fault/Unavailable, timer, catture. |
| A2 | M12A2 | Gate e visivo approvati (M12A7 R1) | Modello soglie comune a GaugeBase e bande; fallback simmetrici. | 16 combinazioni di soglie, confini, scala invalida e parità stato/banda. |
| A3 | M12A3 | Gate e visivo approvati (M12A7 R1) | Opacità della sola illuminazione, scritte stabili; 4,5:1 obiettivo per testo ordinario, da verificare. | Clear e fasi blink, contrasto reale e PNG. |
| A4 | M12B1 | Implementato; gate B9/E5 PASS riferito, grafica B approvata | Rotella con focus, Delta.Y diverso da zero, rispetto interlock, propagazione se non consumata. Nessun SET imposto. | Focus, scroll orizzontale, ScrollViewer, interlock. |
| A5 | M12A4 | Gate e visivo approvati (M12A7 R1) | Disponibilità esplicita, UNKNOWN non permitted; 0/0 non basta. SignalQuality default Unavailable; host responsabile della qualità. | No binding, 0/0, dati incoerenti, transizioni disponibili/indisponibili; demo con dati espliciti. |
| A6 | M12E | Implementato; gate E5 PASS riferito, grafica aperta | Base temporale reale, campionamento e trigger; conservare API legacy con modalità esplicita non ingannevole. Specifica prima del codice. | Tempo/divisioni, riempimento, fronte, assenza trigger, gap, buffer, compatibilità e misure. |
| A7 | M12A5 | Gate e visivo approvati (M12A7 R1) | Zero reale, barra bidirezionale, deadband, fuori scala; definire scala senza zero. | Scale simmetriche/asimmetriche, zero, estremi e scala invalida. |
| A8 | M12C1 | Implementato; test e grafica C1–C2 approvati riferiti | Implementare Orientation/ShowScale, Depth e Shape; non deprecare, preservare default per quanto compatibile. | Test comportamentali e catture delle varianti, non semplice ricerca del nome. |
| A9 | M12A0 (regressioni conservate) | Non riprodotto nelle prove M12A0; PASS riferito | Verificare release al cambio finestra e disabilitazione; aggiungere protezione se necessario, senza release duplicati. Nessun watchdog safety implicito. | Test finestre reali Alt+Tab, mouse/tastiera, focus, detach, interlock; Headless solo dove rappresentativo. |
| M1 | M12B2 | Implementato; gate B9/E5 PASS riferito, grafica B approvata | Coercizione nativa Avalonia; azioni operatore limitate prima della scrittura. | Ordini CLR/styled, OneWay/TwoWay, range dinamico; 27 casi. |
| M2 | M12A0 / M12B3 / M12F2 | Non riprodotto in A0; E5 e F2 PASS riferiti | Preservare binding, ownership host, transizioni e ordine notifiche Avalonia. | Binding reale, ACK/rientro/reset, parità dei due controlli. |
| M3 | M12B3 | Contratto B3 e regressioni F2 PASS riferiti | Conservare ClearAllConditions come API host/simulazione, non ordinario reset operatore; nessuna rimozione. | Contratto legacy, binding e demo, condizioni ancora attive. |
| M4 | M12F1 | Implementato; F1 PASS riferito tramite R2, grafica/prestazioni aperte | Clock condiviso per dispatcher, iscrizione durante ciclo di vita, cadenze esistenti inizialmente. | Fasi sincrone, attach/detach, frequenze, assenza leak. |
| M5 | M12B4 | Implementato; gate B9/E5 PASS riferito, grafica B approvata | Latched meccanico visibile, indipendente da lampada; nessuna variazione layout. | Latched/unlatched e feedback indipendente. |
| M6 | M12B5 | Implementato; gate B9/E5 PASS riferito, grafica B approvata | Audit consumer inclusi; TryToggle passa per OnClick nativo, null UNKNOWN senza posizione meccanica asserita; migrazione esplicita. | TryToggle, click, Command, automazione, null, interlock. |
| M7 | M12D1 | Implementato; gate E5 PASS riferito, grafica aperta | Min/max, gap, qualità; ordine temporale esplicito, non rifiuto indiscriminato legacy. | Picco singolo, gap, timestamp fuori ordine, qualità. |
| M8 | M12D2 | Implementato; gate E5 PASS riferito, grafica aperta | Autoscale su finestra; isteresi configurabile; non cambiare indiscriminatamente classi derivate. | Campioni fuori finestra, espansione/contrazione, parità altri controlli. |
| M9 | M12D3 | Implementato; gate E5 PASS riferito, grafica aperta | Misurare legenda prima del plot; clip e segnali fuori scala senza alterare campioni. | Legenda multilinea, overflow, cursore e campioni originali. |
| M10 | M12C2 | Implementato; test e grafica C1–C2 approvati riferiti | Raggi proporzionali/non negativi, fallback dettaglio, dimensione normale invariata. | 80/100/130 DIP e dimensione normale; ago e testo. |
| M11 | M12A6 | Gate e visivo approvati (M12A7 R1) | Valore conservato nel modello, non mostrato come corrente valido quando indisponibile; ultimo dato noto solo esplicito. | Unavailable, ripristino, zero valido, ago/barra/testo. |
| M12 | M12C3 | Implementato; gate E5 PASS riferito, grafica aperta | Auto-fit dal pitch reale LedMatrixLayout; ScrollMode e scroll per colonna separati da approvare. | 5×7/7×9, altezze e larghezze, font originale preservato. |
| M13 | M12C4 | C4 e F4B R2 PASS riferiti; grafica aperta | Correggere segno/zeri e parser trattini; Digits nominale e semantica limite preservati. Celle fisse solo eventuale opzione. | Negativi, zeri, overflow, trattini, punto, parità layout legacy. |
| M14 | M12C5 | Implementato; gate E5 PASS riferito, grafica aperta | Estendere glifi SI case-sensitive dopo tavola comparativa; non ridisegnare alfabeto approvato. | mA/MA, mW/MW, esponenti, confronto glifi originali. |
| M15 | M12B6 | Implementato; gate B9/E5 PASS riferito, grafica B approvata | CancelPendingRequest(Guid), PendingTimeout zero per default, NotConfirmed; deadline monotona acquisita all’emissione, timer solo in visual tree. | 17 regressioni, consumer smoke e prova manuale. |
| M16 | M12G1 | Correggere | Ctrl+rotella zoom; drag threshold coerente con piattaforma (4 DIP fallback); tooltip invalidabile. | Scroll, zoom, click, drag, modifiche dati tooltip. |
| M17 | M12C6 | Implementato; gate E5 PASS riferito, grafica aperta | NOTICE blu con titolo corsivo e sei pittogrammi vettoriali HMI; IconGlyph legacy invariato. Nessuna dichiarazione di conformità normativa. | 13 casi nuovi, 26 M7; confronto visuale pendente. |
| B1 | M12B7 | Implementato; gate B9/E5 PASS riferito, grafica B approvata | Default metadata e valori ereditati; snap configurabile via stili/binding, nessuna frequenza adattiva. | 12 casi: default, stili, binding, input 0–1, esatto host/commit. |
| B2 | M12C2 | Implementato; test e grafica C1–C2 approvati riferiti | Precisione e larghezza coerenti, zero 0.0 preferito a ±0.0. | Zero, quasi zero, segno, formattazione. |
| B3 | M12B4 | Implementato; gate B9/E5 PASS riferito, grafica B approvata | Nome automazione esplicito e pressione senza reflow. | Contenuto non testuale, bounds invariati, nome host. |
| B4 | M12C2 | Implementato; test e grafica C1–C2 approvati riferiti | No duplicato 360°; posizione valore coerente con arco. | Sweep 360 e altri angoli, catture. |
| B5 | M12A1 | Gate e visivo approvati (M12A7 R1) | ON/OFF/Unavailable distinguibili senza imporre minimo GlowIntensity. | Glow 0/nominale, qualità, pattern. |
| B6 | M12F3 | Implementato; F3 PASS riferito tramite R2, accessibilità/prestazioni aperte | Registrazione osservabile stabile a Style, override host, ID espliciti; no suffissi instabili. | 13 casi, inclusi style/binding/local values, riattivazione fallback, titoli uguali. |
| B7 | M12F4 | F4A palette e F4B implementati; F4G1 R2 PASS riferito; F4G2A–D implementati, E/G3A/G3B statici eseguiti, G3C consolidamento predisposto; B7 aperto per evidenze runtime/visive | Separare enum e testo, inglese predefinito. Vedi [piano Industrial90](M12F4_INDUSTRIAL90.md). | Stati e risorse sostituibili, nessun cambio enum. |
| B8 | M12A4 | Gate e visivo approvati (M12A7 R1) | Conteggi incoerenti non validi, niente Reason obsoleto in permitted. | Conteggi negativi/eccessivi, motivazioni, stato unknown. |
| B9 | M12C7 | Implementato; gate E5 PASS riferito, grafica aperta | Soglie nullable additive; API legacy e validazione preservate. | 32 nuovi casi, 38 M9; grafica e consumer pendenti. |
| B10 | M12C1 | Implementato; test e grafica C1–C2 approvati riferiti | Titoli/sottotitoli/unità vuoti non occupano spazio. | Layout con/senza testi. |
| B11 | M12C8 | Implementato; gate E5 PASS riferito, grafica aperta | ONLINE/OFFLINE coerente, scanline reali senza calo leggibilità. | Stato, override host, on/off scanline, PNG. |
| B12 | M12B8 R1 | Implementato; gate B9/E5 PASS riferito, grafica B approvata | Punto/virgola solo decimale, regola indipendente dalla cultura, niente raggruppamento. | 48 casi: parser, it-IT/en-US, input misti/ripetuti, template SP/OUT e limiti. |
| B13 | M12D3 / M12G2 | Trend D3 gate E5 PASS riferito; incrementi G2B implementati, CLR/input G2C aperti | Cursore limitato a finestra; formato tempo configurabile; incrementi stabili senza snap indesiderato. | Cursore, orario/tempo relativo, ripetizioni decimali. |
| B14 | M12F5 | F5B2 implementato; regressione CLR predisposta, esito aperto | Commento obsoleto e messaggio limite caratteri DiagramJson. | Documentazione e limite effettivo. |


## Osservazioni trasversali

**Estensione F5A (15/12/2026):** audit sistematico delle risorse grafiche statiche mutabili sull'intero catalogo M0–M17, inclusi brush/pen/geometrie e cache/collezioni condivise, non soltanto le classi già segnalate. Inventariare ownership, affinità dispatcher e mutazioni effettive; distinguere risorse intenzionalmente mutabili da quelle convertibili senza cambiare il rendering. Prove mirate di istanze/dispatcher concorrenti e confronto grafico ove pertinente. Nessuna conversione indiscriminata; le correzioni FIX1 restano protette. Vedi ROADMAP F5A–C.

| Area | Decisione / vincolo |
|---|---|
| Palette | Refactoring delle risorse mantenendo colori effettivi; poi correzioni semantiche esplicite. Distinguere lenti, testi, scale, qualità. |
| Dimensioni | Geometria proporzionale e fallback; Normal conserva lo stile. Density come estensione da approvare. |
| Font | Risorse tipografiche comuni; nuovo font incorporato soltanto dopo valutazione grafica/licenza. LED e sette segmenti restano vettoriali. |
| Allarmi e fissaggi | Due controlli allarme distinti; stato comune; fissaggi interni riutilizzabili con dimensioni preservate. |
| Testi | Inglese default; localizzazione; chiarire RETURNED / ACK come rientrato da riconoscere, senza cambiare enum. |
| Ergonomia | Gerarchia tipografica e DPI, non minimi universali; conferme opzionali; interlock attenua solo parte azionabile, non feedback; non simulare pressione accettata. |
| Rotella | Focus per comandi, Ctrl+rotella per diagramma; preservare scroll normale e nessuna attivazione accidentale. |
| Accessibilità | Test live region senza annunci ripetitivi, nomi espliciti host, focus, Narrator/NVDA e DPI. |
| Prestazioni | Misure comparabili H3 prima/dopo; cache vettoriali prima di bitmap. Misurare RadialGauge, dial legacy, oscilloscope, trend, LED, diagramma, lampada e refresh GaugeBase. |

## Estensioni non ancora autorizzate come implementazioni autonome

Il clock e la macchina a stati comune sono parte del consolidamento. Le seguenti proposte rimangono da progettare/approvare separatamente: Lamp Test (solo ottico), isteresi GaugeBase (opzionale), direzione scala invertita esplicita, staleness (timestamp/qualità host), stati Shelved/Suppressed/OutOfService/First-Out, ampliamento ICommand/MVVM, ItemsSource/ItemTemplate allarmi, Density, nuovi font/temi, guardia autoclose/timeout, conferma aggiuntiva legacy, ScrollMode e celle fisse display. Test comportamentali di contratto e coerenza retroattiva M9+ fanno parte del lavoro M12 senza cancellare API.

Nuovi strumenti approvati, ora anticipati a M13–M17 dalla decisione 11: CommandConfirmButton, KeySwitch, StackLight, EquipmentIndicator e CrtTerminal. AnalogIndicator, AlarmControlStation, LinkStatusIndicator, VotingDisplay 2oo3, AlarmSummary/AlarmJournal, NumericEntry e gli altri candidati M10_RESEARCH rimangono proposte. Nessun voto safety autonomo o comunicazione PLC autonoma.

## M12A0 — Riproduzione diagnostica A9 e M2 (13/12/2026)

**Stato:** M12A0 concluso: 13/13 test automatici (10 M2, 3 A9) e W01–W04 4/4 PASS riferiti dall’utente il 13/12/2026; log originali non ricevuti. A9 e M2 non riprodotti nei casi verificati; nessuna correzione anticipata. Conservare le regressioni e riesaminare i contratti nella revisione allarmi M12B3/F2. M12A1–A6: gate cumulativo e approvazione visiva confermati dall’utente il 14/12/2026. In M12A0 il codice produttivo era invariato.

### Evidenza statica

- A9: `SpringReturnSwitch.cs`, `Release` azzera la proprietà del gesto prima di liberare la cattura e centra la posizione. `OnKeyUp`, `OnPointerReleased`, `OnPointerCaptureLost`, `OnLostFocus`, `OnDetachedFromVisualTree` e `OnAvailabilityChanged` coprono i percorsi ordinari. Nessuna sottoscrizione esplicita alla disattivazione della finestra. Non è prova di mancato rilascio, perché il backend desktop può generare LostFocus/CaptureLost. I test esistenti di `OperatorAndLifecycleTests` già coprono tasto proprietario, focus, disable e detach.
- M2: `AlarmAnnunciator.cs`, `Activate`, `Clear`, `TryReset`, `OnConditionChanged`; `BacklitAlarmIndicator.cs`, `Activate`, `ClearCondition`, `Reset`, `OnConditionChanged`: setter CLR con `SetValue` su proprietà che possono essere legate all'host. I metodi ACK e alcuni rami di latching usano già `SetCurrentValue`. Rischio di perdita del binding, da provare attraverso aggiornamenti della sorgente; verificare separatamente anche ownership e transizioni legacy. Non è una decisione di sostituire tutti i setter pubblici.

### Suite automatica mirata

Dalla radice estratta, prima di qualsiasi modifica locale, eseguire:

```bat
scripts\validate-m12a0.cmd
```

Il launcher controlla il manifest, registra l'ambiente, compila il progetto di test in Release ed esegue esclusivamente `M12A0AuditReproductionTests` tramite il runner MTP. Non richiede cattura PNG, non esegue il gate completo e non crea NuGet. Il codice di uscita dei test è preservato. Alternativa diretta dalla radice (senza raccolta log):

```bat
dotnet run --project tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release -- --filter-class IndustrialControls.Avalonia.Tests.M12A0AuditReproductionTests
```

| Casi | Metodo | Verifica |
|---|---|---|
| M2-01/02 | AckBindingSurvivesProcessReactivation (legacy/backlit) | ACK azzerato al nuovo allarme, successivi aggiornamenti host arrivano, sorgente non modificata |
| M2-03/04 | ConditionBindingSurvivesActivate (legacy/backlit) | Activate non distrugge binding condizione, rientro host ricevuto |
| M2-05/06 | ConditionBindingSurvivesClear (legacy/backlit) | Clear non distrugge binding condizione, nuova attivazione host ricevuta |
| M2-07/08 | AckBindingSurvivesReset (legacy/backlit) | Reset non distrugge binding ACK, successiva variazione host ricevuta |
| M2-09/10 | AckBindingSurvivesNonLatchedReturn (legacy/backlit) | Rientro non latched non distrugge binding ACK |
| A9-01/02 | SpringKeyHoldReleasesOnceOnAvailabilityLoss (disable/interlock) | Center immediato, una sola transizione, rilascio tardivo innocuo, nuovo gesto possibile |
| A9-03 | SpringPointerHoldReleasesOnceOnDetach | Center al detach, rilascio successivo non duplica la transizione |

I 10 casi M2 usano binding unidirezionali osservabili effettivi, non assegnazioni ripetute alla proprietà sotto test. Sono test del contratto desiderato: possono fallire intenzionalmente sulla baseline difettosa, non sono da indebolire o escludere dal futuro gate cumulativo. I 3 casi A9 sono controlli Headless dei percorsi già coperti dal framework; **non provano la disattivazione nativa Windows**. Verificare nel log 13 casi effettivamente eseguiti, nessuno ignorato. Un errore di compilazione, di avvio o di filtro non riproduce il difetto. Inviare `artifacts/m12a0-audit-reproduction/<run>/` completa (status, log, exit code, hash manifest), senza modificare i file generati.

### A9 — prova desktop Windows obbligatoria

Avviare esclusivamente la demo isolata, senza connessione ad apparecchiature:

```bat
dotnet run --project src\IndustrialControls.Avalonia.Demo\IndustrialControls.Avalonia.Demo.csproj -c Release
```

Aprire `OPERATOR CONTROLS` → `Switches & interlocks` → `SPRING RETURN` (`TURBINE SPEED TRIM`). Usare una seconda finestra innocua, ad esempio Blocco note, affiancata così che la demo rimanga visibile mentre inattiva. Inizialmente lo stato deve essere HOLD / SPRING RETURN READY, senza interlock. Ripetere ogni prova 3 volte per lato se applicabile.

| ID | Azione | Atteso |
|---|---|---|
| W01 | Focus sul controllo (Tab); tenere freccia sinistra/destra, osservare LOWER/RAISE e COMMAND HELD; Alt+Tab mentre il tasto è ancora premuto | Ritorno a HOLD / SPRING RETURN READY già quando la demo è inattiva, prima del KeyUp e prima della riattivazione |
| W02 | Come W01, rilasciare la freccia nella seconda finestra; tornare alla demo | Nessuna permanenza o riattivazione del comando, nuovo gesto possibile |
| W03 | Tenere premuto il mouse sulla metà sinistra/destra; Alt+Tab senza rilasciarlo; osservare la demo inattiva, poi rilasciare | Center alla disattivazione, nessun comando al rientro |
| W04 | Tenere premuta una freccia e spostare il focus con Tab a un altro controllo, quindi rilasciare | Center al cambio focus; nessuna ripresa spontanea |

Annotare per ogni caso/lato/ripetizione: stato prima della disattivazione, durante inattività, dopo il rilascio e dopo il ritorno; PASS/FAIL/NON OSSERVABILE. Eventuale video o screenshot della demo e del secondo programma; non è obbligatorio per un risultato utente chiaramente riferito. Se non si vede lo stato durante l'inattività, non classificare PASS dalla sola osservazione al rientro. Il test non certifica un sistema di uomo presente o di sicurezza.

### Decisione dopo i risultati

M2: se viene riprodotta perdita di binding, anticipare una correzione mirata M12B3, preservando ownership e comportamento pubblico; mantenere i casi come regressione. A9: se W01/W03 falliscono, riaprire A9 e ripetere W01–W04, coprendo sottoscrizioni e distacco senza duplicati. Se le prove passano, registrare ambiente, perimetro e risultato; nessuna dichiarazione universale per tutte le piattaforme. M12A1 segue la disposizione esplicita dei risultati. Nessuna correzione A1 o altra funzionalità è inclusa in A0.

### Esiti M12A0 (conferma utente)

- W01, W02, W03, W04: PASS, 4/4. Nessuna prova autonoma della disattivazione nativa in questo ambiente.
- «13 test passati»: 13/13 della suite mirata riferiti positivi, senza log grezzi. Non attribuire dettagli su build, skip, durata o ambiente non trasmessi.
- A9 e M2: non riprodotti negli scenari verificati, non dichiarati impossibili. Nessuna modifica SpringReturnSwitch o annunciatori anticipata. I 13 test restano nel gate futuro; il riesame M12B3 e la macchina condivisa M12F2 restano nella roadmap.

## M12A1 — IndustrialLamp (A1/B5)

**Stato:** gate cumulativo e approvazione visiva confermati in M12A7 R1. Fault e Unavailable hanno precedenza sulla luce di processo; IsOn, LampColor e gli altri input restano invariati. Fault: lente attenuata a 0.12 e X vettoriale permanente; Unavailable: lente attenuata a 0.12 e barra diagonale permanente. I marcatori sono separati dall'opacità della lente e non modificano le dimensioni minime; non dipendono da colore, label o font. Nessun lampeggio Fault: scelta progettuale intenzionale a favore della riconoscibilità continua. Le modalità BlinkingSlow/Fast conservano 650/220 ms e il lifecycle precedente; clock condiviso rinviato a M12F1.

Per GlowIntensity < 0.85, interpolazione lineare della coppia ON/OFF da 0.65/0.05 (glow 0) a 0.9175/0.28 (glow 0.85). Da 0.85 in poi mantenute le formule nominali precedenti. Nessuna restrizione del range 0–1, nessun cambio dei default o dei colori. Contrasto teorico sRGB ON/OFF a glow 0: circa 2.52:1–4.89:1 per le sei palette (non misura del rendering reale né dichiarazione normativa). L'overlay non modifica i dati host.

- Nuova suite `M12A1IndustrialLampTests`: 4 casi di template e transizioni per le forme, 6 casi di contrasto teorico e parità nominale per colori, 1 caso lifecycle timer (11 casi). Avvio `scripts\validate-m12a1.cmd`, con manifest e log sotto `artifacts/m12a1-lamp-validation/`. Nessun test precedente rimosso o indebolito.
- Demo: LAMPS & LED → Lamps & buttons → INDUSTRIAL LAMPS. Quattro esempi aggiunti: FAULT con IsOn=false, NO DATA con IsOn=true, LOW GLOW ON/OFF a zero. Verificare che i marcatori siano distinguibili, la lampada normale conservi il look, il lampeggio normale sia invariato, i pulsanti con lampada non cambino in modalità normale. Fornire screenshot reale del pannello per approvazione. I PNG preesistenti sono riferimenti A5C/M12A0, non evidenze M12A1; non sostituirli con immagini sintetiche. La cattura cumulativa reale è richiesta prima del gate M12A7.
- Nessun intervento su altri strumenti, semantica dei comandi, display IndustrialKnob o release. M12A2 sviluppato su successiva richiesta di continuare, con verifica A1 ancora aperta.

## Chiusura dei rilievi

Aggiornare la riga del rilievo nel corso del relativo incremento con stato (aperto / riprodotto / corretto / non riproducibile motivato / verificato), riferimenti ai test e alle evidenze originali. Una correzione non è un PASS prima del collaudo; non usare un test statico di presenza di simboli come unica prova di un contratto funzionale. Changelog con distinzione fra correzione, cambiamento osservabile, estensione compatibile e incompatibilità esplicita.

## M12A2 — RadialGauge (A2)

- `GaugeThresholds` e `GaugeOperatingBand` sono interni; GaugeBase usa lo stesso valutatore della partizione radiale. NaN disabilita una soglia, Warning prevale su Caution, le soglie inferiori/superiori includono l'uguaglianza. Fuori scala e indisponibilità restano valutati da GaugeBase prima delle soglie. Nessuna modifica di proprietà pubbliche.
- La partizione ordina i confini interni alla scala valida, valuta gli intervalli aperti e fonde quelli contigui di pari stato. Nessuna banda di larghezza zero; una soglia esattamente sul limite può cambiare lo stato puntuale senza produrre un arco. Soglie coincidenti, sovrapposte, esterne e infinite mantengono le semantiche numeriche precedenti. Scala invalida: nessuna banda. Colori, tacche, pennelli e geometria restano Industrial90; M10/B4/M11 non anticipati.
- `M12A2RadialGaugeBandsTests`: 16 combinazioni NaN/presenti, 9 casi limite, 1 scala asimmetrica, 2 regressioni esplicite soglie alte, 4 scale invalide e 1 precedenza qualità/fuori scala (33 casi). Il riferimento indipendente confronta valori e intervalli, non il raster. Launcher `scripts\validate-m12a2.cmd` con log sotto `artifacts/m12a2-gauge-bands-validation/`. Compilazione e runtime non eseguiti nell'ambiente di preparazione.
- Demo GAUGES → Radial: nuovo pannello OPTIONAL OPERATING THRESHOLDS, separato dal pannello con Tag RadialGauge, con quattro soglie singole. A scala 0–100: WH90 → rosso 90–100; CH80 → giallo 80–100; WL10 → rosso 0–10; CL20 → giallo 0–20; resto verde. Verificare anche la configurazione originale con quattro soglie. I PNG preesistenti restano storici, catture reali al gate A7.
- A1/A2 successivamente accettati nel gate M12A7 R1; nessun nuovo strumento.

## M12A3 — BacklitAlarmIndicator (A3)

- Template: lente `PART_AlarmLens` e legenda `PART_AlarmLegend` fratelli. Opacità 0,10/0,18/0,24/0,52/0,88/1 invariata sulla lente; tutti i tre testi restano a opacità 1. Margini, cornici, font, colori della lente e intervallo timer invariati. Il colore del testo può cambiare durante il lampeggio, ma non scompare.
- `RefreshForeground` sceglie l’inchiostro preferito se il rapporto teorico è almeno 4,5:1 rispetto alla lente composta sul backing #262B2E; altrimenti sceglie un colore contrastante. Clear conserva #D9D2BC. Nessuna modifica alle condizioni, memoria latched, ACK, reset, IsIlluminated, ShouldFlash o API pubbliche. Il contrasto dipende dal template Industrial90, non è garanzia per template personalizzati.
- `M12A3BacklitAlarmTests`: 4 casi Headless per priorità con ciclo Clear, NewAlarm entrambe le fasi, Returned entrambe le fasi, ReadyToReset, AckActive, Disabled e riattivazione; 1 caso cambio priorità/testo durante fase attenuata. Verifica gerarchia reale del template e contrasto teorico indipendente, non pixel. Launcher `scripts\validate-m12a3.cmd`, log in `artifacts/m12a3-alarm-legend-validation/`. Compilazione e runtime da eseguire su Windows.
- Demo ALARM INDICATORS → Alarm sequence: usare i pulsanti esistenti RAISE → CLEAR → ACK ALL → RESET, quindi RAISE → ACK ALL → CLEAR → RESET. Verificare che titolo/sottotitolo/stato siano leggibili in entrambe le fasi, senza perdita di identificazione. Pannello aggiunto UNAVAILABLE ALARM WINDOWS con due esempi disabled fuori dal pannello operativo, senza nuovi Tag. Non modificare la sequenza logica.
- A1/A2/A3 automatici e visivi accettati nel gate M12A7 R1; PNG originali non aggiornati. Nessun nuovo strumento.

## M12A4 — Disponibilità indicatori (A5/B8)

- InterlockIndicator: default dei due conteggi -1 (assenza), valori inferiori a -1 non ammessi. `IsAvailable` nullable: false invalida, true conferma ma non rende validi conteggi mancanti/incoerenti; null mantiene inferenza legacy per due conteggi coerenti con Required > 0. 0/0 richiede true esplicito. UNKNOWN non dà consenso, mostra — / —, grigio, lampada bianca attenuata con barra Unavailable. `DisplayReason` evita motivo obsoleto quando permitted; `Reason` e input host mai sovrascritti. `IsPermitted` non è autorizzazione safety; host deve invalidare i dati quando perde comunicazione e aggiornare coerentemente i campi (non sono uno snapshot atomico).
- SignalQualityIndicator: default Unavailable, anche enum non riconosciuto è rappresentato Unavailable; mapping pubblico LampColor legacy invariato, template usa QualityBrush (grigio). Non deduce staleness.
- Test: 14 casi in `M12A4IndicatorAvailabilityTests`, launcher `scripts\validate-m12a4.cmd`; nessun test preesistente modificato. Demo Operator Controls → Switches & interlocks, PERMISSIVE DATA QUALITY; Trends & Screens → Trend, SIGNAL QUALITY (UNBOUND SIGNAL). Verifica cumulativa e visiva accettata in M12A7 R1.

## M12A5 — Deviazione bidirezionale (A7)

- Modello interno `DeviationBarLayout`: normalizzazione dello zero e della deviazione effettiva nella stessa scala; deadband geometrica limitata al dominio; fill dall'origine al valore, freccia di overflow.
- `DeviationGaugeDial` è un renderer passivo pubblico per il template, non un nuovo strumento. GaugeBase e DeviationGauge restano invariati: valore grezzo, formattazione, deadband, stato e proprietà numeriche conservati. Scala valida senza zero: ZERO OUTSIDE SCALE, nessuna barra; scala invalida: INVALID SCALE; dato indisponibile: NO DATA nel dial senza fill. La revisione del valore testuale indisponibile è implementata in M12A6 (vedi sotto).
- 26 test mirati, launcher `scripts\validate-m12a5.cmd`. Demo Gauges → Linear, digital & deviation → SIGNED DEVIATION / ZERO REFERENCE. A4–A6 successivamente inclusi nel gate cumulativo M12A7 R1 e accettati, PNG precedenti preservati.

## M12A6 — Disponibilità GaugeBase (M11)

- `HasReading` (sola lettura) richiede IsAvailable, valore/quantità valutata finiti e scala valida. Fuori scala finito resta una lettura. Il valore e le proiezioni numeriche legacy sono conservati; non usarli come misura corrente se HasReading=false.
- FormattedValue e FormattedDeviation mostrano — se indisponibili; nessun ultimo dato noto implicito. RadialGaugeDial mantiene scala e bande senza ago; LinearGauge mantiene cornice e altezza, nasconde il fill e mostra NO DATA; DeviationGaugeDial conserva il contratto A5. DigitalGauge conserva la cornice e mostra Unavailable. Metadata di automazione aggiornati immediatamente nelle transizioni da/verso Unavailable.
- IsAvailable mantiene il default true; la disponibilità e l’età del dato restano responsabilità dell’host. Nessuna nuova modalità di staleness. 10 casi in M12A6GaugeAvailabilityTests, launcher `scripts\validate-m12a6.cmd`; demo READING AVAILABILITY nelle due pagine Gauges. Gate cumulativo e visuale accettati in M12A7 R1; nessun PNG simulato.
- A4/A5/A6 inclusi nel gate M12A7 R1 accettato.

## M12B1 — RotaryKnob (A4)

- Rilevato nel sorgente M12A7 R1: `OnPointerWheelChanged` consuma qualsiasi evento, anche senza focus o con Y=0; se interlocked/disabled marca comunque Handled.
- Correzione: guardia Handled, focus, abilitazione effettiva, interlock, delta Y finito/non nullo; se `Increase`/`Decrease` rifiuta la richiesta, non consumare l'evento. Un passo per evento, segno di Y e clamp preesistenti (compreso consumo ai fine corsa di una richiesta valida). Nessuna nuova politica sui modificatori, nessun SET, nessun cambiamento grafico o di API. `IndustrialKnob` invariato.
- 13 casi Headless: 9 combinazioni focus/direzione/interlock, 1 disabilitazione, 1 scala invalida, 2 fine corsa. Input nativo simulato `Window.MouseWheel`; handler padre ordinario per verificare la propagazione. API di simulazione documentata: https://docs.avaloniaui.net/docs/testing/setting-up-the-headless-platform .
- Lancio `scripts\validate-m12b1.cmd`; evidenze `artifacts/m12b1-rotary-wheel-validation/<run>/`. Compilazione ed esito pendenti.
- Prova manuale: demo isolata → Operator Controls → Sliders & knob → ROTARY KNOB (GENERATOR LOAD). Portare focus altrove, scorrere sulla manopola: valore invariato, contenitore libero di scorrere. Cliccare la manopola (il clic legacy cambia il valore), registrare il nuovo valore, scorrere verticalmente: ±0,25 MWe per evento; scroll puramente orizzontale: nessuna variazione. Spostare focus con Tab, ripetere lo scroll; valore invariato. Per l’interlock aprire Switches & interlocks → INTERLOCK TEST, premere INTERLOCK / BLOCK (agisce anche su LoadKnob), tornare a Sliders & knob, verificare valore invariato con rotella. Ripristinare con PERMIT / RELEASE. Nessuna modifica a un impianto reale.

## M12B2 — Normalizzazione RotaryKnob / SelectorSwitch (M1)

- Baseline M12B1 verificata; il setter CLR e i change handler normalizzavano distruttivamente. Esempi: Value=300 prima di Minimum=200 e Maximum=500; Position=4 prima di PositionCount=5.
- Coercizione nei metadata `coerce:` e `CoerceValue` su modifica dei limiti: il valore host non ancora applicabile rimane nel property store, e il getter espone il valore effettivo. Riferimento al sorgente Avalonia 12.0.5: https://github.com/AvaloniaUI/Avalonia/blob/12.0.5/src/Avalonia.Base/PropertyStore/EffectiveValue%601.cs . Nessuna nuova proprietà pubblica.
- `TrySetValue` e `Select` limitano i valori operatore validi prima di `SetCurrentValue`; al fine corsa non accumulano richieste latenti. CLR `Position` limita input all’intero dominio 0–4; styled-property validation invariata. Range invalidi/non finiti conservano la diagnostica RotaryKnob preesistente. Geometria e metadata aggiornati anche a valore invariato quando cambia la scala o il numero di posizioni.
- Comportamento intenzionalmente diverso: se un limite temporaneo viene rimosso, l’assegnazione host precedente può tornare visibile, salvo nuova assegnazione/azione operatore. Un binding TwoWay può riportare al modello il valore effettivo; non è garanzia di conservazione di un valore separato nel ViewModel. Se necessario, mantenere il valore desiderato separatamente nell’host.
- 27 casi in `M12B2OperatorCoercionTests` (12 permutazioni RotaryKnob CLR/styled, 4 SelectorSwitch, 3 vincoli dinamici/default, 4 binding, 2 fine corsa, 1 interlock, 1 dominio CLR). Il percorso styled è quello delle proprietà usate da XAML; non è un test del parser XAML. Test TwoWay sulle transizioni in range, non prova di assenza di write-back durante coercizione. Nessuna modifica tema/demo/test precedenti.
- `scripts\validate-m12b2.cmd`; evidenze `artifacts/m12b2-operator-coercion-validation/<run>/`. M12B1 ancora pendente. Nessun SDK .NET disponibile qui: compilazione e runtime da validare sul PC.

## M12B3 — Ownership e operazioni collettive allarmi (M2/M3)

- M2: i 10 casi di A0 sono stati superati secondo l'utente e inclusi nel gate A7 R1. Non è giustificata una sostituzione preventiva di tutti i setter. Nessuna modifica eseguibile; regressioni precedenti intatte.
- M3: ClearAllConditions resta pubblico, come concordato. L'host può impostare condizioni locali o simulare il processo; ACK/RESET agiscono sulla memoria, non sul processo. Un host live deve aggiornare le condizioni dalla fonte autorevole e non esporre ClearAllConditions come reset ordinario. La chiamata può cambiare temporaneamente il valore locale anche con binding OneWay: non è una conferma di rientro reale.
- La demo distingue RAISE/CLEAR (SIMULATE) da ACK/RESET. Solo testi dimostrativi; template e handler invariati.
- Per M12F2 conservare una differenza rilevata nel sorgente: Activate ripetuto a condizione già attiva e riconosciuta riattiva l'ACK pendente in AlarmAnnunciator, mentre BacklitAlarmIndicator conserva l'ACK. Non uniformare senza decisione esplicita.
- Cinque nuovi test Headless: ACK/RESET su condizioni attive bound, ClearAllConditions con binding indipendenti, sequenza collettiva latched/non-latched, due casi Activate ripetuto. Launcher `scripts\validate-m12b3.cmd`, log `artifacts/m12b3-alarm-ownership-validation/<run>/`. Non eseguiti: SDK assente. B1–B3 pendenti; 45 casi.

## M12B4 — IlluminatedPushButton (M5/B3)

- `:latched` solo Toggle + IsLatched; il cambio modo non cancella il dato host. Face inset con bordo scuro e RenderTransform fisso (X=1, Y=2 DIP), stessa trasformazione per pressione e latch, senza modifiche al Padding o accumulo. Lampada e relativo stato sono indipendenti. La pressione transitoria è soppressa con `:command-unavailable` (CanInvoke=false); il latch già presente resta visibile. Nessun cambiamento a TryInvoke, Command, Click o focus. L’opacità interlock/disabled e il riesame cromatico generale restano M12G.
- Title styled facoltativo, nome accessibile generato: Title non vuoto, Content string, fallback IlluminatedPushButton. Metadata host locali/bound mantengono precedenza. Help text Toggle espone lo stato meccanico. Non modifica Content visuale.
- Demo Lamps & LED / Lamps & buttons: MECHANICAL STATE / PROCESS LAMP, due esempi non tagged, nessun nuovo PNG. Verificare anche focus, DPI, nessun reflow, latch e lampada indipendenti.
- Dieci test mirati (quattro combinazioni, due pressioni, latch/mode, invocazione, due metadata). Launcher `scripts\validate-m12b4.cmd`, log `artifacts/m12b4-pushbutton-validation/<run>/`. Non eseguiti (SDK assente); B1–B4 pendenti (55 casi).


## M12B5 — Bistabili, comandi e stato sconosciuto (M6)

- Audit delle chiamate TryToggle in src, integrations, benchmarks e tests: nessun chiamante produttivo nei consumer inclusi; le chiamate sono nei due controlli/helper e nei test. Non è un audit degli applicativi esterni. Modifica comportamentale intenzionale: TryToggle ora esegue il percorso OnClick, con Click e Command/CommandParameter nativi; interlock, effective enabled e CanExecute sono verificati. Click gestito può sopprimere Command. Il risultato true non è una conferma del processo. Per aggiornamenti silenziosi usare IsChecked o il binding host.
- Riferimenti Avalonia 12.0.5: https://raw.githubusercontent.com/AvaloniaUI/Avalonia/12.0.5/src/Avalonia.Controls/Primitives/ToggleButton.cs ; https://raw.githubusercontent.com/AvaloniaUI/Avalonia/12.0.5/src/Avalonia.Controls/Button.cs ; https://raw.githubusercontent.com/AvaloniaUI/Avalonia/12.0.5/src/Avalonia.Controls/Automation/Peers/ToggleButtonAutomationPeer.cs . Mantiene il ciclo click preesistente: null -> false; IsThreeState=true consente true -> null. L'API precedente invece aveva null -> true e ignorava IsThreeState. Nessun nuovo protocollo di conferma; gli aggiornamenti di IsChecked non emettono Click/Command. Unknown non blocca automaticamente: host responsabile dell'interlock. HotKey con Command segue il percorso nativo distinto; nessuna modifica in questo lotto.
- IsIndeterminate in entrambi i controlli/dial; IsOn=false per null preservato. UNKNOWN, slash e assenza di leva asserita o rocker simmetrico; nessuna nuova posizione fisica. ON/OFF e tema invariati salvo binding aggiuntivo. Demo con due esempi unknown interbloccati non tagged; nessun PNG simulato.
- 34 nuovi casi in M12B5BistableSwitchTests (6 stati/template, 12 cicli, 6 rifiuti, 2 Click gestiti, 4 peer, 2 binding, 2 mouse/tastiera/API). Un test M8 adattato dalla chiamata diretta al helper interno al metodo pubblico con interlock esplicito; stesse asserzioni di stato e rifiuto. Nessuna soppressione o eliminazione. `scripts\validate-m12b5.cmd`, evidenze `artifacts/m12b5-bistable-switch-validation/<run>/`. SDK assente: compilazione e runtime non eseguiti. B1–B5 pendenti, 89 casi. Prossimo B6.


## M12B6 — Richieste PID non confermate (M15)

- Nuovo esito NotConfirmed aggiunto in coda (valore 5). CancelPendingRequest(Guid) accetta soltanto richiesta Pending effettivamente emessa con ID corrispondente; niente annullamento PLC. Una risposta tardiva o duplicata non può cambiare il nuovo progresso. ResolveRequest conserva l’ACK esplicito, non aggiorna Data; con deadline attiva rifiuta ACK al limite o oltre.
- PendingTimeout è TimeSpan non negativo, zero disattivato, durata acquisita all'emissione. TimeProvider monotono; timer dispatcher lazy, attivo solo in visual tree e con richiesta temporizzata. Arresto al completamento/distacco; verifica elapsed al riattacco e prima di ResolveRequest corrispondente o nuovo TryRequest. Non è un timer real-time, non cambia l'autorizzazione, non ritenta il comando. Un host deve riconciliare il trasporto incerto e negare ulteriori richieste se necessario. Clock comune resta M12F1.
- NOT CONFIRMED ambra, testo/target in automazione esistente. Nessun template modificato. TIC-102: HOST STOP WAITING e NEXT REQUEST TIMEOUT: OFF/5 S (solo prossima emissione). 17 nuovi casi (10 Fact, 7 InlineData), smoke consumer aggiuntivo. `scripts\validate-m12b6.cmd`, evidenze `artifacts/m12b6-pid-pending-validation/<run>/`. Test deterministici con clock manuale, ciclo attach/detach Headless; tick automatico reale e leggibilità da verificare nella demo. SDK/PowerShell assenti: compilazione e runtime non eseguiti. B1–B6 pendenti, 106 casi. Prossimo B7.

## M12B7 — Default e precedenza degli stili (B1)

- M12B7 (B1): DeviationGauge usa default metadata −100/100; IndustrialSlider eredita Focusable=true, Minimum=0, Maximum=100, SmallChange=1, LargeChange=10 e mantiene TickFrequency=1, IsSnapToTickEnabled=true come metadata. Stili e binding possono prevalere sui default; override locali conservati. Per range 0–1 configurare esplicitamente TickFrequency e incrementi frazionari, oppure disattivare snap. Nessuna risoluzione automatica: senza configurazione, il default 1 resta binario su 0–1. Percorsi input legacy/managed e DeferOperatorCommit=false invariati. 12 nuovi casi (5 Fact, 7 InlineData), non eseguiti. B1 (13), B2 (27), B3 (5), B4 (10), B5 (34), B6 (17), B7 (12): 118 casi pendenti; eseguire i sette launcher `scripts\validate-m12b1.cmd`–`scripts\validate-m12b7.cmd`. M12A7 R1 resta accettato.
- Verifica sorgenti Avalonia tag 12.0.5: `Slider.cs` (Focusable, snap nativo), `Primitives/RangeBase.cs` (range e incrementi): https://github.com/AvaloniaUI/Avalonia/tree/12.0.5/src/Avalonia.Controls . API `OverrideDefaultValue<T>` documentata da Avalonia. Nessuna modifica a IndustrialSliderCommandModel o alla logica di input. B13 resta M12D3/G2.
- Demo: Operator Controls → Slider feedback → STYLE-CONFIGURED FRACTIONAL RANGE, tre esempi (snap, continuo, differito). `scripts\validate-m12b7.cmd`; evidenze `artifacts/m12b7-default-metadata-validation/<run>/`. Test Headless su stili reali e tastiera; verifica manuale pointer/snap da eseguire. SDK e PowerShell assenti; nessun PASS runtime attribuito. Prossimo B8.

## M12B8 — Input decimale PID (B12)

- M12B8 (B12): SP/OUT di PidFaceplate accettano punto o virgola come unico separatore decimale, indipendentemente dalla cultura. Nessun raggruppamento: 1,234 e 1.234 valgono entrambi 1.234 (non 1234); per il valore 1234 digitare 1234. Separatori misti/ripetuti, spazi interni, caratteri estranei e risultati non finiti rifiutati. Segno, spazi esterni e notazione scientifica legacy conservati. Placeholder, tooltip, nome accessibile e AttemptText aggiornati. Richieste numeriche programmatiche, limiti, autorizzazioni, GUID, timeout, feedback e formattazione delle letture invariati. 48 nuovi casi (15 validi, 25 invalidi, 2 culture, 6 template Headless): run B8 con 42 PASS e 6 FAIL; R1 da rieseguire. B1 (13), B2 (27), B3 (5), B4 (10), B5 (34), B6 (17), B7 (12), B8 (48): 166 casi da consolidare (42 PASS storici B8, 6 FAIL B8 da correggere, 118 senza esiti); eseguire `scripts\validate-m12b1.cmd`–`scripts\validate-m12b8.cmd` oppure il futuro gate B9. M12A7 R1 resta accettato.
- Il parser interno `PidFaceplate.TryParseTarget` applica una whitelist ASCII alla parte non vuota, consente al massimo un separatore e normalizza la virgola a punto prima di `double.TryParse` con `NumberStyles.Float` (senza AllowThousands). Il valore deve essere finito; nessun tentativo alternativo secondo cultura o limiti. Gli input con un solo separatore hanno significato decimale esplicito, non si inferisce l’intenzione dell’operatore. I target rimangono double, con precisione e arrotondamento esistenti.
- `SubmitEntry` mantiene invariato il percorso `TryRequestSetpoint/Output`, incluso il rifiuto fuori range e il mantenimento della bozza in caso di rifiuto. Il testo si svuota solo dopo dispatch riuscito. Nessuna modifica alle richieste M12B6, ai feedback o alla formattazione.
- `scripts\validate-m12b8.cmd`; evidenze `artifacts/m12b8-pid-decimal-input-validation/<run>/`. Manuale: TIC-102 in AUTO per SP e MAN per OUT, confronto punto/virgola, rifiuto di 1.234,56 e target fuori limite, leggibilità/tooltip. Test template usano evento routed Click reale, non input fisico. SDK/PowerShell assenti: nessun PASS .NET, XAML compilato o grafico attribuito. Prossimo B9.

## M12C4 — M13

M12C4 (M13) implementato: riserva del segno quando ShowLeadingZeros e LimitToDigits sono entrambi true; formattazione senza limite invariata. Trattini vettoriali anche come placeholder, punto solo dopo una cifra, capienza in caratteri inclusi segno/punto e unità esclusa. Nessuna cella fissa. 29 nuovi casi e 39 regressioni M9 da eseguire con `scripts\validate-m12c4.cmd`; compilazione e runtime non verificati qui (SDK assente). M12C3 grafica ancora aperta. Collaudo differito su indicazione utente; non attribuire PASS.

Test M9: il caso storico del trattino singolo è sostituito da una verifica della maschera 0x40 e dell’assenza di fallback; 39 casi totali invariati. Demo Lamps & LED / Seven-segment / VECTOR SEVEN-SEGMENT: quattro nuovi esempi. Nessun aggiornamento PNG prima dell’approvazione.
