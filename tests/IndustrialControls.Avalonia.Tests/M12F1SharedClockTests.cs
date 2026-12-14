using Avalonia.Controls;
using Avalonia.Threading;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Diagrams;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12F1SharedClockTests
{
    private sealed class ManualSchedule
    {
        private long _ticks;
        internal SharedDispatcherClock Clock { get; }
        internal ManualSchedule() => Clock = new(Dispatcher.CurrentDispatcher, () => _ticks);
        internal SharedControlTimer Timer(int milliseconds, bool phaseAligned = false) =>
            new(Dispatcher.CurrentDispatcher, phaseAligned, Clock) { Interval = TimeSpan.FromMilliseconds(milliseconds) };
        internal void At(int milliseconds)
        {
            _ticks = TimeSpan.FromMilliseconds(milliseconds).Ticks;
            Clock.Pulse();
        }
    }

    [Theory]
    [InlineData(220)]
    [InlineData(450)]
    [InlineData(650)]
    [InlineData(100)]
    [InlineData(5000)]
    public void StaggeredBlinkSubscriptionsSharePhaseAndEdges(int interval)
    {
        var schedule = new ManualSchedule();
        var first = schedule.Timer(interval, true);
        var second = schedule.Timer(interval, true);
        var firstPhases = new List<bool>(); var secondPhases = new List<bool>();
        first.Tick += (_, _) => firstPhases.Add(first.PhaseOn);
        second.Tick += (_, _) => secondPhases.Add(second.PhaseOn);
        first.Start();
        schedule.At(interval / 2);
        second.Start();
        Assert.True(first.PhaseOn); Assert.True(second.PhaseOn);
        Assert.Equal(first.DueTicks, second.DueTicks);
        schedule.At(interval - 1);
        Assert.Empty(firstPhases); Assert.Empty(secondPhases);
        schedule.At(interval);
        Assert.Equal(new[] { false }, firstPhases);
        Assert.Equal(firstPhases, secondPhases);
        schedule.At(2 * interval);
        Assert.Equal(new[] { false, true }, firstPhases);
        Assert.Equal(firstPhases, secondPhases);
        first.Stop(); second.Stop();
        Assert.Equal(0, schedule.Clock.ActiveCount);
    }

    [Fact]
    public void JoiningDuringDimPhaseAndChangingIntervalAlignImmediately()
    {
        var schedule = new ManualSchedule();
        var first = schedule.Timer(450, true);
        var second = schedule.Timer(650, true);
        first.Start(); schedule.At(500);
        second.Start();
        Assert.False(first.PhaseOn); Assert.True(second.PhaseOn);
        second.Interval = TimeSpan.FromMilliseconds(450);
        Assert.False(second.PhaseOn);
        Assert.Equal(first.DueTicks, second.DueTicks);
        first.Stop(); schedule.At(900);
        first.Start(); Assert.True(first.PhaseOn); Assert.True(second.PhaseOn);
        Assert.Equal(first.DueTicks, second.DueTicks);
    }

    [Fact]
    public void SlowDispatcherSkipsMissedPhasesWithoutCatchUpBurst()
    {
        var schedule = new ManualSchedule();
        var blink = schedule.Timer(220, true); var periodic = schedule.Timer(40);
        var phases = new List<bool>(); var calls = 0;
        blink.Tick += (_, _) => phases.Add(blink.PhaseOn);
        periodic.Tick += (_, _) => calls++;
        blink.Start(); periodic.Start();
        schedule.At(1100);
        Assert.Equal(new[] { false }, phases);
        Assert.Equal(1, calls);
        schedule.At(1100);
        Assert.Single(phases); Assert.Equal(1, calls);
        schedule.At(1140);
        Assert.Equal(2, calls);
        schedule.At(1320);
        Assert.Equal(new[] { false, true }, phases);
        Assert.Equal(3, calls);
    }

    [Theory]
    [InlineData(40)]
    [InlineData(50)]
    [InlineData(180)]
    [InlineData(1)]
    [InlineData(1000)]
    public void PeriodicCadenceIsLocalAndStartIsIdempotent(int interval)
    {
        var schedule = new ManualSchedule();
        var timer = schedule.Timer(interval); var calls = 0;
        timer.Tick += (_, _) => calls++;
        schedule.At(20); timer.Start(); timer.Start();
        Assert.Equal(1, schedule.Clock.ActiveCount);
        Assert.Equal(TimeSpan.FromMilliseconds(20 + interval).Ticks, timer.DueTicks);
        schedule.At(20 + interval - 1); Assert.Equal(0, calls);
        schedule.At(20 + interval); Assert.Equal(1, calls);
        timer.Stop(); timer.Stop();
        schedule.At(20 + 3 * interval); Assert.Equal(1, calls);
        Assert.Equal(0, schedule.Clock.ActiveCount);
        timer.Start();
        schedule.At(20 + 4 * interval); Assert.Equal(2, calls);
        timer.Stop();
    }

    [Fact]
    public void IntervalChangeReschedulesWithoutDuplicateRegistration()
    {
        var schedule = new ManualSchedule();
        var timer = schedule.Timer(180); var calls = 0;
        timer.Tick += (_, _) => calls++;
        timer.Start(); schedule.At(100);
        timer.Interval = TimeSpan.FromMilliseconds(40);
        schedule.At(139); Assert.Equal(0, calls);
        timer.Interval = TimeSpan.FromMilliseconds(40); // same value does not postpone the deadline
        schedule.At(140); Assert.Equal(1, calls);
        Assert.Equal(1, schedule.Clock.ActiveCount);
        timer.Stop();
    }

    [Fact]
    public void CallbacksCanStopRestartAndRegisterWithoutCorruptingIteration()
    {
        var schedule = new ManualSchedule();
        var a = schedule.Timer(40); var b = schedule.Timer(40); var c = schedule.Timer(40);
        var aCalls = 0; var bCalls = 0; var cCalls = 0;
        a.Tick += (_, _) => { aCalls++; a.Stop(); a.Start(); c.Start(); schedule.Clock.Pulse(); };
        b.Tick += (_, _) => { bCalls++; b.Stop(); };
        c.Tick += (_, _) => cCalls++;
        a.Start(); b.Start();
        schedule.At(40);
        Assert.Equal(1, aCalls); Assert.Equal(1, bCalls); Assert.Equal(0, cCalls);
        Assert.Equal(2, schedule.Clock.ActiveCount);
        schedule.At(80);
        Assert.Equal(2, aCalls); Assert.Equal(1, bCalls); Assert.Equal(1, cCalls);
        a.Stop(); c.Stop(); Assert.Equal(0, schedule.Clock.ActiveCount);
    }

    [Fact]
    public void ThrowingCallbackDoesNotRetainDispatchSnapshotOrBlockFuturePulses()
    {
        var schedule = new ManualSchedule();
        var a = schedule.Timer(40); var b = schedule.Timer(50); var calls = 0;
        a.Tick += (_, _) => { a.Stop(); throw new InvalidOperationException("test"); };
        b.Tick += (_, _) => calls++;
        a.Start(); b.Start();
        Assert.Throws<InvalidOperationException>(() => schedule.At(40));
        Assert.Equal(1, schedule.Clock.ActiveCount);
        schedule.At(50); Assert.Equal(1, calls);
        b.Stop(); Assert.Equal(0, schedule.Clock.ActiveCount);
    }

    [Fact]
    public void TwoIndependentManualSchedulersDoNotShareSubscriptions()
    {
        var a = new ManualSchedule(); var b = new ManualSchedule();
        var ta = a.Timer(40); var tb = b.Timer(40); var calls = 0;
        tb.Tick += (_, _) => calls++;
        ta.Start(); tb.Start();
        a.At(40); Assert.Equal(0, calls);
        b.At(40); Assert.Equal(1, calls);
        ta.Stop(); Assert.Equal(0, a.Clock.ActiveCount); Assert.Equal(1, b.Clock.ActiveCount);
        tb.Stop();
    }

    [Fact]
    public Task AllBlinkAndMarqueeControlsUseOneDriverAndReleaseItOnDetach() => InWindow((window, host) =>
    {
        var clock = SharedDispatcherClock.For(window.Dispatcher);
        Assert.Same(clock, SharedDispatcherClock.For(window.Dispatcher));
        var before = clock.ActiveCount;
        var a = new IndustrialLamp { State = IndustrialLampState.BlinkingFast, IsOn = true };
        var b = new IndustrialLamp { State = IndustrialLampState.BlinkingFast, IsOn = true };
        var alarm = new BacklitAlarmIndicator { IsConditionActive = true };
        var annunciator = new AlarmAnnunciator { IsActive = true };
        var marquee = new LedMarqueeDisplay { Text = "RUN", IsRunning = true };
        Assert.Equal(before, clock.ActiveCount);
        host.Children.AddRange(new Control[] { a, b, alarm, annunciator, marquee });
        Assert.Equal(before + 5, clock.ActiveCount);
        Assert.True(clock.IsDriverRunning);
        a.State = IndustrialLampState.Fault;
        b.State = IndustrialLampState.Normal;
        alarm.Acknowledge(); annunciator.Acknowledge(); marquee.IsRunning = false;
        Assert.Equal(before, clock.ActiveCount);
        Assert.Equal(before > 0, clock.IsDriverRunning);
        marquee.IsRunning = true; b.State = IndustrialLampState.BlinkingSlow;
        Assert.Equal(before + 2, clock.ActiveCount);
        host.Children.Clear();
        Assert.Equal(before, clock.ActiveCount);
        Assert.Equal(before > 0, clock.IsDriverRunning);
    });

    [Fact]
    public Task LevelMeterPeakAndDiagramAnimationReleaseSharedSubscriptions() => InWindow((window, host) =>
    {
        var clock = SharedDispatcherClock.For(window.Dispatcher);
        var before = clock.ActiveCount;
        var channel = new LevelMeterChannel { Value = 80 };
        var meter = new LevelMeter { Channels = new() { channel }, PeakHoldSeconds = 1 };
        var diagram = new IndustrialDiagram();
        diagram.Document!.Nodes.Add(new DiagramNode("pump") { AlarmSeverity = DiagramAlarmSeverity.Critical });
        host.Children.AddRange(new Control[] { meter, diagram });
        window.UpdateLayout();
        Assert.Equal(before + 1, clock.ActiveCount);
        channel.Value = 20;
        Assert.Equal(before + 2, clock.ActiveCount);
        meter.ShowPeak = false;
        diagram.IsAnimationEnabled = false;
        Assert.Equal(before, clock.ActiveCount);
        diagram.IsAnimationEnabled = true;
        Assert.Equal(before + 1, clock.ActiveCount);
        host.Children.Clear(); Assert.Equal(before, clock.ActiveCount);
    });

    [Fact]
    public Task PidSchedulingDoesNotReplaceItsMonotonicDeadline() => InWindow((window, host) =>
    {
        var clock = SharedDispatcherClock.For(window.Dispatcher);
        var before = clock.ActiveCount;
        var requestClock = new RequestClock();
        var p = new PidFaceplate(requestClock)
        {
            IsCommandEnabled = true,
            Data = new(new(65.2), new(70), new(42.8), new(PidOperatingMode.Automatic), new(true, true, PidAllowedModes.All)),
            Configuration = new(new(0, 100), new(0, 100), "°C", "%", new(10, 90)),
            PendingTimeout = TimeSpan.FromSeconds(5)
        };
        p.CommandRequested += (_, _) => { };
        host.Children.Add(p);
        Assert.True(p.TryRequestSetpoint(75));
        Assert.Equal(before + 1, clock.ActiveCount);
        Assert.True(p.IsPendingTimerRunning);
        requestClock.Now = TimeSpan.FromSeconds(4).Ticks;
        Assert.False(p.CheckPendingTimeout());
        requestClock.Now = TimeSpan.FromSeconds(5).Ticks;
        Assert.True(p.CheckPendingTimeout());
        Assert.Equal(PidCommandOutcome.NotConfirmed, p.CommandProgress.Outcome);
        Assert.Equal(70d, p.Data.Setpoint.Value);
        Assert.Equal(before, clock.ActiveCount);
    });

    private sealed class RequestClock : TimeProvider
    {
        internal long Now { get; set; }
        public override long TimestampFrequency => TimeSpan.TicksPerSecond;
        public override long GetTimestamp() => Now;
    }
}
