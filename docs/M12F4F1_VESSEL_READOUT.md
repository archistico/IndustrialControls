# M12F4F1 — TankDisplay e ValveIndicator

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


**14/12/2026 — implementazione proposta; test .NET e grafica da acquisire.** Baseline M12F4E R3; l'utente accetta per ora IlluminatedPushButton e autorizza la prosecuzione. Vedi [registro corrente](VALIDATION_STATUS.md). Non costituisce promozione di release.

## Contratto circoscritto

| Controllo | Finestra elettronica | Invarianti |
|---|---|---|
| TankDisplay | Sette segmenti, unità interna illuminata; matrice di stato 2 × 14 celle | TankDial, livello in altezza (non volume), forme, materiale, FillBrush, scala, soglie opzionali, isteresi, qualità |
| ValveIndicator | Matrice stato discreto 2 × 12; se ShowPosition, sette segmenti con % interna e matrice diagnostica posizione 2 × 12 | ValveDial, simboli, orientamento, tubi, attuatore, stato discreto e posizione analogica indipendenti, mismatch estremi |

I numeri utilizzano direttamente FormattedValue e PositionText esistenti, con capacità riservata `clamp(DecimalPlaces+5,7,13)` e altezza 24 DIP. Il percorso a larghezza fissa è esteso solo alle istanze marcate dei due nuovi owner. Il colore del numerico rimane neutro come prima: non attribuire alla posizione la qualità dello stato discreto. Il colore di stato e il colore del riempimento restano separati. `--` significa misura/posizione assente (non zero); `OF` significa soltanto capacità superata. In TankDisplay la configurazione invalida è riportata nella matrice; la lettura rimane quella resa disponibile dal modello esistente, anche se la configurazione delle soglie è invalida ma il range è valido. Nessun aggiornamento del modello, formato, palette o API pubblica.

La matrice usa i glifi circolari 5×7 esistenti. Due righe di 12 DIP con passo stabile e padding: lo stato e l'eventuale suffisso di qualità dopo ` / ` sono su righe distinte; le frasi lunghe della posizione vengono spezzate tra parole (es. ENDPOINT / MISMATCH). Il testo originale completo resta nelle proprietà e nella metadata host. La capacità copre il vocabolario corrente, non è un algoritmo universale di wrapping/localizzazione. La riga secondaria rimane riservata anche se vuota per evitare reflow. Il test di layout verifica che la matrice non tronchi alle dimensioni minime. L'unità lunga e la leggibilità dei valori ad alta precisione restano da verificare visivamente.

TankDisplay conserva 160 × 205 DIP minimi. ValveIndicator conserva larghezza minima 140 DIP; l'altezza minima è 190 DIP quando ShowPosition=true, altrimenti 145 DIP come prima. Scelta per lasciare spazio al simbolo; verificare contenitori host e verticale. La riga di tre valvole compatte della demo è portata da 175 a 190 DIP per mantenere l'allineamento. Nessun altro template produttivo cambia. Il report di confronto F4E è riallineato alla scala simmetrica 0,656, offset nullo e ombra sempre assente della R3; il tema e i test del pulsante non cambiano.

## Collaudo

```powershell
.\scripts\validate-m12f4f1.cmd
.\scripts\capture-m12f4f1.cmd
```

Launcher: 26 classi F4E (476 minimi) + 108 regressioni Tank/Valve (38 M9Tank, 38 M9Valve, 32 M12C7) + 15 nuovi casi F4F1 = 30 classi / 599 minimi. Minimo cumulativo atteso 1.835 (= 1.820 + 15), non un PASS. Le regressioni verificano righe, numeri/unità, zero, perdita di qualità, overflow, geometria e stabilità del layout, feedback indipendente, posizione nascosta e riattivata. Nessun test precedente eliminato o modificato.

Confronto Classic pre-F4F1 / Industrial90 a dati e dimensioni uguali, con due template originali congelati esclusivamente nella demo. Otto scenari per famiglia, due per tavola; 24 PNG (8 tavole × 3 DPI), 16 righe geometriche, captures.csv, geometry.csv, summary.txt, README.txt e manifest (28 voci, 29 file totali) in `artifacts/m12f4f1-vessel-comparison/<run>/`. Tank 240 × 260 DIP, Valve 220 × 210 DIP; i test includono dimensioni minime. Il report controlla separazione verticale e contenimento; non certifica pixel, contrasto o approvazione visiva. Verificare anche la demo reale a 100/150/200% Windows; le catture storiche restano immutate. SDK assente nell'ambiente di preparazione, nessuna compilazione, esecuzione dei test o cattura nuova attribuita.

Prossimo F4F2: RotaryKnob e IndustrialSlider, mantenere comando e feedback distinti. F4F3 stati, F4F4 residui strumenti, F4F5 stati meccanici/allarmi, F4F6 eventuali letture esterne degli schermi; solo interventi motivati dall'inventario, non redesign globale. F4G consolida e localizza.
