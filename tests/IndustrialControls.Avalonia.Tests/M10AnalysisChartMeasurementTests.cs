using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M10AnalysisChartMeasurementTests
{
    private static AnalysisChannelSnapshot Channel(MicrosecondSignalSample[] samples, long? gap = null) =>
        new AnalysisChartData([new("PV", "PRESSURE", "bar", samples, gap)]).Channels[0];

    [Fact]
    public void ClosedWindowMapsBothSignedEndpointsExactly()
    {
        var w = new AnalysisChartWindow(long.MinValue, long.MaxValue);
        Assert.Equal(long.MinValue, AnalysisMeasurements.TimeAt(w, 0));
        Assert.Equal(long.MaxValue, AnalysisMeasurements.TimeAt(w, 1));
        Assert.Equal(0L, AnalysisMeasurements.TimeAt(w, .5));
    }

    [Fact]
    public void LargeOriginPreservesAdjacentSamplesAndTie()
    {
        const long origin = 9_000_000_000_000_000_000L;
        var channel = Channel([new(origin, 2), new(origin + 2, 4), new(origin + 10, 7)]);
        var w = new AnalysisChartWindow(origin, origin + 10);
        Assert.Equal(origin + 1, AnalysisMeasurements.TimeAt(w, .1));
        var a = AnalysisMeasurements.Read(channel, w, origin + 1);
        Assert.Equal(origin, a.SampleMicroseconds);
        Assert.Equal(-1m, a.OffsetMicroseconds);
        Assert.Equal(2d, a.Value);
        Assert.Equal(origin + 10, AnalysisMeasurements.Read(channel, w, origin + 10).SampleMicroseconds);
    }

    [Fact]
    public void GapRejectsNearestButBothBoundariesRemainObservations()
    {
        var channel = Channel([new(0, 1), new(10, 2)], 3);
        var w = new AnalysisChartWindow(0, 10);
        var r = AnalysisMeasurements.Read(channel, w, 5);
        Assert.Equal(AnalysisReadingStatus.Gap, r.Status);
        Assert.Null(r.Value); Assert.Null(r.Sample);
        Assert.Equal(1d, AnalysisMeasurements.Read(channel, w, 0).Value);
        Assert.Equal(2d, AnalysisMeasurements.Read(channel, w, 10).Value);
    }

    [Theory]
    [InlineData(SignalQuality.Bad, AnalysisReadingStatus.Bad)]
    [InlineData(SignalQuality.Unavailable, AnalysisReadingStatus.Unavailable)]
    public void InvalidExactObservationRetainsProvenanceButNoValue(SignalQuality quality, AnalysisReadingStatus status)
    {
        var channel = Channel([new(0, 1), new(10, double.NaN, quality), new(20, 2)]);
        var w = new AnalysisChartWindow(0, 20);
        var r = AnalysisMeasurements.Read(channel, w, 10);
        Assert.Equal(status, r.Status); Assert.Equal(1, r.SampleIndex);
        Assert.True(double.IsNaN(r.Sample!.Value.Value)); Assert.Null(r.Value);
        Assert.Equal(AnalysisReadingStatus.Gap, AnalysisMeasurements.Read(channel, w, 5).Status);
        Assert.Equal(AnalysisReadingStatus.Gap, AnalysisMeasurements.Read(channel, w, 15).Status);
    }

    [Fact]
    public void MissingOutsideAndInvisibleSamplesAreDistinct()
    {
        var channel = Channel([new(0, 1), new(100, 2)]);
        var w = new AnalysisChartWindow(10, 90);
        Assert.Equal(AnalysisReadingStatus.NotSelected, AnalysisMeasurements.Read(channel, w, null).Status);
        Assert.Equal(AnalysisReadingStatus.OutsideWindow, AnalysisMeasurements.Read(channel, w, 0).Status);
        Assert.Equal(AnalysisReadingStatus.OutsideVisibleSamples, AnalysisMeasurements.Read(channel, w, 50).Status);
        Assert.Equal(AnalysisReadingStatus.OutsideAcquisition, AnalysisMeasurements.Read(channel, new(-10, 100), -1).Status);
        Assert.Equal(AnalysisReadingStatus.OutsideAcquisition, AnalysisMeasurements.Read(Channel([]), w, 50).Status);
    }

    [Fact]
    public void IndependentRatesAndSignedRequestedVersusSampleDelta()
    {
        var data = new AnalysisChartData([
            new("A", "A", "V", new MicrosecondSignalSample[] { new(0, 1), new(10, 3), new(20, 7) }),
            new("B", "B", "%", new MicrosecondSignalSample[] { new(0, 10), new(6, 20), new(14, 30), new(20, 40) })]);
        var m = AnalysisMeasurements.Measure(data, new(0, 20), new(16, 5));
        Assert.Equal(-11m, m.Cursors.DeltaMicroseconds);
        Assert.Equal(-20m, m.Channels[0].SampleDeltaMicroseconds);
        Assert.Equal(-6d, m.Channels[0].DeltaValue);
        Assert.Equal(-8m, m.Channels[1].SampleDeltaMicroseconds);
        Assert.Equal(-10d, m.Channels[1].DeltaValue);
    }

    [Fact]
    public void UncertainEndpointPropagatesQualityAndSameSampleIsZero()
    {
        var channel = Channel([new(0, 1), new(10, 2, SignalQuality.Uncertain)]);
        var w = new AnalysisChartWindow(0, 10);
        var a = AnalysisMeasurements.Read(channel, w, 9);
        var b = AnalysisMeasurements.Read(channel, w, 10);
        var m = new AnalysisChannelMeasurement("PV", "PV", "bar", a, b);
        Assert.Equal(AnalysisDeltaStatus.Uncertain, m.DeltaStatus);
        Assert.Equal(0d, m.DeltaValue); Assert.Equal(0m, m.SampleDeltaMicroseconds);
    }

    [Fact]
    public void DeltaOverflowIsExplicitAndTimestampDifferenceNeverOverflowsLong()
    {
        var channel = Channel([new(long.MinValue, -double.MaxValue), new(long.MaxValue, double.MaxValue)]);
        var w = new AnalysisChartWindow(long.MinValue, long.MaxValue);
        var m = new AnalysisChannelMeasurement("PV", "PV", "V", AnalysisMeasurements.Read(channel, w, long.MinValue), AnalysisMeasurements.Read(channel, w, long.MaxValue));
        Assert.Equal(18446744073709551615m, m.SampleDeltaMicroseconds);
        Assert.Equal(AnalysisDeltaStatus.Overflow, m.DeltaStatus); Assert.Null(m.DeltaValue);
        Assert.Equal(-18446744073709551615m, new AnalysisCursorPair(long.MaxValue, long.MinValue).DeltaMicroseconds);
    }

    [Fact]
    public void InvalidEndpointDoesNotProduceDeltaValue()
    {
        var channel = Channel([new(0, 1), new(10, 0, SignalQuality.Bad)]);
        var w = new AnalysisChartWindow(0, 10);
        var m = new AnalysisChannelMeasurement("PV", "PV", "V", AnalysisMeasurements.Read(channel, w, 0), AnalysisMeasurements.Read(channel, w, 10));
        Assert.Equal(10m, m.SampleDeltaMicroseconds);
        Assert.Equal(AnalysisDeltaStatus.NotAvailable, m.DeltaStatus); Assert.Null(m.DeltaValue);
    }

    [Fact]
    public void ControlRefreshesMeasurementsOnWindowAndDataWithoutReprojectingForCursors()
    {
        var chart = new AnalysisChart { Data = new AnalysisChartData([new("A", "A", "V", new MicrosecondSignalSample[] { new(0, 2), new(10, 3) })]) };
        chart.FitData();
        var plans = chart.GetPlans(10);
        chart.SetCursors(0, 10);
        Assert.Same(plans, chart.GetPlans(10));
        Assert.Equal(1d, chart.Measurements.Channels[0].DeltaValue);
        Assert.False(chart.IsNavigationEnabled);
        chart.SetWindow(1, 10);
        Assert.Equal(AnalysisReadingStatus.OutsideWindow, chart.Measurements.Channels[0].A.Status);
        Assert.Null(chart.Measurements.Channels[0].DeltaValue);
        chart.Data = AnalysisChartData.Empty;
        Assert.Empty(chart.Measurements.Channels);
        Assert.Equal(new AnalysisCursorPair(0, 10), chart.Cursors);
        chart.SetCursors(null, null);
        Assert.Null(chart.Measurements.Cursors.DeltaMicroseconds);
    }
}
