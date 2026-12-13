namespace IndustrialControls.Avalonia.Controls;

internal readonly record struct SliderOperatorRange(double Minimum, double Maximum)
{
    internal bool Contains(double value) => double.IsFinite(value) && value >= Minimum && value <= Maximum;
}

internal static class IndustrialSliderCommandModel
{
    internal static SliderOperatorRange? GetRange(double minimum, double maximum, double? operatorMinimum, double? operatorMaximum)
    {
        if (!double.IsFinite(minimum) || !double.IsFinite(maximum) || maximum <= minimum ||
            !double.IsFinite(maximum - minimum) ||
            (operatorMinimum is double lo && !double.IsFinite(lo)) ||
            (operatorMaximum is double hi && !double.IsFinite(hi))) return null;
        var lower = Math.Max(minimum, operatorMinimum ?? minimum);
        var upper = Math.Min(maximum, operatorMaximum ?? maximum);
        return lower <= upper ? new(lower, upper) : null;
    }

    // Operator limits constrain requests, not application values. A recovery gesture
    // must move towards the interval; its first valid candidate lands inside it.
    internal static double Constrain(double current, double requested, SliderOperatorRange range)
    {
        if (!double.IsFinite(requested) || !double.IsFinite(current)) return current;
        if ((current < range.Minimum && requested <= current) ||
            (current > range.Maximum && requested >= current)) return current;
        return Math.Clamp(requested, range.Minimum, range.Maximum);
    }

    internal static double? FromAxis(double coordinate, double length, double thumbLength,
        double minimum, double maximum, bool vertical, bool reversed)
    {
        if (!double.IsFinite(coordinate) || !double.IsFinite(length) || !double.IsFinite(thumbLength) ||
            thumbLength < 0 || length <= thumbLength || GetRange(minimum, maximum, null, null) is null) return null;
        var fraction = Math.Clamp((coordinate - thumbLength / 2) / (length - thumbLength), 0, 1);
        return minimum + IndustrialSliderModel.AxisFraction(fraction, vertical, reversed) * (maximum - minimum);
    }

    internal static double Snap(double requested, double minimum, double maximum, bool enabled,
        double frequency, IEnumerable<double>? ticks)
    {
        if (!double.IsFinite(requested)) return requested;
        var value = Math.Clamp(requested, minimum, maximum);
        if (!enabled) return value;
        double best = minimum;
        void Consider(double tick)
        {
            if (!double.IsFinite(tick) || tick < minimum || tick > maximum) return;
            var distance = Math.Abs(tick - value);
            var bestDistance = Math.Abs(best - value);
            if (distance < bestDistance || (distance == bestDistance && tick > best)) best = tick;
        }
        Consider(maximum);
        bool explicitTicks = false;
        if (ticks is not null)
            foreach (var tick in ticks) { explicitTicks = true; Consider(tick); }
        if (!explicitTicks)
        {
            if (!double.IsFinite(frequency) || frequency <= 0) return value;
            var index = (value - minimum) / frequency;
            if (!double.IsFinite(index)) return value;
            Consider(minimum + Math.Floor(index) * frequency);
            Consider(minimum + Math.Ceiling(index) * frequency);
        }
        return best;
    }

    internal static double Step(double current, double requested, double minimum, double maximum,
        bool enabled, double frequency, IEnumerable<double>? ticks)
    {
        var snapped = Snap(requested, minimum, maximum, enabled, frequency, ticks);
        if (!enabled || requested == current || !double.IsFinite(requested)) return snapped;
        var up = requested > current;
        if (up ? snapped > current : snapped < current) return snapped;
        var next = up ? maximum : minimum;
        void Consider(double tick)
        {
            if (!double.IsFinite(tick) || tick < minimum || tick > maximum) return;
            if (up ? tick > current && tick < next : tick < current && tick > next) next = tick;
        }
        bool explicitTicks = false;
        if (ticks is not null)
            foreach (var tick in ticks) { explicitTicks = true; Consider(tick); }
        if (!explicitTicks && double.IsFinite(frequency) && frequency > 0)
        {
            var index = (current - minimum) / frequency;
            if (double.IsFinite(index))
                Consider(minimum + (up ? Math.Floor(index) + 1 : Math.Ceiling(index) - 1) * frequency);
        }
        return next;
    }

}

// A gesture is single-use: no commit after cancellation, no duplicate release,
// no commit if an application update superseded its starting value.
internal sealed class SliderOperatorGesture(double initial)
{
    internal double Initial { get; } = initial;
    internal double Preview { get; private set; } = initial;
    internal bool Active { get; private set; } = true;
    internal void Update(double value) { if (Active && double.IsFinite(value)) Preview = value; }
    internal void Cancel() => Active = false;
    internal double? Finish(double current, SliderOperatorRange? range, bool authorized)
    {
        if (!Active) return null;
        Active = false;
        return authorized && current == Initial && Preview != current && range is { } r && r.Contains(Preview)
            ? Preview : null;
    }
}
