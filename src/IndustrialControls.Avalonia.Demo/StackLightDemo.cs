using System.ComponentModel;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Layout;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Demo;

// Synthetic observations only: no process inference, command or acknowledgement.
internal sealed class StackLightDemoHost : INotifyPropertyChanged
{
    private StackLightSnapshot _modules;
    private Orientation _orientation;
    private bool _animate, _showLegend;
    internal StackLightDemoHost(StackLightSnapshot modules, Orientation orientation, bool showLegend = true)
    { _modules = modules; _orientation = orientation; _showLegend = showLegend; }
    public event PropertyChangedEventHandler? PropertyChanged;
    public StackLightSnapshot Modules { get => _modules; private set => Change(ref _modules, value); }
    public Orientation Orientation { get => _orientation; set => Change(ref _orientation, value); }
    public bool EnableAnimation { get => _animate; set => Change(ref _animate, value); }
    public bool ShowLegend { get => _showLegend; set => Change(ref _showLegend, value); }
    public string Summary => Modules.StatusSummary;
    public string AnimationText => EnableAnimation ? "ANIMATION ON" : "ANIMATION OFF — FLASH SHOWN STEADY";
    private void Change<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return;
        field = value; PropertyChanged?.Invoke(this, new(name));
        if (name == nameof(Modules)) PropertyChanged?.Invoke(this, new(nameof(Summary)));
        if (name == nameof(EnableAnimation)) PropertyChanged?.Invoke(this, new(nameof(AnimationText)));
    }
    internal void Update(string id, Func<StackLightModule, StackLightModule> replace)
    {
        Modules = new StackLightSnapshot(Modules.Modules.Select(m => m.Id == id ? replace(m) : m));
    }
    internal void CycleMode(string id) => Update(id, m => new(m.Id, m.Label, m.Color,
        (StackLightMode)(((int)m.Mode + 1) % Enum.GetValues<StackLightMode>().Length), m.Quality));
    internal void ToggleQuality(string id) => Update(id, m => new(m.Id, m.Label, m.Color, m.Mode,
        m.Quality == SignalQuality.Good ? SignalQuality.Bad : SignalQuality.Good));
    internal void ReverseOrder() => Modules = new StackLightSnapshot(Modules.Modules.Reverse());
}

internal static class StackLightDemo
{
    private static StackLightModule M(string id, string label, IndustrialLampColor color, StackLightMode mode,
        SignalQuality quality = SignalQuality.Good) => new(id, label, color, mode, quality);
    internal static StackLightDemoHost CreateActiveHost() => new(new([
        M("trip", "TRIP", IndustrialLampColor.Red, StackLightMode.FlashFast),
        M("warn", "WARNING", IndustrialLampColor.Amber, StackLightMode.FlashSlow),
        M("run", "RUN", IndustrialLampColor.Green, StackLightMode.Steady)]), Orientation.Vertical);
    internal static StackLight CreateControl(StackLightDemoHost host, string title)
    {
        var control = new StackLight { Title = title, Width = 360, HorizontalAlignment = HorizontalAlignment.Center };
        control.Bind(StackLight.ModulesProperty, Bind(host, nameof(host.Modules)));
        control.Bind(StackLight.OrientationProperty, Bind(host, nameof(host.Orientation)));
        control.Bind(StackLight.EnableAnimationProperty, Bind(host, nameof(host.EnableAnimation)));
        control.Bind(StackLight.ShowLegendProperty, Bind(host, nameof(host.ShowLegend)));
        return control;
    }
    internal static Control CreateContent()
    {
        var active = CreateActiveHost();
        var service = new StackLightDemoHost(new([
            M("r", "TRIP", IndustrialLampColor.Red, StackLightMode.Fault),
            M("a", "WARN", IndustrialLampColor.Amber, StackLightMode.Steady, SignalQuality.Uncertain),
            M("g", "RUN", IndustrialLampColor.Green, StackLightMode.Steady, SignalQuality.Bad),
            M("b", "SERV", IndustrialLampColor.Blue, StackLightMode.Unknown),
            M("w", "READY", IndustrialLampColor.White, StackLightMode.Off)]), Orientation.Horizontal);
        var remote = new StackLightDemoHost(new([M("w", "READY", IndustrialLampColor.White,
            StackLightMode.Steady, SignalQuality.Unavailable)]), Orientation.Vertical, false);
        var panel = new StackPanel { Spacing = 8 };
        panel.Children.Add(new TextBlock { Text = "SIMULATION ONLY — independent host observations. No commands or safety logic. Flash is steady until animation is enabled.", TextWrapping = global::Avalonia.Media.TextWrapping.Wrap });
        var examples = new WrapPanel { HorizontalAlignment = HorizontalAlignment.Center };
        foreach (var (model, title) in new[] { (active, "LINE 1"), (service, "SERVICE / QUALITY"), (remote, "REMOTE / NO LEGEND") })
        {
            var column = new StackPanel { Width = 360, Margin = new Thickness(4), Spacing = 4 };
            column.Children.Add(CreateControl(model, title));
            column.Children.Add(Readout(model, nameof(model.Summary)));
            examples.Children.Add(column);
        }
        panel.Children.Add(examples);
        panel.Children.Add(Readout(active, nameof(active.AnimationText)));
        var actions = new WrapPanel();
        void Add(string label, Action action)
        {
            var button = new Button { Content = label, Margin = new Thickness(3) };
            button.Click += (_, _) => action(); actions.Children.Add(button);
        }
        Add("TOGGLE ANIMATION", () => active.EnableAnimation = !active.EnableAnimation);
        Add("CYCLE TRIP MODE", () => active.CycleMode("trip"));
        Add("CYCLE WARN MODE", () => active.CycleMode("warn"));
        Add("CYCLE RUN MODE", () => active.CycleMode("run"));
        Add("TOGGLE WARN QUALITY", () => active.ToggleQuality("warn"));
        Add("REVERSE ORDER", active.ReverseOrder);
        Add("TOGGLE ORIENTATION", () => active.Orientation = active.Orientation == Orientation.Vertical ? Orientation.Horizontal : Orientation.Vertical);
        Add("TOGGLE LEGEND", () => active.ShowLegend = !active.ShowLegend);
        panel.Children.Add(actions); return panel;
    }
    private static ReflectionBinding Bind(object source, string path) => new(path) { Source = source, Mode = BindingMode.OneWay };
    private static TextBlock Readout(StackLightDemoHost host, string property)
    {
        var text = new TextBlock { TextWrapping = global::Avalonia.Media.TextWrapping.Wrap };
        text.Bind(TextBlock.TextProperty, Bind(host, property)); return text;
    }
}
