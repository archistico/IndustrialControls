# Catalogo visuale e guida ai controlli

[← Progetto](../README.md) · [Installazione](PACKAGE_USAGE.md) · [API](PUBLIC_API.md) · [Mappa della demo](DEMO_CATALOG.md)

Questa pagina raccoglie gli esempi di utilizzo e tutte le 47 catture reali del catalogo, aggiornate il 15/12/2026 dalla demo M12F4G2A e ricevute dall’utente. Il README ne presenta una selezione di 15. Il CommandConfirmButton è già nella demo M13C1; la sua nuova cattura è in attesa di acquisizione. Scope Lab mostra l’acquisizione temporizzata. Provenienza e verifiche in [DEMO_CATALOG.md](DEMO_CATALOG.md); le immagini non sostituiscono il collaudo funzionale, il confronto multi-DPI o l’accettazione grafica completa.

## Lingua degli stati

Imposta la lingua dell’interfaccia prima di creare i controlli. La libreria cerca le diciture in `ReadoutStrings.it.resx` per le culture italiane e usa il catalogo inglese come riserva. Distribuisci anche `it/IndustrialControls.Avalonia.resources.dll`, incluso nel pacchetto NuGet.

```csharp
using System.Globalization;

CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("it-IT");
var start = new IndustrialControls.Avalonia.Controls.IlluminatedPushButton
{
    Content = "START", IsInterlocked = true, InterlockReason = "Porta aperta"
};
// StatusText = "INTERBLOCCO — Porta aperta"
```

Il controllo conserva contenuto, titoli, motivi espliciti, unità e messaggi dell’host. La lingua delle risorse è indipendente da `CurrentCulture`. Le letture che prevedono un formato numerico invariante, ad esempio `RotaryKnob.FormattedValue`, conservano il punto decimale. Cambiare lingua non aggiorna automaticamente le viste esistenti. I testi di stato vengono ricalcolati al successivo aggiornamento del controllo e i motivi di interblocco predefiniti alla creazione. Ricrea la vista per applicare la nuova lingua a tutti i valori iniziali.

| Dicitura | Significato |
|---|---|
| ATTIVO / ACK | Condizione attiva già riconosciuta |
| RIENTR. NO ACK | Condizione rientrata, riconoscimento ancora richiesto |
| PRONTO RESET | Allarme rientrato e riconosciuto, memoria da ripristinare |
| NON DISP. | Stato o dato non disponibile |
| BUONA, INCERTA, SCADENTE | Qualità del segnale |
| SOTTO CAMPO, SOPRA CAMPO | Misura al di fuori dei limiti del campo |
| INTERBLOCCO | Comando inibito per il motivo indicato |

Il catalogo traduce le diciture generate da `ReadoutStrings`. Alcuni comandi dei template, descrizioni accessibili, testi disegnati e schermate demo sono ancora in inglese. L’[inventario](M12F4G_TEXT_INVENTORY.md) indica dove verificarli. Le matrici mantengono le diciture inglesi se la traduzione supera le celle disponibili o richiede glifi assenti.

## Anteprima del catalogo

Scegli una famiglia nella prima riga della demo e un gruppo di esempi nella seconda.
Ogni gruppo ha il proprio scorrimento. Per confrontare i tre profili di serbatoio
e gli stati del segnale, apri **Gauges → Tanks**.

![La demo nella pagina Tanks con serbatoi circolari, verticali e orizzontali](../screenshot/controls/Catalog.png)

I collegamenti portano allo screenshot e alla descrizione di ciascun controllo.

| Famiglia nella demo | Controlli |
| --- | --- |
| Diagram | [IndustrialDiagram](#industrialdiagram) |
| Foundation | [IndustrialPanel](#industrialpanel) · [InstrumentBezel](#instrumentbezel) · [EngravedLabel](#engravedlabel) |
| Lamps & LED | [IndustrialLamp](#industriallamp) · [IlluminatedPushButton](#illuminatedpushbutton) · [LedMatrixDisplay](#ledmatrixdisplay) · [LedMarqueeDisplay](#ledmarqueedisplay) · [SevenSegmentDisplay](#sevensegmentdisplay) · [CounterDisplay](#counterdisplay) |
| Diagnostics | [BitFieldIndicator](#bitfieldindicator) · [PermissivePanel](#permissivepanel) · [PidFaceplate](#pidfaceplate) · [CrtTerminal](#crtterminal) |
| Gauges | [RadialGauge](#radialgauge) · [LinearGauge](#lineargauge) · [DigitalGauge](#digitalgauge) · [DeviationGauge](#deviationgauge) · [TankDisplay](#tankdisplay) · [ValveIndicator](#valveindicator) · [LevelMeter](#levelmeter) |
| Operator Controls | [IndustrialSlider](#industrialslider) · [RotaryKnob](#rotaryknob) · [IndustrialKnob](#industrialknob) · [SelectorSwitch](#selectorswitch) · [IndustrialToggleSwitch](#industrialtoggleswitch) · [IndustrialRockerSwitch](#industrialrockerswitch) · [SpringReturnSwitch](#springreturnswitch) · [InterlockIndicator](#interlockindicator) · [IndustrialSwitch](#industrialswitch) · [ThumbwheelSwitch](#thumbwheelswitch) · [CommandConfirmButton](#commandconfirmbutton) |
| Trends & Screens | [IndustrialScreen](#industrialscreen) · [TrendChart](#trendchart) · [SignalQualityIndicator](#signalqualityindicator) · [OscilloscopeDisplay](#oscilloscopedisplay) · [StripChartRecorder](#stripchartrecorder) · [StateTimeline](#statetimeline) · [AnalysisChart](#analysischart) |
| Alarm Indicators | [AlarmIndicatorPanel](#alarmindicatorpanel) · [BacklitAlarmIndicator](#backlitalarmindicator) · [AlarmAnnunciatorPanel](#alarmannunciatorpanel) · [AlarmAnnunciator](#alarmannunciator) |
| Static & Release | [SafetyPlacard](#safetyplacard) · [BoltedDataPlate](#bolteddataplate) |

## Controlli disponibili

### IndustrialDiagram

Per l’elemento selezionato, la descrizione accessibile include gravità, riconoscimento e messaggio solo se la gravità è diversa da `None`.

![Sinottico di impianto con flussi e dettagli del componente selezionato](../screenshot/controls/IndustrialDiagram.png)

Il sinottico della demo mostra nodi, gruppi, flussi, testi e allarmi. Seleziona un
elemento per leggerne lo stato, usa Ctrl+rotella per lo zoom (rotella ordinaria per lo scroll del contenitore) e trascina lo sfondo
per spostare la vista. Il layout si può salvare in JSON.
[Guida al diagramma](PROCESS_DIAGRAM.md)

### Pannelli ed elementi statici

#### IndustrialPanel

![Pannelli piatti, in rilievo e incassati](../screenshot/controls/IndustrialPanel.png)

Contenitore principale per un gruppo funzionale.

Proprietà comuni:

```xml
<industrial:IndustrialPanel
    Header="CIRCUITO PRIMARIO"
    Subtitle="POMPE E COLLETTORI"
    Depth="Raised">
  <!-- contenuto -->
</industrial:IndustrialPanel>
```

`Depth` supporta le varianti `Flat`, `Raised` e `Recessed`.

#### InstrumentBezel

![Cornici per strumenti con letture elettroniche](../screenshot/controls/InstrumentBezel.png)

Cornice per uno strumento o un piccolo gruppo di indicatori.

```xml
<industrial:InstrumentBezel
    Title="PRESSIONE VAPORE"
    Unit="MPa"
    Shape="Rounded"
    ShowGlass="True">
  <industrial:DigitalGauge
      Minimum="0"
      Maximum="8"
      Value="6.85"
      Unit="MPa" />
</industrial:InstrumentBezel>
```

#### EngravedLabel

![Targhette nere, rosse e in alluminio](../screenshot/controls/EngravedLabel.png)

Targhetta incisa per identificazione statica.

```xml
<industrial:EngravedLabel
    Text="CONTROLLO LOCALE"
    Variant="Aluminum"
    ShowFasteners="True" />
```

#### SafetyPlacard

![Cartelli di pericolo, avvertenza, cautela e informazione](../screenshot/controls/SafetyPlacard.png)

Cartello di sicurezza con livello e pittogramma.

```xml
<industrial:SafetyPlacard
    Level="Danger"
    Icon="ElectricalHazard"
    Title="PERICOLO"
    Text="ALTA TENSIONE. ISOLARE PRIMA DELL'ACCESSO." />
```

Livelli disponibili:

- `Information`
- `Notice`
- `Caution`
- `Warning`
- `Danger`

Icone disponibili:

- `Information`
- `Warning`
- `ElectricalHazard`
- `Radiation`
- `HotSurface`
- `Mandatory`

#### BoltedDataPlate

![Targhe dati e istruzioni di manovra](../screenshot/controls/BoltedDataPlate.png)

Targhetta dati con viti agli angoli e contenuto personalizzato.

```xml
<industrial:BoltedDataPlate
    Title="GENERATORE"
    Subtitle="DATI NOMINALI"
    Identifier="GEN-01"
    Material="Aluminum">

  <Grid ColumnDefinitions="*,Auto">
    <TextBlock Text="POTENZA NOMINALE" />
    <TextBlock Grid.Column="1"
               Text="10 MWe"
               FontWeight="Bold" />
  </Grid>
</industrial:BoltedDataPlate>
```

Materiali disponibili:

- `Aluminum`
- `Brass`
- `Black`
- `Red`

### Lampade e pulsanti

#### IndustrialLamp

![Spie rotonde e quadrate nei diversi stati](../screenshot/controls/IndustrialLamp.png)

Indicatore luminoso configurabile.

```xml
<industrial:IndustrialLamp
    Label="POMPA IN SERVIZIO"
    IsOn="{Binding IsPumpRunning}"
    LampColor="Green"
    Shape="Round" />
```

Forme disponibili:

- `Round`
- `Square`
- `Rectangular`
- `Capsule`

Gli stati possono essere spenti, accesi o lampeggianti.

#### IlluminatedPushButton

Durante l’interblocco, la variante compatta mostra `StatusText` nel tooltip. Un valore locale di `ToolTip.Tip` impostato dall’host ha precedenza. Per i pannelli touch si può visualizzare `StatusText` in un campo di stato esterno.

**Variante compatta · M19A3 anticipato, 17/12/2026.** Il modello standard resta quello storico. Usare `Classes="compact"` per il quadrato o `Classes="compact round"` per il cerchio. La ghiera R2 misura 56 DIP per lato di default, minimo 32. I valori espliciti restano invariati. Il bordo smussato e i tre rilievi scendono di 3 DIP insieme alla lente, coprendo il fianco del tasto. Ghiera e scritta restano fisse. La scritta esterna occupa spazio aggiuntivo. Evitare di vincolare l’intero controllo alle dimensioni della sola ghiera.

```xml
<industrial:IlluminatedPushButton x:Name="PumpButton"
    Classes="compact round" Content="POMPA" LabelPosition="Right"
    BezelSize="56" LampColor="Green" ActionMode="Toggle" />
```

```csharp
PumpButton.LabelPosition = Avalonia.Controls.Dock.Left;
```

`LabelPosition` è una StyledProperty di tipo Dock. Top è il valore iniziale. Right, Bottom e Left spostano Content rispettivamente a destra, sotto e a sinistra. Si può usare anche `LabelPosition="{Binding LatoScritta}"` con una proprietà Dock notificata. Il lato non ruota le lettere. La scritta fa parte dell’area cliccabile. La variante compatta mostra la sola didascalia principale. Titolo, testo secondario e stato restano disponibili nei metadati di accessibilità.

Con `IlluminateOnPress="True"` (default) la lente segnala la pressione consentita e la ritenuta in Toggle, oltre al segnale IsLampOn. Il rientro della calotta è indipendente dal segnale. Per rappresentare esclusivamente il feedback del processo usare `IlluminateOnPress="False"` e collegare IsLampOn all’host. Il feedback locale non implica conferma dell’impianto. Fault e Unavailable mantengono le indicazioni della lampada.

Prova visiva nella demo alla voce COMPACT PUSH BUTTONS. Verificare le quattro posizioni, le due forme, la pressione momentanea e la ritenuta, la stabilità del testo, lo stato interbloccato e il focus da tastiera a 100% e 150%.

[F4E](M12F4E_PUSHBUTTON_LENS.md): calotta illuminata e targhetta fissa; il PNG sottostante è storico e non attesta la nuova resa.

![Pulsanti luminosi momentanei e a ritenuta](../screenshot/controls/IlluminatedPushButton.png)

Pulsante con lampada integrata.

```xml
<industrial:IlluminatedPushButton
    Content="ARRESTO"
    SecondaryCaption="POMPA"
    LampColor="Red"
    IsLampOn="{Binding IsStopRequested}"
    ActionMode="Momentary"
    IsInterlocked="{Binding IsStopCommandInterlocked}"
    InterlockReason="COMANDO NON CONSENTITO"
    Command="{Binding StopPumpCommand}" />
```

`ActionMode` supporta il comportamento momentaneo o toggle.

Il pulsante espone inoltre:

- `IsInterlocked`;
- `InterlockReason`;
- `CanInvoke`;
- `StatusText`;
- `TryInvoke()`.

Quando è interbloccato non modifica lo stato toggle, non genera `Click` e non
esegue il comando associato. Il controllo è utilizzabile con tastiera e mostra
il cursore a mano.

### Display LED

#### LedMatrixDisplay

![Alfabeto, cifre e simboli a matrice di punti](../screenshot/controls/LedMatrixDisplay.png)

Display testuale con vero alfabeto matriciale 5×7: ogni LED è un cerchio vettoriale acceso o spento. Maiuscole, cifre, simboli ASCII e tecnici; `Font7x9` aggiunge una cornice di diodi spenti alla stessa matrice 5×7. Vedi [alfabeto Industrial90](LED_MATRIX_FONT.md).

```xml
<industrial:LedMatrixDisplay
    Text="SISTEMA PRONTO"
    LedColor="Green"
    MatrixSize="Font5x7" />
```

Il testo resta fermo se entra nella larghezza disponibile; altrimenti scorre su una sola riga, senza andare a capo. Lo stesso vale per le matrici integrate negli altri controlli, come `PidFaceplate`.

#### LedMarqueeDisplay

![Messaggio di allarme a scorrimento](../screenshot/controls/LedMarqueeDisplay.png)

Display testuale scorrevole.

```xml
<industrial:LedMarqueeDisplay
    Text="ALLARME PRESSIONE VAPORE — VERIFICARE IL CIRCUITO"
    LedColor="Red"
    IsRunning="True"
    AutoFitVisibleCharacters="True"
    ScrollIntervalMilliseconds="120" />
```

Con `AutoFitVisibleCharacters="True"` il numero di caratteri visibili viene
calcolato sullo spazio interno effettivo, in base ad altezza, larghezza, matrice e colonne di separazione.
Se cambia la capacità, il testo rientra da destra. A parità di capacità lo scorrimento prosegue dalla posizione corrente.

La sorgente completa dello scorrimento viene ricostruita soltanto quando
cambiano testo, capacità o pausa finale; ogni tick riutilizza la sorgente e il
buffer della finestra.

Proprietà utili:

- `VisibleCharacters`: capacità manuale usata quando l'adattamento automatico è
  disattivato;
- `AutoFitVisibleCharacters`: abilita l'adattamento alla matrice disponibile;
- `ScrollIntervalMilliseconds`: velocità di scorrimento;
- `EndPauseCharacters`: pausa fra una ripetizione e la successiva;
- `DisplayText`: porzione attualmente visualizzata.

#### SevenSegmentDisplay

![Cifre a sette segmenti con diverse geometrie e luminosità](../screenshot/controls/SevenSegmentDisplay.png)

Display numerico a sette barre vettoriali (M9B: test e stile approvati dall’utente il 13/12/2026, non release).
Il formato `Text` e le proprietà ereditate restano disponibili. Le cifre,
il segno e il punto sono geometrici; l'unità è testuale.

```xml
<industrial:SevenSegmentDisplay
    Value="{Binding TurbineSpeedRpm}"
    Digits="5"
    DecimalPlaces="0"
    ShowLeadingZeros="False"
    Unit="rpm"
    ShowInactiveSegments="True"
    SegmentThickness="0.18"
    SegmentSlant="0.10"
    LimitToDigits="False" />
```

`LimitToDigits` attiva la capienza del testo numerico formattato (segno e
punto inclusi); se superata, il display mostra `OF` senza cambiare `Value` o
`Text`. `Err` identifica NaN, infinito e sintassi non rappresentabile; un testo vuoto conserva il layer numerico vuoto. Il segno positivo esplicito ha una cella vettoriale dedicata. Per messaggi come STANDBY usare LedMatrixDisplay. `AccessibleReadout` conserva la diagnosi e il testo originale. Vedi [contratto e migrazione F4B](M12F4B_SEVEN_SEGMENT.md).

#### CounterDisplay

![Contatori a tamburi ed elettronici con esempi di overflow](../screenshot/controls/CounterDisplay.png)

La demo affianca il contaore a tamburi, il totale a 16 cifre e il parziale
azzerabile ai casi di errore, zero valido e dato assente.
[Formati e richiesta di azzeramento](M10_COUNTER_DISPLAY.md)

### Diagnostica

#### BitFieldIndicator

![Registri digitali con bit accesi, spenti e sconosciuti](../screenshot/controls/BitFieldIndicator.png)

Ogni lampada corrisponde a un bit. La croce ambra indica un bit di stato
sconosciuto. La demo include registri da 8, 16, 32 e 64 bit con diversi ordini di lettura.
[Ordine dei bit e maschere di validità](M10_BIT_FIELD.md)

#### PermissivePanel

![Condizioni di avviamento e di marcia della pompa](../screenshot/controls/PermissivePanel.png)

Le condizioni di avviamento e di marcia si possono filtrare mantenendo visibile
il riepilogo completo. La demo include un esempio senza osservazioni.
[Stati e filtri](M10_PERMISSIVE_PANEL.md)

#### PidFaceplate

PV e SP mostrano `ProcessUnit`, OUT mostra `OutputUnit`. Il display a sette segmenti disegna l’unità in piccolo in basso a destra, nello stesso colore delle cifre. Durante la diagnostica a matrice l’unità segue il colore del messaggio e occupa al massimo 36 DIP in basso a destra. I bordi delle tre finestre restano allineati. Il suggerimento mostra l’unità completa.

![Pannelli PID con segnali, storico e modi operativi](../screenshot/controls/PidFaceplate.png)

I cinque esempi mostrano i modi automatico, manuale e cascata, la qualità
indipendente dei segnali e il caso senza dati. Su TIC-102 puoi simulare la
risposta dell'host e visualizzare storico e condizioni di marcia.
[Comandi e feedback](M10_PID_FACEPLATE.md)

### Annunciatori di allarme

#### AlarmAnnunciator

![Annunciatore di bassa pressione del vapore](../screenshot/controls/AlarmAnnunciator.png)

La versione standard mostra la priorità lungo tutto il bordo interno sinistro, la spia e lo stato testuale. Per un quadro sintetico usare `Classes="compact"`. Rimangono visibili etichetta e spia. La spia è a destra per impostazione predefinita. Con `Classes="compact lamp-left"` precede il testo. Lo stato è disponibile nel suggerimento al passaggio del mouse e nei metadati di accessibilità. La classe lascia invariati lampeggio, riconoscimento e memoria. Usare la versione standard dove occorre distinguere a colpo d’occhio le diverse fasi.

```xml
<industrial:AlarmAnnunciator Classes="compact"
    Text="PRESSIONE OLIO BASSA" Priority="Critical"
    IsActive="{Binding IsOilPressureAlarm}"
    IsAcknowledged="{Binding IsOilPressureAlarmAcknowledged}" />
```

Esempio standard

```xml
<industrial:AlarmAnnunciator
    Text="PRESSIONE OLIO BASSA"
    Priority="Critical"
    IsActive="{Binding IsOilPressureAlarm}"
    IsAcknowledged="{Binding IsOilPressureAlarmAcknowledged}" />
```

Le quattro priorità usano gli stessi colori negli annunciatori e nel
[sinottico](PROCESS_DIAGRAM.md). `Advisory` è blu, `Caution` giallo,
`Warning` ambra e `Critical` rosso. Nel sinottico anche il contorno
del simbolo distingue la priorità.

La proprietà `PriorityColor` espone il colore logico come valore `Color`,
utilizzabile anche nei test senza accedere al brush grafico.

#### AlarmAnnunciatorPanel

![Pannello di annunciatori con spie circolari](../screenshot/controls/AlarmAnnunciatorPanel.png)

Raggruppa gli annunciatori in una griglia. `Columns` imposta il numero di
colonne da 1 a 12 e può essere modificato anche a runtime.

```xml
<industrial:AlarmAnnunciatorPanel Columns="3">
  <industrial:AlarmAnnunciator
      Text="PRESSIONE VAPORE BASSA"
      Priority="Warning" />
  <industrial:AlarmAnnunciator
      Text="VUOTO CONDENSATORE BASSO"
      Priority="Critical" />
</industrial:AlarmAnnunciatorPanel>
```

#### BacklitAlarmIndicator

![Allarme retroilluminato di bassa pressione](../screenshot/controls/BacklitAlarmIndicator.png)

Annunciatore retroilluminato con sequenza completa:

- nuovo allarme;
- riconoscimento;
- rientro della condizione;
- memoria latched;
- reset.

```xml
<industrial:BacklitAlarmIndicator
    AlarmId="STEAM_LOW"
    Text="VAPORE PRINCIPALE"
    SecondaryText="PRESSIONE BASSA"
    Priority="Warning"
    IsLatched="True" />
```

Metodi principali:

```csharp
indicator.Activate();
indicator.Acknowledge();
indicator.ClearCondition();
indicator.Reset();
```

L'annunciatore legacy `AlarmAnnunciator` applica la stessa regola di memoria:
un allarme transitorio con `IsLatched="True"` resta visibile dopo il rientro
finché non viene riconosciuto e ripristinato.
Se si disattiva `IsLatched` dopo il rientro, un allarme già riconosciuto
si cancella subito. Un allarme ancora da riconoscere resta visibile fino
all’ACK e si cancella senza richiedere un ulteriore reset.

**Gestione da parte dell’host (M21A1–A2)**

Per ripristinare un allarme già rientrato e ancora da riconoscere dopo una
riconnessione, assegna direttamente l’istantanea ricevuta. L’esempio vale
anche per `AlarmAnnunciator`.

```csharp
var returned = new AlarmSnapshot(
    AlarmId: "STEAM_LOW", OccurrenceId: 42, Revision: 3,
    OccurredAt: DateTimeOffset.Parse("2026-12-22T09:00:00+01:00"),
    Priority: AlarmPriority.Warning, Message: "PRESSIONE BASSA",
    IsActive: false, HasLatchedAlarm: true, IsAcknowledged: false,
    CanAcknowledge: true, CanReset: false);
indicator.HostSnapshot = returned;
```

Collega `ActionRequested` al gestore dell’host. Prima di applicare un ACK
o un reset verifica ID, occorrenza, revisione e autorizzazioni. Pubblica
una nuova revisione per confermare il risultato. Una risposta per
l’occorrenza 42 sarà ignorata dopo l’arrivo della 43.
Per spegnere la spia, invia lo stato senza attività né memoria.
`HostSnapshot = null` riattiva invece la gestione autonoma.
Vedi il [contratto pubblico](PUBLIC_API.md#alarmannunciator).

#### AlarmIndicatorPanel

![Quadro di allarmi con sei segnalazioni](../screenshot/controls/AlarmIndicatorPanel.png)

Pannello per annunciatori retroilluminati.

```xml
<industrial:AlarmIndicatorPanel
    x:Name="AlarmPanel"
    Title="ALLARMI IMPIANTO"
    Columns="3">

  <industrial:AlarmIndicatorPanel.Indicators>
    <industrial:BacklitAlarmIndicator
        AlarmId="STEAM_LOW"
        Text="VAPORE PRINCIPALE"
        SecondaryText="PRESSIONE BASSA" />

    <industrial:BacklitAlarmIndicator
        AlarmId="PUMP_TRIP"
        Text="POMPA PRIMARIA"
        SecondaryText="SCATTO" />
  </industrial:AlarmIndicatorPanel.Indicators>
</industrial:AlarmIndicatorPanel>
```

Gestione collettiva:

```csharp
AlarmPanel.Activate("STEAM_LOW");
AlarmPanel.AcknowledgeAll();
AlarmPanel.ClearAllConditions();
AlarmPanel.ResetAll();
```

In modalità autonoma `AcknowledgeAll()` conta i nuovi riconoscimenti.
Per gli indicatori gestiti dall’host, `AcknowledgeAll()` e `ResetAll()`
contano le richieste inviate. La conferma arriva con l’istantanea successiva.

Contatori osservabili disponibili:

```csharp
AlarmPanel.ActiveConditionCount;
AlarmPanel.LatchedAlarmCount;
AlarmPanel.UnacknowledgedCount;
```

I tre contatori sono `DirectProperty<int>` e notificano automaticamente i
binding quando cambia lo stato di un indicatore o la raccolta viene modificata.

### Gauge

M12F4C: [confronto in validazione](M12F4C_GAUGE_COMPARISON.md) di DigitalGauge, LinearGauge e DeviationGauge. [F4D](M12F4D_RADIAL_READOUT.md): solo lettura radiale esterna. Le catture sotto sono aggiornate a M12F4G2A; i confronti storici dei dossier rimangono separati e i gate visivi specifici restano aperti.

Tutti i gauge condividono le proprietà:

- `Minimum`
- `Maximum`
- `Value`
- `Title`
- `Unit`
- `DecimalPlaces`
- `CautionLow`
- `CautionHigh`
- `WarningLow`
- `WarningHigh`
- `IsAvailable`

Stati calcolati:

- `Normal`
- `Caution`
- `Warning`
- `OutOfRange`
- `Unavailable`

#### RadialGauge

![Quadranti analogici con bande operative](../screenshot/controls/RadialGauge.png)

![Quadranti compatti da 80, 100 e 130 DIP](../screenshot/controls/RadialGaugeDial.png)

```xml
<industrial:RadialGauge
    Title="PRESSIONE VAPORE"
    Minimum="0"
    Maximum="8"
    Value="{Binding SteamPressureMPa}"
    Unit="MPa"
    MajorTickCount="9"
    MinorTicksPerInterval="4"
    CautionHigh="7.2"
    WarningHigh="7.6" />
```

#### LinearGauge

![Indicatori lineari di portata e apertura](../screenshot/controls/LinearGauge.png)

```xml
<industrial:LinearGauge
    Title="PORTATA ACQUA DI ALIMENTAZIONE"
    Minimum="0"
    Maximum="25"
    Value="{Binding FeedwaterFlow}"
    Unit="kg/s"
    CautionHigh="21"
    WarningHigh="24" />
```

#### DigitalGauge

![Lettura digitale della frequenza di rete](../screenshot/controls/DigitalGauge.png)

```xml
<industrial:DigitalGauge
    Title="FREQUENZA RETE"
    Minimum="47"
    Maximum="53"
    Value="{Binding GridFrequencyHz}"
    Unit="Hz"
    DecimalPlaces="2"
    CautionLow="49.5"
    CautionHigh="50.5"
    WarningLow="48.5"
    WarningHigh="51.5" />
```

#### DeviationGauge

![Scostamento del carico dal setpoint](../screenshot/controls/DeviationGauge.png)

Mostra la differenza rispetto a un valore di riferimento.

`Minimum`, `Maximum` e le soglie vengono applicati alla deviazione
`Value - Setpoint`, non al valore di processo assoluto. `Deadband` centra
l'indicatore quando lo scostamento è sufficientemente piccolo, mentre
`Deviation` continua a conservare il valore fisico non filtrato. M12A5: la barra parte dallo zero reale della scala e si estende verso la deviazione effettiva; deadband visibile e freccia di fuori scala. Se lo zero non appartiene alla scala, il dial mostra ZERO OUTSIDE SCALE senza inventare un riferimento. Il PNG sopra precede M12A5; collaudo visivo pendente.

```xml
<industrial:DeviationGauge
    Title="ERRORE DI POTENZA"
    Minimum="-5"
    Maximum="5"
    Value="{Binding ActualPowerMWe}"
    Setpoint="{Binding RequestedPowerMWe}"
    Deadband="0.2"
    Unit="MWe"
    DecimalPlaces="2" />
```

Valori disponibili:

```csharp
gauge.Deviation;          // scostamento fisico
gauge.EffectiveDeviation; // scostamento usato da scala e soglie
```

#### TankDisplay

![Serbatoi con forme e qualità del segnale diverse](../screenshot/controls/TankDisplay.png)

```xml
<industrial:TankDisplay Title="DRUM LEVEL" Shape="Circle"
    Minimum="0" Maximum="100" Value="62" Unit="%" />
<industrial:TankDisplay Title="FEEDWATER" Shape="RoundedRectangle"
    AspectRatio="0.7" CornerFraction="0.14" Value="62" />
```

Optional immutable threshold configuration (engineering units):

```csharp
tank.Thresholds = new TankThresholds(10, 20, 80, 90, 2);
```

The filled height is not a volumetric conversion. Bad/unavailable readings
are distinct from empty. See `M9_INSTRUMENTS.md`. Visual acceptance pending.

#### ValveIndicator

![Valvole a saracinesca, a sfera, a farfalla e di regolazione](../screenshot/controls/ValveIndicator.png)

```xml
<industrial:ValveIndicator Title="FEEDWATER VALVE" Kind="Control"
    State="{Binding ValveState}" Position="{Binding ValvePosition}"
    StateQuality="{Binding ValveStateQuality}"
    PositionQuality="{Binding ValvePositionQuality}" />
```

Discrete state and analog position are independent. `Open` at 42% is valid by default. Enable `CheckEndPositions` only when Open and Closed mean full-travel endpoints. Out-of-range positions retain their numeric value; invalid or missing feedback is shown as unavailable. Visual acceptance pending.

#### LevelMeter

![Livelli multicanale verticali e orizzontali](../screenshot/controls/LevelMeter.png)

```xml
<industrial:LevelMeter x:Name="AudioLevel" Title="STEREO" Unit="dB"
    Minimum="-60" Maximum="0" WarningThreshold="-12" ErrorThreshold="-3"
    SegmentCount="24" PeakHoldSeconds="1" PeakDecayPerSecond="15" />
```

```csharp
var left = new LevelMeterChannel { Label = "LEFT", Value = -18 };
var right = new LevelMeterChannel { Label = "RIGHT", Value = -8 };
AudioLevel.Channels = new LevelMeterChannelCollection { left, right };
left.Value = -5; // UI thread; peak is independent of right
```

Use Orientation=Horizontal or MeterStyle=Continuous for other layouts.
Scale is linear in the supplied engineering units, including already-computed
dB. Warning/error thresholds are optional; quality and raw value are retained
separately. No command output. See the current cumulative gate in M10_VALIDATION.md.

### Comandi operatore

#### IndustrialSlider

![Cursori orizzontali e verticali con feedback indipendente](../screenshot/controls/IndustrialSlider.png)

```xml
<industrial:IndustrialSlider
    Title="PORTATA ACQUA DI ALIMENTAZIONE"
    Minimum="0"
    Maximum="25"
    Value="{Binding FeedwaterSetpoint}"
    SmallChange="0.1"
    LargeChange="1"
    TickFrequency="0.1"
    Unit="kg/s"
    DecimalPlaces="1"
    IsInterlocked="{Binding IsFeedwaterControlInterlocked}"
    InterlockReason="CONTROLLO NON IN MANUALE" />
```

M9H1–H2 candidate (not released): opt in to independent process feedback:

```xml
<industrial:IndustrialSlider Title="VALVE DEMAND" Minimum="0" Maximum="100"
    Value="72" Unit="%" ShowFeedback="True" FeedbackValue="43"
    DeviationThreshold="10" ShowScale="True" Orientation="Horizontal" />
```

`Value` is still the setpoint. `FeedbackValue` is not a command, and `ValueChanged`
is not an operator-confirmed event. M9H3 optionally stages the operator gesture:

```xml
<industrial:IndustrialSlider Title="VALVE COMMAND" Value="54" Unit="%"
    ShowFeedback="True" FeedbackValue="43" DeferOperatorCommit="True"
    OperatorMinimum="20" OperatorMaximum="80" />
```

![IndustrialSlider con anteprima, limiti operatore e conferma al rilascio](../screenshot/controls/OperatorCommit.png)

In managed mode use `ValueCommitted` for local confirmed requests, not
`ValueChanged`. `PreviewValue` is read-only and `Value` stays unchanged until
release; application updates never raise the event. Limits do not clamp host
updates. Interactive input and visual acceptance are pending.

#### IndustrialKnob

Manopola industriale limitata, tre finiture, regolazione continua/discreta,
SP confermato e PV indipendente facoltativo. Il display separato conserva
20 DIP dall'intera area circolare. Le richieste sono opt-in e non scrivono
`Value`; l'host decide se applicarle. Vedi [M11A](M11_INDUSTRIAL_KNOB.md).

![IndustrialKnob - three finishes and diagnostic examples](../screenshot/controls/IndustrialKnob.png)

```xml
<industrial:IndustrialKnob Title="SPEED SETPOINT" Minimum="0" Maximum="100"
    Value="65" Unit="%" KnobStyle="Knurled" ShowFeedback="True"
    FeedbackValue="58.4" IsCommandEnabled="True" RequireSet="True"
    OperatorMinimum="10" OperatorMaximum="90" />
```

#### RotaryKnob

Con il mouse usare il solo tasto sinistro per diminuire o aumentare il valore.

![Manopola di regolazione del carico](../screenshot/controls/RotaryKnob.png)

```xml
<industrial:RotaryKnob
    Title="POTENZA GENERATORE"
    Minimum="0"
    Maximum="10"
    Value="{Binding RequestedPowerMWe}"
    SmallChange="0.25"
    TickCount="11"
    Unit="MWe"
    DecimalPlaces="2"
    IsInterlocked="{Binding IsLoadControlInterlocked}"
    InterlockReason="INTERRUTTORE APERTO" />
```

#### SelectorSwitch

Con il mouse usare il solo tasto sinistro. In `PositionLabels` ogni campo separato da `|` occupa una posizione, anche se vuoto. Ad esempio `LOWER||RAISE` lascia vuoto il centro. Le posizioni mancanti in coda conservano la numerazione di riserva.

![Selettore a tre posizioni](../screenshot/controls/SelectorSwitch.png)

```xml
<industrial:SelectorSwitch
    Title="MODALITÀ CONTROLLO"
    PositionCount="3"
    Position="{Binding ControlModeIndex}"
    PositionLabels="OFF|AUTO|MANUALE"
    IsInterlocked="{Binding IsModeTransferBlocked}" />
```

**Variante orizzontale a scatti** · `Classes="horizontal"` usa una guida alta 60 DIP con 2–5 posizioni. La proprietà facoltativa `Title` mostra la funzione centrata sopra la guida. Se è vuota, il titolo non occupa spazio. Le etichette seguono l’ordine da sinistra a destra e `Position` parte da zero. La luce indica la posizione confermata. Il cursore anticipa la scelta durante il trascinamento. Rilasciare sulla posizione per confermarla oppure premere Esc o rilasciare fuori dalla guida per annullare. Le frecce cambiano posizione, Home ed End selezionano gli estremi. Il blocco interrompe il trascinamento e mostra il motivo sotto la guida.

```xml
<industrial:SelectorSwitch Classes="horizontal" Title="VENTILAZIONE"
    PositionCount="3" PositionLabels="OFF|AUTO|MAN"
    Position="{Binding Mode, Mode=TwoWay}"
    IsInterlocked="{Binding IsModeTransferBlocked}" />
```

#### IndustrialToggleSwitch

![Interruttore a leva](../screenshot/controls/IndustrialToggleSwitch.png)

Interruttore a leva.

```xml
<industrial:IndustrialToggleSwitch
    Title="INTERRUTTORE GENERATORE"
    OnCaption="CHIUSO"
    OffCaption="APERTO"
    IsChecked="{Binding IsGeneratorBreakerClosed}"
    IsInterlocked="{Binding IsBreakerInterlocked}"
    InterlockReason="GENERATORE NON SINCRONIZZATO" />
```

#### IndustrialRockerSwitch

![Interruttore a bilanciere](../screenshot/controls/IndustrialRockerSwitch.png)

Interruttore basculante.

```xml
<industrial:IndustrialRockerSwitch
    Title="POMPA CONDENSATO"
    OnCaption="ON"
    OffCaption="OFF"
    IsChecked="{Binding IsCondensatePumpRunning}" />
```

Con `Classes="compact"` il bilanciere si illumina in base allo stato e non usa il display LED:

| Stato | Luce | Simbolo centrale |
|---|---|---|
| Guasto (`IsFaulted`) | Rossa lampeggiante | `!` |
| Sconosciuto (`IsChecked` null) | Gialla | Barra diagonale |
| Interblocco | Gialla | Lucchetto |
| ON | Verde | — |
| OFF | Spenta, oppure rossa fissa con `ShowRedWhenOff="True"` | — |

La tabella è in ordine di precedenza. `IsFaulted` e `FaultReason` arrivano dall'applicazione e non bloccano il comando: per bloccarlo usa `IsInterlocked`. Il motivo è nel tooltip e nella descrizione accessibile.

```xml
<industrial:IndustrialRockerSwitch Classes="compact"
    Title="POMPA 1"
    IsChecked="{Binding IsPumpRunning}"
    IsFaulted="{Binding HasPumpFault}"
    FaultReason="{Binding PumpFaultText}"
    ShowRedWhenOff="True" />
```

#### SpringReturnSwitch

![Comando a ritorno elastico](../screenshot/controls/SpringReturnSwitch.png)

Comando momentaneo a ritorno elastico.

```xml
<industrial:SpringReturnSwitch
    Title="REGOLAZIONE VELOCITÀ"
    LeftCaption="RIDUCI"
    CenterCaption="MANTIENI"
    RightCaption="AUMENTA"
    IsInterlocked="{Binding IsSpeedTrimInterlocked}" />
```

Con tastiera:

- freccia sinistra o giù: comando sinistro;
- freccia destra o su: comando destro;
- rilascio del tasto: ritorno al centro.

#### InterlockIndicator

![Riepilogo dei consensi e simulazione del blocco](../screenshot/controls/InterlockIndicator.png)

Riepilogo dei permissivi. M12A4: senza dati validi mostra UNKNOWN; i conteggi -1 indicano assenza del dato. Collegare IsAvailable alla disponibilità dell’host; false invalida i dati memorizzati. Per compatibilità null accetta due conteggi coerenti con Required > 0. 0/0 richiede IsAvailable=true.

```xml
<industrial:InterlockIndicator
    Title="PERMISSIVI GENERATORE"
    IsAvailable="{Binding GeneratorPermissivesAvailable}"
    IsInterlocked="{Binding IsGeneratorInterlocked}"
    SatisfiedPermissiveCount="{Binding SatisfiedPermissives}"
    RequiredPermissiveCount="{Binding RequiredPermissives}"
    Reason="{Binding InterlockReason}" />
```

#### IndustrialSwitch

![Interruttori a posizioni stabili con e senza protezione](../screenshot/controls/IndustrialSwitch.png)

```xml
<industrial:IndustrialSwitch Title="MODE SELECT" Kind="Lever"
    PositionCount="3" Position="{Binding Mode}"
    OffCaption="OFF" CenterCaption="AUTO" OnCaption="MANUAL"
    HasGuard="True" IsGuardOpen="False"
    IsInterlocked="{Binding IsLocked}" ShowLamp="True"
    IsLampOn="{Binding Feedback}" LampColor="Green" />
```

Mode is of type `IndustrialSwitchPosition`. Guard motion never changes the
position. Native position buttons and focused arrow/Home/End keys share the
same permission gate; Tab and Space/Enter operate the guard button. The
vector dial is passive. `SelectionCommitted` reports effective changed local
operator selections only, not hardware acknowledgement. Use either binding
or commit handling as command authority, not both. Existing switches are
unchanged. Host/PLC safety remains external. See the current cumulative gate in M10_VALIDATION.md.

#### ThumbwheelSwitch

![Selettori numerici a rotelle](../screenshot/controls/ThumbwheelSwitch.png)

```xml
<industrial:ThumbwheelSwitch Title="TEMPERATURE OFFSET"
    Digits="4" DecimalPlaces="2" AllowNegative="True"
    Minimum="-10" Maximum="10" Unit="°C"
    Value="{Binding TemperatureOffset}" CommitMode="Explicit" />
```

Bind `TemperatureOffset` as decimal. Digits are independently editable, with
no carry/wrap and mandatory leading zeroes. `Value` is the locally applied
value, `PendingValue` the edited value. APPLY confirms valid edits; CANCEL
discards them. `Immediate` applies each permitted edit. `ValueCommitted` is
an operator notification, not plant feedback. A host value or gate change
invalidates pending edits. Out-of-representation values are never rounded.
The HMI interlock is not a safety-rated PLC function. See the current cumulative gate in M10_VALIDATION.md.

### Trend e strumenti temporali

#### TrendChart

![Andamento di potenza, pressione e frequenza](../screenshot/controls/TrendChart.png)

```xml
<industrial:TrendChart
    x:Name="ProcessTrend"
    Title="POTENZA E PRESSIONE"
    Minimum="0"
    Maximum="10"
    TimeWindowSeconds="60"
    MaxSamplesPerSeries="600"
    AutoScale="True"
    ShowCursor="True"
    ShowGrid="True"
    ShowLegend="True" />
```

Configurazione in C#:

```csharp
var powerSeries = ProcessTrend.AddSeries(
    "POWER",
    "MWe",
    Colors.Green);

var pressureSeries = ProcessTrend.AddSeries(
    "PRESSURE",
    "MPa",
    Colors.Blue);
```

Per i segnali registrati solo a variazione, attivare il mantenimento per singola serie in `TrendChart` o `StripChartRecorder`.

```csharp
var valve = ProcessTrend.AddSeries("VALVE", "%", Colors.Orange);
ProcessTrend.SetSeriesInterpolation(valve.Name, TraceInterpolationMode.StepHold);
```

Con campioni a 100, 200 e 219 s e finestra 160–220 s, il grafico mantiene il valore di 100 s fino a 200 s e quello di 219 s fino a 220 s. Il tempo avanza con le acquisizioni del grafico, anche di altre serie. Senza `MaximumGapSeconds` il mantenimento finale non scade. Impostare questa soglia sul grafico se il canale può perdere la comunicazione senza inviare una qualità non valida. La soglia vale per tutte le serie.

La modalità predefinita `Linear` calcola il valore al bordo sinistro dai due campioni adiacenti e termina all'ultimo campione.

Acquisizione consigliata ad alta frequenza:

```csharp
ProcessTrend.AddSample(
    powerSeries,
    timestampSeconds,
    generatorPowerMWe,
    SignalQuality.Good);
```

È disponibile anche la ricerca per nome:

```csharp
ProcessTrend.AddSample(
    "POWER",
    timestampSeconds,
    generatorPowerMWe);
```

L'handle `SignalTraceSeries` evita la ricerca ripetuta ed è preferibile nei loop
di acquisizione.

I campioni vengono conservati in un buffer circolare limitato da
`MaxSamplesPerSeries`.

#### StripChartRecorder

![Registratore di livello e posizione valvola](../screenshot/controls/StripChartRecorder.png)

```xml
<industrial:StripChartRecorder
    x:Name="Recorder"
    Title="REGISTRATORE TERMICO"
    Minimum="0"
    Maximum="100"
    TimeWindowSeconds="45"
    MaxSamplesPerSeries="600"
    MajorGridSeconds="10"
    IsRunning="True" />
```

Il registratore applica una decimazione legata alla larghezza del plot: una
serie molto densa non genera un segmento per ogni campione, ma mantiene un
budget M4 di massimo quattro campioni per colonna fisica e tratto omogeneo
(primo, minimo, massimo, ultimo in ordine di acquisizione). Le transizioni
di qualità e le interruzioni `Bad`/`Unavailable` hanno precedenza sul budget
globale: nessuna linea attraversa un dropout esplicito. La storia non viene
modificata. M9I1–I2 sono candidati da collaudare.

M9I2 aggiunge acquisizione batch e gap temporali configurabili:

```csharp
Recorder.MaximumGapSeconds = 0.5;
Recorder.RejectOutOfOrderSamples = true;
var result = Recorder.AddSamplesMicroseconds(_levelSeries,
    new MicrosecondSignalSample[] { new(0, 40), new(100_000, 42) });
```

I timestamp in microsecondi hanno origine comune definita dall'applicazione,
sono convertiti in secondi nel buffer esistente e accettati entro ±2^51.
Un blocco non ordinato è rifiutato integralmente; il risultato espone
conteggio accettato, espulsioni per capacità e campioni conservati. Eseguire
sul thread UI. I gap non sono interpolati. Il vecchio AddSample rimane
compatibile per default.

M9I3 aggiunge assi numerici, legenda e autoscale limitato alla finestra visibile:

```xml
<industrial:StripChartRecorder Title="PRESSURE RECORDER"
    TimeWindowSeconds="60" AutoScale="True" AutoScaleHoldSeconds="2"
    ShowAxes="True" ShowGrid="True" ShowLegend="True"
    AdaptiveGrid="True" TimeLabelMode="Relative" />
```

`MajorGridSeconds` è il passo richiesto in modalità manuale, aumentato
per evitare una griglia troppo densa; `AdaptiveGrid` seleziona invece passi
1–2–5. Il passo effettivo appare nell'intestazione quando c'è spazio.
`TimeLabelMode="AcquisitionSeconds"` usa i secondi dall'origine definita
 dall'applicazione, non l'ora civile. L'autoscale usa solo misure valide di
serie visibili entro la finestra; il hold opzionale è in secondi di acquisizione.
Le unità in legenda non implicano conversioni automatiche. M9I3 da collaudare.

M9I4 ottimizza l'acquisizione batch senza modificare l'API o l'estetica.
Benchmark core: `.\scripts\run.cmd benchmark`; diagnostica raster desktop:
`.\scripts\run.cmd --benchmark-strip-chart artifacts/strip-chart-raster`. CSV e PNG vengono generati
in `artifacts/strip-chart-raster` al momento dell'esecuzione. Vedi
[PERFORMANCE](PERFORMANCE.md) per scenari e limiti. Misure e collaudo
cumulativo ancora da eseguire.

#### OscilloscopeDisplay

> Stato M12E5: legacy (default) per indice, senza base tempi dichiarata. Timed opt-in con `ConfigureTimedAcquisition(1000)`, indici long e qualità, trigger E3, renderer E4 con scala temporale, clipping e decimazione; frame sincronizzato separato dai dati live. Demo Scope lab temporizzata disponibile; prima immagine storica in modalità legacy. La cattura reale di Scope Lab è presente; l’approvazione visiva rimane aperta. Vedi [specifica M12E](M12E_OSCILLOSCOPE_SPEC.md).

![Forma d'onda dell'errore di fase](../screenshot/controls/OscilloscopeDisplay.png)

```xml
<industrial:OscilloscopeDisplay
    x:Name="Scope"
    Title="ERRORE DI FASE"
    VerticalMinimum="-1"
    VerticalMaximum="1"
    TriggerLevel="0"
    TimebaseMilliseconds="200"
    MaxSamples="256"
    TraceColor="#58D46C" />
```

Aggiornamento:

```csharp
Scope.SetSamples(samples);
Scope.Quality = SignalQuality.Good;
```

Scope Lab confronta gli stessi campioni in modalità legacy e temporizzata.

![Sinusoide a 25 Hz in acquisizione temporizzata Single Hold in Scope Lab](../screenshot/controls/OscilloscopeTimedLab.png)

#### SignalQualityIndicator

![Qualità dei tre segnali di processo](../screenshot/controls/SignalQualityIndicator.png)

```xml
<industrial:SignalQualityIndicator
    SignalName="FREQUENZA RETE"
    Source="FT-GRID-01"
    Quality="{Binding GridFrequencyQuality}" />
```

Default senza binding: `Unavailable` (non `Good`). Qualità disponibili:

- `Good`
- `Uncertain`
- `Bad`
- `Unavailable`

#### IndustrialScreen

![Schermo industriale con grafico e lettura del cursore](../screenshot/controls/IndustrialScreen.png)

Cornice per trend, grafici, diagnostica o contenuto applicativo. Il tema M12C8 usa `DisplayStatusText` per ONLINE/OFFLINE automatico quando `StatusText="ONLINE"`; gli altri testi host rimangono invariati. `ShowScanlines` abilita linee scure statiche non interattive.

```xml
<industrial:IndustrialScreen
    Title="TREND IMPIANTO"
    StatusText="LIVE"
    IsOnline="True">

  <industrial:TrendChart
      Title="POTENZA"
      TimeWindowSeconds="60" />
</industrial:IndustrialScreen>
```

#### StateTimeline

![Cronologia degli stati di pompe, valvola e motore](../screenshot/controls/StateTimeline.png)

Le bande rappresentano gli stati nel tempo. Seleziona un canale per leggere gli
eventi originali e calcolare le durate nella finestra visibile.
[Ispezione degli eventi](M10_STATE_TIMELINE.md)

#### AnalysisChart

![Pressione e apertura valvola con cursori A e B](../screenshot/controls/AnalysisChart.png)

Il grafico affianca segnali con unità e scale indipendenti. Nella demo un clic
posiziona il cursore A e Maiusc+clic posiziona B. Sotto il grafico trovi le
differenze di tempo e di valore tra i campioni.
[Analisi e misure](M10_ANALYSIS_CHART.md)

### CommandConfirmButton

Due azioni deliberate ARM e EXECUTE, CANCEL separato, timeout e veto host. La demo live è in **Operator Controls → Operator commit**. La richiesta non modifica il feedback dell'impianto. La cattura reale è da acquisire con `scripts\run.cmd --render-m13c1 artifacts/m13c1-live` prima della registrazione definitiva nel catalogo. Nessun PNG provvisorio. Esempio MVVM e protocollo di prova: [M13C1](M13C1_COMMAND_CONFIRM_DEMO.md).

### KeySwitch

Selettore mantenuto a due o tre posizioni, con chiave e posizione osservate indipendentemente. Richieste di cambio posizione ed estrazione separate, permessi host e nessun feedback implicito. Demo live: **Operator Controls → Maintained switches**. Acquisire il PNG reale con `scripts\run.cmd --render-m14c1 artifacts/m14c1-live` prima della registrazione definitiva; nessun placeholder. [Contratto e demo MVVM](M14A1_KEY_SWITCH.md).

### StackLight

Torretta Industrial90 da 1–5 moduli con osservazioni host indipendenti; `Modules` accetta uno snapshot immutabile, `EnableAnimation` abilita i due lampeggi condivisi. La faccia statica B1 è approvata, demo live in Lamps & LED / Signal towers, collaudi B2/C1 e cattura reale ancora aperti. [API ed esempio](PUBLIC_API.md#stacklight-m15b2).

### EquipmentIndicator (M16B2 candidate)

Passive observation for Motor, Pump or Fan. Use one immutable snapshot for state, independent state quality, optional rpm and speed quality. Set `ShowSpeed=false` to hide both speed bands without losing the summary. Reserve at least 392 DIP width; B1 static face and capture remain subject to visual acceptance. No command, clock or animation.

```xml
<industrial:EquipmentIndicator Title="P-101" Kind="Pump"
    Snapshot="{Binding PumpObservation}" />
```

See [public API](PUBLIC_API.md#equipmentindicator-m16b2-candidate). Live demo: **Diagnostics / Equipment**. Three independent host observations, eight external simulation buttons for the motor only. Capture the actual panel using `scripts\run.cmd --render-m16c1 artifacts/m16c1-live`; gallery registration and visual acceptance remain pending C2.

### CrtTerminal

Per consultare lo storico in sola lettura, usa la rotella oppure seleziona il terminale e premi PagSu o PagGiù. Fine torna alla vista corrente. Il testo in arrivo lascia ancorata la pagina consultata finché rimane nel buffer. Imposta `ScrollbackEnabled="False"` per riservare la navigazione al codice dell’applicazione. Le richieste all’host rimangono disattivate per impostazione predefinita.

Console testuale 80×30, con buffer autonomo, scrollback, bordi Unicode e fosforo configurabile. Nella demo **Diagnostics → CRT terminal**: scrittura locale, storico, palette, vignettatura e alimentazione; input avanzato nel laboratorio CRT09. Fast (scanline 40%) è il default. Cattura reale in attesa di verifica/import CRT11; nessuna immagine sostitutiva. [API](PUBLIC_API.md#crtterminal-m17-crt10).
