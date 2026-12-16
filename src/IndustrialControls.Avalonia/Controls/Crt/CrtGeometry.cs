using Avalonia;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Uniform letterboxed placement of the entire instrument, in DIPs.</summary>
internal readonly record struct CrtGeometry(double Scale, Rect Case, Rect Screen)
{
    public const double CaseWidth = 712;
    public const double CaseHeight = 576;
    public static readonly Rect VirtualScreen = new(36, 48, 640, 480);

    public static CrtGeometry Fit(Size available)
    {
        if (!double.IsFinite(available.Width) || !double.IsFinite(available.Height) ||
            available.Width <= 0 || available.Height <= 0) return default;
        double scale = Math.Min(available.Width / CaseWidth, available.Height / CaseHeight);
        double x = (available.Width - CaseWidth * scale) / 2;
        double y = (available.Height - CaseHeight * scale) / 2;
        return new(scale, new Rect(x, y, CaseWidth * scale, CaseHeight * scale),
            new Rect(x + VirtualScreen.X * scale, y + VirtualScreen.Y * scale,
                VirtualScreen.Width * scale, VirtualScreen.Height * scale));
    }
}
