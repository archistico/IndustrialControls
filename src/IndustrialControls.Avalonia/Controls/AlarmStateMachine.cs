namespace IndustrialControls.Avalonia.Controls;

/// <summary>
/// Shared, side-effect-free alarm transition rules. The two Avalonia adapters own
/// their public properties and apply effects in their established notification order.
/// </summary>
internal static class AlarmStateMachine
{
    /// <summary>Memory effect of a process condition edge.</summary>
    internal enum MemoryTransition
    {
        None,
        Latch,
        Release
    }

    /// <summary>Evaluate the condition edge, not the operator acknowledgement.</summary>
    internal static MemoryTransition ConditionChanged(bool previousActive, bool active, bool latched)
    {
        if (active && !previousActive)
            return MemoryTransition.Latch;
        if (!active && previousActive && !latched)
            return MemoryTransition.Release;
        return MemoryTransition.None;
    }

    /// <summary>ACK is a new transition only for active or remembered alarms.</summary>
    internal static bool CanAcknowledge(bool active, bool hasLatchedAlarm, bool acknowledged) =>
        (active || hasLatchedAlarm) && !acknowledged;

    /// <summary>RESET releases only a returned, acknowledged memory.</summary>
    internal static bool CanReset(bool active, bool hasLatchedAlarm, bool acknowledged) =>
        !active && hasLatchedAlarm && acknowledged;

    /// <summary>Changing latching must not discard an outstanding acknowledgement.</summary>
    internal static bool ShouldReleaseReturned(bool latched, bool active, bool hasLatchedAlarm, bool acknowledged) =>
        !latched && CanReset(active, hasLatchedAlarm, acknowledged);

    /// <summary>Derive presentation without mutating process or memory state.</summary>
    internal static AlarmIndicatorVisualState VisualState(bool enabled, bool active, bool hasLatchedAlarm, bool acknowledged)
    {
        if (!enabled)
            return AlarmIndicatorVisualState.Disabled;
        if (active)
            return acknowledged ? AlarmIndicatorVisualState.AcknowledgedActive : AlarmIndicatorVisualState.NewAlarm;
        if (hasLatchedAlarm)
            return acknowledged ? AlarmIndicatorVisualState.ReadyToReset : AlarmIndicatorVisualState.ReturnedUnacknowledged;
        return AlarmIndicatorVisualState.Clear;
    }

    /// <summary>Legacy English labels; localization is outside F2.</summary>
    internal static string StateText(AlarmIndicatorVisualState state) => state switch
    {
        AlarmIndicatorVisualState.NewAlarm => "NEW ALARM",
        AlarmIndicatorVisualState.AcknowledgedActive => "ACK / ACTIVE",
        AlarmIndicatorVisualState.ReturnedUnacknowledged => "RETURNED / ACK",
        AlarmIndicatorVisualState.ReadyToReset => "READY TO RESET",
        AlarmIndicatorVisualState.Disabled => "UNAVAILABLE",
        _ => "CLEAR"
    };

    /// <summary>Only pending acknowledgement states request a visual flash.</summary>
    internal static bool ShouldFlash(AlarmIndicatorVisualState state) =>
        state is AlarmIndicatorVisualState.NewAlarm or AlarmIndicatorVisualState.ReturnedUnacknowledged;
}
