using Avalonia.Media;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M12D2TrendAutoScaleTests
{
    private static (TrendChart Chart, SignalTraceSeries Trace) Create(double hold = 0)
    {
        var chart = new TrendChart { AutoScale = true, TimeWindowSeconds = 10, AutoScaleHoldSeconds = hold };
        return (chart, chart.AddSeries("A", "%", Colors.Green));
    }

    [Fact]
    public void VisibleWindowIncludesBothEndpointsAndExcludesOldPeak()
    {
        var (chart, trace) = Create();
        chart.AddSample(trace, 0, 1000);
        chart.AddSample(trace, 9.99, -1000);
        chart.AddSample(trace, 10, 20);
        chart.AddSample(trace, 20, 30);
        var range = chart.GetEffectiveRange();
        Assert.Equal(19.2, range.Minimum, 10);
        Assert.Equal(30.8, range.Maximum, 10);
        Assert.Equal(4, trace.Samples.Count);
    }

    [Fact]
    public void HiddenAndInvalidQualityAreExcludedButUncertainParticipates()
    {
        var (chart, trace) = Create();
        var hidden = chart.AddSeries("B", "%", Colors.Blue);
        chart.AddSample(trace, 10, 20);
        chart.AddSample(trace, 11, 30, SignalQuality.Uncertain);
        chart.AddSample(trace, 12, 1000, SignalQuality.Bad);
        chart.AddSample(trace, 13, -1000, SignalQuality.Unavailable);
        chart.AddSample(trace, 14, 9999, (SignalQuality)123);
        chart.AddSample(hidden, 20, -9000);
        chart.SetSeriesVisibility("B", false);
        Assert.Equal(20, chart.LatestTimeSeconds);
        var range = chart.GetEffectiveRange();
        Assert.Equal(19.2, range.Minimum, 10);
        Assert.Equal(30.8, range.Maximum, 10);
    }

    [Fact]
    public void LateSamplesAreUsedOnlyInsideWindowWithoutReordering()
    {
        var (chart, trace) = Create();
        chart.AddSample(trace, 20, 50);
        chart.AddSample(trace, 9, 1000);
        chart.AddSample(trace, 10, 40);
        chart.AddSample(trace, 20, 60);
        Assert.Equal((38.4, 61.6), chart.GetEffectiveRange());
        Assert.Equal(new double[] { 20, 9, 10, 20 }, trace.Samples.Select(s => s.TimestampSeconds));
    }

    [Theory]
    [InlineData(0, -1, 1)]
    [InlineData(50, 47.5, 52.5)]
    [InlineData(-50, -52.5, -47.5)]
    public void ConstantSignalReceivesFiniteLegacyPadding(double value, double low, double high)
    {
        var (chart, trace) = Create();
        chart.AddSample(trace, 1, value);
        Assert.Equal((low, high), chart.GetEffectiveRange());
    }

    [Fact]
    public void DefaultHoldIsOffAndManualRangeRemainsHostOwned()
    {
        var chart = new TrendChart { Minimum = -4, Maximum = 4 };
        var trace = chart.AddSeries("A", "", Colors.Green);
        Assert.Equal(0, chart.AutoScaleHoldSeconds);
        chart.AddSample(trace, 0, 1000);
        Assert.Equal((-4.0, 4.0), chart.GetEffectiveRange());
        chart.AutoScale = true;
        chart.TimeWindowSeconds = 10;
        chart.AddSample(trace, 11, 50);
        Assert.Equal((47.5, 52.5), chart.GetEffectiveRange());
        Assert.Equal(-4, chart.Minimum);
        Assert.Equal(4, chart.Maximum);
    }

    [Theory]
    [InlineData(SignalQuality.Bad)]
    [InlineData(SignalQuality.Unavailable)]
    [InlineData((SignalQuality)123)]
    public void InvalidOnlyWindowImmediatelyFallsBackAndResetsHold(SignalQuality quality)
    {
        var (chart, trace) = Create(30);
        chart.Minimum = -4;
        chart.Maximum = 4;
        chart.AddSample(trace, 0, 1000);
        Assert.Equal((950.0, 1050.0), chart.GetEffectiveRange());
        chart.AddSample(trace, 11, 9000, quality);
        Assert.Equal((-4.0, 4.0), chart.GetEffectiveRange());
        chart.AddSample(trace, 12, 50);
        Assert.Equal((47.5, 52.5), chart.GetEffectiveRange());
    }

    [Fact]
    public void EmptyAndHiddenOnlyWindowsUseNormalizedConfiguredFallback()
    {
        var (chart, trace) = Create(30);
        chart.Minimum = 2;
        chart.Maximum = 1;
        Assert.Equal((0.0, 1.0), chart.GetEffectiveRange());
        chart.AddSample(trace, 0, 50);
        Assert.Equal((47.5, 52.5), chart.GetEffectiveRange());
        chart.SetSeriesVisibility("A", false);
        Assert.Equal((0.0, 1.0), chart.GetEffectiveRange());
    }

    [Fact]
    public void HoldContractsAtExactAcquisitionDeadlineAndNotOnRepeatedReads()
    {
        var (chart, trace) = Create(5);
        chart.AddSample(trace, 0, 1000);
        chart.AddSample(trace, 1, 50);
        var wide = chart.GetEffectiveRange();
        chart.AddSample(trace, 11, 50);
        chart.AddSample(trace, 12, 50);
        Assert.Equal(wide, chart.GetEffectiveRange()); // observed narrowing at t=12
        for (var i = 0; i < 10; i++) Assert.Equal(wide, chart.GetEffectiveRange());
        chart.AddSample(trace, 16.99, 50);
        Assert.Equal(wide, chart.GetEffectiveRange());
        chart.AddSample(trace, 17, 50);
        Assert.Equal((47.5, 52.5), chart.GetEffectiveRange());
    }

    [Fact]
    public void ExpansionIsImmediateAndRestartsContractionObservation()
    {
        var (chart, trace) = Create(5);
        chart.AddSample(trace, 0, 1000);
        chart.AddSample(trace, 1, 50);
        var wide = chart.GetEffectiveRange();
        chart.AddSample(trace, 12, 50);
        Assert.Equal(wide, chart.GetEffectiveRange());
        chart.AddSample(trace, 13, -500);
        var expanded = chart.GetEffectiveRange();
        Assert.True(expanded.Minimum < -500);
        Assert.Equal(wide.Maximum, expanded.Maximum);
        chart.AddSample(trace, 24, 50);
        Assert.Equal(expanded, chart.GetEffectiveRange());
        chart.AddSample(trace, 28.99, 50);
        Assert.Equal(expanded, chart.GetEffectiveRange());
        chart.AddSample(trace, 29, 50);
        Assert.Equal((47.5, 52.5), chart.GetEffectiveRange());
    }

    [Theory]
    [InlineData("window")]
    [InlineData("visibility")]
    [InlineData("manual")]
    [InlineData("hold")]
    [InlineData("capacity")]
    [InlineData("minimum")]
    [InlineData("maximum")]
    [InlineData("add-series")]
    public void ExplicitConfigurationChangesResetHold(string change)
    {
        var (chart, trace) = Create(30);
        var extra = chart.AddSeries("B", "%", Colors.Blue);
        chart.AddSample(trace, 0, 1000);
        chart.AddSample(trace, 1, 50);
        var wide = chart.GetEffectiveRange();
        chart.AddSample(trace, 12, 50);
        Assert.Equal(wide, chart.GetEffectiveRange());
        switch (change)
        {
            case "window": chart.TimeWindowSeconds = 5; break;
            case "visibility": chart.SetSeriesVisibility(extra.Name, false); break;
            case "manual": chart.AutoScale = false; chart.AutoScale = true; break;
            case "hold": chart.AutoScaleHoldSeconds = 10; break;
            case "capacity": chart.MaxSamplesPerSeries = 10; break;
            case "minimum": chart.Minimum = -1; break;
            case "maximum": chart.Maximum = 101; break;
            case "add-series": chart.AddSeries("C", "%", Colors.Red); break;
        }
        Assert.Equal((47.5, 52.5), chart.GetEffectiveRange());
    }

    [Fact]
    public void ClearResetsHistoryAndHeldRangeForNewAcquisitionEpoch()
    {
        var (chart, trace) = Create(30);
        chart.AddSample(trace, 100, 1000);
        _ = chart.GetEffectiveRange();
        chart.ClearSamples();
        Assert.Empty(trace.Samples);
        Assert.Equal((0.0, 100.0), chart.GetEffectiveRange());
        chart.AddSample(trace, -5, 50);
        Assert.Equal(-5, chart.LatestTimeSeconds);
        Assert.Equal((47.5, 52.5), chart.GetEffectiveRange());
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void HoldRejectsInvalidDurations(double value)
    {
        var (chart, _) = Create();
        Assert.Throws<ArgumentException>(() => chart.AutoScaleHoldSeconds = value);
        Assert.Equal(0, chart.AutoScaleHoldSeconds);
    }

    [Fact]
    public void ExtremeFiniteSamplesRetainFiniteEndpointsAndGridValues()
    {
        var (chart, trace) = Create();
        chart.AddSample(trace, 0, -double.MaxValue);
        chart.AddSample(trace, 1, double.MaxValue);
        var range = chart.GetEffectiveRange();
        Assert.Equal((-double.MaxValue, double.MaxValue), range);
        Assert.Equal(.5, StripChartAxes.Fraction(0, range.Minimum, range.Maximum));
        Assert.Equal(0, TrendChart.InterpolateValue(range.Minimum, range.Maximum, .5));
        Assert.Equal(range.Minimum, TrendChart.InterpolateValue(range.Minimum, range.Maximum, 0));
        Assert.Equal(range.Maximum, TrendChart.InterpolateValue(range.Minimum, range.Maximum, 1));
        for (var i = 0; i <= 20; i++)
            Assert.True(double.IsFinite(TrendChart.InterpolateValue(range.Minimum, range.Maximum, i / 20.0)));
    }

    [Fact]
    public void SharedWindowTargetMatchesRecorderWithoutHold()
    {
        var (trend, trace) = Create();
        var recorder = new StripChartRecorder { AutoScale = true, TimeWindowSeconds = 10 };
        var other = recorder.AddSeries("A", "%", Colors.Green);
        foreach (var (time, value) in new (double, double)[] { (0, 1000), (11, 20), (12, 30) })
        {
            Assert.True(trend.AddSample(trace, time, value));
            Assert.True(recorder.AddSample(other, time, value));
        }
        Assert.Equal(recorder.GetEffectiveRange(), trend.GetEffectiveRange());
    }
}
