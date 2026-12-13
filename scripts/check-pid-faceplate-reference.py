#!/usr/bin/env python3
"""Independent F1 policy/range reference check; does not execute C# or Avalonia."""
from fractions import Fraction
from itertools import product
import random


def intersection(scale, limits):
    lo, hi = scale
    if hi <= lo:
        return None
    if limits is None:
        return scale
    a, b = limits
    if a > b:
        return None
    lower, upper = max(lo, a), min(hi, b)
    return (lower, upper) if lower <= upper else None


def assess(kind, mode, mode_good, grant, scale, limits, feedback, good, target):
    if not grant:
        return 'unauthorized'
    if not mode_good or mode not in ('MAN', 'AUTO', 'CAS'):
        return 'unknown'
    if mode != ('AUTO' if kind == 'SP' else 'MAN'):
        return 'wrong'
    effective = intersection(scale, limits)
    if effective is None:
        return 'configuration'
    if not good or feedback is None:
        return 'feedback'
    if target is None:
        return 'target'
    if not effective[0] <= target <= effective[1]:
        return 'limits'
    return 'same' if feedback == target else 'allowed'


def oracle_range(scale, limits):
    # Integer enumeration is independent of the endpoint-intersection algorithm.
    if scale[1] <= scale[0]:
        return set()
    accepted = set(range(scale[0], scale[1]+1))
    return accepted if limits is None else accepted.intersection(range(limits[0], limits[1]+1))


def main():
    rng = random.Random(20261213)
    n = 10000
    permitted = {('SP', 'AUTO'), ('OUT', 'MAN')}
    for i in range(n):
        scale = (rng.randint(-100, 100), rng.randint(-100, 100))
        limits = None if rng.randrange(3) == 0 else (rng.randint(-120, 120), rng.randint(-120, 120))
        actual = intersection(scale, limits)
        oracle = oracle_range(scale, limits)
        assert (set() if actual is None else set(range(actual[0], actual[1]+1))) == oracle, i
        kind = rng.choice(('SP', 'OUT'))
        mode = rng.choice(('MAN', 'AUTO', 'CAS', None, 'INVALID'))
        mode_good, grant, good = (bool(rng.randrange(2)) for _ in range(3))
        feedback = rng.choice((None, rng.randint(-130, 130)))
        target = rng.choice((None, feedback, rng.randint(-130, 130)))
        status = assess(kind, mode, mode_good, grant, scale, limits, feedback, good, target)
        expected = (grant and mode_good and (kind, mode) in permitted and good and feedback is not None
                    and target in oracle and target != feedback)
        assert (status == 'allowed') == expected, i
        # An exact rational reference checks the normalised coordinate of an in-range sample.
        if scale[0] < scale[1]:
            value = rng.randint(*scale)
            result = (value-scale[0])/(scale[1]-scale[0])
            reference = float(Fraction(value-scale[0], scale[1]-scale[0]))
            assert result == reference and 0 <= result <= 1, i
    modes = ('MAN', 'AUTO', 'CAS', None, 'INVALID')
    count = 0
    for kind, mode, good_mode, grant in product(('SP', 'OUT'), modes, (False, True), (False, True)):
        result = assess(kind, mode, good_mode, grant, (0, 100), None, 50, True, 60)
        assert (result == 'allowed') == (good_mode and grant and (kind, mode) in permitted)
        count += 1
    print(f'PASS {n}/{n} randomized integer range/permission scenarios (seed 20261213)')
    print(f'PASS {count}/{count} exhaustive numeric mode/grant combinations')
    print('Reference Python only; no C# compilation, xUnit, Avalonia or PLC execution.')


if __name__ == '__main__':
    main()
