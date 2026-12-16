# M11A — IndustrialKnob

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


**Stato corrente M11A5C:** Il 13/12/2026 l’utente conferma per M11A5C: «Test passati e validato.» Gate automatico cumulativo M10/M11 superato secondo conferma utente; log finali, conteggio effettivo, hash del manifest locale post-cattura e PNG IndustrialKnob non trasmessi. Non attribuire al run finale numeri del run A5B. Collaudo visivo, benchmark e approvazione della release stabile restano aperti. Vedi [registro](M11_VALIDATION_RECORD.md). I risultati non eseguiti citati nelle sezioni A1–A5 sono storici.

Proposta approvata per prosecuzione il 13/12/2026. Nuovo controllo indipendente,
ispirato funzionalmente a [QtIndustrialWidgets IndustrialKnob](https://github.com/paolosereno/QtIndustrialWidgets/blob/main/docs/widgets.md#industrialknob),
con implementazione originale C#/Avalonia e stile Industrial90. Il controllo
`RotaryKnob` esistente, il suo renderer, le sue API e le sue demo restano invariati.

## M11A1 — contratto e geometria (modello interno implementato)

| Aspetto | Contratto |
|---|---|
| Scala | Valori double; estremi finiti, span positivo e finito |
| Rotazione | 0° in alto, positivo orario; origine −135°, arco 270° predefiniti |
| Configurazione | Origine −180°…180°, arco 30°…330°, verso orario/antiorario |
| Fine corsa | Saturazione del solo gesto, nessun rollover e nessun accumulo oltre il limite |
| Continuo | Posizione frazionaria non quantizzata |
| Discreto | 2…1001 posizioni equidistanti, estremi inclusi, distinte in double; pareggio verso il valore maggiore |
| Tacche grafiche | Indipendenti dalle posizioni; densità e formattazione in A2 |
| Feedback | Valore acquisito non quantizzato; fuori scala senza angolo rappresentabile |
| Movimento | Delta angolare relativo nel ramo −180°…180°; mezzo giro ambiguo ignorato |
| Zona centrale | Nessun angolo utile; rientro riancorato senza salto |
| Anteprima | Accumulatore non quantizzato; il gesto non scrive il feedback |
| Fine gesto | Candidato una sola volta, solo contesto identico e autorizzazione corrente |

Il modello è interno per non congelare API pubbliche prima della composizione
A2–A4. I detent discreti sono precomputati e immutabili; l'aggancio usa la ricerca
binaria e confronta i due adiacenti. Il valore applicativo può essere tra due
scatti: resta esattamente quello acquisito fino a un movimento dell'operatore. L'aggancio iniziale non può produrre una richiesta opposta allo spostamento netto dal valore acquisito.
Il formato numerico non determina la precisione del comando. Un arco di 360°
non è previsto perché questo modello rappresenta un potenziometro con fine corsa,
non un encoder incrementale infinito.

`KnobRotationGesture.Finish` restituisce un candidato, non emette un evento:
la futura integrazione deve annullare il gesto su perdita di capture/focus,
interlock, cambio di contesto o feedback e rivalidare limiti, abilitazione e
binding subito prima di qualunque emissione. L'identità dei due modelli deve
rimanere stabile durante il gesto. Il controllo non deve scrivere feedback PV.

## Roadmap

| Fase | Contenuto | Stato |
|---|---|---|
| A1 | Geometria, scala continua/discreta, accumulatore relativo | Implementato; 41 casi xUnit predisposti |
| A2 | Tre finiture: zigrinata (default), metallica, a presa; scala, tacche, display e corona facoltativi | Implementato; 16 casi xUnit predisposti |
| A3 | Mouse, rotella, tastiera, fine/grosso, anteprima, richieste e SET opzionale | Implementato; test predisposti |
| A4 | SP/PV distinti, qualità, limiti operatore, interlock, accessibilità | Implementato; 24 casi xUnit predisposti |
| A5 | Headless, consumer, catalogo, demo, screenshot effettivi e gate | Gate superato secondo conferma utente; manuale aperto |

A1 non aggiungeva ancora il controllo; A2 lo rende disponibile in XAML con
tema e sei anteprime passive. Il catalogo fotografico resta quello M10 fino ad A5.
A3/A4 devono seguire i contratti di `IndustrialSlider` e `OperatorCommand`,
senza introdurre autorizzazioni implicite. Nessuna comunicazione PLC nella libreria.

## M11A2 — composizione grafica

```xml
<industrial:IndustrialKnob Title="SPEED SETPOINT" Minimum="0" Maximum="100"
    Value="65" Unit="%" KnobStyle="Knurled" Sweep="270"
    MajorDivisions="5" MinorDivisions="5" ShowRing="True" />
```

| Proprietà | Default / contratto |
|---|---|
| `KnobStyle` | `Knurled`, alternative `Metal`, `Grip` |
| `MajorDivisions` | 5 intervalli, 1–12 |
| `MinorDivisions` | 5 suddivisioni per intervallo principale, 1–10 |
| `ShowScaleLabels`, `ShowRing`, `ShowDisplay` | true, indipendenti |
| `Digits`, `DecimalPlaces` | 6 caratteri (segno e punto inclusi), 1 decimale; range 1–16 e 0–8 |
| `Value` | double acquisito, mai saturato o quantizzato in A2 |

Il tema usa un solo renderer IndustrialKnobDial con tre finiture. La corona
verde ha 4–48 segmenti in funzione dell'arco, nessuna soglia di allarme implicita.
I segni degli scatti sono ambra e diradati quando troppo fitti, senza modificare
le posizioni logiche. Le etichette sovrapposte sono omesse dando priorità agli
estremi; G6 (G17 se gli estremi coincidono in G6). La scala esatta resta nel
metadato di accessibilità. La geometria quadrata 260 DIP si adatta allo spazio.

Il numero usa SevenSegmentDial; gli errori usano LedMatrixDial con il font
5×7 originale. Fuori scala: numero originale se rappresentabile, nessuna
posizione inventata, corona spenta e croce ambra. Scala invalida: nessuna scala
o posizione; `SCALE ERROR`. Non finito: `NO DATA`. Overflow solo del display:
`OVERFLOW` senza alterare la posizione valida. Nascondere il display non
nasconde lo stato diagnostico testuale. Nessun comando, focus o gestione gesti.
Il frame `IndustrialKnobPresentation` è un dettaglio del template. A3 dovrà
mantenere identità di scala/geometria stabile per la durata del gesto e annullare
l'anteprima se il contesto cambia, non usare l'identità di un frame ridisegnato.

Sei anteprime nella pagina Operator Controls / Sliders & knob, senza nuovi Tag
di cattura: zigrinata, metallica antioraria senza corona, a presa discreta senza
display, fuori scala, scala invalida e overflow. Screenshot storici invariati;
la cattura reale e il catalogo completo sono rinviati ad A5. Test predisposti
per modello di presentazione, tema e aggiornamenti Headless, non eseguiti.

## M11A2B — separazione del display (revisione estetica richiesta)

Il display numerico deve essere un modulo rettangolare autonomo, centrato sotto
la manopola, mai attaccato al cerchio o alle etichette della scala. Il template
mantiene 20 DIP di distanza tra l'intera area del dial e la cornice del display
(5 DIP di spacing + 15 DIP di margine superiore). Cornice 184 × 40 DIP,
angoli di raggio 2 DIP; unità e diagnostica testuale restano sotto. Il dial
conserva la sua area di riferimento da 260 DIP. La regola vale per tutte le
finiture e anche per l'arco di 330°. Quando ShowDisplay è falso la cornice e il
relativo margine non occupano spazio. Nessuna modifica alle proprietà pubbliche,
alla geometria o ai renderer condivisi. La demo SPEED SETPOINT usa un arco
330° centrato per il controllo visivo; tre casi Headless predisposti per
misurare separazione, centratura e visibilità. Collaudo effettivo ancora aperto.

## M11A3 — interazione e richieste

`IsCommandEnabled` è false per default. Quando true, il controllo può ricevere
focus e l'host può sottoscrivere `ValueRequested` (PreviousValue, Value, Origin).
Nessun gesto scrive direttamente `Value`: l'host decide se applicare la richiesta.
Non è un protocollo di conferma PLC e non esiste pending applicativo persistente.

| Comando | Comportamento |
|---|---|
| Mouse sinistro sul corpo della manopola | Cattura, delta angolare relativo; nessun salto al click |
| Trascinamento | Anteprima; zona centrale inattiva di 12/260 della dimensione dial; rientro riancorato |
| Rilascio | Richiesta unica oppure candidato in attesa di SET |
| Frecce | Incremento/decremento; commit sul rilascio del tasto iniziale |
| PageUp/PageDown o Shift+frecce | Incremento grossolano |
| Home/End | Estremi della scala |
| Rotella su controllo con focus | Un incremento per evento; Shift per grossolano |
| SET/Invio | Conferma del candidato se RequireSet=true |
| Esc | Annullamento senza richiesta |

Scala continua: SmallChange=1 e LargeChange=10, finiti e positivi, configurabili.
Scala discreta: frecce/rotella avanzano di uno scatto, grossolano fino a dieci;
la quantizzazione e gli estremi restano quelli A1. La posizione ruota in anteprima
con puntatore e corona ambra (non allarme), mentre il display numerico separato
A2B continua a mostrare il valore acquisito. Il candidato in formato round-trip G è etichettato
PREVIEW in una sezione operatore autonoma, sotto display e diagnostica. Al rilascio
immediato o dopo SET l'anteprima viene rimossa; un nuovo feedback aggiorna Value.
Perdita di focus/capture, rimozione, disabilitazione, cambi di valore, scala,
geometria o configurazione annullano il candidato. SET non acquisisce focus;
Invio è equivalente da tastiera. Il rilascio dopo cambio di contesto non emette
una richiesta; la validazione è ripetuta dopo le notifiche sincrone. Una richiesta
ricorsiva durante l'emissione è bloccata. `TryRequestValue` richiede un valore
esatto valido (nessuno snap implicito); `TryConfirm` e `CancelOperatorEdit`
operano sul candidato locale. Metodi e binding sul thread UI.

La demo abilita SET su SPEED SETPOINT, rilascio diretto su VOLTAGE REFERENCE e
scatti su DISCRETE SELECTOR; l'host simulato può ignorare la richiesta. Nessuna
nuova cattura effettiva. A4 resta necessario per PV indipendente, qualità,
limiti e interlock; non usare A3 come autorizzazione di impianto.

## Evidenze e accettazione

A3: `python tests/reference/check-knob-step-reference.py` confronta 10.000 passi
direzionali a scatti con scansione esaustiva. Rieseguite anche le 22.000
verifiche A1. I 25 nuovi casi xUnit (inclusi 3 Headless) sono predisposti, non
eseguiti. Verifica statica dei 18 TemplateBinding e dei 10 XML; la cattura
reale e il collaudo grafico restano aperti. Il test statico A2 sulla mancanza
di pulsanti è aggiornato per verificare l’unico SET opt-in, mantenendo le
asserzioni precedenti sul comportamento passivo di default e layout A2B.

`python tests/reference/check-knob-model-reference.py`: confronto indipendente di 10.000
delta angolari, 10.000 agganci discreti e 2.000 casi di fine corsa/inversione.
Non esegue il codice C#. I 41 casi xUnit sono predisposti, non eseguiti in assenza
SDK .NET. Al momento di A1 M10G4–G6 rimanevano aperti: conservare il pacchetto documentale M10G2/G3
come baseline separata, non promuovere o pubblicare una release.


## M11A4 — feedback indipendente e autorizzazioni

```xml
<industrial:IndustrialKnob Title="SPEED SETPOINT" Minimum="0" Maximum="100"
    Value="65" ValueQuality="Good" Unit="%" IsCommandEnabled="True" RequireSet="True"
    ShowFeedback="True" FeedbackValue="58.4" FeedbackQuality="Good"
    OperatorMinimum="10" OperatorMaximum="90" IsInterlocked="False" />
```

- `Value` è SP confermato; `FeedbackValue` è PV indipendente nullable. Entrambi
  sono di proprietà dell'host. `ShowFeedback` opt-in mostra marker triangolare
  azzurro e display PV separato da quello SP (anche se ShowDisplay=false).
  Il primo display mantiene 20 DIP dalla zona dial, 184 × 40 DIP centrati.
  Le due cornici hanno lo stesso formato; SP verde, PV azzurro. Il marker PV
  è ambra con qualità incerta, non è un indicatore d'allarme. Il numero e lo
  stato testuale esplicitano la qualità; nessuna posizione per dato non valido.
- `ValueQuality` e `FeedbackQuality` default Good. Uncertain resta leggibile
  se finito, con stato UNCERTAIN e marker/puntatore ambra; Bad -> BAD DATA,
  Unavailable o non finito -> NO DATA (Bad ha precedenza su dato mancante).
  Fuori scala conserva il numero se rappresentabile, senza angolo. Overflow
  del display non invalida l'angolo. PV e SP condividono la scala ingegneristica,
  ma non vengono quantizzati ai detent. PV non modifica né autorizza SP.
- I limiti `OperatorMinimum` e `OperatorMaximum` sono inclusivi, nullable,
  default estremi ingegneristici. Devono essere finiti, ordinati e interni
  alla scala. In discreto si intersecano con le posizioni originali, senza
  spostare i detent; un intervallo privo di scatti blocca i comandi. Anche
  un singolo valore/scatto è ammesso. Il valore acquisito fuori dai soli
  limiti operatore rimane visibile, senza saturazione; una richiesta verso
  l'intervallo autorizzato è consentita. Home/End e passi usano gli estremi
  autorizzati; se il valore è esterno, il passo verso l'intervallo raggiunge
  il primo estremo lecito. TryRequestValue rifiuta i target esterni senza
  modificarli. Il trascinamento può mostrare un candidato esterno con
  OUTSIDE OPERATOR LIMITS, ma al rilascio annulla invece di inviare.
- `IsInterlocked` è false per default. Se true mostra INTERLOCKED e
  `InterlockReason`, blocca ogni percorso di comando e annulla l'anteprima.
  Qualità SP non Good, variazioni di limiti o interlock invalidano il gesto
  anche durante le notifiche sincrone; PV, qualità PV e ShowFeedback non
  annullano il gesto (salvo effetti esterni, es. perdita di focus). La
  valutazione prima dell'evento resta ripetuta; non è una barriera di
  sicurezza d'impianto. L'host deve validare e comandare autonomamente.
- Nessun timer o simulatore interno. La demo aggiorna PV/qualità/interlock
  solo tramite comandi esterni. Metadata di accessibilità includono SP, PV,
  limiti, qualità e interlock; non deducono qualità dal colore.

Verifica indipendente: `python tests/reference/check-knob-limits-reference.py`
(10.000 confronti ricerca binaria / scansione completa), più 32.000 A1/A3
rieseguiti. I 24 nuovi casi xUnit, inclusi due Headless, sono predisposti,
non eseguiti. Il test statico A2 verifica ora due coppie di renderer e il
pannello PV opt-in, preservando il contratto SET e il layout A2B.
A5: gate cumulativo, verifica visiva e catalogo fotografico reale. M10G
rimane aperto sulla baseline M10G2/G3 separata; niente pubblicazione.


## M11A5 — consolidamento e procedura corrente (Windows)

Baseline: A4, 331 hash; nessuna modifica al codice runtime della libreria o al tema.
Il test `StableReleaseContractTests.ReadmeDisplaysCompleteScreenshotCatalog` richiede
un Tag e un PNG con link README per ogni controllo. A4 mancava del Tag IndustrialKnob:
A5 lo registra sul pannello dei sei esempi, senza attenuare il test. Il PNG non
viene simulato. Il catalogo ha 44 target + Catalog.png (45 PNG attesi); 44 PNG
precedenti conservati. Quattro casi aggiuntivi predisposti: copertura del Tag,
layout PV senza SP, feedback durante gesto con/senza interlock.

**A5B — correzione del blocco di cattura del 13/12/2026:** `Get-FileHash` non disponibile sul sistema utente. Cattura e gate condividono ora `scripts/file-sha256.ps1`, che calcola SHA-256 mediante API .NET su stream. Nessun controllo di integrità rimosso; il secondo errore (PNG mancante) era conseguente al primo. Il successivo raggiungimento dei test A5B ha superato quel blocco; A5C è riferito positivo.

**A5B — esito precedente:** esito riferito dall’utente il 13/12/2026, run `20261213-220454-7c9aa2de`: build Release 0 warning, 0 errori; 1.038 test, 1.033 superati, 5 falliti, 0 ignorati. Il gate è arrivato ai test (prerequisito catalogo e manifest superati); pack e consumer non eseguiti. PNG e log completi non ricevuti.

A5C serializza tutte le collection xUnit a livello assembly; non modifica le proprietà Avalonia in produzione. Per i due test di gesto la causa ipotizzata è la geometria misurata prima del ridimensionamento asincrono Headless (Avalonia 12.0.5). Dimensioni prima di Show, drain dispatcher/render prima delle coordinate, verifica focus e cattura; conserva il rilascio senza MouseMove e verifica un vero movimento prima di PV/interlock. Nessun test rimosso, nessuna asserzione funzionale attenuata. Il gate A5C successivo è riferito positivo dall’utente.

Riferimenti tecnici verificati: [HeadlessWindowImpl, Avalonia 12.0.5](https://github.com/AvaloniaUI/Avalonia/blob/12.0.5/src/Headless/Avalonia.Headless/HeadlessWindowImpl.cs) e [HeadlessWindowExtensions](https://github.com/AvaloniaUI/Avalonia/blob/12.0.5/src/Headless/Avalonia.Headless/HeadlessWindowExtensions.cs): il resize non-popup è postato al dispatcher e i metodi input drenano i job prima dell’iniezione. La correlazione con i due fallimenti era un’ipotesi diagnostica, non una dimostrazione causale.

**Procedura di riproduzione, non richiesta per il solo handoff:**

1. Estrarre lo ZIP A5C/HANDOFF in una directory nuova. SDK .NET 10, Windows desktop e accesso NuGet.
2. Eseguire `./scripts/capture-m11-catalog.cmd`. Il comando verifica il manifest,
   esegue il vero exporter Avalonia a 96 DPI, controlla il set dei 45 PNG e i loro
   header, conserva tutti i PNG e log in `artifacts/m11-catalog-capture/<run>/`.
   Importa solo IndustrialKnob.png, inserisce il link nel README e aggiorna il manifest
   dei file sorgenti tracciati. Non include bin/obj/artifacts nel manifest. Il risultato
   CAPTURED non equivale ad approvazione estetica. Non modificare sorgenti durante il comando.
3. Se la cattura passa, eseguire `./scripts/validate.cmd`. Il gate verifica il manifest,
   ne registra l'hash in `source-manifest.sha256`, quindi restore/build/test/pack/consumer.
   Evidenze: `artifacts/m10-package-validation/<run>/` (nome storico, gate cumulativo).
   Atteso `1.2.0-dev.1 VALIDATION PASSED`. Fermarsi al primo errore; inviare la cartella
   del run fallito. Non eseguire validate-m9.cmd separatamente.
4. Inviare IndustrialKnob.png e le due cartelle di evidenze; verificare i seguenti
   scenari nella demo effettiva. Poi completare M10_VALIDATION e M9_VALIDATION e benchmark.
   Nessuna release stabile senza approvazione. M10G2/G3 e RC2 sono archivi distinti.

| ID | Scenario manuale (tutti NOT RUN) | Atteso |
|---|---|---|
| K01 | Tre finiture, scala 330°, ridimensionamento e 100/150/200% DPI | Nessuna sovrapposizione; leggibilità; 20 DIP fra dial e primo display |
| K02 | Disattivare SP e/o PV; valore zero e overflow | Cornici indipendenti; spazio rimosso; numero e diagnostica coerenti |
| K03 | Trascinare e invertire vicino ai fine corsa | Nessun salto, rollover o accumulo oltre il limite |
| K04 | Passare dal centro, click senza movimento, attraversare ±180° | Nessun salto; click senza richiesta |
| K05 | Tastiera, Shift, rotella con/senza focus, Home/End | Passi corretti; nessuna modifica accidentale |
| K06 | SET, Invio, Esc; host applica/ignora | Candidato distinto; richiesta unica; feedback invariato se ignorata |
| K07 | Perdita focus/capture, rimozione, variazione SP/configurazione | Candidato annullato; nessun invio tardivo |
| K08 | Scatti discreti e limiti 1–3 | Scatti originali; nessun target esterno; limiti vuoti bloccano |
| K09 | Interlock durante gesto e prima di SET, poi revoca | Nessun comando; nuovo gesto necessario |
| K10 | Aggiornare PV, qualità PV e SP indipendenti | PV non annulla il gesto; SP non Good blocca; niente falso zero |
| K11 | Scala invalida, fuori scala, dati non finiti | Stato esplicito, nessuna posizione inventata |
| K12 | RotaryKnob storico, altri strumenti M9/M10, consumer | Nessuna regressione; catalogo e pacchetto completi |

**Stato:** gate A5C riferito positivo dall’utente. Restano da acquisire evidenze originali, verificare K01–K12 e completare benchmark e decisione release. SDK .NET e PowerShell indisponibili nell’ambiente di preparazione.
