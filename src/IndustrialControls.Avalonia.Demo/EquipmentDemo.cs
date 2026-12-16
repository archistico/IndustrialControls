using System.ComponentModel;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Layout;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Demo;

// Synthetic independent observations only; never infer or command a process transition.
internal sealed class EquipmentDemoHost(EquipmentSnapshot snapshot) : INotifyPropertyChanged
{
    private EquipmentSnapshot _snapshot = snapshot;
    private bool _showSpeed = true;
    public event PropertyChangedEventHandler? PropertyChanged;
    public EquipmentSnapshot Snapshot { get => _snapshot; private set => Change(ref _snapshot, value); }
    public bool ShowSpeed { get => _showSpeed; set => Change(ref _showSpeed, value); }
    public string Summary => Snapshot.StatusSummary;

    private void Change<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return;
        field = value;
        PropertyChanged?.Invoke(this, new(name));
        if (name == nameof(Snapshot)) PropertyChanged?.Invoke(this, new(nameof(Summary)));
    }

    internal void ObserveState(EquipmentState state) => Snapshot = new(state, Snapshot.StateQuality, Snapshot.SpeedRpm, Snapshot.SpeedQuality);
    internal void ObserveStateQuality(SignalQuality quality) => Snapshot = new(Snapshot.State, quality, Snapshot.SpeedRpm, Snapshot.SpeedQuality);
    internal void ObserveSpeed(double? rpm) => Snapshot = new(Snapshot.State, Snapshot.StateQuality, rpm, Snapshot.SpeedQuality);
    internal void ObserveSpeedQuality(SignalQuality quality) => Snapshot = new(Snapshot.State, Snapshot.StateQuality, Snapshot.SpeedRpm, quality);
    internal void CycleState() => ObserveState((EquipmentState)(((int)Snapshot.State + 1) % Enum.GetValues<EquipmentState>().Length));
    internal void CycleStateQuality() => ObserveStateQuality(NextQuality(Snapshot.StateQuality));
    internal void CycleSpeedQuality() => ObserveSpeedQuality(NextQuality(Snapshot.SpeedQuality));
    private static SignalQuality NextQuality(SignalQuality quality) => quality switch
    {
        SignalQuality.Good => SignalQuality.Uncertain,
        SignalQuality.Uncertain => SignalQuality.Bad,
        SignalQuality.Bad => SignalQuality.Unavailable,
        _ => SignalQuality.Good
    };
}

internal static class EquipmentDemo
{
    internal static EquipmentDemoHost CreateMotorHost() => new(new(EquipmentState.Running, SignalQuality.Good, 1450, SignalQuality.Good));

    internal static EquipmentIndicator CreateControl(EquipmentDemoHost host, string title, EquipmentKind kind)
    {
        var control = new EquipmentIndicator { Title = title, Kind = kind, Width = 392, HorizontalAlignment = HorizontalAlignment.Left };
        control.Bind(EquipmentIndicator.SnapshotProperty, Bind(host, nameof(host.Snapshot)));
        control.Bind(EquipmentIndicator.ShowSpeedProperty, Bind(host, nameof(host.ShowSpeed)));
        return control;
    }

    internal static Control CreateContent()
    {
        var motor = CreateMotorHost();
        var pump = new EquipmentDemoHost(new(EquipmentState.Fault, SignalQuality.Good, 0, SignalQuality.Good));
        var fan = new EquipmentDemoHost(new(EquipmentState.Running, SignalQuality.Uncertain, null, SignalQuality.Unavailable));
        var panel = new StackPanel { Spacing = 8 };
        panel.Children.Add(new TextBlock { Text = "SIMULATION ONLY — independent host observations. No commands, automatic transitions or safety logic.", TextWrapping = global::Avalonia.Media.TextWrapping.Wrap });
        panel.Children.Add(new TextBlock { Text = "M-101 / MOTOR — SIMULATED HOST INPUTS (other examples remain unchanged)" });
        var actions = new WrapPanel();
        void Add(string label, Action action)
        {
            var button = new Button { Content = label, Margin = new Thickness(3) };
            button.Click += (_, _) => action(); actions.Children.Add(button);
        }
        Add("CYCLE STATE", motor.CycleState);
        Add("CYCLE STATE QUALITY", motor.CycleStateQuality);
        Add("CYCLE SPEED QUALITY", motor.CycleSpeedQuality);
        Add("1450 RPM", () => motor.ObserveSpeed(1450));
        Add("ZERO RPM", () => motor.ObserveSpeed(0));
        Add("MISSING SPEED", () => motor.ObserveSpeed(null));
        Add("OVERFLOW SPEED", () => motor.ObserveSpeed(100000));
        Add("TOGGLE SPEED", () => motor.ShowSpeed = !motor.ShowSpeed);
        panel.Children.Add(actions);
        var examples = new WrapPanel { HorizontalAlignment = HorizontalAlignment.Center };
        foreach (var (model, title, kind) in new[]
        {
            (motor, "M-101 / MOTOR", EquipmentKind.Motor),
            (pump, "P-102 / PUMP", EquipmentKind.Pump),
            (fan, "F-103 / FAN", EquipmentKind.Fan)
        })
        {
            var column = new StackPanel { Width = 392, Margin = new Thickness(4), Spacing = 4 };
            column.Children.Add(CreateControl(model, title, kind));
            var text = new TextBlock { TextWrapping = global::Avalonia.Media.TextWrapping.Wrap };
            text.Bind(TextBlock.TextProperty, Bind(model, nameof(model.Summary)));
            column.Children.Add(text);
            examples.Children.Add(column);
        }
        panel.Children.Add(examples);
        return panel;
    }

    private static ReflectionBinding Bind(object source, string path) => new(path) { Source = source, Mode = BindingMode.OneWay };
}
