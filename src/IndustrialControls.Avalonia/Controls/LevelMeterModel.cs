namespace IndustrialControls.Avalonia.Controls;

/// <summary>Visual style of the level bar.</summary>
public enum LevelMeterStyle { Segmented, Continuous }

/// <summary>Scale and threshold status, independent of signal quality.</summary>
public enum LevelMeterStatus { Normal, Warning, Overload, BelowRange, AboveRange, Unavailable, InvalidScale }

/// <summary>Immutable channel presentation; missing levels and peaks are null, not zero.</summary>
public readonly record struct LevelMeterReading(string Label, double Value, SignalQuality Quality,
    LevelMeterStatus Status, double? Fraction, double? PeakFraction);

internal readonly record struct LevelMeterScale(double Minimum, double Maximum, double Warning, double Error)
{
    internal bool IsValid => double.IsFinite(Minimum) && double.IsFinite(Maximum) && Maximum > Minimum &&
        double.IsFinite(Maximum - Minimum) && ValidThreshold(Warning) && ValidThreshold(Error) &&
        (double.IsNaN(Warning) || double.IsNaN(Error) || Warning < Error);
    private bool ValidThreshold(double value) => double.IsNaN(value) || (double.IsFinite(value) && value >= Minimum && value <= Maximum);
    internal double Fraction(double value) => (Math.Clamp(value, Minimum, Maximum) - Minimum) / (Maximum - Minimum);
    internal LevelMeterReading Read(string label, double value, SignalQuality quality, double? peak)
    {
        if (!IsValid) return new(label, value, quality, LevelMeterStatus.InvalidScale, null, null);
        if (!double.IsFinite(value) || quality is SignalQuality.Bad or SignalQuality.Unavailable)
            return new(label, value, quality, LevelMeterStatus.Unavailable, null, null);
        var status = value < Minimum ? LevelMeterStatus.BelowRange : value > Maximum ? LevelMeterStatus.AboveRange :
            value >= Error ? LevelMeterStatus.Overload : value >= Warning ? LevelMeterStatus.Warning : LevelMeterStatus.Normal;
        return new(label, value, quality, status, Fraction(value), peak.HasValue ? Fraction(peak.Value) : null);
    }
}

/// <summary>Peak state in engineering units. Time is supplied by the caller.</summary>
internal readonly record struct LevelMeterPeak(double? Value, double RemainingHold)
{
    internal LevelMeterPeak Observe(double? sample, double hold)
    {
        if (sample is not double v) return default;
        return Value is not double peak || v >= peak ? new(v, hold) : this;
    }

    internal LevelMeterPeak Advance(double? sample, double elapsed, double decay)
    {
        if (sample is not double v || Value is not double peak) return default;
        if (elapsed <= 0 || peak <= v) return this;
        var remaining = Math.Max(0, RemainingHold - elapsed);
        var fallingTime = Math.Max(0, elapsed - RemainingHold);
        return new(Math.Max(v, peak - fallingTime * decay), remaining);
    }
}
