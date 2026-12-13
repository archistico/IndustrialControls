using System.Reflection;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12A1IndustrialLampTests
{
    [Theory]
    [InlineData(IndustrialLampShape.Round)]
    [InlineData(IndustrialLampShape.Square)]
    [InlineData(IndustrialLampShape.Rectangular)]
    [InlineData(IndustrialLampShape.Capsule)]
    public Task ExceptionalStatesHaveExclusivePermanentMarks(IndustrialLampShape shape) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var lamp = new IndustrialLamp { Shape = shape, LampColor = IndustrialLampColor.Green, ShowLabel = false, Width = 52, Height = 52 };
        host.Children.Add(lamp);
        window.UpdateLayout();
        var fault = Assert.Single(lamp.GetVisualDescendants().OfType<Border>(), b => b.Name == "PART_FaultMarker");
        var unavailable = Assert.Single(lamp.GetVisualDescendants().OfType<Border>(), b => b.Name == "PART_UnavailableMarker");
        foreach (var on in new[] { false, true })
        {
            lamp.IsOn = on;
            foreach (var state in new[] { IndustrialLampState.Fault, IndustrialLampState.Unavailable, IndustrialLampState.Normal })
            {
                lamp.State = state;
                window.UpdateLayout();
                Assert.Equal(state == IndustrialLampState.Fault, fault.IsVisible);
                Assert.Equal(state == IndustrialLampState.Unavailable, unavailable.IsVisible);
                Assert.Equal(on, lamp.IsOn);
                Assert.Equal(IndustrialLampColor.Green, lamp.LampColor);
                if (state != IndustrialLampState.Normal)
                {
                    Assert.Equal(0.12, lamp.EffectiveOpacity, 6);
                    Assert.True((state == IndustrialLampState.Fault ? fault : unavailable).Bounds.Width > 0);
                }
            }
        }
    });

    [Theory]
    [InlineData(IndustrialLampColor.Red)]
    [InlineData(IndustrialLampColor.Amber)]
    [InlineData(IndustrialLampColor.Yellow)]
    [InlineData(IndustrialLampColor.Green)]
    [InlineData(IndustrialLampColor.Blue)]
    [InlineData(IndustrialLampColor.White)]
    public void LowGlowContrastImprovesAndNominalAppearanceIsPreserved(IndustrialLampColor color)
    {
        var lamp = new IndustrialLamp { LampColor = color, GlowIntensity = 0 };
        var inactive = Assert.IsType<SolidColorBrush>(lamp.InactiveBrush).Color;
        var active = Assert.IsType<SolidColorBrush>(lamp.ActiveBrush).Color;
        var off = lamp.EffectiveOpacity;
        lamp.IsOn = true;
        var on = lamp.EffectiveOpacity;
        Assert.Equal(0.0, lamp.GlowIntensity);
        Assert.Equal(0.05, off, 6);
        Assert.Equal(0.65, on, 6);
        // Reference sRGB alpha blend; not a measurement of the actual rendered screen.
        Assert.True(Contrast(active, inactive, on, off) >= 2.5);
        Assert.True(Contrast(active, inactive, on, off) > Contrast(active, inactive, 0.45, 0.28));
        lamp.GlowIntensity = 0.85;
        Assert.Equal(0.9175, lamp.EffectiveOpacity, 6);
        lamp.IsOn = false;
        Assert.Equal(0.28, lamp.EffectiveOpacity, 6);
        lamp.GlowIntensity = 1;
        lamp.IsOn = true;
        Assert.Equal(1.0, lamp.EffectiveOpacity, 6);
    }

    [Fact]
    public Task ExceptionalStatesStopBlinkingAndRecoveryRestoresRequestedBlinking() => InWindow((window, host) =>
    {
        var lamp = new IndustrialLamp { IsOn = true, State = IndustrialLampState.BlinkingFast };
        var timer = Assert.Single(typeof(IndustrialLamp).GetFields(BindingFlags.Instance | BindingFlags.NonPublic)
            .Select(f => f.GetValue(lamp)).OfType<DispatcherTimer>());
        host.Children.Add(lamp);
        Assert.True(timer.IsEnabled);
        Assert.Equal(TimeSpan.FromMilliseconds(220), timer.Interval);
        lamp.State = IndustrialLampState.Fault;
        Assert.False(timer.IsEnabled);
        Assert.Equal(0.12, lamp.EffectiveOpacity, 6);
        lamp.State = IndustrialLampState.Unavailable;
        Assert.False(timer.IsEnabled);
        lamp.State = IndustrialLampState.BlinkingSlow;
        Assert.True(timer.IsEnabled);
        Assert.Equal(TimeSpan.FromMilliseconds(650), timer.Interval);
        host.Children.Remove(lamp);
        Assert.False(timer.IsEnabled);
        lamp.State = IndustrialLampState.BlinkingFast;
        Assert.False(timer.IsEnabled);
    });

    private static double Contrast(Color active, Color inactive, double on, double off)
    {
        double L(double opacity)
        {
            static double Linear(double channel) => channel <= 0.04045 ? channel / 12.92 : Math.Pow((channel + 0.055) / 1.055, 2.4);
            double Blend(byte a, byte b) => Linear((a * opacity + b * (1 - opacity)) / 255.0);
            return 0.2126 * Blend(active.R, inactive.R) + 0.7152 * Blend(active.G, inactive.G) + 0.0722 * Blend(active.B, inactive.B);
        }
        return (L(on) + 0.05) / (L(off) + 0.05);
    }
}
