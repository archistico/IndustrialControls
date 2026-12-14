using System.Globalization;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M9SevenSegmentTests
{
    [Theory]
    [InlineData('0', "abcdef")]
    [InlineData('1', "bc")]
    [InlineData('2', "abdeg")]
    [InlineData('3', "abcdg")]
    [InlineData('4', "bcfg")]
    [InlineData('5', "acdfg")]
    [InlineData('6', "acdefg")]
    [InlineData('7', "abc")]
    [InlineData('8', "abcdefg")]
    [InlineData('9', "abcdfg")]
    [InlineData('-', "g")]
    [InlineData(' ', "")]
    public void MaskMatchesNamedBars(char digit, string bars)
    {
        var mask = SevenSegmentModel.Mask(digit);
        var actual = new string(Enumerable.Range(0, 7).Where(i => (mask & (1 << i)) != 0)
            .Select(i => (char)('a' + i)).ToArray());
        Assert.Equal(bars, actual);
    }

    [Fact]
    public void DecimalIsAttachedToPreviousDigitAndUnitIsSeparate()
    {
        var frame = SevenSegmentModel.Create("-12.34 kV", "kV", 6, false);
        Assert.Equal(SevenSegmentState.Numeric, frame.State);
        Assert.Equal("kV", frame.Unit);
        Assert.Equal(new[] { false, false, true, false, false }, frame.Glyphs.Select(g => g.DecimalPoint));
        Assert.Equal(SevenSegmentModel.Mask('-'), frame.Glyphs[0].Mask);
    }

    [Theory]
    [InlineData("123.4", 5, true, false)]
    [InlineData("123.4", 4, true, true)]
    [InlineData("-123", 3, true, true)]
    [InlineData("123456", 3, false, false)]
    [InlineData("123", 3, true, false)]
    public void CapacityIsOptInAndIncludesSignAndPoint(string text, int digits, bool limit, bool overflow)
    {
        var frame = SevenSegmentModel.Create(text, "", digits, limit);
        Assert.Equal(overflow ? SevenSegmentState.Overflow : SevenSegmentState.Numeric, frame.State);
        if (overflow) Assert.Equal(new byte[] { 0x3f, 0x71 }, frame.Glyphs.Select(g => g.Mask));
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void NonFiniteValueHasDistinctStatus(double value)
    {
        var display = new SevenSegmentDisplay { Value = value, Unit = "V" };
        Assert.Equal(value.ToString("F1", CultureInfo.InvariantCulture) + " V", display.Text);
        var frame = SevenSegmentModel.Create(display.Text, display.Unit, 1, true);
        Assert.Equal(SevenSegmentState.Invalid, frame.State);
        Assert.Equal(new byte[] { 0x79, 0x50, 0x50 }, frame.Glyphs.Select(g => g.Mask));
        Assert.Equal("V", frame.Unit);
    }

    [Theory]
    [InlineData("STANDBY")]
    [InlineData("12..3")]
    [InlineData("1.2.3")]
    [InlineData("12.")]
    [InlineData("12 rpm")]
    [InlineData("")]
    public void UnsupportedTextUsesSegmentsAndPreservesOriginal(string text)
    {
        var frame = SevenSegmentModel.Create(text, "kV", 2, true);
        Assert.Equal(text.Length == 0 ? SevenSegmentState.Missing : SevenSegmentState.Invalid, frame.State);
        Assert.Equal(text.Length == 0 ? Array.Empty<byte>() : new byte[] { 0x79, 0x50, 0x50 }, frame.Glyphs.Select(g => g.Mask));
        var display = new SevenSegmentDisplay { Text = text };
        Assert.Equal(text, display.Text);
        Assert.Equal(text.Length == 0 ? "No data" : "Invalid numeric value: " + text, display.AccessibleReadout);
    }

    [Fact]
    public void SingleHyphenUsesMiddleSegmentInsteadOfLegacyFallback()
    {
        var frame = SevenSegmentModel.Create("-", "kV", 2, true);
        Assert.Equal(SevenSegmentState.Placeholder, frame.State);
        Assert.Equal(new SevenSegmentGlyph(0x40), Assert.Single(frame.Glyphs));
    }

    [Fact]
    public void ExistingFormattingAndLeadingZeroSemanticsRemain()
    {
        var display = new SevenSegmentDisplay { Value = -5.2, Digits = 5, DecimalPlaces = 1, ShowLeadingZeros = true, Unit = "°C" };
        Assert.Equal("-005.2 °C", display.Text);
        display.ShowLeadingZeros = false;
        Assert.Equal("-5.2 °C", display.Text);
        display.DecimalPlaces = 2;
        Assert.Equal("-5.20 °C", display.Text);
        display.Unit = "";
        Assert.Equal("-5.20", display.Text);
    }

    [Theory]
    [InlineData(2.5, 0, "2")]
    [InlineData(3.5, 0, "4")]
    public void StandardFixedPointFormattingRemainsInvariant(double value, int decimals, string expected)
    {
        var display = new SevenSegmentDisplay { Value = value, DecimalPlaces = decimals };
        Assert.Equal(expected, display.Text);
    }

    [Fact]
    public void NegativeZeroAfterNonzeroUsesExistingFixedPointFormat()
    {
        var negativeZero = BitConverter.Int64BitsToDouble(long.MinValue);
        var display = new SevenSegmentDisplay { Value = 1, DecimalPlaces = 1 };
        display.Value = negativeZero;
        Assert.Equal(negativeZero.ToString("F1", CultureInfo.InvariantCulture), display.Text);
    }

    [Fact]
    public void AccessibleReadoutTracksStatusWithoutChangingRawText()
    {
        var display = new SevenSegmentDisplay { Value = 1234, DecimalPlaces = 0, Digits = 3 };
        Assert.Equal("1234", display.AccessibleReadout);
        display.LimitToDigits = true;
        Assert.Equal("Display overflow: 1234", display.AccessibleReadout);
        Assert.Equal("1234", display.Text);
        display.Digits = 4;
        Assert.Equal("1234", display.AccessibleReadout);
        display.Value = double.NaN;
        Assert.StartsWith("Invalid numeric value: ", display.AccessibleReadout);
        display.Text = "STANDBY";
        Assert.Equal("Invalid numeric value: STANDBY", display.AccessibleReadout);
    }

    [Fact]
    public void AdditivePropertiesHaveStableDefaultsAndValidateRange()
    {
        var display = new SevenSegmentDisplay();
        Assert.True(display.ShowInactiveSegments);
        Assert.False(display.LimitToDigits);
        Assert.Equal(.18, display.SegmentThickness);
        Assert.Equal(.10, display.SegmentSlant);
        Assert.Throws<ArgumentException>(() => display.SegmentThickness = .26);
        Assert.Throws<ArgumentException>(() => display.SegmentSlant = double.NaN);
        Assert.Throws<ArgumentException>(() => display.SegmentSlant = -.01);
    }

    [Theory]
    [InlineData(.10)]
    [InlineData(.18)]
    [InlineData(.25)]
    public void SevenBeveledPolygonsHavePositiveAreaAndFitDigitBox(double thickness)
    {
        var polygons = SevenSegmentModel.Polygons(thickness);
        Assert.Equal(7, polygons.Length);
        foreach (var polygon in polygons)
        {
            Assert.Equal(6, polygon.Length);
            foreach (var point in polygon)
            {
                Assert.InRange(point.X, 0, SevenSegmentModel.Width);
                Assert.InRange(point.Y, 0, SevenSegmentModel.Height);
            }
            var twiceArea = Enumerable.Range(0, polygon.Length).Sum(i =>
                polygon[i].X * polygon[(i + 1) % polygon.Length].Y - polygon[(i + 1) % polygon.Length].X * polygon[i].Y);
            Assert.True(Math.Abs(twiceArea) > 0);
        }
    }

    [Fact]
    public void LayoutReservesDecimalAndSlantWithoutOverlappingNextCell()
    {
        var glyphs = SevenSegmentModel.Create("8.8", "", 3, false).Glyphs;
        Assert.Equal(2, glyphs.Length);
        Assert.Equal(2 * 48 + 2 * 84 * .25 + 10 + 20, SevenSegmentModel.ContentWidth(glyphs, .25, 8));
    }

    [Fact]
    public void ThemeUsesVectorRendererOnlyForSevenSegment()
    {
        var theme = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Assets", "Industrial90.axaml"));
        var start = theme.IndexOf("<ControlTheme x:Key=\"{x:Type controls:SevenSegmentDisplay}\"", StringComparison.Ordinal);
        Assert.True(start >= 0);
        var end = theme.IndexOf("</ControlTheme>", start, StringComparison.Ordinal);
        var block = theme[start..end];
        Assert.Contains("<controls:SevenSegmentDial", block);
        Assert.DoesNotContain("<TextBlock", block);
        foreach (var property in new[] { "Text", "Unit", "Digits", "LimitToDigits", "LedBrush", "EffectiveOpacity", "CharacterSpacing", "ShowInactiveSegments", "SegmentThickness", "SegmentSlant" })
            Assert.Contains("{TemplateBinding " + property + "}", block);
    }
}
