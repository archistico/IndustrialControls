namespace IndustrialControls.Avalonia.Controls;

/// <summary>Normalized geometry for the signed deviation display; no process state is changed.</summary>
internal readonly record struct DeviationBarLayout(
    bool HasScale, bool HasZero, bool HasReading,
    double Zero, double End, double DeadbandStart, double DeadbandEnd,
    int OverflowDirection)
{
    public double FillStart => Math.Min(Zero, End);
    public double FillEnd => Math.Max(Zero, End);

    public static DeviationBarLayout Create(double minimum, double maximum,
        double effectiveDeviation, double deadband, GaugeStatus status)
    {
        if (!InstrumentScale.IsValid(minimum, maximum))
            return default;
        if (minimum > 0 || maximum < 0)
            return new(true, false, false, 0, 0, 0, 0, 0);

        InstrumentScale.TryNormalize(0, minimum, maximum, out var zero);
        var band = double.IsNaN(deadband) ? 0 : Math.Max(0, deadband);
        InstrumentScale.TryNormalize(Math.Max(minimum, -band), minimum, maximum, out var low);
        InstrumentScale.TryNormalize(Math.Min(maximum, band), minimum, maximum, out var high);
        var hasReading = status != GaugeStatus.Unavailable &&
            InstrumentScale.TryNormalize(effectiveDeviation, minimum, maximum, out _);
        if (!hasReading)
            return new(true, true, false, zero, zero, low, high, 0);
        InstrumentScale.TryNormalize(effectiveDeviation, minimum, maximum, out var end);
        var overflow = effectiveDeviation < minimum ? -1 : effectiveDeviation > maximum ? 1 : 0;
        return new(true, true, true, zero, end, low, high, overflow);
    }
}
