using Avalonia;
using Avalonia.Automation;
using Avalonia.Threading;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12E4ScopeRenderingTests
{
    private static readonly Rect Plot = new(0, 0, 100, 100);
    private static ScopeTraceVertex Vertex(double x, double value) => new(new(0, value, SignalQuality.Good), x);

    [Theory]
    [InlineData(-.5, 0, .5, 1, 0, 50, 50, 0)]
    [InlineData(.5, 0, 1.5, 1, 50, 100, 100, 50)]
    [InlineData(0, -2, 1, 2, 50, 100, 75, 0)]
    [InlineData(0, 2, 1, -2, 25, 0, 50, 100)]
    [InlineData(-.5, -.5, 1.5, 1.5, 0, 100, 100, 0)]
    [InlineData(0, 0, 1, 1, 0, 100, 100, 0)]
    public void SegmentClipsAtActualIntersections(double x0, double v0, double x1, double v1,
        double ax, double ay, double bx, double by)
    {
        Assert.True(ScopeTraceProjection.TryClip(Plot, 0, 1, Vertex(x0, v0), Vertex(x1, v1), out var a, out var b));
        Assert.Equal(ax, a.X, 10); Assert.Equal(ay, a.Y, 10);
        Assert.Equal(bx, b.X, 10); Assert.Equal(by, b.Y, 10);
    }

    [Theory]
    [InlineData(0, 2, 1, 3)]
    [InlineData(0, -2, 1, -1)]
    [InlineData(-2, .5, -1, .5)]
    [InlineData(2, .5, 3, .5)]
    [InlineData(1, .5, 0, .5)]
    [InlineData(0, double.NaN, 1, .5)]
    public void InvisibleOrInvalidSegmentIsNotClampedIntoAPlateau(double x0, double v0, double x1, double v1) =>
        Assert.False(ScopeTraceProjection.TryClip(Plot, 0, 1, Vertex(x0, v0), Vertex(x1, v1), out _, out _));

    [Theory]
    [InlineData(double.NaN, 1)]
    [InlineData(0, double.PositiveInfinity)]
    [InlineData(1, 1)]
    [InlineData(2, 1)]
    public void InvalidVerticalScaleIsDiagnosed(double min, double max)
    {
        var scope = new OscilloscopeDisplay { VerticalMinimum = min, VerticalMaximum = max };
        Assert.False(ScopeTraceProjection.ValidRange(min, max));
        Assert.Equal("CONFIG INVALID", scope.PresentationState(scope.GetTimedPresentation()));
    }

    [Fact]
    public void ExtremeFiniteScaleAndCrossingRemainFinite()
    {
        Assert.True(ScopeTraceProjection.TryClip(Plot, -1, 1,
            Vertex(0, -double.MaxValue), Vertex(1, double.MaxValue), out var a, out var b));
        Assert.Equal(50d, a.X, 10); Assert.Equal(100d, a.Y, 10);
        Assert.Equal(50d, b.X, 10); Assert.Equal(0d, b.Y, 10);
        Assert.Equal(50d, ScopeTraceProjection.Map(Plot, -double.MaxValue, double.MaxValue, .5, 0).Y, 10);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(12)]
    [InlineData(480)]
    public void DecimationRetainsBothSpikesAndOriginalOrder(int columns)
    {
        const long start = 9007199254740992;
        var samples = Enumerable.Range(0, 2000).Select(i => new ScopeSample(start + i,
            i == 413 ? 100 : i == 627 ? -100 : 0, SignalQuality.Good)).ToArray();
        var retained = new List<(ScopeTraceVertex Vertex, bool Connected)>();
        ScopeTraceProjection.Walk(samples, i => (i - start) / 1999.0, columns, (v, c) => retained.Add((v, c)));
        Assert.Contains(retained, p => p.Vertex.Sample.Index == start + 413);
        Assert.Contains(retained, p => p.Vertex.Sample.Index == start + 627);
        Assert.Equal(start, retained[0].Vertex.Sample.Index);
        Assert.Equal(start + 1999, retained[^1].Vertex.Sample.Index);
        Assert.False(retained[0].Connected);
        Assert.All(retained.Skip(1), p => Assert.True(p.Connected));
        Assert.True(retained.Count <= columns * 4);
        Assert.Equal(retained.Select(p => p.Vertex.Sample.Index).OrderBy(i => i), retained.Select(p => p.Vertex.Sample.Index));
    }

    [Fact]
    public void BracketingSamplesAreRetainedButDistantSamplesAreNot()
    {
        var samples = Enumerable.Range(0, 11).Select(i => new ScopeSample(i, i, SignalQuality.Good)).ToArray();
        var result = new List<ScopeTraceVertex>();
        ScopeTraceProjection.Walk(samples, i => (i - 3.5) / 2, 1, (v, _) => result.Add(v));
        Assert.Equal(new long[] { 3, 4, 5, 6 }, result.Select(v => v.Sample.Index));
        Assert.Equal(-.25, result[0].X, 10);
        Assert.Equal(1.25, result[^1].X, 10);
    }

    [Theory]
    [InlineData(SignalQuality.Bad)]
    [InlineData(SignalQuality.Unavailable)]
    [InlineData((SignalQuality)99)]
    public void InvalidQualityAndMissingIndicesBreakEvenInOneColumn(SignalQuality invalid)
    {
        ScopeSample[] samples = [new(0, 0, SignalQuality.Good), new(1, 1, invalid),
            new(2, 2, SignalQuality.Good), new(4, 4, SignalQuality.Good)];
        var result = new List<(long Index, bool Connected)>();
        ScopeTraceProjection.Walk(samples, i => i / 4.0, 1, (v, c) => result.Add((v.Sample.Index, c)));
        Assert.Equal(new[] { (0L, false), (2L, false), (4L, false) }, result);
    }

    [Fact]
    public void GoodUncertainTransitionsRetainTheirOwnVertices()
    {
        ScopeSample[] samples = [new(0, 0, SignalQuality.Good), new(1, 0, SignalQuality.Uncertain),
            new(2, 0, SignalQuality.Uncertain), new(3, 0, SignalQuality.Good)];
        var result = new List<ScopeTraceVertex>();
        ScopeTraceProjection.Walk(samples, i => i / 3.0, 1, (v, _) => result.Add(v));
        Assert.Equal(samples, result.Select(v => v.Sample));
    }

    private static OscilloscopeDisplay Timed(ScopeTriggerMode mode = ScopeTriggerMode.Roll)
    {
        var scope = new OscilloscopeDisplay { TimebaseMilliseconds = 1, MaxSamples = 16, TriggerMode = mode };
        scope.ConfigureTimedAcquisition(1000);
        return scope;
    }

    [Fact]
    public void RollFillsWithoutStretchingAndThenScrolls()
    {
        var scope = Timed();
        const long start = 9007199254740992;
        Assert.True(scope.AddTimedSample(start, 0));
        Assert.True(scope.AddTimedSample(start + 2, 1));
        var p = scope.GetTimedPresentation();
        Assert.Equal("FILLING", scope.PresentationState(p));
        Assert.Equal(.2, p.Fraction(start + 2), 10);
        Assert.True(scope.AddTimedSample(start + 12, 1));
        p = scope.GetTimedPresentation();
        Assert.Equal("ROLL", scope.PresentationState(p));
        Assert.Equal(0d, p.Fraction(start + 2), 10);
        Assert.Equal(1d, p.Fraction(start + 12), 10);
    }

    [Theory]
    [InlineData(ScopeTriggerMode.Normal)]
    [InlineData(ScopeTriggerMode.Single)]
    public void UnsynchronizedNormalAndSingleDoNotDisplayRawTrace(ScopeTriggerMode mode)
    {
        var scope = Timed(mode);
        Assert.True(scope.AddTimedSample(0, -1));
        Assert.Empty(scope.GetTimedPresentation().Samples);
    }

    [Fact]
    public void AutoTimeoutUsesLiveWindowWithoutClaimingTrigger()
    {
        var scope = Timed(ScopeTriggerMode.Auto);
        Assert.True(scope.AddTimedSamples(Enumerable.Range(0, 12).Select(i => new ScopeSample(i, -1, SignalQuality.Good))));
        var p = scope.GetTimedPresentation();
        Assert.Equal("FREE RUN", scope.PresentationState(p));
        Assert.Null(p.Frame);
        Assert.Equal(Enumerable.Range(0, 12).Select(i => (long)i), p.Samples.Select(s => s.Index));
    }

    [Fact]
    public void SinglePresentationUsesFrozenFrameAndMarksHistoryOnRearm()
    {
        var scope = Timed(ScopeTriggerMode.Single);
        Assert.True(scope.Arm());
        Assert.True(scope.AddTimedSamples(Enumerable.Range(0, 17).Select(i => new ScopeSample(i, i < 11 ? -1 : 1, SignalQuality.Good))));
        var frame = Assert.IsType<ScopeTriggerFrame>(scope.CapturedFrame);
        Assert.True(scope.AddTimedSamples(Enumerable.Range(17, 40).Select(i => new ScopeSample(i, 2, SignalQuality.Good))));
        Assert.Same(frame.Samples, scope.GetTimedPresentation().Samples);
        Assert.Equal("SINGLE HOLD", scope.PresentationState(scope.GetTimedPresentation()));
        Assert.True(scope.Arm());
        Assert.Equal("HOLD / HISTORY", scope.PresentationState(scope.GetTimedPresentation()));
        Assert.Contains("last value refers to live acquisition", AutomationProperties.GetHelpText(scope) ?? string.Empty);
    }

    [Fact]
    public void InsufficientBufferRemainsExplicitAndRollShowsAvailableData()
    {
        var scope = Timed(); scope.TimebaseMilliseconds = 100;
        Assert.True(scope.AddTimedSample(0, 0));
        Assert.Equal("BUFFER INSUFFICIENT", scope.PresentationState(scope.GetTimedPresentation()));
        Assert.Single(scope.GetTimedPresentation().Samples);
        scope.TriggerMode = ScopeTriggerMode.Normal;
        Assert.Empty(scope.GetTimedPresentation().Samples);
    }

    [Fact]
    public Task AttachedControlSwitchesBetweenTruthfulLegacyAndTimedLabels() => OperatorAndLifecycleTests.InWindow((window, host) =>
    {
        var scope = new OscilloscopeDisplay { Width = 260, Height = 140, Title = "OSCILLOSCOPE / LONG LABEL" };
        host.Children.Add(scope);
        window.UpdateLayout();
        Assert.True(scope.AddSample(1));
        Assert.Contains("SAMPLE INDEX / NO TIMEBASE", AutomationProperties.GetHelpText(scope) ?? string.Empty);
        Assert.DoesNotContain("ms/div", AutomationProperties.GetHelpText(scope) ?? string.Empty);
        scope.ConfigureTimedAcquisition(1000); scope.TimebaseMilliseconds = 1;
        Assert.True(scope.AddTimedSample(0, 0));
        Dispatcher.UIThread.RunJobs();
        Assert.Contains("ms/div", AutomationProperties.GetHelpText(scope) ?? string.Empty);
        Assert.Contains("FILLING", AutomationProperties.GetHelpText(scope) ?? string.Empty);
        scope.VerticalMaximum = double.NaN;
        Assert.Contains("CONFIG INVALID", AutomationProperties.GetHelpText(scope) ?? string.Empty);
    });
}
