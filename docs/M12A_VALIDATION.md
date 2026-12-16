# M12A7 R1 — Registro di consolidamento e collaudo (accettato)

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


> Registro storico della baseline indicata. Stato operativo corrente in [VALIDATION_STATUS.md](VALIDATION_STATUS.md); non ripetere un gate già confermato per il solo handoff.

Run storico fallito, 14/12/2026 — M12A7: la compilazione cumulativa M12A7 (run `20261214-002623-cd00b503`, wrapper `20261214-002609-7fd65276`) si è interrotta con 2 errori xUnit2031 e 0 avvisi, secondo il log comunicato dall’utente. Nessun test cumulativo eseguito. Corrette esclusivamente le due chiamate `Assert.Single` in M12A6GaugeAvailabilityTests passando il predicato direttamente; stessi filtri e stessa cardinalità. Nessuna modifica produttiva, nessuna soppressione degli analyzer. R1 ha corretto il blocco; conservare le evidenze del run fallito.


Versione `1.2.0-dev.1`; baseline applicativa M12A6, consegna M12A7 di consolidamento. Sorgenti produttivi, tema e demo identici a M12A6; R1 corregge due asserzioni di test senza alterarne la semantica. Nessuna promozione di versione. Il comando dell'utente di continuare autorizza la preparazione del gate, non costituisce un nuovo PASS.

## Stato in ingresso (storico, prima del gate)

| Incremento | Casi mirati previsti | Ultimo esito documentato |
|---|---:|---|
| M12A0 | 13 | PASS riferito (13/13); A9 W01–W04 4/4 PASS riferito; A9/M2 non riprodotti nei casi verificati |
| M12A1 | 11 | PASS riferito dopo R1; visivo pendente |
| M12A2 | 33 | PASS riferito dopo R1; visivo pendente |
| M12A3 | 5 | PASS riferito dopo R1; visivo pendente |
| M12A4 | 14 | Pendente |
| M12A5 | 26 | Pendente |
| M12A6 | 10 | Pendente |
| **Totale M12A** | **112** | **62 casi riferiti PASS; 50 pendenti** |

Il totale 112 è il perimetro dei casi mirati M12A, non il totale della suite cumulativa. Il numero effettivo della suite completa si legge dal nuovo log. I log delle conferme precedenti non sono stati forniti. M11A5C rimane un PASS storico riferito, non un PASS di M12A7.

## Unico comando operativo

Da una nuova estrazione della cartella radice `IndustrialControls-main` su Windows (non sovrapporre a una cartella modificata):

```bat
scripts\validate-m12a7.cmd
```

Il launcher esegue in sequenza, fermandosi al primo errore:

1. `capture-m11-catalog.ps1`: verifica tutti gli hash tracciati, cattura Avalonia reale (44 Tag + Catalog = 45 PNG attesi), verifica il set e gli hash PNG, importa esclusivamente IndustrialKnob, sostituisce il marker README e aggiorna SHA256SUMS. Conserva tutti i PNG esportati nella propria cartella artifacts. I 44 PNG preesistenti non vengono sovrascritti.
2. `validate.ps1` (gate originale immutato): verifica manifest post-cattura, restore della soluzione, build Release non incrementale, intera suite Microsoft.Testing.Platform, pack NuGet e simboli, controllo contenuto e consumer indipendente. Nessuna pubblicazione.
3. Verifica che il manifest post-cattura non sia cambiato durante il gate e registra gli exit code e i riferimenti alle evidenze originali.

Non serve eseguire separatamente i launcher A4–A6: la suite integrale include tutti i loro casi, i 62 casi già confermati e la regressione storica. I launcher mirati rimangono disponibili per isolare eventuali errori. Non presumere zero skipped da un exit code 0: verificare esplicitamente il riepilogo test (totali, pass, fail, skipped). Se la cattura fallisce, il gate non parte. Conservare il log originale; non inventare screenshot, modificare il manifest manualmente o ignorare il controllo della cattura.

### Evidenze da restituire

- `artifacts/m12a7-consolidation/<run>/` completa: status, manifest iniziale/post-cattura, log dei due figli ed exit code.
- `artifacts/m11-catalog-capture/<run>/` e `artifacts/m10-package-validation/<run>/` indicati nelle righe Evidence dei log del wrapper, inclusi PNG reali, hash, tests.log, build.log, package.log, consumer.log, packages.sha256 e status.
- Riepilogo esatto dei test cumulativi e dei warning/errori della build. Se non si può trasmettere il log, la conferma utente resta distinguibile da un'evidenza originale verificata.

Le catture automatiche sono a 96 DPI, non dimostrano il comportamento interattivo né la resa a ogni scala DPI. Alcuni nuovi pannelli non hanno Tag dedicati: sono inclusi nella prova manuale. Non sono state importate nuove immagini nel presente ZIP; le immagini storiche non sono evidenza delle correzioni M12. Dopo approvazione si potranno aggiornare le immagini canoniche dai PNG reali, con manifest nuovo.

## Matrice manuale M12A — demo isolata

Avviare `dotnet run --project src\IndustrialControls.Avalonia.Demo -c Release`. Eseguire i casi con la demo, mai su un impianto reale. Per ciascun ID registrare PASS / FAIL / N/V (non verificato), eventuale nota e screenshot reale, se applicabile. Matrice originaria; approvazione globale utente ricevuta il 14/12/2026, senza risultati granulari per ogni fattore DPI. Usare le prove già eseguite W01–W04 come evidenza storica; non ripeterle per la sola consegna documentale.

| ID | Area / pagina | Azione e risultato atteso |
|---|---|---|
| V01 | Lamps & LED → Lamps & buttons | INDUSTRIAL LAMPS: FAULT (IsOn=false) distinto da ON, OFF; croce permanente. |
| V02 | Idem | NO DATA (IsOn=true) con barra diagonale distinta da FAULT; forma e lente conservate. |
| V03 | Idem | LOW GLOW ON/OFF distinguibili; lampade normali e pulsanti illuminati senza regressione. Osservare anche i lampeggi normali. |
| V04 | Gauges → Radial | OPTIONAL OPERATING THRESHOLDS: WarningHigh solo rosso 90–100; CautionHigh solo giallo 80–100; resto verde. |
| V05 | Idem | WarningLow solo rosso 0–10; CautionLow solo giallo 0–20; resto verde. Valore/ago e banda coerenti. |
| V06 | Alarm Indicators → Alarm sequence | CLEAR: titoli, sottotitoli e stato leggibili con lente attenuata. |
| V07 | Idem | RAISE: osservare entrambi i semiperiodi; tutte le scritte restano leggibili, nessun cambio dimensione. |
| V08 | Idem | CLEAR senza ACK: rientro leggibile in entrambe le fasi. ACK ALL e RESET: transizioni originarie, legende leggibili. |
| V09 | Idem | UNAVAILABLE ALARM WINDOWS: entrambe le finestre leggibili e chiaramente indisponibili. |
| V10 | Operator Controls → Switches & interlocks | PERMISSIVE DATA QUALITY: dati mancanti, incoerenti e 0/0 non confermato non presentano PERMITTED; stati espliciti validi coerenti. |
| V11 | Idem | Permissivi soddisfatti e interlock: mantenere separati conteggi e stato; nessuna vecchia motivazione di blocco quando permesso. Se la demo non offre una transizione, usare l'esempio statico e annotare N/V per la parte non osservabile. |
| V12 | Trends & Screens → Trend | SIGNAL QUALITY: UNBOUND SIGNAL mostra Unavailable; qualità Good, Uncertain, Bad esplicite coerenti. |
| V13 | Gauges → Linear, digital & deviation | SIGNED DEVIATION / ZERO REFERENCE: scala asimmetrica con zero al 16,67%; barre negative/positive partono dallo zero, non dal bordo. |
| V14 | Idem | Deadband: numero grezzo conservato, nessun fill nella zona neutra; overflow marcato; scala senza zero esplicita, senza riferimento inventato. |
| V15 | Gauges → Radial | READING AVAILABILITY: zero valido con ago; dato mancante con trattino e senza ago; scala e bande conservate. |
| V16 | Gauges → Linear, digital & deviation | READING AVAILABILITY: zero valido distinto da NO DATA; Linear senza fill, Digital senza cifra, Deviation senza fill; nessuna lettura vecchia presentata come corrente. |
| V17 | Pagine modificate | Ridimensionamento finestra e scorrimento: niente sovrapposizioni, testi/indicatori non tagliati in dimensioni supportate. |
| V18 | Pagine modificate | DPI Windows 100%, 125%, 150% (se disponibili): ripetere almeno V01, V04, V06–V07, V10, V13, V15–V16; annotare scala e risultato. Se un livello non è disponibile, segnare N/V, non PASS. |

I colori/marker M12A1, il contrasto M12A3 e la geometria M12A5 richiedono approvazione visiva reale. Il rapporto 4,5:1 per testo ordinario è un obiettivo progettuale: i calcoli precedenti non sono un rilievo dei pixel effettivi. Per V07/V08 una singola immagine non basta a dimostrare entrambe le fasi; osservare il ciclo. Non sostituire prove di runtime con schemi della chat. Registrare eventuali anomalie anche fuori dai casi elencati.

## Criterio di uscita M12A

Gate cumulativo effettivamente riuscito (build senza errori, suite completa con zero fail e zero skipped, pack e consumer riusciti), nessuna regressione nota aperta del perimetro, approvazione delle verifiche grafiche A1–A6 e registrazione degli esiti. Qualunque N/V deve restare esplicito, con decisione sul suo eventuale rinvio; non dichiarare collaudo completo senza tale decisione. Se emergono difetti, correggerli in un incremento M12A7 Rn prima di M12B1. H2 storico, H3 benchmark, H4 release e i rilievi M12B–M12H restano aperti. Quattro nuovi controlli approvati solo dopo M12H.

### Esito finale riferito dall'utente — 14/12/2026

14/12/2026 — M12A7 R1 accettato: il log comunicato riporta `1.2.0-dev.1 VALIDATION PASSED`, `M12A7 AUTOMATED COMMANDS EXIT 0`, consumer e smoke API M9–M11 riusciti. Run gate `20261214-002817-3abf59d7`, wrapper `20261214-002808-fdb461be`. L’utente approva tutti i gruppi grafici M12A. I 112 casi mirati sono inclusi nel gate; totali effettivi della suite e numero di skipped non presenti nell’estratto. Log integrali, manifest post-cattura e PNG reali non ricevuti; restano evidenze locali. M12A chiuso per accettazione utente; non ripetere il gate per il solo avanzamento.

Estratto terminale ricevuto:

```text
PACKAGE CONSUMER PASSED: 1.2.0-dev.1
1.2.0-dev.1 VALIDATION PASSED
M12A7 AUTOMATED COMMANDS EXIT 0 (manual visual approval pending)
```

Successiva conferma utente: «approvato tutto, continua», in risposta alla checklist visiva dei sette gruppi. Approvazione complessiva registrata, nessun risultato individuale DPI inventato. Il gate è accettato secondo il log comunicato; nessun conteggio complessivo o zero skipped dichiarato senza riepilogo. La cattura, richiesta dal wrapper, è riuscita secondo l'esito complessivo; i PNG originali non sono stati trasmessi. Il pacchetto di sviluppo mantiene le immagini pre-cattura. M12B1 sbloccato. H1/H2 storico, H3 e H4 restano aperti.
