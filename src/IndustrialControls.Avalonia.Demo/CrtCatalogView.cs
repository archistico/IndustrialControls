using Avalonia;
using Avalonia.Controls;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Demo;

// A local synthetic host, not a command interpreter. All writes are on the UI dispatcher.
public sealed class CrtCatalogView : ContentControl
{
    internal CrtTerminal Terminal { get; } = new() { Title = "CRT-640 / PLANT MONITOR", Width = 712, Height = 576 };
    private int _sequence;
    protected override Type StyleKeyOverride => typeof(ContentControl);

    public CrtCatalogView()
    {
        var stack = new StackPanel { Spacing = 8, MaxWidth = 740 };
        stack.Children.Add(Terminal);
        var buttons = new WrapPanel();
        void Add(string label, Action action)
        {
            var button = new Button { Content = label, Margin = new Thickness(0, 0, 6, 6) };
            button.Click += (_, _) => action();
            buttons.Children.Add(button);
        }
        Add("APPEND ROW", AppendRow);
        Add("HISTORY", () => Terminal.ScrollTo(Terminal.Offset + 1));
        Add("LIVE", () => Terminal.ScrollTo(0));
        Add("PHOSPHOR", () => SetOptics((CrtPhosphor)(((int)Terminal.Optics.Phosphor + 1) % 3), Terminal.Optics.Vignette != 0));
        Add("VIGNETTE", () => SetOptics(Terminal.Optics.Phosphor, Terminal.Optics.Vignette == 0));
        Add("POWER", () => Terminal.IsPowered = !Terminal.IsPowered);
        Add("RESET SAMPLE", ResetSample);
        stack.Children.Add(buttons);
        stack.Children.Add(new TextBlock { Text = "Local sample only. Scrollback via HISTORY / LIVE or mouse wheel. No equipment commands." });
        Content = stack;
        ResetSample();
    }

    private void SetOptics(CrtPhosphor phosphor, bool vignette) =>
        Terminal.Optics = vignette ? CrtOptics.Vignetted(phosphor) : CrtOptics.Fast(phosphor);

    private void AppendRow() => Terminal.Buffer.WriteLine($"  EVENT {++_sequence:D4} / HOST OBSERVATION RECEIVED");

    private void ResetSample()
    {
        Terminal.CancelTyping();
        Terminal.Buffer.Reset();
        Terminal.ScrollTo(0);
        _sequence = 0;
        Terminal.Buffer.WriteLine("  PLANT MONITOR / NODE 04                       80 x 30", CrtCellAttributes.Inverse);
        Terminal.Buffer.WriteLine("  SYSTEM ONLINE / LOCAL DEMONSTRATION", CrtCellAttributes.Intense);
        Terminal.Buffer.WriteLine("  ┌───────────┬───────────┬────────────┐");
        Terminal.Buffer.WriteLine("  │ DEVICE    │ STATE     │ RPM        │");
        Terminal.Buffer.WriteLine("  ├───────────┼───────────┼────────────┤");
        Terminal.Buffer.WriteLine("  │ M-101     │ RUNNING   │       1450 │");
        Terminal.Buffer.WriteLine("  │ P-102     │ STOPPED   │          0 │");
        Terminal.Buffer.WriteLine("  │ F-103     │ RUNNING   │         -- │");
        Terminal.Buffer.WriteLine("  └───────────┴───────────┴────────────┘");
        Terminal.Buffer.WriteLine("  EVENT LOG / SCROLL AT BOTTOM");
        // Stop on the last row, ready for the first append to fill it and scroll.
        for (int i = 0; i < 19; i++) AppendRow();
    }
}
