"""Independent comparison of E3 two-bound and E5 reused-bound partitions.
Not execution of C#, CLR or Avalonia; no timings inferred.
"""
from bisect import bisect_left, bisect_right
from random import Random

rng = Random(105)
checks = old_searches = new_searches = 0
for case in range(10000):
    start = rng.choice([-(2**63), -100000, 0, 9_000_000_000_000_000_000])
    duration = rng.choice([1, 10, 1000, 1000000, 2**63-1-start])
    end = start + duration
    columns = rng.randint(1, 128)
    timestamps = sorted({start + rng.randrange(duration+1) for _ in range(300)})
    if case % 3 == 0:
        timestamps = sorted(set(timestamps + [start, end]))
    if case % 5 == 0 and start > -(2**63):
        timestamps.insert(0, start-1)
    if case % 7 == 0 and end < 2**63-1:
        timestamps.append(end+1)
    lo, hi = bisect_left(timestamps, start), bisect_right(timestamps, end)
    old, new = [], []
    cursor = lo
    for col in range(columns):
        a = start + ((duration+1)*col + columns-1)//columns
        b = start + ((duration+1)*(col+1) + columns-1)//columns - 1
        if b < a:
            continue
        left, right = bisect_left(timestamps,a), bisect_right(timestamps,b)
        old_searches += 2
        if left != right:
            old.append((col,left,right))
        if cursor == hi:
            continue
        bound = hi if col == columns-1 else bisect_right(timestamps,b)
        new_searches += col != columns-1
        if cursor != bound:
            new.append((col,cursor,bound))
            cursor = bound
    assert old == new, (case, old, new)
    assert [i for _,a,b in new for i in range(a,b)] == list(range(lo,hi))
    checks += 1
print(f'PASS: {checks}/10000 partition equivalence scenarios.')
print(f'Bucket binary searches in reference comparison (excluding common initial range): E3={old_searches}; E5={new_searches}.')
print('Independent Python reference only; not C# execution, benchmark timing or raster validation.')
