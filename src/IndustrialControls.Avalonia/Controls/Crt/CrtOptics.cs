namespace IndustrialControls.Avalonia.Controls;

public enum CrtPhosphor { Green, Amber, White }

/// <summary>Normalized static optical settings. Default is the neutral CRT04 reference.</summary>
public readonly record struct CrtOptics
{
    public CrtOptics(CrtPhosphor phosphor, double curvature = 0, double scanline = 0, double phosphorMask = 0, double vignette = 0)
    {
        if (!Enum.IsDefined(phosphor)) throw new ArgumentOutOfRangeException(nameof(phosphor));
        Validate(curvature, nameof(curvature));
        Validate(scanline, nameof(scanline));
        Validate(phosphorMask, nameof(phosphorMask));
        Validate(vignette, nameof(vignette));
        Vignette = vignette;
        Phosphor = phosphor;
        Curvature = curvature;
        Scanline = scanline;
        PhosphorMask = phosphorMask;
    }

    public CrtPhosphor Phosphor { get; }
    public double Curvature { get; }
    public double Scanline { get; }
    public double PhosphorMask { get; }
    public double Vignette { get; }
    public static CrtOptics Vignetted(CrtPhosphor phosphor = CrtPhosphor.Green) => new(phosphor, scanline: .4, vignette: .18);

    public static CrtOptics Clean(CrtPhosphor phosphor = CrtPhosphor.Green) => new(phosphor, .10, .15, 0);

    // CRT06A candidates. Keep the historical Clean and neutral reference unchanged.
    public static CrtOptics Fast(CrtPhosphor phosphor = CrtPhosphor.Green) => new(phosphor, 0, .40, 0);
    public static CrtOptics Classic(CrtPhosphor phosphor = CrtPhosphor.Green) => new(phosphor, .20, .40, .10);
    public static CrtOptics Retro(CrtPhosphor phosphor = CrtPhosphor.Green) => new(phosphor, .30, .40, .10);

    private static void Validate(double value, string name)
    {
        if (!double.IsFinite(value) || value < 0 || value > 1) throw new ArgumentOutOfRangeException(name);
    }
}

/// <summary>Deterministic software reference compositor, independent of Skia and Avalonia resources.</summary>
internal static class CrtOpticalRenderer
{
    public static (byte R, byte G, byte B) ColorOf(CrtPhosphor phosphor, CrtPixel pixel) => (phosphor, pixel) switch
    {
        (CrtPhosphor.Green, CrtPixel.Background) => (0x0B, 0x1C, 0x12),
        (CrtPhosphor.Green, CrtPixel.Normal) => (0xA2, 0xE8, 0xA9),
        (CrtPhosphor.Green, CrtPixel.Intense) => (0xCB, 0xFF, 0xD0),
        (CrtPhosphor.Amber, CrtPixel.Background) => (0x23, 0x18, 0x0A),
        (CrtPhosphor.Amber, CrtPixel.Normal) => (0xFF, 0xCB, 0x78),
        (CrtPhosphor.Amber, CrtPixel.Intense) => (0xFF, 0xE6, 0xB5),
        (CrtPhosphor.White, CrtPixel.Background) => (0x13, 0x1C, 0x1C),
        (CrtPhosphor.White, CrtPixel.Normal) => (0xE1, 0xE9, 0xE5),
        (CrtPhosphor.White, CrtPixel.Intense) => (0xFF, 0xFF, 0xFF),
        _ => throw new ArgumentOutOfRangeException(nameof(pixel))
    };

    // Inverse sampling in normalized coordinates. Each normal edge remains fixed;
    // tangent coordinates may move. Derivatives along each axis are >= 0.5.
    // The .25 bound limits deformation even with a normalized setting of 1.
    internal static (double X, double Y) MapNormalized(double x, double y, double curvature)
    {
        double k = .25 * curvature;
        return (x + k * x * (1 - x * x) * y * y,
                y + k * y * (1 - y * y) * x * x);
    }

    internal static (int X, int Y) SourcePixel(int x, int y, double curvature)
    {
        if (curvature == 0) return (x, y);
        var mapped = MapNormalized(2d * x / (CrtTextFrame.Width - 1) - 1,
            2d * y / (CrtTextFrame.Height - 1) - 1, curvature);
        return ((int)Math.Round((mapped.X + 1) * (CrtTextFrame.Width - 1) / 2),
                (int)Math.Round((mapped.Y + 1) * (CrtTextFrame.Height - 1) / 2));
    }

    public static byte[] Render(CrtTextFrame frame, CrtOptics optics) => new CrtOpticalPlan(optics).Render(frame);

    // Quantize the corner falloff so the plan can store one byte per pixel.
    internal static byte Falloff(int x, int y)
    {
        double dx = 2d * x / (CrtTextFrame.Width - 1) - 1;
        double dy = 2d * y / (CrtTextFrame.Height - 1) - 1;
        double radiusSquared = (dx * dx + dy * dy) / 2;
        return (byte)Math.Round(255 * radiusSquared * radiusSquared);
    }

    // Software reference for parity and same-process A/B benchmarks.
    internal static byte[] RenderReference(CrtTextFrame frame, CrtOptics optics)
    {
        ArgumentNullException.ThrowIfNull(frame);
        var palette = new[] { ColorOf(optics.Phosphor, CrtPixel.Background),
            ColorOf(optics.Phosphor, CrtPixel.Normal), ColorOf(optics.Phosphor, CrtPixel.Intense) };
        var result = new byte[CrtTextFrame.PixelCount * 4];
        for (int y = 0; y < CrtTextFrame.Height; y++)
        {
            double scan = (y & 1) == 0 ? 1 : 1 - .65 * optics.Scanline;
            for (int x = 0; x < CrtTextFrame.Width; x++)
            {
                var source = SourcePixel(x, y, optics.Curvature);
                var color = palette[(int)frame[source.X, source.Y]];
                // A monochrome repeating three-column mask: never removes a whole column.
                double gain = scan * (x % 3 == 2 ? 1 - .30 * optics.PhosphorMask : 1);
                if (optics.Vignette > 0) gain *= 1 - optics.Vignette * Falloff(x, y) / 255;
                int p = (y * CrtTextFrame.Width + x) * 4;
                result[p] = (byte)Math.Round(color.B * gain);
                result[p + 1] = (byte)Math.Round(color.G * gain);
                result[p + 2] = (byte)Math.Round(color.R * gain);
                result[p + 3] = 255;
            }
        }
        return result;
    }
}
