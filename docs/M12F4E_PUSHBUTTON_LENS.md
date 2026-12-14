# M12F4E — IlluminatedPushButton, calotta illuminata

**14/12/2026 — prototipo implementato; collaudo funzionale e approvazione visiva differiti su richiesta dell’utente.** Baseline M12F4D; stato corrente nel [registro](VALIDATION_STATUS.md). Nessuna nuova API o modifica ai comandi.

## Contratto grafico proposto

| Parte | Geometria / resa | Comportamento |
|---|---|---|
| Ghiera | 74 × 74 DIP, gradiente metallico satinato, incasso scuro | Fissa |
| Calotta | 56 × 56 DIP, 75,7% del diametro, materiale colorato e riflesso superiore sfumato | Unica parte mobile |
| Fianco / ombra | Disco scuro dietro la calotta, offset verticale 3 DIP | L’ombra visibile si riduce quando la calotta rientra |
| Targhetta | Contenuto originale e SecondaryCaption, fondo scuro, distacco 6 DIP dalla ghiera | Fissa; legenda leggibile con lampada spenta |
| Stato interlock | Testo originale, opacità e colori M12B4 | Separato dalla luce e dalla posizione |

Il tema interno della calotta riusa una sola istanza IndustrialLamp, con palette, EffectiveOpacity, timer condiviso, LampState e marcatori Fault/Unavailable preesistenti. Il tema autonomo IndustrialLamp è invariato. La calotta è interamente colorata anche spenta; l'illuminazione copre la superficie, senza neon esterno. Il gradiente di rilievo è una proposta estetica, non una modifica alla palette funzionale. MinWidth 132, MinHeight 150 e Padding 12 DIP rimangono i valori originali; l'altezza naturale può aumentare per ghiera, legenda o stato interlock. Gli host che impongono dimensioni troppo piccole devono essere verificati in collaudo. Il contenuto arbitrario rimane ContentPresenter; titoli lunghi richiedono larghezza adeguata, SecondaryCaption e messaggio interlock possono andare a capo.

La parte `PART_ButtonFace` conserva la traslazione M12B4 (1,2 DIP) per pressione o latch, senza somma degli offset. Ghiera e targhetta sono fuori da questa parte. Nessuna corsa transitoria se CanInvoke=false; un latch già presente resta visibile. Lampada, latch e invocazione indipendenti; il cambio modo non cancella IsLatched. IsLampOn non viene scritto dalla pressione. Contratto Click, Command, TryInvoke, focus e metadata host invariato: il sorgente IlluminatedPushButton.cs non cambia. Le finiture e le dimensioni sono proposte da approvare; il contrasto generale resta M12G.

## Validazione differita

`validate-m12f4e.cmd` include 21 classi F4D (419 minimi), 10 nuovi casi F4E e 37 regressioni B4/A1/lifecycle/LED: 26 classi, minimo 466 esecuzioni. Minimo cumulativo atteso 1.810. I 10 nuovi casi verificano quattro combinazioni latch/lampada, tre stati diagnostici, due larghezze con didascalia/interlock e un riferimento alla lampada autonoma. Nessun test precedente eliminato o indebolito.

`capture-m12f4e.cmd` produce 12 PNG (4 tavole × 3 DPI), 12 righe di layout, captures.csv, geometry.csv, summary.txt, README.txt e manifest (16 voci, 17 file totali) in `artifacts/m12f4e-pushbutton-comparison/<run>/`. Classic usa il ControlTheme pre-F4E conservato nella sola demo; i due lati hanno lo stesso stato e le stesse dimensioni 240 × 210 DIP. Gli scenari includono START/STOP/ENABLE/REMOTE, luce/aggancio indipendenti, interlock, disabilitazione, guasto, indisponibilità e RUN / PAUSE. Il report osserva distacco ghiera/targhetta, contenimento, offset e opacità del livello luminoso; non certifica parità pixel, contrasto o approvazione grafica. Pressione momentanea, rilascio, tastiera, focus, blink, blocco e caption lunghe devono essere verificati nella demo live a 100/150/200% Windows; il raster DPI non equivale al RenderScaling. Gli screenshot storici sono immutati.

Recuperare anche `capture-m12f4c.cmd` e `capture-m12f4d.cmd`. SDK assente nell'ambiente di preparazione, nessun PASS .NET né PNG nuovo dichiarato. Proseguire per lotti circoscritti secondo la richiesta di rinvio delle validazioni; prima del consolidamento recuperare tutti i collaudi e l’approvazione esplicita, senza promozione di release.
