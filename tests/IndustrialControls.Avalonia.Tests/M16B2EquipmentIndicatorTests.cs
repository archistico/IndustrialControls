using System.ComponentModel;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Threading;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M16B2EquipmentIndicatorTests
{
    private static EquipmentSnapshot Running(double? rpm = 1450) => new(EquipmentState.Running, SignalQuality.Good, rpm, SignalQuality.Good);
    private static EquipmentSnapshot Fault() => new(EquipmentState.Fault, SignalQuality.Good, null, SignalQuality.Unavailable);
    private static EquipmentFace Face(EquipmentIndicator c) => Assert.Single(c.GetVisualDescendants().OfType<EquipmentFace>());
    private static void Layout(Window w) { Dispatcher.UIThread.RunJobs(); w.UpdateLayout(); }
    private static EquipmentIndicator Add(Window w, StackPanel host)
    {
        w.Styles.Add(new IndustrialControlsTheme());
        var c = new EquipmentIndicator(); host.Children.Add(c); Layout(w); return c;
    }

    [Fact]
    public Task PublicDefaultsAndPassiveContract() => InWindow((w, host) =>
    {
        var c = Add(w, host);
        Assert.True(typeof(EquipmentIndicator).IsPublic && typeof(EquipmentSnapshot).IsPublic &&
            typeof(EquipmentKind).IsPublic && typeof(EquipmentState).IsPublic);
        Assert.False(typeof(EquipmentFace).IsPublic || typeof(EquipmentDial).IsPublic || typeof(EquipmentPilotDial).IsPublic);
        Assert.Equal("", c.Title); Assert.Equal(EquipmentKind.Motor, c.Kind); Assert.True(c.ShowSpeed);
        Assert.Same(EquipmentSnapshot.Default, c.Snapshot); Assert.Same(c.Snapshot, Face(c).Snapshot);
        Assert.False(c.Focusable); Assert.False(c.IsHitTestVisible); Assert.False(c.Focus());
        Assert.Equal(c.Snapshot.StatusSummary, c.StatusSummary);
        Assert.Equal(c.StatusSummary, AutomationProperties.GetHelpText(c));
        Assert.Equal("EquipmentIndicator", AutomationProperties.GetName(c));
    }, width: 520, height: 800);

    [Fact]
    public Task RejectInvalidAssignmentsWithoutChangingPresentation() => InWindow((w, host) =>
    {
        var c = Add(w, host); c.Snapshot = Running(); c.Kind = EquipmentKind.Pump;
        var previous = c.Snapshot; var summary = c.StatusSummary;
        Assert.ThrowsAny<ArgumentException>(() => c.Snapshot = null!);
        Assert.ThrowsAny<ArgumentException>(() => c.Kind = (EquipmentKind)99);
        Assert.Throws<ArgumentOutOfRangeException>(() => c.Snapshot = Running(-1));
        Assert.Same(previous, c.Snapshot); Assert.Same(previous, Face(c).Snapshot);
        Assert.Equal(EquipmentKind.Pump, Face(c).Dial.Kind); Assert.Equal(summary, c.StatusSummary);
    }, width: 520, height: 800);

    [Theory]
    [InlineData(0)] [InlineData(1)] [InlineData(2)]
    public Task WrapperMatchesB1Face(int kind) => InWindow((w, host) =>
    {
        var c = Add(w, host); c.Kind = (EquipmentKind)kind; c.Title = "E-101"; c.Snapshot = Running();
        var reference = new EquipmentFace(); reference.Present(c.Title, c.Kind, c.Snapshot, true);
        host.Children.Add(reference); Layout(w); var face = Face(c);
        Assert.Equal(reference.Bounds.Size, face.Bounds.Size);
        Assert.Equal(reference.Dial.Bounds.Size, face.Dial.Bounds.Size);
        Assert.Equal(reference.Pilot.Bounds.Size, face.Pilot.Bounds.Size);
        Assert.Equal(reference.Pilot.LensColor, face.Pilot.LensColor);
        Assert.Equal(reference.State.Text, face.State.Text); Assert.Equal(reference.StateQuality.Text, face.StateQuality.Text);
        Assert.Equal(reference.Speed.Text, face.Speed.Text); Assert.Equal(reference.SpeedQuality.Text, face.SpeedQuality.Text);
        Assert.Equal(reference.Dial.Kind, face.Dial.Kind); Assert.Equal(reference.TitlePart.Text, face.TitlePart.Text);
    }, width: 520, height: 1000);

    [Fact]
    public Task PresentationChangesDoNotAlterObservationOrMetadata() => InWindow((w, host) =>
    {
        var c = Add(w, host); c.Snapshot = Running(0); var snapshot = c.Snapshot; var summary = c.StatusSummary;
        var changes = 0; c.PropertyChanged += (_, e) => { if (e.Property == EquipmentIndicator.StatusSummaryProperty) changes++; };
        c.Title = "P-101"; c.Kind = EquipmentKind.Pump; c.ShowSpeed = false; Layout(w);
        Assert.False(Face(c).SpeedGroup.IsVisible); Assert.False(Face(c).SpeedQualityGroup.IsVisible);
        Assert.Same(snapshot, c.Snapshot); Assert.Equal(summary, c.StatusSummary); Assert.Equal(0, changes);
        Assert.Equal(summary, AutomationProperties.GetHelpText(c)); Assert.Equal("P-101", AutomationProperties.GetName(c));
        c.ShowSpeed = true; Layout(w); Assert.True(Face(c).SpeedGroup.IsVisible); Assert.Contains("0 rpm", Face(c).Speed.Text);
    }, width: 520, height: 800);

    [Fact]
    public Task HostMetadataOverridesArePreservedAndRestored() => InWindow((w, host) =>
    {
        var c = Add(w, host); AutomationProperties.SetName(c, "HOST"); AutomationProperties.SetHelpText(c, "HOST HELP");
        c.Title = "F-101"; c.Snapshot = Fault();
        Assert.Equal("HOST", AutomationProperties.GetName(c)); Assert.Equal("HOST HELP", AutomationProperties.GetHelpText(c));
        c.ClearValue(AutomationProperties.NameProperty); c.ClearValue(AutomationProperties.HelpTextProperty);
        Assert.Equal("F-101", AutomationProperties.GetName(c)); Assert.Equal(c.StatusSummary, AutomationProperties.GetHelpText(c));
    }, width: 520, height: 800);

    [Fact]
    public Task TemplateReplacementReleasesOldFaceAndKeepsSummary() => InWindow((w, host) =>
    {
        var c = Add(w, host); c.Snapshot = Running(); var old = Face(c); var oldSnapshot = old.Snapshot;
        c.Template = new FuncControlTemplate<EquipmentIndicator>((_, _) => new Border()); Layout(w);
        Assert.Empty(c.GetVisualDescendants().OfType<EquipmentFace>());
        c.Snapshot = Fault(); Assert.Same(oldSnapshot, old.Snapshot);
        Assert.Equal(c.Snapshot.StatusSummary, c.StatusSummary);
        c.ClearValue(TemplatedControl.TemplateProperty); Layout(w);
        Assert.NotSame(old, Face(c)); Assert.Same(c.Snapshot, Face(c).Snapshot);
    }, width: 520, height: 800);

    [Fact]
    public Task NoClockRegistrationAcrossLifecycle() => InWindow((w, host) =>
    {
        var clock = SharedDispatcherClock.For(w.Dispatcher); var before = clock.ActiveCount;
        var c = Add(w, host); c.Snapshot = Running(); Assert.Equal(before, clock.ActiveCount);
        c.IsVisible = false; host.IsVisible = false; c.IsEnabled = false; c.Snapshot = Fault();
        Assert.Equal(before, clock.ActiveCount); Assert.Equal(c.Snapshot.StatusSummary, c.StatusSummary);
        host.Children.Remove(c); c.Snapshot = Running(0); Assert.Equal(before, clock.ActiveCount);
        host.IsVisible = true; c.IsVisible = true; host.Children.Add(c); Layout(w);
        Assert.Same(c.Snapshot, Face(c).Snapshot); Assert.Equal(before, clock.ActiveCount);
        Assert.False(c.Focusable); host.Children.Remove(c); Assert.Equal(before, clock.ActiveCount);
    }, width: 520, height: 800);

    [Fact]
    public Task ReentrantHostObservationSettlesOnLatestSnapshot() => InWindow((w, host) =>
    {
        var c = Add(w, host); var latest = Fault(); var replaced = false;
        c.PropertyChanged += (_, e) =>
        {
            if (e.Property == EquipmentIndicator.StatusSummaryProperty && !replaced)
            { replaced = true; c.Snapshot = latest; c.Title = "LATEST"; }
        };
        c.Snapshot = Running(); Assert.True(replaced); Assert.Same(latest, c.Snapshot);
        Assert.Same(latest, Face(c).Snapshot); Assert.Equal(latest.StatusSummary, c.StatusSummary);
        Assert.Equal(latest.StatusSummary, AutomationProperties.GetHelpText(c)); Assert.Equal("LATEST", AutomationProperties.GetName(c));
    }, width: 520, height: 800);

    private sealed class HostObservation : INotifyPropertyChanged
    {
        public EquipmentSnapshot Snapshot { get; private set; } = Running();
        public event PropertyChangedEventHandler? PropertyChanged;
        internal void Replace(EquipmentSnapshot snapshot)
        {
            Snapshot = snapshot; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Snapshot)));
        }
    }

    [Fact]
    public Task OneWayBindingUpdatesOnlyFromHost() => InWindow((w, host) =>
    {
        w.Styles.Add(new IndustrialControlsTheme()); var vm = new HostObservation(); var c = new EquipmentIndicator();
        using var binding = c.Bind(EquipmentIndicator.SnapshotProperty, new ReflectionBinding(nameof(vm.Snapshot)) { Source = vm });
        host.Children.Add(c); Layout(w); Assert.Same(vm.Snapshot, Face(c).Snapshot);
        c.ShowSpeed = false; c.Kind = EquipmentKind.Fan; c.IsEnabled = false;
        Assert.Same(vm.Snapshot, c.Snapshot);
        var next = Fault(); vm.Replace(next); Layout(w);
        Assert.Same(next, c.Snapshot); Assert.Same(next, Face(c).Snapshot);
        Assert.Equal(next.StatusSummary, c.StatusSummary);
    }, width: 520, height: 800);

    [Fact]
    public Task IndependentIndicatorsNeverShareFacesOrObservations() => InWindow((w, host) =>
    {
        var a = Add(w, host); var b = new EquipmentIndicator { Snapshot = Fault() }; host.Children.Add(b); Layout(w);
        a.Snapshot = Running(); Assert.NotSame(Face(a), Face(b)); Assert.NotSame(a.Snapshot, b.Snapshot);
        Assert.Equal(EquipmentState.Fault, Face(b).Snapshot.State); Assert.Equal(EquipmentState.Running, Face(a).Snapshot.State);
        host.Children.Remove(a); Assert.Equal(b.Snapshot.StatusSummary, b.StatusSummary);
    }, width: 520, height: 1000);
}
