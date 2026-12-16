using Avalonia.Controls.Primitives;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Demo;

public sealed partial class MainWindow
{
    private void InitializeLevelMeters()
    {
        var peakChannel = new LevelMeterChannel { Label = string.Empty, Value = MeterDemoValue.Value };
        MeterCompactPeak.Channels = MeterPeak.Channels = new() { peakChannel };
        MeterDemoValue.PropertyChanged += (_, e) =>
        {
            if (e.Property == RangeBase.ValueProperty)
                peakChannel.Value = MeterDemoValue.Value;
        };
        MeterCompactStereo.Channels = MeterStereo.Channels = new()
        {
            new() { Label = string.Empty, Value = -15 }, new() { Label = string.Empty, Value = -2 }
        };
        MeterCompactContinuous.Channels = MeterContinuous.Channels = new() { new() { Label = string.Empty, Value = 83.5 } };
        var horizontalLevel = new LevelMeterChannel { Label = string.Empty, Value = HorizontalDemoValue.Value };
        var horizontalChannels = new LevelMeterChannelCollection { horizontalLevel };
        HorizontalPeak.Channels = HorizontalCompactPeak.Channels = horizontalChannels;
        HorizontalContinuous.Channels = HorizontalCompactContinuous.Channels = horizontalChannels;
        HorizontalDemoValue.PropertyChanged += (_, e) =>
        {
            if (e.Property == RangeBase.ValueProperty)
                horizontalLevel.Value = HorizontalDemoValue.Value;
        };
        HorizontalStereo.Channels = HorizontalCompactStereo.Channels = new()
        {
            new() { Label = "L", Value = -8 }, new() { Label = "R", Value = -2 }
        };
        MeterCompactQuality.Channels = MeterQuality.Channels = new()
        {
            new() { Label = "NORMAL", Value = 42 },
            new() { Label = "OVERLOAD", Value = 108 },
            new() { Label = "UNCERTAIN", Value = 65, Quality = SignalQuality.Uncertain },
            new() { Label = "BAD", Value = 75, Quality = SignalQuality.Bad },
            new() { Label = "UNAVAILABLE", Quality = SignalQuality.Unavailable }
        };
    }
}
