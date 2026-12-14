using Avalonia;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Demo;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        try
        {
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
            BuildAvaloniaApp()
                .StartWithClassicDesktopLifetime(args);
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
