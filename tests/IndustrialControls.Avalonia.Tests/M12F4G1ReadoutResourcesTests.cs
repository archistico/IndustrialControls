using System.Globalization;
using Avalonia.Automation;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12F4G1ReadoutResourcesTests
{
    [Fact]
    public void GaugeNeutralCaptionsPreserveEnglishAndFit()
    {
        (GaugeStatus State, string Text)[] expected =
        [
            (GaugeStatus.Normal, "NORMAL"),
            (GaugeStatus.Caution, "CAUTION"),
            (GaugeStatus.Warning, "WARNING"),
            (GaugeStatus.OutOfRange, "OUT OF RANGE"),
            (GaugeStatus.Unavailable, "UNAVAILABLE")
        ];
        Assert.Equal(Enum.GetValues<GaugeStatus>().Length, expected.Length);
        foreach (var (state, text) in expected)
        {
            Assert.Equal(text, ReadoutStrings.Gauge(state, CultureInfo.InvariantCulture));
            Assert.True(StatusReadoutPresentation.Fits(text, 12));
        }
    }

    [Fact]
    public void QualityNeutralCaptionsPreserveEnglishAndFit()
    {
        (SignalQuality State, string Text)[] expected =
        [
            (SignalQuality.Good, "GOOD"),
            (SignalQuality.Uncertain, "UNCERTAIN"),
            (SignalQuality.Bad, "BAD"),
            (SignalQuality.Unavailable, "UNAVAILABLE")
        ];
        Assert.Equal(Enum.GetValues<SignalQuality>().Length, expected.Length);
        foreach (var (state, text) in expected)
        {
            Assert.Equal(text, ReadoutStrings.Quality(state, CultureInfo.InvariantCulture));
            Assert.True(StatusReadoutPresentation.Fits(text, 11));
        }
    }

    [Fact]
    public void AlarmNeutralCaptionsPreserveEnglishAndFit()
    {
        (AlarmIndicatorVisualState State, string Text)[] expected =
        [
            (AlarmIndicatorVisualState.NewAlarm, "NEW ALARM"),
            (AlarmIndicatorVisualState.AcknowledgedActive, "ACK / ACTIVE"),
            (AlarmIndicatorVisualState.ReturnedUnacknowledged, "RETURNED / ACK"),
            (AlarmIndicatorVisualState.ReadyToReset, "READY TO RESET"),
            (AlarmIndicatorVisualState.Disabled, "UNAVAILABLE"),
            (AlarmIndicatorVisualState.Clear, "CLEAR")
        ];
        Assert.Equal(Enum.GetValues<AlarmIndicatorVisualState>().Length, expected.Length);
        foreach (var (state, text) in expected)
        {
            Assert.Equal(text, ReadoutStrings.Alarm(state, CultureInfo.InvariantCulture));
            Assert.True(StatusReadoutPresentation.Fits(text, 14));
        }
    }

    [Fact]
    public void LevelNeutralCaptionsPreserveEnglishAndFit()
    {
        (LevelMeterStatus State, string Text)[] expected =
        [
            (LevelMeterStatus.Normal, "NORMAL"),
            (LevelMeterStatus.Warning, "WARNING"),
            (LevelMeterStatus.Overload, "OVERLOAD"),
            (LevelMeterStatus.AboveRange, "OVER RANGE"),
            (LevelMeterStatus.BelowRange, "UNDER RANGE"),
            (LevelMeterStatus.InvalidScale, "INVALID SCALE"),
            (LevelMeterStatus.Unavailable, "NO DATA")
        ];
        Assert.Equal(Enum.GetValues<LevelMeterStatus>().Length, expected.Length);
        foreach (var (state, text) in expected)
        {
            Assert.Equal(text, ReadoutStrings.Level(state, CultureInfo.InvariantCulture));
            Assert.True(StatusReadoutPresentation.Fits(text, 13));
        }
    }

    [Theory]
    [InlineData("it-IT")]
    [InlineData("fr-FR")]
    [InlineData("ja-JP")]
    public void UnshippedCulturesFallBackToEnglish(string name)
    {
        var culture = CultureInfo.GetCultureInfo(name);
        Assert.Equal("OUT OF RANGE", ReadoutStrings.Gauge(GaugeStatus.OutOfRange, culture));
        Assert.Equal("UNCERTAIN", ReadoutStrings.Quality(SignalQuality.Uncertain, culture));
        Assert.Equal("RETURNED / ACK", ReadoutStrings.Alarm(AlarmIndicatorVisualState.ReturnedUnacknowledged, culture));
        Assert.Equal("NO DATA", ReadoutStrings.Level(LevelMeterStatus.Unavailable, culture));
    }

    [Fact]
    public void UnknownEnumValuesPreserveLegacyFallbacks()
    {
        Assert.Equal("UNAVAILABLE", ReadoutStrings.Gauge((GaugeStatus)999));
        Assert.Equal("UNAVAILABLE", ReadoutStrings.Quality((SignalQuality)999));
        Assert.Equal("CLEAR", ReadoutStrings.Alarm((AlarmIndicatorVisualState)999));
        Assert.Equal("NO DATA", ReadoutStrings.Level((LevelMeterStatus)999));
    }

    [Fact]
    public void NeutralResourceIsEmbeddedInTheLibrary() => Assert.Contains(
        "IndustrialControls.Avalonia.Resources.ReadoutStrings.resources",
        typeof(ReadoutStrings).Assembly.GetManifestResourceNames());

    [Fact]
    public void ReturnedCaptionDoesNotMeanAcknowledged()
    {
        var state = AlarmStateMachine.VisualState(true, false, true, false);
        Assert.Equal(AlarmIndicatorVisualState.ReturnedUnacknowledged, state);
        Assert.True(AlarmStateMachine.CanAcknowledge(false, true, false));
        Assert.False(AlarmStateMachine.CanReset(false, true, false));
        Assert.Equal("RETURNED / ACK", ReadoutStrings.Alarm(state));
        Assert.Equal("Process condition returned to normal; acknowledgement still required.",
            ReadoutStrings.AlarmDescription(state, CultureInfo.InvariantCulture));
        Assert.Equal("", ReadoutStrings.AlarmDescription(AlarmIndicatorVisualState.AcknowledgedActive));
    }
    [Fact]
    public Task BothAlarmAdaptersExposePendingAckWithoutChangingVisibleCaption() => InWindow((_, host) =>
    {
        var legacy = new AlarmAnnunciator { IsLatched = true, Text = "LEGACY" };
        var backlit = new BacklitAlarmIndicator { IsLatched = true, Text = "BACKLIT" };
        host.Children.Add(legacy);
        host.Children.Add(backlit);
        legacy.Activate(); backlit.Activate();
        legacy.Clear(); backlit.ClearCondition();
        const string explanation = "acknowledgement still required";
        Assert.Equal("RETURNED / ACK", legacy.StateText);
        Assert.Equal(legacy.StateText, backlit.StateText);
        Assert.Contains(explanation, AutomationProperties.GetHelpText(legacy) ?? "");
        Assert.Contains(explanation, AutomationProperties.GetHelpText(backlit) ?? "");
        legacy.Acknowledge(); backlit.Acknowledge();
        Assert.Equal("READY TO RESET", legacy.StateText);
        Assert.Equal(legacy.StateText, backlit.StateText);
        Assert.DoesNotContain(explanation, AutomationProperties.GetHelpText(legacy) ?? "");
        Assert.DoesNotContain(explanation, AutomationProperties.GetHelpText(backlit) ?? "");
    });
}
