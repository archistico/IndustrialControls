"""M12F4G2E: deterministic lexical inventory, not a C# semantic analyzer.
Run without arguments to check the checked-in inventory; --write after review.
No external dependencies. Source locations are 1-based; comments and technical
literals are retained intentionally so that a heuristic cannot hide candidates.
"""
import argparse
import csv
import io
from pathlib import Path
import re
import xml.etree.ElementTree as ET
from collections import Counter

ROOT = Path(__file__).resolve().parents[2]
LIB = ROOT / 'src/IndustrialControls.Avalonia'
OUTPUT = ROOT / 'docs/M12F4G_TEXT_INVENTORY.tsv'
RESOURCE = LIB / 'Resources/ReadoutStrings.resx'

# These labels are review routing, not a verdict that a line is translatable.
def code_kind(line):
    if re.search(r'\b(?:ReadoutStrings|PidReadoutStrings)\.', line):
        return 'resource-use'
    if 'StatusText == "ONLINE"' in line:
        return 'legacy-language-contract'
    if re.search(r'\b(?:Split|Replace|StartsWith|EndsWith|Contains)\s*\("', line):
        return 'parser-or-technical-review'
    if 'IndustrialAutomationMetadata.Apply' in line or 'AutomationProperties.' in line:
        return 'metadata-review'
    if 'throw ' in line or 'Exception(' in line:
        return 'developer-diagnostic-review'
    if re.search(r'\b(?:Register|RegisterDirect)<|nameof\(', line):
        return 'default-or-identifier-review'
    if re.search(r'\b(?:Label|DrawLabel|DrawText|Band|FormattedText)\s*\(', line):
        return 'rendered-text-review'
    if re.search(r'"PART_|"#[0-9a-fA-F]{6,8}"', line):
        return 'technical-or-mixed-review'
    return 'literal-review'

# Explicit compact resource limits (logical cells, not physical width).
CAPACITY = {'Gauge.': '12', 'Quality.': '11', 'Alarm.': '14', 'Level.': '13',
            'Tank.': '14', 'Valve.': '7', 'ValvePosition.': '12 compact / 20 full',
            'Confirmation.': '11', 'KeySwitch.': '11', 'StackLight.': '11',
            'Equipment.': '11', 'Knob.Diagnostic.': '11', 'Counter.State.': '12 except Numeric',
            'Pid.Reading.': '13; Overflow 8; Uncertain 9', 'Pid.Summary.': '14',
            'Pid.Outcome.': '13', 'Permissive.': 'composed 22 / 16 / 16 / 12'}

def capacity(key):
    if key == 'Alarm.ReturnedDescription' or key == 'Counter.State.Numeric':
        return 'not a compact caption'
    return next((v for k, v in CAPACITY.items() if key.startswith(k)), 'review at consumer')

def inventory():
    rows = []
    for path in sorted(LIB.rglob('*'), key=lambda p: p.parts):
        if not path.is_file() or path.suffix not in {'.cs', '.axaml', '.resx'} or {'bin','obj'} & set(path.relative_to(LIB).parts):
            continue
        rel = path.relative_to(ROOT).as_posix()
        rows.append((rel, 0, 'file-scope', '', ''))
        if path.suffix == '.resx':
            seen = set()
            for node in ET.parse(path).getroot().findall('data'):
                key = node.attrib['name']
                assert key not in seen, f'duplicate resource key: {key}'
                seen.add(key)
                kind = 'neutral-resource' if path == RESOURCE else 'localized-resource'
                rows.append((rel, 0, kind, key, (node.findtext('value') or '') + ' [cells: ' + capacity(key) + ']'))
            continue
        for number, line in enumerate(path.read_text(encoding='utf-8-sig').splitlines(), 1):
            if '"' not in line and not (path.suffix == '.axaml' and 'Value=' in line):
                continue
            if path.suffix == '.cs':
                kind = 'comment-review' if line.lstrip().startswith(('//','/*','*')) else code_kind(line)
            else:
                kind = ('xaml-text-or-binding-review' if re.search(r'\b(?:Text|Content|Title|PlaceholderText|Watermark|AutomationProperties\.(?:Name|HelpText|AutomationId)|ToolTip\.Tip|Value)\s*=', line) else 'xaml-technical-review')
            rows.append((rel, number, kind, '', line.strip()))
    return rows

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--write', action='store_true', help='refresh after semantic review')
    args = parser.parse_args()
    rows = inventory()
    buffer = io.StringIO(newline='')
    writer = csv.writer(buffer, delimiter='\t', lineterminator='\n')
    writer.writerow(('source','line','review_category','resource_key','text_or_source'))
    writer.writerows(rows)
    expected = buffer.getvalue().encode('utf-8')
    if args.write:
        OUTPUT.write_bytes(expected)
    else:
        assert OUTPUT.read_bytes() == expected, 'Localization inventory stale: review changed sources and refresh with --write.'
    counts = Counter(row[2] for row in rows)
    for key, value in sorted(counts.items()):
        print(f'{key}: {value}')
    print(f'PASS: {len(rows)} inventory rows; deterministic snapshot matches source')

if __name__ == '__main__':
    main()
