using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Static, non-interactive scanline overlay for the IndustrialScreen template.</summary>
public sealed class IndustrialScreenScanlines : Control
{
    internal const double Pitch = 4;
    internal const double Thickness = 1;
    internal const int MaximumLines = 4096;
    private static readonly IBrush Ink = new ImmutableSolidColorBrush(Color.FromArgb(26, 0, 0, 0));

    internal static int LineCount(Size size)
    {
        if (!double.IsFinite(size.Width) || !double.IsFinite(size.Height) ||
            size.Width <= 0 || size.Height <= 0) return 0;
        return (int)Math.Min(MaximumLines, Math.Ceiling(size.Height / Pitch));
    }

    internal static Rect LineBounds(Size size, int index)
    {
        var pitch = Math.Max(Pitch, size.Height / MaximumLines);
        var y = index * pitch;
        return new Rect(0, y, size.Width, Math.Min(Thickness, Math.Max(0, size.Height - y)));
    }

    public IndustrialScreenScanlines()
    {
        IsHitTestVisible = false;
        Focusable = false;
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        var size = Bounds.Size;
        var count = LineCount(size);
        for (var index = 0; index < count; index++)
            context.DrawRectangle(Ink, null, LineBounds(size, index));
    }
}
