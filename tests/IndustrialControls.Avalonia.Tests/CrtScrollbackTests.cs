using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using IndustrialControls.Avalonia.Controls;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class CrtScrollbackTests
{
    private static void Fill(CrtTerminal terminal) =>
        terminal.Buffer.Write(string.Join("\r\n", Enumerable.Range(1, 100)));

    private static bool Press(CrtTerminal terminal, Key key, KeyModifiers modifiers = KeyModifiers.None)
    {
        var e = new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = key, KeyModifiers = modifiers };
        terminal.RaiseEvent(e);
        return e.Handled;
    }

    private static Task WithTerminal(Action<Window, StackPanel, CrtTerminal, Point> test) =>
        InWindow((window, host) =>
        {
            var terminal = new CrtTerminal { Width = 712, Height = 576 };
            Fill(terminal);
            host.Children.Add(terminal);
            window.UpdateLayout();
            test(window, host, terminal, terminal.TranslatePoint(new Point(120, 120), window)!.Value);
        }, 800, 640);

    [Fact]
    public Task ReadOnlyClickFocusesAndKeysNavigateWithoutHostRequests() =>
        WithTerminal((window, _, terminal, point) =>
        {
            Assert.True(terminal.ScrollbackEnabled);
            Assert.False(terminal.InputEnabled);
            var requests = 0;
            terminal.InputRequested += _ => requests++;
            terminal.CellRequested += (_, _) => requests++;
            window.MouseDown(point, MouseButton.Left, RawInputModifiers.None);
            window.MouseUp(point, MouseButton.Left, RawInputModifiers.None);
            Assert.True(terminal.IsFocused);
            var live = terminal.AccessibleText;
            Assert.False(Press(terminal, Key.PageUp, KeyModifiers.Control));
            Assert.True(Press(terminal, Key.PageUp));
            Assert.Equal(29, terminal.Offset);
            Assert.NotEqual(live, terminal.AccessibleText);
            Assert.True(Press(terminal, Key.PageUp));
            Assert.True(Press(terminal, Key.PageDown));
            Assert.Equal(29, terminal.Offset);
            Assert.True(Press(terminal, Key.End));
            Assert.Equal(live, terminal.AccessibleText);
            Assert.False(Press(terminal, Key.Enter));
            Assert.False(Press(terminal, Key.Back));
            terminal.RaiseEvent(new TextInputEventArgs { RoutedEvent = InputElement.TextInputEvent, Text = "A" });
            terminal.EnableAnimations = true;
            terminal.Typewrite("WAIT");
            Assert.False(Press(terminal, Key.Escape));
            Assert.Equal(4, terminal.Pending);
            Assert.Equal(0, requests);
        });

    [Fact]
    public Task WheelBubblesOnlyWhenHistoryCannotMove() =>
        WithTerminal((window, host, terminal, point) =>
        {
            var bubbled = 0;
            host.PointerWheelChanged += (_, _) => bubbled++;
            void Wheel(int y) => window.MouseWheel(point, new Vector(0, y), RawInputModifiers.None);
            Wheel(-1);
            Assert.Equal(1, bubbled);
            Wheel(1);
            Assert.Equal(3, terminal.Offset);
            Wheel(-1);
            Assert.Equal(0, terminal.Offset);
            Assert.Equal(1, bubbled);
            terminal.ScrollTo(int.MaxValue);
            Wheel(1);
            Assert.Equal(2, bubbled);
            terminal.ScrollbackEnabled = false;
            Wheel(-1);
            Assert.Equal(3, bubbled);
            Assert.Equal(terminal.Buffer.HistoryCount, terminal.Offset);
            terminal.ScrollTo(0);
            Assert.Equal(0, terminal.Offset);
        });

    [Fact]
    public Task FocusFollowsHistoryAndInputAndHonorsHostOverride() => InWindow((_, _) =>
    {
        var terminal = new CrtTerminal();
        Assert.False(terminal.Focusable);
        Fill(terminal);
        Assert.True(terminal.Focusable);
        terminal.Buffer.Reset();
        Assert.False(terminal.Focusable);
        Fill(terminal);
        terminal.ScrollbackEnabled = false;
        Assert.False(terminal.Focusable);
        terminal.InputEnabled = true;
        Assert.True(terminal.Focusable);
        terminal.Focusable = false;
        terminal.ScrollbackEnabled = true;
        terminal.InputEnabled = false;
        Assert.False(terminal.Focusable);
        terminal.ClearValue(InputElement.FocusableProperty);
        Assert.True(terminal.Focusable);
    });

    [Fact]
    public Task DisabledNavigationDoesNotBlockLiveInput() =>
        WithTerminal((window, _, terminal, point) =>
        {
            terminal.InputEnabled = true;
            terminal.ScrollbackEnabled = false;
            var requests = 0;
            terminal.InputRequested += _ => requests++;
            terminal.CellRequested += (_, _) => requests++;
            Assert.False(Press(terminal, Key.PageUp));
            Assert.True(Press(terminal, Key.Enter));
            window.MouseDown(point, MouseButton.Left, RawInputModifiers.None);
            window.MouseUp(point, MouseButton.Left, RawInputModifiers.None);
            Assert.Equal(2, requests);
        });

    [Fact]
    public Task UnavailableTerminalIgnoresNavigation() =>
        WithTerminal((window, host, terminal, point) =>
        {
            terminal.IsPowered = false;
            window.MouseWheel(point, new Vector(0, 1), RawInputModifiers.None);
            Assert.False(Press(terminal, Key.PageUp));
            terminal.IsPowered = true;
            terminal.IsEnabled = false;
            Assert.False(Press(terminal, Key.PageUp));
            terminal.IsEnabled = true;
            host.IsVisible = false;
            Assert.False(Press(terminal, Key.PageUp));
            host.Children.Remove(terminal);
            Assert.False(Press(terminal, Key.PageUp));
            Assert.Equal(0, terminal.Offset);
        });
}
