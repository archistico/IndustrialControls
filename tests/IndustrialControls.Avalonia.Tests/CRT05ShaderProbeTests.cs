using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Demo;
using SkiaSharp;

namespace IndustrialControls.Avalonia.Tests;

public sealed class CRT05ShaderProbeTests
{
    private static byte[] Frame()
    {
        var b = new CrtTerminalBuffer();
        b.Write(" ", CrtCellAttributes.Inverse);
        b.MoveCursor(79, 29);
        b.Write(" ", CrtCellAttributes.Intense | CrtCellAttributes.Inverse);
        return CrtFace.ToBgra(new CrtTextRenderer().Render(b.GetViewportSnapshot()));
    }

    [Fact]
    public void IdentityShaderPreservesEveryPixel()
    {
        byte[] source = Frame();
        using var bitmap = new SKBitmap(CrtShaderProbe.FrameInfo);
        using var canvas = new SKCanvas(bitmap);
        Assert.True(CrtShaderProbe.TryDraw(canvas, source, 0, CrtShaderProbe.Source, out string detail), detail);
        for (int y = 0; y < 480; y++)
        for (int x = 0; x < 640; x++)
        {
            int i = (y * 640 + x) * 4;
            var actual = bitmap.GetPixel(x, y);
            Assert.Equal(new SKColor(source[i + 2], source[i + 1], source[i], 255), actual);
        }
    }

    [Fact]
    public void AlternatingRowsAttenuateButDoNotMovePixels()
    {
        byte[] source = Frame();
        using var bitmap = new SKBitmap(CrtShaderProbe.FrameInfo);
        using var canvas = new SKCanvas(bitmap);
        Assert.True(CrtShaderProbe.TryDraw(canvas, source, .2f, CrtShaderProbe.Source, out string detail), detail);
        foreach (var (x, y) in new[] { (0, 0), (0, 1), (8, 2), (8, 3), (639, 478), (639, 479) })
        {
            int i = (y * 640 + x) * 4;
            double gain = y % 2 == 0 ? 1 : .8;
            var actual = bitmap.GetPixel(x, y);
            Assert.InRange(Math.Abs(actual.Red - source[i + 2] * gain), 0, 1.1);
            Assert.InRange(Math.Abs(actual.Green - source[i + 1] * gain), 0, 1.1);
            Assert.InRange(Math.Abs(actual.Blue - source[i] * gain), 0, 1.1);
            Assert.Equal((byte)255, actual.Alpha);
        }
    }

    [Fact]
    public void InvalidShaderLeavesExistingSurfaceIntact()
    {
        using var bitmap = new SKBitmap(CrtShaderProbe.FrameInfo);
        using var canvas = new SKCanvas(bitmap);
        canvas.Clear(SKColors.Magenta);
        Assert.False(CrtShaderProbe.TryDraw(canvas, Frame(), 0, CrtShaderProbe.InvalidSource, out string detail));
        Assert.StartsWith("compile:", detail);
        Assert.Equal(SKColors.Magenta, bitmap.GetPixel(0, 0));
        Assert.Equal(SKColors.Magenta, bitmap.GetPixel(639, 479));
    }

    [Fact]
    public void ShaderDoesNotMutateSourceAndRepeatedDrawsAreDeterministic()
    {
        byte[] source = Frame(); byte[] copy = (byte[])source.Clone();
        using var first = new SKBitmap(CrtShaderProbe.FrameInfo);
        using var second = new SKBitmap(CrtShaderProbe.FrameInfo);
        using var a = new SKCanvas(first); using var b = new SKCanvas(second);
        Assert.True(CrtShaderProbe.TryDraw(a, source, .2f, CrtShaderProbe.Source, out string detail), detail);
        Assert.True(CrtShaderProbe.TryDraw(b, source, .2f, CrtShaderProbe.Source, out detail), detail);
        Assert.Equal(copy, source);
        Assert.Equal(first.Pixels, second.Pixels);
    }

    [Theory]
    [InlineData(-.1f)]
    [InlineData(1.1f)]
    [InlineData(float.NaN)]
    [InlineData(float.PositiveInfinity)]
    public void InvalidAttenuationIsRejected(float value)
    {
        using var bitmap = new SKBitmap(CrtShaderProbe.FrameInfo);
        using var canvas = new SKCanvas(bitmap);
        Assert.Throws<ArgumentOutOfRangeException>(() => CrtShaderProbe.TryDraw(canvas, Frame(), value, CrtShaderProbe.Source, out _));
    }

    [Fact]
    public void IncorrectFrameSizeIsRejected()
    {
        using var bitmap = new SKBitmap(CrtShaderProbe.FrameInfo);
        using var canvas = new SKCanvas(bitmap);
        Assert.Throws<ArgumentException>(() => CrtShaderProbe.TryDraw(canvas, new byte[4], 0, CrtShaderProbe.Source, out _));
    }
}
