# M12F4G1 — Risorse testuali e stati elementari

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


15/12/2026. Baseline F4F6, test OK riferiti dall’utente senza log o totale. Primo sottolotto della localizzazione B7: nessuna modifica a template AXAML, demo, font, palette, renderer, enum, logica di comando, soglie, campioni o API pubbliche. Il layout R5 dell’utente resta il riferimento.

## Contratto

`Controls/ReadoutStrings.cs` usa `Resources/ReadoutStrings.resx`, risorsa neutra inglese incorporata dall'SDK .NET con nome `IndustrialControls.Avalonia.Resources.ReadoutStrings.resources`. Le chiavi sono distinte per famiglia e stato, non ricavate dal testo visualizzato.

| Famiglia | Stati | Capacità massima del testo localizzato |
|---|---:|---:|
| GaugeStatus | 5 | 12 celle |
| SignalQuality | 4 | 11 celle |
| AlarmIndicatorVisualState | 6 | 14 celle |
| LevelMeterStatus | 7 | 13 celle |

Le 22 diciture neutre sono identiche alle precedenti, incluse spaziatura/padding del gauge, i suffissi di qualità del LevelMeter e la semantica dei fallback per valori enum non definiti. Sono collegate rispettivamente a GaugeReadoutPresentation, SignalQualityIndicator, AlarmStateMachine (entrambi gli adattatori) e LevelMeter.StatusLabel. Le 22 diciture non sono un dizionario generale per tutto il progetto. La descrizione accessibile aggiuntiva `Alarm.ReturnedDescription` chiarisce RETURNED / ACK: condizione rientrata, ACK ancora richiesto. Non significa già riconosciuto né autorizza RESET. Le automazioni con metadata espliciti dell'host mantengono le precedenze esistenti.

## Estensione culturale

L'inglese neutro è l'unico catalogo consegnato. `ResourceManager` risolve `CurrentUICulture` a ogni aggiornamento delle letture. Per una traduzione futura, aggiungere al sorgente `Resources/ReadoutStrings.<cultura>.resx` (es. `it.resx`), con le medesime chiavi, compilare la libreria e distribuire la relativa assembly satellite. Non cambiare le chiavi o gli enum. Una risorsa mancante ricade sul catalogo neutro; una didascalia vuota, troppo lunga o non rappresentabile dal font ricade sul testo inglese neutro. I limiti sono quelli di capacità logica, non una garanzia che qualsiasi host abbia spazio fisico sufficiente. Le descrizioni assistive possono essere più lunghe. Non vengono tradotti testi arbitrari dell'host, unità, codici numerici Err/OF o messaggi composti. Il cambio di cultura a runtime non notifica automaticamente i controlli già istanziati: configurare la cultura prima della creazione della UI; cambio live e risorse sostituibili via host non fanno parte di questo incremento. Non fornire traduzioni non validate. Le proprietà testuali degli indicatori interessati seguirebbero la cultura con un satellite installato; il codice host deve usare enum/proprietà di stato, non confrontare etichette localizzate.

## Perimetro residuo F4G

Aggiornamento G2E: A–D implementati, collaudi differiti; [inventario residuo M0–M17](M12F4G_TEXT_INVENTORY.md) completato staticamente; [audit G3A](M12F4G_TEXT_INVENTORY.md#g3a--audit-glifi-capacità-e-fallback) eseguito staticamente e regressioni predisposte; G3B statico e G3C consolidamento predisposti. B7 resta aperto, prossimo F5A. Le regole qui sotto conservano il contesto del piano originario.

F4G2: separare semanticamente le stringhe composte di TankDisplay, ValveIndicator, InterlockIndicator, PermissivePanel, PID, switch/knob/slider e contatori; non tradurre le stringhe prima di rimuovere i parser che dipendono dai separatori e dalle parole inglesi. Inventariare anche gli altri testi fissi, mantenendo distinti contenuto host, metadata e serigrafie. Evitare sostituzioni globali. F4G3: audit glifi e contrasto delle superfici reali, parità con R5 e gate cumulativo/package. I test M12A3 già verificano contrasto delle lenti degli allarmi su tutte le priorità e fasi; non cambiare la palette senza evidenze. Prestazioni reali restano M12H. Nessuna traduzione completa o chiusura B7 dichiarata in F4G1.

## Collaudo

`validate-m12f4g1.cmd`: mantiene 50 classi / 990 minimi F4F6 e aggiunge 11 casi (vocabolari completi, tre culture prive di satellite, fallback enum, risorsa incorporata, semantica ACK e metadata dei due adattatori). 51 classi / minimo 1.001; minimo cumulativo atteso 1.911 (1.885 + 5 + 6 + 4 + 11), non PASS. Le risorse neutre non alterano la grafica inglese; confermare compilazione, test e catalogo reale. SDK assente nell'ambiente di preparazione, nessun run .NET locale. Non sostituire screenshot storici.

### R2 — Correzione del test F4F5

Nel run riferito dall’utente la classe M12F4F5SwitchAlarmReadoutTests ha riportato 5/6, 1 fallito, 0 ignorati. Alla riga 56 il test verificava IsVisible del dial, ma il binding agisce sul Border genitore. R2 verifica IsEffectivelyVisible sia delle matrici sia dei fallback e, nello stesso caso, controlla il passaggio da testo host non rappresentabile a testo rappresentabile e ritorno, integrità del testo e posizione invariata. Anche CheckRow richiede visibilità effettiva. Nessun template o sorgente produttivo modificato; numero di casi e launcher invariati. Utente 15/12: «Tutti i test sono passati»; nessun log o totale comunicato. PASS R2 riferito, non gate cumulativo. Prosecuzione in [F4G2A](M12F4G2A_VESSEL_RESOURCES.md).
