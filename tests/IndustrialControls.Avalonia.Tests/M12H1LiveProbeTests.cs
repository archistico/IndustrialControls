using Avalonia.Headless;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Demo;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12H1LiveProbeTests
{
    [Theory]
    [InlineData("L00")]
    [InlineData("L08")]
    public async Task EarlyCloseDoesNotCertifyAnIncompleteWindow(string scenario)
    {
        await using var session = HeadlessUnitTestSession.StartNew(typeof(App));
        await session.Dispatch(() =>
        {
            var dir = Directory.CreateTempSubdirectory();
            var probe = new H1LiveProbe(scenario, dir.FullName);
            var window = probe.CreateWindow();
            try
            {
                window.Show();
                if (scenario == "L00") Assert.Null(window.Content);
                else Assert.IsType<IndustrialDiagram>(window.Content);
            }
            finally
            {
                window.Close();
                File.Delete(Path.Combine(dir.FullName, "started.txt"));
                dir.Delete();
            }
            Assert.False(probe.Completed);
        }, TestContext.Current.CancellationToken);
    }

    [Theory]
    [InlineData("L03-default", 6000)]
    [InlineData("L03-override", 6000)]
    [InlineData("L03-stable", 0)]
    public Task GaugeMetadataAndValuesSurviveSixHundredBlocks(string scenario, int changes) =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            var fixture = new H1GaugeBatch(scenario);
            host.Children.Add(fixture.Panel);
            window.UpdateLayout();
            Assert.Equal(10, fixture.Panel.Children.Count);
            fixture.Apply(99);
            fixture.ResetCounters();
            for (int k = 0; k < 600; k++) fixture.Apply(k);
            Assert.Equal(changes, fixture.ValueChanges);
            Assert.True(fixture.Verify(599));
            var first = Assert.IsType<DigitalGauge>(fixture.Panel.Children[0]);
            Assert.Equal(changes == 0 ? 50d : 99d, first.Value);
            first.Value = 1;
            Assert.False(fixture.Verify(599));
        });

    [Theory]
    [InlineData("L01-1", 1, 180)]
    [InlineData("L01-10", 10, 180)]
    [InlineData("L01-50", 50, 180)]
    [InlineData("L02-220-1", 1, 220)]
    [InlineData("L02-220-10", 10, 220)]
    [InlineData("L02-220-50", 50, 220)]
    [InlineData("L02-650-1", 1, 650)]
    [InlineData("L02-650-10", 10, 650)]
    [InlineData("L02-650-50", 50, 650)]
    public Task TimingScenariosAttachAndReleaseOneTimerPerControl(string id, int count, int period) =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            var clock = SharedDispatcherClock.For(window.Dispatcher);
            int before = clock.ActiveCount;
            var fixture = new H1TimingProbe(id, new System.Diagnostics.Stopwatch());
            Assert.Equal(count, fixture.Panel.Children.Count);
            Assert.Equal(period, fixture.Interval);
            host.Children.Add(fixture.Panel);
            window.UpdateLayout();
            Assert.Equal(before + count, clock.ActiveCount);
            Assert.True(clock.IsDriverRunning);
            if (fixture.IsMarquee)
            {
                var display = Assert.IsType<LedMarqueeDisplay>(fixture.Panel.Children[0]);
                var first = H1TimingProbe.Position(display.DisplayText);
                Assert.True(first >= 0);
                for (int i = 0; i < 35; i++)
                {
                    display.AdvanceForDiagnostics();
                    Assert.Equal((first + i + 1) % 35, H1TimingProbe.Position(display.DisplayText));
                }
            }
            else
            {
                var lamp = Assert.IsType<IndustrialLamp>(fixture.Panel.Children[0]);
                Assert.Equal(period == 220 ? IndustrialLampState.BlinkingFast : IndustrialLampState.BlinkingSlow, lamp.State);
            }
            fixture.Prepare();
            fixture.Detach();
            Assert.True(fixture.DriverRestored);
            Assert.Equal(before, clock.ActiveCount);
        });

    [Fact]
    public void TimingStatisticsUseHalfOpenWindowAndNearestRank()
    {
        Assert.Equal(272L, H1TimingProbe.ExpectedChanges(0, 220 * TimeSpan.TicksPerMillisecond));
        Assert.Equal(92L, H1TimingProbe.ExpectedChanges(0, 650 * TimeSpan.TicksPerMillisecond));
        Assert.Equal(59L, H1TimingProbe.ExpectedChanges(0, TimeSpan.TicksPerSecond));
        Assert.Equal(60L, H1TimingProbe.ExpectedChanges(1, TimeSpan.TicksPerSecond));
        Assert.Null(H1TimingProbe.P95([]));
        Assert.Equal(19d, H1TimingProbe.P95(Enumerable.Range(1, 20).Select(x => (double)x).Reverse().ToList()));
        Assert.Equal(0, H1TimingProbe.Skipped(34, 0));
        Assert.Equal(2, H1TimingProbe.Skipped(34, 2));
        Assert.False(H1TimingProbe.Supports("L02-180-10"));
        Assert.False(H1TimingProbe.Supports("L01-100"));
    }

    [Theory]
    [InlineData("L04-trend", "append-100ms")]
    [InlineData("L04-strip", "append-1ms")]
    [InlineData("L04-analysis", "pan-1ms")]
    [InlineData("L04-timeline", "pan-1ms")]
    public Task ChartWarmupIsDiscardedAndSixHundredUpdatesAreVerified(string id, string operation) =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            Assert.True(H1ChartProbe.Supports(id));
            var fixture = new H1ChartProbe(id);
            host.Children.Add(fixture.View);
            window.UpdateLayout();
            Assert.Equal(operation, fixture.Operation);
            for (int i = 0; i < 100; i++) fixture.Apply(i);
            fixture.Reset();
            Assert.Equal(0, fixture.Applied);
            Assert.Throws<ArgumentOutOfRangeException>(() => fixture.Apply(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => fixture.Apply(600));
            for (int i = 0; i < 599; i++) fixture.Apply(i);
            Assert.False(fixture.Verify());
            fixture.Apply(599);
            Assert.True(fixture.Verify());
            switch (fixture.View)
            {
                case TrendChart trend:
                    var samples = trend.TraceSeries[0].Samples;
                    Assert.Equal(60d, samples[0].TimestampSeconds);
                    Assert.Equal(50d, samples[0].Value);
                    Assert.Equal(119.9, trend.LatestTimeSeconds, 6);
                    break;
                case StripChartRecorder strip:
                    Assert.Equal(SignalQuality.Uncertain, strip.TraceSeries[0].Samples[20_000].Quality);
                    Assert.Equal(50.6, strip.LatestTimeSeconds, 6);
                    break;
                case AnalysisChart analysis:
                    Assert.Equal(SignalQuality.Unavailable, analysis.Data.Channels[0].Samples[45_000].Quality);
                    Assert.Equal(600_000L, analysis.Window.StartMicroseconds);
                    break;
                case StateTimeline timeline:
                    Assert.Equal(SignalQuality.Bad, timeline.Data.Channels[0].Events[45_000].Quality);
                    Assert.Equal(50_600_000L, timeline.Window.EndMicroseconds);
                    break;
            }
        }, 1200, 800);

    [Fact]
    public void DiagramHasFixedGridAndTopology()
    {
        var document = new H1Diagram().Document;
        Assert.Empty(document.Validate());
        Assert.Equal(32, document.Nodes.Count);
        Assert.Equal(36, document.Connections.Count);
        for (int i = 0; i < 32; i++)
        {
            Assert.Equal(180 + i % 8 * 200, document.Nodes[i].X);
            Assert.Equal(180 + i / 8 * 180, document.Nodes[i].Y);
        }
        for (int i = 0; i < 36; i++)
        {
            int from = i < 31 ? i : i - 31;
            Assert.Equal($"N{from}", document.Connections[i].SourceId);
            Assert.Equal($"N{from + (i < 31 ? 1 : 8)}", document.Connections[i].TargetId);
        }
    }

    [Fact]
    public void EachBlockPublishesOneRevisionWithNoGeometryChange()
    {
        var fixture = new H1Diagram();
        var doc = fixture.Document;
        var revision = doc.Revision;
        var geometry = doc.GeometryRevision;
        for (int k = 0; k < 600; k++)
        {
            fixture.Apply(k);
            Assert.Equal(revision + k + 1, doc.Revision);
        }
        Assert.Equal(geometry, doc.GeometryRevision);
        Assert.Equal("99", doc.Nodes[0].ValueText);
        Assert.Equal("0", doc.Nodes[1].ValueText);
        Assert.Equal("30", doc.Nodes[31].ValueText);
        Assert.Empty(doc.Validate());
    }

    [Fact]
    public void DeadlinesFollowElapsedTimeWithoutReplayingMissedTicks()
    {
        Assert.Equal(0, H1LiveProbe.Due(0));
        Assert.Equal(0, H1LiveProbe.Due(99.999));
        Assert.Equal(1, H1LiveProbe.Due(100));
        Assert.Equal(8, H1LiveProbe.Due(850));
        Assert.Equal(599, H1LiveProbe.Due(59999.99));
        Assert.Equal(-1, H1LiveProbe.Due(60000));
    }

    [Fact]
    public void ProbeRejectsExistingEvidenceBeforeCreatingWindow()
    {
        var dir = Directory.CreateTempSubdirectory();
        var path = Path.Combine(dir.FullName, "summary.json");
        try
        {
            File.WriteAllText(path, "old");
            Assert.Throws<IOException>(() => new H1LiveProbe("L00", dir.FullName).CreateWindow());
            Assert.Equal("old", File.ReadAllText(path));
        }
        finally
        {
            File.Delete(path);
            dir.Delete();
        }
    }
}
