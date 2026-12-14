using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12F4CGaugeReadoutTests
{
    [Theory]
    [InlineData("50.02 Hz", true, "Hz", "50.02", "Numeric")]
    [InlineData("-1.25 bar", true, "bar", "-1.25", "Numeric")]
    [InlineData("+1.25", true, "MW", "+1.25", "Numeric")]
    [InlineData("0.00 V", true, "V", "0.00", "Numeric")]
    [InlineData("—", false, "Hz", "----", "Placeholder")]
    [InlineData("—", true, "Hz", "Err", "Invalid")]
    [InlineData("123456789.00 V", true, "V", "123456789.00", "Overflow")]
    [InlineData("12.3 kg / s", true, "kg / s", "12.3", "Numeric")]
    [InlineData("—", false, "", "----", "Placeholder")]
    public void AdapterKeepsUnitsSeparateAndDistinguishesReadoutStates(string formatted, bool available,
        string unit, string expected, string state)
    {
        var number = GaugeReadoutPresentation.Number(formatted, available, unit);
        Assert.Equal(expected, number);
        Assert.Equal(state, SevenSegmentModel.Create(number, "", 7, true).State.ToString());
    }

    [Theory]
    [InlineData(0, 7)]
    [InlineData(2, 7)]
    [InlineData(4, 9)]
    [InlineData(8, 13)]
    public void FixedWindowFitsEveryRepresentableGlyphCount(int decimals, int expected)
    {
        var digits = GaugeReadoutPresentation.Digits(decimals);
        Assert.Equal(expected, digits);
        var reserved = GaugeReadoutPresentation.ReservedWidth(digits, .1, 1);
        foreach (var text in new[] { "0", "+1.25", "-1.25", "----", "Err", "OF", new string('8', digits) })
        {
            var frame = SevenSegmentModel.Create(text, "", digits, true);
            Assert.InRange(SevenSegmentModel.ContentWidth(frame.Glyphs, .1, 1), 0, reserved);
        }
    }

    [Theory]
    [InlineData(GaugeStatus.Normal, "NORMAL")]
    [InlineData(GaugeStatus.Caution, "CAUTION")]
    [InlineData(GaugeStatus.Warning, "WARNING")]
    [InlineData(GaugeStatus.OutOfRange, "OUT OF RANGE")]
    [InlineData(GaugeStatus.Unavailable, "UNAVAILABLE")]
    public void MatrixReservesTheLongestCurrentStatus(GaugeStatus status, string expected)
    {
        var text = GaugeReadoutPresentation.MatrixStatus(status);
        Assert.Equal(12, text.Length);
        Assert.Equal(expected, text.TrimEnd());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public Task ActualTemplatesKeepWindowStableAndRestoreAvailability(int kind) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        GaugeBase gauge = kind switch
        {
            0 => new DigitalGauge(),
            1 => new LinearGauge(),
            2 => new LinearGauge { Orientation = GaugeOrientation.Vertical },
            _ => new DeviationGauge { Setpoint = 10, Deadband = .1 }
        };
        gauge.Width = kind == 2 ? 140 : 300;
        gauge.Minimum = -100; gauge.Maximum = 100;
        gauge.Unit = "bar"; gauge.DecimalPlaces = 2;
        gauge.Value = kind == 3 ? 10 : 0;
        host.Children.Add(gauge);
        window.UpdateLayout();
        var dial = Assert.Single(gauge.GetVisualDescendants().OfType<SevenSegmentDial>());
        Assert.True(dial.IsGaugeReadout);
        Assert.True(dial.LimitToDigits);
        Assert.Equal("0.00", dial.Text);
        Assert.Equal("bar", dial.Unit);
        Assert.Equal("bar", dial.Frame().Unit);
        var initial = dial.Bounds;
        Assert.True(initial.Width > 0);
        Assert.True(initial.Height > 0);
        foreach (var (value, expected) in new[] { (12.34, kind == 3 ? "+12.34" : "12.34"), (-12.34, "-12.34"), (0d, "0.00") })
        {
            gauge.Value = kind == 3 ? 10 + value : value;
            window.UpdateLayout();
            Assert.Equal(expected, dial.Text);
            Assert.Equal(initial, dial.Bounds);
            Assert.Equal("bar", dial.Frame().Unit);
        }
        gauge.Value = 42;
        gauge.IsAvailable = false;
        window.UpdateLayout();
        Assert.Equal("----", dial.Text);
        Assert.Equal(initial, dial.Bounds);
        Assert.Equal("—", gauge.FormattedValue);
        Assert.Equal(42d, gauge.Value);
        Assert.Contains("Unavailable", AutomationProperties.GetHelpText(gauge) ?? "");
        Assert.Equal("bar", dial.Unit);
        Assert.Equal("bar", dial.Frame().Unit);
        gauge.IsAvailable = true;
        window.UpdateLayout();
        Assert.Equal(kind == 3 ? "+32.00" : "42.00", dial.Text);
        gauge.Value = double.NaN;
        window.UpdateLayout();
        Assert.Equal("Err", dial.Text);
        Assert.Equal("bar", dial.Frame().Unit);
        Assert.Equal(initial, dial.Bounds);
        gauge.Value = 1e15;
        window.UpdateLayout();
        Assert.Equal(SevenSegmentState.Overflow, SevenSegmentModel.Create(dial.Text, "", dial.Digits, true).State);
        Assert.Equal(GaugeStatus.OutOfRange, gauge.Status);
        Assert.Equal("bar", dial.Frame().Unit);
        Assert.Equal(initial, dial.Bounds);
        if (gauge is DigitalGauge)
        {
            var matrix = Assert.Single(gauge.GetVisualDescendants().OfType<LedMatrixDial>());
            Assert.Equal("OUT OF RANGE", matrix.Text);
            Assert.Same(gauge.StatusBrush, matrix.LedBrush);
        }
    }, width: 900, height: 800);

    [Theory]
    [InlineData(0, 210, 100, 8)]
    [InlineData(0, 300, 100, 2)]
    [InlineData(1, 220, 84, 8)]
    [InlineData(1, 300, 84, 2)]
    [InlineData(2, 120, 180, 8)]
    [InlineData(2, 140, 205, 2)]
    [InlineData(3, 260, 110, 8)]
    [InlineData(3, 300, 110, 2)]
    public Task ReadoutAndMeterHaveIndependentBounds(int kind, double width, double height, int decimals) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        GaugeBase gauge = kind switch
        {
            0 => new DigitalGauge(),
            1 => new LinearGauge(),
            2 => new LinearGauge { Orientation = GaugeOrientation.Vertical },
            _ => new DeviationGauge()
        };
        gauge.Width = width; gauge.Height = height;
        gauge.Title = "PROCESS MEASUREMENT"; gauge.Unit = "rpm";
        gauge.Minimum = -100; gauge.Maximum = 100;
        gauge.DecimalPlaces = decimals; gauge.Value = 50.02;
        host.Children.Add(gauge);
        window.UpdateLayout();
        var dial = Assert.Single(gauge.GetVisualDescendants().OfType<SevenSegmentDial>());
        var frame = Assert.Single(gauge.GetVisualDescendants().OfType<Border>(), b => b.Name == "PART_ReadoutGroup");
        Rect At(Control part) => new(part.TranslatePoint(default, gauge)!.Value, part.Bounds.Size);
        var face = At(frame);
        var digits = At(dial);
        Assert.Equal("rpm", dial.Frame().Unit);
        Assert.True(digits.Width > 0 && digits.Height > 0);
        Assert.True(face.Left >= -.5 && face.Right <= width + .5);
        Assert.True(face.Top >= 0 && face.Bottom <= height + .5);
        Assert.True(digits.Top >= face.Top + 2 && digits.Bottom <= face.Bottom - 2);
        Assert.True(digits.Left >= face.Left + 2 && digits.Right <= face.Right - 2);
        Assert.True(frame.ClipToBounds);
        if (gauge is LinearGauge)
        {
            var meter = Assert.Single(gauge.GetVisualDescendants().OfType<DockPanel>(), c => c.Name == "PART_Meter");
            var track = Assert.Single(gauge.GetVisualDescendants().OfType<Grid>(), c => c.Name == "PART_Track");
            Assert.True(At(meter).Top >= face.Bottom + 3);
            Assert.True(At(track).Top >= At(meter).Top);
            Assert.True(track.ClipToBounds && meter.ClipToBounds);
            Assert.True(At(meter).Bottom <= height + .5);
        }
        else if (gauge is DeviationGauge)
        {
            var bar = Assert.Single(gauge.GetVisualDescendants().OfType<DeviationGaugeDial>());
            Assert.True(face.Top >= 3);
            Assert.True(At(bar).Top >= face.Bottom + 6);
            Assert.True(At(bar).Bottom <= height + .5);
        }
        else
        {
            var matrix = Assert.Single(gauge.GetVisualDescendants().OfType<LedMatrixDial>());
            Assert.True(At(matrix).Top >= digits.Bottom + 3);
            Assert.True(At(matrix).Bottom <= face.Bottom - 2);
        }
        gauge.Unit = "";
        window.UpdateLayout();
        Assert.Equal("", dial.Frame().Unit);
        gauge.Unit = "rpm";
        window.UpdateLayout();
        Assert.Equal("rpm", dial.Frame().Unit);
        Assert.Equal(face, At(frame));
    }, width: 900, height: 800);

    [Fact]
    public Task InternalRadialAndStandaloneSegmentRenderersAreNotConverted() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var radial = new RadialGauge { Value = 50 };
        var seven = new SevenSegmentDisplay { Text = "12.34" };
        host.Children.Add(radial); host.Children.Add(seven);
        window.UpdateLayout();
        var externalFace = Assert.Single(radial.GetVisualDescendants().OfType<Border>(), b => b.Name == "PART_RadialExternalFace");
        Assert.False(externalFace.IsVisible);
        Assert.Contains(radial.GetVisualDescendants().OfType<TextBlock>(), b => b.Name == "PART_RadialInternalValue" && b.IsVisible);
        var standalone = Assert.Single(seven.GetVisualDescendants().OfType<SevenSegmentDial>());
        Assert.False(standalone.IsGaugeReadout);
        standalone.Unit = "rpm";
        Assert.Equal("", standalone.Frame().Unit);
        standalone.Text = "12.34 rpm";
        Assert.Equal("rpm", standalone.Frame().Unit);
    }, height: 600);
}
