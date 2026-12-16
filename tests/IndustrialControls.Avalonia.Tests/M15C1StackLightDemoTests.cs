using System.Xml.Linq;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;
using Avalonia.Threading;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Demo;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M15C1StackLightDemoTests
{
    [Fact]
    public void CatalogPageIsUniqueAndUnregisteredUntilCaptureReview()
    {
        XNamespace av = "https://github.com/avaloniaui";
        XNamespace x = "http://schemas.microsoft.com/winfx/2006/xaml";
        var doc = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "Assets", "DemoMainWindow.axaml"));
        var family = Assert.Single(doc.Descendants(av + "TabItem"), p => (string?)p.Attribute("Header") == "LAMPS & LED");
        var page = Assert.Single(family.Descendants(av + "TabItem"), p => (string?)p.Attribute("Header") == "Signal towers");
        var panel = Assert.Single(page.Descendants(), p => (string?)p.Attribute(x + "Name") == "StackLightDemoPanel");
        Assert.Null(panel.Attribute("Tag"));
        Assert.Single(panel.Descendants(), p => (string?)p.Attribute(x + "Name") == "StackLightDemoContent");
    }

    [Fact]
    public async Task MainWindowStartsAndShowsRealStackLightPage()
    {
        // Use the real application startup (App.axaml), not a bare Application with late local styles.
        // A separate per-test headless session leaves other fixtures and their themes untouched.
        await using var session = HeadlessUnitTestSession.StartNew(typeof(App));
        await session.Dispatch(() =>
        {
            var application = Assert.IsType<App>(Application.Current);
            Assert.Equal(ThemeVariant.Dark, application.RequestedThemeVariant);
            // All demo factories and hosts must come from the same compiled assembly as MainWindow.
            var demoAssembly = typeof(MainWindow).Assembly;
            Assert.Same(demoAssembly, typeof(CommandConfirmDemo).Assembly);
            Assert.Same(demoAssembly, typeof(CommandConfirmDemoHost).Assembly);
            Assert.Same(demoAssembly, typeof(KeySwitchDemo).Assembly);
            Assert.Same(demoAssembly, typeof(KeySwitchDemoHost).Assembly);
            Assert.Same(demoAssembly, typeof(StackLightDemo).Assembly);
            Assert.Same(demoAssembly, typeof(StackLightDemoHost).Assembly);
            Assert.Same(demoAssembly, typeof(StackLightDemoView).Assembly);
            // Exercise the real compiled demo, not a local content factory or XML asset.
            var window = new MainWindow();
            try
            {
                window.Show();
                Dispatcher.UIThread.RunJobs(); Layout(window);
                var panel = window.ShowStackLightCatalogPage();
                var catalog = Assert.Single(window.GetVisualDescendants().OfType<TabControl>(), c => c.Name == "Catalog");
                var family = Assert.IsType<TabItem>(catalog.SelectedItem);
                Assert.Equal("LAMPS & LED", family.Header);
                Assert.Same(family.Content, catalog.SelectedContent);
                Assert.NotNull(catalog.Template);
                var sections = Assert.IsType<TabControl>(family.Content);
                var page = Assert.IsType<TabItem>(sections.SelectedItem);
                Assert.Equal("Signal towers", page.Header);
                Assert.Same(page.Content, sections.SelectedContent);
                Assert.NotNull(sections.Template);
                Assert.Contains(window, panel.GetVisualAncestors());
                Assert.True(panel.IsEffectivelyVisible);
                Assert.True(panel.Bounds.Width > 0 && panel.Bounds.Height > 0);
                Assert.Same(panel, Assert.Single(window.GetVisualDescendants().OfType<IndustrialPanel>(), p => p.Name == "StackLightDemoPanel"));
                var view = Assert.IsType<StackLightDemoView>(panel.Content);
                Assert.NotNull(view.Content);
                var controls = view.GetVisualDescendants().OfType<StackLight>().ToArray();
                Assert.Equal(new[] { 3, 5, 1 }, controls.Select(c => c.Modules.Modules.Count));
                Assert.All(controls, c =>
                {
                    Assert.Contains(window, c.GetVisualAncestors());
                    Assert.True(c.IsEffectivelyVisible);
                    Assert.False(c.EnableAnimation);
                    Assert.Equal(c.Modules.StatusSummary, c.StatusSummary);
                    Assert.Equal(Face(c).Dial.Geometry.Size, Face(c).Dial.Bounds.Size);
                });
            }
            finally { window.Close(); }
        }, TestContext.Current.CancellationToken);
    }

    [Fact]
    public Task CatalogRendersThreeCompleteFacesAndIndependentText() => InWindow((w, host) =>
    {
        w.Styles.Add(new IndustrialControlsTheme());
        var content = StackLightDemo.CreateContent(); host.Children.Add(content); Layout(w);
        var controls = content.GetVisualDescendants().OfType<StackLight>().ToArray();
        Assert.Equal(new[] { 3, 5, 1 }, controls.Select(c => c.Modules.Modules.Count));
        Assert.Equal(new[] { Orientation.Vertical, Orientation.Horizontal, Orientation.Vertical }, controls.Select(c => c.Orientation));
        Assert.Equal(new[] { true, true, false }, controls.Select(c => c.ShowLegend));
        foreach (var c in controls)
        {
            Assert.False(c.EnableAnimation); Assert.False(c.Focusable); Assert.False(c.IsHitTestVisible);
            var face = Face(c);
            Assert.Equal(face.Dial.Geometry.Size, face.Dial.Bounds.Size);
            Assert.Equal(c.ShowLegend ? c.Modules.Modules.Count : 0, face.Legends.Count);
            Assert.Equal(c.Modules.StatusSummary, c.StatusSummary);
            Assert.Equal(c.StatusSummary, AutomationProperties.GetHelpText(c));
            Assert.Contains(content.GetVisualDescendants().OfType<TextBlock>(), t => t.Text == c.StatusSummary);
        }
    }, width: 1200, height: 900);

    [Fact]
    public void HostReplacementPreservesOtherModulesAndRawMode()
    {
        var model = StackLightDemo.CreateActiveHost(); var old = model.Modules;
        model.ToggleQuality("warn");
        Assert.NotSame(old, model.Modules); Assert.Same(old.Modules[0], model.Modules.Modules[0]);
        Assert.Same(old.Modules[2], model.Modules.Modules[2]);
        Assert.Equal(SignalQuality.Good, old.Modules[1].Quality);
        Assert.Equal(SignalQuality.Bad, model.Modules.Modules[1].Quality);
        Assert.Equal(StackLightMode.FlashSlow, model.Modules.Modules[1].Mode);
        model.ToggleQuality("warn"); Assert.Equal(SignalQuality.Good, model.Modules.Modules[1].Quality);
        model.CycleMode("trip");
        Assert.Equal(StackLightMode.Fault, model.Modules.Modules[0].Mode);
        Assert.Equal(StackLightMode.FlashFast, old.Modules[0].Mode);
    }

    [Fact]
    public Task AllFourInputsBindOneWayAndPreserveHostOrder() => InWindow((w, host) =>
    {
        var (c, model) = Create(w, host);
        model.ReverseOrder(); model.Orientation = Orientation.Horizontal; model.ShowLegend = false; model.EnableAnimation = true;
        Layout(w);
        Assert.Same(model.Modules, c.Modules); Assert.Equal(new[] { "run", "warn", "trip" }, c.Modules.Modules.Select(m => m.Id));
        Assert.Equal(Orientation.Horizontal, c.Orientation); Assert.False(c.ShowLegend); Assert.True(c.EnableAnimation);
        Assert.Empty(Face(c).Legends); Assert.Equal(model.Summary, c.StatusSummary);
    }, width: 650, height: 900);

    [Fact]
    public Task ActualDemoButtonsChangeOnlyActiveHost() => InWindow((w, host) =>
    {
        // Match Demo/App.axaml: IndustrialControlsTheme alone does not supply the standard Button template.
        w.RequestedThemeVariant = ThemeVariant.Dark;
        w.Styles.Add(new FluentTheme());
        w.Styles.Add(new IndustrialControlsTheme());
        var content = StackLightDemo.CreateContent(); host.Children.Add(content); Layout(w);
        var c = content.GetVisualDescendants().OfType<StackLight>().ToArray(); var old = c[0].Modules; var service = c[1].Modules; var remote = c[2].Modules;
        Click("CYCLE TRIP MODE"); Assert.Equal(StackLightMode.Fault, c[0].Modules.Modules[0].Mode);
        Click("TOGGLE WARN QUALITY"); Assert.Equal(SignalQuality.Bad, c[0].Modules.Modules[1].Quality);
        Click("TOGGLE ANIMATION"); Assert.True(c[0].EnableAnimation);
        Click("TOGGLE LEGEND"); Assert.False(c[0].ShowLegend);
        Assert.NotSame(old, c[0].Modules); Assert.Same(service, c[1].Modules); Assert.Same(remote, c[2].Modules);
        Assert.Contains(content.GetVisualDescendants().OfType<TextBlock>(), t => t.Text == c[0].StatusSummary);
        void Click(string label)
        {
            var b = Assert.Single(content.GetVisualDescendants().OfType<Button>(), b => Equals(b.Content, label));
            // Drain the pending headless resize/layout before measuring the target (M11 input pattern).
            Dispatcher.UIThread.RunJobs(); Layout(w);
            w.MouseMove(new Point(0, 0), RawInputModifiers.None); Layout(w);
            Assert.True(b.IsEffectivelyVisible, $"{label}: button is not visible");
            Assert.True(b.IsEnabled, $"{label}: button is disabled");
            Assert.Contains(b.GetVisualDescendants().OfType<ContentPresenter>(), p => Equals(p.Content, label));
            Assert.True(b.Bounds.Width > 0 && b.Bounds.Height > 0, $"{label}: empty bounds {b.Bounds}");
            var point = b.TranslatePoint(new Point(b.Bounds.Width / 2, b.Bounds.Height / 2), w)!.Value;
            Assert.True(point.X >= 0 && point.Y >= 0 && point.X < w.Bounds.Width && point.Y < w.Bounds.Height,
                $"{label}: target {point} outside window {w.Bounds}");
            var clicks = 0;
            void CountClick(object? sender, global::Avalonia.Interactivity.RoutedEventArgs e) => clicks++;
            b.Click += CountClick;
            try
            {
                w.MouseDown(point, MouseButton.Left, RawInputModifiers.None);
                w.MouseUp(point, MouseButton.Left, RawInputModifiers.None);
                Layout(w);
                Assert.True(clicks == 1, $"{label}: expected one actual Click, got {clicks}");
            }
            finally { b.Click -= CountClick; }
        }
    }, width: 1200, height: 900);

    [Fact]
    public Task DemoOptInQualityAndDetachUseSharedClock() => InWindow((w, host) =>
    {
        var (c, model) = Create(w, host); var clock = SharedDispatcherClock.For(w.Dispatcher); var before = clock.ActiveCount;
        model.EnableAnimation = true; Layout(w); Assert.Equal(before + 2, clock.ActiveCount);
        model.ToggleQuality("warn"); Layout(w); Assert.Equal(before + 1, clock.ActiveCount);
        host.IsVisible = false; Layout(w); Assert.Equal(before, clock.ActiveCount);
        host.IsVisible = true; Layout(w); Assert.Equal(before + 1, clock.ActiveCount);
        host.Children.Remove(c); Assert.Equal(before, clock.ActiveCount);
    }, width: 650, height: 900);

    [Fact]
    public Task HiddenLegendAndHostMetadataOverrideRemainAccessible() => InWindow((w, host) =>
    {
        var (c, model) = Create(w, host); model.ShowLegend = false; model.EnableAnimation = true; Layout(w);
        Assert.Equal("LINE 1", AutomationProperties.GetName(c)); Assert.Equal(model.Summary, AutomationProperties.GetHelpText(c));
        AutomationProperties.SetName(c, "HOST TOWER"); model.ToggleQuality("warn"); Layout(w);
        Assert.Equal("HOST TOWER", AutomationProperties.GetName(c)); Assert.Equal(model.Summary, AutomationProperties.GetHelpText(c));
        Assert.Empty(Face(c).Legends);
    }, width: 650, height: 900);

    private static (StackLight, StackLightDemoHost) Create(Window w, StackPanel host)
    {
        w.Styles.Add(new IndustrialControlsTheme()); var model = StackLightDemo.CreateActiveHost();
        var c = StackLightDemo.CreateControl(model, "LINE 1"); host.Children.Add(c); Layout(w); return (c, model);
    }
    private static void Layout(Window w) { w.UpdateLayout(); w.UpdateLayout(); }
    private static StackLightFace Face(StackLight c) => Assert.Single(c.GetVisualDescendants().OfType<StackLightFace>());
}
