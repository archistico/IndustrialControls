using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class CompactPushButtonTests
{
    [Theory]
    [InlineData(false, 32)]
    [InlineData(true, 48)]
    [InlineData(false, 64)]
    [InlineData(true, 40)]
    public Task LabelMovesWithoutChangingBezelOrLatch(bool round, int size) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var b = new IlluminatedPushButton { Content = "POMPA", BezelSize = size,
            ActionMode = IlluminatedPushButtonMode.Toggle, IsLatched = true };
        b.Classes.Add("compact");
        if (round) b.Classes.Add("round");
        host.Children.Add(b);
        Assert.Equal(Dock.Top, b.LabelPosition);
        int clicks = 0;
        b.Click += (_, _) => clicks++;
        foreach (var side in new[] { Dock.Top, Dock.Right, Dock.Bottom, Dock.Left, Dock.Top })
        {
            b.LabelPosition = side;
            window.UpdateLayout();
            var parts = b.GetVisualDescendants().ToArray();
            var bezel = parts.OfType<Border>().Single(x => x.Name == "PART_CompactBezel");
            var label = parts.OfType<ContentPresenter>().Single(x => x.Name == "PART_CompactLabel");
            Assert.Equal(new Size(size, size), bezel.Bounds.Size);
            Assert.Equal(round ? 999d : 4d, bezel.CornerRadius.TopLeft);
            Assert.Equal(side, DockPanel.GetDock(label));
            Assert.True(label.Bounds.Width > 0 && label.Bounds.Height > 0);
            Assert.True(side switch
            {
                Dock.Left => label.Bounds.Right <= bezel.Bounds.Left,
                Dock.Right => label.Bounds.Left >= bezel.Bounds.Right,
                Dock.Top => label.Bounds.Bottom <= bezel.Bounds.Top,
                _ => label.Bounds.Top >= bezel.Bounds.Bottom
            });
            var grip = parts.OfType<StackPanel>().Single(x => x.Name == "PART_CompactGrip");
            Assert.Equal(3, grip.Children.Count);
            var travel = parts.OfType<Grid>().Single(x => x.Name == "PART_CompactTravel");
            Assert.Equal(2d, Assert.IsType<TranslateTransform>(travel.RenderTransform).Y);
            Assert.True(b.IsLatched);
            Assert.True(parts.OfType<IndustrialLamp>().Single().IsOn);
            Assert.False(b.IsLampOn);
        }
        Assert.Equal(0, clicks);
    });

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, false)]
    [InlineData(true, true)]
    public Task LocalLightRespectsInterlockAndHost(bool illuminate, bool blocked) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var b = new IlluminatedPushButton { Content = "STOP", IlluminateOnPress = illuminate, IsInterlocked = blocked };
        b.Classes.Add("compact");
        host.Children.Add(b);
        window.UpdateLayout();
        var lamp = b.GetVisualDescendants().OfType<IndustrialLamp>().Single();
        var travel = b.GetVisualDescendants().OfType<Grid>().Single(x => x.Name == "PART_CompactTravel");
        var bezel = b.GetVisualDescendants().OfType<Border>().Single(x => x.Name == "PART_CompactBezel");
        var bounds = bezel.Bounds;
        Assert.Equal(new Size(56, 56), bounds.Size);
        double Offset() => Assert.IsType<TranslateTransform>(travel.RenderTransform).Y;
        Assert.Equal(-1d, Offset());
        var point = lamp.TranslatePoint(new Point(10, 10), window)!.Value;
        window.MouseDown(point, MouseButton.Left, RawInputModifiers.None);
        window.UpdateLayout();
        Assert.Equal(blocked ? -1d : 2d, Offset());
        Assert.Equal(bounds, bezel.Bounds);
        Assert.Equal(illuminate && !blocked, lamp.IsOn);
        Assert.False(b.IsLampOn);
        window.MouseUp(point, MouseButton.Left, RawInputModifiers.None);
        window.UpdateLayout();
        Assert.Equal(-1d, Offset());
        Assert.False(lamp.IsOn);
        b.IsLampOn = true;
        window.UpdateLayout();
        Assert.True(lamp.IsOn);
        Assert.Equal(-1d, Offset());
    });

    [Fact]
    public Task ToggleLightDoesNotWriteProcessFeedback() => InWindow((_, _) =>
    {
        var b = new IlluminatedPushButton { ActionMode = IlluminatedPushButtonMode.Toggle };
        Assert.True(b.TryInvoke());
        Assert.True(b.CompactLightOn);
        Assert.False(b.IsLampOn);
        b.IlluminateOnPress = false;
        Assert.False(b.CompactLightOn);
        b.IsLampOn = true;
        Assert.True(b.TryInvoke());
        Assert.False(b.IsLatched);
        Assert.True(b.CompactLightOn);
    });
}
