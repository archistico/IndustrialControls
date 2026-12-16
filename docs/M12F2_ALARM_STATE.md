# M12F2 — Regole condivise degli allarmi

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


**Stato corrente 14/12/2026:** PASS riferito tramite il launcher M12F4B R2, che include questo lotto. Verifiche grafiche/prestazionali ancora aperte. Vedi [registro corrente](VALIDATION_STATUS.md). I conteggi e gli esiti di preparazione riportati sotto sono storici.

**Aggiornamento 14/12/2026:** utente: «m12f2 test ok». Esito positivo riferito; log e comando non ricevuti. Il launcher standard comprende F1; la successiva conferma R2 comprende entrambi. Non attribuire un conteggio effettivo né approvazione visiva. I conteggi sottostanti descrivono la consegna originale.

## Baseline e stato

Baseline `IndustrialControls_M12F1_COMPLETO.zip`, SHA-256 `8286708bde13d2d214671b9a249f5b4c760b6ee1bd0ea37429cc61fd93e39a8f`, manifest 454/454 verificato. Gate della baseline utente E5: 1.670/1.670 dichiarati, log/CSV originali non inclusi. Alla consegna F2 il refactoring era implementato, senza modifica funzionale intenzionale; successivamente F1/F2 sono stati confermati nel gruppo mirato R2. Versione 1.2.0-dev.1.

## Architettura e responsabilità

`AlarmStateMachine` è interna e stateless: non possiede timer, proprietà Avalonia, brush, eventi, delegate, stato duplicato o riferimenti a controlli. `ConditionChanged` restituisce None/Latch/Release; `CanAcknowledge`, `CanReset`, `ShouldReleaseReturned` verificano le guardie; `VisualState`, `StateText`, `ShouldFlash` derivano la presentazione.

I due controlli pubblici sono adattatori distinti: ciascuno conserva la memoria nel proprio DirectProperty, il precedente stato della condizione e l’ordine di pubblicazione degli effetti. Non cambiano le assegnazioni di proprietà, `SetCurrentValue`, i refresh e le notifiche; il legacy azzera ACK sul fronte solo se era true, Backlit conserva la propria assegnazione incondizionata. Nessun aggiornamento dello stato di processo dal solo ACK/RESET. `IsEnabled` influenza la presentazione, non introduce nuove restrizioni ai comandi programmatici. Autorizzazione, sicurezza e feedback rimangono responsabilità host.

## Tabella operativa comune

| Condizione | Memoria | ACK | Stato visuale (enabled) | Flash |
|---|---|---|---|---|
| Inattiva | No | Qualsiasi | Clear | No |
| Attiva | Qualsiasi | No | NewAlarm | Sì |
| Attiva | Qualsiasi | Sì | AcknowledgedActive | No |
| Inattiva | Sì | No | ReturnedUnacknowledged | Sì |
| Inattiva | Sì | Sì | ReadyToReset | No |
| Qualsiasi | Qualsiasi | Qualsiasi (disabled) | Disabled | No |

- Fronte di salita: memoria true e ACK false. Fronte di discesa con latching attivo: memoria e ACK conservati. Con latching disattivo: memoria e ACK false.
- ACK ammesso se attivo o memoria presente e non ancora ACK. RESET ammesso solo se rientrato, memoria presente e ACK. Se il latching viene disabilitato dopo il rientro, l’ACK ancora pendente rimane fino al riconoscimento; se già riconosciuto, memoria e ACK vengono liberati.
- `Activate()` ripetuto su condizione attiva e riconosciuta: legacy riarma ACK, Backlit lo conserva. Mantenere anche questa differenza documentata in M12B3.
- `Clear()`/`ClearCondition()` e `ClearAllConditions()` sono operazioni host/simulazione, non reset operatore. Nessun cambio dei pannelli o dei conteggi. Nessuna nuova priorità, shelving, suppression, first-out, lamp test o schema di lampeggio.

## Aspetto invariato

| Stato/fase | Legacy LampOpacity | Backlit EffectiveOpacity |
|---|---:|---:|
| Clear | 0.16 | 0.18 |
| Disabled | 0.08 | 0.10 |
| NewAlarm / ReturnedUnacknowledged, on | 1 | 1 |
| NewAlarm / ReturnedUnacknowledged, dim | 0.20 | 0.24 |
| AcknowledgedActive | 0.88 | 0.88 |
| ReadyToReset | 0.34 | 0.52 |

Brush, template, contrasto, metadata e registrazione allo scheduler F1 non cambiano. F3 riguarderà metadata; F4 il piano Industrial90 approvato. Non uniformare l’ottica in F2.

## Verifiche

- 12 casi nuovi `M12F2SharedAlarmStateTests`: 3 tabelle pure (tutte le 16 configurazioni enabled/active/memory/ACK, 8 configurazioni fronte/latching, 8 guardie ACK, 8 RESET, 16 guardie release), 4 sequenze di rientro/ACK, 2 sequenze di cambio latching dopo il rientro, 1 Disabled, 1 Activate ripetuto, 1 opacità.
- `scripts\validate-m12f2.cmd` include 175 esecuzioni F1 + 39 ulteriori regressioni storiche (A0, M8FunctionalSafety, PresentationRegression, M3) + 12 nuovi casi = 226. Non ripetere anche F1 separatamente se questo launcher passa.
- Tutti i test preesistenti invariati. Totale nuovi casi F1–F2 pendenti: 31. Minimo cumulativo atteso 1.701 (non risultato di test). Verificare anche binding reali A0/B3, parità delle proprietà, fasi e contrasto A3, conteggi pannelli; collaudo visivo e prestazionale ancora aperti.
- Verifiche statiche: confronto con F1, integrità SHA-256 e CRC, validità XML, conteggi dei casi. Non sostituiscono il collaudo .NET/Windows. Nessuna promozione.
