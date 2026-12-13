using System.Xml.Linq;
using Avalonia.Automation;
using Avalonia.Controls;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M10CatalogGateTests
{
    private static string Asset(string name) => Path.Combine(AppContext.BaseDirectory, "Assets", name);
    [Theory]
    [InlineData(typeof(BitFieldIndicator), "DIAGNOSTICS", 6, true)]
    [InlineData(typeof(StateTimeline), "TRENDS & SCREENS", 3, false)]
    [InlineData(typeof(PermissivePanel), "DIAGNOSTICS", 3, true)]
    [InlineData(typeof(CounterDisplay), "LAMPS & LED", 7, true)]
    [InlineData(typeof(AnalysisChart), "TRENDS & SCREENS", 2, false)]
    [InlineData(typeof(PidFaceplate), "DIAGNOSTICS", 5, true)]
    public void M10CatalogAndConsumerCoverEveryInstrument(Type type, string tabName, int count, bool themeRequired)
    {
        XNamespace av = "https://github.com/avaloniaui";
        XNamespace controls = "using:IndustrialControls.Avalonia.Controls";
        Assert.True(type.IsPublic && !type.IsAbstract);
        var tab = Assert.Single(XDocument.Load(Asset("DemoMainWindow.axaml")).Descendants(av + "TabItem"),
            x => (string?)x.Attribute("Header") == tabName);
        Assert.True(tab.Descendants(controls + type.Name).Count() >= count);
        if (themeRequired)
        {
            var theme = Assert.Single(XDocument.Load(Asset("Industrial90.axaml")).Descendants(av + "ControlTheme"),
                x => (string?)x.Attribute("TargetType") == "controls:" + type.Name);
            Assert.Equal("{x:Type controls:" + type.Name + "}", (string?)theme.Attribute(XName.Get("Key", "http://schemas.microsoft.com/winfx/2006/xaml")));
        }
        Assert.Contains("new " + type.Name, File.ReadAllText(Asset("validate-package-consumer.ps1")));
    }

    [Fact]
    public void M10PassiveDefaultsAndAccessibleTitles()
    {
        (Control Control, string Title)[] controls =
        [
            (new BitFieldIndicator { Title = "STATUS 1" }, "STATUS 1"),
            (new StateTimeline { Title = "STATE 2" }, "STATE 2"),
            (new PermissivePanel { Title = "CONDITIONS 3" }, "CONDITIONS 3"),
            (new CounterDisplay { Title = "COUNT 4" }, "COUNT 4"),
            (new AnalysisChart { Title = "HISTORY 5" }, "HISTORY 5"),
            (new PidFaceplate { Title = "PID 6" }, "PID 6")
        ];
        foreach (var (control, title) in controls)
        {
            Assert.False(control.Focusable);
            Assert.Equal(title, AutomationProperties.GetName(control));
            Assert.False(string.IsNullOrWhiteSpace(AutomationProperties.GetHelpText(control)));
            Assert.False(string.IsNullOrWhiteSpace(AutomationProperties.GetAutomationId(control)));
        }
        Assert.Equal(controls.Length, controls.Select(x => AutomationProperties.GetAutomationId(x.Control)).Distinct().Count());
    }
}
