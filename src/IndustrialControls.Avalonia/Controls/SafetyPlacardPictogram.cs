using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Passive, font-independent HMI pictogram renderer; not certified safety signage.</summary>
public sealed class SafetyPlacardPictogram : Control
{
    public static readonly StyledProperty<SafetyPlacardIcon> IconProperty =
        AvaloniaProperty.Register<SafetyPlacardPictogram, SafetyPlacardIcon>(nameof(Icon), SafetyPlacardIcon.Warning);

    public SafetyPlacardIcon Icon { get => GetValue(IconProperty); set => SetValue(IconProperty, value); }

    private static readonly IBrush Ink = new ImmutableSolidColorBrush(Color.Parse("#111315"));
    private static readonly IBrush Yellow = new ImmutableSolidColorBrush(Color.Parse("#F2DD4B"));
    private static readonly IBrush Blue = new ImmutableSolidColorBrush(Color.Parse("#1D5A8A"));
    private static readonly IBrush White = new ImmutableSolidColorBrush(Color.Parse("#F8F8F0"));

    static SafetyPlacardPictogram() => AffectsRender<SafetyPlacardPictogram>(IconProperty);

    // Unknown enum values retain the legacy general-warning fallback.
    internal static SafetyPlacardIcon EffectiveIcon(SafetyPlacardIcon icon) => icon switch
    {
        SafetyPlacardIcon.Information or SafetyPlacardIcon.Warning or SafetyPlacardIcon.ElectricalHazard
            or SafetyPlacardIcon.Radiation or SafetyPlacardIcon.HotSurface or SafetyPlacardIcon.Mandatory => icon,
        _ => SafetyPlacardIcon.Warning
    };

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        var scale = Math.Min(Bounds.Width, Bounds.Height) / 62;
        if (!double.IsFinite(scale) || scale <= 0) return;
        using var clip = context.PushClip(new Rect(Bounds.Size));
        using var fit = context.PushTransform(new Matrix(scale, 0, 0, scale,
            (Bounds.Width - 62 * scale) / 2, (Bounds.Height - 62 * scale) / 2));
        var icon = EffectiveIcon(Icon);
        if (icon is SafetyPlacardIcon.Information or SafetyPlacardIcon.Mandatory)
        {
            context.DrawEllipse(Blue, new Pen(Ink, 2), new Point(31, 31), 27, 27);
            if (icon == SafetyPlacardIcon.Information)
            {
                context.DrawEllipse(White, null, new Point(31, 18), 3, 3);
                context.DrawRectangle(White, null, new Rect(28, 25, 6, 18));
                context.DrawRectangle(White, null, new Rect(24, 42, 14, 4));
            }
            else DrawExclamation(context, White, 14, 34, 44);
            return;
        }

        context.DrawGeometry(Yellow, new Pen(Ink, 3), Polygon(new(31, 4), new(59, 54), new(3, 54)));
        switch (icon)
        {
            case SafetyPlacardIcon.ElectricalHazard:
                context.DrawGeometry(Ink, null, Polygon(new(33, 18), new(22, 35), new(30, 35),
                    new(25, 49), new(41, 30), new(32, 30), new(36, 18)));
                break;
            case SafetyPlacardIcon.HotSurface:
                // Three rising heat waves above a solid surface, rather than a font's hot-springs glyph.
                var heat = new Pen(Ink, 2.2);
                foreach (var x in new[] { 22d, 31d, 40d })
                {
                    var points = new Point[] { new(x, 43), new(x - 2, 39), new(x + 2, 34), new(x, 30) };
                    for (var i = 1; i < points.Length; i++) context.DrawLine(heat, points[i - 1], points[i]);
                }
                context.DrawRectangle(Ink, null, new Rect(17, 47, 28, 3));
                break;
            case SafetyPlacardIcon.Radiation:
                DrawRadiation(context);
                break;
            default:
                DrawExclamation(context, Ink, 21, 37, 45);
                break;
        }
    }

    private static void DrawExclamation(DrawingContext context, IBrush brush, double top, double bottom, double dot)
    {
        context.DrawGeometry(brush, null, Polygon(new(27, top), new(35, top), new(33, bottom), new(29, bottom)));
        context.DrawEllipse(brush, null, new Point(31, dot), 3, 3);
    }

    private static void DrawRadiation(DrawingContext context)
    {
        var center = new Point(31, 37);
        context.DrawEllipse(Ink, null, center, 3.1, 3.1);
        for (var blade = 0; blade < 3; blade++)
        {
            // Three separated annular sectors, 60 degrees each, spaced 120 degrees apart.
            var start = 240 + blade * 120;
            var points = new List<Point>();
            for (var step = 0; step <= 12; step++) points.Add(Polar(center, 13, start + step * 5));
            for (var step = 12; step >= 0; step--) points.Add(Polar(center, 5, start + step * 5));
            context.DrawGeometry(Ink, null, Polygon(points.ToArray()));
        }
    }

    private static Point Polar(Point center, double radius, double degrees)
    {
        var angle = degrees * Math.PI / 180;
        return new Point(center.X + radius * Math.Cos(angle), center.Y + radius * Math.Sin(angle));
    }

    private static Geometry Polygon(params Point[] points)
    {
        var geometry = new StreamGeometry();
        using var builder = geometry.Open();
        builder.BeginFigure(points[0], true);
        foreach (var point in points.Skip(1)) builder.LineTo(point);
        builder.EndFigure(true);
        return geometry;
    }
}
