# IndustrialControls • Roadmap applicativa M18–M24

**Proposta del 16 dicembre 2026 · Revisione 1 · Base M12G3C · 1.2.0-dev.1**

L’obiettivo è comporre un quadro Industrial90 leggibile alla scala di lavoro di Windows, mantenendo lo stato nell’applicazione. La prima dimostrazione utile è una barra con velocità e pausa utilizzabili da tastiera, senza riduzione grafica. La seconda è riconoscere un allarme una sola volta e vedere lo stesso esito su tutte le superfici.

## Punto di partenza e decisioni aperte

Il rapporto *IndustrialControls valutazione dal banco di prova HeatingPlantSim* riguarda M12F5C. Riporta circa 20 Viewbox, cinque sostituzioni, una ComboBox senza equivalente, due sinottici, 15 simboli personalizzati, 32 nodi a 10 Hz e 8 percorsi manuali su 36 collegamenti. I 44 test verdi e le 48 ore simulate riguardano il simulatore nella configurazione riferita. Sorgenti e catture del simulatore restano da acquisire per ripetere il confronto.

Su M12G3C il tema conserva i minimi di 456 × 308 DIP per SelectorSwitch e 132 × 150 per IlluminatedPushButton. Esistono già le risorse ReadoutStrings e il catalogo neutro inglese. Verificare nuovamente gli altri rilievi sulla versione effettivamente usata all’avvio di M18. Le dimensioni del rapporto sono espresse in px. Registrare separatamente DIP di layout, pixel fisici e scala prima di fissare soglie.

**Ordine vigente.** Protocollo M12H1A definito. Prossimo lavoro M12H1B. Seguire H1A–C per protocollo, misure e sole ottimizzazioni dimostrate, H2A–C per contratti, validazione cumulativa e documenti, H3A–B per collaudi e riesame. Conservare le verifiche G aperte. M13–M17 mantengono gli identificativi già assegnati. H4 rimane una decisione separata di pubblicazione. Questa proposta non cambia la versione.

**Stato iniziale.** Tutti i lotti seguenti sono da pianificare. I01–I17 derivano dal rapporto, I18–I22 sono integrazioni proposte. Nomi API, dimensioni e criteri quantitativi nuovi sono candidati da verificare nei prototipi. Responsabilità proposte per ciascuna area in tabella.

| Macro | Risultato osservabile | Dipendenza tecnica | Responsabile del riscontro |
|---|---|---|---|
| M18 | Un pannello cambia densità senza alterare i valori | Riferimento Normal registrato | Libreria e demo |
| M19 | Barra, strumenti e orologio leggibili a scala nativa | Contratto M18 | Demo e integrazione |
| M20 | HMI italiana con fallback verificato e misure documentate | Inventario M18, modelli M19 per verifica finale | Libreria e documentazione |
| M21 | Quadro, banner e lista mostrano lo stesso stato | Contratto host, stili e risorse comuni | Libreria e simulatore |
| M22 | Sinottici aggiornati e leggibili anche dopo il cambio scheda | Documenti campione e renderer riproducibile | Diagramma e integrazione |
| M23 | Storico di 24 ore leggibile e immissione PID controllata | Serie riproducibili, culture e contratto PID | Grafici e faceplate |
| M24 | Confronto ripetibile sul simulatore e difetti residui espliciti | Evidenze dei lotti applicabili | Integrazione e revisione visiva |

Ordine consigliato M18 → M19 → M20 → M21 → M22 → M23 → M24. Avviare il glossario durante M18. Riprodurre subito eventuali simboli obsoleti e anticiparne la correzione isolata se confermata. M22 non dipende dagli allarmi. Le prove esterne iniziano al primo prototipo utilizzabile. L’assenza del simulatore lascia aperta l’accettazione esterna e consente di proseguire con la demo.

## M18 · Densità, testi e misure

**Aggiornamento Alarms2.** In A1 censire le varianti già disponibili. IsCompact è presente su TankDisplay, LevelMeter, ValveIndicator, BacklitAlarmIndicator e AlarmIndicatorPanel. Verificare anche le classi compact, lamp-left e horizontal. Conservare le impostazioni esplicite locali durante la futura introduzione della densità ereditabile. Misurare il selettore orizzontale 2–5 prima di decidere cosa riusare per I02.

| Lotto | Intervento | Prova di uscita |
|---|---|---|
| M18A1 | Inventariare per ogni controllo minimi, padding, parti fisse, font, stati, focus e dimensioni effettive. Numerare le occorrenze di Viewbox per schermata. | Scheda iniziale con origine di ciascuna misura e campi ignoti espliciti. |
| M18A2 | Riprodurre in demo barra, colonna e cella strumenti. Acquisire Normal in inglese e con stringhe italiane di prova. | Stessi dati e stessa finestra riutilizzabili nel confronto. |
| M18B1 | I01 · Prototipare Industrial.Density ereditabile con Normal predefinito e Compact locale. Definire precedenza, ripristino e comportamento dei popup. | Cambio in esecuzione e rimozione dell’override senza perdita di binding, focus o emissione di comandi. |
| M18B2 | Separare misure di cornice, spazi, lente, scala e testo. Ridisegnare un pulsante e un DigitalGauge campione. | Confronto affiancato con Normal. Valore, segno, unità e indicazioni anomale leggibili senza trasformazione globale. |
| M18C1 | I05 · Specificare Always, WhenAbnormal e Hidden. Conservare la presentazione storica di default. Distinguere stato ordinario, istruzione di conferma, qualità e interblocco. | Matrice per famiglia. Hidden agisce sulle diciture accessorie. Motivo del blocco accessibile da tastiera e stato critico distinguibile anche senza colore. |
| M18C2 | I20 · Automatizzare misura e disposizione al minimo, poco sotto e sopra, con testi lunghi e stato variabile. | Al minimo nessuna sovrapposizione di contenuti essenziali. Sotto il minimo comportamento documentato. Controllo manuale di contrasto e leggibilità. |
| M18D1 | Riesaminare i due prototipi, inclusi stati premuto, disabilitato, non disponibile e valore fuori campo. | Registrare scelte visive e limiti prima di estendere i modelli. |

**Regola di compatibilità.** Senza impostazioni nuove il layout Normal conserva il comportamento di riferimento. Evitare due proprietà concorrenti per la stessa dimensione. Una variante distinta è giustificata quando cambia la forma di interazione, come nel selettore a segmenti.

## M19 · Comandi e quadro compatto

| Lotto | Intervento | Prova di uscita |
|---|---|---|
| M19A1 | I19 · Intestazione IndustrialPanel standard, compatta o assente. Gestire titolo accessibile e spazio residuo. | Senza intestazione spariscono anche riga e margine. Sostituire il Border della barra di prova. |
| M19A2 | I02 · SegmentedSelector da 2 a 8 scelte. Definire selezione confermata, richiesta, interblocco e navigazione con frecce. | Provare 2, 5 e 8 opzioni, etichette lunghe, rifiuto host e aggiornamento esterno senza eco. Riprodurre le cinque velocità. |
| M19A3 | I03 · Modello compatto R2 da 56 DIP quadrato e rotondo implementato in anticipo con quattro posizioni della scritta. Collaudo Avalonia e configurazione per la barra aperti. | Pausa e ripresa seguono lo stato confermato. Un gesto produce una richiesta. Verificare pressione, rilascio, annullamento e focus. |
| M19A4 | Comporre la barra completa e verificare la larghezza minima con scenario, velocità e pausa. | Usare la fascia alta 50 del rapporto dopo conversione in DIP. Se non entra, documentare il limite e prevedere una seconda riga prima di ridurre il testo. |
| M19B1 | Adattare IndustrialToggleSwitch, famiglie Switch, SelectorSwitch e IndustrialSlider. Preservare il selettore rotativo da 2 a 5 posizioni. | Trascinamento, commit differito, Escape, limiti operatore e cambio interblocco durante il gesto. |
| M19B2 | Adattare DigitalGauge, LinearGauge, RadialGauge e TankDisplay. Confrontare la cella radiale da circa 180 del rapporto. | Provare estremi, negativi, unità lunghe e segnale indisponibile. Annotare il minimo utilizzabile di ciascuna famiglia. |
| M19B3 | Verificare SevenSegmentDisplay e LedMatrixDisplay per l’orologio. Mantenere il profilo 7×9 da 80 DIP esistente. | Valutare la fascia da 40 separatamente. Se i punti perdono leggibilità, aumentare la fascia o scegliere un altro display. Nessun ritorno automatico al 5×7. |
| M19B4 | I16 · Vincolare la forma ottica di IndustrialLamp al centro della cella. Confrontare 34 DIP con un contenitore largo. | Spenta, accesa e disabilitata distinguibili. Conservare la dimensione esplicitamente richiesta dall’host. |
| M19C1 | I18 · Provare prima un tema Industrial90 per ComboBox Avalonia. Introdurre un nuovo tipo solo per requisiti dimostrati. | Scenario selezionabile con tastiera, popup leggibile, selezione esterna e lista vuota gestite. |
| M19C2 | I21 · Pagina demo con barra, colonna strumenti, vasca e zona allarmi predisposta. | Confronto Normal e Compact con dati identici. Registrare sostituzioni eliminate e rimanenti una per una. |

**Prima consegna verificabile** dopo M19A4. L’ACK nel banner sarà verificato in M21. Il controllo standard per lo scenario costituisce una sesta voce distinta dalle cinque sostituzioni originarie.

## M20 · Italiano e guida per lo sviluppatore

| Lotto | Intervento | Prova di uscita |
|---|---|---|
| M20A1 | I04 · Censire chiavi ReadoutStrings, valori iniziali, converter, template, tooltip e nomi accessibili. Separare testo della libreria da testo dell’host. | Associare ogni frase inglese del rapporto al percorso che la produce, anche prima del primo aggiornamento. |
| M20A2 | Aggiungere risorse italiane e glossario per ACK, reset, disponibilità, qualità e limiti. Conservare segnaposto e unità. | Parità delle chiavi e dei parametri. Provare it-IT, en-US e una cultura priva di traduzione. Rivedere i test che presuppongono l’assenza del satellite italiano. |
| M20B1 | Distinguere CurrentUICulture e cultura dei numeri. Definire quando si ricalcolano i testi già mostrati. | Prova incrociata italiano con numeri inglesi e viceversa. Nessuna traduzione di etichette utente. Verificare caratteri disponibili e fallback sulle matrici. |
| M20B2 | I17 · Aggiornare CONTROL_GUIDE.md con minimi Normal e Compact in DIP, limiti validati, ridimensionamento e disponibilità del profilo per controllo. | Esempio compilato di stile con selettore tipizzato, SelectorSwitch 2–5 documentato, tabella confrontata con tema e proprietà. |

Estendere il catalogo e la guida insieme a ogni controllo successivo. Valutare un provider sostituibile soltanto se emerge una necessità di personalizzazione a runtime che le risorse non coprono.

## M21 · Allarmi con stato condiviso

**22/12/2026 · M21A1 e M21A2 implementati nella libreria.** Entrambi gli indicatori accettano `HostSnapshot` ed emettono `ActionRequested`. Verifiche automatiche in `HostAlarmTests`. La prova nel simulatore e il focus sulla riga della futura lista restano aperti.

| Lotto | Intervento | Prova di uscita |
|---|---|---|
| M21A1 | I08 · Definire istantanea con ID allarme, identità dell’occorrenza, data e ora, priorità, messaggio, attività, memoria, ACK e azioni consentite. | Sequenza riproducibile con comparsa, rientro prima di ACK, ACK durante attività, reset e nuova occorrenza dello stesso ID. |
| M21A2 | Aggiungere a BacklitAlarmIndicator una modalità controllata dall’host. Conservare la macchina autonoma predefinita. | Nessun doppio latch. Aggiornamenti esterni privi di richieste. Una risposta tardiva non modifica l’occorrenza successiva. |
| M21B1 | I06 · AlarmBanner con ordine stabile, limite visibile, conteggio residuo e richiesta ACK riferita all’occorrenza. | Su 0, 1 e 16 allarmi verificare priorità, parità, eccedenza, doppio clic e rifiuto. Esplicitare il destinatario dell’ACK. |
| M21B2 | I07 · AlarmSummaryList con ora, ID, testo, priorità, stato, filtri e ACK per riga. | Ordinamento e filtri mantengono l’identità della selezione durante aggiornamenti a 10 Hz. Il filtro non cambia il totale del banner. |
| M21C1 | Collegare quadro, banner e lista alla stessa sequenza host. Riutilizzare il pulsante compatto. | Le tre viste convergono alla stessa istantanea anche dopo rifiuto o ritardo. Rimuovere SyncIndicators solo dimostrata la parità. |

**Caso decisivo.** Attivare A, chiedere ACK, far rientrare A e generare una seconda occorrenza prima della risposta. Verificare che il riconoscimento della prima lasci la seconda da riconoscere e che il focus resti associato alla riga corretta.

## M22 · Sinottici

| Lotto | Intervento | Prova di uscita |
|---|---|---|
| M22A1 | I10 · Riprodurre il simbolo obsoleto variando soltanto un dato esterno. Valutare invalidazione per ID e raggruppamento con BeginUpdate. | Il simbolo cambia al ridisegno successivo senza spostare il nodo. Documentare numero di ridisegni su 32 nodi a 10 Hz. |
| M22A2 | I11 · Ancorare testi ai limiti del nodo. Riservare spazio alle etichette delle connessioni e offrire il testo completo al puntatore e alla tastiera. | Nodi alti e bassi, nomi lunghi, incroci, zoom e pan. Nessuna copertura dei valori essenziali nelle due tavole campione. |
| M22A3 | I12 · Differire FitToContent fino alla prima misura valida. Accorpare richieste e rispettare una modifica manuale successiva. | Aprire la scheda inizialmente nascosta due volte. Un solo adattamento richiesto, nessun salto al secondo accesso. |
| M22B1 | I09 · Distinguere acqua calda, fredda e glicole. Definire precedenza tra colore specifico, fluido, tema e stato anomalo. | Vecchi JSON leggibili, Water preservato, round-trip e distinzione tramite legenda o stile oltre al colore. |
| M22C1 | I22 · Studio facoltativo di instradamento. Confrontare i 36 collegamenti con gli 8 percorsi manuali riferiti. | Misurare collisioni, curve, stabilità e costo. Conservare waypoint espliciti. Decidere separatamente sull’implementazione. |

Mantenere DiagramDocument indipendente dalla UI. Ripetere Validate e round-trip in assenza di finestra. L’instradamento automatico rimane fuori dai requisiti di chiusura del ciclo principale.

## M23 · Storico e immissione numerica

| Lotto | Intervento | Prova di uscita |
|---|---|---|
| M23A1 | I14 · Passo temporale adattivo e griglia su ore tonde. Esplicitare fuso, origine e comportamento allo zoom. | Finestra di 24 ore avviata alle 07:13, intervallo breve, campioni mancanti e cambio dell’ora. Etichette distinte e griglia stabile. |
| M23A2 | I13 · Asse secondario opzionale con scala, unità e associazione per serie. | Temperatura e pressione sullo stesso grafico con asse riconoscibile in legenda e cursore. Nascondere una serie e verificare la scala rimasta. |
| M23B1 | I15 · NumericEntry con passo, limiti, separatore decimale, conferma e annullamento. Confrontare tastierino e rotella. | Provare vuoto, segno, decimali, fuori intervallo, Escape, perdita del focus e blocco sopraggiunto. Un dato invalido non parte. |
| M23B2 | Integrare l’editor nel PidFaceplate come opzione conservando la correlazione delle richieste. | In MAN, AUTO e CAS verificare campi abilitati, ID, ResolveRequest, rifiuto e aggiornamenti durante la digitazione. |

## M24 · Collaudo integrato

| Lotto | Procedura | Evidenza attesa |
|---|---|---|
| M24A1 | Fissare versione del simulatore, libreria iniziale e candidata, dataset, runtime, backend, hardware, scala e dimensione utile. | Inventario confrontabile. Registrare eventuali differenze rispetto a M12F5C. |
| M24A2 | Ripetere i test della simulazione e le 48 ore simulate sui due documenti, separando prove senza UI e sessione Windows. | Registro con eseguiti, superati, falliti e saltati. Conservare il numero reale anche se diverso da 44. |
| M24B1 | Ripercorrere avvio, cambio scenario, pausa, variazione velocità, modifica PID, allarme, ACK, rientro, cambio scheda e storico. | Catture prima e dopo e traccia delle richieste con relativo esito. |
| M24B2 | Ripetere la misura M12H1 con lo stesso carico e aggiornamenti a 10 Hz. | Confrontare latenza p95, frame, allocazioni e andamento memoria. Indicare durata, riscaldamento e ripetizioni. Indagare regressioni riproducibili. |
| M24C1 | Eseguire validazione cumulativa Windows tramite scripts/validate.cmd, prova consumer e controllo compatibilità pubblica. | Log, codice di uscita, soglie correnti, pacchetto e risultati reali. Nessun conteggio previsto vale come esito. |
| M24C2 | Riesaminare difetti e differenze Normal, aggiornare guida, stato, changelog e consegna integrale. | Per ogni eccezione indicare impatto, ragione, responsabile e decisione. Tenere separata l’approvazione di release. |

### Matrice Windows proposta

| Schermo fisico | Scala | Verifica principale |
|---|---|---|
| 1920 × 1080 | 100%, 125%, 150% | Barra, colonna e priorità dei contenuti quando diminuisce lo spazio utile |
| 3840 × 2160 | 150%, 200% | Nitidezza, proporzioni, font LED e confronto a parità di DIP |
| Finestra ridimensionabile | Minimo dichiarato e immediati dintorni | Reflow, focus, accesso ai comandi e messaggi lunghi |

Incrociare Normal e Compact con italiano e inglese nella demo. Nel simulatore ripetere almeno i percorsi operativi in italiano e la verifica di fallback inglese se supportata. Registrare area client effettiva, evitando di dedurla dalla sola risoluzione. Distinguere prove automatiche, verifica visiva e riscontro esterno.

### Registro di accettazione iniziale

| Punto del simulatore | Situazione riferita | Risultato da verificare | Lotto |
|---|---|---|---|
| Velocità | 5 RadioButton | Cinque scelte accessibili senza riduzione | M19A2 |
| Pausa | ToggleButton | Stato accettato dall’host visibile | M19A3 |
| Cornice superiore | Border | Pannello senza spazio di intestazione superfluo | M19A1 |
| ACK | Button | Un’unica richiesta identificata per azione | M21B1 |
| Fascia allarmi | Banner manuale e scheda | Banner e lista coerenti con gli indicatori | M21C1 |
| Scenario | ComboBox standard | Tema coerente e selezione accessibile | M19C1 |
| Riduzioni | Circa 20 Viewbox | Conteggio iniziale esatto, rimossi, residui motivati per schermata | M19C2 e M24C2 |

Per ogni riga registrare versione, esito, collegamento alla prova e difetto aperto. Gli esiti ammessi sono da verificare, superato, fallito e differito con motivo. Un sostituto standard può restare quando offre un vantaggio documentato. Un comando duplicato, un valore obsoleto o un interblocco illeggibile richiedono correzione prima dell’accettazione della funzione.

## Ripresa operativa

1. Proseguire con M12H1B secondo ROADMAP.md e PERFORMANCE.md. Usare L08 come riferimento sintetico a 10 Hz.
2. All’avvio di M18A1 raccogliere MainWindow.axaml, relativo code-behind, HeatingSymbolRenderer, DiagramPresenter, README e catture con scala dichiarata. In loro assenza costruire la riproduzione minima in demo e segnare i risultati esterni come da verificare.
3. Per ogni micro-lotto aggiornare test, guida ed evidenze nella sede canonica. Confrontare Normal prima e dopo. Registrare separatamente implementazione, esecuzione dei test e accettazione grafica.
4. Rivalutare le priorità dopo M19A4 e M21C1 sulla base dei problemi rimasti nel quadro. Nessuna data di consegna è stimata senza dati sulla capacità di sviluppo e sui tempi di collaudo.
