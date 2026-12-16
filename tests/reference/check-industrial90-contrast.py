"""Static opaque-sRGB contrast reference; not rendered contrast or compliance."""
from pathlib import Path
import re
import xml.etree.ElementTree as ET

ROOT = Path(__file__).resolve().parents[2]
LIB = ROOT / 'src/IndustrialControls.Avalonia'
KEY = '{http://schemas.microsoft.com/winfx/2006/xaml}Key'
colors = {e.attrib[KEY].split('.')[-1]: e.text.strip()
          for e in ET.parse(LIB / 'Themes/Industrial90.axaml').getroot().iter()
          if e.tag.endswith('}Color') and KEY in e.attrib}
state = dict(re.findall(r'Color (\w+) = Color.Parse\("(#[0-9A-Fa-f]{6})"\)',
                        (LIB / 'Controls/Industrial90Palette.cs').read_text(encoding='utf-8-sig')))
assert set(state) == {'Green', 'Yellow', 'Red', 'Magenta', 'UnavailableGray', 'Blue', 'AlarmAmber', 'SignalAmber'}
assert colors['GlassColor'] == '#2A091018'  # translucent: deliberately excluded


def luminance(color):
    assert re.fullmatch(r'#[0-9a-fA-F]{6}', color), color
    channels = [int(color[i:i+2], 16)/255 for i in (1, 3, 5)]
    linear = [c/12.92 if c <= .04045 else ((c+.055)/1.055)**2.4 for c in channels]
    return sum(c*w for c, w in zip(linear, (.2126, .7152, .0722)))


def contrast(a, b):
    lo, hi = sorted((luminance(a), luminance(b)))
    return (hi+.05)/(lo+.05)


assert abs(contrast('#FFFFFF', '#000000') - 21) < 1e-10
assert contrast('#123456', '#123456') == 1
# Fixed pairs observed in templates (or explicitly marked candidate). Do not conflate state lamps with text.
pairs = [
    ('panel-header', 'TextColor', 'PanelDarkColor', 11.244),
    ('panel-subtitle', 'MutedTextColor', 'PanelDarkColor', 6.157),
    ('candidate-panel', 'TextColor', 'PanelColor', 7.179),
    ('candidate-panel-muted', 'MutedTextColor', 'PanelColor', 3.931),
    ('candidate-light', 'TextColor', 'PanelLightColor', 4.140),
    ('candidate-light-muted', 'MutedTextColor', 'PanelLightColor', 2.267),
    ('pushbutton-secondary', 'MutedTextColor', 'LabelBlackColor', 8.161),
    ('candidate-recess', 'TextColor', 'RecessColor', 14.810),
]
print('scenario\tforeground\tbackground\tratio\ttext_screening')
for label, fg, bg, expected in pairs:
    ratio = contrast(colors[fg], colors[bg])
    assert abs(ratio - expected) < .001, (label, ratio, expected)
    print(f'{label}\t{colors[fg]}\t{colors[bg]}\t{ratio:.3f}\t' + ('REVIEW' if ratio < 4.5 else 'ABOVE_4.5'))
for name, value in state.items():
    ratio = contrast(value, colors['RecessColor'])
    print(f'candidate-state-{name}\t{value}\t{colors["RecessColor"]}\t{ratio:.3f}\tNOT_TEXT_VERDICT')
print('PASS: 8 fixed opaque pairs and 8 candidate state pairs; manual review open.')
