using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M10StateTimelineModelTests
{
    private static StateTimelineChannelSnapshot Channel(long horizon, params StateTimelineEvent[] events) => new("PUMP", events, horizon);

    [Fact]
    public void WindowClipsHalfOpenIntervalsAndKeepsPredecessor()
    {
        var channel = Channel(40, new StateTimelineEvent(0, "STOP"), new StateTimelineEvent(10, "RUN"), new StateTimelineEvent(30, "FAULT"));
        Assert.Equal(new StateTimelineInterval[] { new(15, 30, "RUN", SignalQuality.Good), new(30, 35, "FAULT", SignalQuality.Good) }, channel.GetIntervals(15, 35).ToArray());
        Assert.Single(channel.GetIntervals(10, 30));
        Assert.Equal("RUN", channel.GetIntervals(10, 30)[0].StateId);
    }

    [Fact]
    public void SameTimestampPreservesRawHistoryAndLastWinsDuration()
    {
        var channel = Channel(20, new StateTimelineEvent(0, "STOP"), new StateTimelineEvent(10, "FAULT"), new StateTimelineEvent(10, "RUN"));
        Assert.Equal(3, channel.Events.Count);
        Assert.Equal("FAULT", channel.Events[1].StateId);
        Assert.Equal(new string?[] { "STOP", "RUN" }, channel.GetIntervals(0, 20).Select(i => i.StateId).ToArray());
        Assert.DoesNotContain(channel.GetDurations(0, 20), d => d.StateId == "FAULT");
    }

    [Fact]
    public void UnknownCoverageBeforeFirstAndAfterHorizon()
    {
        var channel = Channel(20, new StateTimelineEvent(10, "RUN"));
        Assert.Equal(new StateTimelineInterval[] { new(0, 10, null, SignalQuality.Unavailable), new(10, 20, "RUN", SignalQuality.Good), new(20, 30, null, SignalQuality.Unavailable) }, channel.GetIntervals(0, 30).ToArray());
    }

    [Fact]
    public void BadQualityNeverDisplaysStaleState()
    {
        var channel = Channel(40, new StateTimelineEvent(0, "RUN"), new StateTimelineEvent(10, "RUN", SignalQuality.Bad), new StateTimelineEvent(20, null, SignalQuality.Unavailable), new StateTimelineEvent(30, "STOP", SignalQuality.Uncertain));
        var intervals = channel.GetIntervals(0, 40);
        Assert.Null(intervals[1].StateId);
        Assert.Equal(SignalQuality.Bad, intervals[1].Quality);
        Assert.Null(intervals[2].StateId);
        Assert.Equal("STOP", intervals[3].StateId);
        Assert.Equal(SignalQuality.Uncertain, intervals[3].Quality);
    }

    [Fact]
    public void DurationSeparatesQualityAndSumsEntireWindow()
    {
        var durations = Channel(40, new StateTimelineEvent(0, "RUN"), new StateTimelineEvent(10, "RUN", SignalQuality.Uncertain), new StateTimelineEvent(20, "STOP"), new StateTimelineEvent(30, "RUN")).GetDurations(-5, 45);
        Assert.Equal(50m, durations.Sum(d => d.DurationMicroseconds));
        Assert.Equal(20m, Assert.Single(durations, d => d.StateId == "RUN" && d.Quality == SignalQuality.Good).DurationMicroseconds);
        Assert.Equal(10m, Assert.Single(durations, d => d.StateId is null).DurationMicroseconds);
    }

    [Fact]
    public void FullSignedTimestampDomainUsesExactDuration()
    {
        var channel = Channel(long.MaxValue, new StateTimelineEvent(long.MinValue, "RUN"));
        Assert.Equal(18446744073709551615m, Assert.Single(channel.GetIntervals(long.MinValue, long.MaxValue)).DurationMicroseconds);
    }

    [Fact]
    public void ConsecutiveLargeTimestampsRemainDistinct()
    {
        var channel = Channel(long.MaxValue, new StateTimelineEvent(long.MaxValue - 2, "A"), new StateTimelineEvent(long.MaxValue - 1, "B"));
        Assert.All(channel.GetIntervals(long.MaxValue - 2, long.MaxValue), i => Assert.Equal(1m, i.DurationMicroseconds));
    }

    [Fact]
    public void HorizonEventDoesNotInventDuration()
    {
        var channel = Channel(10, new StateTimelineEvent(0, "RUN"), new StateTimelineEvent(10, "STOP"));
        Assert.Equal(2, channel.Events.Count);
        Assert.Null(channel.GetIntervals(10, 20)[0].StateId);
    }

    [Fact]
    public void EmptyHistoryAndWindowAfterHorizonAreUnavailable()
    {
        var empty = Channel(5).GetIntervals(0, 10);
        Assert.All(empty, i => Assert.Equal(SignalQuality.Unavailable, i.Quality));
        Assert.Equal(10m, empty.Sum(i => i.DurationMicroseconds));
        Assert.Equal(new StateTimelineInterval(10, 20, null, SignalQuality.Unavailable), Assert.Single(Channel(5, new StateTimelineEvent(0, "RUN")).GetIntervals(10, 20)));
    }

    [Fact]
    public void SourceMutationCannotChangeSnapshot()
    {
        StateTimelineEvent[] events = [new(0, "RUN")];
        var channel = Channel(10, events);
        events[0] = new(0, "STOP");
        Assert.Equal("RUN", channel.Events[0].StateId);
        Assert.Equal("RUN", channel.GetIntervals(0, 10)[0].StateId);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 0)]
    public void InvalidWindowIsRejected(long start, long end) => Assert.Throws<ArgumentOutOfRangeException>(() => Channel(10).GetIntervals(start, end));

    [Fact]
    public void InvalidEventsAreRejectedWithoutSorting()
    {
        Assert.Throws<ArgumentException>(() => Channel(10, new StateTimelineEvent(5, "RUN"), new StateTimelineEvent(4, "STOP")));
        Assert.Throws<ArgumentException>(() => Channel(10, new StateTimelineEvent(11, "RUN")));
        Assert.Throws<ArgumentException>(() => Channel(10, new StateTimelineEvent(0, null)));
        Assert.Throws<ArgumentException>(() => Channel(10, new StateTimelineEvent(0, "RUN", (SignalQuality)99)));
    }
}
