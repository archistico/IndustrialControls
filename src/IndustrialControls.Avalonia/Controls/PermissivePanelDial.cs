using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Passive Industrial90 lamp rows. No synthetic numeric bit captions.</summary>
public sealed class PermissivePanelDial : Control
{
    public static readonly StyledProperty<IReadOnlyList<PermissiveReading>> RowsProperty = AvaloniaProperty.Register<PermissivePanelDial, IReadOnlyList<PermissiveReading>>(nameof(Rows), Array.Empty<PermissiveReading>());
    public IReadOnlyList<PermissiveReading> Rows { get => GetValue(RowsProperty); set => SetValue(RowsProperty, value); }
    private static IImmutableBrush Brush(string value) => new ImmutableSolidColorBrush(Color.Parse(value));
    private static readonly IImmutableBrush Interior = Brush("#111416"), Text = Brush("#E5E7DE"), Muted = Brush("#A8ADA8"), Green = Brush("#58D46C"), Red = Brush("#F14C4C"), Unknown = Brush("#E3C83B"), Bypass = Brush("#FFB238");
    private static readonly ImmutablePen Rim = new(Brush("#555D60"), 1), LensRim = new(Brush("#969DA1"), 1), Mark = new(Interior, 1.8);
    private const double RowHeight = 32;
    static PermissivePanelDial()
    {
        AffectsMeasure<PermissivePanelDial>(RowsProperty);
        AffectsRender<PermissivePanelDial>(RowsProperty);
    }
    protected override Size MeasureOverride(Size availableSize) => new(Math.Min(360, availableSize.Width), Math.Max(1, Rows.Count) * RowHeight);
    public override void Render(DrawingContext context)
    {
        base.Render(context);
        if (Bounds.Width <= 0 || Bounds.Height <= 0) return;
        using var clip = context.PushClip(new Rect(Bounds.Size));
        if (Rows.Count == 0)
        {
            DrawLabel(context, ReadoutStrings.Text("Permissive.Row.Empty"), new Rect(3, 0, Math.Max(0, Bounds.Width - 6), RowHeight), Muted, false);
            return;
        }
        var statusWidth = Math.Min(112, Bounds.Width * .34);
        for (var i = 0; i < Rows.Count; i++)
        {
            var row = Rows[i];
            var y = i * RowHeight;
            if (y >= Bounds.Height) break;
            var color = row.State switch { PermissiveConditionState.Satisfied => Green, PermissiveConditionState.Blocked => Red, PermissiveConditionState.Bypassed => Bypass, _ => Unknown };
            context.DrawRectangle(Interior, Rim, new Rect(1, y + 1, Math.Max(0, Bounds.Width - 2), RowHeight - 2), 2, 2);
            context.DrawEllipse(color, LensRim, new Point(15, y + 16), 9, 9);
            if (row.State == PermissiveConditionState.Unknown)
            {
                context.DrawLine(Mark, new Point(10, y + 11), new Point(20, y + 21));
                context.DrawLine(Mark, new Point(20, y + 11), new Point(10, y + 21));
            }
            else if (row.State == PermissiveConditionState.Bypassed)
                context.DrawLine(Mark, new Point(9, y + 16), new Point(21, y + 16));
            var label = row.Condition.Label + (row.Condition.IsRequired ? "" : " " + ReadoutStrings.Text("Permissive.Row.Advisory"));
            DrawLabel(context, label, new Rect(31, y + 1, Math.Max(0, Bounds.Width - statusWidth - 37), RowHeight - 2), Text, false);
            DrawLabel(context, ReadoutStrings.Text("Permissive.Row." + row.State), new Rect(Math.Max(0, Bounds.Width - statusWidth - 4), y + 1, statusWidth, RowHeight - 2), color, true);
        }
    }
    private static void DrawLabel(DrawingContext context, string label, Rect area, IBrush brush, bool right)
    {
        if (area.Width <= 0) return;
        using var clip = context.PushClip(area);
        var text = new FormattedText(label, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Typeface.Default, 11, brush);
        if (text.Width > area.Width && text.Width > 0)
            text = new FormattedText(label, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Typeface.Default, Math.Max(7, 11 * area.Width / text.Width), brush);
        context.DrawText(text, new Point(area.X + (right ? Math.Max(0, area.Width - text.Width) : 0), area.Y + (area.Height - text.Height) / 2));
    }
}
