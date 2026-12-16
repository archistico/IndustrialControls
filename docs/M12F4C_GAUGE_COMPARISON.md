# M12F4C — Primo confronto gauge Industrial90

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


**14/12/2026 — R4, diagnostica delle catture; grafica produttiva identica alla R3.** F4C iniziale: test PASS riferito dall’utente, prime catture ricevute; R2/R3: collaudo e approvazione grafica da acquisire. Baseline R4 verificata M12F4C R3; stato corrente e minimi in [VALIDATION_STATUS.md](VALIDATION_STATUS.md). Non è un nuovo tema pubblico, né un'approvazione per F4D–G.

## Contratto visivo

| Controllo | Serigrafia | Finestra elettronica | Invarianti |
|---|---|---|---|
| DigitalGauge | Titolo | 36 DIP sette segmenti con unità interna retroilluminata; 16 DIP matrice di stato 5×7 | Status e StatusBrush derivati dal modello esistente |
| LinearGauge | Titolo, scale | 20 DIP sette segmenti in incasso con unità interna retroilluminata | PART_Meter/Track/Scale/ReadingBar e NO DATA; orientazione orizzontale/verticale e ShowScale |
| DeviationGauge | Titolo, riferimenti scala | 20 DIP sette segmenti in incasso con unità interna retroilluminata | FormattedDeviation grezza con segno, deadband sulla deviazione effettiva, zero, chevron e diagnostica della barra |

Il numerico usa le geometrie F4B e il colore di stato già esistente; nessun neon, nessun renderer nuovo pubblico. In F4C solo i tre template marcano il dial `gauge-readout`; il percorso riservato è attivo soltanto per questi tre tipi di TemplatedParent. Le altre istanze di SevenSegmentDial mantengono il comportamento F4B. Il formato e la disponibilità provengono dalle proprietà esistenti, attraverso un adattatore interno di presentazione. `GaugeBase`, `DeviationGauge`, `DeviationGaugeDial`, `RadialGauge`, `RadialGaugeDial`, IndustrialDiagram e il modello dei segmenti non cambiano.

La capacità riservata è `clamp(DecimalPlaces + 5, 7, 13)` caratteri, includendo il segno e il punto secondo F4B. Valore allineato a destra, passo e scala costanti a dimensioni e configurazione uguali, nessun reflow per cambio della lunghezza del dato. Il punto occupa la propria spaziatura F4B. Se il valore eccede la capacità, OF, senza tagliare cifre significative; il valore originale resta disponibile al modello e alla metadata legacy. Questa capacità e i 36/20 DIP sono **scelte proposte da verificare visivamente**, non decisioni già approvate. In particolare verificare la leggibilità con 8 decimali e larghezze minime; un host può allargare lo strumento. Il titolo si adatta alla colonna; l'unità è resa dentro la finestra elettronica con luminosità coerente al readout, con dimensione relativa 32/84 rispetto ai segmenti (24/84 invariato per il display autonomo). Unità lunghe richiedono comunque spazio adeguato. La configurazione dell'unità o della precisione può cambiare il layout; un nuovo campione non deve farlo.

| Situazione | Display | Modello |
|---|---|---|
| Zero valido | 0 alla precisione impostata | HasReading=true |
| Deviazione positiva/negativa | + / −, zero arrotondato senza segno | FormattedDeviation invariato |
| Host IsAvailable=false | ---- | Valore conservato, HasReading=false |
| IsAvailable=true ma valore/scala invalidi | Err | HasReading=false, FormattedValue/Deviation=— |
| Finito oltre scala | Numero se rappresentabile, altrimenti OF | OutOfRange e geometria preesistente |
| Finito oltre capacità del display | OF | Nessun cambiamento del valore o dello stato di processo |

DigitalGauge riserva 12 celle per NORMAL, CAUTION, WARNING, OUT OF RANGE, UNAVAILABLE; inglese e maschere 5×7 già approvate. I messaggi di diagnostica interni alle barre Linear/Deviation rimangono nel renderer originale (non sono una seconda riga di stato). Evitare matrici troncate dentro la traccia verticale stretta. La localizzazione generale resta F4G. Nessun nuovo algoritmo, proprietà pubblica, modifica a formati o soglie, scrittura sul modello o cambio di priorità host. Il testo completo in FormattedValue/FormattedDeviation, stato enum e metadata preesistente sono preservati; la diagnostica visiva Err/OF non rimpiazza la semantica host.

## Confronto riproducibile

Da estrazione nuova, su Windows con .NET 10:

```powershell
.\scripts\validate-m12f4c.cmd
.\scripts\capture-m12f4c.cmd
```

Il primo launcher pulisce e ricompila la solution (anche la demo), quindi esegue le classi mirate. Il secondo esegue `--render-m12f4c` con le vere istanze Avalonia. Il file demo `ClassicGaugeThemes.axaml` conserva **esattamente** i tre ControlTheme F4B, con sola chiave cambiata e contenitore ResourceDictionary per confronto; non entra nella libreria/NuGet. Colonna sinistra Classic F4B, destra Industrial90 F4C, stessi dati, stesse dimensioni DIP, stessi modelli e risorse globali. Il renderer verifica l'identità delle dimensioni e che il dial a segmenti sia presente solo nella colonna F4C. 4 configurazioni × 4 tavole × 3 DPI (96/144/192) = 48 PNG per run. Ricevuti i 48 PNG del primo F4C, non ancora prodotti quelli R3/R4. Output e CSV in `artifacts/m12f4c-gauge-comparison/<run>/`. Le tavole sono raster effettivi Avalonia: DPI bitmap non equivale al RenderScaling del monitor. Verificare anche la demo reale a 100/150/200% Windows; dopo il feedback del 14/12 controllare in particolare margine superiore del DeviationGauge, leggibilità dell'unità interna e assenza di sovrapposizioni nel LinearGauge verticale. Le catture storiche non si sostituiscono automaticamente.

Scenari: normale, cautela, warning, fuori scala, zero, negativo, assente con valore conservato, NaN, scala invalida, overflow del display, 8 decimali, zero arrotondato. Per DeviationGauge setpoint=10 e deadband=1; il valore richiesto è lo scostamento grezzo. In demo verificare anche scala asimmetrica, zero fuori scala, ShowScale, unità lunghe, cambio configurazione e valori limite; controlli protetti RadialGauge (valore interno) e IndustrialDiagram non toccati. I test verificano adattatore, capienza, stati, binding dei quattro template, assenza/recupero, geometria e regressioni dei renderer dipendenti. Nessuna prova screenshot inventata o esito runtime attribuito. Il 14/12 l’utente ha autorizzato il rinvio della revisione grafica e la prosecuzione con [F4D](M12F4D_RADIAL_READOUT.md). Le verifiche F4C restano aperte.

## R3 — Correzione del percorso unità e isolamento geometrico

In R2 il binding Unit non garantiva la presenza dell’etichetta: SevenSegmentModel.Create riconosce il suffisso solo quando incluso nel testo numerico, mentre l’adattatore gauge lo rimuove intenzionalmente. R3 conserva l’unità nel frame dei soli gauge anche per ----, Err e OF; la misura include lo spazio della sigla, senza modificare il parsing condiviso né il modello. La finestra si adatta alla colonna, senza minimi locali che la facciano debordare; la sigla conserva il tooltip completo.

DeviationGauge: header a due colonne, margine superiore 4 DIP, padding verticale 3 DIP, separazione 7 DIP dalla barra; resta la barra da 56 DIP. LinearGauge verticale: titolo e finestra su righe distinte, 8 DIP fra header e meter; clipping dei contenitori meter/track e del ProgressBar, minimi del ProgressBar azzerati. Orizzontale: separazione 4 DIP e padding verticale del bezel ridotto a 2 DIP per rispettare gli 84 DIP minimi; traccia da 22 DIP invariata. Sono scelte di layout da verificare visivamente, non approvazioni.

Otto nuovi casi di test sui quattro layout, a dimensioni minime e di cattura, precisione 8/2 decimali: rettangoli nello stesso sistema di coordinate, margini, isolamento e clipping, unità effettiva del frame (non solo binding), rimozione/ripristino; rafforzate le regressioni esistenti per unità in tutti gli stati e display autonomo. Nuove catture della grafica R3 da produrre con il launcher R4; non basta il PASS automatico.

### Evidenza originale del feedback

Il pacchetto di catture ricevuto dopo F4C iniziale contiene 48 PNG, captures.csv e README.txt. Sono conservate soltanto le due tavole originali citate nel feedback, senza ricampionamento, nella cartella `docs/evidence/M12F4C/`: [DeviationGauge-p1-144dpi.png](evidence/M12F4C/DeviationGauge-p1-144dpi.png), [LinearGaugeVertical-p1-144dpi.png](evidence/M12F4C/LinearGaugeVertical-p1-144dpi.png). Non sono prove della correzione R2/R3.

Archivio sorgente `20261214-163259-e9ab6e34c5d1497884f4f73d8428d5ee.zip`, SHA-256 `09621431f449a185386e6b94b796c4213fe5739a1984aab91397802069244ed6`. CRC verificato; le due immagini sono identiche ai membri originali.

## R4 — Diagnostica del confronto, senza modifiche grafiche

La demo esporta la stessa matrice di 48 PNG (4 layout × 4 tavole × 3 DPI), con intestazione R4 per distinguere il nuovo run. Il template produttivo, il renderer e i test R3 sono identici byte per byte. Oltre a `captures.csv` e `README.txt`, il run completo produce:

- `geometry.csv`: 48 righe (4 configurazioni × 12 scenari, una per gauge corrente prima del rendering alle tre risoluzioni). Rettangoli `x;y;width;height` in DIP relativi al controllo, non in pixel: titolo, incasso, dial, stato matrice, meter, track, ProgressBar visibile e barra di deviazione, quando applicabili. Colonne di clipping, testo/unità ottenuti dal binding e segnalazioni `layout_flags` (soglie del contratto R3, tolleranza 0,5 DIP). Le celle vuote indicano parti assenti/non applicabili; i bounds di un ProgressBar nascosto non sono usati come geometria visibile.
- `summary.txt`: revisione, conteggio PNG e righe, numero di scenari con almeno una segnalazione, SHA-256 delle assembly della libreria e demo effettivamente caricate, `visual_approval=NOT_EVALUATED`.
- `SHA256SUMS.txt`: 52 hash (48 PNG + 4 file di report), escluso il manifest. La presenza del manifest e la verifica completa degli hash identificano un run completato; un'eccezione durante l'export può lasciare file parziali senza manifest valido.

Il report segnala possibili difetti del layout senza interrompere l'export delle tavole per una segnalazione geometrica. `NONE` significa soltanto nessuna anomalia rilevata dalle condizioni del report; non certifica pixel, contrasto, visibilità effettiva dei glifi/unità o correttezza del rendering. Le regressioni R3 restano obbligatorie e verificano anche il frame dell'unità, distinto dal binding rilevato dalla demo. Nessun nuovo caso xUnit. Allegare l'intera cartella del run R4 (53 file attesi) per correlare PNG, report e provenienza. SDK assente nell'ambiente di preparazione, nessun run R4 eseguito.
