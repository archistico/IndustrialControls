"""Simulate the process boundary only. No desktop or .NET pass is implied."""
import csv
import json
from pathlib import Path
import sys
import tempfile
from unittest.mock import patch
import zipfile

root = Path(__file__).resolve().parents[2]
sys.path.insert(0,str(root/'scripts/internal'))
import h1_charts as h

# Both command paths must use the same validated interpreter, including when
# python.exe on PATH is a Windows Store alias. Check mode never starts a build.
import subprocess
runner = (root/'scripts/run.cmd').read_text()
bridge = (root/'scripts/internal/run-h1.ps1').read_text()
validator = (root/'scripts/internal/validate-evidence.ps1').read_text()
for program in ('h1_charts.py', 'h1_series.py'):
    assert 'run-h1.ps1" '+program in runner
assert 'python -E -B' not in runner
for script in (bridge, validator):
    assert "Join-Path $PSScriptRoot 'find-python.ps1'" in script
    assert '$python = Find-ReferencePython' in script
assert 'exit $LASTEXITCODE' in bridge
assert 'WindowsApps' in (root/'scripts/internal/find-python.ps1').read_text()
def smoke(cmd):
    result = subprocess.run(cmd, cwd=root, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=60)
    assert result.returncode == 0 and b'quick' in result.stdout and b'UHD' in result.stdout, result.stdout
smoke([sys.executable, '-I', '-B', str(root/'scripts/internal/h1_charts.py'), '--help'])
if sys.platform == 'win32':
    smoke(['cmd.exe','/d','/c',r'scripts\run.cmd h1-charts check'])
assert '--minimum-expected-tests 23' in (root/'scripts/validate.cmd').read_text()
probe = (root/'src/IndustrialControls.Avalonia.Demo/H1ChartProbe.cs').read_text()
assert all('"L04-'+name+'"' in probe for name in h.VARIANTS)


def simulate(command, **kwargs):
    if command[1]=='build':
        dest = Path(command[2]).parent/'bin/Release/net10.0'
        dest.mkdir(parents=True,exist_ok=True)
        for n in ('IndustrialControls.Avalonia.Demo.dll','IndustrialControls.Avalonia.dll'):
            (dest/n).write_bytes(b'fixture')
        return
    _,dll,flag,scenario,directory = command
    assert flag=='--h1-live'
    dest=Path(directory)
    dest.mkdir()
    with (dest/'blocks.csv').open('w',newline='') as stream:
        writer=csv.writer(stream)
        writer.writerow('id,due_ms,start_ms,end_ms,lateness_ms,apply_ms,ui_alloc_bytes,skipped'.split(','))
        for i in range(600):
            writer.writerow([i,i*100,i*100,i*100+1,0,1,16,0])
    for name in ['callbacks.csv','memory.csv','started.txt']:
        (dest/name).write_text('fixture')
    data=dict(scenario=scenario,chart_operation=h.VARIANTS[scenario[4:]],chart_verified=True,
              status='OPEN',lost_focus=False,resized=False,blocks=600,missed=0,p95_apply_ms=1,
              width=1920,height=1080,scaling=2 if mode=='UHD' else 1,runtime='fixture',culture='it-IT',server_gc=False,
              input_sha256=h.digest(base/'SHA256SUMS.txt'),demo_sha256=h.digest(Path(dll)),
              library_sha256=h.digest(Path(dll).with_name('IndustrialControls.Avalonia.dll')))
    (dest/'summary.json').write_text(json.dumps(data))
    seal(dest)


def seal(folder):
    lines=[h.digest(p)+'  '+p.name for p in folder.iterdir() if p.name!='SHA256SUMS.txt']
    (folder/'SHA256SUMS.txt').write_text('\n'.join(lines))


with tempfile.TemporaryDirectory() as tmp:
    for mode in ('quick','FHD','UHD'):
        base=Path(tmp)/mode
        base.mkdir()
        (base/'SHA256SUMS.txt').write_text('fixture')
        with patch.object(h,'ROOT',base), patch.object(h.subprocess,'run',side_effect=simulate) as runs, patch.object(h.time,'sleep') as pauses:
            h.collect(mode)
            assert runs.call_count==(5 if mode=='quick' else 13)
            assert pauses.call_count==(0 if mode=='quick' else 12)
        archive=next((base/'artifacts/h1').glob('*.zip'))
        with zipfile.ZipFile(archive) as z:
            assert z.testzip() is None
        result=archive.with_suffix('')
        with (result/'ranges.csv').open() as stream:
            rows=list(csv.DictReader(stream))
        assert len(rows)==4 and all(r['replicas']==('1' if mode=='quick' else '3') for r in rows)
    d=result/'trend/1'
    summary=json.loads((d/'summary.json').read_text())
    hashes={k:v for k,v in summary.items() if k.endswith('_sha256')}
    def reject():
        try:
            h.inspect(d,'trend',hashes)
        except ValueError:
            return
        raise AssertionError('Invalid data accepted')
    for key,value in [('p95_apply_ms',2),('chart_verified',False),('lost_focus',True),('missed',1),('scenario','L04-strip')]:
        (d/'summary.json').write_text(json.dumps({**summary,key:value}))
        seal(d)
        reject()
    (d/'summary.json').write_text(json.dumps(summary))
    seal(d)
    f=d/'blocks.csv'
    f.write_text('\n'.join(f.read_text().splitlines()[:-1]))
    reject()
    seal(d)
    reject()
print('L04 synthetic quick/FHD/UHD summaries, ZIP and rejection checks passed')
