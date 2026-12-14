using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M12E2ScopeAcquisitionTests
{
    private static OscilloscopeDisplay Timed(double rate = 1000, int capacity = 16)
    {
        var scope = new OscilloscopeDisplay { MaxSamples = capacity, TimebaseMilliseconds = 10 };
        scope.ConfigureTimedAcquisition(rate);
        return scope;
    }

    [Fact]
    public void DefaultIsLegacyAndNoFrequencyIsInferred()
    {
        var scope = new OscilloscopeDisplay();
        Assert.Equal(ScopeAcquisitionMode.LegacySampleIndex, scope.AcquisitionMode);
        Assert.Null(scope.SampleRateHz);
        Assert.Equal(512, scope.MaxSamples);
        Assert.Equal(100d, scope.TimebaseMilliseconds);
        Assert.Empty(scope.Samples);
        Assert.Empty(scope.TimedSamples);
        Assert.Equal(0d, scope.LastValue);
        Assert.False(scope.AddTimedSample(0, 1));
        Assert.False(scope.AddTimedSamples(new[] { new ScopeSample(0, 1, SignalQuality.Good) }));
    }

    [Fact]
    public void LegacyRingKeepsOrderAndLiveReadOnlyView()
    {
        var scope = new OscilloscopeDisplay { MaxSamples = 16 };
        var view = scope.Samples;
        for (var i = 0; i < 40; i++) Assert.True(scope.AddSample(i));
        Assert.Equal(Enumerable.Range(24, 16).Select(i => (double)i), view);
        Assert.Equal(39d, scope.LastValue);
        Assert.False(scope.AddSample(double.NaN));
        Assert.False(scope.AddSample(double.PositiveInfinity));
        Assert.False(scope.AddSample(double.NegativeInfinity));
        Assert.False(typeof(IList<double>).IsAssignableFrom(view.GetType()));
        scope.MaxSamples = 20;
        Assert.Equal(16, view.Count);
        scope.AddSample(40);
        scope.MaxSamples = 16;
        Assert.Equal(25d, view[0]);
        Assert.Equal(40d, view[^1]);
        Assert.Equal(16, scope.SampleCount);
    }

    [Fact]
    public void LegacySetSamplesFiltersBeforeTrimAndSupportsSelfView()
    {
        var scope = new OscilloscopeDisplay { MaxSamples = 16 };
        var view = scope.Samples;
        scope.SetSamples(Enumerable.Range(0, 25).Select(i => (double)i).Append(double.NaN));
        Assert.Equal(Enumerable.Range(9, 16).Select(i => (double)i), view);
        scope.SetSamples(view);
        Assert.Equal(Enumerable.Range(9, 16).Select(i => (double)i), view);
        scope.SetSamples(new[] { double.NaN, double.NegativeInfinity });
        Assert.Empty(view);
        Assert.Equal(0d, scope.LastValue);
    }

    [Theory]
    [InlineData(0d)]
    [InlineData(-1d)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.Epsilon)]
    public void InvalidRateDoesNotMutateSession(double rate)
    {
        var scope = Timed();
        Assert.True(scope.AddTimedSample(20, 7));
        Assert.Throws<ArgumentOutOfRangeException>(() => scope.ConfigureTimedAcquisition(rate));
        Assert.Equal(ScopeAcquisitionMode.Timed, scope.AcquisitionMode);
        Assert.Equal<double?>(1000, scope.SampleRateHz);
        Assert.Equal(new ScopeSample(20, 7, SignalQuality.Good), Assert.Single(scope.TimedSamples));
        Assert.Equal(7d, scope.LastValue);
    }

    [Fact]
    public void ExplicitModeAndFrequencyChangesStartNewSessions()
    {
        var scope = new OscilloscopeDisplay();
        var raw = scope.Samples;
        var timed = scope.TimedSamples;
        scope.AddSample(10);
        scope.ConfigureTimedAcquisition(1000);
        Assert.Empty(raw);
        Assert.Equal(ScopeAcquisitionMode.Timed, scope.GetValue(OscilloscopeDisplay.AcquisitionModeProperty));
        Assert.Equal<double?>(1000, scope.GetValue(OscilloscopeDisplay.SampleRateHzProperty));
        Assert.True(scope.AddTimedSample(99, 5));
        scope.ConfigureTimedAcquisition(1000);
        Assert.Empty(timed);
        Assert.Empty(raw);
        Assert.True(scope.AddTimedSample(0, 6));
        scope.ConfigureTimedAcquisition(2000);
        Assert.Empty(timed);
        Assert.Equal<double?>(2000, scope.SampleRateHz);
        scope.UseLegacyAcquisition();
        Assert.Null(scope.SampleRateHz);
        Assert.Equal(ScopeAcquisitionMode.LegacySampleIndex, scope.AcquisitionMode);
        Assert.True(scope.AddSample(7));
        Assert.Equal(7d, Assert.Single(raw));
        Assert.Empty(timed);
    }

    [Fact]
    public void TimedRejectsLegacyWritesAndExposesRawValues()
    {
        var scope = Timed();
        Assert.True(scope.AddTimedSample(100, 8, SignalQuality.Bad));
        Assert.False(scope.AddSample(2));
        Assert.Throws<InvalidOperationException>(() => scope.SetSamples(new[] { 1d }));
        Assert.Equal(8d, Assert.Single(scope.Samples));
        Assert.Equal(SignalQuality.Bad, Assert.Single(scope.TimedSamples).Quality);
        Assert.False(typeof(IList<ScopeSample>).IsAssignableFrom(scope.TimedSamples.GetType()));
    }

    [Theory]
    [InlineData(-1L, 1d, SignalQuality.Good)]
    [InlineData(100L, 1d, SignalQuality.Good)]
    [InlineData(99L, 1d, SignalQuality.Good)]
    [InlineData(101L, double.NaN, SignalQuality.Good)]
    [InlineData(101L, double.PositiveInfinity, SignalQuality.Good)]
    [InlineData(101L, 1d, (SignalQuality)99)]
    public void InvalidTimedSampleDoesNotMutate(long index, double value, SignalQuality quality)
    {
        var scope = Timed();
        Assert.True(scope.AddTimedSample(100, 3));
        Assert.False(scope.AddTimedSample(index, value, quality));
        Assert.Equal(new ScopeSample(100, 3, SignalQuality.Good), Assert.Single(scope.TimedSamples));
        Assert.Equal(3d, scope.LastValue);
    }

    [Fact]
    public void TimedBatchValidatesAllBeforeMutation()
    {
        var scope = Timed();
        scope.AddTimedSample(100, 3);
        var input = new[] { new ScopeSample(101, 4, SignalQuality.Good), new ScopeSample(101, 5, SignalQuality.Good) };
        Assert.False(scope.AddTimedSamples(input));
        Assert.Equal(100L, Assert.Single(scope.TimedSamples).Index);
        Assert.True(scope.AddTimedSamples(Array.Empty<ScopeSample>()));
        Assert.Equal(3d, scope.LastValue);
        Assert.Throws<ArgumentNullException>(() => scope.AddTimedSamples(null!));
    }

    [Fact]
    public void LargeBatchMatchesIndividualAppendsAndRetainsQualityAndGaps()
    {
        var block = Enumerable.Range(0, 80).Select(i => new ScopeSample(100L + i * 2, i, (SignalQuality)(i % 4))).ToArray();
        var batch = Timed();
        var single = Timed();
        Assert.True(batch.AddTimedSamples(block));
        foreach (var sample in block) Assert.True(single.AddTimedSample(sample.Index, sample.Value, sample.Quality));
        Assert.Equal(block[^16..], batch.TimedSamples.ToArray());
        Assert.Equal(single.TimedSamples.ToArray(), batch.TimedSamples.ToArray());
        Assert.Equal(block[^16..].Select(s => s.Value), batch.Samples);
        Assert.Equal(79d, batch.LastValue);
        Assert.Equal(16, batch.SampleCount);
    }

    [Fact]
    public void ResizeAndClearPreserveFrequencyButResetOriginOnlyOnClear()
    {
        var scope = Timed(1000, 32);
        for (var i = 0; i < 32; i++) scope.AddTimedSample(1000 + i, i);
        scope.SetValue(OscilloscopeDisplay.MaxSamplesProperty, 16);
        Assert.Equal(1016L, scope.TimedSamples[0].Index);
        Assert.Equal(31d, scope.LastValue);
        Assert.True(scope.TryGetRollWindow(out var window));
        Assert.Equal(1000L, window.ReferenceIndex);
        scope.ClearSamples();
        Assert.Empty(scope.TimedSamples);
        Assert.Equal<double?>(1000, scope.SampleRateHz);
        Assert.Equal(0d, scope.LastValue);
        Assert.False(scope.TryGetRollWindow(out _));
        Assert.True(scope.AddTimedSample(0, 2));
    }

    [Theory]
    [InlineData(1000d, 10d, .1, 102d)]
    [InlineData(1000d, 100d, 1d, 1002d)]
    [InlineData(5000d, 2d, .02, 102d)]
    [InlineData(5000d, 100d, 1d, 5002d)]
    public void TimebaseUsesTenDivisionsAndConservativeCapacity(double rate, double ms, double duration, double capacity)
    {
        Assert.True(ScopeTimebase.TryCreate(rate, ms, out var timebase));
        Assert.Equal(duration, timebase.DurationSeconds, 12);
        Assert.Equal(capacity, timebase.RequiredCapacity);
    }

    [Theory]
    [InlineData(1000d, double.PositiveInfinity)]
    [InlineData(1000d, double.NaN)]
    [InlineData(1000d, 0d)]
    [InlineData(1000d, double.Epsilon)]
    [InlineData(double.MaxValue, double.MaxValue)]
    public void InvalidTimebaseHasNoWindow(double rate, double ms)
    {
        Assert.False(ScopeTimebase.TryCreate(rate, ms, out _));
    }

    [Theory]
    [InlineData(1000L)]
    [InlineData(9007199254740992L)]
    [InlineData(long.MaxValue - 200)]
    public void LocalTimePreservesPrecisionAndDoesNotStretchInitialSamples(long start)
    {
        var scope = Timed(1000, 512);
        scope.AddTimedSample(start, 0);
        scope.AddTimedSample(start + 10, 1);
        Assert.True(scope.TryGetRollWindow(out var window));
        Assert.True(window.TryGetFraction(start, out var first));
        Assert.True(window.TryGetFraction(start + 1, out var adjacent));
        Assert.True(window.TryGetFraction(start + 10, out var last));
        Assert.Equal(0d, first);
        Assert.Equal(.01, adjacent, 12);
        Assert.Equal(.1, last, 12);
        scope.AddTimedSample(start + 200, 2);
        Assert.True(scope.TryGetRollWindow(out window));
        Assert.Equal(start + 200, window.ReferenceIndex);
        Assert.True(window.TryGetFraction(start + 100, out var left));
        Assert.True(window.TryGetFraction(start + 200, out var right));
        Assert.Equal(0d, left, 12);
        Assert.Equal(1d, right, 12);
    }

    [Fact]
    public void GapAndTimebaseChangeDoNotInventSamples()
    {
        var scope = Timed();
        foreach (var index in new long[] { 100, 101, 104, 105 }) scope.AddTimedSample(index, index);
        Assert.True(scope.TryGetRollWindow(out var window));
        Assert.True(window.TryGetFraction(101, out var before));
        Assert.True(window.TryGetFraction(104, out var after));
        Assert.Equal(.03, after - before, 12);
        scope.TimebaseMilliseconds = 20;
        Assert.True(scope.TryGetRollWindow(out window));
        Assert.True(window.TryGetFraction(105, out var last));
        Assert.Equal(.025, last, 12);
        Assert.Equal(new long[] { 100, 101, 104, 105 }, scope.TimedSamples.Select(s => s.Index));
        Assert.True(window.Timebase.RequiredCapacity > scope.MaxSamples);
    }
}
