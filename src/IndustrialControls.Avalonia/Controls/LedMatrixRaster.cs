using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace IndustrialControls.Avalonia.Controls;

// One fixed-pitch grid per display. Pixel coverage never changes while the text scrolls.
internal sealed class LedMatrixRaster : IDisposable
{
    internal const int MaxPixels = 262144;
    internal readonly record struct Grid(int Columns, int Step, double Scale, double Offset)
    {
        public double Pitch => LedMatrixLayout.NominalPitch * Scale;
        public int Width => (int)Math.Ceiling(Columns * Pitch);
        public int Height => (int)Math.Ceiling(9 * Pitch + Offset);
    }

    private readonly Grid _grid;
    private readonly byte[] _coverage;
    private readonly int[] _pixels;
    private readonly ulong[] _glyphs;
    private readonly int[] _lit = new int[256];
    private readonly WriteableBitmap _bitmap;
    private Color _color;
    private bool _initialized;
    internal int Updates { get; private set; }
    internal ReadOnlySpan<int> Pixels => _pixels;

    internal LedMatrixRaster(Grid grid)
    {
        _grid = grid;
        _pixels = new int[grid.Width * grid.Height];
        _coverage = new byte[_pixels.Length];
        _glyphs = new ulong[(grid.Columns + grid.Step - 7) / grid.Step];
        _bitmap = new WriteableBitmap(new PixelSize(grid.Width, grid.Height),
            new Vector(96, 96), PixelFormat.Bgra8888, AlphaFormat.Premul);

        // A one-pixel antialiasing ramp around the same radius as the vector dial.
        var pitch = grid.Pitch;
        for (int y = 0; y < grid.Height; y++)
        for (int x = 0; x < grid.Width; x++)
        {
            var dx = (x + .5) % pitch - pitch / 2;
            var dy = (y + .5 - grid.Offset) % pitch - pitch / 2;
            var coverage = Math.Clamp(pitch * .36 + .5 - Math.Sqrt(dx * dx + dy * dy), 0, 1);
            var index = y * grid.Width + x;
            _coverage[index] = (byte)Math.Round(coverage * 255);
            _pixels[index] = Unlit[_coverage[index]];
        }
    }

    private static readonly int[] Unlit = Palette(Color.Parse("#29322D"), new int[256]);

    private static int[] Palette(Color color, int[] result)
    {
        for (int i = 0; i < result.Length; i++)
        {
            int a = (color.A * i + 127) / 255;
            result[i] = a << 24 | ((color.R * a + 127) / 255) << 16 |
                ((color.G * a + 127) / 255) << 8 | (color.B * a + 127) / 255;
        }
        return result;
    }

    internal bool Matches(Grid grid) => grid == _grid;

    internal void Update(string text, LedMatrixLayout layout, Color color, bool powered)
    {
        var recolor = _color != color;
        if (recolor) Palette(color, _lit);
        _color = color;
        bool dirty = !_initialized;
        for (int cell = 0; cell < _glyphs.Length; cell++)
        {
            ulong glyph = powered && cell < layout.Cells ? LedMatrixFont.Glyph(layout.CharacterAt(text, cell)) : 0;
            ulong changes = (_glyphs[cell] ^ glyph) | (recolor ? glyph : 0);
            _glyphs[cell] = glyph;
            while (changes != 0)
            {
                dirty = true;
                int bit = System.Numerics.BitOperations.TrailingZeroCount(changes);
                changes &= changes - 1;
                // The 5x7 mask has a one-dot border and stores each row right to left.
                int column = cell * _grid.Step + 5 - bit % 5;
                int row = 1 + bit / 5;
                PaintDot(column, row, (glyph & (1UL << bit)) != 0 ? _lit : Unlit);
            }
        }
        if (!dirty) return;
        using var target = _bitmap.Lock();
        if (target.RowBytes == _grid.Width * sizeof(int))
            Marshal.Copy(_pixels, 0, target.Address, _pixels.Length);
        else
            for (int y = 0; y < _grid.Height; y++)
                Marshal.Copy(_pixels, y * _grid.Width, target.Address + y * target.RowBytes, _grid.Width);
        _initialized = true;
        Updates++;
    }

    private void PaintDot(int column, int row, int[] palette)
    {
        double pitch = _grid.Pitch;
        int left = (int)Math.Round(column * pitch), right = (int)Math.Round((column + 1) * pitch);
        int top = (int)Math.Round(row * pitch + _grid.Offset), bottom = (int)Math.Round((row + 1) * pitch + _grid.Offset);
        for (int y = top; y < bottom; y++)
        {
            int start = y * _grid.Width;
            for (int i = start + left; i < start + right; i++)
                _pixels[i] = palette[_coverage[i]];
        }
    }

    internal void Draw(DrawingContext context, double top) =>
        context.DrawImage(_bitmap, new Rect(0, top, _grid.Width / _grid.Scale, _grid.Height / _grid.Scale));

    public void Dispose() => _bitmap.Dispose();
}
