using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M14B1KeySwitchFaceTests
{
    private static readonly KeySwitchConfiguration Three = new([new("LOCAL", true), new("MAINT", false), new("REMOTE", false)]);
    private static KeySwitchObservation Good(int index = 0) => new(index, SignalQuality.Good, KeyPresence.Inserted, SignalQuality.Good);

    public static IEnumerable<object[]> StandardCases()
    {
        string[] labels = ["READY", "BLOCKED", "NO AUTH", "KEY OUT", "KEY UNKNOWN", "NO DATA", "BAD SIGNAL", "INVALID CFG", "UNAVAILABLE"];
        foreach (var width in new[] { 340, 360, 480 })
            for (var i = 0; i < labels.Length; i++) yield return [width, i, labels[i]];
    }

    [Theory]
    [MemberData(nameof(StandardCases))]
    public Task AllStandardStatesFitAndRemainPassive(int width, int state, string expected) => InWindow((window, host) =>
    {
        var face = Add(window, host, width);
        var status = (KeySwitchStatus)state;
        var observation = status switch
        {
            KeySwitchStatus.KeyOut => Good() with { Presence = KeyPresence.Absent },
            KeySwitchStatus.KeyUnknown => Good() with { KeyQuality = SignalQuality.Uncertain },
            KeySwitchStatus.NoData => KeySwitchObservation.Empty,
            KeySwitchStatus.BadSignal => Good() with { PositionQuality = SignalQuality.Bad },
            _ => Good()
        };
        face.Present("MODE SELECT", status == KeySwitchStatus.InvalidConfiguration ? null : Three, observation,
            status, true, "HOST INTERLOCK");
        window.UpdateLayout(); window.UpdateLayout();
        Assert.Equal(expected, face.StatusText);
        CheckMatrix(face, "PART_Status", expected);
        CheckMatrix(face, "PART_Position", face.PositionText);
        Assert.False(Part<TextBlock>(face, "PART_PositionFallback").IsEffectivelyVisible);
        var remove = Part<Button>(face, "PART_Remove");
        Assert.Equal(status == KeySwitchStatus.Ready, remove.IsEnabled);
        Assert.Null(remove.Command);
        foreach (var control in new Control[] { face, remove, Part<KeySwitchDial>(face, "PART_Dial") })
        {
            Assert.False(control.Focusable); Assert.False(control.IsHitTestVisible); Assert.False(control.Focus());
        }
        CheckGeometry(face);
    }, width: 650, height: 600);

    [Theory]
    [InlineData(2, 0, -45)] [InlineData(2, 1, 45)]
    [InlineData(3, 0, -60)] [InlineData(3, 1, 0)] [InlineData(3, 2, 60)]
    public Task AnglesAndLegendsReflectObservation(int count, int index, int angle) => InWindow((window, host) =>
    {
        var face = Add(window, host, 340);
        var configuration = count == 2 ? KeySwitchConfiguration.Default : Three;
        face.Present("MODE SELECT", configuration, Good(index), KeySwitchStatus.Ready, true);
        window.UpdateLayout(); window.UpdateLayout();
        var dial = Part<KeySwitchDial>(face, "PART_Dial");
        Assert.Equal((double?)angle, dial.ObservedAngle);
        Assert.Equal((int?)index, dial.ConfirmedPosition);
        Assert.Equal(KeyPresence.Inserted, dial.ObservedPresence);
        Assert.Equal(configuration.Positions[index].Label, face.PositionText);
        Assert.Equal(count == 3 ? "MAINT" : "", Part<TextBlock>(face, "PART_Middle").Text);
        Assert.Equal("LOCAL", Part<TextBlock>(face, "PART_Left").Text);
        Assert.Equal("REMOTE", Part<TextBlock>(face, "PART_Right").Text);
        Assert.Equal(index == 0, face.CanRemoveKey);
        CheckGeometry(face);
    }, width: 650, height: 600);

    [Theory]
    [InlineData(-1, 0)] [InlineData(3, 0)] [InlineData(0, 1)] [InlineData(0, 2)]
    public Task InvalidOrDegradedPositionHasNoCertainAngle(int index, int quality) => InWindow((window, host) =>
    {
        var face = Add(window, host, 340);
        face.Present("MODE SELECT", Three, Good(index) with { PositionQuality = (SignalQuality)quality }, KeySwitchStatus.BadSignal, true);
        window.UpdateLayout(); window.UpdateLayout();
        var dial = Part<KeySwitchDial>(face, "PART_Dial");
        Assert.Null(dial.ObservedAngle); Assert.Null(dial.ConfirmedPosition);
        Assert.Equal(KeyPresence.Inserted, dial.ObservedPresence);
        Assert.False(face.CanRemoveKey); CheckMatrix(face, "PART_Position", "NO DATA");
    }, width: 650, height: 600);

    [Theory]
    [InlineData("LONG MAINTENANCE MODE")]
    [InlineData("LOCAL Δ / 位置")]
    public Task HostLabelIsPreservedWithoutShrinkingStatus(string label) => InWindow((window, host) =>
    {
        var face = Add(window, host, 340);
        var config = new KeySwitchConfiguration([new(label, true), new("REMOTE", false)]);
        face.Present("MODE SELECT", config, Good(), KeySwitchStatus.Ready, true);
        window.UpdateLayout(); window.UpdateLayout();
        Assert.False(Part<LedMatrixDial>(face, "PART_Position").IsEffectivelyVisible);
        var fallback = Part<TextBlock>(face, "PART_PositionFallback");
        Assert.True(fallback.IsEffectivelyVisible); Assert.Equal(label, fallback.Text);
        Assert.Equal(label, Part<TextBlock>(face, "PART_Left").Text);
        CheckMatrix(face, "PART_Status", "READY"); CheckGeometry(face);
    }, width: 650, height: 700);

    [Fact]
    public Task StateChangesKeepGeometryAndIndependentPresence() => InWindow((window, host) =>
    {
        var face = Add(window, host, 340);
        face.Present("MODE SELECT", Three, Good(), KeySwitchStatus.Ready, true);
        window.UpdateLayout(); window.UpdateLayout();
        var baseline = MainParts(face).Select(p => RectOf(p, face)).ToArray();
        foreach (var (presence, quality, expected) in new[] { (KeyPresence.Absent, SignalQuality.Good, KeyPresence.Absent),
            (KeyPresence.Inserted, SignalQuality.Bad, KeyPresence.Unknown), (KeyPresence.Inserted, SignalQuality.Good, KeyPresence.Inserted) })
        {
            face.Present("MODE SELECT", Three, Good() with { Presence = presence, KeyQuality = quality }, KeySwitchStatus.Blocked, true, "HOST INTERLOCK");
            window.UpdateLayout(); window.UpdateLayout();
            var dial = Part<KeySwitchDial>(face, "PART_Dial");
            Assert.Equal((double?)-60d, dial.ObservedAngle); Assert.Equal(expected, dial.ObservedPresence);
            Assert.False(face.CanRemoveKey); Assert.Equal(baseline, MainParts(face).Select(p => RectOf(p, face)).ToArray());
            CheckMatrix(face, "PART_Status", "BLOCKED"); CheckGeometry(face);
        }
        const string reason = "Host denies request: pressure feedback is unavailable; verify the independent sensor quality before issuing a new request. ΔP / 位置";
        face.Present("MODE SELECT", Three, Good(), KeySwitchStatus.Blocked, false, reason);
        window.UpdateLayout(); window.UpdateLayout();
        Assert.Equal(reason, Part<TextBlock>(face, "PART_Reason").Text);
        Assert.Equal(baseline, MainParts(face).Select(p => RectOf(p, face)).ToArray()); CheckGeometry(face);
    }, width: 650, height: 700);

    private static KeySwitchFace Add(Window window, StackPanel host, double width)
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var face = new KeySwitchFace { Width = width }; host.Children.Add(face); return face;
    }

    private static void CheckMatrix(KeySwitchFace face, string name, string text)
    {
        var dial = Part<LedMatrixDial>(face, name);
        Assert.True(dial.IsEffectivelyVisible); Assert.Equal(text, dial.Text);
        Assert.Equal(LedMatrixSize.Font7x9, dial.MatrixSize); Assert.Equal(1, dial.CharacterSpacing);
        Assert.Equal(30d, dial.Bounds.Height, 2);
        var layout = LedMatrixLayout.CreateStandard(text.Length, dial.CharacterSpacing, dial.Bounds.Width, dial.Bounds.Height);
        Assert.Equal(3.2, layout.Pitch); Assert.Equal(text.Length, layout.Cells); Assert.False(layout.IsTruncated);
    }

    private static Control[] MainParts(KeySwitchFace face) => [Part<TextBlock>(face, "PART_Title"), Part<Grid>(face, "PART_Legends"),
        Part<KeySwitchDial>(face, "PART_Dial"), Part<Border>(face, "PART_Readout"), Part<Button>(face, "PART_Remove")];
    private static void CheckGeometry(KeySwitchFace face)
    {
        var parts = MainParts(face).Append(Part<TextBlock>(face, "PART_Reason")).Select(p => RectOf(p, face)).ToArray();
        Assert.All(parts, p => Assert.True(p.Width > 0 && p.Height > 0 && p.Left >= -.5 && p.Top >= -.5 && p.Right <= face.Bounds.Width + .5 && p.Bottom <= face.Bounds.Height + .5));
        for (var i = 1; i < parts.Length; i++) Assert.True(parts[i-1].Bottom <= parts[i].Top + .5);
        Assert.Equal(136d, parts[2].Height, 2);
        var position = Part<LedMatrixDial>(face, "PART_Position");
        if (position.IsEffectivelyVisible)
        {
            var gap = RectOf(Part<LedMatrixDial>(face, "PART_Status"), face).Top - RectOf(position, face).Bottom;
            Assert.InRange(gap, 8.5, 10.7); // allow layout rounding at raster DPI
        }
    }
    private static Rect RectOf(Control part, Control owner) => new(part.TranslatePoint(default, owner)!.Value, part.Bounds.Size);
    private static T Part<T>(Control parent, string name) where T : Control => Assert.Single(parent.GetVisualDescendants().OfType<T>(), p => p.Name == name);
}
