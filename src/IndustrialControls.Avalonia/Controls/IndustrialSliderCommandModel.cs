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
        if (!enabled || requested == current || !double.IsFinite(requested) || !double.IsFinite(current))
            return Snap(requested, minimum, maximum, enabled, frequency, ticks);
        // Materialize only an explicit tick sequence if it is not already a collection:
        // the snap and directional search must see the same values. No sorting/mutation.
        if (ticks is not null && ticks is not IReadOnlyCollection<double> && ticks is not ICollection<double>)
            ticks = ticks.ToArray();
        var snapped = Snap(requested, minimum, maximum, enabled, frequency, ticks);
        var up = requested > current;
        bool explicitTicks = ticks is not null && ticks.Any();
        bool uniform = !explicitTicks && double.IsFinite(frequency) && frequency > 0;
        if (!explicitTicks && !uniform) return snapped;

        // For a well-separated uniform grid, alternate binary64 representations
        // of a nominal tick are equivalent. The index comparison also handles
        // cancellation at a nonzero origin. Never merge explicit ticks, endpoints
        // or neighboring grid positions. No absolute epsilon across engineering scales.
        static bool NearIndex(double index, double integer) =>
            index >= Math.BitDecrement(integer) && index <= Math.BitIncrement(integer);
        bool SameUniformIndex(double tick)
        {
            var a = (current - minimum) / frequency;
            var b = (tick - minimum) / frequency;
            if (!double.IsFinite(a) || !double.IsFinite(b) || a < 0 || a >= 4503599627370496d) return false;
            var integer = Math.Round(a);
            return NearIndex(a, integer) && NearIndex(b, integer);
        }
        int Compare(double tick)
        {
            if (tick == current) return 0;
            if (uniform && tick > minimum && tick < maximum && current > minimum && current < maximum &&
                Math.Abs(tick - current) <= frequency / 4 &&
                (Math.BitIncrement(Math.Min(tick, current)) == Math.Max(tick, current) || SameUniformIndex(tick))) return 0;
            return tick.CompareTo(current);
        }
        bool IsForward(double tick) => up ? Compare(tick) > 0 : Compare(tick) < 0;
        if (IsForward(snapped)) return snapped;
        var next = up ? maximum : minimum;
        void Consider(double tick)
        {
            if (!double.IsFinite(tick) || tick < minimum || tick > maximum || !IsForward(tick)) return;
            if (up ? tick < next : tick > next) next = tick;
        }
        if (explicitTicks)
        {
            foreach (var tick in ticks!) Consider(tick);
        }
        else
        {
            // Search monotone represented uniform ticks rather than trusting
            // floor/ceil of a quotient that can round across an integer boundary.
            // Above 2^53 the index itself is a binary64 lattice; search that
            // representable lattice without iterating through every tick.
            var last = Math.Floor((maximum - minimum) / frequency);
            if (!double.IsFinite(last)) return snapped; // unrepresentable index range
            if (last > 0)
            {
                double Tick(double index) => minimum + index * frequency;
                bool Past(double index) => up ? Compare(Tick(index)) > 0 : Compare(Tick(index)) >= 0;
                if (Past(0)) Consider(minimum);
                else if (!Past(last)) Consider(Tick(last));
                else
                {
                    double lo = 0, hi = last;
                    while (true)
                    {
                        var mid = Math.Floor(lo + (hi - lo) / 2);
                        if (mid <= lo || mid >= hi) break;
                        if (Past(mid)) hi = mid; else lo = mid;
                    }
                    Consider(Tick(up ? hi : lo));
                }
            }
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
