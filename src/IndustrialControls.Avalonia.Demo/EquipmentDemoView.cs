using Avalonia.Controls;

namespace IndustrialControls.Avalonia.Demo;

// Compiled AXAML creates the actual demo content; no generated-name access in MainWindow's constructor.
public sealed class EquipmentDemoView : ContentControl
{
    public EquipmentDemoView() => Content = EquipmentDemo.CreateContent();
    protected override Type StyleKeyOverride => typeof(ContentControl);
}
