"""Check neutral and Italian resources, matrix masks and composed captions."""
from pathlib import Path
import re
import xml.etree.ElementTree as ET

ROOT = Path(__file__).resolve().parents[2]
LIB = ROOT / 'src/IndustrialControls.Avalonia'
font = (LIB / 'Controls/LedMatrixFont.cs').read_text(encoding='utf-8-sig')
# Parse the literal canonical mask table, not a separately invented alphabet.
masks = {}
for token, value in re.findall(r"'((?:\\.|[^'\\])*)'\s*=>\s*0x([0-9A-Fa-f]+)UL", font):
    char = {r"\'": "'", r'\\': '\\'}.get(token, token)
    assert len(char) == 1 and char not in masks
    masks[char] = int(value, 16)
assert len(masks) == len(set(masks.values())) == 98
assert all(0 <= v < 1 << 35 for v in masks.values())
# Only the explicit aliases and ASCII case used in this audit; not a model
# of all Unicode casing in .NET.
alias = dict(zip('μωδ–—−‘’“”\u00a0', 'µΩΔ---\'\'"" '))
def glyph(c):
    c = alias.get(c, c)
    if c not in 'mknsh' and c.isascii():
        c = c.upper()
    return masks.get(c, masks['?'])
def fits(s, n):
    return len(s.encode('utf-16-le')) // 2 <= n and all(
        ord(c) >= 32 and not 127 <= ord(c) <= 159 and (c == '?' or glyph(c) != masks['?']) for c in s)

def capacity(k):
    exact = {'Alarm.ReturnedDescription': None, 'ValvePosition.Uncertain': 20,
             'ValvePosition.Mismatch': 20, 'Pid.Reading.Overflow': 8,
             'Pid.Reading.Uncertain': 9, 'Counter.State.Numeric': None}
    if k in exact: return exact[k]
    for prefix, cells in {'Gauge.':12, 'Quality.':11, 'Alarm.':14, 'Level.':13,
        'Tank.':14, 'Valve.':7, 'ValvePosition.':12, 'Confirmation.':11,
        'KeySwitch.':11, 'StackLight.':11, 'Equipment.':11, 'Knob.Diagnostic.':11,
        'Counter.State.':12, 'Pid.Reading.':13, 'Pid.Summary.':14, 'Pid.Outcome.':13,
        'Interlock.State.':11, 'Interlock.Count.':18, 'Interlock.Reason.':40}.items():
        if k.startswith(prefix): return cells
    return None

nodes = ET.parse(LIB / 'Resources/ReadoutStrings.resx').findall('data')
values = {n.attrib['name']:n.findtext('value') for n in nodes}
assert len(values) == len(nodes) == 223
localized = ET.parse(LIB / 'Resources/ReadoutStrings.it.resx').findall('data')
italian = {n.attrib['name']:n.findtext('value') for n in localized}
assert len(italian) == len(localized) and italian.keys() == values.keys()
for key, value in values.items():
    assert sorted(re.findall(r'\{[^}]+\}', value)) == sorted(re.findall(r'\{[^}]+\}', italian[key])), key
compact = {k: capacity(k) for k in values if capacity(k) is not None}
for catalog in (values, italian):
    assert all(v and v.strip() for v in catalog.values())
    for k, n in compact.items():
        assert fits(catalog[k], n), (k, catalog[k], n)
    phases = [v for k,v in catalog.items() if k.startswith('Permissive.Phase.')]
    states = [v for k,v in catalog.items() if k.startswith('Permissive.Summary.')]
    for p in phases:
        for s in states: assert fits(p+' '+s,22), (p, s)
    for k,v in catalog.items():
        if k.startswith('Pid.Reading.') and k not in ('Pid.Reading.Uncertain','Pid.Reading.Overflow'):
            assert fits(v+' / '+catalog['Pid.Reading.Uncertain'],25)
for a,b in [('mA','MA'),('mW','MW'),('m³/h','M³/H'),('kW','KW'),('µs','ms')]:
    assert list(map(glyph,a)) != list(map(glyph,b))
for a,b in [('pA','PA'),('Pa','PA'),('Hz','HZ'),('μ','µ'),('−','-')]:
    assert list(map(glyph,a)) == list(map(glyph,b))
for s,n,expected in [('?',1,True),('1234567',7,True),('12345678',7,False),('位置',7,False),('A\nB',7,False),('😀',7,False)]:
    assert fits(s,n)==expected
print(f'PASS: {len(masks)} distinct masks, {len(values)} neutral keys, {len(compact)} bounded captions, {len(phases)*len(states)} composed permissive summaries; documented SI aliases retained')
