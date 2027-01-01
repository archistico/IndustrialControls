using Avalonia;
using Avalonia.Controls.Primitives;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Bounded analog rotary instrument with optional operator requests. Value remains host-owned.</summary>
public sealed partial class IndustrialKnob : TemplatedControl
{
    public static readonly StyledProperty<double> MinimumProperty = AvaloniaProperty.Register<IndustrialKnob, double>(nameof(Minimum), 0);
    public static readonly StyledProperty<double> MaximumProperty = AvaloniaProperty.Register<IndustrialKnob, double>(nameof(Maximum), 100);
    public static readonly StyledProperty<double> ValueProperty = AvaloniaProperty.Register<IndustrialKnob, double>(nameof(Value), 0);
    public static readonly StyledProperty<string> TitleProperty = AvaloniaProperty.Register<IndustrialKnob, string>(nameof(Title), "INDUSTRIAL KNOB");
    public static readonly StyledProperty<string> UnitProperty = AvaloniaProperty.Register<IndustrialKnob, string>(nameof(Unit), string.Empty);
    public static readonly StyledProperty<double> StartAngleProperty = AvaloniaProperty.Register<IndustrialKnob, double>(nameof(StartAngle), -135, validate: v => double.IsFinite(v) && v is >= -180 and <= 180);
    public static readonly StyledProperty<double> SweepProperty = AvaloniaProperty.Register<IndustrialKnob, double>(nameof(Sweep), 270, validate: v => double.IsFinite(v) && v is >= 30 and <= 330);
    public static readonly StyledProperty<bool> ClockwiseProperty = AvaloniaProperty.Register<IndustrialKnob, bool>(nameof(Clockwise), true);
    public static readonly StyledProperty<int?> DetentCountProperty = AvaloniaProperty.Register<IndustrialKnob, int?>(nameof(DetentCount), null, validate: v => v is null or (>= 2 and <= 1001));
    public static readonly StyledProperty<IndustrialKnobStyle> KnobStyleProperty = AvaloniaProperty.Register<IndustrialKnob, IndustrialKnobStyle>(nameof(KnobStyle), IndustrialKnobStyle.Knurled, validate: v => Enum.IsDefined(v));
    public static readonly StyledProperty<int> MajorDivisionsProperty = AvaloniaProperty.Register<IndustrialKnob, int>(nameof(MajorDivisions), 5, validate: v => v is >= 1 and <= 12);
    public static readonly StyledProperty<int> MinorDivisionsProperty = AvaloniaProperty.Register<IndustrialKnob, int>(nameof(MinorDivisions), 5, validate: v => v is >= 1 and <= 10);
    public static readonly StyledProperty<bool> ShowScaleLabelsProperty = AvaloniaProperty.Register<IndustrialKnob, bool>(nameof(ShowScaleLabels), true);
    public static readonly StyledProperty<bool> ShowRingProperty = AvaloniaProperty.Register<IndustrialKnob, bool>(nameof(ShowRing), true);
    public static readonly StyledProperty<bool> ShowDisplayProperty = AvaloniaProperty.Register<IndustrialKnob, bool>(nameof(ShowDisplay), true);
    public static readonly StyledProperty<int> DigitsProperty = AvaloniaProperty.Register<IndustrialKnob, int>(nameof(Digits), 6, validate: v => v is >= 1 and <= 16);
    public static readonly StyledProperty<int> DecimalPlacesProperty = AvaloniaProperty.Register<IndustrialKnob, int>(nameof(DecimalPlaces), 1, validate: v => v is >= 0 and <= 8);
    public static readonly DirectProperty<IndustrialKnob, IndustrialKnobPresentation> PresentationProperty = AvaloniaProperty.RegisterDirect<IndustrialKnob, IndustrialKnobPresentation>(nameof(Presentation), c => c.Presentation);
    public static readonly DirectProperty<IndustrialKnob, string> DisplayNumberProperty = AvaloniaProperty.RegisterDirect<IndustrialKnob, string>(nameof(DisplayNumber), c => c.DisplayNumber);
    public static readonly DirectProperty<IndustrialKnob, string> DisplayDiagnosticProperty = AvaloniaProperty.RegisterDirect<IndustrialKnob, string>(nameof(DisplayDiagnostic), c => c.DisplayDiagnostic);
    public static readonly DirectProperty<IndustrialKnob, bool> HasDiagnosticProperty = AvaloniaProperty.RegisterDirect<IndustrialKnob, bool>(nameof(HasDiagnostic), c => c.HasDiagnostic);
    public static readonly DirectProperty<IndustrialKnob, string> StatusTextProperty = AvaloniaProperty.RegisterDirect<IndustrialKnob, string>(nameof(StatusText), c => c.StatusText);
    private IndustrialKnobPresentation _presentation = IndustrialKnobPresentation.Create(0, 100, 0, null, -135, 270, true);
    private string _displayNumber = "0.0";
    private string _displayDiagnostic = string.Empty;
    private bool _hasDiagnostic = false;
    private string _statusText = "READ ONLY";

    static IndustrialKnob()
    {
        MinimumProperty.Changed.AddClassHandler<IndustrialKnob>((c, _) => c.OnKnobContextChanged());
        MaximumProperty.Changed.AddClassHandler<IndustrialKnob>((c, _) => c.OnKnobContextChanged());
        ValueProperty.Changed.AddClassHandler<IndustrialKnob>((c, _) => c.OnKnobContextChanged());
        TitleProperty.Changed.AddClassHandler<IndustrialKnob>((c, _) => c.OnKnobContextChanged());
        UnitProperty.Changed.AddClassHandler<IndustrialKnob>((c, _) => c.OnKnobContextChanged());
        StartAngleProperty.Changed.AddClassHandler<IndustrialKnob>((c, _) => c.OnKnobContextChanged());
        SweepProperty.Changed.AddClassHandler<IndustrialKnob>((c, _) => c.OnKnobContextChanged());
        ClockwiseProperty.Changed.AddClassHandler<IndustrialKnob>((c, _) => c.OnKnobContextChanged());
        DetentCountProperty.Changed.AddClassHandler<IndustrialKnob>((c, _) => c.OnKnobContextChanged());
        DigitsProperty.Changed.AddClassHandler<IndustrialKnob>((c, _) => c.OnKnobContextChanged());
        DecimalPlacesProperty.Changed.AddClassHandler<IndustrialKnob>((c, _) => c.OnKnobContextChanged());
        ValueQualityProperty.Changed.AddClassHandler<IndustrialKnob>((c, _) => c.OnKnobContextChanged());
        OperatorMinimumProperty.Changed.AddClassHandler<IndustrialKnob>((c, _) => c.OnKnobContextChanged());
        OperatorMaximumProperty.Changed.AddClassHandler<IndustrialKnob>((c, _) => c.OnKnobContextChanged());
        IsInterlockedProperty.Changed.AddClassHandler<IndustrialKnob>((c, _) => c.OnKnobContextChanged());
        InterlockReasonProperty.Changed.AddClassHandler<IndustrialKnob>((c, _) => c.OnKnobContextChanged());
        ShowFeedbackProperty.Changed.AddClassHandler<IndustrialKnob>((c, _) => c.OnFeedbackChanged());
        FeedbackValueProperty.Changed.AddClassHandler<IndustrialKnob>((c, _) => c.OnFeedbackChanged());
        FeedbackQualityProperty.Changed.AddClassHandler<IndustrialKnob>((c, _) => c.OnFeedbackChanged());
        IsCommandEnabledProperty.Changed.AddClassHandler<IndustrialKnob>((c, _) => c.OnKnobContextChanged());
        RequireSetProperty.Changed.AddClassHandler<IndustrialKnob>((c, _) => c.OnKnobContextChanged());
        SmallChangeProperty.Changed.AddClassHandler<IndustrialKnob>((c, _) => c.OnKnobContextChanged());
        LargeChangeProperty.Changed.AddClassHandler<IndustrialKnob>((c, _) => c.OnKnobContextChanged());
        IsVisibleProperty.Changed.AddClassHandler<IndustrialKnob>((c, _) => { if (c._inputInitialized && !c.IsVisible) c.CancelOperatorEdit(); });
        IsEffectivelyEnabledProperty.Changed.AddClassHandler<IndustrialKnob>((c, _) => c.OnKnobContextChanged());
    }

    public IndustrialKnob()
    {
        ReadoutStrings.SetInterlockDefault(this, InterlockReasonProperty, "Operator.CommandNotPermitted");
        _inputInitialized = true;
        OnKnobContextChanged();
    }

    public double Minimum { get => GetValue(MinimumProperty); set => SetValue(MinimumProperty, value); }
    public double Maximum { get => GetValue(MaximumProperty); set => SetValue(MaximumProperty, value); }
    public double Value { get => GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    public string Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string Unit { get => GetValue(UnitProperty); set => SetValue(UnitProperty, value); }
    public double StartAngle { get => GetValue(StartAngleProperty); set => SetValue(StartAngleProperty, value); }
    public double Sweep { get => GetValue(SweepProperty); set => SetValue(SweepProperty, value); }
    public bool Clockwise { get => GetValue(ClockwiseProperty); set => SetValue(ClockwiseProperty, value); }
    public int? DetentCount { get => GetValue(DetentCountProperty); set => SetValue(DetentCountProperty, value); }
    public IndustrialKnobStyle KnobStyle { get => GetValue(KnobStyleProperty); set => SetValue(KnobStyleProperty, value); }
    public int MajorDivisions { get => GetValue(MajorDivisionsProperty); set => SetValue(MajorDivisionsProperty, value); }
    public int MinorDivisions { get => GetValue(MinorDivisionsProperty); set => SetValue(MinorDivisionsProperty, value); }
    public bool ShowScaleLabels { get => GetValue(ShowScaleLabelsProperty); set => SetValue(ShowScaleLabelsProperty, value); }
    public bool ShowRing { get => GetValue(ShowRingProperty); set => SetValue(ShowRingProperty, value); }
    public bool ShowDisplay { get => GetValue(ShowDisplayProperty); set => SetValue(ShowDisplayProperty, value); }
    public int Digits { get => GetValue(DigitsProperty); set => SetValue(DigitsProperty, value); }
    public int DecimalPlaces { get => GetValue(DecimalPlacesProperty); set => SetValue(DecimalPlacesProperty, value); }
    public IndustrialKnobPresentation Presentation => _presentation;
    public string DisplayNumber => _displayNumber;
    public string DisplayDiagnostic => _displayDiagnostic;
    public bool HasDiagnostic => _hasDiagnostic;
    public string StatusText => _statusText;

    private void RefreshPresentation()
    {
        var frame = IndustrialKnobPresentation.Create(Minimum, Maximum, Value, DetentCount, StartAngle, Sweep, Clockwise, ValueQuality);
        var numeric = frame.Format(Value, DecimalPlaces, Digits, commandEnabled: IsCommandEnabled);
        SetAndRaise(PresentationProperty, ref _presentation, frame);
        SetAndRaise(DisplayNumberProperty, ref _displayNumber, numeric.Number);
        SetAndRaise(DisplayDiagnosticProperty, ref _displayDiagnostic, numeric.Diagnostic);
        SetAndRaise(HasDiagnosticProperty, ref _hasDiagnostic, numeric.Diagnostic.Length != 0);
        SetAndRaise(StatusTextProperty, ref _statusText, numeric.Status);
        RefreshFeedback();
        RefreshOperatorPresentation();
    }
}
