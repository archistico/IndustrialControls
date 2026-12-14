using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12B6PidPendingTests
{
    private sealed class ManualClock : TimeProvider
    {
        private long _ticks;
        public override long TimestampFrequency => TimeSpan.TicksPerSecond;
        public override long GetTimestamp() => _ticks;
        public void Advance(TimeSpan elapsed) => _ticks += elapsed.Ticks;
    }

    private static PidFaceplate Create(ManualClock clock) => new(clock)
    {
        IsCommandEnabled = true,
        Data = new(new(65.2), new(70), new(42.8), new(PidOperatingMode.Automatic), new(true, true, PidAllowedModes.All)),
        Configuration = new(new(0, 100), new(0, 100), "°C", "%", new(10, 90))
    };

    [Fact]
    public void DefaultIsDisabledAndExistingEnumValuesRemainStable()
    {
        var clock = new ManualClock(); var p = Create(clock);
        p.CommandRequested += (_, _) => { };
        Assert.Equal(TimeSpan.Zero, new PidFaceplate().PendingTimeout);
        Assert.Equal(TimeSpan.Zero, p.PendingTimeout);
        Assert.Equal(0, (int)PidCommandOutcome.Idle);
        Assert.Equal(1, (int)PidCommandOutcome.Pending);
        Assert.Equal(2, (int)PidCommandOutcome.Accepted);
        Assert.Equal(3, (int)PidCommandOutcome.Rejected);
        Assert.Equal(4, (int)PidCommandOutcome.NotDispatched);
        Assert.Equal(5, (int)PidCommandOutcome.NotConfirmed);
        Assert.True(p.TryRequestSetpoint(75));
        clock.Advance(TimeSpan.FromDays(1));
        Assert.False(p.CheckPendingTimeout());
        Assert.False(p.IsPendingTimerRunning);
        Assert.Equal(PidCommandOutcome.Pending, p.CommandProgress.Outcome);
        Assert.True(p.ResolveRequest(p.CommandProgress.Request!.Id, true));
    }

    [Theory]
    [InlineData(PidCommandKind.Mode)]
    [InlineData(PidCommandKind.Setpoint)]
    [InlineData(PidCommandKind.Output)]
    public void CancellationIsCorrelatedAndLeavesFeedbackIntact(PidCommandKind kind)
    {
        var p = Create(new()); var calls = 0;
        if (kind == PidCommandKind.Output) p.Data = p.Data with { Mode = new(PidOperatingMode.Manual) };
        var data = p.Data;
        p.CommandRequested += (_, _) => calls++;
        Assert.True(kind switch
        {
            PidCommandKind.Mode => p.TryRequestMode(PidOperatingMode.Manual),
            PidCommandKind.Setpoint => p.TryRequestSetpoint(75),
            _ => p.TryRequestOutput(55)
        });
        var request = p.CommandProgress.Request!;
        Assert.False(p.CancelPendingRequest(Guid.Empty));
        Assert.True(p.CancelPendingRequest(request.Id));
        Assert.Same(request, p.CommandProgress.Request);
        Assert.Equal(PidCommandOutcome.NotConfirmed, p.CommandProgress.Outcome);
        Assert.Equal("NOT CONFIRMED", p.RequestText);
        Assert.Equal(LedDisplayColor.Amber, p.RequestColor);
        Assert.True(p.ShowRequestStatus);
        Assert.Same(data, p.Data);
        Assert.Equal(1, calls);
        Assert.False(p.CancelPendingRequest(request.Id));
        Assert.False(p.ResolveRequest(request.Id, true));
        Assert.False(p.ResolveRequest(request.Id, false));
        Assert.Equal(PidCommandOutcome.NotConfirmed, p.CommandProgress.Outcome);
    }

    [Fact]
    public void NewRequestUsesFreshIdAndOldRepliesCannotAlterIt()
    {
        var p = Create(new()); p.CommandRequested += (_, _) => { };
        Assert.True(p.TryRequestSetpoint(75)); var first = p.CommandProgress.Request!.Id;
        Assert.True(p.CancelPendingRequest(first));
        Assert.True(p.CanRequestSetpoint);
        Assert.True(p.TryRequestSetpoint(76)); var second = p.CommandProgress.Request!.Id;
        Assert.NotEqual(first, second);
        Assert.False(p.CancelPendingRequest(first));
        Assert.False(p.ResolveRequest(first, true));
        Assert.Equal(PidCommandOutcome.Pending, p.CommandProgress.Outcome);
        Assert.Equal(second, p.CommandProgress.Request!.Id);
        Assert.True(p.ResolveRequest(second, true));
        Assert.Equal(70d, p.Data.Setpoint.Value);
    }

    [Fact]
    public void DeadlineIsMonotonicAndInclusiveWithoutAutomaticRetry()
    {
        var clock = new ManualClock(); var p = Create(clock); var calls = 0;
        p.PendingTimeout = TimeSpan.FromSeconds(5);
        p.CommandRequested += (_, _) => calls++;
        Assert.True(p.TryRequestSetpoint(75)); var id = p.CommandProgress.Request!.Id;
        var data = p.Data;
        clock.Advance(TimeSpan.FromMilliseconds(4999));
        Assert.False(p.CheckPendingTimeout());
        Assert.False(p.CanRequestSetpoint);
        clock.Advance(TimeSpan.FromMilliseconds(1));
        Assert.True(p.CheckPendingTimeout());
        Assert.Equal(PidCommandOutcome.NotConfirmed, p.CommandProgress.Outcome);
        Assert.Same(data, p.Data);
        Assert.True(p.CanRequestSetpoint);
        Assert.Equal(1, calls);
        Assert.False(p.CheckPendingTimeout());
        Assert.False(p.ResolveRequest(id, false));
        Assert.True(p.TryRequestSetpoint(76));
        Assert.Equal(2, calls);
        Assert.False(p.CheckPendingTimeout());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ReplyAfterDeadlineCannotConfirmEvenBeforeTimerTick(bool accepted)
    {
        var clock = new ManualClock(); var p = Create(clock);
        p.PendingTimeout = TimeSpan.FromSeconds(5); p.CommandRequested += (_, _) => { };
        Assert.True(p.TryRequestSetpoint(75)); var id = p.CommandProgress.Request!.Id;
        clock.Advance(TimeSpan.FromSeconds(5));
        Assert.False(p.ResolveRequest(id, accepted));
        Assert.Equal(PidCommandOutcome.NotConfirmed, p.CommandProgress.Outcome);
        Assert.Equal(70d, p.Data.Setpoint.Value);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ReplyBeforeDeadlineTerminatesWaiting(bool accepted)
    {
        var clock = new ManualClock(); var p = Create(clock);
        p.PendingTimeout = TimeSpan.FromSeconds(5); p.CommandRequested += (_, _) => { };
        Assert.True(p.TryRequestSetpoint(75)); var id = p.CommandProgress.Request!.Id;
        clock.Advance(TimeSpan.FromSeconds(4));
        Assert.True(p.ResolveRequest(id, accepted));
        clock.Advance(TimeSpan.FromSeconds(10));
        Assert.False(p.CheckPendingTimeout());
        Assert.False(p.CancelPendingRequest(id));
        Assert.Equal(accepted ? PidCommandOutcome.Accepted : PidCommandOutcome.Rejected, p.CommandProgress.Outcome);
    }

    [Fact]
    public void TimeoutConfigurationIsCapturedAtEmission()
    {
        var clock = new ManualClock(); var p = Create(clock); p.CommandRequested += (_, _) => { };
        Assert.True(p.TryRequestSetpoint(75));
        p.PendingTimeout = TimeSpan.FromSeconds(5);
        clock.Advance(TimeSpan.FromSeconds(10));
        Assert.False(p.CheckPendingTimeout());
        Assert.True(p.CancelPendingRequest(p.CommandProgress.Request!.Id));
        Assert.True(p.TryRequestSetpoint(76));
        p.PendingTimeout = TimeSpan.Zero;
        clock.Advance(TimeSpan.FromSeconds(5));
        Assert.True(p.CheckPendingTimeout());
        Assert.True(p.TryRequestSetpoint(77));
        clock.Advance(TimeSpan.FromSeconds(10));
        Assert.False(p.CheckPendingTimeout());
    }

    [Fact]
    public void CancelBeforeEmissionIsRefusedAndSynchronousHostMayCancel()
    {
        var p = Create(new()); var calls = 0;
        p.PropertyChanged += (_, e) =>
        {
            if (e.Property == PidFaceplate.CommandProgressProperty && p.CommandProgress.Outcome == PidCommandOutcome.Pending)
                Assert.False(p.CancelPendingRequest(p.CommandProgress.Request!.Id));
        };
        p.CommandRequested += (_, e) =>
        {
            calls++;
            Assert.True(p.CancelPendingRequest(e.Id));
            Assert.False(p.TryRequestSetpoint(76));
        };
        Assert.True(p.TryRequestSetpoint(75));
        Assert.Equal(1, calls);
        Assert.Equal(PidCommandOutcome.NotConfirmed, p.CommandProgress.Outcome);
        Assert.True(p.CanRequestSetpoint);
    }

    [Fact]
    public void HostExceptionCanBeRecoveredWithoutClaimingRejection()
    {
        var clock = new ManualClock(); var p = Create(clock);
        p.PendingTimeout = TimeSpan.FromSeconds(5);
        p.CommandRequested += (_, _) => throw new InvalidOperationException("transport uncertain");
        Assert.Throws<InvalidOperationException>(() => p.TryRequestSetpoint(75));
        Assert.Equal(PidCommandOutcome.Pending, p.CommandProgress.Outcome);
        clock.Advance(TimeSpan.FromSeconds(5));
        Assert.True(p.CheckPendingTimeout());
        Assert.Equal(PidCommandOutcome.NotConfirmed, p.CommandProgress.Outcome);
    }

    [Fact]
    public void RevokedGrantStillPreventsNewRequestsAfterCancellation()
    {
        var p = Create(new()); p.CommandRequested += (_, _) => { };
        Assert.True(p.TryRequestMode(PidOperatingMode.Manual)); var id = p.CommandProgress.Request!.Id;
        p.IsCommandEnabled = false;
        p.Data = p.Data with { Access = default };
        Assert.True(p.CancelPendingRequest(id));
        Assert.True(p.AutomaticOn);
        Assert.False(p.CanRequestManual);
        Assert.False(p.TryRequestMode(PidOperatingMode.Manual));
        Assert.True(p.ShowRequestStatus);
    }

    [Fact]
    public void FeedbackAfterTimeoutRemainsIndependentOfAcknowledgement()
    {
        var clock = new ManualClock(); var p = Create(clock);
        p.PendingTimeout = TimeSpan.FromSeconds(5); p.CommandRequested += (_, _) => { };
        Assert.True(p.TryRequestMode(PidOperatingMode.Manual)); var id = p.CommandProgress.Request!.Id;
        clock.Advance(TimeSpan.FromSeconds(5));
        Assert.True(p.CheckPendingTimeout());
        p.Data = p.Data with { Mode = new(PidOperatingMode.Manual) };
        Assert.True(p.ManualOn);
        Assert.Equal(PidCommandOutcome.NotConfirmed, p.CommandProgress.Outcome);
        Assert.False(p.ResolveRequest(id, true));
        Assert.True(p.CanRequestOutput);
    }

    [Fact]
    public Task TimerStopsOnDetachAndReattachChecksElapsedTime() => OperatorAndLifecycleTests.InWindow((window, host) =>
    {
        var clock = new ManualClock(); var p = Create(clock);
        p.PendingTimeout = TimeSpan.FromSeconds(5); p.CommandRequested += (_, _) => { };
        host.Children.Add(p); window.UpdateLayout();
        Assert.True(p.TryRequestSetpoint(75));
        Assert.True(p.IsPendingTimerRunning);
        host.Children.Remove(p);
        Assert.False(p.IsPendingTimerRunning);
        clock.Advance(TimeSpan.FromSeconds(5));
        Assert.Equal(PidCommandOutcome.Pending, p.CommandProgress.Outcome);
        host.Children.Add(p); window.UpdateLayout();
        Assert.Equal(PidCommandOutcome.NotConfirmed, p.CommandProgress.Outcome);
        Assert.False(p.IsPendingTimerRunning);
    }, 500, 700);

    [Fact]
    public Task TerminalTransitionsStopTimerAndDefaultNeverStartsIt() => OperatorAndLifecycleTests.InWindow((window, host) =>
    {
        var p = Create(new()); p.CommandRequested += (_, _) => { };
        host.Children.Add(p); window.UpdateLayout();
        Assert.True(p.TryRequestSetpoint(75));
        Assert.False(p.IsPendingTimerRunning);
        Assert.True(p.CancelPendingRequest(p.CommandProgress.Request!.Id));
        p.PendingTimeout = TimeSpan.FromSeconds(5);
        Assert.True(p.TryRequestSetpoint(76));
        Assert.True(p.IsPendingTimerRunning);
        Assert.True(p.ResolveRequest(p.CommandProgress.Request!.Id, true));
        Assert.False(p.IsPendingTimerRunning);
        Assert.True(p.TryRequestSetpoint(77));
        Assert.True(p.IsPendingTimerRunning);
        Assert.True(p.CancelPendingRequest(p.CommandProgress.Request!.Id));
        Assert.False(p.IsPendingTimerRunning);
    }, 500, 700);
}
