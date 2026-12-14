using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12F4DRadialReadoutTests
{
    [Theory]
    [InlineData(-135, 270, 220)]
    [InlineData(-135, 270, 300)]
    [InlineData(-90, 180, 220)]
    [InlineData(-90, 180, 300)]
    [InlineData(0, 360, 220)]
    [InlineData(0, 360, 300)]
    [InlineData(0, 270, 220)]
    [InlineData(0, 270, 300)]
    public Task RadialPlacementAndReadoutStates(double start, double sweep, double width) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var internalReadout = start == -135 && sweep == 270;
        var gauge = new RadialGauge { Title = "PRESSURE", Unit = "bar", Width = width,
            StartAngle = start, SweepAngle = sweep, Minimum = -100, Maximum = 100,
            CautionHigh = 70, WarningHigh = 90, DecimalPlaces = 2, Value = 50.02 };
        host.Children.Add(gauge);
        window.UpdateLayout();
        var analog = Assert.Single(gauge.GetVisualDescendants().OfType<RadialGaugeDial>());
        var face = Assert.Single(gauge.GetVisualDescendants().OfType<Border>(), b => b.Name == "PART_RadialExternalFace");
        var legacy = Assert.Single(gauge.GetVisualDescendants().OfType<TextBlock>(), b => b.Name == "PART_RadialInternalValue");
        var legacyStatus = Assert.Single(gauge.GetVisualDescendants().OfType<TextBlock>(), b => b.Name == "PART_RadialInternalStatus");
        var digits = Assert.Single(gauge.GetVisualDescendants().OfType<SevenSegmentDial>());
        var status = Assert.Single(gauge.GetVisualDescendants().OfType<LedMatrixDial>());
        Rect At(Control part) => new(part.TranslatePoint(default, gauge)!.Value, part.Bounds.Size);
        Assert.Equal(internalReadout, legacy.IsVisible);
        Assert.Equal(internalReadout, legacyStatus.IsVisible);
        Assert.Equal(!internalReadout && sweep is not (180 or 360), face.IsVisible);
        Assert.Equal(new Size(210, 210), analog.Bounds.Size);
        Assert.Equal(start, analog.StartAngle);
        Assert.Equal(sweep, analog.SweepAngle);
        if (sweep is 180 or 360)
        {
            Assert.False(digits.IsEffectivelyVisible);
            Assert.False(status.IsEffectivelyVisible);
            Assert.True(analog.HasNeedle);
            Assert.Equal(236d, gauge.MinHeight);
            return;
        }
        Assert.Equal(internalReadout ? 272d : 362d, gauge.MinHeight);
        if (internalReadout)
        {
            Assert.Equal(gauge.FormattedValue, legacy.Text);
            Assert.True(At(legacy).Top < At(analog).Bottom);
            gauge.IsAvailable = false;
            window.UpdateLayout();
            Assert.Equal("—", legacy.Text);
            Assert.False(analog.HasNeedle);
            return;
        }
        var initial = At(face);
        Assert.True(face.ClipToBounds);
        Assert.True(initial.Top >= At(analog).Bottom + 4);
        Assert.True(initial.Left >= 0 && initial.Right <= gauge.Bounds.Width + .5);
        Assert.True(initial.Bottom <= gauge.Bounds.Height + .5);
        Assert.True(At(digits).Top >= initial.Top + 2 && At(digits).Width > 0);
        Assert.True(At(status).Top >= At(digits).Bottom + 3 && At(status).Bottom <= initial.Bottom - 2);
        Assert.True(digits.IsGaugeReadout && digits.LimitToDigits);
        foreach (var (value, available, expected, state) in new[]
        {
            (50.02, true, "50.02", "NORMAL"), (80d, true, "80.00", "CAUTION"),
            (95d, true, "95.00", "WARNING"), (-12.34, true, "-12.34", "NORMAL"),
            (0d, true, "0.00", "NORMAL"), (42d, false, "----", "UNAVAILABLE"),
            (double.NaN, true, "Err", "UNAVAILABLE"), (120d, true, "120.00", "OUT OF RANGE"),
            (1e15, true, "1000000000000000.00", "OUT OF RANGE")
        })
        {
            gauge.Value = value; gauge.IsAvailable = available;
            window.UpdateLayout();
            Assert.Equal(expected, digits.Text);
            Assert.Equal("bar", digits.Frame().Unit);
            Assert.Equal(state, status.Text.TrimEnd());
            Assert.Same(gauge.StatusBrush, status.LedBrush);
            Assert.Equal(gauge.HasReading, analog.HasNeedle);
            Assert.Equal(initial, At(face));
        }
        Assert.Equal(SevenSegmentState.Overflow, digits.Frame().State);
        gauge.Value = .12345678; gauge.DecimalPlaces = 8; gauge.Unit = "rpm";
        window.UpdateLayout();
        Assert.Equal("0.12345678", digits.Text);
        Assert.Equal("rpm", digits.Frame().Unit);
        Assert.Equal(initial, At(face));
        gauge.Maximum = gauge.Minimum;
        window.UpdateLayout();
        Assert.Equal("Err", digits.Text);
        Assert.False(analog.HasNeedle);
    }, width: 900, height: 500);

    [Fact]
    public Task ArcChangesSwitchReadoutWithoutRecreatingAnalogDial() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var gauge = new RadialGauge { Value = 65, Unit = "%" };
        host.Children.Add(gauge); window.UpdateLayout();
        var analog = Assert.Single(gauge.GetVisualDescendants().OfType<RadialGaugeDial>());
        var face = Assert.Single(gauge.GetVisualDescendants().OfType<Border>(), b => b.Name == "PART_RadialExternalFace");
        var legacy = Assert.Single(gauge.GetVisualDescendants().OfType<TextBlock>(), b => b.Name == "PART_RadialInternalValue");
        var original = legacy.Bounds;
        foreach (var (start, sweep) in new[] { (-90d, 180d), (0d, 360d), (-135d, 270d) })
        {
            gauge.StartAngle = start; gauge.SweepAngle = sweep; window.UpdateLayout();
            Assert.Same(analog, Assert.Single(gauge.GetVisualDescendants().OfType<RadialGaugeDial>()));
            Assert.Equal(start == -135 && sweep == 270, legacy.IsVisible);
            Assert.False(face.IsVisible);
        }
        Assert.Equal(original, legacy.Bounds);
    }, width: 900, height: 500);
}
