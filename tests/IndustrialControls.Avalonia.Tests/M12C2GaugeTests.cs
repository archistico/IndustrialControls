using Avalonia.Controls;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12C2GaugeTests
{
    [Theory]
    [InlineData(9, false, false)]
    [InlineData(80, false, false)]
    [InlineData(100, false, true)]
    [InlineData(130, false, true)]
    [InlineData(168, true, true)]
    [InlineData(210, true, true)]
    [InlineData(320, true, true)]
    public void DialKeepsNeedleOutsideHubAndInsideTicks(double size, bool labels, bool minorTicks)
    {
        var layout = RadialGaugeDial.GetLayout(size);
        Assert.Equal(size, layout.Diameter * layout.Scale, 10);
        Assert.True(layout.LabelRadius > 9);
        Assert.True(layout.NeedleRadius > layout.LabelRadius);
        Assert.True(layout.NeedleRadius < layout.MajorInnerRadius);
        Assert.True(layout.MajorInnerRadius < layout.MinorInnerRadius);
        Assert.True(layout.MinorInnerRadius < layout.TickRadius);
        Assert.True(layout.TickRadius < layout.BandRadius);
        Assert.Equal(labels, layout.CanShowLabels);
        Assert.Equal(minorTicks, layout.CanShowMinorTicks);
        Assert.Equal(size >= 210 ? size / 2 - 53 : size * 52 / 210, layout.NeedleRadius * layout.Scale, 10);
    }

    [Theory]
    [InlineData(180, 51)]
    [InlineData(270, 51)]
    [InlineData(359.9, 51)]
    [InlineData(360, 50)]
    public void OnlyClosedArcOmitsFinalTick(double sweep, int expected)
    {
        var dial = new RadialGaugeDial { StartAngle = 30, SweepAngle = sweep };
        Assert.Equal(expected, dial.GetTickCount(50));
        var gauge = new RadialGauge { StartAngle = 30, SweepAngle = sweep, Value = 100 };
        Assert.Equal(30 + sweep, gauge.NeedleAngle);
    }

    [Fact]
    public Task ReadoutMovesOutsideCustomArcsAndReturnsToDefaultGap() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var gauge = new RadialGauge { Value = 65 };
        host.Children.Add(gauge);
        window.UpdateLayout();
        var dial = Assert.Single(gauge.GetVisualDescendants().OfType<RadialGaugeDial>());
        var readout = Assert.Single(gauge.GetVisualDescendants().OfType<StackPanel>(),
            item => item.Name == "PART_RadialReadout");
        var initial = readout.Bounds;
        Assert.True(initial.Top < dial.Bounds.Bottom);
        foreach (var (start, sweep) in new[] { (-135, 360), (0, 270), (-90, 180) })
        {
            gauge.StartAngle = start;
            gauge.SweepAngle = sweep;
            window.UpdateLayout();
            Assert.True(readout.Bounds.Top >= dial.Bounds.Bottom);
            Assert.Equal(sweep, dial.SweepAngle);
            Assert.Equal(start, dial.StartAngle);
        }
        gauge.StartAngle = -135;
        gauge.SweepAngle = 270;
        window.UpdateLayout();
        Assert.Equal(initial, readout.Bounds);
    }, height: 400);

    [Theory]
    [InlineData(0, 0, "0")]
    [InlineData(0, 1, "0.0")]
    [InlineData(0, 8, "0.00000000")]
    [InlineData(-0.004, 2, "0.00")]
    [InlineData(0.004, 2, "0.00")]
    [InlineData(-0.006, 2, "-0.01")]
    [InlineData(0.006, 2, "+0.01")]
    public void RawDeviationKeepsPrecisionInsideDeadband(double value, int decimals, string expected)
    {
        var gauge = new DeviationGauge { Deadband = 1, Value = value, DecimalPlaces = decimals };
        Assert.Equal(expected, gauge.FormattedDeviation);
        Assert.Equal(0, gauge.EffectiveDeviation);
        Assert.Equal(value, gauge.Deviation);
    }

    [Fact]
    public Task ZeroAndSignedValuesUseSameReadoutSpace() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var gauge = new DeviationGauge { DecimalPlaces = 2 };
        host.Children.Add(gauge);
        window.UpdateLayout();
        var text = Assert.Single(gauge.GetVisualDescendants().OfType<SevenSegmentDial>(),
            item => item.Name == "PART_DeviationReadout");
        var initial = text.Bounds;
        Assert.Equal("0.00", text.Text);
        foreach (var value in new[] { 0.1, -0.1, 0.001 })
        {
            gauge.Value = value;
            window.UpdateLayout();
            Assert.Equal(initial, text.Bounds);
            Assert.Equal(gauge.FormattedDeviation, text.Text);
        }
    });
}
