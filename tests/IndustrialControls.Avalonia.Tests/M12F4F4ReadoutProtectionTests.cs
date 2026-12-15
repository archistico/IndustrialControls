using System.Xml.Linq;
using Avalonia.Controls;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12F4F4ReadoutProtectionTests
{
    [Fact]
    public void KnobKeepsIndependentReadoutGeometryAndDiagnosticSelection()
    {
        var theme = Theme("IndustrialKnob");
        var dial = Assert.Single(theme.Descendants(), e => e.Name.LocalName == "IndustrialKnobDial");
        var readout = Named(theme, "PART_Readout");
        Assert.Same(dial.Parent, readout.Parent);
        Assert.Equal("5", Attribute(readout.Parent!, "Spacing"));
        Assert.Equal("0,15,0,0", Attribute(readout, "Margin"));
        Assert.Equal("Center", Attribute(readout, "HorizontalAlignment"));
        CheckPair(readout, "DisplayNumber", "DisplayDiagnostic", "HasDiagnostic");
        CheckPair(Named(theme, "PART_FeedbackReadout"), "FeedbackNumber", "FeedbackDiagnostic", "HasFeedbackDiagnostic");
    }

    [Fact]
    public void PidKeepsThreeIndependentNumberDiagnosticPairsAndEmbeddedConditions()
    {
        var theme = Theme("PidFaceplate");
        foreach (var prefix in new[] { "Process", "Setpoint", "Output" })
        {
            var number = Assert.Single(theme.Descendants(), e => e.Name.LocalName == "SevenSegmentDial" &&
                Attribute(e, "Text") == "{TemplateBinding " + prefix + "Number}");
            CheckPair(number.Parent!, prefix + "Number", prefix + "Diagnostic", prefix + "HasDiagnostic");
        }
        var panel = Assert.Single(theme.Descendants(), e => e.Name.LocalName == "PermissivePanel");
        Assert.Equal("embedded", Attribute(panel, "Classes"));
        Assert.Equal("{TemplateBinding PermissiveData}", Attribute(panel, "Data"));
        Assert.Equal("{TemplateBinding ShowPermissives}", Attribute(panel, "IsVisible"));
    }

    [Fact]
    public Task CounterSwitchesBetweenDrumsSegmentsAndDiagnosticWithoutChangingData() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var data = new CounterSnapshot(new(42m), new(12m));
        var counter = new CounterDisplay { Data = data, Width = 480 };
        host.Children.Add(counter); window.UpdateLayout();
        var drums = Assert.Single(counter.GetVisualDescendants().OfType<CounterDrumDial>());
        var segments = Assert.Single(counter.GetVisualDescendants().OfType<SevenSegmentDial>());
        var status = Assert.Single(counter.GetVisualDescendants().OfType<LedMatrixDisplay>());
        Assert.True(drums.IsVisible); Assert.False(segments.IsVisible); Assert.False(status.IsVisible);
        counter.Presentation = CounterPresentation.SevenSegment; window.UpdateLayout();
        Assert.False(drums.IsVisible); Assert.True(segments.IsVisible); Assert.False(status.IsVisible);
        Assert.Equal(counter.DisplayText, segments.Text);
        Assert.Same(data, counter.Data);
        var missing = data with { Total = new CounterReading(null) };
        counter.Data = missing; window.UpdateLayout();
        Assert.False(drums.IsVisible); Assert.False(segments.IsVisible); Assert.True(status.IsVisible);
        Assert.Equal("NO DATA", status.Text);
        Assert.Equal(LedMatrixSize.Font7x9, status.MatrixSize);
        Assert.Same(missing, counter.Data);
        counter.Data = data; window.UpdateLayout();
        Assert.False(drums.IsVisible); Assert.True(segments.IsVisible); Assert.False(status.IsVisible);
        Assert.Same(data, counter.Data);
    }, width: 650, height: 500);

    [Fact]
    public Task BitFieldKeepsUnknownBitsAndIndependentReadoutVisibility() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var field = new BitFieldIndicator { Width = 500, BitCount = 8, Value = 165, ValidMask = 239, ShowHex = true, ShowBinary = true };
        host.Children.Add(field); window.UpdateLayout();
        var hex = Assert.Single(field.GetVisualDescendants().OfType<LedMatrixDisplay>());
        var binary = Assert.Single(field.GetVisualDescendants().OfType<TextBlock>(), t => t.Text == field.BinaryText);
        Assert.Equal("0x?5", hex.Text);
        Assert.Equal("101?0101", binary.Text);
        Assert.Equal(LedMatrixSize.Font7x9, hex.MatrixSize);
        field.ShowHex = false; window.UpdateLayout();
        Assert.False(hex.IsVisible); Assert.True(binary.IsVisible);
        field.ShowHex = true; field.ShowBinary = false; field.ValidMask = 255; window.UpdateLayout();
        Assert.True(hex.IsVisible); Assert.False(binary.IsVisible);
        Assert.Equal("0xA5", hex.Text);
        Assert.Equal(165UL, field.Value);
        Assert.Equal(255UL, field.ValidMask);
    }, width: 650, height: 500);

    [Fact]
    public void LevelMeterKeepsOneSharedPanelAndOneChannelReadoutSource()
    {
        var theme = Theme("LevelMeter");
        var panel = Assert.Single(theme.Descendants(), e => e.Name.LocalName == "LevelMeterPanel");
        var children = panel.Elements().ToArray();
        Assert.Equal(new[] { "LevelMeterReadouts", "LevelMeterDial" }, children.Select(e => e.Name.LocalName).ToArray());
        Assert.All(children, child => Assert.Equal("{TemplateBinding Readings}", Attribute(child, "Readings")));
        Assert.Equal("{TemplateBinding Orientation}", Attribute(children[1], "Orientation"));
    }

    private static XElement Theme(string name) => Assert.Single(
        XDocument.Load(Path.Combine(AppContext.BaseDirectory, "Assets", "Industrial90.axaml")).Descendants(),
        e => e.Name.LocalName == "ControlTheme" && Attribute(e, "TargetType") == "controls:" + name);

    private static XElement Named(XElement theme, string name) => Assert.Single(theme.Descendants(),
        e => Attribute(e, "Name") == name || (string?)e.Attribute(XName.Get("Name", "http://schemas.microsoft.com/winfx/2006/xaml")) == name);

    private static string? Attribute(XElement e, string name) => (string?)e.Attribute(name);

    private static void CheckPair(XElement scope, string numberProperty, string diagnosticProperty, string flag)
    {
        var number = Assert.Single(scope.Descendants(), e => e.Name.LocalName == "SevenSegmentDial");
        var diagnostic = Assert.Single(scope.Descendants(), e => e.Name.LocalName == "LedMatrixDial");
        Assert.Same(number.Parent, diagnostic.Parent);
        Assert.Equal("{TemplateBinding " + numberProperty + "}", Attribute(number, "Text"));
        Assert.Equal("{TemplateBinding " + diagnosticProperty + "}", Attribute(diagnostic, "Text"));
        Assert.Equal("{Binding !" + flag + ", RelativeSource={RelativeSource TemplatedParent}}", Attribute(number, "IsVisible"));
        Assert.Equal("{TemplateBinding " + flag + "}", Attribute(diagnostic, "IsVisible"));
        Assert.Equal("30", Attribute(diagnostic, "MinHeight"));
    }
}
