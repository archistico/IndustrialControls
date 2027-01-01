using Avalonia;
using Avalonia.Automation;
using IndustrialControls.Avalonia.Controls;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class HostAlarmTests
{
    private static readonly AlarmSnapshot Active = new("A", 1, 0, DateTimeOffset.UnixEpoch,
        AlarmPriority.Critical, "LOW PRESSURE", IsActive: true, HasLatchedAlarm: true,
        IsAcknowledged: false, CanAcknowledge: true, CanReset: false);

    [Fact]
    public Task ReconnectDirectlyToReturnedUnacknowledged() => InWindow((_, host) =>
    {
        var panel = new AlarmIndicatorPanel();
        var first = new BacklitAlarmIndicator { IsLatched = false };
        var second = new AlarmAnnunciator { IsLatched = false };
        panel.Indicators.Add(first);
        host.Children.Add(panel);
        host.Children.Add(second);
        var requests = new List<AlarmActionRequest>();
        first.ActionRequested += requests.Add;
        second.ActionRequested += requests.Add;
        var returned = Active with { IsActive = false };
        first.HostSnapshot = second.HostSnapshot = returned;
        Assert.Equal("A", first.AlarmId);
        Assert.Equal(returned.Message, first.Text);
        Assert.Equal(returned.Message, second.Text);
        Assert.Equal(returned.Message, AutomationProperties.GetName(first));
        Assert.Equal(returned.Priority, first.Priority);
        Assert.Equal(returned.Priority, second.Priority);
        Assert.Equal(AlarmIndicatorVisualState.ReturnedUnacknowledged, first.VisualState);
        Assert.Equal(first.VisualState, second.VisualState);
        Assert.True(first.ShouldFlash && second.ShouldFlash);
        Assert.Equal(1, panel.UnacknowledgedCount);
        Assert.Equal(0, panel.ActiveConditionCount);
        Assert.Empty(requests);
        Assert.True(first.Acknowledge());
        Assert.True(second.TryAcknowledge());
        Assert.Equal(2, requests.Count);
        Assert.False(first.IsAcknowledged || second.IsAcknowledged);
        var ready = returned with { Revision = 1, IsAcknowledged = true, CanReset = true };
        first.HostSnapshot = second.HostSnapshot = ready;
        Assert.Equal(AlarmIndicatorVisualState.ReadyToReset, first.VisualState);
        Assert.Equal(first.VisualState, second.VisualState);
        Assert.Equal(0, panel.UnacknowledgedCount);
        Assert.Equal(1, panel.ResetAll());
        Assert.True(second.TryReset());
        Assert.Equal(new AlarmActionRequest("A", 1, 1, AlarmAction.Reset), requests[3]);
        Assert.True(first.HasLatchedAlarm && second.HasLatchedAlarm);
        first.HostSnapshot = second.HostSnapshot = ready with
            { Revision = 2, HasLatchedAlarm = false, IsAcknowledged = false };
        Assert.Equal(AlarmIndicatorVisualState.Clear, first.VisualState);
        Assert.Equal(first.VisualState, second.VisualState);
        Assert.Equal(4, requests.Count);
    });

    [Fact]
    public Task LateAcknowledgementCannotAffectNextOccurrence() => InWindow((_, _) =>
    {
        var first = new BacklitAlarmIndicator { HostSnapshot = Active };
        var second = new AlarmAnnunciator { HostSnapshot = Active };
        var requests = new List<AlarmActionRequest>();
        first.ActionRequested += requests.Add;
        second.ActionRequested += requests.Add;
        Assert.True(first.Acknowledge());
        Assert.True(second.TryAcknowledge());
        Assert.All(requests, r => Assert.Equal(new AlarmActionRequest("A", 1, 0, AlarmAction.Acknowledge), r));
        first.HostSnapshot = second.HostSnapshot = Active with { Revision = 1, IsActive = false };
        var next = Active with { OccurrenceId = 2, OccurredAt = Active.OccurredAt.AddSeconds(1) };
        first.HostSnapshot = second.HostSnapshot = next;
        var late = Active with { Revision = 100, IsAcknowledged = true };
        Assert.False(first.TryApplySnapshot(late));
        Assert.False(second.TryApplySnapshot(late));
        Assert.Same(next, first.HostSnapshot);
        Assert.Same(next, second.HostSnapshot);
        Assert.Equal(AlarmIndicatorVisualState.NewAlarm, first.VisualState);
        Assert.Equal(first.VisualState, second.VisualState);
        Assert.Equal(2, requests.Count);
    });

    [Fact]
    public Task HostIsAuthoritativeAndSimulationCannotClearItsCondition() => InWindow((_, _) =>
    {
        var panel = new AlarmIndicatorPanel();
        var first = new BacklitAlarmIndicator();
        var second = new AlarmAnnunciator();
        panel.Indicators.Add(first);
        first.HostSnapshot = second.HostSnapshot = Active;
        Assert.False(first.Acknowledge());
        Assert.False(second.TryAcknowledge());
        first.ActionRequested += _ => Assert.Fail("Unexpected request");
        second.ActionRequested += _ => Assert.Fail("Unexpected request");
        first.HostSnapshot = second.HostSnapshot = Active with { Revision = 1, CanAcknowledge = false };
        Assert.Equal(0, panel.AcknowledgeAll());
        Assert.False(second.TryAcknowledge());
        Assert.False(panel.Activate("A"));
        Assert.Equal(0, panel.ClearAllConditions());
        first.ClearCondition();
        second.Clear();
        Assert.True(first.IsConditionActive && second.IsActive);
        first.HostSnapshot = second.HostSnapshot = Active with { Revision = 2, IsAcknowledged = true, CanReset = true };
        first.Activate();
        second.Activate();
        Assert.Equal(AlarmIndicatorVisualState.AcknowledgedActive, first.VisualState);
        Assert.Equal(first.VisualState, second.VisualState);
        Assert.False(first.Reset());
        Assert.False(second.TryReset());
        Assert.False(first.TryApplySnapshot(Active with { Revision = 2 }));
        Assert.False(second.TryApplySnapshot(Active with { AlarmId = "B", Revision = 3 }));
    });

    [Fact]
    public Task BulkAcknowledgementSkipsReplacedAndRemovedOccurrences() => InWindow((_, _) =>
    {
        var panel = new AlarmIndicatorPanel();
        var first = new BacklitAlarmIndicator { HostSnapshot = Active };
        var next = new BacklitAlarmIndicator { HostSnapshot = Active with { AlarmId = "B" } };
        var removed = new BacklitAlarmIndicator { HostSnapshot = Active with { AlarmId = "C" } };
        panel.Indicators.Add(first);
        panel.Indicators.Add(next);
        panel.Indicators.Add(removed);
        first.ActionRequested += _ =>
        {
            next.HostSnapshot = Active with { AlarmId = "B", OccurrenceId = 2 };
            panel.Indicators.Remove(removed);
        };
        next.ActionRequested += _ => Assert.Fail("New occurrence");
        removed.ActionRequested += _ => Assert.Fail("Removed occurrence");
        Assert.Equal(1, panel.AcknowledgeAll());
        Assert.Equal(2, panel.UnacknowledgedCount);
    });

    [Fact]
    public Task ImmediateHostResponseCommitsOnlyOnceAndNeverEchoes() => InWindow((_, _) =>
    {
        var first = new BacklitAlarmIndicator { HostSnapshot = Active };
        var second = new AlarmAnnunciator { HostSnapshot = Active };
        int requests = 0;
        void Respond(AlarmActionRequest request)
        {
            Assert.Equal(1, ++requests);
            Assert.Equal(AlarmAction.Acknowledge, request.Action);
            first.HostSnapshot = second.HostSnapshot = Active with { Revision = 1, IsAcknowledged = true };
        }
        first.ActionRequested += Respond;
        second.ActionRequested += Respond;
        Assert.True(second.TryAcknowledge());
        Assert.Equal(AlarmIndicatorVisualState.AcknowledgedActive, first.VisualState);
        Assert.Equal(first.VisualState, second.VisualState);
        Assert.False(first.Acknowledge());
        Assert.False(second.TryAcknowledge());
        Assert.Equal(1, requests);
    });

    [Fact]
    public Task DisabledControlsTrackSnapshotsWithoutSendingRequests() => InWindow((_, _) =>
    {
        var first = new BacklitAlarmIndicator { IsEnabled = false, HostSnapshot = Active };
        var second = new AlarmAnnunciator { IsEnabled = false, HostSnapshot = Active };
        first.ActionRequested += _ => Assert.Fail("Disabled request");
        second.ActionRequested += _ => Assert.Fail("Disabled request");
        Assert.False(first.Acknowledge());
        Assert.False(second.TryAcknowledge());
        first.HostSnapshot = second.HostSnapshot = Active with { Revision = 1, IsActive = false };
        Assert.Equal(AlarmIndicatorVisualState.Disabled, first.VisualState);
        Assert.Equal(first.VisualState, second.VisualState);
        first.IsEnabled = second.IsEnabled = true;
        Assert.Equal(AlarmIndicatorVisualState.ReturnedUnacknowledged, first.VisualState);
        Assert.Equal(first.VisualState, second.VisualState);
    });

    [Fact]
    public Task RestoresLiveBindingAfterHostControl() => InWindow((_, _) =>
    {
        var source = new BacklitAlarmIndicator();
        var target = new BacklitAlarmIndicator();
        using var binding = target.Bind(BacklitAlarmIndicator.IsConditionActiveProperty,
            source.GetObservable(BacklitAlarmIndicator.IsConditionActiveProperty));
        target.HostSnapshot = Active with { IsActive = false, HasLatchedAlarm = false };
        source.Activate();
        Assert.False(target.IsConditionActive);
        Assert.Equal(AlarmIndicatorVisualState.Clear, target.VisualState);
        target.HostSnapshot = null;
        Assert.True(target.IsConditionActive);
        Assert.Equal(AlarmIndicatorVisualState.NewAlarm, target.VisualState);
        source.ClearCondition();
        Assert.Equal(AlarmIndicatorVisualState.ReturnedUnacknowledged, target.VisualState);
    });

    [Fact]
    public Task DetachingSnapshotRestoresBindingsAndIndependentMemory() => InWindow((_, _) =>
    {
        var source = new BacklitAlarmIndicator();
        var first = new BacklitAlarmIndicator { Text = "LOCAL" };
        var second = new AlarmAnnunciator { Text = "LOCAL" };
        second.Activate();
        second.Clear();
        using var binding = first.Bind(BacklitAlarmIndicator.HostSnapshotProperty,
            source.GetObservable(BacklitAlarmIndicator.HostSnapshotProperty));
        source.HostSnapshot = second.HostSnapshot = Active;
        Assert.True(first.IsConditionActive);
        first.Text = second.Text = "UPDATED";
        Assert.Equal(Active.Message, first.Text);
        Assert.Equal(Active.Message, second.Text);
        source.HostSnapshot = second.HostSnapshot = null;
        Assert.Equal("UPDATED", first.Text);
        Assert.Equal("UPDATED", second.Text);
        Assert.Equal(AlarmIndicatorVisualState.Clear, first.VisualState);
        Assert.Equal(AlarmIndicatorVisualState.ReturnedUnacknowledged, second.VisualState);
        first.Activate();
        Assert.True(first.Acknowledge());
        Assert.True(second.TryAcknowledge());
    });
}
