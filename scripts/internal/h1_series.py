"""M12H1B2. Collect the existing CRT and scope diagnostics without changing their hot paths."""
import csv
import hashlib
import itertools
import json
import math
import os
import platform
import statistics
import struct
import subprocess
import time
import zlib
from datetime import datetime, timezone
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
PROFILES = ('Neutral', 'Fast', 'Vignette')
CAPS = (512, 4096, 65536)
MODES = ('legacy', 'roll', 'single-hold')
DPIS = (96, 144, 192)
CRT = 'profile,backend,scenario,target_lines_s,iterations,mean_ms,p50_ms,p95_ms,max_ms,allocated_bytes_per_update,wall_ms,process_cpu_ms,late_updates,lookup_bytes'
SETUP = 'profile,mean_setup_ms,lookup_bytes,mean_allocated_bytes'
ACQ = 'capacity,mode,samples,elapsed_ms,allocated_current_thread_bytes,ns_per_sample'
RASTER = 'capacity,mode,dpi,frames,elapsed_ms,allocated_current_thread_bytes,ms_per_frame'


def require(ok, message):
    if not ok:
        raise ValueError(str(message))


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def read_cases(path, header, keys, expected):
    remaining = set(expected)
    with path.open(encoding='utf-8-sig', newline='') as stream:
        reader = csv.reader(stream)
        require(next(reader, []) == header.split(','), f'{path}: wrong columns')
        for row in reader:
            key = tuple(row[:keys])
            require(len(row) == len(header.split(',')) and key in remaining,
                    f'{path}: duplicate or invalid case {row}')
            remaining.remove(key)
            values = tuple(map(float, row[keys:]))
            require(all(math.isfinite(x) and x >= 0 for x in values), f'{path}: invalid metric')
            yield key, values
    require(not remaining, f'{path}: missing {remaining}')


def check_png(path, dpi):
    data = path.read_bytes()
    require(data[:8] == b'\x89PNG\r\n\x1a\n', path)
    pos, payload = 8, False
    while pos + 12 <= len(data):
        size, tag = struct.unpack_from('>I4s', data, pos)
        end = pos + 8 + size
        require(end + 4 <= len(data) and zlib.crc32(data[pos+4:end]) == int.from_bytes(data[end:end+4], 'big'), path)
        if pos == 8:
            require(tag == b'IHDR' and size == 13 and struct.unpack_from('>II', data, pos+8)
                    == (960*dpi//96, 420*dpi//96), path)
        payload |= tag == b'IDAT' and size > 0
        pos = end + 4
        if tag == b'IEND':
            require(payload and pos == len(data) and size == 0, path)
            return
    raise ValueError(f'{path}: incomplete PNG')


def metrics(folder, group):
    require((folder/'environment.txt').read_text(encoding='utf-8-sig').strip(), 'Missing environment')
    results = {}
    if group == 'M04':
        sizes = {}
        for (profile,), (setup, lookup, _) in read_cases(folder/'setup.csv', SETUP, 1, [(p,) for p in PROFILES]):
            sizes[profile] = lookup
            results['M04', profile, 'mean_setup_ms'] = setup
        cases = [(p, b, 'scroll_pipeline' if r else 'compose', str(r))
                 for p, b, r in itertools.product(PROFILES, ('Plan', 'CRT06'), (0, 10, 30, 60))]
        for key, values in read_cases(folder/'benchmark.csv', CRT, 4, cases):
            p, b, _, rate = key
            count, mean, median, p95, peak, alloc, wall, cpu, late, lookup = values
            require(count == (2*int(rate) or 100) and median <= p95 <= peak and mean <= peak
                    and late <= count and lookup == (sizes[p] if b == 'Plan' else 0), key)
            for name, value in zip(CRT.split(',')[5:13], values[1:9]):
                results['M04', '/'.join(key), name] = value
    else:
        require(group == 'M05-R02', group)
        cases = itertools.product(map(str, CAPS), ('single', 'batch'))
        for key, (samples, elapsed, alloc, ns) in read_cases(folder/'scope-acquisition.csv', ACQ, 2, cases):
            require(samples == int(key[0]) and abs(ns - elapsed*1e6/samples) <= .002, key)
            results['M05', '/'.join(key), 'ns_per_sample'] = ns
            results['M05', '/'.join(key), 'allocated_current_thread_bytes'] = alloc
        cases = itertools.product(map(str, CAPS), MODES, map(str, DPIS))
        require(len(list(folder.glob('*.png'))) == 27, 'Expected 27 scope PNGs')
        for key, (frames, elapsed, alloc, ms) in read_cases(folder/'scope-raster.csv', RASTER, 3, cases):
            require(frames == 10 and abs(ms - elapsed/frames) <= .000001, key)
            check_png(folder/('scope-'+'-'.join(key)+'dpi.png'), int(key[2]))
            results['R02', '/'.join(key), 'ms_per_frame'] = ms
            results['R02', '/'.join(key), 'allocated_current_thread_bytes'] = alloc
    return results


def collect(out):
    out.mkdir(parents=True, exist_ok=False)
    status = out/'status.txt'
    status.write_text('INCOMPLETE')
    print(out, flush=True)
    def run(command, location):
        print(' '.join(map(str, command)), flush=True)
        with (location/'stdout.log').open('xb') as stdout, (location/'stderr.log').open('xb') as stderr:
            result = subprocess.run(command, cwd=ROOT, stdout=stdout, stderr=stderr)
        (location/'exit.txt').write_text(str(result.returncode))
        result.check_returncode()

    try:
        info = out/'dotnet'
        info.mkdir()
        run(['dotnet', '--info'], info)
        source = ROOT/'SHA256SUMS.txt'
        for line in source.read_text(encoding='utf-8-sig').splitlines():
            checksum, name = line.split('  ', 1)
            require(digest(ROOT/name) == checksum, 'Source mismatch: '+name)
        (out/'input.sha256').write_bytes(source.read_bytes())
        groups = {}
        for label, base, project, flag in [
                ('M04', 'benchmarks', 'IndustrialControls.Avalonia.Benchmarks', '--crt06a'),
                ('M05-R02', 'src', 'IndustrialControls.Avalonia.Demo', '--benchmark-oscilloscope')]:
            build = out/label
            build.mkdir()
            path = ROOT/base/project
            run(['dotnet', 'build', str(path/(project+'.csproj')), '-c', 'Release'], build)
            dll = path/'bin/Release/net10.0'/(project+'.dll')
            groups[label] = (dll, flag)
        binaries = {dll: digest(dll) for exe, _ in groups.values()
                    for dll in (exe, exe.with_name('IndustrialControls.Avalonia.dll'))}
        require(len({v for k, v in binaries.items() if k.name == 'IndustrialControls.Avalonia.dll'}) == 1,
                'Inconsistent library builds')
        metadata = dict(os=platform.platform(), cpu=os.getenv('PROCESSOR_IDENTIFIER'), machine=platform.machine(),
                        source=digest(source), binaries={str(k.relative_to(ROOT)): v for k,v in binaries.items()},
                        review='Confirm hardware, driver, backend, culture, power plan and background activity')
        (out/'environment.json').write_text(json.dumps(metadata, indent=2))
        series = {}
        for group, (dll, flag) in groups.items():
            first_env = None
            for replica in range(1, 4):
                time.sleep(30)
                target = out/group/str(replica)
                target.mkdir()
                require(all(digest(k) == v for k,v in binaries.items()), 'Binary changed')
                (target/'utc.txt').write_text(datetime.now(timezone.utc).isoformat())
                run(['dotnet', str(dll), flag, str(target)], target)
                batch = metrics(target, group)
                env = [s for s in (target/'environment.txt').read_text(encoding='utf-8-sig').splitlines()
                       if not s.startswith('utc=')]
                if first_env is None:
                    first_env = env
                require(first_env == env, 'Environment changed between replicas')
                for key, value in batch.items():
                    series.setdefault(key, []).append(value)
        with (out/'ranges.csv').open('x', newline='', encoding='utf-8') as stream:
            writer = csv.writer(stream)
            writer.writerow('scenario,variant,metric,r1,r2,r3,min,median,max,status'.split(','))
            for key, values in sorted(series.items()):
                require(len(values) == 3, key)
                writer.writerow([*key, *values, min(values), statistics.median(values), max(values), 'OPEN'])
        status.write_text('OPEN')
    except BaseException as exc:
        status.write_text('FAILED\n'+str(exc), encoding='utf-8')
        raise
    finally:
        manifest = out/'SHA256SUMS.txt'
        lines = [digest(p)+'  '+p.relative_to(out).as_posix() for p in sorted(out.rglob('*')) if p.is_file() and p != manifest]
        manifest.write_text('\n'.join(lines)+'\n', encoding='utf-8')


if __name__ == '__main__':
    collect(ROOT/'artifacts/h1'/datetime.now(timezone.utc).strftime('H1B2-%Y%m%d-%H%M%S-%f'))
