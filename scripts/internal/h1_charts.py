"""L04 chart suite. A quick pass is diagnostic only, never a qualified comparison."""
import argparse
import csv
import json
import math
import shutil
import statistics
import subprocess
import time
from datetime import datetime, timezone

# Embedded Python distributions may omit the script directory from sys.path.
import sys
from pathlib import Path

if __name__ == '__main__':
    sys.path.insert(0, str(Path(__file__).resolve().parent))

from h1_series import ROOT, digest, require

VARIANTS = {'trend': 'append-100ms', 'strip': 'append-1ms', 'analysis': 'pan-1ms', 'timeline': 'pan-1ms'}


def inspect(folder, variant, hashes):
    names = set()
    for line in (folder/'SHA256SUMS.txt').read_text(encoding='utf-8-sig').splitlines():
        checksum, name = line.split('  ', 1)
        require(name not in names and name in {'blocks.csv', 'summary.json', 'callbacks.csv', 'memory.csv', 'started.txt'}, name)
        require(digest(folder/name) == checksum.lower(), name)
        names.add(name)
    require(len(names) == 5, 'Incomplete live manifest')
    data = json.loads((folder/'summary.json').read_text(encoding='utf-8-sig'))
    require(data['scenario'] == 'L04-'+variant and data['chart_operation'] == VARIANTS[variant], 'Scenario mismatch')
    require(data['status'] == 'OPEN' and data['chart_verified'] is True and not data['lost_focus']
            and not data['resized'] and data['blocks'] == 600 and data['missed'] == 0, 'Invalid acquisition')
    require(all(data[k].lower() == v for k,v in hashes.items()), 'Binary or manifest mismatch')
    with (folder/'blocks.csv').open(encoding='utf-8-sig', newline='') as stream:
        rows = list(csv.DictReader(stream))
    require(len(rows) == 600, 'Expected 600 blocks')
    costs = []
    for i, row in enumerate(rows):
        start, end, cost = (float(row[k]) for k in ('start_ms','end_ms','apply_ms'))
        require(int(row['id']) == i and int(row['due_ms']) == 100*i and int(row['skipped']) == 0
                and 100*i <= start <= end <= 60000 and int(row['ui_alloc_bytes']) >= 0
                and cost >= 0 and abs(end-start-cost) <= .000002, f'Invalid block {i}')
        costs.append(cost)
    p95 = data['p95_apply_ms']
    require(math.isfinite(p95) and abs(sorted(costs)[569]-p95) <= .000001, 'p95 mismatch')
    return data


def collect(mode):
    base = ROOT/'artifacts/h1'
    out = base/datetime.now(timezone.utc).strftime('L04-'+mode+'-%Y%m%d-%H%M%S-%f')
    out.mkdir(parents=True, exist_ok=False)
    print(out, flush=True)
    status = out/'status.txt'
    status.write_text('INCOMPLETE')
    quick = mode == 'quick'
    project = ROOT/'src/IndustrialControls.Avalonia.Demo'
    dll = project/'bin/Release/net10.0/IndustrialControls.Avalonia.Demo.dll'
    try:
        with (out/'build.log').open('xb') as log:
            subprocess.run(['dotnet','build',str(project/'IndustrialControls.Avalonia.Demo.csproj'),'-c','Release'],
                           cwd=ROOT,stdout=log,stderr=subprocess.STDOUT,check=True)
        hashes = {'input_sha256':digest(ROOT/'SHA256SUMS.txt'), 'demo_sha256':digest(dll),
                  'library_sha256':digest(dll.with_name('IndustrialControls.Avalonia.dll'))}
        with (out/'ranges.csv').open('x',newline='',encoding='utf-8') as stream:
            writer = csv.writer(stream)
            writer.writerow(['scenario','operation','replicas','min_p95_ms','median_p95_ms','max_p95_ms','status'])
            profile = None
            for variant, operation in VARIANTS.items():
                values = []
                for replica in range(1, 2 if quick else 4):
                    target = out/variant/str(replica)
                    target.parent.mkdir(exist_ok=True)
                    print(variant,replica,flush=True)
                    if not quick:
                        time.sleep(30)
                    with (target.parent/f'{replica}.log').open('xb') as log:
                        subprocess.run(['dotnet',str(dll),'--h1-live','L04-'+variant,str(target)],
                                       cwd=ROOT,stdout=log,stderr=subprocess.STDOUT,check=True)
                    data = inspect(target,variant,hashes)
                    current = tuple(data[k] for k in ('width','height','scaling','runtime','culture','server_gc'))
                    if profile is None:
                        profile = current
                    require(profile == current, 'Environment changed')
                    if not quick:
                        require(current[:3] == (1920,1080,1 if mode == 'FHD' else 2), 'Unexpected client size or scaling')
                    values.append(data['p95_apply_ms'])
                writer.writerow(['L04-'+variant,operation,len(values),min(values),statistics.median(values),max(values),
                                 'DIAGNOSTIC' if quick else 'OPEN'])
                stream.flush()
        status.write_text('DIAGNOSTIC' if quick else 'OPEN')
    except BaseException as exc:
        status.write_text('FAILED\n'+str(exc),encoding='utf-8')
        raise
    finally:
        lines = [digest(p)+'  '+p.relative_to(out).as_posix() for p in sorted(out.rglob('*')) if p.is_file()]
        (out/'series.sha256').write_text('\n'.join(lines)+'\n',encoding='utf-8')
        print(shutil.make_archive(str(out),'zip',out.parent,out.name),flush=True)


if __name__ == '__main__':
    parser = argparse.ArgumentParser()
    parser.add_argument('mode', nargs='?', default='quick', choices=('quick','FHD','UHD'))
    collect(parser.parse_args().mode)
