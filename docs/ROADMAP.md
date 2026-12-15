# Roadmap

**Baseline M12F4G1 R2 (renderer R5 protetto; F4F6 test OK riferiti) · revisione utente 7×9 approvata graficamente; 1.885/1.885 test Release riportati nel pacchetto ricevuto.** F4E R3 accettazione grafica provvisoria. Prestazioni live e gate package ancora aperti. Minimo cumulativo atteso 1.911; esiti in [registro corrente](VALIDATION_STATUS.md). M0–M11 sono in [cronologia](DEVELOPMENT_HISTORY.md); non promuovere gli ZIP storici.

## M12 — Consolidamento approvato (13/12/2026)


Riferimenti canonici: [registro M12](M12_AUDIT_DECISIONS.md), [audit originale Claude](M12_AUDIT_CLAUDE_ORIGINAL.md), [registro di collaudo M12A7](M12A_VALIDATION.md).

| Fase | Obiettivo | Incrementi / perimetro |
|---|---|---|
| M12A | Correttezza rappresentazione | A0: prove mirate A9/M2; A1 lampada; A2 soglie radiali; A3 finestra allarme; A4 qualità/interlock; A5 deviazione; A6 disponibilità GaugeBase; A7 gate e controllo grafico |
| M12B | Affidabilità comandi | B1 rotella; B2 normalizzazione; B3 binding e panel allarmi; B4 latched/automazione pulsante; B5 toggle/rocker; B6 pending PID; B7 default/snap; B8 parsing; B9 gate |
| M12C | Contratti grafici | C1 proprietà senza effetto e layout; C2 dial radiale e formati; C3 marquee; C4 sette segmenti; C5 glifi tecnici; C6 placard; C7 soglie Tank; C8 screen; C9 sostituito dal gate M12E5 |
| M12D | TrendChart | D1 decimazione, gap e qualità; D2 autoscale; D3 legenda, clipping e cursore |
| M12E | OscilloscopeDisplay | E1 specifica campionamento e modalità legacy; E2 modello temporale e buffer; E3 trigger; E4 renderer; E5 demo e benchmark eseguiti, gate automatico superato |
| M12F | Infrastruttura comune | F1 clock; F2 macchina allarmi condivisa; F3 metadata (F1–F3 PASS riferito tramite R2); [F4 palette, localizzazione, display e pulsanti](M12F4_INDUSTRIAL90.md); F4A–B PASS riferito, F4C–E R1 collaudo riferito; R2 pulsante aperto; F5 pulizia mirata |
| M12G | Coerenza e accessibilità | G1 diagramma; G2 interazione e incrementi; G3 revisione mirata Industrial90, testi, focus, accessibilità e DPI |
| M12H | Prestazioni e consolidamento | H1 misure comparabili e ottimizzazioni dimostrate; H2 audit API/documentazione e gate cumulativo; H3 collaudo grafico e preparazione H4 storico (decisione release) |

I sottolotti oltre M12A7 sono una scomposizione operativa della roadmap approvata. M12A7 accettato. M12B9 automatico superato. Registrare esiti e PNG reali secondo M12A_VALIDATION.md. Controllo grafico M12B confermato globalmente.

### Dettaglio M12B — sequenza aggiornata dopo accettazione M12A7

| Lotto | Rilievo | Stato / perimetro |
|---|---|---|
| M12B1 | A4 | Implementato; 13 casi superati; grafica M12B approvata globalmente |
| M12B2 | M1 | Implementato; coercizione nativa, 27 casi superati |
| M12B3 | M2, M3 | Contratto host documentato; demo esplicita, 5 regressioni superate; nessuna correzione preventiva M2 |
| M12B4 | M5, B3 | Implementato; stato latched, pressione senza reflow, Title e metadata, 10 casi superati, grafica approvata |
| M12B5 | M6 | Implementato; TryToggle/Click/Command, null UNKNOWN, 34 casi superati, grafica approvata |
| M12B6 | M15 | Implementato; cancellazione GUID, timeout opt-in, 17 casi e smoke consumer superati; grafica M12B approvata globalmente |
| M12B7 | B1 | Implementato; default metadata e stili frazionari, 12 casi superati; grafica M12B approvata globalmente |
| M12B8 | B12 | 48/48 superati dopo R1; grafica M12B approvata globalmente |
| M12B9 | Gate | Gate automatico superato, controllo grafico approvato |

A9: non riprodotto in M12A0 (W01–W04 PASS); nessun lotto di correzione dedicato. Conservare regressioni; riaprire se emerge un difetto. La numerazione M12B è allineata alla sequenza presentata dopo il gate M12A7, senza cambiare il perimetro approvato.

### Regole di avanzamento

- Per ogni lotto: caratterizzare il contratto attuale, definire test di regressione, implementare solo il perimetro, eseguire verifiche disponibili e distinguere test preparati da test realmente passati; consegnare ZIP integrale con unica radice e manifest.
- Per modifiche visive, catture effettive prima/dopo e approvazione utente; non rigenerare evidenze fittizie. Preservare tutte le varianti Industrial90, i 20 DIP di IndustrialKnob e gli alfabeti approvati.
- Non eliminare API legacy o cambiare il default dello slider; eventuali incompatibilità motivate richiedono decisione esplicita. Non indebolire i test. Non aggiungere logica PLC/safety implicita.
- Conservare H1–H4 di consolidamento originario come attività di evidenza e release, non confonderle con i sottolotti M12H: H1 acquisizione originali quando disponibili (non blocca M12); H2 collaudi manuali M9–M11 e regressioni M12; H3 misure prima delle ottimizzazioni e confronto a fine lavori; H4 decisione stabile solo dopo M12, gate ed esplicita approvazione.
- Nessun nuovo controllo durante M12. Solo i cinque strumenti della tranche post-M12H sono approvati per sviluppo successivo; gli altri candidati e le estensioni opzionali rimangono non approvati. Nessuna pubblicazione NuGet o promozione di versione.



## M12F4 — Sequenza operativa Industrial90

| Lotto | Stato / obiettivo |
|---|---|
| F4A | Inventario e palette a parità RGB, implementato / PASS riferito |
| F4B R2 | SevenSegmentDisplay: segno +, Err/OF/blank, niente fallback tipografico, PASS riferito |
| F4C | [Primo confronto DigitalGauge, LinearGauge e DeviationGauge](M12F4C_GAUGE_COMPARISON.md), correzioni R3 e diagnostica R4; incluso nel PASS F4E R1 riferito |
| F4D | [RadialGauge solo lettura esterna](M12F4D_RADIAL_READOUT.md), incluso nel PASS F4E R1 riferito; quadranti interni e RadialGaugeDial protetti |
| F4E | [IlluminatedPushButton](M12F4E_PUSHBUTTON_LENS.md), R3 accettato graficamente per ora; test R3 da recuperare |
| F4F1 | [TankDisplay e ValveIndicator](M12F4F1_VESSEL_READOUT.md), implementati; collaudo aperto |
| F4F2 | [RotaryKnob e IndustrialSlider](M12F4F2_OPERATOR_READOUT.md), comando/feedback separati; collaudo aperto |
| **F4F3 R5** | [Revisione utente 7×9](M12F4F3_STATUS_READOUT.md): nuova baseline grafica; PASS Release riportato; misure live aperte |
| F4F4 | [Verifica conservativa dei cinque strumenti](M12F4F4_READOUT_REVIEW.md) completata staticamente; nessuna modifica produttiva; 5 regressioni incluse nel launcher F4F5 |
| F4F5 | [Stati residui di switch e allarmi](M12F4F5_SWITCH_ALARM_READOUT.md), due template aggiornati; PASS riferito, grafica aperta |
| F4F6 | [Cornice IndustrialScreen](M12F4F6_SCREEN_READOUT.md), soli stati brevi in matrice; renderer grafici protetti; test OK riferiti |
| F4G1 | [Risorse testuali elementari](M12F4G1_READOUT_RESOURCES.md), implementato; R2 corregge il test di visibilità F4F5, collaudo aperto |
| F4G2 | Testi composti e separazione dai parser inglesi |
| F4G3 | Contrasto, glifi, parità grafica e gate di consolidamento |

Prima di F4C leggere [piano Industrial90](M12F4_INDUSTRIAL90.md), [inventario](M12F4A_INVENTORY_PALETTE.md), [SevenSegmentDisplay](M12F4B_SEVEN_SEGMENT.md). Mantenere scala/barra/soglie, misura e unità; finestre numeriche stabili, stato a matrice dove previsto, segno dello scostamento. Confrontare stessi valori, dimensioni e DPI 96/144/192; Il 14/12 l’utente autorizza il rinvio delle validazioni e la prosecuzione per lotti circoscritti. Nessuna approvazione implicita; mantenere il gate grafico prima del consolidamento. Non trasformare il rinvio in redesign globale.

## Backlog dopo il consolidamento

### Tranche post-M12H — approvata il 13/12/2026, estesa il 14/12/2026

| Controllo | Perimetro preliminare (da specificare) | Stato |
|---|---|---|
| CommandConfirmButton | Richiesta operatore con conferma deliberata; autorizzazione e feedback dell'host | Approvato, differito |
| KeySwitch | Selettore a chiave con posizioni e autorizzazioni fornite dall'host | Approvato, differito |
| StackLight | Torretta luminosa modulare e stati forniti dall'host | Approvato, differito |
| EquipmentIndicator | Indicatore passivo per motori, pompe e ventilatori; stato/qualità host | Approvato, differito |
| CrtTerminal | Terminale testuale CRT 640×480, 4:3, effetti opzionali senza interferenze o persistenza; [piano CRT01–CRT11](CRT_TERMINAL_PLAN.md) | Approvato 14/12/2026, differito |

Prerequisito comune: completamento e accettazione del consolidamento finale M12H. Nessun avvio anticipato durante M12; la sequenza qui riportata segue la lista utente, non costituisce un ordine di implementazione vincolante. API definitive, bozzetti Industrial90 e test saranno definiti dopo M12H; il piano preliminare CRT è già registrato. H4 storico (decisione release) resta distinto: nessuna promozione automatica. CircularBargraph, CompassDisplay e tutti gli altri candidati in [M10_RESEARCH.md](M10_RESEARCH.md) o nel registro audit rimangono proposte non approvate.
