using System.Globalization;
using Avalonia;

namespace IndustrialControls.Avalonia.Controls;

public sealed partial class IndustrialKnob
{
    public static readonly StyledProperty<SignalQuality> ValueQualityProperty = AvaloniaProperty.Register<IndustrialKnob, SignalQuality>(nameof(ValueQuality), SignalQuality.Good, validate: v => Enum.IsDefined(v));
    public static readonly StyledProperty<bool> ShowFeedbackProperty = AvaloniaProperty.Register<IndustrialKnob, bool>(nameof(ShowFeedback));
    public static readonly StyledProperty<double?> FeedbackValueProperty = AvaloniaProperty.Register<IndustrialKnob, double?>(nameof(FeedbackValue));
    public static readonly StyledProperty<SignalQuality> FeedbackQualityProperty = AvaloniaProperty.Register<IndustrialKnob, SignalQuality>(nameof(FeedbackQuality), SignalQuality.Good, validate: v => Enum.IsDefined(v));
    public static readonly StyledProperty<double?> OperatorMinimumProperty = AvaloniaProperty.Register<IndustrialKnob, double?>(nameof(OperatorMinimum));
    public static readonly StyledProperty<double?> OperatorMaximumProperty = AvaloniaProperty.Register<IndustrialKnob, double?>(nameof(OperatorMaximum));
    public static readonly StyledProperty<bool> IsInterlockedProperty = AvaloniaProperty.Register<IndustrialKnob, bool>(nameof(IsInterlocked));
    public static readonly StyledProperty<string> InterlockReasonProperty = AvaloniaProperty.Register<IndustrialKnob, string>(nameof(InterlockReason), "COMMAND NOT PERMITTED");
    public static readonly DirectProperty<IndustrialKnob, IndustrialKnobPresentation?> FeedbackPresentationProperty = AvaloniaProperty.RegisterDirect<IndustrialKnob, IndustrialKnobPresentation?>(nameof(FeedbackPresentation), c => c.FeedbackPresentation);
    public static readonly DirectProperty<IndustrialKnob, string> FeedbackNumberProperty = AvaloniaProperty.RegisterDirect<IndustrialKnob, string>(nameof(FeedbackNumber), c => c.FeedbackNumber);
    public static readonly DirectProperty<IndustrialKnob, string> FeedbackDiagnosticProperty = AvaloniaProperty.RegisterDirect<IndustrialKnob, string>(nameof(FeedbackDiagnostic), c => c.FeedbackDiagnostic);
    public static readonly DirectProperty<IndustrialKnob, bool> HasFeedbackDiagnosticProperty = AvaloniaProperty.RegisterDirect<IndustrialKnob, bool>(nameof(HasFeedbackDiagnostic), c => c.HasFeedbackDiagnostic);
    public static readonly DirectProperty<IndustrialKnob, string> FeedbackStatusTextProperty = AvaloniaProperty.RegisterDirect<IndustrialKnob, string>(nameof(FeedbackStatusText), c => c.FeedbackStatusText);
    public static readonly DirectProperty<IndustrialKnob, string> LimitsTextProperty = AvaloniaProperty.RegisterDirect<IndustrialKnob, string>(nameof(LimitsText), c => c.LimitsText);

    public SignalQuality ValueQuality { get => GetValue(ValueQualityProperty); set => SetValue(ValueQualityProperty, value); }
    public bool ShowFeedback { get => GetValue(ShowFeedbackProperty); set => SetValue(ShowFeedbackProperty, value); }
    public double? FeedbackValue { get => GetValue(FeedbackValueProperty); set => SetValue(FeedbackValueProperty, value); }
    public SignalQuality FeedbackQuality { get => GetValue(FeedbackQualityProperty); set => SetValue(FeedbackQualityProperty, value); }
    public double? OperatorMinimum { get => GetValue(OperatorMinimumProperty); set => SetValue(OperatorMinimumProperty, value); }
    public double? OperatorMaximum { get => GetValue(OperatorMaximumProperty); set => SetValue(OperatorMaximumProperty, value); }
    public bool IsInterlocked { get => GetValue(IsInterlockedProperty); set => SetValue(IsInterlockedProperty, value); }
    public string InterlockReason { get => GetValue(InterlockReasonProperty); set => SetValue(InterlockReasonProperty, value); }
    public IndustrialKnobPresentation? FeedbackPresentation => _feedbackPresentation;
    public string FeedbackNumber => _feedbackNumber;
    public string FeedbackDiagnostic => _feedbackDiagnostic;
    public bool HasFeedbackDiagnostic => _hasFeedbackDiagnostic;
    public string FeedbackStatusText => _feedbackStatusText;
    public string LimitsText => _limitsText;

    private IndustrialKnobPresentation? _feedbackPresentation;
    private string _feedbackNumber = "", _feedbackDiagnostic = "NO DATA", _feedbackStatusText = "NO DATA", _limitsText = "";
    private bool _hasFeedbackDiagnostic = true, _refreshingFeedback, _feedbackAgain;
    private (double Minimum, double Maximum)? AllowedRange => Presentation.Scale?.OperatorRange(OperatorMinimum, OperatorMaximum);
    private bool IsAllowedTarget(double value) => AllowedRange is { } range && value >= range.Minimum && value <= range.Maximum && Presentation.Scale?.IsRequestValue(value) == true;

    private void OnFeedbackChanged()
    {
        if (!_inputInitialized) return;
        RefreshFeedback();
        RefreshOperatorPresentation();
    }

    private void RefreshFeedback()
    {
        if (_refreshingFeedback) { _feedbackAgain = true; return; }
        _refreshingFeedback = true;
        try
        {
            do
            {
                _feedbackAgain = false;
                var value = FeedbackValue ?? double.NaN;
                var frame = Presentation.WithFeedback(value, FeedbackQuality);
                var formatted = frame.Format(value, DecimalPlaces, Digits);
                SetAndRaise(FeedbackPresentationProperty, ref _feedbackPresentation, ShowFeedback ? frame : null);
                SetAndRaise(FeedbackNumberProperty, ref _feedbackNumber, formatted.Number);
                SetAndRaise(FeedbackDiagnosticProperty, ref _feedbackDiagnostic, formatted.Diagnostic);
                SetAndRaise(HasFeedbackDiagnosticProperty, ref _hasFeedbackDiagnostic, formatted.Diagnostic.Length != 0);
                SetAndRaise(FeedbackStatusTextProperty, ref _feedbackStatusText, formatted.Status == "READ ONLY" ? "PV / GOOD" : "PV / " + formatted.Status.Replace(" / READ ONLY", "", StringComparison.Ordinal));
            } while (_feedbackAgain);
        }
        finally { _refreshingFeedback = false; }
    }

    private string DescribeLimits() => AllowedRange is { } range
        ? $"OPERATOR RANGE {range.Minimum.ToString("G17", CultureInfo.InvariantCulture)} – {range.Maximum.ToString("G17", CultureInfo.InvariantCulture)} {Unit}"
        : "INVALID OPERATOR LIMITS";
}
