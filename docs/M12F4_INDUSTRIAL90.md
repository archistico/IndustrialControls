# M12F4 — Serigrafie, display e pulsanti illuminati

**Piano di lavoro · 14 dicembre 2026 · F4A–B implementati, PASS mirato riferito tramite R2; F4C–E R1 collaudo riferito OK salvo pulsante, F4E R3 grafica accettata per ora; F4F1–F6 implementati, R5 utente riferimento grafico; F4F6 test OK riferiti, grafica F5–F6 aperta; F4G1 e F4G2A–D implementati (collaudi residui aperti), [F4G2E inventario](M12F4G_TEXT_INVENTORY.md) completato staticamente, F4G3 consolidamento predisposto, B7 ancora aperto. Prossimo F5A.** La [roadmap](ROADMAP.md) mantiene M12F1–F3 prima di questo intervento. La selezione dei controlli è una proposta per la revisione visiva. Il solo componente per cui è previsto un ridisegno completo della superficie è `IlluminatedPushButton`.

Vedi [inventario e sequenza F4A–G](M12F4A_INVENTORY_PALETTE.md). Prima della conversione grafica, [F4B](M12F4B_SEVEN_SEGMENT.md) ha definito e implementato il contratto a segmenti e la migrazione.

I dossier [F4C](M12F4C_GAUGE_COMPARISON.md), [F4D](M12F4D_RADIAL_READOUT.md) e [F4E](M12F4E_PUSHBUTTON_LENS.md) definiscono confronti e launcher. Il 14/12 l’utente ha autorizzato la prosecuzione per lotti con validazioni differite; successivamente ha riferito test e manuale OK con riserva pulsante; R3 accettato per ora; avviati [F4F1](M12F4F1_VESSEL_READOUT.md) [F4F2](M12F4F2_OPERATOR_READOUT.md) e [F4F3](M12F4F3_STATUS_READOUT.md).

## Come scegliere la rappresentazione

Per ogni testo chiedersi se l'operatore lo vedrebbe ancora a strumento spento. Un titolo, una scala o una scritta incisa rimangono sulla maschera. Una misura o un messaggio generati dall'elettronica appartengono a un display. Una proprietà configurabile dall'host può rappresentare una scritta fissa.

| Contenuto | Resa prevista |
|---|---|
| Titolo, tacche, limiti di scala fissi, unità costante, posizioni ON/OFF | Serigrafia sulla maschera, leggibile anche a display spento |
| Valore numerico, segno, decimali, comando e ritorno | Sette segmenti in una finestra di dimensione stabile |
| Stato, modalità, messaggio, causa di blocco o unità che cambia in esercizio | Matrice di punti, con spazio riservato per i testi localizzati |
| Legenda fissa che si illumina | Scritta sulla lente o sulla maschera traslucida |
| Posizione indicata da una leva, una ruota o un tamburo | Conservare il meccanismo ed evitare letture duplicate |

Esempio per [DigitalGauge](../screenshot/controls/DigitalGauge.png) con frequenza di rete. Sulla maschera resta **GRID FREQUENCY**. La finestra a sette segmenti mostra **50.02** con **Hz** come legenda interna retroilluminata (correzione F4C richiesta dall’utente, resa da approvare). Lo stato **NORMAL** occupa una riga a matrice di punti. Con un campione assente il display deve distinguere l'assenza del dato da uno zero valido.

## Perimetro proposto

| Priorità | Controlli | Intervento circoscritto |
|---|---|---|
| Primo confronto | `DigitalGauge`, `LinearGauge`, `DeviationGauge` | Separare numero, unità e stato dove presenti. Conservare scale, barre, soglie e segno della deviazione. |
| Primo confronto | [RadialGauge](../screenshot/controls/RadialGauge.png) | Intervenire esclusivamente sulla lettura **esterna** e sul relativo stato, come in **HALF SCALE** e **FULL SCALE**. Decidere dalla posizione effettiva della lettura, senza dipendere dai titoli della demo. |
| Misure | `TankDisplay`, `ValveIndicator`, `RotaryKnob`, `IndustrialSlider` | Convertire solo i valori esistenti di livello, posizione, comando e feedback. Mantenere distinti comando e riscontro. |
| Stati | `SelectorSwitch`, `InterlockIndicator`, `SignalQualityIndicator`, `PermissivePanel` | Matrice per selezione, qualità, riepiloghi e motivi variabili. Conservare le legende delle posizioni. |
| Ritocchi | `IndustrialKnob`, `PidFaceplate`, `BitFieldIndicator`, `CounterDisplay`, `LevelMeter` | Conservare i display già dedicati, i 20 DIP di IndustrialKnob e i tamburi. Verificare solo i testi variabili residui. |
| Solo se presenti | `IndustrialSwitch`, `IndustrialToggleSwitch`, `IndustrialRockerSwitch`, `SpringReturnSwitch`, indicatori e pannelli di allarme | Convertire gli stati testuali che cambiano. Preservare spie, leve, scritte retroilluminate e indicazioni meccaniche. |
| Schermi | `IndustrialScreen`, `TrendChart`, `AnalysisChart`, `OscilloscopeDisplay`, `StripChartRecorder`, `StateTimeline` | Valutare solo le letture sulla cornice esterna. Lasciare assi, cursori, legende e testi disegnati sullo schermo o sulla carta nel loro stile attuale. |

**Esclusioni esplicite.** Preservare integralmente `IndustrialDiagram`, i quadranti con valore interno e `RadialGaugeDial`. Nessun intervento previsto su lampade autonome, targhe, cartelli, pannelli, cornici, `ThumbwheelSwitch`, `LedMatrixDisplay` e `LedMarqueeDisplay`.

## Sette segmenti e compatibilità

1. Rimuovere dalla demo **LEGACY TEXT FALLBACK**. Spostare l'esempio `STANDBY` su `LedMatrixDisplay`. Cercare gli altri usi testuali prima di modificare il renderer.
2. Eliminare il ripiego su caratteri tipografici per il valore. Conservare cifre, segno meno, decimali, zeri iniziali, trattini e codici già supportati come `Err` e `OF`. Verificare il segno positivo prima di usarlo per lo scostamento.
3. Definire e documentare il comportamento degli input non rappresentabili. Si propone `Err` sul display e testo originale disponibile alle tecnologie assistive. Conservare distinti dato assente, errore e fuori capacità. Aggiornare le aspettative `LegacyText` dei test M9 e M12C4 e le note di migrazione per gli host.

Per [B7](M12_AUDIT_DECISIONS.md) separare gli enum dalle stringhe visualizzate, con risorse sostituibili e inglese predefinito. Centralizzare la palette a parità di resa iniziale. Verificare il contrasto di `BacklitAlarmIndicator` sulla superficie effettiva e la copertura dei glifi per le traduzioni.

**Opzione successiva.** Valutare `SixteenSegmentDisplay` per sigle brevi come AUTO, REMOTE o P-101A solo se la matrice risulta poco leggibile. L'eventuale nuovo controllo pubblico resta da decidere dopo M12H. M12F4 può usare i due display esistenti.

## IlluminatedPushButton

Prototipo R3 realizzato in [F4E](M12F4E_PUSHBUTTON_LENS.md); le indicazioni sottostanti sono i criteri di progetto da verificare.

Nella [demo attuale](../screenshot/controls/IlluminatedPushButton.png) la piccola spia ovale è separata dalla scritta. L'obiettivo è rendere riconoscibile la parte che si preme.

- Prototipare una calotta circolare traslucida, leggermente convessa, con ghiera satinata e anello scuro incassato. Come punto di partenza, occupare il 70–80% del diametro della ghiera con la superficie colorata.
- Illuminare l'intera calotta. A lampada spenta mantenere visibile il colore del materiale. Tenere la legenda fissa su una targhetta e verificare anche le diciture lunghe della demo.
- R3 su richiesta utente: calotta centrata, senza ombra dedicata, scala simmetrica 0,656 alla pressione; ghiera, legenda e controlli vicini fissi.
- Conservare il contratto M12B4. Pressione momentanea, aggancio meccanico e `IsLampOn` sono indipendenti. Verificare sia agganciato con lampada spenta sia rilasciato con lampada accesa. Se il comando è inibito, evitare la corsa simulata. Preservare focus, tastiera, nome accessibile e comportamento dei comandi.

## Verifica prima di estendere il lavoro

Confrontare prima e dopo per DigitalGauge, letture radiali esterne e pulsanti START, STOP, ENABLE e REMOTE. Usare gli stessi valori, dimensioni e DPI. Affiancare un quadrante con lettura interna e Diagram come riferimenti invariati.

Verificare a 96, 144 e 192 DPI numeri negativi, variazioni di larghezza, stati lunghi, dati mancanti e overflow. Controllare che cifre e unità restino allineate, che i messaggi siano leggibili e che il valore accessibile includa l'unità. Conservare le catture di confronto in `artifacts` fino alla revisione visiva. Registrare separatamente esiti automatici e approvazione grafica.

L’audit [G3B](M12F4G_TEXT_INVENTORY.md#g3b--contrasto-layout-e-dpi) registra i rapporti teorici della palette e il protocollo di acquisizione del catalogo completo. Le verifiche visive restano aperte; nessuna modifica preventiva alla grafica.
