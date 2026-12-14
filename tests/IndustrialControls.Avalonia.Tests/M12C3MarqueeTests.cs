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
    [InlineData(1, 304, 16, 0)]
    [InlineData(1, 304, 42, 12)]
    [InlineData(1, 304, 28.79, 0)]
    [InlineData(1, 304, 28.8, 12)]
    [InlineData(0, 304, 42, 13)]
    [InlineData(8, 304, 42, 6)]
    [InlineData(1, 303.99, 42, 11)]
    [InlineData(1, 534.4, 42, 21)]
    [InlineData(1, 534.39, 42, 20)]
    [InlineData(1, 304, 10.5, 0)]
    [InlineData(1, 304, 13.5, 0)]
    public void WholeCellsFitAtStandardPitch(int spacing, double width, double height, int expected)
    {
        var layout = LedMatrixLayout.CreateStandard(200, spacing, width, height);
        Assert.Equal(expected, layout.Cells);
        if (expected == 0) return;
        Assert.Equal(3.2, layout.Pitch);
        Assert.True(LedMatrixLayout.ContentColumns(expected, layout.Columns, spacing) * layout.Pitch <= width + 1e-8);
        Assert.True(LedMatrixLayout.ContentColumns(expected + 1, layout.Columns, spacing) * layout.Pitch > width);
    }

    [Theory]
    [InlineData(0, 20, 0)]
    [InlineData(double.NaN, 20, 0)]
    [InlineData(304, 10, 0)]
    [InlineData(304, double.PositiveInfinity, 0)]
    [InlineData(1e100, 50, 200)]
    public void ViewportLimitsMatchRenderer(double width, double height, int expected) =>
        Assert.Equal(expected, LedMatrixLayout.CreateStandard(200, 1, width, height).Cells);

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
        Check(12);
        marquee.MatrixSize = LedMatrixSize.Font5x7;
        Assert.Equal(LedMatrixSize.Font7x9, marquee.MatrixSize);
        Check(12);
        marquee.Height = 54;
        Check(12);
        marquee.CharacterSpacing = 3;
        Check(9);
        marquee.Padding = new Thickness(22, 9);
        Check(9);
        marquee.Width = 274;
        Check(6);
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
        Assert.Equal(new string(' ', 13), marquee.DisplayText);
    });

    [Fact]
    public Task AutoSizedMarqueeDoesNotGrowWithEachLayoutPass() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        host.Orientation = Orientation.Horizontal;
        var marquee = new LedMarqueeDisplay { Height = 54, VisibleCharacters = 12, Text = "RUN", IsRunning = false };
        host.Children.Add(marquee);
        window.UpdateLayout();
        Assert.InRange(marquee.Bounds.Width, 354, 355);
        Assert.Equal(12, marquee.EffectiveVisibleCharacters);
    });
}
