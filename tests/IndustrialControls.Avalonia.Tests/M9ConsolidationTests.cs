using System.Globalization;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M9ConsolidationTests
{
    [Theory]
    [InlineData("interlock")]
    [InlineData("read-only")]
    [InlineData("guard")]
    [InlineData("position-count")]
    [InlineData("disabled")]
    [InlineData("replace")]
    public void SwitchRechecksAfterSynchronousNotification(string change)
    {
        var s = new IndustrialSwitch { PositionCount = 3, HasGuard = true, IsGuardOpen = true };
        var commits = 0;
        s.SelectionCommitted += (_, _) => commits++;
        s.PropertyChanged += (_, e) =>
        {
            if (e.Property != IndustrialSwitch.PositionProperty || s.Position != IndustrialSwitchPosition.Center) return;
            switch (change)
            {
                case "interlock": s.IsInterlocked = true; break;
                case "read-only": s.IsReadOnly = true; break;
                case "guard": s.IsGuardOpen = false; break;
                case "position-count": s.PositionCount = 2; break;
                case "disabled": s.IsEnabled = false; break;
                case "replace": s.Position = IndustrialSwitchPosition.On; break;
            }
        };
        Assert.False(s.TrySelect(IndustrialSwitchPosition.Center));
        Assert.Equal(0, commits);
        Assert.Equal(change == "replace" ? IndustrialSwitchPosition.On : IndustrialSwitchPosition.Center, s.Position);
    }

    [Fact]
    public void SwitchRejectsReentryDuringNotificationAndCommit()
    {
        var s = new IndustrialSwitch();
        var attempts = new List<bool>();
        s.PropertyChanged += (_, e) =>
        {
            if (e.Property == IndustrialSwitch.PositionProperty)
                attempts.Add(s.TrySelect(IndustrialSwitchPosition.Off));
        };
        s.SelectionCommitted += (_, _) => attempts.Add(s.TrySelect(IndustrialSwitchPosition.Off));
        Assert.True(s.TrySelect(IndustrialSwitchPosition.On));
        Assert.Equal(new[] { false, false }, attempts);
        Assert.Equal(IndustrialSwitchPosition.On, s.Position);
    }

    [Theory]
    [InlineData("interlock")]
    [InlineData("read-only")]
    [InlineData("limits")]
    [InlineData("precision")]
    [InlineData("disabled")]
    [InlineData("replace")]
    public void ThumbwheelRechecksAfterSynchronousNotification(string change)
    {
        var s = new ThumbwheelSwitch { Value = 12.5m };
        var commits = 0;
        s.ValueCommitted += (_, _) => commits++;
        s.PropertyChanged += (_, e) =>
        {
            if (e.Property != ThumbwheelSwitch.ValueProperty || s.Value != 12.6m) return;
            switch (change)
            {
                case "interlock": s.IsInterlocked = true; break;
                case "read-only": s.IsReadOnly = true; break;
                case "limits": s.Maximum = 12.5m; break;
                case "precision": s.DecimalPlaces = 0; break;
                case "disabled": s.IsEnabled = false; break;
                case "replace": s.Value = 42m; break;
            }
        };
        Assert.True(s.TryStepDigit(3, 1));
        Assert.False(s.TryCommit());
        Assert.Equal(0, commits);
        Assert.Equal(change == "replace" ? 42m : 12.6m, s.Value);
        Assert.False(s.IsDirty);
    }

    [Fact]
    public void ThumbwheelRejectsReentryAndRecoversAfterCommit()
    {
        var s = new ThumbwheelSwitch { Value = 12.5m, CommitMode = ThumbwheelCommitMode.Immediate };
        var attempts = new List<bool>();
        s.PropertyChanged += (_, e) =>
        {
            if (e.Property == ThumbwheelSwitch.ValueProperty) attempts.Add(s.TryStepDigit(3, -1));
        };
        s.ValueCommitted += (_, _) => attempts.Add(s.TryStepDigit(3, -1));
        Assert.True(s.TryStepDigit(3, 1));
        Assert.Equal(new[] { false, false }, attempts);
        Assert.True(s.CanEdit);
        Assert.True(s.TryStepDigit(3, 1));
        Assert.Equal(12.7m, s.Value);
    }

    [Fact]
    public void SliderSuppressesCommitAfterCallbackRevokesAuthorization()
    {
        var s = new IndustrialSlider { Value = 40, DeferOperatorCommit = true };
        var commits = 0;
        s.ValueCommitted += (_, _) => commits++;
        s.PropertyChanged += (_, e) => { if (e.Property == IndustrialSlider.ValueProperty) s.IsInterlocked = true; };
        Assert.False(s.TryCommitOperatorValue(60));
        Assert.Equal(0, commits);
        Assert.Equal(60, s.Value);
    }

    [Fact]
    public void InvalidQualityIsRejectedAndModelFailsClosed()
    {
        var tank = new TankDisplay();
        var slider = new IndustrialSlider();
        Assert.Throws<ArgumentException>(() => tank.Quality = (SignalQuality)99);
        Assert.Throws<ArgumentException>(() => slider.FeedbackQuality = (SignalQuality)99);
        var reading = IndustrialSliderModel.Evaluate(true, 50, 42, (SignalQuality)99, 0, 100, 1);
        Assert.Equal(SliderFeedbackState.Invalid, reading.State);
        Assert.Null(reading.NormalizedFeedback);
        Assert.Null(reading.AbsoluteDeviation);
    }

    [Theory]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    [InlineData(double.NaN)]
    [InlineData(0)]
    [InlineData(-1)]
    public void SharedTimeWindowRejectsInvalidDomain(double value)
    {
        Assert.Throws<ArgumentException>(() => new StripChartRecorder().TimeWindowSeconds = value);
        Assert.Throws<ArgumentException>(() => new TrendChart().TimeWindowSeconds = value);
    }

    [Fact]
    public void BothChartsAcceptFinitePositiveWindow()
    {
        Assert.Equal(.001, new StripChartRecorder { TimeWindowSeconds = .001 }.TimeWindowSeconds);
        Assert.Equal(.001, new TrendChart { TimeWindowSeconds = .001 }.TimeWindowSeconds);
    }

    [Theory]
    [InlineData(1e9, 1)]
    [InlineData(1e12, .001)]
    [InlineData(-1e9, 1)]
    [InlineData(0, .000001)]
    public void LabelsDistinguishAdjacentTicks(double start, double step)
    {
        var values = Enumerable.Range(0, 5).Select(i => start + i * step).ToArray();
        var labels = values.Select(v => StripChartAxes.Format(v, step)).ToArray();
        Assert.Equal(values.Length, labels.Distinct().Count());
        for (var i = 0; i < values.Length; i++)
            Assert.InRange(Math.Abs(double.Parse(labels[i], CultureInfo.InvariantCulture) - values[i]), 0, step * .001);
    }

    [Fact]
    public void EndpointFallbackUsesActualLabelSpacing()
    {
        var ticks = new StripChartAxisTick[] { new(0, 1e9, true), new(1, 1e9 + 1, true) };
        var step = StripChartAxes.LabelStep(ticks, 1e10);
        Assert.Equal(1, step);
        Assert.NotEqual(StripChartAxes.Format(ticks[0].Value, step), StripChartAxes.Format(ticks[1].Value, step));
    }

    [Fact]
    public void ClearedAndReplacedChannelsDoNotPublishAndReaddStartsFreshPeak()
    {
        var channel = new LevelMeterChannel { Value = 80 };
        var meter = new LevelMeter { Channels = new() { channel } };
        channel.Value = 20;
        var old = meter.Channels!;
        old.Clear();
        var empty = meter.Readings;
        channel.Value = 30;
        Assert.Same(empty, meter.Readings);
        meter.Channels = new();
        empty = meter.Readings;
        old.Add(channel);
        Assert.Same(empty, meter.Readings);
        meter.Channels!.Add(channel);
        Assert.Equal(.3, Assert.Single(meter.Readings).PeakFraction!.Value, 10);
        channel.Quality = SignalQuality.Uncertain;
        Assert.Null(Assert.Single(meter.Readings).PeakFraction);
    }
}
