using Avalonia.Layout;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M9IndustrialSliderTests
{
    [Theory]
    [InlineData(0, 0)]
    [InlineData(50, .5)]
    [InlineData(100, 1)]
    [InlineData(-1, 0)]
    [InlineData(105, 1)]
    public void NormalizationSaturatesGeometryOnly(double raw, double expected)
        => Assert.Equal(expected, IndustrialSliderModel.Normalize(raw, 0, 100));

    [Theory]
    [InlineData(double.NaN, 0, 100)]
    [InlineData(double.PositiveInfinity, 0, 100)]
    [InlineData(5, 1, 1)]
    [InlineData(5, 10, 0)]
    [InlineData(5, double.NegativeInfinity, 100)]
    [InlineData(0, -double.MaxValue, double.MaxValue)]
    public void InvalidGeometryIsAbsent(double raw, double min, double max)
        => Assert.Null(IndustrialSliderModel.Normalize(raw, min, max));

    [Theory]
    [InlineData(null, SignalQuality.Good, SliderFeedbackState.Missing)]
    [InlineData(double.NaN, SignalQuality.Good, SliderFeedbackState.Invalid)]
    [InlineData(double.PositiveInfinity, SignalQuality.Good, SliderFeedbackState.Invalid)]
    [InlineData(43d, SignalQuality.Uncertain, SliderFeedbackState.Uncertain)]
    [InlineData(43d, SignalQuality.Bad, SliderFeedbackState.Bad)]
    [InlineData(43d, SignalQuality.Unavailable, SliderFeedbackState.Unavailable)]
    [InlineData(-5d, SignalQuality.Good, SliderFeedbackState.BelowRange)]
    [InlineData(115d, SignalQuality.Good, SliderFeedbackState.AboveRange)]
    [InlineData(62d, SignalQuality.Good, SliderFeedbackState.Normal)]
    [InlineData(61d, SignalQuality.Good, SliderFeedbackState.Deviation)]
    [InlineData(83d, SignalQuality.Good, SliderFeedbackState.Deviation)]
    public void FeedbackStateIsIndependentOfSetpoint(double? pv, SignalQuality quality, SliderFeedbackState expected)
    {
        var r = IndustrialSliderModel.Evaluate(true, 72, pv, quality, 0, 100, 10);
        Assert.Equal(expected, r.State);
        Assert.Equal(pv, r.RawValue);
        Assert.Equal(.72, r.NormalizedSetpoint);
    }

    [Theory]
    [InlineData(false, false, .25)]
    [InlineData(false, true, .75)]
    [InlineData(true, false, .75)]
    [InlineData(true, true, .25)]
    public void AxisFollowsNativeTrackDirection(bool vertical, bool reversed, double expected)
        => Assert.Equal(expected, IndustrialSliderModel.AxisFraction(.25, vertical, reversed));

    [Fact]
    public void LegacyDefaultsRemainOptOut()
    {
        var slider = new IndustrialSlider { Value = 14.2, Unit = "kg/s" };
        Assert.False(slider.ShowFeedback);
        Assert.False(slider.ShowInstrumentScale);
        Assert.True(slider.ShowLegacyEndpoints);
        Assert.Equal("14.2 kg/s", slider.FormattedValue);
        Assert.Equal("COMMAND AVAILABLE", slider.InterlockText);
    }

    [Fact]
    public void FeedbackNeverWritesSetpointAndKeepsRawOutsideRange()
    {
        var slider = new IndustrialSlider { Value = 72, Unit = "%", ShowFeedback = true, DeviationThreshold = 10, FeedbackValue = 43 };
        Assert.Equal(72, slider.Value);
        Assert.Equal("PV 43.0 %", slider.FeedbackText);
        Assert.Contains("Δ 29.0 %", slider.FeedbackStatusText);
        slider.FeedbackValue = 115;
        Assert.Equal(72, slider.Value);
        Assert.Equal(115d, slider.FeedbackReading.RawValue);
        Assert.Equal(1d, slider.FeedbackReading.NormalizedFeedback);
        Assert.Contains("115.0", slider.FeedbackText);
        slider.FeedbackQuality = SignalQuality.Bad;
        Assert.Null(slider.FeedbackReading.NormalizedFeedback);
        Assert.Null(slider.FeedbackReading.AbsoluteDeviation);
        Assert.Equal("PV —", slider.FeedbackText);
    }

    [Fact]
    public void UncertainFeedbackDoesNotAssertDeviation()
    {
        var slider = new IndustrialSlider { Value = 72, ShowFeedback = true, FeedbackValue = 10, DeviationThreshold = 1, FeedbackQuality = SignalQuality.Uncertain };
        Assert.Equal(SliderFeedbackState.Uncertain, slider.FeedbackReading.State);
        Assert.Null(slider.FeedbackReading.AbsoluteDeviation);
        Assert.NotNull(slider.FeedbackReading.NormalizedFeedback);
    }

    [Fact]
    public void FeedbackAndRangeUpdatesReevaluateState()
    {
        var slider = new IndustrialSlider { Value = 40, ShowFeedback = true, FeedbackValue = 60 };
        Assert.Equal(SliderFeedbackState.Normal, slider.FeedbackReading.State);
        slider.DeviationThreshold = 10;
        Assert.Equal(SliderFeedbackState.Deviation, slider.FeedbackReading.State);
        slider.Maximum = 50;
        Assert.Equal(SliderFeedbackState.AboveRange, slider.FeedbackReading.State);
        slider.ShowFeedback = false;
        Assert.Equal(SliderFeedbackState.Hidden, slider.FeedbackReading.State);
    }

    [Fact]
    public void ScaleCanBeEnabledSeparatelyAndVerticalAlwaysHasScale()
    {
        var slider = new IndustrialSlider { Orientation = Orientation.Vertical };
        Assert.True(slider.ShowInstrumentScale);
        slider.Orientation = Orientation.Horizontal;
        Assert.False(slider.ShowInstrumentScale);
        slider.ShowScale = true;
        Assert.True(slider.ShowInstrumentScale);
    }

    [Fact]
    public void ReleasingInterlockDoesNotEnableHostDisabledControl()
    {
        var slider = new IndustrialSlider { IsEnabled = false };
        slider.IsInterlocked = true;
        slider.IsInterlocked = false;
        slider.Value = 20;
        Assert.False(slider.IsEnabled);
        Assert.False(slider.IsEffectivelyEnabled);
        Assert.Equal("DISABLED", slider.InterlockText);
    }

    [Fact]
    public void InterlockAndReadOnlyComposeWithoutBlockingUpdates()
    {
        var slider = new IndustrialSlider { IsInterlocked = true, IsReadOnly = true };
        Assert.False(slider.IsEnabled);
        slider.IsInterlocked = false;
        Assert.False(slider.IsEnabled);
        slider.Value = 42;
        Assert.Equal(42, slider.Value);
        Assert.Equal("READ ONLY", slider.InterlockText);
        slider.IsReadOnly = false;
        Assert.True(slider.IsEnabled);
    }

    [Fact]
    public void HostCanChangeItsEnabledValueWhileLocked()
    {
        var slider = new IndustrialSlider { IsInterlocked = true };
        slider.IsEnabled = false;
        slider.IsEnabled = true;
        Assert.False(slider.IsEnabled);
        slider.IsInterlocked = false;
        Assert.True(slider.IsEnabled);
    }
    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void NonFiniteSetpointKeepsNativeRangeBaseContract(double invalid)
    {
        var slider = new IndustrialSlider { Value = 42 };
        slider.Value = invalid;
        Assert.Equal(42d, slider.Value);
    }
}
