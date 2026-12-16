using System.Globalization;

namespace IndustrialControls.Avalonia.Controls;

// Presentation only. No caption is used to assess, dispatch or resolve a request.
internal static class PidReadoutStrings
{
    internal static string Reading(PidReadingState state, CultureInfo? culture = null) =>
        ReadoutStrings.Caption("Pid.Reading." + (Enum.IsDefined(state) ? state.ToString() : "Invalid"), 13, culture);

    internal static string Overflow(CultureInfo? culture = null) =>
        ReadoutStrings.Caption("Pid.Reading.Overflow", 8, culture);

    internal static string ReadingStatus(PidReadingView view, CultureInfo? culture = null)
    {
        var status = Reading(view.State, culture);
        if (view.Reading.Quality == SignalQuality.Uncertain && view.State != PidReadingState.Uncertain)
            status += " / " + ReadoutStrings.Caption("Pid.Reading.Uncertain", 9, culture);
        return status;
    }

    internal static string Summary(PidOperatingMode? mode, bool normal, CultureInfo? culture = null) =>
        ReadoutStrings.Caption("Pid.Summary." + (!mode.HasValue ? "Unknown" : normal ? "Normal" : "Check"), 14, culture);

    internal static string Location(PidControlLocation location, CultureInfo? culture = null) =>
        ReadoutStrings.Text("Pid.Location." + (Enum.IsDefined(location) ? location.ToString() : "Unknown"), culture);

    internal static string Outcome(PidCommandOutcome outcome, CultureInfo? culture = null) =>
        ReadoutStrings.Caption("Pid.Outcome." + (Enum.IsDefined(outcome) ? outcome.ToString() : "Idle"), 13, culture);

    internal static string Mode(PidOperatingMode? mode, CultureInfo? culture = null) =>
        mode.HasValue && !Enum.IsDefined(mode.Value) ? mode.Value.ToString() :
        ReadoutStrings.Text("Pid.Mode." + (mode?.ToString() ?? "Unknown"), culture);

    internal static string Attempt(PidRequestStatus status, CultureInfo? culture = null) =>
        Enum.IsDefined(status) ? ReadoutStrings.Text("Pid.Attempt." + status, culture) : status.ToString();

    internal static string RequestDetail(PidCommandRequest? request, CultureInfo? culture = null)
    {
        if (request is not { } req) return "";
        if (req.Kind == PidCommandKind.Mode)
            return ReadoutStrings.Text("Pid.Request.Mode", culture) + " " +
                (req.TargetMode.HasValue ? Mode(req.TargetMode, culture) : "");
        var setpoint = req.Kind == PidCommandKind.Setpoint;
        return ReadoutStrings.Text(setpoint ? "Pid.Request.Setpoint" : "Pid.Request.Output", culture) + " " +
            req.TargetValue?.ToString("G", CultureInfo.InvariantCulture) + " " +
            (setpoint ? req.Configuration.ProcessUnit : req.Configuration.OutputUnit);
    }
}
