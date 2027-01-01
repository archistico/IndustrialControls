using Avalonia.Media;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class TrendWindowBoundaryTests
{
    private static SignalSample At(double time, double value, SignalQuality quality = SignalQuality.Good)
        => new(time, value, quality);

    private static List<(SignalSample Start, SignalSample End)> Lines(SignalSample[] samples,
        TraceInterpolationMode mode = TraceInterpolationMode.Linear, double? gap = null)
    {
        var lines = new List<(SignalSample, SignalSample)>();
        StripChartDecimator.Walk(samples, 160, 220, 1, maximumGapSeconds: gap,
            mode: mode, drawSegment: (a, b) => lines.Add((a, b)));
        return lines;
    }

    [Fact]
    public void LinearCrossingIsClippedWithoutAddingMeasurements()
    {
        var chart = new TrendChart();
        var trace = chart.AddSeries("A", "", Colors.Blue);
        chart.AddSample(trace, 100, 0, SignalQuality.Uncertain);
        chart.AddSample(trace, 200, 100);
        chart.AddSample(trace, 219, 81);
        var lines = new List<(SignalSample, SignalSample)>();
        var vertices = new List<SignalSample>();
        var stats = chart.WalkSeries(trace, 160, 220, 1, 1, (s, _) => vertices.Add(s),
            drawSegment: (a, b) => lines.Add((a, b)));
        Assert.Equal(TraceInterpolationMode.Linear, trace.InterpolationMode);
        Assert.Equal((At(160, 60, SignalQuality.Uncertain), At(200, 100)), lines[0]);
        Assert.Equal((At(200, 100), At(219, 81)), lines[1]);
        Assert.Equal(2, lines.Count);
        Assert.Equal(trace.Samples.Skip(1), vertices);
        Assert.Equal(3, trace.Samples.Count);
        Assert.Equal(2, stats.VisibleSampleCount);
        Assert.Equal(2, stats.SelectedPointCount);
        Assert.Equal(1, stats.EstimatedSegmentCount);
    }

    [Fact]
    public void HoldUsesPriorValueUntilEachChangeAndExtendsToHorizon()
    {
        var lines = Lines([At(100, 5), At(200, 8), At(219, 6)], TraceInterpolationMode.StepHold);
        Assert.Equal(5, lines.Count);
        Assert.Equal((At(160, 5), At(200, 5)), lines[0]);
        Assert.Equal((At(200, 5), At(200, 8)), lines[1]);
        Assert.Equal((At(200, 8), At(219, 8)), lines[2]);
        Assert.Equal((At(219, 8), At(219, 6)), lines[3]);
        Assert.Equal((At(219, 6), At(220, 6)), lines[4]);
    }

    [Theory]
    [InlineData(TraceInterpolationMode.Linear)]
    [InlineData(TraceInterpolationMode.StepHold)]
    public void ThresholdUsesOriginalIntervalBeforeClipping(TraceInterpolationMode mode)
    {
        SignalSample[] samples = [At(100, 5), At(220, 8)];
        Assert.Empty(Lines(samples, mode, 119));
        Assert.Equal(160, Lines(samples, mode, 120)[0].Start.TimestampSeconds);
        Assert.DoesNotContain(Lines([At(100, 5), At(160, 8)], mode), s => s.Start.Value == 5);
    }

    [Theory]
    [InlineData(SignalQuality.Bad)]
    [InlineData(SignalQuality.Unavailable)]
    [InlineData((SignalQuality)99)]
    public void NoSearchPastQualityBreak(SignalQuality quality)
    {
        SignalSample[] samples = [At(100, 1), At(150, 2, quality), At(220, 3)];
        Assert.Empty(Lines(samples));
        Assert.Empty(Lines(samples, TraceInterpolationMode.StepHold));
        Assert.Empty(Lines([At(100, 1), At(180, 2, quality)], TraceInterpolationMode.StepHold));
    }

    [Fact]
    public void OnlyHoldExtendsAStaleSampleAndExpiresAtOriginalTimePlusGap()
    {
        SignalSample[] samples = [At(100, 4)];
        Assert.Empty(Lines(samples));
        Assert.Equal((At(160, 4), At(175, 4)), Assert.Single(Lines(samples, TraceInterpolationMode.StepHold, 75)));
        Assert.Empty(Lines(samples, TraceInterpolationMode.StepHold, 60));
        Assert.Empty(Lines([At(190, 3), At(100, 4)], TraceInterpolationMode.StepHold));
        Assert.Empty(Lines([At(100, double.NaN)], TraceInterpolationMode.StepHold));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void HiddenClockAdvancesWindowWhileHeldValueStillDrivesScale(bool trend)
    {
        TimeSeriesControlBase chart = trend ? new TrendChart() : new StripChartRecorder();
        chart.AutoScale = true;
        chart.Minimum = -1;
        chart.Maximum = 1;
        chart.TimeWindowSeconds = 60;
        var trace = chart.AddSeries("state", "", Colors.Green);
        var clock = chart.AddSeries("clock", "", Colors.Blue);
        chart.SetSeriesVisibility(clock.Name, false);
        chart.AddSample(trace, 100, 50);
        chart.AddSample(clock, 220, 0);
        Assert.Equal((-1d, 1d), chart.GetEffectiveRange());
        Assert.True(chart.SetSeriesInterpolation(trace.Name, TraceInterpolationMode.StepHold));
        Assert.Equal((47.5, 52.5), chart.GetEffectiveRange());
        Assert.Equal(TraceInterpolationMode.Linear, clock.InterpolationMode);
        if (chart is TrendChart t) t.MaximumGapSeconds = 60;
        else ((StripChartRecorder)chart).MaximumGapSeconds = 60;
        Assert.Equal((-1d, 1d), chart.GetEffectiveRange());
        Assert.Single(trace.Samples);
    }
}
