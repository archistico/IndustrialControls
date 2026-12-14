using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;
using IndustrialControls.Avalonia.Controls;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

// Characterize existing contracts before sharing the internal alarm state machine in M12F2.
[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12B3AlarmOwnershipTests
{
    private static void Publish(Button source, bool value)
    {
        source.IsEnabled = value;
        Dispatcher.UIThread.RunJobs();
    }

    [Fact]
    public Task AckAndResetDoNotClearBoundProcessConditions() => InWindow((_, host) =>
    {
        var panel = new AlarmIndicatorPanel();
        var first = new BacklitAlarmIndicator { AlarmId = "A" };
        var second = new BacklitAlarmIndicator { AlarmId = "B" };
        panel.Indicators.Add(first);
        panel.Indicators.Add(second);
        host.Children.Add(panel);
        var sourceA = new Button { IsEnabled = false };
        var sourceB = new Button { IsEnabled = false };
        using var bindingA = first.Bind(BacklitAlarmIndicator.IsConditionActiveProperty,
            sourceA.GetObservable(InputElement.IsEnabledProperty));
        using var bindingB = second.Bind(BacklitAlarmIndicator.IsConditionActiveProperty,
            sourceB.GetObservable(InputElement.IsEnabledProperty));
        Publish(sourceA, true);
        Publish(sourceB, true);
        Assert.Equal(2, panel.ActiveConditionCount);
        Assert.Equal(2, panel.AcknowledgeAll());
        Assert.Equal(0, panel.AcknowledgeAll());
        Assert.Equal(0, panel.ResetAll());
        Assert.Equal(2, panel.ActiveConditionCount);
        Assert.True(sourceA.IsEnabled);
        Assert.True(sourceB.IsEnabled);
        Publish(sourceA, false);
        Assert.Equal(1, panel.ResetAll());
        Assert.Equal(1, panel.ActiveConditionCount);
        Assert.Equal(1, panel.LatchedAlarmCount);
        Assert.Equal(0, panel.UnacknowledgedCount);
        Assert.True(second.IsConditionActive);
        Assert.Equal(AlarmIndicatorVisualState.AcknowledgedActive, second.VisualState);
        Publish(sourceB, false);
        Assert.Equal(1, panel.ResetAll());
        Assert.Equal(0, panel.ActiveConditionCount);
        Assert.Equal(0, panel.LatchedAlarmCount);
    });

    [Fact]
    public Task HostClearPreservesConditionBindingsAndIndependentSources() => InWindow((_, host) =>
    {
        var panel = new AlarmIndicatorPanel();
        var first = new BacklitAlarmIndicator { IsLatched = true };
        var second = new BacklitAlarmIndicator { IsLatched = false };
        panel.Indicators.Add(first);
        panel.Indicators.Add(second);
        host.Children.Add(panel);
        var sourceA = new Button { IsEnabled = false };
        var sourceB = new Button { IsEnabled = false };
        using var bindingA = first.Bind(BacklitAlarmIndicator.IsConditionActiveProperty,
            sourceA.GetObservable(InputElement.IsEnabledProperty));
        using var bindingB = second.Bind(BacklitAlarmIndicator.IsConditionActiveProperty,
            sourceB.GetObservable(InputElement.IsEnabledProperty));
        Publish(sourceA, true);
        Publish(sourceB, true);
        // Deliberate host/simulation call, NOT an operator reset.
        Assert.Equal(2, panel.ClearAllConditions());
        Assert.Equal(0, panel.ActiveConditionCount);
        Assert.Equal(1, panel.LatchedAlarmCount);
        Assert.Equal(1, panel.UnacknowledgedCount);
        Assert.True(sourceA.IsEnabled);
        Assert.True(sourceB.IsEnabled);
        Publish(sourceA, false);
        Publish(sourceB, false);
        Publish(sourceA, true);
        Publish(sourceB, true);
        Assert.Equal(2, panel.ActiveConditionCount);
        Assert.True(first.IsConditionActive);
        Assert.True(second.IsConditionActive);
    });

    [Fact]
    public Task HostClearIsDistinctFromAckAndResetForMixedLatching() => InWindow((_, host) =>
    {
        var panel = new AlarmIndicatorPanel();
        var first = new BacklitAlarmIndicator { AlarmId = "A", IsLatched = true };
        var second = new BacklitAlarmIndicator { AlarmId = "B", IsLatched = false };
        panel.Indicators.Add(first);
        panel.Indicators.Add(second);
        host.Children.Add(panel);
        Assert.True(panel.Activate("A"));
        Assert.True(panel.Activate("B"));
        Assert.Equal(0, panel.ResetAll());
        Assert.Equal(2, panel.ClearAllConditions());
        Assert.Equal(0, panel.ClearAllConditions());
        Assert.Equal(0, panel.ActiveConditionCount);
        Assert.Equal(1, panel.LatchedAlarmCount);
        Assert.Equal(1, panel.UnacknowledgedCount);
        Assert.Equal(AlarmIndicatorVisualState.ReturnedUnacknowledged, first.VisualState);
        Assert.Equal(AlarmIndicatorVisualState.Clear, second.VisualState);
        Assert.Equal(0, panel.ResetAll());
        Assert.Equal(1, panel.AcknowledgeAll());
        Assert.Equal(1, panel.ResetAll());
        Assert.Equal(0, panel.LatchedAlarmCount);
        Assert.Equal(0, panel.UnacknowledgedCount);
    });

    [Fact]
    public Task LegacyRepeatedActivateRearmsAnAcknowledgedActiveAlarm() => InWindow((_, host) =>
    {
        var alarm = new AlarmAnnunciator();
        host.Children.Add(alarm);
        alarm.Activate();
        Assert.True(alarm.TryAcknowledge());
        alarm.Activate();
        Assert.True(alarm.IsActive);
        Assert.False(alarm.IsAcknowledged);
        Assert.Equal(AlarmIndicatorVisualState.NewAlarm, alarm.VisualState);
    });

    [Fact]
    public Task BacklitRepeatedActivatePreservesAnAcknowledgedActiveAlarm() => InWindow((_, host) =>
    {
        var alarm = new BacklitAlarmIndicator();
        host.Children.Add(alarm);
        alarm.Activate();
        Assert.True(alarm.Acknowledge());
        alarm.Activate();
        Assert.True(alarm.IsConditionActive);
        Assert.True(alarm.IsAcknowledged);
        Assert.Equal(AlarmIndicatorVisualState.AcknowledgedActive, alarm.VisualState);
    });
}
