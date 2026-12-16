"""G2A independent decimal oracle and binary64 characterization, not CLR execution.
In G2B keep the decimal oracle; update legacy-characterization expectations in C#.
"""
from decimal import Decimal as D
import math

for start, direction in [(0, 1), (1, -1)]:
    exact, binary = D(start), float(start)
    for _ in range(10):
        exact = max(D(0), min(D(1), exact + direction * D('0.1')))
        binary = max(0., min(1., binary + direction * .1))
    assert exact == D(1 if direction > 0 else 0)
    assert binary != float(exact) and abs(binary - float(exact)) < 1e-14

# Isolate the arithmetic used by the current uniform directional fallback.
# The nearest snapped value equals current for the chosen small decrement.
for index in (3, 6):
    current = index * .1
    requested = current - .01
    neighbors = [0., 1., math.floor(requested/.1)*.1, math.ceil(requested/.1)*.1]
    snapped = min(neighbors, key=lambda x: (abs(x-requested), -x))
    assert snapped == current
    candidate = (math.ceil(current/.1)-1)*.1
    assert candidate == current  # legacy fallback therefore retains minimum
    expected = (D(index)-1)*D('0.1')
    assert 0 < float(expected) < current

# Exact decimal directional reference (no implicit grid snap for continuous steps).
for start in ('0.03', '0.17', '0.25', '-0.23'):
    for increment in ('0.01', '0.1', '0.125'):
        initial = D(start)
        step = D(increment)
        value = initial
        for _ in range(100): value += step
        for _ in range(100): value -= step
        assert value == initial
print('PASS: G2A decimal reference and legacy binary64 drift/jump characterization (not CLR).')

# G2B: independently enumerate modest uniform grids and compare the bounded
# search used by the corrected C# algorithm. This is a binary64 model, not CLR.
def uniform_compare(tick, current, minimum, maximum, frequency):
    if tick == current:
        return 0
    if minimum < tick < maximum and minimum < current < maximum and abs(tick-current) <= frequency/4:
        a, b = (current-minimum)/frequency, (tick-minimum)/frequency
        same_index = False
        if math.isfinite(a) and math.isfinite(b) and 0 <= a < 2**52:
            integer = float(round(a))
            same_index = all(math.nextafter(integer, -math.inf) <= x <= math.nextafter(integer, math.inf) for x in (a, b))
        if math.nextafter(min(tick, current), math.inf) == max(tick, current) or same_index:
            return 0
    return 1 if tick > current else -1


def directional_search(current, minimum, maximum, frequency, up):
    compare = lambda tick: uniform_compare(tick, current, minimum, maximum, frequency)
    last = math.floor((maximum-minimum)/frequency)
    tick = lambda index: minimum + index*frequency
    past = lambda index: compare(tick(index)) > 0 if up else compare(tick(index)) >= 0
    next_tick = maximum if up else minimum
    if last <= 0:
        return next_tick
    if past(0):
        candidate = minimum
    elif not past(last):
        candidate = tick(last)
    else:
        lo, hi = 0, last
        while hi-lo > 1:
            mid = (lo+hi)//2
            if past(mid): hi = mid
            else: lo = mid
        candidate = tick(hi if up else lo)
    if minimum <= candidate <= maximum and (compare(candidate) > 0 if up else compare(candidate) < 0):
        next_tick = min(next_tick, candidate) if up else max(next_tick, candidate)
    return next_tick

checks = 0
for minimum in (0., -.3, -1.7, 0.03, 1e-100, 1e100):
    scale = abs(minimum) if abs(minimum) > 1e90 or 0 < abs(minimum) < 1e-90 else 1.
    for frequency in (.1*scale, .125*scale, .03*scale):
        maximum = minimum + 31.7*frequency
        ticks = [minimum, maximum] + [minimum+i*frequency for i in range(32)]
        for i in range(32):
            base = minimum + i*frequency
            for current in (base, math.nextafter(base, -math.inf), math.nextafter(base, math.inf), base + frequency*.17):
                if not minimum <= current <= maximum: continue
                for up in (False, True):
                    candidates = [t for t in ticks if minimum <= t <= maximum and (uniform_compare(t,current,minimum,maximum,frequency) > 0 if up else uniform_compare(t,current,minimum,maximum,frequency) < 0)]
                    expected = (min(candidates) if up else max(candidates)) if candidates else (maximum if up else minimum)
                    actual = directional_search(current, minimum, maximum, frequency, up)
                    assert actual == expected, (minimum, maximum, frequency, current, up, actual, expected)
                    checks += 1
assert directional_search(3*.1, 0., 1., .1, False) == 2*.1
assert directional_search(6*.1, 0., 1., .1, False) == 5*.1
assert directional_search(.3, 0., 1., .1, True) == 4*.1
assert directional_search(0., -.3, 1., .1, True) == -.3 + 4*.1
print(f'PASS: G2B {checks} directional searches vs enumerated grids; 4 explicit defect expectations (not CLR).')
