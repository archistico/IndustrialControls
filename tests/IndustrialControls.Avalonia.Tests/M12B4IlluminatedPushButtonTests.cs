using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12B4IlluminatedPushButtonTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public Task LatchAndLampAreIndependentInTemplate(bool latched, bool lampOn) => InWindow((window, host) =>
    {
        var (button, face, lamp, sibling) = Prepare(window, host);
        var bounds = button.Bounds;
        var desired = button.DesiredSize;
        var faceBounds = face.Bounds;
        var siblingBounds = sibling.Bounds;
        var padding = button.Padding;
        button.ActionMode = IlluminatedPushButtonMode.Toggle;
        button.IsLatched = latched;
        button.IsLampOn = lampOn;
        window.UpdateLayout();
        AssertMechanicalCue(face, lamp, latched);
        Assert.Equal(lampOn, lamp.IsOn);
        Assert.Equal(bounds, button.Bounds);
        Assert.Equal(desired, button.DesiredSize);
        Assert.Equal(faceBounds, face.Bounds);
        Assert.Equal(siblingBounds, sibling.Bounds);
        Assert.Equal(padding, button.Padding);
        Assert.Contains(latched ? "MECHANICAL LATCHED" : "MECHANICAL RELEASED",
            AutomationProperties.GetHelpText(button) ?? string.Empty);
        button.IsLampOn = !lampOn;
        window.UpdateLayout();
        AssertMechanicalCue(face, lamp, latched);
        Assert.Equal(!lampOn, lamp.IsOn);
        button.IsLatched = !latched;
        window.UpdateLayout();
        AssertMechanicalCue(face, lamp, !latched);
        Assert.Equal(!lampOn, lamp.IsOn);
    });

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public Task PointerPressDoesNotReflowAndIsSuppressedWhenInterlocked(bool interlocked) => InWindow((window, host) =>
    {
        var (button, face, lamp, sibling) = Prepare(window, host);
        button.IsInterlocked = interlocked;
        button.IsLampOn = true;
        window.UpdateLayout();
        var bounds = button.Bounds;
        var desired = button.DesiredSize;
        var faceBounds = face.Bounds;
        var siblingBounds = sibling.Bounds;
        var padding = button.Padding;
        int clicks = 0;
        button.Click += (_, _) => clicks++;
        var point = new Point(20, 20);
        window.MouseDown(point, MouseButton.Left, RawInputModifiers.None);
        window.UpdateLayout();
        AssertMechanicalCue(face, lamp, !interlocked);
        Assert.Equal(bounds, button.Bounds);
        Assert.Equal(desired, button.DesiredSize);
        Assert.Equal(faceBounds, face.Bounds);
        Assert.Equal(siblingBounds, sibling.Bounds);
        Assert.Equal(padding, button.Padding);
        Assert.True(lamp.IsOn);
        window.MouseUp(point, MouseButton.Left, RawInputModifiers.None);
        window.UpdateLayout();
        AssertMechanicalCue(face, lamp, false);
        Assert.Equal(interlocked ? 0 : 1, clicks);
        Assert.False(button.IsLatched);
        Assert.True(lamp.IsOn);
    });

    [Fact]
    public Task ExistingMechanicalLatchSurvivesInterlockAndModeChanges() => InWindow((window, host) =>
    {
        var (button, face, lamp, _) = Prepare(window, host);
        button.ActionMode = IlluminatedPushButtonMode.Toggle;
        button.IsLatched = true;
        button.IsLampOn = false;
        button.IsInterlocked = true;
        window.UpdateLayout();
        AssertMechanicalCue(face, lamp, true);
        Assert.False(button.TryInvoke());
        Assert.True(button.IsLatched);
        Assert.False(lamp.IsOn);
        button.ActionMode = IlluminatedPushButtonMode.Momentary;
        window.UpdateLayout();
        AssertMechanicalCue(face, lamp, false);
        Assert.True(button.IsLatched); // presentation does not rewrite host state
        button.ActionMode = IlluminatedPushButtonMode.Toggle;
        window.UpdateLayout();
        AssertMechanicalCue(face, lamp, true);
    });

    [Fact]
    public Task AcceptedToggleUpdatesMechanicalFaceButNotProcessLamp() => InWindow((window, host) =>
    {
        var (button, face, lamp, _) = Prepare(window, host);
        button.ActionMode = IlluminatedPushButtonMode.Toggle;
        button.IsLampOn = true;
        int clicks = 0;
        button.Click += (_, _) => clicks++;
        Assert.True(button.TryInvoke());
        window.UpdateLayout();
        AssertMechanicalCue(face, lamp, true);
        Assert.True(lamp.IsOn);
        Assert.True(button.TryInvoke());
        window.UpdateLayout();
        AssertMechanicalCue(face, lamp, false);
        Assert.True(lamp.IsOn);
        Assert.Equal(2, clicks);
    });

    [Fact]
    public void TitleNamesComplexContentWithoutChangingIt()
    {
        var content = new StackPanel();
        var button = new IlluminatedPushButton { Content = content };
        Assert.Equal("IlluminatedPushButton", AutomationProperties.GetName(button));
        button.Title = " Remote selection ";
        Assert.Equal("Remote selection", AutomationProperties.GetName(button));
        Assert.Equal("IlluminatedPushButton.Remote-selection", AutomationProperties.GetAutomationId(button));
        Assert.Same(content, button.Content);
        button.Content = "START";
        Assert.Equal("Remote selection", AutomationProperties.GetName(button));
        button.Title = " ";
        Assert.Equal("START", AutomationProperties.GetName(button));
    }

    [Fact]
    public void HostAutomationNameAndBindingRetainPriority()
    {
        var button = new IlluminatedPushButton { Content = "START", Title = "Generated" };
        var source = new TextBlock { Text = "HOST NAME" };
        using (button.Bind(AutomationProperties.NameProperty, source.GetObservable(TextBlock.TextProperty)))
        {
            button.Title = "Updated";
            button.IsLatched = true;
            Assert.Equal("HOST NAME", AutomationProperties.GetName(button));
            source.Text = "HOST UPDATED";
            Assert.Equal("HOST UPDATED", AutomationProperties.GetName(button));
        }
        Assert.Equal("Updated", AutomationProperties.GetName(button));
    }

    private static (IlluminatedPushButton Button, Border Face, IndustrialLamp Lamp, TextBlock Sibling)
        Prepare(Window window, StackPanel host)
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var button = new IlluminatedPushButton { Content = "START", HorizontalAlignment = HorizontalAlignment.Left };
        var sibling = new TextBlock { Text = "Sibling" };
        host.Children.AddRange([button, sibling]);
        window.UpdateLayout();
        var face = Assert.Single(button.GetVisualDescendants().OfType<Border>(), x => x.Name == "PART_ButtonFace");
        var lamp = Assert.Single(button.GetVisualDescendants().OfType<IndustrialLamp>());
        return (button, face, lamp, sibling);
    }

    private static void AssertMechanicalCue(Border face, IndustrialLamp lamp, bool inset)
    {
        Assert.Equal(0d, face.RenderTransform?.Value.M31 ?? 0d, 10);
        Assert.Equal(0d, face.RenderTransform?.Value.M32 ?? 0d, 10);
        Assert.Equal(inset ? .656d : 1d, lamp.RenderTransform?.Value.M11 ?? 1d, 10);
        Assert.Equal(inset ? .656d : 1d, lamp.RenderTransform?.Value.M22 ?? 1d, 10);
    }
}
