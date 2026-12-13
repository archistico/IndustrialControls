using System.Xml.Linq;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M8DemoCatalogContractTests
{
    [Fact]
    public void Theme_UsesTheCorrectFocusAdornerTemplateType()
    {
        var theme = ReadAsset("Industrial90.axaml");

        Assert.Contains(
            "<FocusAdornerTemplate x:Key=\"Industrial90.FocusAdorner\">",
            theme);

        Assert.DoesNotContain(
            "<ControlTemplate x:Key=\"Industrial90.FocusAdorner\">",
            theme);
    }

    [Fact]
    public void DemoCatalog_ContainsEveryPublicHighLevelControl()
    {
        var demo = ReadAsset("DemoMainWindow.axaml");

        var requiredControls = new[]
        {
            "IndustrialPanel",
            "InstrumentBezel",
            "EngravedLabel",
            "IndustrialLamp",
            "IlluminatedPushButton",
            "LedMatrixDisplay",
            "LedMarqueeDisplay",
            "SevenSegmentDisplay",
            "AlarmAnnunciator",
            "AlarmAnnunciatorPanel",
            "RadialGauge",
            "TankDisplay",
            "LinearGauge",
            "DigitalGauge",
            "DeviationGauge",
            "IndustrialSlider",
            "RotaryKnob",
            "SelectorSwitch",
            "IndustrialToggleSwitch",
            "IndustrialRockerSwitch",
            "SpringReturnSwitch",
            "InterlockIndicator",
            "TrendChart",
            "OscilloscopeDisplay",
            "StripChartRecorder",
            "SignalQualityIndicator",
            "IndustrialScreen",
            "BacklitAlarmIndicator",
            "AlarmIndicatorPanel",
            "SafetyPlacard",
            "BoltedDataPlate",
            "IndustrialDiagram"
        };

        foreach (var controlName in requiredControls)
        {
            Assert.Contains(
                $"industrial:{controlName}",
                demo);
        }
    }

    [Fact]
    public void DemoCatalog_GroupsScrollablePagesByFamily()
    {
        XNamespace av = "https://github.com/avaloniaui";
        var demo = XDocument.Parse(ReadAsset("DemoMainWindow.axaml"));
        var catalog = Assert.Single(demo.Descendants(av + "TabControl"),
            tab => (string?)tab.Attribute("Classes") == "families");
        var families = catalog.Elements(av + "TabItem").ToArray();
        Assert.Equal(new[]
        {
            "DIAGRAM", "FOUNDATION", "LAMPS & LED", "DIAGNOSTICS", "GAUGES",
            "OPERATOR CONTROLS", "TRENDS & SCREENS", "ALARM INDICATORS", "STATIC & RELEASE"
        }, families.Select(item => (string?)item.Attribute("Header")));

        foreach (var family in families.Skip(1))
        {
            var sections = Assert.Single(family.Elements(av + "TabControl"));
            var pages = sections.Elements(av + "TabItem").ToArray();
            Assert.InRange(pages.Length, 2, 6);
            Assert.Distinct(pages.Select(item => (string?)item.Attribute("Header")));
            Assert.All(pages, page => Assert.Single(page.Elements(av + "ScrollViewer")));
        }
    }

    [Fact]
    public void LiveScreensOccupySeparateColumns()
    {
        XNamespace av = "https://github.com/avaloniaui";
        XNamespace controls = "using:IndustrialControls.Avalonia.Controls";
        var demo = XDocument.Parse(ReadAsset("DemoMainWindow.axaml"));
        var grid = Assert.Single(demo.Descendants(av + "Grid"),
            element => element.Elements(controls + "IndustrialScreen").Count() == 2);
        Assert.Distinct(grid.Elements(controls + "IndustrialScreen")
            .Select(screen => (int?)screen.Attribute("Grid.Column") ?? 0));
    }

    private static string ReadAsset(string fileName)
    {
        var path = Path.Combine(
            AppContext.BaseDirectory,
            "Assets",
            fileName);

        Assert.True(
            File.Exists(path),
            $"Missing test asset: {path}");

        return File.ReadAllText(path);
    }
}
