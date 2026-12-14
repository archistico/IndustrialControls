using Avalonia;
using Avalonia.Controls.Primitives;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>PID controller faceplate with optional host-owned request dispatch and independent feedback.</summary>
public sealed partial class PidFaceplate : TemplatedControl
{
    public static readonly StyledProperty<string> TitleProperty = AvaloniaProperty.Register<PidFaceplate, string>(nameof(Title), "PID CONTROLLER");
    public static readonly StyledProperty<PidSnapshot> DataProperty = AvaloniaProperty.Register<PidFaceplate, PidSnapshot>(nameof(Data), PidSnapshot.Empty, validate: v => v is not null);
    public static readonly StyledProperty<PidFaceplateConfiguration> ConfigurationProperty = AvaloniaProperty.Register<PidFaceplate, PidFaceplateConfiguration>(nameof(Configuration), PidFaceplateConfiguration.Default, validate: v => v is not null);
    public static readonly StyledProperty<int> DigitsProperty = AvaloniaProperty.Register<PidFaceplate, int>(nameof(Digits), 6, validate: v => v is >= 1 and <= 16);
    public static readonly StyledProperty<int> DecimalPlacesProperty = AvaloniaProperty.Register<PidFaceplate, int>(nameof(DecimalPlaces), 1, validate: v => v is >= 0 and <= 8);
    public static readonly StyledProperty<bool> ShowBarsProperty = AvaloniaProperty.Register<PidFaceplate, bool>(nameof(ShowBars), true);
    public static readonly DirectProperty<PidFaceplate, string> ProcessNumberProperty = AvaloniaProperty.RegisterDirect<PidFaceplate, string>(nameof(ProcessNumber), c => c.ProcessNumber);
    public static readonly DirectProperty<PidFaceplate, string> ProcessDiagnosticProperty = AvaloniaProperty.RegisterDirect<PidFaceplate, string>(nameof(ProcessDiagnostic), c => c.ProcessDiagnostic);
    public static readonly DirectProperty<PidFaceplate, bool> ProcessHasDiagnosticProperty = AvaloniaProperty.RegisterDirect<PidFaceplate, bool>(nameof(ProcessHasDiagnostic), c => c.ProcessHasDiagnostic);
    public static readonly DirectProperty<PidFaceplate, string> ProcessStatusProperty = AvaloniaProperty.RegisterDirect<PidFaceplate, string>(nameof(ProcessStatus), c => c.ProcessStatus);
    public static readonly DirectProperty<PidFaceplate, string> SetpointNumberProperty = AvaloniaProperty.RegisterDirect<PidFaceplate, string>(nameof(SetpointNumber), c => c.SetpointNumber);
    public static readonly DirectProperty<PidFaceplate, string> SetpointDiagnosticProperty = AvaloniaProperty.RegisterDirect<PidFaceplate, string>(nameof(SetpointDiagnostic), c => c.SetpointDiagnostic);
    public static readonly DirectProperty<PidFaceplate, bool> SetpointHasDiagnosticProperty = AvaloniaProperty.RegisterDirect<PidFaceplate, bool>(nameof(SetpointHasDiagnostic), c => c.SetpointHasDiagnostic);
    public static readonly DirectProperty<PidFaceplate, string> SetpointStatusProperty = AvaloniaProperty.RegisterDirect<PidFaceplate, string>(nameof(SetpointStatus), c => c.SetpointStatus);
    public static readonly DirectProperty<PidFaceplate, string> OutputNumberProperty = AvaloniaProperty.RegisterDirect<PidFaceplate, string>(nameof(OutputNumber), c => c.OutputNumber);
    public static readonly DirectProperty<PidFaceplate, string> OutputDiagnosticProperty = AvaloniaProperty.RegisterDirect<PidFaceplate, string>(nameof(OutputDiagnostic), c => c.OutputDiagnostic);
    public static readonly DirectProperty<PidFaceplate, bool> OutputHasDiagnosticProperty = AvaloniaProperty.RegisterDirect<PidFaceplate, bool>(nameof(OutputHasDiagnostic), c => c.OutputHasDiagnostic);
    public static readonly DirectProperty<PidFaceplate, string> OutputStatusProperty = AvaloniaProperty.RegisterDirect<PidFaceplate, string>(nameof(OutputStatus), c => c.OutputStatus);
    public static readonly DirectProperty<PidFaceplate, string> ProcessUnitProperty = AvaloniaProperty.RegisterDirect<PidFaceplate, string>(nameof(ProcessUnit), c => c.ProcessUnit);
    public static readonly DirectProperty<PidFaceplate, string> OutputUnitProperty = AvaloniaProperty.RegisterDirect<PidFaceplate, string>(nameof(OutputUnit), c => c.OutputUnit);
    public static readonly DirectProperty<PidFaceplate, bool> ManualOnProperty = AvaloniaProperty.RegisterDirect<PidFaceplate, bool>(nameof(ManualOn), c => c.ManualOn);
    public static readonly DirectProperty<PidFaceplate, bool> AutomaticOnProperty = AvaloniaProperty.RegisterDirect<PidFaceplate, bool>(nameof(AutomaticOn), c => c.AutomaticOn);
    public static readonly DirectProperty<PidFaceplate, bool> CascadeOnProperty = AvaloniaProperty.RegisterDirect<PidFaceplate, bool>(nameof(CascadeOn), c => c.CascadeOn);
    public static readonly DirectProperty<PidFaceplate, string> SummaryTextProperty = AvaloniaProperty.RegisterDirect<PidFaceplate, string>(nameof(SummaryText), c => c.SummaryText);
    public static readonly DirectProperty<PidFaceplate, LedDisplayColor> SummaryColorProperty = AvaloniaProperty.RegisterDirect<PidFaceplate, LedDisplayColor>(nameof(SummaryColor), c => c.SummaryColor);
    public static readonly DirectProperty<PidFaceplate, string> LocationTextProperty = AvaloniaProperty.RegisterDirect<PidFaceplate, string>(nameof(LocationText), c => c.LocationText);
    private string _processNumber = "";
    private string _processDiagnostic = "";
    private bool _processHasDiagnostic;
    private string _processStatus = "";
    private string _setpointNumber = "";
    private string _setpointDiagnostic = "";
    private bool _setpointHasDiagnostic;
    private string _setpointStatus = "";
    private string _outputNumber = "";
    private string _outputDiagnostic = "";
    private bool _outputHasDiagnostic;
    private string _outputStatus = "";
    private string _processUnit = "";
    private string _outputUnit = "";
    private bool _manualOn = false;
    private bool _automaticOn = false;
    private bool _cascadeOn = false;
    private string _summaryText = "";
    private LedDisplayColor _summaryColor = LedDisplayColor.Red;
    private string _locationText = "";
    static PidFaceplate()
    {
        TitleProperty.Changed.AddClassHandler<PidFaceplate>((c, _) => c.Refresh());
        DataProperty.Changed.AddClassHandler<PidFaceplate>((c, _) => c.Refresh());
        ConfigurationProperty.Changed.AddClassHandler<PidFaceplate>((c, _) => c.Refresh());
        DigitsProperty.Changed.AddClassHandler<PidFaceplate>((c, _) => c.Refresh());
        DecimalPlacesProperty.Changed.AddClassHandler<PidFaceplate>((c, _) => c.Refresh());
        IsCommandEnabledProperty.Changed.AddClassHandler<PidFaceplate>((c, _) => c.Refresh());
        IsEffectivelyEnabledProperty.Changed.AddClassHandler<PidFaceplate>((c, _) => c.Refresh());
    }
    public PidFaceplate() : this(TimeProvider.System) { }
    internal PidFaceplate(TimeProvider requestClock)
    {
        _requestClock = requestClock;
        Focusable = false;
        Refresh();
    }
    public string Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public PidSnapshot Data { get => GetValue(DataProperty); set => SetValue(DataProperty, value); }
    public PidFaceplateConfiguration Configuration { get => GetValue(ConfigurationProperty); set => SetValue(ConfigurationProperty, value); }
    public int Digits { get => GetValue(DigitsProperty); set => SetValue(DigitsProperty, value); }
    public int DecimalPlaces { get => GetValue(DecimalPlacesProperty); set => SetValue(DecimalPlacesProperty, value); }
    public bool ShowBars { get => GetValue(ShowBarsProperty); set => SetValue(ShowBarsProperty, value); }
    public string ProcessNumber => _processNumber;
    public string ProcessDiagnostic => _processDiagnostic;
    public bool ProcessHasDiagnostic => _processHasDiagnostic;
    public string ProcessStatus => _processStatus;
    public string SetpointNumber => _setpointNumber;
    public string SetpointDiagnostic => _setpointDiagnostic;
    public bool SetpointHasDiagnostic => _setpointHasDiagnostic;
    public string SetpointStatus => _setpointStatus;
    public string OutputNumber => _outputNumber;
    public string OutputDiagnostic => _outputDiagnostic;
    public bool OutputHasDiagnostic => _outputHasDiagnostic;
    public string OutputStatus => _outputStatus;
    public string ProcessUnit => _processUnit;
    public string OutputUnit => _outputUnit;
    public bool ManualOn => _manualOn;
    public bool AutomaticOn => _automaticOn;
    public bool CascadeOn => _cascadeOn;
    public string SummaryText => _summaryText;
    public LedDisplayColor SummaryColor => _summaryColor;
    public string LocationText => _locationText;

    private bool _refreshing, _refreshPending;
    private void Refresh()
    {
        if (_refreshing) { _refreshPending = true; return; }
        _refreshing = true;
        try
        {
            do { _refreshPending = false; RefreshCore(); } while (_refreshPending);
        }
        finally { _refreshing = false; }
    }

    private void RefreshCore()
    {
        var snapshot = Data;
        var configuration = Configuration;
        var pv = PidReadoutFrame.Create(PidFaceplateModel.Read(snapshot.ProcessValue, configuration.ProcessScale), Digits, DecimalPlaces);
        var sp = PidReadoutFrame.Create(PidFaceplateModel.Read(snapshot.Setpoint, configuration.ProcessScale), Digits, DecimalPlaces);
        var output = PidReadoutFrame.Create(PidFaceplateModel.Read(snapshot.Output, configuration.OutputScale), Digits, DecimalPlaces);
        var mode = snapshot.Mode.EffectiveMode;
        var normal = pv.IsNormal && sp.IsNormal && output.IsNormal && mode.HasValue;
        var summary = !mode.HasValue ? "MODE UNKNOWN" : normal ? "FEEDBACK OK" : "CHECK FEEDBACK";
        var location = snapshot.Location switch
        {
            PidControlLocation.Local => "LOCAL",
            PidControlLocation.Remote => "REMOTE",
            _ => "LOCATION UNKNOWN"
        };
        SetAndRaise(ProcessNumberProperty, ref _processNumber, pv.Number);
        SetAndRaise(ProcessDiagnosticProperty, ref _processDiagnostic, pv.Diagnostic);
        SetAndRaise(ProcessHasDiagnosticProperty, ref _processHasDiagnostic, pv.Diagnostic.Length != 0);
        SetAndRaise(ProcessStatusProperty, ref _processStatus, pv.Status);
        SetAndRaise(SetpointNumberProperty, ref _setpointNumber, sp.Number);
        SetAndRaise(SetpointDiagnosticProperty, ref _setpointDiagnostic, sp.Diagnostic);
        SetAndRaise(SetpointHasDiagnosticProperty, ref _setpointHasDiagnostic, sp.Diagnostic.Length != 0);
        SetAndRaise(SetpointStatusProperty, ref _setpointStatus, sp.Status);
        SetAndRaise(OutputNumberProperty, ref _outputNumber, output.Number);
        SetAndRaise(OutputDiagnosticProperty, ref _outputDiagnostic, output.Diagnostic);
        SetAndRaise(OutputHasDiagnosticProperty, ref _outputHasDiagnostic, output.Diagnostic.Length != 0);
        SetAndRaise(OutputStatusProperty, ref _outputStatus, output.Status);
        SetAndRaise(ProcessUnitProperty, ref _processUnit, configuration.ProcessUnit ?? "");
        SetAndRaise(OutputUnitProperty, ref _outputUnit, configuration.OutputUnit ?? "");
        SetAndRaise(ManualOnProperty, ref _manualOn, mode == PidOperatingMode.Manual);
        SetAndRaise(AutomaticOnProperty, ref _automaticOn, mode == PidOperatingMode.Automatic);
        SetAndRaise(CascadeOnProperty, ref _cascadeOn, mode == PidOperatingMode.Cascade);
        SetAndRaise(SummaryTextProperty, ref _summaryText, summary);
        SetAndRaise(SummaryColorProperty, ref _summaryColor, normal ? LedDisplayColor.Green : LedDisplayColor.Red);
        SetAndRaise(LocationTextProperty, ref _locationText, location);
        RefreshDiagnosticTitles();
        RefreshRequests();
        IndustrialAutomationMetadata.Apply(this, Title,
            $"PV {pv.Number} {ProcessUnit}: {pv.Status}; SP {sp.Number} {ProcessUnit}: {sp.Status}; " +
            $"OUT {output.Number} {OutputUnit}: {output.Status}; mode {mode?.ToString() ?? "Unknown"}; " +
            $"{location}; {summary}; feedback independent of requests; {RequestText}; {RequestDetail}; {AttemptText}.", "PidFaceplate");
    }
}
