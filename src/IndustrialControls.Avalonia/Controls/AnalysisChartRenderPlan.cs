namespace IndustrialControls.Avalonia.Controls;

/// <summary>Atomic closed sample viewport. Both endpoints are included; unlike a state interval,
/// the right endpoint is an eligible observation. Duration is the geometric span.</summary>
public readonly record struct AnalysisChartWindow(long StartMicroseconds, long EndMicroseconds)
{
    public bool IsValid => EndMicroseconds > StartMicroseconds;
    public decimal DurationMicroseconds => (decimal)EndMicroseconds - StartMicroseconds;
    internal StateTimelineWindow Geometry => new(StartMicroseconds, EndMicroseconds);
    internal static AnalysisChartWindow FromGeometry(StateTimelineWindow window) => new(window.StartMicroseconds, window.EndMicroseconds);
}

// Closed time window, half-open sample indices. Every visible sample belongs to
// exactly one bucket, even at long.MaxValue. No timestamp converted before subtraction.
internal readonly record struct AnalysisPlotBucket(int Start, int End, AnalysisRangeSummary Summary,
    double Left, double Right);

internal sealed record AnalysisPlotPlan(AnalysisRangeSummary Range, AnalysisPlotBucket[] Buckets, bool Dense)
{
    internal static AnalysisPlotPlan Create(AnalysisChannelSnapshot channel, AnalysisChartWindow window, int columns)
    {
        if (!window.IsValid || columns is < 1 or > 4096) throw new ArgumentOutOfRangeException(nameof(columns));
        var range = channel.FindRange(window.StartMicroseconds, window.EndMicroseconds);
        var summary = channel.Summarize(range.StartIndex, range.EndIndexExclusive);
        bool dense = range.Count > columns * 2;
        var buckets = new List<AnalysisPlotBucket>(dense ? columns : range.Count);
        if (!dense)
        {
            for (int i = range.StartIndex; i < range.EndIndexExclusive; i++)
            {
                var x = StateTimelinePresentation.Fraction(channel.Samples[i].TimestampMicroseconds, window.Geometry);
                buckets.Add(new(i, i + 1, PresentationSummary(channel, i, i + 1), x, x));
            }
        }
        else
        {
            // Ceil boundaries partition integer timestamps by floor(relative * columns / span).
            // Use an inclusive integer span to accommodate the final endpoint without overflow.
            decimal span = window.DurationMicroseconds + 1m;
            int next = range.StartIndex;
            for (int c = 0; c < columns && next < range.EndIndexExclusive; c++)
            {
                decimal a = window.StartMicroseconds + decimal.Ceiling(span * c / columns);
                decimal b = window.StartMicroseconds + decimal.Ceiling(span * (c + 1m) / columns) - 1m;
                if (b < a) continue;
                int end = c == columns - 1 ? range.EndIndexExclusive : channel.FindUpperBound((long)b);
                if (end == next) continue;
                buckets.Add(new(next, end, PresentationSummary(channel, next, end),
                    StateTimelinePresentation.Fraction((long)a, window.Geometry), StateTimelinePresentation.Fraction((long)b, window.Geometry)));
                next = end;
            }
        }
        return new(summary, buckets.ToArray(), dense);
    }

    private static AnalysisRangeSummary PresentationSummary(AnalysisChannelSnapshot channel, int start, int end)
    {
        var summary = channel.Summarize(start, end);
        if (start == 0 && AnalysisChannelSnapshot.IsUsable(channel.Samples[0].Quality))
            summary = summary with { HasDiscontinuity = channel.Summarize(1, end).HasDiscontinuity };
        return summary;
    }

    internal static bool CanConnect(AnalysisPlotBucket previous, AnalysisPlotBucket current) =>
        previous.Summary.HasUsableSamples && current.Summary.HasUsableSamples &&
        !current.Summary.HasDiscontinuity &&
        previous.Summary.LastUsableIndex + 1 == current.Summary.FirstUsableIndex;

    // First/last/min/max in original temporal order, not value order.
    internal static int CopyIndices(AnalysisRangeSummary summary, Span<int> indices)
    {
        if (!summary.HasUsableSamples) return 0;
        indices[0] = summary.FirstUsableIndex; indices[1] = summary.MinimumIndex;
        indices[2] = summary.MaximumIndex; indices[3] = summary.LastUsableIndex;
        indices[..4].Sort();
        int count = 1;
        for (int i = 1; i < 4; i++) if (indices[i] != indices[count - 1]) indices[count++] = indices[i];
        return count;
    }

    internal static double ValueFraction(double value, double min, double max)
    {
        if (min == max) return .5;
        double span = max - min;
        // Avoid overflow for extrema near opposite ends of double's finite domain.
        double f = double.IsFinite(span) ? (value - min) / span : (value / 2 - min / 2) / (max / 2 - min / 2);
        return Math.Clamp(f, 0, 1);
    }

    internal static AnalysisChartWindow Extent(AnalysisChartData data)
    {
        if (data.FirstTimestampMicroseconds is not long first || data.LastTimestampMicroseconds is not long last) return new(0, 1);
        return first != last ? new(first, last) : first == long.MaxValue ? new(first - 1, first) : new(first, first + 1);
    }

    internal static AnalysisChartWindow ClampToExtent(AnalysisChartWindow proposed, AnalysisChartWindow extent)
    {
        var duration = Math.Min(proposed.DurationMicroseconds, extent.DurationMicroseconds);
        var start = Math.Clamp((decimal)proposed.StartMicroseconds, extent.StartMicroseconds, extent.EndMicroseconds - duration);
        return new((long)start, (long)(start + duration));
    }
}
