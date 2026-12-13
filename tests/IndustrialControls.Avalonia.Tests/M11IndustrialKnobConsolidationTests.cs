using System.Xml.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M11IndustrialKnobConsolidationTests
{
    [Fact]
    public void CaptureTargetContainsAllSixExamples()
    {
        var demo = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "Assets", "DemoMainWindow.axaml"));
        XNamespace controls = "using:IndustrialControls.Avalonia.Controls";
        var panel = Assert.Single(demo.Descendants(controls + "IndustrialPanel"),
            e => (string?)e.Attribute("Tag") == "IndustrialKnob");
        Assert.Equal(6, panel.Descendants(controls + "IndustrialKnob").Count());
        Assert.DoesNotContain(panel.Descendants(), e => e.Attribute("Tag") is not null);
    }

    [Fact]
    public Task FeedbackOnlyReadoutRemainsSeparateFromDial() => InWindow((window, host) =>
    {
        window.Width = 500; window.Height = 800;
        window.Styles.Add(new IndustrialControlsTheme());
        var knob = new IndustrialKnob { Width = 260, ShowDisplay = false, ShowFeedback = true, FeedbackValue = 0 };
        host.Children.Add(knob);
        window.UpdateLayout();
        var dial = Assert.Single(knob.GetVisualDescendants().OfType<IndustrialKnobDial>());
        var sp = Assert.Single(knob.GetVisualDescendants().OfType<Border>(), b => b.Name == "PART_Readout");
        var pv = Assert.Single(knob.GetVisualDescendants().OfType<Border>(), b => b.Name == "PART_FeedbackReadout");
        Assert.False(sp.IsVisible);
        Assert.True(pv.IsVisible);
        Assert.Equal("0.0", knob.FeedbackNumber);
        var dialOrigin = dial.TranslatePoint(new Point(), knob)!.Value;
        var pvOrigin = pv.TranslatePoint(new Point(), knob)!.Value;
        Assert.True(pvOrigin.Y > dialOrigin.Y + dial.Bounds.Height);
        Assert.Equal(dialOrigin.X + dial.Bounds.Width / 2, pvOrigin.X + pv.Bounds.Width / 2, 1);
    });

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public Task FeedbackDuringPointerGestureDoesNotBypassInterlock(bool interlock) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var knob = new IndustrialKnob { Width = 280, Value = 50, IsCommandEnabled = true, RequireSet = true, ShowFeedback = true, FeedbackValue = 20 };
        host.Children.Add(knob);
        var (start, middle, end) = M11IndustrialKnobInputTests.PreparePointerGesture(window, knob);
        var requests = new List<KnobValueRequestedEventArgs>();
        knob.ValueRequested += (_, request) => requests.Add(request);
        var pointer = M11IndustrialKnobInputTests.PressAndAssertCapture(window, knob, start);
        Assert.Null(knob.PreviewValue);
        window.MouseMove(middle, RawInputModifiers.LeftMouseButton);
        Assert.NotNull(knob.PreviewValue);
        Assert.InRange(knob.PreviewValue!.Value, 66.1, 67.2);
        var beforeFeedback = knob.PreviewValue;
        var originalFrame = knob.Presentation;
        knob.FeedbackValue = 35;
        Assert.Same(originalFrame, knob.Presentation);
        Assert.Equal(beforeFeedback, knob.PreviewValue);
        Assert.Same(knob, pointer.Captured);
        if (interlock)
        {
            knob.IsInterlocked = true;
            Assert.Null(knob.PreviewValue);
            Assert.Null(pointer.Captured);
        }
        window.MouseUp(end, MouseButton.Left, RawInputModifiers.None);
        Assert.Equal(50, knob.Value);
        Assert.Equal("35.0", knob.FeedbackNumber);
        Assert.Empty(requests);
        if (interlock)
        {
            Assert.Null(knob.PreviewValue);
            knob.IsInterlocked = false;
            Assert.False(knob.TryConfirm());
        }
        else
        {
            Assert.NotNull(knob.PreviewValue);
            Assert.InRange(knob.PreviewValue!.Value, 82.8, 83.9);
            Assert.True(knob.TryConfirm());
            Assert.Single(requests);
        }
    }, width: 500, height: 850);
}
