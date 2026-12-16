using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Passive vector face: only confirmed observations determine the shaft angle.</summary>
internal sealed class KeySwitchDial : Control
{
    private static readonly IImmutableBrush Dark = new ImmutableSolidColorBrush(Color.Parse("#111415"));
    private static readonly IImmutableBrush Metal = new ImmutableSolidColorBrush(Color.Parse("#A6ADB0"));
    private static readonly IImmutableBrush Light = new ImmutableSolidColorBrush(Color.Parse("#D0D3D3"));
    private static readonly IImmutableBrush Cylinder = new ImmutableSolidColorBrush(Color.Parse("#858C90"));
    private static readonly IImmutableBrush Ivory = new ImmutableSolidColorBrush(Color.Parse("#E5E7DE"));
    private static readonly IImmutableBrush Muted = new ImmutableSolidColorBrush(Color.Parse("#93999B"));
    private static readonly ImmutablePen Outline = new(Dark, 2);
    private static readonly ImmutablePen Highlight = new(Light, 1);
    private static readonly ImmutablePen Rim = new(new ImmutableSolidColorBrush(Color.Parse("#555C60")), 2);
    private static readonly ImmutablePen Amber = new(new ImmutableSolidColorBrush(Industrial90Palette.AlarmAmber), 2);

    internal const double BezelDiameter = 104;
    internal int PositionCount { get; private set; }
    internal int? ConfirmedPosition { get; private set; }
    internal KeyPresence ObservedPresence { get; private set; }
    internal double? ObservedAngle => ConfirmedPosition is int index ? Angle(PositionCount, index) : null;

    public KeySwitchDial() { IsHitTestVisible = false; Focusable = false; }

    internal static double Angle(int count, int index) => count == 2 ? -45 + index * 90 : -60 + index * 60;

    internal void Present(KeySwitchConfiguration? configuration, KeySwitchObservation observation)
    {
        PositionCount = configuration?.Positions.Count ?? 0;
        ConfirmedPosition = observation.PositionQuality == SignalQuality.Good && observation.Position is int index &&
            configuration?.Contains(index) == true ? index : null;
        ObservedPresence = observation.KeyQuality == SignalQuality.Good && observation.Presence is KeyPresence.Inserted or KeyPresence.Absent
            ? observation.Presence : KeyPresence.Unknown;
        InvalidateVisual();
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        if (Bounds.Width < 136 || Bounds.Height < 136) return;
        var center = new Point(Bounds.Width / 2, 76);
        Point Polar(double radius, double angle)
        {
            var radians = angle * Math.PI / 180;
            return new Point(center.X + radius * Math.Sin(radians), center.Y - radius * Math.Cos(radians));
        }
        // Fixed-size concentric bezel, not an image or a scaled existing control.
        context.DrawEllipse(Dark, null, center, BezelDiameter / 2, BezelDiameter / 2);
        context.DrawEllipse(Metal, Outline, center, 51, 51);
        context.DrawEllipse(null, Highlight, center, 49, 49);
        context.DrawEllipse(null, Rim, center, 46, 46);
        context.DrawEllipse(Dark, Rim, center, 43, 43);
        context.DrawEllipse(Cylinder, Outline, center, 35, 35);
        context.DrawEllipse(null, Highlight, center, 33, 33);
        for (var index = 0; index < PositionCount; index++)
        {
            var angle = Angle(PositionCount, index);
            context.DrawLine(new Pen(ConfirmedPosition == index ? Ivory : Muted, ConfirmedPosition == index ? 3 : 2),
                Polar(58, angle), Polar(68, angle));
        }
        if (ObservedAngle is not double observed)
        {
            // No directional slot, mark or blade when the position is not confirmed.
            if (ObservedPresence == KeyPresence.Inserted)
            {
                context.DrawEllipse(Metal, Outline, center, 18, 18);
                context.DrawEllipse(Dark, Highlight, center, 6, 6);
            }
            else if (ObservedPresence == KeyPresence.Unknown)
                context.DrawEllipse(null, Amber, center, 18, 18);
            else context.DrawEllipse(Dark, Rim, center, 5, 5);
            return;
        }
        var a = observed * Math.PI / 180;
        using var rotation = context.PushTransform(new Matrix(Math.Cos(a), Math.Sin(a), -Math.Sin(a), Math.Cos(a), center.X, center.Y));
        context.DrawRectangle(Ivory, null, new Rect(-3, -31, 6, 7), 1, 1);
        if (ObservedPresence == KeyPresence.Unknown)
        {
            context.DrawEllipse(null, Amber, new Point(0, 0), 16, 16);
            return;
        }
        context.DrawRectangle(Dark, Rim, new Rect(-4, -18, 8, 36), 2, 2);
        if (ObservedPresence != KeyPresence.Inserted) return;
        context.DrawRectangle(Metal, Outline, new Rect(-6, -29, 12, 35), 2, 2);
        context.DrawRectangle(Metal, Outline, new Rect(-21, -54, 42, 30), 6, 6);
        context.DrawRectangle(null, Highlight, new Rect(-18, -51, 36, 24), 4, 4);
        context.DrawRectangle(Dark, Rim, new Rect(-12, -46, 24, 10), 4, 4);
    }
}
