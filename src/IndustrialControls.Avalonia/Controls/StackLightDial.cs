using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace IndustrialControls.Avalonia.Controls;

// Fixed DIP mechanical geometry, shared by renderer, face layout and capture checks.
internal readonly record struct StackLightGeometry(int Count, Orientation Orientation)
{
    internal const double BodyWidth = 64, BaseWidth = 80, CapLength = 8, ModuleLength = 48,
        SeparatorLength = 4, BaseLength = 16, Step = ModuleLength + SeparatorLength;
    internal double Length => Step * Count + 20;
    internal Size Size => Orientation == Orientation.Vertical ? new(BaseWidth, Length) : new(Length, BaseWidth);
    internal Rect Map(double across, double along, double width, double length) => Orientation == Orientation.Vertical
        ? new Rect(across, along, width, length) : new Rect(along, across, length, width);
    internal Rect Cap => Map(8, 0, BodyWidth, CapLength);
    internal Rect Lens(int index) => Map(8, CapLength + index * Step, BodyWidth, ModuleLength);
    internal Rect Separator(int index) => Map(8, CapLength + index * Step + ModuleLength, BodyWidth, SeparatorLength);
    internal Rect Collar => Map(6, Length - BaseLength, 68, 7);
    internal Rect Base => Map(0, Length - 9, BaseWidth, 9);
}

/// <summary>Passive optical renderer; no scheduler or process-state mutation.</summary>
internal sealed class StackLightDial : Control
{
    // Shared drawing resources must be independent of the UI dispatcher.
    private static readonly ImmutableSolidColorBrush RimHighlight = new(Color.FromArgb(31, 255, 255, 255));
    private static readonly ImmutablePen Outline = new(new ImmutableSolidColorBrush(Color.Parse("#151719")), 1);
    private static readonly ImmutablePen MarkerPen = new(new ImmutableSolidColorBrush(Color.Parse("#E5E7DE")), 3);
    private static readonly ImmutablePen RibOn = new(RimHighlight, .7);
    private static readonly ImmutablePen RibOff = new(new ImmutableSolidColorBrush(Color.FromArgb(11, 255, 255, 255)), .7);
    private StackLightSnapshot _snapshot = StackLightSnapshot.Default;
    private Orientation _orientation = Orientation.Vertical;
    private bool _animate, _slowPhase = true, _fastPhase = true;
    internal StackLightGeometry Geometry => new(_snapshot.Modules.Count, _orientation);
    internal StackLightSnapshot Snapshot => _snapshot;

    public StackLightDial()
    {
        Focusable = false; IsHitTestVisible = false;
        HorizontalAlignment = HorizontalAlignment.Center; VerticalAlignment = VerticalAlignment.Top;
        UpdateSize();
    }

    internal void Present(StackLightSnapshot snapshot, Orientation orientation)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        if (!Enum.IsDefined(orientation)) throw new ArgumentOutOfRangeException(nameof(orientation));
        _snapshot = snapshot; _orientation = orientation;
        UpdateSize(); InvalidateVisual();
    }

    private void UpdateSize() { Width = Geometry.Size.Width; Height = Geometry.Size.Height; }
    // Optical pulses never alter layout, snapshot, legends or metadata.
    internal void ApplyPhases(bool animate, bool slowPhase, bool fastPhase)
    {
        if (_animate == animate && _slowPhase == slowPhase && _fastPhase == fastPhase) return;
        _animate = animate; _slowPhase = slowPhase; _fastPhase = fastPhase;
        InvalidateVisual();
    }

    internal bool IsLit(int index) => _snapshot.Modules[index].IsLit(_animate, _slowPhase, _fastPhase);
    internal Color LensColor(int index)
    {
        var palette = IndustrialLamp.GetPalette(_snapshot.Modules[index].Color);
        return IsLit(index) ? palette.Active : palette.Inactive;
    }

    private IBrush Gradient(params (double Offset, Color Color)[] stops)
    {
        var brush = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = _orientation == Orientation.Vertical
                ? new RelativePoint(1, 0, RelativeUnit.Relative) : new RelativePoint(0, 1, RelativeUnit.Relative)
        };
        foreach (var stop in stops) brush.GradientStops.Add(new GradientStop(stop.Color, stop.Offset));
        return brush;
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        var g = Geometry;
        if (Bounds.Width < g.Size.Width || Bounds.Height < g.Size.Height) return;
        // The gradients reproduce the approved SVG across the cylinder, not across the stack axis.
        var dark = Gradient((0, Color.Parse("#111416")), (.25, Color.Parse("#50575B")),
            (.65, Color.Parse("#303538")), (1, Color.Parse("#101214")));
        var metal = Gradient((0, Color.Parse("#656D71")), (.25, Color.Parse("#C5CBCD")),
            (.5, Color.Parse("#969EA2")), (1, Color.Parse("#50575C")));
        var optical = Gradient((0, Color.FromArgb(133, 0, 0, 0)), (.2, Color.FromArgb(33, 255, 255, 255)),
            (.42, Color.FromArgb(61, 255, 255, 255)), (.72, Color.FromArgb(0, 255, 255, 255)),
            (1, Color.FromArgb(112, 0, 0, 0)));
        context.DrawRectangle(dark, null, g.Cap, 4, 4);
        for (var i = 0; i < g.Count; i++)
        {
            var lens = g.Lens(i);
            context.DrawRectangle(new SolidColorBrush(LensColor(i)), null, lens, 3, 3);
            context.DrawRectangle(optical, null, lens, 3, 3);
            // Inset the edge: no half-pixel stroke outside the nominal assembly bounds.
            context.DrawRectangle(null, Outline, lens.Deflate(.5), 2.5, 2.5);
            var along = StackLightGeometry.CapLength + i * StackLightGeometry.Step;
            for (var rib = 0; rib < 14; rib++)
            {
                var line = g.Map(14 + rib * 4, along + 4, 0, 40);
                context.DrawLine(IsLit(i) ? RibOn : RibOff, line.TopLeft, line.BottomRight);
            }
            context.DrawRectangle(RimHighlight, null, g.Map(9, along + 1, 62, 2), 1, 1);
            // Marker stays upright when the mechanical structure is horizontal.
            var c = lens.Center;
            var marker = _snapshot.Modules[i].Marker;
            if (marker != StackLightMarker.None)
            {
                context.DrawLine(MarkerPen, new Point(c.X - 10, c.Y + 10), new Point(c.X + 10, c.Y - 10));
                if (marker == StackLightMarker.Cross)
                    context.DrawLine(MarkerPen, new Point(c.X - 10, c.Y - 10), new Point(c.X + 10, c.Y + 10));
            }
            if (i < g.Count - 1) context.DrawRectangle(dark, null, g.Separator(i));
        }
        context.DrawRectangle(dark, null, g.Collar, 1, 1);
        context.DrawRectangle(metal, null, g.Base, 2, 2);
        context.DrawRectangle(null, Outline, g.Base.Deflate(.5), 1.5, 1.5);
    }
}
