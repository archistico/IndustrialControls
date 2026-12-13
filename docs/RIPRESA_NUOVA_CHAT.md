# Ripresa nuova chat — IndustrialControls M12A7 R1

14/12/2026 — M12A7 R1: la compilazione cumulativa M12A7 (run `20261214-002623-cd00b503`, wrapper `20261214-002609-7fd65276`) si è interrotta con 2 errori xUnit2031 e 0 avvisi, secondo il log comunicato dall’utente. Nessun test cumulativo eseguito. Corrette esclusivamente le due chiamate `Assert.Single` in M12A6GaugeAvailabilityTests passando il predicato direttamente; stessi filtri e stessa cardinalità. Nessuna modifica produttiva, nessuna soppressione degli analyzer. Rieseguire `scripts\validate-m12a7.cmd` da una nuova estrazione R1; conservare le evidenze del run fallito. PNG reali del run non acquisiti; nessun nuovo PASS attribuito.


M12A7 predisposto per il consolidamento; baseline applicativa invariata M12A6. M12A0: 13/13 automatici e W01–W04 4/4 PASS riferiti; A9/M2 non riprodotti nei casi verificati. A1–A3 R1: 49 casi previsti riferiti PASS dopo la correzione CS1061; A4–A6: 50 casi ancora pendenti (14+26+10). Totale mirato M12A: 112 casi previsti, 62 riferiti PASS. Log originali non acquisiti. Nessun nuovo PASS dedotto dal comando di continuare; gate cumulativo, catture e collaudo visivo A1–A6 pendenti.

## Punto di partenza

13/12/2026. Baseline applicativa M12A6, consegna di consolidamento M12A7 (derivata da M11A5C), versione 1.2.0-dev.1, .NET 10, Avalonia 12.0.5. L’utente ha confermato «Test passati e validato.» Il gate cumulativo automatico M10/M11 è da considerare superato per conferma utente, non da ripetere per il solo cambio chat. Il run A5B precedente aveva 1.038 test, 5 falliti; non confondere quel conteggio con il run finale. Le correzioni A5C riguardano serializzazione xUnit e preparazione delle finestre Headless.

M12A0 concluso: 13/13 test automatici (10 M2, 3 A9) e W01–W04 4/4 PASS riferiti dall’utente il 13/12/2026; log originali non ricevuti. A9 e M2 non riprodotti nei casi verificati; nessuna correzione anticipata. Conservare le regressioni e riesaminare i contratti nella revisione allarmi M12B4/F2. M12A1–A3: test mirati superati per conferma utente dopo R1; verifica visiva pendente. M12A4–A6 implementati, test e verifica visiva pendenti. I PNG IndustrialLamp, BacklitAlarmIndicator, RadialGauge, LinearGauge, DigitalGauge e DeviationGauge sono ancora quelli precedenti, non evidenze delle correzioni. Verificare SHA256SUMS.txt e unica radice IndustrialControls-main. Il PNG IndustrialKnob e le evidenze del PC non sono stati forniti: usare la cartella locale già validata quando possibile. Eseguire `scripts\validate-m12a7.cmd`: cattura reale e gate cumulativo originale, senza ripetere separatamente i launcher A4–A6. Non inventare PNG, hash o log. Non promuovere o pubblicare 1.2.0-dev.1.

## Lettura canonica

1. README.md, docs/M11_VALIDATION_RECORD.md, docs/PROJECT_HANDOFF.md, docs/ROADMAP.md.
2. docs/M12A_VALIDATION.md (gate e matrice manuale), docs/M12_AUDIT_DECISIONS.md (decisioni approvate e 40 rilievi), docs/M12_AUDIT_CLAUDE_ORIGINAL.md (fonte integrale).
3. docs/ARCHITECTURE.md, docs/PUBLIC_API.md, docs/ACCESSIBILITY.md.
4. docs/VISUAL_LANGUAGE.md, docs/LED_MATRIX_FONT.md (e PNG originale), docs/CONTROL_CATALOG.md, docs/DEMO_CATALOG.md.
5. docs/M11_INDUSTRIAL_KNOB.md, docs/M10_VALIDATION.md, docs/M9_VALIDATION.md, docs/PERFORMANCE.md, docs/RELEASE_CHECKLIST.md.
6. Dossier M9/M10 e CHANGELOG.md per dettagli storici; non usare vecchie istruzioni come stato corrente.

## Decisioni da conservare

- Libreria C#/Avalonia indipendente dalla demo, PLC e NuclearReactorSimulator. Nessun algoritmo PID o logica safety implicita. Host responsabile di autorizzazioni, interlock, feedback e conferma; qualità distinta dal valore, zero distinto dal dato mancante.
- Industrial90: strumenti fisici leggibili, niente neon decorativo, renderer vettoriali coerenti, lampadine come indicatori (nessuna cifra 0/1 dinamica sotto il LED), vero alfabeto matriciale circolare 5×7 approvato; SevenSegmentDisplay e stile precedente preservati.
- IndustrialKnob indipendente da RotaryKnob: tre finiture, separazione display 20 DIP dall’intera scala, cornice autonoma centrata; PV facoltativo indipendente, anteprima ambra, SET facoltativo; nessuna scrittura automatica di Value. Fine corsa senza rollover, tacche indipendenti dagli scatti.
- ZIP integrale a ogni incremento, unica radice IndustrialControls-main, manifest SHA-256, nessuna dipendenza da patch precedenti. Conservare codice, test, immagini effettive e regole; aggiornare i documenti canonici in sede. Non indebolire i test. Distinguere verifiche Python, test .NET e approvazione visiva.

## Prossime attività approvate

M12A–M12H approvata il 13/12/2026. Consultare registro M12, roadmap e M12A_VALIDATION.md. Eseguire `scripts\validate-m12a7.cmd`: cattura reale e gate cumulativo originale, senza ripetere separatamente i launcher A4–A6. M12B1 solo dopo gate positivo e accettazione grafica. H1 evidenze originali non bloccante; H2 manuale e H3 benchmark coordinati con M12; H4 decisione di release dopo consolidamento. Nessuna promozione stabile, nuovo controllo, deprecazione legacy, modifica del default slider o redesign globale. CommandConfirmButton, KeySwitch, StackLight ed EquipmentIndicator approvati per dopo M12H. Nessuna estensione opzionale senza accordo separato.

## Messaggio pronto per una nuova chat

Riprendiamo IndustrialControls dal pacchetto M12A7 R1 di consolidamento (baseline applicativa M12A6, versione 1.2.0-dev.1). Verifica manifest e leggi i documenti canonici, soprattutto ROADMAP, M12_AUDIT_DECISIONS e M12A_VALIDATION. A0–A3 PASS riferito, A4–A6 senza esito comunicato. Eseguire `scripts\validate-m12a7.cmd`: cattura reale e gate cumulativo originale, senza ripetere separatamente i launcher A4–A6. Acquisire risultato e matrice V01–V18 prima di M12B1. Preservare Industrial90, legacy, default slider, contratti host e display IndustrialKnob a 20 DIP. CommandConfirmButton, KeySwitch, StackLight ed EquipmentIndicator approvati solo per dopo M12H. ZIP integrali con manifest a ogni incremento.
