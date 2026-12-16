# M13A1 — CommandConfirmButton: proposta di contratto e bozzetti

**15/12/2026 — Specifica proposta in A1; modello interno sviluppato in [A2](M13A2_COMMAND_CONFIRM_MODEL.md) su autorizzazione a proseguire. Accettazione grafica/API e gate ancora aperti.** Baseline produttiva M12F4G2A, galleria aggiornata. Manifest di ingresso 529/529, 530 file; SHA-256 dello ZIP `d2684f3252b92a4a94b009860c737f93371000ed2be6677757fab4229d117d1a`. Stato del gate nel [registro](VALIDATION_STATUS.md). Il gate F4G2A previsto all'ingresso di A2 è recuperato nel launcher A2; il «continua» consente il modello interno, non approva automaticamente grafica e API. La sola progettazione non richiede una nuova compilazione della libreria.

## Origine e perimetro

L'[audit originale](M12_AUDIT_CLAUDE_ORIGINAL.md), sezione Controlli mancanti, propone CommandConfirmButton con ARM → EXECUTE oppure pressione prolungata, richiamando IlluminatedPushButton e OperatorCommand. Le [decisioni](M12_AUDIT_DECISIONS.md) autorizzano il controllo, non un'API o una geometria specifica. La [roadmap](ROADMAP.md) lo anticipa a M13. Si propone inizialmente una sola modalità ARM → EXECUTE, con cancellazione distinta; hold-to-confirm non fa parte di M13. Lo scopo è ridurre attivazioni involontarie in una UI, non garantire la sicurezza di un processo. Non è un arresto di emergenza, un'autenticazione, un interlock hardware, un consenso PLC, una transazione con l'impianto o una conferma del risultato del comando.

## A. Esperienza operatore

1. A riposo il titolo identifica l'azione richiesta all'host, ARM è disponibile soltanto se tutti i prerequisiti sono soddisfatti, EXECUTE e CANCEL sono inibiti.
2. Una prima attivazione deliberata di ARM apre una finestra di conferma locale. Non invoca il comando e non modifica un feedback di processo. Lo stato ARMED è esplicito, non solo cromatico. EXECUTE e CANCEL diventano disponibili; ARM non può rinnovare la finestra mentre armato. Non spostare il focus automaticamente su EXECUTE.
3. Una seconda attivazione distinta di EXECUTE entro la finestra, se ancora autorizzata, consuma la conferma prima di invocare il comando host una sola volta. Pressione e rilascio, ripetizioni e gesti concorrenti non devono fondere le due attivazioni. L'invocazione non equivale ad accettazione o esecuzione fisica; dopo il ritorno si torna a READY o indisponibile secondo i dati correnti. Un nuovo invio richiede un nuovo ARM.
4. CANCEL, Escape, scadenza, perdita della disponibilità o uscita dal gruppo annullano l'armamento; non invocano mai il comando. Un ripristino delle condizioni non riarma automaticamente. I tasti di navigazione tra i tre pulsanti non annullano la conferma; la perdita di focus dell'intero gruppo sì.

## B. Macchina a stati proposta

| Stato | ARM | EXECUTE | CANCEL | Indicazione locale |
|---|---|---|---|---|
| Unavailable | No | No | No | BLOCKED se interlock, altrimenti UNAVAILABLE |
| Ready | Sì | No | No | READY |
| Armed | No | Sì, con nuova verifica | Sì | ARMED |
| Dispatching | No | No | No | DISPATCHING, se renderizzabile durante l'invocazione sincrona |

`Unavailable ↔ Ready` segue le condizioni dell'host e il lifecycle. `Ready → Armed` solo tramite ARM valido. `Armed → Dispatching` solo tramite EXECUTE distinto, non scaduto, autorizzato; `Dispatching → Ready/Unavailable` sempre in finally. `Armed → Ready/Unavailable` per annullamento/inibizione/scadenza. Nessun altro arco consente invio. Scadenza ritorna a READY se disponibile; niente stato ACK, RUNNING, SUCCESS o LATCHED simulato. CANCEL non può annullare una richiesta già consegnata. Un'eccezione di CanExecute/Execute viene propagata secondo il contratto dell'host, dopo annullamento/cleanup, senza retry implicito.

### Prerequisiti e invalidazione

Disponibilità = attaccato e visibile/abilitato effettivamente, `IsAuthorized`, non `IsInterlocked`, `Command != null` e `Command.CanExecute(CommandParameter)`. Il modello A2 riceve questi fatti come input tipizzati; il wrapper B2 gestisce il dispatcher e le sottoscrizioni. Default deny, anche senza binding. Una conferma è legata al comando e al parametro osservati all'ARM: ogni cambio di proprietà Command/CommandParameter, titolo (identità visibile dell'azione), timeout o perdita dei prerequisiti la invalida. Per oggetti parametro mutabili o modifiche semantiche non notificate l'host deve fornire un nuovo parametro immutabile oppure chiamare CancelConfirmation; il controllo non può rilevarle autonomamente. CanExecuteChanged invalida se la disponibilità viene meno; sottoscrizione soltanto al comando corrente, detach e sostituzione rimuovono l'handler. Cambi e invocazioni sul thread UI; nessuna garanzia cross-thread.

EXECUTE ricontrolla deadline, disponibilità e identità del tentativo anche se il timer o la notifica sono in ritardo. Proteggere da rientranza anche durante CanExecute e notifiche dello stato: nessun secondo invio, né riarmo durante dispatch; se il tentativo cambia/invalida durante i controlli si abortisce. Non riesumare una conferma annullata. Un comando già invocato non può essere ritirato. L'host verifica nuovamente autorizzazioni e contesto al confine applicativo e gestisce idempotenza, accettazione, esito e feedback reali; la UI non garantisce atomicità con dati remoti.

### Tempo (decisione da approvare)

Proposta `ConfirmationTimeout = TimeSpan.FromSeconds(10)`, configurabile da 1 a 60 s inclusi; valori fuori intervallo rifiutati, nessuna modalità infinita. Scadenza monotona dall'ARM, limite esclusivo (`elapsed >= timeout` annulla). A2 modello con tempo iniettato per test deterministici; B2 usa il clock condiviso già esistente solo mentre armato e attached, verifica della deadline indipendente dalla puntualità del tick. Nessuna animazione o countdown nella prima versione. L'interfaccia non è real-time. Disattivare la sottoscrizione al termine, al detach, alla perdita visibilità o autorizzazione. Nessun nuovo timer per controllo.

## C. API candidata (non ancora pubblicata)

`CommandConfirmButton : TemplatedControl` composito, non derivato da Button: un ICommand sul genitore non deve essere invocato da un click automatico del figlio ARM. Riutilizzare la resa ottica esistente dei pulsanti ove possibile senza cambiare temi/proprietà legacy; nessun riuso indiscriminato di `OperatorCommand.CanInvoke`, che consente anche Command null e ha un diverso contratto. Nessun evento duplicato di invio, nessuna proprietà Value/IsLatched o metodo pubblico per aggirare il secondo gesto.

| Membro | Tipo | Default / contratto |
|---|---|---|
| Title | string | vuoto; titolo dell'azione host, testo completo accessibile |
| Command | ICommand? | null; unico canale di richiesta MVVM |
| CommandParameter | object? | null; snapshot per identità/notifiche, non copia profonda |
| IsAuthorized | bool | false; host concede l'abilitazione |
| IsInterlocked | bool | false; ulteriore veto host |
| InterlockReason | string | vuoto; motivazione host tipografica integrale |
| ConfirmationTimeout | TimeSpan | 10 s; 1–60 s proposti |
| State | CommandConfirmState | direct/read-only; Unavailable, Ready, Armed, Dispatching |
| CanArm | bool | direct/read-only |
| CanExecuteConfirmation | bool | direct/read-only; indicazione non garanzia, ricontrollo al gesto |
| StatusText | string | direct/read-only; risorsa neutra dallo stato tipizzato |
| CancelConfirmation() | void | idempotente, annulla armamento locale; mai invia |

Candidato template: `PART_Arm`, `PART_Execute`, `PART_Cancel` (Button o IlluminatedPushButton momentaneo, senza Command impostato sui figli); `PART_Status` matrice, `PART_Reason` testo. Nessuna delega a un click sul genitore, niente submit di default o acceleratore che salti ARM. Focus e accessibilità sui figli, nomi disambiguati con Title; uso da tastiera e automazione deve attraversare gli stessi gate. Mantenere precedenza dei metadata host secondo M12F3. Nessun evento auto-ACK. Feedback reale fuori dal controllo, nel demo con spia/indicatore indipendente (host può aggiornare autorizzazione/feedback); nessuna deduzione automatica da dispatch.

## D. Bozzetti Industrial90 (proposta, non screenshot)

Riferimento ottico: [IlluminatedPushButton della galleria corrente](../screenshot/controls/IlluminatedPushButton.png) e [contratto R3](M12F4E_PUSHBUTTON_LENS.md). Pannello unico rettangolare, finitura Industrial90; due ghiere fisiche distinte con serigrafie fisse ARM ed EXECUTE, CANCEL a parte. Calotta ARM ambra quando armato (stato locale), EXECUTE neutra quando inibita e distinta meccanicamente quando attivata; niente luce verde che suggerisca successo di processo. Luce controllata, niente neon/ombra dedicata. Colore sempre ridondante al testo/abilitazione. ARM e EXECUTE in colonne separate, CANCEL piccolo sotto, non sovrapposto. Non usare il titolo START/RESET/TRIP come etichetta di stato del processo. Titolo host in alto, stato sotto i pulsanti e motivazione estesa in basso, nessun salto di posizione al cambio stato. Dimensione di riferimento da provare 360 × 240 DIP, ghiere 74 × 74 DIP; larghezza interna utile almeno 300 DIP per UNAVAILABLE/DISPATCHING (11 celle = 278,4 DIP senza padding). Non imporre dimensioni a controlli esistenti. A B1 validare 360, 480 DIP e host più stretto, senza compressione dei dot o perdita del testo. Righe integrate 7×9, passo 3,2 DIP, area LED 28,8 DIP, riga circa 30 DIP, padding R5; non ripetere 80 DIP per riga. Testi lunghi host a capo, fallback integro, risorse neutre distinte da enum. Cornice e geometria non variano con lo stato; testo host lungo può aumentare altezza naturale. 

```text
┌──────────────────────────────────────┐   ┌──────────────────────────────────────┐
│         PUMP START REQUEST           │   │         PUMP START REQUEST           │
│                                      │   │                                      │
│       ( ◯ )          ( ◯ )           │   │       ( ● )          ( ◯ )           │
│        ARM           EXECUTE         │   │        ARM           EXECUTE         │
│      enabled         disabled        │   │      disabled        enabled         │
│  ┌────────────────────────────────┐  │   │  ┌────────────────────────────────┐  │
│  │ READY                          │  │   │  │ ARMED                          │  │
│  └────────────────────────────────┘  │   │  └────────────────────────────────┘  │
│              [ CANCEL ]              │   │              [ CANCEL ]              │
│               disabled               │   │               enabled                │
└──────────────────────────────────────┘   └──────────────────────────────────────┘
```

Le parole enabled/disabled nei bozzetti sono annotazioni funzionali, non ulteriori serigrafie. Lo stato BLOCKED usa la stessa geometria, i tre comandi sono inibiti e la motivazione fornita dall'host è leggibile; per UNAVAILABLE idem senza simulare un interlock. Forme e API restano da approvare; A2 assume modalità e timeout candidati senza pubblicare l'API. I bozzetti non sono una cattura reale né un'approvazione estetica.

## E. Matrice di verifica da implementare nei lotti successivi

| ID | Scenario / aspettativa | Lotto |
|---|---|---|
| C01 | Default, comando null, autorizzazione falsa, disabilitato/interlock: zero invii | A2/B2 |
| C02 | ARM valido: zero invii; EXECUTE valido: uno; EXECUTE ripetuto e ARM ripetuto non estendono/inviano | A2/B2 |
| C03 | Prima della deadline, esattamente alla deadline, oltre; clock in ritardo, scadenza senza tick | A2 |
| C04 | Cancel, perdita autorizzazione, cambio comando/parametro/titolo/timeout; ripristino senza riarmo | A2/B2 |
| C05 | Rientranza e mutazioni durante CanExecute/Execute, eccezione e cleanup, nessun retry | A2/B2 |
| C06 | Stessa geometria, contenimento, contrasto, stati non solo colore, testo lungo, DPI | B1 |
| C07 | Pointer, doppio click, pressioni simultanee, key repeat/Space/Enter, default action, focus interno/esterno, Escape | B2 |
| C08 | Capture lost anomalo durante un gesto, detach, hide/disable effettivo, riattacco e cleanup sottoscrizioni | B2 |
| C09 | Automation: azioni distinte, genitore non invocabile, override host, metadata e tab order | B2/C1 |
| C10 | Demo host che accetta/rifiuta/ritarda la richiesta senza accendere automaticamente il feedback | C1 |
| C11 | Gate cumulativo, NuGet e consumer MVVM, catture reali, nessuna regressione nota bloccante | C2 |

Per B2 l'armamento deve essere annullato da perdita anomala di cattura durante un gesto ancora in corso; la normale liberazione della cattura dopo un click concluso non è un annullamento. I due gesti devono avere cicli indipendenti; l'automazione attiva le due azioni esplicitamente senza canale bypass. Test automatici non sostituiscono prove fisiche del focus, ridimensionamento e tastiera. Numeri effettivi dei casi saranno stabiliti nel lotto che li implementa. Non aggiungere test fittizi o launcher vuoti per A1.

## F. Gate e decisioni aperte

- M13A1: proposta pronta; accettazione utente di ARM/EXECUTE/CANCEL, timeout, API candidata e bozzetti ancora aperta. Gate F4G2A (52 classi, minimo 1.014) ancora da riferire; cumulativo atteso invariato 1.924.
- M13A2: modello interno e test di transizioni predisposti; niente template o API effettiva in A2. B1: solo presentazione e catture; B2: interazioni, disponibilità e lifecycle; C1: demo, docs e catture; C2: gate reale e accettazione. M14 segue C2. Hold-to-confirm, invio automatico, autenticazione, ACK di impianto e feedback integrato non inclusi.
- Nessuna modifica runtime, demo, test, script, immagini, README o csproj in A1. Nessuna esecuzione .NET/PowerShell nell'ambiente di preparazione. Versione 1.2.0-dev.1 invariata. Il nuovo controllo non è ancora nel catalogo compilabile o nel pacchetto NuGet; il dossier è nel solo ZIP di sviluppo fino a implementazione/packaging C1–C2.
