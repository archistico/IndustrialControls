"""Synthetic I/O contract only. Never report these values as actual benchmarks."""
import csv
import importlib.util
import itertools
from pathlib import Path
import struct
import tempfile
from unittest.mock import patch
import zlib

root = Path(__file__).resolve().parents[2]
spec = importlib.util.spec_from_file_location('series', root/'scripts/internal/h1_series.py')
h = importlib.util.module_from_spec(spec)
spec.loader.exec_module(h)
assert 'h1_series.py' in (root/'scripts/run.cmd').read_text()
crt = next(root.glob('benchmarks/*/Program.Crt06A.cs')).read_text()
scope = next(root.glob('src/*/OscilloscopeBenchmark.cs')).read_text()
assert h.CRT in crt and h.SETUP in crt and h.ACQ in scope and h.RASTER in scope


def chunk(tag, data):
    return struct.pack('>I', len(data))+tag+data+struct.pack('>I', zlib.crc32(tag+data))


def png(dpi):
    w, y = 960*dpi//96, 420*dpi//96
    header = struct.pack('>IIBBBBB', w, y, 1, 0, 0, 0, 0)
    return (b'\x89PNG\r\n\x1a\n'+chunk(b'IHDR', header)
            +chunk(b'IDAT', zlib.compress(bytes(y*(1+w//8))))+chunk(b'IEND', b''))


def emit(path, header, rows):
    with path.open('w', newline='') as stream:
        writer = csv.writer(stream)
        writer.writerow(header.split(','))
        writer.writerows(rows)


def process(args, **kwargs):
    if args[1] == 'build':
        proj = Path(args[2])
        dest = proj.parent/'bin/Release/net10.0'
        dest.mkdir(parents=True)
        for name in (proj.stem, 'IndustrialControls.Avalonia'):
            (dest/(name+'.dll')).write_bytes(b'fixture')
    elif args[1] != '--info':
        dest = Path(args[-1])
        (dest/'environment.txt').write_text('fixture')
        if args[2] == '--crt06a':
            emit(dest/'setup.csv', h.SETUP, [(p, 1, 2, 3) for p in h.PROFILES])
            emit(dest/'benchmark.csv', h.CRT, [
                (p,b,'scroll_pipeline' if r else 'compose',r,r*2 or 100,1,1,2,3,4,5,6,0,2 if b=='Plan' else 0)
                for p,b,r in itertools.product(h.PROFILES, ('Plan','CRT06'), (0,10,30,60))])
        else:
            assert args[2] == '--benchmark-oscilloscope'
            emit(dest/'scope-acquisition.csv', h.ACQ, [(c,m,c,c/1000,3,1000)
                 for c,m in itertools.product(h.CAPS, ('single','batch'))])
            cases = list(itertools.product(h.CAPS, h.MODES, h.DPIS))
            emit(dest/'scope-raster.csv', h.RASTER, [(*k,10,15,2,1.5) for k in cases])
            for c,m,d in cases:
                (dest/f'scope-{c}-{m}-{d}dpi.png').write_bytes(png(d))
    return h.subprocess.CompletedProcess(args, 0)


def reject(call):
    try:
        call()
    except (ValueError, FileExistsError):
        return
    raise AssertionError('Invalid input accepted')


with tempfile.TemporaryDirectory() as tmp:
    base = Path(tmp)
    (base/'source').write_bytes(b'fixture')
    (base/'SHA256SUMS.txt').write_text(h.digest(base/'source')+'  source\n')
    out = base/'run'
    with patch.object(h, 'ROOT', base), patch.object(h.subprocess,'run',side_effect=process), patch.object(h.time,'sleep') as sleep:
        h.collect(out)
        assert sleep.call_count == 6 and all(c.args == (30,) for c in sleep.call_args_list)
        reject(lambda: h.collect(out))
        (base/'source').write_bytes(b'changed')
        reject(lambda: h.collect(base/'bad'))
        assert (base/'bad/status.txt').read_text().startswith('FAILED')
    assert (out/'status.txt').read_text() == 'OPEN'
    for line in (out/'SHA256SUMS.txt').read_text().splitlines():
        checksum, name = line.split('  ',1)
        assert h.digest(out/name) == checksum
    with (out/'ranges.csv').open() as stream:
        rows = list(csv.DictReader(stream))
    assert len(rows)==261 and all(row['status']=='OPEN' for row in rows)
    d = out/'M04/1'
    f = d/'benchmark.csv'
    lines = f.read_text().splitlines()
    for bad in (lines[:-1], lines+[lines[-1]], [lines[0],lines[1].replace(',100,1,',',100,nan,'),*lines[2:]]):
        f.write_text('\n'.join(bad))
        reject(lambda: h.metrics(d,'M04'))
    d = out/'M05-R02/2'
    f = d/'scope-512-roll-96dpi.png'
    for invalid in (png(192),png(96)[:-1],png(96)[:-6]+bytes(6)):
        f.write_bytes(invalid)
        reject(lambda: h.metrics(d,'M05-R02'))
print('H1B2 synthetic collection and rejection checks passed')
