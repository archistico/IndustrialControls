using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class CRT03TextRendererTests
{
    [Fact]
    public void EveryPrintableAsciiHasDistinctFixedCellGlyph()
    {
        var glyphs = new HashSet<string>();
        for (int code = 32; code <= 126; code++)
        {
            byte[] rows = Enumerable.Range(0, 16).Select(y => CrtBitmapFont.GetRowMask((char)code, y)).ToArray();
            Assert.All(rows, mask => Assert.Equal(0, mask & 0x83));
            Assert.Equal(0, rows[0]);
            Assert.Equal(0, rows[15]);
            Assert.Equal(code != 32, rows.Any(mask => mask != 0));
            Assert.True(glyphs.Add(Convert.ToHexString(rows)), $"Duplicate glyph U+{code:X4}");
        }
        Assert.Equal(95, glyphs.Count);
    }

    [Fact]
    public void EightHasTwoOpenCountersAndZeroHasAnIsolatedDot()
    {
        foreach (int row in new[] { 3, 4, 5, 6, 8, 9, 10, 11 })
            Assert.Equal(0x44, CrtBitmapFont.GetRowMask('8', row));
        Assert.Equal(0x38, CrtBitmapFont.GetRowMask('8', 7));
        Assert.Equal(0x54, CrtBitmapFont.GetRowMask('0', 7));
        Assert.Equal(0x44, CrtBitmapFont.GetRowMask('O', 7));
    }

    [Theory]
    [InlineData('\0', 0)]
    [InlineData('\u007f', 0)]
    [InlineData('é', 0)]
    [InlineData('A', -1)]
    [InlineData('A', 16)]
    public void InvalidGlyphCoordinatesRejected(char character, int row)
        => Assert.Throws<ArgumentOutOfRangeException>(() => CrtBitmapFont.GetRowMask(character, row));

    [Fact]
    public void EmptyFrameIsExactly640By480()
    {
        var frame = new CrtTextRenderer().Render(new CrtTerminalBuffer().GetViewportSnapshot());
        Assert.Equal(640, CrtTextFrame.Width);
        Assert.Equal(480, CrtTextFrame.Height);
        var bytes = new byte[CrtTextFrame.PixelCount];
        frame.CopyPixels(bytes);
        Assert.All(bytes, value => Assert.Equal((byte)CrtPixel.Background, value));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(7)]
    public void AttributesMapAllPixelsIncludingLastCell(int flags)
    {
        var b = new CrtTerminalBuffer();
        b.MoveCursor(79, 29);
        b.Write("A", (CrtCellAttributes)flags);
        var frame = new CrtTextRenderer().Render(b.GetViewportSnapshot());
        var ink = (flags & 1) != 0 ? CrtPixel.Intense : CrtPixel.Normal;
        for (int y = 0; y < 16; y++)
        for (int x = 0; x < 8; x++)
        {
            bool set = (CrtBitmapFont.GetRowMask('A', y) & (0x80 >> x)) != 0;
            Assert.Equal(set != ((flags & 2) != 0) ? ink : CrtPixel.Background, frame[632 + x, 464 + y]);
        }
        Assert.Equal(CrtPixel.Background, frame[631, 479]);
        Assert.Equal(CrtPixel.Background, frame[639, 463]);
    }

    [Fact]
    public void InverseSpaceFillsEntireCell()
    {
        var b = new CrtTerminalBuffer();
        b.Write(" ", CrtCellAttributes.Inverse | CrtCellAttributes.Intense);
        var frame = new CrtTextRenderer().Render(b.GetViewportSnapshot());
        for (int y = 0; y < 16; y++)
        for (int x = 0; x < 8; x++) Assert.Equal(CrtPixel.Intense, frame[x, y]);
        Assert.Equal(CrtPixel.Background, frame[8, 0]);
    }

    [Fact]
    public void FullGridMatchesGlyphMasksWithoutOverflow()
    {
        var b = new CrtTerminalBuffer();
        string text = new(Enumerable.Range(0, 2400).Select(i => (char)(32 + i % 95)).ToArray());
        b.Write(text);
        var s = b.GetViewportSnapshot();
        var frame = new CrtTextRenderer().Render(s);
        Assert.True(s.WrapPending);
        for (int row = 0; row < 30; row++)
        for (int col = 0; col < 80; col++)
        {
            char ch = text[row * 80 + col];
            for (int y = 0; y < 16; y++)
            for (int x = 0; x < 8; x++)
                Assert.Equal((CrtBitmapFont.GetRowMask(ch, y) & (0x80 >> x)) != 0 ? CrtPixel.Normal : CrtPixel.Background,
                    frame[col * 8 + x, row * 16 + y]);
        }
    }

    [Fact]
    public void CacheIgnoresCursorAndBlinkPhaseButNotOpticalAttributes()
    {
        var b = new CrtTerminalBuffer();
        var renderer = new CrtTextRenderer();
        b.Write("A");
        var s = b.GetViewportSnapshot();
        var first = renderer.Render(s);
        Assert.Same(first, renderer.Render(s));
        b.MoveCursor(0, 0);
        Assert.Same(first, renderer.Render(b.GetViewportSnapshot()));
        b.Write("A", CrtCellAttributes.Blink);
        Assert.Same(first, renderer.Render(b.GetViewportSnapshot()));
        b.MoveCursor(0, 0);
        b.Write("A", CrtCellAttributes.Intense);
        Assert.NotSame(first, renderer.Render(b.GetViewportSnapshot()));
    }

    [Fact]
    public void DifferentBuffersWithSameRevisionCannotAlias()
    {
        var a = new CrtTerminalBuffer();
        var b = new CrtTerminalBuffer();
        a.Write("A"); b.Write("B");
        Assert.Equal(a.Revision, b.Revision);
        var renderer = new CrtTextRenderer();
        Assert.NotSame(renderer.Render(a.GetViewportSnapshot()), renderer.Render(b.GetViewportSnapshot()));
    }

    [Fact]
    public void HistoryViewportAndLiveUseDifferentPixels()
    {
        var b = new CrtTerminalBuffer();
        b.WriteLine("A");
        for (int i = 0; i < 29; i++) b.WriteLine("B");
        Assert.Equal(1, b.HistoryCount);
        var renderer = new CrtTextRenderer();
        Assert.NotSame(renderer.Render(b.GetViewportSnapshot()), renderer.Render(b.GetViewportSnapshot(1)));
        Assert.Throws<ArgumentException>(() => renderer.Render(b.GetHistorySnapshot()));
    }

    [Fact]
    public void FrameCopiesAndCacheResetCannotMutatePreviousFrame()
    {
        var b = new CrtTerminalBuffer();
        b.Write("A");
        var renderer = new CrtTextRenderer();
        var s = b.GetViewportSnapshot();
        var old = renderer.Render(s);
        var bytes = new byte[CrtTextFrame.PixelCount];
        old.CopyPixels(bytes);
        var original = (byte[])bytes.Clone();
        Array.Fill(bytes, (byte)255);
        b.Clear();
        renderer.Render(b.GetViewportSnapshot());
        renderer.ClearCache();
        Assert.NotSame(old, renderer.Render(s));
        old.CopyPixels(bytes);
        Assert.Equal(original, bytes);
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(640, 0)]
    [InlineData(0, -1)]
    [InlineData(0, 480)]
    public void InvalidPixelCoordinatesRejected(int x, int y)
    {
        var frame = new CrtTextRenderer().Render(new CrtTerminalBuffer().GetViewportSnapshot());
        Assert.Throws<ArgumentOutOfRangeException>(() => frame[x, y]);
    }

    [Fact]
    public void RendererRemainsInternalAndRejectsNull()
    {
        Assert.False(typeof(CrtBitmapFont).IsPublic);
        Assert.False(typeof(CrtTextFrame).IsPublic);
        Assert.False(typeof(CrtTextRenderer).IsPublic);
        Assert.Throws<ArgumentNullException>(() => new CrtTextRenderer().Render(null!));
    }
}
