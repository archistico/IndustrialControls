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

// Static real-template comparison; transient press and blink require the live demo.
internal static class PushButtonComparison
{
    private sealed record Scenario(string Caption, string Secondary, IndustrialLampColor Color,
        bool On, bool Toggle = false, bool Latched = false, bool Interlocked = false,
        bool Enabled = true, IndustrialLampState State = IndustrialLampState.Normal);

    private static readonly Scenario[] Scenarios =
    [
        new("START", "MOMENTARY", IndustrialLampColor.Green, true),
        new("STOP", "MOMENTARY", IndustrialLampColor.Red, true),
        new("ENABLE", "TOGGLE / LAMP OFF", IndustrialLampColor.Amber, false, true),
        new("REMOTE", "LATCH / LAMP ON", IndustrialLampColor.Blue, true, true, true),
        new("ENABLE", "LATCH / LAMP OFF", IndustrialLampColor.Amber, false, true, true),
        new("REMOTE", "RELEASED / LAMP ON", IndustrialLampColor.Blue, true, true),
        new("START", "INTERLOCKED", IndustrialLampColor.Green, true, Interlocked: true),
        new("ENABLE", "LATCH / INTERLOCK", IndustrialLampColor.Amber, false, true, true, true),
        new("STOP", "DISABLED", IndustrialLampColor.Red, false, Enabled: false),
        new("QUALITY", "LAMP FAULT", IndustrialLampColor.Yellow, true, State: IndustrialLampState.Fault),
        new("QUALITY", "LAMP UNAVAILABLE", IndustrialLampColor.White, true, State: IndustrialLampState.Unavailable),
        new("RUN / PAUSE", "RECORDER", IndustrialLampColor.Green, false),
        // Matched comparisons: identical caption, colour and size; only state varies.
        new("ENABLE", "TOGGLE", IndustrialLampColor.Amber, false, true),
        new("ENABLE", "TOGGLE", IndustrialLampColor.Amber, true, true),
        new("ENABLE", "TOGGLE", IndustrialLampColor.Amber, true, true, true),
        new("ENABLE", "TOGGLE", IndustrialLampColor.Amber, false, true, true),
        new("ENABLE", "TOGGLE", IndustrialLampColor.Amber, true, true, Enabled: false),
        new("ENABLE", "TOGGLE", IndustrialLampColor.Amber, false, true, Enabled: false)
    ];

    internal static void Run(string directory)
    {
        directory = Path.Combine(directory, $"{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        if (!Application.Current!.Resources.TryGetResource("ClassicIlluminatedPushButton", null, out var resource) || resource is not ControlTheme classic)
            throw new InvalidOperationException("Missing classic pushbutton theme");
        using var captures = new StreamWriter(Path.Combine(directory, "captures.csv"));
        using var geometry = new StreamWriter(Path.Combine(directory, "geometry.csv"));
        captures.WriteLine("file,page,dpi,width_px,height_px");
        geometry.WriteLine("page,scenario,bezel_rect,cap_rect,plate_rect,cap_dx,cap_dy,cap_scale,shadow_visible,light_opacity,command_status,flags");
        var size = new Size(540, 770);
        int images = 0, layouts = 0, flagged = 0;
        for (int start = 0; start < Scenarios.Length; start += 3)
        {
            int page = start / 3 + 1;
            var stack = new StackPanel { Margin = new Thickness(10), Spacing = 6 };
            var heading = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12 };
            heading.Children.Add(Label("CLASSIC / PRE-F4E", 240));
            heading.Children.Add(Label("INDUSTRIAL90 / M12F4E R3", 240));
            stack.Children.Add(heading);
            var pairs = new List<(IlluminatedPushButton Old, IlluminatedPushButton New, Scenario Scenario)>();
            foreach (var scenario in Scenarios.Skip(start).Take(3))
            {
                var old = Create(scenario); old.Theme = classic;
                var current = Create(scenario);
                pairs.Add((old, current, scenario));
                stack.Children.Add(Label($"{scenario.Caption} / {scenario.Secondary} — {(scenario.On ? "ON" : "OFF")} / {(scenario.Latched ? "LATCHED" : "RELEASED")} / {(scenario.Enabled && !scenario.Interlocked ? "AVAILABLE" : "BLOCKED")}", 510));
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
                    if (pair.Old.Bounds.Size != pair.New.Bounds.Size || pair.New.Bounds.Size != new Size(240, 210))
                        throw new InvalidOperationException("Comparison sizes differ");
                    if (WriteGeometry(geometry, page, pair.New, pair.Scenario)) flagged++;
                    layouts++;
                }
                geometry.Flush();
                foreach (int dpi in new[] { 96, 144, 192 })
                {
                    var pixels = PixelSize.FromSize(size, dpi / 96.0);
                    string file = $"IlluminatedPushButton-p{page}-{dpi}dpi.png";
                    using var bitmap = new RenderTargetBitmap(pixels, new Vector(dpi, dpi));
                    bitmap.Render(root); bitmap.Save(Path.Combine(directory, file));
                    captures.WriteLine(FormattableString.Invariant($"{file},{page},{dpi},{pixels.Width},{pixels.Height}"));
                    images++;
                }
                captures.Flush();
            }
            finally { window.Close(); }
        }
        captures.Close(); geometry.Close();
        if (images != 18 || layouts != 18) throw new InvalidOperationException("Incomplete pushbutton comparison");
        File.WriteAllText(Path.Combine(directory, "README.txt"),
            "Classic pre-F4E vs F4E R3: real Avalonia instances, same states and 240x210 DIP.\n" +
            "18 static scenarios, 6 pages at 96/144/192 raster DPI. Geometry in control-relative DIP.\n" +
            "Manual live checks: hold/release, focus/keyboard, command inhibition, blinking, long captions and monitor scaling.\n" +
            "Geometry flags are diagnostic only; not a pixel or approval test.\n");
        File.WriteAllText(Path.Combine(directory, "summary.txt"),
            $"revision=M12F4E-R3\nimages={images}\nlayout_rows={layouts}\nflagged_layouts={flagged}\nlibrary_sha256={HashFile(typeof(IlluminatedPushButton).Assembly.Location)}\ndemo_sha256={HashFile(typeof(PushButtonComparison).Assembly.Location)}\nvisual_approval=NOT_EVALUATED\n");
        var files = Directory.EnumerateFiles(directory).OrderBy(path => Path.GetFileName(path), StringComparer.Ordinal).ToArray();
        if (files.Length != 22) throw new InvalidOperationException("Unexpected comparison file count");
        File.WriteAllLines(Path.Combine(directory, "SHA256SUMS.txt"), files.Select(path => $"{HashFile(path)}  {Path.GetFileName(path)}"));
        Console.WriteLine($"{images} captures, {layouts} layout rows, {flagged} flagged: {directory}");
    }

    private static IlluminatedPushButton Create(Scenario s) => new()
    {
        Width = 240, Height = 210, Content = s.Caption, SecondaryCaption = s.Secondary,
        LampColor = s.Color, IsLampOn = s.On, LampState = s.State,
        ActionMode = s.Toggle ? IlluminatedPushButtonMode.Toggle : IlluminatedPushButtonMode.Momentary,
        IsLatched = s.Latched, IsInterlocked = s.Interlocked, IsEnabled = s.Enabled,
        InterlockReason = "START PERMISSIVE MISSING"
    };

    private static TextBlock Label(string text, double width) => new() { Text = text, Width = width, Foreground = Brushes.White, FontSize = 12 };
    private static string HashFile(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();

    private static bool WriteGeometry(StreamWriter report, int page, IlluminatedPushButton button, Scenario scenario)
    {
        Control Named(string name) => button.GetVisualDescendants().OfType<Control>().Single(c => c.Name == name);
        Rect At(Control part) => new(part.TranslatePoint(default, button) ?? throw new InvalidOperationException("Unattached part"), part.Bounds.Size);
        var bezel = At(Named("PART_Bezel"));
        var face = Named("PART_ButtonFace");
        var cap = At(face); var plate = At(Named("PART_CaptionPlate"));
        var light = Named("PART_CapLight");
        var dx = face.RenderTransform?.Value.M31 ?? 0; var dy = face.RenderTransform?.Value.M32 ?? 0;
        var lens = Named("PART_PushButtonLens");
        var scale = lens.RenderTransform?.Value.M11 ?? 1;
        var shadow = Named("PART_CapShadow").IsVisible;
        var status = (TextBlock)Named("PART_CommandStatus");
        var flags = new List<string>();
        if (Math.Abs(scale - (scenario.Latched ? .656 : 1)) > .000001 || shadow || Math.Abs((lens.RenderTransform?.Value.M22 ?? 1) - scale) > .000001) flags.Add("CAP_DEPTH");
        var expectedLight = scenario.On && scenario.State == IndustrialLampState.Normal ? 1d : 0d;
        if (Math.Abs(light.Opacity - expectedLight) > .000001) flags.Add("OPTICAL_RANGE");
        if (!status.IsVisible || status.Text != button.StatusText) flags.Add("COMMAND_STATUS");
        if (cap.Left < bezel.Left || cap.Top < bezel.Top || cap.Right > bezel.Right || cap.Bottom > bezel.Bottom) flags.Add("CAP_OUTSIDE_BEZEL");
        if (plate.Top < bezel.Bottom + 5.9) flags.Add("PLATE_GAP");
        if (plate.Left < 0 || plate.Right > button.Bounds.Width || plate.Bottom > button.Bounds.Height) flags.Add("PLATE_OUTSIDE");
        if (dx != 0 || dy != 0 || Math.Abs(cap.Center.X - bezel.Center.X) > .5 || Math.Abs(cap.Center.Y - bezel.Center.Y) > .5) flags.Add("MECHANICAL_OFFSET");
        string Format(Rect r) => FormattableString.Invariant($"{r.X};{r.Y};{r.Width};{r.Height}");
        report.WriteLine(FormattableString.Invariant($"{page},{scenario.Caption} / {scenario.Secondary},{Format(bezel)},{Format(cap)},{Format(plate)},{dx},{dy},{scale},{shadow},{light.Opacity},{status.Text},{string.Join(";", flags)}"));
        return flags.Count > 0;
    }
}
