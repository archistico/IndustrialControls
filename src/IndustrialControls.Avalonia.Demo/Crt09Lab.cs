using Avalonia;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Demo;

internal static class Crt09Lab
{
    internal static void Run(string? capture)
    {
        var terminal = new CrtTerminal
        {
            InputEnabled = true, EnableAnimations = capture is null, CursorBlink = true
        };
        var buffer = terminal.Buffer;
        buffer.WriteLine("  CRT09   /   TERMINALE DI PROVA                               80 x 30", CrtCellAttributes.Inverse);
        buffer.WriteLine("");
        buffer.WriteLine("  ┌───────────────┬──────────────┬──────────────┬──────────────┐");
        buffer.WriteLine("  │ CANALE        │ VALORE       │ UNITA        │ STATO        │");
        buffer.WriteLine("  ├───────────────┼──────────────┼──────────────┼──────────────┤");
        buffer.WriteLine("  │ INPUT 08      │     080.80   │ V            │ OK           │");
        buffer.WriteLine("  │ INPUT 10      │     008.08   │ mA           │ OK           │");
        buffer.WriteLine("  └───────────────┴──────────────┴──────────────┴──────────────┘");
        buffer.WriteLine("");
        buffer.WriteLine("  ╔══════════════════════════════╦═════════════════════════════╗");
        buffer.WriteLine("  ║ DIAGNOSTICA                  ║ CARATTERI                   ║");
        buffer.WriteLine("  ╠══════════════════════════════╬═════════════════════════════╣");
        buffer.WriteLine("  ║ 0OQ  8B  1Il  2Z  5S  6G     ║ 0123456789  0808  8080      ║");
        buffer.WriteLine("  ╚══════════════════════════════╩═════════════════════════════╝");
        buffer.WriteLine("");
        buffer.WriteLine("  Bordi    " + CrtBorders.Characters);
        buffer.WriteLine("");
        buffer.WriteLine("  Clic per spostare il cursore. Invio va a capo. Backspace cancella.");
        buffer.WriteLine("  Rotella o PagSu/PagGiu per la cronologia. Fine torna al testo attuale.");
        buffer.WriteLine("  F2 ripete la scrittura. Esc la interrompe. F3 attiva o ferma le animazioni.");
        buffer.WriteLine("  F4 accende o spegne lo schermo. F5 alterna la vignettatura.");
        buffer.WriteLine("");
        buffer.Write("  ONLINE", CrtCellAttributes.Blink | CrtCellAttributes.Intense);
        buffer.WriteLine("    Solo testo locale. Nessuna esecuzione di comandi.");
        buffer.WriteLine("");
        void Prompt() => terminal.Typewrite("  Collegamento pronto. Digita un testo di prova.\n  > ");
        Prompt();
        terminal.InputRequested += text =>
        {
            if (text != "\b") { buffer.Write(text); return; }
            int x = buffer.CursorColumn - (buffer.WrapPending ? 0 : 1);
            if (x < 0) return;
            int y = buffer.CursorRow;
            buffer.MoveCursor(x, y);
            buffer.Write(" ");
            buffer.MoveCursor(x, y);
        };
        terminal.CellRequested += buffer.MoveCursor;
        using var closed = new CancellationTokenSource();
        var window = new Window
        {
            Title = "CRT09 | Terminale di prova", Width = 712, Height = 576,
            Content = terminal, ShowActivated = capture is null, ShowInTaskbar = capture is null
        };
        window.KeyDown += (_, e) =>
        {
            switch (e.Key)
            {
                case global::Avalonia.Input.Key.F2:
                    terminal.CancelTyping();
                    terminal.ScrollTo(0);
                    buffer.WriteLine("");
                    Prompt();
                    break;
                case global::Avalonia.Input.Key.F3: terminal.ReduceMotion = !terminal.ReduceMotion; break;
                case global::Avalonia.Input.Key.F4: terminal.IsPowered = !terminal.IsPowered; break;
                case global::Avalonia.Input.Key.F5:
                    terminal.Optics = terminal.Optics.Vignette == 0 ? CrtOptics.Vignetted() : CrtOptics.Fast();
                    break;
                default: return;
            }
            e.Handled = true;
        };
        window.Closed += (_, _) => closed.Cancel();
        if (capture is not null) window.Position = new PixelPoint(-32000, -32000);
        window.Show();
        terminal.Focus();
        if (capture is null)
        {
            Dispatcher.UIThread.MainLoop(closed.Token);
            return;
        }
        try
        {
            Directory.CreateDirectory(capture);
            void Save(string name)
            {
                Dispatcher.UIThread.RunJobs();
                window.UpdateLayout();
                terminal.Measure(new Size(712, 576));
                terminal.Arrange(new Rect(0, 0, 712, 576));
                using var bitmap = new RenderTargetBitmap(new PixelSize(712, 576), new Vector(96, 96));
                bitmap.Render(terminal);
                bitmap.Save(Path.Combine(capture, name + ".png"));
            }
            Save("terminal");
            long updates = terminal.Face.BitmapUpdates;
            if (!terminal.RequestInput("0808")) throw new InvalidOperationException("Text input rejected.");
            Save("typed");
            if (terminal.Face.BitmapUpdates != updates + 1)
                throw new InvalidOperationException("Expected one bitmap update.");
        }
        finally { window.Close(); }
    }
}
