# M12B9 — Affidabilità dei comandi

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


> Registro storico della baseline indicata. Stato operativo corrente in [VALIDATION_STATUS.md](VALIDATION_STATUS.md); non ripetere un gate già confermato per il solo handoff.

Il 14/12/2026 gli otto lotti M12B hanno superato 166 prove su 166. Il gate automatico `20261214-113847-79885c3a` di `1.2.0-dev.1` ha superato 1.316 casi con zero falliti e zero ignorati. Il run cumulativo `20261214-113854-d60c1659` ha verificato pacchetto, simboli e consumer. Il [log iniziale B8](evidence/M12B8/tests.log) documenta i sei errori risolti caricando il tema nelle finestre Headless.

## Validazione automatica

Dalla radice del progetto su Windows con .NET 10 eseguire `scripts\validate-m12b9.cmd`. Il comando verifica gli hash, esporta i PNG della demo (45 in M12B9, 46 da M12C2) e importa nel catalogo solo IndustrialKnob. Poi verifica il manifest aggiornato, ricompila la soluzione in Release, esegue la suite completa, crea e ispeziona il pacchetto e i simboli e prova le API da un consumer isolato.

Il gate richiede almeno 1.316 test riusciti, zero falliti e zero ignorati. Conta nel log dettagliato i casi di ciascun lotto e verifica la cancellazione PID dal consumer. I minimi per B1–B8 sono rispettivamente 13, 27, 5, 10, 34, 17, 12 e 48.

Per ciascuna esecuzione consultare `artifacts/m12b9-consolidation/<run>/status.txt` e `tests-summary.txt`. Le righe `Evidence` in `capture.log` e `cumulative.log` indicano le cartelle con catture, esiti MTP, log del consumer e hash dei pacchetti.

## Collaudo M12B

Il 14/12/2026 l’utente ha confermato il controllo grafico complessivo. La matrice conserva le prove previste. Gli esiti delle singole interazioni e delle singole scale DPI non sono stati comunicati.

Avviare la demo isolata con `dotnet run --project src\IndustrialControls.Avalonia.Demo -c Release`. Per ogni riga annotare esito, scala DPI e anomalie. N/D indica che manca un esito individuale. Le catture a 96 DPI documentano gli stati statici.

| Lotto | Prova nella demo e risultato atteso | Esito |
|---|---|---|
| B1 | Su RotaryKnob usare la rotella prima e dopo il focus. Solo il controllo abilitato e focalizzato cambia di un passo per evento verticale. Senza focus la pagina può scorrere. | N/D |
| B2 | Portare RotaryKnob e SelectorSwitch ai due estremi. Valore, indice e dicitura devono concordare. Le prove automatiche verificano anche ordine di assegnazione e binding. | N/D |
| B3 | In Alarm sequence verificare le diciture. RAISE e CLEAR simulano il processo. ACK ALL e RESET agiscono sulla memoria degli allarmi. | N/D |
| B4 | Tenere premuto START e rilasciarlo. Azionare ENABLE due volte. Verificare rientro momentaneo, aggancio persistente, lampada indipendente e stabilità del layout. | N/D |
| B5 | Azionare toggle e rocker. In UNKNOWN SWITCH STATE verificare che entrambi gli esempi bloccati mostrino lo stato sconosciuto senza indicare una posizione certa. | N/D |
| B6 | Sul primo PID inviare una richiesta e usare HOST STOP WAITING. Ripetere con NEXT REQUEST TIMEOUT a 5 s e attendere. In entrambi i casi verificare NOT CONFIRMED e feedback invariato anche dopo HOST ACK ONLY. Il consumer prova la risposta tardiva con lo stesso GUID. | N/D |
| B7 | In STYLE-CONFIGURED FRACTIONAL RANGE trascinare i tre slider. Verificare passi di 0,125, regolazione continua nel secondo e conferma differita nel terzo. | N/D |
| B8 | Sul primo PID in AUTO provare SP 75,5 e 75.5. Usare HOST ACK ONLY tra le prove. Passare in MANUAL con SIMULATE HOST MODE e provare OUT 55,5 e 55.5. Verificare che 1.234,56 e 125,5 lascino la bozza con errore di sintassi e di limite rispettivamente. | N/D |

La conferma grafica comprende anche M12C1 e M12C2.
