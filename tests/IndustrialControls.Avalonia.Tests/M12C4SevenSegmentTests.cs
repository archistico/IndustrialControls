using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12C4SevenSegmentTests
{
    [Theory]
    [InlineData(-1, 6, 1, true, "-001.0", false)]
    [InlineData(-5.2, 5, 1, true, "-05.2", false)]
    [InlineData(-123, 6, 1, true, "-123.0", false)]
    [InlineData(-1234, 6, 1, true, "-1234.0", true)]
    [InlineData(-9, 2, 0, true, "-9", false)]
    [InlineData(-9, 1, 0, true, "-9", true)]
    [InlineData(-0.25, 5, 2, true, "-0.25", false)]
    [InlineData(-0.25, 4, 2, true, "-0.25", true)]
    [InlineData(0, 6, 1, true, "0000.0", false)]
    [InlineData(1, 6, 1, true, "0001.0", false)]
    [InlineData(-1, 6, 1, false, "-0001.0", false)]
    [InlineData(-5.2, 5, 1, false, "-005.2", false)]
    public void CapacityReservesOnlySignPadding(double value, int digits, int decimals, bool limit, string expected, bool overflow)
    {
        var display = new SevenSegmentDisplay { Value = value, Digits = digits,
            DecimalPlaces = decimals, ShowLeadingZeros = true, LimitToDigits = limit, Unit = "V" };
        Assert.Equal(expected + " V", display.Text);
        Assert.Equal(value, display.Value);
        var frame = SevenSegmentModel.Create(display.Text, display.Unit, digits, limit);
        Assert.Equal(overflow ? SevenSegmentState.Overflow : SevenSegmentState.Numeric, frame.State);
        Assert.Equal("V", frame.Unit);
        Assert.Equal((overflow ? "Display overflow: " : "") + expected + " V", display.AccessibleReadout);
    }

    [Theory]
    [InlineData("-", 1, true, 1, false)]
    [InlineData("----", 4, true, 4, false)]
    [InlineData("----", 3, true, 2, true)]
    [InlineData("----", 1, false, 4, false)]
    [InlineData("1-2", 3, true, 3, false)]
    [InlineData("-1-", 3, true, 3, false)]
    [InlineData("12.-", 4, true, 3, false)]
    [InlineData("--12", 4, true, 4, false)]
    public void PlaceholderGlyphsAndCapacity(string text, int digits, bool limit, int glyphCount, bool overflow)
    {
        var frame = SevenSegmentModel.Create(text + " V", "V", digits, limit);
        Assert.Equal(overflow ? SevenSegmentState.Overflow : SevenSegmentState.Placeholder, frame.State);
        Assert.Equal("V", frame.Unit);
        Assert.Equal(glyphCount, frame.Glyphs.Length);
        if (overflow)
            Assert.Equal(new byte[] { 0x3f, 0x71 }, frame.Glyphs.Select(g => g.Mask));
        else
        {
            Assert.Equal(text.Count(c => c == '-'), frame.Glyphs.Count(g => g.Mask == 0x40));
            Assert.Equal(text.Count(c => c == '.'), frame.Glyphs.Count(g => g.DecimalPoint));
        }
    }

    [Theory]
    [InlineData("12..3")]
    [InlineData("12.")]
    [InlineData("-.5")]
    [InlineData("1-.2")]
    [InlineData("12,3")]
    [InlineData("STANDBY")]
    public void UnsupportedSyntaxUsesErrorSegments(string text)
    {
        var frame = SevenSegmentModel.Create(text, "", 6, true);
        Assert.Equal(SevenSegmentState.Invalid, frame.State);
        Assert.Equal(new byte[] { 0x79, 0x50, 0x50 }, frame.Glyphs.Select(g => g.Mask));
    }

    [Fact]
    public void CapacityChangesReformatGeneratedTextButKeepManualOverride()
    {
        var display = new SevenSegmentDisplay { Value = -1, Digits = 6, ShowLeadingZeros = true };
        Assert.Equal("-0001.0", display.Text);
        display.LimitToDigits = true;
        Assert.Equal("-001.0", display.Text);
        display.LimitToDigits = false;
        Assert.Equal("-0001.0", display.Text);
        display.Text = "----";
        display.LimitToDigits = true;
        Assert.Equal("----", display.Text);
        Assert.Equal("----", display.AccessibleReadout);
    }

    [Fact]
    public void TrueOverflowNeverTruncatesAndCanRecover()
    {
        var display = new SevenSegmentDisplay { Value = -1234, Digits = 6, ShowLeadingZeros = true, LimitToDigits = true };
        Assert.Equal("-1234.0", display.Text);
        Assert.Equal("Display overflow: -1234.0", display.AccessibleReadout);
        display.Digits = 7;
        Assert.Equal("-1234.0", display.Text);
        Assert.Equal("-1234.0", display.AccessibleReadout);
    }

    [Fact]
    public Task ActualTemplateReceivesCorrectedTextAndPlaceholder() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var display = new SevenSegmentDisplay { Value = -1, Digits = 6, ShowLeadingZeros = true, LimitToDigits = true };
        host.Children.Add(display);
        window.UpdateLayout();
        var dial = Assert.Single(display.GetVisualDescendants().OfType<SevenSegmentDial>());
        Assert.Equal("-001.0", dial.Text);
        Assert.True(dial.LimitToDigits);
        Assert.Equal(6, dial.Digits);
        display.Text = "----";
        window.UpdateLayout();
        Assert.Equal("----", dial.Text);
        Assert.Equal(SevenSegmentState.Placeholder, SevenSegmentModel.Create(dial.Text, dial.Unit, dial.Digits, dial.LimitToDigits).State);
    });
}
