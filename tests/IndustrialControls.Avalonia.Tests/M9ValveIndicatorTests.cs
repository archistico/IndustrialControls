using Avalonia;
using Avalonia.Automation;
using Avalonia.Layout;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M9ValveIndicatorTests
{
    [Fact]
    public void DefaultIsPassiveAndUnknown()
    {
        var valve = new ValveIndicator();
        Assert.False(valve.Focusable);
        Assert.Equal(ValveState.Unknown, valve.Reading.DisplayState);
        Assert.False(valve.Reading.HasPosition);
        Assert.Equal("-- %", valve.PositionText);
    }

    [Theory]
    [InlineData(ValveState.Unknown)]
    [InlineData(ValveState.Closed)]
    [InlineData(ValveState.Open)]
    [InlineData(ValveState.Transit)]
    [InlineData(ValveState.Fault)]
    public void PositionNeverChangesDiscreteState(ValveState state)
    {
        var valve = new ValveIndicator { State = state, Position = 42 };
        Assert.Equal(state, valve.Reading.DisplayState);
        Assert.Equal(.42, valve.Reading.NormalizedPosition, 10);
        valve.Position = 0;
        Assert.Equal(state, valve.State);
        valve.Position = 100;
        Assert.Equal(state, valve.Reading.DisplayState);
        Assert.False(valve.Reading.EndpointMismatch);
    }

    [Theory]
    [InlineData(-5, 0, ValvePositionStatus.BelowRange)]
    [InlineData(0, 0, ValvePositionStatus.Valid)]
    [InlineData(42, .42, ValvePositionStatus.Valid)]
    [InlineData(100, 1, ValvePositionStatus.Valid)]
    [InlineData(112, 1, ValvePositionStatus.AboveRange)]
    public void RawFeedbackRemainsUnclamped(double position, double fraction, ValvePositionStatus status)
    {
        var valve = new ValveIndicator { Position = position };
        Assert.Equal(position, valve.Position);
        Assert.Equal(position, valve.Reading.Position);
        Assert.Equal(fraction, valve.Reading.NormalizedPosition, 10);
        Assert.Equal(status, valve.Reading.PositionStatus);
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void NonFiniteFeedbackIsNotZero(double position)
    {
        var valve = new ValveIndicator { State = ValveState.Open, Position = position };
        Assert.False(valve.Reading.HasPosition);
        Assert.Equal("-- %", valve.PositionText);
        Assert.Equal(ValveState.Open, valve.Reading.DisplayState);
    }

    [Theory]
    [InlineData(SignalQuality.Good, ValveState.Open)]
    [InlineData(SignalQuality.Uncertain, ValveState.Open)]
    [InlineData(SignalQuality.Bad, ValveState.Unknown)]
    [InlineData(SignalQuality.Unavailable, ValveState.Unknown)]
    public void StateQualityDoesNotSuppressPosition(SignalQuality quality, ValveState displayed)
    {
        var valve = new ValveIndicator { State = ValveState.Open, StateQuality = quality, Position = 42 };
        Assert.Equal(ValveState.Open, valve.State);
        Assert.Equal(displayed, valve.Reading.DisplayState);
        Assert.True(valve.Reading.HasPosition);
        Assert.Equal("42.0 %", valve.PositionText);
        if (quality != SignalQuality.Good) Assert.Contains(quality.ToString().ToUpperInvariant(), valve.StatusText);
    }

    [Theory]
    [InlineData(SignalQuality.Good, true, ValvePositionStatus.Valid)]
    [InlineData(SignalQuality.Uncertain, true, ValvePositionStatus.Uncertain)]
    [InlineData(SignalQuality.Bad, false, ValvePositionStatus.Unavailable)]
    [InlineData(SignalQuality.Unavailable, false, ValvePositionStatus.Unavailable)]
    public void PositionQualityDoesNotSuppressDiscreteState(SignalQuality quality, bool hasPosition, ValvePositionStatus status)
    {
        var valve = new ValveIndicator { State = ValveState.Fault, Position = 42, PositionQuality = quality };
        Assert.Equal(ValveState.Fault, valve.Reading.DisplayState);
        Assert.Equal(hasPosition, valve.Reading.HasPosition);
        Assert.Equal(status, valve.Reading.PositionStatus);
    }

    [Theory]
    [InlineData(ValveState.Closed, 1, false)]
    [InlineData(ValveState.Closed, 1.01, true)]
    [InlineData(ValveState.Open, 99, false)]
    [InlineData(ValveState.Open, 98.99, true)]
    [InlineData(ValveState.Open, 112, false)]
    [InlineData(ValveState.Closed, -1, false)]
    [InlineData(ValveState.Transit, 42, false)]
    [InlineData(ValveState.Fault, 42, false)]
    [InlineData(ValveState.Unknown, 42, false)]
    public void OptionalEndpointCheckRequiresValidIndependentFeedback(ValveState state, double position, bool mismatch)
    {
        var valve = new ValveIndicator { State = state, Position = position, CheckEndPositions = true };
        Assert.Equal(mismatch, valve.Reading.EndpointMismatch);
        Assert.Equal(state, valve.State);
        valve.PositionQuality = SignalQuality.Uncertain;
        Assert.False(valve.Reading.EndpointMismatch);
        valve.PositionQuality = SignalQuality.Good;
        valve.StateQuality = SignalQuality.Uncertain;
        Assert.False(valve.Reading.EndpointMismatch);
    }

    [Fact]
    public void EndpointCheckAndToleranceAreReactive()
    {
        var valve = new ValveIndicator { State = ValveState.Open, Position = 95 };
        Assert.False(valve.Reading.EndpointMismatch);
        valve.CheckEndPositions = true;
        Assert.True(valve.Reading.EndpointMismatch);
        Assert.Equal("ENDPOINT MISMATCH", valve.PositionStatusText);
        valve.EndpointTolerance = 5;
        Assert.False(valve.Reading.EndpointMismatch);
        valve.DecimalPlaces = 2;
        Assert.Equal("95.00 %", valve.PositionText);
    }

    [Theory]
    [InlineData(ValveKind.Gate)]
    [InlineData(ValveKind.Ball)]
    [InlineData(ValveKind.Butterfly)]
    [InlineData(ValveKind.Control)]
    public void AppearanceDoesNotChangeFeedback(ValveKind kind)
    {
        var valve = new ValveIndicator { State = ValveState.Transit, Position = 42 };
        var snapshot = valve.Reading;
        valve.Kind = kind;
        valve.Orientation = Orientation.Vertical;
        valve.ShowPipes = false;
        valve.ShowActuator = false;
        valve.ShowPosition = false;
        Assert.Equal(snapshot, valve.Reading);
        Assert.DoesNotContain("42", AutomationProperties.GetHelpText(valve) ?? "");
    }

    [Fact]
    public void RotationPreservesBodyCenterAndPipeAxis()
    {
        Assert.Equal(new Point(90, 60), ValveIndicatorModel.Orient(new Point(90, 60), Orientation.Horizontal));
        Assert.Equal(new Point(60, 90), ValveIndicatorModel.Orient(new Point(90, 60), Orientation.Vertical));
        Assert.Equal(new Point(60, 10), ValveIndicatorModel.Orient(new Point(10, 60), Orientation.Vertical));
        Assert.Equal(new Point(60, 170), ValveIndicatorModel.Orient(new Point(170, 60), Orientation.Vertical));
    }

    [Fact]
    public void TemplateAndDemoContainPassiveIndicatorAndMatrix()
    {
        var theme = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Assets", "Industrial90.axaml"));
        var demo = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Assets", "DemoMainWindow.axaml"));
        Assert.Contains("controls:ValveIndicator", theme);
        Assert.Contains("<controls:ValveDial", theme);
        foreach (var kind in Enum.GetNames<ValveKind>()) Assert.Contains($"Kind=\"{kind}\"", demo);
        foreach (var state in Enum.GetNames<ValveState>()) Assert.Contains($"State=\"{state}\"", demo);
        Assert.Contains("CheckEndPositions=\"True\"", demo);
        Assert.Contains("Orientation=\"Vertical\"", demo);
    }
}
