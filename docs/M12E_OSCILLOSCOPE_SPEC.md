# M12E — OscilloscopeDisplay: contratto di acquisizione e visualizzazione

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


Stato: M12E5, implementate acquisizione, finestra Roll, macchina trigger, renderer, demo, consumer e gate di consolidamento. Specifica originaria M12E1 del 14/12/2026; i paragrafi E2–E4 descrivono il codice effettivo, E5 è documentato nel registro [M12E_VALIDATION.md](M12E_VALIDATION.md). Gate automatico M12E5 superato il 14/12/2026. Revisione visiva e prestazionale aperta.

## 1. Fonti e diagnosi

Fonti interne: [audit originale A6 e Prestazioni](M12_AUDIT_CLAUDE_ORIGINAL.md), [decisioni M12](M12_AUDIT_DECISIONS.md), `src/IndustrialControls.Avalonia/Controls/OscilloscopeDisplay.cs`, `BoundedSampleCollection.cs`, `SignalSample.cs`, `src/IndustrialControls.Avalonia.Demo/MainWindow.axaml[.cs]`, `tests/IndustrialControls.Avalonia.Tests/M6TrendAndScreenContractTests.cs` e `M8ReactivePropertyContractTests.cs`.

- Il renderer disegna 10 divisioni orizzontali e 8 verticali; `MapSample` calcola X = left + width × index/(count−1), indipendentemente da `TimebaseMilliseconds`. Il valore temporale è solo nel testo in alto.
- `DrawTrigger` disegna una linea orizzontale gialla limitata al plot; nessuna rilevazione di attraversamento. La traccia si comprime durante il riempimento, e i valori oltre scala vengono fissati al bordo.
- `List<double>` con rimozione in testa dopo ogni append a buffer pieno (O(N)); `SetSamples` filtra i non finiti prima del trim. `AddSample` rifiuta i non finiti. `MaxSamples` 16–65.536, default 512; `Samples`, `SampleCount`, `LastValue`, `ClearSamples` fanno parte del contratto. Cambio diretto di capacità già testato. La demo produce 192 valori e invoca SetSamples: non fornisce tempi di acquisizione.
- `Quality` è globale, default Good; oggi Bad/Unavailable sopprimono la traccia, Uncertain la colora in ambra. Nessun dato di qualità per campione. Metadata aggiornati ad ogni append. Una DrawLine per coppia.
- L'audit A6 chiede base tempi e trigger effettivi oppure eliminazione delle proprietà. La decisione M12 conserva l'API e realizza la prima soluzione con percorso legacy esplicito. Non reinterpretare silenziosamente i 192 valori demo come una frequenza misurata.

## 2. Perimetro e modalità

Una singola traccia, campionamento nominalmente uniforme a frequenza dichiarata dall'host; indici assoluti interi di acquisizione permettono di rappresentare perdite. Non è un driver ADC, non misura il jitter fisico, non genera dati né controlla la frequenza di un dispositivo. Niente emulazione multicanale, FFT, trigger avanzati, acquisizione da hardware o dipendenza da CrtTerminal in M12E.

| Modalità proposta | Sorgente | Asse X | Trigger |
|---|---|---|---|
| LegacySampleIndex (default) | API esistente AddSample/SetSamples | Distribuzione per indice, come oggi | Nessuna sincronizzazione; TriggerLevel solo riferimento, esplicitamente etichettato REF se disegnato |
| Timed | Campioni con indice e frequenza host | Tempo fisico relativo, finestra fissa 10 divisioni | Rising/Falling, Auto/Normal/Single, Roll senza trigger |

Nel renderer E4 il percorso legacy deve dichiarare SAMPLE INDEX / NO TIMEBASE (testo adattato allo spazio); non mostrare `ms/div` o TRIGGERED. TimebaseMilliseconds e TriggerLevel conservano getter, setter, binding e valori; non simulano acquisizione. La geometria e la palette di base restano Industrial90. Il cambio di intestazione è una correzione osservabile, non una rimozione API. Eventuali nomi pubblici e valori enum qui sotto sono proposti, da fissare all'implementazione.

## 3. Contratto numerico

Simboli: D = 10 divisioni orizzontali; s = TimebaseMilliseconds in **ms/div** (solo Timed); W = D × s / 1000 secondi; fs = frequenza in Hz (campioni/s); n = indice intero non negativo; Δt = 1/fs secondi. Calcolare differenze di indice prima della conversione a double: evitare di sottrarre due timestamp assoluti enormi. Nessun uso di DateTime.Now, Stopwatch o frequenza del refresh per la base tempi. Non promettere precisione maggiore di quella dei dati acquisiti.

Per una finestra di origine temporale a e larghezza grafica P in DIP:

```
t(n) - t(n0) = (n - n0) / fs
W = 10 * s / 1000
x(t) = plot.Left + P * (t - a) / W
V/div = (VerticalMaximum - VerticalMinimum) / 8
```

Il denominatore non è mai SampleCount. Calcolare in coordinate locali rispetto ad un indice di riferimento; valori estremi non rappresentabili devono produrre CONFIG INVALID, non coordinate NaN/Inf. Il modello non allarga la finestra quando mancano campioni. Per Roll, prima finestra ancorata al primo indice; quando la sua durata è superata, il bordo destro segue l'ultimo indice accettato. La regione non acquisita rimane vuota. Nessuna interpolazione oltre i dati. Indici consecutivi (differenza 1) possono essere uniti; indici saltati sono gap. I tratti fuori dalla finestra vengono tagliati solo tra campioni contigui utilizzabili.

Per un frame attorno a un attraversamento tT e posizione di pretrigger p in [0,1], a = tT − pW, b = tT + (1−p)W. x(tT) = left + pP. Default p=0,5 proposto. Con p=0 o 1 si conserva comunque la coppia di attraversamento; un campione fuori frame può servire all'intersezione al bordo, non diventa un valore inventato.

Budget conservativo di capacità per una cattura completa con campioni di bordo: C = ceil(W × fs) + 2. È un requisito sufficiente per trattenere una finestra uniforme e i campioni di bracketing, non il numero di campioni sempre visibili. Se non rappresentabile o C > MaxSamples, dichiarare BUFFER INSUFFICIENT per la cattura completa (nessuna falsa conferma); Roll/Auto parziale possono mostrare soltanto i punti disponibili, con indicazione esplicita. Non cambiare automaticamente fs, s o MaxSamples. Con fs > 0 finito, s > 0 finito e W > 0 finito, verificare anche Δt finito/positivo, prodotto W×fs finito e fattibilità prima di convertire in int.

| fs | s (ms/div) | W | Intervalli nominali | C | Capacità 512 |
|---:|---:|---:|---:|---:|---|
| 1000 | 10 | 100 ms | 100 | 102 | sufficiente |
| 1000 | 100 | 1 s | 1000 | 1002 | insufficiente |
| 5000 | 2 | 20 ms | 100 | 102 | sufficiente |
| 5000 | 100 | 1 s | 5000 | 5002 | insufficiente |

Esempio: fs=1000, s=10, W=100 ms, p=0,5, attraversamento tra n=1049 (−0,2) e n=1050 (+0,2) a livello 0. tT relativo a n=1000 è 49,5 ms; origine frame = −0,5 ms; termine = 99,5 ms. Il trigger è a 5 divisioni. Il frame richiede prehistory fino all'indice 999 (se disponibile) e posthistory fino all'indice 1100 per bracketing. Se l'acquisizione comincia a 1000, il pretrigger è incompleto: non dichiarare cattura completa. Esempio a 25 Hz: periodo 40 ms, 4 divisioni a 10 ms/div, 2,5 periodi per finestra. Per una sinusoide di frequenza f, fs/ f è il numero nominale di campioni per periodo: nessuna correzione di aliasing implicita.

## 4. Ingresso, buffer e compatibilità (E2)

Proposta originaria E1 (contratto E2 definitivo nel paragrafo seguente):

```csharp
// Proposta, non compilabile sulla baseline E1
scope.ConfigureTimedAcquisition(sampleRateHz: 1000);
scope.TimebaseMilliseconds = 10;
scope.AddTimedSample(sampleIndex: 1000, value: -0.2, quality: SignalQuality.Good);
scope.AddTimedSample(sampleIndex: 1001, value: +0.2, quality: SignalQuality.Good);
// Alternativa batch: sequenza di ScopeSample(long Index, double Value, SignalQuality Quality).
// UseLegacyAcquisition() esplicito per tornare alla modalità per indice.
```

- Frequenza finita positiva, dichiarata esplicitamente. Cambio di frequenza o modalità è una nuova sessione esplicita che azzera buffer, cattura e trigger; configurazione invalida rifiutata senza mutazioni. Nessun reset implicito per un binding legacy. Esporre modo/frequenza effettivi in sola lettura. Non mescolare le due API: append legacy in Timed restituisce false; SetSamples legacy in Timed segnala uso errato senza alterare dati; append Timed fuori modalità fallisce. Precisare eccezioni/risultati definitivi in E2. `ClearSamples` conserva configurazione ma azzera dati, indice iniziale, stato e cattura; Single disarmato.
- Timed: indice long ≥ 0, strettamente crescente anche fra blocchi, valori finiti, qualità enum definita. Indice ripetuto/regressivo o valore non finito: rifiuto, nessuna mutazione; host può omettere un indice per rappresentare dato mancante. Gap non sintetizzato. Bad/Unavailable con valore finito conservato come informazione diagnostica ma non utilizzabile per traccia/trigger. Uncertain visibile in ambra ma non eleggibile per trigger. Qualità per campione immutabile. Batch atomico rispetto alla validazione; ogni campione valido processato in ordine anche se il batch supera capacità. Empty batch no-op. Non assumere thread safety: mutazioni sul dispatcher UI; acquisizione off-thread trasferita dall'host come batch.
- Buffer circolare di capacità limitata, O(1) per append a capacità stabile, O(N) resize, O(N) scansione di frame; valutare estrazione generica del meccanismo BoundedSampleCollection, senza modificare il contratto SignalSample dei grafici. Conservare precisione long del nuovo indice. Evitare List.RemoveRange per singolo append; non fare copia completa del ring a ogni campione. O(N) per validazione/elaborazione batch, refresh UI/metadata coalescente. Nessun affidamento al rendering per rilevare trigger.
- Conservare proprietà, metodi, default e semantica osservabile legacy (inclusi scarto non finiti da SetSamples, ordine, trim, LastValue=0 a buffer vuoto). `Samples` conserva vista IReadOnlyList con ordine di acquisizione, anche se rappresentazione interna cambia; in Timed espone valori raw trattenuti (vista senza mutabilità); aggiungere accesso temporale separato. LastValue/SampleCount indicano sempre acquisizione, non ultimo frame congelato. Nessuna nuova API in E1. Trim immediato per capacità; il resize e la riconfigurazione geometrica temporale invalidano l'eventuale cattura, non riscalano una cattura vecchia come se fosse nuova.

### E2 — contratto implementato (prevale sulla proposta sopra)

`ScopeAcquisitionMode.LegacySampleIndex` e `Timed`, `AcquisitionMode` e `SampleRateHz` (`double?`) sono read-only direct properties. `ConfigureTimedAcquisition(double)` / `UseLegacyAcquisition()` iniziano sempre una nuova sessione; frequenze invalide (incl. reciproco non finito) lanciano ArgumentOutOfRangeException senza modificare la sessione. `AddTimedSample(long,double,SignalQuality=Good)` e `AddTimedSamples(IEnumerable<ScopeSample>)` restituiscono bool, batch atomico rispetto alla validazione (null argomento lancia). SetSamples legacy in Timed lancia InvalidOperationException. `ClearSamples` conserva configurazione e azzera origine. `TimedSamples` è vista live immutabile dall'esterno; `Samples` espone valori raw in entrambe le modalità. Due ring dello stesso tipo generico privato alla libreria, nessuna modifica al ring dei grafici. Legacy SetSamples usa staging bounded, anche su vista propria; batch Timed usa staging O(N) per validazione e append per ogni campione, un solo refresh. Nessuna sincronizzazione tra thread; niente mutazioni rientranti da enumerabili o notifiche.

`ScopeTimebase` calcola W = ms/div / 100, SampleSpan = W * fs, RequiredCapacity come double conservativo ceil(SampleSpan)+2, confrontabile con MaxSamples senza conversione intera fuori range. `ScopeTimeWindow` ancora Roll alla prima acquisizione finché W non è superata, poi all'ultimo indice; il calcolo locale sottrae long prima della conversione a double e divide per SampleSpan. Rifiuta coordinate non finite. Il resize non sposta l'origine della sessione. Non vengono calcolati frame trigger in E2. L'unico intervento sul renderer è il guard Timed con stato RENDER PENDING e senza traccia/trigger legacy; il renderer legacy rimane invariato fino a E4. Nessuna modifica demo.

32 casi nuovi E2 e 28 regressioni nel launcher `scripts\validate-m12e2.cmd`, non eseguiti; coprono T01–T09 a livello modello (diagnostica visiva/configurazione verticale resta E4). E3 integra la macchina su ogni AppendTimedValidated e i reset espliciti; verificare anche la reazione a cambi di qualità/configurazione e capacità. Minimo cumulativo atteso 1576; 212 nuovi casi differiti. 

## 5. Rilevazione del trigger (E3)

Su coppia adiacente in acquisizione (indice +1), entrambi valori finiti Good e qualità globale Good:

- Rising: v0 < L e v1 >= L.
- Falling: v0 > L e v1 <= L.
- Stima lineare `alpha = (L-v0)/(v1-v0)`; tT rispetto a n0 = alpha/fs. Calcolo robusto per estremi finiti, alpha in [0,1]. Non scattare su plateau a L, non scattare dal primo campione o attraversando un gap. Non introdurre isteresi di trigger o soglia rumore in questa fase.
- TriggerLevel finito; configurazione invalida impedisce catture, stato esplicito. Le variazioni di livello, fronte, p, timebase e capacità annullano il candidato e il frame precedente; non reinterpretare retroattivamente il buffer come nuovo trigger. Dopo un reset, la prima coppia nuova ammissibile è utilizzabile; prehistory esistente può essere usata se stessa sessione/frequenza. La scala verticale e il colore non cambiano l'istante di trigger. Qualità globale Bad/Unavailable/enum ignoto maschera la traccia e blocca trigger; Uncertain solo visualizzazione ambra, nessun trigger. Perdita qualità invalida il candidato in corso; una cattura storica eventuale è etichettata HOLD, mai qualità corrente.

| Modalità | Nessun attraversamento | Attraversamento valido | Fine cattura |
|---|---|---|---|
| Roll | Finestra scorrevole per tempo | Ignorato | Continua |
| Auto | FILLING poi FREE RUN se il tempo di acquisizione trascorso dall'armamento/ultima cattura raggiunge W, default timeout W | Riserva candidato e attende posttrigger | Pubblica frame e riarmamento automatico |
| Normal | WAIT; eventuale frame precedente marcato HOLD | Riserva candidato e attende posttrigger | Pubblica frame e riarmamento automatico |
| Single | DISARMED fino ad Arm(); poi WAIT | Riserva candidato e attende posttrigger | Congela frame; nuova cattura solo dopo Arm() |

Auto non avanza il timeout con clock di sistema; con acquisizione ferma non inventa un nuovo frame. In Auto durante WAIT mostra l'ultima cattura etichettata HOLD se esiste, altrimenti il plot parziale FILLING; fallback FREE RUN non è mai TRIGGERED. Il timeout non interrompe un candidato già accettato. Normal/Single restano WAIT se non ci sono dati sufficienti. Single Arm/Disarm sono azioni esplicite; mentre il frame è congelato il ring può continuare a ricevere dati (LastValue resta acquisizione). Disarm annulla candidato e conserva eventuale frame storico come HOLD; non invia comandi a hardware. Normal/Auto si riarmano dopo completamento, senza ricercare attraversamenti retroattivi.

Un candidato è accettabile solo se c'è prehistory temporale sufficiente al bordo a e capacità sufficiente C. Attendere acquisizione fino al bordo b e, se necessario, al primo campione successivo. Non ignorare gap interni: il frame può avere copertura temporale ma dati mancanti, e deve dichiarare GAPS / QUALITY; nessuna interpolazione attraverso quei tratti. Se il ring ha perso il bordo richiesto, il candidato è scartato, stato INCOMPLETE (Single resta armato), non cattura completa. Conservare al massimo un frame immutabile limitato alla capacità oltre al ring. Acquisizione/trigger state machine indipendenti da refresh e visibilità; nessun timer per campionamento.

### E3 — contratto implementato (prevale sulla proposta sopra)

- `TriggerMode` (`ScopeTriggerMode`: Roll default, Auto, Normal, Single), `TriggerEdge` (Rising default/Falling), `PretriggerFraction` (0.5 default, [0,1] finito) sono styled property; enum e frazione invalidi rifiutati. `CaptureState` e `CapturedFrame` sono direct property di sola lettura. `Arm()`/`Disarm()` restituiscono true solo in Timed Single, anche quando la configurazione diagnostica impedisce la cattura. Single congelato continua a ricevere raw; Arm riparte senza usare l'endpoint precedente e conserva il frame storico; Disarm annulla candidato e conserva lo storico come Hold.
- `ScopeTriggerEngine` viene invocato per ogni campione accettato dopo l'append al ring, mai durante il rendering. Calcolo attraversamento con normalizzazione per differenze fuori double; indice di riferimento = primo endpoint, frazione = alpha. Start/End in intervalli di campionamento locali: min(0, alpha−p×span), max(1, alpha+(1−p)×span), span=W×fs. Questi limiti estesi servono solo a includere entrambi gli endpoint. Frame immutabile con ultimo campione <= start e primo >= end (ricerca binaria), anche se fuori finestra; coordinate orizzontali ((n−n0)−alpha)/span+p. Verifica finitezza prima di disegnare in E4. Flags HasGaps/HasNonGoodQuality includono i campioni di bordo; non sintetizzare valori nei gap. Copertura temporale non implica continuità del segnale.
- `ScopeCaptureState`: Legacy, Roll, Filling, Wait, Capturing, FreeRun, Triggered, SingleHold, Disarmed, Hold, Incomplete, BufferInsufficient, ConfigInvalid, QualityBlocked. La diagnostica di timebase (compresa reciproca span non finita), livello non finito in modalità sincronizzata e capacità precede l'armamento; Roll non richiede livello valido. Qualità globale separata: in Roll non impedisce la finestra, ma E4 deve mascherare o colorare secondo qualità. Negli altri modi non-Good blocca il trigger. Prehistory mancante al crossing: ignorare e attendere un nuovo crossing; perdita del bordo durante un candidato: Incomplete. Un candidato valido ha precedenza sul timeout Auto; nessun timeout durante Capturing. Auto: Filling senza frame, Hold se frame precedente, dopo W da reset/ultimo completamento passa a FreeRun (finestra Roll live, frame precedente rilasciato); il timeout decorre dall'ultimo indice al reset, oppure dal primo campione se vuoto. Normal/Auto dopo completamento: Triggered, poi Hold mentre cercano nuovo crossing. SingleHold dopo completamento; disarmato con storico = Hold. Non attribuire qualità corrente a frame storico. E4 traduce gli stati in testo e marker.
- Configurazione (mode/edge/level/p/timebase/capacità) invalida frame e candidato, disarma Single, conserva raw. Reset sessione/Clear cancella tutto salvo configurazione; variazione qualità globale annulla candidato e resetta ricerca/timeout ma mantiene frame e stato di armamento/freeze. Vertical range/colore non modificano il frame. Non si ricalcola il trigger a posteriori dal ring. Prehistory della stessa sessione ammessa, con qualità per campione fornita dall'host; la qualità globale non riscrive campioni storici.
- Batch atomico rispetto a validazione E2; impostazioni lette una volta dopo staging, macchina elabora ogni campione, anche se espulso più avanti nello stesso batch. Direct properties/metadata pubblicati una volta per blocco, solo ultimo frame/stato (non stream di eventi). O(1) per campione eccetto completamento frame: O(log N) ricerca bordi e O(N) copia limitata alla capacità; un solo snapshot conservato dal controllo oltre al ring. Frame esterni restano immutabili. Nessuna animazione o timer. `RENDER PENDING` resta in Timed fino a E4, renderer e demo legacy invariati.
- 55 nuovi casi E3 + 32 E2 + 17 M6 + 11 M8 = 115 esecuzioni mirate nel launcher `scripts\validate-m12e3.cmd`; non eseguite. 12.000 verifiche matematiche indipendenti in Python di bracketing/capacità e 4 di interpolazione estrema, non test del codice .NET. Minimo cumulativo 1631, 267 nuovi casi differiti. T10–T20 coperti a livello modello con regressioni; T21–T24 ancora E4/E5. Il percorso difensivo Incomplete è previsto dal modello, mentre la perdita di prehistory durante una cattura a capacità stabile è prevenuta dal budget conservativo.

## 6. Renderer e semantica visiva (E4)

Griglia Industrial90 10×8; in Timed mostra ms/div (o unità equivalente chiara), riferimento trigger orizzontale, marcatore temporale verticale alla posizione p solo per cattura sincronizzata, indicazione stato esplicita (ROLL / FILLING / WAIT / FREE RUN / TRIGGERED / SINGLE HOLD / INCOMPLETE / BUFFER INSUFFICIENT / CONFIG INVALID e qualità). Distinguere HOLD di frame storico e ultima acquisizione; non chiamare TRIGGERED un semplice riferimento. Trigger fuori scala marcato come fuori scala, non spostato al bordo senza indicazione. Non mostrare un numero di trigger per una configurazione invalida. Scala verticale valida e finita; clipping reale dei segmenti, mai plateau clamped. No segmenti attraverso gap, Bad, Unavailable; Uncertain ambra, transizione esplicita. Campione isolato utilizzabile indicato come punto. Metadata accessibili includono modalità, stato, scala temporale solo se Timed, qualità e differenza tra valore acquisito e frame. Non cambiare tema, font, scocca o posizione della griglia senza collaudo.

Per alta densità, valutare riuso di StripChartDecimator: primo/min/max/ultimo per colonna fisica e run continuo; rilevazione trigger sui dati originali prima della decimazione, marker trigger indipendente. Non convertire long assoluti in double assoluti per il renderer. Cache di penne/brush immutabili, evitare allocazioni per campione, niente timer se non necessario. Eventuali modifiche di algoritmi condivisi richiedono parità TrendChart/StripChartRecorder. Nessuna dipendenza Skia nuova in M12E.

### 6.1 Contratto implementato E4

M12E4 — renderer temporizzato implementato, non collaudato: selezione read-only del frame sincronizzato immutabile o della finestra Roll/Auto live ammessa; Normal/Single senza frame non mostrano una traccia libera. `ScopeTraceProjection` conserva primo/minimo/massimo/ultimo per colonna fisica e run di qualità, con bracketing ai bordi e adiacenza esatta degli indici long. Clipping orizzontale e verticale reale, chevron fuori scala, gap e qualità, punti isolati; Uncertain ambra, Bad/Unavailable globali mascherano la traccia. Marker verticale solo su frame, riferimento orizzontale fuori scala esplicito, stati HISTORY/GAP/QUALITY, metadata distinguono raw e frame. Legacy resta default per indice, dichiarato SAMPLE INDEX / NO TIMEBASE; clipping corretto anche in legacy. Nessuna modifica al modello E2/E3, API pubblica, tema o demo; niente timer o dipendenze. 32 nuovi casi + 115 regressioni = 147 esecuzioni con `scripts\validate-m12e4.cmd`, non eseguiti. Debito C4–C8/D1–D3/E2–E4: 299 nuovi casi, 882 esecuzioni mirate incluse ripetizioni, minimo cumulativo atteso 1.663. Grafica C3–C8/D1–D3/E4 aperta; prossimo E5 (demo, benchmark, consumer e gate). Nessuna promozione.

Il walk specifico non modifica il decimatore del recorder: serve l’esatta adiacenza long e il mantenimento dei bracketing esterni. I segmenti Good–Uncertain usano ambra; Bad/Unavailable per campione non sono tracciati. Non vengono estrapolati punti. Auto Filling/FreeRun/BufferInsufficient e Roll possono visualizzare finestra live parziale, Normal/Single senza frame no. Lo stato grafico FILLING per Roll è derivato dalla copertura temporale, senza cambiare CaptureState. I chevron distinguono valori fuori scala dai segmenti effettivi. Le intestazioni sono clippate e possono essere abbreviate visivamente nei controlli stretti; metadata completi. Nessuna cattura raster ancora, T21–T22 verificati solo da test geometrici/contrattuali predisposti e layout Headless non eseguito; T23–T24 in E5.

## 7. Roadmap, gate e criteri di accettazione

| Lotto | Deliverable | Gate previsto |
|---|---|---|
| E1 (questo documento) | Specifica e caratterizzazione sorgenti, vettori numerici | Verifica statica baseline e formule, nessun codice |
| E2 | Modello campioni/tempo, ring e API compatibili | Test unitari input, precisione, capacità, resize, reset, legacy e batch |
| E3 | Macchina trigger indipendente dal renderer | Test deterministici crossing, pre/post, Auto/Normal/Single/Roll, gap e qualità |
| E4 | Rendering con timebase reale, clipping, decimazione e stati | Test geometrici, Headless con tema quando necessario, visual approval |
| E5 | Demo legacy + temporizzata, benchmark, gate cumulativo | Esempi misurabili e consumer NuGet, regression gate, PNG e collaudo reale |

Matrice minima da trasformare in test in E2–E5 (non test implementati o PASS E1):

| ID | Scenario | Esito atteso |
|---|---|---|
| T01 | Legacy append 20 a cap16; NaN/Inf; SetSamples; resize | 16 ultimi, LastValue 19, non finiti scartati, semantica legacy |
| T02 | fs=1000, s=10, indici a distanza 10 | 1 divisione indipendentemente da count |
| T03 | Roll con 11 campioni a 1 kHz, W=100 ms | 10% della larghezza, resto vuoto |
| T04 | Indici 100,101,104,105 | Gap tra 101 e 104, durata rappresentata 3 ms a 1 kHz |
| T05 | Duplicato, regressione, NaN, qualità ignota, blocco con errore | Nessuna mutazione |
| T06 | Indici adiacenti oltre 2^53 | Differenze preservate nel calcolo relativo |
| T07 | Cambio frequenza/modo, clear, resize; styled properties | Reset dichiarato; legacy invariato; nessun frame obsoleto reinterpretato |
| T08 | fs/s non finiti, prodotto fuori range, scala invalida | Diagnostica esplicita, coordinate finite o niente disegno |
| T09 | C=1002, MaxSamples=512 | BUFFER INSUFFICIENT, nessuna cattura completa |
| T10 | −0,2→+0,2 a L=0, fs=1000 | Rising a 0,5 ms dopo n0 |
| T11 | +0,2→−0,2 a L=0 | Falling a 0,5 ms; rising non scatta |
| T12 | 0→0, 0→positivo, negativo→0 | Nessun doppio trigger; solo ultimo caso Rising |
| T13 | Gap o endpoint Uncertain/Bad/Unavailable | Nessun crossing valido |
| T14 | p=0/0,5/1 e copertura pre/post | X trigger coerente; pubblicazione solo dopo copertura |
| T15 | Prehistory mancante o ring evicto | WAIT/INCOMPLETE, non cattura completa |
| T16 | Nessun trigger, Auto dopo W | FREE RUN, non TRIGGERED; niente avanzamento a input fermo |
| T17 | Normal senza attraversamento | WAIT o HOLD |
| T18 | Single Arm, cattura, nuove acquisizioni, nuovo Arm | Frame congelato e raw ancora aggiornato; nuovo frame solo su Arm |
| T19 | Batch grande con crossing che verrebbe espulso dal ring | Macchina processa in ordine; copia frame al completamento, indipendente dal batch |
| T20 | Qualità globale degradata e recuperata | Mascheramento/ambra e blocco trigger; nessuna cattura falsa |
| T21 | Picco di un campione, clipping, marker trigger | Estremi e posizione preservati, no plateau |
| T22 | Cambio dimensioni/DPI, header lungo, bounds piccoli | Griglia e testi dentro bounds; nessun falso tempo legacy |
| T23 | Demo 25 Hz, fs=1000, 10 ms/div | 4 div/periodo, 2,5 periodi per finestra |
| T24 | Benchmark 512/4096/65536, singolo e batch, software/DPI | Stessa macchina/configurazione, confrontare tempo, allocazioni, costo rendering, metadata; nessuna soglia arbitraria prima delle misure |

Il gate E5 deve registrare i conteggi effettivi di E2–E4 e recuperare almeno i 180 nuovi casi C4–C8/D1–D3 differiti, minimi cumulativi M12D3 = 1544, M12E2 = 1576, M12E3 = 1631, M12E4 = 1663 (attesi, non eseguiti), oltre alle regressioni E4/E5; le verifiche visuali C3–C8/D1–D3 restano aperte. Non promuovere la release. Preservare evidenze originali, escludere artifacts/bin/obj e altri output rigenerabili dallo ZIP. Nuovi controlli approvati, incluso CrtTerminal, solo post-M12H.

## E5 — consolidamento predisposto

Vedi [M12E_VALIDATION.md](M12E_VALIDATION.md). I 7 casi nuovi includono l’esempio nominale T23, le quattro modalità, Auto DC, Single dopo wrap e confronto con Legacy. Il gate ha superato tutti i 1.670 test, inclusi i 306 casi prima differiti. T24 ha registrato 33 scenari. Restano aperti il confronto con il rendering dal vivo e la valutazione delle misure.
