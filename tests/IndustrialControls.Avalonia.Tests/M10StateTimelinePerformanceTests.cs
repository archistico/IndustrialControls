using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M10StateTimelinePerformanceTests
{
    private static StateTimelineChannelSnapshot Dense(int count = 100_000) => new("A",
        Enumerable.Range(0, count).Select(i => new StateTimelineEvent(i, i % 2 == 0 ? "RUN" : "FAULT")), count);

    [Fact]
    public void DenseAlternatingStatesAreMixedNotLastState()
    {
        var channel = Dense();
        var plan = StateTimelineRenderPlan.Create(channel, new(0, 100_000), 900);
        Assert.True(plan.IsDense);
        var band = Assert.Single(plan.Bands);
        Assert.True(band.Mixed);
        Assert.Null(band.StateId);
        Assert.Equal(0d, band.Left);
        Assert.Equal(1d, band.Right);
        Assert.Equal(100_000, plan.Markers.Sum(m => m.Count));
        Assert.Equal(50_000m, channel.GetDurations(0, 100_000).Single(d => d.StateId == "FAULT").DurationMicroseconds);
    }

    [Fact]
    public void DenseUniformAndMixedQualityRemainDistinct()
    {
        var channel = new StateTimelineChannelSnapshot("A", Enumerable.Range(0, 100).Select(i => new StateTimelineEvent(i, "RUN",
            i == 25 ? SignalQuality.Bad : SignalQuality.Good)), 100);
        var plan = StateTimelineRenderPlan.Create(channel, new(0, 100), 10);
        Assert.True(plan.IsDense);
        Assert.Equal(3, plan.Bands.Count);
        Assert.Equal(new StateTimelineRenderBand(0, .2, "RUN", SignalQuality.Good), plan.Bands[0]);
        Assert.True(plan.Bands[1].Mixed);
        Assert.Equal(.2, plan.Bands[1].Left);
        Assert.Equal(.3, plan.Bands[1].Right);
        Assert.Equal(1m, channel.GetDurations(0, 100).Single(d => d.Quality == SignalQuality.Bad).DurationMicroseconds);
    }

    [Fact]
    public void ZoomRecoversExactBands()
    {
        var plan = StateTimelineRenderPlan.Create(Dense(), new(100, 103), 900);
        Assert.False(plan.IsDense);
        Assert.Equal(3, plan.Bands.Count);
        Assert.Equal(new string?[] { "RUN", "FAULT", "RUN" }, plan.Bands.Select(b => b.StateId));
        Assert.All(plan.Bands, b => Assert.False(b.Mixed));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(900)]
    public void MarkerCountsMatchRawColumns(int columns)
    {
        var channel = new StateTimelineChannelSnapshot("A", Enumerable.Range(0, 40_000).Select(i => new StateTimelineEvent(i / 3 - 10, "RUN")), 20_000);
        var window = new StateTimelineWindow(0, 12_001);
        var markers = StateTimelinePresentation.Markers(channel, window, columns);
        Assert.Equal(channel.Events.Count(e => e.TimestampMicroseconds >= 0 && e.TimestampMicroseconds < 12_001), markers.Sum(m => m.Count));
        Assert.All(markers, m => Assert.Equal(StateTimelineNavigation.EventsInColumn(channel, window, m.Column, columns).Count, m.Count));
    }

    [Fact]
    public void FullLongRangeMixedColumnDoesNotOverflow()
    {
        var channel = new StateTimelineChannelSnapshot("A", [new(long.MinValue, "RUN"), new(-1, "STOP"), new(0, "RUN"), new(1, "STOP")], long.MaxValue);
        var plan = StateTimelineRenderPlan.Create(channel, new(long.MinValue, long.MaxValue), 1);
        Assert.True(Assert.Single(plan.Bands).Mixed);
        Assert.Equal(4, Assert.Single(plan.Markers).Count);
    }

    [Fact]
    public void DenseProjectionCoversLeadingAndTrailingGaps()
    {
        var channel = Dense(100);
        var plan = StateTimelineRenderPlan.Create(channel, new(-100, 200), 3);
        Assert.Equal(3, plan.Bands.Count);
        Assert.False(plan.Bands[0].Mixed);
        Assert.Equal(SignalQuality.Unavailable, plan.Bands[0].Quality);
        Assert.True(plan.Bands[1].Mixed);
        Assert.False(plan.Bands[2].Mixed);
        Assert.Equal(SignalQuality.Unavailable, plan.Bands[2].Quality);
    }

    [Theory]
    [InlineData(900, 1, 900)]
    [InlineData(900, 1.5, 1350)]
    [InlineData(900, 2, 1800)]
    [InlineData(90000, 2, 32768)]
    public void ColumnBudgetUsesDpiAndCap(double width, double scale, int expected) => Assert.Equal(expected, StateTimelineRenderPlan.Columns(width, scale));

    [Fact]
    public void ProjectionCacheChangesOnlyForRelevantInputs()
    {
        var timeline = new StateTimeline { Data = new StateTimelineData([Dense(1000)]) };
        timeline.SetWindow(0, 1000);
        var first = timeline.GetRenderRows(100);
        timeline.InspectionCursor = new("A", 50);
        Assert.Same(first, timeline.GetRenderRows(100));
        timeline.ShowGrid = false;
        Assert.Same(first, timeline.GetRenderRows(100));
        var resized = timeline.GetRenderRows(200);
        Assert.NotSame(first, resized);
        timeline.ShowTransitions = false;
        var hidden = timeline.GetRenderRows(200);
        Assert.NotSame(resized, hidden);
        Assert.Empty(Assert.Single(hidden).Markers);
        timeline.SetWindow(0, 5);
        Assert.NotSame(hidden, timeline.GetRenderRows(200));
        Assert.False(Assert.Single(timeline.GetRenderRows(200)).IsDense);
    }

    [Fact]
    public void StreamedDurationsMatchExactIntervals()
    {
        var channel = Dense(1000);
        var intervals = channel.GetIntervals(-10, 1100);
        var expected = intervals.GroupBy(i => (i.StateId, i.Quality)).Select(g => new StateTimelineDuration(g.Key.StateId, g.Key.Quality, g.Sum(i => i.DurationMicroseconds))).ToArray();
        Assert.Equal(expected, channel.GetDurations(-10, 1100).ToArray());
    }
}
