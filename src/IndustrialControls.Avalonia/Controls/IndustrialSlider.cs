using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>
/// Slider industriale per valori di riferimento, limiti e comandi analogici.
/// </summary>
public sealed partial class IndustrialSlider : Slider
{
    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<IndustrialSlider, string>(nameof(Title), string.Empty);

    public static readonly StyledProperty<string> UnitProperty =
        AvaloniaProperty.Register<IndustrialSlider, string>(nameof(Unit), string.Empty);

    public static readonly StyledProperty<int> DecimalPlacesProperty =
        AvaloniaProperty.Register<IndustrialSlider, int>(
            nameof(DecimalPlaces), 1, validate: value => value is >= 0 and <= 8);

    public static readonly StyledProperty<bool> IsInterlockedProperty =
        AvaloniaProperty.Register<IndustrialSlider, bool>(nameof(IsInterlocked));

    public static readonly StyledProperty<string> InterlockReasonProperty =
        AvaloniaProperty.Register<IndustrialSlider, string>(
            nameof(InterlockReason), "COMMAND NOT PERMITTED");

    public static readonly DirectProperty<IndustrialSlider, string> FormattedValueProperty =
        AvaloniaProperty.RegisterDirect<IndustrialSlider, string>(
            nameof(FormattedValue), control => control.FormattedValue);

    public static readonly DirectProperty<IndustrialSlider, string> InterlockTextProperty =
        AvaloniaProperty.RegisterDirect<IndustrialSlider, string>(
            nameof(InterlockText), control => control.InterlockText);

    public static readonly StyledProperty<bool> ShowFeedbackProperty = AvaloniaProperty.Register<IndustrialSlider, bool>(nameof(ShowFeedback));
    public static readonly StyledProperty<double?> FeedbackValueProperty = AvaloniaProperty.Register<IndustrialSlider, double?>(nameof(FeedbackValue));
    public static readonly StyledProperty<SignalQuality> FeedbackQualityProperty = AvaloniaProperty.Register<IndustrialSlider, SignalQuality>(nameof(FeedbackQuality), SignalQuality.Good, validate: v => Enum.IsDefined(v));
    public static readonly StyledProperty<double?> DeviationThresholdProperty = AvaloniaProperty.Register<IndustrialSlider, double?>(nameof(DeviationThreshold), validate: v => v is null || (double.IsFinite(v.Value) && v.Value >= 0));
    public static readonly StyledProperty<bool> ShowScaleProperty = AvaloniaProperty.Register<IndustrialSlider, bool>(nameof(ShowScale));
    public static readonly StyledProperty<int> ScaleDivisionsProperty = AvaloniaProperty.Register<IndustrialSlider, int>(nameof(ScaleDivisions), 4, validate: v => v is >= 1 and <= 20);
    public static readonly StyledProperty<bool> IsReadOnlyProperty = AvaloniaProperty.Register<IndustrialSlider, bool>(nameof(IsReadOnly));
    public static readonly DirectProperty<IndustrialSlider, SliderFeedbackReading> FeedbackReadingProperty = AvaloniaProperty.RegisterDirect<IndustrialSlider, SliderFeedbackReading>(nameof(FeedbackReading), c => c.FeedbackReading);
    public static readonly DirectProperty<IndustrialSlider, string> FeedbackTextProperty = AvaloniaProperty.RegisterDirect<IndustrialSlider, string>(nameof(FeedbackText), c => c.FeedbackText);
    public static readonly DirectProperty<IndustrialSlider, string> FeedbackStatusTextProperty = AvaloniaProperty.RegisterDirect<IndustrialSlider, string>(nameof(FeedbackStatusText), c => c.FeedbackStatusText);
    public static readonly DirectProperty<IndustrialSlider, bool> ShowInstrumentScaleProperty = AvaloniaProperty.RegisterDirect<IndustrialSlider, bool>(nameof(ShowInstrumentScale), c => c.ShowInstrumentScale);
    public static readonly DirectProperty<IndustrialSlider, bool> ShowLegacyEndpointsProperty = AvaloniaProperty.RegisterDirect<IndustrialSlider, bool>(nameof(ShowLegacyEndpoints), c => c.ShowLegacyEndpoints);

    private SliderFeedbackReading _feedbackReading = new(SliderFeedbackState.Hidden, null, null, null, null);
    private string _feedbackText = string.Empty, _feedbackStatusText = string.Empty;
    private bool _showInstrumentScale, _showLegacyEndpoints = true;

    public bool ShowFeedback { get => GetValue(ShowFeedbackProperty); set => SetValue(ShowFeedbackProperty, value); }
    public double? FeedbackValue { get => GetValue(FeedbackValueProperty); set => SetValue(FeedbackValueProperty, value); }
    public SignalQuality FeedbackQuality { get => GetValue(FeedbackQualityProperty); set => SetValue(FeedbackQualityProperty, value); }
    public double? DeviationThreshold { get => GetValue(DeviationThresholdProperty); set => SetValue(DeviationThresholdProperty, value); }
    public bool ShowScale { get => GetValue(ShowScaleProperty); set => SetValue(ShowScaleProperty, value); }
    public int ScaleDivisions { get => GetValue(ScaleDivisionsProperty); set => SetValue(ScaleDivisionsProperty, value); }
    public bool IsReadOnly { get => GetValue(IsReadOnlyProperty); set => SetValue(IsReadOnlyProperty, value); }
    public SliderFeedbackReading FeedbackReading { get => _feedbackReading; private set => SetAndRaise(FeedbackReadingProperty, ref _feedbackReading, value); }
    public string FeedbackText { get => _feedbackText; private set => SetAndRaise(FeedbackTextProperty, ref _feedbackText, value); }
    public string FeedbackStatusText { get => _feedbackStatusText; private set => SetAndRaise(FeedbackStatusTextProperty, ref _feedbackStatusText, value); }
    public bool ShowInstrumentScale { get => _showInstrumentScale; private set => SetAndRaise(ShowInstrumentScaleProperty, ref _showInstrumentScale, value); }
    public bool ShowLegacyEndpoints { get => _showLegacyEndpoints; private set => SetAndRaise(ShowLegacyEndpointsProperty, ref _showLegacyEndpoints, value); }

    private string _formattedValue = "0.0";
    private string _interlockText = string.Empty;

    static IndustrialSlider()
    {
        // RangeBase already supplies 0–100, SmallChange=1 and LargeChange=10;
        // Slider supplies Focusable=true. Keep the industrial snap defaults
        // at metadata priority so application styles can override them.
        TickFrequencyProperty.OverrideDefaultValue<IndustrialSlider>(1.0);
        IsSnapToTickEnabledProperty.OverrideDefaultValue<IndustrialSlider>(true);
        // Coercion preserves the host's local value/style/binding while blocking input.
        IsEnabledProperty.OverrideMetadata<IndustrialSlider>(new(coerce: (o, v) =>
            v && !((IndustrialSlider)o).IsInterlocked && !((IndustrialSlider)o).IsReadOnly));
        IsEffectivelyEnabledProperty.Changed.AddClassHandler<IndustrialSlider>((c, _) => c.RefreshState());
        IsReadOnlyProperty.Changed.AddClassHandler<IndustrialSlider>((c, _) => c.RefreshState());
        ShowFeedbackProperty.Changed.AddClassHandler<IndustrialSlider>((c, _) => c.RefreshState());
        FeedbackValueProperty.Changed.AddClassHandler<IndustrialSlider>((c, _) => c.RefreshState());
        FeedbackQualityProperty.Changed.AddClassHandler<IndustrialSlider>((c, _) => c.RefreshState());
        DeviationThresholdProperty.Changed.AddClassHandler<IndustrialSlider>((c, _) => c.RefreshState());
        MinimumProperty.Changed.AddClassHandler<IndustrialSlider>((c, _) => c.RefreshState());
        MaximumProperty.Changed.AddClassHandler<IndustrialSlider>((c, _) => c.RefreshState());
        ShowScaleProperty.Changed.AddClassHandler<IndustrialSlider>((c, _) => c.RefreshState());
        OrientationProperty.Changed.AddClassHandler<IndustrialSlider>((c, _) => c.RefreshState());
        RangeBase.ValueProperty.Changed.AddClassHandler<IndustrialSlider>(
            (control, _) => control.RefreshState());
        TitleProperty.Changed.AddClassHandler<IndustrialSlider>(
            (control, _) => control.RefreshState());
        UnitProperty.Changed.AddClassHandler<IndustrialSlider>(
            (control, _) => control.RefreshState());
        DecimalPlacesProperty.Changed.AddClassHandler<IndustrialSlider>(
            (control, _) => control.RefreshState());
        IsInterlockedProperty.Changed.AddClassHandler<IndustrialSlider>(
            (control, _) => control.RefreshState());
        InterlockReasonProperty.Changed.AddClassHandler<IndustrialSlider>(
            (control, _) => control.RefreshState());
    }

    public IndustrialSlider()
    {
        RefreshState();
        InitializeOperatorInput();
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

    public bool IsInterlocked
    {
        get => GetValue(IsInterlockedProperty);
        set => SetValue(IsInterlockedProperty, value);
    }

    public string InterlockReason
    {
        get => GetValue(InterlockReasonProperty);
        set => SetValue(InterlockReasonProperty, value);
    }

    public string FormattedValue
    {
        get => _formattedValue;
        private set => SetAndRaise(FormattedValueProperty, ref _formattedValue, value);
    }

    public string InterlockText
    {
        get => _interlockText;
        private set => SetAndRaise(InterlockTextProperty, ref _interlockText, value);
    }

    private void RefreshState()
    {
        var format = "F" + DecimalPlaces.ToString(CultureInfo.InvariantCulture);
        FormattedValue = string.Concat(
            Value.ToString(format, CultureInfo.InvariantCulture),
            string.IsNullOrWhiteSpace(Unit) ? string.Empty : " " + Unit);

        CoerceValue(IsEnabledProperty);

        if (IsInterlocked)
        {
            PseudoClasses.Add(":interlocked");
        }
        else
        {
            PseudoClasses.Remove(":interlocked");
        }

        ShowInstrumentScale = ShowScale || ShowFeedback || Orientation == global::Avalonia.Layout.Orientation.Vertical;
        ShowLegacyEndpoints = !ShowInstrumentScale;
        FeedbackReading = IndustrialSliderModel.Evaluate(ShowFeedback, Value, FeedbackValue,
            FeedbackQuality, Minimum, Maximum, DeviationThreshold);
        FeedbackText = FeedbackReading.NormalizedFeedback.HasValue ||
            FeedbackReading.State == SliderFeedbackState.InvalidScale && FeedbackValue is double raw && double.IsFinite(raw)
            ? string.Concat("PV ", FeedbackValue!.Value.ToString(format, CultureInfo.InvariantCulture),
                string.IsNullOrWhiteSpace(Unit) ? string.Empty : " " + Unit)
            : "PV —";
        var feedbackStatus = FeedbackReading.State switch
        {
            SliderFeedbackState.Hidden => string.Empty,
            SliderFeedbackState.Missing => "FEEDBACK MISSING",
            SliderFeedbackState.Invalid => "FEEDBACK INVALID",
            SliderFeedbackState.Bad => "FEEDBACK BAD",
            SliderFeedbackState.Unavailable => "FEEDBACK UNAVAILABLE",
            SliderFeedbackState.Uncertain => "FEEDBACK UNCERTAIN",
            SliderFeedbackState.BelowRange => "PV BELOW RANGE",
            SliderFeedbackState.AboveRange => "PV ABOVE RANGE",
            SliderFeedbackState.InvalidScale => "INVALID SCALE",
            SliderFeedbackState.Deviation => "DEVIATION",
            _ => "FEEDBACK GOOD"
        };
        if (FeedbackReading.AbsoluteDeviation is double delta)
            feedbackStatus += " · Δ " + delta.ToString(format, CultureInfo.InvariantCulture) +
                (string.IsNullOrWhiteSpace(Unit) ? string.Empty : " " + Unit);

        FeedbackStatusText = feedbackStatus;
        RefreshAutomationMetadata();
    }

    private void RefreshAutomationMetadata()
    {
        IndustrialAutomationMetadata.Apply(
            this,
            Title,
            FormattedValue + "; " + InterlockText +
                (HasManagedInput ? "; " + OperatorStatusText : string.Empty) +
                (ShowFeedback ? "; " + FeedbackText + "; " + FeedbackStatusText : string.Empty),
            "IndustrialSlider");
    }
}
