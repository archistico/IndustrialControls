using System.Windows.Input;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M13A2CommandConfirmModelTests
{
    [Fact]
    public void DefaultDeniesEveryAction()
    {
        var model = new CommandConfirmModel(new Clock());
        Assert.Equal(CommandConfirmState.Unavailable, model.State);
        Assert.False(model.CanArm); Assert.False(model.CanExecuteConfirmation); Assert.False(model.CanCancel);
        Assert.False(model.TryArm()); Assert.False(model.TryExecute()); model.Cancel();
    }

    [Theory]
    [InlineData("attached")]
    [InlineData("visible")]
    [InlineData("enabled")]
    [InlineData("authorized")]
    [InlineData("interlocked")]
    [InlineData("command")]
    [InlineData("canexecute")]
    public void EachPrerequisiteDeniesAndCancels(string gate)
    {
        var (model, command, _, context) = Create();
        Assert.True(model.TryArm());
        if (gate == "canexecute") { command.Allowed = false; model.RefreshAvailability(); }
        else model.UpdateContext(gate switch
        {
            "attached" => context with { Attached = false }, "visible" => context with { Visible = false },
            "enabled" => context with { Enabled = false }, "authorized" => context with { Authorized = false },
            "interlocked" => context with { Interlocked = true }, _ => context with { Command = null }
        });
        Assert.Equal(CommandConfirmState.Unavailable, model.State);
        Assert.False(model.TryArm()); Assert.False(model.TryExecute()); Assert.Equal(0, command.Invocations);
        command.Allowed = true; model.UpdateContext(context); model.RefreshAvailability();
        Assert.Equal(CommandConfirmState.Ready, model.State); Assert.False(model.TryExecute());
    }

    [Fact]
    public void ArmNeverSendsAndExecuteConsumesExactlyOnce()
    {
        var (model, command, _, context) = Create();
        Assert.True(model.CanArm); Assert.False(model.TryExecute());
        Assert.True(model.TryArm()); Assert.Equal(CommandConfirmState.Armed, model.State);
        Assert.False(model.CanArm); Assert.True(model.CanCancel); Assert.True(model.CanExecuteConfirmation);
        Assert.Equal(0, command.Invocations); Assert.False(model.TryArm());
        Assert.True(model.TryExecute()); Assert.Equal(1, command.Invocations);
        Assert.Same(context.Parameter, command.LastParameter);
        Assert.Equal(CommandConfirmState.Ready, model.State); Assert.False(model.TryExecute());
        Assert.True(model.TryArm()); Assert.True(model.TryExecute()); Assert.Equal(2, command.Invocations);
    }

    [Theory]
    [InlineData(9999, true)]
    [InlineData(10000, false)]
    [InlineData(10001, false)]
    public void DeadlineIsExclusiveEvenWithoutTick(int milliseconds, bool expected)
    {
        var (model, command, clock, _) = Create();
        Assert.True(model.TryArm()); clock.Advance(milliseconds);
        Assert.Equal(expected, model.TryExecute()); Assert.Equal(expected ? 1 : 0, command.Invocations);
        Assert.Equal(CommandConfirmState.Ready, model.State);
    }

    [Fact]
    public void RepeatedArmDoesNotExtendAndTickExpires()
    {
        var (model, command, clock, _) = Create();
        Assert.True(model.TryArm()); clock.Advance(9000); Assert.False(model.TryArm());
        clock.Advance(1000); model.Tick(); Assert.Equal(CommandConfirmState.Ready, model.State);
        Assert.False(model.TryExecute()); Assert.Equal(0, command.Invocations);
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(999, false)]
    [InlineData(1000, true)]
    [InlineData(60000, true)]
    [InlineData(60001, false)]
    public void TimeoutBoundsAreEnforced(int milliseconds, bool valid)
    {
        var (model, _, _, context) = Create(); var timeout = TimeSpan.FromMilliseconds(milliseconds);
        Assert.Equal(valid, CommandConfirmModel.IsValidTimeout(timeout));
        if (valid) model.UpdateContext(context with { Timeout = timeout });
        else Assert.Throws<ArgumentOutOfRangeException>(() => model.UpdateContext(context with { Timeout = timeout }));
    }

    [Theory]
    [InlineData("command")]
    [InlineData("parameter")]
    [InlineData("title")]
    [InlineData("timeout")]
    [InlineData("notification")]
    public void IdentityChangesInvalidateWithoutSending(string change)
    {
        var (model, command, _, context) = Create(); var replacement = new Command();
        Assert.True(model.TryArm());
        model.UpdateContext(change switch
        {
            "command" => context with { Command = replacement }, "parameter" => context with { Parameter = new object() },
            "title" => context with { Title = "STOP" }, "timeout" => context with { Timeout = TimeSpan.FromSeconds(30) }, _ => context
        }, identityChanged: change == "notification");
        Assert.Equal(CommandConfirmState.Ready, model.State); Assert.False(model.TryExecute());
        Assert.Equal(0, command.Invocations); Assert.Equal(0, replacement.Invocations);
    }

    [Fact]
    public void CancelIsIdempotentAndUnchangedContextPreservesValidArm()
    {
        var (model, command, _, context) = Create(); Assert.True(model.TryArm());
        model.UpdateContext(context); model.RefreshAvailability(); Assert.Equal(CommandConfirmState.Armed, model.State);
        model.Cancel(); model.Cancel(); Assert.False(model.TryExecute()); Assert.Equal(0, command.Invocations);
        Assert.Equal(CommandConfirmState.Ready, model.State);
    }

    [Fact]
    public void ExecuteChecksAvailabilityEvenWithoutNotification()
    {
        var (model, command, _, _) = Create(); Assert.True(model.TryArm()); command.Allowed = false;
        Assert.False(model.TryExecute()); Assert.Equal(0, command.Invocations); Assert.Equal(CommandConfirmState.Unavailable, model.State);
    }

    [Fact]
    public void SlowCanExecuteCannotCrossDeadline()
    {
        var (model, command, clock, _) = Create(); Assert.True(model.TryArm()); clock.Advance(9999);
        command.Query = () => { clock.Advance(1); return true; };
        Assert.False(model.TryExecute()); Assert.Equal(0, command.Invocations); Assert.Equal(CommandConfirmState.Ready, model.State);
    }

    [Theory]
    [InlineData(false, "cancel")]
    [InlineData(true, "cancel")]
    [InlineData(false, "context")]
    [InlineData(true, "context")]
    [InlineData(false, "notification")]
    [InlineData(true, "notification")]
    public void ReentrantInvalidationDuringQueryCannotRestoreArm(bool execute, string change)
    {
        var (model, command, _, context) = Create(); if (execute) Assert.True(model.TryArm());
        command.Query = () =>
        {
            Assert.False(model.TryArm()); Assert.False(model.TryExecute());
            if (change == "cancel") model.Cancel();
            else if (change == "context") { model.UpdateContext(context with { Authorized = false }); model.UpdateContext(context); }
            else model.RefreshAvailability();
            return true;
        };
        Assert.False(execute ? model.TryExecute() : model.TryArm()); Assert.Equal(0, command.Invocations);
        command.Query = null; model.RefreshAvailability(); Assert.Equal(CommandConfirmState.Ready, model.State);
        Assert.False(model.TryExecute());
    }

    [Fact]
    public void DispatchingRejectsReentryAndUsesCurrentContextAfterward()
    {
        var (model, command, _, context) = Create(); Assert.True(model.TryArm());
        command.OnExecute = () =>
        {
            Assert.Equal(CommandConfirmState.Dispatching, model.State);
            Assert.False(model.CanArm); Assert.False(model.CanExecuteConfirmation); Assert.False(model.CanCancel);
            Assert.False(model.TryArm()); Assert.False(model.TryExecute()); model.Cancel();
            model.UpdateContext(context with { Interlocked = true }); model.RefreshAvailability();
            Assert.Equal(CommandConfirmState.Dispatching, model.State);
        };
        Assert.True(model.TryExecute()); Assert.Equal(1, command.Invocations);
        Assert.Equal(CommandConfirmState.Unavailable, model.State); Assert.False(model.TryExecute());
    }

    [Fact]
    public void PostDispatchAvailabilityIsQueriedAgain()
    {
        var (model, command, _, _) = Create(); Assert.True(model.TryArm());
        command.OnExecute = () => command.Allowed = false;
        Assert.True(model.TryExecute()); Assert.Equal(CommandConfirmState.Unavailable, model.State); Assert.Equal(1, command.Invocations);
    }

    [Theory]
    [InlineData("arm", 0)]
    [InlineData("execute-query", 0)]
    [InlineData("execute", 1)]
    [InlineData("post-query", 1)]
    public void HostExceptionsPropagateAndConsumeConfirmation(string stage, int calls)
    {
        var (model, command, _, _) = Create(); var failure = new InvalidOperationException("host failure");
        if (stage != "arm") Assert.True(model.TryArm());
        if (stage is "arm" or "execute-query") command.Query = () => throw failure;
        else if (stage == "execute") command.OnExecute = () => throw failure;
        else command.OnExecute = () => command.Query = () => throw failure;
        Assert.Same(failure, Assert.Throws<InvalidOperationException>(() => { if (stage == "arm") model.TryArm(); else model.TryExecute(); }));
        Assert.Equal(calls, command.Invocations); Assert.Equal(CommandConfirmState.Unavailable, model.State);
        Assert.False(model.TryExecute()); command.Query = null; command.OnExecute = null;
        model.RefreshAvailability(); Assert.Equal(CommandConfirmState.Ready, model.State); Assert.False(model.TryExecute());
        Assert.Equal(calls, command.Invocations);
    }

    private static (CommandConfirmModel Model, Command Command, Clock Clock, CommandConfirmContext Context) Create()
    {
        var clock = new Clock(); var command = new Command(); var model = new CommandConfirmModel(clock);
        var context = new CommandConfirmContext(true, true, true, true, false, command, new object(), "START", TimeSpan.FromSeconds(10));
        model.UpdateContext(context); return (model, command, clock, context);
    }

    private sealed class Clock : TimeProvider
    {
        private long _ticks;
        public override long TimestampFrequency => TimeSpan.TicksPerSecond;
        public override long GetTimestamp() => _ticks;
        internal void Advance(int milliseconds) => _ticks += milliseconds * TimeSpan.TicksPerMillisecond;
    }

    private sealed class Command : ICommand
    {
        internal bool Allowed = true;
        internal Func<bool>? Query;
        internal Action? OnExecute;
        internal int Invocations;
        internal object? LastParameter;
        public event EventHandler? CanExecuteChanged { add { } remove { } }
        public bool CanExecute(object? parameter) => Query?.Invoke() ?? Allowed;
        public void Execute(object? parameter) { Invocations++; LastParameter = parameter; OnExecute?.Invoke(); }
    }
}
