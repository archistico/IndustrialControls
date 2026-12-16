using System.Globalization;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Required counts and visibility in the selected phase; filtering never changes Summary.</summary>
public sealed record PermissiveDetailReading(PermissiveSummary Summary, int VisibleCount, int PhaseCount);

internal enum InterlockReadoutState { Unknown, Permitted, Interlocked }

internal static class PermissiveReadoutPresentation
{
    internal static string Summary(PermissivePhase phase, PermissiveSummaryState state, CultureInfo? culture = null)
    {
        string Compose(CultureInfo? c) => ReadoutStrings.Text("Permissive.Phase." + phase, c) + " " +
            ReadoutStrings.Text("Permissive.Summary." + state, c);
        var text = Compose(culture);
        return StatusReadoutPresentation.Fits(text, 22) ? text : Compose(CultureInfo.InvariantCulture);
    }

    internal static string Detail(PermissiveDetailReading reading, CultureInfo? culture = null)
    {
        var s = reading.Summary;
        string Label(string key) => ReadoutStrings.Text("Permissive.Count." + key, culture);
        return $"{Label("Ok")} {s.SatisfiedCount}/{s.RequiredCount} | {Label("Block")} {s.BlockedCount} | {Label("Unknown")} {s.UnknownCount} | {Label("Bypass")} {s.BypassedCount} | {Label("Show")} {reading.VisibleCount}/{reading.PhaseCount}";
    }

    internal static string[] Lines(PermissiveDetailReading reading, CultureInfo? culture = null)
    {
        var s = reading.Summary;
        var ok = ReadoutStrings.Text("Permissive.Count.Ok", culture);
        var block = ReadoutStrings.Text("Permissive.Compact.Block", culture);
        var unknown = ReadoutStrings.Text("Permissive.Compact.Unknown", culture);
        var bypass = ReadoutStrings.Text("Permissive.Compact.Bypass", culture);
        var show = ReadoutStrings.Text("Permissive.Count.Show", culture);
        var counts = $"{ok} {s.SatisfiedCount}/{s.RequiredCount} {block} {s.BlockedCount}";
        if (counts.Length > 16) counts = $"{ok}{s.SatisfiedCount}/{s.RequiredCount} {block}{s.BlockedCount}";
        return [counts, $"{unknown} {s.UnknownCount} {bypass} {s.BypassedCount}", $"{show} {reading.VisibleCount}/{reading.PhaseCount}"];
    }

    internal static bool Fits(PermissiveDetailReading? reading)
    {
        if (reading is null) return false;
        var lines = Lines(reading);
        return StatusReadoutPresentation.Fits(lines[0], 16) && StatusReadoutPresentation.Fits(lines[1], 16) &&
            StatusReadoutPresentation.Fits(lines[2], 12);
    }

    internal static string Line(PermissiveDetailReading? reading, int row) => reading is null ? "" : Lines(reading)[row];
}
