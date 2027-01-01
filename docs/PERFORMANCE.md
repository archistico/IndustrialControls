# Performance and memory

## M12H1B4 · L04, grafici in finestra reale

**FIX1 · 18/12/2026.** Dalla radice su Windows con SDK .NET 10, i comandi h1-charts, h1-series e validate reference usano la stessa funzione Find-ReferencePython. Scartano gli alias python di WindowsApps, verificano Python 3 e considerano anche py.exe e gli interpreti nei pacchetti Emscripten di .NET. La riga Python mostra il percorso selezionato. Il comando check carica il programma e mostra le opzioni quick, FHD e UHD senza compilare, aprire grafici o generare risultati.

```bat
.\scripts\run.cmd h1-charts check
```

Se check riesce, proseguire con quick. In caso di errore conservare l’output completo, incluso il percorso di Python. Il controllo reference su Windows include anche check.
 Il comando h1 compila in Release e seleziona M12H1LiveProbeTests con un minimo di 23 esecuzioni. Il controllo reference comprende 17 script, inclusa la simulazione della raccolta L04.

```bat
.\scripts\validate.cmd h1
.\scripts\validate.cmd reference
.\scripts\run.cmd h1-charts quick
```

La prova quick apre in sequenza quattro finestre a schermo intero. Lasciarle in primo piano e attendere la chiusura automatica. Durata indicativa 4 minuti e 40 secondi più build e avvii. Verificare che ogni grafico sia visibile, che il trend avanzi e che non compaiano errori. Lo spostamento degli altri tre grafici è di appena 0,6 s su 50 s. Lo ZIP è salvato in `artifacts/h1/L04-quick-*.zip` anche in caso di errore intercettato. Conservare il file indicato dal comando. La chiusura anticipata invalida il tentativo.

Per i confronti H1A scegliere la riga del profilo effettivamente disponibile, cambiando risoluzione e scala prima del relativo avvio. Il comando non cambia le impostazioni del monitor.

```bat
.\scripts\run.cmd h1-charts FHD
.\scripts\run.cmd h1-charts UHD
```

FHD richiede 1920 × 1080 al 100%, UHD 3840 × 2160 al 200%. Entrambi richiedono un’area client di 1920 × 1080 DIP. Tre processi per variante, con 30 s prima di ciascuno, circa 20 minuti per profilo oltre a build e avvii. Le prove richiedono il monitor corrispondente e la conferma manuale di hardware, backend, carico e alimentazione. Per il gate cumulativo di sviluppo eseguire `.\scripts\validate.cmd`. La prova live resta separata.

### Dati e verifica

| Variante | Carico applicato a 10 Hz | Controllo finale |
|---|---|---|
| L04-trend | 600 campioni iniziali e 600 nuovi valori di 50 + 10 sin(k/10), passo temporale 100 ms | Buffer da 600 campioni fra 60,0 e 119,9 s, confronto integrale |
| L04-strip | Dati R03 a un canale, prefisso di 50.001 campioni, poi 600 inserimenti con passo temporale 1 ms | 50.601 campioni da 0 a 50,600 s, confronto integrale |
| L04-analysis | Dati R05, un canale con 100.000 campioni, finestra da 50 s spostata di 1 ms a ogni tick | Estremi 600.000 e 50.600.000 µs e quantità di campioni |
| L04-timeline | Dati R04, un canale con 100.000 eventi, stessa finestra temporale | Stessi estremi e quantità di eventi |

Il passo dei dati è distinto dalla frequenza di aggiornamento dell’interfaccia. StripChartRecorder termina la finestra all’ultimo campione acquisito, quindi L04-strip misura un inserimento con scorrimento. I due casi pan misurano il cambio di finestra su dati già presenti. Analisi a 960 × 640 DIP, altri grafici a 960 × 420 DIP. Il riscaldamento dura 10 s e lo stato viene ripristinato prima dei 600 blocchi. Il tempo sincrono di Apply esclude rendering differito, composizione e latenza di presentazione.

Per isolare una variante usare ad esempio `.\scripts\run.cmd --h1-live L04-strip artifacts/h1/manual/strip-01` con cartella nuova. Il comando aggregato verifica digest, costanza dell’ambiente, assenza di blocchi saltati, ordine delle scadenze e p95 ricalcolato dal CSV. Lo ZIP include build.log, log per replica, manifest, CSV, summary.json, ranges.csv e status.txt. DIAGNOSTIC indica un passaggio rapido, OPEN una serie da qualificare e FAILED un’acquisizione interrotta o incoerente. Il test Python usa un ambiente temporaneo simulato senza attestare esecuzioni Windows.


## M12H1B3 · Marquee e clock condiviso

Le sonde della demo ascoltano DisplayText ed EffectiveOpacity. I controlli ricevono il tempo dal normale SharedDispatcherClock. Il timer di campionamento non fa avanzare i controlli. La libreria è invariata rispetto a H1B2.

| Scenario | Varianti | Misura per istanza |
|---|---|---|
| L01 | L01-1, L01-10, L01-50 | Intervallo p95 tra due cambi di testo, posizioni saltate e aggiornamenti raster |
| L02 veloce | L02-220-1, L02-220-10, L02-220-50 | Ritardo p95 rispetto alla fase da 220 ms e fasi perse |
| L02 lento | L02-650-1, L02-650-10, L02-650-50 | Stesse misure con fase da 650 ms |

Esempi da eseguire separatamente da radice. Ogni destinazione deve essere nuova o vuota.

```bat
scripts\run.cmd --h1-live L01-50 artifacts/h1/FHD/A/L01-50/1
scripts\run.cmd --h1-live L02-220-50 artifacts/h1/FHD/A/L02-220-50/1
scripts\run.cmd --h1-live L02-650-50 artifacts/h1/FHD/A/L02-650-50/1
```

Per ogni variante eseguire tre repliche indipendenti in Full HD al 100% e UHD al 200%, rispettando le pause di H1A. In totale 54 processi per la matrice L01/L02. Conservare il focus e attendere la chiusura automatica. Dopo 10 s di avvio, 60 s di acquisizione e almeno 5 s di osservazione del distacco, la demo salva le evidenze. CPU, GC, memoria e intervalli dei callback escludono la coda di osservazione. L’interruzione prima della fine non certifica la prova.

- L01 usa la griglia da 360 × 96 DIP per posto, 12 celle fisse 7×9 a 180 ms, testo INDUSTRIAL90 0123456789 e zero spazi supplementari di pausa. Le 12 celle vuote iniziali fanno parte del ciclo di 35 posizioni distinte. La prima notifica non produce un intervallo. Il salto misura la discontinuità modulo 35 del testo, mentre un ritardo senza salto appare negli intervalli. Il contatore raster registra la differenza di Updates durante la misura, indipendente dal numero di notifiche.
- L02 usa la fase del dispatcher al momento del pulse. Il ritardo include la consegna alla singola spia. La prima scadenza è il confine successivo all’origine e il limite dei 60 s è escluso. Le fasi perse sono il numero di confini attesi meno le variazioni di opacità osservate. Una fase persa è un risultato da analizzare. Il dato non misura la latenza del monitor.
- events.csv conserva istanza, millisecondi, tick condivisi, posizione o fase, intervallo e ritardo ove applicabile. instances.csv riporta i p95 nearest-rank e i conteggi. Le celle vuote indicano dati non applicabili. Non aggregare indiscriminatamente le istanze.
- driver.txt registra iscrizioni iniziali, periodo, origine, controllo in attività, stato dopo il distacco e a fine osservazione. La verifica richiede il ripristino del numero iniziale di iscrizioni e del driver atteso subito dopo il distacco e ai campionamenti successivi. Se il valore iniziale è zero, il driver deve essere fermo.
- Il risultato resta OPEN anche dopo i controlli interni finché non sono verificati ambiente e profilo. INVALID segnala una prova incompleta o incoerente. Un CSV contiene eventi UI, senza alcuna attestazione di presentazione GPU.


## M12H1B2 · Serie CRT e oscilloscopio, sonda metadati

**17/12/2026.** Raccolta predisposta per Windows. Nessuna nuova misura reale nel pacchetto. Alla chiusura di H1B2 erano strumentati 14 scenari. H1B3 porta il totale a 16 su 20. I risultati M01–M03 precedenti restano diagnostici.

### M04, M05 e R02

Dalla radice del pacchetto estratto, con Python 3 rilevabile dal validatore, SDK .NET 10 e dipendenze disponibili, eseguire il comando seguente su banco controllato.

```bat
scripts\run.cmd h1-series
```

La serie apre una cartella UTC nuova sotto `artifacts/h1`, controlla i digest del manifest sorgente, salva dotnet --info e compila una volta per progetto in Release. Registra gli hash degli eseguibili managed e confronta le copie della libreria. Attende 30 secondi prima di ciascuno dei sei processi distinti. Le tre repliche CRT precedono le tre repliche dell’oscilloscopio, ciascuna delle quali produce sia M05 sia R02. Riservare almeno tre minuti per le sole pause. Non cambiare sorgenti o configurazione durante la serie.

| Cartella per replica | Controlli | Righe del riepilogo finale |
|---|---|---:|
| M04 | 3 setup, 24 combinazioni, 8 metriche per combinazione, coerenza di iterazioni, memoria lookup e percentili | 195 |
| M05-R02 | 6 casi di acquisizione singola e batch, tempo per campione e byte allocati | 12 |
| M05-R02 | 27 raster per replica, tempi e byte allocati, 27 PNG verificati per struttura, CRC e dimensioni | 54 |

Conservare tutta la directory con i log di compilazione ed esecuzione, codici di uscita, orari UTC, ambiente, input.sha256, file grezzi, ranges.csv e SHA256SUMS.txt. Il riepilogo aggiuntivo ha 261 righe, una per variante e metrica, con le tre repliche, minimo, mediana e massimo. Non aggregare i diversi DPI. I PNG richiedono anche l’ispezione visiva.

- INCOMPLETE identifica una raccolta interrotta prima della chiusura. FAILED conserva l’errore e i file disponibili. Ripetere in una nuova serie dopo aver verificato i log.
- OPEN indica una raccolta tecnicamente completa in attesa di qualificazione. Registrare a parte con l’ID di serie GPU, driver, RAM, backend, alimentazione, cultura e carichi concorrenti. Riesaminare il protocollo H1A prima di qualsiasi confronto. Una serie non qualificata non autorizza ottimizzazioni.
- Il test Python usa processi simulati e file temporanei sintetici. Verifica sei invocazioni, tre repliche, riepilogo, manifest, protezione da sovrascrittura e rifiuto di sorgenti alterati, combinazioni mancanti o duplicate, NaN e immagini errate. Nessun valore sintetico entra nelle evidenze della demo.

### L03 · Dieci DigitalGauge

Eseguire ogni variante in una finestra in primo piano e usare una destinazione nuova per ogni replica. Esempio per la prima replica Full HD.

```bat
scripts\run.cmd --h1-live L03-default artifacts/h1/FHD/A/L03-default/1
scripts\run.cmd --h1-live L03-override artifacts/h1/FHD/A/L03-override/1
scripts\run.cmd --h1-live L03-stable artifacts/h1/FHD/A/L03-stable/1
```

Tre repliche per variante e profilo, con le pause e l’ambiente di H1A. Ripetere su UHD in directory separate. Griglia 5 × 2, 1.600 × 260 DIP, 10 s di avvio e 60 s di misura. Per 600 scadenze a 10 Hz vengono applicati valori precalcolati. Default e override attendono 6.000 cambiamenti effettivi. Override assegna nomi locali Host 0–9. Stable ripete 50 e attende zero cambiamenti dopo il riscaldamento. La validazione controlla il blocco finale, i nomi accessibili, la continuità, il focus e la geometria. Resta necessaria la verifica di ambiente e presentazione del protocollo live.

In summary.json, p95_ui_alloc_bytes_batch misura il 95° percentile dei byte allocati sul thread UI durante la sola applicazione sincrona di un blocco di dieci valori. Il conteggio help_changes osserva anche aggiornamenti differiti. Le allocazioni differite, il rendering e la presentazione fisica non sono incluse nel costo sincrono. Tenere costante la presenza del client di accessibilità.

## M12H1B — Prima acquisizione locale, 16/12/2026

Tre processi Release per scenario, nell’ordine M01, M02 e M03, con almeno 30 s tra processi. Eseguita direttamente la DLL già compilata dalla baseline con manifesto `982c48ab378eda957abdadfc34f54f5e3d8502a6721214b340291504c988694a`. CPU i5-13500, Windows 22631 x64, .NET 10.0.14, cultura it-IT. Sorgenti dei benchmark e binari misurati invariati durante la serie. Profilo energetico e carichi concorrenti non verificati, con attività di sviluppo durante la serie. Stato **INVALID per confronti**. Nessuna decisione H1C.

| Operazione | Minimo ms | Mediana ms | Massimo ms |
|---|---:|---:|---:|
| M01 Gauge, totale per 100.000 aggiornamenti | 208,82 | 227,27 | 233,82 |
| M01 LED marquee, totale per 100.000 avanzamenti in cache | 7,99 | 8,25 | 8,80 |
| M02 piano completo, 1.800 colonne, media per operazione | 0,90633 | 1,12880 | 1,92942 |
| M03 piano completo, 1.800 colonne, media per operazione | 9,55854 | 9,57074 | 9,65184 |

Evidenze locali in `artifacts/h1/local-20261216/A`. Ogni replica M01 comprende 43 casi. M02 e M03 comprendono ciascuna 27 combinazioni per replica. I file summary.csv e ranges.csv conservano rispettivamente i risultati per replica e la dispersione fra repliche. Ripetere su banco controllato prima di confrontare le prestazioni.

### Acquisizione L00 e L08

Da radice, con una directory nuova per ogni prova, usare `scripts\run.cmd --h1-live L00 artifacts/h1/serie/A/L00/1` o `scripts\run.cmd --h1-live L08 artifacts/h1/serie/A/L08/1`. Al termine dei 10 s di avvio e 60 s di acquisizione la finestra si chiude. Una chiusura anticipata lascia il tentativo incompleto. Il processo restituisce errore anche in caso di perdita del focus durante la misura, ridimensionamento o blocchi mancanti.

L00 misura il costo della raccolta comune. L08 usa 32 pompe con valori testuali precalcolati e 36 connessioni. Il timer controlla ogni 10 ms la scadenza monotona dei blocchi da 100 ms. Applica solo l’ultimo blocco dovuto. Il file blocks.csv contiene tempi, byte UI e scadenze saltate. Il conteggio draws_node_0 osserva il passaggio del primo simbolo nel renderer predefinito. callbacks.csv registra i tempi delle callback UI. La presentazione effettiva rimane da misurare con una traccia esterna. memory.csv campiona il working set. summary.json riporta CPU, GC, tempi, dimensioni e hash. Verificare separatamente monitor fisico, backend, alimentazione e profilo prima di accettare una misura OPEN. Le prove Headless coprono avvio e chiusura anticipata, senza certificare FHD o UHD.

## M12H1A — Protocollo comparativo v1

**16/12/2026 · Piano definito, misure H1B aperte.** Riferimento iniziale M12G3C con roadmap, codice invariato in H1A. Il [registro dei 20 scenari](M12H1_SCENARIOS.csv) contiene comandi e parametri, senza risultati. Undici righe usano strumenti esistenti, nove definiscono prove su finestra visibile da strumentare in H1B. M05 e R02 condividono una singola invocazione per replica. Nessun launcher aggiuntivo.

### Preparazione e ordine di esecuzione

1. Estrarre in una cartella pulita, verificare SHA256SUMS.txt e registrare il suo digest. Identificare sorgenti e binari effettivi. Usare Windows locale, build Release fuori dal debugger, stessa versione esatta di SDK, runtime .NET 10 e Avalonia 12.0.5. Conservare output di dotnet --info, configurazione GC, architettura e opzioni di compilazione. Ripristino, compilazione, avvio e scrittura risultati sono fuori dai tempi operativi.
2. Fissare PC, CPU, RAM, GPU, driver, build OS, backend Avalonia effettivo, alimentazione da rete, profilo energetico, refresh, configurazione monitor, cultura it-IT e tema Industrial90. Chiudere carichi estranei. Annotare strumenti di profilazione e relative versioni. Un backend sconosciuto impedisce il confronto grafico. Usare NA solo per campi inapplicabili.
3. Per ciascuna replica creare artifacts/h1/<serie>/<build>/<id>/<replica> vuota. Eseguire i comandi CSV da radice, sostituendo {out} con il percorso univoco senza spazi. Conservare stdout, stderr e codice di uscita anche per M01. Associare a M05 e R02 la stessa cartella. R01 crea una sottocartella univoca. W01 scrive in artifacts/crt-monitor, registrarne la cartella effettiva. Mai sovrascrivere una prova fallita.
4. Eseguire in ordine di registro, un processo alla volta. Prima acquisire tre repliche indipendenti della baseline A. Se si introduce una modifica B in H1C ripetere sullo stesso banco con coppie A/B, B/A, A/B a processo nuovo. Lasciare 30 s tra processi e annotare eventuali pause ulteriori per temperatura o attività di fondo. Mantenere i warmup interni per ciascuna replica. Non usare il tempo del comando come costo della funzione.
5. Confrontare solo a parità di scenario, parametri, versione del driver di prova, dispositivo e profilo. Se cambia la strumentazione, rieseguire A con lo stesso driver di B. Il gate cumulativo e la diagnostica mirata matrix mantengono lo scopo già documentato. Un loro campione isolato non riempie automaticamente tre repliche.

### Carichi già disponibili

| ID | Dati e confini della misura | Controllo di completezza per replica |
|---|---|---|
| M01 | Suite senza argomenti, inclusi trend, gauge, selettore, marquee, LevelMeter, StripChart e StateTimeline. Valori base 2.000 warmup e 100.000 iterazioni. Per i casi specializzati fanno fede i cicli dei sorgenti Program e StripChartBenchmarks identificati da hash. | Salvare log integrale, etichetta, iterazioni e tempo di ogni caso. Nessun percentile ricostruito dal totale. |
| M02–M03 | AnalysisChart, 100.000 × 1 e 1.000.000 × 4. JIT su 10.000 × 1, generazione e indice una volta, altre azioni una volta prima del cronometraggio. Query/cache/cursori 1.000, piano pieno 10, pan e zoom 20, sparso 100. | Separare setup, canali, colonne e operazione. Conservare mean_ms, heap, GC e allocazioni per operazione. |
| M04 | CRT Neutral, Fast e Vignette, CRT06 e Plan. Composizione 30 + 100. Scorrimento 10 di riscaldamento e 2 × frequenza aggiornamenti a 10/30/60 righe/s. | 24 misure e 3 setup, controllo di parità pixel. Costo managed, esclusi upload e presentazione. |
| M05 + R02 | Oscilloscopio 512/4.096/65.536, riempimento e sovrascrittura singola o batch. Raster 960 × 420 DIP, legacy, roll e hold. | 6 righe di acquisizione, 27 raster e 27 PNG. Tenere separati ns/campione e ms/render. |
| R01 | Protocollo C1 in questa pagina. 320 × 30 DIP, 1/10/50 istanze, cached/digit/marquee, raster e vettoriale, 96/120/144/192 DPI. | 72 righe, 24 PNG, stato e manifest. P95 dell’intero gruppo. |
| R03, R04, R05 | 100.000 elementi per canale, 1 o 4 canali. StripChart e StateTimeline 960 × 420 DIP, AnalysisChart 960 × 640. Usare dati sintetici e modi dei rispettivi RasterBenchmark senza modifiche. | 24, 18 e 24 righe rispettivamente. R02–R05 a 96/144/192 DPI bitmap. Media per render, p95 solo dove emesso. |
| W01 | Monitor CRT fuori schermo Fast e Vignette, 60 righe/s, dopo 10 s di avvio 24 intervalli di circa 5 s per profilo. | Conservare fast.csv, vignette.csv e summary.csv. CPU in percentuale di un core e aggiornamenti bitmap separati dai frame presentati. |

Le misure storiche E5 e CRT sono riferimenti contestuali. Per attribuire un effetto a F3 o F5 servono versioni prima/dopo isolate con la stessa strumentazione. In loro assenza riportare solo il costo corrente.

### Finestra reale da predisporre in H1B

Due profili minimi per ciascuna variante L00–L08, schermo intero in primo piano. FHD = 1920 × 1080 fisici al 100%, UHD = 3840 × 2160 al 200%. Entrambi mirano a 1920 × 1080 DIP. Registrare area client effettiva e RenderScaling. Confrontare A e B entro lo stesso profilo. Eventuali scale 125% e 150% sono serie distinte. Una superficie bitmap da 192 DPI non dimostra l’esecuzione UHD. Monitor assente o sessione remota vanno registrati come prova locale mancante.

Per ciascuna variante partire da stato noto, 10 s di avvio, 60 s misurati, tre processi indipendenti per profilo. Usare tempo monotono e indice logico a partire da zero nella finestra misurata. Precalcolare dati e sequenze fuori misura. Negli aggiornamenti a 10 Hz programmare 600 scadenze a 100 ms. Registrare scadenze perse, ritardo e accorpamenti senza accelerare il replay. Fissare geometria e ordine di inserimento tra repliche.

| ID | Configurazione da riprodurre | Osservazione specifica |
|---|---|---|
| L00 | Stessa finestra vuota e stessa raccolta dati, nessun produttore. | Costo inattivo. Vietato dedurlo automaticamente dagli altri tempi. |
| L01 | 1, 10 e 50 marquee, 12 celle 7×9, passo 3,2 DIP, testo ciclico INDUSTRIAL90 0123456789, 180 ms, griglia 5 colonne da 360 DIP e passo verticale 96 DIP. | Intervallo tra avanzamenti per istanza, caratteri saltati, aggiornamenti superficie. |
| L02 | 1, 10 e 50 IndustrialLamp a 220 ms e poi 650 ms, separatamente. Dopo la misura distaccare tutte le istanze e osservare 5 s. | Ritardo rispetto al cambio fase atteso, fasi perse e iscrizioni residue. Verificare che il driver si fermi senza altri iscritti. |
| L03 | 10 DigitalGauge, aggiornamento in blocco a 10 Hz. Valore (k+i) modulo 100, i indice da zero. Ripetere con nome accessibile locale fisso e con valore costante 50 senza override. | Byte thread UI per blocco, numero di variazioni effettive e conservazione dell’override. Tenere uguale la presenza di client UIA. |
| L04 | Un grafico alla volta. TrendChart 1 serie con 600 campioni su 60 s, aggiungere 50 + 10 sin(k/10) a 10 Hz. Per StripChart, AnalysisChart e StateTimeline usare un canale dei fixture R03–R05 e avanzare la finestra di metà dominio di un campione a ogni tick da origine zero. | Separare append e pan. Registrare posizione finale e continuità del segnale. |
| L05 | Oscilloscopio Timed, 4.096 campioni, finestra 2.048 intervalli, sinusoide di periodo 64 campioni a 1 kHz, batch di 100 a 10 Hz. Roll e poi prova separata con hold dopo 300 blocchi. | Registrare batch ricevuti e interrogare la stabilità della traccia congelata. |
| L06 | Un CommandConfirmButton, un KeySwitch, una StackLight e un EquipmentIndicator nello stesso quadro. Alternare due stati host validi ogni 10 tick, lampada lampeggiante a 220 ms. | Registrare stati esatti nel fixture H1B. Zero richieste operatore causate dal solo aggiornamento host. |
| L07 | Un CrtTerminal visibile, cronologia piena e flusso W01, 60 righe/s, Fast e Vignette separati. | 3.600 righe programmate per prova. Righe effettive, batch, aggiornamenti bitmap e intervalli frame separati. |
| L08 | Profilo sintetico per HeatingPlantSim. Nodi 0–31 su griglia 8 × 4, passo 200 × 180 DIP. Collegare i a i+1 per i da 0 a 30 e i a i+8 per i da 0 a 4. Un BeginUpdate per tick, valori (k+i) modulo 100. | 32 nodi, 36 connessioni, 600 blocchi attesi. Verificare ultimo indice, ridisegni e documenti validi. Prova esterna del simulatore distinta in M24. |

### Evidenze e decisioni

Ogni replica conserva il manifest di input, hash SHA-256 di libreria, eseguibile di prova e fixture, parametri e ambiente, UTC iniziale, log grezzi, CSV e immagini disponibili. Calcolare il manifest dei risultati a scritture concluse, escludendo il manifest stesso. Per il riepilogo usare una riga per metrica, variante e replica con intestazione seguente.

```csv
series,build,scenario,variant,display,replica,metric,unit,n,value,status,raw_path,reason
```

Usare punto decimale e UTF-8. Stato OK solo con processo riuscito, profilo verificato, combinazioni univoche e complete, dati finiti, unità esplicite e controlli funzionali superati. Usare FAILED per errore, INVALID per ambiente o tracciato alterato, OPEN per misura mancante. Un dato assente resta vuoto con motivo. Conservare i tentativi scartati e ripetere in nuova cartella.

- H1B live registra per blocco ID, scadenza, inizio UI e fine applicazione. Ritardo = inizio meno scadenza, costo applicazione = fine meno inizio. Gli intervalli fra callback di rendering descrivono il ritmo UI. Solo una traccia di presentazione correlata consente di dichiarare frame effettivi o latenza fino allo schermo. Se indisponibile, lasciare aperta quella metrica.
- Acquisire delta CPU processo, allocazioni managed del thread misurato attorno al solo blocco sincrono, conteggi GC e working set iniziale/finale e di picco. Campionare memoria ogni secondo fuori dal percorso temporizzato. Tenere distinti memoria residente, allocazioni managed e memoria nativa. Registrare costo della raccolta con L00.
- Per i nuovi campioni grezzi ordinati usare rango ceil(0,95 × n) partendo da 1. Conservare la convenzione degli strumenti esistenti. Riportare n, mediana, p95 e massimo quando disponibili. Per ogni metrica confrontare le mediane delle tre repliche e mostrare anche minimo e massimo. Non aggregare profili diversi né presentare la mediana dei p95 come percentile globale.
- Riportare B−A e 100 × (B−A)/A, percentuale assente se A è zero. Se il segno cambia tra coppie o la variazione è compatibile con la dispersione, segnare esito inconcludente e ripetere. Nessuna soglia arbitraria. Per H1C richiedere collo di bottiglia riproducibile, modifica isolata, controllo di correttezza e parità grafica, nuova misura e ripristino in assenza di beneficio dimostrato.

> Riferimento storico M12F4B R2. Lo stato dei test e le prossime attività sono in [VALIDATION_STATUS.md](VALIDATION_STATUS.md) e [ROADMAP.md](ROADMAP.md); i riferimenti di lotto qui conservano il contesto tecnico storico.

> Nota di stato HANDOFF R1 (13/12/2026): le indicazioni di gate aperto o test non eseguiti nelle sezioni storiche si riferiscono alla rispettiva consegna. L’utente ha confermato il gate automatico cumulativo M11A5C positivo; non certifica retroattivamente gli ZIP archiviati. Evidenze finali non ricevute. Collaudi manuali e benchmark restano aperti. Vedi [M11_VALIDATION_RECORD.md](M11_VALIDATION_RECORD.md).

## CRT06A — software CRT optical benchmark (15/12/2026)

Il launcher storico CRT06A non è più distribuito. Per ripetere le sole misure usare `scripts\run.cmd benchmark --crt06a artifacts/crt06a-benchmark/<run>` (sostituire `<run>` con un nome nuovo); per le tre catture `scripts\run.cmd --render-crt06a artifacts/crt06a-preview`. Il gate generale `scripts\validate.cmd` comprende i test CRT e le 24 misure managed, oltre alle evidenze M13–M17. Chiudere altri carichi significativi e usare lo stesso PC e profilo energetico per confronti ripetuti. Il precedente protocollo con 62 casi mirati e ZIP di evidenza specifico CRT06A rimane storico, non è un prerequisito per C1.

I tre profili usano fosfori verdi, senza curvatura o maschera. Neutral disattiva gli effetti. Fast usa scanline al 40%. Vignette aggiunge una vignettatura con attenuazione massima del 18% agli angoli. Le tre catture mostrano i 95 caratteri stampabili in modalità normale, intensa e inversa. CRT06 reference e Plan su stesso runtime e stesso input, parità pixel prima delle misure. 30 warmup e 100 composizioni a frame costante per profilo/backend (forzate, non bitmap cache hit). Pipeline scroll: buffer pieno, 10 warmup, poi 2 s nominali ciascuno a 10/30/60 righe/s, una riga per aggiornamento; misura WriteLine + snapshot + rasterizzazione + composizione. 24 righe in benchmark.csv, 3 in setup.csv (10 costruzioni plan dopo warmup iniziale, payload lookup separato), environment.txt con OS/runtime/CPU/hash assembly. Timing Stopwatch, mean/p50/p95/max, managed bytes/update sul thread corrente, CPU process time e wall time per ogni scenario, ritardi rispetto alle scadenze. Sleep non garantisce precisione temporale, overhead GC/scheduler e ordine fisso influenzano risultati; ripetere se necessario. I byte managed non sono memoria residente o allocazioni native. CPU process ms/wall ms è l'equivalente di core occupati, non percentuale di tutto il sistema. Le catture desktop Avalonia sono separate dal benchmark e non sono una prova di throughput live; nessun upload bitmap, render UI, compositing GPU, input latency o timing end-to-end misurato. Obiettivo candidato p95 <5 ms per aggiornamento managed, non hard gate. Plan riusa 1.536.000 byte di buffer per faccia dopo il riscaldamento. La colonna lookup_bytes conta soltanto le tabelle ottiche. CRT06 continua ad allocare il risultato a ogni chiamata. Nella prova locale del 15 dicembre 2026 prima del riuso dei buffer a 60 righe/s, il p95 del Plan era 1,41 ms per Neutral, 1,84 ms per Fast e 2,04 ms per Vignette. Con il riuso dei buffer, la prova successiva ha misurato rispettivamente 0,95, 0,64 e 0,69 ms al p95, con 20.968 byte allocati per aggiornamento in scorrimento e zero per la sola composizione. Fast è il preset predefinito. Questi risultati sono riportati nel documento del pacchetto utente acquisito il 15/12/2026; non sono stati rieseguiti durante il consolidamento e i CSV originali non sono inclusi.

### Monitoraggio continuo del CRT in Avalonia

Eseguire `scripts\run.cmd monitor` dalla radice con .NET 10 e Windows PowerShell. La compilazione Release è seguita da due processi separati, Fast e Vignette. Il comando produce `fast.csv`, `vignette.csv` e `summary.csv` in `artifacts/crt-monitor/<run>/`. Per ricalcolare il riepilogo usare `powershell -NoProfile -File scripts/internal/summarize-crt.ps1 -Directory <run>` indicando il percorso della cartella.

Ogni processo riempie la cronologia, apre una finestra Avalonia fuori schermo e alimenta il terminale a 60 righe/s. Dopo 10 secondi di riscaldamento raccoglie 24 intervalli di circa 5 secondi. Il thread UI può raggruppare righe in ritardo in un aggiornamento. La colonna bitmaps conta gli aggiornamenti della superficie durante il rendering. La versione iniziale creava una bitmap per aggiornamento. La versione CRT09 riusa una WriteableBitmap BGRA per controllo e la rilascia allo spegnimento, al cambio di ottica e al distacco. Il monitor aggiorna direttamente CrtFace senza input o animazioni del laboratorio. La frequenza di presentazione sul display e i costi della GPU richiedono una prova separata.

- `cpu_core_pct` misura il tempo CPU del processo in rapporto al tempo trascorso. Il 100% equivale a un core.
- Il working set include le pagine residenti condivise. I byte privati misurano la memoria privata impegnata. Minimi e massimi sono campionati e possono escludere picchi tra letture.
- `managed_bytes` è la stima di GC.GetTotalMemory senza forzare raccolte. Le allocazioni includono tutti i thread del processo, Avalonia e la strumentazione. Le pause GC sono cumulative per intervallo. I conteggi per generazione includono anche le raccolte delle generazioni superiori.
- Confrontare più cicli di crescita e rilascio, i minimi dopo le raccolte e il numero di handle. Una prova di due minuti per profilo può evidenziare anomalie, ma non esclude perdite lente.

## M12E5 — Oscilloscope diagnostic benchmark

The [M12E5 run](M12E_VALIDATION.md) on 14 December 2026 recorded all 33 configurations. Performance review is pending.

`scripts\run.cmd --benchmark-oscilloscope artifacts/oscilloscope-benchmark` (also part of the E5 gate): for 512/4096/65536 capacity, prefill and then overwrite one capacity of indexed samples, single versus batch, with identical pre-generated blocks. Stopwatch elapsed, per-sample cost and current-thread managed allocation include acquisition validation and metadata updates, not fixture generation. Raster: 960×420 DIP, 96/144/192 bitmap DPI, legacy/roll/single-hold, three warmup and ten measured renders per configuration; window contains capacity/2 sample intervals for timed paths. Output 6 acquisition CSV rows, 27 raster CSV rows, 27 PNGs and runtime environment, in artifacts only. Detached platform raster diagnostic, not live compositor, monitor DPI, GPU or end-to-end frame rate. Managed allocations exclude native/other-thread allocations. No timing threshold or speedup claim before real measurements. Rerun on the same machine and backend for comparison; review software and actual monitor scaling separately.

## M12E2 — Planned oscilloscope measurements

See [M12E specification](M12E_OSCILLOSCOPE_SPEC.md), T24. Pre-E2 oscilloscope used List.RemoveRange on a full buffer; E2 uses bounded ring append and batch metadata coalescing. Batch validation stages the entire block. Measure rather than assume faster. Compare single/batch ingestion and raster rendering for 512/4096/65536 samples on the same machine and runtime; report allocations, density, DPI/backend and frame cost. No new timing results in E2.

## Bounded buffers

`TrendChart` and `StripChartRecorder` retain at most `MaxSamplesPerSeries` samples for each series.

`OscilloscopeDisplay` retains at most `MaxSamples` values.

When a capacity is reduced, existing buffers are trimmed immediately.

## Rendering density

`TrendChart` decimates only the visual sample set when the visible density exceeds the available horizontal pixels. Stored data remains bounded by the configured capacity.

## Benchmark smoke suite

```powershell
.\scripts\run.cmd benchmark
```

The suite measures:

- bounded trend-buffer ingestion;
- gauge state updates;
- selector state transitions.

The benchmark is diagnostic rather than a hard timing gate because timing varies by hardware and runtime environment.


## RC2 allocation optimization

The RC2 hot paths use:

- circular sample buffers with O(1) overwrite;
- dictionary-based series lookup;
- optional direct-series handles;
- lazy cursor readout generation until first access, followed by a single
  queued refresh for a burst of changes. Direct reads still return the latest
  value immediately. Bindings to `TrendChart.CursorReadout` need no polling.
- cached brushes and pens;
- cached selector labels;
- coalesced accessibility updates for rapidly changing values.

The benchmark reports both total allocation and allocation per operation. Results must be compared on the same machine, runtime and build configuration.


## RC6-C rendering hardening

### LED marquee

The marquee caches the complete scroll source. A timer tick:

- advances an integer offset;
- fills a reusable character buffer;
- creates only the new displayed string required by the Avalonia property.

Source padding is rebuilt only when text, visible capacity or end pause changes.

### Strip-chart recorder

Dense series are decimated according to plot width. The renderer:

- avoids LINQ;
- reuses frame, paper, grid and trace pens;
- preserves first/minimum/maximum/last per physical-width column and
  contiguous homogeneous-quality run, ordered by source index;
- retains quality transitions and never connects across bad/unavailable;
- limits an ordered, uninterrupted homogeneous series to at most four
  selected points per column, with duplicate indices removed.

Column budget is floor(logical plot width × render scaling), at least one;
no pixel-perfect equivalence is asserted for transformed/subpixel-offset
plots or nonzero stroke widths. M4 uses a streaming O(N) pass with O(1)
auxiliary state and no history-sized allocation; drawing uses one callback
per visible series. Repeated quality transitions or backwards timestamps
can increase the count above 4 × columns. Diagnostics and rendering use
the same traversal. Isolated samples are represented by a dot.

The M8 historical 1-point-per-pixel gate is explicitly migrated: for
100,000 ordered good samples and 900 columns, 1,800–3,600 selected points
are expected on the existing dense sinusoid; quality-break count and
segments-per-connected-run assertions remain. Benchmark timings/allocations
are pending execution on .NET; the previous stable baseline is not replaced.

The benchmark includes a 100,000-sample render-plan diagnostic.


### Quality-aware render diagnostics

`StripChartRenderDiagnostics` distinguishes:

- selected drawable points;
- estimated drawable segments;
- `Bad`/`Unavailable` quality breaks;
- uncertain points retained by the decimator (not all source uncertain points).

`EstimatedSegmentCount` counts lines only, not the initial dot of each path.
`QualityBreakCount` counts invalid visible samples, not the number of
contiguous dropout intervals.

This prevents point-count assumptions from being used as a proxy for trace
continuity.


## Final strip-chart scale contract

`TimeWindowSeconds` is the authoritative horizontal time span and
`MajorGridSeconds` is the requested manual grid interval (M9I3 may coarsen it
for density or select an adaptive step). No physical screen-millimetre
conversion is claimed by the control.


## Stable baseline measurement

The benchmark output produced from the validated `1.0.0` ZIP is the
authoritative stable performance baseline. Record it together with the
validation output before publication.

## M9E LevelMeter (candidate)

One dispatcher timer per attached meter runs only while a peak is above its
live value; no per-channel timer. Sample updates publish a read-only snapshot
and automation text, so allocations are not assumed negligible. Channel count
changes trigger measurement; value changes invalidate rendering. The benchmark
smoke suite includes two-channel sample + peak advancement without graphics.
Benchmark not executed in preparation environment; no throughput claim.

## M9I2 acquisition (candidate)

Single-series batch validation is O(N); a double-seconds block uses no extra
copy before insertion. Integer input stages at most
min(block length, capacity) normalized samples (stack/pool from I4); discarded prefix is still
validated. A full-size or oversized block replaces the ring tail directly,
with one clock publication (if changed) and one invalidate per nonempty
accepted block. Coverage scans O(retained). No new capacity or throughput
claim. Compare legacy single calls, double batches and microsecond batches
at 100k in I4, including memory and notification counts. Grid loop capped
at 10,000 vertical lines in I2; replaced by bounded axes in I3.

## M9I3 axes (candidate)

Window autoscale adds an O(retained samples) scan per GetEffectiveRange; no
history copy. Grid work is bounded to 120 ticks per axis; label measurement
and legend allocations are not assumed negligible. Benchmark I4 must measure
fixed vs window autoscale, hold on/off, adaptive/manual, axes and legend
on/off, 100k retained samples and multi-channel cases. Rendering cost and DPI
remain unmeasured; no latency or allocation claim.

## M9I4 targeted consolidation (candidate)

- Partial batches use at most two contiguous span copies into the ring,
  after caller validation. Full or oversized batches still copy only the tail.
- Microsecond batches stage up to 128 retained samples on the stack, otherwise
  rent scratch from `ArrayPool<SignalSample>` and return it in `finally`.
  The pool may rent a larger bucket and allocate on a miss; this is not a
  zero-allocation guarantee. No scratch storage is retained by any recorder.
- No change to ordering, atomic validation, retention, M4, axes, or public API.
- Deterministic xUnit coverage: 11 cases (ring parity, stack/pool threshold,
  oversized blocks, rejection in prefix/middle/tail, history isolation).
- Independent arithmetic ring model vs FIFO: 10,000/10,000 transitions passed;
  the C# tests, build and measurements have **not** been run here (no SDK).

### Run model and acquisition benchmarks

```powershell
.\scripts\run.cmd benchmark
```

The new cases use pre-generated 100k inputs, warm ring capacity, and current-
thread managed allocations. They compare seconds single-sample, seconds and
microsecond blocks of 100/1,000/100,000, plus one-sample microsecond batches.
They assert exact retained sample parity, clock publication counts (not actual
render counts), and M4 geometric budgets. M4 uses 1 and 4 channels with
100k samples per channel, 900 logical columns, diagnostic scale 1/1.5/2;
range measurements compare fixed, window-only and held autoscale on a 60s
window. Hold measurement is steady-state, not a dynamic contraction test.
Each planning/range case repeats 100 times. Times are diagnostic, not fixed
thresholds. Stopwatch overhead and pool misses may contribute to allocation.

### Run actual off-screen bitmap render diagnostic on desktop

```powershell
.\scripts\run.cmd --benchmark-strip-chart artifacts/strip-chart-raster
```

Uses the existing desktop platform bootstrap, no new dependencies. Writes
`artifacts/strip-chart-raster/strip-chart-raster.csv`, `environment.txt` and
24 PNGs. 1/4 channels x 96/144/192 bitmap DPI x four modes (fixed full,
auto manual, auto adaptive hold, auto traces-only); 3 warmups and 10 measured
renders per case at 960 x 420 logical units. Includes explicit bad/uncertain
intervals and a single-sample spike. PNG export is excluded from measurement.
Current-thread allocation excludes native and other-thread allocation.
Detached controls use the existing render-scaling fallback; bitmap DPI
is not live TopLevel.RenderScaling. The live window, compositor, frame
cadence, UI latency, per-monitor DPI and visual acceptance must still be
verified separately at M9J. No benchmark or raster output is shipped as a
measured result until the commands have been run on a desktop.

## M10B4 StateTimeline

`./scripts/run.cmd benchmark` includes cold plan, cache, exact durations and zoom with 1/4 channels × 100k events, at 900/1350/1800 columns. `scripts/run.cmd --benchmark-state-timeline artifacts/state-timeline-raster` produces 18 PNGs, a CSV and environment file under `artifacts/state-timeline-raster`. Detached raster DPI is not live monitor scaling. See M10_STATE_TIMELINE.md for budgets and acceptance; timings not yet measured.

## AnalysisChart offline benchmarks (M10E5)

Explicit opt-in: `scripts\run.cmd benchmark --analysis-chart artifacts/analysis-chart-benchmark 100000 1` or
`1000000 4`; up to 10M samples/channel only with sufficient memory.
`scripts\run.cmd --benchmark-analysis-chart artifacts/analysis-chart-raster` prepares 24 detached raster cases.
See [M10_ANALYSIS_CHART.md](M10_ANALYSIS_CHART.md#e5--performance-and-regression)
for metric definitions, limits, scenarios and output locations. All .NET
measurements remain pending; independent Python lookup counts are not timings.

## M10G current baseline

Marquee, lamp and both alarm families suspend animation timers on visual
detachment and resume according to the requested state on attachment. This
contract is covered by OperatorAndLifecycleTests (Headless scenarios). Cursor
notifications are reactive and coalesced in the presentation regression suite.
No actual latency, allocation or raster measurements are supplied for this
baseline. Use the existing benchmark commands and preserve run-specific CSV/PNG
evidence; see M10_VALIDATION.md.


### M12F3

Generated automation metadata retains one observable property-store registration per field instead of creating/discarding a style registration on each value change. Equal values are ignored; overridden values can be updated while not effective and replayed on resubscription. Existing semantic refresh timing and text formatting are retained (including scope acquisition); reduction in allocations and CPU cost has not been measured. Compare with E5 in M12H; do not infer runtime gains from the static change alone.

CRT11: il gate generale `scripts/validate.cmd` include il benchmark managed CRT06A con la libreria Release verificata, 24 misure + 3 setup. Nessun dato nuovo acquisito; p95 5 ms resta un riferimento candidato. Monitor live e UI/GPU sono misure separate.

## CRT11 FIX1 — display a matrice

Baseline utente validata 15/12/2026 (test PASS e visuale OK riferiti). `LedMatrixRaster` precalcola coverage e palette premoltiplicate, conserva bitmap e glifi e aggiorna i bit cambiati via XOR/TrailingZeroCount; copia il buffer intero solo se dirty. `LedMatrixDial` evita misura superflua quando capacità e lunghezza lo consentono; raster a riga singola, fallback vettoriale sopra 262.144 pixel, dispose al detach. `LedMarqueeDisplay` usa due copie Span e confronta la finestra prima di allocare/notificare. Memoria pixel stimata 9 B/pixel (coverage+BGRA+bitmap), esclusi overhead e copie del backend. Non è una misura.

### C1 — metodologia comparativa predisposta

Eseguire `scripts\validate.cmd matrix` (build Release, 6 test MatrixRenderingTests e benchmark). Non è necessario ripetere il benchmark CRT per acquisire questa misura. Il solo benchmark è accessibile con `scripts\run.cmd --benchmark-matrix artifacts/matrix-benchmark`. Il launcher mirato scrive `artifacts/matrix-validation/<run>/matrix-evidence.zip` con log build/test, conteggio MTP effettivo, manifest sorgente e benchmark verificato. Il solo benchmark scrive sotto `artifacts/matrix-benchmark/<run>/`: `matrix-benchmark.csv`, `environment.txt`, `status.txt`, 24 PNG e manifest SHA-256. Nessun risultato numerico allegato: attendere il run locale, non inferire accelerazioni.

| Dimensione | Valore |
|---|---|
| Backend | LedMatrixRaster.Update/Draw esistente; LedMatrixDial.DrawRow esistente (delegate privato creato una volta fuori misura; nessun percorso alternativo introdotto in libreria) |
| Carico | 1, 10, 50 istanze indipendenti; 320 × 30 DIP, 12 celle, passo 3,2 DIP, spacing 1, colore Industrial90 rosso, luminosità 0,9 |
| Scenari | `cached`: testo uguale; `digit`: ultima cifra ciclica a lunghezza fissa; `marquee`: finestre di testo prelevate da LedMarqueeDisplay.AdvanceForDiagnostics, identiche per i due percorsi, generazione esclusa dalla misura |
| DPI | 96/120/144/192, scala esplicita nella griglia raster e nel contesto RenderTargetBitmap; non è il RenderScaling di un TopLevel reale |
| Campioni | 12 warmup + 60 frame per caso, ordine backend alternato; 4 × 3 × 3 × 2 = 72 righe CSV; 4 × 3 × 2 = 24 PNG (solo una istanza, stesso frame finale, render effettivo) |
| Metriche | Media, mediana, p95 nearest-rank e massimo ms per frame aggregato; CPU processo, allocazioni managed thread corrente, incrementi Updates, byte logici BGRA copiati (`updates × width × height × 4`); zero update/copie per cached e vettoriale |

Il microbenchmark include Update/Draw, creazione/dispose del contesto, fondo e clip identici per i due percorsi; esclude setup, timer, layout, binding, generazione delle finestre marquee, PNG, compositing della finestra, GPU e upload fisico. I byte BGRA sono il payload copiato nella WriteableBitmap (non misure di stride/GPU), il tempo CPU è del processo e non una percentuale. Non usare il p95 come misura del singolo display nei casi multi-display. L'ambiente registra runtime/OS/CPU, architettura e hash degli assembly. Ripetere su stesso PC e profilo energetico per confronti stabili. Il gate completo verifica dimensioni PNG, combinazioni, manifest, hash e metriche finite/non negative, ma non impone una soglia di velocità o una identità pixel tra algoritmi diversi.

### Verifica visiva residua C1/H1

Confrontare i PNG a DPI uguali, con attenzione a forma, passo, gutter, colore, antialiasing e glifi; aprire la demo via `scripts\run.cmd` e verificare Matrix & marquee e i readout embedded durante resize, variazione testi e spostamento tra monitor con scaling diverso. Controllare il fallback reale con griglia abbastanza grande da superare 262.144 pixel (se non raggiungibile nel catalogo, usare un host diagnostico largo a DPI elevato); verificare il ritorno al raster e il detach. Le catture offscreen non dimostrano questi percorsi live. Conservare il renderer approvato; correggere esclusivamente regressioni riprodotte e registrate, poi M12F4G2B.
