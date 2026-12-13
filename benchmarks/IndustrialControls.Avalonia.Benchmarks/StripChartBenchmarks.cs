using Avalonia.Media;
using IndustrialControls.Avalonia.Controls;
using System.Runtime.InteropServices;

namespace IndustrialControls.Avalonia.Benchmarks;

internal static partial class Program
{
    private static void RunStripChartM9Benchmarks()
    {
        Console.WriteLine($"M9I4 | {RuntimeInformation.FrameworkDescription} | {RuntimeInformation.OSDescription} | {RuntimeInformation.ProcessArchitecture}");
        const int count = 100_000;
        var microseconds = new MicrosecondSignalSample[count];
        var seconds = new SignalSample[count];
        for (var i = 0; i < count; i++)
        {
            var value = i == 51_111 ? 150 : 50 + 10 * Math.Sin(i * .002);
            microseconds[i] = new(i * 1000L, value);
            seconds[i] = new(i * 1000L / 1_000_000.0, value, SignalQuality.Good);
        }
        foreach (var size in new[] { 1, 100, 1000, count })
        foreach (var integer in new[] { false, true })
        {
            var chart = new StripChartRecorder { MaxSamplesPerSeries = count, TimeWindowSeconds = 100 };
            var series = chart.AddSeries("A", "%", Colors.Green);
            void Append(int length)
            {
                for (var offset = 0; offset < length; offset += size)
                {
                    var n = Math.Min(size, length - offset);
                    if (size == 1 && !integer)
                    {
                        var sample = seconds[offset];
                        if (!chart.AddSample(series, sample.TimestampSeconds, sample.Value, sample.Quality))
                            throw new InvalidOperationException("Legacy sample rejected.");
                    }
                    else
                    {
                        var result = integer ? chart.AddSamplesMicroseconds(series, microseconds.AsSpan(offset, n))
                            : chart.AddSamples(series, seconds.AsSpan(offset, n));
                        if (!result.IsAccepted || result.AcceptedCount != n)
                            throw new InvalidOperationException("Batch rejected.");
                    }
                }
            }
            // Warm the same path and reserve the ring, without timing input generation.
            Append(count);
            chart.ClearSamples();
            var clockChanges = 0;
            chart.PropertyChanged += (_, e) => { if (e.Property == TimeSeriesControlBase.LatestTimeSecondsProperty) clockChanges++; };
            Measure($"M9 acquisition / {(integer ? "microseconds" : "seconds")} / block {size}", count, () => Append(count));
            if (series.Samples.Count != count || chart.LatestTimeSeconds != seconds[^1].TimestampSeconds ||
                !series.Samples.SequenceEqual(seconds)) throw new InvalidOperationException("Acquisition parity lost.");
            var expected = size == 1 ? count - 1 : (count + size - 1) / size;
            if (clockChanges != expected) throw new InvalidOperationException($"Unexpected clock notifications: {clockChanges} != {expected}.");
            Console.WriteLine($"  clock changes: {clockChanges:N0}; retained: {series.Samples.Count:N0}");
        }
        foreach (var channels in new[] { 1, 4 })
        {
            var chart = new StripChartRecorder { MaxSamplesPerSeries = count, TimeWindowSeconds = 100 };
            for (var i = 0; i < channels; i++)
                if (!chart.AddSamples(chart.AddSeries($"CH{i}", "%", Colors.Green), seconds).IsAccepted)
                    throw new InvalidOperationException("Fixture rejected.");
            foreach (var scale in new[] { 1.0, 1.5, 2.0 })
            {
                const int repetitions = 100;
                _ = chart.GetRenderDiagnostics(900, scale);
                StripChartRenderDiagnostics stats = default;
                Measure($"M9 M4 / {channels} channels / scale {scale}", repetitions, () =>
                {
                    for (var i = 0; i < repetitions; i++) stats = chart.GetRenderDiagnostics(900, scale);
                });
                if (stats.SourceSampleCount != count * channels || stats.VisibleSampleCount != count * channels ||
                    stats.SelectedPointCount > 4 * (int)(900 * scale) * channels ||
                    stats.EstimatedSegmentCount != stats.SelectedPointCount - channels)
                    throw new InvalidOperationException("M4 budget or continuity violated.");
                Console.WriteLine($"  points: {stats.SelectedPointCount:N0}; source: {stats.SourceSampleCount:N0}");
            }
            foreach (var mode in new[] { 0, 1, 2 })
            {
                chart.AutoScale = mode != 0;
                chart.AutoScaleHoldSeconds = mode == 2 ? 2 : 0;
                chart.TimeWindowSeconds = 60;
                _ = chart.GetEffectiveRange();
                (double Minimum, double Maximum) range = default;
                Measure($"M9 range / {channels} channels / {new[] { "fixed", "window", "hold" }[mode]}", 100, () =>
                {
                    for (var i = 0; i < 100; i++) range = chart.GetEffectiveRange();
                });
                if (range.Maximum <= range.Minimum || (mode != 0 && range.Maximum < 150))
                    throw new InvalidOperationException("Invalid visible range.");
            }
        }
    }
}
