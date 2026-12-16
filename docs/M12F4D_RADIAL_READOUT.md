# M12F4D — RadialGauge, sola lettura esterna

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


**14/12/2026 — implementazione proposta, collaudi differiti su richiesta dell’utente.** Baseline M12F4C R4 verificata; non costituisce approvazione della grafica R3/R4 o F4D. Stato ed esiti nel [registro canonico](VALIDATION_STATUS.md).

## Contratto

La posizione del readout nel template precedente è governata dalla combinazione `StartAngle=-135` e `SweepAngle=270`: in questo caso il margine negativo di 64 DIP colloca valore e stato nel quadrante. Si preservano entrambi i TextBlock, le rispettive tipografie, colori, allineamenti, margine e MinHeight 272 DIP. La finestra elettronica esterna è nascosta. In tutte le altre combinazioni il readout è esterno: i due TextBlock sono nascosti e compare la finestra elettronica. Il passaggio avviene anche cambiando gli angoli a runtime, senza sostituire il RadialGaugeDial o alterare il valore. Nessuna decisione dipende dal titolo o dalla demo.

| Componente | Rappresentazione proposta | Invariante |
|---|---|---|
| Quadrante | Dial analogico 210 × 210 DIP | Renderer, binding, scala, lancetta, tacche e bande originali |
| Lettura interna | Tipografia originale | Margine, unità e stato originali |
| Lettura esterna | Finestra 210 DIP, sette segmenti 24 DIP, unità interna | FormattedValue e StatusBrush originali |
| Stato esterno | Matrice 5×7 alta 12 DIP, 12 celle riservate | Stesso enum e colore di processo |

La finestra ha padding 5 DIP orizzontale, 3 DIP verticale, bordo 1 DIP, 4 DIP fra le righe e il medesimo distacco dal quadrante (StackPanel Spacing=5) della baseline. La sola configurazione esterna ha MinHeight 294 DIP (prima 272), scelta necessaria per ospitare entrambe le righe senza sovrapposizioni; verifica richiesta anche negli host con vincoli di altezza espliciti. MinWidth 220 DIP invariata. Le misure sono DIP, non pixel. Proporzioni e leggibilità, soprattutto con otto decimali e unità lunghe, restano da approvare.

Riusa [contratto F4C](M12F4C_GAUGE_COMPARISON.md) per capacità riservata, unità nel frame, segno, disponibilità (`----`), input invalido (`Err`), overflow (`OF`) e matrice di stato. Nessuna nuova API, nessuna modifica al modello, al renderer RadialGaugeDial, ai metadata host, a IndustrialDiagram o ad altri template produttivi. I due readout sono presenti nel template per consentire il cambio dinamico, ma uno solo è visibile. Nessuna modifica alle geometrie del renderer a segmenti; il ramo già riservato ai gauge è esteso al RadialGauge.

## Collaudo differito

Da estrazione nuova in ambiente .NET 10:

```powershell
.\scripts\validate-m12f4d.cmd
.\scripts\capture-m12f4c.cmd
.\scripts\capture-m12f4d.cmd
```

Il launcher F4D comprende tutte le 19 classi F4C (377 esecuzioni minime), 9 nuovi casi F4D e 33 regressioni precedenti M12A2RadialGaugeBandsTests: 21 classi e minimo 419 esecuzioni. Il minimo cumulativo atteso sale a 1.800. Nove nuovi casi: 4 configurazioni × 2 larghezze (220/300 DIP), inclusi stati, margini, unità effettiva del frame, precisione, recupero disponibilità e stabilità del layout; un caso di cambio angoli a runtime. Il test F4C relativo al quadrante interno verifica ora l'invisibilità della finestra esterna e la visibilità del TextBlock originale, anziché l'assenza del dial a segmenti dall'albero. Il test C2 sul passaggio interno/esterno resta invariato.

Il confronto Classic usa il ControlTheme RadialGauge originale congelato nella sola demo, confrontato con le istanze effettive F4D. Quattro configurazioni: standard interno (-135/270), semicerchio (-90/180), cerchio (0/360), arco ruotato (0/270); 12 scenari F4C identici, larghezza 300 e altezza 294 DIP per entrambi i lati. Risultato previsto 48 PNG (96/144/192 DPI), `captures.csv`, `geometry.csv` (48 righe), `summary.txt`, `README.txt` e `SHA256SUMS.txt` (52 voci; 53 file complessivi) in `artifacts/m12f4d-radial-comparison/<run>/`. F4C conserva export e schema propri. Il report radiale verifica rettangoli del quadrante rispetto a Classic, rettangoli del readout interno rispetto a Classic, visibilità esclusiva, margini, clipping e binding unità. Non verifica parità pixel, glifi o contrasto: confrontare visivamente il riferimento interno e le tre letture esterne. Verificare anche la demo reale a 100/150/200% Windows; il DPI del bitmap non simula il compositor del monitor. Nessun PNG, PASS .NET o approvazione attribuiti all'ambiente di preparazione.

Il 14/12 il successivo pacchetto F4E R1 ha ricevuto conferma di test passati e manuale OK, salvo pulsante; report e catture radiali non ricevuti. Stato corrente nel [registro](VALIDATION_STATUS.md).
