using Avalonia.Media.Immutable;
using IndustrialControls.Avalonia.Diagrams;

namespace IndustrialControls.Avalonia.Controls;

internal static class AlarmPalette
{
    private static readonly ImmutableSolidColorBrush Advisory = new(Industrial90Palette.Blue);
    private static readonly ImmutableSolidColorBrush Caution = new(Industrial90Palette.Yellow);
    private static readonly ImmutableSolidColorBrush Warning = new(Industrial90Palette.AlarmAmber);
    private static readonly ImmutableSolidColorBrush Critical = new(Industrial90Palette.Red);

    internal static ImmutableSolidColorBrush For(AlarmPriority priority) => priority switch
    {
        AlarmPriority.Advisory => Advisory,
        AlarmPriority.Caution => Caution,
        AlarmPriority.Critical => Critical,
        _ => Warning
    };

    // DiagramAlarmSeverity has a leading None value. Never cast between the enums.
    internal static ImmutableSolidColorBrush? For(DiagramAlarmSeverity severity) => severity switch
    {
        DiagramAlarmSeverity.None => null,
        DiagramAlarmSeverity.Advisory => Advisory,
        DiagramAlarmSeverity.Caution => Caution,
        DiagramAlarmSeverity.Critical => Critical,
        _ => Warning
    };
}
