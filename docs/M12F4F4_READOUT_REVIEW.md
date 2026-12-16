# M12F4F4 — Verifica conservativa degli strumenti residui

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


15/12/2026. Baseline R5 (revisione utente approvata graficamente); nessun cambiamento ai sorgenti produttivi, template, demo, renderer, palette, font, API o screenshot. Il presente dossier registra le decisioni di inventario, non una nuova approvazione visiva.

| Strumento | Resa effettiva nella R5 | Residuo e decisione |
|---|---|---|
| IndustrialKnob | Due coppie SevenSegmentDial / LedMatrixDial diagnostico, SP e PV indipendenti; 20 DIP fra dial e finestra | Unità e descrizioni di stato/limiti/anteprima restano tipografiche. Non aumentare gli ingombri o duplicare valori; revisione lessicale F4G. |
| PidFaceplate | Tre coppie PV/SP/OUT numerico/diagnostico; riepilogo e richiesta a matrice; PermissivePanel embedded | Conservare descrizioni qualità, location, dettagli richieste e tentativi leggibili e a capo. Non aggiungere altre finestre. Nessuna modifica a input, modalità, richieste, ack o storico. |
| BitFieldIndicator | Spie con indice/legenda, matrice HexText e BinaryText tipografico facoltativo | Conservare la stringa binaria (fino a 64 bit, inclusi ? di qualità ignota) come diagnostica compatta, senza duplicare le spie o aumentare la larghezza. |
| CounterDisplay | Tamburi oppure sette segmenti; matrice diagnostica in alternativa ai valori | Conservare StatusText di canale/validità, unità e comando reset. Non convertire il tamburo né aggiungere una matrice che duplichi NO DATA o altro diagnostico. |
| LevelMeter | LevelMeterPanel dispone LevelMeterReadouts secondo orientamento e larghezza; ogni canale ha SevenSegmentDial e LedMatrixDial | Nessun residuo numerico da convertire. Conservare etichette delle barre, soglie, peak e associazione canale. |

Le decisioni di mantenere i dettagli descrittivi tipografici sono conservative, non un nuovo standard generale né un’esplicita approvazione utente di ciascun testo residuo. Se emergerà una richiesta di conversione specifica, verificare spazio e leggibilità prima di cambiare il template. Non riaprire la revisione delle matrici.

## Regressioni

`M12F4F4ReadoutProtectionTests`: cinque casi nuovi. Tre controlli strutturali del template effettivo (Knob: coppie e distacco 5+15 DIP; PID: tre coppie, visibilità complementare e condizioni embedded; LevelMeter: composizione e sorgente Readings comune). Due controlli headless (Counter: alternanza tamburi/segmenti/diagnostica, nessuna modifica a Data; BitField: indipendenza visibilità Hex/Binary e qualità dei bit). La precedente suite R5 già verifica geometria live, riuso readout, orientamento, layout dei permissivi e passo della matrice. Nessun caso precedente modificato.

`validate-m12f4f4.cmd` conserva integralmente i filtri F4F3 R5 e aggiunge una classe / cinque casi: 41 classi, minimo 834. Minimo cumulativo atteso 1.890 (=1.885 R5 + 5). Non eseguito qui, SDK .NET assente. Le verifiche XML e dei manifest non sostituiscono la build, i test headless o il confronto visivo. Nessuna nuova cattura necessaria per dichiarare parità dei file; il refresh grafico di tutto il catalogo resta nel consolidamento.

## Prossimo lotto

F4F5: inventariare gli stati dinamici residui di switch e allarmi, evitando ridisegno meccanico, alterazioni di latch/ACK/RESET, duplicazioni o ingombri imposti. Conservare i contratti R5 del renderer e i pulsanti accettati. F4F6 e F4G successivi.
