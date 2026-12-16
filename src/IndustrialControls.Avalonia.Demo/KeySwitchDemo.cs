using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Layout;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Demo;

// Standalone synthetic host. A received request is not an observation or ACK.
internal sealed class KeySwitchDemoHost : INotifyPropertyChanged
{
    private readonly DemoCommand _command;
    private KeySwitchObservation _observation;
    private bool _authorized, _interlocked, _removalAuthorized = true, _allowed = true;
    private int _mask;
    private KeySwitchRequest? _pending;
    private int _received;
    private string _lastResult = "NONE";

    internal KeySwitchDemoHost(KeySwitchConfiguration configuration, KeySwitchObservation observation,
        bool authorized = true, bool interlocked = false)
    {
        Configuration = configuration; _observation = observation;
        _authorized = authorized; _interlocked = interlocked;
        _mask = (1 << configuration.Positions.Count) - 1;
        _command = new DemoCommand(this);
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    public KeySwitchConfiguration Configuration { get; }
    public object Context { get; } = new object();
    public ICommand Command => _command;
    public KeySwitchObservation Observation { get => _observation; set => Change(ref _observation, value); }
    public bool IsAuthorized { get => _authorized; set => Change(ref _authorized, value); }
    public bool IsInterlocked { get => _interlocked; set => Change(ref _interlocked, value); }
    public bool IsKeyRemovalAuthorized { get => _removalAuthorized; set => Change(ref _removalAuthorized, value); }
    public bool IsAllowed { get => _allowed; set => Change(ref _allowed, value); }
    public int AllowedPositionsMask { get => _mask; set => Change(ref _mask, value); }
    public string Reason => IsInterlocked ? "SIMULATED HOST INTERLOCK" : "";
    public KeySwitchRequest? Pending => _pending;
    public int Received => _received;
    public string LastResult => _lastResult;
    public string GateText => $"HOST: AUTH {IsAuthorized} | INTERLOCK {IsInterlocked} | CAN EXECUTE {IsAllowed} | MASK {AllowedPositionsMask} | REMOVE AUTH {IsKeyRemovalAuthorized}";
    public string RequestText => $"REQUESTS RECEIVED: {Received} | PENDING: {(_pending is null ? "NONE" : Describe(_pending))} | RESULT: {LastResult}";
    public string FeedbackText => $"INDEPENDENT OBSERVATION: {(Observation.Position is int i && i >= 0 && i < Configuration.Positions.Count ? Configuration.Positions[i].Label : "NO POSITION")} / {Observation.PositionQuality} | KEY {Observation.Presence} / {Observation.KeyQuality}";

    private static string Describe(KeySwitchRequest request) => request.Kind == KeySwitchRequestKind.RemoveKey ? "REMOVE KEY" : "SELECT " + request.Configuration.Positions[request.Destination!.Value].Label;
    private void Notify(string? name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    private void Change<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return;
        field = value;
        // Independent changes invalidate any queued demo request; it cannot later be replayed.
        if (_pending is not null) { _pending = null; _lastResult = "INVALIDATED BY HOST CHANGE"; }
        Notify(name); Notify(nameof(Reason)); Notify(nameof(GateText)); Notify(nameof(FeedbackText));
        PublishRequest();
    }
    private void PublishRequest()
    {
        Notify(nameof(Pending)); Notify(nameof(Received)); Notify(nameof(LastResult)); Notify(nameof(RequestText));
        _command.Notify();
    }
    private bool Permits(KeySwitchRequest r)
    {
        if (!IsAuthorized || IsInterlocked || !IsAllowed || !ReferenceEquals(r.Configuration, Configuration) ||
            !ReferenceEquals(r.Context, Context) || Observation.PositionQuality != SignalQuality.Good ||
            Observation.KeyQuality != SignalQuality.Good || Observation.Presence != KeyPresence.Inserted ||
            Observation.Position is not int i || i < 0 || i >= Configuration.Positions.Count || r.ObservedPosition != i) return false;
        return r.Kind switch
        {
            KeySwitchRequestKind.SelectPosition => r.Destination is int d && d >= 0 && d < Configuration.Positions.Count && d != i && (AllowedPositionsMask & (1 << d)) != 0,
            KeySwitchRequestKind.RemoveKey => r.Destination is null && IsKeyRemovalAuthorized && Configuration.Positions[i].Removable,
            _ => false
        };
    }
    internal bool ApplyPending()
    {
        if (_pending is not { } r || !Permits(r)) return false;
        _pending = null; _lastResult = "HOST APPLIED " + Describe(r);
        Observation = r.Kind == KeySwitchRequestKind.RemoveKey ? Observation with { Presence = KeyPresence.Absent } : Observation with { Position = r.Destination };
        return true;
    }
    internal void RejectPending()
    {
        if (_pending is null) return;
        _lastResult = "HOST REJECTED " + Describe(_pending); _pending = null; PublishRequest();
    }
    private sealed class DemoCommand(KeySwitchDemoHost owner) : ICommand
    {
        public event EventHandler? CanExecuteChanged;
        public bool CanExecute(object? parameter) => owner._pending is null && parameter is KeySwitchRequest r && owner.Permits(r);
        public void Execute(object? parameter)
        {
            if (!CanExecute(parameter)) return;
            owner._pending = (KeySwitchRequest)parameter!; owner._received++; owner._lastResult = "RECEIVED ONLY";
            owner.PublishRequest(); // no write to Observation
        }
        internal void Notify() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}

internal static class KeySwitchDemo
{
    internal static KeySwitchConfiguration Three { get; } = new([new("LOCAL", true), new("MAINT", false), new("REMOTE", false)]);
    internal static KeySwitchObservation Good(int position = 0, KeyPresence presence = KeyPresence.Inserted) => new(position, SignalQuality.Good, presence, SignalQuality.Good);
    internal static KeySwitch CreateControl(KeySwitchDemoHost host, string title)
    {
        var control = new KeySwitch { Width = 340, Title = title, HorizontalAlignment = HorizontalAlignment.Center };
        control.Bind(KeySwitch.ConfigurationProperty, Bind(host, nameof(host.Configuration)));
        control.Bind(KeySwitch.ObservationProperty, Bind(host, nameof(host.Observation)));
        control.Bind(KeySwitch.IsAuthorizedProperty, Bind(host, nameof(host.IsAuthorized)));
        control.Bind(KeySwitch.IsInterlockedProperty, Bind(host, nameof(host.IsInterlocked)));
        control.Bind(KeySwitch.InterlockReasonProperty, Bind(host, nameof(host.Reason)));
        control.Bind(KeySwitch.AllowedPositionsMaskProperty, Bind(host, nameof(host.AllowedPositionsMask)));
        control.Bind(KeySwitch.IsKeyRemovalAuthorizedProperty, Bind(host, nameof(host.IsKeyRemovalAuthorized)));
        control.Bind(KeySwitch.RequestCommandProperty, Bind(host, nameof(host.Command)));
        control.Bind(KeySwitch.RequestContextProperty, Bind(host, nameof(host.Context)));
        return control;
    }
    internal static Control CreateContent()
    {
        var active = new KeySwitchDemoHost(Three, Good());
        var blocked = new KeySwitchDemoHost(KeySwitchConfiguration.Default, Good(1), interlocked: true);
        var extracted = new KeySwitchDemoHost(Three, Good(presence: KeyPresence.Absent));
        var panel = new StackPanel { Spacing = 8 };
        panel.Children.Add(new TextBlock { Text = "SIMULATION ONLY — select a legend or detent; the observed key moves only after a separate host update. REMOVE KEY is a distinct request.", TextWrapping = global::Avalonia.Media.TextWrapping.Wrap });
        var examples = new WrapPanel { HorizontalAlignment = HorizontalAlignment.Center };
        foreach (var control in new[] { CreateControl(active, "MODE SELECT"), CreateControl(blocked, "BLOCKED SELECTOR"), CreateControl(extracted, "KEY EXTRACTED") })
        { control.Margin = new Thickness(4); examples.Children.Add(control); }
        panel.Children.Add(examples);
        panel.Children.Add(Readout(active, nameof(active.GateText)));
        panel.Children.Add(Readout(active, nameof(active.RequestText)));
        panel.Children.Add(Readout(active, nameof(active.FeedbackText)));
        var actions = new WrapPanel();
        void Add(string label, Action action)
        {
            var button = new Button { Content = label, Margin = new Thickness(3) };
            button.Click += (_, _) => action(); actions.Children.Add(button);
        }
        Add("HOST APPLY PENDING", () => active.ApplyPending());
        Add("HOST REJECT PENDING", active.RejectPending);
        Add("HOST UPDATE POSITION", () => active.Observation = active.Observation with { Position = ((active.Observation.Position ?? 0) + 1) % 3 });
        Add("HOST INSERT / REMOVE KEY", () => active.Observation = active.Observation with { Presence = active.Observation.Presence == KeyPresence.Inserted ? KeyPresence.Absent : KeyPresence.Inserted });
        Add("TOGGLE AUTHORIZATION", () => active.IsAuthorized = !active.IsAuthorized);
        Add("TOGGLE INTERLOCK", () => active.IsInterlocked = !active.IsInterlocked);
        Add("TOGGLE CAN EXECUTE", () => active.IsAllowed = !active.IsAllowed);
        Add("TOGGLE MAINT PERMISSION", () => active.AllowedPositionsMask ^= 2);
        Add("TOGGLE REMOVAL PERMISSION", () => active.IsKeyRemovalAuthorized = !active.IsKeyRemovalAuthorized);
        Add("TOGGLE POSITION QUALITY", () => active.Observation = active.Observation with { PositionQuality = active.Observation.PositionQuality == SignalQuality.Good ? SignalQuality.Unavailable : SignalQuality.Good });
        Add("TOGGLE KEY QUALITY", () => active.Observation = active.Observation with { KeyQuality = active.Observation.KeyQuality == SignalQuality.Good ? SignalQuality.Unavailable : SignalQuality.Good });
        panel.Children.Add(actions); return panel;
    }
    private static ReflectionBinding Bind(object source, string path) => new(path) { Source = source, Mode = BindingMode.OneWay };
    private static TextBlock Readout(KeySwitchDemoHost host, string property)
    {
        var text = new TextBlock { TextWrapping = global::Avalonia.Media.TextWrapping.Wrap };
        text.Bind(TextBlock.TextProperty, Bind(host, property)); return text;
    }
}
