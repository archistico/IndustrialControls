using Avalonia;
using Avalonia.Media;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M9TankDisplayTests
{
    private static readonly TankThresholds Limits = new(10, 20, 80, 90, 2);

    [Theory]
    [InlineData(50, "#969DA1")]
    [InlineData(20, "#E3C83B")]
    [InlineData(80, "#E3C83B")]
    [InlineData(10, "#F14C4C")]
    [InlineData(90, "#F14C4C")]
    [InlineData(-1, "#F14C4C")]
    [InlineData(101, "#F14C4C")]
    public void RimTracksLevelState(double value, string expected)
    {
        var tank = new TankDisplay { Thresholds = Limits, Value = value };
        var brush = Assert.IsAssignableFrom<ISolidColorBrush>(TankDial.RimFor(tank.LevelState).Brush);
        Assert.Equal(Color.Parse(expected), brush.Color);
    }

    [Fact]
    public void StartsUnknownRatherThanEmpty()
    {
        var tank = new TankDisplay();
        Assert.Equal(TankLevelState.Unknown, tank.LevelState);
        Assert.False(tank.Reading.HasLevel);
        Assert.True(double.IsNaN(tank.Value));
        Assert.StartsWith("--", tank.FormattedValue);
    }

    [Theory]
    [InlineData(-5, 0, TankLevelState.BelowRange)]
    [InlineData(0, 0, TankLevelState.LowLow)]
    [InlineData(10, .1, TankLevelState.LowLow)]
    [InlineData(20, .2, TankLevelState.Low)]
    [InlineData(50, .5, TankLevelState.Normal)]
    [InlineData(80, .8, TankLevelState.High)]
    [InlineData(90, .9, TankLevelState.HighHigh)]
    [InlineData(100, 1, TankLevelState.HighHigh)]
    [InlineData(110, 1, TankLevelState.AboveRange)]
    public void ScaleAndAlarmStateAreIndependent(double value, double normalized, TankLevelState state)
    {
        var tank = new TankDisplay { Thresholds = Limits, Value = value };
        Assert.Equal(value, tank.Value);
        Assert.Equal(normalized, tank.NormalizedLevel, 10);
        Assert.Equal(state, tank.LevelState);
    }

    [Fact]
    public void BothHighThresholdsUseIndependentHysteresis()
    {
        var tank = new TankDisplay { Thresholds = Limits, Value = 90 };
        tank.Value = 89; Assert.Equal(TankLevelState.HighHigh, tank.LevelState);
        tank.Value = 88; Assert.Equal(TankLevelState.High, tank.LevelState);
        tank.Value = 79; Assert.Equal(TankLevelState.High, tank.LevelState);
        tank.Value = 78; Assert.Equal(TankLevelState.Normal, tank.LevelState);
        tank.Value = 79; Assert.Equal(TankLevelState.Normal, tank.LevelState);
        tank.Value = 80; Assert.Equal(TankLevelState.High, tank.LevelState);
    }

    [Fact]
    public void BothLowThresholdsUseIndependentHysteresis()
    {
        var tank = new TankDisplay { Thresholds = Limits, Value = 10 };
        tank.Value = 11; Assert.Equal(TankLevelState.LowLow, tank.LevelState);
        tank.Value = 12; Assert.Equal(TankLevelState.Low, tank.LevelState);
        tank.Value = 21; Assert.Equal(TankLevelState.Low, tank.LevelState);
        tank.Value = 22; Assert.Equal(TankLevelState.Normal, tank.LevelState);
        tank.Value = 21; Assert.Equal(TankLevelState.Normal, tank.LevelState);
        tank.Value = 20; Assert.Equal(TankLevelState.Low, tank.LevelState);
    }

    [Fact]
    public void ZeroHysteresisRetainsEqualityAndClearsImmediatelyPastIt()
    {
        var tank = new TankDisplay { Thresholds = Limits with { Hysteresis = 0 }, Value = 90 };
        Assert.Equal(TankLevelState.HighHigh, tank.LevelState);
        tank.Value = 89.99; Assert.Equal(TankLevelState.High, tank.LevelState);
        tank.Value = 79.99; Assert.Equal(TankLevelState.Normal, tank.LevelState);
        tank.Value = 20; Assert.Equal(TankLevelState.Low, tank.LevelState);
        tank.Value = 20.01; Assert.Equal(TankLevelState.Normal, tank.LevelState);
    }

    [Theory]
    [InlineData(SignalQuality.Uncertain, true)]
    [InlineData(SignalQuality.Bad, false)]
    [InlineData(SignalQuality.Unavailable, false)]
    public void QualitySuppressesThresholdEvaluationAndResetsHysteresis(SignalQuality quality, bool hasLevel)
    {
        var tank = new TankDisplay { Thresholds = Limits, Value = 90 };
        tank.Quality = quality;
        tank.Value = 89;
        Assert.Equal(TankLevelState.Unknown, tank.LevelState);
        Assert.Equal(hasLevel, tank.Reading.HasLevel);
        Assert.Contains(quality.ToString().ToUpperInvariant(), tank.StatusText);
        tank.Quality = SignalQuality.Good;
        Assert.Equal(TankLevelState.High, tank.LevelState);
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void NonFiniteSamplesNeverRenderAsEmptyOrFull(double value)
    {
        var tank = new TankDisplay { Value = value, Thresholds = Limits };
        Assert.False(tank.Reading.HasLevel);
        Assert.Equal(TankLevelState.Unknown, tank.LevelState);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(100, 0)]
    [InlineData(double.NaN, 100)]
    [InlineData(0, double.PositiveInfinity)]
    [InlineData(-double.MaxValue, double.MaxValue)]
    public void InvalidRangeSuppressesLevel(double min, double max)
    {
        var tank = new TankDisplay { Minimum = min, Maximum = max, Value = 30 };
        Assert.Equal(TankLevelState.InvalidConfiguration, tank.LevelState);
        Assert.False(tank.Reading.HasLevel);
        Assert.False(tank.Reading.RangeValid);
    }

    [Theory]
    [InlineData(20, 20, 80, 90, 2)]
    [InlineData(-1, 20, 80, 90, 2)]
    [InlineData(10, 20, 80, 101, 2)]
    [InlineData(10, 20, 80, 90, -1)]
    [InlineData(10, 20, 80, 90, 6)]
    [InlineData(10, 20, double.NaN, 90, 2)]
    public void InvalidThresholdsAreNotSilentlyReordered(double ll, double l, double h, double hh, double hysteresis)
    {
        var tank = new TankDisplay { Value = 50, Thresholds = new(ll, l, h, hh, hysteresis) };
        Assert.Equal(TankLevelState.InvalidConfiguration, tank.LevelState);
        Assert.True(tank.Reading.HasLevel);
        Assert.Null(tank.Reading.VisibleThresholds);
        tank.Thresholds = Limits;
        Assert.Equal(TankLevelState.Normal, tank.LevelState);
    }

    [Fact]
    public void ReplacingThresholdConfigurationResetsPreviousState()
    {
        var tank = new TankDisplay { Thresholds = Limits, Value = 90 };
        tank.Value = 89;
        Assert.Equal(TankLevelState.HighHigh, tank.LevelState);
        tank.Thresholds = Limits with { Hysteresis = 3 };
        Assert.Equal(TankLevelState.High, tank.LevelState);
        tank.Thresholds = null;
        Assert.Equal(TankLevelState.Normal, tank.LevelState);
    }

    [Fact]
    public void EngineeringScaleAndReadoutAreIndependentOfShape()
    {
        var tank = new TankDisplay { Minimum = -20, Maximum = 60, Value = 10, Unit = "cm", DecimalPlaces = 2 };
        Assert.Equal(.375, tank.NormalizedLevel, 10);
        Assert.Equal("10.00 cm", tank.FormattedValue);
        tank.Shape = TankShape.Circle;
        tank.Material = TankMaterial.Granular;
        Assert.Equal(.375, tank.NormalizedLevel, 10);
        Assert.Equal("10.00 cm", tank.FormattedValue);
    }

    [Theory]
    [InlineData(TankShape.Circle, .35, 1)]
    [InlineData(TankShape.Circle, 3, 1)]
    [InlineData(TankShape.RoundedRectangle, .35, .35)]
    [InlineData(TankShape.RoundedRectangle, .8, .8)]
    [InlineData(TankShape.RoundedRectangle, 3, 3)]
    public void GeometryPreservesAspectRatioAndSurfaceHeight(TankShape shape, double requestedRatio, double actualRatio)
    {
        var area = new Rect(51, 10, 128, 150);
        var body = TankLevelModel.Body(area, shape, requestedRatio);
        Assert.Equal(actualRatio, body.Width / body.Height, 10);
        Assert.True(body.X >= area.X && body.Right <= area.Right + 1e-10);
        Assert.True(body.Y >= area.Y && body.Bottom <= area.Bottom + 1e-10);
        Assert.Equal(body.Bottom, TankLevelModel.SurfaceY(body, 0), 10);
        Assert.Equal(body.Center.Y, TankLevelModel.SurfaceY(body, .5), 10);
        Assert.Equal(body.Y, TankLevelModel.SurfaceY(body, 1), 10);
        Assert.Equal(Math.Min(body.Width, body.Height) * .14, TankLevelModel.CornerRadius(body, .14), 10);
    }

    [Fact]
    public void DemoAndThemeContainNewControlAndSnapshotBinding()
    {
        var theme = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Assets", "Industrial90.axaml"));
        var demo = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Assets", "DemoMainWindow.axaml"));
        Assert.Contains("controls:TankDisplay", theme);
        Assert.Contains("Reading=\"{TemplateBinding Reading}\"", theme);
        Assert.Contains("Shape=\"Circle\"", demo);
        Assert.Contains("AspectRatio=\"2.5\"", demo);
        Assert.Contains("Quality=\"Unavailable\"", demo);
    }
}
