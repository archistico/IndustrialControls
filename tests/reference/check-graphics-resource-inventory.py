"""Reproducible lexical F5 inventory. Not a CLR ownership or threading proof.
Run with --write only when intentionally refreshing the reviewed inventory.
"""
from pathlib import Path
import csv
import io
import re
import sys
import xml.etree.ElementTree as ET
from collections import Counter

ROOT = Path(__file__).resolve().parents[2]
LIB = ROOT / 'src/IndustrialControls.Avalonia'
OUT = ROOT / 'docs/M12F5_GRAPHICS_INVENTORY.tsv'
FIELDS = re.compile(r'^\s*(?:(?:public|private|internal|protected)\s+)?static\s+(?:readonly\s+)?(?P<type>[\w.<>,?\[\] ]+?)\s+(?P<name>\w+)\s*(?P<start>=|\{\s*get;\s*\}\s*=)', re.M)
KEY = '{http://schemas.microsoft.com/winfx/2006/xaml}Key'
# Explicit static brush factories reviewed in F5A, not inferred from IBrush.
IMMUTABLE_FACTORIES = {'BitFieldDial.cs', 'IndustrialDiagram.Rendering.cs', 'LevelMeterReadouts.cs', 'AnalysisChart.cs', 'StateTimeline.cs'}

def declarations(source):
    for match in FIELDS.finditer(source):
        # Skip expression-bodied members (=>) and static methods. Include multiline initializers.
        if source[match.end():].startswith('>'):
            continue
        end = source.find(';', match.end())
        if end == -1:
            continue
        yield source.count('\n', 0, match.start('type')) + 1, match['type'].strip(), match['name'], ' '.join(source[match.start():end+1].split())

def classify(file, typ, statement):
    if typ.startswith(('StyledProperty<', 'DirectProperty<', 'AttachedProperty<')):
        if 'new ImmutableSolidColorBrush(' in statement:
            return 'IMMUTABLE_DEFAULT', 'property metadata; shared immutable default', 'host override remains independent'
        if 'new SolidColorBrush(' in statement or 'new LinearGradientBrush(' in statement or 'new RadialGradientBrush(' in statement:
            return 'PUBLIC_MUTABLE_DEFAULT', 'property metadata; shared default reachable by host', 'Color/Opacity/Transform; UI-affine candidate'
        return 'PROPERTY_METADATA', 'Avalonia registration; inspect default separately', 'not itself a graphics object'
    if 'Pen' in typ and 'Property' not in typ:
        return ('IMMUTABLE_GRAPHICS', 'static fixed resource', 'immutable pen; verify nested brush') if 'ImmutablePen' in typ else ('MUTABLE_PEN', 'static renderer resource', 'Brush/Thickness/DashStyle/LineCap/LineJoin; affinity candidate')
    if 'Brush' in typ:
        if 'Immutable' in typ or 'ImmutableSolidColorBrush' in statement or (file in IMMUTABLE_FACTORIES and ('Brush(' in statement or 'BrushOf(' in statement)):
            return 'IMMUTABLE_GRAPHICS', 'static fixed resource', 'immutable brush'
        if 'SolidColorBrush' in statement:
            return ('PUBLIC_MUTABLE_STATUS' if file in {'TankDisplay.cs','ValveIndicator.cs'} else 'MUTABLE_BRUSH'), 'static shared; public status alias' if file in {'TankDisplay.cs','ValveIndicator.cs'} else 'static renderer resource', 'Color/Opacity/Transform; UI-affine candidate'
        return 'BRUSH_REVIEW', 'static shared; concrete type to verify', 'Brush.Parse / factory / alias; do not infer immutability'
    if 'Geometry' in typ:
        return 'MUTABLE_GEOMETRY', 'static renderer shape', 'Transform/geometry state; platform and dispatcher review'
    if any(x in typ for x in ('Bitmap','Image','Drawing','FormattedText')):
        return 'GRAPHICS_REVIEW', 'static graphics candidate', 'lifetime and dispatcher review'
    if 'ConditionalWeakTable' in typ:
        return 'SHARED_INFRASTRUCTURE', 'weak keys; owner metadata or dispatcher', 'lifecycle / callback affinity review'
    if '[]' in typ or any(x in typ for x in ('Dictionary','List<','Cache')):
        return 'SHARED_COLLECTION', 'static reference; inspect writes and escape', 'elements/slots mutable; not necessarily UI-affine'
    if 'Converter' in typ:
        return 'CONVERTER', 'shared converter', 'review state and call sites'
    return 'OTHER_STATIC', 'static value or model; review if resource reachable', 'not classified as graphics'

def render():
    rows = []
    sources = sorted(LIB.rglob('*.cs'), key=lambda p: p.parts)
    for path in sources:
        source = path.read_text(encoding='utf-8-sig')
        lines = source.splitlines()
        for line, typ, name, statement in declarations(source):
            kind, owner, risk = classify(path.name, typ, statement)
            # Lexical same-file hits for first and additional declaration names (not symbol binding).
            names = [name] + re.findall(r',\s*(\w+)\s*=\s*(?![=>])', statement)
            pattern = re.compile(r'\b(?:'+'|'.join(map(re.escape, dict.fromkeys(names)))+r')\b')
            hits = ','.join(str(i) for i, text in enumerate(lines, 1) if i != line and pattern.search(text))
            rows.append((path.relative_to(ROOT).as_posix(), str(line), kind, typ, ','.join(names), owner, risk, hits, statement))
    for path in sorted(LIB.rglob('*.axaml'), key=lambda p: p.parts):
        source = path.read_text(encoding='utf-8-sig')
        # XML validates syntax; line scan identifies keyed entries and inline resource nodes.
        ET.fromstring(source)
        for i, line in enumerate(source.splitlines(),1):
            m = re.search(r'<([\w:.]+)\b[^>]*\bx:Key="([^"]+)"', line)
            if m:
                typ, name = m.groups()
                hits = ','.join(str(j) for j, text in enumerate(source.splitlines(),1) if j != i and name in text)
                rows.append((path.relative_to(ROOT).as_posix(),str(i),'XAML_KEY',typ,name,'theme dictionary / template scope','resource lookup and sharing; runtime type/ownership not proven',hits,line.strip()))
            elif re.search(r'<(?:SolidColorBrush|LinearGradientBrush|RadialGradientBrush|Pen|PathGeometry|StreamGeometry|GeometryDrawing|DrawingImage|Bitmap)\b', line):
                rows.append((path.relative_to(ROOT).as_posix(),str(i),'XAML_INLINE','graphics node','', 'template or resource scope', 'check per-instance materialization', '',line.strip()))
    stream = io.StringIO(newline='')
    writer = csv.writer(stream, delimiter='\t', lineterminator='\n')
    writer.writerow(['file','line','classification','type','names','ownership','mutable_surface_or_risk','same_file_lexical_hits','declaration'])
    writer.writerows(rows)
    return stream.getvalue(), Counter(row[2] for row in rows), len(sources)

# F5C: the reviewed inventory is also a regression guard, not just a snapshot.
# Intentionally mutable XAML resources, per-instance resources and shared
# infrastructure/collections are outside these lexical categories.
FORBIDDEN_STATIC_GRAPHICS = frozenset({
    'PUBLIC_MUTABLE_DEFAULT', 'PUBLIC_MUTABLE_STATUS', 'MUTABLE_BRUSH',
    'MUTABLE_PEN', 'MUTABLE_GEOMETRY', 'BRUSH_REVIEW', 'GRAPHICS_REVIEW',
})


def unexpected_static_graphics(counts):
    return {key: counts[key] for key in sorted(FORBIDDEN_STATIC_GRAPHICS) if counts[key]}


if __name__ == '__main__':
    content, counts, files = render()
    assert unexpected_static_graphics(Counter({'MUTABLE_PEN': 1, 'XAML_KEY': 75})) == {'MUTABLE_PEN': 1}
    assert not unexpected_static_graphics(Counter({'IMMUTABLE_GRAPHICS': 170, 'SHARED_COLLECTION': 3}))
    unexpected = unexpected_static_graphics(counts)
    assert not unexpected, f'F5C static graphics regression: {unexpected}; review ownership before changing this guard'
    if sys.argv[1:] == ['--write']:
        OUT.write_bytes(content.encode('utf-8'))
    else:
        assert not sys.argv[1:], 'Use --write only for an intentional update'
        assert OUT.read_bytes() == content.encode('utf-8'), 'Graphics inventory stale: review and regenerate'
    # Scanner smoke tests do not require vulnerable resources to remain present.
    assert classify('Example.cs', 'StyledProperty<IBrush>', 'new SolidColorBrush(Color.Parse("#123456"))')[0] == 'PUBLIC_MUTABLE_DEFAULT'
    assert classify('Example.cs', 'Geometry', 'Polygon()')[0] == 'MUTABLE_GEOMETRY'
    assert classify('Example.cs', 'IBrush', 'new ImmutableSolidColorBrush(default)')[0] == 'IMMUTABLE_GRAPHICS'
    print('F5C static graphics guard: PASS (lexical scope only)')
    print(f'{files} C# files; {sum(counts.values())} lexical records')
    for key, value in sorted(counts.items()):
        print(f'{key}: {value}')
