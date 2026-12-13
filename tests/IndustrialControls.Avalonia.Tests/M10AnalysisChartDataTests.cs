using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M10AnalysisChartDataTests
{
    private static AnalysisChannelSource Source(MicrosecondSignalSample[] samples, long? gap = null, string id = "PV") =>
        new(id, id, "bar", samples, gap);

    private static AnalysisChannelSnapshot Channel(MicrosecondSignalSample[] samples, long? gap = null) =>
        new AnalysisChartData([Source(samples, gap)]).Channels[0];

    [Fact]
    public void EmptyAndSinglePointDataHaveExplicitExtents()
    {
        Assert.Null(AnalysisChartData.Empty.FirstTimestampMicroseconds);
        var data = new AnalysisChartData([Source([new(long.MaxValue, 2)])]);
        Assert.Equal(long.MaxValue, data.FirstTimestampMicroseconds);
        Assert.Equal(long.MaxValue, data.LastTimestampMicroseconds);
        Assert.Equal(1L, data.SampleCount);
        Assert.Equal(new AnalysisSampleRange(0, 1), data.Channels[0].FindRange(long.MaxValue, long.MaxValue));
    }

    [Fact]
    public void SnapshotOwnsSamplesAndKeepsChannelMetadata()
    {
        MicrosecondSignalSample[] samples = [new(0, 3), new(1, 4)];
        var channel = Channel(samples);
        samples[0] = new(0, 99);
        Assert.Equal(3d, channel.Samples[0].Value);
        Assert.Equal("bar", channel.Unit);
        Assert.Throws<NotSupportedException>(() => ((IList<MicrosecondSignalSample>)channel.Samples)[0] = new(0, 1));
    }

    [Theory]
    [InlineData(0L)]
    [InlineData(-1L)]
    public void DuplicateOrRegressiveTimestampsAreRejected(long second)
    {
        Assert.Throws<ArgumentException>(() => Channel([new(0, 1), new(second, 2)]));
    }

    [Fact]
    public void NonfiniteUsableValuesAndUndefinedQualityRejected()
    {
        Assert.Throws<ArgumentException>(() => Channel([new(0, double.NaN)]));
        Assert.Throws<ArgumentException>(() => Channel([new(0, double.PositiveInfinity, SignalQuality.Uncertain)]));
        Assert.Throws<ArgumentException>(() => Channel([new(0, 2, (SignalQuality)99)]));
    }

    [Fact]
    public void InvalidSamplesRetainedButExcludedFromExtrema()
    {
        var channel = Channel([new(0, 1), new(1, 999, SignalQuality.Bad), new(2, double.NaN, SignalQuality.Unavailable), new(3, -2, SignalQuality.Uncertain)]);
        var summary = channel.Summarize(0, 4);
        Assert.Equal(3, summary.MinimumIndex);
        Assert.Equal(0, summary.MaximumIndex);
        Assert.Equal(AnalysisQualityMask.Good | AnalysisQualityMask.Uncertain | AnalysisQualityMask.Bad | AnalysisQualityMask.Unavailable, summary.Qualities);
        Assert.True(summary.HasDiscontinuity);
        Assert.True(channel.StartsNewSegment(3));
        Assert.Equal(1, channel.FindNearestIndex(1));
        Assert.False(channel.Summarize(1, 3).HasUsableSamples);
    }

    [Fact]
    public void GapThresholdAndFullSignedDomainAreExact()
    {
        var channel = Channel([new(long.MinValue, 1), new(-1, 2), new(0, 3), new(11, 4), new(long.MaxValue, 5)], 10);
        Assert.True(channel.StartsNewSegment(1));
        Assert.False(channel.StartsNewSegment(2));
        Assert.True(channel.StartsNewSegment(3));
        Assert.True(channel.StartsNewSegment(4));
        Assert.Equal(5, channel.FindRange(long.MinValue, long.MaxValue).Count);
        Assert.Equal(2, channel.FindNearestIndex(5));
        Assert.Equal(4, channel.FindNearestIndex(long.MaxValue));
    }

    [Fact]
    public void NearestUsesEarlierTieAndNeverExtrapolates()
    {
        var channel = Channel([new(10, 0), new(20, 1)]);
        Assert.Equal(0, channel.FindNearestIndex(15));
        Assert.Null(channel.FindNearestIndex(9));
        Assert.Null(channel.FindNearestIndex(21));
        Assert.Equal(new AnalysisSampleRange(1, 1), channel.FindRange(11, 19));
    }

    [Fact]
    public void PayloadBudgetPreflightAndExactBoundary()
    {
        var sources = new[] { Source([new(0, 0)]), Source([new(1, 1)], id: "SP") };
        var data = new AnalysisChartData(sources);
        Assert.True(data.PayloadBytes > 0);
        Assert.Equal(2 * AnalysisChartData.EstimateChannelPayloadBytes(1), data.PayloadBytes);
        Assert.Equal(0L, AnalysisChartData.EstimateChannelPayloadBytes(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => AnalysisChartData.EstimateChannelPayloadBytes(10_000_001));
        Assert.Equal(data.PayloadBytes, data.Channels.Sum(c => c.PayloadBytes));
        Assert.Throws<ArgumentException>(() => new AnalysisChartData(sources, data.PayloadBytes - 1));
        Assert.Equal(data.PayloadBytes, new AnalysisChartData(sources, data.PayloadBytes).PayloadBytes);
        Assert.Throws<ArgumentException>(() => new AnalysisChartData([sources[0], sources[0]]));
        Assert.Throws<ArgumentException>(() => Channel([new(0, 0)], 0));
    }

    [Fact]
    public void CancellationRejectsConstruction()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        Assert.Throws<OperationCanceledException>(() => new AnalysisChartData([Source([new(0, 1)])], cancellationToken: cts.Token));
    }

    [Fact]
    public void CrossBlockExtremaKeepOriginalIndexAndEarliestTies()
    {
        var samples = Enumerable.Range(0, 1025).Select(i => new MicrosecondSignalSample(i, 0)).ToArray();
        samples[255] = new(255, -100);
        samples[256] = new(256, 200);
        samples[900] = new(900, 200);
        samples[1024] = new(1024, -101);
        var channel = Channel(samples);
        Assert.Equal(255, channel.Summarize(0, 1024).MinimumIndex);
        Assert.Equal(256, channel.Summarize(0, 1025).MaximumIndex);
        Assert.Equal(1024, channel.Summarize(0, 1025).MinimumIndex);
        Assert.Equal(900, channel.Summarize(257, 1025).MaximumIndex);
    }

    [Fact]
    public void InvalidAndEmptyRangesAreDistinct()
    {
        var channel = Channel([new(0, 0)]);
        Assert.Equal(AnalysisRangeSummary.Empty, channel.Summarize(1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => channel.Summarize(-1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => channel.Summarize(1, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => channel.Summarize(0, 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => channel.FindRange(1, 0));
    }

    [Fact]
    public void RandomRangesAgreeWithRawScan()
    {
        var random = new Random(4129);
        var samples = Enumerable.Range(0, 7777).Select(i => new MicrosecondSignalSample(i * 3L + (i >= 3500 ? 500 : 0), random.Next(-50, 51), (SignalQuality)random.Next(4))).ToArray();
        var channel = Channel(samples, 10);
        for (int j = 0; j < 2000; j++)
        {
            int start = random.Next(samples.Length + 1), end = random.Next(start, samples.Length + 1);
            var actual = channel.Summarize(start, end);
            var usable = Enumerable.Range(start, end - start).Where(i => samples[i].Quality is SignalQuality.Good or SignalQuality.Uncertain).ToArray();
            Assert.Equal(end - start, actual.SampleCount);
            Assert.Equal(usable.Length == 0 ? -1 : usable[0], actual.FirstUsableIndex);
            Assert.Equal(usable.Length == 0 ? -1 : usable[^1], actual.LastUsableIndex);
            Assert.Equal(usable.Length == 0 ? -1 : usable.OrderBy(i => samples[i].Value).First(), actual.MinimumIndex);
            Assert.Equal(usable.Length == 0 ? -1 : usable.OrderByDescending(i => samples[i].Value).First(), actual.MaximumIndex);
            var flags = AnalysisQualityMask.None;
            bool gap = false;
            for (int i = start; i < end; i++)
            {
                flags |= (AnalysisQualityMask)(1 << (int)samples[i].Quality);
                gap |= i == 0 || samples[i].Quality is SignalQuality.Bad or SignalQuality.Unavailable ||
                    samples[i - 1].Quality is SignalQuality.Bad or SignalQuality.Unavailable ||
                    samples[i].TimestampMicroseconds - samples[i - 1].TimestampMicroseconds > 10;
            }
            Assert.Equal(flags, actual.Qualities);
            Assert.Equal(gap, actual.HasDiscontinuity);
        }
    }
}
