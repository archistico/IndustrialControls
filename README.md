# IndustrialControls.Avalonia

`IndustrialControls.Avalonia` è una libreria riutilizzabile per Avalonia che
fornisce controlli grafici ispirati ai pannelli di comando industriali degli
anni Novanta.

La libreria è pensata per:

- sinottici di impianto;
- simulatori tecnici;
- sale controllo;
- applicazioni SCADA o HMI;
- software di collaudo;
- pannelli diagnostici;
- applicazioni educative che richiedono strumenti industriali leggibili.

I controlli sono separati dalla demo e possono essere importati in qualunque
applicazione Avalonia compatibile con `.NET 10`.

## Stato sviluppo — M12A7 R1 — Consolidamento M12A, 1.2.0-dev.1

14/12/2026 — M12A7 R1: la compilazione cumulativa M12A7 (run `20261214-002623-cd00b503`, wrapper `20261214-002609-7fd65276`) si è interrotta con 2 errori xUnit2031 e 0 avvisi, secondo il log comunicato dall’utente. Nessun test cumulativo eseguito. Corrette esclusivamente le due chiamate `Assert.Single` in M12A6GaugeAvailabilityTests passando il predicato direttamente; stessi filtri e stessa cardinalità. Nessuna modifica produttiva, nessuna soppressione degli analyzer. Rieseguire `scripts\validate-m12a7.cmd` da una nuova estrazione R1; conservare le evidenze del run fallito. PNG reali del run non acquisiti; nessun nuovo PASS attribuito.


Il 13/12/2026 l’utente conferma per M11A5C: «Test passati e validato.» Gate automatico cumulativo M10/M11 superato secondo conferma utente; log finali, conteggio effettivo, hash del manifest locale post-cattura e PNG IndustrialKnob non trasmessi. Non attribuire al run finale numeri del run A5B. Collaudo visivo, benchmark e approvazione della release stabile restano aperti.

Il presente ZIP deriva dalla baseline A5C **prima della cattura**, con diagnostica M12A0 e correzioni IndustrialLamp M12A1, bande RadialGauge M12A2 leggibilità BacklitAlarmIndicator M12A3 e disponibilità indicatori M12A4, geometria DeviationGauge M12A5 e disponibilità GaugeBase M12A6. I PNG sono ancora quelli delle baseline precedenti; nessuna nuova cattura reale inclusa. Conservare la cartella validata locale e le evidenze. Prima del gate cumulativo eseguire la cattura reale come descritto nei documenti canonici.


IndustrialKnob è completo: tre finiture, scala configurabile, display separato
20 DIP, trascinamento relativo, SET facoltativo, richieste senza scrittura del
feedback, PV indipendente, qualità, limiti e interlock. RotaryKnob invariato.
La demo ha nove famiglie e 31 pagine; 44 PNG correnti presenti nel presente ZIP,
45 attesi dopo la cattura. M9 e M10 sono inclusi nel gate cumulativo M11;
le vecchie RC archiviate non sono promosse retroattivamente.

Per riprendere: [RIPRESA_NUOVA_CHAT.md](docs/RIPRESA_NUOVA_CHAT.md),
[PROJECT_HANDOFF.md](docs/PROJECT_HANDOFF.md), [ROADMAP.md](docs/ROADMAP.md)
e [M11_VALIDATION_RECORD.md](docs/M11_VALIDATION_RECORD.md).
La versione resta di sviluppo: nessuna pubblicazione NuGet o promozione a 1.2.0.

## Consolidamento M12 approvato

M12A7 predisposto per il consolidamento; baseline applicativa invariata M12A6. M12A0: 13/13 automatici e W01–W04 4/4 PASS riferiti; A9/M2 non riprodotti nei casi verificati. A1–A3 R1: 49 casi previsti riferiti PASS dopo la correzione CS1061; A4–A6: 50 casi ancora pendenti (14+26+10). Totale mirato M12A: 112 casi previsti, 62 riferiti PASS. Log originali non acquisiti. Nessun nuovo PASS dedotto dal comando di continuare; gate cumulativo, catture e collaudo visivo A1–A6 pendenti.

Il 13/12/2026 sono state approvate le otto decisioni sull’audit Claude. Il [registro M12](docs/M12_AUDIT_DECISIONS.md) conserva i 40 rilievi e la [roadmap](docs/ROADMAP.md) M12A–M12H. Eseguire `scripts\validate-m12a7.cmd`: cattura reale e gate cumulativo originale, senza ripetere separatamente i launcher A4–A6. Vedi [registro di collaudo M12A7](docs/M12A_VALIDATION.md). CommandConfirmButton, KeySwitch, StackLight ed EquipmentIndicator sono approvati esclusivamente per la tranche post-M12H. Default slider, controlli legacy e Industrial90 preservati. Le evidenze locali A5C restano da acquisire.


## Anteprima del catalogo

Scegli una famiglia nella prima riga della demo e un gruppo di esempi nella seconda.
Ogni gruppo ha il proprio scorrimento. Per confrontare i tre profili di serbatoio
e gli stati del segnale, apri **Gauges → Tanks**.

![La demo nella pagina Tanks con serbatoi circolari, verticali e orizzontali](screenshot/controls/Catalog.png)

I collegamenti portano allo screenshot e alla descrizione di ciascun controllo.

| Famiglia nella demo | Controlli |
| --- | --- |
| Diagram | [IndustrialDiagram](#industrialdiagram) |
| Foundation | [IndustrialPanel](#industrialpanel) · [InstrumentBezel](#instrumentbezel) · [EngravedLabel](#engravedlabel) |
| Lamps & LED | [IndustrialLamp](#industriallamp) · [IlluminatedPushButton](#illuminatedpushbutton) · [LedMatrixDisplay](#ledmatrixdisplay) · [LedMarqueeDisplay](#ledmarqueedisplay) · [SevenSegmentDisplay](#sevensegmentdisplay) · [CounterDisplay](#counterdisplay) |
| Diagnostics | [BitFieldIndicator](#bitfieldindicator) · [PermissivePanel](#permissivepanel) · [PidFaceplate](#pidfaceplate) |
| Gauges | [RadialGauge](#radialgauge) · [LinearGauge](#lineargauge) · [DigitalGauge](#digitalgauge) · [DeviationGauge](#deviationgauge) · [TankDisplay](#tankdisplay) · [ValveIndicator](#valveindicator) · [LevelMeter](#levelmeter) |
| Operator Controls | [IndustrialSlider](#industrialslider) · [RotaryKnob](#rotaryknob) · [IndustrialKnob](#industrialknob) · [SelectorSwitch](#selectorswitch) · [IndustrialToggleSwitch](#industrialtoggleswitch) · [IndustrialRockerSwitch](#industrialrockerswitch) · [SpringReturnSwitch](#springreturnswitch) · [InterlockIndicator](#interlockindicator) · [IndustrialSwitch](#industrialswitch) · [ThumbwheelSwitch](#thumbwheelswitch) |
| Trends & Screens | [IndustrialScreen](#industrialscreen) · [TrendChart](#trendchart) · [SignalQualityIndicator](#signalqualityindicator) · [OscilloscopeDisplay](#oscilloscopedisplay) · [StripChartRecorder](#stripchartrecorder) · [StateTimeline](#statetimeline) · [AnalysisChart](#analysischart) |
| Alarm Indicators | [AlarmIndicatorPanel](#alarmindicatorpanel) · [BacklitAlarmIndicator](#backlitalarmindicator) · [AlarmAnnunciatorPanel](#alarmannunciatorpanel) · [AlarmAnnunciator](#alarmannunciator) |
| Static & Release | [SafetyPlacard](#safetyplacard) · [BoltedDataPlate](#bolteddataplate) |

## Requisiti

- .NET 10 SDK
- Avalonia 12
- progetto Avalonia desktop, browser o altro host compatibile
- C# con nullable reference types consigliati

## Installazione

### Da pacchetto NuGet locale

Compila e genera il pacchetto:

```powershell
.\scripts\validate.ps1
```

Il pacchetto viene creato in:

```text
artifacts\packages
```

Aggiungi quella cartella come sorgente NuGet locale oppure installa direttamente
il file generato.

Esempio con una sorgente locale configurata:

```powershell
dotnet add package IndustrialControls.Avalonia --version 1.2.0-dev.1
```

### Da riferimento al progetto

Durante lo sviluppo puoi aggiungere direttamente il riferimento al progetto:

```xml
<ItemGroup>
  <ProjectReference
      Include="..\IndustrialControls.Avalonia\src\IndustrialControls.Avalonia\IndustrialControls.Avalonia.csproj" />
</ItemGroup>
```

## Aggiungere il tema

Nel file `App.axaml` dell'applicazione che usa la libreria importa il namespace
del tema:

```xml
<Application
    x:Class="MyApplication.App"
    xmlns="https://github.com/avaloniaui"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    xmlns:industrialTheme="using:IndustrialControls.Avalonia.Themes">

  <Application.Styles>
    <FluentTheme />
    <industrialTheme:IndustrialControlsTheme />
  </Application.Styles>
</Application>
```

`IndustrialControlsTheme` carica il tema completo `Industrial90` e tutti i
`ControlTheme` richiesti dai controlli.

L'ordine consigliato è:

1. tema generale dell'applicazione;
2. `IndustrialControlsTheme`;
3. eventuali override definiti dall'applicazione.

## Aggiungere il namespace dei controlli

Nel file AXAML in cui vuoi usare i controlli:

```xml
<Window
    xmlns="https://github.com/avaloniaui"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    xmlns:industrial="using:IndustrialControls.Avalonia.Controls">
```

A quel punto puoi utilizzare i controlli con il prefisso `industrial:`.

## Primo esempio

```xml
<industrial:IndustrialPanel
    Header="GENERATORE"
    Subtitle="PANNELLO DI CONTROLLO">

  <StackPanel Spacing="16">
    <industrial:RadialGauge
        Title="POTENZA"
        Minimum="0"
        Maximum="10"
        Value="{Binding GeneratorPowerMWe}"
        Unit="MWe"
        DecimalPlaces="2"
        CautionHigh="8.5"
        WarningHigh="9.5" />

    <industrial:IlluminatedPushButton
        Content="START"
        SecondaryCaption="GENERATORE"
        LampColor="Green"
        IsLampOn="{Binding IsGeneratorRunning}"
        Command="{Binding StartGeneratorCommand}" />
  </StackPanel>
</industrial:IndustrialPanel>
```

## Struttura consigliata di una schermata

Per mantenere un aspetto coerente:

- usa `IndustrialPanel` per raggruppare strumenti appartenenti allo stesso
  sottosistema;
- usa `InstrumentBezel` quando uno strumento necessita di una cornice dedicata;
- usa `EngravedLabel`, `SafetyPlacard` e `BoltedDataPlate` per elementi statici;
- evita di mescolare troppi colori nello stesso pannello;
- assegna significato operativo ai colori, non soltanto valore decorativo;
- mantieni titoli, unità e intervalli sempre visibili.

## Controlli disponibili

### IndustrialDiagram

![Sinottico di impianto con flussi e dettagli del componente selezionato](screenshot/controls/IndustrialDiagram.png)

Il sinottico della demo mostra nodi, gruppi, flussi, testi e allarmi. Seleziona un
elemento per leggerne lo stato, usa la rotella per lo zoom e trascina lo sfondo
per spostare la vista. Il layout si può salvare in JSON.
[Guida al diagramma](docs/PROCESS_DIAGRAM.md)

### Pannelli ed elementi statici

#### IndustrialPanel

![Pannelli piatti, in rilievo e incassati](screenshot/controls/IndustrialPanel.png)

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

![Cornici rettangolari, arrotondate e circolari](screenshot/controls/InstrumentBezel.png)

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

![Targhette nere, rosse e in alluminio](screenshot/controls/EngravedLabel.png)

Targhetta incisa per identificazione statica.

```xml
<industrial:EngravedLabel
    Text="CONTROLLO LOCALE"
    Variant="Aluminum"
    ShowFasteners="True" />
```

#### SafetyPlacard

![Cartelli di pericolo, avvertenza, cautela e informazione](screenshot/controls/SafetyPlacard.png)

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

![Targhe dati e istruzioni di manovra](screenshot/controls/BoltedDataPlate.png)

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

![Spie rotonde e quadrate nei diversi stati](screenshot/controls/IndustrialLamp.png)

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

![Pulsanti luminosi momentanei e a ritenuta](screenshot/controls/IlluminatedPushButton.png)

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

![Alfabeto, cifre e simboli a matrice di punti](screenshot/controls/LedMatrixDisplay.png)

Display testuale statico con vero alfabeto matriciale 5×7: ogni LED è un cerchio vettoriale acceso o spento. Maiuscole, cifre, simboli ASCII e tecnici; `Font7x9` aggiunge una cornice di diodi spenti alla stessa matrice 5×7. Vedi [alfabeto Industrial90](docs/LED_MATRIX_FONT.md).

```xml
<industrial:LedMatrixDisplay
    Text="SISTEMA PRONTO"
    LedColor="Green"
    MatrixSize="Font5x7" />
```

#### LedMarqueeDisplay

![Messaggio di allarme a scorrimento](screenshot/controls/LedMarqueeDisplay.png)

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
calcolato dalla larghezza effettiva del controllo tramite un'unica legge,
utilizzata sia dai cambi proprietà sia dal layout. Il testo entra dal bordo
destro anche dopo il ridimensionamento della finestra.

La sorgente completa dello scorrimento viene ricostruita soltanto quando
cambiano testo, capacità o pausa finale; ogni tick riutilizza la sorgente e il
buffer della finestra.

Proprietà utili:

- `VisibleCharacters`: capacità manuale usata quando l'adattamento automatico è
  disattivato;
- `AutoFitVisibleCharacters`: abilita l'adattamento alla larghezza;
- `ScrollIntervalMilliseconds`: velocità di scorrimento;
- `EndPauseCharacters`: pausa fra una ripetizione e la successiva;
- `DisplayText`: porzione attualmente visualizzata.

#### SevenSegmentDisplay

![Cifre a sette segmenti con diverse geometrie e luminosità](screenshot/controls/SevenSegmentDisplay.png)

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
`Text`. `Err` identifica NaN e infinito. `AccessibleReadout` espone lo stato
in chiaro.

#### CounterDisplay

![Contatori a tamburi ed elettronici con esempi di overflow](screenshot/controls/CounterDisplay.png)

La demo affianca il contaore a tamburi, il totale a 16 cifre e il parziale
azzerabile ai casi di errore, zero valido e dato assente.
[Formati e richiesta di azzeramento](docs/M10_COUNTER_DISPLAY.md)

### Diagnostica

#### BitFieldIndicator

![Registri digitali con bit accesi, spenti e sconosciuti](screenshot/controls/BitFieldIndicator.png)

Ogni lampada corrisponde a un bit. La croce ambra indica un bit di stato
sconosciuto. La demo include registri da 8, 16, 32 e 64 bit con diversi ordini di lettura.
[Ordine dei bit e maschere di validità](docs/M10_BIT_FIELD.md)

#### PermissivePanel

![Condizioni di avviamento e di marcia della pompa](screenshot/controls/PermissivePanel.png)

Le condizioni di avviamento e di marcia si possono filtrare mantenendo visibile
il riepilogo completo. La demo include un esempio senza osservazioni.
[Stati e filtri](docs/M10_PERMISSIVE_PANEL.md)

#### PidFaceplate

![Pannelli PID con segnali, storico e modi operativi](screenshot/controls/PidFaceplate.png)

I cinque esempi mostrano i modi automatico, manuale e cascata, la qualità
indipendente dei segnali e il caso senza dati. Su TIC-102 puoi simulare la
risposta dell'host e visualizzare storico e condizioni di marcia.
[Comandi e feedback](docs/M10_PID_FACEPLATE.md)

### Annunciatori di allarme

#### AlarmAnnunciator

![Annunciatore di bassa pressione del vapore](screenshot/controls/AlarmAnnunciator.png)

Annunciatore compatto con priorità, lampeggio e stato testuale.

```xml
<industrial:AlarmAnnunciator
    Text="PRESSIONE OLIO BASSA"
    Priority="Critical"
    IsActive="{Binding IsOilPressureAlarm}"
    IsAcknowledged="{Binding IsOilPressureAlarmAcknowledged}" />
```

Priorità disponibili:

- `Advisory`
- `Caution`
- `Warning`
- `Critical`

La proprietà `PriorityColor` espone il colore logico come valore `Color`,
utilizzabile anche nei test senza accedere al brush grafico.

#### AlarmAnnunciatorPanel

![Pannello di annunciatori con spie circolari](screenshot/controls/AlarmAnnunciatorPanel.png)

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

![Allarme retroilluminato di bassa pressione](screenshot/controls/BacklitAlarmIndicator.png)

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

#### AlarmIndicatorPanel

![Quadro di allarmi con sei segnalazioni](screenshot/controls/AlarmIndicatorPanel.png)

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

`AcknowledgeAll()` restituisce il numero di allarmi appena riconosciuti.
Ripetere l’operazione senza nuovi allarmi restituisce zero.

Contatori osservabili disponibili:

```csharp
AlarmPanel.ActiveConditionCount;
AlarmPanel.LatchedAlarmCount;
AlarmPanel.UnacknowledgedCount;
```

I tre contatori sono `DirectProperty<int>` e notificano automaticamente i
binding quando cambia lo stato di un indicatore o la raccolta viene modificata.

### Gauge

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

![Quadranti analogici con bande operative](screenshot/controls/RadialGauge.png)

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

![Indicatori lineari di portata e apertura](screenshot/controls/LinearGauge.png)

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

![Lettura digitale della frequenza di rete](screenshot/controls/DigitalGauge.png)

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

![Scostamento del carico dal setpoint](screenshot/controls/DeviationGauge.png)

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

![Serbatoi con forme e qualità del segnale diverse](screenshot/controls/TankDisplay.png)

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
are distinct from empty. See `docs/M9_INSTRUMENTS.md`. Visual acceptance pending.

#### ValveIndicator

![Valvole a saracinesca, a sfera, a farfalla e di regolazione](screenshot/controls/ValveIndicator.png)

```xml
<industrial:ValveIndicator Title="FEEDWATER VALVE" Kind="Control"
    State="{Binding ValveState}" Position="{Binding ValvePosition}"
    StateQuality="{Binding ValveStateQuality}"
    PositionQuality="{Binding ValvePositionQuality}" />
```

Discrete state and analog position are independent. `Open` at 42% is valid by default. Enable `CheckEndPositions` only when Open and Closed mean full-travel endpoints. Out-of-range positions retain their numeric value; invalid or missing feedback is shown as unavailable. Visual acceptance pending.

#### LevelMeter

![Livelli multicanale verticali e orizzontali](screenshot/controls/LevelMeter.png)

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

![Cursori orizzontali e verticali con feedback indipendente](screenshot/controls/IndustrialSlider.png)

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

![IndustrialSlider con anteprima, limiti operatore e conferma al rilascio](screenshot/controls/OperatorCommit.png)

In managed mode use `ValueCommitted` for local confirmed requests, not
`ValueChanged`. `PreviewValue` is read-only and `Value` stays unchanged until
release; application updates never raise the event. Limits do not clamp host
updates. Interactive input and visual acceptance are pending.

#### IndustrialKnob

Manopola industriale limitata, tre finiture, regolazione continua/discreta,
SP confermato e PV indipendente facoltativo. Il display separato conserva
20 DIP dall'intera area circolare. Le richieste sono opt-in e non scrivono
`Value`; l'host decide se applicarle. Vedi [M11A](docs/M11_INDUSTRIAL_KNOB.md).

![IndustrialKnob - three finishes and diagnostic examples](screenshot/controls/IndustrialKnob.png)

```xml
<industrial:IndustrialKnob Title="SPEED SETPOINT" Minimum="0" Maximum="100"
    Value="65" Unit="%" KnobStyle="Knurled" ShowFeedback="True"
    FeedbackValue="58.4" IsCommandEnabled="True" RequireSet="True"
    OperatorMinimum="10" OperatorMaximum="90" />
```

#### RotaryKnob

![Manopola di regolazione del carico](screenshot/controls/RotaryKnob.png)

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

![Selettore a tre posizioni](screenshot/controls/SelectorSwitch.png)

```xml
<industrial:SelectorSwitch
    Title="MODALITÀ CONTROLLO"
    PositionCount="3"
    Position="{Binding ControlModeIndex}"
    PositionLabels="OFF|AUTO|MANUALE"
    IsInterlocked="{Binding IsModeTransferBlocked}" />
```

#### IndustrialToggleSwitch

![Interruttore a leva](screenshot/controls/IndustrialToggleSwitch.png)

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

![Interruttore a bilanciere](screenshot/controls/IndustrialRockerSwitch.png)

Interruttore basculante.

```xml
<industrial:IndustrialRockerSwitch
    Title="POMPA CONDENSATO"
    OnCaption="ON"
    OffCaption="OFF"
    IsChecked="{Binding IsCondensatePumpRunning}" />
```

#### SpringReturnSwitch

![Comando a ritorno elastico](screenshot/controls/SpringReturnSwitch.png)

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

![Riepilogo dei consensi e simulazione del blocco](screenshot/controls/InterlockIndicator.png)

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

![Interruttori a posizioni stabili con e senza protezione](screenshot/controls/IndustrialSwitch.png)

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

![Selettori numerici a rotelle](screenshot/controls/ThumbwheelSwitch.png)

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

![Andamento di potenza, pressione e frequenza](screenshot/controls/TrendChart.png)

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

![Registratore di livello e posizione valvola](screenshot/controls/StripChartRecorder.png)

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
Benchmark core: `.\scripts\benchmark.cmd`; diagnostica raster desktop:
`.\scripts\benchmark-strip-chart-raster.cmd`. CSV e PNG vengono generati
in `artifacts/strip-chart-raster` al momento dell'esecuzione. Vedi
[PERFORMANCE](docs/PERFORMANCE.md) per scenari e limiti. Misure e collaudo
cumulativo ancora da eseguire.

#### OscilloscopeDisplay

![Forma d'onda dell'errore di fase](screenshot/controls/OscilloscopeDisplay.png)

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

#### SignalQualityIndicator

![Qualità dei tre segnali di processo](screenshot/controls/SignalQualityIndicator.png)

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

![Schermo industriale con grafico e lettura del cursore](screenshot/controls/IndustrialScreen.png)

Cornice per trend, grafici, diagnostica o contenuto applicativo.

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

![Cronologia degli stati di pompe, valvola e motore](screenshot/controls/StateTimeline.png)

Le bande rappresentano gli stati nel tempo. Seleziona un canale per leggere gli
eventi originali e calcolare le durate nella finestra visibile.
[Ispezione degli eventi](docs/M10_STATE_TIMELINE.md)

#### AnalysisChart

![Pressione e apertura valvola con cursori A e B](screenshot/controls/AnalysisChart.png)

Il grafico affianca segnali con unità e scale indipendenti. Nella demo un clic
posiziona il cursore A e Maiusc+clic posiziona B. Sotto il grafico trovi le
differenze di tempo e di valore tra i campioni.
[Analisi e misure](docs/M10_ANALYSIS_CHART.md)

## Data binding e MVVM

I controlli espongono proprietà Avalonia e possono essere collegati con binding
standard.

```xml
<industrial:DigitalGauge
    Title="POTENZA"
    Value="{Binding GeneratorPowerMWe}"
    Unit="MWe" />
```

Per i comandi derivati da `Button` o `ToggleButton` usa normalmente `Command`:

```xml
<industrial:IlluminatedPushButton
    Content="START"
    Command="{Binding StartCommand}" />
```

Per controlli con metodi operativi, come gli annunciatori, puoi:

- richiamare i metodi dal code-behind;
- incapsularli in un servizio applicativo;
- esporre comandi dal ViewModel;
- mantenere il controllo visuale separato dal modello di dominio.

## Accessibilità

La libreria assegna automaticamente:

- nome accessibile;
- testo di aiuto;
- automation ID;
- visibilità nell'albero di accessibilità;
- live region assertiva per i nuovi allarmi;
- focus visuale sui controlli interattivi.

Per ottenere descrizioni utili, valorizza sempre proprietà come:

- `Title`
- `Text`
- `SecondaryText`
- `SignalName`
- `Source`
- `AlarmId`

Non affidarti esclusivamente al colore. Mantieni sempre anche testo, unità e
stato operativo.

## Tastiera e puntatore

I controlli interattivi supportano il focus da tastiera.

Il tema mostra un indicatore di focus dedicato e i controlli cliccabili usano il
cursore a mano.

Controlli principali:

- slider: comportamento standard Avalonia;
- manopola: frecce, `Home`, `End`;
- selettore: frecce, `Home`, `End`;
- toggle e rocker: comportamento standard dei toggle button;
- spring-return: tasti freccia mantenuti premuti;
- pulsanti: `Invio` e `Spazio`.

## Prestazioni

I controlli temporali usano buffer limitati.

Per scegliere la capacità:

```text
campioni = frequenza di acquisizione × durata desiderata
```

Esempio: per conservare 60 secondi a 10 campioni al secondo:

```xml
MaxSamplesPerSeries="600"
```

Per acquisizioni dense:

- conserva l'handle restituito da `AddSeries`;
- usa `AddSample(series, ...)`;
- evita di aggiornare il controllo più spesso del necessario;
- separa frequenza di simulazione e frequenza di refresh grafico;
- scegli capacità coerenti con la memoria disponibile;
- usa `StripChartRecorder` quando serve una traccia continua con decimazione
  automatica per pixel.

Benchmark diagnostico:

```powershell
.\scripts\benchmark.ps1
```

## Personalizzazione

Puoi sovrascrivere risorse e proprietà dopo aver incluso
`IndustrialControlsTheme`.

Esempio:

```xml
<Application.Styles>
  <FluentTheme />
  <industrialTheme:IndustrialControlsTheme />

  <Style Selector="industrial|IndustrialPanel">
    <Setter Property="Margin" Value="8" />
  </Style>
</Application.Styles>
```

Per personalizzazioni profonde è consigliabile:

1. mantenere `IndustrialControlsTheme` come base;
2. aggiungere stili applicativi separati;
3. non copiare i template nella tua applicazione se non è strettamente
   necessario;
4. verificare sempre focus, contrasto e stati di allarme.

## Demo completa

Avvia il catalogo:

```powershell
dotnet run --project .\src\IndustrialControls.Avalonia.Demo\
```

Le 9 famiglie raccolgono 31 pagine. Per trovare un esempio usa
[l'indice dei controlli](#anteprima-del-catalogo) o consulta la
[mappa delle schede](docs/DEMO_CATALOG.md).

Per la prima cattura M11A5 usare `scripts\capture-m11-catalog.cmd` (non sovrascrive i PNG precedenti). Il seguente comando è riservato alla rigenerazione integrale del catalogo, dopo il collaudo; richiede poi il riallineamento del manifest.

```powershell
dotnet run --project src/IndustrialControls.Avalonia.Demo -c Release -- --render-controls screenshot/controls
```

La demo impagina le schede in una finestra fuori schermo e salva i controlli in PNG.
I grafici usano i dati della simulazione e gli allarmi mostrano un esempio di riconoscimento.

Gli esempi dinamici permettono di verificare:

- resize del marquee LED;
- interlock dei comandi;
- trend e qualità dei segnali;
- oscilloscopio;
- registratore;
- sequenza degli allarmi;
- riconoscimento, rientro e reset.

In caso di errore di avvio della demo, il log viene scritto in:

```text
%LOCALAPPDATA%\IndustrialControls.Avalonia.Demo\startup-error.log
```

## Compilazione e test

Gate completo:

```powershell
.\scripts\validate.ps1
```

Il gate esegue:

1. rilevazione dell'ambiente SDK (`dotnet --info`);
2. restore con `--force-evaluate`;
3. build Release non incrementale;
4. suite completa dei test tramite Microsoft Testing Platform, inclusi i test Headless;
5. controllo del codice di uscita dei comandi;
6. creazione dei pacchetti NuGet e simboli, sostituendo solo gli output della versione corrente;
7. verifica di contenuto, versione e immagini del pacchetto;
8. restore, build ed esecuzione di un consumer indipendente e calcolo SHA-256 dei pacchetti.

Le evidenze sono conservate in `artifacts/m10-package-validation/<run>/`.
Lo script non cancella le esecuzioni precedenti; usare comunque una nuova
estrazione per evitare di confondere pacchetti con la stessa versione.

Qualunque errore interrompe immediatamente lo script. Il messaggio finale viene
stampato soltanto dopo il vero utilizzo del `.nupkg` da parte del progetto
consumer temporaneo.

Comandi separati:

```powershell
dotnet restore
dotnet build
dotnet test --project .\tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj -c Release
dotnet run --project .\src\IndustrialControls.Avalonia.Demo\
```

## Documentazione aggiuntiva

- [PROCESS_DIAGRAM.md](docs/PROCESS_DIAGRAM.md): API e utilizzo dei diagrammi di impianto;
- `docs/PACKAGE_USAGE.md`: integrazione del pacchetto;
- `docs/PUBLIC_API.md`: contratto delle API;
- `docs/ACCESSIBILITY.md`: accessibilità e tastiera;
- `docs/PERFORMANCE.md`: buffer e benchmark;
- `docs/DEMO_CATALOG.md`: catalogo visuale;
- `docs/RELEASE_CHECKLIST.md`: procedura di rilascio.

## Licenza

Consulta il file `LICENSE` incluso nel progetto.
