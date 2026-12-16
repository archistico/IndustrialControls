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
internal static class VesselComparison
{
    private sealed record Scenario(string Label, Func<Control> Create);

    private static TankDisplay Tank(double value, SignalQuality quality = SignalQuality.Good, int decimals = 1,
        TankShape shape = TankShape.RoundedRectangle, TankMaterial material = TankMaterial.Liquid,
        bool invalidRange = false) => new()
    {
        Width = 360, Height = 310, Title = "TANK LEVEL", Minimum = 0, Maximum = invalidRange ? 0 : 100,
        Value = value, Unit = "cm", Quality = quality, DecimalPlaces = decimals, Shape = shape,
        Material = material, FillBrush = material == TankMaterial.Granular ? Brushes.Tan : Brushes.SteelBlue,
        Thresholds = TankThresholds.CreateOptional(lowLow: 10, high: 80, highHigh: 90)
    };

    private static ValveIndicator Valve(ValveState state, double position,
        SignalQuality stateQuality = SignalQuality.Good, SignalQuality positionQuality = SignalQuality.Good,
        ValveKind kind = ValveKind.Gate, Orientation orientation = Orientation.Horizontal,
        bool showPosition = true) => new()
    {
        Width = 280, Height = 240, Title = "VALVE FEEDBACK", State = state, Position = position,
        StateQuality = stateQuality, PositionQuality = positionQuality, Kind = kind,
        Orientation = orientation, ShowPosition = showPosition, CheckEndPositions = true
    };

    private static readonly Scenario[] Tanks =
    [
        new("NORMAL / CIRCLE", () => Tank(62, shape: TankShape.Circle)),
        new("ZERO / GRANULAR", () => Tank(0, material: TankMaterial.Granular)),
        new("HIGH HIGH", () => Tank(95)),
        new("UNCERTAIN", () => Tank(42, SignalQuality.Uncertain)),
        new("UNAVAILABLE", () => Tank(42, SignalQuality.Unavailable)),
        new("INVALID RANGE", () => Tank(42, invalidRange: true)),
        new("DISPLAY OVERFLOW", () => Tank(1e20)),
        new("EIGHT DECIMALS", () => Tank(52.12345678, decimals: 8))
    ];

    private static readonly Scenario[] Valves =
    [
        new("CLOSED / ZERO", () => Valve(ValveState.Closed, 0)),
        new("OPEN / FULL", () => Valve(ValveState.Open, 100, kind: ValveKind.Ball)),
        new("ENDPOINT MISMATCH", () => Valve(ValveState.Open, 42, kind: ValveKind.Butterfly)),
        new("UNCERTAIN POSITION", () => Valve(ValveState.Transit, 42, positionQuality: SignalQuality.Uncertain, kind: ValveKind.Control)),
        new("BAD STATE / VALID POSITION", () => Valve(ValveState.Open, 42, stateQuality: SignalQuality.Bad)),
        new("POSITION UNAVAILABLE", () => Valve(ValveState.Open, 42, positionQuality: SignalQuality.Unavailable)),
        new("ABOVE RANGE / VERTICAL", () => Valve(ValveState.Transit, 112, orientation: Orientation.Vertical)),
        new("HIDDEN POSITION", () => Valve(ValveState.Closed, 42, showPosition: false))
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
            geometry.WriteLine("family,page,scenario,symbol_rect,readout_rect,state_rect,position_status_rect,flags");
            foreach (var (family, scenarios, w, h) in new[] { ("TankDisplay", Tanks, 360d, 310d), ("ValveIndicator", Valves, 280d, 240d) })
            {
                if (!Application.Current!.Resources.TryGetResource("Classic" + family, null, out var resource) || resource is not ControlTheme classic)
                    throw new InvalidOperationException("Missing classic theme: " + family);
                var size = new Size(2 * w + 44, 2 * h + 112);
                for (int start = 0; start < scenarios.Length; start += 2)
                {
                    var page = start / 2 + 1;
                    var stack = new StackPanel { Margin = new Thickness(10), Spacing = 6 };
                    var heading = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12 };
                    heading.Children.Add(Label("CLASSIC / PRE-F4F1", w));
                    heading.Children.Add(Label("INDUSTRIAL90 / F4F1", w));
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
        if (images != 24 || rows != 16) throw new InvalidOperationException("Incomplete vessel comparison");
        File.WriteAllText(Path.Combine(directory, "README.txt"),
            "Real Avalonia templates: 8 tank and 8 valve scenarios, 4 pages each, 96/144/192 raster DPI.\n" +
            "Geometry in control-relative DIP; a blank field is a hidden or non-applicable part. Flags do not certify pixels or contrast.\n" +
            "Check minimum dimensions, long units, quality, state independence and real monitor scaling in the live demo.\n");
        File.WriteAllText(Path.Combine(directory, "summary.txt"),
            $"revision=M12F4F1\nimages={images}\nlayout_rows={rows}\nflagged_layouts={flagged}\nlibrary_sha256={HashFile(typeof(TankDisplay).Assembly.Location)}\ndemo_sha256={HashFile(typeof(VesselComparison).Assembly.Location)}\nvisual_approval=NOT_EVALUATED\n");
        var files = Directory.EnumerateFiles(directory).OrderBy(path => Path.GetFileName(path), StringComparer.Ordinal).ToArray();
        if (files.Length != 28) throw new InvalidOperationException("Unexpected vessel comparison file count");
        File.WriteAllLines(Path.Combine(directory, "SHA256SUMS.txt"), files.Select(path => $"{HashFile(path)}  {Path.GetFileName(path)}"));
        Console.WriteLine($"{images} captures, {rows} layout rows, {flagged} flagged: {directory}");
    }

    private static bool WriteGeometry(StreamWriter report, string family, int page, string scenario, Control owner)
    {
        Control Named(string name) => owner.GetVisualDescendants().OfType<Control>().Single(c => c.Name == name);
        Rect At(Control part) => new Rect(part.Bounds.Size).TransformToAABB(part.TransformToVisual(owner) ?? throw new InvalidOperationException("Unattached part"));
        var tank = owner is TankDisplay;
        var symbol = At(tank ? owner.GetVisualDescendants().OfType<TankDial>().Single() : owner.GetVisualDescendants().OfType<ValveDial>().Single());
        var state = At(Named(tank ? "PART_TankStatusWindow" : "PART_ValveStatePrimary"));
        var showPosition = tank || ((ValveIndicator)owner).ShowPosition;
        Rect? number = showPosition ? At(Named(tank ? "PART_TankReadoutWindow" : "PART_ValveReadoutWindow")) : null;
        Rect? positionStatus = !tank && showPosition ? At(Named("PART_ValvePositionWindow")) : null;
        var order = tank ? new Rect?[] { symbol, number, state } : new Rect?[] { symbol, number, state, positionStatus };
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
        report.WriteLine($"{family},{page},{scenario},{Format(symbol)},{Format(number)},{Format(state)},{Format(positionStatus)},{string.Join(";", flags)}");
        return flags.Count > 0;
    }

    private static TextBlock Label(string text, double width) => new() { Text = text, Width = width, Foreground = Brushes.White, FontSize = 12 };
    private static string HashFile(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
}
