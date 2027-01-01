using Avalonia;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Demo;

internal static class Program
{
    internal static bool CommandConfirmLabMode { get; private set; }
    internal static H1LiveProbe? LiveProbe { get; private set; }
    internal static string? Crt05LabDirectory { get; private set; }
    [STAThread]
    public static void Main(string[] args)
    {
        try
        {
            if (args is ["--h1-live", ..])
            {
                if (args.Length != 3 || (args[1] is not ("L00" or "L03-default" or "L03-override" or "L03-stable" or "L08")
                    && !H1TimingProbe.Supports(args[1]) && !H1ChartProbe.Supports(args[1])))
                    throw new ArgumentException("Usage: --h1-live L00|L01-COUNT|L02-PERIOD-COUNT|L03-default|L03-override|L03-stable|L04-trend|L04-strip|L04-analysis|L04-timeline|L08 OUTPUT");
                LiveProbe = new H1LiveProbe(args[1], args[2]);
                BuildAvaloniaApp().StartWithClassicDesktopLifetime([]);
                Environment.ExitCode = LiveProbe.Completed ? 0 : 1;
                return;
            }
            if (args is ["--lab-crt09"] or ["--render-crt09", _])
            {
                BuildAvaloniaApp().SetupWithoutStarting();
                Crt09Lab.Run(args.Length == 2 ? args[1] : null);
                return;
            }
            if (args.Length == 3 && args[0] == "--monitor-crt")
            {
                BuildAvaloniaApp().SetupWithoutStarting();
                CrtMonitor.Run(args[1], args[2]);
                return;
            }
            if (args.Length == 2 && args[0] == "--render-crt11")
            {
                BuildAvaloniaApp().SetupWithoutStarting();
                var window = new MainWindow();
                try { window.RenderCrtCatalog(args[1]); }
                finally { window.Close(); }
                return;
            }
            if (args.Length == 2 && args[0] == "--render-m16c1")
            {
                BuildAvaloniaApp().SetupWithoutStarting();
                var window = new MainWindow();
                try { window.RenderEquipmentCatalog(args[1]); }
                finally { window.Close(); }
                return;
            }
            if (args.Length == 2 && args[0] == "--render-crt06a")
            {
                BuildAvaloniaApp().SetupWithoutStarting();
                CrtOpticsPreview.Run(args[1], benchmarkProfiles: true);
                return;
            }
            if (args.Length == 2 && args[0] == "--render-crt06")
            {
                BuildAvaloniaApp().SetupWithoutStarting();
                CrtOpticsPreview.Run(args[1]);
                return;
            }
            if (args.Length == 2 && args[0] == "--probe-crt05")
            {
                BuildAvaloniaApp().SetupWithoutStarting();
                CrtShaderProbe.Run(args[1]);
                return;
            }
            if (args.Length == 2 && args[0] == "--lab-crt05")
            {
                Crt05LabDirectory = args[1];
                BuildAvaloniaApp().StartWithClassicDesktopLifetime(Array.Empty<string>());
                return;
            }
            if (args.Length == 2 && args[0] == "--render-crt04")
            {
                BuildAvaloniaApp().SetupWithoutStarting();
                CrtPreview.Run(args[1]);
                return;
            }
            if (args.Length == 2 && args[0] == "--render-m16b1")
            {
                BuildAvaloniaApp().SetupWithoutStarting();
                EquipmentPreview.Run(args[1]);
                return;
            }
            if (args.Length == 2 && args[0] == "--render-m15b1")
            {
                BuildAvaloniaApp().SetupWithoutStarting();
                StackLightPreview.Run(args[1]);
                return;
            }
            if (args.Length == 2 && args[0] == "--render-m15c1")
            {
                BuildAvaloniaApp().SetupWithoutStarting();
                var window = new MainWindow();
                try { window.RenderStackLightCatalog(args[1]); }
                finally { window.Close(); }
                return;
            }
            if (args.Length == 2 && args[0] == "--render-m14c1")
            {
                BuildAvaloniaApp().SetupWithoutStarting();
                var window = new MainWindow();
                try { window.RenderKeySwitchCatalog(args[1]); }
                finally { window.Close(); }
                return;
            }
            if (args.Length == 2 && args[0] == "--render-m14b1")
            {
                BuildAvaloniaApp().SetupWithoutStarting();
                KeySwitchPreview.Run(args[1]);
                return;
            }
            if (args.Length == 2 && args[0] == "--render-m13c1")
            {
                BuildAvaloniaApp().SetupWithoutStarting();
                var window = new MainWindow();
                try { window.RenderCommandConfirmCatalog(args[1]); }
                finally { window.Close(); }
                return;
            }
            if (args.Length == 2 && args[0] == "--render-m13b1")
            {
                BuildAvaloniaApp().SetupWithoutStarting();
                CommandConfirmPreview.Run(args[1]);
                return;
            }
            if (args.Length == 2 && args[0] is "--render-m12f4c" or "--render-m12f4d")
            {
                BuildAvaloniaApp().SetupWithoutStarting();
                GaugeComparison.Run(args[1], radial: args[0] == "--render-m12f4d");
                return;
            }
            if (args.Length == 2 && args[0] == "--render-m12f4e")
            {
                BuildAvaloniaApp().SetupWithoutStarting();
                PushButtonComparison.Run(args[1]);
                return;
            }
            if (args.Length == 2 && args[0] == "--render-m12f4f1")
            {
                BuildAvaloniaApp().SetupWithoutStarting();
                VesselComparison.Run(args[1]);
                return;
            }
            if (args.Length == 2 && args[0] == "--render-m12f4f2")
            {
                BuildAvaloniaApp().SetupWithoutStarting();
                OperatorReadoutComparison.Run(args[1]);
                return;
            }
            if (args.Length == 2 && args[0] == "--render-m12f4f3")
            {
                BuildAvaloniaApp().SetupWithoutStarting();
                StatusReadoutComparison.Run(args[1]);
                return;
            }
            if (args is ["--audit-catalog", _, _, _, _])
            {
                var culture = System.Globalization.CultureInfo.InvariantCulture;
                var width = int.Parse(args[2], culture);
                var height = int.Parse(args[3], culture);
                var dpi = int.Parse(args[4], culture);
                if (width < 1180 || height < 760 || dpi is not (96 or 144 or 192))
                    throw new ArgumentOutOfRangeException(nameof(args));
                BuildAvaloniaApp().SetupWithoutStarting();
                var window = new MainWindow { Width = width, Height = height };
                try { window.RenderControls(args[1], renderDpi: dpi, catalogAudit: true); }
                finally { window.Close(); }
                return;
            }
            if ((args.Length == 2 && args[0] == "--render-controls") ||
                (args.Length is >= 2 and <= 4 && args[0] == "--render-readouts"))
            {
                BuildAvaloniaApp().SetupWithoutStarting();
                var window = new MainWindow();
                try
                {
                    if (args.Length >= 3) window.Width = int.Parse(args[2], System.Globalization.CultureInfo.InvariantCulture);
                    var dpi = args.Length == 4 ? int.Parse(args[3], System.Globalization.CultureInfo.InvariantCulture) : 96;
                    if (dpi is not (96 or 144 or 192)) throw new ArgumentOutOfRangeException(nameof(dpi));
                    window.RenderControls(args[1], args[0] == "--render-readouts", dpi);
                }
                finally
                {
                    window.Close();
                }
                return;
            }
            if (args.Length == 2 && args[0] == "--benchmark-matrix")
            {
                BuildAvaloniaApp().SetupWithoutStarting();
                MatrixRasterBenchmark.Run(args[1]);
                return;
            }
            if (args.Length == 2 && args[0] == "--benchmark-analysis-chart")
            {
                BuildAvaloniaApp().SetupWithoutStarting();
                AnalysisChartRasterBenchmark.Run(args[1]);
                return;
            }
            if (args.Length == 2 && args[0] == "--benchmark-state-timeline")
            {
                BuildAvaloniaApp().SetupWithoutStarting();
                StateTimelineRasterBenchmark.Run(args[1]);
                return;
            }
            if (args.Length == 2 && args[0] == "--benchmark-oscilloscope")
            {
                BuildAvaloniaApp().SetupWithoutStarting();
                OscilloscopeBenchmark.Run(args[1]);
                return;
            }
            if (args.Length == 2 && args[0] == "--benchmark-strip-chart")
            {
                BuildAvaloniaApp().SetupWithoutStarting();
                StripChartRasterBenchmark.Run(args[1]);
                return;
            }
            if (args.Length == 2 && args[0] is "--render-diagram" or "--render-catalog" or "--render-toggle")
            {
                BuildAvaloniaApp().SetupWithoutStarting();
                MainWindow? catalog = null;
                if (args[0] == "--render-catalog") catalog = new MainWindow();
                var diagram = new IndustrialDiagram { Document = PlantDiagramSample.Create(), IsAnimationEnabled = false, AnimationTime = .4 };
                var size = new Size(1640, 820);
                Control visual = args[0] == "--render-toggle" ? new ToggleSwitchPreview() : catalog?.Content as Control ?? diagram;
                if (args[0] == "--render-toggle") size = new Size(950, 370);
                if (catalog is not null) size = new Size(1520, 980);
                visual.Measure(size);
                visual.Arrange(new Rect(size));
                var activeDiagram = catalog?.FindControl<IndustrialDiagram>("PlantDiagram") ?? diagram;
                activeDiagram.IsAnimationEnabled = false;
                activeDiagram.FitToContent(35);
                using var bitmap = new RenderTargetBitmap(new PixelSize((int)size.Width, (int)size.Height), new Vector(96, 96));
                bitmap.Render(visual);
                bitmap.Save(args[1]);
                catalog?.Close();
                return;
            }
            CommandConfirmLabMode = args.Length == 1 && args[0] == "--lab-m13b2";
            BuildAvaloniaApp()
                .StartWithClassicDesktopLifetime(CommandConfirmLabMode ? Array.Empty<string>() : args);
        }
        catch (Exception exception)
        {
            DemoStartupDiagnostics.WriteException(
                "Application startup",
                exception);

            throw;
        }
    }

    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder
            .Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
}
