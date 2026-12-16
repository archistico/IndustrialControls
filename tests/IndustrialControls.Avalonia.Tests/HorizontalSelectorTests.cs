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
public sealed class HorizontalSelectorTests
{
    private static Task WithSlide(int count, Action<Window, SelectorSwitch, SelectorSwitchDial> test) =>
        InWindow((window, host) =>
        {
            window.Styles.Add(new IndustrialControlsTheme());
            var selector = new SelectorSwitch { PositionCount = count, PositionLabels = "A|B|C|D|E" };
            selector.Classes.Add("horizontal");
            host.Children.Add(selector);
            window.UpdateLayout();
            var dial = Assert.Single(selector.GetVisualDescendants().OfType<SelectorSwitchDial>());
            Assert.Equal(60, selector.Bounds.Height);
            Assert.InRange(dial.Bounds.Width, count * 48, count * 52);
            var title = selector.GetVisualDescendants().OfType<TextBlock>().Single(t => t.Name == "PART_HorizontalTitle");
            Assert.False(title.IsVisible);
            selector.Title = "FAN SPEED";
            window.UpdateLayout();
            Assert.True(title.IsVisible);
            Assert.Equal(selector.Title, title.Text);
            Assert.True(title.Bounds.Height > 0 && title.Bounds.Bottom < dial.Bounds.Top);
            Assert.Equal(60, dial.Bounds.Height);
            test(window, selector, dial);
            selector.Title = string.Empty;
            window.UpdateLayout();
            Assert.Equal(60, selector.Bounds.Height);
        });

    private static Point At(Window window, SelectorSwitchDial dial, int index, double y = 28) =>
        dial.TranslatePoint(new Point((index + .5) * dial.Bounds.Width / dial.PositionCount, y), window)!.Value;

    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    public Task DragAppliesOnlyTheReleasedSlot(int count) => WithSlide(count, (window, selector, dial) =>
    {
        window.MouseDown(At(window, dial, 0), MouseButton.Left, RawInputModifiers.None);
        for (int i = 1; i < count; i++)
        {
            window.MouseMove(At(window, dial, i), RawInputModifiers.LeftMouseButton);
            Assert.Equal(0, selector.Position);
        }
        window.MouseUp(At(window, dial, count - 1), MouseButton.Left, RawInputModifiers.None);
        Assert.Equal(count - 1, selector.Position);
        Assert.Equal(((char)('A' + count - 1)).ToString(), selector.SelectedLabel);
        var label = At(window, dial, 0, 47);
        window.MouseDown(label, MouseButton.Left, RawInputModifiers.None);
        window.MouseUp(label, MouseButton.Left, RawInputModifiers.None);
        Assert.Equal(0, selector.Position);
    });

    [Theory]
    [InlineData("lock")]
    [InlineData("escape")]
    [InlineData("outside")]
    [InlineData("host")]
    public Task CancelledDragDoesNotCommit(string reason) => WithSlide(3, (window, selector, dial) =>
    {
        var end = At(window, dial, 2);
        window.MouseDown(end, MouseButton.Left, RawInputModifiers.None);
        switch (reason)
        {
            case "lock": selector.IsInterlocked = true; selector.IsInterlocked = false; break;
            case "escape": selector.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.Escape }); break;
            case "outside": end = new Point(1, 120); break;
            case "host": selector.Position = 1; break;
        }
        window.MouseUp(end, MouseButton.Left, RawInputModifiers.None);
        Assert.Equal(reason == "host" ? 1 : 0, selector.Position);
        selector.IsInterlocked = true;
        selector.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.End });
        Assert.Equal(reason == "host" ? 1 : 0, selector.Position);
        selector.IsInterlocked = false;
        selector.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.End });
        Assert.Equal(2, selector.Position);
    });
}
