using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M10StateTimelineNavigationTests
{
    [Fact]
    public void ZoomAnchorsAtLargeOrigin()
    {
        const long origin = 9_000_000_000_000_000_000;
        var window = new StateTimelineWindow(origin, origin + 100);
        Assert.Equal(new StateTimelineWindow(origin + 25, origin + 75), StateTimelineNavigation.Zoom(window, .5, .5));
        Assert.Equal(new StateTimelineWindow(origin, origin + 50), StateTimelineNavigation.Zoom(window, .5, 0));
        Assert.Equal(new StateTimelineWindow(origin + 50, origin + 100), StateTimelineNavigation.Zoom(window, .5, 1));
    }

    [Fact]
    public void PanSaturatesWithoutChangingDuration()
    {
        Assert.Equal(new StateTimelineWindow(long.MaxValue - 10, long.MaxValue), StateTimelineNavigation.Pan(new(0, 10), long.MaxValue));
        Assert.Equal(new StateTimelineWindow(long.MinValue, long.MinValue + 10), StateTimelineNavigation.Pan(new(-10, 0), long.MinValue));
    }

    [Fact]
    public void ZoomLimitsAreOneMicrosecondAndFullLongDomain()
    {
        var full = new StateTimelineWindow(long.MinValue, long.MaxValue);
        Assert.Equal(full, StateTimelineNavigation.Zoom(new(0, 1), double.MaxValue, .5));
        Assert.Equal(1m, StateTimelineNavigation.Zoom(full, double.Epsilon, .5).DurationMicroseconds);
        Assert.Equal(full, StateTimelineNavigation.Pan(full, long.MaxValue));
    }

    [Theory]
    [InlineData(0d)]
    [InlineData(-1d)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void InvalidZoomRejected(double factor) => Assert.Throws<ArgumentOutOfRangeException>(() => StateTimelineNavigation.Zoom(new(0, 10), factor, .5));

    [Fact]
    public void RightEdgeRemainsInsideHalfOpenWindow()
    {
        var window = new StateTimelineWindow(long.MaxValue - 10, long.MaxValue);
        Assert.Equal(long.MaxValue - 1, StateTimelineNavigation.TimeAt(window, 1));
        Assert.Equal(long.MaxValue - 5, StateTimelineNavigation.TimeAt(window, .5));
        Assert.Equal(long.MaxValue - 10, StateTimelineNavigation.TimeAt(window, 0));
    }

    [Fact]
    public void InspectionPreservesCoincidentEventsAndLastState()
    {
        var channel = new StateTimelineChannelSnapshot("A", [new(0, "STOP"), new(10, "FAULT"), new(10, "RUN"), new(20, "STOP")], 30);
        var inspection = Assert.IsType<StateTimelineInspection>(StateTimelineNavigation.Inspect(channel, new(5, 25), 10));
        Assert.Equal(new StateTimelineInterval(10, 20, "RUN", SignalQuality.Good), inspection.Interval);
        Assert.Equal(new string?[] { "FAULT", "RUN" }, inspection.Events.Select(e => e.StateId));
        Assert.Null(StateTimelineNavigation.Inspect(channel, new(5, 25), 25));
    }

    [Fact]
    public void InspectionHorizonEventHasNoKnownDuration()
    {
        var channel = new StateTimelineChannelSnapshot("A", [new(10, "RUN")], 10);
        var inspection = Assert.IsType<StateTimelineInspection>(StateTimelineNavigation.Inspect(channel, new(0, 20), 10));
        Assert.Equal(new StateTimelineInterval(10, 20, null, SignalQuality.Unavailable), inspection.Interval);
        Assert.Single(inspection.Events);
    }

    [Fact]
    public void InspectMatchesProjectionAtEachTimestamp()
    {
        var channel = new StateTimelineChannelSnapshot("A", [new(-5, "RUN"), new(0, "RUN", SignalQuality.Bad), new(4, "STOP", SignalQuality.Uncertain), new(4, "RUN"), new(8, "STOP")], 9);
        var window = new StateTimelineWindow(-10, 15);
        var intervals = channel.GetIntervals(-10, 15);
        for (long time = -10; time < 15; time++)
            Assert.Equal(Assert.Single(intervals, i => time >= i.StartMicroseconds && time < i.EndMicroseconds), StateTimelineNavigation.Inspect(channel, window, time)!.Interval);
    }

    [Fact]
    public void MarkerGroupsReturnExactRawEventsIncludingNonDivisibleColumns()
    {
        var channel = new StateTimelineChannelSnapshot("A", [new(-1, "A"), new(0, "A"), new(3, "B"), new(4, "C"), new(4, "D"), new(9, "E"), new(10, "F")], 10);
        var window = new StateTimelineWindow(0, 10);
        var markers = StateTimelinePresentation.Markers(channel, window, 3);
        var all = markers.SelectMany(m => StateTimelineNavigation.EventsInColumn(channel, window, m.Column, 3)).ToArray();
        Assert.Equal(channel.Events.Skip(1).Take(5).ToArray(), all);
        Assert.All(markers, m => Assert.Equal(m.Count, StateTimelineNavigation.EventsInColumn(channel, window, m.Column, 3).Count));
    }

    [Fact]
    public void ControlOptInAndInspectionUpdatesWithoutMutatingData()
    {
        var data = new StateTimelineData([new("A", [new(0, "RUN"), new(10, "STOP")], 20)]);
        var control = new StateTimeline { Data = data };
        Assert.False(control.Focusable);
        control.IsNavigationEnabled = true;
        Assert.True(control.Focusable);
        control.SetWindow(0, 20);
        control.InspectionCursor = new("A", 10);
        Assert.Contains("STOP", control.InspectionText);
        Assert.Single(control.InspectedEvents);
        Assert.Equal(20m, control.GetVisibleDurations("A").Sum(d => d.DurationMicroseconds));
        control.SetWindow(11, 20);
        Assert.Empty(control.InspectedEvents);
        Assert.Contains("OUTSIDE", control.InspectionText);
        Assert.Same(data, control.Data);
        control.IsNavigationEnabled = false;
        Assert.False(control.Focusable);
    }
}
