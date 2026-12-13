using IndustrialControls.Avalonia.Controls;
using Avalonia.Interactivity;
using System.Globalization;

namespace IndustrialControls.Avalonia.Demo;

public sealed partial class MainWindow
{
    private void InitializeStateTimelines()
    {
        StateTimelineStateDefinition[] palette =
        [
            new("STOP", "STOP", StateTimelineTone.Neutral),
            new("RUN", "RUN", StateTimelineTone.Green),
            new("CLOSED", "CLOSED", StateTimelineTone.Neutral),
            new("OPEN", "OPEN", StateTimelineTone.Green),
            new("TRANSIT", "TRANSIT", StateTimelineTone.Amber),
            new("FAULT", "FAULT", StateTimelineTone.Red)
        ];
        static StateTimelineEvent At(long seconds, string? id, SignalQuality quality = SignalQuality.Good) => new(seconds * 1_000_000, id, quality);
        StateReferenceTimeline.Data = new StateTimelineData(
        [
            new("PUMP 01", [At(0, "STOP"), At(12, "RUN"), At(27, "FAULT"), At(27, "RUN"), At(40, null, SignalQuality.Unavailable), At(50, "STOP")], 60_000_000),
            new("PUMP 02", [At(0, "RUN"), At(25, "STOP"), At(40, "RUN", SignalQuality.Uncertain)], 55_000_000),
            new("VALVE 01", [At(0, "CLOSED"), At(15, "TRANSIT"), At(20, "OPEN"), At(45, "TRANSIT"), At(50, "CLOSED")], 60_000_000),
            new("MOTOR 01", [At(8, "RUN"), At(43, "FAULT"), At(50, "FAULT", SignalQuality.Bad), At(55, "STOP")], 60_000_000)
        ], palette);
        StateReferenceTimeline.SetWindow(0, 60_000_000);
        StateReferenceTimeline.InspectionCursor = new("PUMP 01", 27_000_000);

        // Deliberately large origin; neighboring integer microseconds still map distinctly.
        const long origin = 9_000_000_000_000_000_000;
        StatePrecisionTimeline.Data = new StateTimelineData(
        [
            new("DRIVE", [new(origin, "RUN"), new(origin + 2, "FAULT"), new(origin + 2, "STOP"), new(origin + 3, "RUN")], origin + 7)
        ], palette);
        StatePrecisionTimeline.SetWindow(origin, origin + 10);
        StatePrecisionTimeline.InspectionCursor = new("DRIVE", origin + 2);
        // A fast-changing burst between stable regions, plus a quality dropout.
        const int count = 100_000;
        var dense = Enumerable.Range(0, count).Select(i => new StateTimelineEvent(i * 1000L,
            i < 20_000 ? "STOP" : i < 80_000 ? (i % 2 == 0 ? "RUN" : "FAULT") : "RUN",
            i >= 45_000 && i < 46_000 ? SignalQuality.Bad : SignalQuality.Good));
        StateDenseTimeline.Data = new StateTimelineData([new("BURST", dense, count * 1000L),
            new("REFERENCE", [new(0, "RUN"), new(45_000_000, null, SignalQuality.Unavailable), new(46_000_000, "RUN")], count * 1000L)], palette);
        StateDenseTimeline.SetWindow(0, count * 1000L);
        StateDenseTimeline.InspectionCursor = new("BURST", 25_000_000);
    }
    private void OnStateTimelineReset(object? sender, RoutedEventArgs e)
    {
        StateReferenceTimeline.SetWindow(0, 60_000_000);
        StateReferenceTimeline.InspectionCursor = new("PUMP 01", 27_000_000);
        StateDurationSummary.Text = "Select a channel and request duration totals.";
    }

    private void OnStateTimelineDurations(object? sender, RoutedEventArgs e)
    {
        var channel = StateReferenceTimeline.InspectionCursor?.ChannelId ?? "PUMP 01";
        var window = StateReferenceTimeline.Window;
        StateDurationSummary.Text = channel + " | WINDOW [" + window.StartMicroseconds + ", " + window.EndMicroseconds + ") µs | " +
            string.Join("; ", StateReferenceTimeline.GetVisibleDurations(channel).Select(d =>
                $"{d.StateId ?? "UNKNOWN"} ({d.Quality}): {(d.DurationMicroseconds / 1_000_000m).ToString("0.######", CultureInfo.InvariantCulture)} s"));
    }
}
