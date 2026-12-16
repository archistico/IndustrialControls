"""Independent M11A3 directional detent reference, not a C# execution."""
import bisect
import random

rng = random.Random(1103)
for _ in range(10_000):
    lo = rng.randint(-1000, 0)
    hi = rng.randint(1, 1000)
    count = rng.randint(2, 1001)
    detents = [lo + (hi - lo) * (i / (count - 1)) for i in range(count)]
    current = rng.choice(detents) if rng.random() < .5 else rng.uniform(lo, hi)
    direction = rng.choice((-1, 1))
    steps = rng.choice((1, 10))
    pos = bisect.bisect_left(detents, current)
    exact = pos < count and detents[pos] == current
    index = pos + direction * steps if exact else pos + steps - 1 if direction > 0 else pos - steps
    actual = detents[min(count - 1, max(0, index))]
    # Linear reference walks strictly in the requested direction.
    candidates = [v for v in (detents if direction > 0 else reversed(detents))
                  if (v > current if direction > 0 else v < current)]
    expected = candidates[min(steps, len(candidates)) - 1] if candidates else current
    assert actual == expected
print('PASS: 10000 directional detent step cases (Python reference only).')
