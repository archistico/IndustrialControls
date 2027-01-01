namespace IndustrialControls.Avalonia.Controls;

/// <summary>Complete host state. Occurrences increase per alarm, revisions per occurrence.</summary>
public sealed record AlarmSnapshot(
    string AlarmId, long OccurrenceId, long Revision, DateTimeOffset OccurredAt,
    AlarmPriority Priority, string Message, bool IsActive, bool HasLatchedAlarm,
    bool IsAcknowledged, bool CanAcknowledge, bool CanReset);

public enum AlarmAction { Acknowledge, Reset }

/// <summary>Intent only. The host checks identity, revision and permissions before applying it.</summary>
public sealed record AlarmActionRequest(string AlarmId, long OccurrenceId, long Revision, AlarmAction Action);

internal static class AlarmHost
{
    internal static bool Accepts(AlarmSnapshot? current, AlarmSnapshot? next)
    {
        if (next is null) return current is not null;
        if (string.IsNullOrWhiteSpace(next.AlarmId) || next.Message is null ||
            next.OccurrenceId < 0 || next.Revision < 0 || !Enum.IsDefined(next.Priority))
            return false;
        return current is null || (next.AlarmId == current.AlarmId &&
            (next.OccurrenceId > current.OccurrenceId ||
             (next.OccurrenceId == current.OccurrenceId && next.Revision > current.Revision)));
    }

    internal static bool Request(AlarmSnapshot state, AlarmAction action, Action<AlarmActionRequest>? send)
    {
        if (send is null) return false;
        var allowed = action switch
        {
            AlarmAction.Acknowledge => state.CanAcknowledge &&
                AlarmStateMachine.CanAcknowledge(state.IsActive, state.HasLatchedAlarm, state.IsAcknowledged),
            AlarmAction.Reset => state.CanReset &&
                AlarmStateMachine.CanReset(state.IsActive, state.HasLatchedAlarm, state.IsAcknowledged),
            _ => false
        };
        if (!allowed) return false;
        send(new AlarmActionRequest(state.AlarmId, state.OccurrenceId, state.Revision, action));
        return true;
    }
}
