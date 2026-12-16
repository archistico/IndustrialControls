using System.Globalization;
using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Passive level indication with two geometric silhouettes and optional hysteretic thresholds.</summary>
public sealed class TankDisplay : TemplatedControl
{
    private static readonly IImmutableBrush Muted = new ImmutableSolidColorBrush(Color.Parse("#A8ADA8"));
    private static readonly IImmutableBrush Normal = new ImmutableSolidColorBrush(Industrial90Palette.Green);
    private static readonly IImmutableBrush Caution = new ImmutableSolidColorBrush(Industrial90Palette.SignalAmber);
    private static readonly IImmutableBrush Warning = new ImmutableSolidColorBrush(Industrial90Palette.Red);
    public static readonly StyledProperty<bool> IsCompactProperty = AvaloniaProperty.Register<TankDisplay, bool>(nameof(IsCompact));
    public static readonly StyledProperty<double> MinimumProperty = AvaloniaProperty.Register<TankDisplay, double>(nameof(Minimum), 0.0);
    public static readonly StyledProperty<double> MaximumProperty = AvaloniaProperty.Register<TankDisplay, double>(nameof(Maximum), 100.0);
    public static readonly StyledProperty<double> ValueProperty = AvaloniaProperty.Register<TankDisplay, double>(nameof(Value), double.NaN);
    public static readonly StyledProperty<SignalQuality> QualityProperty = AvaloniaProperty.Register<TankDisplay, SignalQuality>(nameof(Quality), SignalQuality.Good, validate: v => Enum.IsDefined(v));
    public static readonly StyledProperty<TankThresholds?> ThresholdsProperty = AvaloniaProperty.Register<TankDisplay, TankThresholds?>(nameof(Thresholds), null);
    public static readonly StyledProperty<string> TitleProperty = AvaloniaProperty.Register<TankDisplay, string>(nameof(Title), "TANK LEVEL");
    public static readonly StyledProperty<string> UnitProperty = AvaloniaProperty.Register<TankDisplay, string>(nameof(Unit), "%");
    public static readonly StyledProperty<int> DecimalPlacesProperty = AvaloniaProperty.Register<TankDisplay, int>(nameof(DecimalPlaces), 1, validate: v => v is >= 0 and <= 8);
    public static readonly StyledProperty<TankShape> ShapeProperty = AvaloniaProperty.Register<TankDisplay, TankShape>(nameof(Shape), TankShape.RoundedRectangle, validate: v => Enum.IsDefined(v));
    public static readonly StyledProperty<TankMaterial> MaterialProperty = AvaloniaProperty.Register<TankDisplay, TankMaterial>(nameof(Material), TankMaterial.Liquid, validate: v => Enum.IsDefined(v));
    public static readonly StyledProperty<double> AspectRatioProperty = AvaloniaProperty.Register<TankDisplay, double>(nameof(AspectRatio), 0.8, validate: v => v is >= 0.35 and <= 3);
    public static readonly StyledProperty<double> CornerFractionProperty = AvaloniaProperty.Register<TankDisplay, double>(nameof(CornerFraction), 0.14, validate: v => v is >= 0 and <= 0.5);
    public static readonly StyledProperty<IBrush> FillBrushProperty = AvaloniaProperty.Register<TankDisplay, IBrush>(nameof(FillBrush), new ImmutableSolidColorBrush(Color.Parse("#477E96")));
    public static readonly DirectProperty<TankDisplay, TankReading> ReadingProperty = AvaloniaProperty.RegisterDirect<TankDisplay, TankReading>(nameof(Reading), c => c.Reading);
    public static readonly DirectProperty<TankDisplay, double> NormalizedLevelProperty = AvaloniaProperty.RegisterDirect<TankDisplay, double>(nameof(NormalizedLevel), c => c.NormalizedLevel);
    public static readonly DirectProperty<TankDisplay, TankLevelState> LevelStateProperty = AvaloniaProperty.RegisterDirect<TankDisplay, TankLevelState>(nameof(LevelState), c => c.LevelState);
    public static readonly DirectProperty<TankDisplay, string> FormattedValueProperty = AvaloniaProperty.RegisterDirect<TankDisplay, string>(nameof(FormattedValue), c => c.FormattedValue);
    public static readonly DirectProperty<TankDisplay, string> StatusTextProperty = AvaloniaProperty.RegisterDirect<TankDisplay, string>(nameof(StatusText), c => c.StatusText);
    public static readonly DirectProperty<TankDisplay, IBrush> StatusBrushProperty = AvaloniaProperty.RegisterDirect<TankDisplay, IBrush>(nameof(StatusBrush), c => c.StatusBrush);

    private TankAlarmBits _active;
    private TankReading _reading = new(0, 100, double.NaN, SignalQuality.Good, double.NaN, TankLevelState.Unknown, true, null);
    private double _normalizedLevel = double.NaN;
    private TankLevelState _levelState = TankLevelState.Unknown;
    private string _formattedValue = "--";
    private string _statusText = "UNKNOWN";
    private IBrush _statusBrush = Muted;

    static TankDisplay()
    {
        MinimumProperty.Changed.AddClassHandler<TankDisplay>((c, _) => c.Refresh(true));
        MaximumProperty.Changed.AddClassHandler<TankDisplay>((c, _) => c.Refresh(true));
        ValueProperty.Changed.AddClassHandler<TankDisplay>((c, _) => c.Refresh(false));
        QualityProperty.Changed.AddClassHandler<TankDisplay>((c, _) => c.Refresh(false));
        ThresholdsProperty.Changed.AddClassHandler<TankDisplay>((c, _) => c.Refresh(true));
        TitleProperty.Changed.AddClassHandler<TankDisplay>((c, _) => c.Refresh(false));
        UnitProperty.Changed.AddClassHandler<TankDisplay>((c, _) => c.Refresh(false));
        DecimalPlacesProperty.Changed.AddClassHandler<TankDisplay>((c, _) => c.Refresh(false));
    }

    public TankDisplay() => Refresh(true);

    /// <summary>Hide both lower readouts while retaining the title, scale and alarm rim.</summary>
    public bool IsCompact { get => GetValue(IsCompactProperty); set => SetValue(IsCompactProperty, value); }
    public double Minimum { get => GetValue(MinimumProperty); set => SetValue(MinimumProperty, value); }
    public double Maximum { get => GetValue(MaximumProperty); set => SetValue(MaximumProperty, value); }
    public double Value { get => GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    public SignalQuality Quality { get => GetValue(QualityProperty); set => SetValue(QualityProperty, value); }
    public TankThresholds? Thresholds { get => GetValue(ThresholdsProperty); set => SetValue(ThresholdsProperty, value); }
    public string Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string Unit { get => GetValue(UnitProperty); set => SetValue(UnitProperty, value); }
    public int DecimalPlaces { get => GetValue(DecimalPlacesProperty); set => SetValue(DecimalPlacesProperty, value); }
    public TankShape Shape { get => GetValue(ShapeProperty); set => SetValue(ShapeProperty, value); }
    public TankMaterial Material { get => GetValue(MaterialProperty); set => SetValue(MaterialProperty, value); }
    public double AspectRatio { get => GetValue(AspectRatioProperty); set => SetValue(AspectRatioProperty, value); }
    public double CornerFraction { get => GetValue(CornerFractionProperty); set => SetValue(CornerFractionProperty, value); }
    public IBrush FillBrush { get => GetValue(FillBrushProperty); set => SetValue(FillBrushProperty, value); }
    public TankReading Reading { get => _reading; private set => SetAndRaise(ReadingProperty, ref _reading, value); }
    public double NormalizedLevel { get => _normalizedLevel; private set => SetAndRaise(NormalizedLevelProperty, ref _normalizedLevel, value); }
    public TankLevelState LevelState { get => _levelState; private set => SetAndRaise(LevelStateProperty, ref _levelState, value); }
    public string FormattedValue { get => _formattedValue; private set => SetAndRaise(FormattedValueProperty, ref _formattedValue, value); }
    public string StatusText { get => _statusText; private set => SetAndRaise(StatusTextProperty, ref _statusText, value); }
    public IBrush StatusBrush { get => _statusBrush; private set => SetAndRaise(StatusBrushProperty, ref _statusBrush, value); }

    private void Refresh(bool resetAlarms)
    {
        if (resetAlarms) _active = TankAlarmBits.None;
        var reading = TankLevelModel.Evaluate(Minimum, Maximum, Value, Quality, Thresholds, ref _active);
        Reading = reading;
        NormalizedLevel = reading.NormalizedLevel;
        LevelState = reading.State;
        var numeric = reading.HasLevel ? Value.ToString("F" + DecimalPlaces, CultureInfo.InvariantCulture) : "--";
        FormattedValue = string.IsNullOrWhiteSpace(Unit) ? numeric : numeric + " " + Unit;
        var status = ReadoutStrings.Tank(reading.State);
        StatusText = Quality == SignalQuality.Good ? status : status + " / " + ReadoutStrings.Quality(Quality);
        StatusBrush = reading.State switch
        {
            TankLevelState.LowLow or TankLevelState.HighHigh or TankLevelState.BelowRange or TankLevelState.AboveRange or TankLevelState.InvalidConfiguration => Warning,
            TankLevelState.Low or TankLevelState.High => Caution,
            TankLevelState.Normal => Normal,
            _ => Quality == SignalQuality.Uncertain ? Caution : Quality == SignalQuality.Bad ? Warning : Muted
        };
        IndustrialAutomationMetadata.Apply(this, Title, FormattedValue + "; " + StatusText, "TankDisplay");
    }
}
