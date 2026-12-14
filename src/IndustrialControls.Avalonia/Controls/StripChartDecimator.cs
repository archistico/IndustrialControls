namespace IndustrialControls.Avalonia.Controls;

/// <summary>
/// Streaming M4 render plan: first, minimum, maximum and last sample per
/// physical-width bucket and uninterrupted, homogeneous quality run.
/// No sample history is modified or copied. Equal extrema use the first index.
/// </summary>
internal static class StripChartDecimator
{
    internal static int ColumnCount(double plotWidth, double renderScaling = 1)
    {
        if (!double.IsFinite(plotWidth) || plotWidth <= 0)
            return 1;
        if (!double.IsFinite(renderScaling) || renderScaling <= 0)
            renderScaling = 1;
        return (int)Math.Clamp(Math.Floor(plotWidth * renderScaling), 1, int.MaxValue);
    }

    /// <summary>
    /// Visits selected samples in acquisition order. The second callback argument
    /// is true only when a line from the preceding emitted sample is allowed.
    /// Diagnostics are computed by this exact same path, even without a visitor.
    /// </summary>
    internal static StripChartRenderDiagnostics Walk(
        IReadOnlyList<SignalSample> samples,
        double windowStart, double windowEnd, int columns,
        Action<SignalSample, bool>? visit = null, double? maximumGapSeconds = null,
        Action<SignalSample>? visitQualityBreak = null)
    {
        var span = windowEnd - windowStart;
        if (!double.IsFinite(span) || span <= 0)
            return new(samples.Count, 0, 0, 0, 0, 0);
        columns = Math.Max(1, columns);

        var visible = 0;
        var selected = 0;
        var segments = 0;
        var qualityBreaks = 0;
        var uncertain = 0;
        var temporalGaps = 0;
        var first = -1;
        var last = -1;
        var min = -1;
        var max = -1;
        var minValue = 0.0;
        var maxValue = 0.0;
        var column = -1;
        var quality = SignalQuality.Good;
        var connected = false;
        var previousTimestamp = double.NegativeInfinity;

        void Emit(int index)
        {
            var sample = samples[index];
            selected++;
            if (connected) segments++;
            if (sample.Quality == SignalQuality.Uncertain) uncertain++;
            visit?.Invoke(sample, connected);
            connected = true;
        }

        void Flush()
        {
            if (first < 0) return;
            // Sort the four source indices, not the four values. Deduplicate
            // ties without losing either endpoint or reversing the waveform.
            Span<int> indices = stackalloc int[4] { first, min, max, last };
            for (var i = 1; i < indices.Length; i++)
            {
                var index = indices[i];
                var j = i - 1;
                while (j >= 0 && indices[j] > index)
                {
                    indices[j + 1] = indices[j];
                    j--;
                }
                indices[j + 1] = index;
            }
            for (var i = 0; i < indices.Length; i++)
                if (i == 0 || indices[i] != indices[i - 1]) Emit(indices[i]);
            first = -1;
        }

        for (var index = 0; index < samples.Count; index++)
        {
            var sample = samples[index];
            var t = sample.TimestampSeconds;
            if (!double.IsFinite(t) || t < windowStart || t > windowEnd)
            {
                Flush();
                connected = false;
                previousTimestamp = double.NegativeInfinity;
                continue;
            }
            visible++;
            if (!double.IsFinite(sample.Value) || sample.Quality is not
                (SignalQuality.Good or SignalQuality.Uncertain))
            {
                Flush();
                connected = false;
                previousTimestamp = double.NegativeInfinity;
                qualityBreaks++;
                // Optional marker visitor is separate from the connected waveform.
                // Recorder callers retain their original gap-only representation.
                visitQualityBreak?.Invoke(sample);
                continue;
            }
            // Legacy acquisition can still contain regressions. Split at gaps
            // before bucketing, even if both endpoints occupy the same column.
            if (t < previousTimestamp ||
                (double.IsFinite(previousTimestamp) && maximumGapSeconds is { } gap &&
                 t - previousTimestamp > gap))
            {
                Flush();
                connected = false;
                temporalGaps++;
            }
            previousTimestamp = t;
            var fraction = Math.Clamp((t - windowStart) / span, 0, 1);
            var nextColumn = Math.Min(columns - 1, (int)Math.Floor(fraction * columns));
            if (first >= 0 && (column != nextColumn || quality != sample.Quality))
                Flush();

            if (first < 0)
            {
                first = min = max = index;
                minValue = maxValue = sample.Value;
                column = nextColumn;
                quality = sample.Quality;
            }
            else
            {
                if (sample.Value < minValue) { minValue = sample.Value; min = index; }
                if (sample.Value > maxValue) { maxValue = sample.Value; max = index; }
            }
            last = index;
        }
        Flush();
        return new StripChartRenderDiagnostics(samples.Count, visible, selected, segments, qualityBreaks, uncertain)
        { TemporalBreakCount = temporalGaps };
    }
}
