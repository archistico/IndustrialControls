using System;
using System.Globalization;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Time labels relative to the right edge, or elapsed seconds from the acquisition origin.</summary>
public enum StripChartTimeLabelMode { Relative, AcquisitionSeconds }

internal readonly record struct StripChartAxisTick(double Fraction, double Value, bool IsMajor);

internal static class StripChartAxes
{
    internal const int MaximumTicks = 120;

    internal static double Span(double minimum, double maximum) => maximum - minimum;

    internal static double Fraction(double value, double minimum, double maximum)
    {
        var span = Span(minimum, maximum);
        var result = double.IsFinite(span)
            ? (value - minimum) / span
            : (value * .5 - minimum * .5) / (maximum * .5 - minimum * .5);
        return double.IsFinite(result) ? Math.Clamp(result, 0, 1) : value >= maximum ? 1 : 0;
    }

    internal static (double Minimum, double Maximum) Normalize(double minimum, double maximum) =>
        double.IsFinite(minimum) && double.IsFinite(maximum) && maximum > minimum
            ? (minimum, maximum) : (0, 1);

    internal static (double Minimum, double Maximum) WindowRange(
        IReadOnlyList<SignalTraceSeries> series, double start, double end, double minimum, double maximum)
        => WindowRange(series, start, end, minimum, maximum, out _);

    // Preserve the recorder's existing target policy; TrendChart also needs to know
    // whether the target represents measurements or merely the configured fallback.
    internal static (double Minimum, double Maximum) WindowRange(
        IReadOnlyList<SignalTraceSeries> series, double start, double end, double minimum, double maximum,
        out bool hasUsableSamples, double? maximumGapSeconds = null)
    {
        var low = double.PositiveInfinity;
        var high = double.NegativeInfinity;
        foreach (var channel in series)
        {
            if (!channel.IsVisible) continue;
            var samples = channel.Samples;
            var step = channel.InterpolationMode == TraceInterpolationMode.StepHold;
            var latest = double.NegativeInfinity;
            for (var index = 0; index < samples.Count; index++)
            {
                var sample = samples[index];
                var time = sample.TimestampSeconds;
                if (step && double.IsFinite(time)) latest = Math.Max(latest, time);
                if (time > end || !StripChartDecimator.Usable(sample)) continue;
                if (time < start)
                {
                    // Include an older measurement only while it supplies a visible plateau.
                    if (!step) continue;
                    if (index + 1 < samples.Count)
                    {
                        var next = samples[index + 1];
                        if (next.TimestampSeconds <= start || next.TimestampSeconds > end ||
                            !StripChartDecimator.CanConnect(sample, next, maximumGapSeconds)) continue;
                    }
                    else if (time != latest || StripChartDecimator.HoldEnd(sample, end, maximumGapSeconds) <= start)
                        continue;
                }
                low = Math.Min(low, sample.Value);
                high = Math.Max(high, sample.Value);
            }
        }
        hasUsableSamples = double.IsFinite(low) && double.IsFinite(high);
        if (!hasUsableSamples) return Normalize(minimum, maximum);
        var span = high - low;
        var padding = span < 1e-12 ? Math.Max(1, Math.Abs(low) * .05) : span * .08;
        var paddedLow = low - padding;
        var paddedHigh = high + padding;
        return Normalize(double.IsFinite(paddedLow) ? paddedLow : low,
            double.IsFinite(paddedHigh) ? paddedHigh : high);
    }

    /// <summary>Round upwards to a 1/2/5 decade step, for normal finite positive spans.</summary>
    internal static double NiceStep(double requested)
    {
        if (!double.IsFinite(requested) || requested <= 0) return 0;
        var decade = Math.Pow(10, Math.Floor(Math.Log10(requested)));
        if (!double.IsFinite(decade) || decade <= 0) return requested;
        ReadOnlySpan<double> multipliers = [1, 2, 5, 10];
        foreach (var multiplier in multipliers)
        {
            var candidate = multiplier * decade;
            if (candidate >= requested && double.IsFinite(candidate)) return candidate;
        }
        return requested;
    }

    internal static double TimeStep(double span, double width, bool adaptive, double manual)
    {
        if (!double.IsFinite(span) || span <= 0 || !double.IsFinite(width) || width <= 0) return 0;
        var minimumStep = span / Math.Clamp(Math.Floor(width / 80), 1, 12);
        if (adaptive || !double.IsFinite(manual) || manual <= 0) return NiceStep(minimumStep);
        // Retain requested spacing unless too dense; coarsen by an integer multiple.
        var multiple = Math.Ceiling(minimumStep / manual);
        var step = manual * Math.Max(1, multiple);
        return double.IsFinite(step) && step > 0 ? step : NiceStep(minimumStep);
    }

    internal static IReadOnlyList<StripChartAxisTick> Ticks(double minimum, double maximum,
        double majorStep, double pixels, bool includeMinor)
    {
        var ticks = new List<StripChartAxisTick>();
        var span = maximum - minimum;
        if (!double.IsFinite(span) || span <= 0 || !double.IsFinite(majorStep) || majorStep <= 0)
        {
            if (maximum > minimum && double.IsFinite(minimum) && double.IsFinite(maximum))
            {
                ticks.Add(new(0, minimum, true)); ticks.Add(new(1, maximum, true));
            }
            return ticks;
        }
        var divisions = includeMinor && majorStep / span * pixels >= 30 && majorStep / 5 > 0 ? 5 : 1;
        var step = majorStep / divisions;
        // Compute from offsets, not successive absolute additions. Limit both work and density.
        var firstMajor = Math.Ceiling(minimum / majorStep) * majorStep;
        if (!double.IsFinite(firstMajor) || minimum + step <= minimum || maximum - step >= maximum)
            return [new(0, minimum, true), new(1, maximum, true)];
        var offset = firstMajor - minimum;
        var firstIndex = -(divisions - 1);
        var hasMajor = false;
        for (var i = firstIndex; i < MaximumTicks; i++)
        {
            var distance = offset + i * step;
            if (distance < -span * 1e-12) continue;
            if (distance > span + span * 1e-12) break;
            var value = firstMajor + i * step;
            if (!double.IsFinite(value)) break;
            var isMajor = i % divisions == 0;
            hasMajor |= isMajor;
            if (Math.Abs(value) <= step * 1e-10) value = 0;
            ticks.Add(new(Math.Clamp(distance / span, 0, 1), value, isMajor));
            if (ticks.Count >= MaximumTicks) break;
        }
        if (!hasMajor) return [new(0, minimum, true), new(1, maximum, true)];
        return ticks;
    }

    // Fallback endpoint ticks may be closer than the requested major step.
    internal static double LabelStep(IReadOnlyList<StripChartAxisTick> ticks, double requested)
    {
        double? previous = null;
        var step = double.IsFinite(requested) && requested > 0 ? requested : double.PositiveInfinity;
        foreach (var tick in ticks)
        {
            if (!tick.IsMajor) continue;
            if (previous is double p)
            {
                var gap = Math.Abs(tick.Value - p);
                if (double.IsFinite(gap) && gap > 0) step = Math.Min(step, gap);
            }
            previous = tick.Value;
        }
        return step;
    }

    internal static string Format(double value, double step = 0)
    {
        if (value == 0) return "0";
        var compact = value.ToString("G8", CultureInfo.InvariantCulture);
        if (double.IsFinite(step) && step > 0 &&
            double.TryParse(compact, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed) &&
            Math.Abs(value - parsed) <= step * 0.001) return compact;
        // G uses the shortest round-trippable double representation on modern .NET.
        return value.ToString("G", CultureInfo.InvariantCulture);
    }
}

/// <summary>Acquisition-clock hold; expand immediately and contract after a quiet interval.</summary>
internal sealed class StripChartRangeHold
{
    private (double Minimum, double Maximum)? _current;
    private double? _narrowSince;
    private double? _lastTime;

    internal void Reset() { _current = null; _narrowSince = null; _lastTime = null; }

    internal (double Minimum, double Maximum) Update((double Minimum, double Maximum) target, double time, double hold)
    {
        if (_current is not { } current || hold <= 0 || !double.IsFinite(time) ||
            (_lastTime.HasValue && time < _lastTime.Value))
        {
            Reset(); _lastTime = time; _current = target; return target;
        }
        _lastTime = time;
        if (target.Minimum < current.Minimum || target.Maximum > current.Maximum)
        {
            _narrowSince = null;
            var expanded = (Math.Min(target.Minimum, current.Minimum), Math.Max(target.Maximum, current.Maximum));
            _current = expanded; return expanded;
        }
        if (target == current) { _narrowSince = null; return current; }
        _narrowSince ??= time;
        if (time - _narrowSince.Value >= hold)
        {
            _narrowSince = null; _current = target; return target;
        }
        return current;
    }
}
