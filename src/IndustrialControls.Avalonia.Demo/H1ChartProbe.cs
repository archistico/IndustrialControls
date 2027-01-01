using Avalonia.Controls;
using Avalonia.Media;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Demo;

// One visible chart per process. Only Apply is inside the synchronous update measurement.
internal sealed class H1ChartProbe
{
    internal static bool Supports(string id) =>
        id is "L04-trend" or "L04-strip" or "L04-analysis" or "L04-timeline";

    private const int History = 100_000;
    private const long SpanUs = 50_000_000;
    private readonly SignalSample[] _samples;
    private readonly SignalTraceSeries? _trace;
    internal Control View { get; }
    internal int Applied { get; private set; }
    internal string Operation => View switch
    {
        TrendChart => "append-100ms",
        StripChartRecorder => "append-1ms",
        _ => "pan-1ms"
    };

    internal H1ChartProbe(string id)
    {
        _samples = [];
        switch (id)
        {
            case "L04-trend":
                var trend = new TrendChart { Title = "L04 TREND", MaxSamplesPerSeries = 600, TimeWindowSeconds = 60 };
                _trace = trend.AddSeries("PV", "%", Colors.Green);
                _samples = Enumerable.Range(0, 1200).Select(i =>
                    new SignalSample(i / 10d, 50 + 10 * Math.Sin((i - 600) / 10d), SignalQuality.Good)).ToArray();
                View = trend;
                break;
            case "L04-strip":
                var strip = new StripChartRecorder { Title = "L04 STRIP", MaxSamplesPerSeries = History,
                    TimeWindowSeconds = 50, Maximum = 160, IsRunning = true };
                _trace = strip.AddSeries("CH 1", "%", Colors.DarkGreen);
                _samples = Enumerable.Range(0, History).Select(i => new SignalSample(i * .001,
                    i == 51_111 ? 150 : 50 + 10 * Math.Sin(i * .002),
                    i >= 60_000 && i < 60_050 ? SignalQuality.Bad :
                    i >= 20_000 && i < 22_000 ? SignalQuality.Uncertain : SignalQuality.Good)).ToArray();
                View = strip;
                break;
            case "L04-analysis":
                var source = new AnalysisChannelSource("CH0", "CHANNEL 0", "V",
                    Enumerable.Range(0, History).Select(i => new MicrosecondSignalSample(i * 1000L,
                        i == 25_001 ? 20 : i == 75_001 ? -20 : Math.Sin(i * .01),
                        i >= 45_000 && i < 50_000 ? SignalQuality.Unavailable :
                        i % 101 == 0 ? SignalQuality.Uncertain : SignalQuality.Good)).ToArray(), 2000);
                View = new AnalysisChart { Title = "L04 ANALYSIS", ShowOverview = true,
                    IsNavigationEnabled = false, Data = new AnalysisChartData(new[] { source }) };
                break;
            case "L04-timeline":
                var channel = new StateTimelineChannelSnapshot("CH 1",
                    Enumerable.Range(0, History).Select(i => new StateTimelineEvent(i * 1000L,
                        i < 20_000 ? "STOP" : i < 80_000 ? (i % 2 == 0 ? "RUN" : "FAULT") : "RUN",
                        i >= 45_000 && i < 46_000 ? SignalQuality.Bad : SignalQuality.Good)), 100_000_000);
                View = new StateTimeline { Title = "L04 TIMELINE", IsNavigationEnabled = false,
                    Data = new StateTimelineData(new[] { channel }, [new("STOP", "STOP", StateTimelineTone.Neutral),
                        new("RUN", "RUN", StateTimelineTone.Green), new("FAULT", "FAULT", StateTimelineTone.Red)]) };
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(id));
        }
        View.Width = 960;
        View.Height = View is AnalysisChart ? 640 : 420;
        Reset();
    }

    internal void Reset()
    {
        Applied = 0;
        switch (View)
        {
            case TrendChart trend:
                trend.ClearSamples();
                for (int i = 0; i < 600; i++) Append(trend, i);
                break;
            case StripChartRecorder strip:
                strip.ClearSamples();
                if (!strip.AddSamples(_trace!, _samples.AsSpan(0, 50_001)).IsAccepted)
                    throw new InvalidOperationException("L04 strip prefill rejected.");
                break;
            case AnalysisChart analysis: analysis.SetWindow(0, SpanUs); break;
            case StateTimeline timeline: timeline.SetWindow(0, SpanUs); break;
        }
    }

    private void Append(TimeSeriesControlBase chart, int index)
    {
        var sample = _samples[index];
        if (!chart.AddSample(_trace!, sample.TimestampSeconds, sample.Value, sample.Quality))
            throw new InvalidOperationException("L04 sample rejected.");
    }

    internal void Apply(int id)
    {
        if ((uint)id >= 600) throw new ArgumentOutOfRangeException(nameof(id));
        long offset = (id + 1) * 1000L;
        switch (View)
        {
            case TrendChart trend: Append(trend, 600 + id); break;
            case StripChartRecorder strip: Append(strip, 50_001 + id); break;
            case AnalysisChart analysis: analysis.SetWindow(offset, SpanUs + offset); break;
            case StateTimeline timeline: timeline.SetWindow(offset, SpanUs + offset); break;
        }
        Applied++;
    }

    internal bool Verify() => Applied == 600 && (View switch
    {
        TrendChart trend => trend.LatestTimeSeconds == _samples[1199].TimestampSeconds &&
            _trace!.Samples.SequenceEqual(_samples.Skip(600)),
        StripChartRecorder strip => strip.LatestTimeSeconds == _samples[50_600].TimestampSeconds &&
            _trace!.Samples.SequenceEqual(_samples.Take(50_601)),
        AnalysisChart analysis => analysis.Window == new AnalysisChartWindow(600_000, 50_600_000) &&
            analysis.Data.Channels[0].Samples.Count == History,
        StateTimeline timeline => timeline.Window == new StateTimelineWindow(600_000, 50_600_000) &&
            timeline.Data.Channels[0].Events.Count == History,
        _ => false
    });
}
