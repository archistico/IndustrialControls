using Avalonia.Media;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M9StripChartAcquisitionTests
{
    private static SignalSample S(double t, double v = 1, SignalQuality q = SignalQuality.Good) => new(t, v, q);

    private static (StripChartRecorder Recorder, SignalTraceSeries Series) Create()
    {
        var recorder = new StripChartRecorder { MaxSamplesPerSeries = 10, TimeWindowSeconds = 20 };
        return (recorder, recorder.AddSeries("A", "%", Colors.Green));
    }

    [Fact]
    public void BatchPublishesLatestOnlyOnceAndPreservesNegativeTimes()
    {
        var (recorder, series) = Create();
        var updates = 0;
        recorder.PropertyChanged += (_, e) =>
        {
            if (e.Property == TimeSeriesControlBase.LatestTimeSecondsProperty) updates++;
        };
        var result = recorder.AddSamples(series, [S(-4), S(-3), S(-2)]);
        Assert.Equal(new StripChartBatchResult(StripChartBatchStatus.Accepted, 3, 0, 3, -1), result);
        Assert.Equal(-2, recorder.LatestTimeSeconds);
        Assert.Equal(1, updates);
        Assert.Equal(new[] { S(-4), S(-3), S(-2) }, series.Samples);
    }

    [Fact]
    public void EmptyBlockDoesNotChangeHistoryOrClock()
    {
        var (recorder, series) = Create();
        Assert.True(recorder.AddSample(series, 5, 1));
        Assert.Equal(new StripChartBatchResult(StripChartBatchStatus.Accepted, 0, 0, 1, -1),
            recorder.AddSamples(series, []));
        Assert.Equal(5, recorder.LatestTimeSeconds);
        Assert.Single(series.Samples);
    }

    [Theory]
    [InlineData(double.NaN, 1, SignalQuality.Good, StripChartBatchStatus.InvalidTimestamp)]
    [InlineData(double.PositiveInfinity, 1, SignalQuality.Good, StripChartBatchStatus.InvalidTimestamp)]
    [InlineData(3, double.NaN, SignalQuality.Good, StripChartBatchStatus.InvalidValue)]
    [InlineData(3, double.PositiveInfinity, SignalQuality.Bad, StripChartBatchStatus.InvalidValue)]
    [InlineData(3, 1, (SignalQuality)99, StripChartBatchStatus.InvalidQuality)]
    [InlineData(1, 1, SignalQuality.Good, StripChartBatchStatus.OutOfOrder)]
    public void InvalidSuffixRejectsWholeBlock(double t, double v, SignalQuality quality, StripChartBatchStatus status)
    {
        var (recorder, series) = Create();
        Assert.True(recorder.AddSample(series, 0, 9));
        var result = recorder.AddSamples(series, [S(2), S(t, v, quality)]);
        Assert.Equal(new StripChartBatchResult(status, 0, 0, 1, 1), result);
        Assert.Equal(S(0, 9), Assert.Single(series.Samples));
        Assert.Equal(0, recorder.LatestTimeSeconds);
    }

    [Fact]
    public void EqualTimesAreAllowedButRegressionAgainstPreviousBlockIsNot()
    {
        var (recorder, series) = Create();
        Assert.True(recorder.AddSamples(series, [S(2), S(2, 3)]).IsAccepted);
        Assert.Equal(StripChartBatchStatus.OutOfOrder, recorder.AddSamples(series, [S(1)]).Status);
        Assert.True(recorder.AddSamples(series, [S(2, 4)]).IsAccepted);
        Assert.Equal(new[] { 1.0, 3, 4 }, series.Samples.Select(s => s.Value));
    }

    [Fact]
    public void LegacyOrderingRemainsOptInAndPerSeries()
    {
        var (recorder, a) = Create();
        var b = recorder.AddSeries("B", "%", Colors.Blue);
        Assert.True(recorder.AddSample(a, 5, 1));
        Assert.True(recorder.AddSample("A", 4, 1));
        recorder.RejectOutOfOrderSamples = true;
        Assert.False(recorder.AddSample("A", 3, 1));
        Assert.False(recorder.AddSample(a, 3, 1));
        Assert.True(recorder.AddSample(a, 4, 1));
        Assert.True(recorder.AddSamples(b, [S(-4), S(-3)]).IsAccepted);
        Assert.Equal(5, recorder.LatestTimeSeconds);
    }

    [Fact]
    public void PausedAndForeignSeriesNeverAcceptBatches()
    {
        var (recorder, a) = Create();
        var (_, foreign) = Create();
        Assert.Equal(StripChartBatchStatus.UnknownSeries, recorder.AddSamples(foreign, [S(1)]).Status);
        Assert.Equal(StripChartBatchStatus.UnknownSeries, recorder.AddSamplesMicroseconds(foreign, [new(1, 1)]).Status);
        Assert.Null(recorder.GetSeriesCoverage(foreign));
        recorder.IsRunning = false;
        Assert.Equal(StripChartBatchStatus.Paused, recorder.AddSamples(a, [S(1)]).Status);
        Assert.Equal(StripChartBatchStatus.Paused, recorder.AddSamplesMicroseconds(a, [new(1, 1)]).Status);
        Assert.False(recorder.AddSampleMicroseconds(a, 1, 1));
        Assert.Empty(a.Samples);
    }

    [Theory]
    [InlineData(3)]
    [InlineData(10)]
    [InlineData(25)]
    public void BatchMatchesSequentialRingIncludingOversizedBlock(int size)
    {
        var (recorder, a) = Create();
        var (legacy, b) = Create();
        for (var i = 0; i < 13; i++)
        {
            Assert.True(recorder.AddSample(a, i, i));
            Assert.True(legacy.AddSample(b, i, i));
        }
        var samples = Enumerable.Range(13, size).Select(i => S(i, i)).ToArray();
        var result = recorder.AddSamples(a, samples);
        foreach (var sample in samples) Assert.True(legacy.AddSample(b, sample.TimestampSeconds, sample.Value));
        Assert.Equal((long)size, result.EvictedCount);
        Assert.Equal(10, result.RetainedCount);
        Assert.Equal(b.Samples.ToArray(), a.Samples.ToArray());
        Assert.Equal(legacy.LatestTimeSeconds, recorder.LatestTimeSeconds);
    }

    [Fact]
    public void IntegerOversizedBlockCountsAllAcceptedAndRetainsOnlyTail()
    {
        var (recorder, a) = Create();
        var block = Enumerable.Range(0, 30).Select(i => new MicrosecondSignalSample(i * 1000L, i)).ToArray();
        Assert.Equal(new StripChartBatchResult(StripChartBatchStatus.Accepted, 30, 20, 10, -1),
            recorder.AddSamplesMicroseconds(a, block));
        Assert.Equal(20, a.Samples[0].Value);
        Assert.Equal(0.029, recorder.LatestTimeSeconds, 12);
    }

    [Fact]
    public void InvalidDiscardablePrefixStillRejectsEntireIntegerBlock()
    {
        var (recorder, a) = Create();
        var block = Enumerable.Range(0, 30).Select(i => new MicrosecondSignalSample(i, i)).ToArray();
        block[1] = new(1, double.NaN);
        Assert.Equal(new StripChartBatchResult(StripChartBatchStatus.InvalidValue, 0, 0, 0, 1),
            recorder.AddSamplesMicroseconds(a, block));
        Assert.Empty(a.Samples);
    }

    [Theory]
    [InlineData(-StripChartRecorder.MaxAbsoluteTimestampMicroseconds)]
    [InlineData(0L)]
    [InlineData(StripChartRecorder.MaxAbsoluteTimestampMicroseconds - 1)]
    public void AdjacentMicrosecondsAreDistinguishableAndRoundTrip(long first)
    {
        var (recorder, a) = Create();
        Assert.True(recorder.AddSampleMicroseconds(a, first, 1));
        Assert.True(recorder.AddSampleMicroseconds(a, first + 1, 1));
        Assert.True(a.Samples[0].TimestampSeconds < a.Samples[1].TimestampSeconds);
        Assert.Equal(first, (long)Math.Round(a.Samples[0].TimestampSeconds * 1_000_000));
        Assert.Equal(first + 1, (long)Math.Round(a.Samples[1].TimestampSeconds * 1_000_000));
    }

    [Theory]
    [InlineData(long.MinValue)]
    [InlineData(long.MaxValue)]
    [InlineData(StripChartRecorder.MaxAbsoluteTimestampMicroseconds + 1)]
    public void UnsupportedMicrosecondTimestampFailsWithoutMutation(long t)
    {
        var (recorder, a) = Create();
        Assert.False(recorder.AddSampleMicroseconds(a, t, 1));
        Assert.Equal(StripChartBatchStatus.InvalidTimestamp,
            recorder.AddSamplesMicroseconds(a, [new(t, 1)]).Status);
        Assert.Empty(a.Samples);
    }

    [Theory]
    [InlineData(SignalQuality.Bad, true)]
    [InlineData(SignalQuality.Unavailable, true)]
    [InlineData(SignalQuality.Good, false)]
    [InlineData(SignalQuality.Uncertain, false)]
    public void NonFiniteDropoutsRequireExplicitOptInAndInvalidQuality(SignalQuality quality, bool accepted)
    {
        var (recorder, a) = Create();
        Assert.False(recorder.AddSample(a, 1, double.NaN, quality));
        Assert.Equal(accepted, recorder.AddSamples(a, [S(0), S(1, double.NaN, quality), S(2)],
            allowNonFiniteDropouts: true).IsAccepted);
        if (accepted)
        {
            var stats = recorder.GetRenderDiagnostics(1);
            Assert.Equal(1, stats.QualityBreakCount);
            Assert.Equal(2, stats.SelectedPointCount);
            Assert.Equal(0, stats.EstimatedSegmentCount);
        }
        else Assert.Empty(a.Samples);
    }

    [Fact]
    public void GapSplitsBeforeAggregationAndThresholdIsInclusive()
    {
        var (recorder, a) = Create();
        Assert.True(recorder.AddSamples(a, [S(0), S(0.5, 3), S(2, 9), S(2.5)]).IsAccepted);
        recorder.MaximumGapSeconds = 0.5;
        var points = new List<bool>();
        var stats = StripChartDecimator.Walk(a.Samples, -17.5, 2.5, 1,
            (_, connect) => points.Add(connect), recorder.MaximumGapSeconds);
        Assert.Equal(new[] { false, true, false, true }, points);
        Assert.Equal(1, stats.TemporalBreakCount);
        Assert.Equal(stats, recorder.GetRenderDiagnostics(1));
        recorder.MaximumGapSeconds = null;
        Assert.Equal(0, recorder.GetRenderDiagnostics(1).TemporalBreakCount);
    }

    [Fact]
    public void DropoutDoesNotAlsoCountAsTemporalGap()
    {
        var (recorder, a) = Create();
        recorder.MaximumGapSeconds = 0.5;
        Assert.True(recorder.AddSamples(a, [S(0), S(1, 0, SignalQuality.Bad), S(2)]).IsAccepted);
        var stats = recorder.GetRenderDiagnostics(1);
        Assert.Equal(1, stats.QualityBreakCount);
        Assert.Equal(0, stats.TemporalBreakCount);
        Assert.Equal(0, stats.EstimatedSegmentCount);
    }

    [Fact]
    public void CoverageReportsRetainedExtentsAndClearResetsOrdering()
    {
        var (recorder, a) = Create();
        Assert.Equal<StripChartSeriesCoverage?>(new StripChartSeriesCoverage(0, null, null), recorder.GetSeriesCoverage(a));
        Assert.True(recorder.AddSamples(a, Enumerable.Range(0, 15).Select(i => S(i)).ToArray()).IsAccepted);
        var coverage = recorder.GetSeriesCoverage(a)!.Value;
        Assert.Equal(new StripChartSeriesCoverage(10, 5, 14), coverage);
        Assert.Equal(9, coverage.SpanSeconds);
        recorder.ClearSamples();
        Assert.Equal<StripChartSeriesCoverage?>(new StripChartSeriesCoverage(0, null, null), recorder.GetSeriesCoverage(a));
        Assert.True(recorder.AddSamples(a, [S(-10)]).IsAccepted);
        Assert.Equal(-10, recorder.LatestTimeSeconds);
    }
}
