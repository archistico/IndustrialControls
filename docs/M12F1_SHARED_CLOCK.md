# M12F1 — Clock condiviso (M4)

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


**Stato corrente 14/12/2026:** PASS riferito tramite il launcher M12F4B R2, che include questo lotto. Verifiche grafiche/prestazionali ancora aperte. Vedi [registro corrente](VALIDATION_STATUS.md). I conteggi e gli esiti di preparazione riportati sotto sono storici.

## Stato e baseline

Baseline utente `IndustrialControls-main(1).zip`, SHA-256 `bfa5d485a89cf7d8bf167ed003813d2410337f1a2c0a36bd8edef95b05ebd36c`, manifest 450/450, gate M12E5 1.670/1.670 dichiarato nel registro locale (log e CSV non inclusi). F1 è implementato; il collaudo mirato è stato successivamente confermato con R2. Nessuna promozione: 1.2.0-dev.1.

## Contratto

`SharedDispatcherClock` è interno, indicizzato sul dispatcher proprietario mediante `ConditionalWeakTable`. Un solo `DispatcherTimer` a priorità Background per dispatcher; fermo senza sottoscrizioni. `SharedControlTimer` è un handle logico, non un timer nativo. Iscrizione alla prima attivazione, rimozione a Stop e detach secondo le condizioni preesistenti. Il driver viene programmato sulla scadenza minima, arrotondata per eccesso al millisecondo (minimo 1 ms). Nessuna attività fissa a 60 FPS e nessun timer globale cross-thread. Verifica delle API sul sorgente Avalonia 12.0.5 (`AvaloniaObject.Dispatcher` e costruttore `DispatcherTimer(DispatcherPriority, Dispatcher)`).

Il tempo è monotono (`Stopwatch`), espresso in tick TimeSpan relativi a un’origine del dispatcher. I lampeggi condividono una fase per intervallo: `floor(t / interval) mod 2 == 0`. Per una durata di semiperiodo 450 ms, gli annunciatori con lo stesso intervallo alternano ON/OFF ogni 450 ms, anche se aggiunti in momenti diversi. Una nuova iscrizione adotta la fase corrente (può iniziare dim); un controllo staccato non è sottoscritto. Fault e Unavailable mantengono le indicazioni permanenti. Non si introduce un nuovo schema ISA o una frequenza diversa.

I timer periodici non allineati usano scadenze locali dal momento della sottoscrizione e del tick. Il clock campiona il tempo una volta per pulse; se la UI è in ritardo, ogni sottoscrizione due riceve al più una callback per pulse, senza riprodurre tutti i tick persi. Il lampeggio si riallinea alla fase reale. Marquee avanza un carattere per callback; LevelMeter e IndustrialDiagram conservano il calcolo elapsed originale. Il clock non è real-time. Callback reentranti possono fermare, riavviare o modificare le iscrizioni: snapshot riutilizzato, controllo di appartenenza e scadenza, blocco di pulse annidati; pulizia in finally. Eventuali eccezioni propagano secondo il comportamento del dispatcher, non vengono occultate. Complessità O(N) per scansione delle N iscrizioni attive; memoria O(N) per registro e snapshot. Stop rimuove il riferimento attivo; lo snapshot è svuotato al termine del pulse. I controlli devono rispettare il lifecycle visuale. Nessuna misura di CPU/leak reale ancora disponibile.

| Controllo | Cadenza nominale | Condizione già esistente |
|---|---|---|
| IndustrialLamp | 220 / 650 ms | Attached + BlinkingFast/Slow |
| StackLight (M15B2) | 220 / 650 ms | Attached + visible + face present + opt-in + Good flash; at most two handles per tower |
| AlarmAnnunciator | 450 ms | Attached + ShouldFlash |
| BacklitAlarmIndicator | 450 ms default, 100–5000 configurabile | Attached + ShouldFlash |
| LedMarqueeDisplay | 180 ms default, 40–5000 configurabile | Attached + IsRunning |
| LevelMeter | 50 ms | Attached + ShowPeak + peak superiore al valore |
| IndustrialDiagram | 40 ms | Visual root + visibilità/abilitazione effettive + animazione utile |
| PidFaceplate | clamp(timeout attivo, 1–1000 ms) | Attached + richiesta emessa + timeout attivo |

Il `TimeProvider` iniettato per il timeout PID rimane la sorgente della deadline di richiesta. Il clock UI serve soltanto a invocare `CheckPendingTimeout`; conserva verifica al riattacco e prima della risoluzione. Nessuna modifica a ACK, latch, comandi, GUID, feedback, dati raw, timebase Scope o hold Trend. I timer della demo e delle catture non fanno parte della libreria e rimangono invariati. Nessun nuovo controllo, dipendenza, API pubblica, template o palette.

## Verifiche predisposte

`M12F1SharedClockTests`: 19 casi, fra cui clock manuale per semiperiodi 100/220/450/650/5000, fase iniziale e variazione intervallo, ritardo senza catch-up, cinque cadenze periodiche, idempotenza, reentrancy, eccezione e cleanup, scheduler indipendenti e tre scenari Headless per iscrizione e distacco delle sette famiglie. Il clock manuale non usa un timer nativo; le integrazioni Headless verificano registrazione e stato del driver, non misurano il jitter dei tick OS.

Quattro classi storiche adattate per l'implementazione interna: `M12A1IndustrialLampTests`, `OperatorAndLifecycleTests` ora verificano il timer logico; `M12A3BacklitAlarmTests`, `M8ReactivePropertyContractTests` usano `ApplyBlinkPhase(bool)` per verificare esattamente le fasi. Le asserzioni di opacità, stato, leggibilità e lifecycle restano; l’attivazione può partire dim per la nuova sincronizzazione. Nessuna rimozione di test.

Comando mirato: `scripts\validate-m12f1.cmd` (19 nuovi casi, 156 regressioni, 175 esecuzioni).

| Classe | Casi |
|---|---:|
| M12F1SharedClockTests | 19 |
| M12A1IndustrialLampTests | 11 |
| M12A3BacklitAlarmTests | 5 |
| M8ReactivePropertyContractTests | 11 |
| OperatorAndLifecycleTests | 8 |
| M7AlarmAndStaticPanelContractTests | 26 |
| M8LampsAndLedVisualContractTests | 8 |
| M12B3AlarmOwnershipTests | 5 |
| M12B6PidPendingTests | 17 |
| M12C3MarqueeTests | 19 |
| M9LevelMeterTests | 30 |
| IndustrialDiagramTests | 16 |

Minimo cumulativo alla consegna F1: 1.689 = 1.670 baseline E5 + 19 nuovi. Il PASS mirato riferito tramite R2 non equivale al gate cumulativo successivo; F1–H vanno inclusi nel prossimo gate corrente.

## Accettazione visuale e prestazionale

1. Attaccare due IndustrialLamp della stessa cadenza in istanti diversi, e cambiare cadenza; verificare sincronizzazione e mantenimento di Fault/Unavailable.
2. In demo Lamps & LED / Alarms: più finestre 450 ms (anche dei due tipi) attivate in momenti diversi; riconoscibilità ON/OFF, legenda leggibile, ACK e reset invariati. Modificare intervallo di Backlit e tornare a 450 ms.
3. Verificare che marquee, decadimento picchi, flussi di IndustrialDiagram e timeout PID funzionino con contemporanea attività degli altri controlli; chiudere/rimuovere la pagina e controllare rimozione delle sottoscrizioni; ripetere attach/detach.
4. Ripetere stress con molti controlli e confrontare callback, consumo CPU, frequenza effettiva e memoria dopo distacco. Nessuna promessa di real-time; confronti e soglie in M12H sulla stessa macchina.

Sviluppo successivo (ora implementato) M12F2: macchina a stati allarmi condivisa senza fondere i tipi pubblici. Il piano Industrial90 F4 locale è preservato integralmente.
