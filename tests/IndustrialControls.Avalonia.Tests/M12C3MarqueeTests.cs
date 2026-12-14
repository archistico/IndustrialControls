using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12C3MarqueeTests
{
    [Theory]
    [InlineData(LedMatrixSize.Font5x7, 1, 304, 16, 22)]
    [InlineData(LedMatrixSize.Font5x7, 1, 304, 42, 16)]
    [InlineData(LedMatrixSize.Font7x9, 1, 304, 16, 21)]
    [InlineData(LedMatrixSize.Font7x9, 1, 304, 42, 12)]
    [InlineData(LedMatrixSize.Font7x9, 0, 304, 42, 13)]
    [InlineData(LedMatrixSize.Font7x9, 8, 304, 42, 6)]
    [InlineData(LedMatrixSize.Font5x7, 1, 303.99, 42, 15)]
    [InlineData(LedMatrixSize.Font5x7, 1, 534.4, 42, 28)]
    [InlineData(LedMatrixSize.Font5x7, 1, 534.39, 42, 27)]
    [InlineData(LedMatrixSize.Font5x7, 1, 304, 10.5, 33)]
    [InlineData(LedMatrixSize.Font7x9, 1, 304, 13.5, 25)]
    public void WholeCellsFitAtHeightLimitedPitch(LedMatrixSize size, int spacing, double width, double height, int expected)
    {
        var cells = LedMatrixLayout.FitCells(size, spacing, width, height);
        Assert.Equal(expected, cells);
        var layout = LedMatrixLayout.Create(cells, size, spacing, width, height);
        var pitch = Math.Min(3.2, height / layout.Rows);
        Assert.Equal(pitch, layout.Pitch, 10);
        Assert.False(layout.IsTruncated);
        Assert.True(LedMatrixLayout.ContentColumns(cells + 1, layout.Columns, spacing) * pitch > width);
    }

    [Theory]
    [InlineData(0, 20, 0)]
    [InlineData(double.NaN, 20, 0)]
    [InlineData(304, 10, 0)]
    [InlineData(304, double.PositiveInfinity, 0)]
    [InlineData(1e100, 50, 200)]
    public void ViewportLimitsMatchRenderer(double width, double height, int expected) =>
        Assert.Equal(expected, LedMatrixLayout.FitCells(LedMatrixSize.Font5x7, 1, width, height));

    [Fact]
    public Task TemplateUsesActualMatrixBoundsAndReactsToLayoutChanges() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var marquee = new LedMarqueeDisplay { Width = 354, Height = 80, IsRunning = false, Text = "READY" };
        host.Children.Add(marquee);
        window.UpdateLayout();
        var dial = Assert.Single(marquee.GetVisualDescendants().OfType<LedMatrixDial>());
        void Check(int count)
        {
            window.UpdateLayout();
            Assert.Equal(count, marquee.EffectiveVisibleCharacters);
            Assert.Equal(new string(' ', count), marquee.DisplayText);
            Assert.Equal(marquee.DisplayText, dial.Text);
        }
        Check(16);
        marquee.MatrixSize = LedMatrixSize.Font7x9;
        Check(12);
        marquee.Height = 54;
        Check(21);
        marquee.CharacterSpacing = 3;
        Check(17);
        marquee.Padding = new Thickness(22, 9);
        Check(16);
        marquee.Width = 274;
        Check(11);
        marquee.VisibleCharacters = 9;
        marquee.AutoFitVisibleCharacters = false;
        Check(9);
        marquee.Height = 80;
        Check(9);
        marquee.AutoFitVisibleCharacters = true;
        Check(6);
    });

    [Fact]
    public Task SmallResizePreservesWindowAndCache() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var marquee = new LedMarqueeDisplay { Width = 354, Height = 80, Text = "RUN", IsRunning = false };
        host.Children.Add(marquee);
        window.UpdateLayout();
        marquee.AdvanceForDiagnostics();
        var builds = marquee.ScrollSourceBuildCount;
        marquee.Width = 355;
        window.UpdateLayout();
        Assert.Equal(builds, marquee.ScrollSourceBuildCount);
        Assert.EndsWith("R", marquee.DisplayText);
        marquee.Width = 400;
        window.UpdateLayout();
        Assert.Equal(builds + 1, marquee.ScrollSourceBuildCount);
        Assert.Equal(new string(' ', 18), marquee.DisplayText);
    });

    [Fact]
    public Task AutoSizedMarqueeDoesNotGrowWithEachLayoutPass() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        host.Orientation = Orientation.Horizontal;
        var marquee = new LedMarqueeDisplay { Height = 54, VisibleCharacters = 12, Text = "RUN", IsRunning = false };
        host.Children.Add(marquee);
        window.UpdateLayout();
        Assert.InRange(marquee.Bounds.Width, 277, 278);
        Assert.Equal(16, marquee.EffectiveVisibleCharacters);
    });
}
