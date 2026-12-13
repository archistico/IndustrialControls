using System.Globalization;
using Avalonia;
using Avalonia.Layout;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Symbol family, independent of the valve's reported state.</summary>
public enum ValveKind { Gate, Ball, Butterfly, Control }
/// <summary>Discrete feedback supplied by the application, never inferred from position.</summary>
public enum ValveState { Unknown, Closed, Open, Transit, Fault }
/// <summary>Validity of the independent analog position feedback.</summary>
public enum ValvePositionStatus { Unavailable, Valid, Uncertain, BelowRange, AboveRange }

/// <summary>Immutable snapshot of discrete and analog feedback.</summary>
public sealed record ValveReading(ValveState ReportedState, SignalQuality StateQuality,
    double Position, SignalQuality PositionQuality, ValvePositionStatus PositionStatus,
    double NormalizedPosition, bool EndpointMismatch)
{
    public bool HasPosition => double.IsFinite(NormalizedPosition);
    public ValveState DisplayState => StateQuality is SignalQuality.Good or SignalQuality.Uncertain
        ? ReportedState : ValveState.Unknown;
}

internal static class ValveIndicatorModel
{
    internal static ValveReading Evaluate(ValveState state, SignalQuality stateQuality, double position,
        SignalQuality positionQuality, bool checkEndPositions, double tolerance)
    {
        var usable = double.IsFinite(position) && positionQuality is SignalQuality.Good or SignalQuality.Uncertain;
        var status = !usable ? ValvePositionStatus.Unavailable : position < 0 ? ValvePositionStatus.BelowRange :
            position > 100 ? ValvePositionStatus.AboveRange : positionQuality == SignalQuality.Uncertain ?
            ValvePositionStatus.Uncertain : ValvePositionStatus.Valid;
        var mismatch = checkEndPositions && stateQuality == SignalQuality.Good && status == ValvePositionStatus.Valid &&
            ((state == ValveState.Closed && position > tolerance) || (state == ValveState.Open && position < 100 - tolerance));
        return new(state, stateQuality, position, positionQuality, status,
            usable ? Math.Clamp(position, 0, 100) / 100 : double.NaN, mismatch);
    }

    internal static string PositionText(ValveReading reading, int decimals) => reading.HasPosition
        ? reading.Position.ToString("F" + decimals, CultureInfo.InvariantCulture) + " %" : "-- %";

    internal static Point Orient(Point point, Orientation orientation) => orientation == Orientation.Horizontal
        ? point : new Point(120 - point.Y, point.X);
}
