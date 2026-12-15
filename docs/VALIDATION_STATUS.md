# Registro corrente di validazione

**15/12/2026 — M12F4G2A, stati tank/valvole; F4G1 R2 PASS riferito; renderer R5 protetto. Versione 1.2.0-dev.1.** Questo registro prevale sulle diciture storiche di preparazione, non sostituisce le evidenze originali.

| Area | Esito automatico | Grafica / evidenza |
|---|---|---|
| M0–M8 / 1.0.0 | Storica, 167 test riportati | Baseline distinta |
| M9–M11 / M11A5C | PASS confermato dall'utente, totale finale non comunicato | Matrici manuali/benchmark da completare; non confondere con run A5B 1.033/1.038 |
| M12A0–A7 R1 | PASS riferito, 112 mirati inclusi nel gate | A approvata; A9/M2 non riprodotti, W01–W04 4/4 riferiti |
| M12B1–B9 | 166 mirati; gate 1.316/1.316, zero falliti/ignorati, consumer/simboli | Grafica B approvata globalmente |
| M12C1–C3 | 8 + 20 + 19 mirati PASS riferiti | C1–C2 approvate; C3 aperta |
| M12C4–E5 | Gate E5 1.670/1.670, zero falliti/ignorati; 306 casi differiti recuperati | C3–C8/D/E grafica aperta; 47 catture e 33 scenari prodotti localmente; CSV non ricevuti |
| M12F1 | PASS riferito tramite launcher F4B R2 (19 nuovi casi inclusi) | Fasi, lifecycle e prestazioni da valutare |
| M12F2 | PASS riferito esplicitamente «m12f2 test ok», confermato nel gruppo R2 (12 nuovi) | Parità grafica da verificare |
| M12F3 | PASS riferito tramite launcher F4B R2 (13 nuovi) | Accessibilità e prestazioni da valutare |
| M12F4A | PASS riferito tramite launcher F4B R2 (19 nuovi) | Parità RGB statica; pixel non approvati |
| M12F4B R2 | PASS riferito dall'utente «test passati» dopo R2 (27 nuovi) | Confronto grafico e DPI aperti |
| Handoff R1 | Verifiche documentali/statiche soltanto | Nessuna modifica runtime; packaging/test asset aggiornati, da eseguire nel prossimo gate |
| M12F4C iniziale | PASS riferito dall’utente «Test passati»; nessun log/totale | 48 PNG ricevuti; difetti segnalati, non approvato |
| M12F4C R2/R3 | R3 incluso nel launcher F4E R1; PASS riferito per il pacchetto F4E | Manuale OK riferito sul pacchetto; catture R3 non ricevute |
| M12F4C R4 | Solo demo/documentazione, incluso nella baseline F4E R1 | Report e catture R4 non ricevuti |
| M12F4D | 9 casi inclusi nel launcher F4E R1; PASS riferito per il pacchetto F4E | Manuale OK riferito sul pacchetto; catture radiali non ricevute |
| M12F4E R1 | PASS riferito, launcher 26 classi / minimo 466; nessun log o totale effettivo | Manuale OK salvo distinzione luce, disponibilità e posizione del pulsante |
| M12F4E R2 | 10 casi aggiunti; 26 classi / minimo 476; test passati riferiti, nessun log/totale | Tre piccole rifiniture richieste sulla calotta |
| M12F4E R3 | Minimi invariati (26 classi / 476); nessuna nuova conferma automatica esplicita | Utente: «illuminted button per ora ok»; catture non ricevute |
| M12F4F1 | 15 nuovi casi; 30 classi / minimo 599; non eseguito qui | 24 PNG e 16 righe geometriche previsti; da validare |
| M12F4F2 | 16 nuovi casi; 35 classi / minimo 740; non eseguito qui | 18 PNG e 12 righe geometriche previsti; da validare |
| M12F4F3 R1 | Build Windows riferita: libreria, benchmark e demo riusciti; test bloccati da CS0234 in M12F4F3StatusReadoutTests.cs:66 | Nessun esito test del launcher; catture da validare |
| M12F4F3 R2 | Qualificazione globale di Ellipse nel solo test; 22 casi, 39 classi / minimo 817 invariati; rebuild da eseguire | Grafica produttiva identica a R1 |
| M12F4F3 R5 — revisione utente 7×9 | 1.885/1.885 test Release, 0 ignorati, riportati nel registro incluso nello ZIP ricevuto; log non allegato, non rieseguiti qui. 12 casi nuovi; 40 classi / minimo 829 mirati. | Utente: «Ora sono a posto» riferito ai matrix display. Catture nuove non incluse; prestazioni live da misurare. |
| M12F4F4 | 5 nuovi casi, 41 classi / minimo 834; inclusi nel PASS F4F5 riferito, se eseguito il launcher previsto. Minimo cumulativo atteso 1.890. | Nessun cambiamento produttivo o demo; parità dei file con R5 verificata staticamente. |
| M12F4F5 | Utente: «test passati». Launcher previsto 48 classi / minimo 971; nessun log o totale comunicato. Cumulativo atteso 1.896, non misurato. | Solo template IndustrialSwitch e AlarmAnnunciator; grafica da verificare. |
| M12F4F6 | Utente: «test ok»; launcher previsto 50 classi / minimo 990; nessun log o totale. Cumulativo atteso 1.900. | Solo testata IndustrialScreen; catture da eseguire. |
| M12F4G1 | 11 nuovi casi; 51 classi / minimo 1.001; cumulativo atteso 1.911. Non eseguito qui. | Risorse neutre e chiarimento assistivo ACK; template invariati. |
| M12F4G1 R1, run riferito | M12F4F5SwitchAlarmReadoutTests: 5/6, 1 fallito, 0 ignorati; riga 56 IsVisible | Nessuna nuova evidenza grafica; il launcher non è PASS. |
| M12F4G1 R2 | Corretto e rafforzato lo stesso caso; minimi invariati; utente «Tutti i test sono passati» 15/12, nessun log o totale | Sorgenti produttivi, template e demo invariati. |
| M12F4G2A | 13 nuovi casi; 52 classi / minimo 1.014; cumulativo atteso 1.924. Non eseguito qui. | Tre binding tipizzati, 23 chiavi neutre; geometria R5 invariata. |

## Ordine operativo vigente (15/12)

L'utente anticipa M13–M17 e rinvia i residui M12F4G2B–H a dopo CRT11. F4G2A resta baseline produttiva e richiede il gate mirato prima di M13A1. Nessun nuovo caso o PASS nel riordino; minimo cumulativo atteso 1.924 invariato fino al prossimo incremento. README ampliato con riferimenti a PNG storici e script di refresh in staging; R2 corregge il preflight dopo errore riferito dall’utente: selezione dal Markdown, controllo dei nomi e confronto degli insiemi senza dipendenza dall’ordine. Dopo R2 l’utente ha inviato le catture reali: 47 PNG aggiornati, 16/16 hash di revisione verificati e coincidenti con il catalogo completo, hash del manifest sorgente esatto. Importazione e provenienza documentate in DEMO_CATALOG.md. Nessuna esecuzione .NET locale o nuovo PASS attribuito; validazione grafica completa, gate mirato F4G2A e pack restano aperti.

## Provenienza e limiti

- M12E5: `scripts\validate-m12e5.cmd`, exit 0 riportato nella baseline locale `IndustrialControls-main(1).zip`. Vedi [registro E5](M12E_VALIDATION.md). Conservate le correzioni alle penne immutabili, ai dati xUnit nullable e la cattura Scope Lab. Non sono presenti i log/CSV originali del run.
- R1 F4B: il rebuild pulito ha eliminato i sei errori CS0117/CS1061, ma xUnit2031 ha bloccato i test. R2 corregge solo Assert.Single; l'utente ha riferito «test passati» il 14/12/2026. Non sono stati ricevuti log, totale eseguito, numero di ignorati o approvazione visiva.
- La copertura F1–F4B si ricava dal comando R2 `scripts\validate-m12f4b.cmd`: 34 classi, **minimo 556 esecuzioni** (90 nuovi casi unici rispetto a E5, 466 regressioni). La conferma è riferita, non un conteggio misurato qui. Nessun ulteriore debito mirato F1–F4B noto; resta il nuovo gate cumulativo.
- **1.873 era il minimo cumulativo atteso per R2**, 1.760 prima di F4C + 23 casi iniziali + 8 R3 + 9 F4D + 10 F4E R1 + 10 R2 + 15 F4F1 + 16 F4F2 + 22 F4F3. Il minimo precedente era 1.670 + 19 + 12 + 13 + 19 + 27 = 1.760; non è un nuovo PASS cumulativo. Il gate E5 da solo non certifica le modifiche successive. La revisione utente aggiunge 12 casi (minimo atteso 1.885); il registro ricevuto riporta 1.885/1.885 Release. Resta distinto il gate di packaging alla prossima milestone.
- F4C: baseline SHA-256 471/471, CRC e radice verificati. `scripts\validate-m12f4c.cmd`: 19 classi, minimo 377 esecuzioni; `scripts\capture-m12f4c.cmd` genera 48 PNG effettivi quando eseguito. Dopo il primo feedback grafico il layout dei tre gauge è stato corretto per portare l’unità dentro il display, aumentare il margine superiore del DeviationGauge e separare meglio il readout del LinearGauge verticale. R3: unità presente nel frame anche senza suffisso, test effettivo del frame e geometria (8 casi), due PNG originali selezionati conservati; catture non ricevute. R4 mantiene il codice produttivo R3 e aggiunge soltanto report geometrico e integrità del run nella demo; minimi dei test invariati. SDK .NET assente in ambiente di preparazione, nessun PASS eseguito qui né PNG R3 ricevuto. Due test preesistenti adeguati alla presentazione (A6/C2), non rimossi. Il dossier F4C è aggiunto al contratto package; gate package non eseguito. Vedi [contratto F4C](M12F4C_GAUGE_COMPARISON.md).
- F4D: l’utente autorizza il 14/12/2026 a proseguire senza collaudi immediati. Il successivo PASS mirato riferito su F4E R1 recupera il collaudo incluso nel suo launcher; nessun PASS cumulativo nuovo. RadialGauge esterno implementato, quadrante interno e RadialGaugeDial protetti. `validate-m12f4d.cmd` include F4C e regressioni radiali; le catture non sono state ricevute. Vedi [F4D](M12F4D_RADIAL_READOUT.md).
- F4E: tema esclusivo del pulsante, riuso IndustrialLamp, solo calotta mobile, legenda e ghiera fisse. R1: test passati e manuale OK riferiti il 14/12, con riserva sul pulsante. `validate-m12f4e.cmd` include F4C–D; nessun log/totale o nuove catture ricevuti. R2: solo tema del pulsante e convertitore ottico interno, regressioni e demo comparativa; test passati riferiti, ma l’utente richiede tre piccoli aggiustamenti estetici. R3: nessuna modifica ai minimi o ai lanciatori; luce centrata nella ghiera, ombra della luce rimossa, rientro simmetrico con scala 0,656. Grafica accettata per ora dall’utente; nessuna nuova conferma automatica esplicita per R3. Vedi [F4E](M12F4E_PUSHBUTTON_LENS.md).
- F4F1: nuovi template TankDisplay/ValveIndicator, 15 casi aggiunti, 108 regressioni specifiche incluse nel launcher cumulativo da 599 minimi. Corretto anche il report demo F4E R3 obsoleto; nessuna modifica al pulsante. SDK assente, nessun nuovo PASS. Vedi [F4F1](M12F4F1_VESSEL_READOUT.md).
- F4F2: letture RotaryKnob e IndustrialSlider, 16 nuovi casi, 125 regressioni preesistenti aggiunte al launcher F4F1; nessuna modifica a comando, feedback o preview. Test e catture F4F1–F2 differiti; vedi [F4F2](M12F4F2_OPERATOR_READOUT.md).
- F4F3: stati a matrice e fallback testuale integrale per testi non rappresentabili; dettaglio permissivi su tre righe. 22 nuovi casi e 55 regressioni aggiunte al launcher F4F2. F4F1–F3 collaudi differiti, incluse geometrie del pannello nel PidFaceplate; vedi [F4F3](M12F4F3_STATUS_READOUT.md).
- Handoff: sorgenti C#, AXAML, demo, benchmark e immagini invariati. Sono cambiati documenti e contratti di packaging/asset di test; non affermare che le modifiche al gate siano già state compilate o eseguite. Nessuna promozione o pubblicazione.

- Acquisizione R5: sorgente `IndustrialControls-main(2).zip`, SHA-256 `0a69dde98d377a77801c0d8245f8b17db8532360ba3864d8c8e5835fb056a194`, 511 file, 510/510 hash, CRC integro, radice unica, nessun output rigenerabile. Rispetto a R2: 39 file modificati (manifest incluso), 3 aggiunti, nessun rimosso. Rispetto a R4: 50 modificati (manifest incluso), 1 aggiunto, nessun rimosso. R3/R4 assistente respinte e sostituite dalla revisione utente; non applicare il piano di ripristino R5A–G. Il consolidamento R5 non altera codice, test, launcher o immagini ricevuti.

- F4F4: inventario residui e protezione dei cinque strumenti, nessuna nuova resa grafica. Vedi [F4F4](M12F4F4_READOUT_REVIEW.md).

- F4F5: due template circoscritti, nessuna modifica C# produttiva o demo. PASS riferito dall’utente il 15/12, senza log, comando o totale. Vedi [F4F5](M12F4F5_SWITCH_ALARM_READOUT.md).
- F4F6: solo testata IndustrialScreen e convertitore interno; quattro nuovi casi e 15 regressioni C8 nel launcher (50 classi, 990 minimi). Minimo cumulativo atteso 1.900; ultimo totale Release riportato resta 1.885 R5. Nessun nuovo run o cattura qui. Vedi [F4F6](M12F4F6_SCREEN_READOUT.md).

- F4F6: PASS riferito dall’utente il 15/12, senza comando, log o totale. F4G1: 22 diciture neutre + descrizione assistiva, 11 casi, nessun nuovo run .NET; localizzazione residua F4G2 e consolidamento F4G3 aperti. Vedi [F4G1](M12F4G1_READOUT_RESOURCES.md).

## Evidenze e prossimi collaudi

Usare [RELEASE_CHECKLIST.md](RELEASE_CHECKLIST.md) per procedure; [M12C_VALIDATION.md](M12C_VALIDATION.md), [M12E_VALIDATION.md](M12E_VALIDATION.md), i dossier F1–F4B e il piano Industrial90 per le matrici manuali. [PERFORMANCE.md](PERFORMANCE.md) per i benchmark comparativi e gli output da conservare. [Registro storico M11](M11_VALIDATION_RECORD.md), [A](M12A_VALIDATION.md), [B](M12B_VALIDATION.md) per la provenienza. Il log originale M12B8 rimane in `docs/evidence/M12B8/tests.log`. Non inventare PNG, log, hash o tempi; non trasformare la conferma automatica in approvazione grafica.
