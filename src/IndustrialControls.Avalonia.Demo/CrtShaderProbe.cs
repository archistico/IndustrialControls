using System.Diagnostics;
using System.Security.Cryptography;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Rendering.SceneGraph;
using Avalonia.Platform;
using Avalonia.Skia;
using Avalonia.Threading;
using IndustrialControls.Avalonia.Controls;
using SkiaSharp;

namespace IndustrialControls.Avalonia.Demo;

// CRT05 experiment only. No library dependency, shared native state or timer.
internal static class CrtShaderProbe
{
    internal const string Source = """
        uniform shader frame;
        uniform float attenuation;
        half4 main(float2 p) {
            half4 c = frame.eval(p);
            float gain = 1.0 - attenuation * mod(floor(p.y), 2.0);
            return half4(c.rgb * gain, c.a);
        }
        """;
    internal const string InvalidSource = "not valid SkSL";
    internal static readonly SKImageInfo FrameInfo = new(640, 480, SKColorType.Bgra8888, SKAlphaType.Opaque);

    // Failure before submission leaves the already drawn CRT04 image intact.
    internal static bool TryDraw(SKCanvas canvas, byte[] bgra, float attenuation, string source, out string diagnostic)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        ArgumentNullException.ThrowIfNull(bgra);
        if (bgra.Length != 640 * 480 * 4) throw new ArgumentException("Expected 640x480 BGRA.", nameof(bgra));
        if (!float.IsFinite(attenuation) || attenuation < 0 || attenuation > 1)
            throw new ArgumentOutOfRangeException(nameof(attenuation));
        try
        {
            using var effect = SKRuntimeEffect.CreateShader(source, out var errors);
            if (effect is null) { diagnostic = "compile: " + errors; return false; }
            using var image = SKImage.FromPixelCopy(FrameInfo, bgra);
            if (image is null) { diagnostic = "image unavailable"; return false; }
            using var child = image.ToShader(SKShaderTileMode.Clamp, SKShaderTileMode.Clamp,
                new SKSamplingOptions(SKFilterMode.Nearest));
            if (child is null) { diagnostic = "image shader unavailable"; return false; }
            using var uniforms = new SKRuntimeEffectUniforms(effect);
            uniforms["attenuation"] = attenuation;
            using var children = new SKRuntimeEffectChildren(effect);
            children["frame"] = child;
            using var shader = effect.ToShader(uniforms, children);
            if (shader is null) { diagnostic = "runtime shader unavailable"; return false; }
            using var paint = new SKPaint { Shader = shader, IsAntialias = false };
            canvas.DrawRect(new SKRect(0, 0, 640, 480), paint);
            diagnostic = "submitted";
            return true;
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            diagnostic = ex.GetType().Name + ": " + ex.Message;
            return false;
        }
    }

    internal static byte[] Sample(CrtFace face)
    {
        var buffer = new CrtTerminalBuffer();
        buffer.WriteLine("CRT05 / SKSL BACKEND PROBE", CrtCellAttributes.Intense);
        buffer.WriteLine("ORIGINAL CRT03 BITMAP / CRT04 CASE");
        for (int i = 3; i < 30; i++) buffer.WriteLine($"{i:000}  ACQUISITION ACTIVE / CHANNEL {i % 8:00}");
        buffer.Write("030  LAST VISIBLE ROW", CrtCellAttributes.Inverse);
        face.Present(buffer.GetViewportSnapshot());
        return CrtFace.ToBgra(face.Frame!);
    }

    // Always draw the ordinary face first. The overlay owns no native handles.
    private static Grid CreatePanel(float attenuation, string source, bool forceFallback, out ProbeOverlay overlay)
    {
        var face = new CrtFace { Width = 712, Height = 576 };
        overlay = new ProbeOverlay(Sample(face), attenuation, source, forceFallback)
        { Width = 640, Height = 480 };
        var canvas = new Canvas { Width = 712, Height = 576, IsHitTestVisible = false };
        Canvas.SetLeft(overlay, 36); Canvas.SetTop(overlay, 48);
        canvas.Children.Add(overlay);
        return new Grid { Width = 712, Height = 576, Children = { face, canvas } };
    }

    private sealed class ProbeOverlay(byte[] pixels, float attenuation, string source, bool forceFallback) : Control
    {
        private string _status = "not rendered";
        internal string Status => Volatile.Read(ref _status);
        public override void Render(DrawingContext context)
        {
            base.Render(context);
            if (forceFallback) { Volatile.Write(ref _status, "fallback: forced"); return; }
            context.Custom(new ProbeOperation(new Rect(Bounds.Size), pixels, attenuation, source,
                s => Volatile.Write(ref _status, s)));
        }
    }

    private sealed class ProbeOperation(Rect bounds, byte[] pixels, float attenuation, string source, Action<string> status)
        : ICustomDrawOperation
    {
        public Rect Bounds => bounds;
        public bool HitTest(Point p) => false;
        public bool Equals(ICustomDrawOperation? other) => ReferenceEquals(this, other);
        public void Dispose() { }
        public void Render(ImmediateDrawingContext context)
        {
            var feature = context.TryGetFeature<ISkiaSharpApiLeaseFeature>();
            if (feature is null) { status("fallback: no Skia lease feature"); return; }
            try
            {
                using var lease = feature.Lease();
                // Do not incorrectly composite a translucent visual with a second opaque copy.
                if (lease.CurrentOpacity != 1) { status("fallback: non-opaque visual"); return; }
                var canvas = lease.SkCanvas;
                canvas.Save();
                try
                {
                    canvas.ClipRect(new SKRect(0, 0, 640, 480));
                    var sw = Stopwatch.StartNew();
                    bool ok = TryDraw(canvas, pixels, attenuation, source, out string detail);
                    status(FormattableString.Invariant($"{(ok ? "shader submitted" : "fallback")}; GrContext={(lease.GrContext is null ? "absent" : "present")}; submit_ms={sw.Elapsed.TotalMilliseconds:F3}; {detail}"));
                }
                finally { canvas.Restore(); }
            }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            { status("fallback: " + ex.GetType().Name + ": " + ex.Message); }
        }
    }

    private static string NewRun(string directory)
    {
        string path = Path.Combine(directory, $"{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}");
        Directory.CreateDirectory(path);
        return path;
    }
    private static string Hash(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
    private static void Seal(string directory)
    {
        var files = Directory.EnumerateFiles(directory).OrderBy(p => p, StringComparer.Ordinal).ToArray();
        File.WriteAllLines(Path.Combine(directory, "SHA256SUMS.txt"), files.Select(p => $"{Hash(p)}  {Path.GetFileName(p)}"));
    }

    internal static void Run(string directory)
    {
        directory = NewRun(directory);
        var report = new List<string> { "revision=CRT05", "capture=RenderTargetBitmap (not proof of GPU)",
            $"skia_assembly={typeof(SKRuntimeEffect).Assembly.GetName().Version}",
            $"library_sha256={Hash(typeof(CrtFace).Assembly.Location)}", $"demo_sha256={Hash(typeof(CrtShaderProbe).Assembly.Location)}" };
        foreach (var (name, gain, source, fallback) in new[]
        {
            ("baseline", 0f, Source, true), ("identity", 0f, Source, false),
            ("attenuated", .2f, Source, false), ("invalid", 0f, InvalidSource, false)
        })
        {
            var panel = CreatePanel(gain, source, fallback, out var overlay);
            var window = new Window { Content = panel, Width = 712, Height = 576,
                ShowActivated = false, ShowInTaskbar = false, Position = new PixelPoint(-32000, -32000) };
            try
            {
                window.Show(); Dispatcher.UIThread.RunJobs(); window.UpdateLayout();
                panel.Measure(new Size(712, 576)); panel.Arrange(new Rect(0, 0, 712, 576));
                using var bitmap = new RenderTargetBitmap(new PixelSize(712, 576), new Vector(96, 96));
                bitmap.Render(panel); bitmap.Save(Path.Combine(directory, name + ".png"));
                report.Add(name + "=" + overlay.Status.ReplaceLineEndings(" "));
            }
            finally { window.Close(); }
        }
        // Bounded CPU raster experiment, includes shader compilation and image copy each time.
        var sample = Sample(new CrtFace());
        using var target = new SKBitmap(FrameInfo);
        using var raster = new SKCanvas(target);
        if (TryDraw(raster, sample, .2f, Source, out string warmup))
        {
            // Same raster target, same image-copy cost, no runtime effect. Warm once.
            void DrawPlain()
            {
                using var image = SKImage.FromPixelCopy(FrameInfo, sample);
                raster.DrawImage(image, 0, 0, new SKSamplingOptions(SKFilterMode.Nearest));
            }
            DrawPlain();
            var plain = Stopwatch.StartNew();
            for (int i = 0; i < 20; i++) DrawPlain();
            plain.Stop();
            report.Add(FormattableString.Invariant($"cpu_plain_runs=20; total_ms={plain.Elapsed.TotalMilliseconds:F3}; includes_copy=true"));
            var sw = Stopwatch.StartNew();
            int completed = 0;
            for (int i = 0; i < 20; i++)
            {
                if (!TryDraw(raster, sample, .2f, Source, out string detail)) { report.Add("cpu_failure=" + detail.ReplaceLineEndings(" ")); break; }
                completed++;
            }
            sw.Stop();
            report.Add(FormattableString.Invariant($"cpu_raster_runs={completed}; total_ms={sw.Elapsed.TotalMilliseconds:F3}; includes_compile_and_copy=true"));
        }
        else report.Add("cpu_raster_unavailable=" + warmup.ReplaceLineEndings(" "));
        File.WriteAllLines(Path.Combine(directory, "report.txt"), report);
        Seal(directory);
        Console.WriteLine($"CRT05 probe: {directory}");
    }

    internal static Window CreateLab(string directory)
    {
        directory = NewRun(directory);
        var panel = CreatePanel(.2f, Source, false, out var overlay);
        var window = new Window { Title = "CRT05 / SkSL live probe (close to save report)", Content = panel,
            Width = 712, Height = 576, CanResize = false };
        window.Closed += (_, _) =>
        {
            File.WriteAllLines(Path.Combine(directory, "report.txt"), new[] { "revision=CRT05", "mode=live window; submission is not GPU completion",
                "status=" + overlay.Status.ReplaceLineEndings(" "), $"skia_assembly={typeof(SKRuntimeEffect).Assembly.GetName().Version}",
                $"library_sha256={Hash(typeof(CrtFace).Assembly.Location)}", $"demo_sha256={Hash(typeof(CrtShaderProbe).Assembly.Location)}" });
            Seal(directory);
        };
        return window;
    }
}
