using Avalonia.Media;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M9StripChartDecimatorTests
{
    private static SignalSample S(double t, double v, SignalQuality q = SignalQuality.Good) => new(t, v, q);

    private static (StripChartRenderDiagnostics Stats, List<(SignalSample Sample, bool Connect)> Points) Plan(
        IReadOnlyList<SignalSample> samples, double start = 0, double end = 10, int columns = 1)
    {
        var points = new List<(SignalSample Sample, bool Connect)>();
        var stats = StripChartDecimator.Walk(samples, start, end, columns,
            (sample, connect) => points.Add((sample, connect)));
        Assert.Equal(stats, StripChartDecimator.Walk(samples, start, end, columns));
        Assert.Equal(points.Count, stats.SelectedPointCount);
        Assert.Equal(points.Count(p => p.Connect), stats.EstimatedSegmentCount);
        return (stats, points);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ExtremesStayInSourceOrder(bool maxFirst)
    {
        SignalSample[] samples = [S(0, 5), S(1, 6), S(2, maxFirst ? 99 : -99), S(3, 5),
            S(4, maxFirst ? -99 : 99), S(5, 6), S(6, 5)];
        var (_, points) = Plan(samples);
        Assert.Equal(new[] { samples[0], samples[2], samples[4], samples[6] }, points.Select(p => p.Sample));
        Assert.Equal(new[] { false, true, true, true }, points.Select(p => p.Connect));
    }

    [Fact]
    public void FlatBucketKeepsBothEndpointsOnly()
    {
        var samples = Enumerable.Range(0, 10).Select(i => S(i, 2)).ToArray();
        var (_, points) = Plan(samples);
        Assert.Equal(new[] { samples[0], samples[^1] }, points.Select(p => p.Sample));
    }

    [Fact]
    public void DuplicateTimestampExtremaKeepAcquisitionOrder()
    {
        SignalSample[] samples = [S(1, 0), S(1, 9), S(1, -9), S(1, 0)];
        var (_, points) = Plan(samples);
        Assert.Equal(samples, points.Select(p => p.Sample));
    }

    [Fact]
    public void TiedExtremaUseFirstOccurrence()
    {
        SignalSample[] samples = [S(0, 0), S(1, 9), S(2, 9), S(3, -9), S(4, -9), S(5, 0)];
        var (_, points) = Plan(samples);
        Assert.Equal(new[] { samples[0], samples[1], samples[3], samples[5] }, points.Select(p => p.Sample));
    }

    [Fact]
    public void WindowAndRightEdgeAreInclusive()
    {
        SignalSample[] samples = [S(-1, 99), S(0, 0), S(4, 1), S(5, 2), S(10, 3), S(11, 99)];
        var (stats, points) = Plan(samples, columns: 2);
        Assert.Equal(6, stats.SourceSampleCount);
        Assert.Equal(4, stats.VisibleSampleCount);
        Assert.Equal(samples[1..5], points.Select(p => p.Sample));
    }

    [Theory]
    [InlineData(SignalQuality.Bad)]
    [InlineData(SignalQuality.Unavailable)]
    public void DropoutSplitsEvenOneColumn(SignalQuality q)
    {
        SignalSample[] samples = [S(0, 1), S(1, 99), S(2, 0, q), S(3, -99), S(4, 2)];
        var (stats, points) = Plan(samples);
        Assert.Equal(new[] { samples[0], samples[1], samples[3], samples[4] }, points.Select(p => p.Sample));
        Assert.Equal(new[] { false, true, false, true }, points.Select(p => p.Connect));
        Assert.Equal(1, stats.QualityBreakCount);
    }

    [Fact]
    public void UncertainRunKeepsItsOwnExtremaAndBoundaries()
    {
        SignalSample[] samples = [S(0, 0), S(1, 100), S(2, 2, SignalQuality.Uncertain),
            S(3, 7, SignalQuality.Uncertain), S(4, -7, SignalQuality.Uncertain),
            S(5, 2, SignalQuality.Uncertain), S(6, 100), S(7, 0)];
        var (stats, points) = Plan(samples);
        Assert.Equal(samples, points.Select(p => p.Sample));
        Assert.Equal(4, stats.UncertainPointCount);
        Assert.Equal(7, stats.EstimatedSegmentCount);
    }

    [Fact]
    public void SingletonBetweenDropoutsIsEmittedWithoutLine()
    {
        SignalSample[] samples = [S(0, 0, SignalQuality.Bad), S(1, 90), S(2, 0, SignalQuality.Unavailable)];
        var (stats, points) = Plan(samples);
        Assert.Equal((samples[1], false), Assert.Single(points));
        Assert.Equal(0, stats.EstimatedSegmentCount);
        Assert.Equal(2, stats.QualityBreakCount);
    }

    [Fact]
    public void BackwardsTimeStartsNewPathWithoutSortingHistory()
    {
        SignalSample[] samples = [S(1, 2), S(3, 4), S(2, 9), S(4, 5)];
        var (_, points) = Plan(samples);
        Assert.Equal(samples, points.Select(p => p.Sample));
        Assert.Equal(new[] { false, true, false, true }, points.Select(p => p.Connect));
    }

    [Fact]
    public void InvalidValuesDoNotBridge()
    {
        SignalSample[] samples = [S(1, 2), S(2, double.NaN), S(3, 4)];
        var (stats, points) = Plan(samples);
        Assert.Equal(2, points.Count);
        Assert.All(points, p => Assert.False(p.Connect));
        Assert.Equal(1, stats.QualityBreakCount);
    }

    [Theory]
    [InlineData(0, 1, 1)]
    [InlineData(10.5, 1.25, 13)]
    [InlineData(900, 1.5, 1350)]
    [InlineData(900, 2, 1800)]
    [InlineData(900, 0, 900)]
    [InlineData(900, double.NaN, 900)]
    public void PhysicalColumnBudget(double width, double dpi, int expected) =>
        Assert.Equal(expected, StripChartDecimator.ColumnCount(width, dpi));

    [Theory]
    [InlineData(1)]
    [InlineData(7)]
    [InlineData(900)]
    public void DenseSignalPreservesPerBucketExtremaWithinBudget(int columns)
    {
        var samples = Enumerable.Range(0, 100_000).Select(i => S(i, (i % 19) - 9)).ToArray();
        var (_, points) = Plan(samples, 0, 99_999, columns);
        int Bucket(double t) => Math.Min(columns - 1, (int)Math.Floor(t / 99_999 * columns));
        var actual = points.GroupBy(p => Bucket(p.Sample.TimestampSeconds)).ToDictionary(g => g.Key, g => g.Select(p => p.Sample).ToArray());
        foreach (var group in samples.GroupBy(s => Bucket(s.TimestampSeconds)))
        {
            var retained = actual[group.Key];
            Assert.InRange(retained.Length, 1, 4);
            Assert.Equal(group.First(), retained[0]);
            Assert.Equal(group.Last(), retained[^1]);
            Assert.Equal(group.Min(s => s.Value), retained.Min(s => s.Value));
            Assert.Equal(group.Max(s => s.Value), retained.Max(s => s.Value));
        }
        Assert.InRange(points.Count, 1, columns * 4);
    }

    [Fact]
    public void SlidingWindowKeepsSpikeWhileVisible()
    {
        var samples = Enumerable.Range(0, 100).Select(i => S(i, i == 51 ? 999 : 0)).ToArray();
        for (var start = 0; start <= 51; start++)
        {
            var (_, points) = Plan(samples, start, start + 60, 7);
            Assert.Contains(points, p => p.Sample.Value == 999);
        }
        Assert.DoesNotContain(Plan(samples, 52, 112, 7).Points, p => p.Sample.Value == 999);
    }

    [Fact]
    public void WrappedBufferAndHiddenSeriesMatchActualPlan()
    {
        var recorder = new StripChartRecorder { MaxSamplesPerSeries = 10, TimeWindowSeconds = 20 };
        var trace = recorder.AddSeries("A", "%", Colors.Green);
        var hidden = recorder.AddSeries("B", "%", Colors.Red);
        for (var i = 0; i < 20; i++)
            Assert.True(recorder.AddSample(trace, i, i == 14 ? 99 : 2));
        Assert.True(recorder.AddSample(hidden, 19, 500));
        Assert.True(recorder.SetSeriesVisibility("B", false));
        var (stats, points) = Plan(trace.Samples, -1, 19, 1);
        Assert.Equal(10, stats.SourceSampleCount);
        Assert.Equal(10, points[0].Sample.TimestampSeconds);
        Assert.Contains(points, p => p.Sample.Value == 99);
        Assert.Equal(stats, recorder.GetRenderDiagnostics(1));
    }

    [Fact]
    public void AllInvalidAndEmptyWindowProduceNoVertices()
    {
        Assert.Empty(Plan([], 0, 1).Points);
        Assert.Empty(Plan([S(0, 0, SignalQuality.Bad)], 0, 1).Points);
        Assert.Empty(Plan([S(0, 1)], 0, 0).Points);
    }
}
