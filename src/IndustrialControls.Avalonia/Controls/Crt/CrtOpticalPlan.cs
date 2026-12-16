using System.Buffers.Binary;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Immutable, owner-scoped optical lookup. No native resources or unbounded cache.</summary>
internal sealed class CrtOpticalPlan
{
    private readonly int[]? _sourceIndices;
    private readonly byte[]? _falloff;
    private readonly uint[] _colors;
    internal CrtOptics Optics { get; }
    internal int LookupBytes => (_sourceIndices?.Length ?? 0) * sizeof(int) + (_falloff?.Length ?? 0) + _colors.Length * sizeof(uint);

    public CrtOpticalPlan(CrtOptics optics)
    {
        Optics = optics;
        if (optics.Curvature != 0)
        {
            _sourceIndices = new int[CrtTextFrame.PixelCount];
            for (int y = 0; y < CrtTextFrame.Height; y++)
            for (int x = 0; x < CrtTextFrame.Width; x++)
            {
                var source = CrtOpticalRenderer.SourcePixel(x, y, optics.Curvature);
                _sourceIndices[y * CrtTextFrame.Width + x] = source.Y * CrtTextFrame.Width + source.X;
            }
        }
        if (optics.Vignette > 0)
        {
            _falloff = new byte[CrtTextFrame.PixelCount];
            for (int y = 0; y < CrtTextFrame.Height; y++)
            for (int x = 0; x < CrtTextFrame.Width; x++)
                _falloff[y * CrtTextFrame.Width + x] = CrtOpticalRenderer.Falloff(x, y);
        }
        int shades = _falloff is null ? 1 : 256;
        _colors = new uint[12 * shades];
        for (int shade = 0; shade < shades; shade++)
        for (int odd = 0; odd < 2; odd++)
        for (int masked = 0; masked < 2; masked++)
        for (int level = 0; level < 3; level++)
        {
            var color = CrtOpticalRenderer.ColorOf(optics.Phosphor, (CrtPixel)level);
            // Identical operation order and midpoint rounding to CRT06.
            double scan = odd == 0 ? 1 : 1 - .65 * optics.Scanline;
            double gain = scan * (masked == 0 ? 1 : 1 - .30 * optics.PhosphorMask);
            gain *= 1 - optics.Vignette * shade / 255;
            uint b = (uint)Math.Round(color.B * gain), g = (uint)Math.Round(color.G * gain), r = (uint)Math.Round(color.R * gain);
            _colors[shade * 12 + odd * 6 + masked * 3 + level] = 0xff000000u | r << 16 | g << 8 | b;
        }
    }

    public byte[] Render(CrtTextFrame frame)
    {
        ArgumentNullException.ThrowIfNull(frame);
        var result = new byte[CrtTextFrame.PixelCount * 4];
        RenderInto(frame.Pixels, result);
        return result;
    }

    internal void RenderInto(ReadOnlySpan<byte> pixels, Span<byte> result)
    {
        if (pixels.Length != CrtTextFrame.PixelCount || result.Length != CrtTextFrame.PixelCount * 4)
            throw new ArgumentException("Expected a complete CRT raster and BGRA destination.");
        var map = _sourceIndices;
        for (int y = 0; y < CrtTextFrame.Height; y++)
        {
            int row = y * CrtTextFrame.Width;
            int colorRow = (y & 1) * 6;
            if (map is null && Optics.PhosphorMask == 0)
            {
                for (int i = row; i < row + CrtTextFrame.Width; i++)
                {
                    int shade = _falloff is null ? 0 : _falloff[i] * 12;
                    BinaryPrimitives.WriteUInt32LittleEndian(result.Slice(i * 4, 4), _colors[shade + colorRow + pixels[i]]);
                }
                continue;
            }
            for (int x = 0; x < CrtTextFrame.Width; x++)
            {
                int i = row + x;
                int shade = _falloff is null ? 0 : _falloff[i] * 12;
                int level = pixels[map is null ? i : map[i]];
                uint bgra = _colors[shade + colorRow + (x % 3 == 2 ? 3 : 0) + level];
                BinaryPrimitives.WriteUInt32LittleEndian(result.Slice(i * 4, 4), bgra);
            }
        }
    }
}
