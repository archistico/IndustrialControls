using Avalonia.Controls;

namespace IndustrialControls.Avalonia.Demo;

// Demo-only composition: created by compiled AXAML, independent of generated name fields.
public sealed class StackLightDemoView : ContentControl
{
    public StackLightDemoView() => Content = StackLightDemo.CreateContent();

    // Preserve the standard ContentControl template and the original host layout.
    protected override Type StyleKeyOverride => typeof(ContentControl);
}
