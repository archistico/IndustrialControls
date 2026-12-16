# M12F3 — Metadata di automazione (B6)

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


**Stato corrente 14/12/2026:** PASS riferito tramite il launcher M12F4B R2, che include questo lotto. Verifiche grafiche/prestazionali ancora aperte. Vedi [registro corrente](VALIDATION_STATUS.md). I conteggi e gli esiti di preparazione riportati sotto sono storici.

## Stato e baseline

Baseline `IndustrialControls_M12F2_COMPLETO.zip`, SHA-256 `2628e052e20df3ecca64aaa03dba22751a2d15c99ab727fe1c27d8a00a58fc22`, 458/458 manifest verificati. Gate E5 1.670/1.670 PASS riportato dalla baseline utente, log/CSV originali non inclusi. Alla consegna F3: F1–F3 non ancora eseguiti. Successivamente F2 PASS riferito dall’utente; il gruppo R2 include F1–F3 e ha esito positivo riferito. Versione 1.2.0-dev.1.

## Contratto

Il rilievo B6 dell'audit segnala la competizione tra registrazioni generate a priorità Style e stili host, nonché la collisione di AutomationId per titoli identici. Il codice F2 registra il valore successivo con SetValue(Style) prima di rimuovere il precedente, ricreando un frame a ogni modifica. Il codice F3 conserva una sola registrazione Bind(Style) per ciascun campo, con sorgente osservabile privata che memorizza il valore corrente e lo ripropone a ogni nuova sottoscrizione. Gli aggiornamenti uguali vengono saltati. La cache è per elemento, tramite ConditionalWeakTable; il property store possiede il binding e la sorgente non usa timer o riferimenti globali all'elemento. Una revisione incrementale evita che un refresh annidato pubblichi le successive parti di una revisione ormai superata. Non sono introdotti ritardi, coalescing di acquisizione o nuove API.

| Campo | Valore generato | Override host |
|---|---|---|
| Name | Titolo normalizzato oppure nome del tipo | Valore locale / binding locale |
| HelpText | Testo normalizzato o null | Valore locale / binding locale |
| AutomationId | Prefisso + nome sanitizzato legacy | Chiave esplicita stabile |
| AccessibilityView | Control | Valore locale / binding locale |
| LiveSetting | Solo quando richiesto dai controlli | Valore locale / binding locale |

Gli override locali, incluso null e stringa vuota, restano di proprietà dell'host. La rimozione permette il ritorno al valore generato corrente, anche dopo aggiornamenti durante la mascheratura. Uno stile ordinario applicato dopo la costruzione del controllo è un caso coperto dal test; il ranking a pari priorità resta quello di Avalonia. Non garantire precedenza assoluta di qualsiasi stile, soprattutto se registrato prima del fallback. Per override deterministici usare valore o binding locale; gli stili con trigger hanno priorità superiore. Non usare BindingPriority.Inherited o Unset come priorità artificiale: Avalonia 12.0.5 li rifiuta in SetValue/Bind. Il template Industrial90, le stringhe generate, la semantica degli stati e il momento del refresh restano invariati. I 27 call-site file che usano il helper (conteggio statico) beneficiano della stessa implementazione; SevenSegmentDisplay e LedMatrixDisplay conservano le proprie regole del tema. Nessuna nuova politica di annunci vocali.

Riferimenti al sorgente della versione usata: [BindingPriority](https://github.com/AvaloniaUI/Avalonia/blob/12.0.5/src/Avalonia.Base/Data/BindingPriority.cs), [AvaloniaObject.ValidatePriority](https://github.com/AvaloniaUI/Avalonia/blob/12.0.5/src/Avalonia.Base/AvaloniaObject.cs), [ValueStore](https://github.com/AvaloniaUI/Avalonia/blob/12.0.5/src/Avalonia.Base/PropertyStore/ValueStore.cs) (inserimento frame, aggiornamento binding e rivalutazione). La verifica del sorgente esterno non è una prova runtime della libreria.

## Identità stabile

Non aggiungere suffissi progressivi o contatori globali: altererebbero ID e test UI in funzione dell'ordine di istanziazione. Due TankDisplay con Title=Storage generano entrambi TankDisplay.Storage; l'host deve assegnare AutomationProperties.AutomationId=plant.tank.01 e plant.tank.02. Gli ID espliciti non variano con la traduzione del titolo. Non si introduce una nuova garanzia di unicità automatica.

## Test e prestazioni

13 casi nuovi: cinque vettori di normalizzazione; uno per notifiche uguali; uno stile ordinario reale Headless con rimozione; uno stile attivato da classe; uno override locale e null; uno binding con disposal e 100 aggiornamenti nascosti; uno LiveSetting; uno ID duplicato ed esplicito; uno refresh annidato. Launcher `scripts\validate-m12f3.cmd`: 13 nuovi + 226 F2 (include F1) + 10 M12B4 + 10 M12A6 + 10 M8Release = 269 esecuzioni. 44 nuovi casi F1–F3 (minimo cumulativo storico 1.714); inclusi nel PASS mirato R2. Nessun nuovo gate cumulativo attribuito. Nessun test precedente modificato.

La modifica elimina registrazioni ridondanti ma aggiunge una piccola sorgente osservabile per campo. Non sono state eseguite misurazioni; confrontare allocazioni e CPU in M12H. Rimangono da eseguire la verifica degli strumenti assistivi, il successivo gate cumulativo e la revisione grafica C3–E/F. Non si dichiara certificazione di accessibilità. Nessuna promozione. Prossimo F4, primo confronto grafico circoscritto prima dell'estensione.
