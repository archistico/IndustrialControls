using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Passive Industrial90 renderer; use IndustrialKnob in applications.</summary>
public sealed class IndustrialKnobDial : Control
{
    public static readonly StyledProperty<IndustrialKnobPresentation?> PresentationProperty = AvaloniaProperty.Register<IndustrialKnobDial, IndustrialKnobPresentation?>(nameof(Presentation));
    public static readonly StyledProperty<IndustrialKnobPresentation?> FeedbackPresentationProperty = AvaloniaProperty.Register<IndustrialKnobDial, IndustrialKnobPresentation?>(nameof(FeedbackPresentation));
    public IndustrialKnobPresentation? FeedbackPresentation { get => GetValue(FeedbackPresentationProperty); set => SetValue(FeedbackPresentationProperty, value); }
    public static readonly StyledProperty<IndustrialKnobStyle> KnobStyleProperty = AvaloniaProperty.Register<IndustrialKnobDial, IndustrialKnobStyle>(nameof(KnobStyle), IndustrialKnobStyle.Knurled, validate: v => Enum.IsDefined(v));
    public static readonly StyledProperty<int> MajorDivisionsProperty = AvaloniaProperty.Register<IndustrialKnobDial, int>(nameof(MajorDivisions), 5, validate: v => v is >= 1 and <= 12);
    public static readonly StyledProperty<int> MinorDivisionsProperty = AvaloniaProperty.Register<IndustrialKnobDial, int>(nameof(MinorDivisions), 5, validate: v => v is >= 1 and <= 10);
    public static readonly StyledProperty<bool> ShowScaleLabelsProperty = AvaloniaProperty.Register<IndustrialKnobDial, bool>(nameof(ShowScaleLabels), true);
    public static readonly StyledProperty<bool> ShowRingProperty = AvaloniaProperty.Register<IndustrialKnobDial, bool>(nameof(ShowRing), true);
    public IndustrialKnobPresentation? Presentation { get => GetValue(PresentationProperty); set => SetValue(PresentationProperty, value); }
    public IndustrialKnobStyle KnobStyle { get => GetValue(KnobStyleProperty); set => SetValue(KnobStyleProperty, value); }
    public int MajorDivisions { get => GetValue(MajorDivisionsProperty); set => SetValue(MajorDivisionsProperty, value); }
    public int MinorDivisions { get => GetValue(MinorDivisionsProperty); set => SetValue(MinorDivisionsProperty, value); }
    public bool ShowScaleLabels { get => GetValue(ShowScaleLabelsProperty); set => SetValue(ShowScaleLabelsProperty, value); }
    public bool ShowRing { get => GetValue(ShowRingProperty); set => SetValue(ShowRingProperty, value); }

    private static readonly Point Center = new(130, 130);
    private static IImmutableBrush Brush(string hex) => new ImmutableSolidColorBrush(Color.Parse(hex));
    private static readonly IImmutableBrush Recess = Brush("#111416"), Shadow = Brush("#080A0B"), Edge = Brush("#969DA1"),
        Text = Brush("#E5E7DE"), Green = Brush("#58D46C"), Off = Brush("#29322D"), Amber = Brush("#E3C83B"),
        Knurled = Brush("#444A4D"), Face = Brush("#50575B"), Metal = Brush("#929BA0"), Grip = Brush("#596065");
    private static readonly ImmutablePen Outline = new(Shadow, 2), Rim = new(Edge, 1), Fine = new(Text, .8), Major = new(Text, 1.8),
        OnRing = new(Green, 4), PreviewRing = new(Amber, 4), OffRing = new(Off, 4), Knurl = new(Shadow, 2.8),
        MetalGroove = new(Brush("#B5BDC1"), .6), LightPointer = new(Text, 5), DarkPointer = new(Recess, 5),
        PreviewPointer = new(Amber, 5), Warning = new(Amber, 2), GripLine = new(Recess, 1.2);

    private static readonly ImmutablePen PvMarker = new(Brush("#57A8E8"), 2.5), PvUncertain = new(Amber, 2.5);

    static IndustrialKnobDial() => AffectsRender<IndustrialKnobDial>(PresentationProperty, FeedbackPresentationProperty, KnobStyleProperty,
        MajorDivisionsProperty, MinorDivisionsProperty, ShowScaleLabelsProperty, ShowRingProperty);

    protected override Size MeasureOverride(Size availableSize) => new(Math.Min(260, availableSize.Width), Math.Min(260, availableSize.Height));

    internal static Point Polar(double radius, double angle)
    {
        var radians = angle * Math.PI / 180;
        return new(Center.X + radius * Math.Sin(radians), Center.Y - radius * Math.Cos(radians));
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        var scale = Math.Min(Bounds.Width, Bounds.Height) / 260;
        if (!double.IsFinite(scale) || scale <= 0) return;
        using var clip = context.PushClip(new Rect(Bounds.Size));
        using var fit = context.PushTransform(new Matrix(scale, 0, 0, scale,
            (Bounds.Width - 260 * scale) / 2, (Bounds.Height - 260 * scale) / 2));
        context.DrawEllipse(Recess, Rim, Center, 101, 101);
        var p = Presentation;
        if (p?.Scale is { } engineering)
        {
            var divisions = MajorDivisions * MinorDivisions;
            for (var i = 0; i <= divisions; i++)
            {
                var angle = p.Geometry.AngleAt(i / (double)divisions)!.Value;
                var major = i % MinorDivisions == 0;
                context.DrawLine(major ? Major : Fine, Polar(major ? 88 : 93, angle), Polar(99, angle));
            }
            if (ShowScaleLabels) DrawLabels(context, p, engineering);
            if (ShowRing)
            {
                // Bounded segment count: enough space even for a short arc.
                var count = Math.Clamp((int)Math.Round(p.Geometry.Sweep / 7), 4, 48);
                var active = p.ActiveSegments(count);
                for (var i = 0; i < count; i++)
                {
                    var angle = p.Geometry.AngleAt((i + .5) / count)!.Value;
                    context.DrawLine(i < active ? (p.IsPreview || p.Quality == SignalQuality.Uncertain ? PreviewRing : OnRing) : OffRing, Polar(75, angle), Polar(82, angle));
                }
            }
            if (engineering.DetentCount is int detents)
            {
                var stride = p.VisibleDetentStride(69);
                for (var i = 0; i < detents - 1; i += stride)
                    context.DrawEllipse(Amber, null, Polar(69, p.Geometry.AngleAt(i / (double)(detents - 1))!.Value), 1.4, 1.4);
                context.DrawEllipse(Amber, null, Polar(69, p.Geometry.AngleAt(1)!.Value), 1.4, 1.4);
            }
        }
        DrawKnob(context, p?.Angle, p?.IsPreview == true || p?.Quality == SignalQuality.Uncertain);
        // Independent PV marker outside the shaft, inside the detent rail.
        if (FeedbackPresentation is { Angle: double pvAngle } pv)
        {
            var pen = pv.Quality == SignalQuality.Uncertain ? PvUncertain : PvMarker;
            context.DrawLine(pen, Polar(61, pvAngle), Polar(67, pvAngle - 3.5));
            context.DrawLine(pen, Polar(61, pvAngle), Polar(67, pvAngle + 3.5));
            context.DrawLine(pen, Polar(67, pvAngle - 3.5), Polar(67, pvAngle + 3.5));
        }
    }

    private void DrawLabels(DrawingContext context, IndustrialKnobPresentation frame, KnobScale scale)
    {
        var placed = new List<Rect>();
        // Endpoints get priority. Intermediate numbers that overlap are omitted.
        var order = new[] { 0, MajorDivisions }.Concat(Enumerable.Range(1, MajorDivisions - 1));
        var format = scale.Minimum.ToString("G6", CultureInfo.InvariantCulture) == scale.Maximum.ToString("G6", CultureInfo.InvariantCulture) ? "G17" : "G6";
        foreach (var i in order)
        {
            var fraction = i / (double)MajorDivisions;
            var value = i == 0 ? scale.Minimum : i == MajorDivisions ? scale.Maximum : scale.Minimum + fraction * (scale.Maximum - scale.Minimum);
            var label = new FormattedText(value.ToString(format, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture,
                FlowDirection.LeftToRight, Typeface.Default, 10, Text);
            if (label.Width > 64)
                label = new FormattedText(value.ToString(format, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture,
                    FlowDirection.LeftToRight, Typeface.Default, 10 * 64 / label.Width, Text);
            var position = Polar(114, frame.Geometry.AngleAt(fraction)!.Value);
            var x = Math.Clamp(position.X - label.Width / 2, 1, Math.Max(1, 259 - label.Width));
            var y = Math.Clamp(position.Y - label.Height / 2, 1, Math.Max(1, 259 - label.Height));
            var rect = new Rect(x - 2, y - 1, label.Width + 4, label.Height + 2);
            if (placed.Any(r => r.X < rect.Right && rect.X < r.Right && r.Y < rect.Bottom && rect.Y < r.Bottom)) continue;
            placed.Add(rect);
            context.DrawText(label, new Point(x, y));
        }
    }

    private void DrawKnob(DrawingContext context, double? angle, bool isPreview)
    {
        context.DrawEllipse(Shadow, null, new Point(130, 133), 60, 60);
        context.DrawEllipse(KnobStyle == IndustrialKnobStyle.Metal ? Metal : Knurled, Outline, Center, 58, 58);
        if (KnobStyle == IndustrialKnobStyle.Knurled)
        {
            for (var i = 0; i < 40; i++)
                context.DrawLine(Knurl, Polar(48, i * 9 + (angle ?? 0)), Polar(56, i * 9 + (angle ?? 0)));
            context.DrawEllipse(Face, Rim, Center, 46, 46);
        }
        else if (KnobStyle == IndustrialKnobStyle.Metal)
        {
            for (var radius = 52; radius >= 16; radius -= 4)
                context.DrawEllipse(null, MetalGroove, Center, radius, radius);
        }
        if (angle is not double a)
        {
            // No fake shaft angle when acquisition is not representable.
            context.DrawLine(Warning, new Point(119, 119), new Point(141, 141));
            context.DrawLine(Warning, new Point(141, 119), new Point(119, 141));
            return;
        }
        if (KnobStyle == IndustrialKnobStyle.Grip)
        {
            var radians = a * Math.PI / 180;
            var c = Math.Cos(radians); var s = Math.Sin(radians);
            using var rotation = context.PushTransform(new Matrix(c, s, -s, c, Center.X, Center.Y));
            context.DrawRectangle(Grip, Outline, new Rect(-17, -48, 34, 96), 7, 7);
            for (var y = 0; y <= 35; y += 7)
                context.DrawLine(GripLine, new Point(-12, y), new Point(12, y));
        }
        context.DrawLine(isPreview ? PreviewPointer : KnobStyle == IndustrialKnobStyle.Metal ? DarkPointer : LightPointer, Polar(19, a), Polar(43, a));
    }
}
