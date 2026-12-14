using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12F4F3StandardMatrixTests
{
    [Theory]
    [InlineData(304, 42, 12)]
    [InlineData(900, 70, 35)]
    [InlineData(304, 16, 0)]
    [InlineData(4096, 42, 160)]
    public void StandardPitchNeverShrinksToFitLongMessages(double width, double height, int cells)
    {
        var layout = LedMatrixLayout.CreateStandard(200, 1, width, height);
        Assert.Equal(cells, layout.Cells);
        if (cells == 0) return;
        Assert.Equal(3.2, layout.Pitch);
        Assert.Equal(7, layout.Columns);
        Assert.Equal(9, layout.Rows);
        Assert.True(layout.IsTruncated);
        Assert.True(LedMatrixLayout.ContentColumns(cells, 7, 1) * layout.Pitch <= width + 1e-8);
    }

    [Fact]
    public Task DisplaysAndMarqueeUseStandardMinimumByDefault() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var display = new LedMatrixDisplay { Height = 54, Width = 400, Text = "NORMAL" };
        var marquee = new LedMarqueeDisplay { Height = 54, Width = 400, Text = "READY", IsRunning = false };
        host.Children.Add(display); host.Children.Add(marquee); window.UpdateLayout();
        foreach (var control in new LedMatrixDisplay[] { display, marquee })
        {
            Assert.Equal(LedMatrixSize.Font7x9, control.MatrixSize);
            Assert.True(control.Bounds.Height >= 80);
            Assert.Equal(LedMatrixSize.Font7x9, Assert.Single(control.GetVisualDescendants().OfType<LedMatrixDial>()).MatrixSize);
        }
        var dial = Assert.Single(marquee.GetVisualDescendants().OfType<LedMatrixDial>());
        Assert.Equal(LedMatrixLayout.CreateStandard(200, dial.CharacterSpacing, dial.Bounds.Width, dial.Bounds.Height).Cells,
            marquee.EffectiveVisibleCharacters);
    }, width: 600, height: 500);

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public Task PermissiveWindowsRespectHostArrangement(bool embedded) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var data = new PermissiveSnapshot(Enumerable.Range(0, 3).Select(i =>
            new PermissiveCondition("C" + i, "CONDITION " + i, PermissivePhase.Running, i != 1, SignalQuality.Good)));
        PermissivePanel panel;
        if (embedded)
        {
            var pid = new PidFaceplate { Width = 540, ShowPermissives = true, ShowBars = false, PermissiveData = data,
                PermissivePhase = PermissivePhase.Running };
            host.Children.Add(pid); window.UpdateLayout();
            panel = Assert.Single(pid.GetVisualDescendants().OfType<PermissivePanel>());
        }
        else
        {
            panel = new PermissivePanel { Width = 1500, Data = data, Phase = PermissivePhase.Running };
            host.Children.Add(panel); window.UpdateLayout();
        }
        var dials = Enumerable.Range(1, 3).Select(i => Assert.Single(panel.GetVisualDescendants().OfType<LedMatrixDial>(),
            d => d.Name == "PART_PermissiveDetail" + i)).ToArray();
        var points = dials.Select(d => d.TranslatePoint(default, panel)!.Value).ToArray();
        Assert.All(dials, d => { Assert.Equal(LedMatrixSize.Font7x9, d.MatrixSize); Assert.True(d.Bounds.Height >= 28 && d.Bounds.Height < 40); });
        var colors = dials.Select(d => Assert.IsAssignableFrom<ISolidColorBrush>(d.LedBrush).Color).ToArray();
        if (embedded)
        {
            Assert.Equal(points[0].X, points[1].X, 4); Assert.Equal(points[1].X, points[2].X, 4);
            Assert.InRange(points[1].Y - (points[0].Y + dials[0].Bounds.Height), 8, 12);
            Assert.InRange(points[2].Y - (points[1].Y + dials[1].Bounds.Height), 8, 12);
            Assert.Equal(colors[0], colors[1]); Assert.Equal(colors[1], colors[2]);
            var scroll = Assert.Single(panel.GetVisualDescendants().OfType<ScrollViewer>(), s => s.Name == "PART_PermissiveRowsScroll");
            Assert.Equal(ScrollBarVisibility.Disabled, scroll.VerticalScrollBarVisibility);
        }
        else
        {
            Assert.Equal(points[0].Y, points[1].Y, 4); Assert.Equal(points[1].Y, points[2].Y, 4);
            Assert.True(points[1].X > points[0].X && points[2].X > points[1].X);
            Assert.NotEqual(colors[0], colors[1]); Assert.Equal(colors[1], colors[2]);
        }
    }, width: 1600, height: 1200);

    [Theory]
    [InlineData(Orientation.Horizontal)]
    [InlineData(Orientation.Vertical)]
    public Task LevelMeterReadoutsPreserveChannelsAndReuseVisuals(Orientation orientation) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var a = new LevelMeterChannel { Label = "A", Value = 50 };
        var b = new LevelMeterChannel { Label = "B", Value = 95 };
        var meter = new LevelMeter { Width = 500, Orientation = orientation, WarningThreshold = 75,
            ErrorThreshold = 90, ShowPeak = false, Channels = new() { a, b } };
        host.Children.Add(meter); window.UpdateLayout();
        var numbers = meter.GetVisualDescendants().OfType<SevenSegmentDial>().ToArray();
        var states = meter.GetVisualDescendants().OfType<LedMatrixDial>().ToArray();
        Assert.Equal(2, numbers.Length); Assert.Equal(2, states.Length);
        Assert.Equal("NORMAL", states[0].Text); Assert.Equal("OVERLOAD", states[1].Text);
        a.Value = 80; b.Quality = SignalQuality.Unavailable; window.UpdateLayout();
        Assert.Equal(numbers, meter.GetVisualDescendants().OfType<SevenSegmentDial>().ToArray());
        Assert.Equal(states, meter.GetVisualDescendants().OfType<LedMatrixDial>().ToArray());
        for (var i = 0; i < 2; i++)
        {
            Assert.Equal(LevelMeter.Format(meter.Readings[i], meter.DecimalPlaces, meter.Unit), numbers[i].Text);
            Assert.Equal(LevelMeter.StatusLabel(meter.Readings[i]), states[i].Text);
            Assert.Equal(LedMatrixSize.Font7x9, states[i].MatrixSize);
            Assert.Equal(80d, Assert.IsType<Border>(states[i].GetVisualParent()).Height);
        }
    }, width: 700, height: 1000);
}
