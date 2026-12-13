using System.Xml.Linq;
using Avalonia.Automation;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M10PidFaceplatePresentationTests
{
    private static PidSnapshot Normal => new(new(65.2), new(70), new(42.8), new(PidOperatingMode.Automatic));

    [Theory]
    [InlineData(0, 6, 1, "0.0")]
    [InlineData(-5.25, 6, 1, "-5.2")]
    [InlineData(65.24, 6, 1, "65.2")]
    [InlineData(65.26, 6, 1, "65.3")]
    public void NumericFrameUsesExistingSevenSegmentRenderer(double value, int digits, int places, string expected)
    {
        var frame = PidReadoutFrame.Create(PidFaceplateModel.Read(new(value), new(-100, 100)), digits, places);
        Assert.Equal(expected, frame.Number);
        Assert.Empty(frame.Diagnostic);
        Assert.True(frame.IsNormal);
        Assert.Equal(SevenSegmentState.Numeric, SevenSegmentModel.Create(frame.Number, "", digits, true).State);
    }

    [Theory]
    [InlineData(SignalQuality.Bad, "BAD QUALITY")]
    [InlineData(SignalQuality.Unavailable, "NO DATA")]
    [InlineData((SignalQuality)99, "BAD QUALITY")]
    public void InvalidQualityNeverBecomesNumericZero(SignalQuality quality, string diagnostic)
    {
        var frame = PidReadoutFrame.Create(PidFaceplateModel.Read(new(0, quality), new(0, 100)), 6, 1);
        Assert.Empty(frame.Number);
        Assert.Equal(diagnostic, frame.Diagnostic);
        Assert.False(frame.IsNormal);
    }

    [Fact]
    public void OutOfScaleUncertainRetainsNumberAndBothDiagnostics()
    {
        var view = PidFaceplateModel.Read(new(180, SignalQuality.Uncertain), new(-50, 150));
        var frame = PidReadoutFrame.Create(view, 6, 1);
        Assert.Equal("180.0", frame.Number);
        Assert.Equal("OUT OF SCALE / UNCERTAIN", frame.Status);
        Assert.Null(view.Fraction);
        Assert.False(frame.IsNormal);
    }

    [Fact]
    public void RoundedOverflowDoesNotClipOrWrap()
    {
        var frame = PidReadoutFrame.Create(PidFaceplateModel.Read(new(999.99), new(0, 2000)), 5, 1);
        Assert.Empty(frame.Number);
        Assert.Equal("OVERFLOW", frame.Diagnostic);
        Assert.False(frame.IsNormal);
    }

    [Theory]
    [InlineData(PidOperatingMode.Manual)]
    [InlineData(PidOperatingMode.Automatic)]
    [InlineData(PidOperatingMode.Cascade)]
    public void LampsReflectConfirmedModeOnly(PidOperatingMode mode)
    {
        var p = new PidFaceplate { Data = Normal with { Mode = new(mode) } };
        Assert.Equal(mode == PidOperatingMode.Manual, p.ManualOn);
        Assert.Equal(mode == PidOperatingMode.Automatic, p.AutomaticOn);
        Assert.Equal(mode == PidOperatingMode.Cascade, p.CascadeOn);
        p.Data = p.Data with { Mode = new(mode, SignalQuality.Uncertain) };
        Assert.False(p.ManualOn || p.AutomaticOn || p.CascadeOn);
        Assert.Equal("MODE UNKNOWN", p.SummaryText);
    }

    [Fact]
    public void DefaultIsUnavailableAndPassive()
    {
        var p = new PidFaceplate();
        Assert.False(p.Focusable);
        Assert.True(p.ProcessHasDiagnostic && p.SetpointHasDiagnostic && p.OutputHasDiagnostic);
        Assert.False(p.ManualOn || p.AutomaticOn || p.CascadeOn);
        Assert.Equal(LedDisplayColor.Red, p.SummaryColor);
    }

    [Fact]
    public void PresentationReactsToSnapshotAndConfigurationWithoutEditingFeedback()
    {
        var data = Normal;
        var p = new PidFaceplate { Data = data };
        Assert.Equal("65.2", p.ProcessNumber);
        Assert.Equal(LedDisplayColor.Green, p.SummaryColor);
        p.Configuration = new(new(0, 50), new(0, 100), "bar", "%");
        Assert.Equal("OUT OF SCALE", p.ProcessStatus);
        Assert.Equal("65.2", p.ProcessNumber);
        Assert.Equal("bar", p.ProcessUnit);
        Assert.Equal("GOOD", p.OutputStatus);
        Assert.Equal(LedDisplayColor.Red, p.SummaryColor);
        p.Digits = 2;
        Assert.True(p.ProcessHasDiagnostic);
        Assert.Equal("OVERFLOW", p.ProcessDiagnostic);
        Assert.Same(data, p.Data);
        Assert.Contains("OVERFLOW", AutomationProperties.GetHelpText(p) ?? "");
    }

    [Fact]
    public void ThemeComposesExistingRenderersAndKeepsCommandsInOptInSection()
    {
        var root = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "Assets", "Industrial90.axaml"));
        var theme = root.Descendants().Single(e => e.Name.LocalName == "ControlTheme" && (string?)e.Attribute("TargetType") == "controls:PidFaceplate");
        Assert.Equal(3, theme.Descendants().Count(e => e.Name.LocalName == "SevenSegmentDial"));
        Assert.Equal(3, theme.Descendants().Count(e => e.Name.LocalName == "LedMatrixDial"));
        Assert.Equal(3, theme.Descendants().Count(e => e.Name.LocalName == "IndustrialLamp"));
        var section = theme.Descendants().Single(e => (string?)e.Attribute(XName.Get("Name", "http://schemas.microsoft.com/winfx/2006/xaml")) == "PART_Commands");
        Assert.Equal("{TemplateBinding IsCommandEnabled}", (string?)section.Attribute("IsVisible"));
        Assert.Equal(5, section.Descendants().Count(e => e.Name.LocalName == "Button"));
        Assert.DoesNotContain(theme.Descendants().Except(section.Descendants()), e => e.Name.LocalName == "Button");
        Assert.False(new PidFaceplate().IsCommandEnabled);
    }
}
