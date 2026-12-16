"""Independent integer/bisect oracle for E4. Does not execute C# or Avalonia."""
from bisect import bisect_left
from random import Random

rng = Random(10404)
LO, HI = -(2**63), 2**63 - 1


def binary_read(ts, qualities, limit, lo, hi, t):
    if t is None:
        return 'NotSelected', None
    if not lo <= t <= hi:
        return 'OutsideWindow', None
    if not ts or not ts[0] <= t <= ts[-1]:
        return 'OutsideAcquisition', None
    right = bisect_left(ts, t)
    if ts[right] == t:
        return qualities[right], right
    left = right - 1
    if qualities[left] not in ('Good', 'Uncertain') or qualities[right] not in ('Good', 'Uncertain') or (limit is not None and ts[right]-ts[left] > limit):
        return 'Gap', None
    i = left if t-ts[left] <= ts[right]-t else right
    return (qualities[i], i) if lo <= ts[i] <= hi else ('OutsideVisibleSamples', None)


def scan_read(ts, qualities, limit, lo, hi, t):
    if t is None:
        return 'NotSelected', None
    if t < lo or t > hi:
        return 'OutsideWindow', None
    if len(ts) == 0 or t < min(ts) or t > max(ts):
        return 'OutsideAcquisition', None
    for i, x in enumerate(ts):
        if x == t:
            return qualities[i], i
    for i in range(len(ts)-1):
        if ts[i] < t < ts[i+1]:
            if any(qualities[j] in ('Bad','Unavailable') for j in (i,i+1)) or (limit is not None and ts[i+1]-ts[i] > limit):
                return 'Gap', None
            break
    i = min(range(len(ts)), key=lambda j: (abs(t-ts[j]), ts[j]))
    return (qualities[i], i) if lo <= ts[i] <= hi else ('OutsideVisibleSamples', None)

counts = {}
for case in range(10000):
    origin = rng.choice([LO, HI-10000, 0, 9_000_000_000_000_000_000])
    ts = sorted({origin + rng.randrange(1000) for _ in range(rng.randrange(0, 60))})
    qualities = [rng.choice(['Good','Good','Good','Uncertain','Bad','Unavailable']) for _ in ts]
    limit = rng.choice([None, 5, 25, 100])
    lo, hi = sorted(rng.sample(range(1001), 2)); lo += origin; hi += origin
    t = rng.choice([None, origin+rng.randrange(1001), *ts])
    actual = binary_read(ts, qualities, limit, lo, hi, t)
    expected = scan_read(ts, qualities, limit, lo, hi, t)
    assert actual == expected, (case, actual, expected)
    counts[actual[0]] = counts.get(actual[0], 0) + 1
assert binary_read([LO, HI], ['Good','Good'], None, LO, HI, 0) == ('Good', 1)
assert binary_read([LO, HI], ['Good','Good'], None, LO, HI, -1) == ('Good', 0)
assert HI-LO == 18446744073709551615
print('E4 independent Python cursor selection: 10000/10000 randomized cases passed; 3 signed-domain assertions passed.')
print('Status distribution:', ', '.join(f'{k}={v}' for k,v in sorted(counts.items())))
print('Not C# execution, not a runtime or rendering test.')
