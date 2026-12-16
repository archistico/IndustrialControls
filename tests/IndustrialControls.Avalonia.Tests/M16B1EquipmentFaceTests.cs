using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M16B1EquipmentFaceTests
{
    public static IEnumerable<object[]> Observations()
    {
        foreach (var kind in Enum.GetValues<EquipmentKind>())
        foreach (var state in Enum.GetValues<EquipmentState>())
        foreach (var quality in Enum.GetValues<SignalQuality>())
            yield return [(int)kind, (int)state, (int)quality];
    }

    [Theory]
    [MemberData(nameof(Observations))]
    public Task AllStatesAndQualitiesRemainIndependent(int kind, int state, int quality) => InWindow((window, host) =>
    {
        var snapshot = new EquipmentSnapshot((EquipmentState)state, (SignalQuality)quality, 1450, SignalQuality.Good);
        var clock = SharedDispatcherClock.For(window.Dispatcher);
        var before = clock.ActiveCount;
        var face = Add(window, host, (EquipmentKind)kind, snapshot);
        Assert.Same(snapshot, face.Snapshot);
        Assert.Equal((EquipmentKind)kind, face.Dial.Kind);
        Assert.Equal(snapshot.Pilot, face.Pilot.Pilot);
        Assert.Equal(snapshot.Marker, face.Pilot.Marker);
        Assert.Equal(snapshot.StateText, face.State.Text);
        Assert.Equal(snapshot.StateQualityText, face.StateQuality.Text);
        Assert.Equal(" 1450 rpm", face.Speed.Text);
        Assert.Equal("GOOD", face.SpeedQuality.Text);
        Assert.Equal(snapshot.StatusSummary, face.StatusSummary);
        if (quality != (int)SignalQuality.Good)
            Assert.Equal(Color.Parse("#454D4E"), face.Pilot.LensColor);
        Assert.Equal(before, clock.ActiveCount);
        CheckGeometry(face);
    }, width: 500, height: 700);

    [Theory]
    [InlineData(0d, 0, "    0 rpm", "GOOD")]
    [InlineData(1450.5, 0, " 1451 rpm", "GOOD")]
    [InlineData(99999.5, 0, "----- rpm", "OVERFLOW")]
    [InlineData(null, 0, "----- rpm", "UNAVAILABLE")]
    [InlineData(100d, 1, "----- rpm", "UNCERTAIN")]
    [InlineData(100d, 2, "----- rpm", "BAD")]
    [InlineData(100d, 3, "----- rpm", "UNAVAILABLE")]
    public Task SpeedUsesFixedFiveCellsAndIndependentQuality(double? rpm, int quality, string text, string status) => InWindow((window, host) =>
    {
        var snapshot = new EquipmentSnapshot(EquipmentState.Running, SignalQuality.Good, rpm, (SignalQuality)quality);
        var face = Add(window, host, EquipmentKind.Motor, snapshot);
        Assert.Equal(text, face.Speed.Text);
        Assert.Equal(status, face.SpeedQuality.Text);
        Assert.Equal(5, face.Speed.Frame().Glyphs.Length);
        Assert.Equal("rpm", face.Speed.Frame().Unit);
        Assert.Equal(EquipmentPilot.Green, face.Pilot.Pilot);
        Assert.Equal("RUNNING", face.State.Text);
        CheckGeometry(face);
    }, width: 500, height: 700);

    [Theory]
    [InlineData(0)] [InlineData(1)] [InlineData(2)]
    public Task HideSpeedOnlyRemovesSpeedBands(int kind) => InWindow((window, host) =>
    {
        var snapshot = new EquipmentSnapshot(EquipmentState.Fault, SignalQuality.Good, 0, SignalQuality.Good);
        var face = Add(window, host, (EquipmentKind)kind, snapshot);
        var initial = face.Bounds.Height;
        var body = face.Dial.Bounds.Size;
        face.Present("TEST", (EquipmentKind)kind, snapshot, false); Layout(window);
        Assert.False(face.SpeedGroup.IsVisible);
        Assert.False(face.SpeedQualityGroup.IsVisible);
        Assert.True(face.Bounds.Height < initial);
        Assert.Equal(body, face.Dial.Bounds.Size);
        Assert.Equal(snapshot.StatusSummary, face.StatusSummary);
        Assert.Equal("FAULT", face.State.Text);
        face.Present("TEST", (EquipmentKind)kind, snapshot, true); Layout(window);
        Assert.True(face.SpeedGroup.IsVisible); Assert.True(face.SpeedQualityGroup.IsVisible);
        CheckGeometry(face);
    }, width: 500, height: 700);

    [Fact]
    public Task LongTitleWrapsWithoutShrinkingReadouts() => InWindow((window, host) =>
    {
        var face = Add(window, host, EquipmentKind.Fan, EquipmentSnapshot.Default);
        var h = face.TitlePart.Bounds.Height;
        face.Present(string.Concat(Enumerable.Repeat("Maintenance observation / long host title ", 6)),
            EquipmentKind.Fan, EquipmentSnapshot.Default, true); Layout(window);
        Assert.True(face.TitlePart.Bounds.Height > h);
        CheckGeometry(face);
    }, width: 500, height: 900);

    [Fact]
    public Task InvalidPresentationIsAtomic() => InWindow((window, host) =>
    {
        var face = Add(window, host, EquipmentKind.Pump, EquipmentSnapshot.Default);
        Assert.Throws<ArgumentOutOfRangeException>(() => face.Present("INVALID", (EquipmentKind)99, EquipmentSnapshot.Default, false));
        Assert.Equal("TEST", face.TitlePart.Text);
        Assert.Equal(EquipmentKind.Pump, face.Dial.Kind);
        Assert.True(face.SpeedGroup.IsVisible);
    }, width: 500, height: 700);

    [Fact]
    public void SharedDrawingResourcesAreImmutable()
    {
        foreach (var type in new[] { typeof(EquipmentFace), typeof(EquipmentDial), typeof(EquipmentPilotDial) })
        foreach (var field in type.GetFields(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static))
        {
            if (typeof(IBrush).IsAssignableFrom(field.FieldType))
                Assert.IsType<global::Avalonia.Media.Immutable.ImmutableSolidColorBrush>(field.GetValue(null));
            if (typeof(IPen).IsAssignableFrom(field.FieldType))
                Assert.IsType<global::Avalonia.Media.Immutable.ImmutablePen>(field.GetValue(null));
        }
    }

    private static EquipmentFace Add(Window window, StackPanel host, EquipmentKind kind, EquipmentSnapshot snapshot)
    {
        var face = new EquipmentFace(); face.Present("TEST", kind, snapshot, true);
        host.Children.Add(face); Layout(window); return face;
    }
    private static void Layout(Window window) { Dispatcher.UIThread.RunJobs(); window.UpdateLayout(); }
    private static void CheckGeometry(EquipmentFace face)
    {
        Assert.Equal(392, face.Bounds.Width, 1);
        Assert.Equal(EquipmentDial.NominalSize, face.Dial.Bounds.Size);
        Assert.False(face.Focusable); Assert.False(face.IsHitTestVisible);
        foreach (var part in new Control[] { face.TitlePart, face.Dial, face.Pilot, face.Speed, face.State, face.StateQuality, face.SpeedQuality })
        {
            Assert.NotNull(TopLevel.GetTopLevel(part));
            var p = part.TranslatePoint(default, face)!.Value;
            Assert.True(p.X >= -.5 && p.Y >= -.5 && p.X + part.Bounds.Width <= face.Bounds.Width + .5 && p.Y + part.Bounds.Height <= face.Bounds.Height + .5);
            Assert.True(part.Bounds.Width > 0 && part.Bounds.Height > 0);
        }
        Rect Relative(Control part) => new(part.TranslatePoint(default, face)!.Value, part.Bounds.Size);
        Assert.True(Relative(face.Dial).Right <= Relative(face.Speed).Left + .5);
        Assert.True(Relative(face.Pilot).Bottom <= Relative(face.Speed).Top + .5);
        Assert.True(Relative(face.Dial).Bottom <= Relative(face.State).Top + .5);
        Assert.True(Relative(face.State).Bottom <= Relative(face.StateQuality).Top + .5);
        Assert.True(Relative(face.StateQuality).Bottom <= Relative(face.SpeedQuality).Top + .5);
        foreach (var row in new[] { face.State, face.StateQuality, face.SpeedQuality })
        {
            Assert.Equal(LedMatrixSize.Font7x9, row.MatrixSize);
            var layout = LedMatrixLayout.CreateStandard(11, row.CharacterSpacing, row.Bounds.Width, row.Bounds.Height);
            Assert.False(layout.IsTruncated); Assert.Equal(11, layout.Cells); Assert.Equal(3.2, layout.Pitch);
        }
    }
}
