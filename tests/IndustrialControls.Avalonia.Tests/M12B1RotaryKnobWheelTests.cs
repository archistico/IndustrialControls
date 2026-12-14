using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12B1RotaryKnobWheelTests
{
    // Real Headless pointer input, not a call to Increase/Decrease in disguise.
    // A normal bubbling handler on the parent observes only unconsumed events.
    [Theory]
    [InlineData(false, false, 0, 1, 50, 1)]
    [InlineData(false, false, 0, -1, 50, 1)]
    [InlineData(true, false, 0, 1, 52, 0)]
    [InlineData(true, false, 0, -1, 48, 0)]
    [InlineData(true, false, 1, 0, 50, 1)]
    [InlineData(true, false, -1, 0, 50, 1)]
    [InlineData(true, false, 1, -3, 48, 0)]
    [InlineData(true, true, 0, 1, 50, 1)]
    [InlineData(true, true, 0, -1, 50, 1)]
    public Task WheelHonorsFocusDirectionAndInterlock(
        bool focused, bool interlocked, double dx, double dy,
        double expectedValue, int expectedParentEvents) =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            var (knob, other, point) = Prepare(window, host);
            Assert.True(focused ? knob.Focus() : other.Focus());
            knob.IsInterlocked = interlocked;
            Assert.Equal(focused, knob.IsFocused);
            int parentEvents = 0;
            host.PointerWheelChanged += (_, _) => parentEvents++;

            window.MouseWheel(point, new Vector(dx, dy), RawInputModifiers.None);

            Assert.Equal(expectedValue, knob.Value);
            Assert.Equal(expectedParentEvents, parentEvents);
            Assert.Equal(focused, knob.IsFocused);
        });

    [Fact]
    public Task DisabledKnobCannotChangeFromWheel() =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            var (knob, other, point) = Prepare(window, host);
            Assert.True(knob.Focus());
            knob.IsEnabled = false;
            Assert.True(other.Focus());
            window.MouseWheel(point, new Vector(0, 1), RawInputModifiers.None);
            Assert.Equal(50d, knob.Value);
        });

    [Fact]
    public Task InvalidScaleDoesNotConsumeWheel() =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            var (knob, _, point) = Prepare(window, host);
            knob.Maximum = knob.Minimum;
            Assert.True(knob.Focus());
            int parentEvents = 0;
            host.PointerWheelChanged += (_, _) => parentEvents++;
            window.MouseWheel(point, new Vector(0, 1), RawInputModifiers.None);
            Assert.Equal(50d, knob.Value);
            Assert.Equal(1, parentEvents);
        });

    [Theory]
    [InlineData(0, -1)]
    [InlineData(100, 1)]
    public Task FocusedWheelPreservesLegacyEndStops(double value, double dy) =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            var (knob, _, point) = Prepare(window, host);
            knob.Value = value;
            Assert.True(knob.Focus());
            int parentEvents = 0;
            host.PointerWheelChanged += (_, _) => parentEvents++;
            window.MouseWheel(point, new Vector(0, dy), RawInputModifiers.None);
            Assert.Equal(value, knob.Value);
            Assert.Equal(0, parentEvents);
        });

    private static (RotaryKnob Knob, Button Other, Point Point) Prepare(Window window, StackPanel host)
    {
        host.Background = Brushes.Transparent;
        var knob = new RotaryKnob
        {
            Height = 100,
            Value = 50,
            SmallChange = 2,
            Template = new FuncControlTemplate<RotaryKnob>((_, _) =>
                new Border { Background = Brushes.Transparent })
        };
        var other = new Button { Content = "OTHER" };
        host.Children.AddRange([knob, other]);
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        window.MouseMove(new Point(0, 0), RawInputModifiers.None);
        window.UpdateLayout();
        Assert.True(knob.Bounds.Width > 0 && knob.Bounds.Height > 0);
        var point = knob.TranslatePoint(new Point(knob.Bounds.Width / 2, knob.Bounds.Height / 2), window);
        return (knob, other, point ?? throw new InvalidOperationException("Knob is not attached to window."));
    }
}
