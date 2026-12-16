using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Fixed mechanical illustration; only the separate pilot conveys state.</summary>
internal sealed class EquipmentDial : Control
{
    internal static readonly Size NominalSize = new(188, 112);
    private static readonly ImmutableSolidColorBrush Dark = new(Color.Parse("#171C1E"));
    private static readonly ImmutableSolidColorBrush Rim = new(Color.Parse("#41494B"));
    private static readonly ImmutableSolidColorBrush Light = new(Color.Parse("#C0C6C6"));
    private static readonly ImmutablePen Edge = new(Dark, 2);
    private static readonly ImmutablePen Shine = new(Light, 1);
    private static readonly ImmutablePen Rib = new(new ImmutableSolidColorBrush(Color.Parse("#30383B")), 3);
    internal EquipmentKind Kind { get; private set; }

    public EquipmentDial()
    {
        Width = NominalSize.Width; Height = NominalSize.Height;
        Focusable = false; IsHitTestVisible = false;
        HorizontalAlignment = HorizontalAlignment.Center;
    }

    internal void Present(EquipmentKind kind)
    {
        Kind = EquipmentSnapshot.ValidateKind(kind);
        InvalidateVisual();
    }

    private static IBrush Metal()
    {
        var brush = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative)
        };
        brush.GradientStops.Add(new GradientStop(Color.Parse("#C0C6C6"), 0));
        brush.GradientStops.Add(new GradientStop(Color.Parse("#858E90"), .22));
        brush.GradientStops.Add(new GradientStop(Color.Parse("#5E676A"), .55));
        brush.GradientStops.Add(new GradientStop(Color.Parse("#3C4447"), 1));
        return brush;
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        if (Bounds.Width < NominalSize.Width || Bounds.Height < NominalSize.Height) return;
        var metal = Metal(); // Per-render resource, never shared across dispatchers.
        void Box(IBrush brush, double x, double y, double w, double h, double radius = 2) =>
            context.DrawRectangle(brush, Edge, new Rect(x, y, w, h), radius, radius);
        void Circle(IBrush brush, double x, double y, double r) => context.DrawEllipse(brush, Edge, new Point(x, y), r, r);
        void Line(ImmutablePen pen, double x1, double y1, double x2, double y2) => context.DrawLine(pen, new Point(x1,y1), new Point(x2,y2));
        void Bolt(double x, double y)
        {
            Circle(Light, x, y, 3); Line(Edge, x-1, y+1, x+1, y-1);
        }
        switch (Kind)
        {
            case EquipmentKind.Motor:
                Box(Rim, 31, 98, 112, 11); Box(Rim, 45, 80, 20, 20); Box(Rim, 111, 80, 20, 20);
                Box(metal, 140, 51, 40, 13); Box(Rim, 24, 29, 29, 58, 12);
                Box(metal, 47, 24, 92, 68, 7); Box(Rim, 133, 27, 14, 62, 4);
                Box(metal, 67, 7, 43, 22); Line(Shine, 71, 12, 106, 12);
                for (var y = 31; y <= 79; y += 8)
                { Line(Rib, 54, y, 131, y); Line(Shine, 55, y+2, 130, y+2); }
                Bolt(38, 103); Bolt(136, 103);
                break;
            case EquipmentKind.Pump:
                Box(Rim, 29, 98, 125, 11); Box(Rim, 56, 83, 24, 19); Box(Rim, 108, 83, 24, 19);
                // Volute and tangential discharge are one continuous casting.
                var volute = new StreamGeometry();
                using (var path = volute.Open())
                {
                    path.BeginFigure(new Point(79, 23), true);
                    path.CubicBezierTo(new Point(40, 28), new Point(33, 82), new Point(75, 94));
                    path.CubicBezierTo(new Point(116, 111), new Point(149, 76), new Point(135, 45));
                    path.LineTo(new Point(135, 21)); path.LineTo(new Point(101, 21));
                    path.LineTo(new Point(101, 37));
                    path.CubicBezierTo(new Point(95, 27), new Point(88, 24), new Point(79, 23));
                    path.EndFigure(true);
                }
                context.DrawGeometry(metal, Edge, volute);
                Box(Rim, 96, 13, 44, 10);
                Circle(Rim, 85, 59, 29); Circle(metal, 85, 59, 23); Circle(Dark, 85, 59, 12);
                for (var i = 0; i < 6; i++)
                { var a = i * Math.PI / 3; Bolt(85 + 26 * Math.Cos(a), 59 + 26 * Math.Sin(a)); }
                Bolt(36, 103); Bolt(147, 103);
                break;
            case EquipmentKind.Fan:
                Box(Rim, 37, 98, 114, 11); Box(Rim, 52, 83, 22, 19); Box(Rim, 114, 83, 22, 19);
                Circle(metal, 94, 51, 48); Circle(Rim, 94, 51, 41); Circle(Dark, 94, 51, 36);
                for (var i = 0; i < 5; i++)
                {
                    var a = i * Math.PI * 2 / 5;
                    using var rotation = context.PushTransform(new Matrix(Math.Cos(a), Math.Sin(a), -Math.Sin(a), Math.Cos(a), 94, 51));
                    var blade = new StreamGeometry();
                    using (var path = blade.Open())
                    {
                        path.BeginFigure(new Point(5, -4), true);
                        path.LineTo(new Point(10, -27)); path.LineTo(new Point(23, -29));
                        path.LineTo(new Point(24, -16)); path.LineTo(new Point(11, 6)); path.EndFigure(true);
                    }
                    context.DrawGeometry(metal, Edge, blade);
                }
                Circle(metal, 94, 51, 11); Circle(Rim, 94, 51, 5);
                for (var i = 0; i < 4; i++)
                { var a = Math.PI / 4 + i * Math.PI / 2; Bolt(94+44*Math.Cos(a), 51+44*Math.Sin(a)); }
                break;
        }
    }
}

/// <summary>Static state pilot; no timer, input, or state inference.</summary>
internal sealed class EquipmentPilotDial : Control
{
    private static readonly ImmutableSolidColorBrush Dark = new(Color.Parse("#15191B"));
    private static readonly ImmutablePen Rim = new(new ImmutableSolidColorBrush(Color.Parse("#A3AAAC")), 2);
    private static readonly ImmutablePen MarkerPen = new(new ImmutableSolidColorBrush(Color.Parse("#E5E7DE")), 2.5);
    internal EquipmentPilot Pilot { get; private set; }
    internal EquipmentMarker Marker { get; private set; }
    internal Color LensColor => Pilot switch
    {
        EquipmentPilot.Amber => IndustrialLamp.GetPalette(IndustrialLampColor.Amber).Active,
        EquipmentPilot.Green => IndustrialLamp.GetPalette(IndustrialLampColor.Green).Active,
        EquipmentPilot.Red => IndustrialLamp.GetPalette(IndustrialLampColor.Red).Active,
        _ => Color.Parse("#454D4E")
    };
    public EquipmentPilotDial() { Width = 36; Height = 36; Focusable = false; IsHitTestVisible = false; }
    internal void Present(EquipmentSnapshot snapshot) { Pilot = snapshot.Pilot; Marker = snapshot.Marker; InvalidateVisual(); }
    public override void Render(DrawingContext context)
    {
        base.Render(context);
        if (Bounds.Width < 36 || Bounds.Height < 36) return;
        var c = new Point(18, 18);
        context.DrawEllipse(Dark, Rim, c, 15, 15);
        context.DrawEllipse(new ImmutableSolidColorBrush(LensColor), null, c, 11, 11);
        if (Marker != EquipmentMarker.None)
            context.DrawLine(MarkerPen, new Point(12, 24), new Point(24, 12));
        if (Marker == EquipmentMarker.Cross)
            context.DrawLine(MarkerPen, new Point(12, 12), new Point(24, 24));
    }
}
