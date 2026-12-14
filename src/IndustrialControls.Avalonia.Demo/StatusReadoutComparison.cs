using System.Security.Cryptography;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Demo;

// Real Classic/current templates, identical data and dimensions in each pair.
internal static class StatusReadoutComparison
{
    private sealed record Scenario(string Label, Func<Control> Create);

    private static SelectorSwitch Selector(string labels, int position, bool blocked = false) => new()
    {
        Width = 490, Height = 370, Title = "CONTROL MODE", PositionLabels = labels,
        Position = position, IsInterlocked = blocked, InterlockReason = "TRANSFER IN PROGRESS"
    };

    private static InterlockIndicator Interlock(int ok, int total, bool? available = true, string reason = "BREAKER OPEN") => new()
    {
        Width = 540, Height = 236, Title = "GENERATOR PERMISSIVES", IsAvailable = available,
        SatisfiedPermissiveCount = ok, RequiredPermissiveCount = total, Reason = reason
    };

    private static SignalQualityIndicator Quality(SignalQuality value) => new()
    {
        Width = 350, Height = 148, SignalName = "STEAM PRESSURE", Source = "PT-201", Quality = value
    };

    private static PermissivePanel Panel(int count, PermissiveFilter filter = PermissiveFilter.All, bool mixed = false) => new()
    {
        Width = 540, Height = 350, Title = "PUMP START CONDITIONS", Filter = filter,
        Data = new PermissiveSnapshot(Enumerable.Range(0, count).Select(i => new PermissiveCondition("C" + i,
            "CONDITION " + (i + 1), PermissivePhase.Startup, !mixed || i % 4 != 1,
            mixed && i % 4 == 2 ? SignalQuality.Bad : SignalQuality.Good, IsBypassed: mixed && i % 4 == 3)))
    };

    private static readonly Scenario[] Selectors =
    [
        new("OFF", () => Selector("OFF|AUTO|MANUAL", 0)),
        new("AUTO", () => Selector("OFF|AUTO|MANUAL", 1)),
        new("INTERLOCKED / MANUAL", () => Selector("OFF|AUTO|MANUAL", 2, true)),
        new("LONG HOST LABEL", () => Selector("OFF|MANUAL TRANSFER IN PROGRESS|AUTO", 1))
    ];
    private static readonly Scenario[] Interlocks =
    [
        new("PERMITTED", () => Interlock(4, 4)),
        new("BLOCKED", () => Interlock(2, 4)),
        new("UNAVAILABLE", () => Interlock(4, 4, false)),
        new("ZERO REQUIREMENTS", () => Interlock(0, 0))
    ];
    private static readonly Scenario[] Qualities =
    [
        new("GOOD", () => Quality(SignalQuality.Good)),
        new("UNCERTAIN", () => Quality(SignalQuality.Uncertain)),
        new("BAD", () => Quality(SignalQuality.Bad)),
        new("UNAVAILABLE", () => Quality(SignalQuality.Unavailable))
    ];
    private static readonly Scenario[] Panels =
    [
        new("EMPTY", () => Panel(0)),
        new("ALL SATISFIED", () => Panel(4)),
        new("MIXED / ALL", () => Panel(4, mixed: true)),
        new("MIXED / ATTENTION", () => Panel(4, PermissiveFilter.Attention, mixed: true))
    ];

    internal static void Run(string directory)
    {
        directory = Path.Combine(directory, $"{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        int images = 0, rows = 0, flagged = 0;
        using (var captures = new StreamWriter(Path.Combine(directory, "captures.csv")))
        using (var geometry = new StreamWriter(Path.Combine(directory, "geometry.csv")))
        {
            captures.WriteLine("file,family,page,dpi,width_px,height_px");
            geometry.WriteLine("family,page,scenario,matrix_windows,visible_fallbacks,flags");
            foreach (var (family, scenarios, w, h) in new[] { ("SelectorSwitch", Selectors, 490d, 370d), ("InterlockIndicator", Interlocks, 540d, 236d), ("SignalQualityIndicator", Qualities, 350d, 148d), ("PermissivePanel", Panels, 540d, 350d) })
            {
                if (!Application.Current!.Resources.TryGetResource("Classic" + family, null, out var resource) || resource is not ControlTheme classic)
                    throw new InvalidOperationException("Missing classic theme: " + family);
                var size = new Size(2 * w + 44, 2 * h + 112);
                for (int start = 0; start < scenarios.Length; start += 2)
                {
                    var page = start / 2 + 1;
                    var stack = new StackPanel { Margin = new Thickness(10), Spacing = 6 };
                    var heading = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12 };
                    heading.Children.Add(Label("CLASSIC / PRE-F4F3", w));
                    heading.Children.Add(Label("INDUSTRIAL90 / F4F3", w));
                    stack.Children.Add(heading);
                    var pairs = new List<(Control Old, Control Current, string Label)>();
                    foreach (var scenario in scenarios.Skip(start).Take(2))
                    {
                        var old = scenario.Create(); old.Theme = classic;
                        var current = scenario.Create();
                        pairs.Add((old, current, scenario.Label));
                        stack.Children.Add(Label(scenario.Label, 2 * w + 12));
                        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12 };
                        row.Children.Add(old); row.Children.Add(current); stack.Children.Add(row);
                    }
                    var root = new Border { Width = size.Width, Height = size.Height, Background = Brush.Parse("#1C1F21"), Child = stack };
                    var window = new Window { Content = root, Width = size.Width, Height = size.Height,
                        ShowActivated = false, ShowInTaskbar = false, Position = new PixelPoint(-32000, -32000) };
                    try
                    {
                        window.Show(); Dispatcher.UIThread.RunJobs(); window.UpdateLayout();
                        root.Measure(size); root.Arrange(new Rect(size));
                        foreach (var pair in pairs)
                        {
                            if (pair.Old.Bounds.Size != pair.Current.Bounds.Size || pair.Current.Bounds.Size != new Size(w, h))
                                throw new InvalidOperationException("Comparison sizes differ");
                            if (pair.Old.GetVisualDescendants().OfType<Control>().Any(c => c.Name is { } name && name.StartsWith("PART_") && name.EndsWith("Window")))
                                throw new InvalidOperationException("Classic reference is not classic");
                            if (!pair.Current.GetVisualDescendants().OfType<LedMatrixDial>().Any())
                                throw new InvalidOperationException("Missing electronic status readout");
                            if (WriteGeometry(geometry, family, page, pair.Label, pair.Current)) flagged++;
                            rows++;
                        }
                        foreach (int dpi in new[] { 96, 144, 192 })
                        {
                            var pixels = PixelSize.FromSize(size, dpi / 96.0);
                            string file = $"{family}-p{page}-{dpi}dpi.png";
                            using var bitmap = new RenderTargetBitmap(pixels, new Vector(dpi, dpi));
                            bitmap.Render(root); bitmap.Save(Path.Combine(directory, file));
                            captures.WriteLine(FormattableString.Invariant($"{file},{family},{page},{dpi},{pixels.Width},{pixels.Height}"));
                            images++;
                        }
                        captures.Flush(); geometry.Flush();
                    }
                    finally { window.Close(); }
                }
            }
        }
        if (images != 24 || rows != 16) throw new InvalidOperationException("Incomplete status readout comparison");
        File.WriteAllText(Path.Combine(directory, "README.txt"),
            "Real Avalonia templates: 4 scenarios each for selector, interlock, signal quality and permissive panel; 2 pages each, 96/144/192 raster DPI.\n" +
            "Geometry in control-relative DIP; a blank field is a hidden or non-applicable part. Flags do not certify pixels or contrast.\n" +
            "Check minimum dimensions, host labels and reasons, quality, passive summary counts and real monitor scaling in the live demo.\n");
        File.WriteAllText(Path.Combine(directory, "summary.txt"),
            $"revision=M12F4F3\nimages={images}\nlayout_rows={rows}\nflagged_layouts={flagged}\nlibrary_sha256={HashFile(typeof(SelectorSwitch).Assembly.Location)}\ndemo_sha256={HashFile(typeof(StatusReadoutComparison).Assembly.Location)}\nvisual_approval=NOT_EVALUATED\n");
        var files = Directory.EnumerateFiles(directory).OrderBy(path => Path.GetFileName(path), StringComparer.Ordinal).ToArray();
        if (files.Length != 28) throw new InvalidOperationException("Unexpected status comparison file count");
        File.WriteAllLines(Path.Combine(directory, "SHA256SUMS.txt"), files.Select(path => $"{HashFile(path)}  {Path.GetFileName(path)}"));
        Console.WriteLine($"{images} captures, {rows} layout rows, {flagged} flagged: {directory}");
    }

    private static bool WriteGeometry(StreamWriter report, string family, int page, string scenario, Control owner)
    {
        var flags = new List<string>();
        var windows = new List<string>();
        var fallbacks = new List<string>();
        foreach (var part in owner.GetVisualDescendants().OfType<Control>())
        {
            var name = part.Name;
            if (name is null || !part.IsVisible || (!name.EndsWith("Window") && !name.EndsWith("Fallback") && name != "InterlockStatusText" && name != "PART_PermissiveSummary")) continue;
            var rect = new Rect(part.TranslatePoint(default, owner) ?? throw new InvalidOperationException("Unattached part"), part.Bounds.Size);
            string record = FormattableString.Invariant($"{name}:{rect.X};{rect.Y};{rect.Width};{rect.Height}");
            if (name.EndsWith("Fallback") || name == "InterlockStatusText") fallbacks.Add(record);
            else windows.Add(record);
            if (rect.Width <= 0 || rect.Height <= 0 || rect.Left < -.5 || rect.Right > owner.Bounds.Width + .5 || rect.Top < -.5 || rect.Bottom > owner.Bounds.Height + .5)
                flags.Add("OUTSIDE:" + name);
        }
        if (windows.Count == 0) flags.Add("NO_WINDOW");
        report.WriteLine($"{family},{page},{scenario},{string.Join("|", windows)},{string.Join("|", fallbacks)},{string.Join(";", flags)}");
        return flags.Count > 0;
    }

    private static TextBlock Label(string text, double width) => new() { Text = text, Width = width, Foreground = Brushes.White, FontSize = 12 };
    private static string HashFile(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
}
