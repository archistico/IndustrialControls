namespace IndustrialControls.Avalonia.Controls;

/// <summary>Diagnostic state of an optional analog feedback. This is not a process alarm.</summary>
public enum SliderFeedbackState
{
    Hidden, Missing, Invalid, Uncertain, Bad, Unavailable, BelowRange, AboveRange, Normal, Deviation, InvalidScale
}

/// <summary>Immutable presentation snapshot; raw feedback is never saturated.</summary>
public sealed record SliderFeedbackReading(SliderFeedbackState State, double? RawValue,
    double? NormalizedSetpoint, double? NormalizedFeedback, double? AbsoluteDeviation);

internal static class IndustrialSliderModel
{
    internal static double? Normalize(double value, double minimum, double maximum)
    {
        var span = maximum - minimum;
        if (!double.IsFinite(value) || !double.IsFinite(minimum) || !double.IsFinite(maximum) ||
            !double.IsFinite(span) || span <= 0) return null;
        return (Math.Clamp(value, minimum, maximum) - minimum) / span;
    }

    internal static SliderFeedbackReading Evaluate(bool show, double sp, double? pv,
        SignalQuality quality, double minimum, double maximum, double? threshold)
    {
        var ns = Normalize(sp, minimum, maximum);
        SliderFeedbackReading Result(SliderFeedbackState state, double? nf = null, double? delta = null)
            => new(state, pv, ns, nf, delta);
        if (!show) return Result(SliderFeedbackState.Hidden);
        if (!Enum.IsDefined(quality)) return Result(SliderFeedbackState.Invalid);
        if (quality == SignalQuality.Bad) return Result(SliderFeedbackState.Bad);
        if (quality == SignalQuality.Unavailable) return Result(SliderFeedbackState.Unavailable);
        if (pv is null) return Result(SliderFeedbackState.Missing);
        if (!double.IsFinite(pv.Value)) return Result(SliderFeedbackState.Invalid);
        var np = Normalize(pv.Value, minimum, maximum);
        if (ns is null || np is null) return Result(SliderFeedbackState.InvalidScale);
        if (quality != SignalQuality.Good) return Result(SliderFeedbackState.Uncertain, np);
        var delta = Math.Abs(sp - pv.Value);
        double? finiteDelta = double.IsFinite(delta) ? delta : null;
        if (pv.Value < minimum) return Result(SliderFeedbackState.BelowRange, np, finiteDelta);
        if (pv.Value > maximum) return Result(SliderFeedbackState.AboveRange, np, finiteDelta);
        return Result(threshold is double t && delta > t ? SliderFeedbackState.Deviation : SliderFeedbackState.Normal,
            np, finiteDelta);
    }

    internal static double AxisFraction(double normalized, bool vertical, bool reversed)
        => vertical != reversed ? 1 - normalized : normalized;
}
