using System.Collections.ObjectModel;
using Avalonia;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>A bindable, independently measured channel. Update on the Avalonia UI thread.</summary>
public sealed class LevelMeterChannel : AvaloniaObject
{
    public static readonly StyledProperty<string> LabelProperty = AvaloniaProperty.Register<LevelMeterChannel, string>(nameof(Label), "CH");
    public static readonly StyledProperty<double> ValueProperty = AvaloniaProperty.Register<LevelMeterChannel, double>(nameof(Value), double.NaN);
    public static readonly StyledProperty<SignalQuality> QualityProperty = AvaloniaProperty.Register<LevelMeterChannel, SignalQuality>(nameof(Quality), SignalQuality.Good, validate: v => Enum.IsDefined(v));
    public string Label { get => GetValue(LabelProperty); set => SetValue(LabelProperty, value); }
    public double Value { get => GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    public SignalQuality Quality { get => GetValue(QualityProperty); set => SetValue(QualityProperty, value); }
}

/// <summary>Observable channel collection, replaceable by binding.</summary>
public sealed class LevelMeterChannelCollection : ObservableCollection<LevelMeterChannel> { }
