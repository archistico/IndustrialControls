using System.Windows.Input;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M13B2CommandConfirmButtonTests
{
    [Fact]
    public Task DefaultDeniedAndDetachedHasNoSubscription() => InWindow((window, host) =>
    {
        var command = new RequestCommand();
        var control = new CommandConfirmButton { Command = command };
        Assert.False(control.IsAuthorized);
        Assert.Equal(CommandConfirmState.Unavailable, control.State);
        Assert.Equal(0, command.Subscribers);
        window.Styles.Add(new IndustrialControlsTheme());
        host.Children.Add(control); window.UpdateLayout();
        Assert.Equal(1, command.Subscribers);
        Assert.False(Arm(control).TryInvoke());
        Assert.False(Execute(control).TryInvoke());
        Assert.Equal(0, command.Invocations);
        host.Children.Remove(control);
        Assert.Equal(0, command.Subscribers);
        Assert.Equal(CommandConfirmState.Unavailable, control.State);
    }, width: 600, height: 600);

    [Fact]
    public Task NativeClicksRequireTwoSeparateActionsAndConsumeOnce() => InWindow((window, host) =>
    {
        var (control, command) = Create(window, host);
        Assert.False(Execute(control).TryInvoke());
        Click(window, Arm(control));
        AssertArmed(control); Assert.Equal(0, command.Invocations);
        Assert.False(Arm(control).TryInvoke());
        Click(window, Execute(control));
        Assert.Equal(1, command.Invocations);
        Assert.Same(control.CommandParameter, command.LastParameter);
        Assert.Equal(CommandConfirmState.Ready, control.State);
        Assert.False(Execute(control).TryInvoke());
        Assert.Equal(1, command.Invocations);
    }, width: 600, height: 600);

    [Theory]
    [InlineData("authorization")]
    [InlineData("interlock")]
    [InlineData("command")]
    [InlineData("parameter")]
    [InlineData("title")]
    [InlineData("timeout")]
    [InlineData("can-execute")]
    [InlineData("ancestor-hide")]
    [InlineData("ancestor-disable")]
    public Task ChangesInvalidateAnExistingConfirmation(string change) => InWindow((window, host) =>
    {
        var (control, command) = Create(window, host);
        Assert.True(Arm(control).TryInvoke()); AssertArmed(control);
        switch (change)
        {
            case "authorization": control.IsAuthorized = false; control.IsAuthorized = true; break;
            case "interlock": control.IsInterlocked = true; Assert.Equal("BLOCKED", control.StatusText); control.IsInterlocked = false; break;
            case "command": control.Command = new RequestCommand(); Assert.Equal(0, command.Subscribers); control.Command = command; break;
            case "parameter": control.CommandParameter = new object(); break;
            case "title": control.Title = "NEW REQUEST"; break;
            case "timeout": control.ConfirmationTimeout = TimeSpan.FromSeconds(3); break;
            case "can-execute": command.Allowed = false; command.Notify(); command.Allowed = true; command.Notify(); break;
            case "ancestor-hide": host.IsVisible = false; host.IsVisible = true; break;
            case "ancestor-disable": host.IsEnabled = false; host.IsEnabled = true; break;
        }
        window.UpdateLayout();
        Assert.Equal(CommandConfirmState.Ready, control.State);
        Assert.False(Execute(control).TryInvoke()); Assert.Equal(0, command.Invocations);
    }, width: 600, height: 600);

    [Fact]
    public Task FocusCanMoveInsideButOutsideCancels() => InWindow((window, host) =>
    {
        var (control, command) = Create(window, host);
        var outside = new Button { Content = "Outside" }; host.Children.Add(outside); window.UpdateLayout();
        Assert.True(Arm(control).TryInvoke()); AssertArmed(control);
        Assert.True(control.IsFocused); Assert.False(Execute(control).IsFocused);
        Assert.True(Execute(control).Focus()); AssertArmed(control);
        Assert.True(Cancel(control).Focus()); AssertArmed(control);
        Assert.True(outside.Focus());
        Assert.Equal(CommandConfirmState.Ready, control.State); Assert.Equal(0, command.Invocations);
    }, width: 600, height: 650);

    [Fact]
    public Task KeyboardRepeatCannotCompleteBothActions() => InWindow((window, host) =>
    {
        var (control, command) = Create(window, host);
        Assert.True(Arm(control).Focus());
        window.KeyPressQwerty(PhysicalKey.Space, RawInputModifiers.None);
        window.KeyPressQwerty(PhysicalKey.Space, RawInputModifiers.None);
        Assert.Equal(CommandConfirmState.Ready, control.State);
        window.KeyReleaseQwerty(PhysicalKey.Space, RawInputModifiers.None);
        AssertArmed(control); Assert.Equal(0, command.Invocations);
        // ARM moves focus to the group, not to EXECUTE.
        window.KeyPressQwerty(PhysicalKey.Space, RawInputModifiers.None);
        window.KeyReleaseQwerty(PhysicalKey.Space, RawInputModifiers.None);
        AssertArmed(control); Assert.Equal(0, command.Invocations);
        Assert.True(Execute(control).Focus());
        window.KeyPressQwerty(PhysicalKey.Space, RawInputModifiers.None);
        window.KeyPressQwerty(PhysicalKey.Space, RawInputModifiers.None);
        Assert.Equal(0, command.Invocations);
        window.KeyReleaseQwerty(PhysicalKey.Space, RawInputModifiers.None);
        Assert.Equal(1, command.Invocations);
        Assert.Equal(CommandConfirmState.Ready, control.State);
    }, width: 600, height: 600);

    [Fact]
    public Task EscapeCancelButtonAndPublicCancellationNeverDispatch() => InWindow((window, host) =>
    {
        var (control, command) = Create(window, host);
        Assert.True(Arm(control).TryInvoke()); AssertArmed(control);
        window.KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None);
        window.KeyReleaseQwerty(PhysicalKey.Escape, RawInputModifiers.None);
        Assert.Equal(CommandConfirmState.Ready, control.State);
        Assert.True(Arm(control).TryInvoke()); AssertArmed(control);
        Click(window, Cancel(control)); Assert.Equal(CommandConfirmState.Ready, control.State);
        Assert.True(Arm(control).TryInvoke()); AssertArmed(control);
        control.CancelConfirmation(); control.CancelConfirmation();
        Assert.Equal(CommandConfirmState.Ready, control.State); Assert.Equal(0, command.Invocations);
    }, width: 600, height: 600);

    [Fact]
    public Task AbnormalCaptureLossCancelsButNormalReleaseDoesNot() => InWindow((window, host) =>
    {
        var (control, command) = Create(window, host);
        Click(window, Arm(control)); AssertArmed(control);
        IPointer? pointer = null;
        window.AddHandler(InputElement.PointerPressedEvent, (_, e) => pointer = e.Pointer, RoutingStrategies.Tunnel);
        var p = Center(Execute(control), window);
        window.MouseDown(p, MouseButton.Left, RawInputModifiers.None);
        Assert.NotNull(pointer);
        pointer!.Capture(null);
        Assert.Equal(CommandConfirmState.Ready, control.State);
        window.MouseUp(p, MouseButton.Left, RawInputModifiers.None);
        Assert.Equal(0, command.Invocations);
    }, width: 600, height: 600);

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public Task DeadlineIsEnforcedWithOrWithoutSchedulerPulse(bool pulse) => InWindow((window, host) =>
    {
        var time = new ManualTime();
        var scheduler = new SharedDispatcherClock(window.Dispatcher, time.GetTimestamp);
        var control = new CommandConfirmButton(time, scheduler) { ConfirmationTimeout = TimeSpan.FromSeconds(1) };
        var (_, command) = Create(window, host, control);
        Assert.True(Arm(control).TryInvoke()); AssertArmed(control);
        Assert.Equal(1, scheduler.ActiveCount);
        time.Advance(1000);
        if (pulse) scheduler.Pulse();
        if (!pulse) Execute(control).TryInvoke();
        Assert.Equal(CommandConfirmState.Ready, control.State);
        Assert.Equal(0, scheduler.ActiveCount); Assert.Equal(0, command.Invocations);
    }, width: 600, height: 600);

    [Fact]
    public Task DetachAndReattachUnsubscribesAndDoesNotRearm() => InWindow((window, host) =>
    {
        var time = new ManualTime(); var scheduler = new SharedDispatcherClock(window.Dispatcher, time.GetTimestamp);
        var (control, command) = Create(window, host, new CommandConfirmButton(time, scheduler));
        Assert.True(Arm(control).TryInvoke()); AssertArmed(control);
        var oldExecute = Execute(control);
        host.Children.Remove(control);
        Assert.Equal(0, command.Subscribers); Assert.Equal(0, scheduler.ActiveCount);
        Assert.Equal(CommandConfirmState.Unavailable, control.State);
        oldExecute.TryInvoke(); Assert.Equal(0, command.Invocations);
        host.Children.Add(control); window.UpdateLayout(); window.UpdateLayout();
        Assert.Equal(1, command.Subscribers); Assert.Equal(CommandConfirmState.Ready, control.State);
        Assert.False(Execute(control).TryInvoke());
    }, width: 600, height: 600);

    [Fact]
    public Task ReplacingTemplateInvalidatesAndDisownsOldButtons() => InWindow((window, host) =>
    {
        var (control, command) = Create(window, host);
        Assert.True(Arm(control).TryInvoke()); AssertArmed(control);
        var oldExecute = Execute(control);
        control.Template = new FuncControlTemplate<CommandConfirmButton>((_, _) => new Border());
        window.UpdateLayout();
        Assert.Equal(CommandConfirmState.Unavailable, control.State);
        oldExecute.TryInvoke(); Assert.Equal(0, command.Invocations);
        control.ClearValue(TemplatedControl.TemplateProperty); window.UpdateLayout(); window.UpdateLayout();
        Assert.Equal(CommandConfirmState.Ready, control.State);
        Assert.False(Execute(control).TryInvoke()); Assert.Equal(0, command.Invocations);
    }, width: 600, height: 600);

    [Fact]
    public Task ReentrantDispatchPublicationCanRevokeAuthorizationBeforeSend() => InWindow((window, host) =>
    {
        var (control, command) = Create(window, host);
        Assert.True(Arm(control).TryInvoke()); AssertArmed(control);
        control.PropertyChanged += (_, e) =>
        {
            if (e.Property == CommandConfirmButton.StateProperty && control.State == CommandConfirmState.Dispatching)
                control.IsAuthorized = false;
        };
        Execute(control).TryInvoke();
        Assert.Equal(0, command.Invocations); Assert.Equal(CommandConfirmState.Unavailable, control.State);
    }, width: 600, height: 600);

    [Fact]
    public Task DispatchIsSingleAndExceptionDoesNotRetry() => InWindow((window, host) =>
    {
        var (control, command) = Create(window, host);
        var error = new InvalidOperationException("host failure");
        command.OnExecute = () =>
        {
            Assert.Equal(CommandConfirmState.Dispatching, control.State);
            Assert.False(Arm(control).TryInvoke()); Assert.False(Execute(control).TryInvoke());
            throw error;
        };
        Assert.True(Arm(control).TryInvoke()); AssertArmed(control);
        Assert.Same(error, Assert.Throws<InvalidOperationException>(() => Execute(control).TryInvoke()));
        Assert.Equal(1, command.Invocations); Assert.Equal(CommandConfirmState.Unavailable, control.State);
        command.OnExecute = null; command.Notify();
        Assert.Equal(CommandConfirmState.Ready, control.State); Assert.False(Execute(control).TryInvoke());
    }, width: 600, height: 600);

    [Fact]
    public Task GeneratedNamesAreDistinctAndHostMetadataRetainsPriority() => InWindow((window, host) =>
    {
        var (control, _) = Create(window, host);
        Assert.Equal("START REQUEST", AutomationProperties.GetName(control));
        Assert.Equal("START REQUEST — ARM", AutomationProperties.GetName(Arm(control)));
        Assert.Equal("START REQUEST — EXECUTE", AutomationProperties.GetName(Execute(control)));
        Assert.Equal("START REQUEST — CANCEL", AutomationProperties.GetName(Cancel(control)));
        AutomationProperties.SetName(control, "Host name");
        control.Title = "New title";
        Assert.Equal("Host name", AutomationProperties.GetName(control));
        Assert.Equal("New title — ARM", AutomationProperties.GetName(Arm(control)));
        foreach (var part in new Button[] { Arm(control), Execute(control), Cancel(control) })
        {
            Assert.False(part.IsDefault); Assert.False(part.IsCancel); Assert.Null(part.Command);
        }
    }, width: 600, height: 600);

    private static (CommandConfirmButton Control, RequestCommand Command) Create(Window window, StackPanel host, CommandConfirmButton? control = null)
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var command = new RequestCommand();
        control ??= new CommandConfirmButton();
        control.Width = 280; control.Title = "START REQUEST"; control.Command = command;
        control.CommandParameter = new object(); control.IsAuthorized = true;
        host.Children.Add(control); window.UpdateLayout(); window.UpdateLayout();
        Assert.Equal(CommandConfirmState.Ready, control.State);
        return (control, command);
    }

    private static void AssertArmed(CommandConfirmButton control)
    {
        Assert.Equal(CommandConfirmState.Armed, control.State);
        Assert.True(control.CanExecuteConfirmation); Assert.False(control.CanArm);
        Assert.True(Arm(control).IsLampOn);
    }

    private static Point Center(Control control, Window window) => control.TranslatePoint(new Point(control.Bounds.Width / 2, control.Bounds.Height / 2), window)!.Value;
    private static void Click(Window window, Button button)
    {
        window.UpdateLayout();
        var point = Center(button, window);
        window.MouseDown(point, MouseButton.Left, RawInputModifiers.None);
        window.MouseUp(point, MouseButton.Left, RawInputModifiers.None);
        window.UpdateLayout();
    }
    private static IlluminatedPushButton Arm(CommandConfirmButton c) => Part<IlluminatedPushButton>(c, "PART_Arm");
    private static IlluminatedPushButton Execute(CommandConfirmButton c) => Part<IlluminatedPushButton>(c, "PART_Execute");
    private static Button Cancel(CommandConfirmButton c) => Part<Button>(c, "PART_Cancel");
    private static T Part<T>(Control parent, string name) where T : Control => Assert.Single(parent.GetVisualDescendants().OfType<T>(), p => p.Name == name);

    private sealed class ManualTime : TimeProvider
    {
        private long _ticks;
        public override long TimestampFrequency => TimeSpan.TicksPerSecond;
        public override long GetTimestamp() => _ticks;
        internal void Advance(int milliseconds) => _ticks += milliseconds * TimeSpan.TicksPerMillisecond;
    }
    private sealed class RequestCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;
        internal int Subscribers => CanExecuteChanged?.GetInvocationList().Length ?? 0;
        internal bool Allowed = true;
        internal int Invocations;
        internal object? LastParameter;
        internal Action? OnExecute;
        public bool CanExecute(object? parameter) => Allowed;
        public void Execute(object? parameter) { Invocations++; LastParameter = parameter; OnExecute?.Invoke(); }
        internal void Notify() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
