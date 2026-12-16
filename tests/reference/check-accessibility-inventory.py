"""M12G3A: reviewed control surface and lexical accessibility evidence.
The TSV is not an automation tree, semantic analyzer or accessibility certification.
"""
import csv
import io
from pathlib import Path
import re
import sys
import xml.etree.ElementTree as ET
from collections import Counter

ROOT = Path(__file__).resolve().parents[2]
LIB = ROOT / 'src/IndustrialControls.Avalonia'
OUT = ROOT / 'docs/M12G3_ACCESSIBILITY_INVENTORY.tsv'
THEME = LIB / 'Themes/Industrial90.axaml'
# Explicit review routing for the public catalog. Mixed groups have interactive
# children even when the root is not focusable. Inspection is not actuation.
GROUPS = {
    'operator': 'IlluminatedPushButton IndustrialSlider IndustrialKnob RotaryKnob SelectorSwitch IndustrialSwitch IndustrialToggleSwitch IndustrialRockerSwitch SpringReturnSwitch ThumbwheelSwitch CommandConfirmButton KeySwitch',
    'mixed': 'PidFaceplate CounterDisplay',
    'inspection': 'IndustrialDiagram',
    'opt-in': 'StateTimeline AnalysisChart CrtTerminal',
    'container': 'IndustrialPanel InstrumentBezel IndustrialScreen AlarmAnnunciatorPanel AlarmIndicatorPanel BoltedDataPlate',
    'passive': 'EngravedLabel IndustrialLamp LedMatrixDisplay LedMarqueeDisplay SevenSegmentDisplay AlarmAnnunciator RadialGauge LinearGauge DigitalGauge DeviationGauge TankDisplay ValveIndicator LevelMeter BitFieldIndicator PermissivePanel InterlockIndicator SignalQualityIndicator BacklitAlarmIndicator SafetyPlacard StackLight EquipmentIndicator TrendChart StripChartRecorder OscilloscopeDisplay',
    'support': 'GaugeBase TimeSeriesControlBase PermissivePanelDial SelectorSwitchDial RotaryKnobDial SafetyPlacardPictogram RadialGaugeDial IndustrialScreenScanlines IndustrialSliderScale RockerSwitchDial LevelMeterDial PidFaceplateBars BitFieldDial TankDial DeviationGaugeDial ValveDial ToggleSwitchDial IndustrialKnobDial CounterDrumDial IndustrialSwitchDial SevenSegmentDial LedMatrixDial CommandConfirmFace KeySwitchDial KeySwitchFace StackLightFace EquipmentFace EquipmentDial EquipmentPilotDial StackLightDial CrtFace PermissiveDetailPanel BezelFrame',
}
ROLES = {name: role for role, names in GROUPS.items() for name in names.split()}
BASES = set('Control TemplatedControl ContentControl Button ToggleButton RangeBase Slider GaugeBase TimeSeriesControlBase LedMatrixDisplay Panel ItemsControl HeaderedContentControl Grid Border Decorator'.split())
DECL = re.compile(r'^\s*(?:public|internal)\s+(?:(?:sealed|abstract|partial)\s+)*class\s+(\w+)\s*:\s*(\w+)\b', re.M)
PART = re.compile(r'^\s*(?:public|internal)\s+(?:(?:sealed|abstract|partial)\s+)*class\s+(\w+)\b', re.M)
PATTERNS = {
    'metadata': re.compile(r'IndustrialAutomationMetadata\.(?:Apply|SetLiveRegion)|AutomationProperties\.'),
    'focus': re.compile(r'\b(?:Focusable|FocusableProperty|IsTabStop|TabIndex|KeyboardNavigation)\b'),
    'input': re.compile(r'\b(?:OnKeyDown|OnKeyUp|OnGotFocus|OnLostFocus|OnCreateAutomationPeer|KeyDown|KeyUp|I(?:RangeValue|Invoke|Toggle)Provider)\b'),
}

def render():
    sources = {p: p.read_text(encoding='utf-8-sig') for p in sorted((LIB/'Controls').rglob('*.cs'), key=lambda p: p.parts)}
    # Any newly declared control in these base families requires a review row.
    discovered = {name for s in sources.values() for name, base in DECL.findall(s) if base in BASES}
    assert discovered == set(ROLES), f'Unreviewed or obsolete types: added={sorted(discovered-set(ROLES))}, absent={sorted(set(ROLES)-discovered)}'
    tree = ET.parse(THEME)
    themes = {e.attrib.get('TargetType', '').removeprefix('controls:'): e for e in tree.iter() if e.tag.endswith('}ControlTheme') and e.attrib.get('TargetType','').startswith('controls:')}
    assert set(themes) <= discovered, set(themes)-discovered
    rows = []
    for name in sorted(ROLES):
        paths = [p for p,s in sources.items() if name in PART.findall(s)]
        refs = {kind: [] for kind in PATTERNS}
        for p in paths:
            for i,line in enumerate(sources[p].splitlines(),1):
                for kind, pattern in PATTERNS.items():
                    if pattern.search(line): refs[kind].append(f'{p.relative_to(ROOT).as_posix()}:{i}')
        # Inheritance is recorded, not silently counted as a direct call site.
        bases = sorted({base for p in paths for n,base in DECL.findall(sources[p]) if n==name})
        theme = themes.get(name)
        theme_tokens = []
        if theme is not None:
            if 'BasedOn' in theme.attrib: theme_tokens.append('BasedOn='+theme.attrib['BasedOn'])
            for node in theme.iter():
                for k,v in node.attrib.items():
                    if 'AutomationProperties.' in k or k in ('Focusable','IsTabStop','TabIndex') or (k=='Property' and ('AutomationProperties.' in v or v in ('Focusable','IsTabStop','TabIndex'))):
                        theme_tokens.append(f'{k}={v}' + (f' -> {node.attrib.get("Value", "")}' if k=='Property' else ''))
        rows.append((name,ROLES[name],','.join(bases),';'.join(p.relative_to(ROOT).as_posix() for p in paths),';'.join(refs['metadata']),';'.join(refs['focus']),';'.join(refs['input']),';'.join(theme_tokens), 'OPEN runtime / native UIA'))
    buf=io.StringIO(newline=''); writer=csv.writer(buf,delimiter='\t',lineterminator='\n')
    writer.writerow(['type','review_role','base','source_files','metadata_refs','focus_refs','input_refs','theme_declarations','acceptance']); writer.writerows(rows)
    return buf.getvalue(),Counter(ROLES.values())

if __name__ == '__main__':
    content,counts=render()
    if sys.argv[1:]==['--write']: OUT.write_bytes(content.encode('utf-8'))
    else:
        assert not sys.argv[1:], 'Use --write only for an intentional review'
        assert OUT.read_bytes()==content.encode('utf-8'), 'Accessibility inventory stale: review and regenerate'
    print('G3A accessibility inventory: PASS (static scope only)', dict(sorted(counts.items())), 'total',sum(counts.values()))
