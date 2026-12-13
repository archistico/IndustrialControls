namespace IndustrialControls.Avalonia.Controls;

/// <summary>Mechanical appearance of a maintained-position switch.</summary>
public enum IndustrialSwitchKind { Lever, Rocker }

/// <summary>Stable detents; On retains its meaning in both configurations.</summary>
public enum IndustrialSwitchPosition { Off, Center, On }

/// <summary>Pure command policy shared by all operator entry points.</summary>
internal static class IndustrialSwitchModel
{
    public static bool IsValid(IndustrialSwitchPosition position, int count) =>
        position is IndustrialSwitchPosition.Off or IndustrialSwitchPosition.On ||
        (count == 3 && position == IndustrialSwitchPosition.Center);

    public static bool CanSelect(bool enabled, bool readOnly, bool interlocked, bool hasGuard, bool guardOpen) =>
        enabled && !readOnly && !interlocked && (!hasGuard || guardOpen);

    public static bool CanMoveGuard(bool enabled, bool readOnly, bool hasGuard) =>
        enabled && !readOnly && hasGuard;

    public static IndustrialSwitchPosition Step(IndustrialSwitchPosition position, int count, bool next) =>
        next ? position switch
        {
            IndustrialSwitchPosition.Off when count == 3 => IndustrialSwitchPosition.Center,
            _ => IndustrialSwitchPosition.On
        } : position switch
        {
            IndustrialSwitchPosition.On when count == 3 => IndustrialSwitchPosition.Center,
            _ => IndustrialSwitchPosition.Off
        };
}

/// <summary>Notification of an effective local operator selection, not plant feedback.</summary>
public sealed class IndustrialSwitchSelectionEventArgs(IndustrialSwitchPosition previous, IndustrialSwitchPosition position) : EventArgs
{
    public IndustrialSwitchPosition Previous { get; } = previous;
    public IndustrialSwitchPosition Position { get; } = position;
}
