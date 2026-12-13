# M10F4 / M10G — collaudo cumulativo della linea 1.2.0-dev.1

Stato: **candidato sorgente da validare**, non release stabile. M10A–F4 implementati; M10G preparazione gate/catalogo effettuata, accettazione e audit runtime aperti. Il pacchetto RC2 1.1.0-rc.2 resta congelato per M9J5; la validazione della linea M10 non promuove automaticamente la RC2 né la 1.2.0.

## 1. Gate automatico prioritario (Windows)

Estrarre l'intero ZIP M10F4/M10G in una nuova directory, senza sovrapporre precedenti estrazioni. Aprire PowerShell nella cartella `IndustrialControls-main` (dove si trova la soluzione). Richiesti SDK .NET 10 e accesso alle sorgenti NuGet. Eseguire:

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

Verificare anche la matrice M9 in [M9_VALIDATION.md](M9_VALIDATION.md), il font 5×7 e le regressioni M0–M8 sulla stessa estrazione M10. Gli screenshot storici sono solo riferimenti. Registrare scenario, esito (PASS/FAIL/NOT RUN), risoluzione e DPI; fotografare o catturare le sole anomalie o evidenze significative. Tutti gli scenari seguenti sono NOT RUN.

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
