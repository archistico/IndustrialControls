using System.Xml.Linq;
using Avalonia.Automation;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12F4BSevenSegmentTests
{
    [Theory]
    [InlineData("+12.3", 5, true, false)]
    [InlineData("+12.3", 4, true, true)]
    [InlineData("+12.3", 1, false, false)]
    [InlineData("+0", 2, true, false)]
    [InlineData("+001.0", 6, true, false)]
    [InlineData("+001.0", 5, true, true)]
    public void PositiveSignIsARealSignCellAndConsumesCapacity(string text, int digits, bool limit, bool overflow)
    {
        var frame = SevenSegmentModel.Create(text + " V", "V", digits, limit);
        Assert.Equal(overflow ? SevenSegmentState.Overflow : SevenSegmentState.Numeric, frame.State);
        Assert.Equal("V", frame.Unit);
        if (overflow)
            Assert.Equal(new byte[] { 0x3f, 0x71 }, frame.Glyphs.Select(g => g.Mask));
        else
        {
            Assert.True(frame.Glyphs[0].PositiveSign);
            Assert.Equal(0x40, frame.Glyphs[0].Mask);
            Assert.Single(frame.Glyphs, g => g.PositiveSign);
            Assert.Equal(text.Count(c => c == '.'), frame.Glyphs.Count(g => g.DecimalPoint));
            Assert.Equal(text.Length - text.Count(c => c == '.'), frame.Glyphs.Length);
        }
    }

    [Theory]
    [InlineData("+")]
    [InlineData("++1")]
    [InlineData("1+2")]
    [InlineData("+-2")]
    [InlineData("+1-")]
    [InlineData("+.5")]
    public void InvalidPositiveSyntaxNeverLooksLikeAValidReading(string text)
    {
        var frame = SevenSegmentModel.Create(text, "", 1, true);
        Assert.Equal(SevenSegmentState.Invalid, frame.State);
        Assert.Equal(new byte[] { 0x79, 0x50, 0x50 }, frame.Glyphs.Select(g => g.Mask));
        Assert.DoesNotContain(frame.Glyphs, g => g.PositiveSign);
    }

    [Theory]
    [InlineData("Err V", "V", false)]
    [InlineData("OF V", "V", true)]
    [InlineData("OF", "", true)]
    [InlineData("NaN V", "V", false)]
    [InlineData("STANDBY", "", false)]
    [InlineData("12,3 V", "V", false)]
    public void DiagnosticsTakePrecedenceOverCapacityAndRetainOriginalText(string text, string unit, bool overflow)
    {
        var display = new SevenSegmentDisplay { Unit = unit, Digits = 1, LimitToDigits = true, Text = text };
        var frame = SevenSegmentModel.Create(display.Text, display.Unit, display.Digits, display.LimitToDigits);
        Assert.Equal(overflow ? SevenSegmentState.Overflow : SevenSegmentState.Invalid, frame.State);
        Assert.Equal(overflow ? new byte[] { 0x3f, 0x71 } : new byte[] { 0x79, 0x50, 0x50 }, frame.Glyphs.Select(g => g.Mask));
        Assert.Equal(unit, frame.Unit);
        Assert.Equal(text, display.Text);
        Assert.Equal((overflow ? "Display overflow: " : "Invalid numeric value: ") + text, display.AccessibleReadout);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void BlankNumericLayerRemainsBlankForMatrixOverlays(string? text)
    {
        var frame = SevenSegmentModel.Create(text, "", 1, true);
        Assert.Equal(SevenSegmentState.Missing, frame.State);
        Assert.Empty(frame.Glyphs);
        Assert.Empty(frame.Unit);
        Assert.Equal(0, SevenSegmentModel.ContentWidth(frame.Glyphs, .1, 1));
    }

    [Fact]
    public void ZeroAndDashMaskRemainDistinctFromBlankAndError()
    {
        Assert.Equal(SevenSegmentState.Numeric, SevenSegmentModel.Create("0", "", 1, true).State);
        var dash = SevenSegmentModel.Create("---- V", "V", 4, true);
        Assert.Equal(SevenSegmentState.Placeholder, dash.State);
        Assert.All(dash.Glyphs, g => Assert.Equal(0x40, g.Mask));
        var display = new SevenSegmentDisplay { Text = "" };
        Assert.Equal("No data", display.AccessibleReadout);
        display.Text = "0";
        Assert.Equal("0", display.AccessibleReadout);
    }

    [Theory]
    [InlineData(.10)]
    [InlineData(.18)]
    [InlineData(.25)]
    public void PositivePolygonFitsTheDigitCellAndHasCenteredStem(double thickness)
    {
        var p = SevenSegmentModel.PositivePolygon(thickness);
        Assert.Equal(16, p.Length);
        Assert.All(p, point => { Assert.InRange(point.X, 0, SevenSegmentModel.Width); Assert.InRange(point.Y, 0, SevenSegmentModel.Height); });
        Assert.Equal(6, p.Min(x => x.X));
        Assert.Equal(42, p.Max(x => x.X));
        Assert.Equal(22, p.Min(x => x.Y));
        Assert.Equal(62, p.Max(x => x.Y));
        Assert.Contains(p, point => point.X == 24 && point.Y == 22);
        Assert.Contains(p, point => point.X == 24 && point.Y == 62);
        Assert.True(Math.Abs(Enumerable.Range(0, p.Length).Sum(i => p[i].X * p[(i+1)%p.Length].Y - p[(i+1)%p.Length].X * p[i].Y)) > 0);
    }

    [Fact]
    public Task ActualThemePreservesOriginalAccessibleTextAndHostOverride() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var display = new SevenSegmentDisplay { Unit = "V", Text = "STANDBY V" };
        host.Children.Add(display);
        window.UpdateLayout();
        var dial = Assert.Single(display.GetVisualDescendants().OfType<SevenSegmentDial>());
        Assert.Equal("STANDBY V", dial.Text);
        Assert.Equal("Invalid numeric value: STANDBY V", AutomationProperties.GetHelpText(display));
        AutomationProperties.SetHelpText(display, "Host override");
        display.Text = "+1 V";
        window.UpdateLayout();
        Assert.Equal("+1 V", dial.Text);
        Assert.Equal("+1 V", display.AccessibleReadout);
        Assert.Equal("Host override", AutomationProperties.GetHelpText(display));
    });

    [Fact]
    public void DemoUsesMatrixForStandbyAndShowsPositiveAndBlankExamples()
    {
        var demo = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "Assets", "DemoMainWindow.axaml"));
        XNamespace c = "using:IndustrialControls.Avalonia.Controls";
        Assert.Contains(demo.Descendants(c + "LedMatrixDisplay"), x => (string?)x.Attribute("Text") == "STANDBY");
        var seven = demo.Descendants(c + "SevenSegmentDisplay").ToArray();
        Assert.DoesNotContain(seven, x => (string?)x.Attribute("Text") == "STANDBY");
        Assert.Contains(seven, x => (string?)x.Attribute("Text") == "+12.3 V");
        Assert.Contains(seven, x => (string?)x.Attribute("Text") == "");
    }
}
