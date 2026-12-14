using Avalonia.Media;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12C7OptionalTankThresholdTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(7)]
    [InlineData(8)]
    [InlineData(9)]
    [InlineData(10)]
    [InlineData(11)]
    [InlineData(12)]
    [InlineData(13)]
    [InlineData(14)]
    [InlineData(15)]
    public void EverySubsetEvaluatesAndRendersOnlyConfiguredLimits(int mask)
    {
        var thresholds = TankThresholds.CreateOptional(
            (mask & 1) != 0 ? 10 : null, (mask & 2) != 0 ? 20 : null,
            (mask & 4) != 0 ? 80 : null, (mask & 8) != 0 ? 90 : null, 2);
        Assert.True(TankLevelModel.ValidThresholds(0, 100, thresholds));
        var expectedMarks = new List<(string Label, double Value, bool Critical)>();
        if ((mask & 8) != 0) expectedMarks.Add(("HH", 90, true));
        if ((mask & 4) != 0) expectedMarks.Add(("H", 80, false));
        if ((mask & 2) != 0) expectedMarks.Add(("L", 20, false));
        if ((mask & 1) != 0) expectedMarks.Add(("LL", 10, true));
        Assert.Equal(expectedMarks.ToArray(), TankDial.ThresholdMarks(thresholds));
        foreach (var value in new[] { -5, 0, 10, 20, 50, 80, 90, 100, 105 })
        {
            var tank = new TankDisplay { Thresholds = thresholds, Value = value };
            var expected = value < 0 ? TankLevelState.BelowRange : value > 100 ? TankLevelState.AboveRange :
                (mask & 1) != 0 && value <= 10 ? TankLevelState.LowLow :
                (mask & 8) != 0 && value >= 90 ? TankLevelState.HighHigh :
                (mask & 2) != 0 && value <= 20 ? TankLevelState.Low :
                (mask & 4) != 0 && value >= 80 ? TankLevelState.High : TankLevelState.Normal;
            Assert.Equal(expected, tank.LevelState);
            Assert.Equal(Math.Clamp(value, 0, 100) / 100d, tank.NormalizedLevel, 10);
            Assert.Same(thresholds, tank.Reading.VisibleThresholds);
        }
    }

    [Theory]
    [InlineData(null, null, 90d, 80d, 0)]
    [InlineData(80d, null, 80d, null, 0)]
    [InlineData(null, 90d, null, 80d, 0)]
    [InlineData(null, null, 80d, 101d, 0)]
    [InlineData(-1d, null, null, null, 0)]
    [InlineData(null, null, double.NaN, null, 0)]
    [InlineData(null, null, null, double.PositiveInfinity, 0)]
    [InlineData(null, null, 80d, 90d, 5.1)]
    [InlineData(null, null, null, null, -1)]
    [InlineData(null, null, null, 90d, double.NaN)]
    public void InvalidOptionalConfigurationDoesNotSilentlyReorderOrHideMeasurement(
        double? ll, double? l, double? h, double? hh, double hysteresis)
    {
        var tank = new TankDisplay { Value = 50, Thresholds = TankThresholds.CreateOptional(ll, l, h, hh, hysteresis) };
        Assert.Equal(TankLevelState.InvalidConfiguration, tank.LevelState);
        Assert.True(tank.Reading.HasLevel);
        Assert.Null(tank.Reading.VisibleThresholds);
        Assert.Equal(.5, tank.NormalizedLevel);
    }

    [Fact]
    public void HighOnlyHysteresisPreservesIndependentEntryAndExit()
    {
        var tank = new TankDisplay { Thresholds = TankThresholds.CreateOptional(high: 80, highHigh: 90, hysteresis: 2), Value = 90 };
        Assert.Equal(TankLevelState.HighHigh, tank.LevelState);
        tank.Value = 89; Assert.Equal(TankLevelState.HighHigh, tank.LevelState);
        tank.Value = 88; Assert.Equal(TankLevelState.High, tank.LevelState);
        tank.Value = 78; Assert.Equal(TankLevelState.Normal, tank.LevelState);
        tank.Value = 0; Assert.Equal(TankLevelState.Normal, tank.LevelState);
    }

    [Fact]
    public void SingleLowLimitAndSparseGapUseDocumentedHysteresisRules()
    {
        var single = TankThresholds.CreateOptional(lowLow: 10, hysteresis: 2);
        var tank = new TankDisplay { Thresholds = single, Value = 10 };
        Assert.Equal(TankLevelState.LowLow, tank.LevelState);
        tank.Value = 11; Assert.Equal(TankLevelState.LowLow, tank.LevelState);
        tank.Value = 12; Assert.Equal(TankLevelState.Normal, tank.LevelState);
        var sparse = TankThresholds.CreateOptional(lowLow: 10, highHigh: 90, hysteresis: 40);
        Assert.True(TankLevelModel.ValidThresholds(0, 100, sparse));
        Assert.False(TankLevelModel.ValidThresholds(0, 100, sparse with { Hysteresis = 40.1 }));
    }

    [Fact]
    public void LegacyConstructorPropertiesAndDeconstructionRemainCompatible()
    {
        var legacy = new TankThresholds(LowLow: 10, Low: 20, High: 80, HighHigh: 90, Hysteresis: 2);
        var (ll, l, h, hh, hysteresis) = legacy;
        Assert.Equal((10d, 20d, 80d, 90d, 2d), (ll, l, h, hh, hysteresis));
        Assert.Equal(legacy, TankThresholds.CreateOptional(10, 20, 80, 90, 2));
        var optional = legacy with { LowLowLimit = null, LowLimit = null };
        Assert.Null(optional.LowLowLimit);
        Assert.True(double.IsNaN(optional.LowLow));
        Assert.True(double.IsNaN(optional.Low));
        Assert.Equal(legacy, optional with { LowLow = 10, Low = 20 });
        Assert.NotEqual(optional, optional with { LowLow = double.NaN });
        Assert.False(TankLevelModel.ValidThresholds(0, 100, optional with { LowLow = double.NaN }));
        Assert.Equal(legacy, legacy with { });
    }

    [Fact]
    public void ReplacingLimitsAndQualityResetsHysteresisWithoutWritingRawValue()
    {
        var limits = TankThresholds.CreateOptional(highHigh: 90, hysteresis: 2);
        var tank = new TankDisplay { Value = 90, Thresholds = limits };
        tank.Value = 89; Assert.Equal(TankLevelState.HighHigh, tank.LevelState);
        tank.Thresholds = limits with { HighHighLimit = null };
        Assert.Equal(TankLevelState.Normal, tank.LevelState);
        tank.Thresholds = limits;
        Assert.Equal(TankLevelState.Normal, tank.LevelState);
        tank.Value = 90;
        tank.Quality = SignalQuality.Uncertain;
        tank.Value = 89;
        Assert.Equal(TankLevelState.Unknown, tank.LevelState);
        Assert.True(tank.Reading.HasLevel);
        tank.Quality = SignalQuality.Good;
        Assert.Equal(TankLevelState.Normal, tank.LevelState);
        Assert.Equal(89d, tank.Value);
        tank.Quality = SignalQuality.Unavailable;
        Assert.False(tank.Reading.HasLevel);
    }

    [Fact]
    public void EmptyConfigurationKeepsRangeDiagnosticsAndNoMarks()
    {
        var tank = new TankDisplay { Thresholds = TankThresholds.CreateOptional(), Value = 110 };
        Assert.Equal(TankLevelState.AboveRange, tank.LevelState);
        Assert.Empty(TankDial.ThresholdMarks(tank.Thresholds!));
        tank.Maximum = 0;
        Assert.Equal(TankLevelState.InvalidConfiguration, tank.LevelState);
        Assert.False(tank.Reading.HasLevel);
        Assert.Null(tank.Reading.VisibleThresholds);
    }

    [Fact]
    public Task TemplateUsesSparseSnapshotAndKeepsFillIndependentOfAlarmState() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var fill = Brushes.SteelBlue;
        var tank = new TankDisplay { Width = 280, Height = 260, FillBrush = fill, Value = 85,
            Thresholds = TankThresholds.CreateOptional(high: 80, highHigh: 90, hysteresis: 2) };
        host.Children.Add(tank);
        window.UpdateLayout();
        var dial = Assert.Single(tank.GetVisualDescendants().OfType<TankDial>());
        Assert.Same(tank.Reading, dial.Reading);
        Assert.Equal(TankLevelState.High, tank.LevelState);
        Assert.Same(fill, dial.FillBrush);
        tank.Value = 95;
        Assert.Equal(TankLevelState.HighHigh, tank.LevelState);
        Assert.Same(fill, dial.FillBrush);
        tank.Thresholds = TankThresholds.CreateOptional();
        window.UpdateLayout();
        Assert.Same(tank.Reading, dial.Reading);
        Assert.Empty(TankDial.ThresholdMarks(dial.Reading!.VisibleThresholds!));
        Assert.Equal(TankLevelState.Normal, tank.LevelState);
        Assert.Equal(95d, tank.Value);
    });
}
