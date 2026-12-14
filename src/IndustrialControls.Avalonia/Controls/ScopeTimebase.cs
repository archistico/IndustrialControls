namespace IndustrialControls.Avalonia.Controls;

/// <summary>Local acquisition coordinates; absolute indices never become absolute doubles.</summary>
internal readonly record struct ScopeTimebase(double SampleRateHz, double DurationSeconds, double SampleSpan)
{
    internal double RequiredCapacity => Math.Ceiling(SampleSpan) + 2;

    internal static bool IsValidRate(double rate) =>
        double.IsFinite(rate) && rate > 0 && double.IsFinite(1 / rate) && 1 / rate > 0;

    internal static bool TryCreate(double rate, double millisecondsPerDivision, out ScopeTimebase timebase)
    {
        timebase = default;
        var duration = millisecondsPerDivision / 100;
        var span = duration * rate;
        if (!IsValidRate(rate) || !double.IsFinite(duration) || duration <= 0 ||
            !double.IsFinite(span) || span <= 0) return false;
        timebase = new ScopeTimebase(rate, duration, span);
        return true;
    }

    internal ScopeTimeWindow RollWindow(long firstIndex, long lastIndex) =>
        lastIndex - firstIndex <= SampleSpan
            ? new ScopeTimeWindow(firstIndex, 0, this)
            : new ScopeTimeWindow(lastIndex, -DurationSeconds, this);
}

/// <summary>Fixed duration window relative to an integer reference index.</summary>
internal readonly record struct ScopeTimeWindow(long ReferenceIndex, double StartSeconds, ScopeTimebase Timebase)
{
    internal bool TryGetFraction(long index, out double fraction)
    {
        fraction = double.NaN;
        if (index < 0 || ReferenceIndex < 0) return false;
        // Subtract integers first, including indices above 2^53. Both are nonnegative.
        var delta = index - ReferenceIndex;
        // Work in sample intervals, avoiding overflow of distant timestamps.
        var startFraction = StartSeconds == 0 ? 0 : StartSeconds / Timebase.DurationSeconds;
        fraction = delta / Timebase.SampleSpan - startFraction;
        return double.IsFinite(fraction);
    }
}
