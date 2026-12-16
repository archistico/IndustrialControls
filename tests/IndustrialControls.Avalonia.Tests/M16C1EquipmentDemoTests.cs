using System.Xml.Linq;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Headless;
using Avalonia.Input;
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
public sealed class M16C1EquipmentDemoTests
{
    [Fact]
    public void CatalogPageIsUniqueAndUnregisteredUntilCaptureReview()
    {
        XNamespace av = "https://github.com/avaloniaui";
        XNamespace x = "http://schemas.microsoft.com/winfx/2006/xaml";
        XNamespace demo = "using:IndustrialControls.Avalonia.Demo";
        var doc = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "Assets", "DemoMainWindow.axaml"));
        var family = Assert.Single(doc.Descendants(av + "TabItem"), p => (string?)p.Attribute("Header") == "DIAGNOSTICS");
        var page = Assert.Single(family.Descendants(av + "TabItem"), p => (string?)p.Attribute("Header") == "Equipment");
        var panel = Assert.Single(page.Descendants(), p => (string?)p.Attribute(x + "Name") == "EquipmentDemoPanel");
        Assert.Null(panel.Attribute("Tag"));
        Assert.Single(panel.Elements(demo + "EquipmentDemoView"), p => (string?)p.Attribute(x + "Name") == "EquipmentDemoContent");
    }

    [Fact]
    public void HostObservationsAreIndependentAndAtomic()
    {
        var model = EquipmentDemo.CreateMotorHost();
        var initial = model.Snapshot;
        var properties = new List<string?>();
        model.PropertyChanged += (_, e) => properties.Add(e.PropertyName);
        model.ObserveState(EquipmentState.Fault);
        Assert.Equal(1450d, model.Snapshot.SpeedRpm); Assert.Equal(SignalQuality.Good, model.Snapshot.SpeedQuality);
        Assert.Equal(EquipmentState.Running, initial.State);
        Assert.Equal(new[] { nameof(model.Snapshot), nameof(model.Summary) }, properties);
        model.ObserveStateQuality(SignalQuality.Bad); model.ObserveSpeed(0); model.ObserveSpeedQuality(SignalQuality.Uncertain);
        Assert.Equal(EquipmentState.Fault, model.Snapshot.State); Assert.Equal(SignalQuality.Bad, model.Snapshot.StateQuality);
        Assert.Equal(0d, model.Snapshot.SpeedRpm); Assert.Equal(SignalQuality.Uncertain, model.Snapshot.SpeedQuality);
        var last = model.Snapshot;
        Assert.Throws<ArgumentOutOfRangeException>(() => model.ObserveSpeed(-1));
        Assert.Same(last, model.Snapshot);
        model.ShowSpeed = false; Assert.Same(last, model.Snapshot);
    }

    [Fact]
    public Task AllObservationsAndDisplayOptionBindOneWay() => InWindow((w, host) =>
    {
        var (control, model) = Create(w, host);
        model.ObserveState(EquipmentState.Stopped); model.ObserveSpeed(100000); Layout(w);
        Assert.Same(model.Snapshot, control.Snapshot); Assert.Same(model.Snapshot, Face(control).Snapshot);
        Assert.Equal(EquipmentSpeedStatus.Overflow, control.Snapshot.SpeedStatus);
        model.ObserveSpeed(null); Layout(w); Assert.Equal(EquipmentSpeedStatus.Unavailable, control.Snapshot.SpeedStatus);
        model.ObserveSpeed(0); Layout(w); Assert.Equal(0, control.Snapshot.DisplaySpeed);
        model.ShowSpeed = false; Layout(w); Assert.False(control.ShowSpeed); Assert.False(Face(control).SpeedGroup.IsVisible);
        control.SetCurrentValue(EquipmentIndicator.ShowSpeedProperty, true);
        Assert.False(model.ShowSpeed); // the display has no write-back to the host
    }, width: 520, height: 800);

    [Fact]
    public Task CatalogRendersThreeCompleteFacesAndIndependentText() => InWindow((w, host) =>
    {
        AddThemes(w);
        var content = EquipmentDemo.CreateContent(); host.Children.Add(content); Layout(w);
        CheckExamples(content);
    }, width: 1450, height: 900);

    [Fact]
    public Task ActualDemoButtonsChangeOnlyMotorObservation() => InWindow((w, host) =>
    {
        AddThemes(w);
        var content = EquipmentDemo.CreateContent(); host.Children.Add(content); Layout(w);
        var c = content.GetVisualDescendants().OfType<EquipmentIndicator>().ToArray();
        Assert.Equal(3, c.Length);
        var initial = c[0].Snapshot; var pump = c[1].Snapshot; var fan = c[2].Snapshot;
        Click("CYCLE STATE"); Assert.Equal(EquipmentState.Stopping, c[0].Snapshot.State); Assert.Equal(1450d, c[0].Snapshot.SpeedRpm);
        Click("CYCLE STATE QUALITY"); Assert.Equal(SignalQuality.Uncertain, c[0].Snapshot.StateQuality);
        Click("ZERO RPM"); Assert.Equal(0, c[0].Snapshot.DisplaySpeed); Assert.Equal(EquipmentState.Stopping, c[0].Snapshot.State);
        Click("MISSING SPEED"); Assert.Null(c[0].Snapshot.SpeedRpm); Assert.Equal(EquipmentSpeedStatus.Unavailable, c[0].Snapshot.SpeedStatus);
        Click("OVERFLOW SPEED"); Assert.Equal(EquipmentSpeedStatus.Overflow, c[0].Snapshot.SpeedStatus);
        Click("CYCLE SPEED QUALITY"); Assert.Equal(SignalQuality.Uncertain, c[0].Snapshot.SpeedQuality);
        Assert.Equal(EquipmentSpeedStatus.Uncertain, c[0].Snapshot.SpeedStatus);
        Click("1450 RPM"); Assert.Equal(1450d, c[0].Snapshot.SpeedRpm);
        Click("TOGGLE SPEED"); Assert.False(c[0].ShowSpeed); Assert.False(Face(c[0]).SpeedGroup.IsVisible);
        Assert.Equal(EquipmentState.Running, initial.State); Assert.Same(pump, c[1].Snapshot); Assert.Same(fan, c[2].Snapshot);
        Assert.True(c[1].ShowSpeed); Assert.True(c[2].ShowSpeed);
        Assert.Contains(content.GetVisualDescendants().OfType<TextBlock>(), t => t.Text == c[0].StatusSummary);
        Assert.Equal(c[0].StatusSummary, AutomationProperties.GetHelpText(c[0]));
        void Click(string label)
        {
            var button = Assert.Single(content.GetVisualDescendants().OfType<Button>(), b => Equals(b.Content, label));
            Layout(w); w.MouseMove(new Point(0, 0), RawInputModifiers.None); Layout(w);
            Assert.True(button.IsEffectivelyVisible && button.IsEnabled);
            Assert.Contains(button.GetVisualDescendants().OfType<ContentPresenter>(), p => Equals(p.Content, label));
            Assert.True(button.Bounds.Width > 0 && button.Bounds.Height > 0);
            var point = button.TranslatePoint(new Point(button.Bounds.Width / 2, button.Bounds.Height / 2), w)!.Value;
            Assert.True(point.X >= 0 && point.Y >= 0 && point.X < w.Bounds.Width && point.Y < w.Bounds.Height);
            var clicks = 0;
            void CountClick(object? sender, global::Avalonia.Interactivity.RoutedEventArgs e) => clicks++;
            button.Click += CountClick;
            try
            {
                w.MouseDown(point, MouseButton.Left, RawInputModifiers.None);
                w.MouseUp(point, MouseButton.Left, RawInputModifiers.None);
                Layout(w); Assert.Equal(1, clicks);
            }
            finally { button.Click -= CountClick; }
        }
    }, width: 1450, height: 900);

    [Fact]
    public Task HiddenDetachedAndReattachedHostHasNoClockAndKeepsMetadata() => InWindow((w, host) =>
    {
        var clock = SharedDispatcherClock.For(w.Dispatcher); var before = clock.ActiveCount;
        var (control, model) = Create(w, host);
        AutomationProperties.SetName(control, "HOST MOTOR"); model.ShowSpeed = false;
        host.IsVisible = false; model.ObserveSpeed(null); Layout(w); Assert.Equal(before, clock.ActiveCount);
        host.Children.Remove(control); model.ObserveState(EquipmentState.Fault); Layout(w);
        Assert.Equal(model.Summary, control.StatusSummary); Assert.Equal(before, clock.ActiveCount);
        host.IsVisible = true; host.Children.Add(control); Layout(w);
        Assert.Same(model.Snapshot, Face(control).Snapshot); Assert.False(Face(control).SpeedGroup.IsVisible);
        Assert.Equal("HOST MOTOR", AutomationProperties.GetName(control)); Assert.Equal(model.Summary, AutomationProperties.GetHelpText(control));
        Assert.Equal(before, clock.ActiveCount);
    }, width: 520, height: 800);

    [Fact]
    public async Task MainWindowStartsAndShowsRealEquipmentPage()
    {
        await using var session = HeadlessUnitTestSession.StartNew(typeof(App));
        await session.Dispatch(() =>
        {
            Assert.IsType<App>(Application.Current);
            Assert.Same(typeof(MainWindow).Assembly, typeof(EquipmentDemo).Assembly);
            Assert.Same(typeof(MainWindow).Assembly, typeof(EquipmentDemoHost).Assembly);
            Assert.Same(typeof(MainWindow).Assembly, typeof(EquipmentDemoView).Assembly);
            var window = new MainWindow();
            try
            {
                window.Show(); Layout(window);
                var panel = window.ShowEquipmentCatalogPage();
                var catalog = Assert.Single(window.GetVisualDescendants().OfType<TabControl>(), c => c.Name == "Catalog");
                var family = Assert.IsType<TabItem>(catalog.SelectedItem); Assert.Equal("DIAGNOSTICS", family.Header);
                Assert.Same(family.Content, catalog.SelectedContent);
                var sections = Assert.IsType<TabControl>(family.Content);
                var page = Assert.IsType<TabItem>(sections.SelectedItem); Assert.Equal("Equipment", page.Header);
                Assert.Same(page.Content, sections.SelectedContent);
                Assert.Contains(window, panel.GetVisualAncestors()); Assert.True(panel.IsEffectivelyVisible);
                Assert.Same(panel, Assert.Single(window.GetVisualDescendants().OfType<IndustrialPanel>(), p => p.Name == "EquipmentDemoPanel"));
                CheckExamples(Assert.IsType<EquipmentDemoView>(panel.Content));
            }
            finally { window.Close(); }
        }, TestContext.Current.CancellationToken);
    }

    private static void CheckExamples(Control content)
    {
        var controls = content.GetVisualDescendants().OfType<EquipmentIndicator>().ToArray();
        Assert.Equal(new[] { EquipmentKind.Motor, EquipmentKind.Pump, EquipmentKind.Fan }, controls.Select(c => c.Kind));
        Assert.Equal(1450d, controls[0].Snapshot.SpeedRpm); Assert.Equal(0d, controls[1].Snapshot.SpeedRpm); Assert.Null(controls[2].Snapshot.SpeedRpm);
        Assert.Equal(EquipmentState.Fault, controls[1].Snapshot.State); Assert.Equal(SignalQuality.Uncertain, controls[2].Snapshot.StateQuality);
        foreach (var control in controls)
        {
            var face = Face(control);
            Assert.True(control.IsEffectivelyVisible); Assert.True(control.ShowSpeed);
            Assert.True(face.Bounds.Width >= 392 && face.Bounds.Height > 0);
            Assert.Equal(control.Kind, face.Dial.Kind); Assert.Same(control.Snapshot, face.Snapshot);
            Assert.Equal(control.Snapshot.StatusSummary, control.StatusSummary);
            Assert.Contains(content.GetVisualDescendants().OfType<TextBlock>(), t => t.Text == control.StatusSummary);
        }
    }
    private static void AddThemes(Window w)
    {
        w.RequestedThemeVariant = ThemeVariant.Dark;
        w.Styles.Add(new FluentTheme()); w.Styles.Add(new IndustrialControlsTheme());
    }
    private static (EquipmentIndicator, EquipmentDemoHost) Create(Window w, StackPanel host)
    {
        AddThemes(w); var model = EquipmentDemo.CreateMotorHost();
        var control = EquipmentDemo.CreateControl(model, "M-101", EquipmentKind.Motor);
        host.Children.Add(control); Layout(w); return (control, model);
    }
    private static EquipmentFace Face(EquipmentIndicator c) => Assert.Single(c.GetVisualDescendants().OfType<EquipmentFace>());
    private static void Layout(Window w) { Dispatcher.UIThread.RunJobs(); w.UpdateLayout(); w.UpdateLayout(); }
}
