using Avalonia.Controls.Primitives;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Demo;

public sealed partial class MainWindow
{
    private void InitializeLevelMeters()
    {
        var peakChannel = new LevelMeterChannel { Label = string.Empty, Value = MeterDemoValue.Value };
        MeterPeak.Channels = new() { peakChannel };
        MeterDemoValue.PropertyChanged += (_, e) =>
        {
            if (e.Property == RangeBase.ValueProperty)
                peakChannel.Value = MeterDemoValue.Value;
        };
        MeterStereo.Channels = new()
        {
            new() { Label = string.Empty, Value = -15 }, new() { Label = string.Empty, Value = -2 }
        };
        MeterContinuous.Channels = new() { new() { Label = string.Empty, Value = 83.5 } };
        MeterQuality.Channels = new()
        {
            new() { Label = "NORMAL", Value = 42 },
            new() { Label = "OVERLOAD", Value = 108 },
            new() { Label = "UNCERTAIN", Value = 65, Quality = SignalQuality.Uncertain },
            new() { Label = "BAD", Value = 75, Quality = SignalQuality.Bad },
            new() { Label = "UNAVAILABLE", Quality = SignalQuality.Unavailable }
        };
    }
}
