"""Independent integer partition and scale reference; not execution of C# or Avalonia."""
import bisect
import random
from decimal import Decimal, localcontext, ROUND_CEILING

rng = random.Random(103)
with localcontext() as ctx:
    ctx.prec = 29
    for case in range(10000):
        origin = rng.choice([-(2**63), 0, 9_000_000_000_000_000_000])
        duration = rng.choice([1, 10, 1000, 1000000, min(2**63-1-origin, 2**64-1)])
        end = origin + duration
        cols = rng.randint(1, 128)
        timestamps = sorted({origin, end, *(origin + rng.randrange(duration+1) for _ in range(100))})
        seen = []
        for c in range(cols):
            a = origin + int((Decimal(duration+1)*c/cols).to_integral_value(rounding=ROUND_CEILING))
            b = origin + int((Decimal(duration+1)*(c+1)/cols).to_integral_value(rounding=ROUND_CEILING))-1
            if b < a:
                continue
            actual = timestamps[bisect.bisect_left(timestamps,a):bisect.bisect_right(timestamps,b)]
            expected = [t for t in timestamps if (t-origin)*cols//(duration+1) == c]
            assert actual == expected, (case,c)
            seen.extend(actual)
        assert seen == timestamps
print('PASS: 10000/10000 integer partition scenarios, including full signed domain and closed right endpoint.')
print('Independent Python reference only; C# and Avalonia not executed.')
