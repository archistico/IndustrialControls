using System.Globalization;
using Avalonia.Controls;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12F4G2AVesselResourcesTests
{
    [Fact]
    public void TankCaptionsMatchEveryLegacyState()
    {
        (TankLevelState State, string Text)[] expected =
        [
            (TankLevelState.Unknown, "UNKNOWN"), (TankLevelState.Normal, "NORMAL"),
            (TankLevelState.LowLow, "LL — LOW LOW"), (TankLevelState.Low, "L — LOW"),
            (TankLevelState.High, "H — HIGH"), (TankLevelState.HighHigh, "HH — HIGH HIGH"),
            (TankLevelState.BelowRange, "BELOW RANGE"), (TankLevelState.AboveRange, "ABOVE RANGE"),
            (TankLevelState.InvalidConfiguration, "INVALID CONFIG")
        ];
        Assert.Equal(Enum.GetValues<TankLevelState>().Length, expected.Length);
        foreach (var (state, text) in expected)
        {
            Assert.Equal(text, ReadoutStrings.Tank(state, CultureInfo.InvariantCulture));
            Assert.Equal(text, ReadoutStrings.Tank(state, CultureInfo.GetCultureInfo("it-IT")));
            Assert.True(StatusReadoutPresentation.Fits(text, 14));
        }
    }

    [Fact]
    public void ValveDiscreteStateAndQualityRemainIndependent()
    {
        foreach (var state in Enum.GetValues<ValveState>())
        foreach (var quality in Enum.GetValues<SignalQuality>())
        {
            var reading = ValveIndicatorModel.Evaluate(state, quality, 42, SignalQuality.Good, false, 1);
            var expected = quality is SignalQuality.Good or SignalQuality.Uncertain ? state.ToString().ToUpperInvariant() : "UNKNOWN";
            Assert.Equal(expected, ReadoutStrings.Valve(reading.DisplayState, CultureInfo.InvariantCulture));
            Assert.True(StatusReadoutPresentation.Fits(expected, 7));
            Assert.Equal("POSITION", ReadoutStrings.ValveCompactPosition(reading));
        }
    }

    [Theory]
    [InlineData(100, SignalQuality.Good, "POSITION", "POSITION")]
    [InlineData(42, SignalQuality.Good, "ENDPOINT MISMATCH", "MISMATCH")]
    [InlineData(42, SignalQuality.Uncertain, "UNCERTAIN POSITION", "UNCERTAIN")]
    [InlineData(-1, SignalQuality.Good, "BELOW RANGE", "BELOW RANGE")]
    [InlineData(101, SignalQuality.Good, "ABOVE RANGE", "ABOVE RANGE")]
    [InlineData(-1, SignalQuality.Uncertain, "BELOW RANGE / UNCERTAIN", "LOW / UNC")]
    [InlineData(101, SignalQuality.Uncertain, "ABOVE RANGE / UNCERTAIN", "HIGH / UNC")]
    [InlineData(42, SignalQuality.Bad, "NO POSITION / BAD", "BAD")]
    [InlineData(42, SignalQuality.Unavailable, "NO POSITION / UNAVAILABLE", "UNAVAILABLE")]
    [InlineData(double.NaN, SignalQuality.Uncertain, "NO POSITION / UNCERTAIN", "NO POSITION")]
    [InlineData(double.NaN, SignalQuality.Good, "NO POSITION", "NO POSITION")]
    public Task ValveCompactCaptionComesFromReading(double position, SignalQuality quality, string full, string compact) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var valve = new ValveIndicator { Width = 320, Height = 260, State = ValveState.Open, StateQuality = SignalQuality.Bad,
            CheckEndPositions = true, Position = 100 };
        host.Children.Add(valve); window.UpdateLayout();
        // Endpoint mismatch requires good discrete quality; keep the two channels independent.
        valve.StateQuality = SignalQuality.Good;
        valve.Position = position; valve.PositionQuality = quality;
        window.UpdateLayout();
        Assert.Equal(full, valve.PositionStatusText);
        Assert.Equal(compact, ReadoutStrings.ValveCompactPosition(valve.Reading));
        var dial = Assert.Single(valve.GetVisualDescendants().OfType<LedMatrixDial>(), d => d.Name == "PART_ValvePositionPrimary");
        Assert.Equal(compact, dial.Text);
        Assert.True(dial.IsEffectivelyVisible);
        Assert.True(StatusReadoutPresentation.Fits(compact, 12));
    }, width: 500, height: 500);
}
