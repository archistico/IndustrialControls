# Industrial90 visual language

> Baseline M12F4B R2. Lo stato dei test e le prossime attività sono in [VALIDATION_STATUS.md](VALIDATION_STATUS.md) e [ROADMAP.md](ROADMAP.md); i riferimenti di lotto qui conservano il contesto tecnico storico.

## Principi

- Aspetto industriale anni Novanta, non semplice tema scuro.
- Superfici robuste, bordi netti e profondità leggibile.
- Plastiche grigie, metallo freddo, vetro fumé.
- Raggi ridotti e cornici marcate.
- Illuminazione interna controllata, evitando effetti neon moderni.
- Testo tecnico ad alto contrasto.
- Stati mai comunicati soltanto dal colore.

## Vincoli di consolidamento M12

Industrial90 resta il riferimento approvato: nessun redesign globale. Centralizzare palette e testi a parità grafica iniziale, separando semantica, lente, testo e scala. Correzioni di leggibilità e stato distinguibile senza colore, geometrie proporzionali e accessibilità richiedono confronto visivo reale. Conservare AlarmAnnunciator e BacklitAlarmIndicator come identità separate, e la distanza 20 DIP fra scala e display IndustrialKnob; mantenere i glifi matriciali approvati e le forme vettoriali dei sette segmenti. Nuovi font, Density e temi alternativi richiedono approvazione separata. Inglese default. Vedi [registro M12](M12_AUDIT_DECISIONS.md).


## IndustrialLamp — M12A1 (approvazione visiva pendente)

Fault (X) e Unavailable (barra diagonale) sono marcatori vettoriali su fondo scuro al centro della lente attenuata, sempre leggibili indipendentemente da IsOn e ShowLabel. Nessuna cifra dinamica 0/1; nessuna sostituzione delle forme Round, Square, Rectangular, Capsule. Il glow nominale e i colori restano quelli approvati; sotto 0.85 aumenta la separazione fra luce ON e OFF. Le immagini del catalogo precedenti ad A1 non documentano la nuova resa.

## CrtTerminal — CRT01 (proposta)

Riferimento progettuale 4:3 con cornice esterna, fosfori verde/ambra/bianco e disturbi disattivati: [contratto e tavola](CRT_TERMINAL_PLAN.md). Nessuna modifica alla palette globale e nessuna cattura Avalonia o approvazione reale.

## Palette iniziale

| Risorsa | Impiego |
|---|---|
| `Industrial90.PanelBrush` | superficie principale |
| `Industrial90.PanelDarkBrush` | testate e zone profonde |
| `Industrial90.RecessBrush` | incassi e strumenti |
| `Industrial90.EdgeLightBrush` | bordo illuminato |
| `Industrial90.EdgeDarkBrush` | bordo in ombra |
| `Industrial90.TextBrush` | testo principale |
| `Industrial90.MutedTextBrush` | testo secondario |
| `Industrial90.GlassBrush` | vetro fumé |

## Targhette

Le targhette possono essere:

- nere;
- rosse;
- alluminio;
- con o senza fissaggi.

## Evoluzione

M2 introdurrà i colori funzionali delle lampade. M3 introdurrà la matrice LED rossa e gli stati allarme.


## Colori funzionali M2

- rosso: arresto, allarme o condizione critica;
- ambra: attenzione;
- giallo: cautela;
- verde: marcia, pronto o condizione normale;
- blu: comando, remoto o informazione;
- bianco: stato neutro o disponibilità.

L'applicazione ospitante mantiene la responsabilità semantica: la libreria non assegna automaticamente un significato operativo al colore.

## Interruttore a leva

Il toggle usa esclusivamente colori pieni della palette Industrial90. Le viti
sono dischi grigi da 9 px con bordo scuro da 1 px, come `BoltedDataPlate`.
La cornice usa un bordo da 4 px e un filetto interno da 1 px; la leva riprende
lo stelo da 8 px con contorno da 12 px del selettore. Non usa gradienti,
riflessi cromati o dentellature minute. La posizione alta/bassa distingue ON
e OFF; l'interlock attenua il grigio della leva. L'assieme vettoriale si
ridimensiona in modo proporzionale.

Per confrontare le quattro varianti grafiche:

```powershell
dotnet run --project src/IndustrialControls.Avalonia.Demo -- --render-toggle toggle-preview.png
```

M9B SevenSegmentDisplay: vettori e segmenti smussati accettati dall'utente,
riferimento per i nuovi strumenti M9. M9E mantiene cornici Industrial90,
fondo incassato, zone funzionali e stato testuale; collaudo visivo aperto.

## M9J4A — LED dot alphabet

Circular diodes with uniform pitch, dark unlit lenses, solid functional colors,
no glow or decorative gradients. Text is a physical raster of dots, never a
system font overlay. The original 5×7 alphabet is canonical in LedMatrixFont.cs;
see LED_MATRIX_FONT.md for specimen and contracts. Red and green status lines
include explicit wording; color is not the only signal. Not a certified HMI. M12C5 extends nine masks only; the original 89 and all uppercase captions remain unchanged. The five selected lowercase letters are visible wherever supplied; approve their comparative specimen and actual demo before closing M14.

## M12A2 — Bande radiali (verifica visiva pendente)

Restano verde #3AA655, giallo #E3C83B e rosso #D94A45, stessa geometria e stesso spessore. Una soglia opzionale assente non deve produrre una fascia del suo stato. Le fasce indicano intervalli, mentre ago/testo rappresentano lo stato puntuale. Verificare il pannello opzionale della demo e il pannello originale; PNG non aggiornati fino alla cattura effettiva.

## M12A3 — Finestre di allarme (verifica visiva pendente)

Lente colorata e legenda sono strati fratelli; la lente mantiene colori, opacità, cornici e cadenze esistenti. Titolo, sottotitolo e stato restano opachi in ogni fase; l’inchiostro può passare da chiaro a scuro in funzione del contrasto. Obiettivo 4,5:1 sulla composizione teorica Industrial90; raster e lettura reale da verificare. Font e dimensioni invariati; revisione tipografica generale rinviata a M12G.

## M12A4 — Indicatori senza dati

UNKNOWN usa testo grigio, conteggio — / — e la lampada Unavailable con barra diagonale M12A1. PERMITTED e INTERLOCKED mantengono le lenti verde/rossa e le proporzioni. SignalQualityIndicator senza dati mantiene il grigio Unavailable già previsto. Verifica visiva reale pendente; nessun PNG sintetico.

## M12A5 — DeviationGauge

Cornice e numerico Industrial90 conservati. Traccia da zero a deviazione effettiva, mai riempimento da sinistra per default; zero bianco nella posizione effettiva, deadband attenuata verde scuro, chevron bianco per overflow. Etichetta SETPOINT allineata al riferimento; 0 come fallback presso gli estremi; NEG/POS solo se non sovrapposti. Scale senza zero: ZERO OUTSIDE SCALE; scale invalide: INVALID SCALE; dato indisponibile: NO DATA nel dial. Nessuna nuova cattura reale inclusa.

## M12A6 — Dato indisponibile negli indicatori

- Una misura valida pari a zero mantiene ago/barra secondo geometria e numerico 0.0. Un dato indisponibile usa —, stato Unavailable o NO DATA, senza ago né barra di misura. Cornici, scala radiale, bande di soglia e altezza nominale preservate; nessuna modifica al colore dei dati validi. Il valore memorizzato non viene cancellato. PNG reali e verifica visuale pendenti.

### M12B5 — Toggle e Rocker

UNKNOWN (IsChecked=null): ToggleSwitchDial non disegna l'asta, mantiene il perno con slash chiaro e attenua entrambi i marcatori. RockerSwitchDial usa facce simmetriche senza evidenziare ON/OFF e uno slash centrale. La legenda UNKNOWN è esplicita, anche con interlock. Non rappresentare una terza posizione meccanica. ON/OFF, caption, cornici, dimensioni e interlock restano invariati. Demo Operator Controls → Switches & interlocks → UNKNOWN SWITCH STATE. Validare layout, leggibilità e ripristino ON/OFF; i PNG storici non sono prove M12B5.

### M12F4E — IlluminatedPushButton

Calotta circolare 56 DIP, ghiera 74 DIP, rilievo sfumato e targhetta fissa; solo la calotta si muove. Riutilizzare feedback e marcatori IndustrialLamp; non aggiungere bagliore esterno. R2: calotta spenta senza luce attiva, accesa a pieno colore; R3: rientro centrato con scala 0,656, nessuna ombra dedicata; stato comando separato. Grafica accettata per ora, vedi [F4E](M12F4E_PUSHBUTTON_LENS.md).

### M12B4 — IlluminatedPushButton (contratto storico)

La faccia meccanica interna usa bordo e fondo scuri e traslazione 1 DIP a destra, 2 DIP in basso per pressione o latch; stesso offset, non cumulativo. Il telaio esterno e il Padding restano stabili. La lampada è feedback indipendente; latch e luce non si sostituiscono. La pressione transitoria non viene rappresentata se il comando è indisponibile; il latch esistente resta visibile. Verifica visiva pendente; opacità interlock/disabled non rivista in questo lotto.

### M12C6 — SafetyPlacard

NOTICE: #1D5A8A, light italic heading. Information retains #2878A8; caution, warning and danger are unchanged. Yellow triangular warning pictograms and blue circular information/mandatory pictograms are vector HMI illustrations, not official ISO artwork. Compare the [schematic](SAFETY_PLACARD_M12C6.svg) with the actual demo after compilation; historic PNGs are not M12C6 evidence. ANSI Z535.4-2023 color/meaning reference: https://blog.ansi.org/ansi/ansi-z535-4-2023-product-safety-sign-or-label/ ; ISO 7010 W012/W017 referents (electricity/hot surface) cross-check: https://products.lappgroup.com/online-catalogue/marking-systems/fleximark-safety-signs/safety-signs/fleximark-warning-signs.html . Neither source establishes conformity of the custom geometry, palette, message or application; use separately verified official signage where required.

### M12C7 — Tank markers

Draw only configured LL/L/H/HH markers; preserve amber L/H, red LL/HH, label spacing and geometry. No automatic recoloring of the material fill; the status text and its brush communicate the threshold state.

### M12C8 — Screen scanlines

Black alpha 26/255, one DIP thick every four DIP; no uniform white veil. For extreme heights cap draw operations at 4096 and increase pitch. Content and chrome stay unchanged; verify legibility and DPI at manual acceptance. Status ONLINE/OFFLINE uses existing green/red; other host captions preserved.

### M12F4C — Gauge electronic readouts

Numeric windows with fixed scale at fixed configuration, internally backlit Unit inside the electronic window, DigitalGauge status uses the current 7×9 standard; half/full scale radial show only the dial; internal radial readout preserved. Existing bars, scales, palette and internal diagnostic legends remain unchanged. Proposed sizes/capacity and real comparison procedure: [F4C](M12F4C_GAUGE_COMPARISON.md) and [F4D](M12F4D_RADIAL_READOUT.md); visual approval pending.

### M12F4F1 — Tank e Valve

Numeri neutri a segmenti con unità interna, stato a matrice su due righe riservate. Qualità e feedback indipendenti; simboli e palette invariati. Vedi [F4F1](M12F4F1_VESSEL_READOUT.md).

### M12F4F2 — Rotary e slider

Finestre a segmenti separate (SP verde, PV azzurro), unità interna. Titolo e legende fisse; messaggi compositi estesi non troncati, meccanica intatta. Vedi [F4F2](M12F4F2_OPERATOR_READOUT.md).

### M12F4F3 — Indicatori di stato

Finestre a matrice 7×9 per selezione, interlock e qualità con cornice compatta condivisa. I testi host non rappresentabili sono conservati integralmente. PermissivePanel mantiene spie e riepilogo, dettaglio affiancato o su tre righe bianche nel PID. Vedere [F4F3](M12F4F3_STATUS_READOUT.md). La revisione utente R5 approvata prevale: passo 3,2 DIP, slot integrato circa 30 DIP, cornice condivisa, margini/interlinea effettivi fino a 4 DIP secondo il [contratto font](LED_MATRIX_FONT.md). Non modificare la resa approvata senza richiesta esplicita.

### M12F4F6 — Cornice schermi

La sola lettura esterna IndustrialScreen usa una riga 7×9 da 30 DIP per stati brevi rappresentabili in massimo sette celle, quando lo schermo è largo almeno 360 DIP. In caso contrario conserva il testo tipografico completo. Titolo, contenuto, grafici e scanlines restano distinti; nessuna alterazione ai renderer interni. Vedi [F4F6](M12F4F6_SCREEN_READOUT.md).


### M15B1 — StackLight

Il bozzetto [Industrial90 approvato](STACK_LIGHT_A1_REFERENCE.svg) e il renderer statico sono validati dall’utente. Proteggere corpo 64 DIP, lenti 48 DIP con 14 rigature, separatori 4 DIP, calotta 8 DIP, base 80 × 16 DIP, palette IndustrialLamp, legende e marcatori. B2 implementa soltanto la fase ottica in funzione di snapshot e clock condiviso; a animazione disattivata resa statica B1 invariata. Nessun glow esterno. [Contratto](M15A1_STACK_LIGHT.md).
