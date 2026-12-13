using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M11IndustrialKnobInputTests
{
    private static IndustrialKnob Enabled(bool requireSet = false) => new() { Value = 50, IsCommandEnabled = true, RequireSet = requireSet };

    [Theory]
    [InlineData(63, 1, false, 75)]
    [InlineData(63, -1, false, 50)]
    [InlineData(50, 1, false, 75)]
    [InlineData(50, -1, false, 25)]
    [InlineData(0, -1, false, 0)]
    [InlineData(100, 1, false, 100)]
    [InlineData(25, 1, true, 100)]
    [InlineData(75, -1, true, 0)]
    public void DiscreteStepsTraverseActualDetents(double current, int direction, bool coarse, double expected)
        => Assert.Equal(expected, new KnobScale(0, 100, 5).Step(current, direction, 0.1, coarse));

    [Fact]
    public void ContinuousStepUsesEngineeringIncrementAndStops()
    {
        var scale = new KnobScale(-10, 10);
        Assert.Equal(2.75, scale.Step(2.5, 1, .25, false));
        Assert.Equal(-10, scale.Step(-9.9, -1, 1, false));
        Assert.Equal(10, scale.Step(9, 1, double.MaxValue, true));
    }

    [Fact]
    public void PassiveAndInvalidValuesCannotEmitRequests()
    {
        var knob = new IndustrialKnob { Value = 50 };
        int requests = 0;
        knob.ValueRequested += (_, _) => requests++;
        Assert.False(knob.TryRequestValue(70));
        knob.IsCommandEnabled = true;
        Assert.False(knob.TryRequestValue(double.NaN));
        Assert.False(knob.TryRequestValue(101));
        Assert.False(knob.TryRequestValue(50));
        knob.Value = 101;
        Assert.False(knob.TryRequestValue(70));
        knob.Value = 50;
        knob.Maximum = 0;
        Assert.False(knob.TryRequestValue(70));
        Assert.Equal(0, requests);
    }

    [Fact]
    public void ImmediateRequestDoesNotWriteAcquisition()
    {
        var knob = Enabled();
        KnobValueRequestedEventArgs? result = null;
        knob.ValueRequested += (_, request) => result = request;
        Assert.True(knob.TryRequestValue(72.5));
        Assert.NotNull(result);
        Assert.Equal(50, result!.PreviousValue);
        Assert.Equal(72.5, result.Value);
        Assert.Equal(KnobRequestOrigin.Explicit, result.Origin);
        Assert.Equal(50, knob.Value);
        Assert.Equal("50.0", knob.DisplayNumber);
        Assert.Null(knob.PreviewValue);
        Assert.Same(knob.Presentation, knob.DialPresentation);
        knob.Value = result.Value;
        Assert.Equal("72.5", knob.DisplayNumber);
    }

    [Fact]
    public void SetStagesPreviewAndEmitsExactlyOnce()
    {
        var knob = Enabled(requireSet: true);
        int requests = 0;
        knob.ValueRequested += (_, request) => { requests++; Assert.Equal(75, request.Value); };
        Assert.True(knob.TryRequestValue(75));
        Assert.Equal(75, knob.PreviewValue);
        Assert.True(knob.CanConfirm);
        Assert.Equal(0, requests);
        Assert.Equal("50.0", knob.DisplayNumber);
        Assert.Equal(.5, knob.Presentation.Fraction);
        Assert.Equal(.75, knob.DialPresentation.Fraction);
        Assert.True(knob.DialPresentation.IsPreview);
        Assert.False(knob.Presentation.IsPreview);
        Assert.True(knob.TryConfirm());
        Assert.False(knob.TryConfirm());
        Assert.Equal(1, requests);
        Assert.Null(knob.PreviewValue);
        Assert.Equal(50, knob.Value);
    }

    [Theory]
    [InlineData("value")]
    [InlineData("scale")]
    [InlineData("angle")]
    [InlineData("detents")]
    [InlineData("permission")]
    [InlineData("mode")]
    [InlineData("disabled")]
    [InlineData("cancel")]
    public void ContextChangesDiscardStagedCandidate(string change)
    {
        var knob = Enabled(requireSet: true);
        int requests = 0;
        knob.ValueRequested += (_, _) => requests++;
        Assert.True(knob.TryRequestValue(75));
        switch (change)
        {
            case "value": knob.Value = 60; break;
            case "scale": knob.Maximum = 90; break;
            case "angle": knob.Sweep = 180; break;
            case "detents": knob.DetentCount = 5; break;
            case "permission": knob.IsCommandEnabled = false; break;
            case "mode": knob.RequireSet = false; break;
            case "disabled": knob.IsEnabled = false; break;
            default: knob.CancelOperatorEdit(); break;
        }
        Assert.Null(knob.PreviewValue);
        Assert.False(knob.CanConfirm);
        Assert.False(knob.TryConfirm());
        Assert.Equal(0, requests);
    }

    [Fact]
    public void RevocationDuringPreviewClearPreventsEmission()
    {
        var knob = Enabled(requireSet: true);
        int requests = 0;
        knob.ValueRequested += (_, _) => requests++;
        Assert.True(knob.TryRequestValue(75));
        knob.PropertyChanged += (_, e) =>
        {
            if (e.Property == IndustrialKnob.PreviewValueProperty && knob.PreviewValue is null)
                knob.IsCommandEnabled = false;
        };
        Assert.False(knob.TryConfirm());
        Assert.False(knob.IsCommandEnabled);
        Assert.Equal(0, requests);
        Assert.Null(knob.PreviewValue);
    }

    [Fact]
    public void RequestHandlerCannotReenterEmissionButCanUpdateFeedback()
    {
        var knob = Enabled();
        int requests = 0;
        knob.ValueRequested += (_, request) =>
        {
            requests++;
            Assert.False(knob.TryRequestValue(90));
            knob.Value = request.Value;
        };
        Assert.True(knob.TryRequestValue(60));
        Assert.Equal(1, requests);
        Assert.Equal(60, knob.Value);
        Assert.Equal("60.0", knob.DisplayNumber);
    }

    [Fact]
    public Task KeyReleaseEmitsAndFocusLossCancels() => InWindow((window, host) =>
    {
        window.Width = 500; window.Height = 650;
        window.Styles.Add(new IndustrialControlsTheme());
        var knob = Enabled();
        var other = new Button { Content = "OTHER" };
        host.Children.AddRange([knob, other]);
        window.UpdateLayout();
        var requests = new List<KnobValueRequestedEventArgs>();
        knob.ValueRequested += (_, request) => requests.Add(request);
        Assert.True(knob.Focus());
        window.KeyPressQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
        Assert.Equal(51, knob.PreviewValue);
        Assert.Empty(requests);
        window.KeyReleaseQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
        Assert.Equal(KnobRequestOrigin.Keyboard, Assert.Single(requests).Origin);
        Assert.Equal(50, knob.Value);
        window.KeyPressQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
        Assert.True(other.Focus());
        window.KeyReleaseQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
        Assert.Null(knob.PreviewValue);
        Assert.Single(requests);
    });

    [Fact]
    public Task ParentDisableDiscardsStagedCandidate() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var knob = Enabled(requireSet: true);
        host.Children.Add(knob);
        window.UpdateLayout();
        Assert.True(knob.TryRequestValue(75));
        host.IsEnabled = false;
        Assert.Null(knob.PreviewValue);
        Assert.False(knob.TryConfirm());
        host.IsEnabled = true;
        Assert.False(knob.TryConfirm());
    });

    // Headless posts non-popup resize operations to the dispatcher. MouseDown
    // drains that queue before injecting input; coordinates measured before it
    // can otherwise refer to the old window position/size. Use the same input
    // pump before measuring the dial, not after computing the points.
    internal static (Point Start, Point Middle, Point End) PreparePointerGesture(Window window, IndustrialKnob knob)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        window.MouseMove(new Point(0, 0), RawInputModifiers.None);
        window.UpdateLayout();
        var dial = Assert.Single(knob.GetVisualDescendants().OfType<IndustrialKnobDial>());
        var size = dial.Bounds.Size;
        Assert.True(size.Width > 0 && size.Height > 0);
        var radius = 35 * Math.Min(size.Width, size.Height) / 260;
        var center = new Point(size.Width / 2, size.Height / 2);
        Point Translate(Point point) => dial.TranslatePoint(point, window)
            ?? throw new InvalidOperationException("Dial is not attached to the test window.");
        var diagonal = radius / Math.Sqrt(2);
        return (Translate(new Point(center.X, center.Y - radius)),
            Translate(new Point(center.X + diagonal, center.Y - diagonal)),
            Translate(new Point(center.X + radius, center.Y)));
    }

    internal static IPointer PressAndAssertCapture(Window window, IndustrialKnob knob, Point start)
    {
        IPointer? pointer = null;
        void Observe(object? sender, PointerPressedEventArgs e) => pointer = e.Pointer;
        knob.AddHandler(InputElement.PointerPressedEvent, Observe, RoutingStrategies.Bubble, handledEventsToo: true);
        try { window.MouseDown(start, MouseButton.Left, RawInputModifiers.None); }
        finally { knob.RemoveHandler(InputElement.PointerPressedEvent, Observe); }
        Assert.NotNull(pointer);
        Assert.True(knob.IsFocused);
        Assert.Same(knob, pointer!.Captured);
        return pointer;
    }

    [Fact]
    public Task RelativePointerReleaseDoesNotJumpAtPress() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var knob = Enabled(requireSet: true);
        knob.Width = 280;
        host.Children.Add(knob);
        var (start, _, end) = PreparePointerGesture(window, knob);
        var requests = new List<KnobValueRequestedEventArgs>();
        knob.ValueRequested += (_, request) => requests.Add(request);
        var pointer = PressAndAssertCapture(window, knob, start);
        Assert.Null(knob.PreviewValue);
        // Preserve the release-only test: no MouseMove between press and release.
        window.MouseUp(end, MouseButton.Left, RawInputModifiers.None);
        Assert.Null(pointer.Captured);
        Assert.NotNull(knob.PreviewValue);
        Assert.InRange(knob.PreviewValue!.Value, 82.8, 83.9);
        Assert.Empty(requests);
        Assert.Equal(50, knob.Value);
        Assert.True(knob.TryConfirm());
        Assert.Equal(KnobRequestOrigin.Explicit, Assert.Single(requests).Origin);
    }, width: 500, height: 650);
}
