# Registro corrente di validazione

**14/12/2026 — M12F4E, calotta illuminata; validazioni F4C–E differite su richiesta dell’utente. Versione 1.2.0-dev.1.** Questo registro prevale sulle diciture storiche di preparazione, non sostituisce le evidenze originali.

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
| M12F4C R2/R3 | R2 non confermato; R3 aggiunge 8 casi (31 F4C totali), .NET non eseguito qui | R3 corregge binding/frame e layout; nuovo confronto e approvazione aperti |
| M12F4C R4 | Solo demo e documentazione; nessun nuovo test né esito runtime | Export diagnostico: 48 PNG, 48 righe geometriche, manifest evidenze; da eseguire |
| M12F4D | 9 nuovi casi predisposti; 21 classi / minimo 419 esecuzioni nel launcher F4D; .NET non eseguito | 48 PNG radiali e report da generare; quadrante interno di riferimento; approvazione differita |
| M12F4E | 10 nuovi casi; 26 classi / minimo 466 esecuzioni nel launcher F4E; .NET non eseguito | 12 PNG e report da generare; pressione e blink nella demo live; approvazione differita |

## Provenienza e limiti

- M12E5: `scripts\validate-m12e5.cmd`, exit 0 riportato nella baseline locale `IndustrialControls-main(1).zip`. Vedi [registro E5](M12E_VALIDATION.md). Conservate le correzioni alle penne immutabili, ai dati xUnit nullable e la cattura Scope Lab. Non sono presenti i log/CSV originali del run.
- R1 F4B: il rebuild pulito ha eliminato i sei errori CS0117/CS1061, ma xUnit2031 ha bloccato i test. R2 corregge solo Assert.Single; l'utente ha riferito «test passati» il 14/12/2026. Non sono stati ricevuti log, totale eseguito, numero di ignorati o approvazione visiva.
- La copertura F1–F4B si ricava dal comando R2 `scripts\validate-m12f4b.cmd`: 34 classi, **minimo 556 esecuzioni** (90 nuovi casi unici rispetto a E5, 466 regressioni). La conferma è riferita, non un conteggio misurato qui. Nessun ulteriore debito mirato F1–F4B noto; resta il nuovo gate cumulativo.
- **1.810 è il minimo cumulativo atteso**, 1.760 prima di F4C + 23 casi iniziali + 8 R3 + 9 F4D + 10 F4E. Il minimo precedente era 1.670 + 19 + 12 + 13 + 19 + 27 = 1.760; non è un nuovo PASS cumulativo. Il gate E5 da solo non certifica le modifiche successive. Il controllo completo andrà eseguito alla prossima milestone di consolidamento, non soltanto per cambiare chat.
- F4C: baseline SHA-256 471/471, CRC e radice verificati. `scripts\validate-m12f4c.cmd`: 19 classi, minimo 377 esecuzioni; `scripts\capture-m12f4c.cmd` genera 48 PNG effettivi quando eseguito. Dopo il primo feedback grafico il layout dei tre gauge è stato corretto per portare l’unità dentro il display, aumentare il margine superiore del DeviationGauge e separare meglio il readout del LinearGauge verticale. R3: unità presente nel frame anche senza suffisso, test effettivo del frame e geometria (8 casi), due PNG originali selezionati conservati; nuovo collaudo e catture aperti. R4 mantiene il codice produttivo R3 e aggiunge soltanto report geometrico e integrità del run nella demo; minimi dei test invariati. SDK .NET assente in ambiente di preparazione, nessun PASS né PNG R3. Due test preesistenti adeguati alla presentazione (A6/C2), non rimossi. Il dossier F4C è aggiunto al contratto package; gate package non eseguito. Vedi [contratto F4C](M12F4C_GAUGE_COMPARISON.md).
- F4D: l’utente autorizza il 14/12/2026 a proseguire senza collaudi immediati. F4C R2–R4 e F4D restano da compilare/collaudare; nessun PASS cumulativo nuovo. RadialGauge esterno implementato, quadrante interno e RadialGaugeDial protetti. `validate-m12f4d.cmd` include F4C e regressioni radiali; entrambi i launcher di cattura restano da eseguire. Vedi [F4D](M12F4D_RADIAL_READOUT.md).
- F4E: tema esclusivo del pulsante, riuso IndustrialLamp, solo calotta mobile, legenda e ghiera fisse. Nessuna modifica alle classi C# produttive. `validate-m12f4e.cmd` include F4C–D; tre launcher di cattura restano aperti. Vedi [F4E](M12F4E_PUSHBUTTON_LENS.md).
- Handoff: sorgenti C#, AXAML, demo, benchmark e immagini invariati. Sono cambiati documenti e contratti di packaging/asset di test; non affermare che le modifiche al gate siano già state compilate o eseguite. Nessuna promozione o pubblicazione.

## Evidenze e prossimi collaudi

Usare [RELEASE_CHECKLIST.md](RELEASE_CHECKLIST.md) per procedure; [M12C_VALIDATION.md](M12C_VALIDATION.md), [M12E_VALIDATION.md](M12E_VALIDATION.md), i dossier F1–F4B e il piano Industrial90 per le matrici manuali. [PERFORMANCE.md](PERFORMANCE.md) per i benchmark comparativi e gli output da conservare. [Registro storico M11](M11_VALIDATION_RECORD.md), [A](M12A_VALIDATION.md), [B](M12B_VALIDATION.md) per la provenienza. Il log originale M12B8 rimane in `docs/evidence/M12B8/tests.log`. Non inventare PNG, log, hash o tempi; non trasformare la conferma automatica in approvazione grafica.
