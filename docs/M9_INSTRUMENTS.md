# M9 — Estensione del catalogo strumentale

> Nota di stato HANDOFF R1 (13/12/2026): le indicazioni di gate aperto o test non eseguiti nelle sezioni storiche si riferiscono alla rispettiva consegna. L’utente ha confermato il gate automatico cumulativo M11A5C positivo; non certifica retroattivamente gli ZIP archiviati. Evidenze finali non ricevute. Collaudi manuali e benchmark restano aperti. Vedi [M11_VALIDATION_RECORD.md](M11_VALIDATION_RECORD.md).

Stato: M9B1–B3 implementato e accettato dall’utente il 13/12/2026: tutti i test passati e stile approvato. Conteggio e log non forniti. M9B4 estende il piano; M9C implementato, da collaudare; M9D implementato, da collaudare insieme a M9C su richiesta dell’utente; M9E implementato, da collaudare; M9F implementato, da collaudare; M9G implementato, da collaudare; M9H1–H3 implementati, da collaudare; M9I1 implementato, da collaudare; M9I2 implementato, da collaudare; M9I3 implementato, da collaudare; M9I4 implementato, benchmark e collaudo da eseguire; M9J prossimo.
Baseline: ZIP IndustrialControls-main.zip, metadati runtime e NuGet 1.0.0.
La documentazione riporta 167 test per la release stabile; la copia allegata
comprende anche IndustrialDiagram. Il numero effettivo di test della copia
corrente deve essere misurato prima di modificare il runtime.

## Obiettivo e riferimenti

Realizzare o potenziare otto strumenti con funzionalità confrontabili con
[QtIndustrialWidgets](https://github.com/paolosereno/QtIndustrialWidgets),
mantenendo C#, .NET 10, Avalonia 12.0.5 e l'identità Industrial90.
[Riferimento funzionale](https://github.com/paolosereno/QtIndustrialWidgets/blob/main/docs/widgets.md),
consultato il 13 dicembre 2026. Non è stato fissato uno SHA di commit upstream;
prima della verifica di parità congelare il riferimento. Entrambi i repository
dichiarano licenza MIT. Nessun sorgente o asset Qt importato in questa fase.
Se in futuro si riutilizzano porzioni sostanziali di codice, preservare copyright
e testo di licenza applicabili.

## Analisi della baseline

| Richiesta | Implementazione presente | Decisione proposta |
|---|---|---|
| SevenSegmentDisplay | Eredita LedMatrixDisplay; il tema usa TextBlock monospaziato, non segmenti geometrici. | Conservare tipo e proprietà pubbliche; introdurre un renderer vettoriale dedicato. |
| TankDisplay | IndustrialDiagram contiene simboli Tank e SteamDrum, con fill semplificato. | Nuovo strumento autonomo; lasciare invariata la semantica dei diagrammi. |
| ValveIndicator | IndustrialDiagram contiene un simbolo Valve. | Nuovo indicatore autonomo non interattivo. |
| LevelMeter | LinearGauge è monovalore; GaugeBase offre range, unità e soglie. | Nuovo controllo multicanale; valutare helper interni condivisi. |
| IndustrialSwitch | IndustrialToggleSwitch, IndustrialRockerSwitch, SpringReturnSwitch, SelectorSwitch. | Nuovo controllo configurabile senza rimuovere o rinominare i tipi esistenti. |
| ThumbwheelSwitch | Nessun equivalente per modifica indipendente delle cifre. | Nuovo controllo operatore. |
| IndustrialSlider | Slider Avalonia con interlock, valore e unità; tema orizzontale. | Estendere il tipo esistente in M9H. |
| StripChart | StripChartRecorder e TrendChart condividono TimeSeriesControlBase. | Potenziare StripChartRecorder in M9I; nessun nuovo tipo duplicato. |

## Regole trasversali

- Nessuna rottura dell'API 1.0.0; preservare membri ereditati, binding e semantica
  degli strumenti esistenti. Versionamento proposto: 1.1.0 alla release M9;
  definire il percorso prerelease prima di cambiare i metadati, gli script
  e i test che richiedono letteralmente 1.0.0.
- Rendering vettoriale DrawingContext e template Industrial90; superfici
  solide, incassi, cornici, contrasto, niente dipendenze Qt o font segmentati
  obbligatori. Risorse tematiche coerenti con il progetto.
- StyledProperty per input bindabili, DirectProperty per stati derivati
  quando opportuno. Reazione anche ai cambiamenti via binding e stile.
  Non rimuovere binding durante normalizzazione.
- Indicatori: nessun comando verso il processo; condizioni ignote, guasti e
  fuori scala non confusi con stati normali. Conservare valore grezzo;
  separare geometria saturata, qualità e classificazione di processo.
- Comandi: separare cambiamento del valore e conferma operatore quando
  pertinente; nessun feedback applicativo deve produrre un comando implicito.
  Interlock, read-only e disabled non sono equivalenti; tutte le vie di
  input operatore devono rispettarli. Nessun comando reale verso PLC.
- Stati significativi leggibili senza dipendere esclusivamente dal colore;
  metadati automation, focus, tastiera e accessibilità.
- Nessun thread di acquisizione; per le evoluzioni temporali usare tempo
  esplicito testabile e valutare timer UI limitati al ciclo di vita visuale.
- Nessuna modifica globale ai controlli preesistenti per convenienza.
  Estrarre helper interni solo quando la semantica risulta compatibile.
- La demo mostra ogni stato e variante con esempi riproducibili; guide API,
  catalogo, changelog, gate package e consumer aggiornati per ogni tranche.
  Conservare gli screenshot correnti; aggiungerne di nuovi dopo la verifica.
- Ogni incremento: ZIP integrale, controlli di integrità, manifest SHA-256,
  evidenza dei test realmente eseguiti. Nessun esito di compilazione presunto.

## M9A — Contratti e baseline

- Inventario dei tipi, tema, demo e test; eseguire il gate locale ufficiale.
- Fissare commit upstream per confronto puntuale delle API e degli edge case.
- Definire convenzioni numeriche, stato non disponibile, formati, regole
  di input e criteri di compatibilità; mantenere i dettagli non approvati
  come proposte.
- Definire i casi visivi minimi (normale, guasto, limiti, small size,
  ridimensionamento e DPI 100/125/150/200%).
- Uscita: contratti approvati e baseline corrente misurata.

## M9B — SevenSegmentDisplay

B1: modello puro delle sette barre a–g e maschere per 0–9, segno, spazio e
caratteri supportati. Punto decimale separato dalla cifra, segno meno esplicito.
Definire capienza, overflow, NaN, infinito, arrotondamento, zero negativo.
Verificare il significato storico di Digits (il formato attuale lo usa come
larghezza comprensiva del separatore decimale quando gli zeri sono attivi).
Non cambiare silenziosamente Text o gli altri contratti esistenti.

B2: geometria poligonale ridimensionabile, spessore e inclinazione, segmenti
spenti visibili, colori e luminosità coerenti, unità disegnata separatamente
con testo leggibile. Conservare template sostituibile, fallback legacy se
necessario e nessuna modifica a LedMatrixDisplay/LedMarqueeDisplay.

B3: demo confronto vecchio/nuovo, cifre, segni, zeri, unità, limiti e overflow;
test delle maschere, formato, proprietà reattive, resize e clipping.

### M9B — contratto realizzato (accettato, non release)

Nota successiva M12C4: con limite e zeri iniziali attivi si riserva spazio al segno rimuovendo un solo zero di padding; senza limite vale il formato storico descritto sotto. I trattini sono ora segmenti vettoriali anche isolati o interni, non fallback tipografico. Le altre regole M9B restano valide.

- Il tipo continua a ereditare LedMatrixDisplay; nessun membro precedente
  rimosso. `Text` mantiene la formattazione precedente (cultura invariant,
  incluso il formato personalizzato per gli zeri). Il valore non viene
  troncato o saturato. `Digits` senza zeri rimane nominale; con zeri è una
  larghezza minima che include il punto, ma il segno viene aggiunto dal
  formatter .NET. `SetCurrentValue` evita di sostituire il binding di Text.
- `LimitToDigits` (default false): se true, confronta la lunghezza del testo
  numerico già formattato (segno e punto inclusi, unità esclusa) con Digits.
  Mostra `OF` in caso di superamento, senza alterare Value o Text. Un valore
  non finito mostra `Err` indipendentemente dal limite; anche con Digits=1
  i messaggi sono ridimensionati per restare visibili. Il valore grezzo e
  il testo completo restano accessibili. Lo zero negativo e l'arrotondamento
  sono quelli del formatter storico .NET, non una nuova aritmetica.
- `ShowInactiveSegments` (true), `SegmentThickness` (0.18, 0.10–0.25 della
  larghezza), `SegmentSlant` (0.10, 0–0.25 unità orizzontali per unità
  verticale). LedColor, Brightness e CharacterSpacing ereditati. A luminosità
  zero non sono disegnati segmenti visibili, inclusi quelli spenti. MatrixSize
  rimane API ereditata ma non determina le sette barre.
- Modello interno `SevenSegmentModel`: sette maschere a–g, punto separato
  dalla cifra, segno meno, messaggi; riconosce testo numerico invariant ed
  estrae Unit solo se coincide con il suffisso. Testo manuale non numerico
  rimaneva visibile con fallback tipografico in M9B (superato da [M12F4B](M12F4B_SEVEN_SEGMENT.md): Err, blank, segno + e migrazione alla matrice). Nessun
  font è necessario per cifre, segno, punto o stati Err/OF; la sola unità
  usa oggi un font; il fallback testuale storico è stato rimosso in F4B. `AccessibleReadout` include lo stato
  in chiaro; il tema propone nome e help text automation (da provare).
- `SevenSegmentDial` è un helper pubblico per AXAML, non un nuovo strumento.
  Sette poligoni smussati in coordinate 48×84; cache delle geometrie per
  spessore e frame per input. Scala uniforme, allineamento destro, clipping
  al riquadro; il punto occupa spazio aggiuntivo. Cornice Industrial90
  precedente conservata. Nessun cambio a LedMatrixDisplay o LedMarqueeDisplay.
- Demo: tab Lamps & LED, sezione VECTOR SEVEN-SEGMENT con 8 esempi. Test
  xUnit aggiuntivi di modello, formato, stato, geometria e contratto AXAML.
  39 casi xUnit dichiarati, non eseguiti. Non sono test di rendering headless
  o pixel comparison.
- Gate richiesto: build/test Windows, ridimensionamento anche stretto, DPI
  100/125/150/200%, unità e colori, leggibilità delle barre sottili,
  accessibilità, verifica binding live. Screenshot precedenti storici;
  nessuna nuova immagine Avalonia effettiva senza eseguire il runtime.
- Scelte ancora da validare con l'utente: capienza opt-in, rappresentazione
  Err/OF, geometria iniziale, spessore e inclinazione di default. Parità
  upstream non certificata: commit Qt non fissato, nessun codice importato.

## M9C — TankDisplay (implementato, collaudo aperto)

C1: `Minimum`, `Maximum`, `Value` grezzo, `Quality` (SignalQuality esistente),
`NormalizedLevel` e `LevelState` osservabili, `Reading` snapshot coerente.
Valore iniziale NaN (ignoto, non vuoto). Range finito crescente; saturazione
solo geometrica. Il valore grezzo rimane invariato anche fuori scala.

C2: direttiva dell'utente 13/12/2026: soltanto cerchio e rettangolo raccordato.
`Shape=Circle` preserva 1:1; `RoundedRectangle` usa `AspectRatio` larghezza/altezza
0.35–3 (default 0.8), `CornerFraction` 0–0.5 della dimensione minore (default 0.14).
`Material=Liquid` (default) o `Granular` (trama deterministica, superficie piana);
`FillBrush` indipendente dallo stato. Entrambe le sagome usano clipping nativo
Avalonia, scala graduata verticale e fino a quattro marcatori esterni. La quota rappresenta
l'altezza del materiale, non il volume. Cornici Industrial90, colori pieni.

### Contratto delle soglie e qualità

`Thresholds` è un record immutabile opzionale; sostituirlo in un'unica operazione.
M12C7 conserva `TankThresholds(LL,L,H,HH,h)` e aggiunge `CreateOptional(high: 80, highHigh: 90, hysteresis: 2)` per configurazioni parziali. Le proprietà nullable `LowLowLimit`, `LowLimit`, `HighLimit`, `HighHighLimit` distinguono null (disabilitata) da NaN (invalida); le proprietà double legacy proiettano NaN per quelle assenti.
Le soglie presenti devono essere finite, nel range e strettamente ordinate secondo LL/L/H/HH. `h` finita e >= 0, al massimo metà della distanza minima fra soglie presenti adiacenti, in unità della scala; nessun vincolo di coppia con zero/una soglia. Con una soglia l'host deve scegliere un'isteresi che consenta il rientro operativo desiderato. La configurazione vuota disabilita tutti i marcatori e gli allarmi di soglia.
Non sono ammessi riordino, correzione o limitazione silenziosi. Configurazione
invalida produce INVALID CONFIG, non rende i marcatori e azzera l'isteresi;
il livello resta visibile se range e misura sono validi. `null` disabilita le soglie.
Le condizioni configurate hanno memoria indipendente: ingresso a uguaglianza,
uscita a soglia +/- h (con h=0, oltrepassare la soglia per uscire). Con misura Good,
fuori scala prevale BELOW/ABOVE RANGE; altrimenti LL/HH precedono L/H.
Cambio range o configurazione azzera la memoria. Uncertain conserva il valore
visibile attenuato e stato UNKNOWN; Bad/Unavailable o valore non finito mostrano
assenza di misura, non livello zero. Tutte le qualità non Good azzerano la memoria.
Nessuna funzione di sicurezza o latched alarm: le decisioni di processo sono
responsabilità del sistema ospitante.

C3: demo Gauges con tre geometrie/orientamenti comandati dallo stesso slider
(-10..110, soglie 10/20/80/90, isteresi 2); esempi vuoto, pieno, uncertain e
unavailable. Test xUnit per stato, limiti, isteresi, qualità, range, configurazione
atomica e geometria matematica; gate tema/demo esteso. Il collaudo grafico
richiede Avalonia in esecuzione (incluso clipping reale, DPI, leggibilità).
Non sono stati eseguiti build/test .NET nel container, SDK assente.

## M9D — ValveIndicator

D1: tipi saracinesca, sfera, farfalla, regolazione; stati Unknown, Closed,
Open, Transit, Fault. Posizione percentuale indipendente dallo stato.
Nessuna inferenza tra stato e apertura, nessuna emissione di comandi.

D2: simboli vettoriali in orientamento orizzontale e verticale, attacchi
tubazioni facoltativi, attuatore, indicazione analogica opzionale. Stati
distinti tramite tratteggio, contorno, riempimento, testo o simboli.

D3: demo di matrice tipi/stati, apertura 0/42/100%, dato invalido e
incongruenze di telemetria, test di proprietà e assenza di interazione.

D1–D3 implementati nel candidato M9D: ValveIndicator, ValveIndicatorModel,
ValveDial e tema Industrial90. Kind Gate/Ball/Butterfly/Control; State e Position
indipendenti con qualità separate. Stato discreto Bad/Unavailable visualizzato
come Unknown senza alterare la proprietà State. Posizione non finita o con qualità
Bad/Unavailable non disponibile; Uncertain mantiene il dato con attenuazione.
Position fuori 0–100 conserva il dato numerico e satura solo la barra. Controllo
finecorsa opzionale (CheckEndPositions=false, EndpointTolerance=1 punto
percentuale, intervallo [0,50)); confronta solo dati Good validi e non cambia lo
stato. Open al 42% è ammesso per default. Simboli HMI originali non certificati
P&ID; orientamento della tubazione ruotato, testo e barra restano leggibili.
ShowPipes, ShowActuator, ShowPosition indipendenti. Matrice demo 4×5 più sette
casi speciali; nuovi test xUnit. Utente autorizza prosecuzione senza collaudo M9C;
M9C e M9D restano entrambi aperti per build, test e verifica visuale cumulativi.

## M9E — LevelMeter

E1: modello di canale, etichetta, valore, qualità, stato di scala e picco
indipendenti. Scala comune, unità, soglie warning/error configurabili.
Definire overload all'ingresso nello stato critico, gestione NaN e infinito.

E2: barre continue e segmentate, verticale e orizzontale, canali
mono/stereo/multicanale. Rendering proporzionale con segmenti spenti.
Peak hold opzionale, durata e decadimento in unità/secondo; test
deterministici mediante avanzamento del tempo. Nessun timer per campione.

E3: demo dB, percentuali e segnali indipendenti; picchi, sovraccarichi, dati
mancanti. Benchmark allocazioni e throughput, senza sostituire i test.

### Contratto realizzato M9E (candidato, collaudo aperto)

- `LevelMeter` passivo con `LevelMeterChannelCollection` osservabile e bindabile;
  ogni `LevelMeterChannel` ha `Label`, `Value`, `Quality` bindabili. Una stessa
  istanza di canale mantiene il picco quando viene riordinata; rimozione o
  sostituzione della collezione azzera la memoria dei canali interessati.
- Scala comune in unità ingegneristiche, min/max finiti con intervallo finito
  positivo; warning e overload opzionali (`NaN` disabilita ciascuna soglia),
  soglie incluse nella scala, warning strettamente inferiore a overload se
  entrambe presenti. Al raggiungimento esatto della soglia cambia lo stato.
  Valore grezzo conservato, grafica saturata ai limiti. Nessuna conversione
  implicita da ampiezza a dB. Qualità separata dallo stato: Uncertain visibile
  attenuato; Bad/Unavailable e non finiti senza barra né valore numerico.
  Configurazione scala errata esplicita, non corregge i dati.
- `MeterStyle` Segmented/Continuous; `Orientation` Vertical/Horizontal;
  `SegmentCount` 2–100, default 20. Segmenti parzialmente accesi per mantenere
  proporzionalità; zone verde/giallo/rosso, scala graduata, readout testuale
  e croce sui canali non validi. `ShowInactiveSegments` governa anche le zone
  spente in modalità continua. Renderer adatta proporzionalmente l'intero
  strumento; riservare spazio sufficiente per molti canali.
- Picco per canale, solo qualità Good, limitato alla scala, parte dal campione
  corrente. Alla discesa da un massimo stabile riparte il hold; al nuovo
  massimo riavvia il hold; dopo la scadenza decade in unità/s senza passare
  sotto il valore corrente. Dati non affidabili o configurazione mutata
  azzerano/reinizializzano il picco. Nessun latch di allarme: overload è
  indicazione istantanea e non sostituisce un sistema di allarmi.
- Un timer dispatcher per meter (50 ms) attivo solo con picco superiore al
  livello e controllo attaccato; arrestato al raggiungimento del livello o
  distacco. Tempo monotono Stopwatch; `AdvanceTime` per controlli non
  attaccati, rifiuta durate negative e uso contemporaneo al clock automatico.
  Il distacco sospende il tempo. Aggiornamenti su UI thread, nessuna garanzia
  di acquisizione eventi tra campioni; picchi non sono uno storico di processo.
- Demo Gauges: mono con slider, stereo dB, continuo, orizzontale a 5 canali
  con overload e qualità differenziate. Benchmark smoke due canali con
  aggiornamento e avanzamento esplicito, non misura il rendering. Test
  xUnit predisposti; build, test, benchmark e rendering ancora da eseguire.
  Nessun sorgente Qt importato. Prossimo M9F, gate cumulativo M9C–M9E aperto.

Verifica statica M9E: baseline M9D CRC e 158/158 SHA-256 corretti;
10 XML ben formati, 13 riferimenti TemplateBinding presenti nei tipi C#;
30 casi xUnit predisposti (non eseguiti). Tutti i sorgenti dei controlli e
file di test preesistenti byte-identici; tema preesistente identico al di
fuori del nuovo blocco. Nessun SDK .NET nell'ambiente.

## M9F — IndustrialSwitch

F1: configurazione leva/bilanciere, due o tre posizioni stabili. Posizione
centrale stabile distinta dal ritorno a molla di SpringReturnSwitch.
Coperchio di protezione, interlock, disabled, eventuale read-only e LED
separato dallo stato del comando. Definire regole di precedenza.
Coperchio chiuso: nessun comando operatore cambia posizione; apertura o
chiusura del coperchio non produce da sola un cambio posizione.
Feedback programmatico indipendente dal blocco di input.

F2: grafica Industrial90, orientamento, etichette, coperchio aperto/chiuso,
LED, mouse e tastiera; animazione opzionale puramente visuale.

F3: demo e matrice combinatoria degli input, focus, accessibilità, interlock,
protezione chiusa, disabled e aggiornamenti via binding.

### Contratto realizzato M9F (candidato, collaudo aperto)

- Nuovo `IndustrialSwitch`, non sostituisce toggle, rocker, selector o spring return.
  `Position` enum Off/Center/On: Off e On non cambiano significato tra 2 e 3 posizioni.
  Center in modalità 2 è esplicitamente invalido, preservato senza correzioni
  o commit impliciti; la selezione di un estremo valido consente il recupero.
- `Position` e `IsGuardOpen` sono TwoWay di default. `TrySelect` usa
  SetCurrentValue e genera SelectionCommitted solo se la posizione cambia
  effettivamente. Aggiornamenti applicativi, cambio configurazione, spia e
  coperchio non generano commit. Il commit è locale, non un ack PLC; l'host
  decide i comandi e non deve duplicare la scrittura via binding ed evento.
- Blocco: disabled effettivo (anche parent), read-only, interlock, coperchio
  presente e chiuso. Stessa precedenza per StatusText. Il coperchio è movibile
  anche sotto interlock, non in disabled/read-only; non forza OFF e conserva
  la posizione. La rimozione della protezione non modifica IsGuardOpen.
- Renderer vettoriale passivo, leva o bilanciere, rotazione di 90° per
  orizzontale (OFF a sinistra, ON a destra); lampada esistente indipendente.
  Comandi tramite pulsanti di posizione e protezione nativi, non click sul
  simbolo. Frecce/Home/End con focus sul controllo, Tab e Space/Enter sui
  pulsanti. Nessun wrap o ritorno a molla. Animazione opzionale rinviata.
- Demo: otto esempi in Operator Controls, 49 casi xUnit predisposti (32
  combinazioni del gate, 7 posizioni/configurazioni, 10 Fact). Test reali
  di input, re-templating, binding e accessibilità da eseguire sul runtime.
- Interlock e protezione sono regole HMI, non funzioni di sicurezza certificate.
  Nessun sorgente Qt importato. Prossimo M9G; gate M9C–M9F aperto.

## M9G — ThumbwheelSwitch

G1: modello a cifre indipendenti, precisione fissa e conteggio intero scalato
per evitare accumulo di errore floating-point. Configurazione proposta 1–9
cifre, segno opzionale, zeri iniziali, unità, range operatore. Nessun riporto
o wrap implicito tra cifre (da approvare). Valore rappresentabile e limiti
operatore sono due concetti distinti.

G2: modalità immediata e con conferma (proposte), valore pendente e confermato
distinti, annullamento, overflow, stato fuori limiti, interlock, keyboard
navigation, selezione cifra, digit entry, pulsanti +/−. Rotella disabilitata
di default, se supportata. Aggiornamenti applicativi non emettono commit.

G3: rendering tamburi, numeri, pulsanti e punto decimale; demo setpoint e
calibratore, limiti negativi e positivi, risoluzione e conferma; test di
aritmetica esatta, range, focus e input bloccato.

### Contratto realizzato M9G (candidato, collaudo aperto)

- `ThumbwheelSwitch : TemplatedControl`, `Value` decimal TwoWay e modello
  interno `ThumbwheelDomain` a conteggio intero long scalato per 10^DecimalPlaces.
  1–9 cifre, 0–Digits−1 decimali, segno opzionale; zeri iniziali obbligatori.
  Indici delle cifre da sinistra (0 = più significativa). I pulsanti variano
  la magnitudine, non il valore algebrico: su −12.5, + sull'ultima cifra dà
  −12.6. Arresto a 0 e 9, nessun riporto/wrap. Segno indipendente; niente
  zero negativo, per partire da zero comporre prima la magnitudine.
- `Minimum`/`Maximum` decimal nullable: intersezione dei limiti con il dominio
  discreto, estremi inclusivi. Configurazioni senza alcun valore esatto sono
  invalide. Dati applicativi con precisione in eccesso/overflow non vengono
  arrotondati o troncati: dashes, stato esplicito, valore originale leggibile
  e modifica bloccata finché l'host corregge il dato o la configurazione.
- `CommitMode=Explicit` di default. `PendingValue` separato, APPLY soltanto
  per valore modificato e nei limiti; CANCEL ripristina Value. In questa
  modalità sono ammessi passaggi intermedi rappresentabili fuori limite per
  comporre valori validi, ma non la loro conferma. Immediate rifiuta ogni
  singola modifica fuori limite: per recuperi multistep usare Explicit.
- Cambi effettivi di Value, configurazione, modalità, read-only, interlock
  o abilitazione effettiva scartano il pendente; nessun commit da tali
  aggiornamenti. L'host conserva l'autorità sul valore; SetCurrentValue
  per non sostituire i binding. `ValueCommitted` notifica un cambio locale
  riuscito, non un ACK PLC. Assegnazioni identiche di Value non producono
  una notifica: l'host può chiamare CancelEdit per invalidare l'editing.
- Template Industrial90: tamburi a finestre avorio, pulsanti nativi per cifra,
  modulo segno, punto fisso, contorno ambra sulla cifra selezionata e valore
  locale confermato separato. StackPanel PART_Wheels dedicato ai figli creati
  dal controllo, PART_Apply/PART_Cancel opzionali per il tema; nessun timer,
  animazione o rotella. Tastiera del controllo: frecce, Home/End, 0–9 (anche
  tastierino), Enter/Escape. Tab raggiunge i pulsanti nativi. Rebuild solo
  per cambio geometria (Digits/DecimalPlaces/AllowNegative) e re-templating.
- Otto demo e 40 casi xUnit predisposti. Gate M9C–M9G aperto; collaudo
  di AXAML, focus, binding TwoWay decimal, input e re-templating non eseguito.
  Nessun sorgente Qt importato. Prossimo M9H IndustrialSlider.

## M9B4 — Estensione del piano dopo accettazione M9B

Decisione utente: tutti i test passati; SevenSegmentDisplay segue lo stile
Industrial90 ed è apprezzato. Conservare il suo approccio vettoriale e la
coerenza con il tema, senza imitare Qt. Non sono stati forniti log, numero
esatto di test, screenshot o verifica puntuale DPI/accessibilità. Non dedurre
che questi controlli specifici siano stati eseguiti. Questa tranche è solo
progettuale; M9C resta il prossimo incremento produttivo.

### Confronto IndustrialSlider (M9H)

Fonti upstream: [IndustrialSlider](https://github.com/paolosereno/QtIndustrialWidgets/blob/main/docs/widgets.md#industrialslider)
e regole Controls nello stesso documento, consultate il 13/12/2026. La
parità è documentale; nessun sorgente Qt importato, commit non congelato.

Nostro codice: `IndustrialSlider.cs`, `Industrial90.axaml` (PART_Track),
`M5OperatorControlContractTests.cs`. Il tipo sealed eredita Slider, usa Value,
Minimum/Maximum, SmallChange/LargeChange, snap-to-tick, Title, Unit,
DecimalPlaces, FormattedValue e IsInterlocked/InterlockReason. Il template
impone orientamento orizzontale e mostra un solo valore e i due estremi.
RefreshState assegna direttamente IsEnabled = !IsInterlocked: va verificato
il rispetto del disabled impostato dall'host e dei relativi binding.

H1: conservare Value quale setpoint, senza introdurre una seconda sorgente
scrivibile indipendente. Feedback opzionale, qualità e classificazione del
fuori scala, assenza distinta da invalidità, delta assoluto e soglia
configurabile. Nessun allarme automatico: l'host decide ritardi, filtri e
azioni. Limiti operatore distinti dal range di scala; regole per recupero
verso i limiti da un valore già fuori limite. Rifiutare setpoint non finiti
secondo un contratto binding-safe, dopo verifica della compatibilità.

H2: mantenere Slider e il tema sostituibile, layout Industrial90 orizzontale
predefinito e nuova variante verticale. Scala, tacche, marcatori SP e PV
geometricamente distinti, unità, soglie, stato di deviazione non solo a
colori. Feedback assente: percorso visuale e funzionale legacy. Verificare
IsDirectionReversed, resize e clipping. Nessun nuovo tipo pubblico duplicato.

H3: contratto di input e commit. Modifica da binding non equivale a comando
operatore. Definire evento dedicato a fine gesto, capture loss, focus,
keyboard repeat, disabilitazione/interlock, read-only e update applicativi
durante il drag. Non cambiare silenziosamente click/rotella legacy; eventuale
modalità a trascinamento esclusivo e wheel policy opt-in. Non sovrascrivere
IsEnabled/binding applicativi. Test anche con host disabilitato, cambio range,
feedback non valido, accessibilità e demo di comando/risposta simulata.

### M9H1–H2 — Prima tranche implementata (candidato)

- `IndustrialSlider` resta `sealed : Slider`. `Value` conserva la semantica
  legacy e il binding nativo TwoWay; `RangeBase` 12.0.5 rifiuta NaN/Inf
  mantenendo il valore effettivo precedente e limita Value al range. Non
  viene sostituita la coercizione nativa del setpoint.
- `ShowFeedback` (false), `FeedbackValue` (double?, null), `FeedbackQuality`
  (Good), `DeviationThreshold` (double?, null) sono opzionali. Delta assoluto
  in unità ingegneristiche, deviazione quando delta > soglia; uguaglianza
  non genera deviazione. Nessun allarme, filtro, ritardo o scrittura PLC.
  Qualità Bad/Unavailable sopprime marker e delta; Uncertain mantiene marker
  e testo ma non produce diagnosi quantitativa; fuori scala con qualità Good
  conserva il valore grezzo e satura soltanto la geometria. Null distinto da
  NaN/Inf. Stato disponibile in `FeedbackReading`.
- `ShowScale` false; `ScaleDivisions` 4 (1–20), scala visibile anche quando
  ShowFeedback o Orientation=Vertical. `IndustrialSliderScale` è passivo,
  con chevron SP, rombo PV, banda/linea di deviazione, tacche e testo;
  direzione verticale e inversione seguono la semantica di Track. L'asse
  usa margini nominali del tema, non misura un template sostitutivo.
- `IsReadOnly` false. Coercizione IsEnabled sui metadati del solo tipo
  IndustrialSlider preserva il valore base dell'host; interlock e read-only
  impediscono l'input nativo tramite lo stato disabled, ma non gli update
  applicativi. Conservato il test legacy su IsEnabled. Da validare con
  binding reali, parent disabled, UI automation e drag in corso.
- Dieci esempi aggiunti nella demo, 37 casi xUnit predisposti. Nessun test
  .NET eseguito: SDK assente. Verifica visiva, DPI, allineamento e resize aperti.
- M9H3 completa il contratto di comando sotto descritto. Gate cumulativo M9C–M9H aperto.

### M9H3 — Comando operatore differito (candidato)

- Default legacy: `DeferOperatorCommit=false`, `OperatorMinimum=null`, `OperatorMaximum=null`.
  Il normale Slider mantiene `Value` live, i binding esistenti, click, tastiera e tema.
  Attivare DeferOperatorCommit o impostare almeno un limite abilita l'input gestito:
  non esiste una seconda sorgente scrivibile del setpoint.
- `PreviewValue` è sola lettura e temporanea. Durante il gesto il Track del tema
  Industrial90 mostra l'anteprima tramite binding OneWay; SP e diagnostica PV
  restano riferiti al Value confermato. `OperatorStatusText` mostra limiti o PENDING.
  Con limiti non validi, `InterlockText` mostra `COMMAND BLOCKED` e
  `OperatorStatusText` specifica `INVALID OPERATOR LIMITS`. La descrizione
  accessibile include entrambi gli stati e l’eventuale feedback.
  Temi custom devono replicare il binding condizionale e il PART_Track nativo.
- Intervallo operatore = intersezione dei limiti opzionali con Minimum/Maximum.
  Limiti non finiti, disgiunti o invertiti bloccano i comandi; un intervallo puntuale
  è ammesso. La configurazione non modifica Value. Il valore applicativo può essere
  fuori limite; un gesto verso l'intervallo raggiunge il bordo o un punto interno,
  un gesto che peggiora la distanza non cambia nulla. Nessun commit fuori intervallo.
- Input pointer gestito in tunnel prima del comportamento nativo: click sul Track,
  trascinamento con offset di presa, cattura esplicita, orientamento e inversione.
  Snap a tacche esplicite (anche non ordinate) o frequenza; in caso di conflitto
  i limiti hanno precedenza sullo snap. Tastiera: frecce/Page/Home/End, ripetizioni
  dello stesso tasto accumulate nell'anteprima, commit al rilascio; Escape annulla.
  La rotella non diventa comando; il percorso legacy non viene modificato.
- Perdita di cattura/focus, detach, retemplate, update effettivo di Value,
  cambio range/configurazione, disabled, interlock o read-only annullano il gesto.
  La modifica in-place della collezione Ticks non è una configurazione atomica;
  sostituire la collezione sul thread UI e configurare la modalità a riposo.
- `ValueCommitted` (PreviousValue, Value, Origin Pointer/Keyboard/Automation/Explicit)
  emesso una volta per variazione effettiva e autorizzata. `TryCommitOperatorValue`
  accetta una richiesta esatta e valida (non applica snap); `CancelOperatorGesture`
  annulla. Automation RangeValue passa attraverso il gate in modalità gestita;
  in modalità legacy non produce il nuovo evento. Il range esposto da automation
  resta quello della scala. `ValueChanged` non è una conferma operatore: il binding
  TwoWay può comunque propagare aggiornamenti applicativi. Nessuna conferma PLC,
  funzione di sicurezza o garanzia di esecuzione remota. L'host deve applicare
  autorizzazioni e validazione proprie e non usare ValueChanged come comando PLC.
- Tre demo aggiuntive e 47 casi xUnit di modello/API/automation peer predisposti; routing e input reale,
  UI automation, DPI, binding TwoWay e capture loss da collaudare sul runtime.
- Nessun sorgente Qt o Avalonia copiato; verificati contratti sorgente Avalonia
  12.0.5 per Slider, Thumb, Track, input, MouseDevice, TouchDevice e RangeBaseAutomationPeer.
  Non pubblicare NuGet con i metadati storici 1.0.0.

Riferimenti tecnici fissati alla versione della dipendenza: [Slider](https://github.com/AvaloniaUI/Avalonia/blob/12.0.5/src/Avalonia.Controls/Slider.cs), [Track](https://github.com/AvaloniaUI/Avalonia/blob/12.0.5/src/Avalonia.Controls/Primitives/Track.cs), [RangeBase](https://github.com/AvaloniaUI/Avalonia/blob/12.0.5/src/Avalonia.Controls/Primitives/RangeBase.cs), [InputElement](https://github.com/AvaloniaUI/Avalonia/blob/12.0.5/src/Avalonia.Base/Input/InputElement.cs). Nessun sorgente upstream importato.

### Confronto StripChart (M9I)

Fonti upstream: [StripChart](https://github.com/paolosereno/QtIndustrialWidgets/blob/main/docs/widgets.md#stripchart)
e [guida tecnica](https://github.com/paolosereno/QtIndustrialWidgets/blob/main/docs/strip_chart.md),
consultate il 13/12/2026. Il riferimento propone acquisizione multicanale,
tempo intero, aggregazione per pixel con estremi, interruzioni, batch e
stabilizzazione della scala. Non si assume identità di API o prestazioni.

Nostro codice: StripChartRecorder e TrendChart condividono TimeSeriesControlBase,
SignalTraceSeries, SignalSample e BoundedSampleCollection. Buffer circolare,
capienza 10–100.000 campioni, timestamp double in secondi, AddSample per nome
oppure handle, qualità Good/Uncertain/Bad/Unavailable. Recorder ha IsRunning
che rifiuta inserimenti in pausa, carta chiara, MajorGridSeconds e diagnostica
di decimazione. TrendChart ha cursore e legenda a schermo. Prima di M9I1 il recorder
campiona ogni N-esimo punto, non garantisce gli estremi; conserva le rotture
per qualità esplicita, ma rifiuta NaN/Inf prima di registrare il campione e
non rileva intervalli temporali lunghi. AutoScale considera tutta la storia
visibile per serie (anche campioni fuori finestra); ShowGrid e ShowLegend
sono ereditate ma non consultate dal renderer del recorder. Timestamp fuori
ordine non rifiutati dal percorso base; nessuna API batch nel recorder.

I1 (candidato implementato): definire modello di render-plan puro, decimazione first/min/max/last
(M4-like) per colonna fisica e ordine temporale, deduplicazione, stabilità
in scorrimento. Conservare picchi, rotture Bad/Unavailable e resa Uncertain;
definire priorità dropout rispetto al picco nella medesima colonna. Render
plan e diagnostica devono usare lo stesso algoritmo. Test di spike, bucket,
DPI frazionario, finestra, capienza, avvolgimento e limiti di vertici. Il gate
storico si aspetta circa un punto per pixel e conteggi esatti: mantenere un
percorso legacy compatibile oppure migrare esplicitamente i test con evidenza
comparativa, senza abbassare la copertura.

**Contratto effettivo M9I1.** `StripChartDecimator.Walk` visita i campioni
nella finestra inclusiva e divide per colonna, qualità omogenea e continuità.
Primo, minimo, massimo, ultimo sono ordinati per indice e deduplicati;
a parità di estremo vince il primo indice. Il bordo destro appartiene
all'ultima colonna. Colonne = floor(larghezza DIP × RenderScaling), minimo 1;
questa è una discretizzazione locale, non una garanzia di identità raster.
Bad/Unavailable (o dato non finito se passato direttamente al modello)
interrompono il percorso, anche nella stessa colonna. Good/Uncertain
separano le aggregazioni, ma restano collegati con tratto incerto se almeno
un estremo è Uncertain. I punti isolati sono visibili. Timestamp regressivi
già accettati dalla base interrompono la linea, senza riordinare i dati.

Il budget 4 × colonne vale per serie monotona e qualità omogenea senza
interruzioni: ogni nuovo tratto può richiedere punti aggiuntivi. L'algoritmo
è lo stesso per rendering e diagnostica; nessuna allocazione proporzionale
alla storia nel piano. Il buffer, l'API di acquisizione, l'autoscaling e
il tema non cambiano. Il vecchio gate M8 circa un punto/colonna è migrato
esplicitamente; mantenuti i test di continuità e aggiunti test di picchi,
ordine, finestra, DPI, wrapping e qualità. Demo statica da 10.000 campioni,
due spike di 1 ms, tratto incerto e dropout. Gate .NET/visuale/benchmark aperto.

I2 implementato: mantenuto AddSample(double seconds) e pausa. Le API
AddSamples(handle, ReadOnlySpan<SignalSample>, allowNonFiniteDropouts=false),
AddSampleMicroseconds e AddSamplesMicroseconds usano il tempo di acquisizione
(non l'orario di arrivo) relativo a un'origine comune stabilita dall'host.
Microsecondi long nell'intervallo inclusivo ±2^51 (circa ±71 anni); normalizzazione
in double seconds, non nuovo storage intero. Origini diverse non sono convertite
implicitamente. Batch non decrescenti per canale, anche rispetto all'ultimo
campione acquisito; duplicati ammessi. Validazione atomica prima di modificare
il buffer; rifiuto dell'intero blocco con indice zero-based del primo errore.
RejectOutOfOrderSamples=false conserva l'API legacy; true rifiuta regressioni
nei singoli AddSample esistenti. Nessun riordino della storia preesistente.
Un batch accettato pubblica LatestTimeSeconds al massimo una volta e invalida
una volta; aggiornamento del tempo globale al massimo raggiunto. Buffer
limitato 10–100.000, espulsioni FIFO incluse quelle interne a un batch lungo;
result AcceptedCount/EvictedCount/RetainedCount/RejectedIndex. GetSeriesCoverage
restituisce conteggio ed estremi temporali della storia trattenuta, compresi
marker invalidi, non un certificato di continuità. Pausa rifiuta tutti i nuovi
blocchi. Chiamate sincrone sul thread UI; host responsabile della sincronizzazione,
nessuna coda di acquisizione o servizio di trasporto. Le API batch possono
opt-in per Bad/Unavailable con payload non finito; legacy rifiuta sempre.
MaximumGapSeconds nullable >0 finito: intervalli strettamente maggiori della
soglia (secondi binary64) interrompono M4 prima del bucketing. TemporalBreakCount
interno conta regressioni e gap fra campioni validi visibili; dropout espliciti
sono contati separatamente. Nessun cambiamento grafico ordinario alla carta;
protezione provvisoria della griglia da mancato avanzamento e oltre 10k linee.
Demo deterministica M4 convertita a batch e nuova demo 80/70/10, gap e dropout.
29 nuovi casi xUnit predisposti; build e collaudo aperti. Il range autoscale
sulla finestra e l'eventuale rientro stabilizzato restano I3, come da roadmap.

I3 implementato: asse orizzontale relativo al bordo destro (zero) o secondi
acquisizione dall'origine comune, asse verticale numerico comune, legenda di
serie visibili con unità e indicatore +N se lo spazio non basta. ShowGrid,
ShowLegend e ShowAxes indipendenti; etichette sovrapposte saltate, plot ritagliato,
assi/legenda soppressi in layout molto compatti. Carta e penne Industrial90
invariate. AdaptiveGrid false conserva passo manuale richiesto, coarsened per
densità con multipli interi; true usa 1–2–5. Massimo 120 tick per asse;
passo verticale adattivo; estremi etichettati come fallback se nessuna tacca
maggiore è rappresentabile. Header riporta passo effettivo quando c'è spazio.
Autoscale considera solo campioni finiti Good/Uncertain di serie visibili nella
finestra inclusiva; range comune e margine 8%, fallback range configurato,
protezione valori costanti. AutoScaleHoldSeconds (default 0) abilita espansione
immediata a unione dei range e contrazione dopo intervallo di acquisizione
osservato, non tempo di parete. Valutazione a render/GetEffectiveRange; non è
un filtro di ogni campione né un timer. Reset su cambio scala/finestra/serie
visibili e ClearSamples. Pausa non fa trascorrere il tempo del hold. Nessuna
normalizzazione tra unità differenti, nessun asse per canale o orologio UTC.
GetEffectiveRange virtualizzato nella base; override solo nel registratore.
Due demo statiche ulteriori e griglia adattiva nel recorder live; 25 casi
xUnit predisposti. Variante dark, spessore configurabile e assi separati
non introdotti; preservare identità cartacea e non duplicare TrendChart.
Build, collaudo grafico, benchmark e misure DPI ancora aperti.

I4 implementato: copia bulk del ring in al massimo due segmenti contigui,
conversione microsecondi con stack fino a 128 campioni trattenibili e pool
oltre tale soglia (restituito in finally, anche in caso di rifiuto).
Nessun cambio API, tema o algoritmo M4. 11 casi xUnit predisposti; 10.000
transizioni del ring confrontate con FIFO di riferimento mediante modello
aritmetico indipendente, non esecuzione C#. Benchmark core esteso con
matrice 100k, blocchi 1/100/1000/100000, parità completa del buffer e conteggio
notifiche clock; M4 e range per 1/4 canali e scale diagnostiche 1/1.5/2.
Benchmark raster separato nella demo (24 scenari, CSV e PNG); DPI bitmap
non equivale a DPI di una finestra collegata. Tutte le misure .NET e
collaudo visivo restano aperti; M9J prepara il gate cumulativo.

## M9J — Consolidamento e release

- Gate cumulativo .NET Release, regressioni dei controlli 1.0.0, test nuovi,
  AXAML e binding reali, demo completa, DPI e dimensioni minime.
- Benchmark mirati alle nuove superfici ad alta frequenza.
- Aggiornare README, catalogo, documentazione API, accessibilità, performance,
  screenshot e changelog; aggiornare in modo coordinato metadata release,
  test, gate NuGet, simboli, smoke consumer standalone.
- Proposta 1.1.0 soltanto dopo accettazione visiva e validazione del pacchetto;
  fino ad allora nessuna promozione della baseline stabile.

## Stato della consegna M9A

Verifica ZIP originale: CRC tutti i file superati; unica radice
IndustrialControls-main; 146 file. Nessun manifesto SHA-256 originale trovato.
Il nuovo manifest certifica la copia consegnata, non la provenienza del ZIP
originale. Nessuna modifica a runtime, test o metadati package.
SDK dotnet non disponibile nell'ambiente di preparazione, quindi compilazione
e test non eseguiti. Il gate della baseline resta da eseguire su Windows.

### Verifica statica M9B (storica, prima del collaudo utente)

- CRC M9A e 147/147 hash SHA-256 verificati prima della modifica.
- XML di AXAML, csproj e props ben formato; non equivale a compilazione AXAML.
- 10 maschere numeriche controllate dal sorgente contro le barre attese.
- 10 riferimenti TemplateBinding trovati nei tipi C# parent/base.
- Tema fuori dal blocco SevenSegmentDisplay byte-identico a M9A;
  LedMatrixDisplay.cs e LedMarqueeDisplay.cs byte-identici.
- 39 casi xUnit nuovi non eseguiti; baseline cumulativa non rieseguita.

### Verifica statica M9F

Baseline M9E: CRC e 164/164 hash SHA-256 corretti. Tutti i 117 sorgenti C# preesistenti (compresi test e demo code-behind) invariati; tema e demo invariati fuori dai nuovi blocchi. XML ben formato in 10 file AXAML/csproj/props. Verificati 20 riferimenti TemplateBinding del nuovo controllo, 7 proprietà di destinazione del dial, 4 nomi template-part e 8 istanze demo. Queste sono verifiche strutturali, non compilazione AXAML. Nuovi test: 49 casi predisposti, non eseguiti. SDK .NET assente; restano da verificare build, binding effettivi, input e rendering, incluso tema personalizzato e disabilitazione ereditata.

### Verifica statica M9G

Baseline M9F: CRC e 168/168 hash SHA-256 corretti. Tutti i 121 sorgenti C#
preesistenti invariati; tema e demo byte-identici fuori dai nuovi blocchi.
10 XML ben formati, 7 riferimenti TemplateBinding, 3 template-part e 8
istanze demo confrontate con le proprietà registrate. Nuovi file: controllo,
modello e test. 16 Fact e 24 InlineData (40 casi xUnit) predisposti, non
eseguiti. Nessun SDK .NET nel container. Verifiche strutturali non equivalenti
a build o test funzionali. Gate cumulativo M9C–M9G da eseguire su Windows.

### M9J1 — audit statico

Registro canonico, inventario e piano M9J2–M9J5 in
[M9J_AUDIT.md](M9J_AUDIT.md). Nessuna modifica runtime/test; M9I4 resta
baseline produttiva candidata. Il conteggio statico M9 è 407 casi.

### M9J3 — catalog and gate

M9J2 corrections retained. New development gate, consumer checks and evidence
matrix in [M9_VALIDATION.md](M9_VALIDATION.md). No runtime or graphics changes.
M9J4 now aligns the candidate metadata to 1.1.0-rc.1; see M9_VALIDATION.md.
M9J5 remains pending. User requests continued development despite deferred
validation: M10 may proceed on a separate development baseline, not a stable
release; retain M9J4 unchanged for acceptance.

M9J4A: user-requested dot matrix alphabet and release panel. RC2 replaces RC1
as current candidate, RC1 retained; M9J5 pending. See LED_MATRIX_FONT.md.

## M12G2A — inventario incrementi e snap (B13)

Audit del sorgente G1C e caratterizzazione numerica; nessuna modifica al
runtime. Il riferimento B13 è [M12_AUDIT_DECISIONS.md](M12_AUDIT_DECISIONS.md);
la correzione è G2B, il collaudo di focus/capture e concorrenza dei gesti G2C.

| Controllo/percorso | Contratto esistente da mantenere | Rilievo G2A |
|---|---|---|
| `RotaryKnob` | `Increase/Decrease`, step `SmallChange`, coercizione scala; click per metà, frecce/Home/End, wheel verticale con focus e un passo/evento; niente snap sulle tacche grafiche | Somma double ripetuta; `SmallChange` valida solo `>0` (anche +Infinity, poi richiesta rifiutata); preservare comportamento legacy di fine corsa e valore non coercito del binding host |
| `IndustrialKnob`, continuo | `KnobScale.Step`, Small/LargeChange, Shift/Page; preview da tastiera, rilascio o SET secondo configurazione; wheel con focus, nessuna scrittura Value | Somma double ripetuta; non quantizzare il feedback, il drag relativo o le richieste esplicite; limiti operatore prevalenti |
| `IndustrialKnob`, detent | Array di detent rappresentabili, direzione stretta, coarse 10 detent, estremi inclusi; parità con oracolo esistente | Nessun difetto di ripetizione decimale individuato nel cammino per indice; mantenere i detent e l'acquisizione fuori detent |
| `IndustrialSlider` legacy | `DeferOperatorCommit=false` e nessun limite operatore: input/range/coercizione nativi Avalonia; nessun evento managed | Non modificare la modalità legacy né il default. Verifica input e ripetizioni reali ancora aperta |
| `IndustrialSlider` gestito | Preview tastiera/drag, commit al rilascio, Small/LargeChange, Home/End, inversione frecce/Page; snap uniforme o esplicito, limiti operatore prevalgono; wheel non è comando; commit esplicito e automation esatti | Somma double ripetuta e salto verso estremo nel fallback direzionale delle tacche uniformi; quasi-duplicati di tacca. I tick espliciti non ordinati rimangono supportati; non riordinare o mutare la collezione host |
| `ThumbwheelSwitch` | `decimal` + unità `long` scalate, modifica cifra di magnitudine indipendente, no carry/rollover; limiti immediati o al commit esplicito, nessuna quantizzazione host | Nessun difetto di drift nel modello fixed point; mantenere segno, limiti e modalità Immediate/Explicit |
| `SelectorSwitch` | Posizioni intere, saturazione ai bordi e interlock | Nessun incremento decimale; preservare coercizione legacy |
| Altri comandi discreti/PID | Stati e azioni discreti; PID target numerico esplicito, non un accumulatore di step | Fuori dal perimetro numerico G2B salvo evidenza specifica; UI/focus in G2C/G3 |

### Riproduzioni e priorità G2B

1. **Salto di tacca uniforme (priorità alta).** `IndustrialSliderCommandModel.Step`, scala 0–1, frequenza 0,1, valore `3 * 0.1`, richiesto `current - 0.01`: `current / frequency` è 3,0000000000000004. Il nearest snap coincide con current, `Ceiling(index)-1` indica di nuovo la stessa tacca, il filtro strettamente decrescente la scarta, e `next` resta Minimum=0 invece della tacca 0,2. Analogo a `6 * 0.1` (atteso 0,5). Con current letterale 0,3 e richiesta 0,31 il candidato 0,30000000000000004 viene considerato un avanzamento invece di 0,4. Risultati dedotti dal sorgente e riprodotti in Python binary64, non esecuzione CLR/UI. Correggere confronto e ricerca direzionale tenendo distinti quasi-duplicati numerici e tacche realmente distinte; non usare un epsilon assoluto globale.
2. **Drift continuo (B13).** Dieci addizioni di 0,1 da 0 producono 0,9999999999999999; dieci decrementi da 1 producono 1,3877787807814457e-16. I tre percorsi continui usano la somma diretta. Stabilizzare gli incrementi senza snap implicito di un valore iniziale off-grid, senza arrotondare in base al numero di decimali visualizzati, mantenendo scala e direzione, valori non finiti respinti, supporto ai range non rappresentabili in decimal e fine corsa. La soluzione numerica è da definire in G2B; non sostituire globalmente double con decimal.
3. **Casi da verificare, non nuovi difetti confermati.** Step sub-ULP, overflow della somma di operandi finiti, frequenza non finita, tick espliciti quasi coincidenti, limiti non allineati e range molto piccoli/grandi. Il percorso knob continuo satura tramite Clamp, RotaryKnob rifiuta richiesta non finita; non uniformare senza verificare il contratto. Nessun cambio a parser PID, display, range binding o modello Thumbwheel.

### Gate e separazione delle evidenze

`M12G2AOperatorIncrementTests` contiene 16 casi: 9 caratterizzazioni legacy
(6 drift, 2 salto, 1 quasi-duplicato) e 7 contratti da preservare (2 limiti
slider, 3 fixed point/cifre, 2 detent). In G2B aggiornare le 9 asserzioni legacy
per il comportamento corretto senza perdere copertura. Il modello slider non
è una prova del routing nativo: Headless reale, ripetizioni tasto, inversione,
Home/End, Shift/Page, focus, wheel, capture, interlock e commit singolo devono
essere verificati separatamente. `tests/reference/check-operator-increment-reference.py`
è il riferimento Python indipendente, incluso nel gate generale; non sostituisce CLR.

## M12G2B — incrementi stabili e snap direzionale

Implementazione circoscritta a `RotaryKnob`, `KnobScale` continuo, input
da tastiera dello slider gestito e `IndustrialSliderCommandModel.Step`.
Il nuovo `OperatorIncrement.Add` è interno e riguarda solo incrementi relativi:
usa la rappresentazione decimale round-trip in cultura invariant su buffer
stack, con verifica del round-trip degli operandi. Somma decimal e conversione
tramite parser double; fallback al risultato binario originale in caso di
overflow, non finiti, operandi non rappresentabili o mancato avanzamento.
Uno step sotto risoluzione che non muove il double resta un no-op. Non è
un'aritmetica decimale esatta generale né una quantizzazione del feedback.
Nessun legame con `DecimalPlaces`, niente cambio della coercizione e delle
politiche preesistenti di overflow. Detent, drag, richiesta esplicita,
slider nativo legacy, Thumbwheel e PID rimangono invariati.

Per lo slider gestito resta il nearest snap esistente; solo se il candidato
non avanza nella direzione richiesta si cerca la tacca rappresentata successiva
o precedente. Griglia uniforme: equivalenza limitata a rappresentazioni
alternate (un ULP nel valore o nell'indice nominale) entro un quarto della
frequenza; questo evita il falso avanzamento anche con origine non nulla.
Estremi e tick espliciti dell'host restano confrontati esattamente; nessun
riordino o mutazione di questi ultimi. Ricerca binaria monotona sulle tacche
rappresentabili, senza enumerare tutta la griglia. Per indici oltre 2^53 vale
la lattice binary64, non una garanzia di tutte le tacche matematiche; se
il rapporto eccede double si mantiene il fallback Snap esistente. Range
operatore applicato successivamente come prima.

Regressioni: 38 casi nella classe G2A (9 asserzioni corrette, 7 contratti
conservati, 22 nuovi), gate atteso 87 classi / 1.919 mirati / 2.823 cumulativi.
Dodici reference Python passate, incluso confronto di 4.572 ricerche
direzionali con griglia enumerata e quattro aspettative dei difetti;
non prova CLR né misura prestazionale. G2C deve recuperare ripetizioni input
reali, focus, capture, interlock, gesti simultanei e commit singolo. H1
misurerà il costo degli step, se necessario; nessuna modifica al render loop.


## M12G2C — ciclo di vita operatore

Correzioni circoscritte: `IndustrialSlider` gestito, `IndustrialKnob`, `SpringReturnSwitch`.
Lo slider controlla una revisione del contesto prima e dopo la chiusura del gesto:
una callback sincrona su preview o stato del gesto può invalidare la richiesta,
anche se un interlock viene revocato nello stesso callback. Rifiutare commit
espliciti o automation rientranti durante la chiusura. Non alterare la semantica
legacy o la proprietà Value posseduta dall'host; nessun rollback di commit già
avvenuti. I tre controlli annullano l'interazione quando la finestra si disattiva
o un antenato viene nascosto; iscrizioni rimosse al detach. La manopola scarta
anche il candidato SET; il comando momentaneo torna al centro e non si riattiva
per auto-repeat della chiave annullata dall'interlock. I tasti annullati sono
bloccati fino al rilascio osservato (se il key-up avviene altrove, il primo ciclo
successivo può essere ignorato: verificare su desktop). Input simultaneo mouse
controllato nei percorsi modificati; nessuna modifica al renderer o all'API.
CommandConfirmButton e KeySwitch dispongono già di percorsi Deactivated e
invalidazione; gli altri controlli discreti non sono riscritti in questo lotto.

Otto casi Headless predisposti: tre invalidazioni durante pubblicazione di fine
gesto, un commit rientrante, due casi SET nascosto, auto-repeat dopo interlock e
ritorno al centro su antenato nascosto. Nessun test CLR eseguito. Gate atteso
88 classi / 1.927 mirati / 2.831 cumulativi. Checklist desktop ancora aperta:
Alt+Tab durante drag, SET, tasto mantenuto; capture trasferita; interlock durante
pressione e rilascio; ritorno focus con key-up perso; click simultanei; detach e
reattach; verificare assenza di doppie richieste con contatore host. Non simulare
un PLC o attribuire a questi controlli una garanzia di safety. Prossimo G3A.
