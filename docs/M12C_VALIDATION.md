# M12C9 — Consolidamento dei contratti grafici

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


> Registro storico della baseline indicata. Stato operativo corrente in [VALIDATION_STATUS.md](VALIDATION_STATUS.md); non ripetere un gate già confermato per il solo handoff.

**Nota M12E5:** questo è il registro storico C9. Sulla baseline E5 usare `scripts\validate-m12e5.cmd`, che include C4–C8 e la cattura aggiornata; mantenere aperta questa matrice grafica. Il vecchio launcher C9 è vincolato ai 45 tag della baseline C9.

## Stato della baseline (14/12/2026)

Versione 1.2.0-dev.1, sorgenti e test identici a M12C8. Il gate M12B9 (1.316/1.316, zero falliti e ignorati) e i test C1–C3 sono riportati dai documenti del pacchetto M12C3 ricevuto; non sono stati rieseguiti qui. C1–C2 approvati visivamente secondo i medesimi documenti. L'utente ha differito i collaudi C4–C8: nessun nuovo PASS attribuito. La preparazione M12C9 non equivale a chiusura M12C.

| Lotto | Contratto | Casi mirati | Esecuzioni launcher | Esito automatico | Grafica |
|---|---|---:|---:|---|---|
| C1 | Proprietà e layout | 8 | 8 | PASS riferito | Approvata riferita |
| C2 | Quadranti e formati | 20 | 20 | PASS riferito | Approvata riferita |
| C3 | Marquee auto-fit | 19 | 19 | PASS riferito | Aperta |
| C4 | Seven-segment | 29 | 68 | Differito | Aperta |
| C5 | Glifi tecnici | 16 | 52 | Differito | Aperta |
| C6 | SafetyPlacard | 13 | 39 | Differito | Aperta |
| C7 | Tank soglie facoltative | 32 | 70 | Differito | Aperta |
| C8 | IndustrialScreen | 15 | 32 | Differito | Aperta |
| Totale | | 152 | 308 | 47 riferiti PASS, 105 nuovi pendenti | |

Le 261 esecuzioni dei launcher C4–C8 includono regressioni ripetute; NON sono 261 nuovi casi distinti. Il gate completo esegue l'intera suite una volta. Minimo previsto: 1.469 casi (1.316 B9 + 152 nuovi C + 1 vettore storico M8 aggiunto in C3), con zero falliti e zero ignorati. Il numero effettivo dovrà risultare dal log. Verifica anche le 23 classi mirate M12A0–A6 (112), B1–B8 (166), C1–C8 (152), 430 casi minimi complessivi, inclusi nel totale e non aggiuntivi.

## Gate unico, da eseguire quando disponibile

Da estrazione pulita M12C9, Windows PowerShell e SDK .NET 10:

```bat
scripts\validate-m12c9.cmd
```

Il launcher verifica il manifest, esporta 45 tag univoci più Catalog.png (46 file) con la demo reale e verifica nomi, firma PNG e hash. Conserva le catture esclusivamente in `artifacts/m12c9-consolidation/<run>/controls/`. Nessuna importazione o sostituzione di PNG nel catalogo; IndustrialKnob.png già presente nella baseline. Riutilizza `validate.ps1 -DetailedTests` senza cambiamenti: restore, build Release non incrementale, suite completa, pack nupkg/snupkg, ispezione e consumer indipendente (compresi PID cancellation e TankThresholds.CreateOptional). Il wrapper richiede tutti i campi del riepilogo MTP, exit code zero e copertura minima per ciascuna classe. Ricontrolla i file tracciati e l'hash del manifest prima/dopo. Nessuna pubblicazione.

Evidenze locali: `status.txt`, `input-manifest.sha256`, `capture.log`, `capture.exitcode.txt`, `captures.sha256`, `cumulative.log`, `cumulative.exitcode.txt`, `tests-summary.txt`. La riga Evidence del gate interno rimanda a `artifacts/m10-package-validation/<run>/` con log originali e hash dei pacchetti. Il nuovo wrapper non è ancora stato eseguito: SDK e PowerShell Windows non disponibili nell'ambiente di preparazione.

Un PASS automatico non certifica l'estetica. Non aggiungere artificialmente PASS se mancano log o catture. Gli script C1–C8 rimangono disponibili per diagnosi mirata, ma non occorre rieseguirli separatamente dopo un gate completo riuscito.

## Matrice grafica C3–C8

Avviare la demo con `dotnet run --project src/IndustrialControls.Avalonia.Demo -c Release`. Conservare gli esiti e, se possibile, PNG reali delle sezioni interessate con versione, dimensioni e DPI. Gli elementi senza tag non sono inclusi automaticamente nelle catture: aprirli e verificare manualmente. C1–C2 già approvati; controllare regressioni evidenti senza annullare l'approvazione storica.

| ID | Lotto / pannello | Prova e risultato atteso | Esito |
|---|---|---|---|
| V01 | C3 — MARQUEE AUTO-FIT | 5×7: a parità di altezza e pitch il numero di celle segue la larghezza utile; nessun taglio di caratteri. | Aperto |
| V02 | C3 — MARQUEE AUTO-FIT | 7×9 e altezza/spaziatura differenti: fit coerente; scorrimento senza salti anomali e senza modificare il testo host. | Aperto |
| V03 | C4 — VECTOR SEVEN-SEGMENT | SIGNED CAPACITY / LEADING ZEROS: −1, Digits=6, 1 decimale, limite attivo → -001.0. Esempio legacy senza limite invariato. | Aperto |
| V04 | C4 — VECTOR SEVEN-SEGMENT | TRUE OVERFLOW: non troncare le cifre; messaggio OF. NaN e testo legacy mantengono fallback appropriato. | Aperto |
| V05 | C4 — VECTOR SEVEN-SEGMENT | Placeholder ---- V e 12.-: trattini vettoriali, separatore e unità leggibili; nessun falso valore. | Aperto |
| V06 | C5 — TECHNICAL GLYPHS / CASE COMPARISON | Confrontare m/M, k/K, n/N, s/S, h/H e unità mA/MA, mW/MW. Le maiuscole originali sono preservate. | Aperto |
| V07 | C5 — TECHNICAL GLYPHS / CASE COMPARISON | ², ³, ‰, €, µ/μ nei formati 5×7 e 7×9; verificare anche Marquee e testo ordinario. | Aperto |
| V08 | C6 — SAFETY PLACARDS | NOTICE blu con titolo bianco corsivo; altre intestazioni preservate. Contrasto e leggibilità reali. | Aperto |
| V09 | C6 — SAFETY PLACARDS | Sei pittogrammi distinti, centrati e senza dipendenza dal font; controllare testo e fissaggi. Non dichiarare segnaletica certificata. | Aperto |
| V10 | C7 — OPTIONAL LEVEL LIMITS | Confrontare tutte le soglie, solo H/HH, e nessuna soglia. Nessun marker assente inventato; riempimento indipendente dal livello di allarme. | Aperto |
| V11 | C7 — Tanks | Verificare anche esempi legacy, scala e qualità; nessuna regressione geometrica. Isteresi e configurazioni parziali coperte dai test automatici. | Aperto |
| V12 | C8 — SCREEN STATUS / SCANLINES | DEFAULT ONLINE e DEFAULT OFFLINE: stato e colore coerenti; CUSTOM CAPTION conserva MAINTENANCE con scanline disattivate. | Aperto |
| V13 | C8 — FULL-PLANT PROCESS TREND | Scanline orizzontali sottili, non un velo uniforme; contenuto leggibile, cursor e azioni non intercettati dall'overlay. | Aperto |
| V14 | Trasversale C3–C8 | Ridimensionamento, scroll e DPI 100%, 125%, 150%: nessun clipping inatteso, sovrapposizione, font illeggibile o cambiamento del layout circostante. | Aperto |

## Criterio di chiusura e prosecuzione

M12C è implementata (C1–C8); C9 predisposto, esito automatico e grafica C3–C8 aperti. Per chiudere occorrono gate positivo e approvazione grafica esplicita. Se un test fallisce, conservare l'evidenza, correggere e rieseguire; nessun allentamento di test. Su richiesta dell'utente di differire i collaudi si può proseguire con M12D1 senza chiamare M12C validata: mantenere il debito di verifica e includere tutte le regressioni nel prossimo gate disponibile. Non promuovere 1.2.0-dev.1. CrtTerminal e gli altri quattro strumenti approvati sono differiti a dopo M12H; [piano CRT](CRT_TERMINAL_PLAN.md) invariato.

Gli output `artifacts`, `bin`, `obj`, `.vs`, `TestResults` e altri output rigenerabili rimangono locali, esclusi dagli ZIP integrali; conservare sorgenti, screenshot effettivi storici, documentazione ed evidenze selezionate necessarie. Non è necessario inviare tutta la cartella artifacts: bastano log o estratti rilevanti e catture selezionate.
