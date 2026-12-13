using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Benchmarks;

internal static partial class Program
{
    private static void RunStateTimelineBenchmarks()
    {
        const int count = 100_000;
        const int iterations = 10;
        foreach (var channelCount in new[] { 1, 4 })
        {
            var channels = Enumerable.Range(0, channelCount).Select(c => new StateTimelineChannelSnapshot($"CH {c + 1}",
                Enumerable.Range(0, count).Select(i => new StateTimelineEvent(i * 1000L, (i + c) % 2 == 0 ? "RUN" : "STOP",
                    i % 997 == 0 ? SignalQuality.Bad : SignalQuality.Good)), count * 1000L)).ToArray();
            var timeline = new StateTimeline { Data = new StateTimelineData(channels) };
            timeline.SetWindow(0, count * 1000L);
            foreach (var columns in new[] { 900, 1350, 1800 })
            {
                var window = timeline.Window;
                StateTimelineRenderPlan[] plans = [];
                void Cold() => plans = channels.Select(c => StateTimelineRenderPlan.Create(c, window, columns)).ToArray();
                Cold();
                Measure($"StateTimeline {channelCount}ch x 100k / {columns} columns / cold plan", iterations, () => { for (var i = 0; i < iterations; i++) Cold(); });
                if (plans.Any(p => !p.IsDense || p.Bands.Count > columns || p.Markers.Sum(m => m.Count) != count))
                    throw new InvalidOperationException("Dense plan lost its budget or raw event count.");
                var cached = timeline.GetRenderRows(columns);
                Measure($"StateTimeline {channelCount}ch / {columns} columns / cache hit", 1000, () =>
                {
                    for (var i = 0; i < 1000; i++)
                        if (!ReferenceEquals(cached, timeline.GetRenderRows(columns))) throw new InvalidOperationException("Unexpected cache rebuild.");
                });
                Console.WriteLine($"  bands: {plans.Sum(p => p.Bands.Count)}; markers: {plans.Sum(p => p.Markers.Count)}; raw events: {channelCount * count}");
            }
            void Durations()
            {
                foreach (var channel in channels)
                    if (channel.GetDurations(0, count * 1000L).Sum(d => d.DurationMicroseconds) != count * 1000m)
                        throw new InvalidOperationException("Duration coverage mismatch.");
            }
            Durations();
            Measure($"StateTimeline {channelCount}ch / exact streamed durations", iterations, () => { for (var i = 0; i < iterations; i++) Durations(); });
            var zoomed = new StateTimelineWindow(50_000_000, 50_010_000);
            Measure($"StateTimeline {channelCount}ch / zoomed plan (10 events/channel)", 100, () =>
            {
                for (var i = 0; i < 100; i++)
                foreach (var channel in channels)
                    if (StateTimelineRenderPlan.Create(channel, zoomed, 900).IsDense) throw new InvalidOperationException("Zoom did not recover exact mode.");
            });
        }
    }
}
