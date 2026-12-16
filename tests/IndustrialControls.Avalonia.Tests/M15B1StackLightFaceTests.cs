using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M15B1StackLightFaceTests
{
    private static StackLightSnapshot Snapshot(int count) => new(Enumerable.Range(0, count).Select(i =>
        new StackLightModule(i.ToString(), "MODULE " + (i + 1), (IndustrialLampColor)i, StackLightMode.Steady, SignalQuality.Good)));

    [Theory]
    [InlineData(1, false)] [InlineData(2, false)] [InlineData(3, false)] [InlineData(4, false)] [InlineData(5, false)]
    [InlineData(1, true)] [InlineData(2, true)] [InlineData(3, true)] [InlineData(4, true)] [InlineData(5, true)]
    public Task AllCountsKeepNominalGeometryAndOrder(int count, bool horizontal) => InWindow((window, host) =>
    {
        var snapshot = Snapshot(count);
        var face = Add(window, host, snapshot, horizontal);
        var g = face.Dial.Geometry;
        var length = 52 * count + 20;
        Assert.Equal(horizontal ? new Size(length, 80) : new Size(80, length), face.Dial.Bounds.Size);
        Assert.Equal(count, face.Legends.Count);
        Assert.False(face.LegendBelow);
        for (var i = 0; i < count; i++)
        {
            var lens = g.Lens(i);
            Assert.Equal(horizontal ? new Size(48, 64) : new Size(64, 48), lens.Size);
            Assert.Equal(8d + 52 * i, horizontal ? lens.X : lens.Y);
            var legend = face.Legends[i];
            Assert.Equal(snapshot.Modules[i].Label, ((TextBlock)legend.Children[0]).Text);
            var rect = Relative(legend, face);
            var body = Relative(face.Dial, face);
            if (horizontal)
            {
                Assert.True(rect.Top >= body.Bottom);
                Assert.Equal(body.X + lens.X, rect.X, 1);
                Assert.Equal(48, rect.Width, 1);
            }
            else
            {
                Assert.True(rect.Left >= body.Right);
                Assert.Equal(body.Y + lens.Center.Y, rect.Center.Y, 1);
            }
        }
        Assert.Equal(horizontal ? new Rect(length - 9, 0, 9, 80) : new Rect(0, length - 9, 80, 9), g.Base);
        CheckPassiveAndContained(face);
    }, width: 650, height: 900);

    public static IEnumerable<object[]> States()
    {
        foreach (var horizontal in new[] { false, true })
        {
            yield return [horizontal, 0, 0, "OFF", false, 0];
            yield return [horizontal, 1, 0, "ON", true, 0];
            yield return [horizontal, 2, 0, "FLASH SLOW", true, 0];
            yield return [horizontal, 3, 0, "FLASH FAST", true, 0];
            yield return [horizontal, 4, 0, "FAULT", false, 1];
            yield return [horizontal, 5, 0, "UNKNOWN", false, 2];
            yield return [horizontal, 1, 1, "UNCERTAIN", false, 2];
            yield return [horizontal, 1, 2, "BAD SIGNAL", false, 1];
            yield return [horizontal, 1, 3, "UNAVAILABLE", false, 2];
        }
    }

    [Theory]
    [MemberData(nameof(States))]
    public Task StateAndQualityRemainDistinct(bool horizontal, int mode, int quality, string text, bool lit, int marker) => InWindow((window, host) =>
    {
        var module = new StackLightModule("a", "A", IndustrialLampColor.Green, (StackLightMode)mode, (SignalQuality)quality);
        var snapshot = new StackLightSnapshot([module]);
        var clock = SharedDispatcherClock.For(window.Dispatcher);
        var before = clock.ActiveCount;
        var face = Add(window, host, snapshot, horizontal);
        Assert.Equal(text, ((TextBlock)face.Legends[0].Children[1]).Text);
        Assert.Equal(lit, face.Dial.IsLit(0));
        Assert.Equal((StackLightMarker)marker, face.Dial.Snapshot.Modules[0].Marker);
        Assert.Same(module, face.Dial.Snapshot.Modules[0]);
        Assert.Equal(snapshot.StatusSummary, face.StatusSummary);
        Assert.Equal(before, clock.ActiveCount);
        CheckPassiveAndContained(face);
    }, width: 650, height: 900);

    [Theory]
    [InlineData(0, "#F14C4C", "#3A1717")]
    [InlineData(1, "#FFB238", "#3A2914")]
    [InlineData(2, "#F2DD4B", "#373313")]
    [InlineData(3, "#58D46C", "#16351C")]
    [InlineData(4, "#57A8E8", "#172D3D")]
    [InlineData(5, "#F1F1DF", "#34342F")]
    public Task LensUsesUnchangedIndustrialLampPalette(int color, string active, string inactive) => InWindow((window, host) =>
    {
        var lamp = new IndustrialLamp { LampColor = (IndustrialLampColor)color };
        var snapshot = new StackLightSnapshot([
            new("on", "ON", lamp.LampColor, StackLightMode.Steady, SignalQuality.Good),
            new("off", "OFF", lamp.LampColor, StackLightMode.Off, SignalQuality.Good)]);
        var face = Add(window, host, snapshot, false);
        Assert.Equal(Color.Parse(active), face.Dial.LensColor(0));
        Assert.Equal(Color.Parse(inactive), face.Dial.LensColor(1));
        Assert.Equal(((ISolidColorBrush)lamp.ActiveBrush).Color, face.Dial.LensColor(0));
        Assert.Equal(((ISolidColorBrush)lamp.InactiveBrush).Color, face.Dial.LensColor(1));
    }, width: 650, height: 900);

    [Fact]
    public Task HiddenLegendKeepsSummaryAndDial() => InWindow((window, host) =>
    {
        var snapshot = Snapshot(5);
        var face = Add(window, host, snapshot, false);
        var original = face.Dial;
        face.Present("STACK", snapshot, Orientation.Horizontal, false); window.UpdateLayout(); window.UpdateLayout();
        Assert.Empty(face.Legends);
        Assert.Same(original, face.Dial);
        Assert.Equal(new Size(280, 80), face.Dial.Bounds.Size);
        Assert.Equal(snapshot.StatusSummary, face.StatusSummary);
        face.Present("STACK", snapshot, Orientation.Vertical, true); window.UpdateLayout(); window.UpdateLayout();
        Assert.Equal(5, face.Legends.Count);
        Assert.Equal(new Size(80, 280), face.Dial.Bounds.Size);
        CheckPassiveAndContained(face);
    }, width: 650, height: 900);

    [Fact]
    public Task LongVerticalLegendUsesFullTextBelowUnchangedBody() => InWindow((window, host) =>
    {
        var label = string.Join(" ", Enumerable.Repeat("Maintenance observation Δ / 位置", 8));
        var snapshot = new StackLightSnapshot([new("a", label, IndustrialLampColor.Amber, StackLightMode.Fault, SignalQuality.Good)]);
        var face = Add(window, host, snapshot, false);
        Assert.True(face.LegendBelow);
        Assert.Equal("1. " + label, ((TextBlock)face.Legends[0].Children[0]).Text);
        Assert.Equal(new Size(80, 72), face.Dial.Bounds.Size);
        Assert.True(Relative(face.Legends[0], face).Top >= Relative(face.Dial, face).Bottom);
        CheckPassiveAndContained(face);
    }, width: 650, height: 900);

    [Fact]
    public Task LongHorizontalLegendWrapsWithoutScalingBody() => InWindow((window, host) =>
    {
        const string label = "Maintenance observation Δ / 位置";
        var snapshot = new StackLightSnapshot([new("a", label, IndustrialLampColor.Blue, StackLightMode.Steady, SignalQuality.Bad)]);
        var face = Add(window, host, snapshot, true);
        Assert.Equal(label, ((TextBlock)face.Legends[0].Children[0]).Text);
        Assert.Equal(TextWrapping.Wrap, ((TextBlock)face.Legends[0].Children[0]).TextWrapping);
        Assert.Equal(new Size(72, 80), face.Dial.Bounds.Size);
        CheckPassiveAndContained(face);
    }, width: 650, height: 900);

    [Fact]
    public Task SnapshotReplacementUpdatesOpticsWithoutDuplicatingVisuals() => InWindow((window, host) =>
    {
        var face = Add(window, host, Snapshot(5), false);
        var second = new StackLightSnapshot([new("new", "NEW", IndustrialLampColor.White, StackLightMode.Steady, SignalQuality.Good)]);
        face.Present("UPDATED", second, Orientation.Horizontal, true); window.UpdateLayout(); window.UpdateLayout();
        Assert.Single(face.GetVisualDescendants().OfType<StackLightDial>());
        Assert.Same(second, face.Dial.Snapshot);
        Assert.Single(face.Legends);
        Assert.Equal("UPDATED", face.TitlePart!.Text);
        Assert.Equal(new Size(72, 80), face.Dial.Bounds.Size);
        CheckPassiveAndContained(face);
    }, width: 650, height: 900);

    private static StackLightFace Add(Window window, StackPanel host, StackLightSnapshot snapshot, bool horizontal)
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var face = new StackLightFace { Width = 360 };
        face.Present("STACK", snapshot, horizontal ? Orientation.Horizontal : Orientation.Vertical, true);
        host.Children.Add(face); window.UpdateLayout(); window.UpdateLayout();
        return face;
    }

    private static Rect Relative(Control part, Control owner) => new(part.TranslatePoint(default, owner)!.Value, part.Bounds.Size);
    private static void CheckPassiveAndContained(StackLightFace face)
    {
        Assert.False(face.Focusable); Assert.False(face.IsHitTestVisible);
        Assert.False(face.Dial.Focusable); Assert.False(face.Dial.IsHitTestVisible);
        Assert.False(face.Focus()); Assert.False(face.Dial.Focus());
        foreach (var part in face.Legends.Cast<Control>().Append(face.Dial).Append(face.TitlePart!))
        {
            var r = Relative(part, face);
            Assert.True(r.Width > 0 && r.Height > 0 && r.Left >= -.5 && r.Top >= -.5 &&
                r.Right <= face.Bounds.Width + .5 && r.Bottom <= face.Bounds.Height + .5);
        }
    }
}
