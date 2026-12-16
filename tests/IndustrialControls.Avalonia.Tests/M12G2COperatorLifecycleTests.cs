using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12G2COperatorLifecycleTests
{
    [Theory]
    [InlineData("interlock")]
    [InlineData("limits")]
    [InlineData("cancel")]
    public Task SliderInvalidationDuringReleaseNotificationSuppressesCommit(string change) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var slider = new IndustrialSlider { Value = 50, Minimum = 0, Maximum = 100, DeferOperatorCommit = true };
        host.Children.Add(slider);
        window.UpdateLayout();
        Assert.True(slider.Focus());
        int commits = 0;
        slider.ValueCommitted += (_, _) => commits++;
        window.KeyPressQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
        Assert.True(slider.IsOperatorGestureActive);
        Assert.NotEqual(slider.Value, slider.PreviewValue);
        slider.PropertyChanged += (_, e) =>
        {
            if (e.Property != IndustrialSlider.IsOperatorGestureActiveProperty || slider.IsOperatorGestureActive) return;
            if (change == "interlock") { slider.IsInterlocked = true; slider.IsInterlocked = false; }
            else if (change == "limits") slider.OperatorMaximum = 90;
            else slider.CancelOperatorGesture();
        };
        window.KeyReleaseQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
        Assert.Equal(0, commits);
        Assert.Equal(50, slider.Value);
        Assert.False(slider.IsOperatorGestureActive);
    });

    [Fact]
    public Task SliderReleaseRejectsReentrantExplicitCommit() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var slider = new IndustrialSlider { Value = 50, Minimum = 0, Maximum = 100, DeferOperatorCommit = true };
        host.Children.Add(slider);
        window.UpdateLayout();
        Assert.True(slider.Focus());
        int commits = 0;
        bool? nested = null;
        slider.ValueCommitted += (_, _) => commits++;
        window.KeyPressQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
        Assert.True(slider.IsOperatorGestureActive);
        var expected = slider.PreviewValue;
        slider.PropertyChanged += (_, e) =>
        {
            if (e.Property == IndustrialSlider.IsOperatorGestureActiveProperty && !slider.IsOperatorGestureActive)
                nested = slider.TryCommitOperatorValue(80);
        };
        window.KeyReleaseQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
        Assert.Equal(false, nested);
        Assert.Equal(expected, slider.Value);
        Assert.Equal(1, commits);
    });

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public Task HiddenKnobDiscardsStagedSet(bool hideAncestor) => InWindow((window, host) =>
    {
        var knob = new IndustrialKnob { Value = 50, IsCommandEnabled = true, RequireSet = true };
        host.Children.Add(knob);
        window.UpdateLayout();
        int requests = 0;
        knob.ValueRequested += (_, _) => requests++;
        Assert.True(knob.TryRequestValue(70));
        if (hideAncestor) host.IsVisible = false;
        else knob.IsVisible = false;
        Assert.Null(knob.PreviewValue);
        Assert.False(knob.TryConfirm());
        Assert.Equal(0, requests);
        Assert.Equal(50, knob.Value);
    });

    [Fact]
    public Task SpringReturnInterlockCannotRearmHeldKey() => InWindow((window, host) =>
    {
        var spring = new SpringReturnSwitch();
        host.Children.Add(spring);
        window.UpdateLayout();
        Assert.True(spring.Focus());
        window.KeyPressQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
        Assert.Equal(SpringReturnPosition.Right, spring.Position);
        spring.IsInterlocked = true;
        spring.IsInterlocked = false;
        window.KeyPressQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
        Assert.Equal(SpringReturnPosition.Center, spring.Position);
        window.KeyReleaseQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
        window.KeyPressQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
        Assert.Equal(SpringReturnPosition.Right, spring.Position);
        window.KeyReleaseQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
        Assert.Equal(SpringReturnPosition.Center, spring.Position);
    });

    [Fact]
    public Task HiddenAncestorReleasesMomentaryCommand() => InWindow((window, host) =>
    {
        var spring = new SpringReturnSwitch();
        host.Children.Add(spring);
        window.UpdateLayout();
        Assert.True(spring.PressRight());
        host.IsVisible = false;
        Assert.Equal(SpringReturnPosition.Center, spring.Position);
    });
}
