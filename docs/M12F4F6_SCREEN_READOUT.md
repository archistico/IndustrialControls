# M12F4F6 — Letture esterne degli schermi

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


15/12/2026. Baseline F4F5: l'utente riferisce «test passati»; nessun log, conteggio effettivo o nuova approvazione grafica comunicati. Il renderer R5 rimane protetto.

| Controllo | Inventario e decisione |
|---|---|
| IndustrialScreen | Unica lettura dinamica sulla cornice: DisplayStatusText. Matrice 7×9 per stato breve quando la larghezza dello schermo è almeno 360 DIP; altrimenti il testo originale. Titolo fisso tipografico, contenuto, padding del contenuto e scanlines invariati. |
| TrendChart | Titolo, assi, legenda, cursore e lettura nel plot sono parte del renderer. Il display separato del cursore nella demo esiste già. Nessuna modifica. |
| AnalysisChart | Titolo, assi, legenda, misure e cursori interni al grafico; nessuna finestra esterna da convertire. |
| OscilloscopeDisplay | Titolo, scala temporale, stato di acquisizione e qualità disegnati all'interno del frame; lasciare inalterati. |
| StripChartRecorder | Titolo, legenda, assi, stato del registratore sulla carta/frame; preservare la resa. |
| StateTimeline | Titolo, corsie, asse temporale, qualità e informazioni di ispezione interni al grafico; preservare. |

## Contratto circoscritto

Solo il ControlTheme IndustrialScreen e un convertitore interno in ThemeConverters cambiano. Il convertitore usa la larghezza effettiva del controllo e il testo di stato: finestra elettronica per stringhe non vuote, maiuscole, rappresentabili in massimo sette celle, con larghezza effettiva >=360 DIP. È una soglia di progetto, da verificare in host reali, non un nuovo minimo imposto al controllo. Righe da 30 DIP, passo 3,2 DIP, nessuna compressione; al massimo 156,8 DIP di griglia a spaziatura zero per sette caratteri. Colore StatusBrush originale. Titolo e fallback possono andare a capo, colonna dello stato limitata a 180 DIP. Il fallback conserva l'intera stringa (incluse maiuscole/minuscole, caratteri non rappresentabili, stati host lunghi e stringa vuota). Il testo host e metadata non cambiano; ONLINE/OFFLINE continua a essere calcolato dal modello esistente. Nessun nuovo minimo di altezza/larghezza dichiarato; la testata può occupare più spazio in presenza di una matrice o di testo a capo. Nessuna modifica al contenuto, ai renderer dei grafici, alle scanlines, agli input o ai modelli.

## Collaudo

`M12F4F6ScreenReadoutTests`: quattro casi (280, 360, 640 DIP e cambio testo/ridimensionamento). Verificano la scelta matrix/fallback, binding, dimensione e capacità della riga, separazione dal titolo e contenuto, colore funzionale, preservazione del testo host e scanlines. `validate-m12f4f6.cmd` conserva i 48 filtri F4F5 (971 minimi), aggiunge M12C8IndustrialScreenTests (15 regressioni esistenti) e 4 casi F4F6: 50 classi, minimo 990. Minimo cumulativo atteso 1.900 (=1.885 R5 +5 F4F4 +6 F4F5 +4 F4F6), non PASS. Nessuna esecuzione .NET locale: SDK assente. Test precedenti invariati.

Per la grafica eseguire il catalogo in una nuova directory: `dotnet run --project src/IndustrialControls.Avalonia.Demo -c Release -- --render-controls artifacts/f4f6-catalog`. Verificare IndustrialScreen.png, OscilloscopeDisplay.png, StripChartRecorder.png e pagina SCREEN STATUS / SCANLINES, compresi host stretti e resize. Il plot non cambia a parità di area disponibile, ma la testata può ridurre l'area interna in uno schermo ad altezza imposta; confronto live Full HD/4K necessario. Non sovrascrivere screenshot storici. Prossimo F4G: localizzazione e consolidamento, non una nuova revisione grafica generalizzata.
