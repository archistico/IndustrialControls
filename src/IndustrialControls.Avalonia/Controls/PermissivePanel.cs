using Avalonia;
using Avalonia.Controls.Primitives;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Passive diagnostic panel. It never authorizes, starts, stops or bypasses equipment.</summary>
public sealed class PermissivePanel : TemplatedControl
{
    public static readonly StyledProperty<string> TitleProperty = AvaloniaProperty.Register<PermissivePanel, string>(nameof(Title), "PERMISSIVES");
    public static readonly StyledProperty<PermissiveSnapshot> DataProperty = AvaloniaProperty.Register<PermissivePanel, PermissiveSnapshot>(nameof(Data), PermissiveSnapshot.Empty, validate: v => v is not null);
    public static readonly StyledProperty<PermissivePhase> PhaseProperty = AvaloniaProperty.Register<PermissivePanel, PermissivePhase>(nameof(Phase), PermissivePhase.Startup, validate: v => Enum.IsDefined(v));
    public static readonly StyledProperty<PermissiveFilter> FilterProperty = AvaloniaProperty.Register<PermissivePanel, PermissiveFilter>(nameof(Filter), PermissiveFilter.All, validate: v => Enum.IsDefined(v));
    public static readonly DirectProperty<PermissivePanel, PermissiveSummary> SummaryProperty = AvaloniaProperty.RegisterDirect<PermissivePanel, PermissiveSummary>(nameof(Summary), c => c.Summary);
    public static readonly DirectProperty<PermissivePanel, IReadOnlyList<PermissiveReading>> RowsProperty = AvaloniaProperty.RegisterDirect<PermissivePanel, IReadOnlyList<PermissiveReading>>(nameof(Rows), c => c.Rows);
    public static readonly DirectProperty<PermissivePanel, string> SummaryTextProperty = AvaloniaProperty.RegisterDirect<PermissivePanel, string>(nameof(SummaryText), c => c.SummaryText);
    public static readonly DirectProperty<PermissivePanel, LedDisplayColor> SummaryColorProperty = AvaloniaProperty.RegisterDirect<PermissivePanel, LedDisplayColor>(nameof(SummaryColor), c => c.SummaryColor);
    public static readonly DirectProperty<PermissivePanel, string> DetailTextProperty = AvaloniaProperty.RegisterDirect<PermissivePanel, string>(nameof(DetailText), c => c.DetailText);
    private PermissiveSummary _summary = new(0, 0, 0, 0, 0, PermissiveSummaryState.NoRequiredConditions);
    private IReadOnlyList<PermissiveReading> _rows = Array.Empty<PermissiveReading>();
    private string _summaryText = "", _detailText = "";
    private LedDisplayColor _summaryColor = LedDisplayColor.Red;

    static PermissivePanel()
    {
        TitleProperty.Changed.AddClassHandler<PermissivePanel>((c, _) => c.Refresh());
        DataProperty.Changed.AddClassHandler<PermissivePanel>((c, _) => c.Refresh());
        PhaseProperty.Changed.AddClassHandler<PermissivePanel>((c, _) => c.Refresh());
        FilterProperty.Changed.AddClassHandler<PermissivePanel>((c, _) => c.Refresh());
    }
    public PermissivePanel() { Focusable = false; Refresh(); }
    public string Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public PermissiveSnapshot Data { get => GetValue(DataProperty); set => SetValue(DataProperty, value); }
    public PermissivePhase Phase { get => GetValue(PhaseProperty); set => SetValue(PhaseProperty, value); }
    public PermissiveFilter Filter { get => GetValue(FilterProperty); set => SetValue(FilterProperty, value); }
    public PermissiveSummary Summary => _summary;
    public IReadOnlyList<PermissiveReading> Rows => _rows;
    public string SummaryText => _summaryText;
    public LedDisplayColor SummaryColor => _summaryColor;
    public string DetailText => _detailText;
    private void Refresh()
    {
        var all = PermissivePanelModel.Read(Data, Phase);
        var summary = PermissivePanelModel.Summarize(all);
        var rows = PermissivePanelModel.Filter(all, Filter);
        var prefix = Phase == PermissivePhase.Startup ? "START" : "RUN";
        var text = prefix + " " + (summary.State switch
        {
            PermissiveSummaryState.Satisfied => "CONDITIONS OK",
            PermissiveSummaryState.Blocked => "BLOCKED",
            PermissiveSummaryState.Unknown => "UNKNOWN",
            PermissiveSummaryState.Bypassed => "BYPASS REPORTED",
            _ => "NO REQUIRED DATA"
        });
        var color = summary.State switch
        {
            PermissiveSummaryState.Satisfied => LedDisplayColor.Green,
            PermissiveSummaryState.Bypassed => LedDisplayColor.Amber,
            _ => LedDisplayColor.Red
        };
        var detail = $"OK {summary.SatisfiedCount}/{summary.RequiredCount} | BLOCK {summary.BlockedCount} | UNKNOWN {summary.UnknownCount} | BYPASS {summary.BypassedCount} | SHOW {rows.Count}/{all.Count}";
        SetAndRaise(SummaryProperty, ref _summary, summary);
        SetAndRaise(RowsProperty, ref _rows, rows);
        SetAndRaise(SummaryTextProperty, ref _summaryText, text);
        SetAndRaise(SummaryColorProperty, ref _summaryColor, color);
        SetAndRaise(DetailTextProperty, ref _detailText, detail);
        IndustrialAutomationMetadata.Apply(this, Title, text + "; " + detail + "; " +
            string.Join("; ", all.Select(r => $"{r.Condition.Id} {r.Condition.Label}: {r.State}, quality {r.Condition.Quality}, {(r.Condition.IsRequired ? "required" : "advisory")}, bypass reported {r.Condition.IsBypassed}. {r.Condition.Description}")), "PermissivePanel");
    }
}
