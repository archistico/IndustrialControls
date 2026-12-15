# Accessibility

> Baseline M12F4B R2. Lo stato dei test e le prossime attività sono in [VALIDATION_STATUS.md](VALIDATION_STATUS.md) e [ROADMAP.md](ROADMAP.md); i riferimenti di lotto qui conservano il contesto tecnico storico.

## Metadata

The release candidate supplies:

- accessible names;
- help text containing value or state;
- generated automation IDs based on the control type and label;
- automation-tree visibility;
- assertive live-region metadata for new or returned unacknowledged alarms.

Set `AutomationProperties.AutomationId` to a persistent, unique key for repeated
controls or labels that can change. Local values (including explicit null or empty text) and local bindings take precedence
over generated IDs, names and help text. Generated values use a stable Style-priority
registration in M12F3 instead of being registered again on every change. Ordinary
host styles applied after control construction are covered by the F3 regressions included in the reported R2 pass;
values at equal priority still obey Avalonia ordering. Use local values/bindings when
a deterministic explicit override is required. Clearing an override restores the
latest generated value. IDs derived from repeated labels are not necessarily unique;
no automatic sequence suffix is assigned. See [F3 metadata contract](M12F3_AUTOMATION_METADATA.md). The demo uses distinct keys for each valve example
and for the two cursor directions.

## Keyboard controls

- `IndustrialSlider`: standard slider keyboard behavior;
- `RotaryKnob`: arrow keys, `Home`, `End`; wheel only with focus and a finite nonzero vertical delta, effectively enabled and not interlocked (M12B1); unused/rejected wheel events bubble to the containing scroll surface;
- `SelectorSwitch`: arrow keys, `Home`, `End`;
- `IndustrialToggleSwitch`: standard toggle-button keyboard behavior;
- `IndustrialRockerSwitch`: standard toggle-button keyboard behavior;
- `SpringReturnSwitch`: hold an arrow key for the momentary command; release it to return to center;
- `IlluminatedPushButton`: standard button keyboard behavior. M12B4: use `Title` for non-textual Content; plain string Content remains the fallback before the control-type name. Toggle help text reports mechanical latch independently from process lamp. Local/bound automation metadata retain priority. F4E R3 keeps this contract and scales only the centered cap, with independent visible command availability and optical feedback; verify live keyboard/focus, feedback diagnostics and long captions. See [F4E](M12F4E_PUSHBUTTON_LENS.md).
- `IndustrialDiagram`: arrows select equipment, Enter invokes details, Home
  fits the scene, plus/minus zoom and Escape clears selection. The selected
  element exposes its readout, operational state and alarm acknowledgement in
  automation help text. The diagram draws a visible keyboard-focus border.

## Focus visibility

Interactive Industrial90 controls use the shared `Industrial90.FocusAdorner`.

## Application responsibilities

Applications should:

- provide clear `Title`, `Text`, `SignalName` and `AlarmId` values;
- avoid relying only on color;
- preserve visible state text;
- test with Narrator, NVDA or the platform-equivalent assistive technology;
- verify tab order in the final application layout.


## M9B — SevenSegmentDisplay

M9B exposes `AccessibleReadout`: full formatted value or an
explicit invalid/overflow message with the original Text. The Industrial90
control theme supplies a default automation name and binds HelpText to this
readout. Hosts can supply a specific automation name. Screen-reader and
live-binding verification remain pending. M12F4B: unsupported text is rendered as vector Err, but original Text is retained in AccessibleReadout; blank numeric input reports No data. Dash masks preserve their prior readout. Local host overrides remain supported; see [F4B](M12F4B_SEVEN_SEGMENT.md).

## M9C TankDisplay

Automation name from Title; help text contains numeric readout and explicit
quality/state. Unknown and zero are distinct. Threshold labels and status
text supplement color. Passive control, no operator keyboard command.

## M9D ValveIndicator

Passive non-focusable display by default. Automation name derives from Title; help text describes state, state quality and visible position/position diagnostics. Text and symbol markings supplement color. No automatic live announcements or operator commands.

## M9E LevelMeter

Passive, non-focusable. Automation name comes from Title; help text lists
all channel labels, available formatted values, and scale/quality status.
Missing signals have a textual status and cross mark. Overload is indicated
by both text and color. No live region or operator command.


## M9F IndustrialSwitch

Native position and guard buttons with keyboard focus; shared focus adorner.
Tab and Space/Enter operate each button. With switch itself focused, arrows
step without wrap; Home/End select extremes. Disabled/read-only/interlocked/
guard-closed restrictions are enforced by the command gate. Automation help
contains position, status, guard and visible lamp state; feedback also has
ON/OFF text. Runtime automation and keyboard verification pending.

## M9G ThumbwheelSwitch

Focusable selector and native per-digit buttons named Increase/Decrease digit
N (left-to-right), optional Change sign, APPLY and CANCEL. With selector itself
focused: Left/Right selects, Home/End goes to first/last, Up/Down steps,
0–9 enters a digit, Enter commits, Escape cancels. Tab navigates native buttons
and Space/Enter activates them. No mouse-wheel changes. Focus outline and
selected digit border are distinct; text gives state and local applied value.
Automation help includes actual Value, selector readout and selected digit.
Runtime focus order, screen-reader, inherited disabled and template tests pending.


M9H1–H2 candidate: IndustrialSlider keeps native Slider input and automation,
with SP/PV/status added to accessible metadata. IsReadOnly blocks native input
through effective disabled state; the passive scale is not a separate input.
Screen reader, focus, template and UI automation behavior still require runtime
validation. M9H3 adds opt-in staged pointer/keyboard input and a range automation peer that checks authorization and limits. Keyboard repeat commits on key-up; Escape cancels. The platform automation path and focus/capture behavior require runtime validation.

## M9I3 recorder presentation

Numeric axes and legend supplement trace color; hidden series are omitted.
These are drawn text, not individual accessibility-tree elements. Host retains
responsibility for exposing accessible data alternatives and units. Compact
layouts may omit axis/legend text. Validate actual DPI and contrast in M9J.

## M9J3 — accessibility gate

New metadata tests cover six distinct titles/help/automation IDs, passive
ValveIndicator/LevelMeter and three focusable operator controls. SevenSegment
readout and template metadata retain their previous contract; recorder
requires host-accessible data alternatives. Test UI-21 in M9_VALIDATION.md
for focus order, named native buttons, automation range requests, cancellation,
text alternatives and real screen reader. No accessibility certification
or actual screen-reader result is claimed.

## M9J4A — dot matrix

The Industrial90 base theme binds AutomationProperties.Name to the complete
Text (not the scrolling DisplayText or visually truncated message). Hosts can
override the default name. LedMatrixDial is passive and has no pointer action.
Check actual UIA/Narrator name updates, including marquee, and use an explicit
name where the message alone is insufficient. No automatic live-region alert.
SevenSegmentDisplay retains its independent accessible readout.

## M10A — BitFieldIndicator

Passive nonfocusable, metadata exposes title, bit indices, labels and logical states; each LED uses a fixed index/label and a crossed amber lens for unknown. Logical states are exposed in metadata, not repeated as changing digits below the lamp. No live region. Screen reader/DPI verification pending.

## M10B2 — StateTimeline

Passive, no focus stop. Automation name is Title, help includes channel count/IDs and acquisition window. Quality has pattern and text when space allows; event rail marks multiple events distinctly. Individual intervals are not yet exposed as accessible children; exact inspection and keyboard navigation deferred to B3/B4.

## M10B3 — StateTimeline navigation

Opt-in focus and keyboard navigation. Automation help includes cursor inspection and input instructions. Bind InspectionText and InspectedEvents to accessible host controls for event detail; no per-band automation peer. Runtime keyboard/focus/Narrator verification pending.

## M10B4 — StateTimeline dense view

Blue crosshatch, MIXED labels where they fit and dense title distinguish mixed data from GAP, BAD and UNCERTAIN. Automation help explains the distinction; exact inspection readout and external raw event list remain authoritative. Actual screen-reader and DPI tests pending.

## M10C — PermissivePanel

Passive panel; fixed labels, state words, crossed unknown and barred bypass. Automation Name/HelpText include the entire selected-phase diagnostic set (including filtered observations), raw quality, bypass flag, required/advisory role and description. No control command; scrolling and screen-reader behavior require runtime acceptance.

## M10D — CounterDisplay

Automation Name/HelpText include channel, exact value or diagnostic, unit, quality and request availability. Native reset button is optional and available only for authorized partial requests; keyboard activation must be validated in the runtime. No numeric rendering for unusable data. Color is redundant with explicit text, and the total has no reset control.

## M10E3 — AnalysisChart

Metadata describes channel labels/units, sample count and exact viewport. Navigation opt-in; keyboard Ctrl+Up/Down zoom, Shift+Left/Right pan, Home fit. Quality rail and distinct no-data labels; visual trace inspection via A/B deferred to E4. Actual assistive technology and input tests remain pending.

M10E4: opt-in A/B selection via click/Shift+click, A/B keys, arrows and Escape; textual snapshot and per-channel display text expose exact timestamps, offsets, quality and differences independently of color. Routed input and screen-reader behavior remain to be tested.

## M10F2 — PidFaceplate

Passive and non-focusable; fixed mode labels, explicit status text per signal
and AutomationProperties Name, HelpText and AutomationId. Help includes
formatted PV/SP/OUT, units, status, confirmed mode and location. No reliance
on color alone and no command controls yet. Actual accessibility/DPI test open.


## M10F3 — PidFaceplate requests

Optional native buttons and text entries with explicit names and fixed command labels; target/status words supplement LED color. Parent remains non-focusable; default hides command section. Automation help includes request state and target. M12B6 exposes NOT CONFIRMED as explicit text (amber, not color-only); the demo host controls remain native named buttons. M12B8 SP/OUT accessible names and tooltips specify point or comma as decimal only, no grouping; invalid text has a visible AttemptText diagnostic. Keyboard traversal, disabled controls and actual screen-reader announcement require runtime tests.

## M10F4

Optional child diagnostic controls retain their existing semantic metadata; unique parent titles produce distinct child titles. Neither section enables commands. The history is passive and no overview/cursor interaction is enabled. Actual screen-reader, focus and DPI checks remain open. See M10_VALIDATION.md.

## M10G regression coverage

The current Headless regression suite checks actual keyboard/focus behavior,
slider automation availability, distinct repeated-control IDs and preservation
of host local automation values and bindings. It also checks reactive cursor
notifications without polling. Results are not included in the supplied source
snapshot; real screen-reader, focus visuals and DPI checks remain separate.
See M10_VALIDATION.md (G16–G21).

## M12A6 — Gauge availability

Unavailable gauges expose a dash and Unavailable in generated automation help text, not the retained engineering reading. Transitions into/out of Unavailable refresh metadata immediately; explicit host metadata continues to take precedence. Actual screen-reader and DPI tests remain pending.

M12C6: SafetyPlacard retains separate textual title and message. Its icons are vectors, not emoji; all five header color pairs have theoretical sRGB contrast above 4.5:1. This is not a raster or accessibility certification. Supply a descriptive message and appropriate host metadata; do not rely only on color or icon.

### M12C8 — IndustrialScreen

Generated help text uses DisplayStatusText and actual online/offline state. Host metadata retains precedence. Scanline overlay is non-focusable and ignores hit testing. Toggle ShowScanlines off for unobscured content; verify contrast and DPI on the actual rendering.

### M12F4C — Gauge presentation

Numeric and matrix rendering changes in DigitalGauge, LinearGauge and DeviationGauge (F4C) and the external RadialGauge readout (F4D). Existing host automation overrides and full formatted readout are preserved; visual overflow is not a change to the measured quantity or status. Unit is rendered inside the electronic window with the same status color family; test availability, invalid/overflow, long units and legibility at actual 100/150/200% scaling, especially DeviationGauge top margin and LinearGauge vertical spacing. See [F4C](M12F4C_GAUGE_COMPARISON.md) and [F4D](M12F4D_RADIAL_READOUT.md).

F4F1: TankDisplay and ValveIndicator preserve complete formatted values, status and quality in existing metadata; the two-line electronic presentation does not alter model semantics. Verify reading at minimum dimensions and actual monitor scaling; see [F4F1](M12F4F1_VESSEL_READOUT.md).

F4F2: full formatted values and operator messages remain in existing automation metadata. No changes to input, focus or feedback semantics. Check the two independent SP/PV windows and long messages at actual DPI; see [F4F2](M12F4F2_OPERATOR_READOUT.md).

F4F3: full labels, reasons, source, quality and permissive counts remain in the original automation metadata. Long/unsupported host messages use complete wrapping text rather than lossy matrix conversion. Verify actual contrast and the embedded permissive panel; see [F4F3](M12F4F3_STATUS_READOUT.md).

F4G1: per ReturnedUnacknowledged entrambi gli adattatori allarme aggiungono al metadata assistivo la descrizione del rientro con ACK ancora necessario. La dicitura visiva RETURNED / ACK e le precedenze host rimangono invariate. [Contratto](M12F4G1_READOUT_RESOURCES.md).
