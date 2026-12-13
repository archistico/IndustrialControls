using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M10AnalysisChartRenderTests
{
    private static AnalysisChannelSnapshot Channel(MicrosecondSignalSample[] samples, long? gap = null) =>
        new AnalysisChartData([new("PV", "PRESSURE", "bar", samples, gap)]).Channels[0];

    [Fact]
    public void DenseBucketsCoverEachSampleOnceAndRetainExtrema()
    {
        var samples = Enumerable.Range(0, 2049).Select(i => new MicrosecondSignalSample(i, i == 1024 ? 999 : i == 1023 ? -999 : 0)).ToArray();
        var channel = Channel(samples);
        var plan = AnalysisPlotPlan.Create(channel, new(0, 2048), 32);
        Assert.True(plan.Dense);
        Assert.Equal(2049, plan.Buckets.Sum(b => b.End - b.Start));
        Assert.Equal(0, plan.Buckets[0].Start);
        Assert.Equal(2049, plan.Buckets[^1].End);
        for (int i = 1; i < plan.Buckets.Length; i++) Assert.Equal(plan.Buckets[i - 1].End, plan.Buckets[i].Start);
        Assert.Equal(1023, plan.Range.MinimumIndex);
        Assert.Equal(1024, plan.Range.MaximumIndex);
        Assert.Contains(plan.Buckets, b => b.Summary.MinimumIndex == 1023);
        Assert.Contains(plan.Buckets, b => b.Summary.MaximumIndex == 1024);
    }

    [Fact]
    public void DenseFullSignedDomainIncludesFinalEndpoint()
    {
        var samples = new MicrosecondSignalSample[] { new(long.MinValue, 0), new(-2, 1), new(-1, 2), new(0, 3), new(1, 4), new(long.MaxValue, 5) };
        var plan = AnalysisPlotPlan.Create(Channel(samples), new(long.MinValue, long.MaxValue), 2);
        Assert.True(plan.Dense);
        Assert.Equal(3, plan.Buckets[0].End);
        Assert.Equal(3, plan.Buckets[1].Start);
        Assert.Equal(6, plan.Buckets[1].End);
        Assert.Equal(1d, plan.Buckets[1].Right);
    }

    [Fact]
    public void SparseGapAndInvalidSamplesCannotBeConnected()
    {
        var plan = AnalysisPlotPlan.Create(Channel([new(0, 1), new(1, 2), new(10, 3), new(11, 0, SignalQuality.Bad), new(12, 4), new(13, 5)], 2), new(0, 13), 20);
        Assert.False(plan.Dense);
        Assert.False(plan.Buckets[0].Summary.HasDiscontinuity);
        Assert.True(AnalysisPlotPlan.CanConnect(plan.Buckets[0], plan.Buckets[1]));
        Assert.False(AnalysisPlotPlan.CanConnect(plan.Buckets[1], plan.Buckets[2]));
        Assert.False(AnalysisPlotPlan.CanConnect(plan.Buckets[2], plan.Buckets[3]));
        Assert.False(AnalysisPlotPlan.CanConnect(plan.Buckets[3], plan.Buckets[4]));
        Assert.True(AnalysisPlotPlan.CanConnect(plan.Buckets[4], plan.Buckets[5]));
    }

    [Fact]
    public void DenseMixedGapRetainsIndicesButMarksBreak()
    {
        var channel = Channel(Enumerable.Range(0, 16).Select(i => new MicrosecondSignalSample(i, i, i == 3 ? SignalQuality.Bad : i == 5 ? SignalQuality.Uncertain : SignalQuality.Good)).ToArray());
        var plan = AnalysisPlotPlan.Create(channel, new(0, 15), 2);
        Assert.True(plan.Buckets[0].Summary.HasDiscontinuity);
        Assert.True(plan.Buckets[0].Summary.Qualities.HasFlag(AnalysisQualityMask.Bad));
        Assert.True(plan.Buckets[0].Summary.Qualities.HasFlag(AnalysisQualityMask.Uncertain));
        Assert.Equal(0, plan.Buckets[0].Summary.MinimumIndex);
        Assert.Equal(7, plan.Buckets[0].Summary.MaximumIndex);
    }

    [Fact]
    public void RepresentativeIndicesAreSortedAndDeduplicated()
    {
        Span<int> indices = stackalloc int[4];
        var s = new AnalysisRangeSummary(5, 0, 4, 3, 1, AnalysisQualityMask.Good, false);
        Assert.Equal(4, AnalysisPlotPlan.CopyIndices(s, indices));
        Assert.Equal(new[] { 0, 1, 3, 4 }, indices.ToArray());
        Assert.Equal(1, AnalysisPlotPlan.CopyIndices(new(1, 7, 7, 7, 7, AnalysisQualityMask.Good, false), indices));
        Assert.Equal(7, indices[0]);
    }

    [Fact]
    public void ScaleHandlesFiniteExtremeValuesAndConstants()
    {
        Assert.Equal(0d, AnalysisPlotPlan.ValueFraction(-double.MaxValue, -double.MaxValue, double.MaxValue));
        Assert.Equal(.5, AnalysisPlotPlan.ValueFraction(0, -double.MaxValue, double.MaxValue));
        Assert.Equal(1d, AnalysisPlotPlan.ValueFraction(double.MaxValue, -double.MaxValue, double.MaxValue));
        Assert.Equal(.5, AnalysisPlotPlan.ValueFraction(7, 7, 7));
    }

    [Fact]
    public void LargeOriginUsesRelativeMicroseconds()
    {
        const long origin = 9_000_000_000_000_000_000L;
        var plan = AnalysisPlotPlan.Create(Channel([new(origin, 1), new(origin + 1, 2), new(origin + 10, 3)]), new(origin, origin + 10), 30);
        Assert.Equal(.1, plan.Buckets[1].Left, 12);
        Assert.Equal(1d, plan.Buckets[2].Left);
    }

    [Fact]
    public void EmptyAndSinglePointExtentIsValid()
    {
        Assert.Equal(new AnalysisChartWindow(0, 1), AnalysisPlotPlan.Extent(AnalysisChartData.Empty));
        var data = new AnalysisChartData([new("A", "A", "V", new MicrosecondSignalSample[] { new(long.MaxValue, 1) })]);
        Assert.Equal(new AnalysisChartWindow(long.MaxValue - 1, long.MaxValue), AnalysisPlotPlan.Extent(data));
    }

    [Fact]
    public void NavigationClampsToAcquisitionExtent()
    {
        var extent = new AnalysisChartWindow(100, 200);
        Assert.Equal(new AnalysisChartWindow(180, 200), AnalysisPlotPlan.ClampToExtent(new(300, 320), extent));
        Assert.Equal(new AnalysisChartWindow(100, 120), AnalysisPlotPlan.ClampToExtent(new(0, 20), extent));
        Assert.Equal(extent, AnalysisPlotPlan.ClampToExtent(new(long.MinValue, long.MaxValue), extent));
    }

    [Fact]
    public void EmptyAndUnusableWindowsKeepDistinctCounts()
    {
        var channel = Channel([new(1, double.NaN, SignalQuality.Unavailable)]);
        var absent = AnalysisPlotPlan.Create(channel, new(2, 3), 5);
        var invalid = AnalysisPlotPlan.Create(channel, new(0, 1), 5);
        Assert.Equal(0, absent.Range.SampleCount);
        Assert.Equal(1, invalid.Range.SampleCount);
        Assert.False(invalid.Range.HasUsableSamples);
    }
}
