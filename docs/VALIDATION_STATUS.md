# Registro corrente di validazione

M12H1B4 FIX1 · 18/12/2026. L’utente riferisce 23 test H1 completati e 17/17 controlli Python superati su B4. Il comando quick si è fermato sull’alias Microsoft Store prima della raccolta. FIX1 condivide la ricerca di Python fra validazione e benchmark. Verifiche locali 17/17 e avvio Python isolato superati. Riprova Windows aperta con `.\scripts\run.cmd h1-charts check` e `.\scripts\run.cmd h1-charts quick`. [Dettagli](PERFORMANCE.md). Nessuna modifica C# o XAML. Minimi attesi 92 classi, 1.981 mirati e 2.885 cumulativi. Prossimo sviluppo L05.

M19A3 R2 · 17/12/2026. Pulsanti compatti da 56 DIP con bordo smussato, tre rilievi e corsa di 3 DIP. Revisione da compilare e verificare visivamente. M12H1B rimane aperto. [Guida](CONTROL_GUIDE.md#illuminatedpushbutton). Otto casi CompactPushButtonTests predisposti, estesi per ghiera, rilievi e corsa. 15/15 script Python superati. Nessun nuovo risultato .NET.

**Alarms2 · 16/12/2026.** Minimi storici M19A3 · 92 classi, 1.964 mirati e 2.868 cumulativi. I 2.850 PASS documentati precedono le ultime modifiche. Verifica statica della copia ricevuta, con 20 digest inizialmente discordanti. Rigenerati gli inventari grafico, testuale e accessibilità dai sorgenti con i generatori inclusi, quindi eseguiti 15/15 controlli Python con esito positivo. Manifest ricostruito. Nessun nuovo esito .NET o visivo. Conservare le modifiche manuali come base di lavoro per H1B.

**16/12/2026 · M12H1B parziale.** Prima delle modifiche H1B il gate CRT11 ha superato 2.844 test, consumer, acquisizioni e benchmark in ambiente locale con dipendenze in cache. Verificati 547 file nell’archivio 20261216-130110-0b2d9c9d. Dopo l’aggiunta di L00/L08 la build Release e i 2.850 test sono passati, zero falliti e zero ignorati. Sei nuovi casi coprono topologia, aggiornamenti, scadenze, conservazione delle prove e chiusura anticipata. Verifica vulnerabilità NuGet indisponibile, statistiche Avalonia escluse nella build locale. Il gate completo precedente resta associato ai suoi binari. [M01–M03](PERFORMANCE.md) diagnostici, accettazione prestazionale e verifiche desktop aperte.

**Baseline funzionale CRT11 FIX1 — sviluppo M12H1A, 16/12/2026.** Il proprietario del progetto, dopo la consegna di `IndustrialControls_CRT11_FIX1_COMPLETO.zip` e la revisione delle ottimizzazioni, conferma: «test passati e validazione visuale ok». Accettazione globale della baseline di sviluppo, automatica riferita e visiva riferita. Non occorre ripeterle per riprendere. Non sono stati comunicati comando, riepilogo numerico, log, CSV o PNG originali del run; non attribuire questa conferma a singoli gate, a tutti i DPI, a UI Automation nativa o alla release.

## Stato operativo e debito residuo

| Verifica | Stato corrente |
|---|---|
| CRT11 FIX1 | **Test PASS e validazione visiva OK riferiti dall’utente**. Renderer matrix raster, CRT e demo preservati. |
| Integrità input C1 | CRT11 FIX1 HANDOFF R1 allegato: CRC valido, radice unica `IndustrialControls-main`, 670/670 SHA-256, 671 file. SHA-256 ZIP effettivamente ricevuto: `587878c48eb6d39fa591eebbbada0b4d5b2eb8a09247d36650d6f184c629629e`. |
| Consolidamento C1 | Diagnostica matrix predisposta nella sola demo, gate e script consolidati (156 file → 13 file operativi/interni; sette oracoli Python trasferiti in tests/reference). Nessuna modifica alla libreria, asserzioni .NET, screenshot o asset. Modificati solo i percorsi degli asset script nel progetto test. Esiti statici sotto; .NET/PowerShell/desktop non disponibili in ambiente di authoring. |
| Suite CRT | 169 casi attesi in 9 classi; `MatrixRenderingTests` aggiunge 6 casi (4 InlineData + 2 Fact), non CRT. |
| Gate cumulativo corrente | Minimo **2.844**; 89 classi mirate / minimo **1.940** (C1: 2.636 / 1.732; B: +12, C: +15, D: +24, G3A: +34, F5B1: +16, F5B2: +14, G1A: +12, G1B: +9, G1C: +13, G2A: +16, G2B: +22, G2C: +8, M12G3A: +13 casi). Conteggi attesi, non misurati. Ultimo totale numerico storico riportato: 1.885/1.885, zero ignorati (R5). |
| M13–M17 gate unificato | `scripts\validate.cmd`: stesso controllo esplicito MatrixRenderingTests, 86 geometrie, 34 PNG M13–M17, 24 misure software CRT, consumer NuGet; aggiunte 72 misure matrix e 24 PNG comparativi attesi; quindici controlli Python, 18 gruppi manuali G1–G3 OPEN e sei configurazioni G3B con 414 PNG e 210 righe di revisione aperta attesi. Non ricevuto il run completo identificabile; acquisire le evidenze al consolidamento, non ripetere i singoli launcher per riprendere. |
| Galleria | 46 tag registrati + Catalog.png (47 PNG) e 8 immagini di famiglia storiche; cinque nuovi pannelli in staging. Importare solo catture reali approvate; poi run registered. Nessun nuovo PNG ricevuto con FIX1. |
| Matrix rendering | Validazione visiva riferita; benchmark predisposto in C1 (72 righe/24 PNG attesi) a 96/120/144/192 DPI offscreen, aggiornamento live, resize, cambio DPI e passaggio fallback ancora da verificare. Nessuna percentuale di accelerazione misurata. |
| CRT performance | Misure locali riportate nel PERFORMANCE.md utente, p95 a 60 righe/s dopo riuso Neutral 0,95 ms, Fast 0,64 ms, Vignette 0,69 ms; CSV originale non allegato. Non ripetere come prerequisito. |
| M15B1 / M15C1 R2 | PASS e visivo OK riferiti il 15/12; FIX1 StackLight immutabile acquisita. Non riaprire i collaudi approvati. Nessun esito numerico separato per B2/avvio desktop. |
| M12 | F4G2A/B/C/D implementati; l’utente non può testare ora e autorizza la prosecuzione. F4G2E inventario statico completato; G3A audit statico e test predisposti, G3B contrasto statico e catture predisposte, G3C consolidamento predisposto (B7 aperto), F5A audit statico completato, F5B1/B2 implementati, F5C consolidamento statico completato, runtime F5 aperto, G1A caratterizzazione statica; G1B implementato, 21 casi Headless predisposti, G1C implementato (34 casi Headless totali), G2A audit statico e 16 casi predisposti, G2B implementato (+22 casi, CLR aperto), G2C predisposto (+8 casi, desktop aperto), M12G3A inventario statico e 13 regressioni predisposte; M12G3B focus/layout statico e criteri live predisposti; M12G3C consolidato staticamente, protocollo H1A definito, prossimo M12H1B; gate B/C/D/G3A/G3B e benchmark C1 differiti. Recuperare regressioni nel prossimo gate cumulativo. F4G3/F5/G/H riguardano anche M13–M17. |
| UIA, live e release | UIA nativa, benchmark live e prove manuali residue non documentati; H4 resta decisione esplicita, versione 1.2.0-dev.1. |

## Verifiche C1 realmente eseguite

- Input: 671 file, 670/670 hash, CRC, corrispondenza esatta dell'insieme dei file e nessun percorso escluso.
- Confronto byte-per-byte con HANDOFF R1: 188/188 file della libreria, 45/46 file preesistenti della demo (modificato solo Program.cs per la diagnostica), 131/132 file del progetto test (modificato solo .csproj per i percorsi degli asset script); tutte le asserzioni e i test C# invariati; 6/6 file dei benchmark preesistenti, 55/55 screenshot, 5/5 evidenze curate e 3/3 integrazioni invariati.
- Controlli statici: 79 classi/minimi uguali alla composizione CRT11 FIX1, 1.732 minimi; tutte le classi presenti nei sorgenti, minimo cumulativo 2.636 preservato. Riferimenti di progetto e percorsi relativi Markdown risolti. Tre soli launcher pubblici, dieci moduli interni non cumulativi; zero launcher temporanei, modalità matrix integrata. Sette oracoli Python trasferiti senza modifiche di contenuto.
- Oracoli Python indipendenti: 7/7 eseguiti con esito positivo (analysis measurement, performance partition, render partition, knob limits/model/step, PID numeric/permission). Non sono collaudi .NET, non sono nuove misure prestazionali e non si sommano ai minimi MTP.

Nessuna nuova misura matrix, nessun esito numerico MTP, nessuna nuova cattura o approvazione visiva. I 1.732 e 2.636 restano minimi attesi; il launcher mirato non sostituisce il gate completo.

## M12F4G2B — verifiche di preparazione

- Input C1: 536 file, 535 hash verificati; nessun nuovo risultato .NET o visivo.
- 12 casi .NET aggiunti (2 Fact, 10 InlineData) e integrati nel gate unificato, non eseguiti. Minimi 1.744/2.648, 80 classi.
- Parità statica delle diciture e verifica indipendente Python dei conteggi compatti 0–256; template modificato solo nei cinque binding della presentazione dei dettagli. Modello permissivi, layout, renderer, demo, screenshot e test precedenti preservati.
- .NET SDK, PowerShell e desktop Avalonia non disponibili. Benchmark C1 e gate M12F4G2B da acquisire in seguito; la conferma FIX1 rimane distinta.

## M12F4G2C — verifiche di preparazione

- Input B: 538 file, 537 hash verificati; CRC e radice unica verificati.
- 42 chiavi neutre PID, 15 regressioni predisposte (13 InlineData e 2 Fact), 81 classi / 1.759 mirati / 2.663 cumulativi attesi. Nessun nuovo PASS .NET.
- Presentazione soltanto: `PidReadoutStrings`, `PidReadoutFrame`, didascalie feedback e richiesta, tentativi e titoli diagnostici. AXAML, dominio PID, parsing, clock, GUID, autorizzazioni e renderer invariati; nessuna modifica API pubblica.
- Verifiche statiche: catalogo RESX senza chiavi duplicate, parità inglese con le diciture precedenti, minima copertura script coerente e oracoli Python preesistenti rieseguiti. Nessun satellite culturale distribuito. Test .NET, visuale e benchmark C1 differiti; prossimo D.

## M12F4G2D — verifiche di preparazione

- Input C: 540 file, 539 hash verificati; CRC e radice unica verificati.
- 70 chiavi neutre aggiunte, 24 casi predisposti (23 InlineData e 1 Fact); 82 classi / 1.783 mirati / 2.687 cumulativi attesi. Nessun nuovo PASS .NET.
- Status da condizioni tipizzate, rimozione parsing READ ONLY nella manopola e PV nello slider produttivo; un nuovo binding e proprietà FeedbackReadout. Adattatore storico conservato per compatibilità e regressioni. Nessuna modifica a geometria, input, autorizzazioni, modelli di dominio, renderer, demo o screenshot.
- 7/7 oracoli Python preesistenti eseguiti. Verifiche statiche del manifest, risorse, gate e tema; SDK .NET / PowerShell non disponibili, compilazione, test reali, visuale e C1 differiti. Prossimo G2E, inventario completo M0–M17; nessun satellite distribuito.

## M12F4G2E — inventario statico

- Input D: 541 file, 540 hash verificati; CRC, radice unica e corrispondenza integrale del manifest verificati.
- [Inventario M0–M17](M12F4G_TEXT_INVENTORY.md): 189 file C#/AXAML/RESX, 216 chiavi neutre, 2.787 righe candidate; classificazione per famiglie e rischi espliciti. Registro lessicale, non prova di completezza semantica.
- 8/8 controlli Python eseguiti (sette oracoli precedenti più controllo snapshot). Nessun nuovo caso .NET; minimi invariati 82 classi / 1.783 mirati / 2.687 cumulativi. Nessuna modifica runtime, demo, benchmark, font, screenshot o script pubblici.
- Nessun nuovo PASS .NET, misura o esito visivo; C1 e B/C/D differiti. G3A verifica glifi/capacità/fallback, G3B catture reali, G3C gate e decisione B7.

## Regole di evidenza

- PASS riferito, PASS con log, verifica statica, conteggi attesi e approvazione visiva sono distinti.
- CRT09 utente è la baseline storica validata da cui discendono CRT10 e CRT11 FIX1. CRT07/08 residui sono opzionali, non prerequisiti; non aggiungerli senza approvazione.
- Il gate completo rimane separato dalla conferma globale del 15/12. Nessuna promozione o pubblicazione.
- Per log, diagnosi, esiti e conteggi dei lotti precedenti consultare [DEVELOPMENT_HISTORY.md](DEVELOPMENT_HISTORY.md) (registro storico trasferito integralmente), oltre ai dossier originali. Per il piano usare [ROADMAP.md](ROADMAP.md), per le prove ancora necessarie [RELEASE_CHECKLIST.md](RELEASE_CHECKLIST.md).


## M12F4G3A — audit glifi e risorse

- Input G2E: 544 file, 543/543 SHA-256, CRC valido. Libreria, demo, benchmark e screenshot invariati.
- Audit statico: 98 maschere distinte, 216 risorse neutre, 110 didascalie vincolate, 10 riepiloghi permissivi composti; alias SI e limiti del fallback nell'[inventario](M12F4G_TEXT_INVENTORY.md#g3a--audit-glifi-capacità-e-fallback).
- 34 nuovi casi .NET predisposti, 83 classi / 1.817 mirati / 2.721 cumulativi attesi. Nove controlli Python eseguiti. Nessun nuovo launcher pubblico.
- SDK/PowerShell non disponibili: compilazione e test .NET non eseguiti; C1, G2B/C/D, G3A e validazione visiva aperti. Prossimo G3B; non dichiarare accettato B7.


## M12F4G3B — contrasto e catture catalogo

- Input G3A: 546 file, 545/545 hash SHA-256 e CRC verificati. Libreria, test .NET, benchmark e screenshot invariati.
- Audit statico: 8 coppie opache di testo, 8 coppie candidate di stato; tre coppie candidate sotto 4,5:1, non difetti renderizzati dimostrati. Vedi [inventario G3B](M12F4G_TEXT_INVENTORY.md#g3b--contrasto-layout-e-dpi). Dieci controlli Python eseguiti con esito positivo.
- Diagnostica demo e gate esistente predisposti: 35 pagine × 2 dimensioni nominali × 3 densità raster, 210 viewport e 204 immagini del contenuto scrollabile attese, TSV di geometria e testo. Nessuna nuova classe .NET: 83 classi / 1.817 mirati / 2.721 cumulativi attesi. Nessun nuovo launcher.
- SDK .NET / PowerShell non disponibili; nessuna compilazione, cattura o misura live eseguita. C1, B/C/D e G3A/G3B restano differiti. Prossimo G3C: consolidamento predisposto, non accettazione B7. Il gate PNG verifica solo l'integrità dei file e il perimetro, non contrasto renderizzato o assenza di clipping.

## M12F4G3C — consolidamento predisposto

- Input G3B: 547 file, 546/546 SHA-256, CRC valido e unica radice. Dieci controlli Python rieseguiti direttamente in ambiente Linux, 10/10 PASS; nessuna esecuzione dei wrapper Windows.
- Gate completo predisposto con reference suite integrata e log per controllo; review.tsv per 210 revisioni aperte, legate alle 414 catture attese. Vedi [criteri B7](M12F4G_TEXT_INVENTORY.md#g3c--consolidamento-e-debito-b7). Nessun nuovo caso .NET; minimi 83 classi / 1.817 mirati / 2.721 cumulativi. Nessuna modifica runtime, demo, test, font, benchmark o screenshot; tre launcher pubblici invariati per nome.
- .NET SDK, PowerShell e desktop Avalonia assenti: nuovi percorsi del gate non eseguiti, nessun nuovo PASS .NET, nessuna misura o acquisizione visiva. C1 e B7 rimangono aperti. Prossimo F5A con audit sistematico M0–M17; H4 resta decisione esplicita.

## M12F5A — audit statico

- Input G3C: 547 file, 546/546 hash verificati, CRC e radice unica. [Inventario](M12F5_GRAPHICS_INVENTORY.md) di 1.045 registrazioni lessicali e priorità F5B; nessun cambiamento runtime, demo, test CLR o asset.
- Undici controlli Python eseguiti direttamente: 11/11 PASS. Nessun nuovo caso CLR, minimi 83 classi / 1.817 mirati / 2.721 cumulativi. Nessuna esecuzione PowerShell, .NET o rendering; C1/B7 ancora aperti. Prossimo F5B, correzioni isolate e regressioni.

## M12F5B1 — risorse immutabili, primo lotto

- Input F5A: 550 file, 549/549 SHA-256, CRC valido e insieme manifest verificato. 13 file produttivi modificati: confronto inverso dei soli tipi/initializer conferma identità del resto del codice; nessun AXAML, font, modello o renderer raster modificato. 47/47 demo, 136/136 file test precedenti, 55/55 screenshot e 6/6 benchmark invariati.
- Eliminato un default pubblico mutabile (TankDisplay.FillBrush) e otto brush di stato mutabili pubblicamente raggiungibili; convertiti i brush/pen fissi di 11 quadranti. API IBrush e override host invariati; tipo concreto default/stato ora immutabile. Inventari TSV rigenerati e dodici controlli Python eseguiti direttamente: 11/11 PASS.
- 16 casi CLR predisposti (13 dati theory e 3 fact headless); 84 classi, 1.833 mirati, 2.737 cumulativi attesi. Nessun nuovo PASS CLR, PowerShell, confronto pixel o allocazioni misurate. B7/C1 aperti. Prossimo F5B2: grafici, geometrie, risorse residue e helper; non cancellare parser con asserzioni esistenti.

## M12F5B2 — grafici, geometrie e helper

- Input F5B1: 551 file, 550/550 SHA-256, CRC valido, radice unica e insieme manifest verificato. 12 file della libreria modificati: 9 file di grafici/facce (inclusi partial), ValveDial, ThemeConverters e DiagramDocument. Nessuna modifica a XAML, API pubbliche, demo, font, screenshot, benchmark o test .NET precedenti. Risorse per serie `SignalTraceSeries` preservate.
- Il registro lessicale corrente contiene 1.040 righe: 170 dichiarazioni immutabili, un default immutabile; zero dichiarazioni MUTABLE_PEN, MUTABLE_BRUSH, MUTABLE_GEOMETRY, PUBLIC_MUTABLE_DEFAULT/STATUS o BRUSH_REVIEW. Le 75 chiavi e i tre nodi grafici XAML restano da valutare per ownership dinamica; non è una prova di immutabilità dell'intero grafo CLR.
- ValveDial: quattro geometrie lazy per istanza, vertici e trasformazioni invariati; costo di prima inizializzazione per dial da misurare. Risorse XAML dinamiche lasciate invariate; `SliderFeedbackNumber` interno senza consumer rimosso, parser/oracoli storici conservati. Corretto solo il messaggio del limite DiagramJson (8.000.000 unità UTF-16, non byte).
- Undici controlli Python eseguiti direttamente: 11/11 PASS. 14 casi CLR predisposti (11 dati theory e 3 fact); 85 classi, 1.847 mirati, 2.751 cumulativi attesi. Nessun nuovo PASS CLR, PowerShell, confronto pixel, misura o verifica reale dei due temi. C1/B7 aperti; prossimo F5C, consolidamento statico e acquisizione delle evidenze quando disponibile Windows.

## M12F5C — consolidamento statico

- Input F5B2: 552 file, 551/551 SHA-256, CRC valido, radice unica e insieme manifest completo. Nessuna modifica a 190 file libreria, 47 demo, 138 file test CLR, 55 screenshot, 6 benchmark o 5 evidenze curate. README visuale conservato byte per byte; 641 destinazioni relative Markdown esistenti (controllo percorso, non anchor).
- 11/11 controlli Python eseguiti direttamente con `-E -B`. Guard F5C: 1.040 registrazioni, zero candidati nelle sette categorie statiche vietate; prova negativa temporanea con una `Pen` statica mutabile respinta sia in modalità ordinaria sia con `--write`, TSV intatto. Probe rimosso. Inventario lessicale, non prova semantica o di dispatcher.
- Gate completo predisposto con verifica dei file non registrati estesa a docs, screenshot e integrations; nessun launcher nuovo. 85 classi / 1.847 mirati / 2.751 cumulativi attesi, invariati. PowerShell, .NET, consumer, parità pixel, isolamento effettivo e allocazioni non eseguiti; criteri residui nell'[inventario F5](M12F5_GRAPHICS_INVENTORY.md#f5c--consolidamento-e-criteri-di-accettazione-residui). C1/B7 aperti. Prossimo M12G1A, caratterizzazione interazione IndustrialDiagram; H4 resta decisione esplicita.

## M12G1A — caratterizzazione dell’interazione

- Input M12F5C: 552 file, radice unica, CRC valido, 551/551 SHA-256 e insieme dei percorsi coincidente. Nessuna modifica produttiva, demo, tema, immagini, benchmark o test preesistenti.
- Audit dei percorsi pointer, wheel, key, model change e lifecycle: difetti M16 confermati per lettura del sorgente, non riprodotti in runtime. [Contratto e piano](PROCESS_DIAGRAM.md#m12g1a--caratterizzazione-e-debito-interazione).
- 12 casi Headless predisposti (7 InlineData, 5 Fact), di cui sei di caratterizzazione legacy: G1B deve aggiornare le aspettative sui difetti, non eliminare i casi. Gate: 86 classi / 1.859 mirati / 2.763 cumulativi attesi. 11/11 controlli Python eseguiti direttamente con `-E -B`. .NET SDK, PowerShell e desktop non disponibili; nessuna nuova esecuzione Headless o prova desktop. C1/B7/F5 runtime aperti. Prossimo G1B.


## M12G1B — correzione dell’interazione

- Implementati scroll ordinario non consumato, Ctrl+rotella verticale con ancora, soglia tap piattaforma con fallback 4 DIP e drag persistente, aggiornamento/invalidation del tooltip su modello e viewport. Due file produttivi e due diciture demo; renderer e API pubblica invariati. 21 casi Headless predisposti (12 precedenti con asserzioni aggiornate + 9), 86 classi / 1.868 mirati / 2.772 cumulativi attesi. 11/11 controlli Python eseguiti direttamente con `-E -B`. .NET, PowerShell, desktop e popup nativo non eseguiti; C1/B7/F5 runtime aperti. Prossimo G1C: selezione, capture, ciclo di vita e DPI.


## M12G1C — ciclo di vita IndustrialDiagram

- Correzioni in IndustrialDiagram.cs e IndustrialDiagram.Input.cs: ownership
  capture, identità nodo, invalidazione contesto, selezione, zoom e controllo
  RenderScaling al movimento. Renderer e demo invariati.
- 13 nuovi casi Headless predisposti (34 totali nella classe G1); gate 86 classi
  / 1.881 mirati / 2.785 cumulativi attesi. 11/11 controlli Python eseguiti
  direttamente con -EB dopo rigenerazione dei due inventari. Nessuna compilazione
  .NET, esecuzione PowerShell/Headless o prova DPI/desktop. C1/B7/F5 e G1 runtime
  aperti; prossimo M12G2A.

## M12G2A — audit incrementi B13

- Input G1C: 553 file, 552/552 SHA-256, CRC e radice unica verificati. Sorgenti e demo invariati.
- [Contratti e rilievi](M9_INSTRUMENTS.md#m12g2a--inventario-incrementi-e-snap-b13): drift continuo e salto/quasi-duplicato nella ricerca uniforme dello slider, riprodotti aritmeticamente; non ancora collaudati CLR.
- 16 nuovi casi .NET (9 legacy, 7 contratti), 87 classi / 1.897 mirati / 2.801 cumulativi attesi; nessuna esecuzione .NET. Dodici controlli Python eseguiti con esito positivo. Nessun nuovo launcher.
- Prossimo G2B; sostituire le asserzioni di caratterizzazione con quelle corrette, preservare i sette contratti e la modalità slider legacy. C1, B7, F5 runtime e G1 Headless/desktop aperti.

## M12G2B — correzione incrementi B13

- Baseline G2A: CRC, unica radice e 554/554 hash verificati. Quattro sorgenti esistenti modificati e nuovo helper interno `OperatorIncrement`; nessun renderer, tema, demo o API pubblica cambiato.
- Nove asserzioni G2A corrette, sette contratti invariati, 22 nuovi casi (38 nella stessa classe). Minimo 87 classi / 1.919 mirati / 2.823 cumulativi, **attesi**. Nessuna esecuzione .NET.
- Dodici reference Python eseguite; riferimento numerico G2B: 4.572 confronti con griglia enumerata e quattro aspettative sui difetti (modello Python, non CLR). Inventari testuali e grafici aggiornati; guard F5C invariato.
- SDK .NET e PowerShell indisponibili; runtime, input reale, timing/allocazioni e release aperti. Il confronto numerico non certifica precisione per tutti i double. C1, B7, F5 runtime, G1 e G2 CLR differiti. Prossimo G2C.


## M12G2C — ciclo di vita operatore

- Quattro file produttivi modificati, otto regressioni Headless predisposte in
  `M12G2COperatorLifecycleTests`. 88 classi / 1.927 mirati / 2.831 cumulativi attesi.
- Dodici reference Python eseguite con esito PASS; inventari rigenerati e verificati,
  guard statico F5C invariato. Nessun nuovo launcher.
- .NET SDK, PowerShell e desktop indisponibili; nessun nuovo PASS CLR, Alt+Tab,
  capture, input simultaneo o collaudo visivo. C1, B7, F5 runtime e G1/G2 aperti.
  Prossimo G3A; recuperare checklist G2C in M9_INSTRUMENTS e gate unificato.

## M12G3A — inventario accessibilità

- Input G2C: 557 file, 556/556 SHA-256, CRC e radice unica verificati; nessuna modifica a sorgenti produttivi, demo, benchmark, immagini o test .NET preesistenti.
- [Contratto e registro](ACCESSIBILITY.md#m12g3a--inventario-e-contratti-di-accessibilità): 81 tipi visuali, 48 superfici del catalogo e 33 tipi di supporto. Inventario lessicale, non albero UIA. Nessuna modifica di metadata, focus o comportamento. Rilievi su ID derivati dal titolo, nomi locali dei figli e strumenti senza metadata espliciti da verificare su desktop.
- 13 nuovi casi Headless in `M12G3AAccessibilityTests`, 89 classi / 1.940 mirati / 2.844 cumulativi attesi. 13/13 reference Python eseguite con -E -B, incluso controllo inventario. Nessun nuovo launcher.
- .NET SDK, PowerShell e UIA desktop non disponibili; nessuna compilazione o nuova accettazione runtime/visiva. C1/B7/F5/G1/G2 e G3A aperti. Prossimo M12G3B: confronto grafico e leggibilità; recuperare evidenze senza presumere esiti.


## M12G3B — coerenza grafica e focus

- Input G3A: 560 file, 559/559 SHA-256, CRC valido, radice unica. Nessuna modifica alla libreria, demo, test .NET, screenshot, benchmark o evidenze curate.
- Audit statico: 48 dichiarazioni ControlTheme, 12 riferimenti diretti al focus condiviso, 35/32 minimi diretti di larghezza/altezza; contrasto su sei superfici candidate (due sotto 3:1) e canvas sinottico. 14/14 reference Python eseguite con -E -B. Nessuna modifica al tema. Vedi [ACCESSIBILITY.md](ACCESSIBILITY.md#m12g3b--focus-leggibilità-e-host-vincolati).
- Esteso il registro G3B/B7: focus, raggiungibilità delle azioni, host stretto e stato non solo cromatico inizialmente OPEN, riferimento live da compilare. Invariate 35 pagine, sei configurazioni, 210 righe e 414 PNG attesi. Nessun nuovo launcher o caso .NET; minimi attesi invariati: 89 classi / 1.940 mirati / 2.844 cumulativi.
- .NET, PowerShell e desktop Avalonia non disponibili; nessuna cattura nuova, prova focus nativa o collaudo .NET. C1/B7/F5/G1/G2/G3 aperti. Prossimo M12G3C: consolidamento senza promozione.

## M12G3C — consolidamento interazione e accessibilità

- Input G3B: 561 file, 560/560 SHA-256, CRC e radice unica verificati. Sorgenti, demo, test .NET, benchmark e immagini invariati.
- Registro [M12G_INTERACTION_REVIEW.tsv](M12G_INTERACTION_REVIEW.tsv): 18 gruppi di scenari manuali, sei per G1/G2/G3. Il gate completo genera `interaction-review/review.tsv` con stato OPEN e hash manifest/libreria/demo, prima del confezionamento. Non sostituisce le 210 righe di revisione grafica B7/G3B.
- 93 casi G predisposti nelle quattro classi (34+38+8+13), già compresi in 89 classi / 1.940 mirati / 2.844 cumulativi attesi. Quindici reference Python eseguite con -E -B, incluso controllo statico del registro e del wiring. Nessuna nuova esecuzione CLR, PowerShell o desktop.
- Chiusura implementativa G, non accettazione runtime; C1/B7/F5/G e collaudi H aperti. Passaggio al protocollo H1A.

## M12H1A — protocollo definito, misure aperte

- [Protocollo v1](PERFORMANCE.md) e [registro CSV](M12H1_SCENARIOS.csv) verificati staticamente. 20 ID distinti, 11 profili disponibili tramite 10 comandi riscontrati nei sorgenti, 9 prove live da strumentare. M05 e R02 condividono il comando. L08 è sintetico.
- 15/15 script Python di tests/reference eseguiti con esito positivo. Nessun cambiamento a libreria, demo, benchmark, launcher o test. Restano 89 classi e minimi attesi 1.940 mirati e 2.844 cumulativi.
- Prossimo M12H1B. In H1A nessun benchmark o gate .NET eseguito, né misure Windows, GPU o desktop. Ambiente Linux senza dotnet e PowerShell. C1/B7/F5/G e i 18 gruppi manuali rimangono aperti. H1C solo a fronte di misure comparabili.
