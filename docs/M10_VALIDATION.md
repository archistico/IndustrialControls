# M10G — collaudo cumulativo della linea 1.2.0-dev.1

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


> Registro storico della baseline indicata. Stato operativo corrente in [VALIDATION_STATUS.md](VALIDATION_STATUS.md); non ripetere un gate già confermato per il solo handoff.

Il 13/12/2026 l’utente conferma per M11A5C: «Test passati e validato.» Gate automatico cumulativo M10/M11 superato secondo conferma utente; log finali, conteggio effettivo, hash del manifest locale post-cattura e PNG IndustrialKnob non trasmessi. Non attribuire al run finale numeri del run A5B. Collaudo visivo, benchmark e approvazione della release stabile restano aperti.

La procedura automatica sottostante è storica per M10G2/G3. Per riprodurre il gate nella linea corrente seguire [M11_INDUSTRIAL_KNOB.md](M11_INDUSTRIAL_KNOB.md). Non ripetere il gate per il solo cambio chat. Le matrici manuali e i benchmark restano applicabili.

## 1. Gate automatico prioritario (Windows)

Estrarre l'intero ZIP della baseline M10G2/G3 in una nuova directory, senza sovrapporre precedenti estrazioni. Aprire PowerShell nella cartella `IndustrialControls-main` (dove si trova la soluzione). Richiesti SDK .NET 10 e accesso alle sorgenti NuGet. Eseguire:

```powershell
.\scripts\validate.cmd
```

Il gate esegue `dotnet --info`, restore, build Release, intera suite xUnit, pack locale nupkg/snupkg, verifica del contenuto e metadati dei pacchetti e consumer indipendente alimentato dal NuGet locale. Nessuna pubblicazione. Esito atteso **1.2.0-dev.1 VALIDATION PASSED**, seguito dal percorso delle evidenze in `artifacts\m10-package-validation\<run>`. Non assumere il numero di test effettivamente scoperti o superati prima del log. La versione dev.1 è già l'identità M10, non installare pacchetti di estrazioni diverse con lo stesso numero di versione. Il consumer usa cache locale ricreata.

In caso di errore, fermarsi al primo gate fallito. Inviare `status.txt` e i log della relativa esecuzione (soprattutto `build.log`, `tests.log`, `package.log`, `consumer.log` se presenti), oppure l'intera cartella della singola esecuzione. Non è necessario ripetere il gate di sviluppo separato `validate-m9.cmd` se si è già eseguito il gate completo. Le evidenze di test non sono incluse nel pacchetto sorgente come esiti eseguiti.

## 2. Catalogo M10 — criteri manuali

Avviare la demo dopo il gate automatico:

```powershell
dotnet run --project src/IndustrialControls.Avalonia.Demo -c Release --no-build
```

Verificare anche la matrice M9 in [M9_VALIDATION.md](M9_VALIDATION.md), il font 5×7 e le regressioni M0–M8 sulla stessa estrazione M10. I 44 PNG del catalogo corrente e gli 8 PNG storici sono riferimenti visivi, non prove di superamento dei test. Aprire tutte le 9 famiglie e 31 pagine (vedi DEMO_CATALOG.md). Registrare scenario, esito (PASS/FAIL/NOT RUN), risoluzione e DPI; fotografare o catturare le sole anomalie o evidenze significative. Tutti gli scenari seguenti sono NOT RUN.

| ID | Scenario | Atteso |
|---|---|---|
| G01 | BitFieldIndicator, 8/16/32/64 bit e ordine | Indici/etichette fissi; solo lampada cambia, nessuna cifra dinamica sotto il LED; hex opzionale con ? su nibble invalido |
| G02 | BitField: zero e sconosciuto | Lampada spenta distinta da unknown incrociato; etichetta originale indipendente da ordine |
| G03 | StateTimeline: finestra, marcatori e qualità | Nessun intervallo artificiale per eventi simultanei, gap/uncertain/bad distinguibili |
| G04 | StateTimeline: navigazione | Ctrl+rotella zoom, Shift+rotella pan; cursore e gruppi leggono originali; durate sommano alla finestra |
| G05 | StateTimeline: 100k eventi | Denso MIXED, zoom risolve eventi; nessun degrado del dato originale |
| G06 | PermissivePanel: obbligatorie e advisory | Blocchi, unknown, bypass, assenza dati distinguibili; riepilogo invariato dai filtri |
| G07 | CounterDisplay | Tamburi e segmenti, zero, 16 cifre esatte, overflow e precisione; nessun rollover implicito |
| G08 | CounterDisplay reset | Solo parziale autorizzato; richiesta non modifica valore, nuovo feedback esplicito |
| G09 | AnalysisChart | Corsie con unità e scale distinte; picchi preservati, gap non collegati; overview e zoom/pan |
| G10 | AnalysisChart A/B | Cursori richiesti e campioni originali separati; delta B−A, lacuna senza interpolazione |
| G11 | PidFaceplate feedback | PV/SP/OUT, zero valido, fuori scala, qualità indipendente, lampade MAN/AUTO/CAS da feedback |
| G12 | PID richieste | Richiesta SP in AUTO, OUT in MAN, CAS sola lettura; autorizzazioni e ID correlato |
| G13 | PID ack e feedback | Ack senza aggiornamento lascia invariato il feedback; rifiuto e revoca host non simulano conferma |
| G14 | PID storico | TIC-102: tre corsie storiche indipendenti, lacuna PV e qualità; toggle storico non altera Data né pending; TIC-105 mostra assenza storico |
| G15 | PID permissivi | TIC-102: toggle condizione modifica il solo riepilogo diagnostico; nessuna autorizzazione implicita; TIC-105 nessun dato; host grants restano autorevoli |
| G16 | Layout e accessibilità | DPI 100/150/200%, ridimensionamento, testo leggibile, tastiera, focus e accessibilità; nessun clipping diagnostico ingannevole |

### Regressioni successive a M10F4/M10G

La suite include `InvalidInstrumentReadingTests` (12 casi),
`OperatorAndLifecycleTests` (8) e `PresentationRegressionTests` (8). I test
Headless usano una sessione Avalonia e finestre reali nel backend headless;
non sostituiscono il collaudo desktop. Registrare il numero di casi realmente
eseguiti dal log, non ricavarlo dal conteggio dei metodi.

| ID | Scenario manuale aggiuntivo | Atteso |
|---|---|---|
| G17 | NaN, infinito e scala non valida negli strumenti | Lettura indisponibile, coordinate finite; recupero quando tornano validi; nessun comando manopola non finito |
| G18 | Disabilitazione del padre, CanExecute, perdita focus/capture e rimozione | Nessuna azione operatore non autorizzata; ritorno a centro del comando elastico; aggiornamenti host ancora possibili |
| G19 | Marquee, lampade e allarmi: cambio pagina e riattacco | Timer fermati quando staccati; ripresa coerente con stato richiesto |
| G20 | ACK ripetuto, rientro, cambio latching, colonne annunciatori | Conteggio solo nuove transizioni; ACK pendente conservato; colonne effettive coerenti |
| G21 | Cursori, limiti slider e automation ID | Notifiche aggiornate senza polling; preview annullata su limiti invalidi; comandi e peer coerenti; ID distinti e override host rispettati |

Anche G17–G21 sono NOT RUN in questa consegna. Per produrre il catalogo PNG,
vedi il comando in DEMO_CATALOG.md; non è necessario rigenerare le immagini
prima del gate automatico.

## 3. Benchmark separati (dopo esito positivo del gate)

```powershell
.\scripts\benchmark.cmd
.\scripts\benchmark-strip-chart-raster.cmd
.\scripts\benchmark-state-timeline-raster.cmd
.\scripts\benchmark-analysis-chart.cmd 100000 1
.\scripts\benchmark-analysis-chart-raster.cmd
```

Scenario più pesante facoltativo: ` .\scripts\benchmark-analysis-chart.cmd 1000000 4 ` (10 milioni per canale solo su macchina con memoria adeguata). Raccogliere CSV/PNG e ambiente. Non sono soglie di certificazione né misure già eseguite. Raster fuori schermo separato da compositor/monitor reale.

## 4. Decisione di chiusura

Automazione, benchmark e collaudo manuale sono gate distinti. Correggere difetti su una successiva baseline, conservare gli esiti e ripetere i controlli pertinenti; non promuovere 1.2.0 o 1.1.0 senza approvazione. I pannelli sono strumenti HMI, non sistemi di sicurezza o algoritmi di regolazione. L'host rimane responsabile di autorizzazione, interlock e conferma delle operazioni.
