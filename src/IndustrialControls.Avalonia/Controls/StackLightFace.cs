using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Internal static B1 face. B2 will own the public properties and animation lifecycle.</summary>
internal sealed class StackLightFace : TemplatedControl
{
    private static readonly IImmutableBrush Ivory = new ImmutableSolidColorBrush(Color.Parse("#E5E7DE"));
    private static readonly IImmutableBrush Muted = new ImmutableSolidColorBrush(Color.Parse("#B6BCBE"));
    private Border? _content;
    private string _title = "";
    private StackLightSnapshot _snapshot = StackLightSnapshot.Default;
    private Orientation _orientation = Orientation.Vertical;
    private bool _showLegend = true;
    internal StackLightDial Dial { get; } = new();
    internal TextBlock? TitlePart { get; private set; }
    internal IReadOnlyList<StackPanel> Legends { get; private set; } = [];
    internal bool LegendBelow { get; private set; }
    internal string StatusSummary => _snapshot.StatusSummary;

    public StackLightFace() { Focusable = false; IsHitTestVisible = false; }

    internal void Present(string title, StackLightSnapshot snapshot, Orientation orientation, bool showLegend)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        if (!Enum.IsDefined(orientation)) throw new ArgumentOutOfRangeException(nameof(orientation));
        _title = title ?? ""; _snapshot = snapshot; _orientation = orientation; _showLegend = showLegend;
        Dial.Present(snapshot, orientation);
        Refresh();
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        // Disconnect the old tree before reparenting the same optical renderer.
        ClearContent();
        base.OnApplyTemplate(e);
        _content = e.NameScope.Find("PART_Content") as Border;
        Refresh();
    }

    private void ClearContent()
    {
        if (Dial.Parent is Panel panel) panel.Children.Remove(Dial);
        Grid.SetRow(Dial, 0); Grid.SetColumn(Dial, 0); Grid.SetRowSpan(Dial, 1); Grid.SetColumnSpan(Dial, 1);
        if (_content is not null) _content.Child = null;
    }

    private void Refresh()
    {
        ClearContent();
        var g = Dial.Geometry;
        MinWidth = g.Size.Width + 16;
        MinHeight = g.Size.Height + 16;
        Legends = []; LegendBelow = false;
        if (_content is null) return;
        var stack = new StackPanel { Spacing = 6, IsHitTestVisible = false };
        var titlePart = new TextBlock { Text = _title, FontSize = 12, FontWeight = FontWeight.Bold,
            Foreground = Ivory, TextWrapping = TextWrapping.Wrap, IsVisible = _title.Length > 0,
            TextAlignment = TextAlignment.Center };
        TitlePart = titlePart;
        stack.Children.Add(titlePart);
        if (!_showLegend)
        {
            stack.Children.Add(Dial); _content.Child = stack; return;
        }
        var legends = _snapshot.Modules.Select(m => CreateLegend(m, _orientation)).ToArray();
        Legends = legends;
        if (_orientation == Orientation.Vertical)
        {
            MinWidth = 336;
            // At the reference width, standard legends occupy the same vertical band as their lens.
            // Long host labels move to a numbered list below the unchanged assembly instead of clipping.
            foreach (var legend in legends) legend.Measure(new Size(220, double.PositiveInfinity));
            LegendBelow = legends.Any(l => l.DesiredSize.Height > StackLightGeometry.ModuleLength);
            if (LegendBelow)
            {
                stack.Children.Add(Dial);
                for (var i = 0; i < legends.Length; i++)
                {
                    var legend = legends[i];
                    ((TextBlock)legend.Children[0]).Text = $"{i + 1}. {_snapshot.Modules[i].Label}";
                    stack.Children.Add(legend);
                }
            }
            else
            {
                var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("80,20,220"),
                    RowDefinitions = new RowDefinitions(AxisDefinitions(g.Count)), HorizontalAlignment = HorizontalAlignment.Center };
                Grid.SetRowSpan(Dial, grid.RowDefinitions.Count); grid.Children.Add(Dial);
                for (var i = 0; i < legends.Length; i++)
                {
                    var line = new Border { Background = Muted, Width = 16, Height = 1,
                        HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(line, 1 + 2 * i); Grid.SetColumn(line, 1); grid.Children.Add(line);
                    Grid.SetRow(legends[i], 1 + 2 * i); Grid.SetColumn(legends[i], 2); grid.Children.Add(legends[i]);
                }
                stack.Children.Add(grid);
            }
        }
        else
        {
            var grid = new Grid { ColumnDefinitions = new ColumnDefinitions(AxisDefinitions(g.Count)),
                RowDefinitions = new RowDefinitions("80,Auto"), RowSpacing = 6, HorizontalAlignment = HorizontalAlignment.Center };
            Grid.SetColumnSpan(Dial, grid.ColumnDefinitions.Count); grid.Children.Add(Dial);
            for (var i = 0; i < legends.Length; i++)
            {
                Grid.SetColumn(legends[i], 1 + 2 * i); Grid.SetRow(legends[i], 1); grid.Children.Add(legends[i]);
            }
            stack.Children.Add(grid);
        }
        _content.Child = stack;
    }

    private static string AxisDefinitions(int count) => "8," + string.Join(",4,", Enumerable.Repeat("48", count)) + ",16";

    private static StackPanel CreateLegend(StackLightModule module, Orientation orientation)
    {
        var horizontal = orientation == Orientation.Horizontal;
        var alignment = horizontal ? TextAlignment.Center : TextAlignment.Left;
        var panel = new StackPanel { Spacing = 1, VerticalAlignment = horizontal ? VerticalAlignment.Top : VerticalAlignment.Center,
            IsHitTestVisible = false };
        panel.Children.Add(new TextBlock { Text = module.Label, Foreground = Ivory, FontWeight = FontWeight.Bold,
            FontSize = horizontal ? 9 : 12, TextAlignment = alignment, TextWrapping = TextWrapping.Wrap });
        panel.Children.Add(new TextBlock { Text = module.StatusText, Foreground = Muted,
            FontSize = horizontal ? 9 : 10, TextAlignment = alignment, TextWrapping = TextWrapping.Wrap });
        return panel;
    }
}
