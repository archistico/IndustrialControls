using Avalonia.Media;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M12D1TrendDecimationTests
{
    private static (TrendChart Trend, SignalTraceSeries Series) Create(int capacity = 3000)
    {
        var trend = new TrendChart { MaxSamplesPerSeries = capacity };
        return (trend, trend.AddSeries("A", "%", Colors.Green));
    }

    private static void Add(TrendChart trend, SignalTraceSeries series, params SignalSample[] samples)
    {
        foreach (var sample in samples)
            Assert.True(trend.AddSample(series, sample.TimestampSeconds, sample.Value, sample.Quality));
    }

    private static SignalSample S(double t, double v = 0, SignalQuality q = SignalQuality.Good) => new(t, v, q);

    private static (StripChartRenderDiagnostics Stats, List<(SignalSample Sample, bool Connect)> Points,
        List<SignalSample> Breaks) Plan(TrendChart trend, SignalTraceSeries series,
        double start = 0, double end = 10, double width = 1, double scaling = 1)
    {
        var points = new List<(SignalSample Sample, bool Connect)>();
        var breaks = new List<SignalSample>();
        var stats = trend.WalkSeries(series, start, end, width, scaling,
            (sample, connect) => points.Add((sample, connect)), breaks.Add);
        Assert.Equal(stats, trend.WalkSeries(series, start, end, width, scaling));
        Assert.Equal(stats.SelectedPointCount, points.Count);
        Assert.Equal(stats.EstimatedSegmentCount, points.Count(p => p.Connect));
        Assert.Equal(stats.QualityBreakCount, breaks.Count);
        return (stats, points, breaks);
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(100, 1.5)]
    [InlineData(600, 1)]
    public void SingleSampleExtremaSurvivePhysicalColumnDecimation(double width, double scaling)
    {
        var (trend, series) = Create();
        for (var i = 0; i < 2000; i++)
            Assert.True(trend.AddSample(series, i, i == 413 ? 95 : i == 627 ? 5 : 50));
        var original = series.Samples.ToArray();
        var (stats, points, _) = Plan(trend, series, 0, 1999, width, scaling);
        Assert.Contains(points, p => p.Sample == S(413, 95));
        Assert.Contains(points, p => p.Sample == S(627, 5));
        Assert.Equal(original[0], points[0].Sample);
        Assert.Equal(original[^1], points[^1].Sample);
        Assert.InRange(stats.SelectedPointCount, 1, Math.Min(2000, StripChartDecimator.ColumnCount(width, scaling) * 4));
        Assert.Equal(original, series.Samples);
        Assert.Equal(1999, trend.LatestTimeSeconds);
    }

    [Theory]
    [InlineData(null, 0)]
    [InlineData(0.5, 1)]
    [InlineData(0.49, 3)]
    public void GapThresholdIsExplicitAndStrictlyGreater(double? gap, int breaks)
    {
        var (trend, series) = Create();
        trend.MaximumGapSeconds = gap;
        Add(trend, series, S(0, 1), S(0.5, 2), S(2, 9), S(2.5, 4));
        var (stats, points, _) = Plan(trend, series);
        Assert.Equal(breaks, stats.TemporalBreakCount);
        Assert.Equal(breaks + 1, points.Count(p => !p.Connect));
        if (gap == 0.5)
            Assert.Equal(new[] { false, true, false, true }, points.Select(p => p.Connect));
    }

    [Fact]
    public void LegacyOutOfOrderAcquisitionIsAcceptedButNotConnectedBackwards()
    {
        var (trend, series) = Create();
        Assert.Null(trend.MaximumGapSeconds);
        var samples = new[] { S(1, 2), S(3, 4), S(2, 9), S(4, 5) };
        Add(trend, series, samples);
        var (stats, points, _) = Plan(trend, series);
        Assert.Equal(1, stats.TemporalBreakCount);
        Assert.Equal(samples, points.Select(p => p.Sample));
        Assert.Equal(new[] { false, true, false, true }, points.Select(p => p.Connect));
        Assert.Equal(samples, series.Samples);
        Assert.Equal(4, trend.LatestTimeSeconds);
    }

    [Fact]
    public void EqualTimestampsRetainExtremaInAcquisitionOrder()
    {
        var (trend, series) = Create();
        trend.MaximumGapSeconds = 0.1;
        var samples = new[] { S(1, 5), S(1, 95), S(1, 5), S(1, -5), S(1, 5) };
        Add(trend, series, samples);
        var (stats, points, _) = Plan(trend, series);
        Assert.Equal(0, stats.TemporalBreakCount);
        Assert.Equal(new[] { samples[0], samples[1], samples[3], samples[4] }, points.Select(p => p.Sample));
        Assert.Equal(new[] { false, true, true, true }, points.Select(p => p.Connect));
    }

    [Theory]
    [InlineData(SignalQuality.Bad)]
    [InlineData(SignalQuality.Unavailable)]
    [InlineData((SignalQuality)99)]
    public void InvalidQualityIsMarkerOnlyAndDoesNotBridge(SignalQuality quality)
    {
        var (trend, series) = Create();
        trend.MaximumGapSeconds = 0.5;
        var samples = new[] { S(0, 1), S(0.5, 9), S(2, 100, quality), S(4, 3), S(4.5, 4) };
        Add(trend, series, samples);
        var (stats, points, breaks) = Plan(trend, series);
        Assert.Equal(samples[2], Assert.Single(breaks));
        Assert.Equal(new[] { samples[0], samples[1], samples[3], samples[4] }, points.Select(p => p.Sample));
        Assert.Equal(new[] { false, true, false, true }, points.Select(p => p.Connect));
        Assert.Equal(1, stats.QualityBreakCount);
        Assert.Equal(0, stats.TemporalBreakCount);
    }

    [Fact]
    public void UncertainRunKeepsItsOwnExtremaAndQualityTransitions()
    {
        var (trend, series) = Create();
        var samples = new[] { S(0, 50), S(1, 60), S(2, 40, SignalQuality.Uncertain),
            S(3, 80, SignalQuality.Uncertain), S(4, 50, SignalQuality.Uncertain),
            S(5, 20, SignalQuality.Uncertain), S(6, 40, SignalQuality.Uncertain), S(7, 50), S(8, 60) };
        Add(trend, series, samples);
        var (stats, points, breaks) = Plan(trend, series);
        Assert.Empty(breaks);
        Assert.Equal(4, stats.UncertainPointCount);
        Assert.Equal(new[] { samples[0], samples[1], samples[2], samples[3], samples[5], samples[6], samples[7], samples[8] },
            points.Select(p => p.Sample));
        Assert.False(points[0].Connect);
        Assert.All(points.Skip(1), p => Assert.True(p.Connect));
    }

    [Fact]
    public void OnlyVisibleSamplesAndQualityMarkersAreEmitted()
    {
        var (trend, series) = Create();
        Add(trend, series, S(-1, 100, SignalQuality.Bad), S(0, 1), S(5, 5), S(10, 2), S(11, 99, SignalQuality.Unavailable));
        var (stats, points, breaks) = Plan(trend, series);
        Assert.Equal(3, stats.VisibleSampleCount);
        Assert.Empty(breaks);
        Assert.Equal(new[] { S(0, 1), S(5, 5), S(10, 2) }, points.Select(p => p.Sample));
    }

    [Fact]
    public void WrappedHistoryAndSingletonRemainVisible()
    {
        var (trend, series) = Create(10);
        for (var i = 0; i < 20; i++)
            Assert.True(trend.AddSample(series, i, i == 14 ? 99 : 0,
                i == 14 ? SignalQuality.Good : SignalQuality.Bad));
        var (stats, points, breaks) = Plan(trend, series, 0, 20);
        Assert.Equal(10, stats.SourceSampleCount);
        Assert.Equal(9, breaks.Count);
        Assert.Equal((S(14, 99), false), Assert.Single(points));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void GapConfigurationRejectsNonPositiveOrNonFiniteValues(double gap)
    {
        var (trend, _) = Create();
        Assert.Throws<ArgumentException>(() => trend.MaximumGapSeconds = gap);
        Assert.Null(trend.MaximumGapSeconds);
    }

    [Fact]
    public void UpdatingGapDoesNotModifyHistoryAndChangesTheNextPlan()
    {
        var (trend, series) = Create();
        Add(trend, series, S(0, 1), S(3, 2));
        Assert.Equal(1, Plan(trend, series).Stats.EstimatedSegmentCount);
        trend.MaximumGapSeconds = 1;
        Assert.Equal(0, Plan(trend, series).Stats.EstimatedSegmentCount);
        trend.MaximumGapSeconds = null;
        Assert.Equal(1, Plan(trend, series).Stats.EstimatedSegmentCount);
        Assert.Equal(new[] { S(0, 1), S(3, 2) }, series.Samples);
    }

    [Fact]
    public void OptionalQualityMarkerVisitorDoesNotChangeRecorderPlan()
    {
        SignalSample[] samples = [S(0, 1), S(1, 5, SignalQuality.Bad), S(2, 3)];
        var markers = new List<SignalSample>();
        var stats = StripChartDecimator.Walk(samples, 0, 2, 1, visitQualityBreak: markers.Add);
        Assert.Equal(StripChartDecimator.Walk(samples, 0, 2, 1), stats);
        Assert.Equal(samples[1], Assert.Single(markers));
        Assert.Equal(0, stats.EstimatedSegmentCount);
    }
}
