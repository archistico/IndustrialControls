using System.ComponentModel;
using Avalonia.Data;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Layout;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M15B2StackLightTests
{
    private sealed class Schedule(Window window)
    {
        private long _ticks;
        private SharedDispatcherClock? _clock;
        internal SharedDispatcherClock Clock => _clock ??= new(window.Dispatcher, () => _ticks);
        internal void At(int ms) { _ticks = TimeSpan.FromMilliseconds(ms).Ticks; Clock.Pulse(); }
    }

    private static StackLightModule Module(string id, StackLightMode mode, SignalQuality quality = SignalQuality.Good) =>
        new(id, id, IndustrialLampColor.Amber, mode, quality);
    private static StackLightSnapshot Both() => new([
        Module("slow", StackLightMode.FlashSlow), Module("fast", StackLightMode.FlashFast),
        Module("steady", StackLightMode.Steady), Module("off", StackLightMode.Off), Module("fault", StackLightMode.Fault)]);
    private static StackLightFace Face(StackLight c) => Assert.Single(c.GetVisualDescendants().OfType<StackLightFace>());
    private static void Layout(Window w) { w.UpdateLayout(); w.UpdateLayout(); }
    private static StackLight Add(Window w, StackPanel host, Schedule schedule, StackLightSnapshot? snapshot = null, bool animate = true)
    {
        w.Styles.Add(new IndustrialControlsTheme());
        var c = new StackLight(schedule.Clock) { Width = 360, Title = "TOWER", Modules = snapshot ?? Both(), EnableAnimation = animate };
        host.Children.Add(c); Layout(w);
        return c;
    }

    [Fact]
    public Task PublicDefaultsAndPassiveContract() => InWindow((w, host) =>
    {
        w.Styles.Add(new IndustrialControlsTheme());
        var c = new StackLight();
        host.Children.Add(c); Layout(w);
        Assert.True(typeof(StackLight).IsPublic && typeof(StackLightModule).IsPublic &&
            typeof(StackLightSnapshot).IsPublic && typeof(StackLightMode).IsPublic);
        Assert.False(typeof(StackLightFace).IsPublic);
        Assert.Same(StackLightSnapshot.Default, c.Modules);
        Assert.Equal(Orientation.Vertical, c.Orientation); Assert.Equal("", c.Title);
        Assert.True(c.ShowLegend); Assert.False(c.EnableAnimation);
        Assert.False(c.Focusable); Assert.False(c.IsHitTestVisible); Assert.False(c.Focus());
        Assert.Equal(c.Modules.StatusSummary, c.StatusSummary);
        Assert.Equal(c.StatusSummary, AutomationProperties.GetHelpText(c));
        Assert.False(Face(c).Dial.IsLit(0));
    }, width: 650, height: 900);

    [Fact]
    public Task InvalidAssignmentsPreserveLastSnapshot() => InWindow((w, host) =>
    {
        var schedule = new Schedule(w); var c = Add(w, host, schedule); var original = c.Modules;
        Assert.ThrowsAny<ArgumentException>(() => c.Modules = null!);
        Assert.ThrowsAny<ArgumentException>(() => c.Orientation = (Orientation)99);
        Assert.Throws<ArgumentException>(() => c.Modules = new StackLightSnapshot([]));
        Assert.Same(original, c.Modules); Assert.Same(original, Face(c).Dial.Snapshot);
        Assert.Equal(Orientation.Vertical, c.Orientation); Assert.Equal(2, schedule.Clock.ActiveCount);
    }, width: 650, height: 900);

    [Theory]
    [InlineData(0, 0, 0)] [InlineData(1, 0, 0)] [InlineData(2, 0, 1)] [InlineData(3, 0, 1)]
    [InlineData(4, 0, 0)] [InlineData(5, 0, 0)] [InlineData(2, 1, 0)] [InlineData(3, 2, 0)]
    [InlineData(2, 3, 0)] [InlineData(3, 99, 0)]
    public Task OnlyGoodFlashModesSubscribe(int mode, int quality, int expected) => InWindow((w, host) =>
    {
        var schedule = new Schedule(w); var m = Module("a", (StackLightMode)mode, (SignalQuality)quality);
        var c = Add(w, host, schedule, new StackLightSnapshot([m]));
        Assert.Equal(expected, schedule.Clock.ActiveCount);
        Assert.Equal(m.IsLit(true, true, true), Face(c).Dial.IsLit(0));
        schedule.At(650);
        Assert.Equal(m.IsLit(true, false, true), Face(c).Dial.IsLit(0));
        host.Children.Remove(c); Assert.Equal(0, schedule.Clock.ActiveCount);
    }, width: 650, height: 900);

    [Theory]
    [InlineData(0, true, true)] [InlineData(219, true, true)] [InlineData(220, true, false)]
    [InlineData(440, true, true)] [InlineData(650, false, true)] [InlineData(660, false, false)]
    [InlineData(1300, true, false)] [InlineData(1320, true, true)] [InlineData(10000, false, false)]
    public Task IndependentCadencesKeepGeometryLegendsAndHostData(int ms, bool slow, bool fast) => InWindow((w, host) =>
    {
        var schedule = new Schedule(w); var c = Add(w, host, schedule); var face = Face(c);
        var dial = face.Dial; var legends = face.Legends; var geometry = dial.Geometry; var snapshot = c.Modules;
        var summary = c.StatusSummary; var summaryChanges = 0; var helpChanges = 0;
        c.PropertyChanged += (_, e) => { if (e.Property == StackLight.StatusSummaryProperty) summaryChanges++;
            if (e.Property == AutomationProperties.HelpTextProperty) helpChanges++; };
        schedule.At(ms); Layout(w);
        Assert.Equal(slow, dial.IsLit(0)); Assert.Equal(fast, dial.IsLit(1)); Assert.True(dial.IsLit(2));
        Assert.False(dial.IsLit(3)); Assert.False(dial.IsLit(4));
        Assert.Equal(StackLightMarker.Cross, dial.Snapshot.Modules[4].Marker);
        Assert.Equal(geometry, dial.Geometry); Assert.Same(legends, face.Legends);
        Assert.Same(snapshot, dial.Snapshot); Assert.Equal(summary, c.StatusSummary);
        Assert.Equal(summary, AutomationProperties.GetHelpText(c)); Assert.Equal(0, summaryChanges); Assert.Equal(0, helpChanges);
        Assert.Equal(2, schedule.Clock.ActiveCount);
    }, width: 650, height: 900);

    [Fact]
    public Task AnimationIsOptInAndDisablingReturnsToB1() => InWindow((w, host) =>
    {
        var schedule = new Schedule(w); var c = Add(w, host, schedule, animate: false); var face = Face(c);
        schedule.At(660); Assert.Equal(0, schedule.Clock.ActiveCount);
        Assert.True(face.Dial.IsLit(0)); Assert.True(face.Dial.IsLit(1));
        c.EnableAnimation = true; Assert.Equal(2, schedule.Clock.ActiveCount);
        Assert.False(face.Dial.IsLit(0)); Assert.False(face.Dial.IsLit(1));
        c.EnableAnimation = false; Assert.Equal(0, schedule.Clock.ActiveCount);
        Assert.True(face.Dial.IsLit(0)); Assert.True(face.Dial.IsLit(1));
    }, width: 650, height: 900);

    [Fact]
    public Task FiveModulesUseAtMostTwoHandlesAndSameCadenceSharesPhase() => InWindow((w, host) =>
    {
        var schedule = new Schedule(w);
        var c = Add(w, host, schedule, new StackLightSnapshot(Enumerable.Range(0, 5).Select(i =>
            Module(i.ToString(), i % 2 == 0 ? StackLightMode.FlashSlow : StackLightMode.FlashFast))));
        Assert.Equal(2, schedule.Clock.ActiveCount); schedule.At(220);
        for (var i = 0; i < 5; i++) Assert.Equal(i % 2 == 0, Face(c).Dial.IsLit(i));
        schedule.At(660);
        for (var i = 0; i < 5; i++) Assert.False(Face(c).Dial.IsLit(i));
    }, width: 650, height: 900);

    [Fact]
    public Task SnapshotReplacementStopsOnlyUnusedCadenceAndPreservesCurrentPhase() => InWindow((w, host) =>
    {
        var schedule = new Schedule(w); var c = Add(w, host, schedule); schedule.At(660);
        c.Modules = new StackLightSnapshot([Module("bad fast", StackLightMode.FlashFast, SignalQuality.Bad), Module("slow", StackLightMode.FlashSlow)]);
        Assert.Equal(1, schedule.Clock.ActiveCount); var dial = Face(c).Dial;
        Assert.False(dial.IsLit(0)); Assert.False(dial.IsLit(1));
        c.Modules = new StackLightSnapshot([Module("fast", StackLightMode.FlashFast)]);
        Assert.Equal(1, schedule.Clock.ActiveCount); Assert.False(dial.IsLit(0)); Assert.Single(dial.Snapshot.Modules);
        c.Modules = new StackLightSnapshot([Module("steady", StackLightMode.Steady)]);
        Assert.Equal(0, schedule.Clock.ActiveCount); Assert.True(dial.IsLit(0));
        Assert.Equal(c.Modules.StatusSummary, c.StatusSummary);
    }, width: 650, height: 900);

    [Theory]
    [InlineData("self")] [InlineData("ancestor")] [InlineData("detach")]
    public Task HiddenOrDetachedStopsAndResumesAtCurrentPhase(string scenario) => InWindow((w, host) =>
    {
        var schedule = new Schedule(w); var c = Add(w, host, schedule); var dial = Face(c).Dial;
        schedule.At(220); Assert.False(dial.IsLit(1));
        if (scenario == "self") c.IsVisible = false;
        else if (scenario == "ancestor") host.IsVisible = false;
        else host.Children.Remove(c);
        Assert.Equal(0, schedule.Clock.ActiveCount); Assert.True(dial.IsLit(1));
        schedule.At(660);
        if (scenario == "self") c.IsVisible = true;
        else if (scenario == "ancestor") host.IsVisible = true;
        else host.Children.Add(c);
        Layout(w); Assert.Equal(2, schedule.Clock.ActiveCount);
        Assert.False(Face(c).Dial.IsLit(0)); Assert.False(Face(c).Dial.IsLit(1));
        host.Children.Remove(c); host.IsVisible = false; host.IsVisible = true;
        Assert.Equal(0, schedule.Clock.ActiveCount);
    }, width: 650, height: 900);

    [Fact]
    public Task InitiallyDetachedOrHiddenNeverRegisters() => InWindow((w, host) =>
    {
        var schedule = new Schedule(w); w.Styles.Add(new IndustrialControlsTheme());
        var c = new StackLight(schedule.Clock) { Modules = Both(), EnableAnimation = true };
        Assert.Equal(0, schedule.Clock.ActiveCount);
        host.IsVisible = false; host.Children.Add(c); Layout(w); Assert.Equal(0, schedule.Clock.ActiveCount);
        schedule.At(660); host.IsVisible = true; Layout(w);
        Assert.Equal(2, schedule.Clock.ActiveCount); Assert.False(Face(c).Dial.IsLit(0));
    }, width: 650, height: 900);

    [Fact]
    public Task MissingTemplatePartStopsAndRestoringResumesWithoutOldFaceUpdates() => InWindow((w, host) =>
    {
        var schedule = new Schedule(w); var c = Add(w, host, schedule); var old = Face(c);
        c.Template = new FuncControlTemplate<StackLight>((_, _) => new Border()); Layout(w);
        Assert.Equal(0, schedule.Clock.ActiveCount); Assert.Empty(c.GetVisualDescendants().OfType<StackLightFace>());
        schedule.At(660); Assert.True(old.Dial.IsLit(0)); Assert.True(old.Dial.IsLit(1));
        c.ClearValue(TemplatedControl.TemplateProperty); Layout(w);
        Assert.Equal(2, schedule.Clock.ActiveCount); Assert.NotSame(old, Face(c)); Assert.False(Face(c).Dial.IsLit(0));
    }, width: 650, height: 900);

    [Fact]
    public Task DisabledIndicatorStillReportsHostOptics() => InWindow((w, host) =>
    {
        var schedule = new Schedule(w); var c = Add(w, host, schedule);
        c.IsEnabled = false; host.IsEnabled = false; schedule.At(660);
        Assert.Equal(2, schedule.Clock.ActiveCount); Assert.False(Face(c).Dial.IsLit(0));
        Assert.True(Face(c).Dial.IsLit(2)); Assert.Equal(c.Modules.StatusSummary, c.StatusSummary);
    }, width: 650, height: 900);

    [Fact]
    public Task OrientationAndLegendAreIndependentOfAnimationAndMetadataOverrides() => InWindow((w, host) =>
    {
        var schedule = new Schedule(w); var c = Add(w, host, schedule); schedule.At(660);
        AutomationProperties.SetName(c, "HOST"); AutomationProperties.SetHelpText(c, "HOST HELP");
        c.Orientation = Orientation.Horizontal; c.ShowLegend = false; c.Title = "NEW"; Layout(w);
        Assert.Equal(new Size(280, 80), Face(c).Dial.Bounds.Size); Assert.Empty(Face(c).Legends);
        Assert.False(Face(c).Dial.IsLit(0)); Assert.Equal(2, schedule.Clock.ActiveCount);
        Assert.Equal("HOST", AutomationProperties.GetName(c)); Assert.Equal("HOST HELP", AutomationProperties.GetHelpText(c));
        c.ClearValue(AutomationProperties.NameProperty); c.ClearValue(AutomationProperties.HelpTextProperty);
        Assert.Equal("NEW", AutomationProperties.GetName(c)); Assert.Equal(c.StatusSummary, AutomationProperties.GetHelpText(c));
    }, width: 650, height: 900);

    [Fact]
    public Task StaggeredTowersShareClockEpochWithoutSharingSnapshots() => InWindow((w, host) =>
    {
        var schedule = new Schedule(w); var first = Add(w, host, schedule); schedule.At(660);
        var second = new StackLight(schedule.Clock) { Modules = Both(), EnableAnimation = true, ShowLegend = false };
        host.Children.Add(second); Layout(w);
        Assert.Equal(4, schedule.Clock.ActiveCount); Assert.NotSame(first.Modules, second.Modules);
        Assert.Equal(Face(first).Dial.IsLit(0), Face(second).Dial.IsLit(0));
        Assert.Equal(Face(first).Dial.IsLit(1), Face(second).Dial.IsLit(1));
        host.Children.Remove(first); schedule.At(1320); Assert.Equal(2, schedule.Clock.ActiveCount);
        Assert.True(Face(second).Dial.IsLit(0)); Assert.True(Face(second).Dial.IsLit(1));
    }, width: 650, height: 1200);

    [Fact]
    public Task SnapshotCanChangeReentrantlyDuringPublication() => InWindow((w, host) =>
    {
        var schedule = new Schedule(w); var c = Add(w, host, schedule);
        var final = new StackLightSnapshot([Module("final", StackLightMode.FlashFast)]);
        var changed = false;
        c.PropertyChanged += (_, e) => { if (!changed && e.Property == StackLight.StatusSummaryProperty) { changed = true; c.Modules = final; } };
        schedule.At(660); c.Modules = new StackLightSnapshot([Module("intermediate", StackLightMode.Off)]);
        Assert.True(changed); Assert.Same(final, c.Modules); Assert.Same(final, Face(c).Dial.Snapshot);
        Assert.Equal(final.StatusSummary, c.StatusSummary); Assert.Equal(final.StatusSummary, AutomationProperties.GetHelpText(c));
        Assert.Equal(1, schedule.Clock.ActiveCount); Assert.False(Face(c).Dial.IsLit(0));
    }, width: 650, height: 900);

    [Fact]
    public Task ReplacementDuringSharedPulseCannotReanimateRemovedModes() => InWindow((w, host) =>
    {
        var schedule = new Schedule(w); var c = Add(w, host, schedule);
        var external = new SharedControlTimer(w.Dispatcher, manualClock: schedule.Clock) { Interval = TimeSpan.FromMilliseconds(220) };
        external.Tick += (_, _) => { c.Modules = new StackLightSnapshot([Module("replacement", StackLightMode.Off)]); external.Stop(); };
        external.Start(); schedule.At(660);
        Assert.Equal(0, schedule.Clock.ActiveCount); Assert.False(Face(c).Dial.IsLit(0));
        Assert.Equal("replacement", Assert.Single(c.Modules.Modules).Id);
        schedule.At(1320); Assert.False(Face(c).Dial.IsLit(0));
    }, width: 650, height: 900);

    private sealed class HostObservation : INotifyPropertyChanged
    {
        public StackLightSnapshot Modules { get; private set; } = Both();
        public event PropertyChangedEventHandler? PropertyChanged;
        internal void Replace(StackLightSnapshot snapshot)
        {
            Modules = snapshot;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Modules)));
        }
    }

    [Fact]
    public Task OneWayBindingUpdatesOnlyFromHost() => InWindow((w, host) =>
    {
        var schedule = new Schedule(w); w.Styles.Add(new IndustrialControlsTheme());
        var vm = new HostObservation(); var c = new StackLight(schedule.Clock) { EnableAnimation = true };
        using var binding = c.Bind(StackLight.ModulesProperty, new ReflectionBinding(nameof(vm.Modules)) { Source = vm, Mode = BindingMode.OneWay });
        host.Children.Add(c); Layout(w); Assert.Same(vm.Modules, c.Modules);
        schedule.At(660); Assert.Same(vm.Modules, c.Modules);
        var replacement = new StackLightSnapshot([Module("host", StackLightMode.Steady)]);
        vm.Replace(replacement); Layout(w); Assert.Same(replacement, Face(c).Dial.Snapshot);
        Assert.Equal(0, schedule.Clock.ActiveCount); Assert.True(Face(c).Dial.IsLit(0));
    }, width: 650, height: 900);

    [Theory]
    [InlineData(false)] [InlineData(true)]
    public Task StaticWrapperMatchesApprovedB1Face(bool horizontal) => InWindow((w, host) =>
    {
        var schedule = new Schedule(w); var c = Add(w, host, schedule, animate: false);
        var orientation = horizontal ? Orientation.Horizontal : Orientation.Vertical;
        c.Orientation = orientation;
        var original = new StackLightFace { Width = 360 };
        original.Present(c.Title, c.Modules, orientation, c.ShowLegend);
        host.Children.Add(original); Layout(w); var face = Face(c);
        Assert.Equal(original.Dial.Geometry, face.Dial.Geometry);
        Assert.Equal(original.Dial.Bounds.Size, face.Dial.Bounds.Size);
        Assert.Equal(original.Bounds.Size, face.Bounds.Size);
        Assert.Equal(original.LegendBelow, face.LegendBelow);
        for (var i = 0; i < c.Modules.Modules.Count; i++)
        {
            Assert.Equal(original.Dial.LensColor(i), face.Dial.LensColor(i));
            Assert.Equal(original.Legends[i].Bounds, face.Legends[i].Bounds);
            Assert.Equal(((TextBlock)original.Legends[i].Children[1]).Text, ((TextBlock)face.Legends[i].Children[1]).Text);
        }
        Assert.Equal(0, schedule.Clock.ActiveCount);
    }, width: 650, height: 1200);

    [Fact]
    public Task RealDispatcherRegistrationAndWindowDetachUseExistingClock() => InWindow((w, host) =>
    {
        w.Styles.Add(new IndustrialControlsTheme()); var clock = SharedDispatcherClock.For(w.Dispatcher); var before = clock.ActiveCount;
        var c = new StackLight { Modules = Both(), EnableAnimation = true }; host.Children.Add(c); Layout(w);
        Assert.Equal(before + 2, clock.ActiveCount); Assert.True(clock.IsDriverRunning);
        host.Children.Remove(c); Assert.Equal(before, clock.ActiveCount);
        if (before == 0) Assert.False(clock.IsDriverRunning);
    }, width: 650, height: 900);
}
