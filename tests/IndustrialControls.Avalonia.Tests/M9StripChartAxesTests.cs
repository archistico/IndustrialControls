using Avalonia.Media;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M9StripChartAxesTests
{
    [Theory]
    [InlineData(.012, .02)]
    [InlineData(.21, .5)]
    [InlineData(1, 1)]
    [InlineData(2.1, 5)]
    [InlineData(6, 10)]
    [InlineData(31, 50)]
    public void NiceStepRoundsUp(double requested, double expected) =>
        Assert.Equal(expected, StripChartAxes.NiceStep(requested), 12);

    [Theory]
    [InlineData(60, 800, false, 10, 10)]
    [InlineData(60, 800, true, 10, 10)]
    [InlineData(60, 160, false, 2, 30)]
    [InlineData(60, 160, true, 2, 50)]
    public void GridSpacingRespectsWidth(double span, double width, bool adaptive, double manual, double expected) =>
        Assert.Equal(expected, StripChartAxes.TimeStep(span, width, adaptive, manual), 12);

    [Fact]
    public void RelativeTicksHaveZeroAtRightAndOrderedFractions()
    {
        var ticks = StripChartAxes.Ticks(-10, 0, 2, 800, true);
        Assert.Equal(-10, ticks[0].Value, 12);
        Assert.Equal(0, ticks[^1].Value, 12);
        Assert.Equal(1, ticks[^1].Fraction, 12);
        Assert.Equal(6, ticks.Count(t => t.IsMajor));
        Assert.All(ticks, t => Assert.InRange(t.Fraction, 0, 1));
        Assert.True(ticks.Zip(ticks.Skip(1)).All(p => p.First.Fraction < p.Second.Fraction));
    }

    [Fact]
    public void AcquisitionTicksAreAlignedToOrigin()
    {
        var ticks = StripChartAxes.Ticks(101, 109, 2, 800, false);
        Assert.Equal(new double[] { 102, 104, 106, 108 }, ticks.Select(t => t.Value));
    }

    [Fact]
    public void IfOnlyMinorTicksFitUseLabeledEndpoints()
    {
        var ticks = StripChartAxes.Ticks(103, 110, 50, 800, true);
        Assert.Equal(new double[] { 103, 110 }, ticks.Select(t => t.Value));
        Assert.All(ticks, t => Assert.True(t.IsMajor));
    }

    [Theory]
    [InlineData(0, 100, 1e-100)]
    [InlineData(1e16, 1e16 + 32, .001)]
    [InlineData(-double.MaxValue, double.MaxValue, 1)]
    [InlineData(-1e-300, 1e-300, 1e-301)]
    public void PathologicalGridIsBounded(double low, double high, double step)
    {
        var ticks = StripChartAxes.Ticks(low, high, step, 800, true);
        Assert.InRange(ticks.Count, 1, StripChartAxes.MaximumTicks);
        Assert.All(ticks, t => { Assert.True(double.IsFinite(t.Value)); Assert.InRange(t.Fraction, 0, 1); });
    }

    [Fact]
    public void WindowRangeExcludesOldHiddenAndInvalidSamples()
    {
        var chart = new StripChartRecorder { AutoScale = true, TimeWindowSeconds = 10 };
        var a = chart.AddSeries("A", "bar", Colors.Green);
        var hidden = chart.AddSeries("B", "bar", Colors.Blue);
        chart.AddSample(a, 0, 1000);
        chart.AddSample(a, 10, 20);
        chart.AddSample(a, 15, 30, SignalQuality.Uncertain);
        chart.AddSample(a, 20, -900, SignalQuality.Bad);
        chart.AddSample(hidden, 20, 2000);
        chart.SetSeriesVisibility("B", false);
        var range = ((TimeSeriesControlBase)chart).GetEffectiveRange();
        Assert.Equal(19.2, range.Minimum, 10);
        Assert.Equal(30.8, range.Maximum, 10);
    }

    [Fact]
    public void EmptyAndConstantRangesRemainUsable()
    {
        var chart = new StripChartRecorder { AutoScale = true, Minimum = -4, Maximum = 4 };
        var series = chart.AddSeries("A", "", Colors.Green);
        Assert.Equal((-4.0, 4.0), chart.GetEffectiveRange());
        chart.AddSample(series, 1, 0);
        Assert.Equal((-1.0, 1.0), chart.GetEffectiveRange());
        chart.ClearSamples();
        Assert.Equal((-4.0, 4.0), chart.GetEffectiveRange());
    }

    [Fact]
    public void HoldExpandsImmediatelyContractsOnlyAfterAcquisitionTime()
    {
        var hold = new StripChartRangeHold();
        Assert.Equal((0.0, 10.0), hold.Update((0, 10), 0, 2));
        Assert.Equal((-5.0, 10.0), hold.Update((-5, 8), 1, 2));
        Assert.Equal((-5.0, 10.0), hold.Update((2, 8), 2, 2));
        Assert.Equal((-5.0, 10.0), hold.Update((3, 7), 2, 2));
        Assert.Equal((3.0, 7.0), hold.Update((3, 7), 4, 2));
    }

    [Fact]
    public void HoldResetsAfterClockRegressionOrExplicitReset()
    {
        var hold = new StripChartRangeHold();
        hold.Update((0, 100), 10, 4);
        Assert.Equal((20.0, 30.0), hold.Update((20, 30), 1, 4));
        hold.Reset();
        Assert.Equal((1.0, 2.0), hold.Update((1, 2), 5, 4));
    }

    [Fact]
    public void HoldExpansionRestartsContractionInterval()
    {
        var hold = new StripChartRangeHold();
        hold.Update((0, 10), 0, 2);
        hold.Update((2, 8), 1, 2);
        Assert.Equal((0.0, 11.0), hold.Update((2, 11), 2, 2));
        Assert.Equal((0.0, 11.0), hold.Update((2, 8), 3, 2));
        Assert.Equal((2.0, 8.0), hold.Update((2, 8), 5, 2));
    }

    [Fact]
    public void ExtremeFiniteRangeMapsMidpointWithoutOverflow()
    {
        Assert.Equal(.5, StripChartAxes.Fraction(0, -double.MaxValue, double.MaxValue));
        Assert.Equal(0, StripChartAxes.Fraction(-double.MaxValue, -double.MaxValue, double.MaxValue));
        Assert.Equal(1, StripChartAxes.Fraction(double.MaxValue, -double.MaxValue, double.MaxValue));
    }

    [Fact]
    public void DefaultsKeepManualGridAndOptInHold()
    {
        var chart = new StripChartRecorder();
        Assert.True(chart.ShowAxes);
        Assert.True(chart.ShowGrid);
        Assert.True(chart.ShowLegend);
        Assert.False(chart.AdaptiveGrid);
        Assert.Equal(0, chart.AutoScaleHoldSeconds);
        Assert.Equal(StripChartTimeLabelMode.Relative, chart.TimeLabelMode);
    }

    [Fact]
    public void ChangingWindowResetsHeldRange()
    {
        var chart = new StripChartRecorder { AutoScale = true, TimeWindowSeconds = 20, AutoScaleHoldSeconds = 10 };
        var a = chart.AddSeries("A", "", Colors.Green);
        chart.AddSample(a, 0, 100);
        chart.AddSample(a, 10, 5);
        Assert.True(chart.GetEffectiveRange().Maximum >= 100);
        chart.TimeWindowSeconds = 2;
        Assert.Equal((4.0, 6.0), chart.GetEffectiveRange());
    }
}
