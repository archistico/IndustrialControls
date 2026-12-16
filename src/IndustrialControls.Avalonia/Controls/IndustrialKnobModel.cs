namespace IndustrialControls.Avalonia.Controls;

// Internal until the visual and operator contracts are integrated in M11A2–A4.
// Angle convention: zero at twelve o'clock; positive clockwise; degrees.
internal sealed class KnobGeometry
{
    internal KnobGeometry(double startAngle = -135, double sweep = 270, bool clockwise = true)
    {
        if (!double.IsFinite(startAngle) || startAngle < -180 || startAngle > 180)
            throw new ArgumentOutOfRangeException(nameof(startAngle));
        if (!double.IsFinite(sweep) || sweep < 30 || sweep > 330)
            throw new ArgumentOutOfRangeException(nameof(sweep));
        StartAngle = startAngle;
        Sweep = sweep;
        Clockwise = clockwise;
    }

    internal double StartAngle { get; }
    internal double Sweep { get; }
    internal bool Clockwise { get; }

    internal double? AngleAt(double fraction) => double.IsFinite(fraction) && fraction >= 0 && fraction <= 1
        ? StartAngle + (Clockwise ? 1 : -1) * fraction * Sweep : null;

    // Relative coordinates from the dial center, in DIPs. A point inside the
    // dead zone has no useful angle. The radius is provided by the layout.
    internal static double? PointerAngle(double x, double y, double deadZone)
    {
        if (!double.IsFinite(x) || !double.IsFinite(y) || !double.IsFinite(deadZone) || deadZone < 0)
            return null;
        var magnitude = Math.Max(Math.Abs(x), Math.Abs(y));
        if (magnitude == 0) return null;
        // Scale first to avoid overflow in the length calculation.
        var radiusFactor = Math.Sqrt(Math.Pow(x / magnitude, 2) + Math.Pow(y / magnitude, 2));
        if (magnitude <= deadZone / radiusFactor) return null;
        return Math.Atan2(x, -y) * (180 / Math.PI);
    }

    // A half-turn between observations is ambiguous; do not guess direction.
    internal static double? RelativeDelta(double previous, double next)
    {
        if (!IsPointerAngle(previous) || !IsPointerAngle(next)) return null;
        var delta = next - previous;
        if (delta > 180) delta -= 360;
        else if (delta < -180) delta += 360;
        return Math.Abs(delta) == 180 ? null : delta;
    }

    internal static bool IsPointerAngle(double angle) => double.IsFinite(angle) && angle >= -180 && angle <= 180;
}

/// <summary>Internal immutable engineering scale; a detent count includes both endpoints.</summary>
internal sealed class KnobScale
{
    private readonly double[]? _detents;

    internal KnobScale(double minimum = 0, double maximum = 100, int? detentCount = null)
    {
        if (!InstrumentScale.IsValid(minimum, maximum))
            throw new ArgumentOutOfRangeException(nameof(maximum), "A finite positive span is required.");
        if (detentCount is < 2 or > 1001)
            throw new ArgumentOutOfRangeException(nameof(detentCount));
        Minimum = minimum;
        Maximum = maximum;
        if (detentCount is int count)
        {
            _detents = new double[count];
            for (var i = 0; i < count; i++)
            {
                _detents[i] = ValueAt(i / (double)(count - 1));
                // Reject scales whose requested resolution cannot be represented.
                if (i > 0 && _detents[i] <= _detents[i - 1])
                    throw new ArgumentException("Detents must be distinct representable values.", nameof(detentCount));
            }
        }
    }

    internal double Minimum { get; }
    internal double Maximum { get; }
    internal int? DetentCount => _detents?.Length;

    // Acquisition values are not silently saturated or quantized.
    internal double? FractionOf(double value) => value >= Minimum && value <= Maximum &&
        InstrumentScale.TryNormalize(value, Minimum, Maximum, out var fraction) ? fraction : null;

    private double ValueAt(double fraction) => fraction == 0 ? Minimum : fraction == 1 ? Maximum :
        Math.Clamp(Minimum + fraction * (Maximum - Minimum), Minimum, Maximum);

    // Pure operator projection: saturation is permitted only for a gesture,
    // never for an acquired value. Discrete ties select the higher value.
    internal double? Project(double fraction)
    {
        if (!double.IsFinite(fraction)) return null;
        var value = ValueAt(Math.Clamp(fraction, 0, 1));
        if (_detents is null) return value;
        var index = Array.BinarySearch(_detents, value);
        if (index >= 0) return _detents[index];
        index = ~index;
        if (index == 0) return Minimum;
        if (index == _detents.Length) return Maximum;
        var lower = _detents[index - 1];
        var upper = _detents[index];
        return value - lower < upper - value ? lower : upper;
    }

    // Directional steps must move to the next actual detent, even when the
    // acquired value is between detents. Coarse steps traverse up to ten detents.
    internal double? Step(double current, int direction, double increment, bool coarse)
    {
        if (FractionOf(current) is null || direction is not (-1 or 1) ||
            !double.IsFinite(increment) || increment <= 0) return null;
        if (_detents is null)
            return Math.Clamp(OperatorIncrement.Add(current, direction * increment), Minimum, Maximum);
        var index = Array.BinarySearch(_detents, current);
        var count = coarse ? 10 : 1;
        var target = index >= 0 ? index + direction * count :
            direction > 0 ? ~index + count - 1 : ~index - count;
        return _detents[Math.Clamp(target, 0, _detents.Length - 1)];
    }

    // Operator limits do not redefine engineering scale or acquired values.
    internal (double Minimum, double Maximum)? OperatorRange(double? minimum, double? maximum)
    {
        var lo = minimum ?? Minimum;
        var hi = maximum ?? Maximum;
        if (!double.IsFinite(lo) || !double.IsFinite(hi) || lo < Minimum || hi > Maximum || lo > hi)
            return null;
        if (_detents is null) return (lo, hi);
        var first = Array.BinarySearch(_detents, lo);
        if (first < 0) first = ~first;
        var last = Array.BinarySearch(_detents, hi);
        if (last < 0) last = ~last - 1;
        return first <= last && first < _detents.Length && last >= 0
            ? (_detents[first], _detents[last]) : null;
    }

    internal bool IsRequestValue(double value) => FractionOf(value) is not null &&
        (_detents is null || Array.BinarySearch(_detents, value) >= 0);
}

// A gesture owns an unsnapped accumulator. The preview never writes feedback.
// A future control must discard it on lost capture, interlock or context change.
internal sealed class KnobRotationGesture
{
    private readonly KnobScale _scale;
    private readonly KnobGeometry _geometry;
    private readonly double _initialFraction;
    private double _fraction;
    private double? _lastAngle;

    internal KnobRotationGesture(KnobScale scale, KnobGeometry geometry, double initial, double? pointerAngle)
    {
        ArgumentNullException.ThrowIfNull(scale);
        ArgumentNullException.ThrowIfNull(geometry);
        _scale = scale;
        _geometry = geometry;
        _initialFraction = _fraction = scale.FractionOf(initial) ?? throw new ArgumentOutOfRangeException(nameof(initial));
        Initial = Preview = initial;
        _lastAngle = pointerAngle is double angle && KnobGeometry.IsPointerAngle(angle) ? angle : null;
    }

    internal double Initial { get; }
    internal double Preview { get; private set; }
    internal bool Active { get; private set; } = true;

    internal void Update(double? pointerAngle)
    {
        if (!Active) return;
        if (pointerAngle is not double next || !KnobGeometry.IsPointerAngle(next))
        {
            _lastAngle = null;
            return;
        }
        var previous = _lastAngle;
        _lastAngle = next;
        if (previous is not double last || KnobGeometry.RelativeDelta(last, next) is not double delta || delta == 0)
            return;
        // No wind-up at either mechanical stop; reversing responds immediately.
        _fraction = Math.Clamp(_fraction + delta / _geometry.Sweep * (_geometry.Clockwise ? 1 : -1), 0, 1);
        var candidate = _scale.Project(_fraction) ?? Preview;
        // If the host value lies between detents, an initial clockwise motion
        // must not request a smaller value (and vice versa for counter-motion).
        if (!_scale.IsRequestValue(Initial) &&
            (_fraction == _initialFraction ||
             (_fraction > _initialFraction ? candidate < Initial : candidate > Initial)))
            candidate = Initial;
        Preview = candidate;
    }

    internal void Cancel() => Active = false;

    // Only a candidate, not an emitted command. Caller revalidates effective
    // enablement, operator limits, permissions and binding context before emission.
    internal double? Finish(double current, KnobScale scale, KnobGeometry geometry, bool authorized)
    {
        if (!Active) return null;
        Active = false;
        return authorized && ReferenceEquals(scale, _scale) && ReferenceEquals(geometry, _geometry) &&
            current == Initial && Preview != Initial && _scale.IsRequestValue(Preview) ? Preview : null;
    }
}
