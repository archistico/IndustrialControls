using Avalonia;

namespace IndustrialControls.Avalonia.Controls;

public sealed partial class PidFaceplate
{
    public static readonly StyledProperty<bool> ShowHistoryProperty = AvaloniaProperty.Register<PidFaceplate, bool>(nameof(ShowHistory));
    public static readonly StyledProperty<AnalysisChartData> HistoryDataProperty = AvaloniaProperty.Register<PidFaceplate, AnalysisChartData>(nameof(HistoryData), AnalysisChartData.Empty, validate: IsPidHistory);
    public static readonly StyledProperty<AnalysisChartWindow> HistoryWindowProperty = AvaloniaProperty.Register<PidFaceplate, AnalysisChartWindow>(nameof(HistoryWindow), new(0, 60_000_000), validate: v => v.IsValid);
    public static readonly StyledProperty<bool> ShowPermissivesProperty = AvaloniaProperty.Register<PidFaceplate, bool>(nameof(ShowPermissives));
    public static readonly StyledProperty<PermissiveSnapshot> PermissiveDataProperty = AvaloniaProperty.Register<PidFaceplate, PermissiveSnapshot>(nameof(PermissiveData), PermissiveSnapshot.Empty, validate: v => v is not null);
    public static readonly StyledProperty<PermissivePhase> PermissivePhaseProperty = AvaloniaProperty.Register<PidFaceplate, PermissivePhase>(nameof(PermissivePhase), global::IndustrialControls.Avalonia.Controls.PermissivePhase.Running, validate: v => Enum.IsDefined(v));
    public static readonly StyledProperty<PermissiveFilter> PermissiveFilterProperty = AvaloniaProperty.Register<PidFaceplate, PermissiveFilter>(nameof(PermissiveFilter), global::IndustrialControls.Avalonia.Controls.PermissiveFilter.All, validate: v => Enum.IsDefined(v));

    public static readonly DirectProperty<PidFaceplate, string> HistoryTitleProperty = AvaloniaProperty.RegisterDirect<PidFaceplate, string>(nameof(HistoryTitle), c => c.HistoryTitle);
    public static readonly DirectProperty<PidFaceplate, string> PermissivesTitleProperty = AvaloniaProperty.RegisterDirect<PidFaceplate, string>(nameof(PermissivesTitle), c => c.PermissivesTitle);
    private string _historyTitle = "", _permissivesTitle = "";
    public string HistoryTitle => _historyTitle;
    public string PermissivesTitle => _permissivesTitle;
    private void RefreshDiagnosticTitles()
    {
        SetAndRaise(HistoryTitleProperty, ref _historyTitle, Title + " / " + ReadoutStrings.Text("Pid.Diagnostic.History"));
        SetAndRaise(PermissivesTitleProperty, ref _permissivesTitle, Title + " / " + ReadoutStrings.Text("Pid.Diagnostic.Permissives"));
    }

    /// <summary>Show the optional passive, host-fed history. No sampling or automatic fitting.</summary>
    public bool ShowHistory { get => GetValue(ShowHistoryProperty); set => SetValue(ShowHistoryProperty, value); }
    /// <summary>Immutable historical channels with IDs PV, SP, OUT, in that order (subsets allowed).
    /// Labels and engineering units refer to the historical observations, not the current configuration.</summary>
    public AnalysisChartData HistoryData { get => GetValue(HistoryDataProperty); set => SetValue(HistoryDataProperty, value); }
    /// <summary>Explicit closed historical window, independent of the current feedback.</summary>
    public AnalysisChartWindow HistoryWindow { get => GetValue(HistoryWindowProperty); set => SetValue(HistoryWindowProperty, value); }
    /// <summary>Show diagnostic conditions; never an implicit grant or revocation of command authority.</summary>
    public bool ShowPermissives { get => GetValue(ShowPermissivesProperty); set => SetValue(ShowPermissivesProperty, value); }
    public PermissiveSnapshot PermissiveData { get => GetValue(PermissiveDataProperty); set => SetValue(PermissiveDataProperty, value); }
    public PermissivePhase PermissivePhase { get => GetValue(PermissivePhaseProperty); set => SetValue(PermissivePhaseProperty, value); }
    public PermissiveFilter PermissiveFilter { get => GetValue(PermissiveFilterProperty); set => SetValue(PermissiveFilterProperty, value); }

    private static bool IsPidHistory(AnalysisChartData data)
    {
        if (data is null || data.Channels.Count > 3) return false;
        int previous = -1;
        foreach (var channel in data.Channels)
        {
            int index = channel.Id switch { "PV" => 0, "SP" => 1, "OUT" => 2, _ => -1 };
            if (index <= previous) return false;
            previous = index;
        }
        return true;
    }
}
