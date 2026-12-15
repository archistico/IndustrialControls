using System.Globalization;
using System.Resources;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>State captions only; enum values, process rules and host text remain independent.</summary>
internal static class ReadoutStrings
{
    private static readonly ResourceManager Resources = new(
        "IndustrialControls.Avalonia.Resources.ReadoutStrings", typeof(ReadoutStrings).Assembly);

    // Neutral English is the shipped reference. Localized compact captions must fit
    // the existing matrix contract; a missing or unsuitable translation uses English.
    private static string Caption(string key, int cells, CultureInfo? culture)
    {
        var neutral = Resources.GetString(key, CultureInfo.InvariantCulture)
            ?? throw new InvalidOperationException("Missing neutral readout resource: " + key);
        var translated = Resources.GetString(key, culture ?? CultureInfo.CurrentUICulture);
        if (translated == neutral) return neutral;
        return !string.IsNullOrWhiteSpace(translated) && StatusReadoutPresentation.Fits(translated, cells)
            ? translated : neutral;
    }

    internal static string Gauge(GaugeStatus state, CultureInfo? culture = null) =>
        Caption("Gauge." + (Enum.IsDefined(state) ? state.ToString() : nameof(GaugeStatus.Unavailable)), 12, culture);

    internal static string Quality(SignalQuality state, CultureInfo? culture = null) =>
        Caption("Quality." + (Enum.IsDefined(state) ? state.ToString() : nameof(SignalQuality.Unavailable)), 11, culture);

    internal static string Alarm(AlarmIndicatorVisualState state, CultureInfo? culture = null) =>
        Caption("Alarm." + (Enum.IsDefined(state) ? state.ToString() : nameof(AlarmIndicatorVisualState.Clear)), 14, culture);

    internal static string Level(LevelMeterStatus state, CultureInfo? culture = null) =>
        Caption("Level." + (Enum.IsDefined(state) ? state.ToString() : nameof(LevelMeterStatus.Unavailable)), 13, culture);

    internal static string AlarmDescription(AlarmIndicatorVisualState state, CultureInfo? culture = null) =>
        state == AlarmIndicatorVisualState.ReturnedUnacknowledged
            ? Resources.GetString("Alarm.ReturnedDescription", culture ?? CultureInfo.CurrentUICulture)
                ?? Resources.GetString("Alarm.ReturnedDescription", CultureInfo.InvariantCulture)!
            : string.Empty;
}
