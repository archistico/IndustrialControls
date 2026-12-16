using Avalonia;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class CRT04FaceTests
{
    [Theory]
    [InlineData(712, 576, 1)]
    [InlineData(356, 288, .5)]
    [InlineData(1424, 1152, 2)]
    [InlineData(1000, 576, 1)]
    [InlineData(712, 900, 1)]
    [InlineData(100, 100, 100d / 712)]
    [InlineData(1068, 864, 1.5)]
    public void FitPreservesAllCellsAndCentersCase(double w, double h, double scale)
    {
        var g = CrtGeometry.Fit(new Size(w, h));
        Assert.Equal(scale, g.Scale, 9);
        Assert.Equal(4d / 3, g.Screen.Width / g.Screen.Height, 9);
        Assert.Equal(640 * scale, g.Screen.Width, 9);
        Assert.Equal(480 * scale, g.Screen.Height, 9);
        Assert.Equal((w - g.Case.Width) / 2, g.Case.X, 9);
        Assert.Equal((h - g.Case.Height) / 2, g.Case.Y, 9);
        Assert.True(g.Screen.X > g.Case.X && g.Screen.Right < g.Case.Right);
        Assert.True(g.Screen.Y > g.Case.Y && g.Screen.Bottom < g.Case.Bottom);
    }

    [Theory]
    [InlineData(0, 576)]
    [InlineData(712, 0)]
    [InlineData(-1, 576)]
    [InlineData(double.PositiveInfinity, 576)]
    [InlineData(712, double.NaN)]
    public void InvalidViewportHasNoGeometry(double w, double h)
        => Assert.Equal(0d, CrtGeometry.Fit(new Size(w, h)).Scale);

    [Fact]
    public void BgraPreservesAllThreeIntensityLevelsAndLastPixel()
    {
        var b = new CrtTerminalBuffer();
        b.Write(" ", CrtCellAttributes.Inverse);
        b.MoveCursor(79, 29);
        b.Write(" ", CrtCellAttributes.Inverse | CrtCellAttributes.Intense);
        var f = new CrtTextRenderer().Render(b.GetViewportSnapshot());
        byte[] pixels = CrtFace.ToBgra(f);
        Assert.Equal(640 * 480 * 4, pixels.Length);
        Assert.Equal(new byte[] { 0xA9, 0xE8, 0xA2, 255 }, pixels[..4]);
        Assert.Equal(new byte[] { 0x12, 0x1C, 0x0B, 255 }, pixels[32..36]);
        Assert.Equal(new byte[] { 0xD0, 0xFF, 0xCB, 255 }, pixels[^4..]);
    }

    [Fact]
    public Task FaceFollowsNewSnapshotsAtBottomWithoutChangingBuffer() =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            var b = new CrtTerminalBuffer();
            for (int i = 0; i < 29; i++) b.WriteLine("A");
            b.Write("B");
            var face = new CrtFace { Width = 712, Height = 576 };
            host.Children.Add(face);
            face.Present(b.GetViewportSnapshot());
            var before = face.Frame;
            b.Write("\nC");
            var snapshot = b.GetViewportSnapshot();
            face.Present(snapshot);
            Assert.NotSame(before, face.Frame);
            Assert.Equal(1, b.HistoryCount);
            Assert.Equal(29, snapshot.CursorRow);
            Assert.Equal('B', snapshot[0, 28].Character);
            Assert.Equal('C', snapshot[0, 29].Character);
            Assert.Equal('A', b.GetHistorySnapshot()[0, 0].Character);
            Assert.Equal(snapshot.Revision, b.Revision);
            Assert.False(face.Focusable);
            Assert.False(face.IsHitTestVisible);
            window.UpdateLayout();
            Assert.Equal(4d / 3, face.Geometry.Screen.Width / face.Geometry.Screen.Height, 9);
            host.Children.Remove(face);
            Assert.False(face.HasBitmap);
        }, 800, 640);

    [Fact]
    public Task StaticFaceReusesFrameAcrossResizeAndPowerChanges() =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            var b = new CrtTerminalBuffer(); b.Write("SYSTEM ONLINE");
            var snapshot = b.GetViewportSnapshot();
            var face = new CrtFace { Width = 712, Height = 576 };
            host.Children.Add(face); face.Present(snapshot); window.UpdateLayout();
            var frame = face.Frame;
            face.Width = 356; face.Height = 288;
            face.Present(snapshot, powered: false); window.UpdateLayout();
            Assert.Same(frame, face.Frame); Assert.False(face.HasBitmap);
            face.Present(snapshot, powered: true);
            Assert.Same(frame, face.Frame);
            Assert.Equal(.5, face.Geometry.Scale, 9);
        }, 800, 640);
}
