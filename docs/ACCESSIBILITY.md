# Accessibility

> Baseline funzionale CRT11 FIX1; audit statico M12G3A–B. Lo stato dei test e le prossime attività sono in [VALIDATION_STATUS.md](VALIDATION_STATUS.md) e [ROADMAP.md](ROADMAP.md); i riferimenti di lotto qui conservano il contesto tecnico storico.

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


M12F4G2C: generated PID help text uses the same neutral feedback/command resources as the visible presentation. ACK remains independent of feedback; explicit host metadata retains precedence. Static template input hints and button names are inventoried in G2E; native UIA remains to be acquired.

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

M13B2: CommandConfirmButton generates group metadata and action-specific names with the host title, keeps the three actions distinct and avoids default window submission. Enter/Space require a matching key release; Escape cancels. Keyboard focus can move within the group; loss of group focus cancels. Native automation and screen-reader review still required in C1/C2. [B2](M13B2_COMMAND_CONFIRM_BUTTON.md).

M13C1: la demo presenta READY, BLOCKED e UNAVAILABLE con titoli distinti, più azioni host esplicitamente denominate. Il test riusa la demo e verifica metadata distinti e precedenza locale. La verifica UI Automation e screen reader reale resta al gate C2: distinguere ARM/EXECUTE/CANCEL, confermare che Tab/Escape, focus esterno, revoca host e timeout non inviino richieste, non affidarsi al solo colore.

M14B2: KeySwitch group focus provides adjacent arrow requests (Left/Up previous, Right/Down next, matching release, no repeat/wrap/skip); REMOVE KEY is separately focusable and uses Enter/Space or native button activation. Escape and external focus loss invalidate gestures. Group metadata includes observed label and diagnostic; removal has distinct generated name. Host metadata takes precedence. No actuation on Tab or wheel. Native UIA/touch and focus cue review pending C1/C2. [M14](M14A1_KEY_SWITCH.md).

M14C1: three real demo instances with distinct titles, independent host observation and explicit host APPLY/REJECT actions. The integration test checks the group name, observed-state help text, separate removal action and host override precedence. Native UIA/screen-reader, touch, tab navigation, keyboard gestures, focus cues and contrast at actual DPI remain manual acceptance tasks. [Demo and gate](M14A1_KEY_SWITCH.md#i--m14c1-integrazione-live-mvvm-e-cattura).

M15B2: `StackLight` is passive and non-focusable; `StatusSummary` and generated automation help text enumerate label, optical state and quality in host order, even when `ShowLegend=false`. Local metadata overrides retain priority. Optical phase does not change accessible text or announce a live-region event. `IsEnabled` does not change the observation. M15C1 adds independent text summaries in the demo (including the hidden-legend example) and headless metadata regressions; native UIA/screen-reader review and live contrast remain open. [Contract](M15A1_STACK_LIGHT.md).

M16B2: `EquipmentIndicator` is passive/non-focusable and publishes the independent state and speed summary even with `ShowSpeed=false`, while hidden, detached or without the default face. Generated name/help uses M12F3 fallback priority; local host overrides win. No automatic live region or animation. Native UIA/screen-reader and actual DPI review remain open; state, raw/effective quality and missing speed/zero/overflow must be distinguishable.

## CrtTerminal (CRT10)

AccessibleText espone il viewport 80×30 con spazi e newline, anche off/detached, indipendente da Blink e cursore. Nome/HelpText generati tramite IndustrialAutomationMetadata, override host rispettati. Input opt-in e solo richieste, disabilitato in cronologia/in coda; Focusable da solo non autorizza. ReduceMotion evita animazioni; default nessun blink. Nessuna live region automatica o annuncio per ogni carattere. CRT11 aggiunge la demo e il consumer, ma verifica nativa Windows, leggibilità DPI e screen reader ancora aperte; non dichiarato supporto TextPattern.

### M12F4G2B

PermissivePanel conserva il testo completo dei conteggi e le descrizioni delle osservazioni anche quando filtrate. InterlockIndicator conserva stato, conteggio e motivo come canali distinti; nessun testo host è interpretato come autorizzazione. Le descrizioni tecniche per riga dei metadata restano da inventariare in F4G2E; nessun nuovo collaudo UIA.

## M12G3A — inventario e contratti di accessibilità

Il registro [M12G3_ACCESSIBILITY_INVENTORY.tsv](M12G3_ACCESSIBILITY_INVENTORY.tsv)
classifica 81 tipi visuali (48 superfici del catalogo, 33 tipi di supporto)
con riferimenti lessicali a sorgenti parziali, base, metadata, input e tema
Industrial90. È rigenerabile con `python -B tests/reference/check-accessibility-inventory.py --write` dopo revisione intenzionale. La modalità ordinaria confronta il registro e richiede una classificazione esplicita dei nuovi tipi riconosciuti. Non è un'analisi semantica, un albero UIA effettivo o una certificazione.

| Ruolo di revisione | Tipi | Contratto |
|---|---:|---|
| Passivi | 24 | Lettura/indicazione, nessun nuovo comando o focus stop |
| Operatore | 12 | Input solo attraverso autorizzazioni e contratto esistente |
| Misti | 2 | CounterDisplay e PidFaceplate: root non focusabile, azioni figlie indipendenti |
| Ispezione | 1 | IndustrialDiagram: navigazione distinta da editing |
| Opt-in | 2 | StateTimeline e AnalysisChart richiedono l’attivazione della navigazione |
| Focus condizionale | 1 | CrtTerminal riceve il focus con input abilitato oppure con storico disponibile e ScrollbackEnabled attivo. Il focus da solo non autorizza richieste all’host. |
| Contenitori | 6 | Non assimilare i figli host a controlli passivi |
| Supporto | 33 | Basi, face, dial e decorator: verificare esposizione effettiva, non aggiungere focus indiscriminato |

### Rilievi e priorità

- **Identità:** l'ID generato F3 dipende dal nome normalizzato; titoli ripetuti o tradotti possono collidere/cambiare. Conservare il contratto, assegnare ID locali persistenti ai controlli host. Nessuna numerazione globale; Name/HelpText e ID espliciti rimangono indipendenti. Stili di pari priorità seguono Avalonia, non promettere precedenza assoluta.
- **Percorsi distinti:** LedMatrixDisplay e LedMarqueeDisplay usano il binding di tema al testo integrale; SevenSegmentDisplay usa AccessibleReadout. GaugeBase e TimeSeriesControlBase forniscono metadata ereditati. Non scambiare l'assenza di una chiamata diretta per assenza di metadata.
- **Metadata da verificare:** IndustrialLamp, SafetyPlacard ed EngravedLabel non hanno un helper esplicito o setter AutomationProperties nel tema del tipo. I contenitori (incluso BoltedDataPlate) possono esporre figli o testo nativo. Verificare UIA prima di decidere aggiunte, evitare duplicazione delle letture. Nessuna conclusione di inaccessibilità da sola scansione.
- **Azioni figlie:** ThumbwheelSwitch.MakeButton assegna Name localmente. PID usa Name locali nel template per gli editor. CommandConfirmFace e KeySwitchFace usano metadata dedicati alle azioni. La precedenza F3 sul root non garantisce override di stile su nomi locali dei figli; verificare personalizzazione tramite template e ordine Tab. Nessuna modifica alle azioni o alle stringhe in questo lotto.
- **Annunci:** BacklitAlarmIndicator pubblica LiveSetting Assertive per NewAlarm/ReturnedUnacknowledged, altrimenti Polite. AlarmAnnunciator legacy genera testo ma non imposta LiveSetting. Metadata non dimostra l'effettivo evento UIA o annuncio vocale. Non introdurre nuovi annunci.
- **Grafici/CRT:** mantenere alternative testuali host per dati e cursor inspection. Focusable non implica autorizzazione, TextPattern o accessibilità dei singoli campioni/celle.

### Gate G3A e checklist manuale

13 casi Headless predisposti (8 root passive/miste con metadata, 3 opt-in con ID host, 2 override dei binding di tema). Il gate generale include anche il controllo Python del registro. Nessun nuovo codice produttivo o launcher. CLR e UIA nativa non eseguiti.

| Prova desktop | Criterio di accettazione | Stato |
|---|---|---|
| UIA Inspect / Narrator / NVDA | Nome, HelpText, ruolo e pattern reali; ID host univoci e stabili dopo cambio titolo | OPEN |
| Tab / Shift+Tab | Ordine prevedibile, indicatori passivi esclusi, azioni figlie PID/counter/confirm/key/thumbwheel raggiungibili quando consentite | OPEN |
| Focus e input | Nessun comando per solo focus o lettura; Enter/Space/Escape secondo contratto, interlock e perdita focus senza conferme tardive | OPEN |
| Metadata dinamici | Testo completo di matrix/marquee/segmenti/CRT e qualità/feedback aggiornati, override locali conservati | OPEN |
| Annunci allarmi | Distinguere nuovo, rientrato non riconosciuto, ACK e clear; verificare eventi reali, nessuna deduzione dal colore o fase ottica | OPEN |
| Host stretto / DPI | Adorner visibile, testo leggibile, azioni non tagliate; recuperare catture F4G3B in G3B | OPEN |

G3B ha completato il riesame statico e predisposto i criteri di revisione live; G3C consolida il gate e gli aperti. C1/B7/F5 runtime/G1/G2 restano differiti. Non certificare l'accessibilità senza prove effettive.


## M12G3B — Focus, leggibilità e host vincolati

Riesame statico del tema approvato, nessuna modifica a sorgenti produttivi, demo, font o immagini. Il riferimento `tests/reference/check-industrial90-focus-layout.py`, incluso nel gate generale, legge tutte le 48 dichiarazioni `ControlTheme` (anche temi con chiave diversa e identico TargetType): 35 minimi di larghezza e 32 di altezza espliciti, 12 riferimenti diretti all'adorner condiviso (11 controlli operatore e il tema dei pulsanti di posizione). Ereditarietà, stili condizionali, valori locali, dimensioni dei contenitori e temi nativi possono modificare i valori effettivi. Non equiparare le dichiarazioni al numero dei focus stop.

Il bordo `Industrial90.FocusAdorner` ha colore `#F1F1DF`, spessore 2 DIP, margine -3 DIP, raggio 4 DIP ed è escluso dall'hit testing. Il margine esterno può entrare in conflitto con clipping o controlli adiacenti. IndustrialDiagram usa un bordo interno a 2 DIP dal limite, `#F2DC8B` su canvas `#101820` (13,110:1 teorico). KeySwitch non dichiara l'adorner condiviso nella propria root: verificare il focus effettivo di root e rimozione chiave, senza inferire assenza del focus nativo. Verificare anche i tre strumenti opt-in e i figli PID, counter, confirm e thumbwheel (vedi G3A).

| Superficie candidata accanto al bordo | Contrasto teorico del focus | Revisione |
|---|---:|---|
| PanelDark | 12,295:1 | OPEN live |
| Panel | 7,849:1 | OPEN live |
| PanelLight | 4,527:1 | OPEN live |
| Recess | 16,194:1 | OPEN live |
| EdgeLight | 2,409:1 | Candidato, verificare fondo effettivo |
| LabelAluminum | 1,984:1 | Candidato, verificare fondo effettivo |

Il riferimento 3:1 è uno screening di contrasto non testuale su colori opachi, distinto dal 4,5:1 usato per il testo in [F4G3B](M12F4G_TEXT_INVENTORY.md#g3b--contrasto-layout-e-dpi). Non è un verdetto sul focus realmente renderizzato. Nessun cambiamento cromatico automatico.

| Esempi di minimi diretti del tema | Valore DIP | Prova live |
|---|---|---|
| InterlockIndicator | 518 × 160 | Host stretto, motivazione lunga, scroll raggiungibile |
| PermissivePanel | 460 × 238 | Filtri, righe e riepiloghi leggibili |
| SelectorSwitch | 456 × 308 | Tutte le posizioni e focus |
| RadialGauge | 282 × 362 | Scala e finestre leggibili |
| KeySwitch / KeySwitchFace | 340 × 300 | Rotazione, rimozione chiave, focus |
| Industrial90.SwitchPositionButton | 62 × 32 | Focus, hit target e spazi adiacenti |

I minimi della finestra demo (1180 × 760 DIP) non sono i minimi effettivi dei singoli host. Non comprimere i controlli sotto i minimi approvati per fare entrare ogni elemento nella viewport: scroll intenzionale è accettabile se raggiungibile; un'azione inaccessibile è da riesaminare. Nessuna soglia di dimensione tattile universale viene imposta al tema desktop.

### Evidenze e procedura manuale

Riutilizzare le 35 pagine × 6 configurazioni F4G3B, 210 righe di `industrial90-audit/review.tsv` e 414 PNG attesi (viewport + contenuti scrollabili). La cattura usa `ShowActivated=false` e posizione fuori schermo: non documenta focus da tastiera o sequenze di input. I nuovi campi `focus_visibility_live`, `action_reachability_live`, `host_narrow_live`, `state_without_color` sono OPEN; `live_evidence` è vuoto. Compilare una copia del registro, senza modificare il manifest del run originale. Per PASS registrare prova effettiva, identificativo controllo, azione, dimensione host effettiva e scala reale, riferimento a PNG/log live e revisore. Usare N/A solo con motivo per criterio; difetti aperti con riproduzione, non promozione automatica. Non usare il PNG offscreen per assegnare PASS ai criteri live.

| Pagine demo (ID dell'acquisizione) | Prove prioritarie, tutte OPEN |
|---|---|
| 01 DIAGRAM; 12 CRT terminal; 29–30 State timeline/Signal analysis | Focus interno o opt-in; zoom/scroll, input disabilitato, cambio monitor |
| 04 Lamps & buttons; 08 Counters; 13 PID faceplates | Tab su azioni abilitate, testo/stato indipendenti dalla lampada, focus figli |
| 19–24 Sliders & knob, Slider feedback, Operator commit, Switches & interlocks, Maintained switches, Thumbwheels | Tab/Shift+Tab, adorner non tagliato, scroll su host stretto, preview distinta dal feedback |
| 05 Signal towers; 09 Bit fields; 10 Permissives; 11 Equipment; 16–18 Tanks/Valves/Level meters; 31–32 Alarm sequence/Annunciators | Stato, qualità, ACK, bypass e indisponibilità non affidati solo al colore; nessun nuovo focus stop passivo |
| Tutte le altre pagine | Leggibilità, gerarchia, clipping, glifi e parità; motivare N/A per azioni non presenti |

Su Windows attivare realmente la finestra, usare Tab/Shift+Tab e percorsi da tastiera documentati in G3A, verificare 100/150/200% e passaggio tra monitor. Ripetere con host stretto, contenuto lungo, stati non disponibili e interlock; confrontare con gli screenshot storici solo come riferimento estetico, non come prova corrente. Nessun collaudo UIA, focus live, acquisizione DPI o approvazione visiva eseguito qui. La fase G3C consolida questi aperti senza dichiarare accettato M12G.

## M12G3C — consolidamento e accettazione differita

Il [registro manuale M12G](M12G_INTERACTION_REVIEW.tsv) unifica 18 gruppi di scenari (sei per G1, G2, G3). Il gate generale genera `interaction-review/review.tsv`, con tutti gli stati OPEN, hash del manifest e delle due assembly Release, campi per comportamento effettivo, evidenza, ambiente, scala monitor, dimensione host, revisore e data. Compilare una copia; preservare l'archivio originale. Ripetere tutte le varianti applicabili e riferire i risultati per variante; PASS solo con evidenza effettiva, N/A solo motivato, FAIL con riproduzione. Non chiudere G3 sulla sola base del gate automatico. Il registro per scenario integra (non sostituisce) `industrial90-audit/review.tsv` con 210 righe per pagina/configurazione. Casi automatici G: 34 sinottico, 38 incrementi, 8 lifecycle, 13 accessibilità, tutti predisposti e ancora da eseguire. Proseguire H1B con debito esplicito; riesame manuale e accettazione in H3, release H4 separata.
