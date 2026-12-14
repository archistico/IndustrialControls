using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12A6GaugeAvailabilityTests
{
    private static GaugeBase CreateGauge(int kind) => kind switch
    {
        0 => new RadialGauge(),
        1 => new LinearGauge(),
        2 => new DigitalGauge(),
        3 => new DeviationGauge(),
        _ => throw new ArgumentOutOfRangeException(nameof(kind))
    };

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void AvailabilityMasksPresentationNotRetainedMeasurement(int kind)
    {
        var gauge = CreateGauge(kind);
        gauge.Minimum = 0;
        gauge.Maximum = 100;
        gauge.Unit = "bar";
        gauge.Value = 42;
        Assert.True(gauge.HasReading);
        Assert.Equal("42.0 bar", gauge.FormattedValue);
        gauge.IsAvailable = false;
        AssertUnavailable(gauge);
        Assert.Equal(42d, gauge.Value);
        Assert.Equal(.42, gauge.NormalizedValue, 12);
        Assert.Equal(42d, gauge.Percentage, 12);
        gauge.Value = 75;
        gauge.DecimalPlaces = 2;
        gauge.Unit = "MPa";
        AssertUnavailable(gauge);
        Assert.Equal(75d, gauge.Value);
        gauge.IsAvailable = true;
        Assert.True(gauge.HasReading);
        Assert.Equal("75.00 MPa", gauge.FormattedValue);
        if (gauge is DeviationGauge deviation)
            Assert.Equal("+75.00", deviation.FormattedDeviation);
        gauge.Value = 0;
        Assert.True(gauge.HasReading);
        Assert.Equal("0.00 MPa", gauge.FormattedValue);
        Assert.Equal(GaugeStatus.Normal, gauge.Status);
        gauge.Value = 120;
        Assert.True(gauge.HasReading);
        Assert.Equal(GaugeStatus.OutOfRange, gauge.Status);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void InvalidReadingOrScaleCannotBeEnabledByHostFlag(int kind)
    {
        var gauge = CreateGauge(kind);
        gauge.Minimum = 0;
        gauge.Maximum = 100;
        gauge.IsAvailable = true;
        gauge.Value = double.NaN;
        AssertUnavailable(gauge);
        gauge.Value = 42;
        Assert.True(gauge.HasReading);
        gauge.Maximum = 0;
        AssertUnavailable(gauge);
        gauge.Maximum = 100;
        Assert.True(gauge.HasReading);
        if (gauge is DeviationGauge deviation)
        {
            deviation.Setpoint = double.PositiveInfinity;
            AssertUnavailable(gauge);
            deviation.Setpoint = 20;
            Assert.True(gauge.HasReading);
            Assert.Equal("+22.0", deviation.FormattedDeviation);
        }
    }

    [Fact]
    public void StandaloneRadialDialSuppressesNeedleOnlyForUnavailableOrInvalidReading()
    {
        var dial = new RadialGaugeDial { Value = 42 };
        Assert.True(dial.HasNeedle);
        dial.IsAvailable = false;
        Assert.False(dial.HasNeedle);
        Assert.Equal(42d, dial.Value);
        dial.IsAvailable = true;
        Assert.True(dial.HasNeedle);
        dial.Value = double.NaN;
        Assert.False(dial.HasNeedle);
        dial.Value = 0;
        Assert.True(dial.HasNeedle);
        dial.Maximum = 0;
        Assert.False(dial.HasNeedle);
    }

    [Fact]
    public Task Industrial90TemplatesHideLiveGeometryAndRestoreItWithoutNewValue() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var radial = new RadialGauge { Value = 42 };
        var linear = new LinearGauge { Value = 42 };
        var digital = new DigitalGauge { Value = 42 };
        var deviation = new DeviationGauge { Value = 42, Setpoint = 20 };
        GaugeBase[] gauges = [radial, linear, digital, deviation];
        foreach (var gauge in gauges) host.Children.Add(gauge);
        window.UpdateLayout();
        var needle = Assert.Single(radial.GetVisualDescendants().OfType<RadialGaugeDial>());
        var bar = Assert.Single(linear.GetVisualDescendants().OfType<ProgressBar>(), x => x.Name == "PART_ReadingBar");
        var noData = Assert.Single(linear.GetVisualDescendants().OfType<TextBlock>(), x => x.Name == "PART_NoReading");
        var signedBar = Assert.Single(deviation.GetVisualDescendants().OfType<DeviationGaugeDial>());
        Assert.True(needle.HasNeedle);
        Assert.True(bar.IsVisible);
        Assert.False(noData.IsVisible);
        Assert.True(signedBar.GetBarLayout().HasReading);
        foreach (var gauge in gauges) gauge.IsAvailable = false;
        window.UpdateLayout();
        Assert.False(needle.HasNeedle);
        Assert.False(bar.IsVisible);
        Assert.True(noData.IsVisible);
        Assert.False(signedBar.GetBarLayout().HasReading);
        foreach (var gauge in gauges)
        {
            AssertUnavailable(gauge);
            if (gauge is RadialGauge)
                Assert.Contains(gauge.GetVisualDescendants().OfType<TextBlock>(), x => x.Text == "—");
            else
                Assert.Contains(gauge.GetVisualDescendants().OfType<SevenSegmentDial>(), x => x.Text == "----");
            Assert.DoesNotContain("42.0", AutomationProperties.GetHelpText(gauge) ?? "");
            gauge.IsAvailable = true;
        }
        window.UpdateLayout();
        Assert.True(needle.HasNeedle);
        Assert.True(bar.IsVisible);
        Assert.False(noData.IsVisible);
        Assert.Equal(42d, bar.Value, 12);
        Assert.True(signedBar.GetBarLayout().HasReading);
        Assert.Equal("+22.0", deviation.FormattedDeviation);
    }, width: 900, height: 800);

    private static void AssertUnavailable(GaugeBase gauge)
    {
        Assert.False(gauge.HasReading);
        Assert.Equal(GaugeStatus.Unavailable, gauge.Status);
        Assert.Equal("—", gauge.FormattedValue);
        if (gauge is DeviationGauge deviation)
            Assert.Equal("—", deviation.FormattedDeviation);
        Assert.Contains("Unavailable", AutomationProperties.GetHelpText(gauge) ?? "");
    }
}
