using System.Globalization;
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

// Real Avalonia templates, not a reconstruction of screenshots. Bitmap DPI is
// independent of the monitor's live compositor scaling.
internal static class GaugeComparison
{
    private sealed record Scenario(string Label, double Value, int Decimals = 2,
        bool Available = true, bool InvalidScale = false);
    private static readonly Scenario[] Scenarios =
    [
        new("NORMAL / +50.02", 50.02), new("CAUTION / +80", 80), new("WARNING / -95", -95),
        new("OUT OF RANGE / +120", 120), new("VALID ZERO", 0), new("NEGATIVE / -12.34", -12.34),
        new("HOST UNAVAILABLE / retained 42", 42, Available: false), new("INVALID / NaN", double.NaN),
        new("INVALID SCALE / retained 42", 42, InvalidScale: true),
        new("DISPLAY OVERFLOW", 123456789012345), new("8 DECIMALS", 0.12345678, 8),
        new("ROUNDED ZERO / -0.004", -0.004)
    ];

    internal static void Run(string directory, bool radial = false)
    {
        directory = Path.Combine(directory, $"{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        using var report = new StreamWriter(Path.Combine(directory, "captures.csv"));
        using var geometry = new StreamWriter(Path.Combine(directory, "geometry.csv"));
        geometry.WriteLine(radial
            ? "kind,page,scenario,unit,dial_text,analog_rect,classic_analog_rect,readout_rect,classic_readout_rect,face_rect,digits_rect,matrix_rect,layout_flags"
            : "kind,page,scenario,unit,dial_text,gauge_width_dip,gauge_height_dip,title_rect,face_rect,dial_rect,matrix_rect,meter_rect,track_rect,progress_rect,deviation_rect,face_clip,meter_clip,track_clip,progress_clip,layout_flags");
        int captures = 0, layouts = 0, flagged = 0;
        report.WriteLine("file,kind,page,dpi,width_dip,height_dip,width_px,height_px");
        File.WriteAllText(Path.Combine(directory, "README.txt"),
            (radial ? "Classic = exact pre-F4D radial template; Industrial90 = F4D external readout, protected internal reference. Same models and data.\n"
                    : "Classic = exact M12F4B gauge templates; Industrial90 = F4C R3 appearance / R4 capture diagnostics. Same models and data.\n") +
            "Real Avalonia raster captures at 96/144/192 DPI; monitor RenderScaling is independent.\n" +
            "Inspect live demo separately at 100/150/200% Windows display scaling. No automatic visual approval.\n" +
            "geometry.csv: one current-theme row per scenario, rectangles x;y;width;height in gauge-relative DIP.\n" +
            "Empty rectangle = not applicable or missing; layout_flags lists diagnostic checks, not pixel/glyph validation.\n" +
            "summary.txt and SHA256SUMS.txt are written only after all 48 captures and 48 layout rows complete.\n");
        foreach (var kind in radial ? new[] { "RadialInternal", "RadialHalf", "RadialFull", "RadialRotated" }
                     : new[] { "DigitalGauge", "LinearGauge", "LinearGaugeVertical", "DeviationGauge" })
        {
            var gaugeSize = radial ? new Size(300, 362) : kind switch
            {
                "LinearGaugeVertical" => new Size(140, 205),
                "DigitalGauge" => new Size(300, 156),
                "LinearGauge" => new Size(300, 84),
                _ => new Size(300, 110)
            };
            var themeKey = radial ? "ClassicRadialGauge" : "Classic" + (kind == "LinearGaugeVertical" ? "LinearGauge" : kind);
            if (!Application.Current!.Resources.TryGetResource(themeKey, null, out var resource) || resource is not ControlTheme classicTheme)
                throw new InvalidOperationException($"Missing baseline theme: {themeKey}");
            for (var start = 0; start < Scenarios.Length; start += 3)
            {
                var page = start / 3 + 1;
                var size = new Size(660, 44 + 3 * (gaugeSize.Height + 30));
                var content = new StackPanel { Spacing = 6, Margin = new Thickness(10) };
                var labels = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12 };
                labels.Children.Add(Label(radial ? "CLASSIC / PRE-F4D" : "CLASSIC / M12F4B", 308));
                labels.Children.Add(Label(radial ? "INDUSTRIAL90 / M12F4D" : "INDUSTRIAL90 / M12F4C R4", 308));
                content.Children.Add(labels);
                var pairs = new List<(GaugeBase Classic, GaugeBase Current, string Scenario)>();
                foreach (var scenario in Scenarios.Skip(start).Take(3))
                {
                    var first = Create(kind, scenario, gaugeSize);
                    first.Theme = classicTheme;
                    var second = Create(kind, scenario, gaugeSize);
                    pairs.Add((first, second, scenario.Label));
                    content.Children.Add(Label(scenario.Label, 628));
                    var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12 };
                    row.Children.Add(Card(first, gaugeSize));
                    row.Children.Add(Card(second, gaugeSize));
                    content.Children.Add(row);
                }
                var root = new Border { Width = size.Width, Height = size.Height,
                    Background = Brush.Parse("#1C1F21"), Child = content };
                var window = new Window { Content = root, Width = size.Width, Height = size.Height,
                    ShowActivated = false, ShowInTaskbar = false,
                    Position = new PixelPoint(-32000, -32000) };
                try
                {
                    window.Show();
                    Dispatcher.UIThread.RunJobs();
                    window.UpdateLayout();
                    root.Measure(size);
                    root.Arrange(new Rect(size));
                    foreach (var pair in pairs)
                    {
                        if (pair.Classic.Bounds.Size != gaugeSize || pair.Current.Bounds.Size != gaugeSize ||
                            pair.Classic.GetVisualDescendants().OfType<SevenSegmentDial>().Any() ||
                            !pair.Current.GetVisualDescendants().OfType<SevenSegmentDial>().Any())
                            throw new InvalidOperationException($"Comparison layout/theme mismatch: {kind}, page {page}");
                        if (radial ? WriteRadialGeometry(geometry, kind, page, pair.Scenario, pair.Classic, pair.Current)
                                   : WriteGeometry(geometry, kind, page, pair.Scenario, pair.Current)) flagged++;
                        layouts++;
                    }
                    geometry.Flush();
                    foreach (var dpi in new[] { 96, 144, 192 })
                    {
                        var pixels = PixelSize.FromSize(size, dpi / 96.0);
                        var file = $"{kind}-p{page}-{dpi}dpi.png";
                        using var bitmap = new RenderTargetBitmap(pixels, new Vector(dpi, dpi));
                        bitmap.Render(root);
                        bitmap.Save(Path.Combine(directory, file));
                        report.WriteLine(FormattableString.Invariant($"{file},{kind},{page},{dpi},{size.Width},{size.Height},{pixels.Width},{pixels.Height}"));
                        captures++;
                        report.Flush();
                    }
                }
                finally { window.Close(); }
            }
        }
        report.Close();
        geometry.Close();
        if (captures != 48 || layouts != 48)
            throw new InvalidOperationException($"Incomplete comparison: {captures} images, {layouts} layouts");
        File.WriteAllText(Path.Combine(directory, "summary.txt"),
            $"revision={(radial ? "M12F4D" : "M12F4C R4")}\nimages={captures}\nlayout_rows={layouts}\nflagged_layouts={flagged}\n" +
            $"library_sha256={HashFile(typeof(GaugeBase).Assembly.Location)}\n" +
            $"demo_sha256={HashFile(typeof(GaugeComparison).Assembly.Location)}\n" +
            "visual_approval=NOT_EVALUATED\n");
        var files = Directory.EnumerateFiles(directory).OrderBy(path => Path.GetFileName(path), StringComparer.Ordinal).ToArray();
        if (files.Length != 52) // 48 PNG + captures.csv + geometry.csv + README.txt + summary.txt
            throw new InvalidOperationException($"Unexpected evidence file count: {files.Length}");
        File.WriteAllLines(Path.Combine(directory, "SHA256SUMS.txt"),
            files.Select(path => $"{HashFile(path)}  {Path.GetFileName(path)}"));
        Console.WriteLine($"{captures} comparison captures, {layouts} layout rows, {flagged} flagged: {directory}");
    }

    // Geometry is observed after actual Avalonia layout. It cannot certify glyph
    // visibility, contrast, clipping within a custom renderer, or pixel parity.
    private static bool WriteGeometry(StreamWriter report, string kind, int page, string scenario, GaugeBase gauge)
    {
        var parts = gauge.GetVisualDescendants().OfType<Control>().ToArray();
        Control? Named(string name) => parts.FirstOrDefault(part => part.Name == name);
        var title = Named("PART_GaugeTitle") ?? parts.OfType<TextBlock>().FirstOrDefault(part => part.Text == gauge.Title);
        var face = Named("PART_ReadoutGroup");
        var dial = parts.OfType<SevenSegmentDial>().Single();
        var matrix = Named("PART_GaugeStatus");
        var meter = Named("PART_Meter");
        var track = Named("PART_Track");
        var progress = Named("PART_ReadingBar");
        var deviation = parts.OfType<DeviationGaugeDial>().FirstOrDefault();
        Rect? At(Control? part) => part is not null && part.TranslatePoint(default, gauge) is { } origin
            ? new Rect(origin, part.Bounds.Size) : null;
        var titleRect = At(title); var faceRect = At(face); var dialRect = At(dial);
        var matrixRect = At(matrix); var meterRect = At(meter); var trackRect = At(track);
        // Hidden ProgressBar bounds may be stale. Do not treat them as visible geometry.
        var progressRect = progress is { IsVisible: true } ? At(progress) : null;
        var deviationRect = At(deviation);
        var flags = new List<string>();
        const double tolerance = .5;
        bool Contains(Rect outer, Rect inner, double inset = 0) =>
            inner.Left >= outer.Left + inset - tolerance && inner.Right <= outer.Right - inset + tolerance &&
            inner.Top >= outer.Top + inset - tolerance && inner.Bottom <= outer.Bottom - inset + tolerance;
        bool Positive(Rect rect) => rect.Width > 0 && rect.Height > 0;
        bool Overlaps(Rect a, Rect b) => Math.Min(a.Right, b.Right) - Math.Max(a.Left, b.Left) > tolerance &&
            Math.Min(a.Bottom, b.Bottom) - Math.Max(a.Top, b.Top) > tolerance;
        var gaugeRect = new Rect(gauge.Bounds.Size);
        if (faceRect is not { } f || !Positive(f) || !Contains(gaugeRect, f)) flags.Add("FACE_BOUNDS");
        if (faceRect is not { } bezel || dialRect is not { } d || !Positive(d) || !Contains(bezel, d, 2)) flags.Add("DIAL_INSET");
        if (titleRect is not { } t || !Positive(t) || !Contains(gaugeRect, t)) flags.Add("TITLE_BOUNDS");
        if (titleRect is { } caption && faceRect is { } display && Overlaps(caption, display)) flags.Add("TITLE_FACE_OVERLAP");
        if (face?.ClipToBounds != true) flags.Add("FACE_CLIP");
        if (gauge is LinearGauge)
        {
            if (faceRect is not { } linearFace || meterRect is not { } m || !Positive(m) ||
                m.Top < linearFace.Bottom + 3 - tolerance || !Contains(gaugeRect, m)) flags.Add("METER_BOUNDS_OR_GAP");
            if (meterRect is not { } meterBounds || trackRect is not { } trackBounds ||
                !Positive(trackBounds) || !Contains(meterBounds, trackBounds)) flags.Add("TRACK_BOUNDS");
            if (progress is { IsVisible: true } && (progressRect is not { } reading || trackRect is not { } trackArea || !Positive(reading) || !Contains(trackArea, reading))) flags.Add("PROGRESS_BOUNDS");
            if (meter?.ClipToBounds != true || track?.ClipToBounds != true || progress?.ClipToBounds != true) flags.Add("METER_CLIP");
        }
        else if (gauge is DeviationGauge)
        {
            if (faceRect is not { } deviationFace || deviationFace.Top < 3 - tolerance || deviationRect is not { } bar ||
                !Positive(bar) || bar.Top < deviationFace.Bottom + 6 - tolerance || !Contains(gaugeRect, bar)) flags.Add("DEVIATION_BOUNDS_OR_GAP");
        }
        else if (faceRect is not { } digitalFace || dialRect is not { } digits || matrixRect is not { } status ||
            !Positive(status) || status.Top < digits.Bottom + 3 - tolerance || !Contains(digitalFace, status, 2)) flags.Add("MATRIX_BOUNDS_OR_GAP");
        if (!string.Equals(dial.Unit, gauge.Unit, StringComparison.Ordinal)) flags.Add("UNIT_BINDING");
        var fields = new[] { kind, page.ToString(CultureInfo.InvariantCulture), scenario, dial.Unit, dial.Text,
            Number(gauge.Bounds.Width), Number(gauge.Bounds.Height), Rectangle(titleRect), Rectangle(faceRect), Rectangle(dialRect),
            Rectangle(matrixRect), Rectangle(meterRect), Rectangle(trackRect), Rectangle(progressRect), Rectangle(deviationRect),
            Clip(face), Clip(meter), Clip(track), Clip(progress), flags.Count == 0 ? "NONE" : string.Join(";", flags) };
        report.WriteLine(string.Join(",", fields.Select(Csv)));
        return flags.Count != 0;
    }

    private static bool WriteRadialGeometry(StreamWriter report, string kind, int page, string scenario, GaugeBase classic, GaugeBase current)
    {
        var analog = current.GetVisualDescendants().OfType<RadialGaugeDial>().Single();
        var oldAnalog = classic.GetVisualDescendants().OfType<RadialGaugeDial>().Single();
        var readout = current.GetVisualDescendants().OfType<StackPanel>().Single(c => c.Name == "PART_RadialReadout");
        var oldReadout = classic.GetVisualDescendants().OfType<StackPanel>().Single(c => c.Name == "PART_RadialReadout");
        var face = current.GetVisualDescendants().OfType<Border>().Single(c => c.Name == "PART_RadialExternalFace");
        var digits = current.GetVisualDescendants().OfType<SevenSegmentDial>().Single();
        var matrix = current.GetVisualDescendants().OfType<LedMatrixDial>().Single();
        var internalValue = current.GetVisualDescendants().OfType<TextBlock>().Single(c => c.Name == "PART_RadialInternalValue");
        var internalStatus = current.GetVisualDescendants().OfType<TextBlock>().Single(c => c.Name == "PART_RadialInternalStatus");
        Rect At(Control part, GaugeBase owner) => new(part.TranslatePoint(default, owner)!.Value, part.Bounds.Size);
        var a = At(analog, current); var oldA = At(oldAnalog, classic);
        var r = At(readout, current); var oldR = At(oldReadout, classic);
        var flags = new List<string>();
        if (a != oldA) flags.Add("ANALOG_LAYOUT_CHANGED");
        var inside = kind == "RadialInternal";
        if (face.IsVisible != (kind == "RadialRotated") || internalValue.IsVisible != inside || internalStatus.IsVisible != inside)
            flags.Add("READOUT_VISIBILITY");
        Rect? f = null, d = null, m = null;
        if (inside)
        {
            if (r != oldR || internalValue.Text != current.FormattedValue) flags.Add("INTERNAL_REFERENCE_CHANGED");
        }
        else if (face.IsVisible)
        {
            f = At(face, current); d = At(digits, current); m = At(matrix, current);
            var bezel = f.Value; var value = d.Value; var status = m.Value;
            if (bezel.Top < a.Bottom + 4 || bezel.Bottom > current.Bounds.Height + .5 || bezel.Left < 0 || bezel.Right > current.Bounds.Width + .5) flags.Add("FACE_BOUNDS_OR_GAP");
            if (value.Width <= 0 || value.Height <= 0 || value.Top < bezel.Top + 2 || value.Left < bezel.Left + 2 || value.Right > bezel.Right - 2 || status.Top < value.Bottom + 3 || status.Bottom > bezel.Bottom - 2) flags.Add("DISPLAY_INSET_OR_GAP");
            if (!face.ClipToBounds || digits.Unit != current.Unit) flags.Add("CLIP_OR_UNIT");
        }
        report.WriteLine(string.Join(",", new[] { kind, page.ToString(CultureInfo.InvariantCulture), scenario, current.Unit,
            inside ? internalValue.Text : digits.Text, Rectangle(a), Rectangle(oldA), Rectangle(r), Rectangle(oldR),
            Rectangle(f), Rectangle(d), Rectangle(m), flags.Count == 0 ? "NONE" : string.Join(";", flags) }.Select(Csv)));
        return flags.Count != 0;
    }

    private static string Number(double value) => value.ToString("0.###", CultureInfo.InvariantCulture);
    private static string Rectangle(Rect? rect) => rect is { } r
        ? string.Join(";", Number(r.X), Number(r.Y), Number(r.Width), Number(r.Height)) : string.Empty;
    private static string Clip(Control? control) => control is null ? string.Empty : control.ClipToBounds ? "true" : "false";
    private static string Csv(string? value) => "\"" + (value ?? string.Empty).Replace("\"", "\"\"") + "\"";
    private static string HashFile(string path)
    {
        using var stream = File.OpenRead(path);
        return Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
    }

    private static TextBlock Label(string text, double width) => new()
    { Text = text, Width = width, Height = 18, FontSize = 12, Foreground = Brush.Parse("#E5E7DE") };

    private static Border Card(GaugeBase gauge, Size size) => new()
    {
        Width = 308, Height = size.Height,
        Background = Brush.Parse("#292C2F"), Child = gauge
    };

    private static GaugeBase Create(string kind, Scenario scenario, Size size)
    {
        GaugeBase gauge = kind switch
        {
            "RadialInternal" => new RadialGauge { Title = "INTERNAL REFERENCE", Unit = "bar" },
            "RadialHalf" => new RadialGauge { Title = "HALF SCALE", Unit = "%", StartAngle = -90, SweepAngle = 180, MajorTickCount = 6 },
            "RadialFull" => new RadialGauge { Title = "FULL SCALE", Unit = "rpm", StartAngle = 0, SweepAngle = 360 },
            "RadialRotated" => new RadialGauge { Title = "ROTATED SCALE", Unit = "MPa", StartAngle = 0, SweepAngle = 270 },
            "DigitalGauge" => new DigitalGauge { Title = "GRID FREQUENCY", Unit = "Hz" },
            "LinearGauge" => new LinearGauge { Title = "FEEDWATER FLOW", Unit = "bar" },
            "LinearGaugeVertical" => new LinearGauge { Title = "LEVEL", Unit = "%", Orientation = GaugeOrientation.Vertical },
            _ => new DeviationGauge { Title = "LOAD ERROR", Unit = "MW", Setpoint = 10, Deadband = 1 }
        };
        gauge.Width = size.Width;
        gauge.Height = size.Height;
        gauge.Minimum = -100;
        gauge.Maximum = scenario.InvalidScale ? -100 : 100;
        gauge.CautionLow = -70; gauge.CautionHigh = 70;
        gauge.WarningLow = -90; gauge.WarningHigh = 90;
        gauge.DecimalPlaces = scenario.Decimals;
        gauge.Value = gauge is DeviationGauge deviation ? deviation.Setpoint + scenario.Value : scenario.Value;
        gauge.IsAvailable = scenario.Available;
        return gauge;
    }
}
