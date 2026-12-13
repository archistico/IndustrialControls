using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M10AnalysisChartPerformanceTests
{
    [Theory]
    [InlineData(0L)]
    [InlineData(long.MinValue)]
    [InlineData(long.MaxValue - 100_000L)]
    public void ReusedBoundsMatchIndependentClosedBucketQueries(long origin)
    {
        var random = new Random(1045);
        var samples = Enumerable.Range(0, 4097).Select(i => new MicrosecondSignalSample(origin + i * 17L + random.Next(0, 10),
            random.Next(-100, 100), i % 17 == 0 ? SignalQuality.Bad : i % 11 == 0 ? SignalQuality.Uncertain : SignalQuality.Good)).ToArray();
        var channel = new AnalysisChartData([new("A", "A", "V", samples, 20)]).Channels[0];
        foreach (int columns in new[] { 1, 7, 64, 900 })
        foreach (var window in new[] { new AnalysisChartWindow(origin, origin + 100_000), new AnalysisChartWindow(origin + 123, origin + 60_000) })
        {
            var plan = AnalysisPlotPlan.Create(channel, window, columns);
            Assert.True(plan.Dense);
            int k = 0;
            decimal span = window.DurationMicroseconds + 1m;
            for (int c = 0; c < columns; c++)
            {
                long a = (long)(window.StartMicroseconds + decimal.Ceiling(span * c / columns));
                long b = (long)(window.StartMicroseconds + decimal.Ceiling(span * (c + 1m) / columns) - 1m);
                if (b < a) continue;
                var expected = channel.FindRange(a, b);
                if (expected.Count == 0) continue;
                var bucket = plan.Buckets[k++];
                Assert.Equal(expected.StartIndex, bucket.Start);
                Assert.Equal(expected.EndIndexExclusive, bucket.End);
                var summary = channel.Summarize(expected.StartIndex, expected.EndIndexExclusive);
                if (expected.StartIndex == 0 && AnalysisChannelSnapshot.IsUsable(samples[0].Quality))
                    summary = summary with { HasDiscontinuity = channel.Summarize(1, expected.EndIndexExclusive).HasDiscontinuity };
                Assert.Equal(summary, bucket.Summary);
            }
            Assert.Equal(k, plan.Buckets.Length);
        }
    }

    [Fact]
    public void DenseBucketsSkipEmptyColumnsWithoutLosingFinalSample()
    {
        var samples = Enumerable.Range(0, 30).Select(i => new MicrosecondSignalSample(i, i)).Append(new(long.MaxValue, 999)).ToArray();
        var channel = new AnalysisChartData([new("A", "A", "V", samples)]).Channels[0];
        var plan = AnalysisPlotPlan.Create(channel, new(0, long.MaxValue), 10);
        Assert.True(plan.Dense);
        Assert.Equal(2, plan.Buckets.Length);
        Assert.Equal(30, plan.Buckets[0].End);
        Assert.Equal(30, plan.Buckets[1].Start);
        Assert.Equal(31, plan.Buckets[1].End);
    }

    [Fact]
    public void CacheKeysIncludeWidthWindowAndDatasetButNotCursors()
    {
        var samples = Enumerable.Range(0, 100).Select(i => new MicrosecondSignalSample(i, i)).ToArray();
        var data = new AnalysisChartData([new("A", "A", "V", samples)]);
        var chart = new AnalysisChart { Data = data }; chart.FitData();
        var original = chart.GetPlans(10);
        chart.SetCursors(1, 2);
        Assert.Same(original, chart.GetPlans(10));
        var resized = chart.GetPlans(20); Assert.NotSame(original, resized);
        chart.SetWindow(1, 99); var shifted = chart.GetPlans(20); Assert.NotSame(resized, shifted);
        chart.Data = new AnalysisChartData([new("A", "A", "V", samples)]);
        Assert.NotSame(shifted, chart.GetPlans(20));
    }
}
