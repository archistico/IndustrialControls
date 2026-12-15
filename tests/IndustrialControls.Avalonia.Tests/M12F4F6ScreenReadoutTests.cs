using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12F4F6ScreenReadoutTests
{
    [Theory]
    [InlineData(280, false)]
    [InlineData(360, true)]
    [InlineData(640, true)]
    public Task HeaderUsesMatrixOnlyWhenItFits(double width, bool usesMatrix) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var content = new TextBlock { Text = "PROCESS DATA" };
        var screen = new IndustrialScreen { Width = width, Height = 300, Title = "PROCESS TREND", Content = content };
        host.Children.Add(screen);
        Settle(window);
        var dial = Part<LedMatrixDial>(screen, "PART_ScreenStatusMatrix");
        var fallback = Part<TextBlock>(screen, "PART_DisplayStatus");
        var title = Part<TextBlock>(screen, "PART_ScreenTitle");
        var scanlines = Assert.Single(screen.GetVisualDescendants().OfType<IndustrialScreenScanlines>());
        foreach (var online in new[] { true, false })
        {
            screen.IsOnline = online; Settle(window);
            Assert.Equal(online ? "ONLINE" : "OFFLINE", screen.DisplayStatusText);
            Assert.Equal(screen.DisplayStatusText, dial.Text);
            Assert.Equal(screen.DisplayStatusText, fallback.Text);
            Assert.Equal(usesMatrix, dial.IsEffectivelyVisible);
            Assert.Equal(!usesMatrix, fallback.IsEffectivelyVisible);
            var reading = RectOf(usesMatrix ? dial : fallback, screen);
            Assert.True(reading.Width > 0 && reading.Height > 0);
            Assert.True(RectOf(title, screen).Right <= reading.Left + .5);
            Assert.True(reading.Bottom <= RectOf(content, screen).Top + .5);
            if (usesMatrix)
            {
                Assert.Equal(LedMatrixSize.Font7x9, dial.MatrixSize);
                Assert.InRange(dial.Bounds.Height, 28.8, 32);
                var layout = LedMatrixLayout.CreateStandard(dial.Text.Length, dial.CharacterSpacing, dial.Bounds.Width, dial.Bounds.Height);
                Assert.False(layout.IsTruncated);
                Assert.Equal(dial.Text.Length, layout.Cells);
                Assert.Same(screen.StatusBrush, dial.LedBrush);
            }
            Assert.Equal("ONLINE", screen.StatusText);
            Assert.Same(content, screen.Content);
            Assert.True(scanlines.IsVisible);
        }
    }, width: 800, height: 500);

    [Fact]
    public Task CustomCaptionsAndResizePreserveContentAndFullHostText() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var content = new Button { Content = "Operator content" };
        var screen = new IndustrialScreen { Width = 480, Height = 300, Title = "MONITOR", Content = content };
        host.Children.Add(screen); Settle(window);
        var dial = Part<LedMatrixDial>(screen, "PART_ScreenStatusMatrix");
        var fallback = Part<TextBlock>(screen, "PART_DisplayStatus");
        foreach (var text in new[] { "MAINTENANCE / HOST DISCONNECTED", "位置", "Service", "" })
        {
            screen.StatusText = text; Settle(window);
            Assert.False(dial.IsEffectivelyVisible);
            Assert.True(fallback.IsEffectivelyVisible);
            Assert.Equal(text, fallback.Text);
            Assert.Equal(text, screen.StatusText);
            Assert.Same(content, screen.Content);
        }
        screen.StatusText = "SERVICE"; Settle(window);
        Assert.True(dial.IsEffectivelyVisible);
        screen.Width = 280; Settle(window);
        Assert.False(dial.IsEffectivelyVisible);
        Assert.True(fallback.IsEffectivelyVisible);
        Assert.Equal("SERVICE", fallback.Text);
        screen.Width = 480; screen.ShowScanlines = false; Settle(window);
        Assert.True(dial.IsEffectivelyVisible);
        Assert.False(Assert.Single(screen.GetVisualDescendants().OfType<IndustrialScreenScanlines>()).IsVisible);
        Assert.Contains(content, screen.GetVisualDescendants());
    }, width: 800, height: 500);

    private static void Settle(Window window)
    {
        window.UpdateLayout(); Dispatcher.UIThread.RunJobs(); window.UpdateLayout();
    }

    private static Rect RectOf(Control child, Control owner) => new(child.TranslatePoint(default, owner)!.Value, child.Bounds.Size);
    private static T Part<T>(Control owner, string name) where T : Control =>
        Assert.Single(owner.GetVisualDescendants().OfType<T>(), p => p.Name == name);
}
