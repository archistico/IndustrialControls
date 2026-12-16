using System.ComponentModel;
using Avalonia.Automation;
using Avalonia.Data;
using Avalonia.Threading;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class CRT10PublicTerminalTests
{
    [Fact]
    public Task PublicDefaultsAndPrivateRenderer() => OperatorAndLifecycleTests.InWindow((_, host) =>
    {
        var a = new CrtTerminal(); var b = new CrtTerminal();
        Assert.True(typeof(CrtTerminal).IsPublic && typeof(CrtTerminalBuffer).IsPublic &&
            typeof(CrtBufferSnapshot).IsPublic && typeof(CrtCell).IsPublic &&
            typeof(CrtCellAttributes).IsPublic && typeof(CrtBufferChangedEventArgs).IsPublic &&
            typeof(CrtOptics).IsPublic && typeof(CrtPhosphor).IsPublic);
        Assert.False(typeof(CrtFace).IsPublic || typeof(CrtTextRenderer).IsPublic || typeof(CrtOpticalPlan).IsPublic);
        Assert.NotSame(a.Buffer, b.Buffer);
        Assert.Equal(CrtOptics.Fast(), a.Optics);
        Assert.Equal(a.Optics, a.Face.Optics);
        Assert.True(a.IsPowered && a.ShowCursor);
        Assert.False(a.InputEnabled || a.EnableAnimations || a.CursorBlink || a.ReduceMotion || a.Focusable);
        Assert.Equal(30 * 80 + 29, a.AccessibleText.Length);
        host.Children.Add(a);
        Assert.Equal("CRT-640 / INDUSTRIAL90", AutomationProperties.GetName(a));
    }, 800, 640);

    [Fact]
    public Task DetachedTextRemainsCurrentAndHostMetadataWins() => OperatorAndLifecycleTests.InWindow((_, host) =>
    {
        var t = new CrtTerminal { Title = "NODE 04" };
        t.Buffer.Write("FIRST");
        Assert.StartsWith("FIRST", t.AccessibleText);
        Assert.Equal("NODE 04", AutomationProperties.GetName(t));
        Assert.StartsWith("FIRST", AutomationProperties.GetHelpText(t)!);
        AutomationProperties.SetName(t, "Host name");
        AutomationProperties.SetHelpText(t, "Host help");
        host.Children.Add(t); host.Children.Remove(t);
        t.Buffer.Write(" SECOND"); t.IsPowered = false;
        Assert.StartsWith("FIRST SECOND", t.AccessibleText);
        Assert.Equal("Host name", AutomationProperties.GetName(t));
        Assert.Equal("Host help", AutomationProperties.GetHelpText(t));
        host.Children.Add(t); t.IsPowered = true;
        Assert.Equal('S', t.Buffer.GetViewportSnapshot()[6, 0].Character);
        Assert.NotNull(t.Face.Frame);
    }, 800, 640);

    private sealed class HostSettings : INotifyPropertyChanged
    {
        public CrtOptics Optics { get; private set; } = CrtOptics.Fast();
        public event PropertyChangedEventHandler? PropertyChanged;
        public void Replace(CrtOptics value)
        {
            Optics = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Optics)));
        }
    }

    [Fact]
    public Task OneWayOpticsBindingPreservesTextAndFrame() => OperatorAndLifecycleTests.InWindow((w, host) =>
    {
        var vm = new HostSettings(); var t = new CrtTerminal();
        using var binding = t.Bind(CrtTerminal.OpticsProperty, new ReflectionBinding(nameof(vm.Optics)) { Source = vm });
        t.Buffer.Write("0808╬"); host.Children.Add(t); w.UpdateLayout();
        var frame = t.Face.Frame; var revision = t.Buffer.Revision;
        vm.Replace(CrtOptics.Vignetted(CrtPhosphor.Amber)); Dispatcher.UIThread.RunJobs();
        Assert.Equal(vm.Optics, t.Optics); Assert.Equal(vm.Optics, t.Face.Optics);
        Assert.Equal(revision, t.Buffer.Revision); Assert.Same(frame, t.Face.Frame);
        Assert.StartsWith("0808╬", t.AccessibleText);
    }, 800, 640);

    [Fact]
    public Task ReentrantMetadataObserverPublishesLatestViewport() => OperatorAndLifecycleTests.InWindow((_, host) =>
    {
        var t = new CrtTerminal(); host.Children.Add(t);
        bool appended = false;
        t.PropertyChanged += (_, e) =>
        {
            if (e.Property != CrtTerminal.AccessibleTextProperty || appended) return;
            appended = true; t.Buffer.Write("B");
        };
        t.Buffer.Write("A");
        Assert.True(appended); Assert.StartsWith("AB", t.AccessibleText);
        Assert.StartsWith("AB", AutomationProperties.GetHelpText(t)!);
    }, 800, 640);

    [Fact]
    public Task FocusabilityDoesNotAuthorizeInputAndDisabledRemainsPassive() => OperatorAndLifecycleTests.InWindow((_, host) =>
    {
        var t = new CrtTerminal { Focusable = true }; int requests = 0;
        t.InputRequested += _ => requests++; host.Children.Add(t);
        Assert.False(t.RequestInput("A")); t.InputEnabled = true;
        Assert.True(t.RequestInput("A"));
        t.IsEnabled = false; Assert.False(t.RequestInput("B"));
        t.Buffer.Write("HOST"); Assert.StartsWith("HOST", t.AccessibleText);
        Assert.Equal(1, requests); t.IsEnabled = true;
        host.IsVisible = false; Assert.False(t.RequestInput("C")); host.IsVisible = true;
        host.Children.Remove(t); Assert.False(t.RequestInput("D"));
    }, 800, 640);

    [Fact]
    public Task OffsetNotifiesAndClampsAfterHistoryReset() => OperatorAndLifecycleTests.InWindow((_, host) =>
    {
        var t = new CrtTerminal(); host.Children.Add(t);
        for (int i = 0; i < 40; i++) t.Buffer.WriteLine(i.ToString());
        int changes = 0;
        t.PropertyChanged += (_, e) => { if (e.Property == CrtTerminal.OffsetProperty) changes++; };
        t.ScrollTo(2); Assert.Equal(2, t.Offset); string before = t.AccessibleText;
        t.Buffer.WriteLine("LIVE"); Assert.Equal(3, t.Offset); Assert.Equal(before, t.AccessibleText);
        t.Buffer.Reset(); Assert.Equal(0, t.Offset); Assert.Equal(3, changes);
    }, 800, 640);

    [Fact]
    public void GuardedBufferRejectsAccessBeforeMutation()
    {
        bool allowed = true;
        var b = new CrtTerminalBuffer(3, () => { if (!allowed) throw new InvalidOperationException(); });
        b.Write("A"); allowed = false;
        Assert.Throws<InvalidOperationException>(() => b.Write("B"));
        Assert.Throws<InvalidOperationException>(() => b.MoveCursor(0, 0));
        Assert.Throws<InvalidOperationException>(() => b.Reset());
        Assert.Throws<InvalidOperationException>(() => { b.ScrollbackCapacity = 1; });
        Assert.Throws<InvalidOperationException>(() => b.GetViewportSnapshot());
        allowed = true;
        Assert.Equal(1, b.Revision); Assert.Equal(3, b.ScrollbackCapacity);
        Assert.Equal('A', b.GetViewportSnapshot()[0, 0].Character);
    }

    [Fact]
    public Task DetachAndPowerStopBothSharedClockHandles() => OperatorAndLifecycleTests.InWindow((_, host) =>
    {
        long now = 0; var clock = new SharedDispatcherClock(Dispatcher.UIThread, () => now);
        var t = new CrtTerminal(clock) { EnableAnimations = true, CursorBlink = true };
        t.Typewrite("AB"); host.Children.Add(t); Assert.Equal(2, clock.ActiveCount);
        t.IsPowered = false; Assert.Equal(0, clock.ActiveCount); Assert.False(t.Face.HasBitmap);
        t.IsPowered = true; Assert.Equal(2, clock.ActiveCount);
        host.Children.Remove(t); Assert.Equal(0, clock.ActiveCount); Assert.False(t.Face.HasBitmap);
        now += TimeSpan.TicksPerSecond; clock.Pulse(); Assert.Equal(2, t.Pending);
        host.Children.Add(t); Assert.Equal(2, clock.ActiveCount);
        t.ReduceMotion = true; Assert.Equal(0, clock.ActiveCount); Assert.Equal(0, t.Pending);
        Assert.StartsWith("AB", t.AccessibleText);
    }, 800, 640);
}
