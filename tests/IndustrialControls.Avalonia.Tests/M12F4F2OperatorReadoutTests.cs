using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12F4F2OperatorReadoutTests
{
    [Theory]
    [InlineData("PV —", "----")]
    [InlineData("PV 0.0 %", "0.0 %")]
    [InlineData("PV -25.50 kg/s", "-25.50 kg/s")]
    [InlineData("PV 115.0 %", "115.0 %")]
    [InlineData("", "")]
    [InlineData("unexpected", "Err")]
    public void FeedbackAdapterRemovesOnlyFixedLegend(string input, string expected) =>
        Assert.Equal(expected, OperatorReadoutPresentation.FeedbackNumber(input));

    [Theory]
    [InlineData(230, 1)]
    [InlineData(230, 8)]
    [InlineData(300, 1)]
    [InlineData(300, 8)]
    public Task RotaryNumberPreservesAngleAndHostValue(double width, int decimals) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var knob = new RotaryKnob { Title = "GENERATOR LOAD", Width = width, Height = 315,
            Minimum = -100, Maximum = 100, Value = -25, Unit = "MWe", DecimalPlaces = decimals };
        host.Children.Add(knob); window.UpdateLayout();
        var number = Part<SevenSegmentDial>(knob, "PART_RotaryReadout");
        var dial = Assert.Single(knob.GetVisualDescendants().OfType<RotaryKnobDial>());
        var bounds = number.Bounds;
        Assert.True(number.IsGaugeReadout);
        foreach (var value in new[] { -25d, 0d, 100d })
        {
            knob.Value = value; window.UpdateLayout();
            Assert.Equal(knob.FormattedValue, number.Text);
            Assert.Equal(SevenSegmentState.Numeric, number.Frame().State);
            Assert.Equal("MWe", number.Frame().Unit);
            Assert.Equal(bounds, number.Bounds);
            Assert.Equal(knob.IndicatorAngle, dial.IndicatorAngle);
        }
        knob.Maximum = -100; window.UpdateLayout();
        Assert.Equal("—", knob.FormattedValue);
        Assert.Equal("Err", number.Text);
        Assert.Equal(SevenSegmentState.Invalid, number.Frame().State);
        Assert.Equal("MWe", number.Frame().Unit);
        knob.Maximum = 100; window.UpdateLayout();
        Assert.Equal(100d, knob.Value);
        Assert.Equal(SevenSegmentState.Numeric, number.Frame().State);
        AssertOrdered(knob, dial, Part<Border>(knob, "PART_RotaryReadoutWindow"));
    }, width: 600, height: 500);

    [Theory]
    [InlineData(Orientation.Horizontal, false, 1)]
    [InlineData(Orientation.Horizontal, true, 8)]
    [InlineData(Orientation.Vertical, false, 1)]
    [InlineData(Orientation.Vertical, true, 8)]
    public Task SliderSetpointAndFeedbackRemainIndependent(Orientation orientation, bool reversed, int decimals) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var slider = new IndustrialSlider { Title = "VALVE DEMAND", Width = orientation == Orientation.Vertical ? 160 : 300,
            Orientation = orientation, IsDirectionReversed = reversed, Value = 72, ShowFeedback = true, Unit = "%", DecimalPlaces = decimals,
            FeedbackValue = 43, DeviationThreshold = 10, DeferOperatorCommit = true };
        host.Children.Add(slider); window.UpdateLayout();
        var sp = Part<SevenSegmentDial>(slider, "PART_SliderSetpoint");
        var pv = Part<SevenSegmentDial>(slider, "PART_SliderFeedback");
        var track = Part<Track>(slider, "PART_Track");
        var initial = (sp.Bounds, pv.Bounds);
        Assert.True(sp.IsGaugeReadout && pv.IsGaugeReadout);
        foreach (var (value, quality, state) in new (double?, SignalQuality, SevenSegmentState)[]
        {
            (0, SignalQuality.Good, SevenSegmentState.Numeric),
            (115, SignalQuality.Good, SevenSegmentState.Numeric),
            (35, SignalQuality.Uncertain, SevenSegmentState.Numeric),
            (35, SignalQuality.Bad, SevenSegmentState.Placeholder),
            (null, SignalQuality.Good, SevenSegmentState.Placeholder),
            (1e20, SignalQuality.Good, SevenSegmentState.Overflow)
        })
        {
            slider.FeedbackValue = value; slider.FeedbackQuality = quality; window.UpdateLayout();
            Assert.Equal(72d, slider.Value);
            Assert.Equal(slider.FormattedValue, sp.Text);
            Assert.Equal(OperatorReadoutPresentation.FeedbackNumber(slider.FeedbackText), pv.Text);
            Assert.Equal(state, pv.Frame().State);
            Assert.Equal("%", sp.Frame().Unit);
            Assert.Equal("%", pv.Frame().Unit);
            Assert.Equal(initial, (sp.Bounds, pv.Bounds));
            Assert.Equal(orientation, track.Orientation);
            Assert.Equal(reversed, track.IsDirectionReversed);
        }
        AssertOrdered(slider, Part<TextBlock>(slider, "PART_SliderTitle"), Part<Border>(slider, "PART_SliderSetpointWindow"),
            Part<Border>(slider, "SliderTrackFrame"), Part<Border>(slider, "PART_SliderFeedbackWindow"));
    }, width: 700, height: 600);

    [Fact]
    public Task HiddenFeedbackRemainsOptIn() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var slider = new IndustrialSlider { Value = 30, FeedbackValue = 70, Unit = "%" };
        host.Children.Add(slider); window.UpdateLayout();
        var group = Part<StackPanel>(slider, "PART_SliderFeedbackGroup");
        Assert.False(group.IsVisible);
        slider.ShowFeedback = true; window.UpdateLayout();
        Assert.True(group.IsVisible);
        Assert.Equal("70.0 %", Part<SevenSegmentDial>(slider, "PART_SliderFeedback").Text);
        slider.ShowFeedback = false; window.UpdateLayout();
        Assert.False(group.IsVisible);
        Assert.Equal(30d, slider.Value);
        Assert.Equal(70d, slider.FeedbackValue);
    }, width: 600, height: 500);

    [Fact]
    public Task ManagedCommitUpdatesOnlySetpointAndInterlockBlocksCommit() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var slider = new IndustrialSlider { Value = 30, FeedbackValue = 70, ShowFeedback = true, Unit = "%",
            DeferOperatorCommit = true, OperatorMinimum = 20, OperatorMaximum = 80 };
        host.Children.Add(slider); window.UpdateLayout();
        var sp = Part<SevenSegmentDial>(slider, "PART_SliderSetpoint");
        var pv = Part<SevenSegmentDial>(slider, "PART_SliderFeedback");
        var before = pv.Text;
        Assert.True(slider.TryCommitOperatorValue(50)); window.UpdateLayout();
        Assert.Equal("50.0 %", sp.Text);
        Assert.Equal(before, pv.Text);
        slider.IsInterlocked = true; window.UpdateLayout();
        Assert.False(slider.TryCommitOperatorValue(60));
        Assert.Equal("50.0 %", sp.Text);
        Assert.Equal(before, pv.Text);
    }, width: 600, height: 500);

    private static T Part<T>(Control owner, string name) where T : Control =>
        Assert.Single(owner.GetVisualDescendants().OfType<T>(), c => c.Name == name);

    private static void AssertOrdered(Control owner, params Control[] parts)
    {
        double previousBottom = 0;
        foreach (var part in parts)
        {
            var r = new Rect(part.TranslatePoint(default, owner)!.Value, part.Bounds.Size);
            Assert.True(r.Width > 0 && r.Height > 0);
            Assert.True(r.Top >= previousBottom - .5 && r.Left >= -.5 && r.Right <= owner.Bounds.Width + .5 && r.Bottom <= owner.Bounds.Height + .5);
            previousBottom = r.Bottom;
        }
    }
}
