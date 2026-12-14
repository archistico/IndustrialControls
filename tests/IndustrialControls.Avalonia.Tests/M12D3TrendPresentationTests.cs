using Avalonia;
using Avalonia.Media;
using Avalonia.Controls;
using Avalonia.Threading;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12D3TrendPresentationTests
{
    private static TrendChart Chart(int count = 6)
    {
        var chart = new TrendChart { TimeWindowSeconds = 10 };
        for (var i = 0; i < count; i++) chart.AddSeries($"CH{i}", "%", Colors.Green);
        return chart;
    }

    private static double Measure(string text) => text.Length * 6;

    [Theory]
    [InlineData(120, 100)]
    [InlineData(180, 125)]
    [InlineData(320, 180)]
    [InlineData(640, 280)]
    public void LegendReservesRowsAndNeverEscapesBounds(double width, double height)
    {
        var chart = Chart(20);
        var layout = chart.BuildLegend(width, height, Measure);
        Assert.Equal(20, layout.Entries.Count + layout.HiddenCount);
        Assert.True(layout.Plot.Height >= 20);
        foreach (var item in layout.Entries)
        {
            Assert.True(item.Bounds.Top >= layout.Plot.Bottom + 26);
            Assert.True(item.Bounds.Right <= layout.Plot.Right);
            Assert.True(item.Bounds.Bottom <= height - 5);
        }
        if (layout.HiddenCount > 0)
        {
            Assert.True(layout.OverflowBounds.Width > 0);
            Assert.True(layout.OverflowBounds.Top >= layout.Plot.Bottom + 26);
            Assert.True(layout.OverflowBounds.Right <= layout.Plot.Right);
            Assert.True(layout.OverflowBounds.Bottom <= height - 5);
        }
        for (var i = 1; i < layout.Entries.Count; i++)
        {
            var a = layout.Entries[i - 1].Bounds; var b = layout.Entries[i].Bounds;
            Assert.True(b.Top > a.Top || b.Left >= a.Right);
        }
    }

    [Fact]
    public void MoreRowsReducePlotAndAllEntriesRemainOrdered()
    {
        var chart = Chart();
        var wide = chart.BuildLegend(640, 240, Measure);
        var narrow = chart.BuildLegend(240, 240, Measure);
        Assert.Equal(0, narrow.HiddenCount);
        Assert.True(narrow.Plot.Height < wide.Plot.Height);
        Assert.Equal(Enumerable.Range(0, 6).Select(i => $"CH{i}"), narrow.Entries.Select(e => e.Series.Name));
    }

    [Fact]
    public void HiddenChannelsAndDisabledLegendDoNotConsumeRows()
    {
        var chart = Chart();
        chart.SetSeriesVisibility("CH2", false);
        var visible = chart.BuildLegend(320, 220, Measure);
        Assert.Equal(5, visible.Entries.Count);
        Assert.DoesNotContain(visible.Entries, x => x.Series.Name == "CH2");
        chart.ShowLegend = false;
        var disabled = chart.BuildLegend(320, 220, Measure);
        Assert.Empty(disabled.Entries);
        Assert.Equal(0, disabled.HiddenCount);
        Assert.True(disabled.Plot.Height > visible.Plot.Height);
    }

    [Fact]
    public void LongCaptionUsesBoundedEntryAndOriginalNameRemainsAvailable()
    {
        var chart = Chart(0);
        var series = chart.AddSeries(new string('X', 300), "MPa", Colors.Green);
        var layout = chart.BuildLegend(120, 160, Measure);
        var entry = Assert.Single(layout.Entries);
        Assert.Same(series, entry.Series);
        Assert.Equal(series.Name + " [MPa]", entry.Text);
        Assert.Equal(layout.Plot.Width, entry.Bounds.Width);
        Assert.Equal(0, layout.HiddenCount);
    }

    [Fact]
    public void OverflowReservationDoesNotOverlapLastEntry()
    {
        var chart = Chart(10);
        var layout = chart.BuildLegend(240, 100, Measure);
        Assert.True(layout.HiddenCount > 0);
        Assert.Equal(10, layout.Entries.Count + layout.HiddenCount);
        foreach (var entry in layout.Entries)
            Assert.True(entry.Bounds.Bottom <= layout.OverflowBounds.Top || entry.Bounds.Right <= layout.OverflowBounds.Left);
    }

    [Theory]
    [InlineData(20, 30, true, 0, 100, 80, 70)]
    [InlineData(120, 140, false, 0, 0, 0, 0)]
    [InlineData(-20, -40, false, 0, 0, 0, 0)]
    [InlineData(50, 150, true, 0, 50, 50, 0)]
    [InlineData(-50, 50, true, 50, 100, 100, 50)]
    [InlineData(-50, 150, true, 25, 75, 100, 0)]
    [InlineData(150, -50, true, 25, 75, 0, 100)]
    [InlineData(0, 100, true, 0, 100, 100, 0)]
    public void ClipUsesActualIntersectionInsteadOfClampedPlateau(double va, double vb, bool visible,
        double x1, double x2, double y1, double y2)
    {
        var a = new SignalSample(0, va, SignalQuality.Good);
        var b = new SignalSample(1, vb, SignalQuality.Good);
        var result = TrendChart.TryClipSegment(new Rect(0, 0, 100, 100), 0, 100, a, b,
            new Point(0, 100 - Math.Clamp(va, 0, 100)), new Point(100, 100 - Math.Clamp(vb, 0, 100)),
            out var from, out var to);
        Assert.Equal(visible, result);
        if (!visible) return;
        Assert.Equal(x1, from.X, 10); Assert.Equal(x2, to.X, 10);
        Assert.Equal(y1, from.Y, 10); Assert.Equal(y2, to.Y, 10);
    }

    [Fact]
    public void ExtremeFiniteSamplesClipWithoutOverflow()
    {
        Assert.True(TrendChart.TryClipSegment(new Rect(0, 0, 100, 100), -1, 1,
            new(0, -double.MaxValue, SignalQuality.Good), new(1, double.MaxValue, SignalQuality.Good),
            new(0, 100), new(100, 0), out var from, out var to));
        Assert.Equal(50, from.X, 10); Assert.Equal(50, to.X, 10);
        Assert.Equal(100, from.Y); Assert.Equal(0, to.Y);
    }

    [Fact]
    public void CursorIgnoresOldSampleEvenWhenCloserAndPreservesRawValue()
    {
        var chart = Chart(1);
        chart.CursorFraction = 0;
        chart.AddSample("CH0", 9.99, 99);
        chart.AddSample("CH0", 20, 150, SignalQuality.Uncertain);
        Assert.Contains("CH0: 150 % [UNCERTAIN]", chart.CursorReadout);
        Assert.DoesNotContain("99 %", chart.CursorReadout);
    }

    [Fact]
    public void CursorReportsEmptyChannelAndNoDataForAllHiddenOrEmpty()
    {
        var chart = Chart(2);
        chart.AddSample("CH0", 0, 99);
        chart.AddSample("CH1", 20, 2);
        Assert.Contains("CH0: NO DATA", chart.CursorReadout);
        Assert.Contains("CH1: 2 % [GOOD]", chart.CursorReadout);
        chart.SetSeriesVisibility("CH1", false);
        Assert.Equal("NO DATA", chart.CursorReadout);
        chart.ClearSamples();
        Assert.Equal("NO DATA", chart.CursorReadout);
    }

    [Fact]
    public void NearestSelectionIsInclusiveAndKeepsFirstAcquiredTie()
    {
        SignalSample[] samples = [new(20, 2, SignalQuality.Bad), new(10, 1, SignalQuality.Good),
            new(20, 3, SignalQuality.Good), new(9.9, 4, SignalQuality.Good)];
        Assert.Equal(samples[0], TrendChart.NearestVisibleSample(samples, 10, 20, 15)!.Value);
        Assert.Equal(samples[1], TrendChart.NearestVisibleSample(samples, 10, 20, 10)!.Value);
        Assert.Null(TrendChart.NearestVisibleSample(samples, 11, 19, 15));
    }

    [Fact]
    public void CursorReportsUnknownQualityAsUnavailable()
    {
        var chart = Chart(1);
        chart.AddSample("CH0", 20, 3, (SignalQuality)123);
        Assert.Contains("[UNAVAILABLE]", chart.CursorReadout);
    }

    [Fact]
    public void ChangingWindowRefreshesCursorWithoutMutatingSamples()
    {
        var chart = Chart(2);
        chart.AddSample("CH0", 0, 99);
        chart.AddSample("CH1", 20, 2);
        Assert.Contains("CH0: NO DATA", chart.CursorReadout);
        chart.TimeWindowSeconds = 30;
        Assert.Contains("CH0: 99 % [GOOD]", chart.CursorReadout);
        Assert.Equal(20, chart.LatestTimeSeconds);
    }

    [Fact]
    public void TimeModesAreExplicitAndShareGridAndCursorContract()
    {
        var chart = Chart(1);
        chart.CursorFraction = .5;
        chart.AddSample("CH0", 20, 1);
        Assert.Equal(TrendTimeLabelMode.AcquisitionSeconds, chart.TimeLabelMode);
        Assert.StartsWith("15.0 s", chart.CursorReadout);
        chart.TimeLabelMode = TrendTimeLabelMode.Relative;
        Assert.StartsWith("-5.0 s", chart.CursorReadout);
        Assert.Equal("-5.0 s", chart.FormatTime(15, 20, false));
        chart.TimeLabelMode = TrendTimeLabelMode.Clock;
        Assert.StartsWith("15.0 s", chart.CursorReadout);
        chart.AcquisitionTimeOrigin = new DateTimeOffset(2026, 12, 14, 23, 59, 50, TimeSpan.FromHours(1));
        Assert.StartsWith("2026-12-15 00:00:05.000 +01:00", chart.CursorReadout);
        Assert.Equal("00:00:05.000", chart.FormatTime(15, 20, false));
        chart.AcquisitionTimeOrigin = null;
        Assert.StartsWith("15.0 s", chart.CursorReadout);
    }

    [Fact]
    public void ClockOverflowFallsBackAndSmallWindowDistinguishesTicks()
    {
        var chart = Chart();
        chart.TimeLabelMode = TrendTimeLabelMode.Clock;
        chart.AcquisitionTimeOrigin = DateTimeOffset.MaxValue;
        Assert.Equal("1.0 s", chart.FormatTime(1, 1, false));
        chart.TimeLabelMode = TrendTimeLabelMode.AcquisitionSeconds;
        chart.TimeWindowSeconds = .001;
        Assert.NotEqual(chart.FormatTime(.001, .002, false), chart.FormatTime(.0015, .002, false));
        Assert.Throws<ArgumentException>(() => chart.TimeLabelMode = (TrendTimeLabelMode)123);
    }

    [Fact]
    public Task CursorBindingRefreshesWithTimeModeAndOrigin() => OperatorAndLifecycleTests.InWindow((_, host) =>
    {
        var chart = Chart(1);
        chart.CursorFraction = 1;
        chart.AddSample("CH0", 20, 42);
        var label = new TextBlock();
        host.Children.Add(label);
        using var binding = label.Bind(TextBlock.TextProperty, chart.GetObservable(TrendChart.CursorReadoutProperty));
        Assert.StartsWith("20.0 s", label.Text ?? string.Empty);
        chart.TimeLabelMode = TrendTimeLabelMode.Relative;
        Dispatcher.UIThread.RunJobs();
        Assert.StartsWith("0.0 s", label.Text ?? string.Empty);
        chart.TimeLabelMode = TrendTimeLabelMode.Clock;
        chart.AcquisitionTimeOrigin = new DateTimeOffset(2026, 12, 14, 23, 59, 50, TimeSpan.FromHours(1));
        Dispatcher.UIThread.RunJobs();
        Assert.StartsWith("2026-12-15 00:00:10.000 +01:00", label.Text ?? string.Empty);
    });

    [Fact]
    public Task ActualMeasuredLegendFitsHeadlessLayout() => OperatorAndLifecycleTests.InWindow((window, host) =>
    {
        var chart = Chart(10);
        chart.Width = 280; chart.Height = 180;
        for (var i = 0; i < 10; i++) { chart.AddSample($"CH{i}", 0, -20); chart.AddSample($"CH{i}", 10, 120); }
        host.Children.Add(chart);
        window.UpdateLayout();
        var layout = chart.BuildLegend(chart.Bounds.Width, chart.Bounds.Height);
        Assert.Equal(10, layout.Entries.Count + layout.HiddenCount);
        Assert.True(layout.Plot.Height >= 20);
        Assert.All(layout.Entries, item => Assert.True(item.Bounds.Bottom <= chart.Bounds.Height - 5));
    });
}
