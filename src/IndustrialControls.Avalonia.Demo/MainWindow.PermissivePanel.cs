using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Demo;

public sealed partial class MainWindow
{
    private void InitializePermissives()
    {
        var baseline = new PermissiveCondition[]
        {
            new("OIL", "LUBE OIL PRESSURE", PermissivePhase.Startup, true),
            new("COOL", "COOLING WATER FLOW", PermissivePhase.Startup, true),
            new("READY", "MOTOR READY", PermissivePhase.Startup, true),
            new("VALVE", "DISCHARGE VALVE OPEN", PermissivePhase.Startup, false),
            new("REMOTE", "REMOTE ENABLE", PermissivePhase.Startup, true),
            new("TEMP", "BEARING TEMPERATURE", PermissivePhase.Startup, null, SignalQuality.Unavailable, IsRequired: false),
            new("VIB", "VIBRATION LIMIT", PermissivePhase.Running, false, IsBypassed: true, Description: "Host-reported maintenance bypass; not a panel command."),
            new("RUN_OIL", "LUBE OIL PRESSURE", PermissivePhase.Running, true),
            new("RUN_COOL", "COOLING WATER FLOW", PermissivePhase.Running, true)
        };
        var original = new PermissiveSnapshot(baseline);
        var updated = new PermissiveSnapshot(baseline.Select(c => c.Id == "VALVE" ? c with { IsSatisfied = true } : c));
        var unknown = new PermissiveSnapshot(baseline.Select(c => c.Id == "VALVE" ? c with { Quality = SignalQuality.Uncertain } : c));
        StartupPermissives.Data = original;
        RunningPermissives.Data = original;
        PermissiveAll.Click += (_, _) => StartupPermissives.Filter = PermissiveFilter.All;
        PermissiveAttention.Click += (_, _) => StartupPermissives.Filter = PermissiveFilter.Attention;
        PermissiveRequired.Click += (_, _) => StartupPermissives.Filter = PermissiveFilter.RequiredOnly;
        PermissiveHostUpdate.Click += (_, _) =>
        {
            var next = ReferenceEquals(StartupPermissives.Data, original) ? updated
                : ReferenceEquals(StartupPermissives.Data, updated) ? unknown : original;
            StartupPermissives.Data = next;
            RunningPermissives.Data = next;
        };
    }
}
