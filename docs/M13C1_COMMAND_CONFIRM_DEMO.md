# M13C1 — CommandConfirmButton: integrazione, esempi e cattura

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


**15/12/2026 — Demo e documentazione implementate; gate e cattura aperti.** Baseline B2 verificata. Nessun nuovo PASS o approvazione R3/B2 ricevuti; il launcher recupera tutti i gate ancora aperti. Versione 1.2.0-dev.1 invariata.

## Demo live

**Operator Controls → Operator commit → COMMAND CONFIRM BUTTON**, prima del pannello slider esistente. Tre istanze reali del wrapper pubblico, inizialmente READY, BLOCKED e UNAVAILABLE, con host simulati indipendenti. Il primo host è esplicitamente autorizzato per il solo laboratorio; il default della libreria resta false. Gli altri due sono rispettivamente interlocked e non autorizzato. Ogni richiesta ricevuta incrementa soltanto il contatore locale, registra il target immutabile PUMP A/B e lascia invariata l'osservazione RUNNING/STOPPED. Il comando dell'host verifica anche il target corrente e i propri gate. Nessuna connessione PLC e nessuna implicazione safety. I pulsanti host cambiano autorizzazione, interlock, CanExecute, target e osservazione separatamente; uscire dal gruppo annulla l'ARM per contratto. Nessun nuovo timer o modifica al modello, al tema o al renderer.

`CommandConfirmDemoHost` implementa INotifyPropertyChanged e ICommand; `CommandConfirmDemo.CreateControl` usa ReflectionBinding OneWay con Source esplicito, non una scrittura di feedback. Lo stesso file è collegato alla suite di test per verificare l'esempio reale, senza dipendenza dal progetto desktop. L'esempio non è un'API della libreria.

## Esempio consumer MVVM

Con DataContext del proprio view model (e x:DataType appropriato per compiled bindings):

```xml
<industrial:CommandConfirmButton Title="PUMP START REQUEST"
    Command="{Binding StartRequestCommand}"
    CommandParameter="{Binding SelectedPumpId}"
    IsAuthorized="{Binding MayRequestStart}"
    IsInterlocked="{Binding StartInterlocked}"
    InterlockReason="{Binding StartInterlockReason}" />
```

Il view model crea ICommand stabile, fornisce CanExecute e notifica CanExecuteChanged sul dispatcher UI; notifica anche le proprietà di gate. Il comando invia una richiesta, non scrive il feedback. Usare un parametro immutabile o sostituirlo quando cambia il significato; CancelConfirmation annulla solo il consenso locale. Un eventuale ACK e la reale osservazione dell'impianto devono avere canali separati. DISPATCHING è soltanto invocazione locale sincrona, non una conferma di ricezione o completamento. Vedere PUBLIC_API e ACCESSIBILITY; proprietà, stati e semantica B2 preservati.

## Cattura e gate

- `scripts\validate-m13c1.cmd`: B2 completo + 5 Fact (57 classi, minimo 1.098; minimo cumulativo atteso 2.002, non PASS). I casi usano il codice della demo e verificano stati iniziali e matrici complete, richiesta/feedback separati, variazioni gate e parametro, metadata e precedenza host. Test preesistenti invariati.
- `scripts\capture-m13b1.cmd`: tutte le 18 righe geometriche delle fixture R3 devono essere matrix/full_status/contained/nonoverlap; riesaminare tutti gli stati alle tre larghezze/DPI. Il laboratorio B2 resta disponibile.
- `scripts\capture-m13c1.cmd`: acquisisce il pannello effettivo della demo, senza armare o invocare comandi; prima dell'export verifica tre stati iniziali e la matrice completa a passo standard. Produce `artifacts/m13c1-catalog/<run>/m13c1-captures.zip` con CommandConfirmButton.png, hash PNG e hash del manifest sorgente. Verifica integrità sorgente prima/dopo e PNG decodificabile. Nessuna importazione automatica.
- Inviare lo ZIP delle catture, verificare visivamente e registrare il target e il PNG in `screenshot/controls/CommandConfirmButton.png` e CONTROL_GUIDE prima del gate finale C2 sulla sorgente registrata. Fino a quel momento la demo usa il contenitore nominato ConfirmDemoPanel (non un Tag definitivo): le 46 tag esistenti + Catalog e le 47 immagini reali restano identiche; non viene introdotto alcun riferimento Markdown a un file inesistente. Il test di copertura delle immagini esistenti non è modificato. C2 deve registrare anche il target del controllo e rendere esplicita la sua copertura nel contratto catalogo. README utente, 15 immagini, invariato.

Verifica desktop: ARM senza invio, EXECUTE separato, CANCEL, Escape, Tab fra parti, focus esterno, timeout, Alt+Tab, interlock e revoca host, cambio target, CanExecuteChanged, più click/tasti e touch, nomi/azione per UI Automation, feedback indipendente. Confrontare 100/150/200% DPI. Il gate finale richiede prove reali, build Release, suite cumulativa, package/consumer e accettazione. Nessuna esecuzione .NET, PowerShell o cattura nuova effettuata nell'ambiente di preparazione.


## M13C2 — Gate cumulativo e accettazione (preparato il 15/12/2026)

Nessun nuovo caso xUnit, nessuna modifica al runtime, alla faccia, al modello o alla demo. Il gate consolida i 78 nuovi casi M13 (38 A2 + 13 B1 + 22 B2 + 5 C1) nella suite completa; minimo atteso **2.002**, non un risultato. Controlla il totale effettivo, nessun fallito/ignorato, tutte le 57 classi del launcher C1 (1.098 esecuzioni minime). Il consumer NuGet indipendente aggiunge lo smoke della API pubblica CommandConfirmButton: default negato, assenza di sottoscrizioni e invocazioni a controllo non collegato, veto host, timeout configurabile e cancellazione. Il test di interazione effettiva resta B2, non lo smoke detached.

Da una cartella pulita, su Windows con .NET 10 e sessione desktop:

```powershell
.\scripts\validate-m13c2.cmd
```

Il launcher verifica manifest e assenza di sorgenti estranei prima e dopo, delega il gate Release/pack/consumer a `validate.ps1 -DetailedTests`, verifica log MTP e marker di package e consumer, acquisisce le nove tavole B1 e il pannello live C1 con le assembly Release senza un nuovo build. Verifica gli hash, le dimensioni PNG e tutte le 18 geometrie (3 larghezze × 6 scenari; matrix/full_status/contained/nonoverlap). Il PNG del catalogo viene conservato in staging con hash e riferimento al manifest sorgente. Nessun aggiornamento del README o delle immagini tracciate durante il gate.

Il run è in `artifacts/m13c2-consolidation/<run>/`. In caso positivo produce `m13c2-evidence.zip` con log cumulativo, ambiente, conteggi effettivi e copertura delle classi, hash NuGet/simboli, nove PNG di anteprima e un PNG della demo, geometrie e manifest delle evidenze. In caso di errore si arresta e conserva log e status FAILED OR INCOMPLETE; non produce un PASS finale.

Due stati distinti del gate:
- `STAGED`: 46 tag + Catalog e 47 PNG storici intatti; cattura nuova verificata ma non registrata. Inviare l'archivio di evidenze per revisione e importazione del PNG reale. Non basta per chiudere M13.
- `REGISTERED`: 47 tag + Catalog, PNG reale tracciato e link nella guida; l'importazione dovrà aggiornare il manifest e il contratto di copertura catalogo. Rieseguire lo stesso gate su quella sorgente. Anche in questo caso il PASS automatico non certifica l'accettazione visiva o operativa.

### Checklist manuale di uscita M13C2

Usare `scripts\lab-m13b2.cmd` e la demo Operator Controls / Operator commit. Solo host simulato; nessun processo reale.

| ID | Prova | Risultato atteso | Stato |
|---|---|---|---|
| C2-01 | READY, ARM | ARMED e ambra; zero richieste | Da eseguire |
| C2-02 | EXECUTE separato e ripetizione | Una richiesta per conferma; nessuna modifica feedback | Da eseguire |
| C2-03 | CANCEL / Escape | Conferma annullata; nessun invio | Da eseguire |
| C2-04 | Timeout e ARM ripetuto | Scadenza monotona; ARM non estende la finestra | Da eseguire |
| C2-05 | Tab interno, focus esterno, Alt+Tab | Interno conserva; esterno/deattivazione annullano | Da eseguire |
| C2-06 | Interlock, autorizzazione, CanExecute | Revoca annulla; ripristino non riarma | Da eseguire |
| C2-07 | Cambio comando/parametro/titolo | Nessun invio con conferma precedente | Da eseguire |
| C2-08 | Pointer/touch, cattura persa e tasto mantenuto | Nessun invio duplicato o conseguente a gesto annullato | Da eseguire |
| C2-09 | Detach/reattach e cambi pagina | Nessuna conferma persistente; ritorno coerente | Da eseguire |
| C2-10 | Tutti gli stati a 280/360/480 DIP | Matrice 7×9 completa; niente sovrapposizioni | Da eseguire |
| C2-11 | Display 100/150/200%, motivo lungo | Leggibilità, no clipping; motivo host integro | Da eseguire |
| C2-12 | UI Automation, nomi, focus, stato | Parti identificabili; metadata host prioritari | Da eseguire |

Gate di uscita: importazione e verifica del PNG reale, gate registrato con log, checklist manuale e accettazione grafica/operativa riferita dall'utente. Il 15/12/2026 l’utente autorizza M14A1 senza poter verificare ora; questi criteri restano aperti e da recuperare prima dell’accettazione M14C2. Nessuna promozione di versione; M12 residuo rimane sospeso fino a CRT11. Al momento nessun nuovo run .NET/PowerShell o PNG ricevuto.
