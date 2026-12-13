using System.Xml.Linq;
using Avalonia.Automation;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M10StateTimelinePresentationTests
{
    [Fact]
    public void DataCopiesChannelAndDefinitionArrays()
    {
        StateTimelineChannelSnapshot[] channels = [new("A", [], 20)];
        StateTimelineStateDefinition[] definitions = [new("RUN", "Running", StateTimelineTone.Green)];
        var data = new StateTimelineData(channels, definitions);
        channels[0] = new("B", [], 20);
        definitions[0] = new("RUN", "Changed", StateTimelineTone.Red);
        Assert.Equal("A", Assert.Single(data.Channels).ChannelId);
        Assert.Equal("Running", data.Describe("RUN").Label);
        Assert.Equal(StateTimelineTone.Green, data.Describe("RUN").Tone);
    }

    [Fact]
    public void DuplicateChannelIdRejected()
    {
        var channel = new StateTimelineChannelSnapshot("A", [], 20);
        Assert.Throws<ArgumentException>(() => new StateTimelineData([channel, channel]));
    }

    [Fact]
    public void DuplicateAndInvalidDefinitionsRejected()
    {
        var state = new StateTimelineStateDefinition("RUN", "Run", StateTimelineTone.Green);
        Assert.Throws<ArgumentException>(() => new StateTimelineData([], [state, state]));
        Assert.Throws<ArgumentException>(() => new StateTimelineData([], [new("RUN", "", StateTimelineTone.Green)]));
        Assert.Throws<ArgumentException>(() => new StateTimelineData([], [new("RUN", "Run", (StateTimelineTone)99)]));
    }

    [Fact]
    public void UnknownIdentifierDoesNotInferStateMeaning()
    {
        var state = StateTimelineData.Empty.Describe("FAULT");
        Assert.Equal("FAULT", state.Label);
        Assert.Equal(StateTimelineTone.Neutral, state.Tone);
    }

    [Fact]
    public void LargeOriginPreservesRelativeMicroseconds()
    {
        const long origin = 9_000_000_000_000_000_000;
        var window = new StateTimelineWindow(origin, origin + 10);
        Assert.Equal(.1, StateTimelinePresentation.Fraction(origin + 1, window), 12);
        Assert.Equal(.9, StateTimelinePresentation.Fraction(origin + 9, window), 12);
        Assert.Equal(0d, StateTimelinePresentation.Fraction(origin - 1, window));
        Assert.Equal(1d, StateTimelinePresentation.Fraction(origin + 11, window));
    }

    [Fact]
    public void FullLongRangeDoesNotOverflow()
    {
        var window = new StateTimelineWindow(long.MinValue, long.MaxValue);
        Assert.Equal(18446744073709551615m, window.DurationMicroseconds);
        Assert.Equal(.5, StateTimelinePresentation.Fraction(0, window), 12);
        var offsets = StateTimelinePresentation.TickOffsets(window, 12);
        Assert.InRange(offsets.Count, 1, 13);
        Assert.Equal(window.DurationMicroseconds, offsets[^1]);
    }

    [Theory]
    [InlineData(1L)]
    [InlineData(10L)]
    [InlineData(100_000L)]
    [InlineData(60_000_000L)]
    public void TicksAreIntegerOrderedBoundedAndEndAnchored(long duration)
    {
        var window = new StateTimelineWindow(0, duration);
        var offsets = StateTimelinePresentation.TickOffsets(window, 6);
        Assert.InRange(offsets.Count, 1, 7);
        Assert.Equal((decimal)duration, offsets[^1]);
        Assert.All(offsets, t => Assert.Equal(decimal.Truncate(t), t));
        Assert.True(offsets.Zip(offsets.Skip(1), (a, b) => a < b).All(x => x));
    }

    [Fact]
    public void AbsoluteLabelsKeepMicrosecondPrecision()
    {
        Assert.Equal("9000000000000.000001 s", StateTimelinePresentation.Seconds(9_000_000_000_000_000_001m));
        Assert.Equal("-0.000001 s", StateTimelinePresentation.Seconds(-1));
        Assert.Equal("0 s", StateTimelinePresentation.Seconds(0));
    }

    [Fact]
    public void MarkersIncludeLeftExcludeRightAndPreserveCoincidentCounts()
    {
        var channel = new StateTimelineChannelSnapshot("A", [new(-1, "A"), new(0, "A"), new(1, "B"), new(1, "C"), new(9, "D"), new(10, "A")], 10);
        var markers = StateTimelinePresentation.Markers(channel, new(0, 10), 2);
        Assert.Equal(new StateTimelineMarker[] { new(0, 3), new(1, 1) }, markers.ToArray());
        Assert.Equal(6, channel.Events.Count);
    }

    [Fact]
    public void MarkersRetainRawEventAtObservationHorizon()
    {
        var channel = new StateTimelineChannelSnapshot("A", [new(5, "RUN")], 5);
        Assert.Equal(new StateTimelineMarker(5, 1), Assert.Single(StateTimelinePresentation.Markers(channel, new(0, 10), 10)));
        Assert.All(channel.GetIntervals(0, 10), i => Assert.Null(i.StateId));
    }

    [Fact]
    public void ControlIsPassiveAndWindowChangeIsAtomic()
    {
        var control = new StateTimeline { Title = "STATUS", Data = new StateTimelineData([new("PUMP", [], 20)]) };
        Assert.False(control.Focusable);
        control.SetWindow(10, 20);
        Assert.Equal(new StateTimelineWindow(10, 20), control.Window);
        Assert.Throws<ArgumentOutOfRangeException>(() => control.SetWindow(20, 10));
        Assert.Equal(new StateTimelineWindow(10, 20), control.Window);
        Assert.Equal("STATUS", AutomationProperties.GetName(control));
        Assert.Contains("PUMP", AutomationProperties.GetHelpText(control) ?? string.Empty);
        Assert.True(control.ShowGrid);
        Assert.True(control.ShowAxes);
        Assert.True(control.ShowTransitions);
    }
    [Fact]
    public void DemoContainsThreeDeterministicTimelineExamples()
    {
        var demo = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "Assets", "DemoMainWindow.axaml"));
        var controls = demo.Descendants().Where(x => x.Name.LocalName == "StateTimeline").ToArray();
        Assert.Equal(3, controls.Length);
        Assert.Contains(controls, x => (string?)x.Attribute("Title") == "100K EVENTS / ZOOM TO RESOLVE");
        Assert.Contains(controls, x => (string?)x.Attribute("TimeLabelMode") == "AcquisitionSeconds" && (string?)x.Attribute("ShowGrid") == "False");
    }
}
