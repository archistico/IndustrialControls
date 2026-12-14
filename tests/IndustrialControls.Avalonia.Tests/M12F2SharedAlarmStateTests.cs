using Avalonia.Controls;
using IndustrialControls.Avalonia.Controls;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12F2SharedAlarmStateTests
{
    private static readonly bool[] Bits = [false, true];

    [Fact]
    public void VisualTruthTableCoversEveryInputCombination()
    {
        // Independent expected table: bit 2 = active, bit 1 = memory, bit 0 = ACK.
        AlarmIndicatorVisualState[] enabledStates =
        [
            AlarmIndicatorVisualState.Clear, AlarmIndicatorVisualState.Clear,
            AlarmIndicatorVisualState.ReturnedUnacknowledged, AlarmIndicatorVisualState.ReadyToReset,
            AlarmIndicatorVisualState.NewAlarm, AlarmIndicatorVisualState.AcknowledgedActive,
            AlarmIndicatorVisualState.NewAlarm, AlarmIndicatorVisualState.AcknowledgedActive
        ];
        foreach (var enabled in Bits)
        for (var mask = 0; mask < enabledStates.Length; mask++)
        {
            var expected = enabled ? enabledStates[mask] : AlarmIndicatorVisualState.Disabled;
            Assert.Equal(expected, AlarmStateMachine.VisualState(enabled, (mask & 4) != 0,
                (mask & 2) != 0, (mask & 1) != 0));
        }
        (AlarmIndicatorVisualState State, string Text, bool Flash)[] presentation =
        [
            (AlarmIndicatorVisualState.Clear, "CLEAR", false),
            (AlarmIndicatorVisualState.NewAlarm, "NEW ALARM", true),
            (AlarmIndicatorVisualState.AcknowledgedActive, "ACK / ACTIVE", false),
            (AlarmIndicatorVisualState.ReturnedUnacknowledged, "RETURNED / ACK", true),
            (AlarmIndicatorVisualState.ReadyToReset, "READY TO RESET", false),
            (AlarmIndicatorVisualState.Disabled, "UNAVAILABLE", false)
        ];
        foreach (var row in presentation)
        {
            Assert.Equal(row.Text, AlarmStateMachine.StateText(row.State));
            Assert.Equal(row.Flash, AlarmStateMachine.ShouldFlash(row.State));
        }
    }

    [Fact]
    public void ConditionEdgesCoverEveryLatchingCombination()
    {
        AlarmStateMachine.MemoryTransition[] expected =
        [
            AlarmStateMachine.MemoryTransition.None, AlarmStateMachine.MemoryTransition.None,
            AlarmStateMachine.MemoryTransition.Latch, AlarmStateMachine.MemoryTransition.Latch,
            AlarmStateMachine.MemoryTransition.Release, AlarmStateMachine.MemoryTransition.None,
            AlarmStateMachine.MemoryTransition.None, AlarmStateMachine.MemoryTransition.None
        ];
        for (var mask = 0; mask < expected.Length; mask++)
            Assert.Equal(expected[mask], AlarmStateMachine.ConditionChanged((mask & 4) != 0,
                (mask & 2) != 0, (mask & 1) != 0));
    }

    [Fact]
    public void CommandAndReturnedReleaseGuardsCoverEveryCombination()
    {
        // bit 2 = active, bit 1 = memory, bit 0 = ACK.
        bool[] ackAllowed = [false, false, true, false, true, false, true, false];
        bool[] resetAllowed = [false, false, false, true, false, false, false, false];
        for (var mask = 0; mask < ackAllowed.Length; mask++)
        {
            var active = (mask & 4) != 0;
            var memory = (mask & 2) != 0;
            var ack = (mask & 1) != 0;
            Assert.Equal(ackAllowed[mask], AlarmStateMachine.CanAcknowledge(active, memory, ack));
            Assert.Equal(resetAllowed[mask], AlarmStateMachine.CanReset(active, memory, ack));
            foreach (var latched in Bits)
                Assert.Equal(!latched && resetAllowed[mask],
                    AlarmStateMachine.ShouldReleaseReturned(latched, active, memory, ack));
        }
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public Task ProcessReturnAndOperatorCommandsPreserveBothContracts(bool latched, bool acknowledgeFirst) => InWindow((_, host) =>
    {
        var pair = new AlarmPair(host, latched);
        pair.Check(AlarmIndicatorVisualState.Clear, active: false, memory: false, ack: false);
        pair.Ack(false);
        pair.Reset(false);
        pair.SetCondition(true);
        pair.Check(AlarmIndicatorVisualState.NewAlarm, active: true, memory: true, ack: false);
        pair.Reset(false);
        if (acknowledgeFirst)
        {
            pair.Ack(true);
            pair.Check(AlarmIndicatorVisualState.AcknowledgedActive, active: true, memory: true, ack: true);
            pair.Ack(false);
            pair.Reset(false);
        }
        pair.SetCondition(false);
        if (!latched)
        {
            pair.Check(AlarmIndicatorVisualState.Clear, active: false, memory: false, ack: false);
            pair.Ack(false);
            pair.Reset(false);
        }
        else
        {
            if (!acknowledgeFirst)
            {
                pair.Check(AlarmIndicatorVisualState.ReturnedUnacknowledged, active: false, memory: true, ack: false);
                pair.Reset(false);
                pair.Ack(true);
            }
            pair.Check(AlarmIndicatorVisualState.ReadyToReset, active: false, memory: true, ack: true);
            pair.Ack(false);
            pair.Reset(true);
            pair.Check(AlarmIndicatorVisualState.Clear, active: false, memory: false, ack: false);
        }
        pair.SetCondition(true);
        pair.Check(AlarmIndicatorVisualState.NewAlarm, active: true, memory: true, ack: false);
    });

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public Task LatchingDisabledAfterReturnDoesNotDiscardPendingAck(bool acknowledgeFirst) => InWindow((_, host) =>
    {
        var pair = new AlarmPair(host, true);
        pair.SetCondition(true);
        if (acknowledgeFirst) pair.Ack(true);
        pair.SetCondition(false);
        pair.Legacy.IsLatched = false;
        pair.Backlit.IsLatched = false;
        if (!acknowledgeFirst)
        {
            pair.Check(AlarmIndicatorVisualState.ReturnedUnacknowledged, active: false, memory: true, ack: false);
            pair.Reset(false);
            pair.Ack(true);
        }
        pair.Check(AlarmIndicatorVisualState.Clear, active: false, memory: false, ack: false);
        pair.Reset(false);
    });

    [Fact]
    public Task DisabledPresentationDoesNotSuppressHostUpdatesOrEraseMemory() => InWindow((_, host) =>
    {
        var pair = new AlarmPair(host, true);
        pair.Legacy.IsEnabled = false;
        pair.Backlit.IsEnabled = false;
        pair.SetCondition(true);
        pair.Check(AlarmIndicatorVisualState.Disabled, active: true, memory: true, ack: false);
        // The preexisting programmatic ACK/RESET contract does not gate on IsEnabled.
        pair.Ack(true);
        pair.Reset(false);
        pair.SetCondition(false);
        pair.Check(AlarmIndicatorVisualState.Disabled, active: false, memory: true, ack: true);
        pair.Legacy.IsEnabled = true;
        pair.Backlit.IsEnabled = true;
        pair.Check(AlarmIndicatorVisualState.ReadyToReset, active: false, memory: true, ack: true);
        pair.Reset(true);
        pair.Check(AlarmIndicatorVisualState.Clear, active: false, memory: false, ack: false);
    });

    [Fact]
    public Task RepeatedHostActivatePreservesIntentionalLegacyDifference() => InWindow((_, host) =>
    {
        var pair = new AlarmPair(host, true);
        pair.Legacy.Activate();
        pair.Backlit.Activate();
        pair.Ack(true);
        pair.Legacy.Activate();
        pair.Backlit.Activate();
        Assert.Equal(AlarmIndicatorVisualState.NewAlarm, pair.Legacy.VisualState);
        Assert.Equal(AlarmIndicatorVisualState.AcknowledgedActive, pair.Backlit.VisualState);
        Assert.False(pair.Legacy.IsAcknowledged);
        Assert.True(pair.Backlit.IsAcknowledged);
        Assert.True(pair.Legacy.IsActive);
        Assert.True(pair.Backlit.IsConditionActive);
        Assert.True(pair.Legacy.HasLatchedAlarm);
        Assert.True(pair.Backlit.HasLatchedAlarm);
        pair.Legacy.Clear();
        pair.Backlit.ClearCondition();
        pair.SetCondition(true);
        pair.Check(AlarmIndicatorVisualState.NewAlarm, active: true, memory: true, ack: false);
    });

    [Fact]
    public Task SharedStatesRetainDifferentPhysicalLampOpacities() => InWindow((_, host) =>
    {
        var pair = new AlarmPair(host, true);
        void Opacity(double legacy, double backlit)
        {
            Assert.Equal(legacy, pair.Legacy.LampOpacity, 6);
            Assert.Equal(backlit, pair.Backlit.EffectiveOpacity, 6);
        }
        Opacity(.16, .18);
        pair.SetCondition(true);
        pair.Legacy.ApplyBlinkPhase(true);
        pair.Backlit.ApplyBlinkPhase(true);
        Opacity(1, 1);
        pair.Legacy.ApplyBlinkPhase(false);
        pair.Backlit.ApplyBlinkPhase(false);
        Opacity(.20, .24);
        pair.Ack(true);
        Opacity(.88, .88);
        pair.SetCondition(false);
        Opacity(.34, .52);
        pair.Legacy.IsEnabled = false;
        pair.Backlit.IsEnabled = false;
        Opacity(.08, .10);
    });

    private sealed class AlarmPair
    {
        internal AlarmAnnunciator Legacy { get; }
        internal BacklitAlarmIndicator Backlit { get; }

        internal AlarmPair(StackPanel host, bool latched)
        {
            Legacy = new AlarmAnnunciator { IsLatched = latched };
            Backlit = new BacklitAlarmIndicator { IsLatched = latched };
            host.Children.Add(Legacy);
            host.Children.Add(Backlit);
        }

        internal void SetCondition(bool value)
        {
            Legacy.IsActive = value;
            Backlit.IsConditionActive = value;
        }

        internal void Ack(bool expected)
        {
            Assert.Equal(expected, Legacy.TryAcknowledge());
            Assert.Equal(expected, Backlit.Acknowledge());
        }

        internal void Reset(bool expected)
        {
            Assert.Equal(expected, Legacy.TryReset());
            Assert.Equal(expected, Backlit.Reset());
        }

        internal void Check(AlarmIndicatorVisualState state, bool active, bool memory, bool ack)
        {
            Assert.Equal(active, Legacy.IsActive);
            Assert.Equal(active, Backlit.IsConditionActive);
            Assert.Equal(memory, Legacy.HasLatchedAlarm);
            Assert.Equal(memory, Backlit.HasLatchedAlarm);
            Assert.Equal(ack, Legacy.IsAcknowledged);
            Assert.Equal(ack, Backlit.IsAcknowledged);
            Assert.Equal(state, Legacy.VisualState);
            Assert.Equal(state, Backlit.VisualState);
            Assert.Equal(Legacy.StateText, Backlit.StateText);
            var flash = state is AlarmIndicatorVisualState.NewAlarm or AlarmIndicatorVisualState.ReturnedUnacknowledged;
            Assert.Equal(flash, Legacy.ShouldFlash);
            Assert.Equal(flash, Backlit.ShouldFlash);
        }
    }
}
