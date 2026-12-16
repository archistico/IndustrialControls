using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Layout;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Demo;

// Synthetic host only. Receipt of a request and independent observation are distinct.
internal sealed class CommandConfirmDemoHost : INotifyPropertyChanged
{
    private bool _authorized, _interlocked, _allowed = true;
    private string _target = "PUMP A", _lastRequest = "NONE";
    private int _received;
    private bool _observedRunning;
    private readonly RequestCommand _command;

    internal CommandConfirmDemoHost(bool authorized = false, bool interlocked = false)
    {
        _authorized = authorized;
        _interlocked = interlocked;
        _command = new RequestCommand(this);
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    public ICommand Command => _command;
    public bool IsAuthorized { get => _authorized; set => Change(ref _authorized, value, true); }
    public bool IsInterlocked { get => _interlocked; set => Change(ref _interlocked, value, true); }
    public bool IsAllowed { get => _allowed; set => Change(ref _allowed, value, true); }
    public string Target { get => _target; set => Change(ref _target, value, true); }
    public string Reason => IsInterlocked ? "SIMULATED HOST INTERLOCK" : "";
    public int Received => _received;
    public string LastRequest => _lastRequest;
    public bool ObservedRunning { get => _observedRunning; set => Change(ref _observedRunning, value); }
    public string RequestText => $"REQUESTS RECEIVED: {Received} | LAST TARGET: {LastRequest}";
    public string FeedbackText => ObservedRunning ? "INDEPENDENT FEEDBACK: RUNNING" : "INDEPENDENT FEEDBACK: STOPPED";
    public string GateText => $"HOST: AUTH {IsAuthorized} | INTERLOCK {IsInterlocked} | CAN EXECUTE {IsAllowed} | TARGET {Target}";

    private void Change<T>(ref T field, T value, bool gate = false, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return;
        field = value;
        Notify(name);
        if (gate)
        {
            Notify(nameof(Reason)); Notify(nameof(GateText));
            _command.Notify();
        }
        else Notify(nameof(FeedbackText));
    }

    private void Notify(string? name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    private bool Permits(object? parameter) => IsAuthorized && !IsInterlocked && IsAllowed && parameter is string target && target == Target;

    private sealed class RequestCommand(CommandConfirmDemoHost owner) : ICommand
    {
        public event EventHandler? CanExecuteChanged;
        public bool CanExecute(object? parameter) => owner.Permits(parameter);
        public void Execute(object? parameter)
        {
            if (!CanExecute(parameter)) return;
            owner._received++;
            owner._lastRequest = (string)parameter!;
            owner.Notify(nameof(Received)); owner.Notify(nameof(LastRequest)); owner.Notify(nameof(RequestText));
            // Never update ObservedRunning from a request.
        }
        internal void Notify() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}

internal static class CommandConfirmDemo
{
    internal static CommandConfirmButton CreateControl(CommandConfirmDemoHost host, string title)
    {
        var control = new CommandConfirmButton { Width = 280, Title = title, HorizontalAlignment = HorizontalAlignment.Center };
        control.Bind(CommandConfirmButton.CommandProperty, Bind(host, nameof(host.Command)));
        control.Bind(CommandConfirmButton.CommandParameterProperty, Bind(host, nameof(host.Target)));
        control.Bind(CommandConfirmButton.IsAuthorizedProperty, Bind(host, nameof(host.IsAuthorized)));
        control.Bind(CommandConfirmButton.IsInterlockedProperty, Bind(host, nameof(host.IsInterlocked)));
        control.Bind(CommandConfirmButton.InterlockReasonProperty, Bind(host, nameof(host.Reason)));
        return control;
    }

    internal static Control CreateContent()
    {
        var active = new CommandConfirmDemoHost(authorized: true);
        var blocked = new CommandConfirmDemoHost(authorized: true, interlocked: true);
        var unavailable = new CommandConfirmDemoHost();
        var panel = new StackPanel { Spacing = 8 };
        panel.Children.Add(new TextBlock { Text = "SIMULATION ONLY — ARM, then a distinct EXECUTE within 10 seconds. Request receipt is not plant feedback.", TextWrapping = global::Avalonia.Media.TextWrapping.Wrap });
        var examples = new WrapPanel { HorizontalAlignment = HorizontalAlignment.Center };
        foreach (var control in new[] { CreateControl(active, "PUMP START REQUEST"), CreateControl(blocked, "BLOCKED REQUEST"), CreateControl(unavailable, "UNAUTHORIZED REQUEST") })
        {
            control.Margin = new Thickness(4);
            examples.Children.Add(control);
        }
        panel.Children.Add(examples);
        panel.Children.Add(Readout(active, nameof(active.GateText)));
        panel.Children.Add(Readout(active, nameof(active.RequestText)));
        panel.Children.Add(Readout(active, nameof(active.FeedbackText)));
        var actions = new WrapPanel();
        void Add(string label, Action action)
        {
            var button = new Button { Content = label, Margin = new Thickness(3) };
            button.Click += (_, _) => action();
            actions.Children.Add(button);
        }
        Add("TOGGLE AUTHORIZATION", () => active.IsAuthorized = !active.IsAuthorized);
        Add("TOGGLE INTERLOCK", () => active.IsInterlocked = !active.IsInterlocked);
        Add("TOGGLE CAN EXECUTE", () => active.IsAllowed = !active.IsAllowed);
        Add("CHANGE TARGET", () => active.Target = active.Target == "PUMP A" ? "PUMP B" : "PUMP A");
        Add("UPDATE INDEPENDENT FEEDBACK", () => active.ObservedRunning = !active.ObservedRunning);
        panel.Children.Add(actions);
        return panel;
    }

    private static ReflectionBinding Bind(object source, string path) => new(path) { Source = source, Mode = BindingMode.OneWay };
    private static TextBlock Readout(CommandConfirmDemoHost host, string property)
    {
        var text = new TextBlock { TextWrapping = global::Avalonia.Media.TextWrapping.Wrap };
        text.Bind(TextBlock.TextProperty, Bind(host, property));
        return text;
    }
}
