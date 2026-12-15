# Project handoff — indice canonico

**Baseline:** M12F4G2A, 15/12/2026, `1.2.0-dev.1`, C#/.NET 10, Avalonia 12.0.5. R5 utente protetta. F4G1 R2 PASS riferito, 51 classi / 1.001 minimi, senza log/totale; ultimo totale Release riportato 1.885. F4G2A tank/valvole, 13 nuovi casi; 52 classi / 1.014 minimi, cumulativo atteso 1.924. Riorganizzazione 15/12: gate mirato F4G2A, poi M13A1; M12 residuo sospeso fino a CRT11. README e catalogo aggiornati con 47 PNG reali ricevuti dall’utente il 15/12, 16/16 hash di revisione verificati; provenienza in DEMO_CATALOG.md. Nessun nuovo PASS automatico. Roadmap macro/meso/micro canonica.

## Come orientarsi

| Documento | Responsabilità |
|---|---|
| [RIPRESA_NUOVA_CHAT.md](RIPRESA_NUOVA_CHAT.md) | Procedura di ingresso, vincoli e prompt di ripresa |
| [VALIDATION_STATUS.md](VALIDATION_STATUS.md) | Unica fonte dello stato corrente di collaudo e provenienza degli esiti |
| [ROADMAP.md](ROADMAP.md) | Piano macro/meso/micro, dipendenze, criteri di uscita e cinque controlli M13–M17 anticipati |
| [M12F4G2A_VESSEL_RESOURCES.md](M12F4G2A_VESSEL_RESOURCES.md) | Stati tipizzati tank/valvole, parità inglese e gate |
| [M12_AUDIT_DECISIONS.md](M12_AUDIT_DECISIONS.md) / [originale](M12_AUDIT_CLAUDE_ORIGINAL.md) | Decisioni approvate, 40 rilievi e criteri; fonte integra |
| [M12F4_INDUSTRIAL90.md](M12F4_INDUSTRIAL90.md), [inventario](M12F4A_INVENTORY_PALETTE.md), [segmenti](M12F4B_SEVEN_SEGMENT.md) | Contratto estetico e migrazione; obbligatori per F4C |
| [M12F4C_GAUGE_COMPARISON.md](M12F4C_GAUGE_COMPARISON.md) | Contratto e confronto reale riproducibile dei tre gauge |
| [M12F4G1_READOUT_RESOURCES.md](M12F4G1_READOUT_RESOURCES.md) | Risorse neutre, semantica ACK e localizzazione residua |
| [M12F4F6_SCREEN_READOUT.md](M12F4F6_SCREEN_READOUT.md) | Cornice schermo e protezione renderer grafici |
| [M12F4F5_SWITCH_ALARM_READOUT.md](M12F4F5_SWITCH_ALARM_READOUT.md) | Stati residui di interruttori e allarmi; protezione lenti |
| [M12F4F4_READOUT_REVIEW.md](M12F4F4_READOUT_REVIEW.md) | Verifica conservativa dei cinque strumenti e regressioni di composizione |
| [M12F4F3_STATUS_READOUT.md](M12F4F3_STATUS_READOUT.md) | Stati a matrice, fallback e conteggi permissivi |
| [M12F4F2_OPERATOR_READOUT.md](M12F4F2_OPERATOR_READOUT.md) | Rotary/slider: SP, PV, preview e confronto |
| [M12F4F1_VESSEL_READOUT.md](M12F4F1_VESSEL_READOUT.md) | Tank/Valve: letture, qualità, geometria e confronto |
| [M12F4E_PUSHBUTTON_LENS.md](M12F4E_PUSHBUTTON_LENS.md) | Calotta, ghiera e confronto pulsante |
| [M12F4D_RADIAL_READOUT.md](M12F4D_RADIAL_READOUT.md) | Lettura radiale esterna, riferimento interno e collaudo differito |
| [ARCHITECTURE.md](ARCHITECTURE.md), [PUBLIC_API.md](PUBLIC_API.md), [ACCESSIBILITY.md](ACCESSIBILITY.md) | Contratti, responsabilità e dettagli tecnici |
| [VISUAL_LANGUAGE.md](VISUAL_LANGUAGE.md), [LED_MATRIX_FONT.md](LED_MATRIX_FONT.md) | Stile e alfabeto approvati; PNG e SVG originali |
| [M12F1](M12F1_SHARED_CLOCK.md), [M12F2](M12F2_ALARM_STATE.md), [M12F3](M12F3_AUTOMATION_METADATA.md) | Scheduler, allarmi, metadata condivisi |
| [M12E specification](M12E_OSCILLOSCOPE_SPEC.md), [M12E validation](M12E_VALIDATION.md) | Oscilloscopio, frame, trigger, rendering e prove |
| [PERFORMANCE.md](PERFORMANCE.md), [RELEASE_CHECKLIST.md](RELEASE_CHECKLIST.md) | Misure, collaudi e gate; nessuna promozione automatica |
| [README](../README.md), [CONTROL_GUIDE.md](CONTROL_GUIDE.md), [PACKAGE_USAGE.md](PACKAGE_USAGE.md), [CONTROL_CATALOG.md](CONTROL_CATALOG.md), [DEMO_CATALOG.md](DEMO_CATALOG.md) | Presentazione breve, galleria/esempi, integrazione, inventario tecnico e navigazione |
| [PROCESS_DIAGRAM.md](PROCESS_DIAGRAM.md) | Contratto sinottici |
| [M11_INDUSTRIAL_KNOB.md](M11_INDUSTRIAL_KNOB.md) | Display 20 DIP, geometria e richieste |
| [CRT_TERMINAL_PLAN.md](CRT_TERMINAL_PLAN.md) | Specifica preliminare M17, CRT01–CRT11 |
| [CHANGELOG](../CHANGELOG.md), [DEVELOPMENT_HISTORY.md](DEVELOPMENT_HISTORY.md) | Cronologia, non istruzioni correnti |

## Dossier conservati per riferimento

- Validazioni e matrici originali: [M9](M9_VALIDATION.md), [M10](M10_VALIDATION.md), [M11](M11_VALIDATION_RECORD.md), [M12A](M12A_VALIDATION.md), [M12B](M12B_VALIDATION.md), [M12C](M12C_VALIDATION.md), [M12E](M12E_VALIDATION.md).
- Contratti M9/M10: [M9 instruments](M9_INSTRUMENTS.md), [M9 audit](M9J_AUDIT.md), [M10 research](M10_RESEARCH.md), [BitField](M10_BIT_FIELD.md), [StateTimeline](M10_STATE_TIMELINE.md), [PermissivePanel](M10_PERMISSIVE_PANEL.md), [CounterDisplay](M10_COUNTER_DISPLAY.md), [AnalysisChart](M10_ANALYSIS_CHART.md), [PidFaceplate](M10_PID_FACEPLATE.md).
- [Audit integrazione NuclearReactorSimulator](NUCLEAR_REACTOR_SIMULATOR_INTEGRATION_AUDIT.md): caso applicativo, non dipendenza della libreria. Le candidature non approvate restano tali.
- `docs/evidence/` contiene soltanto l'evidenza originale selezionata già disponibile. `screenshot/` contiene 47 catture per controllo e 8 immagini storiche di famiglia. Non sostituirle con illustrazioni o presunte catture nuove. Galleria corrente importata da catture M12F4G2A; procedura e provenienza in DEMO_CATALOG.md.

## Manutenzione documentale

README resta un abstract visuale, non un registro di avanzamento. Aggiornare in sede ROADMAP, VALIDATION_STATUS, API/architettura e i dossier interessati; una voce per incremento nel CHANGELOG. Non ricreare copie di riepiloghi in ogni file. Le versioni storiche delle istruzioni sono isolate nella cronologia e nei registri originari; eventuali contraddizioni di stato sono risolte dal registro corrente. Conservare font/asset necessari, test e script, anche storici se referenziati. Ogni ZIP integrale ha unica radice `IndustrialControls-main` e manifest SHA-256; escludere artifacts/bin/obj/.vs/TestResults e output rigenerabili.

Il pacchetto NuGet include la presentazione, la guida, tutti i PNG del catalogo, gli asset e i documenti pubblici già previsti. I dossier di sviluppo e le evidenze originali restano disponibili nello ZIP sorgente; i rimandi ai registri di progetto non implicano che siano tutti incorporati nel `.nupkg`. I dossier F4C, F4D e F4E sono inclusi per i rimandi della guida/API; i template Classic sono solo nella demo sorgente. La revisione finale del perimetro di pubblicazione è materia M12H/H4.
