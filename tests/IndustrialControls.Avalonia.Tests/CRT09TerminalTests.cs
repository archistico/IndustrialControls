using Avalonia;
using Avalonia.Threading;
using Avalonia.Input;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class CRT09TerminalTests
{
    [Fact]
    public void AllBoxCharactersAreDistinctAndSurviveScrollback()
    {
        var b = new CrtTerminalBuffer();
        var shapes = new HashSet<string>();
        foreach (char c in CrtBorders.Characters)
        {
            var rows = Enumerable.Range(0, 16).Select(y => CrtBitmapFont.GetRowMask(c, y)).ToArray();
            Assert.True(shapes.Add(Convert.ToHexString(rows)), c.ToString());
        }
        Assert.Equal(40, shapes.Count);
        b.WriteLine(CrtBorders.Characters);
        for (int i = 1; i < 30; i++) b.WriteLine("");
        var view = b.GetViewportSnapshot(1);
        for (int i = 0; i < 40; i++) Assert.Equal(CrtBorders.Characters[i], view[i, 0].Character);
        Assert.Throws<ArgumentException>(() => b.Write("╔\u2603"));
    }

    [Theory]
    [InlineData("┌─┬─┐│├┼┤└┴┘")]
    [InlineData("╔═╦═╗║╠╬╣╚╩╝")]
    [InlineData("╒═╤═╕│╞╪╡╘╧╛")]
    [InlineData("╓─╥─╖║╟╫╢╙╨╜")]
    public void LinesMeetAtCellEdges(string parts)
    {
        byte Mask(int index, int y) => CrtBitmapFont.GetRowMask(parts[index], y);
        foreach (int i in new[] { 0, 2, 4, 6, 7, 8, 9, 10, 11 })
        {
            if (i < 9) Assert.Equal(Mask(5, 0), Mask(i, 15));
            if (i > 4) Assert.Equal(Mask(5, 15), Mask(i, 0));
            for (int y = 0; y < 16; y++)
            {
                if (i is not (0 or 6 or 9)) Assert.Equal(Mask(1, y) & 128, Mask(i, y) & 128);
                if (i is not (4 or 8 or 11)) Assert.Equal(Mask(1, y) & 1, Mask(i, y) & 1);
            }
        }
    }

    [Fact]
    public Task WriterPausesCancelsAndDoesNotReplayMissedTicks() =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            long time = 0;
            var clock = new SharedDispatcherClock(Dispatcher.UIThread, () => time);
            var t = new CrtTerminal(clock) { EnableAnimations = true };
            t.Typewrite("AB┌");
            Assert.Throws<ArgumentException>(() => t.Typewrite("Xé"));
            Assert.Throws<ArgumentOutOfRangeException>(() => t.Typewrite(new string('x', 4096)));
            Assert.Equal(3, t.Pending);
            Assert.Equal(0, clock.ActiveCount);
            host.Children.Add(t);
            Assert.Equal(1, clock.ActiveCount);
            time += TimeSpan.TicksPerSecond;
            clock.Pulse();
            Assert.Equal(2, t.Pending);
            Assert.StartsWith("A ", t.AccessibleText);
            host.IsVisible = false;
            Assert.Equal(0, clock.ActiveCount);
            host.IsVisible = true;
            t.IsPowered = false;
            Assert.Equal(0, clock.ActiveCount);
            t.IsPowered = true;
            t.ReduceMotion = true;
            Assert.StartsWith("AB┌", t.AccessibleText);
            Assert.Equal(0, clock.ActiveCount);
            t.ReduceMotion = false;
            t.Typewrite("X");
            t.CancelTyping();
            Assert.Equal(0, clock.ActiveCount);
            t.Typewrite("Y");
            host.Children.Remove(t);
            Assert.Equal(0, clock.ActiveCount);
            host.Children.Add(t);
            Assert.Equal(1, clock.ActiveCount);
        }, 800, 640);

    [Fact]
    public Task PhasesDoNotMutateThePublishedFrame() =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            long now = 0;
            var clock = new SharedDispatcherClock(Dispatcher.UIThread, () => now);
            var t = new CrtTerminal(clock) { EnableAnimations = true, CursorBlink = true };
            t.Buffer.Write("8", CrtCellAttributes.Blink);
            host.Children.Add(t);
            var frame = t.Face.Frame;
            long revision = t.Buffer.Revision;
            byte[] on = t.Face.ComposeFrame().ToArray();
            now = TimeSpan.FromMilliseconds(550).Ticks;
            clock.Pulse();
            byte[] off = t.Face.ComposeFrame().ToArray();
            Assert.NotEqual(on[8 * 4], off[8 * 4]);
            Assert.NotEqual(on[(640 * 2 + 2) * 4], off[(640 * 2 + 2) * 4]);
            Assert.Same(frame, t.Face.Frame);
            Assert.Equal(revision, t.Buffer.Revision);
            t.ReduceMotion = true;
            Assert.Equal(on, t.Face.ComposeFrame().ToArray());
            Assert.Equal(0, clock.ActiveCount);
        }, 800, 640);

    [Fact]
    public Task RoutedKeysAndTextUseHostRequests() =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            var t = new CrtTerminal { InputEnabled = true, EnableAnimations = true };
            host.Children.Add(t);
            var requests = new List<string>();
            t.InputRequested += requests.Add;
            void KeyPress(Key key) => t.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = key });
            t.Typewrite("WAIT");
            KeyPress(Key.Escape);
            Assert.Equal(0, t.Pending);
            t.RaiseEvent(new TextInputEventArgs { RoutedEvent = InputElement.TextInputEvent, Text = "08╬" });
            KeyPress(Key.Enter);
            KeyPress(Key.Back);
            Assert.Equal(new[] { "08╬", "\n", "\b" }, requests);
            Assert.Equal(0, t.Buffer.Revision);
            for (int i = 0; i < 50; i++) t.Buffer.WriteLine("X");
            KeyPress(Key.PageUp);
            Assert.Equal(t.Buffer.HistoryCount, t.Offset);
            KeyPress(Key.End);
            Assert.Equal(0, t.Offset);
        }, 800, 640);

    [Fact]
    public Task InputIsOptInAndScrollbackIsAnchored() =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            var t = new CrtTerminal { Width = 712, Height = 576 };
            host.Children.Add(t);
            window.UpdateLayout();
            string? request = null;
            t.InputRequested += s => request = s;
            Assert.False(t.RequestInput("A"));
            t.InputEnabled = true;
            Assert.False(t.RequestInput("é"));
            Assert.True(t.RequestInput("A"));
            Assert.Equal("A", request);
            Assert.Equal(0, t.Buffer.Revision);
            Assert.Equal((0, 0), t.HitCell(new Point(36, 48)));
            Assert.Equal((79, 29), t.HitCell(new Point(675, 527)));
            Assert.Null(t.HitCell(new Point(676, 528)));
            for (int i = 0; i < 32; i++) t.Buffer.WriteLine(i.ToString());
            t.ScrollTo(2);
            string before = t.AccessibleText;
            t.Buffer.WriteLine("end");
            Assert.Equal(3, t.Offset);
            Assert.Equal(before, t.AccessibleText);
            Assert.False(t.RequestInput("X"));
            t.ScrollTo(0);
            t.IsPowered = false;
            Assert.False(t.RequestInput("X"));
        }, 800, 640);
}
