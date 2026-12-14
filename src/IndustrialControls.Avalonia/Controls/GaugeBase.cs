using System;
using System.Globalization;
using System.Threading;
using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace IndustrialControls.Avalonia.Controls;

public abstract class GaugeBase : TemplatedControl
{
    private static readonly string[] NumericFormats =
    {
        "F0", "F1", "F2", "F3", "F4",
        "F5", "F6", "F7", "F8"
    };

    private static readonly IBrush NormalBrush =
        new ImmutableSolidColorBrush(Industrial90Palette.Green);
    private static readonly IBrush CautionBrush =
        new ImmutableSolidColorBrush(Industrial90Palette.Yellow);
    private static readonly IBrush WarningBrush =
        new ImmutableSolidColorBrush(Industrial90Palette.Red);
    private static readonly IBrush OutOfRangeBrush =
        new ImmutableSolidColorBrush(Industrial90Palette.Magenta);
    private static readonly IBrush UnavailableBrush =
        new ImmutableSolidColorBrush(Industrial90Palette.UnavailableGray);

    public static readonly StyledProperty<double> MinimumProperty =
        AvaloniaProperty.Register<GaugeBase, double>(
            nameof(Minimum),
            0.0);

    public static readonly StyledProperty<double> MaximumProperty =
        AvaloniaProperty.Register<GaugeBase, double>(
            nameof(Maximum),
            100.0);

    public static readonly StyledProperty<double> ValueProperty =
        AvaloniaProperty.Register<GaugeBase, double>(
            nameof(Value),
            0.0);

    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<GaugeBase, string>(
            nameof(Title),
            string.Empty);

    public static readonly StyledProperty<string> UnitProperty =
        AvaloniaProperty.Register<GaugeBase, string>(
            nameof(Unit),
            string.Empty);

    public static readonly StyledProperty<int> DecimalPlacesProperty =
        AvaloniaProperty.Register<GaugeBase, int>(
            nameof(DecimalPlaces),
            1,
            validate: value => value is >= 0 and <= 8);

    public static readonly StyledProperty<double> CautionLowProperty =
        AvaloniaProperty.Register<GaugeBase, double>(
            nameof(CautionLow),
            double.NaN);

    public static readonly StyledProperty<double> CautionHighProperty =
        AvaloniaProperty.Register<GaugeBase, double>(
            nameof(CautionHigh),
            double.NaN);

    public static readonly StyledProperty<double> WarningLowProperty =
        AvaloniaProperty.Register<GaugeBase, double>(
            nameof(WarningLow),
            double.NaN);

    public static readonly StyledProperty<double> WarningHighProperty =
        AvaloniaProperty.Register<GaugeBase, double>(
            nameof(WarningHigh),
            double.NaN);

    public static readonly StyledProperty<bool> IsAvailableProperty =
        AvaloniaProperty.Register<GaugeBase, bool>(
            nameof(IsAvailable),
            true);

    public static readonly DirectProperty<GaugeBase, double> NormalizedValueProperty =
        AvaloniaProperty.RegisterDirect<GaugeBase, double>(
            nameof(NormalizedValue),
            control => control.NormalizedValue);

    public static readonly DirectProperty<GaugeBase, double> PercentageProperty =
        AvaloniaProperty.RegisterDirect<GaugeBase, double>(
            nameof(Percentage),
            control => control.Percentage);

    public static readonly DirectProperty<GaugeBase, string> FormattedValueProperty =
        AvaloniaProperty.RegisterDirect<GaugeBase, string>(
            nameof(FormattedValue),
            control => control.FormattedValue);

    public static readonly DirectProperty<GaugeBase, bool> HasReadingProperty =
        AvaloniaProperty.RegisterDirect<GaugeBase, bool>(nameof(HasReading), control => control.HasReading);

    public static readonly DirectProperty<GaugeBase, GaugeStatus> StatusProperty =
        AvaloniaProperty.RegisterDirect<GaugeBase, GaugeStatus>(
            nameof(Status),
            control => control.Status);

    public static readonly DirectProperty<GaugeBase, IBrush> StatusBrushProperty =
        AvaloniaProperty.RegisterDirect<GaugeBase, IBrush>(
            nameof(StatusBrush),
            control => control.StatusBrush);

    private readonly SynchronizationContext? _automationContext;
    private readonly SendOrPostCallback _flushAutomationMetadataCallback;

    private bool _hasReading;
    private double _normalizedValue;
    private double _percentage;
    private string _formattedValue = "0.0";
    private GaugeStatus _status = GaugeStatus.Normal;
    private IBrush _statusBrush = NormalBrush;
    private string _numericFormat = "F1";
    private string _unitSuffix = string.Empty;
    private bool _automationRefreshPending;

    static GaugeBase()
    {
        MinimumProperty.Changed.AddClassHandler<GaugeBase>(
            (control, _) => control.RefreshGaugeState(true));
        MaximumProperty.Changed.AddClassHandler<GaugeBase>(
            (control, _) => control.RefreshGaugeState(true));
        ValueProperty.Changed.AddClassHandler<GaugeBase>(
            (control, _) => control.RefreshGaugeState(false));
        TitleProperty.Changed.AddClassHandler<GaugeBase>(
            (control, _) => control.RefreshGaugeState(true));
        UnitProperty.Changed.AddClassHandler<GaugeBase>(
            (control, _) => control.RefreshFormattingAndState());
        DecimalPlacesProperty.Changed.AddClassHandler<GaugeBase>(
            (control, _) => control.RefreshFormattingAndState());
        CautionLowProperty.Changed.AddClassHandler<GaugeBase>(
            (control, _) => control.RefreshGaugeState(true));
        CautionHighProperty.Changed.AddClassHandler<GaugeBase>(
            (control, _) => control.RefreshGaugeState(true));
        WarningLowProperty.Changed.AddClassHandler<GaugeBase>(
            (control, _) => control.RefreshGaugeState(true));
        WarningHighProperty.Changed.AddClassHandler<GaugeBase>(
            (control, _) => control.RefreshGaugeState(true));
        IsAvailableProperty.Changed.AddClassHandler<GaugeBase>(
            (control, _) => control.RefreshGaugeState(true));
    }

    protected GaugeBase()
    {
        _automationContext = SynchronizationContext.Current;
        _flushAutomationMetadataCallback =
            static state => ((GaugeBase)state!).FlushAutomationMetadata();

        RefreshFormattingCache();

        // Avoid virtual dispatch during base construction.
        RefreshGaugeStateCore(
            Value,
            refreshAutomationImmediately: true);
    }

    public double Minimum
    {
        get => GetValue(MinimumProperty);
        set => SetValue(MinimumProperty, value);
    }

    public double Maximum
    {
        get => GetValue(MaximumProperty);
        set => SetValue(MaximumProperty, value);
    }

    public double Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string Unit
    {
        get => GetValue(UnitProperty);
        set => SetValue(UnitProperty, value);
    }

    public int DecimalPlaces
    {
        get => GetValue(DecimalPlacesProperty);
        set => SetValue(DecimalPlacesProperty, value);
    }

    public double CautionLow
    {
        get => GetValue(CautionLowProperty);
        set => SetValue(CautionLowProperty, value);
    }

    public double CautionHigh
    {
        get => GetValue(CautionHighProperty);
        set => SetValue(CautionHighProperty, value);
    }

    public double WarningLow
    {
        get => GetValue(WarningLowProperty);
        set => SetValue(WarningLowProperty, value);
    }

    public double WarningHigh
    {
        get => GetValue(WarningHighProperty);
        set => SetValue(WarningHighProperty, value);
    }

    public bool IsAvailable
    {
        get => GetValue(IsAvailableProperty);
        set => SetValue(IsAvailableProperty, value);
    }

    public double NormalizedValue
    {
        get => _normalizedValue;
        private set => SetAndRaise(
            NormalizedValueProperty,
            ref _normalizedValue,
            value);
    }

    public double Percentage
    {
        get => _percentage;
        private set => SetAndRaise(
            PercentageProperty,
            ref _percentage,
            value);
    }

    public string FormattedValue
    {
        get => _formattedValue;
        private set => SetAndRaise(
            FormattedValueProperty,
            ref _formattedValue,
            value);
    }

    /// <summary>True when the host marks the reading available and the value and scale are valid.
    /// A finite out-of-range reading is still a reading.</summary>
    public bool HasReading
    {
        get => _hasReading;
        private set => SetAndRaise(HasReadingProperty, ref _hasReading, value);
    }

    public GaugeStatus Status
    {
        get => _status;
        private set => SetAndRaise(
            StatusProperty,
            ref _status,
            value);
    }

    public IBrush StatusBrush
    {
        get => _statusBrush;
        private set => SetAndRaise(
            StatusBrushProperty,
            ref _statusBrush,
            value);
    }

    /// <summary>
    /// Returns the value evaluated against the gauge scale and thresholds.
    /// Standard gauges use <see cref="Value"/>; specialized gauges may
    /// evaluate a derived quantity.
    /// </summary>
    protected virtual double GetGaugeEvaluationValue() => Value;

    /// <summary>
    /// Recalculates scale position, status and accessibility metadata.
    /// </summary>
    protected void RefreshGaugeState(
        bool refreshAutomationImmediately = true) =>
        RefreshGaugeStateCore(
            GetGaugeEvaluationValue(),
            refreshAutomationImmediately);

    private void RefreshFormattingAndState()
    {
        RefreshFormattingCache();
        RefreshGaugeState(true);
    }

    private void RefreshFormattingCache()
    {
        _numericFormat = NumericFormats[DecimalPlaces];

        _unitSuffix = string.IsNullOrWhiteSpace(Unit)
            ? string.Empty
            : string.Concat(" ", Unit);
    }

    private void RefreshGaugeStateCore(
        double evaluatedValue,
        bool refreshAutomationImmediately)
    {
        var valid = InstrumentScale.TryNormalize(evaluatedValue, Minimum, Maximum, out var fraction)
            && double.IsFinite(Value);

        NormalizedValue = valid ? fraction : 0;
        Percentage = NormalizedValue * 100.0;
        HasReading = valid && IsAvailable;
        FormattedValue = HasReading
            ? string.Concat(Value.ToString(_numericFormat, CultureInfo.InvariantCulture), _unitSuffix)
            : "—";

        var previousStatus = Status;
        Status = HasReading ? CalculateStatus(evaluatedValue) : GaugeStatus.Unavailable;
        StatusBrush = GetStatusBrush(Status);

        if (refreshAutomationImmediately ||
            (previousStatus == GaugeStatus.Unavailable) != (Status == GaugeStatus.Unavailable))
        {
            RefreshAutomationMetadata();
        }
        else
        {
            RequestAutomationMetadataRefresh();
        }
    }

    private GaugeStatus CalculateStatus(double evaluatedValue)
    {
        if (!IsAvailable)
        {
            return GaugeStatus.Unavailable;
        }

        if (evaluatedValue < Minimum ||
            evaluatedValue > Maximum)
        {
            return GaugeStatus.OutOfRange;
        }

        return new GaugeThresholds(CautionLow, CautionHigh, WarningLow, WarningHigh)
            .Evaluate(evaluatedValue);
    }

    private void RequestAutomationMetadataRefresh()
    {
        if (_automationRefreshPending)
        {
            return;
        }

        if (_automationContext is null)
        {
            RefreshAutomationMetadata();
            return;
        }

        _automationRefreshPending = true;
        _automationContext.Post(
            _flushAutomationMetadataCallback,
            this);
    }

    private void FlushAutomationMetadata()
    {
        _automationRefreshPending = false;
        RefreshAutomationMetadata();
    }

    private void RefreshAutomationMetadata()
    {
        IndustrialAutomationMetadata.Apply(
            this,
            Title,
            string.Concat(
                FormattedValue,
                "; status ",
                Status),
            "Gauge");
    }

    private static IBrush GetStatusBrush(GaugeStatus status) =>
        status switch
        {
            GaugeStatus.Caution => CautionBrush,
            GaugeStatus.Warning => WarningBrush,
            GaugeStatus.OutOfRange => OutOfRangeBrush,
            GaugeStatus.Unavailable => UnavailableBrush,
            _ => NormalBrush
        };
}
