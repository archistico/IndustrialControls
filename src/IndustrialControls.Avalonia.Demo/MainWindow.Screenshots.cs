using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Demo;

public sealed partial class MainWindow
{
    internal void RenderControls(string directory)
    {
        Directory.CreateDirectory(directory);
        ShowActivated = false;
        ShowInTaskbar = false;
        // Attach the real templates and scroll presenters without activating the demo.
        Position = new PixelPoint(-32000, -32000);
        Show();
        _timer.Stop();
        PlantDiagram.IsAnimationEnabled = false;
        PlantDiagram.AnimationTime = 0.4;
        // Fill the 60-second trend using the same samples as the live demo.
        while (_timerTicks < ProcessTrend.MaxSamplesPerSeries - 1)
            OnSimulationTick(this, EventArgs.Empty);

        AlarmPanel.Activate("STEAM_LOW");
        AlarmPanel.Activate("PUMP_TRIP");
        AlarmPanel.AcknowledgeAll();

        var root = (Control)Content!;
        // Each Tag marks the example or panel to export under that control name.
        var captured = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var family in Catalog.Items.OfType<TabItem>())
        {
            Catalog.SelectedItem = family;
            if (family.Content is TabControl sections)
            {
                foreach (var page in sections.Items.OfType<TabItem>())
                {
                    sections.SelectedItem = page;
                    CapturePage((Control)page.Content!);
                }
            }
            else
            {
                CapturePage((Control)family.Content!);
            }
        }

        void CapturePage(Control page)
        {
            Dispatcher.UIThread.RunJobs();
            UpdateLayout();
            if (page.Tag is nameof(IndustrialDiagram))
                PlantDiagram.FitToContent(35);
            if (page is ScrollViewer viewer)
            {
                page = (Control)viewer.Content!;
                if (page.Bounds.Width == 0)
                    throw new InvalidOperationException($"Empty page: {viewer.Parent}");
            }

            var targets = page.GetSelfAndVisualDescendants().OfType<Control>()
                .Where(control => control.Tag is string).ToArray();
            foreach (var target in targets)
            {
                var name = (string)target.Tag!;
                if (!captured.Add(name))
                    throw new InvalidOperationException($"Duplicate screenshot target: {name}");
                if (name == nameof(LedMarqueeDisplay))
                {
                    foreach (var marquee in target.GetSelfAndVisualDescendants().OfType<LedMarqueeDisplay>())
                        WaitForMessage(marquee);
                }
                SaveScreenshot(target, Path.Combine(directory, name + ".png"));
                if (name == nameof(TankDisplay))
                    SaveScreenshot(root, Path.Combine(directory, "Catalog.png"));
            }
        }
    }

    private static void WaitForMessage(LedMarqueeDisplay marquee)
    {
        // The text enters from the right, so the first frame contains only blank cells.
        var prefix = marquee.Text[..Math.Min(marquee.Text.Length, marquee.EffectiveVisibleCharacters)];
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(12));
        marquee.ScrollIntervalMilliseconds = 40;
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(20) };
        timer.Tick += (_, _) =>
        {
            if (marquee.DisplayText.StartsWith(prefix, StringComparison.Ordinal))
                timeout.Cancel();
        };
        timer.Start();
        Dispatcher.UIThread.MainLoop(timeout.Token);
        timer.Stop();
        marquee.IsRunning = false;
        if (string.IsNullOrWhiteSpace(marquee.DisplayText) || !marquee.DisplayText.StartsWith(prefix, StringComparison.Ordinal))
            throw new InvalidOperationException("The marquee message did not enter the display.");
    }

    private static void SaveScreenshot(Control target, string path)
    {
        var size = target.Bounds.Size;
        if (size.Width <= 0 || size.Height <= 0)
            throw new InvalidOperationException($"Empty screenshot: {path}");
        var pixels = PixelSize.FromSize(size, 1);
        var dpi = new Vector(96, 96);
        using var content = new RenderTargetBitmap(pixels, dpi);
        content.Render(target);
        using var frame = new RenderTargetBitmap(pixels, dpi);
        using (var context = frame.CreateDrawingContext())
        {
            context.FillRectangle(Brush.Parse("#1C1F21"), new Rect(size));
            context.DrawImage(content, new Rect(size));
        }
        frame.Save(path);
    }
}
