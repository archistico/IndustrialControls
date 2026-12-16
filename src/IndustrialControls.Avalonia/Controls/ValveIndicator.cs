using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Passive valve symbol and independent discrete/analog feedback. Does not issue commands.</summary>
public sealed class ValveIndicator : TemplatedControl
{
    public static readonly StyledProperty<string> TitleProperty = AvaloniaProperty.Register<ValveIndicator, string>(nameof(Title), "VALVE");
    public static readonly StyledProperty<ValveKind> KindProperty = AvaloniaProperty.Register<ValveIndicator, ValveKind>(nameof(Kind), ValveKind.Gate, validate: v => Enum.IsDefined(v));
    public static readonly StyledProperty<ValveState> StateProperty = AvaloniaProperty.Register<ValveIndicator, ValveState>(nameof(State), ValveState.Unknown, validate: v => Enum.IsDefined(v));
    public static readonly StyledProperty<SignalQuality> StateQualityProperty = AvaloniaProperty.Register<ValveIndicator, SignalQuality>(nameof(StateQuality), SignalQuality.Good, validate: v => Enum.IsDefined(v));
    public static readonly StyledProperty<double> PositionProperty = AvaloniaProperty.Register<ValveIndicator, double>(nameof(Position), double.NaN);
    public static readonly StyledProperty<SignalQuality> PositionQualityProperty = AvaloniaProperty.Register<ValveIndicator, SignalQuality>(nameof(PositionQuality), SignalQuality.Good, validate: v => Enum.IsDefined(v));
    public static readonly StyledProperty<Orientation> OrientationProperty = AvaloniaProperty.Register<ValveIndicator, Orientation>(nameof(Orientation), Orientation.Horizontal, validate: v => Enum.IsDefined(v));
    public static readonly StyledProperty<bool> IsCompactProperty = AvaloniaProperty.Register<ValveIndicator, bool>(nameof(IsCompact));
    public static readonly StyledProperty<bool> ShowPipesProperty = AvaloniaProperty.Register<ValveIndicator, bool>(nameof(ShowPipes), true);
    public static readonly StyledProperty<bool> ShowActuatorProperty = AvaloniaProperty.Register<ValveIndicator, bool>(nameof(ShowActuator), true);
    public static readonly StyledProperty<bool> ShowPositionProperty = AvaloniaProperty.Register<ValveIndicator, bool>(nameof(ShowPosition), true);
    public static readonly StyledProperty<int> DecimalPlacesProperty = AvaloniaProperty.Register<ValveIndicator, int>(nameof(DecimalPlaces), 1, validate: v => v is >= 0 and <= 6);
    public static readonly StyledProperty<bool> CheckEndPositionsProperty = AvaloniaProperty.Register<ValveIndicator, bool>(nameof(CheckEndPositions), false);
    public static readonly StyledProperty<double> EndpointToleranceProperty = AvaloniaProperty.Register<ValveIndicator, double>(nameof(EndpointTolerance), 1, validate: v => v is >= 0 and < 50);
    public static readonly DirectProperty<ValveIndicator, ValveReading> ReadingProperty = AvaloniaProperty.RegisterDirect<ValveIndicator, ValveReading>(nameof(Reading), c => c.Reading);
    public static readonly DirectProperty<ValveIndicator, string> StatusTextProperty = AvaloniaProperty.RegisterDirect<ValveIndicator, string>(nameof(StatusText), c => c.StatusText);
    public static readonly DirectProperty<ValveIndicator, string> PositionTextProperty = AvaloniaProperty.RegisterDirect<ValveIndicator, string>(nameof(PositionText), c => c.PositionText);
    public static readonly DirectProperty<ValveIndicator, string> PositionStatusTextProperty = AvaloniaProperty.RegisterDirect<ValveIndicator, string>(nameof(PositionStatusText), c => c.PositionStatusText);
    public static readonly DirectProperty<ValveIndicator, IBrush> StatusBrushProperty = AvaloniaProperty.RegisterDirect<ValveIndicator, IBrush>(nameof(StatusBrush), c => c.StatusBrush);
    private static readonly IImmutableBrush Muted = new ImmutableSolidColorBrush(Color.Parse("#A8ADA8")), Green = new ImmutableSolidColorBrush(Industrial90Palette.Green), Amber = new ImmutableSolidColorBrush(Industrial90Palette.SignalAmber), Red = new ImmutableSolidColorBrush(Industrial90Palette.Red);
    private ValveReading _reading = ValveIndicatorModel.Evaluate(ValveState.Unknown, SignalQuality.Good, double.NaN, SignalQuality.Good, false, 1);
    private string _statusText = "UNKNOWN", _positionText = "-- %", _positionStatusText = "NO POSITION";
    private IBrush _statusBrush = Muted;

    static ValveIndicator()
    {
        TitleProperty.Changed.AddClassHandler<ValveIndicator>((c, _) => c.Refresh());
        StateProperty.Changed.AddClassHandler<ValveIndicator>((c, _) => c.Refresh());
        StateQualityProperty.Changed.AddClassHandler<ValveIndicator>((c, _) => c.Refresh());
        PositionProperty.Changed.AddClassHandler<ValveIndicator>((c, _) => c.Refresh());
        PositionQualityProperty.Changed.AddClassHandler<ValveIndicator>((c, _) => c.Refresh());
        DecimalPlacesProperty.Changed.AddClassHandler<ValveIndicator>((c, _) => c.Refresh());
        CheckEndPositionsProperty.Changed.AddClassHandler<ValveIndicator>((c, _) => c.Refresh());
        EndpointToleranceProperty.Changed.AddClassHandler<ValveIndicator>((c, _) => c.Refresh());
        ShowPositionProperty.Changed.AddClassHandler<ValveIndicator>((c, _) => c.Refresh());
    }
    public ValveIndicator() { Focusable = false; Refresh(); }
    public string Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public ValveKind Kind { get => GetValue(KindProperty); set => SetValue(KindProperty, value); }
    public ValveState State { get => GetValue(StateProperty); set => SetValue(StateProperty, value); }
    public SignalQuality StateQuality { get => GetValue(StateQualityProperty); set => SetValue(StateQualityProperty, value); }
    public double Position { get => GetValue(PositionProperty); set => SetValue(PositionProperty, value); }
    public SignalQuality PositionQuality { get => GetValue(PositionQualityProperty); set => SetValue(PositionQualityProperty, value); }
    public Orientation Orientation { get => GetValue(OrientationProperty); set => SetValue(OrientationProperty, value); }
    /// <summary>Hide the readouts while retaining the symbol and optional analog position bar.</summary>
    public bool IsCompact { get => GetValue(IsCompactProperty); set => SetValue(IsCompactProperty, value); }
    public bool ShowPipes { get => GetValue(ShowPipesProperty); set => SetValue(ShowPipesProperty, value); }
    public bool ShowActuator { get => GetValue(ShowActuatorProperty); set => SetValue(ShowActuatorProperty, value); }
    public bool ShowPosition { get => GetValue(ShowPositionProperty); set => SetValue(ShowPositionProperty, value); }
    public int DecimalPlaces { get => GetValue(DecimalPlacesProperty); set => SetValue(DecimalPlacesProperty, value); }
    public bool CheckEndPositions { get => GetValue(CheckEndPositionsProperty); set => SetValue(CheckEndPositionsProperty, value); }
    public double EndpointTolerance { get => GetValue(EndpointToleranceProperty); set => SetValue(EndpointToleranceProperty, value); }
    public ValveReading Reading { get => _reading; private set => SetAndRaise(ReadingProperty, ref _reading, value); }
    public string StatusText { get => _statusText; private set => SetAndRaise(StatusTextProperty, ref _statusText, value); }
    public string PositionText { get => _positionText; private set => SetAndRaise(PositionTextProperty, ref _positionText, value); }
    public string PositionStatusText { get => _positionStatusText; private set => SetAndRaise(PositionStatusTextProperty, ref _positionStatusText, value); }
    public IBrush StatusBrush { get => _statusBrush; private set => SetAndRaise(StatusBrushProperty, ref _statusBrush, value); }

    private void Refresh()
    {
        var reading = ValveIndicatorModel.Evaluate(State, StateQuality, Position, PositionQuality, CheckEndPositions, EndpointTolerance);
        Reading = reading;
        StatusText = ReadoutStrings.Valve(reading.DisplayState) + (StateQuality == SignalQuality.Good ? "" : " / " + ReadoutStrings.Quality(StateQuality));
        StatusBrush = StateQuality == SignalQuality.Bad ? Red : StateQuality == SignalQuality.Unavailable ? Muted :
            reading.DisplayState == ValveState.Fault ? Red : StateQuality == SignalQuality.Uncertain ? Amber :
            reading.DisplayState == ValveState.Open ? Green : reading.DisplayState == ValveState.Transit ? Amber : Muted;
        PositionText = ValveIndicatorModel.PositionText(reading, DecimalPlaces);
        var text = ReadoutStrings.ValvePosition(reading.PositionStatus, reading.EndpointMismatch);
        if (PositionQuality != SignalQuality.Good && reading.PositionStatus != ValvePositionStatus.Uncertain)
            text += " / " + ReadoutStrings.Quality(PositionQuality);
        PositionStatusText = text;
        IndustrialAutomationMetadata.Apply(this, Title, StatusText + (ShowPosition ? "; " + PositionText + "; " + PositionStatusText : ""), "ValveIndicator");
    }
}
