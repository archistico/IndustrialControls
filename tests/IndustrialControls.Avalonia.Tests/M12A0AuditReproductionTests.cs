using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using IndustrialControls.Avalonia.Controls;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

// Contract tests: failures on the unmodified A5C baseline are diagnostic evidence,
// not accepted release results. The actual OS window-deactivation test is manual.
[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12A0AuditReproductionTests
{
    private sealed record AlarmProbe(
        Control Control, StyledProperty<bool> Condition, StyledProperty<bool> Ack,
        Action Activate, Action Clear, Func<bool> Reset);

    private static AlarmProbe CreateAlarm(bool backlit)
    {
        if (backlit)
        {
            var alarm = new BacklitAlarmIndicator();
            return new(alarm, BacklitAlarmIndicator.IsConditionActiveProperty,
                BacklitAlarmIndicator.IsAcknowledgedProperty, alarm.Activate,
                alarm.ClearCondition, alarm.Reset);
        }

        var legacy = new AlarmAnnunciator();
        return new(legacy, AlarmAnnunciator.IsActiveProperty,
            AlarmAnnunciator.IsAcknowledgedProperty, legacy.Activate,
            legacy.Clear, legacy.TryReset);
    }

    // A real local-priority one-way observable binding, using the same API as
    // PresentationRegressionTests. The source is independent of the alarm.
    private static void Publish(Button source, bool value)
    {
        source.IsEnabled = value;
        Dispatcher.UIThread.RunJobs();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public Task AckBindingSurvivesProcessReactivation(bool backlit) => InWindow((_, host) =>
    {
        var probe = CreateAlarm(backlit);
        host.Children.Add(probe.Control);
        var condition = new Button { IsEnabled = false };
        var ack = new Button { IsEnabled = false };
        using var conditionBinding = probe.Control.Bind(probe.Condition, condition.GetObservable(InputElement.IsEnabledProperty));
        Publish(condition, true);
        Assert.True(probe.Control.GetValue(probe.Condition));
        using var ackBinding = probe.Control.Bind(probe.Ack, ack.GetObservable(InputElement.IsEnabledProperty));
        Publish(ack, true);
        Assert.True(probe.Control.GetValue(probe.Ack));
        Publish(condition, false);
        Assert.False(probe.Control.GetValue(probe.Condition));
        Publish(condition, true);
        Assert.True(probe.Control.GetValue(probe.Condition));
        Assert.False(probe.Control.GetValue(probe.Ack));
        Assert.True(ack.IsEnabled); // the control must not write back to the source
        Publish(ack, false);
        Publish(ack, true);
        Assert.True(probe.Control.GetValue(probe.Ack), "M2: host ACK no longer reaches the alarm after reactivation.");
    });

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public Task ConditionBindingSurvivesActivate(bool backlit) => InWindow((_, host) =>
    {
        var probe = CreateAlarm(backlit);
        host.Children.Add(probe.Control);
        var source = new Button { IsEnabled = false };
        using var binding = probe.Control.Bind(probe.Condition, source.GetObservable(InputElement.IsEnabledProperty));
        Assert.False(probe.Control.GetValue(probe.Condition));
        probe.Activate();
        Assert.True(probe.Control.GetValue(probe.Condition));
        Assert.False(source.IsEnabled);
        Publish(source, true);
        Publish(source, false);
        Assert.False(probe.Control.GetValue(probe.Condition), "M2: host return no longer reaches the alarm after Activate().");
    });

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public Task ConditionBindingSurvivesClear(bool backlit) => InWindow((_, host) =>
    {
        var probe = CreateAlarm(backlit);
        host.Children.Add(probe.Control);
        var source = new Button { IsEnabled = false };
        using var binding = probe.Control.Bind(probe.Condition, source.GetObservable(InputElement.IsEnabledProperty));
        Publish(source, true);
        Assert.True(probe.Control.GetValue(probe.Condition));
        probe.Clear();
        Assert.False(probe.Control.GetValue(probe.Condition));
        Assert.True(source.IsEnabled);
        Publish(source, false);
        Publish(source, true);
        Assert.True(probe.Control.GetValue(probe.Condition), "M2: host activation no longer reaches the alarm after Clear().");
    });

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public Task AckBindingSurvivesReset(bool backlit) => InWindow((_, host) =>
    {
        var probe = CreateAlarm(backlit);
        host.Children.Add(probe.Control);
        probe.Activate();
        probe.Clear();
        var ack = new Button { IsEnabled = false };
        using var binding = probe.Control.Bind(probe.Ack, ack.GetObservable(InputElement.IsEnabledProperty));
        Publish(ack, true);
        Assert.True(probe.Control.GetValue(probe.Ack));
        Assert.True(probe.Reset());
        Assert.False(probe.Control.GetValue(probe.Ack));
        Assert.True(ack.IsEnabled);
        Publish(ack, false);
        Publish(ack, true);
        Assert.True(probe.Control.GetValue(probe.Ack), "M2: host ACK no longer reaches the alarm after Reset().");
    });

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public Task AckBindingSurvivesNonLatchedReturn(bool backlit) => InWindow((_, host) =>
    {
        var probe = CreateAlarm(backlit);
        if (probe.Control is BacklitAlarmIndicator window) window.IsLatched = false;
        else ((AlarmAnnunciator)probe.Control).IsLatched = false;
        host.Children.Add(probe.Control);
        var condition = new Button { IsEnabled = false };
        var ack = new Button { IsEnabled = false };
        using var conditionBinding = probe.Control.Bind(probe.Condition, condition.GetObservable(InputElement.IsEnabledProperty));
        Publish(condition, true);
        Assert.True(probe.Control.GetValue(probe.Condition));
        using var ackBinding = probe.Control.Bind(probe.Ack, ack.GetObservable(InputElement.IsEnabledProperty));
        Publish(ack, true);
        Assert.True(probe.Control.GetValue(probe.Ack));
        Publish(condition, false);
        Assert.False(probe.Control.GetValue(probe.Condition));
        Assert.False(probe.Control.GetValue(probe.Ack));
        Assert.True(ack.IsEnabled);
        Publish(ack, false);
        Publish(ack, true);
        Assert.True(probe.Control.GetValue(probe.Ack), "M2: host ACK no longer reaches the alarm after non-latched return.");
    });

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public Task SpringKeyHoldReleasesOnceOnAvailabilityLoss(bool interlock) => InWindow((window, host) =>
    {
        var spring = new SpringReturnSwitch();
        host.Children.Add(spring);
        window.UpdateLayout();
        Assert.True(spring.Focus());
        var centers = 0;
        spring.PropertyChanged += (_, e) =>
        {
            if (e.Property == SpringReturnSwitch.PositionProperty && spring.Position == SpringReturnPosition.Center)
                centers++;
        };
        window.KeyPressQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
        Assert.Equal(SpringReturnPosition.Right, spring.Position);
        if (interlock) spring.IsInterlocked = true;
        else host.IsEnabled = false;
        Assert.Equal(SpringReturnPosition.Center, spring.Position);
        if (interlock) spring.IsInterlocked = false;
        else host.IsEnabled = true;
        window.KeyReleaseQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
        Assert.Equal(SpringReturnPosition.Center, spring.Position);
        Assert.Equal(1, centers);
        Assert.True(spring.Focus());
        window.KeyPressQwerty(PhysicalKey.ArrowLeft, RawInputModifiers.None);
        Assert.Equal(SpringReturnPosition.Left, spring.Position);
        window.KeyReleaseQwerty(PhysicalKey.ArrowLeft, RawInputModifiers.None);
        Assert.Equal(SpringReturnPosition.Center, spring.Position);
        Assert.Equal(2, centers);
    });

    [Fact]
    public Task SpringPointerHoldReleasesOnceOnDetach() => InWindow((window, host) =>
    {
        var spring = new SpringReturnSwitch
        {
            Height = 80,
            Template = new FuncControlTemplate<SpringReturnSwitch>((_, _) => new Border { Background = Brushes.Transparent })
        };
        host.Children.Add(spring);
        window.UpdateLayout();
        var centers = 0;
        spring.PropertyChanged += (_, e) =>
        {
            if (e.Property == SpringReturnSwitch.PositionProperty && spring.Position == SpringReturnPosition.Center)
                centers++;
        };
        var point = new Point(20, 40);
        window.MouseDown(point, MouseButton.Left, RawInputModifiers.None);
        Assert.Equal(SpringReturnPosition.Left, spring.Position);
        host.Children.Remove(spring);
        Assert.Equal(SpringReturnPosition.Center, spring.Position);
        window.MouseUp(point, MouseButton.Left, RawInputModifiers.None);
        Assert.Equal(1, centers);
    });
}
