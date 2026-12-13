"""Independent M11A4 binary bounds vs exhaustive membership; not C# execution."""
import bisect
import random

rng = random.Random(1104)
for _ in range(10_000):
    start = rng.randint(-1000, 0)
    end = rng.randint(1, 1000)
    count = rng.randint(2, 1001)
    detents = [start + (end - start) * (i / (count - 1)) for i in range(count)]
    lo = rng.choice([None, rng.choice(detents), rng.uniform(start-1, end+1)])
    hi = rng.choice([None, rng.choice(detents), rng.uniform(start-1, end+1)])
    low = start if lo is None else lo
    high = end if hi is None else hi
    valid = start <= low <= high <= end
    first, last = bisect.bisect_left(detents, low), bisect.bisect_right(detents, high)-1
    actual = (detents[first], detents[last]) if valid and first <= last else None
    eligible = [v for v in detents if valid and low <= v <= high]
    expected = (eligible[0], eligible[-1]) if eligible else None
    assert actual == expected
    if actual:
        candidate = rng.choice(detents)
        assert (actual[0] <= candidate <= actual[1]) == (candidate in eligible)
print('PASS: 10000 operator-limit / detent membership cases (Python reference only).')
