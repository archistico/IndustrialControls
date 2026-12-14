# Ripresa nuova chat — M12F4F3 R2

## Ingresso

1. Estrarre lo ZIP integrale in una cartella vuota; verificare CRC, unica radice `IndustrialControls-main`, manifest SHA-256 (tutti i file tranne il manifest) e assenza di output rigenerabili. Non sovrapporre pacchetti con la stessa versione.
2. Leggere [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md), [VALIDATION_STATUS.md](VALIDATION_STATUS.md), [ROADMAP.md](ROADMAP.md) e [M12_AUDIT_DECISIONS.md](M12_AUDIT_DECISIONS.md). Fonte originale audit in [M12_AUDIT_CLAUDE_ORIGINAL.md](M12_AUDIT_CLAUDE_ORIGINAL.md).
3. Per i lotti in corso leggere [M12F4F3_STATUS_READOUT.md](M12F4F3_STATUS_READOUT.md), [M12F4F2_OPERATOR_READOUT.md](M12F4F2_OPERATOR_READOUT.md), [M12F4F1_VESSEL_READOUT.md](M12F4F1_VESSEL_READOUT.md), [M12F4E_PUSHBUTTON_LENS.md](M12F4E_PUSHBUTTON_LENS.md), [M12F4D_RADIAL_READOUT.md](M12F4D_RADIAL_READOUT.md), [M12F4C_GAUGE_COMPARISON.md](M12F4C_GAUGE_COMPARISON.md), [M12F4_INDUSTRIAL90.md](M12F4_INDUSTRIAL90.md), [M12F4A_INVENTORY_PALETTE.md](M12F4A_INVENTORY_PALETTE.md), [M12F4B_SEVEN_SEGMENT.md](M12F4B_SEVEN_SEGMENT.md), [VISUAL_LANGUAGE.md](VISUAL_LANGUAGE.md), [ARCHITECTURE.md](ARCHITECTURE.md), [PUBLIC_API.md](PUBLIC_API.md), [ACCESSIBILITY.md](ACCESSIBILITY.md). Verificare sorgenti e test reali, non inferire dal solo riepilogo.
4. Consultare gli altri dossier secondo l'indice, in particolare F1–F3, E, M11 e CRT prima di toccare i rispettivi contratti. Il README è ora una presentazione; la galleria completa è [CONTROL_GUIDE.md](CONTROL_GUIDE.md).

## Baseline e prossima attività

L’utente ha riferito PASS F4E R2 e il 14/12 ha accettato per ora la grafica F4E R3, autorizzando la prosecuzione. Nessuna nuova conferma esplicita dei test R3. E5 resta ultimo gate cumulativo confermato 1.670; minimo atteso F4F3 1.873.

**M12F4F3 R2**: correzione CS0234 (qualificazione globale Ellipse nel test), rebuild da eseguire. SelectorSwitch, InterlockIndicator, SignalQualityIndicator, PermissivePanel; 22 nuovi casi, 39 classi / minimo 817 (include F4F1–F2). Dossier [F4F3](M12F4F3_STATUS_READOUT.md), launcher `scripts\validate-m12f4f3.cmd` e `scripts\capture-m12f4f3.cmd`. F4F1–F3 da collaudare, nessuna promozione; successivo F4F4 solo residui IndustrialKnob, PidFaceplate, BitFieldIndicator, CounterDisplay e LevelMeter. Non anticipare F4G o F5.

## Vincoli permanenti

- C#/Avalonia indipendente da demo, PLC e NuclearReactorSimulator; nessun algoritmo PID o logica safety implicita. Host responsabile di autorizzazioni, interlock, feedback e conferma; qualità distinta dal valore, zero distinto dal dato mancante.
- Industrial90: strumenti fisici leggibili, niente neon decorativo; lampadine come indicatori senza cifra 0/1 dinamica sotto LED; alfabeto circolare 5×7 approvato e glifi aggiuntivi preservati. Serigrafia leggibile a strumento spento, letture elettroniche a segmenti/matrice. Proteggere IndustrialDiagram, RadialGaugeDial e quadranti con valore interno.
- IndustrialKnob distinto da RotaryKnob: tre finiture, display separato 20 DIP dall'intera scala, cornice autonoma centrata; PV indipendente facoltativo, anteprima ambra, SET facoltativo; nessuna scrittura automatica di Value. Fine corsa senza rollover, tacche indipendenti dagli scatti.
- Preservare API legacy, default `DeferOperatorCommit=false`, richiesta e feedback separati, ACK/RESET e latch/lampada indipendenti. Oscilloscopio legacy per indice default e Timed opt-in; tempo acquisizione distinto dal clock UI e dal TimeProvider PID.
- Versione 1.2.0-dev.1; niente pubblicazione o promozione prima di H4 esplicito. Solo cinque nuovi strumenti approvati dopo M12H (CommandConfirmButton, KeySwitch, StackLight, EquipmentIndicator, CrtTerminal); SixteenSegmentDisplay e altri candidati non approvati.
- ZIP integrale con unica radice, manifest, sorgenti, test, script, documenti canonici, screenshot reali ed evidenze selezionate; senza artifacts/bin/obj/.vs/TestResults. Non indebolire i test. Distinguere verifiche statiche/Python, .NET e approvazione visiva. README breve e visuale, dettagli nelle pagine dedicate; aggiornare in sede, non duplicare storia.

## Messaggio pronto per una nuova chat

Riprendiamo IndustrialControls da **M12F4F3 R2**. R1: build dei test bloccata da CS0234, corretto in R2; rieseguire il launcher prima di F4F4. Verifica manifest, CRC e unica radice IndustrialControls-main; leggi i documenti canonici indicati sopra. E5 1.670 PASS, F4E R2 test passati riferiti; F4E R3 grafica accettata per ora. Minimo cumulativo 1.873 non ancora eseguito. F4F1–F3 da validare, prossimo F4F4. Preservare tutti i vincoli, README breve e ZIP integrale autosufficiente.
