using System.Xml.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Demo;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class CRT11CatalogTests
{
    [Fact]
    public void CatalogPageIsUniqueAndUsesRealHost()
    {
        XNamespace av = "https://github.com/avaloniaui";
        XNamespace x = "http://schemas.microsoft.com/winfx/2006/xaml";
        XNamespace demo = "using:IndustrialControls.Avalonia.Demo";
        XNamespace controls = "using:IndustrialControls.Avalonia.Controls";
        var doc = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "Assets", "DemoMainWindow.axaml"));
        var family = Assert.Single(doc.Descendants(av + "TabItem"), p => (string?)p.Attribute("Header") == "DIAGNOSTICS");
        var page = Assert.Single(family.Descendants(av + "TabItem"), p => (string?)p.Attribute("Header") == "CRT terminal");
        var panel = Assert.Single(page.Descendants(controls + "IndustrialPanel"));
        Assert.Equal("CrtDemoPanel", (string?)panel.Attribute(x + "Name"));
        Assert.Single(panel.Elements(demo + "CrtCatalogView"));
        Assert.Single(doc.Descendants(demo + "CrtCatalogView"));
        Assert.True(panel.Attribute("Tag") is null || (string?)panel.Attribute("Tag") == "CrtTerminal");
    }

    [Fact]
    public async Task RealMainWindowShowsTerminalAndHostButtonsScroll()
    {
        await using var session = HeadlessUnitTestSession.StartNew(typeof(App));
        await session.Dispatch(() =>
        {
            Assert.IsType<App>(Application.Current);
            Assert.Same(typeof(MainWindow).Assembly, typeof(CrtCatalogView).Assembly);
            var window = new MainWindow();
            try
            {
                window.Show(); Layout();
                var panel = window.ShowCrtCatalogPage();
                var view = Assert.IsType<CrtCatalogView>(panel.Content);
                var t = Assert.Single(panel.GetVisualDescendants().OfType<CrtTerminal>());
                Assert.Same(view.Terminal, t); Assert.Contains(window, t.GetVisualAncestors());
                Assert.True(t.IsEffectivelyVisible); Assert.Equal(new Size(712, 576), t.Bounds.Size);
                Assert.Equal(CrtOptics.Fast(), t.Optics); Assert.False(t.EnableAnimations || t.InputEnabled);
                Assert.Contains("PLANT MONITOR / NODE 04", t.AccessibleText);
                Assert.Equal(0, t.Buffer.HistoryCount);
                Assert.Equal(29, t.Buffer.CursorRow);
                Click("APPEND ROW"); Assert.Equal(1, t.Buffer.HistoryCount);
                Assert.Contains("EVENT 0020", t.AccessibleText);
                Click("HISTORY"); Assert.Equal(1, t.Offset); string previous = t.AccessibleText;
                Click("APPEND ROW"); Assert.Equal(2, t.Offset); Assert.Equal(previous, t.AccessibleText);
                Click("LIVE"); Assert.Equal(0, t.Offset); Assert.Contains("EVENT 0021", t.AccessibleText);
                var revision = t.Buffer.Revision;
                Click("PHOSPHOR"); Assert.Equal(CrtPhosphor.Amber, t.Optics.Phosphor);
                Click("VIGNETTE"); Assert.Equal(CrtOptics.Vignetted(CrtPhosphor.Amber), t.Optics);
                Click("POWER"); Assert.False(t.IsPowered); Assert.Equal(revision, t.Buffer.Revision);
                Click("POWER"); Assert.True(t.IsPowered);
                Click("RESET SAMPLE"); Assert.Equal(0, t.Buffer.HistoryCount); Assert.Equal(0, t.Offset);
                Assert.Contains("PLANT MONITOR / NODE 04", t.AccessibleText);

                void Layout() { Dispatcher.UIThread.RunJobs(); window.UpdateLayout(); }
                void Click(string label)
                {
                    var button = Assert.Single(view.GetVisualDescendants().OfType<Button>(), b => Equals(b.Content, label));
                    Layout(); window.MouseMove(new Point(0, 0), RawInputModifiers.None); Layout();
                    Assert.True(button.IsEffectivelyVisible && button.IsEnabled);
                    var point = button.TranslatePoint(new Point(button.Bounds.Width / 2, button.Bounds.Height / 2), window)!.Value;
                    Assert.InRange(point.X, 0, window.Bounds.Width); Assert.InRange(point.Y, 0, window.Bounds.Height);
                    int clicks = 0; void Count(object? sender, global::Avalonia.Interactivity.RoutedEventArgs e) => clicks++;
                    button.Click += Count;
                    try { window.MouseDown(point, MouseButton.Left, RawInputModifiers.None); window.MouseUp(point, MouseButton.Left, RawInputModifiers.None); Layout(); Assert.Equal(1, clicks); }
                    finally { button.Click -= Count; }
                }
            }
            finally { window.Close(); }
        }, TestContext.Current.CancellationToken);
    }

    [Fact]
    public Task CatalogHostsHaveIndependentBuffers() => OperatorAndLifecycleTests.InWindow((_, host) =>
    {
        var first = new CrtCatalogView(); var second = new CrtCatalogView();
        Assert.NotSame(first.Terminal.Buffer, second.Terminal.Buffer);
        string before = second.Terminal.AccessibleText;
        first.Terminal.Buffer.WriteLine("ONLY FIRST");
        Assert.Equal(before, second.Terminal.AccessibleText);
        Assert.Equal(0, second.Terminal.Buffer.HistoryCount);
    }, 800, 640);
}
