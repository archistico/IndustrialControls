# Project handoff — indice canonico

M12H1B4 FIX1 · 18/12/2026. L’utente riferisce 23 test H1 completati e 17/17 controlli Python superati su B4. Il comando quick si è fermato sull’alias Microsoft Store prima della raccolta. FIX1 condivide la ricerca di Python fra validazione e benchmark. Verifiche locali 17/17 e avvio Python isolato superati. Riprova Windows aperta con `.\scripts\run.cmd h1-charts check` e `.\scripts\run.cmd h1-charts quick`. [Dettagli](PERFORMANCE.md). Nessuna modifica C# o XAML. Minimi attesi 92 classi, 1.981 mirati e 2.885 cumulativi. Prossimo sviluppo L05.

**Consegne.** Includere sempre nella risposta i comandi Windows da eseguire dalla radice per test mirati, validazione completa e prove applicabili, con esiti attesi e destinazione dei log. Per L04 usare `.\scripts\validate.cmd h1`, `.\scripts\validate.cmd reference`, `.\scripts\run.cmd h1-charts quick` e `.\scripts\validate.cmd`.

M19A3 R2 · 17/12/2026. Pulsanti compatti da 56 DIP con bordo smussato, tre rilievi e corsa di 3 DIP. Revisione da compilare e verificare visivamente. M12H1B rimane aperto. [Guida](CONTROL_GUIDE.md#illuminatedpushbutton). Otto casi CompactPushButtonTests predisposti.

**Copia manuale Alarms2.** Minimi storici M19A3 · 92 classi, 1.964 mirati e 2.868 cumulativi. I 2.850 PASS documentati precedono le ultime modifiche.

**Aggiornamento M12H1B, 16/12/2026.** Acquisiti M01–M03 a scopo diagnostico e implementati L00 e L08 nella demo. Stato storico prima di H1B2. Per prove, limiti e ordine aggiornato consultare [prestazioni](PERFORMANCE.md) e [registro corrente](VALIDATION_STATUS.md). Le quantità H1A riportate sotto descrivono il punto di partenza.

**Baseline funzionale corrente:** CRT11 FIX1, 1.2.0-dev.1, .NET 10 / Avalonia 12.0.5, test e validazione visiva confermati dall’utente il 15/12/2026. Consolidamento CRT11 FIX1 C1: diagnostica matrix e riorganizzazione degli script predisposte. M12F4G2B/C/D implementati, collaudo differito; G2E inventario statico completato; G3A audit statico e regressioni predisposte; G3B contrasto statico e diagnostica catalogo predisposta; G3C consolidamento predisposto (B7 aperto); F5A audit statico completato; F5B1/B2 implementati (risorse fisse immutabili, geometrie ValveDial per istanza, helper interno e diagnostica DiagramJson); F5C consolidamento statico completato (guard e manifest), accettazione runtime F5 aperta; M12G1A caratterizzazione statica; G1B/C implementati (34 casi Headless predisposti); G2A audit statico e 16 regressioni predisposte; G2B implementato (+22 casi, CLR aperto); G2C correzioni circoscritte (+8 casi, desktop aperto); G3A inventario statico (+13 casi predisposti, UIA aperta); M12G3B focus/layout statico e registro live predisposti; M12G3C consolidato staticamente (18 gruppi manuali OPEN); renderer raster/CRT e asset utente invariati. Registro, non questo indice, fonte dello stato dei gate.

**Prossimo lavoro:** M12H1B (acquisizione secondo [protocollo M12H1A](PERFORMANCE.md) e [registro](M12H1_SCENARIOS.csv), L00–L04 e L08 presenti, L05–L07 da strumentare; [consolidamento G1–G3](ACCESSIBILITY.md#m12g3c--consolidamento-e-accettazione-differita); [G3B focus/layout statico e criteri live](ACCESSIBILITY.md#m12g3b--focus-leggibilità-e-host-vincolati); M12G3A [inventario statico e 13 casi predisposti](ACCESSIBILITY.md#m12g3a--inventario-e-contratti-di-accessibilità); [contratto G2C](M9_INSTRUMENTS.md#m12g2c--ciclo-di-vita-operatore), [roadmap](ROADMAP.md)); G2C predisposto con 8 regressioni, prove desktop aperte; G1C implementato, [contratto e DPI ancora aperti](PROCESS_DIAGRAM.md#m12g1c--ciclo-di-vita); recuperare le verifiche runtime F5 secondo [inventario F5](M12F5_GRAPHICS_INVENTORY.md). G3C predisposto; recuperare le evidenze [B7](M12F4G_TEXT_INVENTORY.md#g3c--consolidamento-e-debito-b7); acquisire quando possibile il benchmark CRT11 FIX1 C1 (`scripts/validate.cmd matrix`) e il gate M12F4G2B/C/D. L’utente ha autorizzato la prosecuzione senza poter testare ora. Nessuna ripetizione del collaudo FIX1 come prerequisito. Il gate unificato è predisposto con minimo 2.844 cumulativi, 89 classi / 1.940 minimi mirati. Recuperare log, consumer e cinque screenshot reali durante il consolidamento; nessuna ripetizione del collaudo già accettato come prerequisito. Versione/release H4 separata.

**Baseline grafica:** MatrixDisplay raster incrementale e fallback vettoriale, glifi e layout R5; CRT Fast e Vignette opzionale; StackLight FIX1 con brush immutabili. Vedere RIPRESA_NUOVA_CHAT.md per vincoli e PERFORMANCE.md per le misure e il prossimo benchmark. Nessuna aggiunta CRT07/08 senza approvazione.

## Come orientarsi

| Documento | Responsabilità |
|---|---|
| [RIPRESA_NUOVA_CHAT.md](RIPRESA_NUOVA_CHAT.md) | Procedura di ingresso, vincoli e prompt di ripresa |
| [VALIDATION_STATUS.md](VALIDATION_STATUS.md) | Unica fonte dello stato corrente di collaudo e provenienza degli esiti |
| [ROADMAP.md](ROADMAP.md) | Piano macro/meso/micro, dipendenze, criteri di uscita e cinque controlli M13–M17 anticipati |
| [M16A1_EQUIPMENT_INDICATOR.md](M16A1_EQUIPMENT_INDICATOR.md) | Contratto candidato e riferimento SVG Industrial90; modello A2, renderer statico B1, API pubblica B2, demo live C1, test, catture e gate C2 predisposti; stato e debito nel registro corrente |
| [M15A1_STACK_LIGHT.md](M15A1_STACK_LIGHT.md) | Specifica, bozzetto approvato, modello A2, renderer B1 e implementazione API/lifecycle B2, demo live e cattura C1 |
| [M14A1_KEY_SWITCH.md](M14A1_KEY_SWITCH.md) | Specifica, bozzetti, modello A2, faccia B1, interazioni B2, demo MVVM C1 e gate |
| [M13C1_COMMAND_CONFIRM_DEMO.md](M13C1_COMMAND_CONFIRM_DEMO.md) | Demo live, esempio MVVM, cattura reale e protocollo gate C2 |
| [M13B2_COMMAND_CONFIRM_BUTTON.md](M13B2_COMMAND_CONFIRM_BUTTON.md) | Wrapper pubblico, interazioni, lifecycle, gate B2 |
| [M13B1_COMMAND_CONFIRM_FACE.md](M13B1_COMMAND_CONFIRM_FACE.md) | Faccia interna, geometria R3, evidenze di diagnosi R1/R2 |
| [M13A2_COMMAND_CONFIRM_MODEL.md](M13A2_COMMAND_CONFIRM_MODEL.md) | Contratto del modello interno |
| [M13A1_COMMAND_CONFIRM_BUTTON.md](M13A1_COMMAND_CONFIRM_BUTTON.md) | Proposta API, macchina a stati e bozzetti di riferimento per B1/B2 |
| [M12F5_GRAPHICS_INVENTORY.md](M12F5_GRAPHICS_INVENTORY.md) | F5A–F5C: risorse statiche, ownership, guard e verifiche runtime residue |
| [M12F4G_TEXT_INVENTORY.md](M12F4G_TEXT_INVENTORY.md) | G2E: classificazione per famiglia, registro TSV riproducibile, capacità, audit G3A/G3B e rischi ancora da verificare in G |
| [M12F4G2A_VESSEL_RESOURCES.md](M12F4G2A_VESSEL_RESOURCES.md) | Stati tipizzati tank/valvole, parità inglese e gate |
| [M12_AUDIT_DECISIONS.md](M12_AUDIT_DECISIONS.md) / [originale](M12_AUDIT_CLAUDE_ORIGINAL.md) | Decisioni approvate, 40 rilievi e criteri; fonte integra |
| [M12F4_INDUSTRIAL90.md](M12F4_INDUSTRIAL90.md), [inventario](M12F4A_INVENTORY_PALETTE.md), [segmenti](M12F4B_SEVEN_SEGMENT.md) | Contratto estetico e migrazione |
| [M12F4C_GAUGE_COMPARISON.md](M12F4C_GAUGE_COMPARISON.md) | Contratto e confronto reale riproducibile dei tre gauge |
| [M12F4G1_READOUT_RESOURCES.md](M12F4G1_READOUT_RESOURCES.md) | Risorse neutre, semantica ACK e localizzazione residua |
| [M12F4F6_SCREEN_READOUT.md](M12F4F6_SCREEN_READOUT.md) | Cornice schermo e protezione renderer grafici |
| [M12F4F5_SWITCH_ALARM_READOUT.md](M12F4F5_SWITCH_ALARM_READOUT.md) | Stati residui di interruttori e allarmi; protezione lenti |
| [M12F4F4_READOUT_REVIEW.md](M12F4F4_READOUT_REVIEW.md) | Verifica conservativa dei cinque strumenti e regressioni di composizione |
| [M12F4F3_STATUS_READOUT.md](M12F4F3_STATUS_READOUT.md) | Stati a matrice, fallback e conteggi permissivi |
| [M12F4F2_OPERATOR_READOUT.md](M12F4F2_OPERATOR_READOUT.md) | Rotary/slider: SP, PV, preview e confronto |
| [M12F4F1_VESSEL_READOUT.md](M12F4F1_VESSEL_READOUT.md) | Tank/Valve: letture, qualità, geometria e confronto |
| [M12F4E_PUSHBUTTON_LENS.md](M12F4E_PUSHBUTTON_LENS.md) | Calotta, ghiera e confronto pulsante |
| [M12F4D_RADIAL_READOUT.md](M12F4D_RADIAL_READOUT.md) | Lettura radiale esterna e riferimento interno protetto |
| [ARCHITECTURE.md](ARCHITECTURE.md), [PUBLIC_API.md](PUBLIC_API.md), [ACCESSIBILITY.md](ACCESSIBILITY.md) | Contratti, responsabilità e dettagli tecnici |
| [VISUAL_LANGUAGE.md](VISUAL_LANGUAGE.md), [LED_MATRIX_FONT.md](LED_MATRIX_FONT.md) | Stile e alfabeto approvati; PNG e SVG originali |
| [M12F1](M12F1_SHARED_CLOCK.md), [M12F2](M12F2_ALARM_STATE.md), [M12F3](M12F3_AUTOMATION_METADATA.md) | Scheduler, allarmi, metadata condivisi |
| [M12E specification](M12E_OSCILLOSCOPE_SPEC.md), [M12E validation](M12E_VALIDATION.md) | Oscilloscopio, frame, trigger, rendering e prove |
| [PERFORMANCE.md](PERFORMANCE.md), [RELEASE_CHECKLIST.md](RELEASE_CHECKLIST.md) | Misure, collaudi e gate; nessuna promozione automatica |
| [README](../README.md), [CONTROL_GUIDE.md](CONTROL_GUIDE.md), [PACKAGE_USAGE.md](PACKAGE_USAGE.md), [CONTROL_CATALOG.md](CONTROL_CATALOG.md), [DEMO_CATALOG.md](DEMO_CATALOG.md) | Presentazione breve, galleria/esempi, integrazione, inventario tecnico e navigazione |
| [PROCESS_DIAGRAM.md](PROCESS_DIAGRAM.md) | Contratto sinottici, caratterizzazione G1A e criteri G1B/C |
| [M11_INDUSTRIAL_KNOB.md](M11_INDUSTRIAL_KNOB.md) | Display 20 DIP, geometria e richieste |
| [CRT_TERMINAL_PLAN.md](CRT_TERMINAL_PLAN.md) | Piano M17 CRT01–CRT11, contratto candidato, bozzetto SVG, modello CRT02, renderer CRT03, faccia CRT04, probe CRT05, ottica CRT06A, vignettatura parziale CRT07 e laboratorio CRT09 acquisiti; API pubblica e demo implementate, baseline FIX1 validata; evidenze nel registro |
| [CHANGELOG](../CHANGELOG.md), [DEVELOPMENT_HISTORY.md](DEVELOPMENT_HISTORY.md) | Cronologia, non istruzioni correnti |

## Dossier conservati per riferimento

- Validazioni e matrici originali: [M9](M9_VALIDATION.md), [M10](M10_VALIDATION.md), [M11](M11_VALIDATION_RECORD.md), [M12A](M12A_VALIDATION.md), [M12B](M12B_VALIDATION.md), [M12C](M12C_VALIDATION.md), [M12E](M12E_VALIDATION.md).
- Contratti M9/M10: [M9 instruments](M9_INSTRUMENTS.md), [M9 audit](M9J_AUDIT.md), [M10 research](M10_RESEARCH.md), [BitField](M10_BIT_FIELD.md), [StateTimeline](M10_STATE_TIMELINE.md), [PermissivePanel](M10_PERMISSIVE_PANEL.md), [CounterDisplay](M10_COUNTER_DISPLAY.md), [AnalysisChart](M10_ANALYSIS_CHART.md), [PidFaceplate](M10_PID_FACEPLATE.md).
- [Audit integrazione NuclearReactorSimulator](NUCLEAR_REACTOR_SIMULATOR_INTEGRATION_AUDIT.md): caso applicativo, non dipendenza della libreria. Le candidature non approvate restano tali.
- `docs/evidence/` contiene soltanto l'evidenza originale selezionata già disponibile. `screenshot/` contiene 47 catture per controllo e 8 immagini storiche di famiglia. Non sostituirle con illustrazioni o presunte catture nuove. Galleria corrente importata da catture M12F4G2A; procedura e provenienza in DEMO_CATALOG.md.

## Comandi operativi e politica degli script (15/12/2026)

Tre ingressi pubblici permanenti, da eseguire dalla radice di una nuova estrazione Windows. I moduli in `scripts/internal/` sono implementazioni condivise, non launcher da utilizzare direttamente. Non creare un nuovo wrapper cumulativo per ogni micro. Massimo dieci launcher brevi e temporanei per l'attività corrente; integrare controlli e soglie nel gate generale e rimuovere i launcher quando consolidati. Non ridurre le asserzioni, la copertura o i controlli di integrità per semplificare gli script.

| Comando | Perimetro |
|---|---|
| `scripts\clean.cmd` | Elimina bin/obj dei progetti, non evidenze; `-WhatIf` anteprima. |
| `scripts\run.cmd` | Demo Release centrata e massimizzata. F11 attiva o disattiva lo schermo intero, Esc ripristina lo stato precedente. |
| `scripts\run.cmd --render-controls artifacts/catalog` | Esportazione reale in staging, senza importare immagini. |
| `scripts\run.cmd refresh` / `refresh -CheckOnly` / `refresh -Apply "artifacts/readme-capture/<run>"` | Refresh README con preflight, cattura e import esplicito dopo revisione. |
| `scripts\run.cmd --render-m12f4c artifacts/m12f4c` (analogamente F4D/E/F1–F3, M13–M16 B1/C1, CRT04/06/09/11) | Diagnostica reale tramite flag già presenti in Program.cs, nessun wrapper per lotto. |
| `scripts\run.cmd --audit-catalog artifacts/g3b-1180-96 1180 760 96` | Una configurazione di cattura G3B; anche 1520 980 e DPI 144/192. Nessun import automatico. |
| `scripts\run.cmd --lab-crt09` / `--lab-m13b2` | Laboratori esistenti. |
| `scripts\run.cmd --lab-crt05 artifacts/crt05-live` / `--probe-crt05 artifacts/crt05-probe` | Diagnostica CRT storica opt-in. |
| `scripts\run.cmd benchmark` | Suite managed; `benchmark --analysis-chart OUTPUT SAMPLES CHANNELS` e `benchmark --crt06a OUTPUT` sono opt-in. |
| `scripts\run.cmd --benchmark-matrix artifacts/matrix-benchmark` | Solo benchmark comparativo matrix. Altri flag desktop `--benchmark-analysis-chart`, `--benchmark-state-timeline`, `--benchmark-strip-chart`, `--benchmark-oscilloscope` richiedono un output. |
| `scripts\run.cmd monitor` | Due run CRT Fast/Vignette e summary; non necessario per riprendere. |
| `scripts\validate.cmd` | Gate completo (Python 3 con comando `python`, .NET 10 e Windows PowerShell): controlli reference, restore/build/test, package e consumer, 89 classi/minimi dal gate unico, catture M13–M17, CRT managed, matrix, sei configurazioni G3B e registri `industrial90-audit/review.tsv` e `interaction-review/review.tsv` da compilare manualmente su copia (15 reference Python, 18 gruppi manuali G). Evidenze sotto `artifacts/crt11-consolidation/<run>/`. |
| `scripts\validate.cmd tests` | Restore/build/suite .NET completa senza pack, catture o benchmark. |
| `scripts\validate.cmd package` | Suite completa + package/consumer, senza acquisizione delle catture e misure. |
| `scripts\validate.cmd reference` | Dieci controlli Python indipendenti in `tests/reference/` (Python 3, stesso percorso del gate completo; non conteggiati nei casi .NET). |
| `scripts\validate.cmd matrix` | Build Release, almeno 6 casi matrix, benchmark con log e ZIP di evidenza. Modalità mirata integrata, nessun launcher temporaneo necessario. |

I nomi `validate-mXX*.cmd`, `capture-mXX*.cmd`, `validate-crt*.cmd`, `benchmark-*.cmd` e analoghi nei dossier antecedenti a C1 descrivono i comandi **storici, non più distribuiti**. I loro test .NET sono inclusi nella suite senza filtro; le esportazioni restano accessibili tramite i flag nativi della demo. I vecchi protocolli di packaging delle evidenze specifiche non sono dichiarati rieseguiti: per le evidenze attuali usare il gate completo, per le diagnostiche residue in H usare i flag indicati in [PERFORMANCE.md](PERFORMANCE.md) e [DEMO_CATALOG.md](DEMO_CATALOG.md). Non cambiare i conteggi storici. Per un singolo test in sviluppo: `dotnet test --project tests/IndustrialControls.Avalonia.Tests/IndustrialControls.Avalonia.Tests.csproj -c Release --filter-class IndustrialControls.Avalonia.Tests.NomeClasse`.

## Manutenzione documentale

README resta un abstract visuale, non un registro di avanzamento. Aggiornare in sede ROADMAP, VALIDATION_STATUS, API/architettura e i dossier interessati; una voce per incremento nel CHANGELOG. Non ricreare copie di riepiloghi in ogni file. Le versioni storiche delle istruzioni sono isolate nella cronologia e nei registri originari; eventuali contraddizioni di stato sono risolte dal registro corrente. Conservare font/asset necessari, test e strumenti riproducibili; i launcher duplicati storici non sono più distribuiti. Ogni ZIP integrale ha unica radice `IndustrialControls-main` e manifest SHA-256; escludere artifacts/bin/obj/.vs/TestResults e output rigenerabili.

Il pacchetto NuGet include la presentazione, la guida, tutti i PNG del catalogo, gli asset e i documenti pubblici già previsti. I dossier di sviluppo e le evidenze originali restano disponibili nello ZIP sorgente; i rimandi ai registri di progetto non implicano che siano tutti incorporati nel `.nupkg`. I dossier F4C, F4D e F4E sono inclusi per i rimandi della guida/API; i template Classic sono solo nella demo sorgente. La revisione finale del perimetro di pubblicazione è materia M12H/H4.
