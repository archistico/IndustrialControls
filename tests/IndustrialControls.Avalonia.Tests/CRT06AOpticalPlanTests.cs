using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class CRT06AOpticalPlanTests
{
    [Theory]
    [InlineData(0, 0, 0, 0)]
    [InlineData(0, 0, .4, 0)]
    [InlineData(0, 0, .4, .1)]
    [InlineData(0, .2, .4, .1)]
    [InlineData(0, .3, .4, .1)]
    [InlineData(1, .2, .4, .1)]
    [InlineData(2, .3, .4, .1)]
    [InlineData(1, 1, 1, 1)]
    [InlineData(2, .137, .493, .823)]
    public void PlanIsByteExactOnChangingFrames(int phosphor, double curvature, double scan, double mask)
    {
        var settings = new CrtOptics((CrtPhosphor)phosphor, curvature, scan, mask);
        var plan = new CrtOpticalPlan(settings);
        var buffer = new CrtTerminalBuffer();
        var renderer = new CrtTextRenderer();
        for (int i = 0; i < 30; i++)
            buffer.WriteLine($"{i:D4}  ABCDEFGHIJKLMNOPQRSTUVWXYZ 0123456789 !?/#".PadRight(79) + "|", (CrtCellAttributes)(i % 8));
        for (int i = 0; i < 3; i++)
        {
            var frame = renderer.Render(buffer.GetViewportSnapshot());
            var expected = CrtOpticalRenderer.RenderReference(frame, settings);
            var actual = plan.Render(frame);
            Assert.Equal(expected, actual);
            actual[0] ^= 255;
            Assert.Equal(expected, plan.Render(frame));
            buffer.WriteLine($"NEW ROW {i}");
        }
        Assert.Equal(curvature == 0 ? 48 : 1228848, plan.LookupBytes);
    }

    [Fact]
    public void VignettePreservesCenterAndDimsCorners()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new CrtOptics(CrtPhosphor.Green, vignette: double.NaN));
        var buffer = new CrtTerminalBuffer();
        buffer.Write(" ", CrtCellAttributes.Inverse);
        var frame = new CrtTextRenderer().Render(buffer.GetViewportSnapshot());
        var fast = new CrtOpticalPlan(CrtOptics.Fast()).Render(frame);
        var settings = CrtOptics.Vignetted();
        var pixels = new CrtOpticalPlan(settings).Render(frame);
        Assert.Equal(CrtOpticalRenderer.RenderReference(frame, settings), pixels);
        Assert.True(pixels[1] < fast[1]);
        int center = (240 * CrtTextFrame.Width + 320) * 4;
        Assert.Equal(fast[center + 1], pixels[center + 1]);
    }

    [Fact]
    public void PresetsRetainReferenceAndUserSettings()
    {
        Assert.Equal(new CrtOptics(CrtPhosphor.Green, .1, .15, 0), CrtOptics.Clean());
        Assert.Equal(new CrtOptics(CrtPhosphor.Green, 0, .4, 0), CrtOptics.Fast());
        Assert.Equal(new CrtOptics(CrtPhosphor.Green, .2, .4, .1), CrtOptics.Classic());
        Assert.Equal(new CrtOptics(CrtPhosphor.Green, .3, .4, .1), CrtOptics.Retro());
    }

    [Fact]
    public void ReusedBuffersPreservePublishedFramesAndAvoidPerUpdateAllocations()
    {
        var buffer = new CrtTerminalBuffer();
        buffer.Write("0808");
        var first = buffer.GetViewportSnapshot();
        buffer.WriteLine(" NEXT", CrtCellAttributes.Inverse);
        var second = buffer.GetViewportSnapshot();
        var renderer = new CrtTextRenderer();
        var retained = renderer.Render(first);
        var plan = new CrtOpticalPlan(CrtOptics.Vignetted());
        var expected = plan.Render(retained);
        var output = new byte[expected.Length];
        renderer.ComposeInto(plan, output);
        Assert.Equal(expected, output);
        renderer.Present(second);
        renderer.ComposeInto(plan, output);
        Assert.Equal(plan.Render(new CrtTextFrame(second)), output);
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 10; i++)
        {
            renderer.Present(i % 2 == 0 ? first : second);
            renderer.ComposeInto(plan, output);
        }
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.Equal(0, allocated);
        Assert.Equal(expected, plan.Render(retained));
        renderer.ReleaseScratch();
        renderer.Present(first);
        renderer.ComposeInto(plan, output);
        Assert.Equal(expected, output);
    }

    [Fact]
    public Task FaceReusesPlanAcrossUpdatesAndReleasesOnOffAndDetach() =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            var buffer = new CrtTerminalBuffer(); buffer.Write("INITIAL");
            var face = new CrtFace { Width = 712, Height = 576 };
            Assert.Equal(CrtOptics.Fast(), face.Optics);
            host.Children.Add(face); face.SetOptics(CrtOptics.Classic());
            // Exercise the same managed composition path used by MakeBitmap; actual
            // native bitmap capture is part of benchmark-crt06a.cmd on desktop.
            void Draw() => Assert.Equal(CrtTextFrame.PixelCount * 4, face.ComposeFrame().Length);
            face.Present(buffer.GetViewportSnapshot()); Draw();
            var plan = Assert.IsType<CrtOpticalPlan>(face.OpticalPlan);
            buffer.WriteLine("NEXT"); face.Present(buffer.GetViewportSnapshot()); Draw();
            Assert.Same(plan, face.OpticalPlan);
            face.SetOptics(CrtOptics.Retro()); Assert.Null(face.OpticalPlan); Draw();
            Assert.NotSame(plan, face.OpticalPlan);
            face.Present(buffer.GetViewportSnapshot(), powered: false); Assert.Null(face.OpticalPlan);
            face.Present(buffer.GetViewportSnapshot()); Draw(); Assert.NotNull(face.OpticalPlan);
            host.Children.Remove(face); Assert.Null(face.OpticalPlan);
        }, 800, 640);
}
