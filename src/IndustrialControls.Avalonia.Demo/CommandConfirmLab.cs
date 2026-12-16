using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Demo;

// Isolated B2 desktop diagnostics, no process connection or catalog capture tag.
internal static class CommandConfirmLab
{
    internal static Window Create()
    {
        var received = new TextBlock { Text = "Requests received: 0", FontSize = 14 };
        var status = new TextBlock { TextWrapping = TextWrapping.Wrap, FontSize = 12 };
        var counter = 0;
        var command = new LabCommand(() => received.Text = $"Requests received: {++counter}");
        var control = new CommandConfirmButton
        {
            Width = 280, Title = "SIMULATED START REQUEST", Command = command,
            CommandParameter = "PUMP A", ConfirmationTimeout = TimeSpan.FromSeconds(10),
            InterlockReason = "SIMULATED HOST INTERLOCK", HorizontalAlignment = HorizontalAlignment.Center
        };
        void Refresh() => status.Text = $"Local state: {control.StatusText}\nAuthorized: {control.IsAuthorized} | Interlock: {control.IsInterlocked} | CanExecute: {command.Allowed}\nParameter: {control.CommandParameter}";
        control.PropertyChanged += (_, e) =>
        {
            if (e.Property == CommandConfirmButton.StateProperty || e.Property == CommandConfirmButton.StatusTextProperty) Refresh();
        };
        Button MakeAction(string caption, Action action)
        {
            var button = new Button { Content = caption, HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Center };
            button.Click += (_, _) => { action(); Refresh(); };
            return button;
        }
        var panel = new StackPanel { Margin = new Thickness(16), Spacing = 8 };
        panel.Children.Add(new TextBlock { Text = "COMMAND CONFIRM — B2 LAB", FontWeight = FontWeight.Bold, FontSize = 16 });
        panel.Children.Add(new TextBlock { Text = "SIMULATION ONLY. Requests increment a local counter; there is no plant feedback. ARM, then a distinct EXECUTE within 10 seconds. Leaving the group cancels.", TextWrapping = TextWrapping.Wrap });
        panel.Children.Add(control); panel.Children.Add(received); panel.Children.Add(status);
        panel.Children.Add(MakeAction("TOGGLE HOST AUTHORIZATION", () => control.IsAuthorized = !control.IsAuthorized));
        panel.Children.Add(MakeAction("TOGGLE HOST INTERLOCK", () => control.IsInterlocked = !control.IsInterlocked));
        panel.Children.Add(MakeAction("TOGGLE HOST CANEXECUTE", command.Toggle));
        panel.Children.Add(MakeAction("CHANGE PARAMETER", () => control.CommandParameter = string.Equals(control.CommandParameter as string, "PUMP A", StringComparison.Ordinal) ? "PUMP B" : "PUMP A"));
        Refresh();
        return new Window { Title = "IndustrialControls — M13B2 simulated command lab", Width = 510, Height = 720,
            Content = new ScrollViewer { Content = panel } };
    }

    private sealed class LabCommand(Action receive) : ICommand
    {
        internal bool Allowed { get; private set; } = true;
        public event EventHandler? CanExecuteChanged;
        public bool CanExecute(object? parameter) => Allowed;
        public void Execute(object? parameter) => receive();
        internal void Toggle() { Allowed = !Allowed; CanExecuteChanged?.Invoke(this, EventArgs.Empty); }
    }
}
