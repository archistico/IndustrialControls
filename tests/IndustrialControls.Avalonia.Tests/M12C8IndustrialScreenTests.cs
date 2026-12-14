using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12C8IndustrialScreenTests
{
    [Theory]
    [InlineData(true, "ONLINE", "ONLINE", "#58D46C")]
    [InlineData(false, "ONLINE", "OFFLINE", "#F14C4C")]
    [InlineData(true, "LIVE", "LIVE", "#58D46C")]
    [InlineData(false, "MAINTENANCE", "MAINTENANCE", "#F14C4C")]
    [InlineData(false, "", "", "#F14C4C")]
    public void EffectiveCaptionAndColorRespectHost(bool online, string caption, string expected, string color)
    {
        var screen = new IndustrialScreen { StatusText = caption, IsOnline = online };
        Assert.Equal(caption, screen.StatusText);
        Assert.Equal(expected, screen.DisplayStatusText);
        Assert.Equal(Color.Parse(color), Assert.IsAssignableFrom<ISolidColorBrush>(screen.StatusBrush).Color);
        Assert.Equal(expected.Length == 0 ? "; offline" : expected + (online ? "; online" : "; offline"),
            AutomationProperties.GetHelpText(screen));
    }

    [Fact]
    public void DefaultCaptionFollowsOnlineAndRecoversWithoutWritingHostValue()
    {
        var screen = new IndustrialScreen();
        Assert.Equal("ONLINE", screen.DisplayStatusText);
        screen.IsOnline = false;
        Assert.Equal("ONLINE", screen.StatusText);
        Assert.Equal("OFFLINE", screen.DisplayStatusText);
        screen.StatusText = "LINK LOST";
        Assert.Equal("LINK LOST", screen.DisplayStatusText);
        screen.ClearValue(IndustrialScreen.StatusTextProperty);
        Assert.Equal("OFFLINE", screen.DisplayStatusText);
        screen.IsOnline = true;
        Assert.Equal("ONLINE", screen.DisplayStatusText);
    }

    [Theory]
    [InlineData(80, 10, 3)]
    [InlineData(640, 480, 120)]
    [InlineData(20, 0.5, 1)]
    [InlineData(0, 20, 0)]
    [InlineData(20, 0, 0)]
    [InlineData(20, double.PositiveInfinity, 0)]
    [InlineData(double.NaN, 20, 0)]
    [InlineData(640, 100000, 4096)]
    public void GeometryIsBoundedAndLeavesGaps(double width, double height, int expected)
    {
        var size = new Size(width, height);
        var count = IndustrialScreenScanlines.LineCount(size);
        Assert.Equal(expected, count);
        if (count == 0) return;
        var first = IndustrialScreenScanlines.LineBounds(size, 0);
        var last = IndustrialScreenScanlines.LineBounds(size, count - 1);
        Assert.Equal(width, first.Width);
        Assert.Equal(0d, first.Y);
        Assert.Equal(Math.Min(1, height), first.Height);
        Assert.InRange(last.Bottom, 0, height);
        if (count > 1)
            Assert.True(IndustrialScreenScanlines.LineBounds(size, 1).Y > first.Bottom);
    }

    [Fact]
    public Task ActualTemplatePreservesContentAndBoundCaption() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var content = new Button { Content = "Operator content" };
        var source = new IndustrialScreen();
        var screen = new IndustrialScreen { Width = 300, Height = 220, Content = content };
        using var binding = screen.Bind(IndustrialScreen.StatusTextProperty,
            source.GetObservable(IndustrialScreen.StatusTextProperty));
        host.Children.Add(screen);
        window.UpdateLayout();
        var overlay = Assert.Single(screen.GetVisualDescendants().OfType<IndustrialScreenScanlines>());
        var caption = Assert.Single(screen.GetVisualDescendants().OfType<TextBlock>(),
            x => x.Name == "PART_DisplayStatus");
        Assert.True(overlay.IsVisible);
        Assert.False(overlay.IsHitTestVisible);
        Assert.False(overlay.Focusable);
        Assert.Contains(content, screen.GetVisualDescendants());
        Assert.Equal("ONLINE", caption.Text);
        screen.IsOnline = false;
        Assert.Equal("OFFLINE", caption.Text);
        Assert.Equal("ONLINE", source.StatusText);
        source.StatusText = "SERVICE";
        Dispatcher.UIThread.RunJobs();
        Assert.Equal("SERVICE", caption.Text);
        screen.ShowScanlines = false;
        window.UpdateLayout();
        Assert.False(overlay.IsVisible);
        Assert.Contains(content, screen.GetVisualDescendants());
        screen.ShowScanlines = true;
        window.UpdateLayout();
        Assert.True(overlay.IsVisible);
    });
}
