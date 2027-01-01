# M12F4F3 — Selezione, interlock, qualità e permissivi

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


**15/12/2026 — R5, revisione utente 7×9 approvata graficamente.** Il codice ricevuto sostituisce le revisioni R3/R4 dell’assistente; stato corrente nel [registro](VALIDATION_STATUS.md). Le sezioni R2 sotto sono storiche.

## Revisione 7×9

Il [contratto aggiornato](LED_MATRIX_FONT.md) sostituisce le misure R2 riportate sotto.
Gli strumenti in verticale condividono una cornice con griglie a passo di 3,2 DIP.
Il pannello dei permissivi affianca i tre gruppi di conteggi quando ha almeno 1.000 DIP
interni. Nel PID i tre gruppi sono bianchi e sovrapposti, con tutte le condizioni visibili
senza scorrimento interno. BLK indica le condizioni bloccate, UNK quelle sconosciute
e BYP quelle in bypass. `DetailText` e i metadati continuano a riportare le diciture complete.

I serbatoi espongono stato e qualità. Le valvole mostrano stato e diagnostica della posizione
su righe distinte, con i dettagli completi nel tooltip. Le scale radiali a 180° e 360°
mostrano il solo quadrante. I misuratori di livello hanno un numero a sette segmenti e
una riga di stato per canale. I controlli interattivi mantengono i comandi e le legende meccaniche.

Il launcher mirato include 40 classi e almeno 829 esecuzioni. Le istruzioni per generare
le catture per pagina e per strumento sono nel [catalogo demo](DEMO_CATALOG.md).

La resa ricevuta è il riferimento da proteggere. Il renderer usa una sola riga da 30 DIP, passo 3,2 DIP; i testi più larghi della finestra scorrono e non vanno a capo; non reintrodurre il margine da 80 DIP per ogni riga. I display autonomi mantengono 80 DIP minimi. `Font5x7` è coerced a `Font7x9`. Conservare il layout adattivo dei permissivi (`PermissiveDetailPanel`), le abbreviazioni e la disposizione per canale del LevelMeter. Nessuna cache geometrica R3 è stata reintrodotta.

## Contratto grafico storico R2

| Controllo | Intervento | Protezione |
|---|---|---|
| SelectorSwitch | Matrice 16 celle per SelectedLabel, 20 per StatusText; fallback testuale integrale se non rappresentabile | Quadrante, scritte fisse, posizioni, angolo, interlock, gesti e metadata |
| InterlockIndicator | Stato 11 celle, conteggio 18, motivo 18; motivo lungo e conteggio oltre capacità conservati come testo | Lampada, colori, disponibilità e semantica dei conteggi |
| SignalQualityIndicator | Matrice 11 celle su riga autonoma; titolo e sorgente leggibili | Tre ellissi della spia, qualità, palette e sorgente host |
| PermissivePanel | Riepilogo LED esistente preservato, dettaglio in tre righe da 24 celle: OK/BLOCK, UNKNOWN/BYPASS, SHOW | Righe scrollabili, spie, fase, filtro, snapshot, stato e conteggi aggregati |

I testi pubblici e i metadata accessibili non cambiano. La presentazione riserva celle anche quando la parola è breve; il font 5×7 esistente conserva le proprie normalizzazioni (maiuscole, trattino per em dash, glifi tecnici). `StatusReadoutPresentation` verifica lunghezza e glifi prima di mostrare la matrice: una descrizione non rappresentabile, lunga o con caratteri di controllo viene mostrata integralmente come testo a capo, non mascherata con ellissi o punti interrogativi generati. Non si introduce uno scrolling automatico di messaggi operativi. I testi di interlock lunghi restano tipografici, così anche motivazioni fornite dall'host rimangono leggibili; verificare l'altezza naturale dei contenitori con vincoli espliciti. La localizzazione completa resta F4G. Nessun controllo pubblico aggiunto, nessuna modifica al font o alla logica di processo.

Il riepilogo PermissivePanel usa ancora SummaryText e SummaryColor direttamente; la stringa DetailText è suddivisa nei cinque campi esistenti, senza ricalcolare i conteggi. Le tre righe mantengono anche il separatore interno a ogni coppia. I conteggi massimi sono limitati dal modello a 256 osservazioni; se un futuro testo non rispetta questo formato/capacità si torna al testo integrale. I singoli stati nelle righe di PermissivePanelDial restano tipografici e le spie conservano la resa precedente; non si aggiungono cifre sotto le lampade. Filtro e fase non autorizzano comandi, il bypass resta una condizione riferita dall'host. `InterlockIndicator` mantiene distinti 0 / 0 esplicitamente disponibile e — / — non disponibile.

## Geometria storica R2

SelectorSwitch resta 260 × 326 DIP minimi; le finestre stanno sotto il dial da 250 × 210. InterlockIndicator conserva larghezza 330 ma altezza minima 188 (prima 150), SignalQualityIndicator 250 × 96 (prima altezza 88). PermissivePanel passa da 240 a 280 DIP minimi in larghezza e ad altezza minima 180 DIP per preservare almeno una riga di osservazioni, summary 44 DIP, dettaglio 3 × 14 DIP più distacchi e cornice. La demo dell'esempio vuoto passa da 145 a 180 DIP. Il PidFaceplate ospita il medesimo PermissivePanel a 220 DIP: verificare anche la sua resa, pur senza modificare direttamente il suo template. Nessuna modifica alle altre dimensioni/template.

## Collaudo storico R2

`validate-m12f4f3.cmd`: 35 classi / 740 minimi F4F2 + M12A4IndicatorAvailabilityTests (14), M10PermissivePanelTests (24), M6TrendAndScreenContractTests (17) + 22 nuovi casi F4F3 = 39 classi / minimo 817 esecuzioni. Minimo cumulativo atteso 1.873 (=1.851+22), non un PASS. Le regressioni coprono font/capacità, selezione, posizione invariata e fallback, quattro qualità, permesso/blocco/zero/assenza, conteggi e filtro, capacità massima dello snapshot e pannello vuoto alle dimensioni minime. Nessun test precedente modificato.

`capture-m12f4f3.cmd`: 16 scenari, quattro famiglie, due tavole ciascuna a 96/144/192 DPI = 24 PNG. Classic pre-F4F3 conservato nella sola demo; identici dati e dimensioni (Selector 280×350, Interlock 350×210, Quality 270×104, Permissive 360×310 DIP). In `artifacts/m12f4f3-status-comparison/<run>/`: captures.csv, geometry.csv (16 righe), summary.txt, README.txt, manifest SHA-256 (28 hash, 29 file totali). Il report registra le finestre e i fallback visibili con bounds relativi allo strumento; segnala elementi fuori dal controllo, non certifica contrasto, pixel o leggibilità. Nella demo live verificare selettore anche via tastiera e rotella se previsto dal contratto, interlock, titoli lunghi, cambi di filtro/fase, PidFaceplate e DPI 100/150/200%. Non sostituire le catture storiche fino al consolidamento.

R1: build Windows riferita riuscita per libreria, benchmark e demo, ma assembly test bloccata da CS0234 alla riga 66 (risoluzione relativa del namespace Avalonia). R2 qualifica `global::Avalonia.Controls.Shapes.Ellipse` nell’asserzione sulle tre ellissi; nessuna modifica a sorgenti produttivi, template, demo, launcher o numero di casi. Rebuild e test da eseguire.

SDK .NET non disponibile nell'ambiente di preparazione: verifiche statiche e di integrità soltanto, nessun nuovo PASS o PNG reale. Prossimo F4F4: solo residui IndustrialKnob, PidFaceplate, BitFieldIndicator, CounterDisplay, LevelMeter; conservare display già dedicati, meccanica e 20 DIP di IndustrialKnob.
