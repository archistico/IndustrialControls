# Industrial90 visual language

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
include explicit wording; color is not the only signal. Not a certified HMI.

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
