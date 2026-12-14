# Ripresa nuova chat — M12F4F3 R5

## Ingresso

1. Estrarre lo ZIP integrale in una cartella vuota; verificare CRC, unica radice `IndustrialControls-main`, manifest SHA-256 (tutti i file tranne il manifest) e assenza di output rigenerabili. Non sovrapporre pacchetti con la stessa versione.
2. Leggere [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md), [VALIDATION_STATUS.md](VALIDATION_STATUS.md), [ROADMAP.md](ROADMAP.md) e [M12_AUDIT_DECISIONS.md](M12_AUDIT_DECISIONS.md). Fonte originale audit in [M12_AUDIT_CLAUDE_ORIGINAL.md](M12_AUDIT_CLAUDE_ORIGINAL.md).
3. Per i lotti in corso leggere [M12F4F3_STATUS_READOUT.md](M12F4F3_STATUS_READOUT.md), [M12F4F2_OPERATOR_READOUT.md](M12F4F2_OPERATOR_READOUT.md), [M12F4F1_VESSEL_READOUT.md](M12F4F1_VESSEL_READOUT.md), [M12F4E_PUSHBUTTON_LENS.md](M12F4E_PUSHBUTTON_LENS.md), [M12F4D_RADIAL_READOUT.md](M12F4D_RADIAL_READOUT.md), [M12F4C_GAUGE_COMPARISON.md](M12F4C_GAUGE_COMPARISON.md), [M12F4_INDUSTRIAL90.md](M12F4_INDUSTRIAL90.md), [M12F4A_INVENTORY_PALETTE.md](M12F4A_INVENTORY_PALETTE.md), [M12F4B_SEVEN_SEGMENT.md](M12F4B_SEVEN_SEGMENT.md), [VISUAL_LANGUAGE.md](VISUAL_LANGUAGE.md), [ARCHITECTURE.md](ARCHITECTURE.md), [PUBLIC_API.md](PUBLIC_API.md), [ACCESSIBILITY.md](ACCESSIBILITY.md). Verificare sorgenti e test reali, non inferire dal solo riepilogo.
4. Consultare gli altri dossier secondo l'indice, in particolare F1–F3, E, M11 e CRT prima di toccare i rispettivi contratti. Il README è ora una presentazione; la galleria completa è [CONTROL_GUIDE.md](CONTROL_GUIDE.md).

## Baseline e prossima attività

Il 15/12 l’utente consegna la revisione 7×9 e conferma che i matrix display sono a posto. Il registro ricevuto riporta 1.885/1.885 test Release, zero ignorati; log originale non allegato. Nessun nuovo test eseguito qui. Launcher `scripts\validate-m12f4f3.cmd`: 40 classi, minimo 829. R3/R4 assistente sono superate; il piano di rollback non è più attivo.

**M12F4F3 R5** identifica questa baseline con solo consolidamento documentale. Sorgenti e test ricevuti preservati integralmente. Il contratto attuale è [LED_MATRIX_FONT.md](LED_MATRIX_FONT.md) e [F4F3](M12F4F3_STATUS_READOUT.md). Prima di F4F4 inventariare soltanto i residui, non cambiare geometria, passo, renderer, margini o palette delle matrici approvate. Nessuna promozione.

## Vincoli permanenti

- C#/Avalonia indipendente da demo, PLC e NuclearReactorSimulator; nessun algoritmo PID o logica safety implicita. Host responsabile di autorizzazioni, interlock, feedback e conferma; qualità distinta dal valore, zero distinto dal dato mancante.
- Industrial90: strumenti fisici leggibili, niente neon decorativo; lampadine come indicatori senza cifra 0/1 dinamica sotto LED; matrici 7×9 a passo 3,2 DIP, maschere 5×7 originali preservate, geometria e margini della revisione utente protetti. Serigrafia leggibile a strumento spento, letture elettroniche a segmenti/matrice. Proteggere IndustrialDiagram, RadialGaugeDial e quadranti con valore interno.
- IndustrialKnob distinto da RotaryKnob: tre finiture, display separato 20 DIP dall'intera scala, cornice autonoma centrata; PV indipendente facoltativo, anteprima ambra, SET facoltativo; nessuna scrittura automatica di Value. Fine corsa senza rollover, tacche indipendenti dagli scatti.
- Preservare API legacy (Font5x7 resta nel tipo ma viene normalizzato a Font7x9 nella baseline utente), default `DeferOperatorCommit=false`, richiesta e feedback separati, ACK/RESET e latch/lampada indipendenti. Oscilloscopio legacy per indice default e Timed opt-in; tempo acquisizione distinto dal clock UI e dal TimeProvider PID.
- Versione 1.2.0-dev.1; niente pubblicazione o promozione prima di H4 esplicito. Solo cinque nuovi strumenti approvati dopo M12H (CommandConfirmButton, KeySwitch, StackLight, EquipmentIndicator, CrtTerminal); SixteenSegmentDisplay e altri candidati non approvati.
- ZIP integrale con unica radice, manifest, sorgenti, test, script, documenti canonici, screenshot reali ed evidenze selezionate; senza artifacts/bin/obj/.vs/TestResults. Non indebolire i test. Distinguere verifiche statiche/Python, .NET e approvazione visiva. README breve e visuale, dettagli nelle pagine dedicate; aggiornare in sede, non duplicare storia.

## Messaggio pronto per una nuova chat

Riprendiamo IndustrialControls da **M12F4F3 R5**, revisione utente delle matrici del 15/12/2026. Verifica manifest, CRC e radice unica; leggi documenti canonici. 1.885/1.885 test Release riportati nel registro ricevuto, log non allegato; matrici accettate dall’utente. Non ripristinare R2, R3 o R4. Prossimo F4F4: solo inventario e interventi residui, senza modificare renderer e resa già approvati. Conservare tutti i vincoli e ZIP integrale autosufficiente.
