# Guida rapida e integrazione del pacchetto

[← Progetto](../README.md) · [Catalogo visuale](CONTROL_GUIDE.md) · [API](PUBLIC_API.md)

## Requisiti

- .NET 10 SDK
- Avalonia 12
- progetto Avalonia desktop, browser o altro host compatibile
- C# con nullable reference types consigliati

## Installazione

Versione candidata `1.2.0-dev.1`, non stabile. Compilare e validare da una nuova estrazione della stessa baseline prima dell’installazione; non mescolare pacchetti della stessa versione provenienti da snapshot diversi.

### Da pacchetto NuGet locale

Compila e genera il pacchetto:

```powershell
.\scripts\validate.cmd package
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
      Include="..\IndustrialControls-main\src\IndustrialControls.Avalonia\IndustrialControls.Avalonia.csproj" />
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

I controlli temporali usano buffer limitati: `MaxSamplesPerSeries` o `MaxSamples` secondo il controllo. A capacità piena scartano i campioni più vecchi. Scegli la capacità dalla frequenza di acquisizione e dalla durata di storico necessaria.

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
.\scripts\run.cmd benchmark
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
.\scripts\run.cmd
```

Le 9 famiglie raccolgono 31 sottopagine e la pagina diretta Diagram (32 viste complessive). Consulta il [catalogo visuale](CONTROL_GUIDE.md) e la [mappa delle schede](DEMO_CATALOG.md).

La cattura M11A5 è storica e già presente. Per diagnostica usare una cartella di staging; non sovrascrivere il catalogo prima della revisione. Per le immagini del README usare `scripts\run.cmd refresh`, poi `refresh -Apply` con il percorso del run approvato.

```powershell
.\scripts\run.cmd --render-controls artifacts/catalog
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
.\scripts\validate.cmd
```

Il gate esegue:

1. rilevazione dell'ambiente SDK (`dotnet --info`);
2. restore con `--force-evaluate`;
3. build Release non incrementale;
4. suite completa dei test tramite Microsoft Testing Platform, inclusi i test Headless;
5. controllo del codice di uscita dei comandi;
6. creazione dei pacchetti NuGet e simboli, sostituendo solo gli output della versione corrente;
7. verifica di contenuto, versione e immagini del pacchetto;
8. restore, build ed esecuzione di un consumer indipendente e calcolo SHA-256 dei pacchetti;
9. controllo dei minimi per classe e cumulativo, catture M13–M17, misure managed CRT e confronto matrix, con manifest di evidenza.

Le evidenze del gate generale sono conservate in `artifacts/crt11-consolidation/<run>/`; il sottogate package mantiene `artifacts/m10-package-validation/<run>/`.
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
.\scripts\run.cmd
```


## Esempio compatto e integrazione NuGet

## Use a control

```xml
<Window
    xmlns="https://github.com/avaloniaui"
    xmlns:industrial="using:IndustrialControls.Avalonia.Controls">

  <industrial:RadialGauge
      Title="STEAM PRESSURE"
      Minimum="0"
      Maximum="8"
      Value="6.85"
      Unit="MPa"
      CautionHigh="7.2"
      WarningHigh="7.6" />
</Window>
```

## High-frequency acquisition

Retain the `SignalTraceSeries` handle returned by `AddSeries`:

```csharp
var powerSeries =
    trend.AddSeries("POWER", "MWe", Colors.Green);

trend.AddSample(
    powerSeries,
    timestampSeconds,
    measuredPower);
```

This avoids repeated name lookup and is the preferred path for dense acquisition.


## Package-consumer smoke gate

The repository validates the generated package through:

```powershell
.\scripts\validate.cmd package
```

The script creates a temporary standalone `.NET 10` application, restores
`IndustrialControls.Avalonia` from `artifacts\packages`, builds it and runs a
small public-API scenario. This confirms that the package is consumable without
a project reference.

M9J3 extends the generated consumer to all eight M9 instruments while retaining
its existing gauge, switch and diagram checks. Exact package source mapping
selects IndustrialControls.Avalonia from the local source and other packages
from NuGet.org; the isolated package cache is recreated. These are public-API
checks, not a window/rendering test. M9J4 aligns the version to 1.1.0-rc.1, pins the consumer to the exact package
version and checks assembly, file and informational versions. The M10 consumer now covers all six M10 instruments as well. The cumulative M11A5C gate is reported passed by the user; final package logs and hashes were not supplied. Do not publish or mix same-version packages. AssemblyVersion
remains 1.0.0.0 for identity continuity, not a proof of binary compatibility.

## M10D — CounterDisplay

Bind a CounterSnapshot to Data (two independent CounterReading values) and choose Channel and Presentation. Set Digits and DecimalPlaces for the exact range. Set IsResetEnabled/IsResetAuthorized only for a host-handled partial reset; handle ResetRequested and update Data only when a new observation is available. See M10_COUNTER_DISPLAY.md.

The package includes the updated catalog images and user-facing documentation.
The package-content gate checks every catalog PNG reference in CONTROL_GUIDE.md and README.md,
in addition to the historical images and required documentation. Headless
regression tests remain in the source test project, not the consumer package.

M15C2 adds the public StackLight consumer smoke (default, immutable ordered snapshot, status summary, orientation, animation opt-in and snapshot replacement). Covered by the current `scripts\validate.cmd` unified gate; no NuGet publication.

M16C2 extends the independent public consumer with EquipmentIndicator (passive defaults, immutable snapshot replacement, zero/missing/overflow speed, independent qualities, display-only settings). Covered by the current `scripts\validate.cmd` unified gate; previous M15C2/M16C2 wrappers are retired, no separate build or publication.
