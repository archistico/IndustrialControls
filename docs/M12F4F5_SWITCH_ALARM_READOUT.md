# M12F4F5 — Stati residui di interruttori e allarmi

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


15/12/2026. Baseline F4F4, derivata dalla revisione grafica R5 dell'utente. Solo due ControlTheme modificati; nessuna modifica a renderer, modelli C#, API, colori funzionali, demo o immagini.

| Controllo | Decisione |
|---|---|
| IndustrialSwitch | StateText e StatusText in un unico incasso, righe da 30 DIP minimi, distacco 1 DIP come ToggleSwitch R5; bianco e grigio, testo completo non pad-dimensionato, caratteri non rappresentabili o oltre 40 caratteri con fallback tipografico a capo. Mantenere leve, pulsanti di selezione e guardia, lampada e sua dicitura di feedback indipendente. |
| AlarmAnnunciator | StateText a matrice in una finestra sotto legenda e spia, estesa sulle due colonne esistenti, con righe naturali a capo. Conservare fascia priorità, dimensioni/brush delle ellissi, opacità e testo della legenda. |
| IndustrialToggleSwitch / IndustrialRockerSwitch / SpringReturnSwitch | Già convertiti nella R5 utente, byte-identici. |
| SelectorSwitch / InterlockIndicator / SignalQualityIndicator | Già convertiti, nessuna ulteriore modifica. |
| BacklitAlarmIndicator / AlarmIndicatorPanel | Conservare la legenda sulla lente, incluso StateText per leggibilità in tutte le fasi. Nessuna matrice nera sovrapposta alla superficie retroilluminata. |
| AlarmAnnunciatorPanel | Layout e proprietà invariati; ospita la nuova lettura dei singoli annunciatori. |
| IlluminatedPushButton / ThumbwheelSwitch | Fuori perimetro, invariati. |

La decisione di conservare LampText vicino alla spia e StateText sulla lente evita una nuova duplicazione o alterazione della grafica approvata. Il mantenimento delle dimensioni minime dichiarate (IndustrialSwitch 236 DIP di larghezza, AlarmAnnunciator 205 × 74 DIP) non garantisce la stessa altezza naturale: i messaggi a capo possono richiedere più spazio. Verificare anche la griglia legacy a tre colonne e gli host che impongono un'altezza esplicita. Passo 3,2 DIP, font 7×9, interlinea e comportamento di wrapping sono quelli della R5, non quelli delle revisioni R3/R4 respinte. Nessuna nuova conversione di testi meccanici o legende fisse.

## Collaudo

`M12F4F5SwitchAlarmReadoutTests`: 6 casi (2 larghezze per commutatore, fallback host, 2 larghezze per annunciatore, contratto switch R5 e lente). Verificano binding e geometria effettiva, altezza sufficiente al wrapping, assenza di sovrapposizioni, indipendenza feedback/posizione, blocco e nessun commit host, sei fasi allarme e reset negato se non acknowledged. Il launcher `scripts\validate-m12f4f5.cmd` conserva tutte le 41 classi F4F4 (834 minimi) e aggiunge 6 classi preesistenti (131 minimi) e 6 nuovi casi in una classe: 48 classi, minimo 971. Minimo cumulativo atteso 1.896 (=1.885 + 5 F4F4 + 6 F4F5). SDK non disponibile qui: nessuna nuova esecuzione .NET o cattura effettiva. Il 15/12 l’utente riferisce «test passati» sul pacchetto F4F5; log, comando e totale non comunicati. Nessuna nuova approvazione grafica.

Per il confronto locale, acquisire la R5/F4F4 e F4F5 in cartelle distinte (non sovrascrivere screenshot storici): `dotnet run --project src/IndustrialControls.Avalonia.Demo -c Release -- --render-controls artifacts/f4f5-catalog`. Confrontare IndustrialSwitch.png, AlarmAnnunciator.png, AlarmAnnunciatorPanel.png e BacklitAlarmIndicator.png; verificare live in Full HD e 4K anche interlock, caption lunghe, ACK/RESET e variazioni di stato. Il catalogo è a 96 DPI raster, non una verifica del scaling monitor.

Prossimo F4F6: inventario delle sole letture esterne degli schermi; nessuna modifica ai plot o ai renderer approvati. Conservare il gate grafico e il collaudo cumulativo prima del consolidamento.
