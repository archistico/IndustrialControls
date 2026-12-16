using System.Globalization;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace IndustrialControls.Avalonia.Controls;

public sealed partial class SelectorSwitchDial
{
    private static readonly ImmutableSolidColorBrush Recess = new(Color.Parse("#0B0F11"));
    private static readonly ImmutableSolidColorBrush Edge = new(Color.Parse("#697176"));
    private static readonly ImmutableSolidColorBrush Plate = new(Color.Parse("#252A2D"));
    private static readonly ImmutableSolidColorBrush Handle = new(Color.Parse("#BFC5C6"));
    private static readonly ImmutableSolidColorBrush Active = new(Color.Parse("#62F6B1"));
    private static readonly ImmutableSolidColorBrush Inactive = new(Color.Parse("#254338"));
    private static readonly ImmutableSolidColorBrush Locked = new(Color.Parse("#FFCA53"));
    private static readonly ImmutablePen Outline = new(Recess, 1);
    private static readonly ImmutablePen Rim = new(Edge, 1);
    private static readonly Typeface Legend = new(FontFamily.Default, weight: FontWeight.Bold);
    private int? _preview;

    internal int? SlotAt(Point point)
    {
        if (point.X < 0 || point.X >= Bounds.Width || point.Y < 0 || point.Y >= Bounds.Height) return null;
        return (int)(point.X * PositionCount / Bounds.Width);
    }

    internal void Preview(int? slot)
    {
        if (_preview == slot) return;
        _preview = slot;
        InvalidateVisual();
    }

    private static FormattedText Caption(string label, IBrush brush) =>
        new(label, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, Legend, 11, brush);

    protected override Size MeasureOverride(Size availableSize)
    {
        if (Name != "PART_HorizontalSelector") return base.MeasureOverride(availableSize);
        double cell = 48;
        foreach (var label in PositionLabels.Split('|', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).Take(PositionCount))
            cell = Math.Max(cell, Math.Ceiling(Caption(label, Handle).Width) + 14);
        return new Size(cell * PositionCount, 60);
    }

    private void DrawSlide(DrawingContext dc, int count, int selected, string[] labels)
    {
        double w = Bounds.Width, step = w / count;
        double Center(int slot) => (slot + .5) * step;
        var lit = IsInterlocked ? Locked : Active;
        dc.DrawRectangle(Plate, Outline, new Rect(.5, .5, w - 1, 59), 4, 4);
        dc.DrawRectangle(null, Rim, new Rect(2.5, 2.5, w - 5, 55), 2, 2);
        dc.DrawRectangle(Recess, Rim, new Rect(Center(0) - 6, 24.5, w - step + 12, 9), 4, 4);
        for (int i = 0; i < count; i++)
        {
            double x = Center(i);
            bool on = i == selected;
            dc.DrawRectangle(Recess, Rim, new Rect(x - 10, 7, 20, 7), 2, 2);
            dc.DrawRectangle(on ? lit : Inactive, null, new Rect(x - 8, 8.5, 16, 4), 1, 1);
            dc.DrawLine(Rim, new Point(x, 21), new Point(x, 36));
            var text = Caption(i < labels.Length ? labels[i] : (i + 1).ToString(CultureInfo.InvariantCulture),
                on ? Brushes.White : Handle);
            text.MaxTextWidth = Math.Max(1, step - 6);
            text.MaxLineCount = 1;
            text.Trimming = TextTrimming.CharacterEllipsis;
            text.TextAlignment = TextAlignment.Center;
            dc.DrawText(text, new Point(x - text.MaxTextWidth / 2, 40));
        }

        double center = Center(_preview ?? selected);
        double width = Math.Min(34, step - 4);
        dc.DrawRectangle(Recess, Outline, new Rect(center - width / 2, 19, width, 21), 3, 3);
        dc.DrawRectangle(IsInterlocked ? Edge : Handle, Outline, new Rect(center - width / 2, 17, width, 20), 3, 3);
        for (int i = -1; i <= 1; i++)
        {
            double x = center + i * 5;
            dc.DrawLine(Outline, new Point(x, 22), new Point(x, 33));
            dc.DrawLine(Rim, new Point(x + 1, 22), new Point(x + 1, 33));
        }
    }
}
