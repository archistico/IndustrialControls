using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Demo;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M13C1CommandConfirmDemoTests
{
    [Fact]
    public Task CatalogUsesThreeLiveControlsAndDistinctStates() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var content = CommandConfirmDemo.CreateContent();
        host.Children.Add(content); window.UpdateLayout(); window.UpdateLayout();
        var controls = content.GetVisualDescendants().OfType<CommandConfirmButton>().ToArray();
        Assert.Equal(3, controls.Length);
        Assert.Equal(new[] { "READY", "BLOCKED", "UNAVAILABLE" }, controls.Select(c => c.StatusText));
        Assert.All(controls, c =>
        {
            var dial = Assert.Single(c.GetVisualDescendants().OfType<LedMatrixDial>(), d => d.Name == "PART_Status");
            Assert.True(dial.IsEffectivelyVisible);
            var layout = LedMatrixLayout.CreateStandard(dial.Text.Length, dial.CharacterSpacing, dial.Bounds.Width, dial.Bounds.Height);
            Assert.Equal(dial.Text.Length, layout.Cells); Assert.False(layout.IsTruncated);
            Assert.Equal(LedMatrixLayout.NominalPitch, layout.Pitch);
        });
        Assert.True(controls[0].CanArm);
        Assert.False(controls[1].CanArm); Assert.False(controls[2].CanArm);
        Assert.All(controls, c => Assert.False(c.CanExecuteConfirmation));
    }, width: 1100, height: 800);

    [Fact]
    public Task RequestReceiptDoesNotChangeObservedFeedback() => InWindow((window, host) =>
    {
        var (control, model) = Create(window, host);
        Assert.True(Part(control, "PART_Arm").TryInvoke());
        Assert.Equal(0, model.Received); Assert.False(model.ObservedRunning);
        Assert.True(Part(control, "PART_Execute").TryInvoke());
        Assert.Equal(1, model.Received); Assert.Equal("PUMP A", model.LastRequest);
        Assert.False(model.ObservedRunning);
        model.ObservedRunning = true;
        Assert.Equal("INDEPENDENT FEEDBACK: RUNNING", model.FeedbackText);
        Assert.Equal(1, model.Received);
        Assert.False(Part(control, "PART_Execute").TryInvoke());
    }, width: 600, height: 600);

    [Fact]
    public Task BoundHostAuthorizationAndInterlockInvalidateConfirmation() => InWindow((window, host) =>
    {
        var (control, model) = Create(window, host);
        Assert.True(Part(control, "PART_Arm").TryInvoke());
        model.IsAuthorized = false; window.UpdateLayout();
        Assert.Equal("UNAVAILABLE", control.StatusText); Assert.False(control.CanExecuteConfirmation);
        model.IsAuthorized = true; window.UpdateLayout();
        Assert.Equal("READY", control.StatusText);
        Assert.True(Part(control, "PART_Arm").TryInvoke());
        model.IsInterlocked = true; window.UpdateLayout();
        Assert.Equal("BLOCKED", control.StatusText); Assert.Equal(model.Reason, control.InterlockReason);
        Assert.False(control.CanExecuteConfirmation); Assert.Equal(0, model.Received);
    }, width: 600, height: 600);

    [Fact]
    public Task ParameterAndCanExecuteChangesRequireNewConfirmation() => InWindow((window, host) =>
    {
        var (control, model) = Create(window, host);
        Assert.True(Part(control, "PART_Arm").TryInvoke());
        model.Target = "PUMP B"; window.UpdateLayout();
        Assert.Equal("PUMP B", control.CommandParameter); Assert.Equal("READY", control.StatusText);
        Assert.False(Part(control, "PART_Execute").TryInvoke());
        Assert.True(Part(control, "PART_Arm").TryInvoke());
        model.IsAllowed = false; window.UpdateLayout();
        Assert.Equal("UNAVAILABLE", control.StatusText);
        model.IsAllowed = true; window.UpdateLayout();
        Assert.Equal("READY", control.StatusText);
        Assert.True(Part(control, "PART_Arm").TryInvoke());
        Assert.True(Part(control, "PART_Execute").TryInvoke());
        Assert.Equal(1, model.Received); Assert.Equal("PUMP B", model.LastRequest);
    }, width: 600, height: 600);

    [Fact]
    public Task ActionNamesAndHostOverrideRemainDistinct() => InWindow((window, host) =>
    {
        var (control, _) = Create(window, host);
        Assert.Equal("PUMP START REQUEST", AutomationProperties.GetName(control));
        Assert.Equal("PUMP START REQUEST — ARM", AutomationProperties.GetName(Part(control, "PART_Arm")));
        Assert.Equal("PUMP START REQUEST — EXECUTE", AutomationProperties.GetName(Part(control, "PART_Execute")));
        var cancel = Assert.Single(control.GetVisualDescendants().OfType<Button>(), b => b.Name == "PART_Cancel");
        Assert.Equal("PUMP START REQUEST — CANCEL", AutomationProperties.GetName(cancel));
        AutomationProperties.SetName(control, "Host-defined group name");
        control.Title = "NEW REQUEST";
        Assert.Equal("Host-defined group name", AutomationProperties.GetName(control));
        Assert.Equal("NEW REQUEST — ARM", AutomationProperties.GetName(Part(control, "PART_Arm")));
    }, width: 600, height: 600);

    private static (CommandConfirmButton, CommandConfirmDemoHost) Create(Window window, StackPanel host)
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var model = new CommandConfirmDemoHost(authorized: true);
        var control = CommandConfirmDemo.CreateControl(model, "PUMP START REQUEST");
        host.Children.Add(control); window.UpdateLayout(); window.UpdateLayout();
        Assert.Equal(CommandConfirmState.Ready, control.State);
        return (control, model);
    }

    private static IlluminatedPushButton Part(CommandConfirmButton control, string name) =>
        Assert.Single(control.GetVisualDescendants().OfType<IlluminatedPushButton>(), b => b.Name == name);
}
