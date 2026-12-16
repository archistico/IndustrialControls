namespace IndustrialControls.Avalonia.Controls;

/// <summary>Logical intensity, independent of the later phosphor palette.</summary>
internal enum CrtPixel : byte { Background = 0, Normal = 1, Intense = 2 }

/// <summary>Immutable virtual framebuffer. Pixel data is row-major, one byte per pixel.</summary>
internal sealed class CrtTextFrame
{
    public const int Width = CrtTerminalBuffer.Columns * CrtBitmapFont.CellWidth;
    public const int Height = CrtTerminalBuffer.Rows * CrtBitmapFont.CellHeight;
    public const int PixelCount = Width * Height;
    private readonly byte[] _pixels;

    internal CrtTextFrame(CrtBufferSnapshot snapshot)
    {
        _pixels = new byte[PixelCount];
        Rasterize(snapshot, _pixels);
    }

    internal static void Rasterize(CrtBufferSnapshot snapshot, Span<byte> pixels, bool cursor = false, bool hideBlink = false)
    {
        for (int row = 0; row < CrtTerminalBuffer.Rows; row++)
        for (int column = 0; column < CrtTerminalBuffer.Columns; column++)
        {
            CrtCell cell = snapshot[column, row];
            byte ink = (byte)((cell.Attributes & CrtCellAttributes.Intense) != 0 ? CrtPixel.Intense : CrtPixel.Normal);
            bool inverse = (cell.Attributes & CrtCellAttributes.Inverse) != 0;
            if (cursor && snapshot.CursorColumn == column && snapshot.CursorRow == row) inverse = !inverse;
            char glyph = hideBlink && (cell.Attributes & CrtCellAttributes.Blink) != 0 ? ' ' : cell.Character;
            for (int y = 0; y < CrtBitmapFont.CellHeight; y++)
            {
                byte mask = CrtBitmapFont.GetRowMask(glyph, y);
                int start = (row * CrtBitmapFont.CellHeight + y) * Width + column * CrtBitmapFont.CellWidth;
                for (int x = 0; x < CrtBitmapFont.CellWidth; x++)
                {
                    bool set = (mask & (0x80 >> x)) != 0;
                    pixels[start + x] = set != inverse ? ink : (byte)CrtPixel.Background;
                }
            }
        }
    }

    public CrtPixel this[int x, int y]
    {
        get
        {
            if ((uint)x >= Width) throw new ArgumentOutOfRangeException(nameof(x));
            if ((uint)y >= Height) throw new ArgumentOutOfRangeException(nameof(y));
            return (CrtPixel)_pixels[y * Width + x];
        }
    }

    internal ReadOnlySpan<byte> Pixels => _pixels;

    public void CopyPixels(Span<byte> destination) => _pixels.AsSpan().CopyTo(destination);
}

/// <summary>Single-frame cache, per owner. No native resources, timers, or UI dependencies.
/// Published frames are static. Only the display scratch raster includes cursor and blink.</summary>
internal sealed class CrtTextRenderer
{
    private CrtBufferSnapshot? _snapshot;
    private CrtTextFrame? _frame;
    private const CrtCellAttributes OpticalAttributes = CrtCellAttributes.Intense | CrtCellAttributes.Inverse;

    private byte[]? _scratch;

    internal bool HasViewport => _snapshot is not null;

    // Only callers retaining a frame need an immutable, independently owned raster.
    internal CrtTextFrame? Frame => _snapshot is null ? null : _frame ??= new CrtTextFrame(_snapshot);

    public CrtTextFrame Render(CrtBufferSnapshot snapshot)
    {
        Present(snapshot);
        return Frame!;
    }

    internal bool Present(CrtBufferSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        if (snapshot.Rows != CrtTerminalBuffer.Rows || snapshot.ScrollbackOffset is null)
            throw new ArgumentException("A viewport snapshot is required.", nameof(snapshot));

        bool changed = _snapshot is null || !HasSamePixels(_snapshot, snapshot);
        _snapshot = snapshot;
        if (changed) _frame = null;
        return changed;
    }

    internal void ComposeInto(CrtOpticalPlan plan, Span<byte> destination, bool cursor = false, bool hideBlink = false)
    {
        if (_snapshot is null) throw new InvalidOperationException("No viewport presented.");
        if (_frame is not null && !cursor && !hideBlink)
        {
            plan.RenderInto(_frame.Pixels, destination);
            return;
        }
        _scratch ??= new byte[CrtTextFrame.PixelCount];
        CrtTextFrame.Rasterize(_snapshot, _scratch, cursor, hideBlink);
        plan.RenderInto(_scratch, destination);
    }

    internal void ReleaseScratch() => _scratch = null;

    public void ClearCache()
    {
        ReleaseScratch();
        _snapshot = null;
        _frame = null;
    }

    private static bool HasSamePixels(CrtBufferSnapshot before, CrtBufferSnapshot after)
    {
        if (ReferenceEquals(before, after)) return true;
        // Revisions are not globally unique and cursor-only changes do not change pixels.
        for (int row = 0; row < CrtTerminalBuffer.Rows; row++)
        for (int column = 0; column < CrtTerminalBuffer.Columns; column++)
        {
            CrtCell a = before[column, row], b = after[column, row];
            if (a.Character != b.Character || (a.Attributes & OpticalAttributes) != (b.Attributes & OpticalAttributes))
                return false;
        }
        return true;
    }
}
