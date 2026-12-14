using Avalonia;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Pure rendering projection. Coordinates are local to the fixed window, never absolute timestamps.</summary>
internal readonly record struct ScopeTraceVertex(ScopeSample Sample, double X);

internal static class ScopeTraceProjection
{
    internal static bool Usable(SignalQuality quality) => quality is SignalQuality.Good or SignalQuality.Uncertain;
    internal static bool ValidRange(double minimum, double maximum) =>
        double.IsFinite(minimum) && double.IsFinite(maximum) && maximum > minimum;

    // Unlike the recorder's timestamp walk, this walk must retain the immediate
    // bracketing samples outside the window and split on exact integer adjacency.
    // First/min/max/last per physical column and quality run, O(N), O(1) scratch.
    internal static void Walk(IReadOnlyList<ScopeSample> samples, Func<long, double> fraction,
        int columns, Action<ScopeTraceVertex, bool> visit)
    {
        columns = Math.Max(1, columns);
        var first = -1; var last = -1; var min = -1; var max = -1;
        var bucket = -1;
        var connected = false;
        ScopeSample? previous = null;
        void Flush()
        {
            if (first < 0) return;
            Span<int> indices = stackalloc int[4] { first, min, max, last };
            indices.Sort();
            for (var i = 0; i < indices.Length; i++)
            {
                if (i > 0 && indices[i] == indices[i - 1]) continue;
                var sample = samples[indices[i]];
                visit(new(sample, fraction(sample.Index)), connected);
                connected = true;
            }
            first = -1;
        }
        for (var i = 0; i < samples.Count; i++)
        {
            var sample = samples[i];
            var x = fraction(sample.Index);
            // Retain at most one endpoint immediately outside either edge.
            if (x < 0 && (i + 1 == samples.Count || fraction(samples[i + 1].Index) < 0))
                continue;
            if (x > 1 && (i == 0 || fraction(samples[i - 1].Index) > 1)) break;
            if (!double.IsFinite(x) || !double.IsFinite(sample.Value) || !Usable(sample.Quality))
            {
                Flush(); connected = false; previous = null;
                continue;
            }
            if (previous is { } p && sample.Index - p.Index != 1)
            {
                Flush(); connected = false;
            }
            // Keep the outside endpoints in independent buckets so decimation
            // never substitutes a point inside the window for a bracket.
            var nextBucket = x < 0 ? -1 : x > 1 ? columns :
                Math.Min(columns - 1, (int)Math.Floor(x * columns));
            if (first >= 0 && (bucket != nextBucket || previous.GetValueOrDefault().Quality != sample.Quality)) Flush();
            if (first < 0)
            {
                first = min = max = i;
                bucket = nextBucket;
            }
            else
            {
                if (sample.Value < samples[min].Value) min = i;
                if (sample.Value > samples[max].Value) max = i;
            }
            last = i;
            previous = sample;
        }
        Flush();
    }

    // Clip time first, then voltage. Only interpolate within a retained segment;
    // never turn an out-of-range pair into a false line on the boundary.
    internal static bool TryClip(Rect plot, double minimum, double maximum,
        ScopeTraceVertex a, ScopeTraceVertex b, out Point from, out Point to)
    {
        from = to = default;
        var x0 = a.X; var x1 = b.X;
        var y0 = a.Sample.Value; var y1 = b.Sample.Value;
        if (!ValidRange(minimum, maximum) || !double.IsFinite(x0) || !double.IsFinite(x1) ||
            !double.IsFinite(y0) || !double.IsFinite(y1) || x1 < x0 || x1 < 0 || x0 > 1) return false;
        if (x0 < 0 || x1 > 1)
        {
            var start = x0 < 0 ? StripChartAxes.Fraction(0, x0, x1) : 0;
            var end = x1 > 1 ? StripChartAxes.Fraction(1, x0, x1) : 1;
            var v0 = Lerp(y0, y1, start);
            var v1 = Lerp(y0, y1, end);
            y0 = v0; y1 = v1;
            x0 = Math.Max(0, x0); x1 = Math.Min(1, x1);
        }
        if ((y0 < minimum && y1 < minimum) || (y0 > maximum && y1 > maximum)) return false;
        var left = x0; var right = x1;
        var originalY0 = y0;
        if (y0 < minimum || y0 > maximum)
        {
            var boundary = y0 < minimum ? minimum : maximum;
            left = Lerp(x0, x1, Crossing(y0, y1, boundary));
            y0 = boundary;
        }
        if (y1 < minimum || y1 > maximum)
        {
            var boundary = y1 < minimum ? minimum : maximum;
            // Use the original first voltage, not the already clipped one.
            right = Lerp(x0, x1, Crossing(originalY0, y1, boundary));
            y1 = boundary;
        }
        from = Map(plot, minimum, maximum, left, y0);
        to = Map(plot, minimum, maximum, right, y1);
        return true;
    }

    private static double Crossing(double a, double b, double value) => a < b
        ? StripChartAxes.Fraction(value, a, b) : 1 - StripChartAxes.Fraction(value, b, a);

    private static double Lerp(double a, double b, double t) =>
        Math.Clamp(a * (1 - t) + b * t, Math.Min(a, b), Math.Max(a, b));

    internal static Point Map(Rect plot, double minimum, double maximum, double x, double value) =>
        new(plot.Left + Math.Clamp(x, 0, 1) * plot.Width,
            plot.Bottom - StripChartAxes.Fraction(value, minimum, maximum) * plot.Height);
}
