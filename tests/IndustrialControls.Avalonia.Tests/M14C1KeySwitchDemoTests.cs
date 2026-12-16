using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Demo;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M14C1KeySwitchDemoTests
{
    [Fact]
    public Task CatalogShowsLiveExamplesAndCompleteMatrices() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var content = KeySwitchDemo.CreateContent(); host.Children.Add(content); Layout(window);
        var controls = content.GetVisualDescendants().OfType<KeySwitch>().ToArray();
        Assert.Equal(3, controls.Length);
        Assert.Equal(new[] { "READY", "BLOCKED", "KEY OUT" }, controls.Select(c => c.StatusText));
        Assert.Equal(new[] { 3, 2, 3 }, controls.Select(c => c.Configuration!.Positions.Count));
        Assert.Equal(new[] { "LOCAL", "REMOTE", "LOCAL" }, controls.Select(c => c.SelectedLabel));
        Assert.True(controls[0].CanRemoveKey); Assert.False(controls[1].CanRemoveKey); Assert.False(controls[2].CanRemoveKey);
        foreach (var control in controls)
            foreach (var name in new[] { "PART_Position", "PART_Status" })
            {
                var dial = Part<LedMatrixDial>(control, name);
                Assert.True(dial.IsEffectivelyVisible); Assert.Equal(LedMatrixSize.Font7x9, dial.MatrixSize);
                var layout = LedMatrixLayout.CreateStandard(dial.Text.Length, dial.CharacterSpacing, dial.Bounds.Width, dial.Bounds.Height);
                Assert.Equal(dial.Text.Length, layout.Cells); Assert.False(layout.IsTruncated); Assert.Equal(3.2, layout.Pitch);
            }
    }, width: 1200, height: 900);

    [Fact]
    public Task SelectionWaitsForExplicitHostApplication() => InWindow((window, host) =>
    {
        var (control, model) = Create(window, host);
        Click(window, Part<TextBlock>(control, "PART_Right"));
        Assert.Equal(1, model.Received); Assert.Equal((int?)2, model.Pending!.Destination);
        Assert.Equal(KeySwitchDemo.Good(), model.Observation); Assert.Equal("LOCAL", control.SelectedLabel);
        Assert.Equal(0, control.AvailablePositionsMask); Assert.False(control.CanRemoveKey);
        Click(window, Part<TextBlock>(control, "PART_Middle")); Assert.Equal(1, model.Received);
        Assert.True(model.ApplyPending()); Layout(window);
        Assert.Null(model.Pending); Assert.Equal("REMOTE", control.SelectedLabel); Assert.Equal(1, model.Received);
        Assert.False(control.CanRemoveKey);
    }, width: 650, height: 600);

    [Fact]
    public Task RejectionDoesNotChangeObservationAndRestoresAvailability() => InWindow((window, host) =>
    {
        var (control, model) = Create(window, host);
        Click(window, Part<TextBlock>(control, "PART_Middle"));
        Assert.NotNull(model.Pending); model.RejectPending(); Layout(window);
        Assert.Null(model.Pending); Assert.Equal(KeySwitchDemo.Good(), control.Observation);
        Assert.Equal(6, control.AvailablePositionsMask); Assert.True(control.CanRemoveKey);
        Assert.False(model.ApplyPending()); Assert.Equal(1, model.Received);
    }, width: 650, height: 600);

    [Fact]
    public Task RemovalWaitsForHostAndRequiresIndependentInsertion() => InWindow((window, host) =>
    {
        var (control, model) = Create(window, host);
        Click(window, Part<Button>(control, "PART_Remove"));
        Assert.Equal(KeySwitchRequestKind.RemoveKey, model.Pending!.Kind); Assert.Null(model.Pending.Destination);
        Assert.Equal(KeyPresence.Inserted, control.Observation.Presence);
        Assert.True(model.ApplyPending()); Layout(window);
        Assert.Equal(KeyPresence.Absent, control.Observation.Presence); Assert.Equal("KEY OUT", control.StatusText);
        Assert.False(control.CanRemoveKey); Assert.Equal(0, control.AvailablePositionsMask);
        model.Observation = model.Observation with { Presence = KeyPresence.Inserted }; Layout(window);
        Assert.True(control.CanRemoveKey); Assert.Equal(1, model.Received);
    }, width: 650, height: 600);

    [Fact]
    public Task HostChangesInvalidatePendingAndBindIndependentGates() => InWindow((window, host) =>
    {
        var (control, model) = Create(window, host);
        Click(window, Part<TextBlock>(control, "PART_Middle")); Assert.NotNull(model.Pending);
        model.IsInterlocked = true; Layout(window); Assert.Equal("BLOCKED", control.StatusText); Assert.Null(model.Pending);
        model.IsInterlocked = false; model.IsAuthorized = false; Layout(window); Assert.Equal("NO AUTH", control.StatusText);
        model.IsAuthorized = true; model.IsAllowed = false; Layout(window); Assert.Equal("UNAVAILABLE", control.StatusText);
        model.IsAllowed = true; model.AllowedPositionsMask = 4; model.IsKeyRemovalAuthorized = false; Layout(window);
        Assert.Equal(4, control.AvailablePositionsMask); Assert.False(control.CanRemoveKey); Assert.False(model.ApplyPending());
        model.Observation = model.Observation with { KeyQuality = SignalQuality.Unavailable }; Layout(window);
        Assert.Equal("KEY UNKNOWN", control.StatusText); Assert.Equal(0, control.AvailablePositionsMask); Assert.Equal(1, model.Received);
    }, width: 650, height: 600);

    [Fact]
    public Task MetadataDescribesObservedModeAndSeparateRemoval() => InWindow((window, host) =>
    {
        var (control, model) = Create(window, host);
        Assert.Equal("MODE SELECT", AutomationProperties.GetName(control));
        Assert.Equal("MODE SELECT — REMOVE KEY", AutomationProperties.GetName(Part<Button>(control, "PART_Remove")));
        Assert.Equal("LOCAL; READY", AutomationProperties.GetHelpText(control));
        AutomationProperties.SetName(control, "Host name"); model.Observation = KeySwitchDemo.Good(2); Layout(window);
        Assert.Equal("Host name", AutomationProperties.GetName(control)); Assert.Equal("REMOTE; READY", AutomationProperties.GetHelpText(control));
        Assert.Equal(0, model.Received);
    }, width: 650, height: 600);

    private static (KeySwitch, KeySwitchDemoHost) Create(Window window, StackPanel host)
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var model = new KeySwitchDemoHost(KeySwitchDemo.Three, KeySwitchDemo.Good());
        var control = KeySwitchDemo.CreateControl(model, "MODE SELECT"); host.Children.Add(control); Layout(window);
        Assert.Equal("READY", control.StatusText); return (control, model);
    }
    private static void Layout(Window window) { window.UpdateLayout(); window.UpdateLayout(); }
    private static void Click(Window window, Control part)
    {
        var point = part.TranslatePoint(new Point(part.Bounds.Width / 2, part.Bounds.Height / 2), window)!.Value;
        window.MouseDown(point, MouseButton.Left, RawInputModifiers.None); window.MouseUp(point, MouseButton.Left, RawInputModifiers.None); Layout(window);
    }
    private static T Part<T>(Control control, string name) where T : Control => Assert.Single(control.GetVisualDescendants().OfType<T>(), p => p.Name == name);
}
