# M13B1 — CommandConfirmButton: faccia grafica Industrial90

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


**15/12/2026 — dossier storico R1/R2, con correzione R3 e integrazione B2.** Lo stato corrente è nel registro; il comportamento R2 descritto sotto è superato da R3. La prosecuzione richiesta non costituisce un PASS A2/F4G2A: entrambi sono recuperati nel launcher B1. Riferimenti: [A1](M13A1_COMMAND_CONFIRM_BUTTON.md), [A2](M13A2_COMMAND_CONFIRM_MODEL.md), [registro](VALIDATION_STATUS.md).

## Perimetro e contratto

`CommandConfirmFace` è una faccia di presentazione interna, non ancora il controllo pubblico. Il suo stato tipizzato di anteprima non invoca `CommandConfirmModel` o alcun `ICommand`. Nessun handler di click, nessuna sottoscrizione o timer di conferma; la faccia non riceve hit test e i tre pulsanti non sono focusable. L'abilitazione dei pulsanti è soltanto una rappresentazione statica delle possibilità operative. In B2 il wrapper pubblico dovrà produrre lo stato dal modello, non da un binding host a PreviewState, e collegare i gesti ai gate A2. B1 non certifica interazione, autorizzazione, pressione prolungata, esito di impianto o accessibilità operativa.

| Stato rappresentato | ARM | EXECUTE | CANCEL | Luce ARM | Display |
|---|---|---|---|---|---|
| Unavailable | No | No | No | Spenta | UNAVAILABLE, grigio |
| Ready | Sì | No | No | Spenta | READY, bianco |
| Armed | No | Sì | Sì | Ambra | ARMED, ambra |
| Dispatching | No | No | No | Spenta | DISPATCHING, bianco |
| Bloccato | No | No | No | Spenta | BLOCKED, ambra; motivo host |

Il veto prevale anche su una fixture incoerente. EXECUTE resta neutro e senza luce di successo; ARM illuminato indica soltanto conferma locale. Cinque chiavi neutre in ReadoutStrings, massimo 11 caratteri; nessuna traduzione nuova. ARM/EXECUTE/CANCEL sono serigrafie fisse. La motivazione host è tipografica integrale, a capo. Nessuna modifica al modello A2, al renderer R5, al template pubblico IlluminatedPushButton o agli altri controlli. Riutilizzata la calotta ottica approvata tramite un tema privato compatto, con ghiera 74 DIP; rimossi soltanto nel nuovo tema i dettagli ridondanti di ogni sottopulsante. L'accesso interno della demo serve solo per le catture dedicate.

## Geometria candidata

Pannello rettangolare minimo 280 × 240 DIP; riferimento 360 DIP di larghezza, confronto a 280, 360 e 480 DIP. Altezza naturale può crescere per titolo o motivo lunghi. Due colonne con distanza 12 DIP, pulsanti distinti, CANCEL centrato sotto un unico display. R5: 7×9, passo 3,2 DIP, riga integrata 30 DIP; finestra 36 DIP (padding 4,2 e bordo 1). R2 verifica la capienza del singolo stato: alla larghezza esterna sottrae 30 DIP di cornice/padding. 11 celle richiedono 278,4 DIP, quindi 308,4 DIP esterni; a 280 DIP READY, ARMED e BLOCKED entrano in matrice, UNAVAILABLE e DISPATCHING restano in testo completo. Da 360 DIP tutti gli stati entrano. La finestra mantiene altezza e posizione in entrambi i modi; nessuna compressione dei LED. Un motivo breve può occupare lo spazio riservato di almeno 14 DIP; un motivo lungo può aumentare solo l'altezza naturale a valle. Le quote sono proposte da verificare su render reale, non misure di screenshot.

## Verifiche

`scripts\\validate-m13b1.cmd`: 53 classi / minimo 1.052 A2 + 13 casi B1 R2 (10 stati/larghezze, resize/fallback, stabilità dei bounds, motivo lungo) + 6 regressioni preesistenti StableReleaseContractTests = 55 classi / minimo 1.071. Minimo cumulativo atteso 1.975 (1.962 + 13). Il contratto README storico viene adeguato alla scelta dell'utente di togliere Catalog.png dalla pagina principale: ora verifica unicità e appartenenza al catalogo delle immagini selezionate, e continua a richiedere tutti i 47 asset e riferimenti del catalogo completo. Nessun caso eliminato. Il README allegato è copiato byte per byte, 15 immagini; Catalog.png rimane nella guida e nel pacchetto. Il refresh R2 legge dinamicamente la selezione, nessun cambio script necessario.

`scripts\\capture-m13b1.cmd`: sei scenari (cinque stati + motivo lungo), tre larghezze e tre DPI raster (96/144/192), nove tavole PNG reali quando eseguito. Output separato `artifacts/m13b1-command-confirm-preview/<run>/`: 9 PNG, geometry.tsv (18 righe), captures.tsv, summary.txt con hash assembly, SHA256SUMS.txt. Il report verifica contenimento, ordine/non sovrapposizione e capienza del testo; non sostituisce la revisione ottica. Nessun PNG fittizio o aggiornamento del catalogo principale. Verificare luce ARM da disabilitato, distinguibilità EXECUTE, fallback stretto, margini, titolo e motivo lungo. La geometria potrà essere rifinita prima di B2.

## Correzione R2 e riscontro R1

L’utente ha inviato il log della classe B1: 8 esecuzioni, 3 riuscite, 5 fallite, 0 ignorate, tutte alla riga 36 (`Focusable`). Non si tratta di un errore di `IsVisible`: `IlluminatedPushButton` imposta un valore locale `Focusable = true` nel costruttore, che prevale sul valore di template. `CommandConfirmFace.OnApplyTemplate` imposta ora localmente `Focusable = false` e `IsHitTestVisible = false` sulle tre parti ogni volta che il template viene applicato. Nessun cambiamento del controllo pubblico originario o dei binding di abilitazione e delle lampade. Le regressioni mantengono le asserzioni di focus e aggiungono verifica `Focus()` negativa, hit test e capienza effettiva per ogni stato a 280 e 360 DIP; verificano anche la transizione matrice/testo a finestra invariata.

Evidenza originale ricevuta: [CommandConfirmButton-280dip-144dpi-R1.webp](evidence/M13B1/CommandConfirmButton-280dip-144dpi-R1.webp), 885 × 1176 pixel. Mostra le sei fixture R1 e il fallback tipografico generalizzato. Non è una cattura R2 né una nuova approvazione estetica. Il report era previsto per R2; il renderer successivo usa la revisione R3.

SDK .NET e PowerShell non disponibili qui. Il log riguarda la classe B1, non certifica da solo il gate cumulativo. Gate B1 R2, inclusi A2/F4G2A, e nuove catture/accettazione restano aperti. Prossimo B2: wrapper pubblico, modello, lifecycle, gesti, focus e scadenza, senza anticipare M13C1/C2.

## R3 e passaggio a B2

R2: test passati riferiti dall’utente, senza log/totale; [cattura originale 280 DIP / 144 DPI](evidence/M13B1/CommandConfirmButton-280dip-144dpi-R2.webp) mostra fallback UNAVAILABLE/DISPATCHING. R3 usa CharacterSpacing=0 solo nella faccia nuova, 246,4 DIP per 11 celle, 250 DIP disponibili. Tutti gli stati devono restare a matrice da 280 DIP in su. B2 corregge il test di fallback sotto il minimo normale (270 DIP, override MinWidth esplicito) e mantiene le fixture standalone inerti; la faccia è ora condivisa con il wrapper pubblico. Vedi [B2](M13B2_COMMAND_CONFIRM_BUTTON.md). Gate R3/B2 e nuove catture non ancora comunicati.
