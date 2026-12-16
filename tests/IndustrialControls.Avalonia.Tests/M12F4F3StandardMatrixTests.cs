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
            Assert.InRange(points[1].Y - (points[0].Y + 9 * LedMatrixLayout.NominalPitch), 0, 4);
            Assert.InRange(points[2].Y - (points[1].Y + 9 * LedMatrixLayout.NominalPitch), 0, 4);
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
        var readouts = Assert.Single(meter.GetVisualDescendants().OfType<LevelMeterReadouts>());
        Assert.Empty(readouts.GetVisualDescendants().OfType<TextBlock>());
        var first = states[0].TranslatePoint(default, meter)!.Value;
        var second = states[1].TranslatePoint(default, meter)!.Value;
        if (orientation == Orientation.Vertical)
        {
            Assert.Equal(first.Y, second.Y);
            Assert.True(first.X + states[0].Bounds.Width < second.X);
        }
        else
        {
            Assert.Equal(first.X, second.X);
            Assert.True(first.Y + states[0].Bounds.Height < second.Y);
        }
        for (var i = 0; i < states.Length; i++)
        {
            Assert.Equal(30, states[i].Bounds.Height);
            Assert.Equal(numbers[i].TranslatePoint(default, meter)!.Value.X, states[i].TranslatePoint(default, meter)!.Value.X);
            Assert.InRange(states[i].Bounds.Top - numbers[i].Bounds.Bottom, 0, 4);
        }
        a.Value = 80; b.Quality = SignalQuality.Unavailable; window.UpdateLayout();
        Assert.Equal(numbers, meter.GetVisualDescendants().OfType<SevenSegmentDial>().ToArray());
        Assert.Equal(states, meter.GetVisualDescendants().OfType<LedMatrixDial>().ToArray());
        for (var i = 0; i < 2; i++)
        {
            Assert.Equal(LevelMeter.Format(meter.Readings[i], meter.DecimalPlaces, meter.Unit), numbers[i].Text);
            Assert.Equal(LevelMeter.StatusLabel(meter.Readings[i]), states[i].Text);
            Assert.Equal(LedMatrixSize.Font7x9, states[i].MatrixSize);
            var frame = Assert.IsType<Border>(states[i].GetVisualParent()!.GetVisualParent());
            Assert.InRange(frame.Bounds.Height - states[i].TranslatePoint(default, frame)!.Value.Y - states[i].Bounds.Height, 0, 4);
        }
    }, width: 700, height: 1000);

    [Fact]
    public Task MaximumCountsAndThreeDigitBlocksFitOneRow() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var panel = new PermissivePanel
        {
            Width = 1030,
            Data = new PermissiveSnapshot(Enumerable.Range(0, 256).Select(i =>
                new PermissiveCondition("C" + i, "TEST", PermissivePhase.Startup, i < 128, SignalQuality.Good)))
        };
        host.Children.Add(panel);
        window.UpdateLayout();
        var rows = panel.GetVisualDescendants().OfType<LedMatrixDial>()
            .Where(d => d.Name?.StartsWith("PART_PermissiveDetail") == true).ToArray();
        Assert.Equal(new[] { "OK128/256 BLK128", "UNK 0 BYP 0", "SHOW 256/256" }, rows.Select(d => d.Text));
        foreach (var row in rows)
        {
            Assert.Equal(rows[0].Bounds.Top, row.Bounds.Top);
            var layout = LedMatrixLayout.CreateStandard(row.Text.Length, row.CharacterSpacing, row.Bounds.Width, row.Bounds.Height);
            Assert.Equal(row.Text.Length, layout.Cells);
        }
    }, width: 1100, height: 600);

    [Fact]
    public Task EmbeddedReadoutsUseCompactMarginsWithoutShrinkingTheMatrix() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var pid = new PidFaceplate { ShowBars = false };
        var knob = new IndustrialKnob { Minimum = 100, Maximum = 100 };
        var quality = new SignalQualityIndicator { Quality = SignalQuality.Unavailable };
        var gauge = new DigitalGauge { Value = 50.02, Unit = "Hz" };
        foreach (var control in new Control[] { pid, knob, quality, gauge })
        {
            control.Width = 500;
            host.Children.Add(control);
            window.UpdateLayout();
            var matrices = control.GetVisualDescendants().OfType<LedMatrixDial>()
                .Where(d => d.IsEffectivelyVisible && ReferenceEquals(d.TemplatedParent, control)).ToArray();
            Assert.Equal(control == pid ? 3 : 1, matrices.Length);
            foreach (var matrix in matrices)
            {
                Assert.Equal(LedMatrixSize.Font7x9, matrix.MatrixSize);
                // Account for rounding to device pixels and the unlit edge of the first/last diode.
                var pitch = LedMatrixLayout.NominalPitch;
                var inset = (matrix.Bounds.Height - 9 * pitch) / 2 + pitch * (0.5 - 0.36);
                Assert.InRange(matrix.Bounds.Height, 9 * pitch, 32);
                var frame = matrix.GetVisualAncestors().OfType<Border>().First();
                var y = matrix.TranslatePoint(default, frame)!.Value.Y;
                var top = y - frame.BorderThickness.Top + inset;
                if (control == gauge)
                {
                    var number = Assert.Single(frame.GetVisualDescendants().OfType<SevenSegmentDial>());
                    Assert.InRange(y - number.TranslatePoint(default, frame)!.Value.Y - number.Bounds.Height, 2, 4);
                }
                else Assert.InRange(top, 0, 4);
                Assert.InRange(frame.Bounds.Height - frame.BorderThickness.Bottom - y - matrix.Bounds.Height + inset, 0, 4);
            }
            host.Children.Remove(control);
        }
    }, width: 700, height: 1100);

    [Theory]
    [InlineData(Orientation.Vertical)]
    [InlineData(Orientation.Horizontal)]
    public Task MeterScalesUniformlyAndReclaimsReadoutSpace(Orientation orientation) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var first = new LevelMeterChannel { Value = 75 };
        var meter = new LevelMeter
        {
            Orientation = orientation, Title = "LEVEL", WarningThreshold = 75, ErrorThreshold = 90,
            Channels = new() { first, new LevelMeterChannel { Value = 90 } }
        };
        host.Children.Add(meter);
        foreach (var compact in new[] { false, true, false })
        foreach (var (width, height) in new[] { (140, 320), (840, 130) })
        {
            meter.Width = width;
            meter.Height = height;
            meter.IsCompact = compact;
            window.UpdateLayout();
            var dial = Assert.Single(meter.GetVisualDescendants().OfType<LevelMeterDial>());
            var readouts = Assert.Single(meter.GetVisualDescendants().OfType<LevelMeterReadouts>());
            var title = Assert.Single(meter.GetVisualDescendants().OfType<TextBlock>(), t => t.Text == "LEVEL");
            Assert.Equal(new Size(width, height), meter.Bounds.Size);
            Assert.Equal(!compact, readouts.IsVisible);
            var transform = dial.TransformToVisual(meter)!.Value;
            Assert.True(transform.M11 > 0);
            Assert.Equal(transform.M11, transform.M22, 6);
            Assert.Equal(transform.M11, title.TransformToVisual(meter)!.Value.M11, 6);
            var bounds = new Rect(dial.Bounds.Size).TransformToAABB(transform);
            Assert.True(bounds.Left >= 0 && bounds.Top >= 0 && bounds.Right <= width && bounds.Bottom <= height);
            if (orientation == Orientation.Horizontal)
                Assert.Equal(new Size(340, 156), dial.Bounds.Size);
            if (compact) Assert.Equal(dial.Bounds.Size, Assert.IsType<LevelMeterPanel>(dial.Parent).Bounds.Size);
            Assert.Equal(Color.Parse("#E3C83B"), RimColor(dial.Readings[0]));
            Assert.Equal(Color.Parse("#F14C4C"), RimColor(dial.Readings[1]));
        }
        first.Value = 45;
        window.UpdateLayout();
        Assert.Equal(Color.Parse("#555D60"), RimColor(meter.Readings[0]));

        static Color RimColor(LevelMeterReading reading) =>
            Assert.IsAssignableFrom<ISolidColorBrush>(LevelMeterDial.RimFor(reading.Status).Brush).Color;
    }, width: 1000, height: 600);

    [Fact]
    public Task HorizontalStatusScrollsOnlyWhenLongerThanOverRange() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var channel = new LevelMeterChannel { Value = 105 };
        var meter = new LevelMeter { Width = 900, Orientation = Orientation.Horizontal,
            Channels = new() { channel }, ShowPeak = false };
        host.Children.Add(meter);
        window.UpdateLayout();
        var number = Assert.Single(meter.GetVisualDescendants().OfType<SevenSegmentDial>());
        var matrix = Assert.Single(meter.GetVisualDescendants().OfType<LedMatrixDial>());
        var dial = Assert.Single(meter.GetVisualDescendants().OfType<LevelMeterDial>());
        var readouts = Assert.Single(meter.GetVisualDescendants().OfType<LevelMeterReadouts>());
        Assert.True(readouts.Bounds.Width < dial.Bounds.Width);
        Assert.Equal(number.Bounds.Width, matrix.Bounds.Width);
        Assert.False(LedMatrixLayout.CreateStandard(10, 0, matrix.Bounds.Width, matrix.Bounds.Height).IsTruncated);
        Assert.Equal("OVER RANGE", matrix.WindowText);
        Assert.False(matrix.IsScrolling);
        var bounds = dial.Bounds;
        channel.Value = -5;
        window.UpdateLayout();
        Assert.True(matrix.IsScrolling);
        Assert.Equal("UNDER RANG", matrix.WindowText);
        matrix.AdvanceScroll();
        Assert.Equal("NDER RANGE", matrix.WindowText);
        for (var i = 1; i < "UNDER RANGE   ".Length; i++) matrix.AdvanceScroll();
        Assert.Equal("UNDER RANG", matrix.WindowText);
        Assert.Equal(bounds, dial.Bounds);
        meter.IsCompact = true;
        window.UpdateLayout();
        Assert.False(matrix.IsScrolling);
        meter.IsCompact = false;
        window.UpdateLayout();
        Assert.True(matrix.IsScrolling);
        channel.Value = 50;
        window.UpdateLayout();
        Assert.False(matrix.IsScrolling);
        Assert.Equal("NORMAL", matrix.WindowText);
    }, width: 1000, height: 600);

    [Fact]
    public Task NarrowMeterKeepsBarsAndWideMeterAlignsReadouts() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var meter = new LevelMeter
        {
            Width = 500, Orientation = Orientation.Horizontal, ShowPeak = false,
            Channels = new() { new LevelMeterChannel { Quality = SignalQuality.Unavailable, Label = "LEVEL" } }
        };
        host.Children.Add(meter);
        window.UpdateLayout();
        var bars = Assert.Single(meter.GetVisualDescendants().OfType<LevelMeterDial>());
        var readouts = Assert.Single(meter.GetVisualDescendants().OfType<LevelMeterReadouts>());
        Assert.True(bars.Bounds.Width > 200 && bars.Bounds.Bottom <= readouts.Bounds.Top);
        meter.Width = 960;
        window.UpdateLayout();
        Assert.True(bars.Bounds.Width > 200 && bars.Bounds.Right <= readouts.Bounds.Left);
    }, width: 1000, height: 600);
}
