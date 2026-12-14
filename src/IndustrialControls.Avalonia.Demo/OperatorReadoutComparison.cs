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
internal static class OperatorReadoutComparison
{
    private sealed record Scenario(string Label, Func<Control> Create);

    private static RotaryKnob Knob(double value, int decimals = 1, bool interlocked = false, bool invalid = false) => new()
    {
        Width = 260, Height = 330, Title = "GENERATOR LOAD", Minimum = -100, Maximum = invalid ? -100 : 100,
        Value = value, Unit = "MWe", DecimalPlaces = decimals, IsInterlocked = interlocked,
        InterlockReason = "BREAKER OPEN"
    };

    private static IndustrialSlider Slider(double sp, double? pv, Orientation orientation = Orientation.Horizontal,
        bool reverse = false, SignalQuality quality = SignalQuality.Good, bool show = true, bool managed = false,
        int decimals = 1, bool interlocked = false) => new()
    {
        Width = orientation == Orientation.Vertical ? 200 : 340,
        Height = orientation == Orientation.Vertical ? 460 : 260,
        Title = "VALVE DEMAND", Minimum = 0, Maximum = 100, Value = sp, Unit = "%", DecimalPlaces = decimals,
        ShowFeedback = show, FeedbackValue = pv, FeedbackQuality = quality, DeviationThreshold = 10,
        Orientation = orientation, IsDirectionReversed = reverse, DeferOperatorCommit = managed,
        OperatorMinimum = managed ? 20d : null, OperatorMaximum = managed ? 80d : null,
        IsInterlocked = interlocked, InterlockReason = "CONTROL NOT IN MANUAL"
    };

    private static readonly Scenario[] Knobs =
    [
        new("NEGATIVE", () => Knob(-25)),
        new("EIGHT DECIMALS", () => Knob(52.12345678, decimals: 8)),
        new("INTERLOCKED / ZERO", () => Knob(0, interlocked: true)),
        new("INVALID SCALE", () => Knob(42, invalid: true))
    ];

    private static readonly Scenario[] Horizontal =
    [
        new("SP / PV INDEPENDENT", () => Slider(72, 43)),
        new("MISSING FEEDBACK", () => Slider(40, null)),
        new("RAW PV ABOVE RANGE / MANAGED", () => Slider(65, 115, managed: true)),
        new("LEGACY SP ONLY", () => Slider(30, 70, show: false))
    ];

    private static readonly Scenario[] Vertical =
    [
        new("VERTICAL / ZERO PV", () => Slider(72, 0, Orientation.Vertical)),
        new("REVERSED / UNCERTAIN", () => Slider(35, 80, Orientation.Vertical, reverse: true, quality: SignalQuality.Uncertain)),
        new("INTERLOCK / BAD PV", () => Slider(25, 20, Orientation.Vertical, quality: SignalQuality.Bad, interlocked: true)),
        new("HIGH PRECISION / MANAGED", () => Slider(35.12345678, 22.12345678, Orientation.Vertical, reverse: true, managed: true, decimals: 8))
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
            geometry.WriteLine("family,page,scenario,primary_rect,mechanism_rect,feedback_rect,flags");
            foreach (var (family, scenarios, w, h) in new[] { ("RotaryKnob", Knobs, 260d, 330d), ("IndustrialSliderHorizontal", Horizontal, 340d, 260d), ("IndustrialSliderVertical", Vertical, 200d, 460d) })
            {
                if (!Application.Current!.Resources.TryGetResource("Classic" + (family == "RotaryKnob" ? family : "IndustrialSlider"), null, out var resource) || resource is not ControlTheme classic)
                    throw new InvalidOperationException("Missing classic theme: " + family);
                var size = new Size(2 * w + 44, 2 * h + 112);
                for (int start = 0; start < scenarios.Length; start += 2)
                {
                    var page = start / 2 + 1;
                    var stack = new StackPanel { Margin = new Thickness(10), Spacing = 6 };
                    var heading = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12 };
                    heading.Children.Add(Label("CLASSIC / PRE-F4F2", w));
                    heading.Children.Add(Label("INDUSTRIAL90 / F4F2", w));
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
                            if (pair.Old.GetVisualDescendants().OfType<SevenSegmentDial>().Any())
                                throw new InvalidOperationException("Classic reference is not classic");
                            var expected = pair.Current is IndustrialSlider { ShowFeedback: true } ? 2 : 1;
                            if (pair.Current.GetVisualDescendants().OfType<SevenSegmentDial>()
                                .Count(d => d.Name != "PART_SliderFeedback" || pair.Current is IndustrialSlider { ShowFeedback: true }) != expected)
                                throw new InvalidOperationException("Unexpected number of visible electronic readouts");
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
        if (images != 18 || rows != 12) throw new InvalidOperationException("Incomplete operator readout comparison");
        File.WriteAllText(Path.Combine(directory, "README.txt"),
            "Real Avalonia templates: 4 rotary, 4 horizontal and 4 vertical slider scenarios; 2 pages each, 96/144/192 raster DPI.\n" +
            "Geometry in control-relative DIP; a blank field is a hidden or non-applicable part. Flags do not certify pixels or contrast.\n" +
            "Check minimum dimensions, long units, quality, SP/PV independence, deferred gestures and real monitor scaling in the live demo.\n");
        File.WriteAllText(Path.Combine(directory, "summary.txt"),
            $"revision=M12F4F2\nimages={images}\nlayout_rows={rows}\nflagged_layouts={flagged}\nlibrary_sha256={HashFile(typeof(IndustrialSlider).Assembly.Location)}\ndemo_sha256={HashFile(typeof(OperatorReadoutComparison).Assembly.Location)}\nvisual_approval=NOT_EVALUATED\n");
        var files = Directory.EnumerateFiles(directory).OrderBy(path => Path.GetFileName(path), StringComparer.Ordinal).ToArray();
        if (files.Length != 22) throw new InvalidOperationException("Unexpected operator comparison file count");
        File.WriteAllLines(Path.Combine(directory, "SHA256SUMS.txt"), files.Select(path => $"{HashFile(path)}  {Path.GetFileName(path)}"));
        Console.WriteLine($"{images} captures, {rows} layout rows, {flagged} flagged: {directory}");
    }

    private static bool WriteGeometry(StreamWriter report, string family, int page, string scenario, Control owner)
    {
        Control Named(string name) => owner.GetVisualDescendants().OfType<Control>().Single(c => c.Name == name);
        Rect At(Control part) => new(part.TranslatePoint(default, owner) ?? throw new InvalidOperationException("Unattached part"), part.Bounds.Size);
        var rotary = owner is RotaryKnob;
        var primary = At(Named(rotary ? "PART_RotaryReadoutWindow" : "PART_SliderSetpointWindow"));
        var mechanism = At(rotary ? owner.GetVisualDescendants().OfType<RotaryKnobDial>().Single() : Named("SliderTrackFrame"));
        Rect? feedback = owner is IndustrialSlider { ShowFeedback: true } ? At(Named("PART_SliderFeedbackWindow")) : null;
        var order = rotary ? new Rect?[] { mechanism, primary } : new Rect?[] { primary, mechanism, feedback };
        var flags = new List<string>();
        double previousBottom = 0;
        foreach (var entry in order)
        {
            if (entry is not { } rect) continue;
            if (rect.Top < previousBottom - .5) flags.Add("OVERLAP");
            if (rect.Width <= 0 || rect.Height <= 0 || rect.Left < -.5 || rect.Right > owner.Bounds.Width + .5 || rect.Bottom > owner.Bounds.Height + .5)
                flags.Add("OUTSIDE");
            previousBottom = rect.Bottom;
        }
        string Format(Rect? r) => r is { } v ? FormattableString.Invariant($"{v.X};{v.Y};{v.Width};{v.Height}") : "";
        report.WriteLine($"{family},{page},{scenario},{Format(primary)},{Format(mechanism)},{Format(feedback)},{string.Join(";", flags)}");
        return flags.Count > 0;
    }

    private static TextBlock Label(string text, double width) => new() { Text = text, Width = width, Foreground = Brushes.White, FontSize = 12 };
    private static string HashFile(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
}
