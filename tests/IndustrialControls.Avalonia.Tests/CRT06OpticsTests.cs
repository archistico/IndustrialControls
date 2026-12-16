using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class CRT06OpticsTests
{
    private static CrtTextFrame Frame()
    {
        var buffer = new CrtTerminalBuffer();
        buffer.Write(" ", CrtCellAttributes.Inverse);
        buffer.MoveCursor(79, 29);
        buffer.Write(" ", CrtCellAttributes.Inverse | CrtCellAttributes.Intense);
        return new CrtTextRenderer().Render(buffer.GetViewportSnapshot());
    }

    [Theory]
    [InlineData(0, 0xA2E8A9, 0x0B1C12, 0xCBFFD0)]
    [InlineData(1, 0xFFCB78, 0x23180A, 0xFFE6B5)]
    [InlineData(2, 0xE1E9E5, 0x131C1C, 0xFFFFFF)]
    public void PalettesPreserveThreeLevelsAndOpaqueAlpha(int phosphor, int normal, int background, int intense)
    {
        var pixels = CrtOpticalRenderer.Render(Frame(), new CrtOptics((CrtPhosphor)phosphor));
        static byte[] Bgra(int rgb) => [(byte)rgb, (byte)(rgb >> 8), (byte)(rgb >> 16), 255];
        Assert.Equal(CrtTextFrame.PixelCount * 4, pixels.Length);
        Assert.Equal(Bgra(normal), pixels[..4]);
        Assert.Equal(Bgra(background), pixels[32..36]);
        Assert.Equal(Bgra(intense), pixels[^4..]);
        Assert.True(Enumerable.Range(0, CrtTextFrame.PixelCount).All(i => pixels[i * 4 + 3] == 255));
    }

    [Theory]
    [InlineData(-1, 0, 0, 0)]
    [InlineData(3, 0, 0, 0)]
    [InlineData(0, -.01, 0, 0)]
    [InlineData(0, 1.01, 0, 0)]
    [InlineData(0, double.NaN, 0, 0)]
    [InlineData(0, 0, -.01, 0)]
    [InlineData(0, 0, 1.01, 0)]
    [InlineData(0, 0, double.PositiveInfinity, 0)]
    [InlineData(0, 0, 0, -.01)]
    [InlineData(0, 0, 0, 1.01)]
    [InlineData(0, 0, 0, double.NegativeInfinity)]
    public void InvalidSettingsRejected(int phosphor, double curvature, double scan, double mask)
        => Assert.Throws<ArgumentOutOfRangeException>(() => new CrtOptics((CrtPhosphor)phosphor, curvature, scan, mask));

    [Theory]
    [InlineData(0)]
    [InlineData(.10)]
    [InlineData(1)]
    public void WarpIsBoundedMonotoneAndSamplesEveryCell(double curvature)
    {
        var covered = new bool[80 * 30];
        bool valid = true;
        for (int y = 0; y < CrtTextFrame.Height; y++)
        for (int x = 0; x < CrtTextFrame.Width; x++)
        {
            var p = CrtOpticalRenderer.SourcePixel(x, y, curvature);
            if (p.X < 0 || p.X >= 640 || p.Y < 0 || p.Y >= 480) { valid = false; continue; }
            covered[p.Y / 16 * 80 + p.X / 8] = true;
            if (x == 0 && p.X != 0 || x == 639 && p.X != 639 ||
                y == 0 && p.Y != 0 || y == 479 && p.Y != 479) valid = false;
            if (x > 0 && p.X < CrtOpticalRenderer.SourcePixel(x - 1, y, curvature).X ||
                y > 0 && p.Y < CrtOpticalRenderer.SourcePixel(x, y - 1, curvature).Y) valid = false;
            if (curvature == 0 && p != (x, y)) valid = false;
        }
        Assert.True(valid);
        Assert.All(covered, cell => Assert.True(cell));
    }

    [Fact]
    public void WarpActuallyBendsAndPreservesSymmetry()
    {
        var p = CrtOpticalRenderer.MapNormalized(.5, .75, 1);
        Assert.True(p.X > .5 && p.Y > .75);
        var mirror = CrtOpticalRenderer.MapNormalized(-.5, -.75, 1);
        Assert.Equal(-p.X, mirror.X, 12);
        Assert.Equal(-p.Y, mirror.Y, 12);
        Assert.Equal((0d, 0d), CrtOpticalRenderer.MapNormalized(0, 0, 1));
    }

    [Fact]
    public void NeutralMatchesCrt04FormulaForEveryPixel()
    {
        var frame = Frame();
        var pixels = CrtOpticalRenderer.Render(frame, default);
        var expected = new byte[pixels.Length];
        for (int y = 0; y < 480; y++)
        for (int x = 0; x < 640; x++)
        {
            var rgb = frame[x, y] switch { CrtPixel.Normal => 0xA2E8A9, CrtPixel.Intense => 0xCBFFD0, _ => 0x0B1C12 };
            int i = (y * 640 + x) * 4;
            expected[i] = (byte)rgb; expected[i + 1] = (byte)(rgb >> 8);
            expected[i + 2] = (byte)(rgb >> 16); expected[i + 3] = 255;
        }
        Assert.Equal(expected, pixels);
        Assert.Equal(expected, CrtFace.ToBgra(frame));
    }

    [Fact]
    public void ScanlineAndMaskAreIndependentAndComposeWithoutBlanking()
    {
        var frame = Frame();
        var scan = CrtOpticalRenderer.Render(frame, new(CrtPhosphor.Green, scanline: 1));
        var mask = CrtOpticalRenderer.Render(frame, new(CrtPhosphor.Green, phosphorMask: 1));
        var both = CrtOpticalRenderer.Render(frame, new(CrtPhosphor.Green, scanline: 1, phosphorMask: 1));
        static byte G(byte[] bytes, int x, int y) => bytes[(y * 640 + x) * 4 + 1];
        Assert.Equal((byte)232, G(scan, 2, 0));
        Assert.Equal((byte)81, G(scan, 2, 1));
        Assert.Equal((byte)162, G(mask, 2, 0));
        Assert.Equal((byte)232, G(mask, 3, 1));
        Assert.Equal((byte)57, G(both, 2, 1));
        Assert.Equal((byte)81, G(both, 3, 1));
        Assert.True(Enumerable.Range(0, CrtTextFrame.PixelCount).All(i => both[i * 4 + 3] == 255 && both[i * 4 + 1] > 0));
    }

    [Fact]
    public void EffectsAreDeterministicAndDoNotModifyIndexedFrame()
    {
        var frame = Frame(); var before = new byte[CrtTextFrame.PixelCount]; frame.CopyPixels(before);
        var settings = CrtOptics.Clean(CrtPhosphor.Amber);
        var a = CrtOpticalRenderer.Render(frame, settings);
        var b = CrtOpticalRenderer.Render(frame, settings);
        Assert.NotSame(a, b); Assert.Equal(a, b);
        a[0] ^= 255;
        Assert.Equal(b, CrtOpticalRenderer.Render(frame, settings));
        var after = new byte[before.Length]; frame.CopyPixels(after); Assert.Equal(before, after);
    }

    [Fact]
    public Task FaceChangesOpticsWithoutChangingFrameOrGeometry() =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            var buffer = new CrtTerminalBuffer(); buffer.Write("TEST");
            var face = new CrtFace { Width = 712, Height = 576 };
            host.Children.Add(face); face.Present(buffer.GetViewportSnapshot()); window.UpdateLayout();
            var frame = face.Frame; var geometry = face.Geometry; long revision = buffer.Revision;
            face.SetOptics(CrtOptics.Clean(CrtPhosphor.White));
            Assert.False(face.HasBitmap); Assert.Same(frame, face.Frame);
            Assert.Equal(geometry, face.Geometry); Assert.Equal(revision, buffer.Revision);
            Assert.Equal(CrtPhosphor.White, face.Optics.Phosphor);
            face.Present(buffer.GetViewportSnapshot(), powered: false);
            Assert.False(face.HasBitmap); Assert.Same(frame, face.Frame);
            face.Present(buffer.GetViewportSnapshot()); Assert.Same(frame, face.Frame);
            Assert.Equal(CrtOptics.Clean(CrtPhosphor.White), face.Optics);
            host.Children.Remove(face); Assert.False(face.HasBitmap);
        }, 800, 640);
}
