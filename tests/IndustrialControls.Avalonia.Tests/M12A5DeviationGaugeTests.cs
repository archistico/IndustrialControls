using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12A5DeviationGaugeTests
{
    [Theory]
    [InlineData(-100, 100, -40, .5, .3, 0)]
    [InlineData(-100, 100, 40, .5, .7, 0)]
    [InlineData(-20, 100, -10, 1d/6, 1d/12, 0)]
    [InlineData(-20, 100, 40, 1d/6, .5, 0)]
    [InlineData(-20, 100, 0, 1d/6, 1d/6, 0)]
    [InlineData(-20, 100, -20, 1d/6, 0, 0)]
    [InlineData(-20, 100, 100, 1d/6, 1, 0)]
    [InlineData(-20, 100, -40, 1d/6, 0, -1)]
    [InlineData(-20, 100, 120, 1d/6, 1, 1)]
    [InlineData(0, 100, 40, 0, .4, 0)]
    [InlineData(-100, 0, -40, 1, .6, 0)]
    public void FillStartsAtEngineeringZero(double min, double max, double deviation,
        double zero, double end, int overflow)
    {
        var gauge = new DeviationGauge { Minimum = min, Maximum = max, Setpoint = 200, Value = 200 + deviation };
        var layout = DeviationBarLayout.Create(min, max, gauge.EffectiveDeviation, gauge.Deadband, gauge.Status);
        Assert.True(layout.HasScale);
        Assert.True(layout.HasZero);
        Assert.True(layout.HasReading);
        Assert.Equal(zero, layout.Zero, 12);
        Assert.Equal(end, layout.End, 12);
        Assert.Equal(Math.Min(zero, end), layout.FillStart, 12);
        Assert.Equal(Math.Max(zero, end), layout.FillEnd, 12);
        Assert.Equal(overflow, layout.OverflowDirection);
        Assert.Equal(overflow == 0 ? GaugeStatus.Normal : GaugeStatus.OutOfRange, gauge.Status);
        Assert.Equal(end, gauge.NormalizedValue, 12);
    }

    [Theory]
    [InlineData(3, 5, 0)]
    [InlineData(-5, 5, 0)]
    [InlineData(5, 5, 0)]
    [InlineData(6, 5, 6)]
    [InlineData(-6, 5, -6)]
    [InlineData(3, 0, 3)]
    public void DeadbandUsesEffectiveDeviationAndRetainsRawValue(double raw, double band, double expected)
    {
        var gauge = new DeviationGauge { Minimum = -20, Maximum = 100, Value = raw, Deadband = band };
        var layout = DeviationBarLayout.Create(-20, 100, gauge.EffectiveDeviation, band, gauge.Status);
        Assert.Equal(raw, gauge.Deviation);
        Assert.Equal(expected, gauge.EffectiveDeviation);
        Assert.Equal((20 - band) / 120, layout.DeadbandStart, 12);
        Assert.Equal((20 + band) / 120, layout.DeadbandEnd, 12);
        Assert.Equal(Math.Abs(expected) / 120, layout.FillEnd - layout.FillStart, 12);
    }

    [Theory]
    [InlineData(10, 100)]
    [InlineData(-100, -10)]
    public void ValidDomainWithoutZeroDoesNotInventAReference(double min, double max)
    {
        var gauge = new DeviationGauge { Minimum = min, Maximum = max, Value = (min + max) / 2 };
        var layout = DeviationBarLayout.Create(min, max, gauge.EffectiveDeviation, 0, gauge.Status);
        Assert.True(layout.HasScale);
        Assert.False(layout.HasZero);
        Assert.False(layout.HasReading);
        Assert.Equal(GaugeStatus.Normal, gauge.Status);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(100, -20)]
    [InlineData(double.NaN, 100)]
    [InlineData(-100, double.PositiveInfinity)]
    [InlineData(double.MinValue, double.MaxValue)]
    public void InvalidDomainHasNoGeometry(double min, double max)
    {
        var layout = DeviationBarLayout.Create(min, max, 10, 5, GaugeStatus.Normal);
        Assert.False(layout.HasScale);
        Assert.False(layout.HasZero);
        Assert.False(layout.HasReading);
    }

    [Fact]
    public void UnavailableOrNonfiniteReadingHasNoFillAndDeadbandIsClipped()
    {
        var unavailable = DeviationBarLayout.Create(-20, 100, 40, 200, GaugeStatus.Unavailable);
        Assert.False(unavailable.HasReading);
        Assert.Equal(unavailable.Zero, unavailable.End);
        Assert.Equal(0d, unavailable.DeadbandStart);
        Assert.Equal(1d, unavailable.DeadbandEnd);
        var invalid = DeviationBarLayout.Create(-20, 100, double.NaN, 5, GaugeStatus.Normal);
        Assert.False(invalid.HasReading);
        var huge = DeviationBarLayout.Create(-20, 100, 0, double.PositiveInfinity, GaugeStatus.Normal);
        Assert.Equal(0d, huge.DeadbandStart);
        Assert.Equal(1d, huge.DeadbandEnd);
    }

    [Fact]
    public Task TemplateUsesLiveDeviationGeometryWithoutChangingNumericContract() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var gauge = new DeviationGauge { Minimum = -20, Maximum = 100, Value = 40, Deadband = 5 };
        host.Children.Add(gauge);
        window.UpdateLayout();
        var dial = Assert.Single(gauge.GetVisualDescendants().OfType<DeviationGaugeDial>());
        Assert.False(dial.IsHitTestVisible);
        Assert.Equal(1d/6, dial.GetBarLayout().Zero, 12);
        Assert.Equal(.5, dial.GetBarLayout().End, 12);
        Assert.Same(gauge.StatusBrush, dial.StatusBrush);
        gauge.Value = -10;
        Assert.Equal(1d/12, dial.GetBarLayout().End, 12);
        gauge.Value = 3;
        Assert.Equal(0d, dial.EffectiveDeviation);
        Assert.Equal("+3.0", gauge.FormattedDeviation);
        Assert.Equal(dial.GetBarLayout().Zero, dial.GetBarLayout().End);
        gauge.Deadband = 2;
        Assert.Equal(3d, dial.EffectiveDeviation);
        gauge.IsAvailable = false;
        Assert.False(dial.GetBarLayout().HasReading);
        gauge.IsAvailable = true;
        Assert.True(dial.GetBarLayout().HasReading);
        gauge.Minimum = 10;
        Assert.False(dial.GetBarLayout().HasZero);
    });
}
