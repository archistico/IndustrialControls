# M13A2 — Modello di conferma locale

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


**15/12/2026 — Implementato, collaudo aperto.** Il «continua» autorizza la prosecuzione sul modello interno della [proposta A1](M13A1_COMMAND_CONFIRM_BUTTON.md); non costituisce un PASS F4G2A né un'accettazione grafica esplicita. Il timeout candidato 10 s (1–60 s) e ARM → EXECUTE/CANCEL sono assunti per il modello, modificabili prima dell'API pubblica. Nessun controllo pubblico, template, risorsa visiva o timer nuovo.

## Contratto interno

`CommandConfirmContext` rappresenta i fatti host/lifecycle (attached, visible, enabled, authorized, interlocked, ICommand, parametro, titolo, timeout). Il wrapper B2 dovrà fornire visibilità/abilitazione effettive e chiamare `UpdateContext` quando cambiano, con `identityChanged` per notifiche significative anche a identità invariata. Il modello non usa Equals del parametro o comando; non rileva mutazioni in-place non notificate. Default deny. `RefreshAvailability` richiama CanExecute, preserva l'armamento solo se ancora valido; il wrapper dovrà sottoscrivere CanExecuteChanged e rimuovere le sottoscrizioni a cambio comando/detach.

| Operazione | Esito |
|---|---|
| UpdateContext | Valida timeout inclusivo 1–60 s; mutazione significativa invalida; nuova verifica disponibilità salvo rientranza |
| TryArm | Solo Ready, nuova verifica host; timestamp monotono dopo CanExecute; zero invii |
| TryExecute | Solo Armed e non scaduto; nuova verifica, nuova deadline, consumo prima di Execute; una sola invocazione |
| Cancel | Invalida tentativo anche durante CanExecute, nessun invio |
| Tick | elapsed >= timeout annulla, anche senza notifica host; TryExecute controlla indipendentemente dal tick |
| RefreshAvailability | Ricontrollo esplicito, non riarma automaticamente |

Il guard `_busy` copre le chiamate host e impedisce ARM/EXECUTE rientranti. `_revision` rileva cambi e cancellazioni anche se il contesto viene ripristinato durante CanExecute. In caso di invalidazione rientrante si torna indisponibili fino alla prossima verifica valida, senza recuperare l'armamento. Dispatching precede Execute; dopo un ritorno normale si rivaluta il contesto corrente (non quello originario). Un'eccezione di CanExecute/Execute, anche nella verifica successiva all'invio, viene propagata con cleanup e stato indisponibile; nessun retry e nessuna seconda invocazione. Un'eccezione post-invio non implica che l'host non abbia ricevuto la richiesta. B2 dovrà evitare riarmo durante notifiche e gesti concorrenti: il modello non implementa eventi di stato o input, non è thread-safe, non schedula clock e non è una barriera safety o autenticazione. Il modello non certifica esito fisico, ACK o accettazione remota.

## Verifiche e gate

38 casi (8 Fact, 30 InlineData) in `M13A2CommandConfirmModelTests`: default deny, sette prerequisiti, consumo una volta, deadline inclusiva di scadenza, ARM ripetuto, limiti timeout, cinque cambi identità, cancellazione e contesto invariato, perdita CanExecute senza notifica, scadenza durante query, sei invalidazioni rientranti, dispatch, disponibilità dopo invio, quattro eccezioni host. Clock TimeProvider deterministico, niente sleep o UI. C01–C05 A1 coperti a livello modello; C06–C11 e integrazione reale C01–C05 ancora aperti.

`validate-m13a2.cmd`: tutte le 52 classi F4G2A / minimo 1.014 + 38 = 53 classi / minimo 1.052. Il primo gate recupera il collaudo F4G2A ancora non comunicato; il gate non è stato comunicato ed è recuperato integralmente nel launcher B1 dopo la prosecuzione richiesta; prima di B2 occorrono gate e accettazione grafica B1. Minimo cumulativo atteso 1.962 (1.924 + 38), non un PASS. Nessun SDK .NET/PowerShell nell'ambiente di preparazione. Nessuna modifica ai controlli già pubblici o alle catture reali. Versione 1.2.0-dev.1 invariata. Dossier di sviluppo, packaging del nuovo controllo a C1/C2.
