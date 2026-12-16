# M10A — BitFieldIndicator (1.2.0-dev.1)

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


> Nota di stato HANDOFF R1 (13/12/2026): le indicazioni di gate aperto o test non eseguiti nelle sezioni storiche si riferiscono alla rispettiva consegna. L’utente ha confermato il gate automatico cumulativo M11A5C positivo; non certifica retroattivamente gli ZIP archiviati. Evidenze finali non ricevute. Collaudi manuali e benchmark restano aperti. Vedi [M11_VALIDATION_RECORD.md](M11_VALIDATION_RECORD.md).

Implemented, not runtime validated. RC2 M9J4A remains the independent M9J5 candidate.
Approved Industrial90 5×7 LED alphabet preserved without any glyph or renderer changes.

## Contract

Passive instrument, no write API or commands. One unsigned `ulong` raw word and an
independent `ulong ValidMask`: each 1 bit of the mask permits display of the corresponding
raw bit. 0 in the mask means unknown, even when the raw bit is 0. Bit zero is the LSB,
bit 63 is the high bit of a 64-bit word. Width 1–64; higher bits are not displayed or
modified. 8/16/32/64 are the standard examples. No implicit interpretation of byte
order or PLC protocol. Inputs are supplied by the UI-thread host; no acquisition service.
Value and mask are separate bindable properties, not an atomic PLC snapshot; the host
must manage coordinated updates if it requires snapshot consistency.

| Styled property | Type | Default / rule |
|---|---|---|
| Title | string | STATUS WORD |
| Value | ulong | 0 |
| ValidMask | ulong | ulong.MaxValue (all valid; set explicitly for untrusted data) |
| BitCount | int | 16; 1–64 |
| Columns | int | 8; 1–64, capped to displayed bits |
| BitOrder | BitFieldOrder | MsbFirst; LsbFirst changes visual order only |
| BitLabels | string | empty; pipe-separated labels from bit 0 upwards; trim, ignore surplus |
| LedColor | LedDisplayColor | Green; existing palette, no automatic alarm semantics |
| ShowHex | bool | true |
| ShowBinary | bool | false |

Read-only observable properties: `Readings` (read-only snapshot of bit index/state/label),
`HexText` (fixed-width hex with ? for each partially invalid nibble), `RawHexText` (exact
raw displayed bits, validity ignored; not a verified measurement), `BinaryText` (always
MSB-first, ? per unknown bit). No rounding, signed conversion or floating-point math.
Example: value 0x9362, mask 0xEFFF => raw 0x9362, displayed 0x?362 and binary
100?001101100010. Partial highest nibble tests only displayed bits. Raw higher bits
remain untouched on width changes. Default mask all valid is intentional for ordinary
registers; for an uninitialized register set ValidMask=0.

```xml
<industrial:BitFieldIndicator Title="PLC STATUS WORD" BitCount="16" Columns="8"
    Value="{Binding RegisterValue}" ValidMask="{Binding RegisterValidMask}"
    BitOrder="MsbFirst" ShowBinary="True" LedColor="Green" />
```

## Industrial90 presentation

Recessed panels, circular solid LED lenses, fixed bit number above and optional
fixed label below. M10A1 user correction: no changing 0/1/? caption below a lamp;
the lens alone indicates its logical state. Unknown: amber crossed lens. The
optional separate register readouts and accessible states retain their exact values. Color configurable for
on state (including red) with no implication of fault; off is dark. Hex readout uses
existing LedMatrixDisplay and original 5×7 glyphs; binary uses monospace text to
improve long register readability. No timer or input. Fixed cell aspect ratio and
uniform scaling; row-major visual order. Choose adequate width/height for 64 bits;
very small sizes can clip labels or truncate the LED display (existing LED layout
contract). No virtualized scrolling or tooltips; long labels may be clipped, but
full labels are included in accessible help text and Readings. Theme replaceable.

## Acceptance

- 1, 4, 5, 8, 16, 32, 63, 64 widths and 64-bit endpoints; no shift aliasing.
- Fully valid zero differs from unknown zero; invalid nibble ?, exact raw hex.
- Labels and binary are independent of visual order; resize never mutates word.
- Verify all six demo cases in Diagnostics / Bit fields, at 100/150/200% DPI, red/green lenses,
  LED hex readout, truncation and contrast. Test screen reader and binding changes.
- New tests M10BitFieldTests and packaged consumer assertions prepared, not run.
- M9 test and release metadata assertions updated only for the new development
  identity; execute historical gate in the frozen RC2 archive. M10 development
  gate retains legacy filename validate-m9.cmd, writes artifacts/m10-validation.

No new dependencies. Next: M10B2 StateTimeline renderer (B1 model prepared). No publication or release promotion.
