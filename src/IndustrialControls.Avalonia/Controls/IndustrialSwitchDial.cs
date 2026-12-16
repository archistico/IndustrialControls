using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Passive vector drawing of the maintained switch and its mechanical guard.</summary>
public sealed class IndustrialSwitchDial : Control
{
    public static readonly StyledProperty<IndustrialSwitchKind> KindProperty = AvaloniaProperty.Register<IndustrialSwitchDial, IndustrialSwitchKind>(nameof(Kind));
    public static readonly StyledProperty<IndustrialSwitchPosition> PositionProperty = AvaloniaProperty.Register<IndustrialSwitchDial, IndustrialSwitchPosition>(nameof(Position));
    public static readonly StyledProperty<int> PositionCountProperty = AvaloniaProperty.Register<IndustrialSwitchDial, int>(nameof(PositionCount), 2);
    public static readonly StyledProperty<Orientation> OrientationProperty = AvaloniaProperty.Register<IndustrialSwitchDial, Orientation>(nameof(Orientation), Orientation.Vertical);
    public static readonly StyledProperty<bool> HasGuardProperty = AvaloniaProperty.Register<IndustrialSwitchDial, bool>(nameof(HasGuard));
    public static readonly StyledProperty<bool> IsGuardOpenProperty = AvaloniaProperty.Register<IndustrialSwitchDial, bool>(nameof(IsGuardOpen));
    public static readonly StyledProperty<bool> CanSelectPositionProperty = AvaloniaProperty.Register<IndustrialSwitchDial, bool>(nameof(CanSelectPosition), true);

    public IndustrialSwitchKind Kind { get => GetValue(KindProperty); set => SetValue(KindProperty, value); }
    public IndustrialSwitchPosition Position { get => GetValue(PositionProperty); set => SetValue(PositionProperty, value); }
    public int PositionCount { get => GetValue(PositionCountProperty); set => SetValue(PositionCountProperty, value); }
    public Orientation Orientation { get => GetValue(OrientationProperty); set => SetValue(OrientationProperty, value); }
    public bool HasGuard { get => GetValue(HasGuardProperty); set => SetValue(HasGuardProperty, value); }
    public bool IsGuardOpen { get => GetValue(IsGuardOpenProperty); set => SetValue(IsGuardOpenProperty, value); }
    public bool CanSelectPosition { get => GetValue(CanSelectPositionProperty); set => SetValue(CanSelectPositionProperty, value); }

    private static IImmutableBrush Solid(string value) => new ImmutableSolidColorBrush(Color.Parse(value));
    private static readonly IImmutableBrush Plate = Solid("#292C2F"), Recess = Solid("#111416"), Edge = Solid("#17191B"), Metal = Solid("#B8BDC0"),
        Muted = Solid("#666B6E"), Screw = Solid("#858B8E"), Green = Solid("#58D46C"), Ivory = Solid("#F1F1DF"),
        Olive = Solid("#8C8F42"), LightOlive = Solid("#B4B85A"), DarkOlive = Solid("#747738"),
        Guard = Solid("#A83C36"), GuardLight = Solid("#D2645B"), GuardDark = Solid("#6F1616");
    private static readonly ImmutablePen Outline = new(Edge, 2), Frame = new(Edge, 4), LightEdge = new(Solid("#969DA1"), 1),
        Mark = new(Muted, 2), ActiveMark = new(Ivory, 2), GreenMark = new(Green, 2), GuardPen = new(GuardDark, 2);

    static IndustrialSwitchDial() => AffectsRender<IndustrialSwitchDial>(KindProperty, PositionProperty, PositionCountProperty,
        OrientationProperty, HasGuardProperty, IsGuardOpenProperty, CanSelectPositionProperty);

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        var scale = Math.Min(Bounds.Width, Bounds.Height) / 180;
        if (!double.IsFinite(scale) || scale <= .05) return;
        using var fit = context.PushTransform(new Matrix(scale, 0, 0, scale,
            (Bounds.Width - 180 * scale) / 2, (Bounds.Height - 180 * scale) / 2));
        // Positive quarter turn maps the upper detent to the right.
        using var rotation = context.PushTransform(Orientation == Orientation.Horizontal
            ? new Matrix(0, 1, -1, 0, 180, 0) : new Matrix(1, 0, 0, 1, 0, 0));
        context.DrawRectangle(Plate, Frame, new Rect(21, 21, 138, 138), 4, 4);
        context.DrawRectangle(null, LightEdge, new Rect(25, 25, 130, 130), 2, 2);
        foreach (var x in new[] { 33, 147 })
        foreach (var y in new[] { 33, 147 })
        {
            context.DrawEllipse(Screw, Outline, new Point(x, y), 4.5, 4.5);
            context.DrawLine(Outline, new Point(x - 2, y + 1), new Point(x + 2, y - 1));
        }
        var valid = IndustrialSwitchModel.IsValid(Position, PositionCount);
        var selected = valid ? Position : IndustrialSwitchPosition.Center;
        if (Kind == IndustrialSwitchKind.Lever) DrawLever(context, selected, valid);
        else DrawRocker(context, selected, valid);
        context.DrawLine(valid && selected == IndustrialSwitchPosition.On ? GreenMark : Mark, new Point(139, 55), new Point(139, 65));
        if (PositionCount == 3) context.DrawLine(valid && selected == IndustrialSwitchPosition.Center ? ActiveMark : Mark, new Point(135, 90), new Point(143, 90));
        context.DrawEllipse(null, valid && selected == IndustrialSwitchPosition.Off ? ActiveMark : Mark, new Point(139, 122), 4, 4);
        if (HasGuard) DrawGuard(context);
    }

    private void DrawLever(DrawingContext c, IndustrialSwitchPosition selected, bool valid)
    {
        var pivot = new Point(90, 90);
        c.DrawEllipse(Recess, Frame, pivot, 29, 29);
        c.DrawEllipse(Metal, Outline, pivot, 23, 23);
        c.DrawEllipse(Recess, Outline, pivot, 15, 15);
        if (!valid) { c.DrawLine(ActiveMark, new Point(80, 80), new Point(100, 100)); c.DrawLine(ActiveMark, new Point(80, 100), new Point(100, 80)); return; }
        var handle = CanSelectPosition ? Metal : Muted;
        var tip = new Point(selected == IndustrialSwitchPosition.Center ? 112 : 90,
            selected == IndustrialSwitchPosition.On ? 47 : selected == IndustrialSwitchPosition.Off ? 133 : 90);
        c.DrawLine(new Pen(Edge, 13), pivot, tip);
        c.DrawLine(new Pen(handle, 8), pivot, tip);
        c.DrawRectangle(handle, Outline, new Rect(tip.X - 10, tip.Y - 12, 20, 24), 4, 4);
    }

    private void DrawRocker(DrawingContext c, IndustrialSwitchPosition selected, bool valid)
    {
        c.DrawRectangle(Recess, Frame, new Rect(52, 39, 76, 102), 3, 3);
        c.DrawRectangle(CanSelectPosition ? Olive : Muted, Outline, new Rect(60, 46, 60, 88), 2, 2);
        var top = selected == IndustrialSwitchPosition.On;
        var bottom = selected == IndustrialSwitchPosition.Off;
        c.DrawRectangle(!valid || !CanSelectPosition ? Muted : top ? LightOlive : DarkOlive, null, new Rect(62, 48, 56, 41));
        c.DrawRectangle(!valid || !CanSelectPosition ? Muted : bottom ? LightOlive : DarkOlive, null, new Rect(62, 91, 56, 41));
        c.DrawRectangle(null, LightEdge, new Rect(65, top ? 51 : 56, 50, 29));
        c.DrawRectangle(null, LightEdge, new Rect(65, bottom ? 98 : 93, 50, 29));
        c.DrawLine(Outline, new Point(90, 58), new Point(90, 75));
        c.DrawEllipse(null, Outline, new Point(90, 112), 7, 7);
        if (PositionCount == 3) c.DrawRectangle(valid && selected == IndustrialSwitchPosition.Center ? Ivory : Muted, Outline, new Rect(76, 86, 28, 8), 1, 1);
        if (!valid) { c.DrawLine(ActiveMark, new Point(75, 77), new Point(105, 103)); c.DrawLine(ActiveMark, new Point(75, 103), new Point(105, 77)); }
    }

    private void DrawGuard(DrawingContext c)
    {
        if (IsGuardOpen)
        {
            c.DrawRectangle(Guard, GuardPen, new Rect(45, 9, 90, 25), 3, 3);
            c.DrawLine(new Pen(GuardLight, 3), new Point(51, 15), new Point(129, 15));
        }
        else
        {
            c.DrawRectangle(Guard, GuardPen, new Rect(43, 35, 94, 110), 6, 6);
            c.DrawRectangle(null, new Pen(GuardLight, 2), new Rect(49, 41, 82, 98), 3, 3);
            for (var y = 55; y <= 115; y += 12)
                c.DrawLine(new Pen(GuardDark, 2), new Point(56, y), new Point(124, y));
            c.DrawRectangle(GuardLight, GuardPen, new Rect(70, 127, 40, 10), 2, 2);
        }
        c.DrawRectangle(Metal, Outline, new Rect(56, 28, 68, 8), 2, 2);
    }
}
