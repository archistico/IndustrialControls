# M12F4F2 — Letture RotaryKnob e IndustrialSlider

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


**14/12/2026 — implementazione proposta, collaudo aperto.** Baseline F4F1 verificata; F4E R3 accettato graficamente per ora. Non si presume PASS per F4F1 o F4F2. Stato corrente nel [registro](VALIDATION_STATUS.md).

## Contratto

| Controllo | Modifica | Protezioni |
|---|---|---|
| RotaryKnob | Finestra incassata a sette segmenti, alta 30 DIP internamente, unità retroilluminata | Quadrante, angolo, tacche, scatti, mouse/tastiera, coercizione, metadata e interlock |
| IndustrialSlider | Due finestre distinte: setpoint verde e feedback azzurro (24 DIP interni), unità interna; SP/PV come legende fisse | Track, thumb, scala, direzione, valori raw, limiti operatore, preview, commit, feedback opt-in |

Il setpoint visualizzato resta `FormattedValue` (valore confermato, non preview); durante un gesto gestito il track continua a mostrare `PreviewValue` e il messaggio `OperatorStatusText` continua a indicare la richiesta pendente. Il feedback si ricava da `FeedbackText`: rimuovere soltanto il prefisso fisso `PV `, mantenere il numero formattato e l'unità. `PV —` diventa `----`; la causa esatta (bad, missing, unavailable, invalid) resta in `FeedbackStatusText`. Il valore raw fuori scala resta visibile, non saturato. RotaryKnob con scala/valore invalido: `Err` quando il modello restituisce `—`. Zero valido resta numerico; overflow della capacità è `OF`. La capacità numerica usa la stessa regola F4C `clamp(DecimalPlaces+5,7,13)`; non si cambia la precisione del modello. `SevenSegmentDial` abilita la finestra stabile soltanto con classe interna `gauge-readout` e templated parent ammesso. Le istanze autonome e gli altri template rimangono invariati.

Titolo e finestre dello slider sono su righe distinte, evitando conflitti alle larghezze verticali. MinWidth 300 orizzontale / 160 verticale invariato; MinHeight passa da 116 a 145 DIP, con altezza naturale superiore quando feedback, scala o messaggi sono visibili. RotaryKnob conserva 230 × 315 DIP minimi e quadrante 190 DIP. L'host deve lasciare spazio per il contenuto naturale, in particolare motivi interlock lunghi; verificare i contenitori con altezza imposta. I messaggi estesi e compositi (interlock arbitrario, delta, anteprima e limiti) restano testuali e leggibili, non vengono troncati in una matrice a capacità fissa. Decisione di perimetro F4F2: eventuale separazione dei messaggi in finestre elettroniche è da valutare in F4G insieme a localizzazione e leggibilità; non duplicare valori né cambiare i testi pubblici. I colori e gli stati di attenuazione interlock/disabled sono quelli esistenti.

## Collaudo

`validate-m12f4f2.cmd`: 30 classi / 599 minimi F4F1 + M9IndustrialSlider (37), M9IndustrialSliderCommand (47), M12B2OperatorCoercion (27), M5OperatorControlContract (14) + 16 nuovi casi F4F2. Totale 35 classi / 740 minimi; minimo cumulativo atteso 1.851 (1.835 + 16), non un PASS. Le nuove regressioni coprono adattatore PV, manopola negativa/zero/alta precisione/invalidità, dimensioni, direzione e feedback indipendente, feedback nascosto, commit gestito e interlock. Nessun caso precedente modificato.

`capture-m12f4f2.cmd`: 12 scenari, 3 famiglie, 2 tavole ciascuna a 96/144/192 DPI = 18 PNG. Classic pre-F4F2 conservato nella sola demo, compreso il tema privato dei repeat button del track (chiave dedicata). Dimensioni a parità di dati: RotaryKnob 260 × 330 DIP, slider orizzontale 340 × 260, verticale 200 × 460. In `artifacts/m12f4f2-operator-comparison/<run>/`: captures.csv, geometry.csv (12 righe), summary.txt, README.txt, manifest (22 hash, 23 file complessivi). Il report verifica ordine e contenimento delle finestre rispetto alla meccanica, non certifica pixel o contrasto. Nella demo live verificare anche mouse, rotella, tasti, preview, rilascio, ESC, focus, interlock e DPI monitor 100/150/200%. Non sostituire le catture storiche fino al consolidamento.

SDK .NET non disponibile nell'ambiente di preparazione: verifiche statiche e di integrità soltanto; nessuna cattura nuova o esecuzione .NET attribuita. Prossimo F4F3: SelectorSwitch, InterlockIndicator, SignalQualityIndicator, PermissivePanel.

## F4G2D — Risorse e dati strutturati (15/12/2026)

IndustrialSlider: `FeedbackReading` alimenta direttamente `FeedbackReadout` (numero raw formattato e unità host, o `----`), mentre `FeedbackText` conserva la dicitura pubblica neutra `PV ...`. Un solo binding del tema cambia; il convertitore storico resta disponibile, ma non alimenta il template produttivo. Stato di feedback da `SliderFeedbackState`, senza inferenze da testo. SP confermato, preview, limiti, delta e qualità restano distinti; nessun cambiamento del track.

IndustrialKnob: `Format` compone il risultato da qualità, scala, capacità e contesto (sola lettura, comando, feedback PV); non confronta o rimuove più `READ ONLY` dal testo composto. Diagnostiche matrix con capacità logica di 11 celle, fallback neutro; distacco 20 DIP, palette, display e quadrante invariati. Switch mantenuti, bistabili, selector, spring return, RotaryKnob e Thumbwheel: centralizzate le didascalie di stato/guardia/comando derivate; le caption e i motivi host restano integri. Le etichette statiche, le serigrafie, le frasi assistive residue, i default host-configurabili e i formati composti con separatori fissi sono da inventariare in G2E, non tradotti ora. Le risorse inglesi mantengono le spaziature originali. Nessun satellite o cambio cultura live.

24 regressioni complessive del lotto G2D nel gate unificato, non ancora eseguite su .NET. Stato in [VALIDATION_STATUS.md](VALIDATION_STATUS.md).
