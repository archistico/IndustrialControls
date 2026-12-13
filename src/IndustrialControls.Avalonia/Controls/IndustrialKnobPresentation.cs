using System.Globalization;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Original Industrial90 physical knob finishes.</summary>
public enum IndustrialKnobStyle { Knurled, Metal, Grip }

/// <summary>Immutable template presentation; applications configure IndustrialKnob instead.</summary>
public sealed class IndustrialKnobPresentation
{
    private IndustrialKnobPresentation(KnobScale? scale, KnobGeometry geometry, double value, bool isPreview = false, SignalQuality quality = SignalQuality.Good)
    {
        Scale = scale;
        Geometry = geometry;
        IsPreview = isPreview;
        Quality = quality;
        Fraction = quality is SignalQuality.Good or SignalQuality.Uncertain ? scale?.FractionOf(value) : null;
        Angle = Fraction is double fraction ? geometry.AngleAt(fraction) : null;
    }

    internal bool IsPreview { get; }
    internal SignalQuality Quality { get; }
    internal KnobScale? Scale { get; }
    internal KnobGeometry Geometry { get; }
    internal double? Fraction { get; }
    internal double? Angle { get; }

    internal static IndustrialKnobPresentation Create(double minimum, double maximum, double value,
        int? detents, double start, double sweep, bool clockwise, SignalQuality quality = SignalQuality.Good)
    {
        var geometry = new KnobGeometry(start, sweep, clockwise);
        KnobScale? scale = null;
        try { scale = new KnobScale(minimum, maximum, detents); }
        catch (ArgumentException) { /* bindings may temporarily form an invalid scale */ }
        return new(scale, geometry, value, quality: quality);
    }

    // Display precision never modifies the acquired value or angular position.
    internal (string Number, string Diagnostic, string Status) Format(double value, int decimals, int digits)
    {
        if (Scale is null) return ("", "SCALE ERROR", "INVALID SCALE / READ ONLY");
        if (Quality == SignalQuality.Bad) return ("", "BAD DATA", "BAD QUALITY / READ ONLY");
        if (Quality == SignalQuality.Unavailable || !double.IsFinite(value)) return ("", "NO DATA", "INVALID VALUE / READ ONLY");
        var number = value.ToString($"F{decimals}", CultureInfo.InvariantCulture);
        var outside = Fraction is null;
        var qualityText = Quality == SignalQuality.Uncertain ? "UNCERTAIN / " : "";
        // Match the existing seven-segment capacity contract, including sign and dot.
        if (SevenSegmentModel.Create(number, "", digits, true).State != SevenSegmentState.Numeric)
            return ("", "OVERFLOW", qualityText + (outside ? "OUT OF SCALE / OVERFLOW / READ ONLY" : "DISPLAY OVERFLOW / READ ONLY"));
        return (number, "", qualityText + (outside ? "OUT OF SCALE / READ ONLY" : "READ ONLY"));
    }

    internal IndustrialKnobPresentation WithFeedback(double value, SignalQuality quality) => new(Scale, Geometry, value, quality: quality);

    internal IndustrialKnobPresentation WithValue(double value) => new(Scale, Geometry, value, isPreview: true);

    internal int ActiveSegments(int count) => Fraction is double f
        ? Math.Clamp((int)Math.Floor(f * count + .5), 0, count) : 0;

    internal int VisibleDetentStride(double radius)
    {
        if (Scale?.DetentCount is not int count) return 1;
        var distance = radius * Geometry.Sweep * Math.PI / 180 / (count - 1);
        return Math.Clamp((int)Math.Ceiling(4 / Math.Max(.001, distance)), 1, count - 1);
    }
}
