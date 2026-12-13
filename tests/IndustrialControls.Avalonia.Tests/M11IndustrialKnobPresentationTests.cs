using System.Xml.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M11IndustrialKnobPresentationTests
{
    private static IndustrialKnobPresentation Frame(double value, int? detents = null) =>
        IndustrialKnobPresentation.Create(0, 100, value, detents, -135, 270, true);

    [Theory]
    [InlineData(0, -135, 0)]
    [InlineData(50, 0, 20)]
    [InlineData(100, 135, 40)]
    [InlineData(63, 35.1, 25)]
    public void PhysicalPositionAndRing(double value, double angle, int segments)
    {
        var frame = Frame(value);
        Assert.Equal(angle, frame.Angle!.Value, 9);
        Assert.Equal(segments, frame.ActiveSegments(40));
    }

    [Fact]
    public void AcquiredValueBetweenDetentsIsNotSnapped()
    {
        var frame = Frame(63, 5);
        Assert.Equal(.63, frame.Fraction!.Value, 12);
        Assert.Equal("63.0", frame.Format(63, 1, 6).Number);
    }

    [Theory]
    [InlineData(double.NaN, "NO DATA")]
    [InlineData(double.PositiveInfinity, "NO DATA")]
    [InlineData(double.NegativeInfinity, "NO DATA")]
    public void MissingPositionDoesNotLightRing(double value, string diagnostic)
    {
        var frame = Frame(value);
        Assert.Null(frame.Angle);
        Assert.Equal(0, frame.ActiveSegments(40));
        Assert.Equal(diagnostic, frame.Format(value, 1, 6).Diagnostic);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void OutsideRangePreservesNumericReading(double value)
    {
        var frame = Frame(value);
        Assert.Null(frame.Angle);
        Assert.Equal(0, frame.ActiveSegments(40));
        var number = frame.Format(value, 1, 6);
        Assert.NotEmpty(number.Number);
        Assert.Contains("OUT OF SCALE", number.Status);
    }

    [Fact]
    public void BadScaleFailsClosed()
    {
        var frame = IndustrialKnobPresentation.Create(50, 50, 50, null, -135, 270, true);
        Assert.Null(frame.Scale);
        Assert.Null(frame.Angle);
        Assert.Equal("SCALE ERROR", frame.Format(50, 1, 6).Diagnostic);
    }

    [Fact]
    public void DisplayOverflowDoesNotChangePhysicalAngle()
    {
        var frame = Frame(65.25);
        Assert.Equal("OVERFLOW", frame.Format(65.25, 2, 3).Diagnostic);
        Assert.Equal(.6525, frame.Fraction!.Value, 12);
        Assert.Equal("65.2", frame.Format(65.25, 1, 6).Number);
    }

    [Fact]
    public void DenseDetentMarkersAreThinnedWithoutChangingScale()
    {
        var frame = Frame(50, 1001);
        Assert.InRange(frame.VisibleDetentStride(69), 2, 1000);
        Assert.Equal(1001, frame.Scale!.DetentCount);
    }

    [Fact]
    public void PolarConventionMatchesModel()
    {
        Assert.Equal(new Point(130, 110), IndustrialKnobDial.Polar(20, 0));
        var right = IndustrialKnobDial.Polar(20, 90);
        Assert.Equal(150, right.X, 10);
        Assert.Equal(130, right.Y, 10);
    }

    [Fact]
    public Task TemplateBindingsFollowHostValueAndVisibility() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var knob = new IndustrialKnob { Title = "TEST", Value = 50, Width = 260, KnobStyle = IndustrialKnobStyle.Metal };
        host.Children.Add(knob);
        window.UpdateLayout();
        var dial = Assert.Single(knob.GetVisualDescendants().OfType<IndustrialKnobDial>());
        Assert.Same(knob.Presentation, dial.Presentation);
        Assert.Equal(IndustrialKnobStyle.Metal, dial.KnobStyle);
        knob.Value = 101;
        knob.ShowRing = false;
        window.UpdateLayout();
        Assert.Null(dial.Presentation!.Angle);
        Assert.False(dial.ShowRing);
        Assert.Equal("101.0", knob.DisplayNumber);
        Assert.Contains("OUT OF SCALE", knob.StatusText);
        knob.Value = double.NaN;
        Assert.True(knob.HasDiagnostic);
        Assert.Equal("NO DATA", knob.DisplayDiagnostic);
        Assert.True(double.IsNaN(knob.Value));
        Assert.False(knob.Focusable);
    });

    [Theory]
    [InlineData(IndustrialKnobStyle.Knurled, 240)]
    [InlineData(IndustrialKnobStyle.Metal, 320)]
    [InlineData(IndustrialKnobStyle.Grip, 260)]
    public Task ReadoutIsSeparatedFromEntireDial(IndustrialKnobStyle style, double width) => InWindow((window, host) =>
    {
        window.Width = 500;
        window.Height = 600;
        window.Styles.Add(new IndustrialControlsTheme());
        var knob = new IndustrialKnob { Title = "TEST", Width = width, KnobStyle = style, StartAngle = -165, Sweep = 330, Value = 65 };
        host.Children.Add(knob);
        window.UpdateLayout();
        var dial = Assert.Single(knob.GetVisualDescendants().OfType<IndustrialKnobDial>());
        var readout = Assert.Single(knob.GetVisualDescendants().OfType<Border>(), b => b.Name == "PART_Readout");
        Assert.Same(dial.GetVisualParent(), readout.GetVisualParent());
        Assert.True(dial.Bounds.Height > 0);
        Assert.True(readout.Bounds.Height > 0);
        Assert.True(readout.Bounds.Y - dial.Bounds.Bottom >= 19.9);
        Assert.Equal(dial.Bounds.Center.X, readout.Bounds.Center.X, 1);
        Assert.True(readout.Bounds.Width < dial.Bounds.Width);
        var visibleHeight = knob.Bounds.Height;
        knob.ShowDisplay = false;
        window.UpdateLayout();
        Assert.False(readout.IsVisible);
        Assert.True(knob.Bounds.Height < visibleHeight);
        knob.ShowDisplay = true;
        window.UpdateLayout();
        Assert.True(readout.IsVisible);
        Assert.True(readout.Bounds.Y - dial.Bounds.Bottom >= 19.9);
    });

    [Fact]
    public void ThemeUsesSharedRenderersAndOnlyOptionalSetCommand()
    {
        XNamespace av = "https://github.com/avaloniaui";
        XNamespace c = "using:IndustrialControls.Avalonia.Controls";
        var doc = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "Assets", "Industrial90.axaml"));
        var theme = Assert.Single(doc.Descendants(av + "ControlTheme"), e => (string?)e.Attribute("TargetType") == "controls:IndustrialKnob");
        Assert.Single(theme.Descendants(c + "IndustrialKnobDial"));
        Assert.Equal(2, theme.Descendants(c + "SevenSegmentDial").Count());
        Assert.Equal(2, theme.Descendants(c + "LedMatrixDial").Count());
        var pv = Assert.Single(theme.Descendants(av + "Border"), e => (string?)e.Attribute(XName.Get("Name", "http://schemas.microsoft.com/winfx/2006/xaml")) == "PART_FeedbackReadout");
        Assert.Equal("{TemplateBinding ShowFeedback}", (string?)pv.Parent!.Attribute("IsVisible"));
        Assert.Single(pv.Descendants(c + "SevenSegmentDial"));
        Assert.Single(pv.Descendants(c + "LedMatrixDial"));
        var button = Assert.Single(theme.Descendants(av + "Button"));
        Assert.Equal("PART_Set", (string?)button.Attribute(XName.Get("Name", "http://schemas.microsoft.com/winfx/2006/xaml")));
        Assert.Equal("{TemplateBinding RequireSet}", (string?)button.Attribute("IsVisible"));
        Assert.Equal("{TemplateBinding CanConfirm}", (string?)button.Attribute("IsEnabled"));
        Assert.Equal("{TemplateBinding IsCommandEnabled}", (string?)button.Parent!.Attribute("IsVisible"));
    }
}
