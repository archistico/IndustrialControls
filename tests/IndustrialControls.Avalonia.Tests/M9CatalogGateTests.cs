using System.Xml.Linq;
using Avalonia.Automation;
using Avalonia.Controls;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M9CatalogGateTests
{
    private static XDocument ReadXml(string asset) =>
        XDocument.Load(Path.Combine(AppContext.BaseDirectory, "Assets", asset));

    [Theory]
    [InlineData(typeof(SevenSegmentDisplay), "LAMPS & LED", 9, true)]
    [InlineData(typeof(TankDisplay), "GAUGES", 7, true)]
    [InlineData(typeof(ValveIndicator), "GAUGES", 27, true)]
    [InlineData(typeof(LevelMeter), "GAUGES", 4, true)]
    [InlineData(typeof(IndustrialSwitch), "OPERATOR CONTROLS", 8, true)]
    [InlineData(typeof(ThumbwheelSwitch), "OPERATOR CONTROLS", 8, true)]
    [InlineData(typeof(IndustrialSlider), "OPERATOR CONTROLS", 15, true)]
    [InlineData(typeof(StripChartRecorder), "TRENDS & SCREENS", 5, false)]
    public void M9InstrumentIsPublicAndCoveredByCatalog(Type type, string tabName,
        int minimumExamples, bool requiresTheme)
    {
        Assert.True(type.IsPublic && !type.IsAbstract);
        XNamespace avalonia = "https://github.com/avaloniaui";
        XNamespace controls = "using:IndustrialControls.Avalonia.Controls";
        var demo = ReadXml("DemoMainWindow.axaml");
        var tab = Assert.Single(demo.Descendants(avalonia + "TabItem"),
            x => (string?)x.Attribute("Header") == tabName);
        Assert.True(tab.Descendants(controls + type.Name).Count() >= minimumExamples);
        if (requiresTheme)
        {
            var theme = ReadXml("Industrial90.axaml");
            XNamespace xaml = "http://schemas.microsoft.com/winfx/2006/xaml";
            var match = Assert.Single(theme.Descendants(avalonia + "ControlTheme"),
                x => (string?)x.Attribute("TargetType") == "controls:" + type.Name);
            Assert.Equal("{x:Type controls:" + type.Name + "}", (string?)match.Attribute(xaml + "Key"));
        }
    }

    [Fact]
    public void OperatorSlidersOccupyDistinctGridCells()
    {
        XNamespace avalonia = "https://github.com/avaloniaui";
        XNamespace controls = "using:IndustrialControls.Avalonia.Controls";
        var tab = Assert.Single(ReadXml("DemoMainWindow.axaml").Descendants(avalonia + "TabItem"),
            x => (string?)x.Attribute("Header") == "OPERATOR CONTROLS");
        var grids = tab.Descendants(avalonia + "Grid")
            .Where(grid => grid.Elements(controls + nameof(IndustrialSlider)).Count() > 1)
            .ToArray();

        Assert.NotEmpty(grids);
        foreach (var grid in grids)
        {
            var sliders = grid.Elements(controls + nameof(IndustrialSlider));
            Assert.Distinct(sliders.Select(slider => (
                Row: (int?)slider.Attribute("Grid.Row") ?? 0,
                Column: (int?)slider.Attribute("Grid.Column") ?? 0)));
        }
    }

    [Fact]
    public void FoundationRetainsSevenSegmentExample()
    {
        XNamespace avalonia = "https://github.com/avaloniaui";
        XNamespace controls = "using:IndustrialControls.Avalonia.Controls";
        var tab = Assert.Single(ReadXml("DemoMainWindow.axaml").Descendants(avalonia + "TabItem"),
            x => (string?)x.Attribute("Header") == "FOUNDATION");
        Assert.NotEmpty(tab.Descendants(controls + nameof(SevenSegmentDisplay)));
    }

    [Fact]
    public void PassiveAndInteractiveInstrumentFocusContracts()
    {
        Assert.False(new ValveIndicator().Focusable);
        Assert.False(new LevelMeter().Focusable);
        Assert.True(new IndustrialSwitch().Focusable);
        Assert.True(new ThumbwheelSwitch().Focusable);
        Assert.True(new IndustrialSlider().Focusable);
    }

    [Fact]
    public void M9AccessibleTitlesAreDistinctInAHost()
    {
        (Control Control, string Name)[] instruments =
        [
            (new TankDisplay { Title = "TANK 101" }, "TANK 101"),
            (new ValveIndicator { Title = "VALVE 101" }, "VALVE 101"),
            (new LevelMeter { Title = "LEVEL 101" }, "LEVEL 101"),
            (new IndustrialSwitch { Title = "SWITCH 101" }, "SWITCH 101"),
            (new ThumbwheelSwitch { Title = "SETPOINT 101" }, "SETPOINT 101"),
            (new IndustrialSlider { Title = "SLIDER 101" }, "SLIDER 101")
        ];
        foreach (var (control, name) in instruments)
        {
            Assert.Equal(name, AutomationProperties.GetName(control));
            Assert.False(string.IsNullOrWhiteSpace(AutomationProperties.GetHelpText(control)));
            Assert.False(string.IsNullOrWhiteSpace(AutomationProperties.GetAutomationId(control)));
        }
        Assert.Equal(instruments.Length, instruments.Select(x =>
            AutomationProperties.GetAutomationId(x.Control)).Distinct().Count());
    }

    [Fact]
    public void DevelopmentGateDoesNotPackAndConsumerCoversM9()
    {
        var gate = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Assets", "validate-m9.ps1"));
        Assert.Contains("'restore'", gate);
        Assert.Contains("'build'", gate);
        Assert.Contains("'test'", gate);
        Assert.DoesNotContain("'pack'", gate);
        Assert.DoesNotContain("'push'", gate);
        var consumer = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Assets", "validate-package-consumer.ps1"));
        Assert.Contains("<packageSourceMapping>", consumer);
        foreach (var name in new[] { nameof(SevenSegmentDisplay), nameof(TankDisplay), nameof(ValveIndicator),
            nameof(LevelMeter), nameof(IndustrialSwitch), nameof(ThumbwheelSwitch), nameof(IndustrialSlider), nameof(StripChartRecorder) })
            Assert.Contains("new " + name, consumer);
    }
}
