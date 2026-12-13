using Avalonia.Automation;
using Avalonia.Layout;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M9LevelMeterTests
{
    [Theory]
    [InlineData(-5, 0, LevelMeterStatus.BelowRange)]
    [InlineData(0, 0, LevelMeterStatus.Normal)]
    [InlineData(50, .5, LevelMeterStatus.Normal)]
    [InlineData(75, .75, LevelMeterStatus.Warning)]
    [InlineData(89, .89, LevelMeterStatus.Warning)]
    [InlineData(90, .90, LevelMeterStatus.Overload)]
    [InlineData(100, 1, LevelMeterStatus.Overload)]
    [InlineData(110, 1, LevelMeterStatus.AboveRange)]
    public void StatusAndRawValueAreIndependentOfClamping(double value, double fraction, LevelMeterStatus status)
    {
        var r = new LevelMeterScale(0, 100, 75, 90).Read("A", value, SignalQuality.Good, null);
        Assert.Equal(value, r.Value);
        Assert.Equal(fraction, r.Fraction!.Value, 10);
        Assert.Equal(status, r.Status);
    }

    [Theory]
    [InlineData(SignalQuality.Good, true)]
    [InlineData(SignalQuality.Uncertain, true)]
    [InlineData(SignalQuality.Bad, false)]
    [InlineData(SignalQuality.Unavailable, false)]
    public void QualityIsNotAZeroReading(SignalQuality quality, bool visible)
    {
        var meter = new LevelMeter { Channels = new() { new() { Value = 50, Quality = quality } } };
        var reading = Assert.Single(meter.Readings);
        Assert.Equal(visible, reading.Fraction.HasValue);
        Assert.Equal(quality == SignalQuality.Good, reading.PeakFraction.HasValue);
        Assert.Equal(50d, reading.Value);
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void NonFiniteSamplesHaveNoFraction(double value)
    {
        var r = new LevelMeterScale(0, 100, double.NaN, double.NaN).Read("A", value, SignalQuality.Good, null);
        Assert.Null(r.Fraction);
        Assert.Equal(LevelMeterStatus.Unavailable, r.Status);
    }

    [Theory]
    [InlineData(100, 0, double.NaN, double.NaN)]
    [InlineData(0, 0, double.NaN, double.NaN)]
    [InlineData(0, 100, 90, 80)]
    [InlineData(0, 100, -1, 80)]
    [InlineData(0, 100, 70, 101)]
    [InlineData(0, 100, double.PositiveInfinity, double.NaN)]
    [InlineData(-double.MaxValue, double.MaxValue, double.NaN, double.NaN)]
    public void InvalidScaleDoesNotSilentlyRender(double min, double max, double warning, double error)
    {
        var scale = new LevelMeterScale(min, max, warning, error);
        Assert.False(scale.IsValid);
        Assert.Equal(LevelMeterStatus.InvalidScale, scale.Read("A", 50, SignalQuality.Good, null).Status);
    }

    [Fact]
    public void DecibelScaleIsLinearInProvidedEngineeringUnits()
    {
        var scale = new LevelMeterScale(-60, 0, -12, -3);
        Assert.Equal(.5, scale.Read("L", -30, SignalQuality.Good, null).Fraction!.Value, 10);
        Assert.Equal(LevelMeterStatus.Warning, scale.Read("L", -12, SignalQuality.Good, null).Status);
        Assert.Equal(LevelMeterStatus.Overload, scale.Read("R", -3, SignalQuality.Good, null).Status);
    }

    [Fact]
    public void ThresholdsCanBeDisabledIndependently()
    {
        Assert.Equal(LevelMeterStatus.Normal, new LevelMeterScale(0, 100, double.NaN, 90).Read("A", 80, SignalQuality.Good, null).Status);
        Assert.Equal(LevelMeterStatus.Warning, new LevelMeterScale(0, 100, 75, double.NaN).Read("A", 100, SignalQuality.Good, null).Status);
    }

    [Fact]
    public void PeakHoldsThenDecaysNeverBelowLiveValue()
    {
        var channel = new LevelMeterChannel { Value = 80 };
        var meter = new LevelMeter { PeakHoldSeconds = 1, PeakDecayPerSecond = 20, Channels = new() { channel } };
        meter.AdvanceTime(TimeSpan.FromSeconds(10)); // steady maximum: full hold starts on drop
        channel.Value = 20;
        meter.AdvanceTime(TimeSpan.FromSeconds(.5));
        Assert.Equal(.8, meter.Readings[0].PeakFraction!.Value, 10);
        meter.AdvanceTime(TimeSpan.FromSeconds(1));
        Assert.Equal(.7, meter.Readings[0].PeakFraction!.Value, 10);
        meter.AdvanceTime(TimeSpan.FromSeconds(10));
        Assert.Equal(.2, meter.Readings[0].PeakFraction!.Value, 10);
        channel.Value = 95;
        Assert.Equal(.95, meter.Readings[0].PeakFraction!.Value, 10);
    }

    [Fact]
    public void PeaksAreIndependentAndResetOnBadQuality()
    {
        var a = new LevelMeterChannel { Label = "A", Value = 80 };
        var b = new LevelMeterChannel { Label = "B", Value = 60 };
        var meter = new LevelMeter { Channels = new() { a, b }, PeakHoldSeconds = 0, PeakDecayPerSecond = 10 };
        a.Value = 10; b.Value = 40;
        meter.AdvanceTime(TimeSpan.FromSeconds(1));
        Assert.Equal(.7, meter.Readings[0].PeakFraction!.Value, 10);
        Assert.Equal(.5, meter.Readings[1].PeakFraction!.Value, 10);
        a.Quality = SignalQuality.Bad;
        Assert.Null(meter.Readings[0].PeakFraction);
        Assert.Equal(.5, meter.Readings[1].PeakFraction!.Value, 10);
        a.Quality = SignalQuality.Good;
        Assert.Equal(.1, meter.Readings[0].PeakFraction!.Value, 10);
        meter.ShowPeak = false;
        Assert.All(meter.Readings, r => Assert.Null(r.PeakFraction));
    }

    [Fact]
    public void CollectionReorderAndReplacementAreReactive()
    {
        var a = new LevelMeterChannel { Label = "A", Value = 80 };
        var b = new LevelMeterChannel { Label = "B", Value = 40 };
        var meter = new LevelMeter { Channels = new() { a, b } };
        a.Value = 20;
        meter.Channels!.Move(0, 1);
        Assert.Equal("B", meter.Readings[0].Label);
        Assert.Equal(.8, meter.Readings[1].PeakFraction!.Value, 10);
        meter.Channels!.Remove(a);
        a.Value = 90;
        Assert.Single(meter.Readings);
        meter.Channels = new() { a };
        b.Value = 99;
        Assert.Equal(90d, Assert.Single(meter.Readings).Value);
        meter.Channels = null;
        Assert.Empty(meter.Readings);
    }

    [Fact]
    public void InstancesDoNotShareCollectionsAndAppearanceDoesNotChangeReadings()
    {
        var first = new LevelMeter(); var second = new LevelMeter();
        Assert.False(first.Focusable);
        Assert.NotSame(first.Channels, second.Channels);
        first.Channels!.Add(new() { Label = "AMP", Value = 66 });
        Assert.Empty(second.Readings);
        var reading = first.Readings[0];
        first.Orientation = Orientation.Horizontal;
        first.MeterStyle = LevelMeterStyle.Continuous;
        first.SegmentCount = 40;
        Assert.Equal(reading, first.Readings[0]);
        Assert.Contains("AMP", AutomationProperties.GetHelpText(first) ?? "");
    }

    [Fact]
    public void ManualTimeRejectsNegativeElapsed()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new LevelMeter().AdvanceTime(TimeSpan.FromSeconds(-1)));
    }

    [Fact]
    public void ThemeAndDemoExposeBothStylesAndOrientations()
    {
        var theme = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Assets", "Industrial90.axaml"));
        var demo = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Assets", "DemoMainWindow.axaml"));
        Assert.Contains("controls:LevelMeter", theme);
        Assert.Contains("<controls:LevelMeterDial", theme);
        Assert.Contains("MeterStyle=\"Continuous\"", demo);
        Assert.Contains("Orientation=\"Horizontal\"", demo);
        Assert.Contains("MeterDemoValue", demo);
    }
}
