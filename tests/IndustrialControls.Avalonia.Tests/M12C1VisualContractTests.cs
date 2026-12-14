using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12C1VisualContractTests
{
    private static T Part<T>(Control owner, string name) where T : Control =>
        Assert.Single(owner.GetVisualDescendants().OfType<T>(), item => item.Name == name);

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public Task GaugeReorientsWithoutLosingReadingOrScaleChoice(bool scale) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var gauge = new LinearGauge { Minimum = -20, Maximum = 80, Value = 45, ShowScale = scale };
        host.Children.Add(gauge);
        window.UpdateLayout();
        var bar = Part<ProgressBar>(gauge, "PART_ReadingBar");
        var ticks = Part<TickBar>(gauge, "PART_Ticks");
        var track = Part<Grid>(gauge, "PART_Track");
        var labels = Part<Grid>(gauge, "PART_Scale");
        foreach (var direction in new[] { GaugeOrientation.Horizontal, GaugeOrientation.Vertical, GaugeOrientation.Horizontal })
        {
            gauge.Orientation = direction;
            window.UpdateLayout();
            var vertical = direction == GaugeOrientation.Vertical;
            Assert.Equal(vertical ? Orientation.Vertical : Orientation.Horizontal, bar.Orientation);
            Assert.Equal(vertical, track.Bounds.Height > track.Bounds.Width);
            Assert.Equal(65, bar.Value, 8);
            Assert.Equal(scale, labels.IsVisible);
            gauge.ShowScale = true;
            window.UpdateLayout();
            Assert.True(labels.IsVisible);
            Assert.Equal(vertical ? TickBarPlacement.Right : TickBarPlacement.Bottom, ticks.Placement);
            Assert.Equal(vertical, ticks.Bounds.Height > ticks.Bounds.Width);
            var min = Part<TextBlock>(gauge, "PART_Minimum");
            var max = Part<TextBlock>(gauge, "PART_Maximum");
            Assert.Equal("-20", min.Text);
            Assert.Equal("80", max.Text);
            Assert.True(vertical ? min.Bounds.Top > max.Bounds.Bottom : min.Bounds.Right < max.Bounds.Left);
            var size = track.Bounds.Size;
            gauge.IsAvailable = false;
            window.UpdateLayout();
            Assert.Equal(size, track.Bounds.Size);
            Assert.False(bar.IsVisible);
            Assert.True(Part<TextBlock>(gauge, "PART_NoReading").IsVisible);
            gauge.IsAvailable = true;
            gauge.ShowScale = scale;
        }
    });

    [Fact]
    public Task DepthChangesRimWithoutMovingContent() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var child = new TextBlock { Text = "LOCAL" };
        var panel = new IndustrialPanel { Header = "Mode", Content = child };
        host.Children.Add(panel);
        window.UpdateLayout();
        var outer = Part<Border>(panel, "PART_PanelOuter");
        var inner = Part<Border>(panel, "PART_PanelInner");
        var dark = outer.BorderBrush;
        var light = inner.BorderBrush;
        var bounds = inner.Bounds;
        Assert.NotEqual(dark, light);
        panel.Depth = IndustrialPanelDepth.Recessed;
        window.UpdateLayout();
        Assert.Equal(light, outer.BorderBrush);
        Assert.Equal(dark, inner.BorderBrush);
        panel.Depth = IndustrialPanelDepth.Flat;
        window.UpdateLayout();
        Assert.Equal(0, Assert.IsAssignableFrom<ISolidColorBrush>(inner.BorderBrush).Color.A);
        Assert.Equal(bounds, inner.Bounds);
        Assert.Same(child, panel.Content);
    });

    [Theory]
    [InlineData(320, 150)]
    [InlineData(150, 260)]
    public Task CircularFrameStaysSquareAndReverts(double width, double height) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var bezel = new InstrumentBezel { Width = width, Height = height, Content = "PV" };
        host.Children.Add(bezel);
        window.UpdateLayout();
        var rim = Part<Border>(bezel, "PART_BezelOuter");
        var initial = rim.CornerRadius;
        bezel.Shape = InstrumentBezelShape.Rounded;
        window.UpdateLayout();
        Assert.True(rim.CornerRadius.TopLeft > initial.TopLeft);
        bezel.Shape = InstrumentBezelShape.Circular;
        window.UpdateLayout();
        Assert.True(rim.Bounds.Width > 0);
        Assert.Equal(rim.Bounds.Width, rim.Bounds.Height);
        Assert.True(rim.Bounds.Width <= Math.Min(width, height));
        Assert.True(rim.CornerRadius.TopLeft >= rim.Bounds.Width / 2);
        bezel.Shape = InstrumentBezelShape.Rectangular;
        window.UpdateLayout();
        Assert.Equal(initial, rim.CornerRadius);
        Assert.Equal(width, rim.Bounds.Width);
    });

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public Task OptionalCaptionsReleaseTheirRows(string? empty) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var panel = new IndustrialPanel { Header = "Panel", Subtitle = "Station" };
        var bezel = new InstrumentBezel { Title = "Load", Unit = "MW" };
        host.Children.AddRange([panel, bezel]);
        window.UpdateLayout();
        var panelHeight = panel.DesiredSize.Height;
        var bezelHeight = bezel.DesiredSize.Height;
        panel.Subtitle = bezel.Title = empty;
        window.UpdateLayout();
        Assert.True(panel.DesiredSize.Height < panelHeight);
        Assert.True(bezel.DesiredSize.Height < bezelHeight);
        var withUnit = bezel.DesiredSize.Height;
        bezel.Unit = empty;
        window.UpdateLayout();
        Assert.True(bezel.DesiredSize.Height < withUnit);
        Assert.Equal(Part<Border>(bezel, "PART_BezelOuter").Bounds.Height, bezel.DesiredSize.Height);
        panel.Subtitle = "Station";
        bezel.Title = "Load";
        bezel.Unit = "MW";
        window.UpdateLayout();
        Assert.Equal(panelHeight, panel.DesiredSize.Height);
        Assert.Equal(bezelHeight, bezel.DesiredSize.Height);
    });
}
