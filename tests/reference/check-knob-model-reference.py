"""Independent numerical reference checks for M11A1; not a C# execution."""
import bisect
import math
import random

rng = random.Random(1101)
for _ in range(10_000):
    start = rng.uniform(-180, 180)
    delta = rng.uniform(-179, 179)
    next_angle = (start + delta + 180) % 360 - 180
    actual = next_angle - start
    if actual > 180:
        actual -= 360
    elif actual < -180:
        actual += 360
    assert math.isclose(actual, delta, rel_tol=0, abs_tol=1e-12)
    # Compare bounded binary lookup to an independent exhaustive nearest search.
    lo = rng.randint(-1000, 0)
    hi = rng.randint(1, 1000)
    count = rng.randint(2, 1001)
    detents = [lo + (hi - lo) * (i / (count - 1)) for i in range(count)]
    fraction = rng.uniform(-0.2, 1.2)
    value = lo + min(1, max(0, fraction)) * (hi - lo)
    index = bisect.bisect_left(detents, value)
    candidates = detents[max(0, index - 1):min(count, index + 1)]
    nearest = min(candidates, key=lambda x: (abs(x - value), -x))
    expected = min(detents, key=lambda x: (abs(x - value), -x))
    assert nearest == expected

# Saturation does not retain excess movement at a mechanical stop.
for direction in (-1, 1):
    for _ in range(1000):
        sweep = rng.uniform(30, 330)
        position = 1.0
        for _ in range(8):
            position = min(1, max(0, position + rng.uniform(0, 179) / sweep))
        assert position == 1
        step = rng.uniform(0.01, min(29, sweep))
        position = min(1, max(0, position + (-direction * step) / sweep * direction))
        assert position < 1 and math.isclose(position, 1 - step / sweep)
print('PASS: 10000 angle cases; 10000 detent lookups; 2000 stop/reversal cases (Python reference only).')
