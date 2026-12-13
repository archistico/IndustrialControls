using System.Reflection;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

// The headless session installs an Avalonia application and dispatcher.
[CollectionDefinition(nameof(OperatorAndLifecycleTests), DisableParallelization = true)]
public sealed class HeadlessCollection;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class OperatorAndLifecycleTests
{
    internal static Task InWindow(Action<Window, StackPanel> test, double width = 400, double height = 300)
    {
        var session = HeadlessUnitTestSession.GetOrStartForAssembly(typeof(OperatorAndLifecycleTests).Assembly);
        return session.Dispatch(() =>
        {
            var host = new StackPanel();
            var window = new Window { Content = host, Width = width, Height = height };
            try
            {
                window.Show();
                test(window, host);
            }
            finally
            {
                window.Close();
            }
        }, TestContext.Current.CancellationToken);
    }

    [Fact]
    public Task OnlyTheInitiatingKeyCanReleaseTheSwitch() => InWindow((window, host) =>
    {
        var spring = new SpringReturnSwitch();
        var other = new Button();
        host.Children.Add(spring);
        host.Children.Add(other);
        window.UpdateLayout();
        Assert.True(spring.Focus());
        window.KeyPressQwerty(PhysicalKey.ArrowLeft, RawInputModifiers.None);
        Assert.Equal(SpringReturnPosition.Left, spring.Position);
        window.KeyPressQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
        window.KeyReleaseQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
        Assert.Equal(SpringReturnPosition.Left, spring.Position);
        window.KeyReleaseQwerty(PhysicalKey.ArrowLeft, RawInputModifiers.None);
        Assert.Equal(SpringReturnPosition.Center, spring.Position);
        window.KeyPressQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
        Assert.Equal(SpringReturnPosition.Right, spring.Position);
        Assert.True(other.Focus());
        Assert.Equal(SpringReturnPosition.Center, spring.Position);
        window.KeyReleaseQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
        Assert.Equal(SpringReturnPosition.Center, spring.Position);
    });

    [Fact]
    public Task PointerHoldEndsOnFocusLossAndIgnoresUnrelatedKeys() => InWindow((window, host) =>
    {
        var spring = new SpringReturnSwitch
        {
            Height = 80,
            Template = new FuncControlTemplate<SpringReturnSwitch>((_, _) => new Border { Background = Brushes.Transparent })
        };
        var other = new Button();
        host.Children.AddRange([spring, other]);
        window.UpdateLayout();
        var point = new Point(20, 40);
        window.MouseDown(point, MouseButton.Left, RawInputModifiers.None);
        Assert.Equal(SpringReturnPosition.Left, spring.Position);
        window.KeyPressQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
        window.KeyReleaseQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
        Assert.Equal(SpringReturnPosition.Left, spring.Position);
        Assert.True(other.Focus());
        Assert.Equal(SpringReturnPosition.Center, spring.Position);
        window.MouseUp(point, MouseButton.Left, RawInputModifiers.None);
        Assert.Equal(SpringReturnPosition.Center, spring.Position);
    });

    [Fact]
    public void DisabledControlRejectsCommandsBeforeAttachment()
    {
        var button = new IlluminatedPushButton { IsEnabled = false };
        Assert.False(button.TryInvoke());
        var toggle = new IndustrialToggleSwitch { IsEnabled = false };
        Assert.False(toggle.TryToggle());
        var rocker = new IndustrialRockerSwitch { IsEnabled = false };
        Assert.False(rocker.TryToggle());
        var knob = new RotaryKnob { IsEnabled = false };
        Assert.False(knob.Increase());
        var selector = new SelectorSwitch { IsEnabled = false };
        Assert.False(selector.SelectNext());
        var spring = new SpringReturnSwitch { IsEnabled = false };
        Assert.False(spring.PressRight());
    }

    [Fact]
    public void CommandCannotBeInvokedBeforeAttachmentWhenCanExecuteIsFalse()
    {
        var command = new TestCommand();
        var button = new IlluminatedPushButton { Command = command, ActionMode = IlluminatedPushButtonMode.Toggle };
        Assert.False(button.TryInvoke());
        Assert.False(button.IsLatched);
        Assert.False(new IndustrialToggleSwitch { Command = command }.TryToggle());
        Assert.False(new IndustrialRockerSwitch { Command = command }.TryToggle());
        Assert.Equal(0, command.Executions);
    }

    [Fact]
    public Task HeldSwitchCentersOnDisableOrRemoval() => InWindow((_, host) =>
    {
        var spring = new SpringReturnSwitch();
        host.Children.Add(spring);
        Assert.True(spring.PressRight());
        host.IsEnabled = false;
        Assert.Equal(SpringReturnPosition.Center, spring.Position);
        host.IsEnabled = true;
        Assert.True(spring.PressLeft());
        host.Children.Remove(spring);
        Assert.Equal(SpringReturnPosition.Center, spring.Position);
    });

    [Fact]
    public Task DisabledParentBlocksOperatorMethodsButAllowsHostUpdates() => InWindow((_, host) =>
    {
        var button = new IlluminatedPushButton { ActionMode = IlluminatedPushButtonMode.Toggle };
        int clicks = 0;
        button.Click += (_, _) => clicks++;
        var toggle = new IndustrialToggleSwitch();
        var rocker = new IndustrialRockerSwitch();
        var knob = new RotaryKnob();
        var selector = new SelectorSwitch();
        var spring = new SpringReturnSwitch();
        host.Children.AddRange([button, toggle, rocker, knob, selector, spring]);
        host.IsEnabled = false;
        Assert.False(button.CanInvoke);
        Assert.False(button.TryInvoke());
        Assert.False(button.IsLatched);
        Assert.Equal(0, clicks);
        Assert.False(toggle.TryToggle());
        Assert.False(toggle.IsOn);
        Assert.False(rocker.TryToggle());
        Assert.False(rocker.IsOn);
        Assert.False(knob.TrySetValue(10));
        Assert.Equal(0, knob.Value);
        Assert.False(selector.Select(1));
        Assert.Equal(0, selector.Position);
        Assert.False(spring.PressLeft());
        Assert.False(spring.PressRight());
        Assert.Equal(SpringReturnPosition.Center, spring.Position);
        Assert.All(new[] { button.StatusText, toggle.StatusText, rocker.StatusText,
            knob.StatusText, selector.StatusText, spring.StatusText }, s => Assert.Equal("DISABLED", s));

        knob.Value = 42;
        selector.Position = 1;
        Assert.Equal(42, knob.Value);
        Assert.Equal(1, selector.Position);
        host.IsEnabled = true;
        Assert.True(button.CanInvoke);
        Assert.True(button.TryInvoke());
        Assert.True(button.IsLatched);
        Assert.Equal(1, clicks);
        Assert.True(toggle.TryToggle());
        Assert.True(rocker.TryToggle());
        Assert.True(knob.Increase());
        Assert.True(selector.SelectPrevious());
        Assert.True(spring.PressRight());
    });

    [Fact]
    public Task CommandAvailabilityControlsInvocationAndLatch() => InWindow((_, host) =>
    {
        var command = new TestCommand();
        var button = new IlluminatedPushButton { ActionMode = IlluminatedPushButtonMode.Toggle, Command = command };
        var toggle = new IndustrialToggleSwitch { Command = command };
        host.Children.AddRange([button, toggle]);
        Assert.False(button.CanInvoke);
        Assert.False(button.TryInvoke());
        Assert.False(button.IsLatched);
        Assert.False(toggle.TryToggle());
        Assert.Equal(0, command.Executions);
        command.Enable();
        Assert.True(button.CanInvoke);
        Assert.True(button.TryInvoke());
        Assert.True(button.IsLatched);
        Assert.Equal(1, command.Executions);
    });

    [Fact]
    public Task TimersFollowVisualAttachmentAndRequestedState() => InWindow((window, host) =>
    {
        var marquee = new LedMarqueeDisplay { Text = "RUN" };
        var lamp = new IndustrialLamp { State = IndustrialLampState.BlinkingFast, IsOn = true };
        var alarm = new BacklitAlarmIndicator { IsConditionActive = true };
        var annunciator = new AlarmAnnunciator { IsActive = true };
        Control[] controls = [marquee, lamp, alarm, annunciator];
        var timers = controls.Select(c => Assert.Single(c.GetType()
            .GetFields(BindingFlags.Instance | BindingFlags.NonPublic)
            .Select(f => f.GetValue(c)).OfType<DispatcherTimer>())).ToArray();
        Assert.All(timers, t => Assert.False(t.IsEnabled));
        host.Children.AddRange(controls);
        window.UpdateLayout();
        Assert.All(timers, t => Assert.True(t.IsEnabled));
        host.Children.Clear();
        marquee.IsRunning = false;
        marquee.IsRunning = true;
        lamp.State = IndustrialLampState.BlinkingSlow;
        Assert.True(alarm.ShouldFlash);
        Assert.True(annunciator.ShouldFlash);
        Assert.All(timers, t => Assert.False(t.IsEnabled));
        host.Children.AddRange(controls);
        Assert.All(timers, t => Assert.True(t.IsEnabled));
        marquee.IsRunning = false;
        lamp.State = default;
        alarm.Acknowledge();
        annunciator.Acknowledge();
        Assert.All(timers, t => Assert.False(t.IsEnabled));
        marquee.IsRunning = true;
        Assert.True(timers[0].IsEnabled);
        window.Close();
        Assert.All(timers, t => Assert.False(t.IsEnabled));
    });

    private sealed class TestCommand : ICommand
    {
        private bool _enabled;
        public int Executions { get; private set; }
        public event EventHandler? CanExecuteChanged;
        public bool CanExecute(object? parameter) => _enabled;
        public void Execute(object? parameter) => Executions++;
        public void Enable()
        {
            _enabled = true;
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
