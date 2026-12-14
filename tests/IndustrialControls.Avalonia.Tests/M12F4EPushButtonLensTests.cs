using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12F4EPushButtonLensTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public Task OnlyCapMovesAndLampIsIndependent(bool latched, bool on) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var button = new IlluminatedPushButton { Content = "ENABLE", SecondaryCaption = "TOGGLE", Width = 200,
            ActionMode = IlluminatedPushButtonMode.Toggle, LampColor = IndustrialLampColor.Amber };
        host.Children.Add(button); window.UpdateLayout();
        var bezel = Part<Grid>(button, "PART_Bezel");
        var face = Part<Border>(button, "PART_ButtonFace");
        var plate = Part<Border>(button, "PART_CaptionPlate");
        var lamp = Part<IndustrialLamp>(button, "PART_PushButtonLens");
        var material = Part<Border>(lamp, "PART_CapMaterial");
        var light = Part<Border>(lamp, "PART_CapLight");
        var initial = (bezel.Bounds, face.Bounds, plate.Bounds, button.Bounds);
        button.IsLatched = latched; button.IsLampOn = on; window.UpdateLayout();
        Assert.Equal(initial, (bezel.Bounds, face.Bounds, plate.Bounds, button.Bounds));
        Assert.Equal(new Size(74, 74), bezel.Bounds.Size);
        Assert.Equal(new Size(56, 56), face.Bounds.Size);
        Assert.Equal(face.Bounds.Size, light.Bounds.Size);
        Assert.Same(lamp.InactiveBrush, material.Background);
        Assert.Same(lamp.ActiveBrush, light.Background);
        Assert.Equal(on ? 1d : 0d, light.Opacity, 6);
        Assert.Equal(latched ? .656 : 1d, lamp.RenderTransform?.Value.M11 ?? 1d, 6);
        Assert.Equal(latched ? .656 : 1d, lamp.RenderTransform?.Value.M22 ?? 1d, 6);
        Assert.False(Part<Border>(button, "PART_CapShadow").IsVisible);
        Assert.Equal(0d, face.RenderTransform?.Value.M31 ?? 0d, 6);
        Assert.Equal(0d, face.RenderTransform?.Value.M32 ?? 0d, 6);
        Assert.Equal(on, lamp.IsOn);
    }, width: 500, height: 350);

    [Theory]
    [InlineData(IndustrialLampState.Normal)]
    [InlineData(IndustrialLampState.Fault)]
    [InlineData(IndustrialLampState.Unavailable)]
    public Task DiagnosticMarksAndFeedbackPreserved(IndustrialLampState state) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var button = new IlluminatedPushButton { Content = "START", IsLampOn = true, LampState = state };
        host.Children.Add(button); window.UpdateLayout();
        var lamp = Part<IndustrialLamp>(button, "PART_PushButtonLens");
        Assert.Equal(state, lamp.State);
        Assert.Equal(state == IndustrialLampState.Fault, Part<Border>(lamp, "PART_FaultMarker").IsVisible);
        Assert.Equal(state == IndustrialLampState.Unavailable, Part<Border>(lamp, "PART_UnavailableMarker").IsVisible);
        Assert.Equal(state == IndustrialLampState.Normal ? 1d : 0d, Part<Border>(lamp, "PART_CapLight").Opacity, 6);
        Assert.True(button.IsLampOn);
    });

    [Theory]
    [InlineData(132, "START", "MOMENTARY")]
    [InlineData(240, "RUN / PAUSE", "START PERMISSIVE MISSING")]
    public Task BezelAndLegendFitWithoutOverlap(double width, string content, string secondary) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var button = new IlluminatedPushButton { Content = content, SecondaryCaption = secondary, Width = width,
            HorizontalAlignment = HorizontalAlignment.Left, IsInterlocked = true, InterlockReason = "MISSING PERMISSIVE" };
        host.Children.Add(button); window.UpdateLayout();
        var bezel = Part<Grid>(button, "PART_Bezel");
        var plate = Part<Border>(button, "PART_CaptionPlate");
        var face = Part<Border>(button, "PART_ButtonFace");
        var b = new Rect(bezel.TranslatePoint(default, button)!.Value, bezel.Bounds.Size);
        var p = new Rect(plate.TranslatePoint(default, button)!.Value, plate.Bounds.Size);
        var f = new Rect(face.TranslatePoint(default, button)!.Value, face.Bounds.Size);
        Assert.True(b.Bottom + 5.9 <= p.Top);
        Assert.True(f.Left >= b.Left && f.Right <= b.Right && f.Top >= b.Top && f.Bottom <= b.Bottom);
        Assert.True(p.Left >= 0 && p.Right <= button.Bounds.Width && p.Bottom <= button.Bounds.Height);
        Assert.False(button.CanInvoke);
    }, width: 500, height: 400);

    [Fact]
    public Task StandaloneLampKeepsItsOwnTemplate() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var lamp = new IndustrialLamp { IsOn = true, Width = 52, ShowLabel = false };
        host.Children.Add(lamp); window.UpdateLayout();
        Assert.DoesNotContain(lamp.GetVisualDescendants().OfType<Border>(), b => b.Name == "PART_CapMaterial");
        Assert.Equal(.9175, lamp.EffectiveOpacity, 6);
    });

    [Theory]
    [InlineData(IndustrialLampColor.Red)]
    [InlineData(IndustrialLampColor.Green)]
    [InlineData(IndustrialLampColor.Amber)]
    [InlineData(IndustrialLampColor.Yellow)]
    [InlineData(IndustrialLampColor.Blue)]
    [InlineData(IndustrialLampColor.White)]
    public Task AllLensColorsUseFullOpticalRange(IndustrialLampColor color) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var button = new IlluminatedPushButton { Content = "TEST", LampColor = color };
        host.Children.Add(button); window.UpdateLayout();
        var lamp = Part<IndustrialLamp>(button, "PART_PushButtonLens");
        var light = Part<Border>(lamp, "PART_CapLight");
        Assert.Equal(0d, light.Opacity, 6);
        button.IsLampOn = true; window.UpdateLayout();
        Assert.Equal(1d, light.Opacity, 6);
        Assert.Same(lamp.ActiveBrush, light.Background);
        Assert.Equal(.9175, lamp.EffectiveOpacity, 6);
        button.IsLampOn = false; window.UpdateLayout();
        Assert.Equal(0d, light.Opacity, 6);
        Assert.Equal(.28, lamp.EffectiveOpacity, 6);
    });

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public Task CommandAvailabilityDoesNotDimFeedbackOrResetLatch(bool on, bool latched) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var button = new IlluminatedPushButton { Content = "ENABLE", IsLampOn = on, IsLatched = latched,
            ActionMode = IlluminatedPushButtonMode.Toggle };
        host.Children.Add(button); window.UpdateLayout();
        var lamp = Part<IndustrialLamp>(button, "PART_PushButtonLens");
        var light = Part<Border>(lamp, "PART_CapLight");
        var status = Part<TextBlock>(button, "PART_CommandStatus");
        Assert.Equal("COMMAND AVAILABLE", status.Text);
        foreach (var interlock in new[] { false, true })
        {
            button.IsEnabled = interlock; button.IsInterlocked = interlock; window.UpdateLayout();
            Assert.False(button.CanInvoke);
            Assert.Equal(1d, button.Opacity, 6);
            Assert.Equal(on ? 1d : 0d, light.Opacity, 6);
            Assert.Equal(latched ? .656 : 1d, lamp.RenderTransform?.Value.M11 ?? 1d, 6);
            Assert.Equal(latched ? .656 : 1d, lamp.RenderTransform?.Value.M22 ?? 1d, 6);
            Assert.True(status.IsVisible);
            Assert.Equal(button.StatusText, status.Text);
            Assert.Equal(on, button.IsLampOn);
            Assert.Equal(latched, button.IsLatched);
        }
        button.IsInterlocked = false; window.UpdateLayout();
        Assert.True(button.CanInvoke);
        Assert.Equal("COMMAND AVAILABLE", status.Text);
    });

    private static T Part<T>(Control parent, string name) where T : Control =>
        Assert.Single(parent.GetVisualDescendants().OfType<T>(), c => c.Name == name);
}
