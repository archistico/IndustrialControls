# M10C — PermissivePanel (C1–C3)

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


> Nota di stato HANDOFF R1 (13/12/2026): le indicazioni di gate aperto o test non eseguiti nelle sezioni storiche si riferiscono alla rispettiva consegna. L’utente ha confermato il gate automatico cumulativo M11A5C positivo; non certifica retroattivamente gli ZIP archiviati. Evidenze finali non ricevute. Collaudi manuali e benchmark restano aperti. Vedi [M11_VALIDATION_RECORD.md](M11_VALIDATION_RECORD.md).

Baseline M10B4, identity 1.2.0-dev.1. Source implementation, no runtime acceptance. M9J5 remains open on archived RC2. No dependencies, controller algorithms, PLC communications or command events added.

## C1 — Observation contract

`PermissiveCondition` is an immutable observation with unique case-sensitive Id, fixed Label, Phase (Startup or Running), nullable normalized IsSatisfied, SignalQuality, IsRequired (default true), IsBypassed (host-reported, default false) and optional Description. The host must normalize any raw interlock bit: true means the condition is satisfied, not that a trip is asserted. Do not mix startup conditions and running interlocks in a single aggregate. `PermissiveSnapshot` copies its source, preserves order, validates ID/label and enum values, rejects duplicate IDs and caps a snapshot at 256 observations. Replace Data on the UI thread; it is one input property, not an atomic transaction with the plant. Derived property notifications are separate; no thread safety or automatic stale-data timer is provided.

| Observation | Row state |
|---|---|
| Absent value or quality other than Good (including Uncertain) | Unknown |
| Good, known value and host-reported bypass | Bypassed |
| Good, true, no bypass | Satisfied |
| Good, false, no bypass | Blocked |

Raw bypass and raw observation stay available in the snapshot/reading and in accessibility text even if Unknown takes precedence. Bypass is not an approval and is never counted as a normally satisfied condition. No bypass request, reset, override, start or stop action exists. The panel is not a safety system, cannot authorize operation, and does not infer a trip. A Running panel shows the status of normalized running conditions, not the actual equipment trip state.

Summary uses all required observations for the selected Phase, before filtering: NoRequiredConditions if none; otherwise Blocked > Unknown > Bypassed > Satisfied. Only a nonempty all-Good, all-satisfied, non-bypassed required set yields green. Advisory rows are marked [ADV], not included in required counts. Advisory issues can coexist with a green required-condition summary. Host remains responsible for authorization, interlock logic, safety, observation freshness and actual bypass policy.

## C2 — Industrial90 panel

- `PermissivePanel : TemplatedControl`; `PermissivePanelDial : Control` renders recessed rows, fixed labels, 18-unit round lamps; no changing binary digit below a lamp. Green satisfied, red blocked, yellow crossed unknown, amber barred bypass. Explicit state words distinguish conditions independently of color.
- `LedMatrixDisplay` renders the summary in the existing original 5×7 glyphs; no font change. Green only for Satisfied, amber for Bypassed, red for all other summaries. Text deliberately says CONDITIONS OK rather than an authorization or PLC acknowledgment.
- Full counts remain visible beneath the matrix display; optional long row labels can clip at small widths. Description and raw quality remain in metadata and model. A scroll viewer accommodates more rows within a bounded host height; no virtualization (256 cap). No animation, timers or autonomous evaluation of the plant.

## C3 — Filters, integration and demo

Styled properties: Title (PERMISSIVES), Data (Empty), Phase (Startup), Filter (All). Read-only direct properties: Summary, Rows, SummaryText, SummaryColor, DetailText. Filters All / Attention (non-Satisfied, including advisories) / RequiredOnly affect Rows only. Summary and accessibility help retain the complete selected-phase set, including filtered observations. No commands or operator gestures; demo buttons change the host snapshot/filter only.

Three demo panels in Diagnostics / Permissives (PERMISSIVE DIAGNOSTICS): startup (4/5 required satisfied, one advisory unavailable), running (two satisfied, one reported bypass), no observations. Host-update button cycles startup Blocked → Satisfied → Unknown → Blocked; filter buttons must leave the required summary unchanged. The running panel remains independent. Consumer smoke verifies phase separation and filtering.

```csharp
panel.Data = new PermissiveSnapshot(new PermissiveCondition[]
{
    new("OIL", "OIL PRESSURE", PermissivePhase.Startup, true),
    new("VALVE", "VALVE OPEN", PermissivePhase.Startup, false),
    new("VIB", "VIBRATION LIMIT", PermissivePhase.Running, false, IsBypassed: true)
});
panel.Filter = PermissiveFilter.Attention;
```

## Deferred acceptance

Run `scripts\validate-m9.cmd` on the cumulative development line, verify actual theme compilation and bindings, run consumer after local pack if appropriate (not publish), inspect the three demos at 100/150/200% DPI, scroll a bounded panel with 256 rows, test long labels, compare all filters and all four row states, read automation metadata with assistive technology and verify no command emitted. M9 acceptance separately on RC2. Tests prepared; no .NET or PowerShell available in authoring environment. Next M10D CounterDisplay.

## M12F4G2B — risorse e conteggi strutturati

Il template Industrial90 ricava le tre righe di dettaglio dalla proprietà direct read-only `DetailReading` (`PermissiveDetailReading`: `Summary`, `VisibleCount`, `PhaseCount`), non dal parsing di `DetailText`. Il testo completo resta disponibile per host e fallback. Le tre righe neutre conservano OK/BLK, UNK/BYP e SHOW con capacità 16/16/12 celle, spazi ridotti soltanto quando necessario; conteggi 0–256 senza troncamento. Fase e stato aggregato provengono dal modello; la risorsa neutra inglese conserva le 10 combinazioni di riepilogo (massimo 22 celle). Le etichette delle righe, ADV e assenza di righe sono risorse, mentre ID, Label e Description host non vengono tradotti. Filtro, precedenza dei dati non utilizzabili sul bypass, aggregazione e layout standalone/embedded invariati.

InterlockIndicator usa risorse distinte per stato, conteggio mancante e motivi generati; il motivo host resta letterale quando interlocked. Zero esplicitamente disponibile non equivale a dato assente, contatori incoerenti o disponibilità falsa. Il fallback testo già esistente preserva diciture non rappresentabili. Nessun satellite o cambio live di cultura introdotto. Le descrizioni tecniche per riga dei metadata (nomi enum, qualità, required/advisory e bypass) e i titoli predefiniti restano nel perimetro F4G2E.

12 regressioni predisposte nel gate generale (80 classi / 1.744 mirati e 2.648 cumulativi attesi). Nessun nuovo PASS .NET o visivo. C1 e B da collaudare quando possibile, prossimo C (PID).
