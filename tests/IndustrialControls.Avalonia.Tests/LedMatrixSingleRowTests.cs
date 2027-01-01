using Avalonia.Controls;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class LedMatrixSingleRowTests
{
    private const string LongText = "COOLING WATER PRESSURE LOW - CHECK PUMP 2";

    private static LedMatrixDial Dial(Control owner) =>
        Assert.Single(owner.GetVisualDescendants().OfType<LedMatrixDial>());

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public Task LongDisplayTextScrollsWithoutChangingHeight(bool compact) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var display = new LedMatrixDisplay { Width = 300, Text = "READY" };
        if (compact) display.Classes.Add("compact");
        host.Children.Add(display); window.UpdateLayout();
        var dial = Dial(display);
        var height = display.Bounds.Height;
        Assert.False(dial.IsScrolling);
        Assert.Equal("READY", dial.WindowText);

        display.Text = LongText; window.UpdateLayout();
        Assert.Equal(height, display.Bounds.Height);
        Assert.True(dial.IsScrolling);
        Assert.Equal(LongText, dial.Text);
        var cells = dial.WindowText.Length;
        Assert.InRange(cells, 1, LongText.Length - 1);
        var loop = LongText + "   ";
        for (var i = 0; i <= loop.Length; i++)
        {
            Assert.Equal(string.Concat(loop, loop).Substring(i % loop.Length, cells), dial.WindowText);
            dial.AdvanceScroll();
        }

        display.Text = "READY"; window.UpdateLayout();
        Assert.False(dial.IsScrolling);
        Assert.Equal("READY", dial.WindowText);
    });

    [Fact]
    public Task ResizeStartsAndStopsScrollingAndDetachReleasesTheTimer() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var display = new LedMatrixDisplay { Width = 1100, Text = LongText };
        host.Children.Add(display); window.UpdateLayout();
        var dial = Dial(display);
        Assert.False(dial.IsScrolling);
        display.Width = 300; window.UpdateLayout();
        Assert.True(dial.IsScrolling);
        host.Children.Remove(display);
        Assert.False(dial.IsScrolling);
        host.Children.Add(display); window.UpdateLayout();
        Assert.True(dial.IsScrolling);
        display.Width = 1100; window.UpdateLayout();
        Assert.False(dial.IsScrolling);
        Assert.Equal(LongText, dial.WindowText);
    }, width: 1200, height: 300);

    [Fact]
    public Task LiveValueInsideLongMessageKeepsScrollPosition() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var display = new LedMatrixDisplay { Width = 300, Text = "COOLING WATER TEMPERATURE 65.2" };
        host.Children.Add(display); window.UpdateLayout();
        var dial = Dial(display);
        for (var i = 0; i < 8; i++) dial.AdvanceScroll();
        display.Text = "COOLING WATER TEMPERATURE 65.3"; window.UpdateLayout();
        Assert.StartsWith("WATER", dial.WindowText);
        display.Text = "COOLING WATER TEMPERATURE -105.25"; window.UpdateLayout();
        Assert.StartsWith("WATER", dial.WindowText);
        // A different message restarts, even at the same length.
        display.Text = "COOLING WATER CONDUCTIVITY 105.25"; window.UpdateLayout();
        Assert.StartsWith("COOLING", dial.WindowText);
    });

    [Fact]
    public Task PidMatricesStayOnOneRowAtNarrowWidth() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var pid = new PidFaceplate { Width = 300, ShowBars = false, IsCommandEnabled = true };
        host.Children.Add(pid); window.UpdateLayout();
        // Default data is unavailable: the summary and all three diagnostics are visible.
        var dials = pid.GetVisualDescendants().OfType<LedMatrixDial>().Where(d => d.IsEffectivelyVisible).ToArray();
        Assert.True(dials.Length >= 4);
        Assert.Contains(dials, d => d.IsScrolling);
        Assert.All(dials, d =>
        {
            var capacity = LedMatrixLayout.CreateStandard(LedMatrixLayout.MaximumCells, d.CharacterSpacing, d.Bounds.Width, 30).Cells;
            Assert.Equal(d.Text.TrimEnd().Length > capacity, d.IsScrolling);
            Assert.Equal(30, d.DesiredSize.Height, 0);
        });
        var displays = pid.GetVisualDescendants().OfType<LedMatrixDisplay>().Where(d => d.IsEffectivelyVisible).ToArray();
        Assert.NotEmpty(displays);
        Assert.All(displays, d => Assert.Equal(80, d.Bounds.Height));
    }, width: 400, height: 1200);
}
