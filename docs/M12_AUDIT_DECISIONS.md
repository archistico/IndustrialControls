# Registro decisioni audit M12

14/12/2026 — M12A7 R1: la compilazione cumulativa M12A7 (run `20261214-002623-cd00b503`, wrapper `20261214-002609-7fd65276`) si è interrotta con 2 errori xUnit2031 e 0 avvisi, secondo il log comunicato dall’utente. Nessun test cumulativo eseguito. Corrette esclusivamente le due chiamate `Assert.Single` in M12A6GaugeAvailabilityTests passando il predicato direttamente; stessi filtri e stessa cardinalità. Nessuna modifica produttiva, nessuna soppressione degli analyzer. Rieseguire `scripts\validate-m12a7.cmd` da una nuova estrazione R1; conservare le evidenze del run fallito. PNG reali del run non acquisiti; nessun nuovo PASS attribuito.


13/12/2026 — Baseline sorgente M11A5C, 1.2.0-dev.1. Audit esterno: [originale integrale](M12_AUDIT_CLAUDE_ORIGINAL.md). SHA-256 originale: `2b51c767ff34139ba2480fc6fb01d817adbba6574edc4722552aa2d19f96bcde`.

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

## Stato delle verifiche

M12A7 predisposto per il consolidamento; baseline applicativa invariata M12A6. M12A0: 13/13 automatici e W01–W04 4/4 PASS riferiti; A9/M2 non riprodotti nei casi verificati. A1–A3 R1: 49 casi previsti riferiti PASS dopo la correzione CS1061; A4–A6: 50 casi ancora pendenti (14+26+10). Totale mirato M12A: 112 casi previsti, 62 riferiti PASS. Log originali non acquisiti. Nessun nuovo PASS dedotto dal comando di continuare; gate cumulativo, catture e collaudo visivo A1–A6 pendenti.

M12A0 concluso: 13/13 test automatici (10 M2, 3 A9) e W01–W04 4/4 PASS riferiti dall’utente il 13/12/2026; log originali non ricevuti. A9 e M2 non riprodotti nei casi verificati; nessuna correzione anticipata. Conservare le regressioni e riesaminare i contratti nella revisione allarmi M12B4/F2. M12A1–A3: test mirati superati per conferma utente dopo R1; verifica visiva pendente. M12A4–A6 implementati, test e verifica visiva pendenti. Gli altri rilievi restano aperti salvo esito esplicito nelle righe seguenti. La verifica statica non sostituisce il runtime; nessuna dichiarazione di conformità o safety certificata.

M12A7: [registro di collaudo](M12A_VALIDATION.md). Eseguire `scripts\validate-m12a7.cmd`: cattura reale e gate cumulativo originale, senza ripetere separatamente i launcher A4–A6. Nessuna correzione produttiva aggiunta; nessun esito nuovo.

## Registro puntuale

| ID | Fase | Decisione | Perimetro / vincolo | Criteri di verifica (da eseguire) |
|---|---|---|---|---|
| A1 | M12A1 | Test mirati PASS riferito su R1; visivo pendente | Fault distinto da ON/OFF anche senza colore; lampeggio eventuale, nessuna cifra 0/1 sotto LED. | Stati ON/OFF/Fault/Unavailable, timer, catture. |
| A2 | M12A2 | Test mirati PASS riferito su R1; visivo pendente | Modello soglie comune a GaugeBase e bande; fallback simmetrici. | 16 combinazioni di soglie, confini, scala invalida e parità stato/banda. |
| A3 | M12A3 | Test mirati PASS riferito su R1; visivo pendente | Opacità della sola illuminazione, scritte stabili; 4,5:1 obiettivo per testo ordinario, da verificare. | Clear e fasi blink, contrasto reale e PNG. |
| A4 | M12B1 | Correggere | Rotella con focus, Delta.Y diverso da zero, rispetto interlock, propagazione se non consumata. Nessun SET imposto. | Focus, scroll orizzontale, ScrollViewer, interlock. |
| A5 | M12A4 | Implementato; verifica pendente | Disponibilità esplicita, UNKNOWN non permitted; 0/0 non basta. SignalQuality default Unavailable; host responsabile della qualità. | No binding, 0/0, dati incoerenti, transizioni disponibili/indisponibili; demo con dati espliciti. |
| A6 | M12E | Correggere con progetto dedicato | Base temporale reale, campionamento e trigger; conservare API legacy con modalità esplicita non ingannevole. Specifica prima del codice. | Tempo/divisioni, riempimento, fronte, assenza trigger, gap, buffer, compatibilità e misure. |
| A7 | M12A5 | Implementato; verifica pendente | Zero reale, barra bidirezionale, deadband, fuori scala; definire scala senza zero. | Scale simmetriche/asimmetriche, zero, estremi e scala invalida. |
| A8 | M12C1 | Correggere | Implementare Orientation/ShowScale, Depth e Shape; non deprecare, preservare default per quanto compatibile. | Test comportamentali e catture delle varianti, non semplice ricerca del nome. |
| A9 | M12A0 / M12B2 | Non riprodotto nelle prove M12A0; PASS riferito | Verificare release al cambio finestra e disabilitazione; aggiungere protezione se necessario, senza release duplicati. Nessun watchdog safety implicito. | Test finestre reali Alt+Tab, mouse/tastiera, focus, detach, interlock; Headless solo dove rappresentativo. |
| M1 | M12B3 | Correggere | Normalizzazione non distruttiva; valutare coercizione Avalonia. | Ordini proprietà XAML, OneWay/TwoWay, range dinamico. |
| M2 | M12A0 / M12B4 / M12F2 | Non riprodotto nelle prove M12A0; PASS riferito | Preservare binding e ownership host; SetCurrentValue nei percorsi appropriati, caratterizzare transizioni prima di macchina condivisa. | Binding reale, ACK/rientro/reset, parità dei due controlli. |
| M3 | M12B4 | Con riserva | Conservare ClearAllConditions come API host/simulazione, non ordinario reset operatore; nessuna rimozione. | Contratto legacy, binding e demo, condizioni ancora attive. |
| M4 | M12F1 | Correggere | Clock condiviso per dispatcher, iscrizione durante ciclo di vita, cadenze esistenti inizialmente. | Fasi sincrone, attach/detach, frequenze, assenza leak. |
| M5 | M12B5 | Correggere | Latched meccanico visibile, indipendente da lampada; nessuna variazione layout. | Latched/unlatched e feedback indipendente. |
| M6 | M12B5 | Con riserva | Distinguere stato e richiesta, audit consumer prima di mutare TryToggle; null indeterminato senza nuova posizione meccanica. | TryToggle, click, Command, automazione, null, interlock. |
| M7 | M12D1 | Correggere | Min/max, gap, qualità; ordine temporale esplicito, non rifiuto indiscriminato legacy. | Picco singolo, gap, timestamp fuori ordine, qualità. |
| M8 | M12D2 | Correggere | Autoscale su finestra; isteresi configurabile; non cambiare indiscriminatamente classi derivate. | Campioni fuori finestra, espansione/contrazione, parità altri controlli. |
| M9 | M12D3 | Correggere | Misurare legenda prima del plot; clip e segnali fuori scala senza alterare campioni. | Legenda multilinea, overflow, cursore e campioni originali. |
| M10 | M12C2 | Correggere | Raggi proporzionali/non negativi, fallback dettaglio, dimensione normale invariata. | 80/100/130 DIP e dimensione normale; ago e testo. |
| M11 | M12A6 | Implementato; verifica pendente | Valore conservato nel modello, non mostrato come corrente valido quando indisponibile; ultimo dato noto solo esplicito. | Unavailable, ripristino, zero valido, ago/barra/testo. |
| M12 | M12C3 | Con riserva | Auto-fit dal pitch reale LedMatrixLayout; ScrollMode e scroll per colonna separati da approvare. | 5×7/7×9, altezze e larghezze, font originale preservato. |
| M13 | M12C4 | Con riserva | Correggere segno/zeri e parser trattini; Digits nominale e semantica limite preservati. Celle fisse solo eventuale opzione. | Negativi, zeri, overflow, trattini, punto, parità layout legacy. |
| M14 | M12C5 | Con riserva | Estendere glifi SI case-sensitive dopo tavola comparativa; non ridisegnare alfabeto approvato. | mA/MA, mW/MW, esponenti, confronto glifi originali. |
| M15 | M12B6 | Correggere | Annullamento correlato a GUID; timeout opzionale disattivato per default; NotConfirmed non equivale a rifiuto PLC. | Pending, cancellazione, risposta tardiva, richieste successive, feedback indipendente. |
| M16 | M12G1 | Correggere | Ctrl+rotella zoom; drag threshold coerente con piattaforma (4 DIP fallback); tooltip invalidabile. | Scroll, zoom, click, drag, modifiche dati tooltip. |
| M17 | M12C6 | Correggere | NOTICE blu e pittogrammi vettoriali dopo verifica dei riferimenti applicabili; nessuna dichiarazione di conformità normativa globale. | Varianti, simboli, leggibilità, confronto visuale. |
| B1 | M12B3 | Correggere | Default metadata dove appropriato; verificare snap e precedenza degli stili. | Style, binding, range 0–1, compatibilità default. |
| B2 | M12C2 | Con riserva | Precisione e larghezza coerenti, zero 0.0 preferito a ±0.0. | Zero, quasi zero, segno, formattazione. |
| B3 | M12B5 | Correggere | Nome automazione esplicito e pressione senza reflow. | Contenuto non testuale, bounds invariati, nome host. |
| B4 | M12C2 | Correggere | No duplicato 360°; posizione valore coerente con arco. | Sweep 360 e altri angoli, catture. |
| B5 | M12A1 | Test mirati PASS riferito su R1; visivo pendente | ON/OFF/Unavailable distinguibili senza imporre minimo GlowIntensity. | Glow 0/nominale, qualità, pattern. |
| B6 | M12F3 | Da verificare | Priorità metadata e ID espliciti host; evitare suffissi instabili. | Style/binding/local values, controlli con titoli uguali. |
| B7 | M12F4 | Correggere | Separare enum e testo, localizzazione EN default. | Stati e risorse sostituibili, nessun cambio enum. |
| B8 | M12A4 | Implementato; verifica pendente | Conteggi incoerenti non validi, niente Reason obsoleto in permitted. | Conteggi negativi/eccessivi, motivazioni, stato unknown. |
| B9 | M12C7 | Con riserva | Soglie Tank indipendenti preservando API e validazione del modello. | Solo High/HighHigh, assenti, non ordinate, compatibilità. |
| B10 | M12C1 | Correggere | Titoli/sottotitoli/unità vuoti non occupano spazio. | Layout con/senza testi. |
| B11 | M12C8 | Correggere | ONLINE/OFFLINE coerente, scanline reali senza calo leggibilità. | Stato, override host, on/off scanline, PNG. |
| B12 | M12B6 | Correggere | Parsing decimale locale non ambiguo, niente migliaia accidentali. | it-IT/en-US, punto/virgola, input ambiguo e invalido. |
| B13 | M12D3 / M12G2 | Con riserva | Cursore limitato a finestra; formato tempo configurabile; incrementi stabili senza snap indesiderato. | Cursore, orario/tempo relativo, ripetizioni decimali. |
| B14 | M12F5 | Correggere | Commento obsoleto e messaggio limite caratteri DiagramJson. | Documentazione e limite effettivo. |

## Osservazioni trasversali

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

Nuovi strumenti approvati ma differiti a dopo M12H: CommandConfirmButton, KeySwitch, StackLight ed EquipmentIndicator. AnalogIndicator, AlarmControlStation, LinkStatusIndicator, VotingDisplay 2oo3, AlarmSummary/AlarmJournal, NumericEntry e gli altri candidati M10_RESEARCH rimangono proposte. Nessun voto safety autonomo o comunicazione PLC autonoma.

## M12A0 — Riproduzione diagnostica A9 e M2 (13/12/2026)

**Stato:** M12A0 concluso: 13/13 test automatici (10 M2, 3 A9) e W01–W04 4/4 PASS riferiti dall’utente il 13/12/2026; log originali non ricevuti. A9 e M2 non riprodotti nei casi verificati; nessuna correzione anticipata. Conservare le regressioni e riesaminare i contratti nella revisione allarmi M12B4/F2. M12A1–A3: test mirati superati per conferma utente dopo R1; verifica visiva pendente. M12A4–A6 implementati, test e verifica visiva pendenti. In M12A0 il codice produttivo era invariato.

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

M2: se viene riprodotta perdita di binding, anticipare una correzione mirata M12B4, preservando ownership e comportamento pubblico; mantenere i casi come regressione. A9: se W01/W03 falliscono, anticipare M12B2 e ripetere W01–W04, coprendo sottoscrizioni e distacco senza duplicati. Se le prove passano, registrare ambiente, perimetro e risultato; nessuna dichiarazione universale per tutte le piattaforme. M12A1 segue la disposizione esplicita dei risultati. Nessuna correzione A1 o altra funzionalità è inclusa in A0.

### Esiti M12A0 (conferma utente)

- W01, W02, W03, W04: PASS, 4/4. Nessuna prova autonoma della disattivazione nativa in questo ambiente.
- «13 test passati»: 13/13 della suite mirata riferiti positivi, senza log grezzi. Non attribuire dettagli su build, skip, durata o ambiente non trasmessi.
- A9 e M2: non riprodotti negli scenari verificati, non dichiarati impossibili. Nessuna modifica SpringReturnSwitch o annunciatori anticipata. I 13 test restano nel gate futuro; il riesame M12B2/B4 e la macchina condivisa M12F2 restano nella roadmap.

## M12A1 — IndustrialLamp (A1/B5)

**Stato:** test mirati superati per conferma utente su R1; approvazione visiva pendente. Fault e Unavailable hanno precedenza sulla luce di processo; IsOn, LampColor e gli altri input restano invariati. Fault: lente attenuata a 0.12 e X vettoriale permanente; Unavailable: lente attenuata a 0.12 e barra diagonale permanente. I marcatori sono separati dall'opacità della lente e non modificano le dimensioni minime; non dipendono da colore, label o font. Nessun lampeggio Fault: scelta progettuale intenzionale a favore della riconoscibilità continua. Le modalità BlinkingSlow/Fast conservano 650/220 ms e il lifecycle precedente; clock condiviso rinviato a M12F1.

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
- A1 rimane aperto, nessuna validazione implicita. Prossimo A3 (BacklitAlarmIndicator); prima del gate A7 acquisire A1/A2 automatici e visivi. Nessun nuovo strumento.

## M12A3 — BacklitAlarmIndicator (A3)

- Template: lente `PART_AlarmLens` e legenda `PART_AlarmLegend` fratelli. Opacità 0,10/0,18/0,24/0,52/0,88/1 invariata sulla lente; tutti i tre testi restano a opacità 1. Margini, cornici, font, colori della lente e intervallo timer invariati. Il colore del testo può cambiare durante il lampeggio, ma non scompare.
- `RefreshForeground` sceglie l’inchiostro preferito se il rapporto teorico è almeno 4,5:1 rispetto alla lente composta sul backing #262B2E; altrimenti sceglie un colore contrastante. Clear conserva #D9D2BC. Nessuna modifica alle condizioni, memoria latched, ACK, reset, IsIlluminated, ShouldFlash o API pubbliche. Il contrasto dipende dal template Industrial90, non è garanzia per template personalizzati.
- `M12A3BacklitAlarmTests`: 4 casi Headless per priorità con ciclo Clear, NewAlarm entrambe le fasi, Returned entrambe le fasi, ReadyToReset, AckActive, Disabled e riattivazione; 1 caso cambio priorità/testo durante fase attenuata. Verifica gerarchia reale del template e contrasto teorico indipendente, non pixel. Launcher `scripts\validate-m12a3.cmd`, log in `artifacts/m12a3-alarm-legend-validation/`. Compilazione e runtime da eseguire su Windows.
- Demo ALARM INDICATORS → Alarm sequence: usare i pulsanti esistenti RAISE → CLEAR → ACK ALL → RESET, quindi RAISE → ACK ALL → CLEAR → RESET. Verificare che titolo/sottotitolo/stato siano leggibili in entrambe le fasi, senza perdita di identificazione. Pannello aggiunto UNAVAILABLE ALARM WINDOWS con due esempi disabled fuori dal pannello operativo, senza nuovi Tag. Non modificare la sequenza logica.
- A1/A2/A3 automatici PASS riferito su R1; visivi aperti; PNG originali non aggiornati. Nessun nuovo strumento.

## M12A4 — Disponibilità indicatori (A5/B8)

- InterlockIndicator: default dei due conteggi -1 (assenza), valori inferiori a -1 non ammessi. `IsAvailable` nullable: false invalida, true conferma ma non rende validi conteggi mancanti/incoerenti; null mantiene inferenza legacy per due conteggi coerenti con Required > 0. 0/0 richiede true esplicito. UNKNOWN non dà consenso, mostra — / —, grigio, lampada bianca attenuata con barra Unavailable. `DisplayReason` evita motivo obsoleto quando permitted; `Reason` e input host mai sovrascritti. `IsPermitted` non è autorizzazione safety; host deve invalidare i dati quando perde comunicazione e aggiornare coerentemente i campi (non sono uno snapshot atomico).
- SignalQualityIndicator: default Unavailable, anche enum non riconosciuto è rappresentato Unavailable; mapping pubblico LampColor legacy invariato, template usa QualityBrush (grigio). Non deduce staleness.
- Test: 14 casi in `M12A4IndicatorAvailabilityTests`, launcher `scripts\validate-m12a4.cmd`; nessun test preesistente modificato. Demo Operator Controls → Switches & interlocks, PERMISSIVE DATA QUALITY; Trends & Screens → Trend, SIGNAL QUALITY (UNBOUND SIGNAL). Verifica reale ancora pendente.

## M12A5 — Deviazione bidirezionale (A7)

- Modello interno `DeviationBarLayout`: normalizzazione dello zero e della deviazione effettiva nella stessa scala; deadband geometrica limitata al dominio; fill dall'origine al valore, freccia di overflow.
- `DeviationGaugeDial` è un renderer passivo pubblico per il template, non un nuovo strumento. GaugeBase e DeviationGauge restano invariati: valore grezzo, formattazione, deadband, stato e proprietà numeriche conservati. Scala valida senza zero: ZERO OUTSIDE SCALE, nessuna barra; scala invalida: INVALID SCALE; dato indisponibile: NO DATA nel dial senza fill. La revisione del valore testuale indisponibile è implementata in M12A6 (vedi sotto).
- 26 test mirati, launcher `scripts\validate-m12a5.cmd`. Demo Gauges → Linear, digital & deviation → SIGNED DEVIATION / ZERO REFERENCE. Eseguire anche i 14 casi A4 ancora pendenti; nessun PASS dedotto dal comando di continuare. Verifica visiva reale A1–A6 pendente, PNG precedenti preservati.

## M12A6 — Disponibilità GaugeBase (M11)

- `HasReading` (sola lettura) richiede IsAvailable, valore/quantità valutata finiti e scala valida. Fuori scala finito resta una lettura. Il valore e le proiezioni numeriche legacy sono conservati; non usarli come misura corrente se HasReading=false.
- FormattedValue e FormattedDeviation mostrano — se indisponibili; nessun ultimo dato noto implicito. RadialGaugeDial mantiene scala e bande senza ago; LinearGauge mantiene cornice e altezza, nasconde il fill e mostra NO DATA; DeviationGaugeDial conserva il contratto A5. DigitalGauge conserva la cornice e mostra Unavailable. Metadata di automazione aggiornati immediatamente nelle transizioni da/verso Unavailable.
- IsAvailable mantiene il default true; la disponibilità e l’età del dato restano responsabilità dell’host. Nessuna nuova modalità di staleness. 10 casi in M12A6GaugeAvailabilityTests, launcher `scripts\validate-m12a6.cmd`; demo READING AVAILABILITY nelle due pagine Gauges. Test .NET e visuale pendenti; nessun PNG simulato.
- A4/A5 non confermati; eseguire i tre launcher (50 casi) prima di A7.
