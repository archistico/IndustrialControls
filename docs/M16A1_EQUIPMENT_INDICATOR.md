# M16A1 — EquipmentIndicator: contratto candidato e proposta Industrial90

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


**15/12/2026 — M16C1 R2, demo live candidata su M16A2 R4 FIX1.** L’utente autorizza di cominciare B1 («ottimo, cominciamo»); non si registra un nuovo PASS di FIX1 né l’approvazione visiva del renderer reale. Gate M15C2 ancora aperto. Fonti: [roadmap](ROADMAP.md), [ricerca M10](M10_RESEARCH.md), [decisioni M12](M12_AUDIT_DECISIONS.md), [stile](VISUAL_LANGUAGE.md), [R5](M12F4F3_STATUS_READOUT.md).

## A — Perimetro e responsabilità

Indicatore passivo per motore elettrico, pompa centrifuga, ventilatore assiale. Nessun comando, interlock, latch, allarme autonomo, rilevamento guasto, acquisizione, scrittura PLC o deduzione di stato. Non dedurre RUN da rpm, flusso da RUN, direzione dal segno o modalità locale/remota da un feedback. Compressore, trasportatore, faceplate attivi, direzione/modalità/feedback aggiuntivi esclusi dal primo incremento; potranno essere specificati separatamente. La qualità della velocità è indipendente dalla qualità dello stato. Nessuna modifica ai controlli precedenti.

## B — API candidata (implementata in B2, release non promossa)

| Membro | Tipo e default proposto |
|---|---|
| EquipmentIndicator | TemplatedControl passivo |
| Title | string, vuoto; etichetta host, serigrafia |
| Kind | EquipmentKind (Motor, Pump, Fan); Motor |
| Snapshot | EquipmentSnapshot immutabile, default Unknown/Unavailable, SpeedRpm=null, SpeedQuality=Unavailable |
| EquipmentState | Unknown, Stopped, Starting, Running, Stopping, Fault; stati espliciti host, nessuna macchina a stati interna |
| EquipmentSnapshot | State, StateQuality (SignalQuality), SpeedRpm (double?), SpeedQuality (SignalQuality) |
| ShowSpeed | bool, true; visibilità della lettura e della sua qualità, non modifica snapshot né metadata |
| StatusSummary | string di sola lettura, stato e qualità distinti e velocità/qualità, indipendente dalla grafica |

Un solo snapshot atomico, sostituzione integrale, binding one-way. Kind e State enum non definiti rifiutati; Unknown è esplicito. Qualità enum sconosciuta: fallback Unavailable, senza promuovere a Good. Nessun valore implicito 0 da CLR. SpeedRpm=null significa assenza, 0 significa misura zero. Velocità come modulo non negativo (direzione fuori perimetro); valori negativi, non finiti o oltre capacità del display non diventano zero e non vengono saturati. Proposta: rifiuto atomico di negativi/non finiti nel modello; valori finiti non negativi oltre display conservati e segnalati OVERFLOW. Qualità Good con valore assente: resa e summary UNAVAILABLE, senza inventare misura o alterare la qualità raw. Valore non Good conservato ma non mostrato come valido. Formato candidato intero rpm con arrotondamento esplicito MidpointRounding.AwayFromZero; 5 cifre (0–99999 dopo arrotondamento), trattini su assenza/non Good, OVERFLOW esplicito su eccedenza. Unità rpm fissa. Nessuna proprietà di velocità automatica, timer o conversione implicita.

## C — Stato, qualità e rappresentazione

| Stato Good | Pilot / marker | Matrice STATE |
|---|---|---|
| Unknown | attenuato, barra diagonale | UNKNOWN |
| Stopped | attenuato | STOPPED |
| Starting | ambra | STARTING |
| Running | verde | RUNNING |
| Stopping | ambra | STOPPING |
| Fault | rosso con X | FAULT |

Pilot attenuato e barra diagonale per Uncertain/Unavailable, X attenuata per Bad, qualunque stato host. La riga STATE conserva l'osservazione host con tono neutro ad alto contrasto se non Good; la riga STATE QUALITY esplicita GOOD / UNCERTAIN / BAD / UNAVAILABLE. Stato e qualità non si sostituiscono. Velocità e SPEED QUALITY seguono il contratto B. Per dato assente anche con qualità Good, visualizzare UNAVAILABLE nella riga SPEED QUALITY effettiva; summary conserva qualità raw e assenza. OVERFLOW si distingue da BAD/UNAVAILABLE mediante la riga speed quality effettiva e summary (raw e motivo distinto). Nessun significato di safety dedotto da colore. Marker e parole restano leggibili in scala di grigi. Le diciture generate appartengono alle risorse neutre inglesi; stringhe host non tradotte. Nessun nuovo set di glifi o palette divergente.

## D — Proposta grafica Industrial90

![Riferimento progettuale M16A1](EQUIPMENT_INDICATOR_A1_REFERENCE.svg)

SVG vettoriale candidato, non cattura Avalonia: pannello robusto grigio, cornice sottile, serigrafia in alto, corpo elettromeccanico metallico, pilot separato, velocità a sette segmenti e tre righe di matrice. Motore con alettatura, morsettiera, albero e piedini; pompa con voluta, bocca e flange; ventilatore con carter e girante. Le sagome non cambiano con lo stato; niente ombre esterne o glow decorativo. Riutilizzare Industrial90Palette, forme lampada e metadata ove possibile senza alterare renderer legacy. Il bozzetto usa maschere 5×7 esistenti dentro celle 7×9 con passo 3,2 DIP, slot 30 DIP; la resa B1 deve riutilizzare i renderer esistenti, non il disegno SVG come asset runtime. Il pilot non è un pulsante e non riceve focus/click. Legende STATE/STATE QUALITY/SPEED QUALITY sono serigrafie; le parole dinamiche sono a matrice. Dimensioni candidate: pannello 392×324 DIP, area simbolo circa 160×110, finestre matrice 368×35, una riga elettronica per fascia. ShowSpeed=false rimuove lettura e fascia qualità velocità; nessuna riduzione della matrice per adattarla allo spazio. Larghezza minima candidata 392 DIP, riservare almeno 11 slot per UNAVAILABLE; localizzazioni più lunghe a capo, altezza adattabile senza clipping. Per contenitore più stretto, usare misura minima/layout host, non comprimere glifi. L'esempio SVG visualizza sei combinazioni; i colori dei campioni non costituiscono parità con renderer reale. Non inserire SVG nella galleria PNG reali.

## E — Lifecycle e animazione

Prima versione statica, compreso Running. Nessuna simulazione cinematica o lampeggio automatico. Eventuale animazione della girante/albero è proposta separata da approvare esplicitamente; se adottata, opt-in, solo stato Running con qualità Good, clock M12F1 condiviso, stop su detach/invisibilità effettiva/cambio stato o qualità, nessuna animazione dedotta da rpm. Summary indipendente dalla fase. Nessun timer nuovo nel lotto A2/B1.

## F — Piano e criteri di uscita

- A1: approvazione API, forme, leggibilità e scelta sull'animazione; ancora aperta. Gate M15C2 non sostituito.
- A2: modello interno candidato implementato in `Controls/EquipmentModel.cs`, test e gate predisposti; non collaudato. Default, null vs 0, qualità indipendenti, enum invalide, snapshot atomico, non finiti/negativi, soglia arrotondamento e overflow, nessuna transizione automatica.
- B1: renderer statico per tre famiglie; prove per tutti gli stati/qualità, valori 0/assente/overflow, leggibilità senza colore, 96/144/192 DPI, misura minima, titoli lunghi, assenza di clipping e regressioni. Nessuna animazione.
- B2: API e binding, aggiornamenti host, metadata, lifecycle e assenza di timer; animazione solo previa approvazione.
- C1: demo live separata, navigazione della vera MainWindow, test click dei controlli demo, screenshot reali riproducibili, esempi MVVM.
- C2: suite Release completa, consumer NuGet, manuale/accessibilità nativa, PNG reali e registrazione. Nessuna promozione automatica. Conteggi nuovi definiti sul codice effettivo, nessun PASS anticipato.

## G — Implementazione candidata M16A2

- Tipi `EquipmentKind`, `EquipmentState`, `EquipmentSnapshot` interni; nessuna esportazione o istanziazione da AXAML. Snapshot immutabile con qualità raw e fallback effettivo separati. `ValidateKind` rifiuta enum estranee. `Pilot` e `Marker` sono semantici, non colori/brush o geometrie.
- `SpeedStatus` verifica prima l'assenza, poi la qualità, poi la capacità dopo arrotondamento. Qualunque assenza produce UNAVAILABLE anche con raw Bad; la qualità raw resta disponibile nel riepilogo. Un valore finito non negativo non Good è conservato ma non promosso a misura valida né a overflow. Con Good, soglia 99999,5 rpm esclusa, arrotondamento AwayFromZero. `DisplaySpeed` nullable; `SpeedText` usa cinque trattini per tutte le letture non valide e nessun padding numerico (sarà responsabilità del renderer). Zero con segno negativo IEEE è zero valido.
- `StateText`, `StateQualityText`, `SpeedQualityText` riutilizzano `ReadoutStrings` e risorse neutre; sette chiavi aggiunte senza modificare quelle precedenti. `StatusSummary` distingue stato, qualità effettiva/raw, velocità e motivo di mancata visualizzazione; per overflow conserva il valore raw in formato invariant, senza saturarlo. Nessuna dipendenza da Avalonia UI, timer o host.
- `M16A2EquipmentModelTests` contiene 84 casi predisposti: 30 stato/qualità, 25 velocità/qualità, 10 soglie, 5 velocità invalide, 3 stati invalidi, 6 tipi validi/invalidi, 5 invarianti. `scripts\validate-m16a2.cmd` estende il launcher C1 R2: 66 classi / minimo 1.453, cumulativo atteso 2.357. Non eseguito qui; il gate storico M15C2 resta distinto con le sue soglie originarie.
- Modello A2 invariato byte per byte in B1. La regressione precedente resta nel [registro corrente](VALIDATION_STATUS.md); nessuna promozione.


## H — Implementazione candidata M16B1

- `EquipmentDial`: disegno vettoriale 188 × 112 DIP, fisso, senza letture o stato. Motore con alette, morsettiera, albero e piedi; pompa con voluta a Bézier, bocca tangenziale e flangia; ventilatore con carter, cinque pale statiche e mozzo. `EquipmentPilotDial`: 36 × 36 DIP, palette IndustrialLamp per gli stati attivi, neutro #454D4E per gli altri; barra/X ricavate dal modello. Risorse grafiche statiche immutabili (FIX1); gradienti e geometrie costruiti localmente, mai condivisi come oggetti mutabili tra dispatcher. Nessun timer.
- `EquipmentFace` interno, composizione Border/StackPanel/Grid senza nuovo tema pubblico. Larghezza nominale e minima 392 DIP, area interna 368 DIP; altezza minima 324 DIP con velocità, 270 senza. Titolo a capo, altezza adattabile. Il pilot è sopra la lettura, nella colonna destra; motore/pompa/ventilatore nella colonna sinistra. Scelte di layout B1 candidate, non approvazione grafica. Il contenitore host deve rispettare la misura minima: non si forza la compressione dei glifi.
- Riusa `SevenSegmentDial` (cinque celle con spazi iniziali, `rpm` sempre presente, trattini per misura non valida) e `LedMatrixDial` 7×9, pitch 3,2 DIP, spacing 1; nessuna modifica a questi renderer. La matrice dello stato è neutra ad alto contrasto per qualità non Good; righe di qualità distinte. `ShowSpeed` nasconde entrambe le fasce di velocità, non cambia snapshot, simbolo o summary. `Present` valida prima di aggiornare; nessun input, comando o deduzione.
- 85 nuovi casi predisposti: 72 combinazioni famiglia/stato/qualità, 7 velocità, 3 hide/show, 1 titolo lungo, 1 validazione atomica e 1 risorse immutabili. `scripts\validate-m16b1.cmd`: 67 classi / minimo 1.538; cumulativo atteso 2.442. Nessun esito .NET locale.
- `scripts\capture-m16b1.cmd` (CLI `--render-m16b1`): 9 facce in 3 tavole PNG reali a 96/144/192 DPI (stessa composizione), geometry.tsv, captures.tsv, summary.txt e manifest, in `artifacts/m16b1-equipment-preview/<run>/`. Verifiche layout e semantica; i PNG sono da produrre su Windows, non inclusi né registrati come evidenza. Richiesta review visiva per i tre simboli, contrasto anche in scala di grigi, dimensioni e leggibilità delle matrici. B2 anticipata su «continua», senza registrare PASS o accettazione visiva; nessuna animazione autorizzata. Gate M13–M15 ancora distinto.

## I — Implementazione candidata M16B2

`EquipmentIndicator` pubblico (`TemplatedControl`) con `Title`, `Kind`, `Snapshot`, `ShowSpeed` styled OneWay e `StatusSummary` direct di sola lettura. `EquipmentKind`, `EquipmentState` e `EquipmentSnapshot` ora pubblici; il costruttore, Default, quattro proprietà raw e summary dello snapshot sono pubblici. I tipi di presentazione restano interni. Semantica A2 invariata; il test storico sull'internalità dello snapshot viene aggiornato al contratto B2, mantenendo le asserzioni di immutabilità. Il tema Industrial90 aggiunge solo un template con `EquipmentFace` come `PART_Face`; sorgenti face/dial B1 identici. Nessun nuovo timer o clock handle, nessun observer degli antenati; aggiornamenti anche da detached, senza callback periodici. Quando cambia il template il riferimento alla vecchia faccia viene rilasciato; la nuova faccia riceve l'ultimo snapshot. Pubblicazione rientrante converge sull'osservazione più recente; metadata fallback M12F3 con override host. `ShowSpeed` e `IsEnabled` non cambiano l'osservazione. Nessuna animazione approvata, nessuna integrazione nella MainWindow in questo lotto.

12 nuovi casi di test: default/pubblicità/passività, validazione atomica, tre parità B1, visibilità/summary, override metadata, sostituzione template, lifecycle/clock, rientranza, binding OneWay, indipendenza istanze. `validate-m16b2.cmd`: 68 classi / minimo 1.550; cumulativo atteso 2.454. Test non eseguiti; grafica B1, FIX1 e M15C2 ancora da accettare. C1 prevede demo reale, C2 consumer indipendente e gate cumulativo.

## J — M16C1 demo live e cattura

`DIAGNOSTICS / Equipment`: `EquipmentDemoView` dichiarativo in AXAML, non inizializzato tramite campi generati nel costruttore MainWindow. Tre istanze del controllo pubblico, colonne da 392 DIP con WrapPanel, senza compressione dei glifi. Tre snapshot iniziali indipendenti: M-101 Motor Running/Good, 1450/Good; P-102 Pump Fault/Good, 0/Good; F-103 Fan Running/Uncertain, null/Unavailable. Tutti espongono il riepilogo testuale, anche con velocità nascosta. `EquipmentDemoHost` implementa INotifyPropertyChanged; ogni modifica all'osservazione sostituisce atomicamente lo snapshot, senza inferenze o scritture verso l'impianto. Binding ReflectionBinding OneWay per Snapshot e ShowSpeed. I pulsanti esterni agiscono solo sul modello M-101: CYCLE STATE, CYCLE STATE QUALITY, CYCLE SPEED QUALITY, 1450 RPM, ZERO RPM, MISSING SPEED, OVERFLOW SPEED, TOGGLE SPEED. Qualità e valori restano indipendenti, nessuna animazione o timer.

`ShowEquipmentCatalogPage()` riusa la selezione a due stadi e la diagnostica dei presenter. `--render-m16c1` esporta la vera pagina in stato iniziale dopo verifica di layout, snapshot e facce, non la preview B1. `scripts\capture-m16c1.cmd` produce `m16c1-captures.zip` in `artifacts/m16c1-catalog/<run>` con EquipmentIndicator.png e hash di provenienza; nessun Tag o PNG registrato prima di revisione. A larghezze ridotte le colonne vanno a capo; verificare scroll, margini, titoli, qualità e interazione sul desktop reale.

Sette nuovi casi: contratto AXAML, indipendenza/atomicità delle osservazioni, binding OneWay, tre facce e summary, clic reali degli otto pulsanti, detach/metadata/assenza clock, MainWindow vera con App reale. Il progetto test usa solo il ProjectReference già esistente, non link dei sorgenti demo. `validate-m16c1.cmd`: 69 classi / minimo 1.557; cumulativo atteso 2.461. Non eseguiti localmente; renderer e libreria B2 identici. C2: gate cumulativo e consumer, recupero M13–M15, evidenze B1/C1 e registrazione previa approvazione, UIA nativa. Nessuna promozione.

## K — M16C2 gate unificato predisposto

`scripts\validate-m16c2.cmd` usa la stessa pipeline Release non incrementale, pack, verifica contenuti/simboli e consumer NuGet indipendente del gate M15C2. Esegue una volta la suite completa, verifica il riepilogo MTP effettivo (almeno 2.461, tutti superati, zero falliti/ignorati), e verifica i risultati dettagliati delle 69 classi del launcher C1 (minimo 1.557). Il consumer usa solo API pubbliche: default/passività, sostituzione snapshot, velocità zero, assente e overflow, qualità indipendente, Kind/ShowSpeed/IsEnabled senza mutazione dell'osservazione. Nuovo marker `M16C2 PUBLIC API SMOKE PASSED: EquipmentIndicator`; restano obbligatori quelli M13–M15 e precedenti. Nessuna nuova classe xUnit.

| Controllo | Geometrie | Tavole preview | PNG live |
|---|---:|---:|---:|
| CommandConfirmButton | 18 | 9 | 1 |
| KeySwitch | 45 | 9 | 1 |
| StackLight | 14 | 6 | 1 |
| EquipmentIndicator | 9 | 3 | 1 |
| Totale atteso | 86 | 27 | 4 |

Le preview e le catture live usano gli stessi assembly Release senza nuova build; il gate verifica manifest sorgente, hash degli assembly, report geometrici, hash di tutte le preview e PNG/dimensioni. Per EquipmentIndicator verifica i nove scenari, il tipo meccanico, contenimento, capacità matrici, passività e semantica, a 96/144/192 DPI. Quattro PNG live in staging; registrazione per controllo atomica (Tag, guida, file, manifest). Evidenza in `artifacts/m16c2-consolidation/<run>/m16c2-evidence.zip`, solo se tutte le verifiche automatiche passano; contiene log dettagliati, riepilogo effettivo, hash sorgente e pacchetti, preview e catalogo. Non importa file né pubblica pacchetti.

### Accettazione manuale (ancora aperta)

- Avvio desktop e navigazione reale di Signal towers ed Equipment; nessuna eccezione o pagina vuota. Recuperare checklist M13–M15 senza ripetere l'approvazione statica B1 già riferita per StackLight.
- Equipment: verificare tre forme, cornice e pilot, contrasto e marker senza affidarsi soltanto al colore, cinque celle rpm, matrici 7×9, unità e titoli a 96/144/192 DPI; prova con finestra stretta, wrapping e scroll. Confrontare con bozzetto A1, non con una ricostruzione raster.
- Otto pulsanti: cambiano solo M-101; zero, dato assente, overflow e qualità distinte; nascondere la velocità non cambia osservazione o riepilogo; nessuna animazione/comando.
- UIA/screen reader nativi: nome e summary indipendenti dalla visibilità della velocità; override host preservato, indicatore passivo, navigazione da tastiera dei pulsanti demo e focus visibile. Annotare esito e ambiente effettivi.
- Dopo approvazione importare i quattro PNG reali, registrare Tag/guida/manifest, aggiornare contestualmente le asserzioni di staging (oggi richiedono Tag assente per StackLight ed EquipmentIndicator) al contratto di registrazione verificabile e rieseguire il gate sulla sorgente registrata. Non modificare queste asserzioni prima di disporre dei PNG autentici. Non promuovere la versione. M17/CRT01 resta il prossimo lotto dopo accettazione.

Gate anticipato su richiesta di continuare: nessun nuovo PASS, compilazione R2 e FIX1 ancora da confermare; ultimo totale riferito 1.885. SDK .NET e Windows PowerShell assenti nel container. Tutti i sorgenti, test xUnit, renderer e screenshot preservati.
