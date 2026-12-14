using Avalonia;
using Avalonia.Controls;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Three count windows in one row, or a stack in faceplates and narrow hosts.</summary>
internal sealed class PermissiveDetailPanel : Panel
{
    private const double Gap = 1;
    private const double RowHeight = 30;
    private const double MinimumWidth = 1000;

    private bool Stacked(double width) => width < MinimumWidth || TemplatedParent is PermissivePanel panel &&
        panel.Classes.Contains("embedded");

    protected override Size MeasureOverride(Size availableSize)
    {
        var stacked = Stacked(availableSize.Width);
        for (var i = 0; i < Children.Count; i++)
            Children[i].Measure(new Size(stacked ? availableSize.Width : ColumnWidth(availableSize.Width, i), RowHeight));
        return new Size(Math.Min(availableSize.Width, stacked ? 370 : MinimumWidth),
            stacked ? 3 * RowHeight + 2 * Gap : RowHeight);
    }

    private static double ColumnWidth(double width, int index) =>
        (width - 2 * Gap) * (index == 2 ? .272 : .364);

    protected override Size ArrangeOverride(Size finalSize)
    {
        var stacked = Stacked(finalSize.Width);
        double x = 0;
        for (var i = 0; i < Children.Count; i++)
        {
            var width = stacked ? finalSize.Width : ColumnWidth(finalSize.Width, i);
            Children[i].Arrange(new Rect(stacked ? 0 : x, stacked ? i * (RowHeight + Gap) : 0, width, RowHeight));
            x += width + Gap;
        }
        return finalSize;
    }
}
