namespace IndustrialControls.Avalonia.Controls;

/// <summary>Conditions for starting equipment and conditions monitored during operation are distinct.</summary>
public enum PermissivePhase { Startup, Running }
/// <summary>Diagnostic display state, not an authorization to operate equipment.</summary>
public enum PermissiveConditionState { Satisfied, Blocked, Unknown, Bypassed }
/// <summary>Display filter; never changes the aggregate.</summary>
public enum PermissiveFilter { All, Attention, RequiredOnly }
/// <summary>Aggregate of required observations in the selected phase.</summary>
public enum PermissiveSummaryState { NoRequiredConditions, Satisfied, Blocked, Unknown, Bypassed }

/// <summary>Immutable host observation. IsSatisfied means the normalized condition is met, not a raw PLC bit.</summary>
public sealed record PermissiveCondition(string Id, string Label, PermissivePhase Phase,
    bool? IsSatisfied, SignalQuality Quality = SignalQuality.Good, bool IsRequired = true,
    bool IsBypassed = false, string Description = "");

/// <summary>Atomic, immutable set of observations. Bypass is supplied by the host, never requested by the panel.</summary>
public sealed class PermissiveSnapshot
{
    public static PermissiveSnapshot Empty { get; } = new(Array.Empty<PermissiveCondition>());
    public IReadOnlyList<PermissiveCondition> Conditions { get; }
    public PermissiveSnapshot(IEnumerable<PermissiveCondition> conditions)
    {
        ArgumentNullException.ThrowIfNull(conditions);
        var copy = new List<PermissiveCondition>();
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var item in conditions)
        {
            ArgumentNullException.ThrowIfNull(item);
            ArgumentException.ThrowIfNullOrWhiteSpace(item.Id);
            ArgumentException.ThrowIfNullOrWhiteSpace(item.Label);
            if (!Enum.IsDefined(item.Phase) || !Enum.IsDefined(item.Quality))
                throw new ArgumentException("Invalid phase or quality.", nameof(conditions));
            if (!ids.Add(item.Id)) throw new ArgumentException("Duplicate condition ID.", nameof(conditions));
            if (copy.Count == 256) throw new ArgumentException("At most 256 observations per snapshot.", nameof(conditions));
            copy.Add(item);
        }
        Conditions = copy.AsReadOnly();
    }
}

/// <summary>Resolved observation; raw data remains available even if it is not usable.</summary>
public sealed record PermissiveReading(PermissiveCondition Condition, PermissiveConditionState State);
/// <summary>Required counts only; advisory observations remain visible but do not change the aggregate.</summary>
public sealed record PermissiveSummary(int RequiredCount, int SatisfiedCount, int BlockedCount,
    int UnknownCount, int BypassedCount, PermissiveSummaryState State);

internal static class PermissivePanelModel
{
    internal static PermissiveConditionState Resolve(PermissiveCondition condition)
    {
        // Never allow a bypass flag to conceal unusable or absent observation data.
        if (condition.Quality != SignalQuality.Good || condition.IsSatisfied is null)
            return PermissiveConditionState.Unknown;
        if (condition.IsBypassed) return PermissiveConditionState.Bypassed;
        return condition.IsSatisfied.Value ? PermissiveConditionState.Satisfied : PermissiveConditionState.Blocked;
    }

    internal static IReadOnlyList<PermissiveReading> Read(PermissiveSnapshot snapshot, PermissivePhase phase) =>
        Array.AsReadOnly(snapshot.Conditions.Where(c => c.Phase == phase)
            .Select(c => new PermissiveReading(c, Resolve(c))).ToArray());

    internal static PermissiveSummary Summarize(IReadOnlyList<PermissiveReading> readings)
    {
        int satisfied = 0, blocked = 0, unknown = 0, bypassed = 0;
        foreach (var row in readings)
        {
            if (!row.Condition.IsRequired) continue;
            switch (row.State)
            {
                case PermissiveConditionState.Satisfied: satisfied++; break;
                case PermissiveConditionState.Blocked: blocked++; break;
                case PermissiveConditionState.Unknown: unknown++; break;
                case PermissiveConditionState.Bypassed: bypassed++; break;
            }
        }
        var total = satisfied + blocked + unknown + bypassed;
        var state = total == 0 ? PermissiveSummaryState.NoRequiredConditions
            : blocked > 0 ? PermissiveSummaryState.Blocked
            : unknown > 0 ? PermissiveSummaryState.Unknown
            : bypassed > 0 ? PermissiveSummaryState.Bypassed : PermissiveSummaryState.Satisfied;
        return new(total, satisfied, blocked, unknown, bypassed, state);
    }

    internal static IReadOnlyList<PermissiveReading> Filter(IReadOnlyList<PermissiveReading> rows, PermissiveFilter filter) =>
        filter == PermissiveFilter.All ? rows : Array.AsReadOnly(rows.Where(r => filter == PermissiveFilter.RequiredOnly
            ? r.Condition.IsRequired : r.State != PermissiveConditionState.Satisfied).ToArray());
}
