using System.Windows.Input;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Threading;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12B5BistableSwitchTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(false, null)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    [InlineData(true, null)]
    public Task StateAndDialDistinguishUnknown(bool rocker, bool? initial) => InWindow((window, host) =>
    {
        var control = Prepare(window, host, rocker);
        var bounds = control.Bounds;
        foreach (var state in new bool?[] { initial, null, true, false })
        {
            control.IsChecked = state;
            window.UpdateLayout();
            var expected = state is null ? "UNKNOWN" : state == true ? "ON" : "OFF";
            if (control is IndustrialToggleSwitch toggle)
            {
                var dial = Assert.Single(toggle.GetVisualDescendants().OfType<ToggleSwitchDial>());
                Assert.Equal(expected, toggle.StateText);
                Assert.Equal(state is null, toggle.IsIndeterminate);
                Assert.Equal(state == true, toggle.IsOn);
                Assert.Equal(state is null, dial.IsIndeterminate);
                Assert.Equal(state == true, dial.IsOn);
            }
            else
            {
                var rock = Assert.IsType<IndustrialRockerSwitch>(control);
                var dial = Assert.Single(rock.GetVisualDescendants().OfType<RockerSwitchDial>());
                Assert.Equal(expected, rock.StateText);
                Assert.Equal(state is null, rock.IsIndeterminate);
                Assert.Equal(state == true, rock.IsOn);
                Assert.Equal(state is null, dial.IsIndeterminate);
                Assert.Equal(state == true, dial.IsOn);
            }
            Assert.Contains("State " + expected, AutomationProperties.GetHelpText(control) ?? string.Empty);
            Assert.Equal(bounds, control.Bounds);
        }
    }, 420, 400);

    [Theory]
    [InlineData(false, false, false, true)]
    [InlineData(false, false, true, false)]
    [InlineData(false, false, null, false)]
    [InlineData(false, true, false, true)]
    [InlineData(false, true, true, null)]
    [InlineData(false, true, null, false)]
    [InlineData(true, false, false, true)]
    [InlineData(true, false, true, false)]
    [InlineData(true, false, null, false)]
    [InlineData(true, true, false, true)]
    [InlineData(true, true, true, null)]
    [InlineData(true, true, null, false)]
    public void TryToggleUsesNativeCycleAndInvokesCommandOnce(bool rocker, bool threeState, bool? initial, bool? expected)
    {
        var control = Create(rocker);
        control.IsThreeState = threeState;
        control.IsChecked = initial;
        var command = new RecordingCommand();
        var parameter = new object();
        control.CommandParameter = parameter;
        control.Command = command;
        int clicks = 0;
        control.Click += (_, _) => { clicks++; Assert.Equal(expected, control.IsChecked); };
        Assert.True(TryToggle(control));
        Assert.Equal(expected, control.IsChecked);
        Assert.Equal(1, clicks);
        Assert.Equal(1, command.Executions);
        Assert.Same(parameter, command.LastParameter);
    }

    [Theory]
    [InlineData(false, "interlock")]
    [InlineData(false, "disabled")]
    [InlineData(false, "command")]
    [InlineData(true, "interlock")]
    [InlineData(true, "disabled")]
    [InlineData(true, "command")]
    public void RejectedRequestDoesNotChangeStateOrRaiseEvents(bool rocker, string blocker)
    {
        var control = Create(rocker);
        control.IsChecked = null;
        var command = new RecordingCommand { Allowed = blocker != "command" };
        control.Command = command;
        SetInterlock(control, blocker == "interlock");
        control.IsEnabled = blocker != "disabled";
        int clicks = 0;
        control.Click += (_, _) => clicks++;
        Assert.False(TryToggle(control));
        Assert.Null(control.IsChecked);
        Assert.Equal(0, clicks);
        Assert.Equal(0, command.Executions);
        control.IsChecked = true; // host updates still allowed
        Assert.True(control.IsChecked);
        Assert.Equal(0, clicks);
        Assert.Equal(0, command.Executions);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void HandledClickKeepsNativeCommandSuppression(bool rocker)
    {
        var control = Create(rocker);
        var command = new RecordingCommand();
        control.Command = command;
        int clicks = 0;
        control.Click += (_, e) => { clicks++; e.Handled = true; };
        Assert.True(TryToggle(control));
        Assert.True(control.IsChecked);
        Assert.Equal(1, clicks);
        Assert.Equal(0, command.Executions);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public Task AutomationUsesSameGuardAndCycle(bool rocker, bool interlocked) => InWindow((window, host) =>
    {
        var control = Prepare(window, host, rocker);
        control.IsChecked = null;
        SetInterlock(control, interlocked);
        var command = new RecordingCommand();
        control.Command = command;
        int clicks = 0;
        control.Click += (_, _) => clicks++;
        // Both public controls inherit this exact Avalonia peer factory.
        IToggleProvider peer = new ToggleButtonAutomationPeer(control);
        Assert.Equal(ToggleState.Indeterminate, peer.ToggleState);
        peer.Toggle();
        Assert.Equal(interlocked ? (bool?)null : false, control.IsChecked);
        Assert.Equal(interlocked ? 0 : 1, clicks);
        Assert.Equal(interlocked ? 0 : 1, command.Executions);
        Assert.Equal(interlocked ? ToggleState.Indeterminate : ToggleState.Off, peer.ToggleState);
    }, 420, 400);

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public Task BindingAndHostUpdatesDoNotExecuteCommand(bool rocker) => InWindow((window, host) =>
    {
        var control = Prepare(window, host, rocker);
        var source = new ToggleButton { IsChecked = null };
        var command = new RecordingCommand();
        control.Command = command;
        using var binding = control.Bind(ToggleButton.IsCheckedProperty,
            new ReflectionBinding(nameof(ToggleButton.IsChecked)) { Source = source, Mode = BindingMode.TwoWay });
        Dispatcher.UIThread.RunJobs();
        Assert.Null(control.IsChecked);
        Assert.Equal(0, command.Executions);
        Assert.True(TryToggle(control));
        Dispatcher.UIThread.RunJobs();
        Assert.False(source.IsChecked);
        Assert.Equal(1, command.Executions);
        source.IsChecked = true;
        Dispatcher.UIThread.RunJobs();
        Assert.True(control.IsChecked);
        Assert.Equal(1, command.Executions);
    }, 420, 400);

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public Task PointerKeyboardAndApiShareTheCommandPath(bool rocker) => InWindow((window, host) =>
    {
        var control = Prepare(window, host, rocker);
        control.IsChecked = null;
        var command = new RecordingCommand();
        control.Command = command;
        int clicks = 0;
        control.Click += (_, _) => clicks++;
        window.MouseDown(new Point(20, 20), MouseButton.Left, RawInputModifiers.None);
        window.MouseUp(new Point(20, 20), MouseButton.Left, RawInputModifiers.None);
        Assert.False(control.IsChecked);
        Assert.Equal(1, command.Executions);
        Assert.True(control.Focus());
        window.KeyPressQwerty(PhysicalKey.Space, RawInputModifiers.None);
        window.KeyReleaseQwerty(PhysicalKey.Space, RawInputModifiers.None);
        Assert.True(control.IsChecked);
        Assert.Equal(2, command.Executions);
        Assert.True(TryToggle(control));
        Assert.False(control.IsChecked);
        Assert.Equal(3, command.Executions);
        Assert.Equal(3, clicks);
    }, 420, 400);

    private static ToggleButton Create(bool rocker) => rocker ? new IndustrialRockerSwitch() : new IndustrialToggleSwitch();
    private static ToggleButton Prepare(Window window, StackPanel host, bool rocker)
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var control = Create(rocker);
        control.HorizontalAlignment = HorizontalAlignment.Left;
        host.Children.Add(control);
        window.UpdateLayout();
        return control;
    }
    private static bool TryToggle(ToggleButton control) => control is IndustrialToggleSwitch toggle
        ? toggle.TryToggle() : ((IndustrialRockerSwitch)control).TryToggle();
    private static void SetInterlock(ToggleButton control, bool value)
    {
        if (control is IndustrialToggleSwitch toggle) toggle.IsInterlocked = value;
        else ((IndustrialRockerSwitch)control).IsInterlocked = value;
    }
    private sealed class RecordingCommand : ICommand
    {
        public bool Allowed { get; init; } = true;
        public int Executions { get; private set; }
        public object? LastParameter { get; private set; }
        public event EventHandler? CanExecuteChanged { add { } remove { } }
        public bool CanExecute(object? parameter) => Allowed;
        public void Execute(object? parameter) { Executions++; LastParameter = parameter; }
    }
}
