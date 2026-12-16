# M12F4B — Contratto SevenSegmentDisplay senza fallback tipografico

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


**Stato corrente 14/12/2026:** R2 PASS riferito dall’utente dopo il launcher corretto. 34 classi / minimo 556 esecuzioni, log non ricevuto. F4C sbloccato; approvazione grafica e gate cumulativo aperti. Vedi [registro corrente](VALIDATION_STATUS.md). I conteggi e gli esiti di preparazione riportati sotto sono storici.

Baseline M12F4A, manifest 465/465 verificato. Implementazione, non collaudo runtime. Versione 1.2.0-dev.1. Nessuna modifica di firma pubblica. Il cambiamento del rendering arbitrario è intenzionale, previsto dal piano [Industrial90](M12F4_INDUSTRIAL90.md).

## Contratto di rappresentazione

| Text (Unit quando indicata) | Risultato | AccessibleReadout |
|---|---|---|
| `0` | cifra zero | `0` |
| `-12.3 V` (`V`) | meno, cifre, punto, unità | originale |
| `+12.3 V` (`V`, Digits=5, LimitToDigits=true) | cella positiva, cifre, punto, unità | originale |
| `+12.3 V` (`V`, Digits=4, LimitToDigits=true) | OF e unità | Display overflow: +12.3 V |
| `---- V` (`V`, capacità sufficiente) | maschera di trattini, non misura | originale |
| `12.-` | maschera parziale come M12C4 | originale |
| null/vuoto/soli spazi | layer numerico vuoto (Missing); unità solo se suffisso esplicito estratto | No data (testo non vuoto conservato dopo il prefisso) |
| `NaN`, `Infinity`, `-Infinity`, `Err` | Err | Invalid numeric value: testo originale |
| `OF` | OF | Display overflow: OF |
| `STANDBY`, `12,3`, `12 rpm` senza Unit corrispondente | Err | Invalid numeric value: testo originale |

I codici Err/OF sono esatti e case-sensitive; diagnostica prioritaria rispetto alla capacità numerica, anche Digits=1. Non è un parser di input utente: punto invariant, nessuna normalizzazione delle virgole, nessun cambio al formatter Value. Il + esplicito è ammesso solo in posizione iniziale prima di una cifra e non con maschere di trattini. La capacità conta segno e punto, non l'unità; rimane opt-in. Il padding negativo M12C4 e le maschere legacy restano invariati. Nessun nuovo ShowPositiveSign; l'host può impostare Text già formattato (dopo Unit/Digits/altre proprietà che rigenerano Text), non dedurre automaticamente il segno da Value. Le proprietà che rigenerano Text mantengono il comportamento preesistente.

## Geometria e migrazione

Un vero più richiede una barra verticale centrale, non presente nei sette segmenti convenzionali. Cella dedicata con poligono connesso smussato in coordinate 48×84, bounding box x=6..42, y=22..62, spessore da SegmentThickness. Stessa trasformazione, larghezza e slant del meno; una sola geometria illuminata, senza sovrapposizioni di alpha e senza barre inattive di una cifra fittizia. Le sette maschere ordinarie e i punti non cambiano. Cache per spessore e frame per input. La sola unità corrispondente al suffisso usa FormattedText; nessun DrawText del valore.

Per messaggi utilizzare `LedMatrixDisplay Text="STANDBY"`. Il testo originale del SevenSegmentDisplay non viene sostituito: AccessibleReadout espone la diagnosi e l'originale; tema Industrial90 già lega HelpText al readout e non viene modificato. La precedenza degli override host rimane quella Avalonia. Nessuna nuova API, nessuna dipendenza. Il layout resta variabile come M12C4; una finestra di dimensione stabile per i gauge è materia F4C.

## Dipendenze interne preservate

IndustrialKnob (SP e PV) e PidFaceplate (PV/SP/OUT) sovrappongono LedMatrixDial diagnostico a SevenSegmentDial con numero vuoto. Missing senza glifi conserva la trasparenza del layer numerico; non trasformare blank in Err o trattini automatici. CounterDisplay usa ShowSegments/ShowStatus separati. Nessuna modifica ai relativi formatter, ai template o alla distanza 20 DIP di IndustrialKnob. I quadranti esclusi e IndustrialDiagram restano invariati.

## Collaudo

27 nuovi casi (6 positivo/capacità, 6 sintassi positiva invalida, 6 diagnostica, 3 layer vuoto, 1 zero/maschera, 3 geometria, 1 tema/accessibilità, 1 catalogo); due classi M9/C4 aggiornano le aspettative deliberate senza ridurre il numero di test. Consumer NuGet esteso. `scripts\validate-m12f4b.cmd`: 556 esecuzioni attese, incluse F4A/F3/F2/F1 e regressioni dei renderer dipendenti. Minimo cumulativo 1.760 (=1.733+27). L’utente ha confermato i test R2 (include F1–F4B); non sono stati ricevuti log e conteggio effettivo. Il gate cumulativo 1.760 e le misure grafiche restano aperti.

Demo: VECTOR SEVEN-SEGMENT mostra esplicitamente +, blank, sintassi non supportata, NaN, overflow, trattini; STANDBY nel pannello DOT MATRIX ALPHABET. Verificare a 96/144/192 DPI +, −, zero, blank, Err, OF, placeholder, dimming e il layer diagnostico PID/knob; confrontare cifre ordinarie prima/dopo e provare override accessibile. Screenshot storici non sostituiti. Prossimo F4C, confronto DigitalGauge/LinearGauge/DeviationGauge senza estensione agli altri strumenti prima dell'approvazione grafica.

## R1 — Ricompilazione coerente

M12F4B R2 (14/12/2026): il log utente R1 conferma che il controllo delle dichiarazioni e la pulizia Release sono riusciti e la libreria produttiva è stata compilata; i sei precedenti errori CS0117/CS1061 non ricompaiono. Il progetto test si arresta invece su xUnit2031 in M12F4BSevenSegmentTests.cs, riga 31. R2 sostituisce Assert.Single(frame.Glyphs.Where(g => g.PositiveSign)) con Assert.Single(frame.Glyphs, g => g.PositiveSign), mantenendo invariata l’asserzione. Nessuna modifica produttiva, nessuna soppressione dell’analizzatore, nessun caso aggiunto o rimosso. Conservati clean, build --no-incremental, test --no-build e ordine delle 34 classi (556 esecuzioni). Test R1 non avviati; R2 successivamente confermato dall’utente («test passati»). Minimo cumulativo atteso 1.760; F4C sbloccato. La causa esatta dei primi sei errori resta non accertata.
