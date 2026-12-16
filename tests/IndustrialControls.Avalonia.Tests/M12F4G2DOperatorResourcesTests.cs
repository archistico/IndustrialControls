using System.Globalization;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12F4G2DOperatorResourcesTests
{
    [Theory]
    [InlineData("en-US")]
    [InlineData("it-IT")]
    [InlineData("de-DE")]
    public void SliderStatusUsesTypedStateAndNeutralFallback(string cultureName)
    {
        var culture = CultureInfo.GetCultureInfo(cultureName);
        string[] labels = ["", "FEEDBACK MISSING", "FEEDBACK INVALID", "FEEDBACK UNCERTAIN", "FEEDBACK BAD", "FEEDBACK UNAVAILABLE", "PV BELOW RANGE", "PV ABOVE RANGE", "FEEDBACK GOOD", "DEVIATION", "INVALID SCALE"];
        foreach (var state in Enum.GetValues<SliderFeedbackState>())
            Assert.Equal(labels[(int)state], OperatorReadoutPresentation.SliderStatus(state, culture));
    }

    [Theory]
    [InlineData(0, SignalQuality.Good, 100, true, "0.0 PV {0}")]
    [InlineData(115, SignalQuality.Good, 100, true, "115.0 PV {0}")]
    [InlineData(-5, SignalQuality.Uncertain, 100, true, "-5.0 PV {0}")]
    [InlineData(25, SignalQuality.Bad, 100, true, "----")]
    [InlineData(25, SignalQuality.Good, 0, true, "25.0 PV {0}")]
    [InlineData(25, SignalQuality.Good, 100, false, "----")]
    public void SliderReadoutUsesRawObservation(double pv, SignalQuality quality, double maximum, bool show, string expected)
    {
        var reading = IndustrialSliderModel.Evaluate(show, 50, pv, quality, 0, maximum, 10);
        var result = OperatorReadoutPresentation.SliderFeedback(reading, 1, "PV {0}");
        Assert.Equal(expected, result.Readout);
        Assert.Equal(expected == "----" ? "PV —" : "PV " + expected, result.Text);
        Assert.Equal(pv, reading.RawValue!.Value);
    }

    [Theory]
    [InlineData(50, SignalQuality.Good, 6, false, false, "READ ONLY", "")]
    [InlineData(50, SignalQuality.Good, 6, true, false, "HOST FEEDBACK", "")]
    [InlineData(50, SignalQuality.Good, 6, false, true, "PV / GOOD", "")]
    [InlineData(120, SignalQuality.Good, 6, true, false, "OUT OF SCALE", "")]
    [InlineData(120, SignalQuality.Uncertain, 6, true, false, "UNCERTAIN / OUT OF SCALE / READ ONLY", "")]
    [InlineData(120, SignalQuality.Uncertain, 2, false, true, "PV / UNCERTAIN / OUT OF SCALE / OVERFLOW", "OVERFLOW")]
    [InlineData(50, SignalQuality.Bad, 6, true, false, "BAD QUALITY / READ ONLY", "BAD DATA")]
    [InlineData(50, SignalQuality.Unavailable, 6, false, true, "PV / INVALID VALUE", "NO DATA")]
    public void KnobContextsDoNotInterpretCaptionText(double value, SignalQuality quality, int digits, bool command, bool feedback, string status, string diagnostic)
    {
        var frame = IndustrialKnobPresentation.Create(0, 100, value, null, -135, 270, true, quality);
        var result = frame.Format(value, 1, digits, command, feedback);
        Assert.Equal(status, result.Status);
        Assert.Equal(diagnostic, result.Diagnostic);
        Assert.Equal(diagnostic.Length == 0 ? value.ToString("F1", CultureInfo.InvariantCulture) : "", result.Number);
    }

    [Theory]
    [InlineData(-1, SignalQuality.Good, 4, 1, CounterDisplayState.Negative, "NEGATIVE")]
    [InlineData(1000, SignalQuality.Good, 4, 1, CounterDisplayState.Overflow, "OVERFLOW")]
    [InlineData(1.25, SignalQuality.Good, 4, 1, CounterDisplayState.Precision, "PRECISION")]
    [InlineData(1, SignalQuality.Bad, 4, 1, CounterDisplayState.InvalidQuality, "BAD QUALITY")]
    [InlineData(1, SignalQuality.Unavailable, 4, 1, CounterDisplayState.Unavailable, "NO DATA")]
    [InlineData(1, SignalQuality.Good, 1, 1, CounterDisplayState.InvalidConfiguration, "CONFIG ERROR")]
    public void CounterDiagnosticsKeepTypedPriority(double value, SignalQuality quality, int digits, int places, CounterDisplayState state, string expected)
    {
        var frame = CounterDisplayModel.Format(new((decimal)value, quality), digits, places, true);
        Assert.Equal(state, frame.State);
        Assert.Equal(expected, frame.Text);
    }

    [Fact]
    public void HostCaptionsAndReasonsAreNeverInterpretedAsStatusCodes()
    {
        const string host = "READ ONLY / Ω {0}";
        var state = IndustrialBistableSwitchBehavior.Evaluate(true, host, "OFF", true, host);
        Assert.True(state.IsOn);
        Assert.Equal(host, state.StateText);
        Assert.Equal("INTERLOCK — " + host, state.StatusText);
        var exact = CounterDisplayModel.Format(new(9007199254740993m), 16, 0, false);
        Assert.Equal(CounterDisplayState.Numeric, exact.State);
        Assert.Equal("9007199254740993", exact.Text);
    }
}
