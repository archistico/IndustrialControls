using Avalonia.Interactivity;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Demo;

public sealed partial class MainWindow
{
    private void InitializeAnalysisCharts()
    {
        var pressure = new MicrosecondSignalSample[100_000];
        var valve = new MicrosecondSignalSample[100_000];
        for (int i = 0; i < pressure.Length; i++)
        {
            long time = i * 1000L;
            double p = i switch { 25171 => 19.5, 75239 => 0.25, _ => 10 + 3 * Math.Sin(i / 4000d) + .4 * Math.Sin(i / 73d) };
            var quality = i is >= 45000 and < 50000 ? SignalQuality.Unavailable : i is >= 60000 and < 65000 ? SignalQuality.Uncertain : SignalQuality.Good;
            pressure[i] = new(time, p, quality);
            valve[i] = new(time, 55 + 30 * Math.Sin(i / 7000d));
        }
        AnalysisReference.Data = new AnalysisChartData([
            new("PV", "PRESSURE", "bar", pressure, 5000),
            new("OUT", "VALVE", "%", valve, 5000)]);
        AnalysisReference.FitData();
        AnalysisReference.SetCursors(25_171_000, 75_239_000);
        const long origin = 9_000_000_000_000_000_000L;
        AnalysisPrecision.Data = new AnalysisChartData([
            new("V", "VOLTAGE", "V", new MicrosecondSignalSample[] {
                new(origin, 1), new(origin + 1, 3), new(origin + 2, 2),
                new(origin + 8, 4), new(origin + 9, 3, SignalQuality.Uncertain), new(origin + 10, 2)
            }, 3)]);
        AnalysisPrecision.FitData();
        AnalysisPrecision.SetCursors(origin + 5, origin + 10);
    }
    private void OnAnalysisFit(object? sender, RoutedEventArgs e) => AnalysisReference.FitData();
    private void OnAnalysisClearCursors(object? sender, RoutedEventArgs e) => AnalysisReference.SetCursors(null, null);
    private void OnAnalysisZoom(object? sender, RoutedEventArgs e) => AnalysisReference.Zoom(.5);
}
