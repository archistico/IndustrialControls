# M9 — Gate cumulativo e raccolta evidenze (M9J4A)

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


> Registro storico della baseline indicata. Stato operativo corrente in [VALIDATION_STATUS.md](VALIDATION_STATUS.md); non ripetere un gate già confermato per il solo handoff.

> Nota di stato HANDOFF R1 (13/12/2026): le indicazioni di gate aperto o test non eseguiti nelle sezioni storiche si riferiscono alla rispettiva consegna. L’utente ha confermato il gate automatico cumulativo M11A5C positivo; non certifica retroattivamente gli ZIP archiviati. Evidenze finali non ricevute. Collaudi manuali e benchmark restano aperti. Vedi [M11_VALIDATION_RECORD.md](M11_VALIDATION_RECORD.md).

Stato: **predisposto, non eseguito**. RC1 M9J4 archiviato; candidato corrente M9J4A, versione 1.1.0-rc.2;
M9B accettato dall'utente, M9C–M9J4A non collaudati. Ai 451 casi M9 predisposti
si aggiungono 17 casi matrice LED: 468 attesi (non esiti).
Non confondere il totale M9 con il totale cumulativo M0–M9.

## Sequenza operativa

1. Estrarre lo ZIP in una cartella nuova. Verificare SHA256SUMS.txt prima di build.
2. Eseguire `scripts\validate-m9.cmd` (oppure `scripts\validate-m9.ps1`).
   Ripristino, build Release non incrementale e suite completa; nessun pack.
   Conservare la cartella `artifacts/m9-validation/<run>` con environment,
   restore, build, tests e status. Esito PASS soltanto con tutti gli exit code zero;
   il file status distingue risultato di sviluppo da accettazione release.
3. Eseguire `scripts\benchmark.cmd` e `scripts\benchmark-strip-chart-raster.cmd`.
   Conservare log, CSV, ambiente e 24 PNG attesi. Confronti di timing solo sullo
   stesso hardware/runtime; nessun miglioramento prestazionale presunto.
4. Aprire `dotnet run --project src/IndustrialControls.Avalonia.Demo -c Release`.
   Per RC2 percorrere tutti gli otto tab; quando questa matrice è usata nella linea M10 corrente, percorrere le nove famiglie e le 31 pagine indicate in DEMO_CATALOG.md. Poi eseguire le prove della matrice.
5. Eseguire `scripts\validate.cmd` per il gate completo M9J4A, incluso pack,
   contenuto, simboli e consumer. Conservare `artifacts/m9-package-validation/<run>`
   con log e hash dei pacchetti. Il gate sostituisce solo i file package con
   identità RC corrente e ricrea il consumer temporaneo; non cancella le altre
   evidenze. Usare una nuova estrazione per evitare output preesistenti.
6. M9J5: revisione delle evidenze, correzione degli eventuali difetti e
   approvazione esplicita. Solo allora promozione stabile.

L'utente ha differito ancora il collaudo e richiesto di continuare. Lo sviluppo
M10 può procedere su una baseline distinta, non ancora validata. Conservare
gli ZIP RC1 e RC2 separatamente; non sostituire i risultati RC2 con un gate M10.
Nessuna pubblicazione o promozione prima di M9J5. Il gate M9J4A è vincolato
alla versione 1.1.0-rc.2; adattare esplicitamente il gate su una futura baseline.

## Matrice manuale

Tutte le righe sono PENDING. Riportare PASS/FAIL/BLOCKED/NOT RUN per ogni ID,
con risultato osservato ed evidenza. Un test di modello non sostituisce la UI.

| ID | Strumento / azione | Risultato atteso |
|---|---|---|
| UI-01 | Tutti i tab RC2 (otto) o tutte le pagine del catalogo M10 corrente; resize e scroll | Nessun errore startup, nessuna perdita di contenuto essenziale |
| UI-02 | DPI 100/125/150/200%, cambio monitor se disponibile | Geometria, contrasto, testo, hit target e focus coerenti; nessuna deformazione |
| UI-03 | SevenSegmentDisplay: 888.8, segno, OF, Err, zero padding, unità | Segmenti leggibili; overflow e invalido distinti; testo legacy conservato |
| UI-04 | Tank: circle/rounded rectangle, liquid/granular, 0/1/99/100% | Clipping corretto e livello monotono; zero distinto da ignoto |
| UI-05 | Tank: attraversamento LL/L/H/HH e ritorno | Isteresi corretta; qualità non utilizzabile esplicita |
| UI-06 | Valve: 4 simboli × 5 stati, posizione indipendente | Nessuna deduzione dello stato dalla posizione; mismatch e qualità leggibili |
| UI-07 | LevelMeter: mono/stereo/bank, incerto, overload, dropout | Barre coerenti; peak hold/decay, nessun picco su dato non utilizzabile |
| UI-08 | LevelMeter: rimuovere/sostituire canali, attach/detach | Nessun aggiornamento da canale rimosso; timer fermo a detach |
| UI-09 | IndustrialSwitch: 2/3 posizioni, guard, lampada | Stati stabili, no wrap o comando quando bloccato; feedback indipendente |
| UI-10 | Thumbwheel: cifre, segno, APPLY/CANCEL, immediate | Valore esatto, nessun carry; commit una volta, annullamento senza comando |
| UI-11 | Operatori: interlock/read-only/host disabled, callback sincrono | Nessun commit vietato o rientrante; binding non sovrascritto; nessun rollback cieco |
| UI-12 | Slider legacy: click, drag, tasti, rotella | Comportamento nativo conservato senza nuovi eventi di comando |
| UI-13 | Slider managed: drag, track, repeat, key-up | Preview distinta, un solo commit valido, niente commit senza variazione |
| UI-14 | Slider managed: Escape, focus/capture loss, detach/retemplate | Annullamento senza commit; nessun gesto residuo |
| UI-15 | Slider: cambio Value, limiti, Ticks, mode durante gesto | Annullamento e riallineamento; niente comando obsoleto |
| UI-16 | Slider: SP/PV, 20–80, host 95, reversal, vertical | Feedback indipendente; recupero verso intervallo; marker corretti |
| UI-17 | Recorder: M4 10.000 campioni, spike a 2.517/7.523 s | Entrambi gli estremi visibili, qualità incerta e dropout senza ponte |
| UI-18 | Recorder: batch, 70 retained/10 evicted, gap 3.9–6.0 | Acquisizione atomica, interruzione temporale e dropout non finito |
| UI-19 | Recorder: autoscale e hold, serie nascosta e picco storico | Solo finestra/serie visibili; hold nel tempo di acquisizione, pausa stabile |
| UI-20 | Recorder: assi/griglia/legenda, offset 1e9, 150/300/900 DIP | Etichette distinte o omesse senza ambiguità, scala coerente, nessun clipping significativo |
| UI-21 | Accessibilità: Tab, Space/Enter, frecce, screen reader | Focus visibile, nomi/stati comprensibili, nessuna azione involontaria |
| UI-22 | Regressioni M0–M8: diagram, annunciatori, gauge, LED, spring return | Contratti precedenti conservati; verificare anche checklist storica |

Per UI-08/11/15 può servire un host/debugger dedicato; i pulsanti della demo
possono causare perdita di focus prima dell'evento che si intende testare.
UI-21 include Narrator/NVDA e UI Automation sul range slider managed; metadata
unit test non dimostrano la navigabilità della UI reale.

### Addendum M9J4A

| ID | Strumento / azione | Risultato atteso |
|---|---|---|
| UI-23 | LED alphabet, O/0 I/1, punctuation, 5×7 and 7×9, brightness 0/0.35/1 | Circles only; distinct glyphs, unlit border, no font overlay, no color-only meaning |
| UI-24 | Marquee, resize, DPI 100–200%, long/empty/unsupported text | Fixed viewport during scroll; clipping/ellipsis bounded; visible fallback; readable full text through automation |
| UI-25 | Static & release panel | Product/version in green dots, validation pending in red dots; no stable claim |

## Evidenze grafiche

Gli otto PNG in `screenshot/` appartengono alla baseline storica. Non sono
screenshot M9. Non sovrascriverli prima di ottenere immagini reali. Raccogliere
per ogni tab a dimensione normale e per gli strumenti M9 a dimensione compatta;
registrare dimensione logica, DPI e runtime. Allegare almeno immagini di M4,
autoscale/hold, slider pending/locked e controlli in qualità non valida.
PNG raster del benchmark e screenshot della finestra sono evidenze differenti.

## Modello di verbale

- Pacchetto / SHA256 ZIP:
- SDK / runtime / OS / display scaling:
- Restore / build / test (totale, passed, failed, skipped):
- Benchmark: percorso log e CSV, eventuali regressioni:
- Package content / consumer (solo dopo M9J4):
- Matrice UI: ID, esito, osservazione, percorso evidenza:
- Difetti residui (ID audit, severità, riproduzione):
- Accettazione utente (data e riferimento):

Nessuna promozione automatica. Un BLOCKED o NOT RUN essenziale non equivale
ad accettazione. Le API non implementano una funzione di sicurezza certificata.

## M10A separation

This matrix remains an M9 reference. Execute the RC2 gate from its frozen ZIP. M10A uses development identity 1.2.0-dev.1 and separate evidence paths; M9 tests remain cumulative.
