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
    internal void RenderControls(string directory, bool readouts = false, int renderDpi = 96)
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

        using var report = readouts ? new StreamWriter(Path.Combine(directory, "geometry.tsv")) : null;
        report?.WriteLine("Page\tPart\tWidth\tHeight\tCells\tRows\tResult\tText");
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
                    CapturePage((Control)page.Content!, (string)page.Header!);
                }
            }
            else
            {
                CapturePage((Control)family.Content!, (string)family.Header!);
            }
        }

        void CapturePage(Control page, string heading)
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

            if (readouts)
            {
                var dials = page.GetVisualDescendants().OfType<LedMatrixDial>()
                    .Where(d => d.IsEffectivelyVisible).ToArray();
                if (dials.Length == 0 && !page.GetVisualDescendants().OfType<RadialGauge>().Any()) return;
                var title = heading.Replace(" & ", "-").Replace(", ", "-").Replace(' ', '-');
                foreach (var marquee in page.GetVisualDescendants().OfType<LedMarqueeDisplay>())
                    WaitForMessage(marquee);
                UpdateLayout();
                foreach (var dial in dials)
                {
                    var cells = (int)Math.Floor((dial.Bounds.Width / 3.2 + dial.CharacterSpacing + 1e-9) / (7 + dial.CharacterSpacing));
                    var text = dial.Text.TrimEnd();
                    var rest = text.AsSpan();
                    var rows = 1;
                    while (cells > 0 && rest.Length > cells)
                    {
                        var split = rest[..(cells + 1)].LastIndexOf(' ');
                        rest = rest[(split > 0 ? split : cells)..].TrimStart();
                        rows++;
                    }
                    var origin = dial.TranslatePoint(default, page)!.Value;
                    var ok = dial.MatrixSize == LedMatrixSize.Font7x9 && cells > 0 && text.Length <= 200 &&
                        dial.Bounds.Height >= 28.8 + (rows - 1) * 31 && origin.X >= -1 && origin.Y >= -1 &&
                        origin.X + dial.Bounds.Width <= page.Bounds.Width + 1 && origin.Y + dial.Bounds.Height <= page.Bounds.Height + 1;
                    var part = dial.Name ?? dial.TemplatedParent?.GetType().Name;
                    report!.WriteLine(FormattableString.Invariant($"{title}\t{part}\t{dial.Bounds.Width:0.##}\t{dial.Bounds.Height:0.##}\t{cells}\t{rows}\t{(ok ? "OK" : "CHECK")}\t{text}"));
                }
                SaveScreenshot(page, Path.Combine(directory, title + ".png"), renderDpi);
                var index = 0;
                foreach (var target in page.GetVisualDescendants().OfType<Control>()
                    .Where(c => c.IsEffectivelyVisible && c is InstrumentBezel or LedMarqueeDisplay or
                        PermissivePanel or PidFaceplate or RadialGauge or DigitalGauge or TankDisplay or
                        ValveIndicator or LevelMeter or IndustrialKnob or SelectorSwitch or InterlockIndicator or
                        IndustrialToggleSwitch or IndustrialRockerSwitch or SpringReturnSwitch or SignalQualityIndicator))
                {
                    var path = Path.Combine(directory, "controls", $"{title}-{++index:00}-{target.GetType().Name}.png");
                    Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                    SaveScreenshot(target, path, renderDpi);
                }
                return;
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

    private static void SaveScreenshot(Control target, string path, int renderDpi = 96)
    {
        var size = target.Bounds.Size;
        if (size.Width <= 0 || size.Height <= 0)
            throw new InvalidOperationException($"Empty screenshot: {path}");
        var pixels = PixelSize.FromSize(size, renderDpi / 96d);
        // Scale the scene once. A high-DPI bitmap clips custom text at logical bounds.
        using var frame = new RenderTargetBitmap(pixels, new Vector(96, 96));
        using (var context = frame.CreateDrawingContext())
        {
            var scale = renderDpi / 96d;
            using var transform = context.PushTransform(Matrix.CreateScale(scale, scale));
            context.FillRectangle(Brush.Parse("#1C1F21"), new Rect(size));
            context.FillRectangle(new VisualBrush(target) { Stretch = Stretch.Fill }, new Rect(size));
        }
        frame.Save(path);
    }
}
