# M14 — KeySwitch: contratto, bozzetti e modello

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


**15/12/2026 — dossier M14, dalla progettazione A1 al gate C2 predisposto.** Le sezioni A–E descrivono la proposta iniziale; F–J documentano l’implementazione e i gate. Per gli esiti correnti consultare [VALIDATION_STATUS.md](VALIDATION_STATUS.md). Baseline M13C2, 557 file e 556/556 SHA-256 verificati; ZIP SHA-256 `faab544673606bfe93f6455754e568d2fc6398d13c64aee1cb19d21e0463bb83`. L'utente autorizza la prosecuzione senza poter verificare ora M13C2. Gate, cattura R3, registrazione PNG e accettazione M13 restano aperti; recuperare non appena disponibile l'ambiente Windows e prima dell'accettazione cumulativa M14C2. Nessun nuovo PASS, nessuna promozione.

## Origine e confini

L'[audit originale](M12_AUDIT_CLAUDE_ORIGINAL.md#controlli-mancanti) richiede selezione LOCAL/REMOTE/MAINT autorizzata dall'host, chiave estraibile soltanto in certe posizioni. Le [decisioni](M12_AUDIT_DECISIONS.md) approvano lo strumento. I dettagli seguenti sono proposte A1, non decisioni esplicite dell'utente. Riferimenti estetici: [SelectorSwitch](../screenshot/controls/SelectorSwitch.png) e [IndustrialSwitch](../screenshot/controls/IndustrialSwitch.png). Riuso dei principi di geometria e gate, non del setter locale di Position del SelectorSwitch, che ha un contratto diverso. Nessuna modifica ai controlli preesistenti. Non è autenticazione, interlock hardware, consenso PLC o selettore certificato di sicurezza.

## A — Modello di impiego

Prima versione: 2 o 3 posizioni mantenute, senza ritorno a molla, per LOCAL/REMOTE o LOCAL/MAINT/REMOTE. Etichette host configurabili (non enum di processo); gli indici identificano le posizioni nell'ordine della configurazione immutabile. Per esempio LOCAL=0, MAINT=1, REMOTE=2; estrazione in LOCAL, altre posizioni non estraibili. Nessuna associazione universale tra modo e permesso di estrazione: dichiararla per posizione. Default senza osservazione, autorizzazioni negate e nessuna destinazione abilitata. Inserimento chiave e osservazione della sua presenza provengono dall'host; nessun inserimento implicito al click o all'autorizzazione. È prevista una richiesta separata di estrazione, non un'estrazione locale: la chiave resta visibile finché l'host non riferisce Absent. Nessuna richiesta di inserimento nella prima versione.

| Osservazione / condizioni | Rotazione | Estrazione | Resa |
|---|---|---|---|
| Posizione valida, qualità Good, chiave Inserted e autorizzazioni valide | Solo destinazioni ammesse | Solo se posizione estraibile e autorizzazione estrazione | Chiave orientata alla posizione osservata |
| Chiave Absent | No | No | Cilindro con fessura, posizione osservata distinta |
| Chiave Unknown o qualità chiave non Good | No | No | Presenza non confermata, nessuna chiave certa |
| Posizione assente, fuori configurazione o qualità posizione non Good | No | No | Dato diagnostico, nessuna posizione buona inferita; dato incerto distinguibile |
| Interlock, autorizzazione negata, disabilitato, non attached, invisibile | No | No | Osservazione continua a essere mostrata |
| Host nega CanExecute per una destinazione/estrazione | No per quell'azione | No per quell'azione | Disponibilità indipendente dalla posizione |

Non correggere un indice invalido verso la posizione più vicina; nessun rollover. Non saltare una posizione adiacente bloccata con tastiera/rotella. Click su una posizione esplicita può richiedere quella destinazione solo se autorizzata; l'host deve validare anche eventuali transizioni intermedie proprie del processo. Nessuna scrittura di Observation, nessun latch o feedback ACK automatico. Se l'host rifiuta o non aggiorna l'osservazione, il cilindro conserva l'ultimo dato osservato con la sua qualità; non presumere successo. L'host può inibire ulteriori richieste mentre una richiesta è pendente. Nessun timeout di processo, retry o coda implicita nel controllo.

## B — API candidata (non pubblicata)

| Membro | Tipo proposto / default |
|---|---|
| Title | string, vuoto |
| Configuration | KeySwitchConfiguration immutabile; due posizioni LOCAL/REMOTE, LOCAL estraibile |
| Observation | KeySwitchObservation immutabile; posizione nullable, qualità posizione, presenza chiave (Unknown/Absent/Inserted), qualità chiave; default assente/Unavailable |
| IsAuthorized | bool, false |
| IsInterlocked | bool, false |
| InterlockReason | string, vuoto |
| AllowedPositionsMask | int, 0; bit per indice; bit estranei ignorati, valori negativi rifiutati |
| IsKeyRemovalAuthorized | bool, false; permesso aggiuntivo, non sostituisce IsAuthorized |
| RequestCommand | ICommand?, null; riceve KeySwitchRequest tipizzata |
| RequestContext | object?, null; contesto opzionale host; modifica invalida un gesto |
| SelectedLabel, StatusText, CanRemoveKey | proprietà direct di sola lettura; indicatori, non garanzia di autorizzazione |

Configuration: copia difensiva di 2–3 descrittori immutabili (Label non vuota, Removable); configurazione invalida rifiutata, nessuna mutazione della lista dopo assegnazione. Le etichette duplicate sono da rifiutare per evitare ambiguità visiva. Observation contiene indice osservato, qualità posizione e qualità chiave indipendenti; mantenere valori raw per diagnostica. KeySwitchRequest: Kind (SelectPosition/RemoveKey), posizione osservata, destinazione nullable (null solo per RemoveKey), riferimento alla configurazione e contesto al momento della richiesta. Nessun canale parallelo di invio/evento. L'host deve ricontrollare autorizzazione e contesto al confine applicativo; payload non è un token di sicurezza. Mutazioni interne non notificate del contesto richiedono un nuovo snapshot immutabile o esplicita invalidazione del gesto.

## C — Gesti e lifecycle (B2)

Pointer: pressione su una posizione/azione, rilascio coerente e nello stesso target; cancellare su capture lost, detach, focus esterno, deattivazione, cambio osservazione/configurazione/permessi/comando/contesto. Tastiera: Left/Right o Up/Down per posizione adiacente, niente rollover, una richiesta per attivazione deliberata, non auto-repeat; azione REMOVE KEY separata e focalizzabile. Niente rotella nella prima versione per evitare cambi modo durante scroll. Nessuna attivazione in semplice navigazione Tab. Il renderer resta passivo; il controllo composito gestisce le parti e i gesti. Rimuovere sottoscrizioni al comando al detach/sostituzione; reattach non ripristina gesti. Thread UI, nessun timer nuovo. Ricontrollo completo al rilascio e dopo CanExecute (host rientrante), snapshot/identità del tentativo, consumo prima di Execute, guardia anti-rientranza; propagare eventuale eccezione host dopo cleanup, no retry. Destinazione uguale alla posizione corrente non invia. Per RemoveKey verificare in aggiunta Removable e permesso di estrazione; nessuna rotazione concomitante. Nessuna autorizzazione derivata dalla lampada o dalla semplice presenza della chiave.

## D — Bozzetti Industrial90 (proposte, non screenshot)

Pannello rettangolare, titolo fisso, ghiera metallica, cilindro con fessura e chiave piatta asimmetrica grigio metallo, profilo leggibile e non decorativo. Legende fisse attorno alla ghiera. L'angolo indica sempre l'osservazione, non il target richiesto. Due posizioni a -45/+45°, tre a -60/0/+60° (convenzione da verificare in B1). Con chiave assente niente impugnatura; in assenza di osservazione valida non disegnare una posizione certa. Chiave presente e posizione estraibile non bastano a rendere REMOVE KEY disponibile. Due righe elettroniche nel medesimo involucro, bianco posizione e grigio stato secondario; ambra per veto/diagnostica funzionale. Font 7×9, pitch 3,2 DIP, riga integrata 30 DIP, interlinea circa tre dot (9,6 DIP), padding esterno unico. Default spacing 1; nessuna compressione. Larghezza riferimento 360 DIP, minimo candidato 340 DIP, altezza naturale obiettivo 300 DIP; ghiera circa 104 DIP. Una parola di 11 caratteri richiede 278,4 DIP esclusa cornice: riservare almeno questa larghezza per ogni stato standard. Gli stati neutri candidati: READY, BLOCKED, NO AUTH, KEY OUT, KEY UNKNOWN, NO DATA, BAD SIGNAL, INVALID CFG, UNAVAILABLE; tutti al minimo in matrice, non fallback. Etichette e motivazioni host lunghe/non supportate preservate integralmente con disposizione multilinea o fallback tipografico, senza alterare la posizione delle parti principali per stati standard. Motivo esteso sotto la finestra, pulsante REMOVE KEY distinto. Serigrafie non a matrice. Colori ridondanti al testo.

```text
┌──────────────────────────────┐   ┌──────────────────────────────┐
│        MODE SELECT           │   │        MODE SELECT           │
│          MAINT               │   │          MAINT               │
│ LOCAL          REMOTE        │   │ LOCAL          REMOTE        │
│       ╭──────╮               │   │       ╭──────╮               │
│      ╱  ▰     │              │   │      │  ╱     │              │
│      │  ╲     │              │   │      │        │              │
│       ╰──────╯               │   │       ╰──────╯               │
│ ┌──────────────────────────┐ │   │ ┌──────────────────────────┐ │
│ │ LOCAL                    │ │   │ │ LOCAL                    │ │
│ │ READY                    │ │   │ │ KEY OUT                  │ │
│ └──────────────────────────┘ │   │ └──────────────────────────┘ │
│        [ REMOVE KEY ]        │   │        [ REMOVE KEY ]        │
│           disponibile        │   │             inibito          │
└──────────────────────────────┘   └──────────────────────────────┘
```

B1: faccia interna non operativa come M13B1; catture reali 340/360/480 DIP e 96/144/192 DPI, 2/3 posizioni, tutte le posizioni osservate, chiave presente/assente/ignota, interlock, qualità degradata e motivo lungo. Verificare capienza effettiva, assenza di clipping, interlinea, legende e ghiera stabili, niente miniaturizzazione LED. Niente aggiornamento del catalogo con bozzetti.

## E — Piano di verifica e gate

| Micro | Criteri |
|---|---|
| M14A1 | Contratto e bozzetti candidati documentati; approvazione esplicita o autorizzazione a sviluppare, non approvazione grafica implicita |
| M14A2 | Modello puro: configurazioni valide/invalide, indice assente/invalido, qualità indipendenti, mask, chiave assente/ignota, estrazione solo nelle posizioni ammesse, permessi, nessuna scrittura di feedback, rientranza, eccezioni; recuperare regressioni precedenti |
| M14B1 | Faccia passiva, capienza di tutti gli stati, geometria e catture sopra; nessuna richiesta |
| M14B2 | Pointer/tastiera e lifecycle: attivazioni separate, fine corsa, no repeat, annullamento, comando sostituito, revoca durante CanExecute, detach e metadata; un invio per gesto valido |
| M14C1 | Demo MVVM con richieste distinte dal feedback, estrazione/rifiuto simulati, documentazione API e cattura reale in staging |
| M14C2 | Gate cumulativo, NuGet/consumer, registrazione PNG e accettazione; recuperare M13C2 se ancora differito, incluse evidenze/PNG e checklist manuale M13 |

A1 non aggiunge classi o test. Minimi invariati: 2.002 cumulativi, launcher M13C1 57 classi / 1.098 minimi; gate M13C2 da eseguire quando possibile. SDK .NET e PowerShell non disponibili qui. Nessuna nuova API pubblica o screenshot, localizzazione globale sospesa; risorse neutre e stati tipizzati da adottare da A2/B1.

## F — M14A2: modello interno implementato il 15/12/2026

L’utente autorizza la prosecuzione con «continua», senza nuovo esito M13C2 o approvazione grafica. `KeySwitchModel.cs` contiene esclusivamente tipi interni, senza dipendenze Avalonia, timer, eventi host o API pubbliche nuove. Configuration copia al massimo quattro elementi per rifiutare collezioni oltre tre; espone una lista di record immutabili in sola lettura. Etichette vuote o duplicate (confronto ordinal ignore-case dopo Trim, senza alterare la scritta originale) sono rifiutate. Observation conserva anche indici ed enum raw non validi: non normalizzare né inferire una posizione. `ConfirmedPosition`/`SelectedLabel` richiedono qualità Good e indice valido; `KeyConfirmedInserted` è indipendente dalla posizione.

Disponibilità locale: precedenza BLOCKED, INVALID CFG, NO DATA (posizione assente, unavailable o indice fuori configurazione), BAD SIGNAL (qualità posizione diversa da Good/Unavailable), KEY UNKNOWN (qualità chiave non Good o presenza non nota), KEY OUT, NO AUTH, UNAVAILABLE (lifecycle/comando), READY solo se esiste almeno una richiesta disponibile dopo `RefreshAvailability`. Nove risorse neutre `KeySwitch.*` (max 11 celle), nessuna traduzione nuova. La diagnostica non modifica l’osservazione. Bit estranei ignorati, mask negativa rifiutata. L’estrazione richiede sia il permesso generale sia quello specifico e posizione estraibile.

`UpdateContext` aggiorna solo lo snapshot e invalida la revisione e le disponibilità; non esegue codice host. `RefreshAvailability` interroga separatamente ogni destinazione e l’estrazione ammissibili. Un cambio o una refresh rientrante invalida l’intero risultato, senza pubblicare disponibilità parziale. Per B2: memorizzare `Revision` all’inizio del gesto, passarlo a `TryRequest` / `TryAdjacent` al rilascio, invalidare esplicitamente nei casi di lifecycle e `CanExecuteChanged`. `TryRequest` consuma la revisione anche se la richiesta viene negata, verifica i gate e riesegue CanExecute sul payload immutabile; se la revisione cambia durante la chiamata non invoca Execute. Stessa revisione non riutilizzabile, richieste rientranti respinte. Nessun aggiornamento locale del feedback, nessun ACK o retry; una nuova richiesta deliberata può essere emessa soltanto dopo i controlli correnti (l’host inibisce richieste pendenti). Le eccezioni host sono propagate dopo il ripristino della guardia; non si invoca altro codice host dopo Execute. La cache delle disponibilità viene azzerata a ogni tentativo, B2 dovrà pubblicare/ricontrollare il contesto e richiamare la refresh fuori dalla dispatch, senza alterare il feedback. No wrap/no skip per adiacenza.

**Collaudo:** 59 casi xUnit nuovi, launcher `scripts\validate-m14a2.cmd` (58 classi / minimo 1.157, include tutte le 57 classi M13C1), minimo cumulativo atteso 2.061 (=2.002+59). Non eseguiti qui. M13C2 resta gate differito da recuperare prima dell’accettazione M14C2. B1: faccia interna passiva e catture (vedi G); preservare renderer R5, tutti i template esistenti, README e 47 PNG. Nessuna promozione.

## G — M14B1: faccia grafica interna

`KeySwitchFace.Present` riceve titolo, configurazione, osservazione, stato diagnostico e disponibilità di estrazione; non riceve ICommand e non gestisce input. `KeySwitchDial` disegna una ghiera vettoriale 104 DIP e un cilindro con indice osservato, chiave piatta a impugnatura forata, posizione angolare -45/+45 o -60/0/+60. L’assenza di chiave mostra la fessura; la presenza ignota è indicata da anello ambra. Se la posizione non è confermata, nessun indice direzionale: una forma circolare neutra indica la chiave confermata inserita senza attribuirle un angolo. Veto e permessi non alterano la posizione osservata. REMOVE KEY resta graficamente disponibile soltanto quando il modello lo consente e la posizione è estraibile con chiave confermata; anche in questo caso la faccia è passiva (focus, hit test e command null).

Pannello minimo 340 × 300 DIP; l’altezza naturale può aumentare per contenere le legende, il motivo esteso e i testi personalizzati. Legende su tre colonne fisse (centrale vuota in configurazione a due posizioni); il quadrante ha altezza 136 DIP, centro verticale 76 DIP. Due righe di matrice nello stesso involucro, ciascuna 30 DIP, 9,6 DIP di interlinea, spacing 1, pitch 3,2 DIP, font 7×9 R5. Il minimo lascia 310 DIP utili contro i 278,4 DIP necessari per 11 caratteri. Tutti i nove stati neutri sono sempre matrice; la posizione personalizzata troppo lunga/non supportata usa un TextBlock a capo, senza alterazione della stringa. Il motivo host è testuale e separato. Non è prevista compressione delle matrici; non forzare il controllo sotto il minimo.

39 casi nuovi: 27 verifiche (9 stati × 3 larghezze), 5 angoli e legende, 4 posizioni invalide/degradate, 2 etichette personalizzate, 1 regressione stabilità geometria/presenza/motivo. Launcher `scripts\validate-m14b1.cmd`: 59 classi / minimo 1.196; minimo cumulativo atteso 2.100. `scripts\capture-m14b1.cmd` genera 15 scenari per larghezza, 45 righe geometriche, 9 tavole PNG alle risoluzioni 96/144/192 DPI, SHA-256 e summary; uscita non zero se il rapporto geometrico non passa. Anteprime soltanto, nessuna registrazione nel catalogo. Non eseguiti qui: SDK .NET assente. M13C2 e verifica grafica reale restano aperti; prossimo M14B2, nessuna promozione.


## H — M14B2: controllo pubblico e interazioni

`KeySwitch : TemplatedControl` compone la stessa `KeySwitchFace` e il modello A2. B1 resta passivo senza owner; renderer, geometria e matrice B1 invariati. Sono pubblicati i tipi immutabili `KeySwitchPosition`, `KeySwitchConfiguration`, `KeySwitchObservation`, `KeyPresence`, `KeySwitchRequestKind`, `KeySwitchRequest`. Lo stato diagnostico e il modello restano interni. Default come A1; `Configuration` nullable per diagnostica INVALID CFG, `SelectedLabel` nullable per posizione non confermata. `AvailablePositionsMask` di sola lettura (esclude la posizione corrente) è un'indicazione di disponibilità, non un'autorizzazione; `RefreshRequestAvailability()` invalida un gesto e rilegge i gate, anche per contesti mutabili non notificati.

Pointer: click/tap su legenda o entro 18 DIP dal centro di una tacca (raggio 63 DIP dal centro ghiera), non sul centro della chiave; stesso target in pressione e rilascio, focus nel gruppo e capture del pointer. Nessun trascinamento continuo, rotella o selezione al solo focus. Tastiera: focus sul gruppo, Left/Up precedente, Right/Down successiva, invio al rilascio corrispondente; niente wrap/skip/repeat; sul pulsante REMOVE KEY separato Enter/Space. Escape invalida il gesto. Il pulsante di estrazione può anche ricevere la normale attivazione UI Automation; i percorsi pointer e tastiera sono intercettati per evitare un secondo click. Il rendering è esclusivamente osservato; nessun setter locale di Observation.

Revisioni consumate al rilascio, invalidazione a cambi host, CanExecuteChanged, capture lost, focus esterno, deattivazione, visibilità/abilitazione anche degli antenati, detach e sostituzione template. Sottoscrizioni rimosse su detach/sostituzione comando. Template incompleto nega l'operatività. Aggiornamenti rientranti invalidano immediatamente il modello senza nuove interrogazioni host durante la chiamata; snapshot interrotti non sono riutilizzati. Dopo tentativo normale la disponibilità viene ricalcolata separatamente; in caso di eccezione host la guardia viene ripristinata e la disponibilità rimane negata fino alla prossima refresh, senza retry. Metadata generati di gruppo e REMOVE KEY con precedenza host; verifica reale UIA/touch e focus visivo ancora aperta. Nessun timer nuovo e nessun canale parallelo di invio. Tutti gli input e le notifiche sul thread UI.

24 nuovi casi (11 Fact e 13 InlineData): binding/ownership, pointer/headless, cambi host, capture, tastiera, lifecycle, rientranza, eccezioni e metadata. `scripts\validate-m14b2.cmd` comprende 60 classi / minimo 1.220; cumulativo atteso 2.124 (=2.100+24). Non eseguiti: SDK .NET assente. `scripts\capture-m14b1.cmd` resta la verifica grafica B1; non è una prova delle interazioni del wrapper. M13C2 differito e verifica grafica B1 aperta. Prossimo M14C1: demo live, esempi MVVM, cattura reale in staging e revisione accessibilità. Nessuna promozione.

## I — M14C1: integrazione live, MVVM e cattura

**15/12/2026 — Implementazione predisposta; collaudi differiti.** Baseline B2 verificata, nessun nuovo PASS riferito. Demo **Operator Controls → Maintained switches**, primo pannello KEY SWITCH, tre istanze reali a 340 DIP: MODE SELECT (LOCAL, tre posizioni, READY), BLOCKED SELECTOR (REMOTE, due posizioni, BLOCKED) e KEY EXTRACTED (LOCAL, tre posizioni, KEY OUT). Il renderer B1 e la logica B2 non cambiano. L'host sintetico usa INotifyPropertyChanged, ICommand e ReflectionBinding OneWay con Source esplicito, incluse osservazione/configurazione. Non comunica con impianti reali.

Il comando verifica identità di configurazione e contesto, osservazione, qualità, destinazione e permessi; registra una sola richiesta pendente, incrementa il contatore e non modifica il feedback. HOST APPLY PENDING applica esplicitamente l'osservazione simulata dopo ricontrollo; HOST REJECT PENDING conserva il feedback. Un cambio indipendente di gate o osservazione invalida la richiesta pendente. L'inibizione durante una richiesta pendente è una scelta dell'host di esempio, non una nuova semantica del controllo. Gli altri pulsanti cambiano posizione, presenza e qualità della chiave, qualità posizione, autorizzazioni e mask separatamente. L'inserimento è un aggiornamento dell'host, non un comando del KeySwitch.

### Esempio consumer

```xml
<industrial:KeySwitch Title="MODE SELECT"
    Configuration="{Binding ModeConfiguration}"
    Observation="{Binding ObservedMode, Mode=OneWay}"
    IsAuthorized="{Binding MaySelectMode}"
    IsInterlocked="{Binding ModeInterlocked}"
    InterlockReason="{Binding ModeInterlockReason}"
    AllowedPositionsMask="{Binding AllowedModes}"
    IsKeyRemovalAuthorized="{Binding MayRemoveKey}"
    RequestCommand="{Binding ModeRequestCommand}"
    RequestContext="{Binding SelectedEquipment}" />
```

```csharp
var config = new KeySwitchConfiguration([
    new("LOCAL", true), new("MAINT", false), new("REMOTE", false)]);
var observation = new KeySwitchObservation(0, SignalQuality.Good,
    KeyPresence.Inserted, SignalQuality.Good);
// Mask 0b111 permits all three destination indices, subject to all other gates.
```

Il view model gestisce la ricezione del `KeySwitchRequest`, ricontrolla i propri vincoli e aggiorna Observation solo tramite un canale di osservazione esplicito; non trattare la ricezione come ACK. Il payload contiene la posizione di partenza e la destinazione nullable; RemoveKey ha Destination null. Fornire ICommand stabile con CanExecuteChanged sul thread UI; notificare i cambi di gate e observation, sostituire i contesti immutabili o chiamare RefreshRequestAvailability quando cambia un contesto mutabile. Non usare la chiave grafica come autenticazione o dispositivo safety. XML doc delle proprietà pubbliche completata; nessun cambio funzionale.

### Test e cattura

- `scripts\validate-m14c1.cmd`: 61 classi / minimo 1.226, comprende B2; 6 Fact nuovi che collegano il medesimo file demo ai test. Stati e matrici, ricezione e applicazione separate, rifiuto, estrazione e inserimento separati, invalidazione/permessi, metadata e precedenza host. Cumulativo atteso 2.130 (=2.124+6), non PASS.
- `scripts\capture-m14b1.cmd`: 45 geometrie, 9 tavole reali, verifica grafica della faccia.
- `scripts\capture-m14c1.cmd`: cattura dedicata del pannello live, con verifica dei tre stati e delle sei matrici complete (7×9, pitch 3,2 DIP). Produce `artifacts/m14c1-catalog/<run>/m14c1-captures.zip` contenente KeySwitch.png, hash PNG e hash del manifest sorgente; controllo sorgenti prima/dopo, PNG decodificabile, nessuna importazione automatica. Il pannello è nominato KeySwitchDemoPanel senza Tag definitivo; 46 tag + Catalog e 47 PNG storici restano intatti. Importare e registrare il PNG reale in `screenshot/controls/KeySwitch.png` soltanto dopo revisione; non inserire placeholder o link a immagini mancanti.

C2: recuperare M13C2, gate cumulativo, NuGet e consumer, acquisizione reale e registrazione di entrambi i PNG pendenti, checklist manuale e accettazione. Verificare mouse/touch, tastiera (Tab, frecce, Enter/Space su REMOVE KEY, Escape), cattura, focus, deattivazione, cambio pagina, no wrap/skip/repeat, indipendenza feedback, veto host, qualità e permessi, nomi UI Automation, contrasto e leggibilità 100/150/200% DPI. Il test di metadata non certifica UIA o screen reader reali. Compilazione, test, PowerShell e rendering non eseguiti nell'ambiente di preparazione; nessuna promozione.


## J — M14C2: gate unificato e accettazione

Preparato il 15/12/2026, non eseguito. Nessun nuovo caso xUnit o modifica al runtime. `scripts\validate-m14c2.cmd` sostituisce, sulla baseline corrente, la necessità di eseguire separatamente il gate automatico M13C2. Mantiene i precedenti launcher per diagnosi e non dichiara superate le verifiche differite. Da una cartella pulita, su Windows con .NET 10 e sessione desktop, eseguire il launcher: verifica hash e file estranei, build/test Release, NuGet/simboli e consumer indipendente, totale MTP effettivo (minimo 2.130, zero falliti e ignorati), copertura di tutte le 61 classi / minimo 1.226 dal launcher C1. Il consumer usa solo API pubbliche: configurazione, observation, request immutabile, default deny, veto, assenza di invio/sottoscrizioni detached; richiede entrambi i marker M13C2 e M14C2. Non sostituisce il test dei gesti.

Acquisisce sulle stesse assembly Release le 18 geometrie/10 PNG M13 e le 45 geometrie/10 PNG M14, inclusi i due pannelli live. Verifica hash, dimensioni raster, matrici complete (solo custom-label usa fallback posizione), containment/nonoverlap e passività delle facce KeySwitch. Controlla coerenza Tag, guida, PNG e manifest per ogni pannello; STAGED o REGISTERED per ciascuno, 46 tag base + registrazioni. Non importa automaticamente. Output `artifacts/m14c2-consolidation/<run>/m14c2-evidence.zip` solo al termine del gate automatico; log e status FAILED OR INCOMPLETE in caso di errore. Inviare archivio, revisionare/importare entrambi i PNG, ripetere gate su sorgente registrata; approvazione manuale separata. Il precedente gate M13C2 resta storico e utilizzabile sulla sua baseline, non come alternativa al gate congiunto.

### Checklist manuale M14C2

| ID | Prova | Risultato atteso | Stato |
|---|---|---|---|
| K01 | Posizioni a 2/3 detent, legende e tacche | Destinazione corretta, un solo invio per gesto | Aperto |
| K02 | Host APPLY / REJECT | Feedback cambia solo con osservazione esplicita | Aperto |
| K03 | Permessi e interlock durante il gesto | Richiesta invalidata, feedback valido conservato | Aperto |
| K04 | Qualità e presenza indipendenti | Angolo incerto neutro, nessuna richiesta indebita | Aperto |
| K05 | Estrazione consentita/vietata | Solo richiesta separata in posizione estraibile e autorizzata | Aperto |
| K06 | Chiave estratta / reinserimento host | Nessuna rotazione a chiave assente, presenza solo osservata | Aperto |
| K07 | Tastiera Tab, frecce, Enter/Space | Adiacenza senza wrap, skip o repeat; estrazione distinta | Aperto |
| K08 | Mouse/touch, rilascio diverso, Escape | Nessun doppio invio o invio da gesto annullato | Aperto |
| K09 | Perdita focus/cattura, Alt+Tab, cambio pagina | Gesto invalidato, nessuna richiesta residua | Aperto |
| K10 | Sostituzione comando/contesto, detach/reattach | Nessuna sottoscrizione residua, richieste coerenti | Aperto |
| K11 | 340/360/480 DIP, DPI 100/150/200% | Nove stati in matrice, leggibilità e geometria B1, testo custom integro | Aperto |
| K12 | UI Automation, contrasto e navigazione reale | Nomi e stato leggibili, nessuna azione fantasma | Aperto |

Recuperare inoltre le 12 prove manuali del dossier [M13C1/C2](M13C1_COMMAND_CONFIRM_DEMO.md). Nessuna promozione, nessuna dichiarazione di PASS senza output. Prossimo M15A1 con accettazioni differite; registrare qualsiasi blocco reale prima di chiudere M13/M14.
