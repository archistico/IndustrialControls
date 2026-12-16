"""M12G3B: static focus and minimum-layout reference, not a visual/UIA test.

Read actual XAML declarations without collapsing themes with the same TargetType.
No inferred effective sizes, native focus or clipping claims. Keep manual review
open even if every source check passes.
"""
from pathlib import Path
import xml.etree.ElementTree as ET
import re

ROOT = Path(__file__).resolve().parents[2]
LIB = ROOT / 'src/IndustrialControls.Avalonia'
KEY = '{http://schemas.microsoft.com/winfx/2006/xaml}Key'
FOCUS = '{StaticResource Industrial90.FocusAdorner}'


def tag(e):
    return e.tag.rsplit('}', 1)[-1]


def direct_setters(e):
    return {s.get('Property'): s.get('Value') for s in e if tag(s) == 'Setter'}


def luminance(color):
    assert re.fullmatch(r'#[0-9A-Fa-f]{6}', color), color
    channels = [int(color[i:i+2], 16)/255 for i in (1, 3, 5)]
    return sum(w*(c/12.92 if c <= .04045 else ((c+.055)/1.055)**2.4)
               for c, w in zip(channels, (.2126, .7152, .0722)))


def contrast(a, b):
    lo, hi = sorted((luminance(a), luminance(b)))
    return (hi+.05)/(lo+.05)


theme = ET.parse(LIB / 'Themes/Industrial90.axaml').getroot()
adorner = [e for e in theme.iter() if e.get(KEY) == 'Industrial90.FocusAdorner']
assert len(adorner) == 1 and tag(adorner[0]) == 'FocusAdornerTemplate'
border, = list(adorner[0])
assert tag(border) == 'Border'
# Locked geometry, color and hit testing; intentional redesign needs review.
assert {k: border.get(k) for k in ('Margin','BorderBrush','BorderThickness','CornerRadius','IsHitTestVisible')} == {
    'Margin': '-3', 'BorderBrush': '#F1F1DF', 'BorderThickness': '2', 'CornerRadius': '4', 'IsHitTestVisible': 'False'}
colors = {e.get(KEY).split('.')[-1]: e.text.strip() for e in theme.iter() if tag(e) == 'Color' and e.get(KEY)}
print('Focus contrast on candidate opaque adjacent surfaces (3:1 screening only):')
for name in ('PanelDarkColor', 'PanelColor', 'PanelLightColor', 'RecessColor', 'EdgeLightColor', 'LabelAluminumColor'):
    ratio = contrast(border.get('BorderBrush'), colors[name])
    print(f'{name}\t{colors[name]}\t{ratio:.3f}\t' + ('REVIEW' if ratio < 3 else 'ABOVE_3'))

# ControlTheme keys distinguish named action themes, nested variants and roots.
# Direct setters are not the effective value: BasedOn, styles and local values
# can alter them. Report all declarations, retaining context for duplicates.
themes = [e for e in theme.iter() if tag(e) == 'ControlTheme']
assert all(e.get(KEY) and e.get('TargetType') for e in themes)
shared = [e for e in themes if direct_setters(e).get('FocusAdorner') == FOCUS]
expected_shared = {'IlluminatedPushButton', 'IndustrialSlider', 'IndustrialKnob', 'RotaryKnob', 'SelectorSwitch', 'IndustrialSwitch', 'ThumbwheelSwitch', 'IndustrialToggleSwitch', 'SpringReturnSwitch', 'IndustrialRockerSwitch', 'CommandConfirmButton', 'Button'}
assert len(shared) == len(expected_shared)
assert {e.get('TargetType').removeprefix('controls:') for e in shared} == expected_shared
assert any(e.get(KEY) == 'Industrial90.SwitchPositionButton' for e in shared)
widths, heights = [], []
print('theme_key\ttarget_type\tbased_on\tmin_width_direct\tmin_height_direct\tfocus_adorner_direct\tfocusable_direct')
for e in themes:
    s = direct_setters(e)
    for key, values in [('MinWidth', widths), ('MinHeight', heights)]:
        if key in s:
            value = float(s[key])
            assert 0 <= value < float('inf'), (e.get(KEY), key, value)
            values.append((value, e.get(KEY)))
    print('\t'.join([e.get(KEY), e.get('TargetType'), e.get('BasedOn',''), s.get('MinWidth',''), s.get('MinHeight',''), s.get('FocusAdorner',''), s.get('Focusable','')]))
print('Theme declarations:', len(themes), 'direct shared focus:', len(shared), 'direct widths:', len(widths), 'direct heights:', len(heights))
print('Largest declared minima (DIP):', max(widths), max(heights))
# The diagram uses its own inner focus stroke instead of the shared adorner.
renderer = (LIB / 'Controls/IndustrialDiagram.Rendering.cs').read_text(encoding='utf-8-sig')
assert 'if (IsFocused) context.DrawRectangle(null, SelectedPen, new Rect(Bounds.Size).Deflate(2), 5, 5);' in renderer
canvas = re.search(r'CanvasBrush = Brush\("(#[0-9A-Fa-f]{6})"\)', renderer).group(1)
selection = re.search(r'SelectionBrush = Brush\("(#[0-9A-Fa-f]{6})"\)', renderer).group(1)
print(f'Diagram inner focus: {selection} / {canvas}, {contrast(selection, canvas):.3f}:1 (candidate opaque pair)')
# Existing catalog acquisition remains unchanged, so the extra manual criteria
# must not be presented as automatically captured focus or native keyboard input.
demo = ET.parse(ROOT / 'src/IndustrialControls.Avalonia.Demo/MainWindow.axaml').getroot()
leaves = [e for e in demo.iter() if tag(e) == 'TabItem' and not any(tag(x) == 'TabItem' for x in list(e.iter())[1:])]
scroll = [e for e in leaves if any(tag(c) == 'ScrollViewer' for c in e)]
assert len(leaves) == 35 and len(scroll) == 34
for i, e in enumerate(leaves, 1):
    print(f'page\t{i:02}\t{e.get("Header")}\tOPEN live focus/host review')
print('PASS: static source references; 210 review rows / 414 rest-state PNGs expected; live focus, layout and DPI OPEN.')
