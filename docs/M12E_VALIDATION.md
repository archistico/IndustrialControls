# M12E5 — Consolidamento OscilloscopeDisplay

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


## Stato

Il 14/12/2026 il comando `scripts\validate-m12e5.cmd` ha restituito codice 0 per la versione 1.2.0-dev.1. **1.670 test superati, 0 falliti, 0 ignorati.** Superati anche i controlli su pacchetto, simboli e consumer. Generate 47 catture del catalogo. Approvazione grafica da C3 e valutazione prestazionale ancora aperte.

Esecuzione locale in `artifacts/m12e5-consolidation/20261214-152335-65883d8f/`, con cache NuGet locale e telemetria Avalonia disattivata. Il file `input-manifest.sha256` identifica i sorgenti prima di questo aggiornamento documentale. Le correzioni hanno riguardato i dati xUnit nullable di M12C7, la cattura di Scope Lab nel README e le penne immutabili di OscilloscopeDisplay per il rendering su thread diversi.

| Gruppo | Casi mirati | Casi prima differiti |
|---|---:|---:|
| A | 112 | 0 |
| B | 166 | 0 |
| C | 152 | 105 |
| D | 75 | 75 |
| E2 | 32 | 32 |
| E3 | 55 | 55 |
| E4 | 32 | 32 |
| E5 | 7 | 7 |
| Totale | 631 | 306 |

Raggiunto il minimo cumulativo di 1.670 test e verificati i minimi delle 30 classi mirate. Le 882 esecuzioni dei launcher precedenti comprendono ripetizioni, non costituiscono un denominatore della suite.

## Gate corrente

Da estrazione pulita M12E5 con SDK .NET 10 e Windows PowerShell, il comando di verifica è

```bat
scripts\validate-m12e5.cmd
```

Il launcher sostituisce C9 sulla baseline corrente; non eseguire separatamente C4–E4. Verifica manifest iniziale/finale, 46 tag univoci più Catalog.png, build Release e suite completa con almeno 1670 PASS, zero falliti/ignorati, minimi per tutte le classi A–E, NuGet/simboli e consumer indipendente (marker M12E5), quindi benchmark. Salva log, hash, PNG e CSV sotto `artifacts/m12e5-consolidation/<run>/`. Non riscrive il catalogo storico. L'eventuale AUTOMATED PASS non equivale ad approvazione visiva o prestazionale. Se fallisce, conservare i log originali e correggere prima di dichiarare il gate superato.

## Matrice manuale E5

Tutte le righe sono **PENDENTI**. Recuperare anche la matrice [C9](M12C_VALIDATION.md) e i pannelli D1–D3.

| ID | Scenario nel pannello Trends & Screens → Scope lab | Accettazione |
|---|---|---|
| E-V01 | Avvio: Single, 25 Hz, 1 kSa/s, 10 ms/div, 50% | Single Hold, 2,5 periodi per finestra, trigger alla quinta divisione, dati raw separati |
| E-V02 | Roll, Apply, Feed 40 | Riempimento parziale, nessuna falsa scala legacy; Feed 600 scorre |
| E-V03 | Auto, DC (prima di Apply), soglia 0, Feed 600 | Free Run, nessun marker sincronizzato |
| E-V04 | Normal, DC e soglia 0, Feed 600 | Attesa, nessuna traccia libera; con seno si ottiene frame sincronizzato |
| E-V05 | Single, Apply, Arm, Feed 600, Feed 600 | Frame stabile, raw avanza; Arm/Disarm espliciti, nuovo frame solo con crossing valido |
| E-V06 | Rising/Falling, soglie −0.4/0/+0.4, pretrigger 0/50/100 | Direzione e marker corretti, senza riscalare la cattura precedente |
| E-V07 | Roll, faults, ampiezza 1.5, Apply e Feed | Gap, Uncertain ambra, Bad interrompe, chevron, no plateau |
| E-V08 | Ridimensionamento, 100/150/200% DPI del monitor | Tracce, griglia, diagnostica e testi leggibili, niente overflow dei bounds |
| E-V09 | Live signals e pannello legacy | No ms/div reale né claim di trigger, stesso comportamento per indice |
| E-V10 | Benchmark e PNG generati | Sei configurazioni acquisizione e 27 raster; verificare tempi/allocazioni e leggibilità; non usare il raster per asserire FPS live |

## Benchmark T24

Vedi [PERFORMANCE.md](PERFORMANCE.md). Registrate 6 misure di acquisizione e 27 di rasterizzazione nei file `benchmark/scope-acquisition.csv` e `benchmark/scope-raster.csv`. `scripts\benchmark-oscilloscope.cmd` può essere usato separatamente se necessario. Per confronto prestazionale ripetere su stesso hardware/runtime/backend; testare software e monitor DPI reali separatamente. Non sono state fissate soglie temporali arbitrarie. Nessun risultato sintetico sostituisce il rendering effettivo.

## Passo successivo (storico alla chiusura E5)

M12F1 clock condiviso è stato successivamente implementato e incluso nel PASS mirato R2; la precedente pianificazione post-M12H è stata superata dalla decisione utente 15/12: soli cinque strumenti M13–M17, poi ripresa M12.

Stato corrente: [registro](VALIDATION_STATUS.md), prossimo [M12F4C](ROADMAP.md).
