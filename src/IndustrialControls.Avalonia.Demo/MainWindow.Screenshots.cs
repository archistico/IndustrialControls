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
    internal void RenderControls(string directory, bool readouts = false, int renderDpi = 96, bool catalogAudit = false)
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
        using var auditPages = catalogAudit ? new StreamWriter(Path.Combine(directory, "pages.tsv")) : null;
        using var auditParts = catalogAudit ? new StreamWriter(Path.Combine(directory, "parts.tsv")) : null;
        auditPages?.WriteLine("id\theading\tfile\twidth_dip\theight_dip\tpixel_width\tpixel_height\twindow_width\twindow_height\tmonitor_scale\traster_dpi");
        auditParts?.WriteLine("id\tindex\ttype\tname\tx\ty\twidth\theight\tdesired_width\tdesired_height\ttext");
        var auditIndex = 0;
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
            if (catalogAudit)
            {
                // Capture the viewport and (where applicable) the entire scroll content separately.
                // Bounds are observations, not clipping/overlap verdicts: intentional scroll/overlays exist.
                var id = $"{++auditIndex:00}";
                var content = page is ScrollViewer scroll && scroll.Content is Control child ? child : page;
                foreach (var marquee in content.GetSelfAndVisualDescendants().OfType<LedMarqueeDisplay>()
                    .Where(m => m.IsEffectivelyVisible && m.Bounds.Width > 0 && m.EffectiveVisibleCharacters > 0 && !string.IsNullOrEmpty(m.Text)))
                    WaitForMessage(marquee);
                UpdateLayout();
                CaptureAuditImage(page, "viewport");
                if (!ReferenceEquals(page, content)) CaptureAuditImage(content, "content");
                var partIndex = 0;
                foreach (var part in content.GetSelfAndVisualDescendants().OfType<Control>()
                    .Where(c => c.IsEffectivelyVisible && (c is TextBlock or LedMatrixDial or SevenSegmentDial || c.Tag is string)))
                {
                    var origin = part.TranslatePoint(default, content);
                    if (origin is null) continue;
                    var text = part is TextBlock textBlock ? textBlock.Text : part is LedMatrixDial matrix ? matrix.Text : part is SevenSegmentDial digits ? digits.Text : null;
                    auditParts!.WriteLine(FormattableString.Invariant($"{id}\t{++partIndex}\t{part.GetType().Name}\t{Tsv(part.Name)}\t{origin.Value.X:R}\t{origin.Value.Y:R}\t{part.Bounds.Width:R}\t{part.Bounds.Height:R}\t{part.DesiredSize.Width:R}\t{part.DesiredSize.Height:R}\t{Tsv(text)}"));
                }
                return;

                void CaptureAuditImage(Control target, string kind)
                {
                    var file = $"{id}-{kind}.png";
                    SaveScreenshot(target, Path.Combine(directory, file), renderDpi);
                    var size = target.Bounds.Size;
                    var pixels = PixelSize.FromSize(size, renderDpi / 96d);
                    auditPages!.WriteLine(FormattableString.Invariant($"{id}\t{Tsv(heading)}\t{file}\t{size.Width:R}\t{size.Height:R}\t{pixels.Width}\t{pixels.Height}\t{ClientSize.Width:R}\t{ClientSize.Height:R}\t{RenderScaling:R}\t{renderDpi}"));
                }
            }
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

    // Staged capture of the actual live page. No synthetic arm or request is sent.
    internal void RenderCommandConfirmCatalog(string directory)
    {
        Directory.CreateDirectory(directory);
        ShowActivated = false;
        ShowInTaskbar = false;
        Position = new PixelPoint(-32000, -32000);
        Show();
        _timer.Stop();
        var family = Catalog.Items.OfType<TabItem>().Single(t => Equals(t.Header, "OPERATOR CONTROLS"));
        Catalog.SelectedItem = family;
        var sections = (TabControl)family.Content!;
        sections.SelectedItem = sections.Items.OfType<TabItem>().Single(t => Equals(t.Header, "Operator commit"));
        Dispatcher.UIThread.RunJobs();
        UpdateLayout();
        var controls = ConfirmDemoPanel.GetVisualDescendants().OfType<CommandConfirmButton>().ToArray();
        if (controls.Length != 3 || !controls.Select(c => c.StatusText).SequenceEqual(new[] { "READY", "BLOCKED", "UNAVAILABLE" }))
            throw new InvalidOperationException("Command confirmation demo did not reach its three initial states.");
        foreach (var control in controls)
        {
            var dial = control.GetVisualDescendants().OfType<LedMatrixDial>().Single(d => d.Name == "PART_Status");
            var layout = LedMatrixLayout.CreateStandard(dial.Text.Length, dial.CharacterSpacing, dial.Bounds.Width, dial.Bounds.Height);
            if (!dial.IsEffectivelyVisible || layout.Cells != dial.Text.Length || layout.IsTruncated || layout.Pitch != LedMatrixLayout.NominalPitch)
                throw new InvalidOperationException($"Incomplete matrix in {control.Title}: {control.StatusText}");
        }
        SaveScreenshot(ConfirmDemoPanel, Path.Combine(directory, "CommandConfirmButton.png"));
    }

    // Export the actual live page without issuing a request.
    internal void RenderKeySwitchCatalog(string directory)
    {
        Directory.CreateDirectory(directory);
        ShowActivated = false;
        ShowInTaskbar = false;
        Position = new PixelPoint(-32000, -32000);
        Show();
        _timer.Stop();
        var family = Catalog.Items.OfType<TabItem>().Single(t => Equals(t.Header, "OPERATOR CONTROLS"));
        Catalog.SelectedItem = family;
        var sections = (TabControl)family.Content!;
        sections.SelectedItem = sections.Items.OfType<TabItem>().Single(t => Equals(t.Header, "Maintained switches"));
        Dispatcher.UIThread.RunJobs();
        UpdateLayout();
        var controls = KeySwitchDemoPanel.GetVisualDescendants().OfType<KeySwitch>().ToArray();
        if (controls.Length != 3 || !controls.Select(c => c.StatusText).SequenceEqual(new[] { "READY", "BLOCKED", "KEY OUT" }))
            throw new InvalidOperationException("Key switch demo did not reach its initial states.");
        foreach (var control in controls)
        {
            foreach (var name in new[] { "PART_Position", "PART_Status" })
            {
                var dial = control.GetVisualDescendants().OfType<LedMatrixDial>().Single(d => d.Name == name);
                var layout = LedMatrixLayout.CreateStandard(dial.Text.Length, dial.CharacterSpacing, dial.Bounds.Width, dial.Bounds.Height);
                if (!dial.IsEffectivelyVisible || dial.MatrixSize != LedMatrixSize.Font7x9 || layout.Cells != dial.Text.Length || layout.IsTruncated || layout.Pitch != LedMatrixLayout.NominalPitch)
                    throw new InvalidOperationException($"Incomplete matrix in {control.Title}: {dial.Text}");
            }
        }
        SaveScreenshot(KeySwitchDemoPanel, Path.Combine(directory, "KeySwitch.png"));
    }

    // Capture the real live panel in its reproducible, non-animated initial state.
    internal void RenderStackLightCatalog(string directory)
    {
        Directory.CreateDirectory(directory);
        ShowActivated = false;
        ShowInTaskbar = false;
        Position = new PixelPoint(-32000, -32000);
        Show();
        _timer.Stop();
        var panel = ShowStackLightCatalogPage();
        var controls = panel.GetVisualDescendants().OfType<StackLight>().ToArray();
        if (controls.Length != 3 || !controls.Select(c => c.Modules.Modules.Count).SequenceEqual(new[] { 3, 5, 1 }) ||
            controls.Any(c => c.EnableAnimation || !c.IsEffectivelyVisible || c.StatusSummary != c.Modules.StatusSummary))
            throw new InvalidOperationException("StackLight demo did not reach its initial observations.");
        foreach (var control in controls)
        {
            var face = control.GetVisualDescendants().OfType<StackLightFace>().Single();
            if (face.Dial.Bounds.Size != face.Dial.Geometry.Size ||
                face.Legends.Count != (control.ShowLegend ? control.Modules.Modules.Count : 0))
                throw new InvalidOperationException($"Incomplete StackLight face: {control.Title}");
        }
        SaveScreenshot(panel, Path.Combine(directory, "StackLight.png"));
    }

    // Export only the real catalog panel, never the isolated B1 preview.
    internal void RenderEquipmentCatalog(string directory)
    {
        Directory.CreateDirectory(directory);
        ShowActivated = false;
        ShowInTaskbar = false;
        Position = new PixelPoint(-32000, -32000);
        Show();
        _timer.Stop();
        var panel = ShowEquipmentCatalogPage();
        var controls = panel.GetVisualDescendants().OfType<EquipmentIndicator>().ToArray();
        if (!controls.Select(c => c.Kind).SequenceEqual(new[] { EquipmentKind.Motor, EquipmentKind.Pump, EquipmentKind.Fan }) ||
            controls.Any(c => !c.IsEffectivelyVisible || !c.ShowSpeed || c.StatusSummary != c.Snapshot.StatusSummary) ||
            controls[0].Snapshot.SpeedRpm != 1450 || controls[1].Snapshot.SpeedRpm != 0 || controls[2].Snapshot.SpeedRpm is not null)
            throw new InvalidOperationException("Equipment demo did not reach its initial observations.");
        foreach (var control in controls)
        {
            var face = control.GetVisualDescendants().OfType<EquipmentFace>().Single();
            if (!ReferenceEquals(control.Snapshot, face.Snapshot) || face.Dial.Kind != control.Kind ||
                face.Bounds.Width < 392 || face.Bounds.Height <= 0)
                throw new InvalidOperationException($"Incomplete Equipment face: {control.Title}");
        }
        SaveScreenshot(panel, Path.Combine(directory, "EquipmentIndicator.png"));
    }

    internal void RenderCrtCatalog(string directory)
    {
        Directory.CreateDirectory(directory);
        ShowActivated = false;
        ShowInTaskbar = false;
        Position = new PixelPoint(-32000, -32000);
        Show();
        _timer.Stop();
        var panel = ShowCrtCatalogPage();
        var terminal = panel.GetVisualDescendants().OfType<CrtTerminal>().Single();
        if (!terminal.IsEffectivelyVisible || terminal.Bounds.Width != 712 || terminal.Bounds.Height != 576 ||
            terminal.Optics != CrtOptics.Fast() || terminal.EnableAnimations || terminal.InputEnabled ||
            !terminal.AccessibleText.Contains("PLANT MONITOR / NODE 04", StringComparison.Ordinal))
            throw new InvalidOperationException("CRT catalog initial state is incomplete.");
        SaveScreenshot(panel, Path.Combine(directory, "CrtTerminal.png"));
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

    private static string Tsv(string? text) => (text ?? string.Empty).Replace('\t', ' ').Replace('\r', ' ').Replace('\n', ' ');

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
