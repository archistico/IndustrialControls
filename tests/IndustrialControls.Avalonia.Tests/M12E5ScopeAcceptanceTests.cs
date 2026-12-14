using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M12E5ScopeAcceptanceTests
{
    private static OscilloscopeDisplay Scope(ScopeTriggerMode mode)
    {
        var scope = new OscilloscopeDisplay { MaxSamples = 512, TimebaseMilliseconds = 10, TriggerMode = mode };
        scope.ConfigureTimedAcquisition(1000);
        return scope;
    }

    private static IEnumerable<ScopeSample> Sine(int start, int count) =>
        Enumerable.Range(start, count).Select(i => new ScopeSample(i, .8 * Math.Sin(2 * Math.PI * 25 * i / 1000), SignalQuality.Good));

    [Theory]
    [InlineData(ScopeTriggerMode.Roll)]
    [InlineData(ScopeTriggerMode.Auto)]
    [InlineData(ScopeTriggerMode.Normal)]
    [InlineData(ScopeTriggerMode.Single)]
    public void Nominal25HzFixtureHasFortySamplePeriodAndCorrectTimeScale(ScopeTriggerMode mode)
    {
        var scope = Scope(mode);
        if (mode == ScopeTriggerMode.Single) Assert.True(scope.Arm());
        Assert.True(scope.AddTimedSamples(Sine(0, 201)));
        var view = scope.GetTimedPresentation();
        Assert.NotEmpty(view.Samples);
        var first = view.Samples[0].Index;
        Assert.Equal(.4, view.Fraction(first + 40) - view.Fraction(first), 12);
        if (mode == ScopeTriggerMode.Roll) Assert.Null(view.Frame);
        else Assert.NotNull(view.Frame);
        if (mode == ScopeTriggerMode.Single) Assert.Equal(ScopeCaptureState.SingleHold, scope.CaptureState);
    }

    [Fact]
    public void AutoDcTimeoutDoesNotClaimSynchronization()
    {
        var scope = Scope(ScopeTriggerMode.Auto);
        Assert.True(scope.AddTimedSamples(Enumerable.Range(0, 101).Select(i => new ScopeSample(i, .2, SignalQuality.Good))));
        Assert.Equal(ScopeCaptureState.FreeRun, scope.CaptureState);
        Assert.Null(scope.CapturedFrame);
        Assert.Equal("FREE RUN", scope.PresentationState(scope.GetTimedPresentation()));
    }

    [Fact]
    public void SingleSineFixtureRemainsFrozenWhenRawRingWraps()
    {
        var scope = Scope(ScopeTriggerMode.Single);
        Assert.True(scope.Arm());
        Assert.True(scope.AddTimedSamples(Sine(0, 201)));
        var frame = Assert.IsType<ScopeTriggerFrame>(scope.CapturedFrame);
        Assert.True(scope.AddTimedSamples(Sine(201, 1024)));
        Assert.Same(frame, scope.CapturedFrame);
        Assert.Same(frame.Samples, scope.GetTimedPresentation().Samples);
        Assert.Equal(512, scope.SampleCount);
        Assert.True(scope.TimedSamples[0].Index > frame.Samples[^1].Index);
    }

    [Fact]
    public void PartialTimedWindowDoesNotStretchLikeLegacy()
    {
        var scope = Scope(ScopeTriggerMode.Roll);
        Assert.True(scope.AddTimedSamples(Sine(0, 11)));
        Assert.Equal(.1, scope.GetTimedPresentation().Fraction(10), 12);
        var legacy = new OscilloscopeDisplay();
        legacy.SetSamples(scope.Samples);
        Assert.Equal(scope.Samples.ToArray(), legacy.Samples.ToArray());
        Assert.Equal(ScopeAcquisitionMode.LegacySampleIndex, legacy.AcquisitionMode);
        Assert.Equal("SAMPLE INDEX / NO TIMEBASE", legacy.PresentationState(legacy.GetTimedPresentation()));
    }
}
