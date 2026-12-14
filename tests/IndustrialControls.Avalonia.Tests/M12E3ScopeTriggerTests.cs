using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M12E3ScopeTriggerTests
{
    // fs=1000, 1 ms/div => W=10 ms, ten sample intervals, capacity >=12.
    private static OscilloscopeDisplay Scope(ScopeTriggerMode mode = ScopeTriggerMode.Normal,
        double pretrigger = .5, int capacity = 16)
    {
        var scope = new OscilloscopeDisplay
        {
            MaxSamples = capacity, TimebaseMilliseconds = 1,
            TriggerMode = mode, PretriggerFraction = pretrigger
        };
        scope.ConfigureTimedAcquisition(1000);
        return scope;
    }

    private static void Fill(OscilloscopeDisplay scope, long start, int count, double value,
        SignalQuality quality = SignalQuality.Good)
    {
        Assert.True(scope.AddTimedSamples(Enumerable.Range(0, count)
            .Select(i => new ScopeSample(start + i, value, quality))));
    }

    private static ScopeTriggerFrame Frame(OscilloscopeDisplay scope) =>
        Assert.IsType<ScopeTriggerFrame>(scope.CapturedFrame);

    [Theory]
    [InlineData(ScopeTriggerEdge.Rising, -2d, 6d, 0d, .25)]
    [InlineData(ScopeTriggerEdge.Falling, 2d, -6d, 0d, .25)]
    [InlineData(ScopeTriggerEdge.Rising, -1d, 0d, 0d, 1d)]
    [InlineData(ScopeTriggerEdge.Falling, 1d, 0d, 0d, 1d)]
    [InlineData(ScopeTriggerEdge.Rising, -double.MaxValue, double.MaxValue, 0d, .5)]
    [InlineData(ScopeTriggerEdge.Falling, double.MaxValue, -double.MaxValue, 0d, .5)]
    [InlineData(ScopeTriggerEdge.Rising, 10d, 14d, 13d, .75)]
    public void CrossingInterpolatesFiniteEndpoints(ScopeTriggerEdge edge, double a, double b, double level, double expected)
    {
        const long index = 9007199254740992;
        Assert.True(ScopeCrossing.TryFind(new(index, a, SignalQuality.Good),
            new(index + 1, b, SignalQuality.Good), level, edge, out var crossing));
        Assert.Equal(index, crossing.Index);
        Assert.Equal(expected, crossing.Fraction, 12);
    }

    [Theory]
    [InlineData(0d, 0d, ScopeTriggerEdge.Rising)]
    [InlineData(0d, 1d, ScopeTriggerEdge.Rising)]
    [InlineData(0d, -1d, ScopeTriggerEdge.Falling)]
    [InlineData(1d, -1d, ScopeTriggerEdge.Rising)]
    [InlineData(-1d, 1d, ScopeTriggerEdge.Falling)]
    public void NoTriggerOnPlateauDepartureOrWrongSlope(double a, double b, ScopeTriggerEdge edge)
    {
        Assert.False(ScopeCrossing.TryFind(new(0, a, SignalQuality.Good), new(1, b, SignalQuality.Good), 0, edge, out _));
    }

    [Theory]
    [InlineData(SignalQuality.Uncertain, SignalQuality.Good, 1L)]
    [InlineData(SignalQuality.Good, SignalQuality.Uncertain, 1L)]
    [InlineData(SignalQuality.Bad, SignalQuality.Good, 1L)]
    [InlineData(SignalQuality.Good, SignalQuality.Unavailable, 1L)]
    [InlineData(SignalQuality.Good, SignalQuality.Good, 2L)]
    public void GapOrNonGoodEndpointNeverSynchronizes(SignalQuality a, SignalQuality b, long step)
    {
        var scope = Scope(pretrigger: 0);
        scope.AddTimedSample(0, -1, a);
        scope.AddTimedSample(step, 1, b);
        Fill(scope, step + 1, 15, 1);
        Assert.Null(scope.CapturedFrame);
        Assert.Equal(ScopeCaptureState.Wait, scope.CaptureState);
    }

    [Theory]
    [InlineData(0d, 10L, 21L)]
    [InlineData(.5, 5L, 16L)]
    [InlineData(1d, 0L, 11L)]
    public void ExactPrePostCoverageAndCrossingPair(double pre, long first, long last)
    {
        var scope = Scope(pretrigger: pre, capacity: 32);
        Fill(scope, 0, 11, -1);
        scope.AddTimedSample(11, 1);
        if (last > 11)
        {
            Assert.Equal(ScopeCaptureState.Capturing, scope.CaptureState);
            Assert.Null(scope.CapturedFrame);
            Fill(scope, 12, (int)(last - 12), 1);
            Assert.Null(scope.CapturedFrame);
            scope.AddTimedSample(last, 1);
        }
        var frame = Frame(scope);
        Assert.Equal(ScopeCaptureState.Triggered, scope.CaptureState);
        Assert.Equal(10L, frame.TriggerIndex);
        Assert.Equal(.5, frame.TriggerFraction);
        Assert.Equal(pre, frame.PretriggerFraction);
        Assert.Equal(first, frame.Samples[0].Index);
        Assert.Equal(last, frame.Samples[^1].Index);
        Assert.True(frame.TryGetFraction(10, out var left));
        Assert.True(frame.TryGetFraction(11, out var right));
        Assert.Equal(pre, (left + right) / 2, 12);
        Assert.False(frame.HasGaps);
        Assert.False(frame.HasNonGoodQuality);
    }

    [Theory]
    [InlineData(9007199254740992L)]
    [InlineData(long.MaxValue - 32)]
    public void CaptureUsesLocalCoordinatesEvenNearLongLimit(long origin)
    {
        var scope = Scope(capacity: 32);
        Fill(scope, origin, 11, -1);
        Fill(scope, origin + 11, 6, 1);
        var frame = Frame(scope);
        Assert.Equal(origin + 10, frame.TriggerIndex);
        Assert.True(frame.TryGetFraction(origin + 10, out var before));
        Assert.True(frame.TryGetFraction(origin + 11, out var after));
        Assert.Equal(.1, after - before, 12);
        Assert.Equal(.5, (before + after) / 2, 12);
    }

    [Fact]
    public void InsufficientPrehistoryWaitsForANewCrossing()
    {
        var scope = Scope();
        scope.AddTimedSample(100, -1);
        scope.AddTimedSample(101, 1);
        Fill(scope, 102, 10, 1);
        Assert.Null(scope.CapturedFrame);
        Assert.Equal(ScopeCaptureState.Wait, scope.CaptureState);
        scope.AddTimedSample(112, -1);
        Fill(scope, 113, 6, 1);
        Assert.Equal(112L, Frame(scope).TriggerIndex);
    }

    [Fact]
    public void FrameFlagsInternalGapsAndQualityWithoutFabricatingSamples()
    {
        var scope = Scope(capacity: 32);
        Fill(scope, 0, 11, -1);
        scope.AddTimedSample(11, 1);
        scope.AddTimedSample(13, 1, SignalQuality.Bad);
        scope.AddTimedSample(16, 1, SignalQuality.Uncertain);
        var frame = Frame(scope);
        Assert.True(frame.HasGaps);
        Assert.True(frame.HasNonGoodQuality);
        Assert.Equal(new long[] { 5, 6, 7, 8, 9, 10, 11, 13, 16 }, frame.Samples.Select(s => s.Index));
        Assert.Equal(SignalQuality.Bad, frame.Samples[^2].Quality);
    }

    [Fact]
    public void AutoTimeoutUsesAcquisitionIndicesNotSampleCountOrWallClock()
    {
        var scope = Scope(ScopeTriggerMode.Auto);
        scope.AddTimedSample(100, -1);
        scope.AddTimedSample(109, -1);
        Assert.Equal(ScopeCaptureState.Filling, scope.CaptureState);
        Assert.True(scope.AddTimedSamples(Array.Empty<ScopeSample>()));
        Assert.Equal(ScopeCaptureState.Filling, scope.CaptureState);
        scope.AddTimedSample(110, -1);
        Assert.Equal(ScopeCaptureState.FreeRun, scope.CaptureState);
        Assert.Null(scope.CapturedFrame);
        Fill(scope, 111, 6, 1);
        Assert.Equal(ScopeCaptureState.Triggered, scope.CaptureState);
        Assert.Equal(110L, Frame(scope).TriggerIndex);
        scope.AddTimedSample(117, 1);
        Assert.Equal(ScopeCaptureState.Hold, scope.CaptureState);
        scope.AddTimedSample(126, 1);
        Assert.Equal(ScopeCaptureState.FreeRun, scope.CaptureState);
        Assert.Null(scope.CapturedFrame);
    }

    [Fact]
    public void AutoCrossingWinsAtTimeoutAndPendingCaptureIsNotInterrupted()
    {
        var scope = Scope(ScopeTriggerMode.Auto, pretrigger: 0, capacity: 32);
        Fill(scope, 0, 10, -1);
        scope.AddTimedSample(10, 1);
        Assert.Equal(ScopeCaptureState.Capturing, scope.CaptureState);
        Fill(scope, 11, 9, 1);
        Assert.Null(scope.CapturedFrame);
        Assert.Equal(ScopeCaptureState.Capturing, scope.CaptureState);
        scope.AddTimedSample(20, 1);
        Assert.Equal(9L, Frame(scope).TriggerIndex);
        Assert.Equal(ScopeCaptureState.Triggered, scope.CaptureState);
    }

    [Fact]
    public void NormalNeverFallsBackAndRearmsAutomatically()
    {
        var scope = Scope();
        Fill(scope, 0, 40, -1);
        Assert.Equal(ScopeCaptureState.Wait, scope.CaptureState);
        Fill(scope, 40, 6, 1);
        var first = Frame(scope);
        scope.AddTimedSample(46, -1);
        Assert.Equal(ScopeCaptureState.Hold, scope.CaptureState);
        Fill(scope, 47, 6, 1);
        Assert.NotSame(first, Frame(scope));
        Assert.Equal(46L, Frame(scope).TriggerIndex);
    }

    [Fact]
    public void SingleFreezesSnapshotWhileRawRingAdvancesAndCanRearm()
    {
        var scope = Scope(ScopeTriggerMode.Single);
        Assert.Equal(ScopeCaptureState.Disarmed, scope.CaptureState);
        Fill(scope, 0, 11, -1);
        Fill(scope, 11, 6, 1);
        Assert.Null(scope.CapturedFrame);
        Assert.True(scope.Arm());
        Assert.Equal(ScopeCaptureState.Wait, scope.CaptureState);
        Fill(scope, 17, 7, -1);
        Fill(scope, 24, 6, 1);
        var frame = Frame(scope);
        Assert.Equal(ScopeCaptureState.SingleHold, scope.CaptureState);
        var original = frame.Samples.ToArray();
        Fill(scope, 30, 40, -2);
        Assert.Same(frame, Frame(scope));
        Assert.Equal(original, frame.Samples.ToArray());
        Assert.Equal(69L, scope.TimedSamples[^1].Index);
        Assert.Equal(-2d, scope.LastValue);
        Assert.True(scope.Arm());
        Assert.Same(frame, Frame(scope));
        Assert.Equal(ScopeCaptureState.Hold, scope.CaptureState);
        Fill(scope, 70, 7, -1);
        Fill(scope, 77, 6, 1);
        Assert.Equal(76L, Frame(scope).TriggerIndex);
        Assert.NotSame(frame, Frame(scope));
        Assert.Equal(ScopeCaptureState.SingleHold, scope.CaptureState);
    }

    [Fact]
    public void SingleDisarmCancelsPendingCaptureButKeepsHistoricalFrame()
    {
        var scope = Scope(ScopeTriggerMode.Single);
        Assert.True(scope.Arm());
        Fill(scope, 0, 11, -1);
        Fill(scope, 11, 6, 1);
        var first = Frame(scope);
        Assert.True(scope.Arm());
        Fill(scope, 17, 7, -1);
        scope.AddTimedSample(24, 1);
        Assert.Equal(ScopeCaptureState.Capturing, scope.CaptureState);
        Assert.True(scope.Disarm());
        Fill(scope, 25, 20, 1);
        Assert.Same(first, Frame(scope));
        Assert.Equal(ScopeCaptureState.Hold, scope.CaptureState);
    }

    [Fact]
    public void LargeBatchProcessesCrossingBeforeRingEvictionAndInvalidBatchIsAtomic()
    {
        var scope = Scope(ScopeTriggerMode.Single);
        Assert.True(scope.Arm());
        Assert.False(scope.AddTimedSamples(new[] { new ScopeSample(0, -1, SignalQuality.Good), new ScopeSample(0, 1, SignalQuality.Good) }));
        Assert.Empty(scope.TimedSamples);
        Assert.Equal(ScopeCaptureState.Wait, scope.CaptureState);
        Assert.True(scope.AddTimedSamples(Enumerable.Range(0, 100)
            .Select(i => new ScopeSample(i, i <= 10 ? -1 : 1, SignalQuality.Good))));
        var frame = Frame(scope);
        Assert.Equal(10L, frame.TriggerIndex);
        Assert.Equal(5L, frame.Samples[0].Index);
        Assert.Equal(16L, frame.Samples[^1].Index);
        Assert.Equal(84L, scope.TimedSamples[0].Index);
        Assert.Equal(ScopeCaptureState.SingleHold, scope.CaptureState);
        Assert.Same(frame, scope.GetValue(OscilloscopeDisplay.CapturedFrameProperty));
        Assert.Equal(ScopeCaptureState.SingleHold, scope.GetValue(OscilloscopeDisplay.CaptureStateProperty));
    }

    [Theory]
    [InlineData(SignalQuality.Uncertain)]
    [InlineData(SignalQuality.Bad)]
    [InlineData(SignalQuality.Unavailable)]
    [InlineData((SignalQuality)99)]
    public void GlobalQualityCancelsCandidateAndDoesNotTriggerAcrossRecovery(SignalQuality quality)
    {
        var scope = Scope(capacity: 32);
        Fill(scope, 0, 11, -1);
        scope.AddTimedSample(11, 1);
        Assert.Equal(ScopeCaptureState.Capturing, scope.CaptureState);
        scope.Quality = quality;
        Assert.Equal(ScopeCaptureState.QualityBlocked, scope.CaptureState);
        Fill(scope, 12, 12, -1);
        scope.Quality = SignalQuality.Good;
        Fill(scope, 24, 12, 1);
        Assert.Null(scope.CapturedFrame);
        Assert.Equal(ScopeCaptureState.Wait, scope.CaptureState);
        scope.AddTimedSample(36, -1);
        Fill(scope, 37, 6, 1);
        Assert.Equal(36L, Frame(scope).TriggerIndex);
    }

    [Fact]
    public void QualityDoesNotRelabelFrozenFrameAsFresh()
    {
        var scope = Scope(ScopeTriggerMode.Single);
        scope.Arm();
        Fill(scope, 0, 11, -1);
        Fill(scope, 11, 6, 1);
        var frame = Frame(scope);
        scope.Quality = SignalQuality.Bad;
        Assert.Equal(ScopeCaptureState.QualityBlocked, scope.CaptureState);
        Assert.Same(frame, Frame(scope));
        scope.Quality = SignalQuality.Good;
        Assert.Equal(ScopeCaptureState.SingleHold, scope.CaptureState);
        Assert.Same(frame, Frame(scope));
    }

    [Theory]
    [InlineData("level")]
    [InlineData("edge")]
    [InlineData("pretrigger")]
    [InlineData("timebase")]
    [InlineData("capacity")]
    [InlineData("mode")]
    [InlineData("clear")]
    [InlineData("frequency")]
    [InlineData("legacy")]
    public void ConfigurationAndSessionResetClearFrame(string change)
    {
        var scope = Scope(ScopeTriggerMode.Single, capacity: 32);
        scope.Arm();
        Fill(scope, 0, 11, -1);
        Fill(scope, 11, 6, 1);
        _ = Frame(scope);
        switch (change)
        {
            case "level": scope.TriggerLevel = .1; break;
            case "edge": scope.TriggerEdge = ScopeTriggerEdge.Falling; break;
            case "pretrigger": scope.PretriggerFraction = .25; break;
            case "timebase": scope.TimebaseMilliseconds = .5; break;
            case "capacity": scope.MaxSamples = 64; break;
            case "mode": scope.TriggerMode = ScopeTriggerMode.Normal; break;
            case "clear": scope.ClearSamples(); break;
            case "frequency": scope.ConfigureTimedAcquisition(2000); break;
            case "legacy": scope.UseLegacyAcquisition(); break;
        }
        Assert.Null(scope.CapturedFrame);
        Assert.Equal(change == "legacy" ? ScopeCaptureState.Legacy : change == "mode" ? ScopeCaptureState.Wait : ScopeCaptureState.Disarmed, scope.CaptureState);
        Assert.Equal(change is "clear" or "frequency" or "legacy" ? 0 : 17, scope.SampleCount);
    }

    [Fact]
    public void GeometryAndColorDoNotChangeCapture()
    {
        var scope = Scope();
        Fill(scope, 0, 11, -1);
        Fill(scope, 11, 6, 1);
        var frame = Frame(scope);
        scope.VerticalMinimum = -5;
        scope.VerticalMaximum = 5;
        scope.TraceColor = global::Avalonia.Media.Colors.Green;
        Assert.Same(frame, Frame(scope));
    }

    [Fact]
    public void InvalidLevelAndInsufficientBufferAreExplicit()
    {
        var scope = Scope();
        scope.TimebaseMilliseconds = 100;
        Assert.Equal(ScopeCaptureState.BufferInsufficient, scope.CaptureState);
        Fill(scope, 0, 30, -1);
        Fill(scope, 30, 30, 1);
        Assert.Null(scope.CapturedFrame);
        scope.TriggerLevel = double.NaN;
        Assert.Equal(ScopeCaptureState.ConfigInvalid, scope.CaptureState);
        scope.TriggerLevel = 0;
        scope.TimebaseMilliseconds = 1;
        Assert.Equal(ScopeCaptureState.Wait, scope.CaptureState);
        Assert.Null(scope.CapturedFrame);
    }

    [Theory]
    [InlineData(-.01)]
    [InlineData(1.01)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void InvalidPretriggerIsRejected(double pretrigger)
    {
        var scope = Scope();
        Assert.Throws<ArgumentException>(() => scope.PretriggerFraction = pretrigger);
        Assert.Equal(.5, scope.PretriggerFraction);
    }

    [Fact]
    public void DefaultsLegacyAndRollNeverSynchronize()
    {
        var scope = new OscilloscopeDisplay();
        Assert.Equal(ScopeCaptureState.Legacy, scope.CaptureState);
        Assert.Equal(ScopeTriggerMode.Roll, scope.TriggerMode);
        Assert.Equal(ScopeTriggerEdge.Rising, scope.TriggerEdge);
        Assert.Equal(.5, scope.PretriggerFraction);
        Assert.False(scope.Arm());
        Assert.False(scope.Disarm());
        Assert.Throws<ArgumentException>(() => scope.TriggerMode = (ScopeTriggerMode)99);
        Assert.Throws<ArgumentException>(() => scope.TriggerEdge = (ScopeTriggerEdge)99);
        scope.TimebaseMilliseconds = 1;
        scope.ConfigureTimedAcquisition(1000);
        Fill(scope, 0, 11, -1);
        Fill(scope, 11, 6, 1);
        Assert.Equal(ScopeCaptureState.Roll, scope.CaptureState);
        Assert.Null(scope.CapturedFrame);
        Assert.False(scope.Arm());
    }

    [Fact]
    public void FallingCrossingPublishesARealFrame()
    {
        var scope = Scope();
        scope.TriggerEdge = ScopeTriggerEdge.Falling;
        Fill(scope, 0, 11, 2);
        Fill(scope, 11, 6, -2);
        var frame = Frame(scope);
        Assert.Equal(ScopeTriggerEdge.Falling, frame.TriggerEdge);
        Assert.Equal(10L, frame.TriggerIndex);
        Assert.Equal(.5, frame.TriggerFraction);
        Assert.Equal(1000d, frame.SampleRateHz);
        Assert.Equal(.01, frame.DurationSeconds, 12);
    }

    [Fact]
    public void InvalidBatchCannotAdvancePendingTrigger()
    {
        var scope = Scope();
        Fill(scope, 0, 11, -1);
        scope.AddTimedSample(11, 1);
        Assert.Equal(ScopeCaptureState.Capturing, scope.CaptureState);
        Assert.False(scope.AddTimedSamples(new[] { new ScopeSample(16, 1, SignalQuality.Good), new ScopeSample(15, 1, SignalQuality.Good) }));
        Assert.Equal(11L, scope.TimedSamples[^1].Index);
        Assert.Null(scope.CapturedFrame);
        Assert.Equal(ScopeCaptureState.Capturing, scope.CaptureState);
        Fill(scope, 12, 5, 1);
        Assert.Equal(ScopeCaptureState.Triggered, scope.CaptureState);
        Assert.False(Frame(scope).HasGaps);
    }

    [Fact]
    public void ChangingTriggerConfigurationDoesNotReinterpretOldPair()
    {
        var scope = Scope(pretrigger: 0);
        Fill(scope, 0, 11, -1);
        scope.AddTimedSample(11, 1);
        Assert.Equal(ScopeCaptureState.Capturing, scope.CaptureState);
        scope.TriggerLevel = .5;
        Assert.Equal(ScopeCaptureState.Wait, scope.CaptureState);
        Fill(scope, 12, 20, 1);
        Assert.Null(scope.CapturedFrame);
        scope.AddTimedSample(32, -1);
        Fill(scope, 33, 11, 1);
        Assert.Equal(32L, Frame(scope).TriggerIndex);
        Assert.Equal(.75, Frame(scope).TriggerFraction);
    }

    [Fact]
    public void RepeatedArmCancelsCandidateAndDoesNotReusePreviousSample()
    {
        var scope = Scope(ScopeTriggerMode.Single, pretrigger: 0);
        scope.Arm();
        scope.AddTimedSample(0, -1);
        scope.AddTimedSample(1, 1);
        Assert.Equal(ScopeCaptureState.Capturing, scope.CaptureState);
        scope.Arm();
        Fill(scope, 2, 20, 1);
        Assert.Null(scope.CapturedFrame);
        Assert.Equal(ScopeCaptureState.Wait, scope.CaptureState);
        scope.AddTimedSample(22, -1);
        Fill(scope, 23, 11, 1);
        Assert.Equal(ScopeCaptureState.SingleHold, scope.CaptureState);
        Assert.Equal(22L, Frame(scope).TriggerIndex);
    }

}
