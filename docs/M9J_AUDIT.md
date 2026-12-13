# M9J — Audit trasversale e gate di release

> Nota di stato HANDOFF R1 (13/12/2026): le indicazioni di gate aperto o test non eseguiti nelle sezioni storiche si riferiscono alla rispettiva consegna. L’utente ha confermato il gate automatico cumulativo M11A5C positivo; non certifica retroattivamente gli ZIP archiviati. Evidenze finali non ricevute. Collaudi manuali e benchmark restano aperti. Vedi [M11_VALIDATION_RECORD.md](M11_VALIDATION_RECORD.md).

## M9J1 — audit statico, 13 dicembre 2026

Baseline esaminata: `IndustrialControls_M9I4_StripChartRecorder_COMPLETO.zip`.
Riferimento di regressione: `IndustrialControls-main.zip` (baseline originale
1.0.0 Docs1). M9B accettato dall'utente; M9C–M9I4 non ancora collaudati.
Questo incremento è documentale: non corregge i difetti e non promuove una
release. Le severità sono priorità di consolidamento, non una certificazione
 di sicurezza funzionale. I controlli HMI non sostituiscono le protezioni PLC.

### Evidenze riproducibili

- M9I4: 188 file, manifest 187/187; unica radice `IndustrialControls-main`.
- Originale: 146 file, tutti presenti in M9I4, 118 identici byte per byte,
  28 modificati e 42 aggiunti. Nessuna eliminazione.
- 10 documenti XML (AXAML/csproj/props) parsati; non è una compilazione AXAML.
- Conservati tutti i nomi dei 24 campi pubblici di registrazione Avalonia
  dichiarati in SevenSegmentDisplay (5), IndustrialSlider (7), StripChartRecorder
  (2), TimeSeriesControlBase (10) nella baseline originale. Il confronto non
  costituisce una verifica binaria o semantica dell'intera API.
- 139 sorgenti C# nella baseline M9I4. Sono stati ispezionati i percorsi dei
  modelli, degli stati, dei comandi e dell'acquisizione degli otto strumenti;
  non è stata effettuata una revisione formale di ogni riga dei 139 file.
- 12 file M9*Tests.cs: 375 casi Fact/InlineData, più 32 righe del MemberData
  GateCases = 407 casi attesi per M9. Conteggio statico, non discovery MTP.
- Tre file di test preesistenti modificati: M8DemoCatalogContractTests e
  M8ReleaseContractTests aggiungono TankDisplay alle liste; M8RenderingPerformanceContractTests
  adegua due conteggi di vertici al contratto M4. Le asserzioni di continuità
  sono conservate, ma i nuovi budget richiedono esecuzione reale.
- SDK dotnet non trovato nel PATH né nelle installazioni standard controllate.
  Nessuna compilazione, test xUnit, benchmark .NET o verifica raster eseguita.

### Inventario funzionale

| Controllo | Evidenza sorgente | Istanze AXAML demo | Gate residuo |
|---|---|---:|---|
| SevenSegmentDisplay | SevenSegmentDisplay, SevenSegmentModel, SevenSegmentDial | 10 | conservare accettazione estetica; regressione Text e tema |
| TankDisplay | TankDisplay, TankLevelModel, TankDial | 7 | qualità, isteresi, 0/100, geometria e dimensioni minime |
| ValveIndicator | ValveIndicator, ValveIndicatorModel, ValveDial | 27 | qualità indipendenti, orientamento, mismatch opzionale |
| LevelMeter | LevelMeter, LevelMeterChannel, LevelMeterModel, LevelMeterDial | 4 | ciclo timer, sostituzione canali, qualità e prestazioni |
| IndustrialSwitch | IndustrialSwitch, IndustrialSwitchModel, IndustrialSwitchDial | 8 | autorizzazione, binding e coperchio |
| ThumbwheelSwitch | ThumbwheelSwitch, ThumbwheelSwitchModel | 8 | dominio decimal, commit, focus, template |
| IndustrialSlider | IndustrialSlider(.Input), IndustrialSliderModel, IndustrialSliderCommandModel, IndustrialSliderScale | 15 | input legacy/managed, binding, capture, automation |
| StripChartRecorder | StripChartRecorder, StripChartDecimator, StripChartAcquisition, StripChartAxes, BoundedSampleCollection, TimeSeriesControlBase | 5 | batch, M4, scala, DPI e performance |

Totale 84 istanze dichiarate nel MainWindow.axaml, non 84 test visivi.
I sette controlli templated hanno un ControlTheme dedicato; il recorder è un
Control con Render diretto, quindi non richiede un ControlTheme dedicato.

### Registro rilievi

**J1-01 — P1, difformità statica confermata: autorizzazione post-binding.**
`IndustrialSwitch.TrySelect` e `ThumbwheelSwitch.Commit` controllano i permessi
prima di SetCurrentValue e verificano poi soltanto l'uguaglianza del valore.
`IndustrialSlider.Input.cs::Commit` ricontrolla anche autorizzazione e range.
Se un callback sincrono attiva IsInterlocked/IsReadOnly o chiude il coperchio
mentre il nuovo valore resta invariato, i primi due percorsi possono emettere
un evento che il terzo sopprimerebbe. Inoltre i primi due non hanno un guard
esplicito di rientranza equivalente a _committing. Rilevata la differenza
nel sorgente, non ancora riprodotta nel runtime. M9J2: uniformare il contratto
post-scrittura, includendo validità del dominio/posizione; evitare commit
ricorsivi. Non ripristinare alla cieca il precedente valore (potrebbe
sovrascrivere una decisione dell'host). Test con callback che blocca,
modifica valore, limiti o posizione valida durante la scrittura; evento zero
se autorizzazione revocata, una sola notifica per azione valida. L'host deve
comunque convalidare l'invio; un binding TwoWay può osservare la scrittura
prima dell'evento, che non è una transazione PLC.

**J1-02 — P1, rischio runtime: transizioni dell'input managed.**
`IndustrialSlider.Input.cs::OnOperatorPressed`, `OnOperatorReleased`,
`ClearGesture`, `OnLostFocus`, `OnPropertyChanged` e peer automation. La logica
ha guard per cancellazione, capture e _blockedKey, ma non è stata provata
con eventi routed effettivi. Il cambio in-place di Ticks non attiva la
cancellazione basata sul cambio di proprietà (limite già dichiarato H3).
Test su thumb e track, tastiera con repeat, Escape, perdita capture, focus,
interlock durante drag, cambio tema e passaggio legacy/managed durante gesto;
aggiungere caso modifica in-place Ticks. Verificare anche binding IsEnabled
impostato false dall'host prima e dopo interlock. Nessun bug di routing
asserito prima del test. Gate P1 per M9J2/J3.

**J1-03 — P2, incoerenza di validazione enum confermata.**
`TankDisplay.QualityProperty` e `IndustrialSlider.FeedbackQualityProperty`
non hanno validate Enum.IsDefined, mentre ValveIndicator e LevelMeterChannel
lo hanno. Il modello Tank esclude le qualità non riconosciute; il modello
Slider tratta una qualità sconosciuta come Uncertain, mostrando il feedback.
M9J2: rendere uniforme la gestione fail-closed dei valori enum fuori dominio,
con test espliciti `(SignalQuality)99`. Documentare eventuale modifica del
contratto legacy; non introdurre valori fittizi o allarmi impliciti.

**J1-04 — P2, difetto numerico di presentazione confermato.**
`StripChartAxes.Format` usa G8; è impiegato nelle etichette verticali e
relative. Valori verticali 1_000_000_000 e 1_000_000_001 hanno la stessa
rappresentazione G8 (1E+09); DrawPaperGrid sopprime etichette duplicate.
L'asse di acquisizione assoluto usa invece G, non G8: il rischio per timestamp
molto grandi è la lunghezza/leggibilità delle etichette, non una conversione
obbligatoria a otto cifre. M9J2: formattazione dipendente dal passo, con
strategia per offset grandi e range stretti; mantenere l'origine esplicita.
Test su range stretti, sub-secondi, grandi timestamp e layout a 150/300/900 DIP.

**J1-05 — P2, incoerenza del dominio numerico legacy.**
`TimeSeriesControlBase.TimeWindowSecondsProperty` accetta PositiveInfinity
perché validate è solo `value > 0`. In StripChartRecorder.Render span non
finito impedisce il tracciamento; GetEffectiveRange ricade sul range fisso.
M9J2: verificare contratto condiviso con TrendChart prima di rendere finita
la finestra. Test Infinity, NaN, zero, positivo finito. Evitare regressioni
su TrendChart e non cambiare arbitrariamente i limiti esistenti.

**J1-06 — P2, rischio di ciclo di vita/allocazioni LevelMeter.**
`Connect` usa listener deboli, `OnDetachedFromVisualTree` ferma timer;
`Publish` rialloca array/read-only wrapper e aggiorna automation help ad ogni
notifica e tick. Non è un leak dimostrato e non ci sono misure .NET. Verificare
sostituzione/clear/re-add dei canali, detach/reattach ripetuti, picco a
qualità incerta, GC e aggiornamento multicanale a frequenza realistica.
Valutare cambi prestazionali solo in base a benchmark, non introdurre timer
per canale. Contratto di thread UI invariato.

**J1-07 — P1, gate release non ancora allineato alla nuova versione.**
`IndustrialControls.Avalonia.csproj`, `IndustrialControlsRelease`, gli script
validate*, i test StableReleaseContractTests/M8FinalApiReleaseGateContractTests
sono ancorati a 1.0.0. Eseguire validate.cmd ora può produrre artefatti locali
con identità stabile 1.0.0 pur contenendo M9. Non pubblicare né sostituire
il pacchetto ufficiale. M9J4: aggiornare insieme metadata, script, consumer,
test, release notes; candidato prerelease 1.1.0-rc.1 proposto, non approvato
come release definitiva. M9J3: separare il gate sviluppo dal pack stabile.

**J1-08 — P2, copertura di catalogo e screenshot non aggiornata.**
Le liste di regressione M8 aggiungono TankDisplay ma non tutti gli altri
nuovi tipi. Le immagini del catalogo sono ancora quelle della baseline
originale (verificate tramite hash); non attestano l'aspetto M9. M9J3:
aggiornare inventario pubblico, smoke consumer con otto controlli, checklist
accessibilità e catalogo; acquisire screenshot dal runtime effettivo, non
bozzetti. Verificare scale DPI, testi lunghi, focus, contrasto e stati non
basati solo sul colore. Non modificare la resa approvata SevenSegmentDisplay
senza regressione motivata.

### Sequenza proposta per chiusura

| Fase | Perimetro | Criterio di uscita |
|---|---|---|
| M9J1 | Audit statico e inventario | Registro e matrice disponibili (questo documento) |
| M9J2 | Correzioni mirate J1-01..05; verifica J1-06 | test di regressione predisposti; niente nuove feature |
| M9J3 | Demo, gate di sviluppo, API, consumer, screenshot e accessibilità | checklist completa, test e misure predisposti; evidenze runtime ancora da acquisire se SDK assente |
| M9J4 | Candidato di release, metadata coordinati | pacchetto prerelease coerente, nessuna pubblicazione |
| M9J5 | Collaudo cumulativo sul computer utente | restore/build/test, package e consumer, benchmark/raster e approvazione visiva; solo dopo decisione sulla 1.1.0 |

Le fasi possono essere preparate senza interrompere il lavoro per ogni
singolo collaudo; la promozione resta bloccata fino ai risultati reali.
Non attribuire esiti PASS a verifiche non eseguite. Nessuna certificazione
SIL/IEC o compatibilità binaria dichiarata.


## M9J2 — correzioni mirate (13 dicembre 2026)

Baseline: `IndustrialControls_M9J1_Priorita_M10_COMPLETO.zip`, 190 file,
189 hash verificati. Le sei priorità M10 restano invariate. Nessuna nuova feature.

| Rilievo | Intervento M9J2 | Stato residuo |
|---|---|---|
| J1-01 | IndustrialSwitch e ThumbwheelSwitch: guard di rientranza, verifica autorizzazione e dominio dopo SetCurrentValue; nessun rollback cieco. | Correzione sorgente, test notifiche sincrone predisposti; binding reale da verificare. |
| J1-02 | Slider: snapshot delle tacche durante gesto con snap; listener temporaneo per collezioni notificanti; confronto al movimento e rilascio, rimozione listener in ClearGesture. | Rischio ridotto; routing, focus, capture, automation e transizioni legacy/managed da collaudare. |
| J1-03 | Validazione Enum.IsDefined in TankDisplay e IndustrialSlider, fallback Invalid nel modello slider. | Test di proprietà e modello predisposti. |
| J1-04 | Formato G8 solo se errore <= 0,1% del passo effettivo; altrimenti G round-trip. Passo limitato alla distanza fra tacche maggiori. Gutter verticale misurato e limitato al 45% della carta. | Precisione del modello da testare; raster 150/300/900 DIP e DPI da acquisire. |
| J1-05 | Finestra temporale finita e positiva nella base condivisa. | Test per TrendChart e StripChartRecorder predisposti. |
| J1-06 | Test aggiuntivo rimozione, sostituzione, reinserimento e qualità incerta. Nessuna modifica alle allocazioni/timer. | Attach/detach e benchmark reali da eseguire. |
| J1-07 | Nessun cambiamento metadata. | M9J3/J4, pack 1.0.0 non pubblicabile. |
| J1-08 | Nessuna modifica catalogo o immagini. | M9J3/J5. |

### Contratti e limiti

- Evento di commit soppresso se l'host revoca permessi o cambia valore/dominio;
  la scrittura locale/TwoWay può essere già avvenuta. Non è una transazione PLC.
- La validazione enum rifiuta input fuori dominio come ValveIndicator e
  LevelMeterChannel. L'host deve mappare qualità sconosciute a Unavailable/Bad;
  non si promette che una binding validation failure cancelli un valore precedente.
- Per Ticks non notificante la mutazione persistente è rilevata confrontando lo
  snapshot alla successiva elaborazione/rilascio. Una mutazione e ripristino tra
  due eventi non è osservabile. Nessuna sincronizzazione fra thread; input UI.
- Gli assi conservano valori assoluti, senza offset impliciti. Le etichette
  molto lunghe possono essere omesse se non entrano nello spazio disponibile.
  Il gutter dinamico è una modifica di layout limitata al recorder.
- Nessuna ottimizzazione LevelMeter senza benchmark; snapshot immutabili conservati.

### Gate runtime ancora necessario

Eseguire regressioni in `M9ConsolidationTests.cs` e suite cumulative; prova
manuale slider con snap e Ticks mutabile durante drag/ripetizione tasti, cambio
interlock/tema/limiti/focus, perdita capture, escape e cambio managed/legacy;
controllare un solo commit al rilascio e zero per ogni gesto cancellato.
Verificare IsEnabled con binding host false prima/dopo interlock, notifiche
TwoWay e protezione. Per recorder: grandi offset, range stretti, sub-secondi,
assi nascosti, larghezze 150/300/900 DIP; valutare sovrapposizioni e clipping.
Per LevelMeter: attach/detach ripetuto e timer/allocazioni con benchmark esistente.

SDK .NET non disponibile: nessuna compilazione/test/benchmark eseguito.
M9J3 prossimo incremento; nessuna promozione release e nessun avvio M10.

## M9J3 — coverage and evidence preparation

J1-08: catalog and consumer coverage implemented, UI/screenshot acceptance
remains open. J1-07: separate development validation without pack now
available; actual version alignment remains M9J4. All other residual runtime
checks retained in M9_VALIDATION.md. No production source, theme or demo markup
changes; no .NET or PowerShell execution here. 12 xUnit cases prepared.

## M9J4 — version alignment

J1-07: metadata, demo label, exact consumer, symbol-package inspection,
package gate logging and version assertions aligned to 1.1.0-rc.1. Assembly
identity retained; no runtime validation performed. J1-07 is addressed in
source, pending actual pack/consumer execution. J1-08 and the other runtime
items remain open. M9J5 deferred at user request; frozen M9J4 must be tested
separately. M10 development does not close the M9 acceptance gate.

M9J4A is an additional user-requested visual correction to M3 LED text; no
previous audit finding is closed by this change. RC2 metadata aligned; archive
RC1 unchanged. Add UI-23..25 to acceptance, M9J5 remains open.
