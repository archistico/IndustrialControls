# CrtTerminal — piano preliminare approvato (14/12/2026)

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


Stato: M17, quinto nuovo strumento approvato, dopo M16C2 e prima della ripresa M12. CRT01 candidato documentale, CRT02 modello interno e CRT03 renderer testuale e CRT04 faccia interna e CRT05 prototipo demo e CRT06 ottica software anticipati su richiesta di continuare; gate M16C2 aperto, nessuna approvazione grafica definitiva o nuovo PASS. La decisione del 15/12 modifica il precedente ordine post-M12H; nessuna implementazione o dipendenza prima del proprio lotto. Separato da IndustrialScreen, che rimane ContentControl generico. Obiettivo: console testuale per diagnostica, log, dati operativi; non terminale di sistema, non comunicazione PLC autonoma.

## Vincoli concordati e proposte da precisare

- Area visibile virtuale 640 × 480 px, rapporto 4:3; mantenere proporzioni al resize, letterbox ove necessario. Cornice Industrial90 esterna all’area utile.
- Griglia proposta 80 × 30 (8 × 16 px), alternativa 80 × 25 con margini. ASCII stampabile, controllo di newline e cursore; font monospaziato incorporato con licenza documentata. Licenza e scelta del font da verificare prima della distribuzione.
- Buffer testuale indipendente, scrollback limitato e configurabile, scrittura righe/caratteri, cancellazione e cursore, attributi intenso/inverso/lampeggiante, typewriter opzionale. Input tastiera opzionale, non emulazione VT100 completa; nessun comando di sistema.
- Fosfori verde, ambra, bianco; curvatura, scanline, vignettatura, maschera monocromatica con RGB opzionale, bloom, aberrazione cromatica e separazione RGB, grana, neve e sfarfallio configurabili. Escludere interferenze/glitch (perdita sincronismo, righe spostate, roll) e persistenza dei fosfori (nessuna fusione tra frame).
- Preset originariamente proposti: pulito, Basic, Standard, High. Nella baseline CRT09 acquisita il default effettivo è Fast (solo scanline 40%); Vignette opzionale, disturbi e sfarfallio disattivati. Parametri esatti da approvare su rendering effettivo; i bozzetti interattivi in chat non sono misure né preset definitivamente approvati.
- Separare CrtTerminalBuffer, CrtTextRenderer, CrtShaderRenderer e CrtFallbackRenderer. Cache del framebuffer quando il testo cambia; nessuna animazione continua in stato statico. Prototipo SkiaSharp/SkSL e ICustomDrawOperation con le versioni esatte, valutare dipendenze e backend prima dell’adozione. Fallback senza shader: testo, scanline e vignettatura statiche; nessuna promessa di equivalenza o costo GPU senza misure.
- Accessibilità: testo esposto anche fuori dalla superficie raster, contrasto e leggibilità verificati, riduzione animazioni, lampeggio/sfarfallio disattivabili e sicuri, evitare lampeggi rapidi. Se si introduce selezione/input con curvatura, definire mapping inverso o disattivare la distorsione durante l’interazione. Timer arrestati quando non visibile/detached, risorse grafiche rilasciate.

## CRT01 — contratto candidato del 15/12/2026

Avanzamento documentale anticipato su richiesta di continuare, a valle di M16C2 **predisposto ma non accettato**. Il presente contratto concretizza le scelte ancora proposte nel piano approvato. Le decisioni sotto sono candidate fino all'approvazione utente; niente tipi pubblici, dipendenze, codice del controllo, test o modifiche ai renderer in CRT01. Riferimento: [tavola vettoriale Industrial90](CRT_TERMINAL_CRT01_REFERENCE.svg); non è una cattura Avalonia né un test del font o dello shader.

### Superficie e linguaggio visivo

- Un'unica area utile virtuale 640 × 480 **pixel logici**, 80 × 30 celle da 8 × 16; (0,0) in alto a sinistra. Niente margini sottratti alle celle. La cornice è esterna, nominalmente 712 × 576 DIP nella tavola (misure candidate CRT04), separata dalla superficie utile. Scala uniforme `min(w/640,h/480)` rispetto al vano disponibile; letterbox centrato; DPI gestito dal backend, non modifica il buffer. Nessuna cella deve sparire sotto la maschera/curvatura. Dimensione minima leggibile da misurare in CRT04, senza promettere leggibilità a qualsiasi resize.
- Carcassa industriale grigio freddo, bordo incassato, vetro fumé, quattro viti, serigrafia leggibile anche a schermo spento. Fosfori candidati verde #A2E8A9 su #0B1C12, ambra #FFCB78 su #23180A, bianco #E1E9E5 su #131C1C. Nessun glow esterno. Il vetro non deve compromettere la leggibilità ai bordi. Questi RGB sono riferimenti della tavola, non nuove risorse del tema globale.
- Il bozzetto usa un font monospace di sistema solo per illustrarne la composizione; nessun file font incluso o licenza presunta. Font finale CRT03, con licenza, attribuzione, metrica fissa e verifica di tutti i glifi ASCII. La griglia non è il LedMatrixDisplay 7×9: nessuna modifica a quel font o ai segmenti.

### Buffer — contratto da implementare in CRT02

`CrtTerminalBuffer` indipendente da Avalonia, con una griglia visibile fissa; storia delle sole righe espulse (FIFO, capacità default 1.000, range 0–10.000 righe; riduzione elimina subito le più vecchie). Limite massimo persistente: (10.000 + 30) × 80 = 802.400 celle, esclusi snapshot temporanei e cache. Nessun accumulo di log illimitato. Cella = carattere ASCII stampabile U+0020–U+007E o bordo CRT09 e flags `Intense`, `Inverse`, `Blink` combinabili; attributi delle celle indipendenti da fosforo/effetti. Cella vuota spazio, attributi None. Nessuna interpretazione ANSI/VT100, escape sequence, HTML o comando. `Write` accetta ASCII stampabile, bordi CRT09, CR, LF e TAB; altri caratteri e flag indefiniti rifiutati prima di ogni mutazione. TAB avanza a stop di 8 colonne scrivendo spazi con gli attributi forniti; se raggiunge il bordo attiva wrap pendente. CR sposta a colonna 0 nella riga corrente; LF va a colonna 0 della riga successiva; CRLF equivale a un solo avanzamento. Nessun backspace implicito. Limite per chiamata 65.536 caratteri, oltre il quale rifiuto atomico; host può suddividere batch.

- Write sovrascrive dalla posizione del cursore. Dopo aver scritto colonna 79, cursore resta lì con `WrapPending=true`; il prossimo carattere stampabile avanza prima alla riga successiva e scrive a colonna 0. CR, LF, MoveCursor, Clear e Reset annullano il wrap pendente; TAB con wrap pendente avanza prima e calcola lo stop dalla nuova colonna. A riga 29 l'avanzamento espelle la riga 0 in storia, trasla le righe e aggiunge riga vuota. Nessuna doppia riga vuota quando dopo esattamente 80 caratteri arriva LF. `WriteLine` equivale a Write seguito da LF in una sola transazione (limite totale incluso LF). Null rifiutato, stringa vuota no-op. `MoveCursor` usa coordinate 0-based nella griglia (colonna 0–79, riga 0–29); fuori intervallo rifiuto atomico.
- `Clear()` svuota griglia, home, wrap off; preserva scrollback. `Reset()` svuota anche storia, preserva capacità configurata. Cambiamento effettivo: revisione monotona e un evento Changed dopo commit per operazione, nessun evento per no-op o rifiuto. Nessuna modifica al buffer da effetti, cursore grafico, scroll della vista o resize. Snapshot indipendenti, immutabili, non espongono array mutabili. Snapshot di viewport e storia separati, nessuna copia integrale della storia a ogni frame. Viewport con offset righe 0=live, range 0..HistoryCount; quando arriva una nuova riga e offset>0, mantiene per quanto possibile le righe osservate (incremento/clamp), non modifica dati o cursore. Il cursore visibile solo in live.
- Buffer senza thread UI e senza timer; non thread-safe, il proprietario serializza le operazioni. Quando associato a una UI, mutazioni e notifiche sul dispatcher del controllo (host deve fare marshal); nessuna coda automatica non limitata o promessa real-time. Un buffer può essere condiviso intenzionalmente tra controlli nello stesso dispatcher; default distinto per istanza, nessuna registrazione su buffer sostituito o detached. Rientranza notifiche da testare; lo snapshot osservato è sempre post-commit.

### Superficie API candidata

Firme proposte da stabilizzare prima del codice pubblico, senza dipendenze Skia esposte. `CrtTerminal : TemplatedControl` (non ContentControl, non TextBox); non legge device, non esegue input e non esegue logica di impianto.

| Membro | Tipo / default / contratto |
|---|---|
| `Title` | string, vuoto; serigrafia indipendente dal framebuffer |
| `Buffer` | CrtTerminalBuffer, non null e distinto per istanza; OneWay bindabile; sostituzione atomica |
| `Phosphor` | CrtPhosphor (Green, Amber, White), Green |
| `RenderQuality` | CrtRenderQuality (Basic, Standard, High), Standard; preferenza, non promessa backend |
| `Effects` | CrtEffects immutabile, Clean; parametri normalizzati e validati |
| `IsPowered` | bool, true; off oscura la superficie, conserva dati e metadata |
| `ShowCursor` | bool, true; blocco statico di default |
| `CursorBlink` | bool, false |
| `EnableAnimations` | bool, false; master opt-in |
| `ReduceMotion` | bool, false; prevale su tutte le animazioni, non modifica la configurazione richiesta |
| `ScrollbackOffset` | int, 0; vista locale, clamp ai limiti della storia |
| `AccessibleText` | string, sola lettura; testo della vista selezionata prima degli effetti, con newline e spazi; non l'intera storia |
| `EffectiveRenderMode` | CrtRenderMode, sola lettura (StaticFallback, Shader); indica backend realmente attivo |

`CrtTerminalBuffer(int scrollbackCapacity = 1000)`; costanti Columns=80, Rows=30; `ScrollbackCapacity` get/set validato; `HistoryCount`, `CursorColumn`, `CursorRow`, `WrapPending`, `Revision` read-only; `Write(string, CrtCellAttributes=None)`, `WriteLine(string, CrtCellAttributes=None)`, `MoveCursor(int column,int row)`, `Clear()`, `Reset()`; `GetViewportSnapshot(int scrollbackOffset=0)` (30×80), `GetHistorySnapshot()` (esplicito, bounded), evento Changed. Snapshot readonly espone indicizzatore a cella, dimensioni e revisione. `CrtCell` readonly value, Character e Attributes. Le firme di input/tastiera e typewriter non sono autorizzate qui: in CRT09 definire richiesta host (mai shell/echo implicito), coda limitata, cancellazione e mapping; non confondere buffer logico e avanzamento visivo. Nessuna API pubblica di backend/shader prima del prototipo CRT05.

### Effetti ottici, fallback e cache

Parametri `double` finiti [0,1], fuori range rifiutati; zero disattiva l'effetto. Valori Clean proposti (non taratura ottica definitiva):

| Proprietà | Clean | Nota |
|---|---:|---|
| Curvature | 0.10 | warp lieve, mapping monotono; niente perdita celle |
| Scanline | 0.15 | contrasto delle righe, non righe perse |
| PhosphorMask | 0.00 | maschera mono; `RgbMask=false` di default |
| Bloom | 0.10 | alone interno locale, non persistenza |
| Vignette | 0.15 | attenuazione bordi |
| ChromaticAberration | 0 | statica, disattivata |
| RgbSeparation | 0 | statica, disattivata |
| Grain | 0 | grana inizialmente deterministica statica |
| Snow | 0 | dinamica solo su opt-in |
| Flicker | 0 | dinamico solo su opt-in e verifica sicurezza |

Basic forza fallback statico (testo, scanline, vignetta); Standard richiede shader se supportato, altrimenti fallback; High usa campionamento qualitativo superiore solo se dimostrato in CRT05–07, altrimenti Standard/fallback. Non simulare la compatibilità Skia, non promettere equivalenza pixel o accelerazione GPU. Shader effettivamente disponibile verificato per backend e render path, disposal esplicito, diagnostica `EffectiveRenderMode`, fallback senza crash su backend non supportato/compilazione shader fallita; errori di programmazione non nascosti. Curvatura e maschera non alterano il buffer. Con ReduceMotion o EnableAnimations=false le celle Blink rimangono visibili e il cursore statico (nascosto se ShowCursor=false/offset>0); con IsPowered=false la superficie è oscura e il cursore nascosto. Nessun frame precedente fuso nel successivo; nessun glitch, roll, perdita di sync o righe traslate. Eventuali flicker/neve non devono trasformarsi in lampi ad alto contrasto; ampiezza/cadenza sicure da validare prima di esporli. Lampeggio celle e cursore proposti in fase comune, semiperiodo >= 500 ms; disattivabili. Nessuna animazione automatica da testo in arrivo.

Architettura: `CrtTerminalBuffer` → snapshot → `CrtTextRenderer` (framebuffer 640×480, invalidazione su testo/attributi/font/fosforo e viewport; cache non ricostruita per semplice resize) → `CrtShaderRenderer` o `CrtFallbackRenderer` (effetti ottici) → superficie nel template Industrial90. Separare cache del contenuto e compositing della fase (cursore/attributo Blink); nessun loop a 60 FPS permanente. Risorse statiche immutabili come FIX1; risorse GPU o raster per proprietario, nessuna condivisione mutabile tra dispatcher. Il clock condiviso M12F1 va usato soltanto quando un effetto dinamico utile è abilitato, superficie presente, attached, visibile effettivamente e powered; nessuna sottoscrizione statico/off/detached/ReduceMotion. Nessun timer dedicato, rilascio a sostituzione buffer/template e detach; riattacco con snapshot aggiornato. In CRT09 definire cadenze, senza replay dei tick persi.

### Criteri di uscita CRT01 / piano di verifica

Approvare la griglia, la resa delle tre palette/cornice e il contratto candidato (limiti, default, scrittura/API). CRT02: test indipendenti dal renderer su wrap esatto, CRLF/TAB, fondo, eviction, capacità zero e riduzione, clear/reset, flag, rifiuto atomico, snapshot immutabili e notifiche. CRT03–04: glifi, righe estreme, cache, geometria e DPI. CRT05: prototipo isolato con versioni realmente presenti e matrice backend/shader/fallback; nessuna nuova dipendenza di produzione in CRT01. CRT06–08: singoli effetti, monotonia e assenza di clipping, contrasto agli estremi. CRT09–10: fasi, lifecycle e sottoscrizioni, testo accessibile indipendente dagli effetti, metadata locali host prioritari, nessun annuncio per ogni frame, mapping inverso o disattivazione distorsione durante interazione; test accessibilità nativa e memoria. CRT11: screenshot reali, consumer, benchmark statico/dinamico, gate cumulativo recuperando M13–M16 aperti. Nessun conteggio di nuovi test fino all'implementazione. Le soglie prestazionali e la licenza font sono gate specifici, non PASS CRT01.

## CRT02 — modello interno implementato (15/12/2026)

Perimetro: `Controls/Crt/CrtTerminalBuffer.cs`, tipi interni `CrtTerminalBuffer`, `CrtCell`, `CrtCellAttributes`, `CrtBufferSnapshot`, `CrtBufferChangedEventArgs` nel namespace `IndustrialControls.Avalonia.Controls`. Nessuna dipendenza Avalonia nel modello, nessun controllo pubblico, renderer, font, shader, timer, input, typewriter, tema o modifica demo. L'utente ha chiesto di continuare: è autorizzata l'implementazione interna, non l'approvazione definitiva di CRT01 o del gate M16C2. La superficie pubblica resta candidata.

- Buffer di 30 righe, ciascuna 80 celle; valore default di `CrtCell` equivalente a spazio/None. Righe visibili copiate solo al primo cambiamento in una transazione; storia ad anello con append/eviction O(1), conserva solo righe espulse. Le righe storiche non vengono mutate. Riduzione di capacità conserva le più recenti, crescita non recupera righe eliminate. Limite persistente 802.400 celle, esclusi snapshot e strutture temporanee.
- `GetViewportSnapshot` copia soltanto 2.400 celle, anche quando la storia è piena; `GetHistorySnapshot` copia tutta la storia solo esplicitamente. Indicizzatore `(column,row)`, revisioni, coordinate e wrap del cursore soltanto per offset live=0; history senza offset/cursore. Offset del modello fuori range rifiutato, clamp della vista da implementare nel wrapper. Nessuna vista o stato di scroll nel buffer stesso.
- Notifiche sincrone `Changed` dopo commit, una per operazione; `Revision`, `RowsScrolled`, `PreviousHistoryCount` e `HistoryCount` negli argomenti. La futura vista può mantenere l'ancoraggio con `min(HistoryCount, offset + RowsScrolled)` per offset >0; se espulso, clamp alla storia residua. Rientranza: la nuova operazione committa e notifica subito, senza coda nascosta; un altro handler dell'evento esterno può quindi osservare una revisione più recente rispetto agli argomenti, non uno stato parziale. Handler e accessi devono essere serializzati dal proprietario.
- `Write("")` no-op; `WriteLine("")` avanza di una riga, coerentemente con l'equivalenza Write + LF. Validazione prima della mutazione anche per flag di scrittura vuota. Nessuna revisione per stato finale identico (anche riscritture che ripristinano l'originale); scroll con storia attiva è cambiamento logico della sequenza anche se righe identiche. Scroll vuoto a capacità zero e stato identico è no-op.
- `CRT02TerminalBufferTests`: 63 casi predisposti (17 Fact + 46 InlineData), inclusi ASCII stampabile e tutte le combinazioni flag, limiti, wrap in fondo, CR/LF/TAB, storia, capacità massima, snapshot immutabili, ancoraggio, no-op e rientranza. `scripts/validate-crt02.cmd`: 70 classi / minimo 1.620; cumulativo atteso 2.524. Nessun run .NET locale: SDK assente. Esiti nel registro corrente, non promuovere M16C2. CRT03 prosegue nel paragrafo seguente.

## CRT03 — atlante e framebuffer testuale interno (15/12/2026)

- `Controls/Crt/CrtBitmapFont.cs`: alfabeto bitmap originale creato per IndustrialControls, con 95 glifi ASCII espliciti in una stringa immutabile. Cinque colonne per sette righe sorgente, mappate in celle fisse 8×16 (11 righe di inchiostro, margini fissi). Nessun font di sistema, TTF, font LedMatrix o materiale di terzi. Il sorgente originale è distribuito con la licenza MIT già inclusa nel progetto; nessuna licenza font esterna. [Tavola di riferimento](CRT_TERMINAL_CRT03_ATLAS.png) generata in Python dalle maschere sorgente, con palette verde candidata; non è una cattura .NET/Avalonia, né una validazione utente.
- `CrtTextRenderer` riceve soltanto snapshot di viewport, non storia grezza. `CrtTextFrame` è immutabile, 640×480, 307.200 byte di intensità indicizzata (Background=0, Normal=1, Intense=2), row-major. `CopyPixels(Span<byte>)` copia senza esporre il buffer. Inverse scambia fondo e inchiostro anche per gli spazi; Intense vale per l'inchiostro, Blink resta visibile staticamente. Il colore fisico viene applicato in CRT06; compositing cursore/Blink in CRT09. Niente effetti, bitmap native, GPU, tema, timer, dipendenze o API pubbliche.
- Cache singola per istanza, confronto di caratteri e attributi ottici Intense/Inverse: non assume revisioni globalmente univoche; riusa il frame anche per movimenti del cursore o Blink invariato otticamente. Nuovi pixel generano un nuovo frame; nessun frame già restituito viene mutato. `ClearCache()` rilascia riferimenti. Una scansione di massimo 2.400 celle per nuovo snapshot; 307.200 pixel riscritti solo su cache miss. Cache indicizzata indipendente da palette, resize e DPI. Nessuna misura prestazionale o verifica del backend ancora effettuata.
- `CRT03TextRendererTests`: 26 casi predisposti (9 Fact + 17 InlineData); tutti i 95 glifi distinti, griglia piena, estremi, combinazioni attributi, viewport storia/live, cache e revisioni, copia immutabile, bounds, contratto interno. `scripts/validate-crt03.cmd`: 71 classi / minimo 1.646; cumulativo atteso 2.550. Nessun SDK .NET locale: compilazione/test e approvazione estetica aperti. CRT02 e M16C2 non promossi. Prossimo CRT04: cornice, geometria, proporzioni e DPI.

## CRT04 — cornice e geometria (15/12/2026)

- `CrtGeometry`: carcassa nominale 712×576 DIP; superficie utile (36,48,640,480), scala uniforme dell'intero strumento e letterbox centrato; nessun ritaglio delle 80×30 celle. DPI nativo separato. Leggibilità a scale ridotte da valutare.
- `CrtFace`: faccia interna passiva, cornice metallica, quattro viti, bordo incassato e serigrafia; vetro piano senza maschere ottiche. Bitmap BGRA opaca da frame CRT03, a 96 DPI nominali, nearest-neighbor; palette verde provvisoria, cache bitmap per frame, rilascio su cambio frame, spegnimento o detach. Brush/penne statici immutabili, gradienti locali. Nessun nuovo package, shader, animazione, API pubblica o clock. Il titolo della cornice usa Typeface.Default; il testo nel vetro resta esclusivamente bitmap originale.
- Conferma utente: come nei terminali testuali tradizionali, all'avanzamento oltre l'ultima riga il contenuto sale di una riga intera e la nuova riga appare in fondo; niente scroll fluido. CRT02 e CRT03 preservati byte per byte; test CRT04 collega due snapshot consecutivi e verifica posizione del cursore e della riga espulsa. Il collegamento automatico alle notifiche e l'ancoraggio della vista scrollback restano CRT10; il cursore grafico CRT09.
- `CRT04FaceTests`: 15 casi predisposti (12 InlineData + 3 Fact), geometria e resize, palette provvisoria, aggiornamento al fondo e riuso del frame. `scripts/validate-crt04.cmd`: 72 classi / minimo 1.661; cumulativo atteso 2.565. `scripts/run.cmd --render-crt04 artifacts/crt04-preview`: sei PNG reali attesi (schermo pieno 96/144/192 DPI, dopo scroll, metà scala e spento), report geometrico e hash in `artifacts/crt04-preview/<run>/`. Nessun run locale, né cattura effettiva o approvazione grafica. CRT05 prossimo: prototipo isolato shader e verifica backend.

## CRT05 — fattibilità Skia/SkSL (15/12/2026)

- Prototipo isolato `CrtShaderProbe` nella demo, non adottato nel controllo distribuibile. Dipendenze già transitive del desktop ora esplicite nella sola demo: Avalonia.Skia 12.0.5 e SkiaSharp 3.119.4. Libreria, CRT02/03/04, temi e API invariati. Nessun aggiornamento di Avalonia. L'API `ISkiaSharpApiLeaseFeature` è marcata Unstable: l'adattatore resta privato. Font, buffer e geometria non conoscono Skia.
- Fonti versionate consultate: [NuGet Avalonia.Skia 12.0.5](https://www.nuget.org/packages/Avalonia.Skia/12.0.5), [lease Avalonia 12.0.5](https://github.com/AvaloniaUI/Avalonia/blob/12.0.5/src/Skia/Avalonia.Skia/ISkiaSharpApiLeaseFeature.cs), [runtime effect SkiaSharp 3.119.4](https://github.com/mono/SkiaSharp/blob/v3.119.4/binding/SkiaSharp/SKRuntimeEffect.cs), [image SkiaSharp 3.119.4](https://github.com/mono/SkiaSharp/blob/v3.119.4/binding/SkiaSharp/SKImage.cs). Compatibilità delle firme verificata sui sorgenti, non build o esecuzione.
- Probe: overlay nominale 640×480 all'interno del vetro CRT04; input copia BGRA dal frame immutabile. Shader figlio campiona nearest-neighbor; uniform attenuation=0 per identità, .2 per attenuare righe dispari (solo prova tecnica, non effetto finale). Niente distorsione o crop, niente clock. Tutti gli oggetti nativi hanno scope locale e disposal; nessun handle Skia trattenuto fra render. Compilazione/copia a ogni invocazione solo per misura di fattibilità, non strategia produttiva. CRT04 resta sotto l'overlay: in assenza del lease, opacità non unitaria, fallback forzato o errore di compilazione/creazione, non viene sovrascritto. Non promettere recupero da errori GPU asincroni o da guasti nativi durante il draw.
- `scripts/validate-crt05.cmd`: 73 classi / minimo 1.670; cumulativo atteso 2.574. `CRT05ShaderProbeTests`: 9 casi (5 Fact + 4 InlineData), identità pixel-per-pixel, attenuazione e posizione, shader invalido, determinismo/immutabilità, input invalidi. Nessun esito misurato qui.
- `scripts/run.cmd --probe-crt05 artifacts/crt05-probe`: quattro PNG attesi (baseline forzata, identità, attenuazione, shader invalido), report stato effettivo e hash in `artifacts/crt05-probe/<run>/`. RTB non dimostra l'uso GPU. Confrontare baseline/identità e baseline/invalido per equivalenza visiva; il report distingue fallback e submission. Misura CPU raster: warmup e 20 invocazioni ciascuna, immagine semplice con copia vs shader con compilazione e copia. Non è benchmark del renderer finale. `scripts/run.cmd --lab-crt05 artifacts/crt05-live`: finestra reale separata, chiuderla per scrivere report e hash in `artifacts/crt05-live/<run>/`. `GrContext` presente indica disponibilità del contesto, non prova dell'esecuzione GPU o misura completata; `submit_ms` include compilazione e copia, non fence/readback. Confronto GPU/CPU end-to-end rimane aperto. Nessun PNG, tempo o nuovo PASS inventato.
- Gate CRT05 aperto: compilazione/test, quattro catture, stato backend reale e revisione del fallback. Solo dopo esiti favorevoli adottare il backend nel controllo. CRT06 implementato sotto come riferimento software indipendente dal backend. Nessuna approvazione implicita dei preset o delle fasi precedenti.

## CRT06 — compositing ottico software (15/12/2026)

- `CrtOptics.cs`: tipi interni `CrtPhosphor`, `CrtOptics` readonly e `CrtOpticalRenderer`. Palette verde (identica CRT04), ambra #FFCB78 su #23180A, intenso #FFE6B5, bianco #E1E9E5 su #131C1C, intenso #FFFFFF. Parametri finiti [0,1] con rifiuto atomico di enum/valori invalidi. Default interno neutro verde; `Clean(phosphor)` candidato parziale CRT06 (.10 curvatura, .15 scanline, 0 maschera); bloom e vignetta ancora da implementare. Nessuna modifica al buffer/font/frame indicizzato o al modello di scroll.
- Mapping inverso rettangolare: per x,y normalizzati [-1,1], k=.25*Curvature, x'=x+k*x*(1-x²)*y², y'=y+k*y*(1-y²)*x². Bordi normali fissi, coordinate tangenziali possono variare, monotonia lungo ciascun asse; campionamento nearest con arrotondamento. Non è un arrotondamento degli angoli o una maschera di clipping. Verifica numerica indipendente Python sui 307.200 pixel per sei livelli 0/.1/.25/.5/.75/1: coordinate valide, bordi e monotonia, tutte le 2.400 celle campionate; minimo 96 campioni/cella a 1. È una verifica della formula, non esecuzione C# o garanzia che ogni pixel originario sia campionato; leggibilità ai bordi e a scale ridotte da verificare visivamente.
- Scanline: attenuazione delle righe dispari per fattore 1-.65*Scanline; maschera mono: ogni terza colonna per fattore 1-.30*PhosphorMask. Composizione moltiplicativa sul colore BGRA opaco, in coordinate virtuali di destinazione dopo mapping. Nessuna riga/colonna completamente azzerata; separazione RGB/aberrazioni, bloom e vignetta in CRT07. Zero disattiva ciascun effetto. Nessun disturbo, clock o animazione.
- `CrtFace.SetOptics` interno invalida solo bitmap quando cambiano le impostazioni; il frame indicizzato e geometria restano indipendenti. Bitmap ricreata solo su render necessario; detach/off rilasciano bitmap, il preset resta. `ToBgra(frame)` conserva la formula neutra CRT04, anche per probe CRT05. Nessuno shader adottato nella libreria, nessuna nuova dipendenza, API pubblica o tema. Il compositore è un riferimento software statico anche per futura verifica del backend; non equivale al fallback Basic definitivo e non implica risultati di performance.
- `CRT06OpticsTests`: 22 casi predisposti (5 Fact + 17 InlineData); palette e alpha, rifiuti, mapping e copertura celle, equivalenza neutra su tutti i pixel, effetti separati/composti, determinismo, frame immutabile e integrazione faccia. `scripts/validate-crt06.cmd`: 74 classi / minimo 1.692; cumulativo atteso 2.596. `scripts/run.cmd --render-crt06 artifacts/crt06-preview`: nove PNG Avalonia attesi (neutro, Clean tre palette a 96 DPI, curvatura massima, scanline+mask, Clean verde 144/192 DPI, off), report ottico e hash in `artifacts/crt06-preview/<run>/`. Nessun SDK locale, nessuna cattura o test .NET eseguiti. Approvazione ottica e gate CRT05 restano aperti; CRT06A interposto prima di CRT07.

## CRT06A — ottimizzazione e benchmark (15/12/2026)

Baseline corrente: CRT09 fornita e validata globalmente dall’utente; i dati di benchmark riportati sono in [PERFORMANCE.md](PERFORMANCE.md), senza CSV originali allegati. Fast effettivo è il default; il preset Clean originario è storico.

- La faccia usa Fast con sole scanline al 40%. La variante Vignette attenua gli angoli fino al 18% con una tabella di 307.200 byte e 3.072 colori BGRA. I vecchi profili con curvatura e maschera rimangono disponibili per le prove di regressione. Il font usa 11 righe per glifo nella cella 8×16, zero puntato e due aperture alte quattro pixel per la cifra otto.
- `CrtOpticalPlan`: lookup immutabile per singola configurazione, mappa di 307.200 indici solo con curvatura non nulla (1.228.800 byte), 12 colori BGRA precalcolati (48 byte) per parità riga × colonna mascherata × intensità. Stessa formula, arrotondamento e ordine di moltiplicazione CRT06. Nessun cache globale; una sola mappa per faccia, ricreata se cambiano gli effetti e rilasciata su off/detach. Nessuna risorsa nativa aggiuntiva. `CrtTextFrame.Pixels` espone span in sola lettura interno; rasterizzatore e buffer invariati nella semantica. `RenderReference` conserva il ciclo CRT06 per confronto A/B. Ogni faccia riusa un raster da 307.200 byte e un buffer BGRA da 1.228.800 byte. Li rilascia allo spegnimento o al distacco. I fotogrammi immutabili richiesti esplicitamente restano indipendenti.
- 13 casi CRT06A (9 InlineData + 4 Fact): parità byte-per-byte su frame diversi e tutte le palette, immutabilità output, preset, riuso plan e invalidazione su cambio/off/detach attraverso il medesimo percorso managed di MakeBitmap. Nessun test nativo nel fixture. `scripts/validate-crt06a.cmd`: 75 classi/minimo 1.703, cumulativo atteso 2.607, nessun esito ancora. Test CRT06 preesistenti invariati.
- `scripts/benchmark-crt06a.cmd`: build Release una volta, 27+22+13 casi mirati, benchmark CPU comparativo CRT06/Plan nello stesso processo, tre PNG reali a 96 DPI, evidenza con log, CSV, ambiente, hash e catture sotto `artifacts/crt06a-benchmark/<run>-evidence.zip`. Non serve il gate completo per la misura mirata; recuperarlo secondo roadmap. Se un passo fallisce, conservare log e comunicare errore, nessun PASS implicito. Vedere [PERFORMANCE.md](PERFORMANCE.md) per metodologia e limiti. Obiettivo candidato p95 <5 ms per pipeline managed, non gate automatico. Verificare la leggibilità dei 95 caratteri ASCII e confrontare Fast con la vignettatura opzionale.


## CRT09 — laboratorio interattivo (acquisito nella baseline validata)

Set CRT attuale: 7 classi / 158 casi staticamente contati (63+27+15+9+22+13+9), soglia del launcher `scripts\validate-crt09.cmd`; 2 PNG attesi. Stima cumulativa 2.619 = minimo storico M16C2 2.461 + 158; non è un totale eseguito né una soglia già aggiornata in tutti i launcher. I vecchi minimi CRT06A rimangono storici. Benchmark mirato: 62 casi (27+22+13), 24 righe CSV, 3 setup e 3 PNG attesi. Monitor live `scripts\run.cmd monitor` separato.

Avviare `scripts\run.cmd --lab-crt09` dalla radice. Il laboratorio usa il controllo interno `CrtTerminal` con un buffer indipendente per istanza. La superficie pubblica resta in fase di progettazione. `scripts\validate-crt09.cmd` compila in Release, esegue le sette classi di test CRT e produce due PNG in `artifacts/crt09-preview`, prima e dopo la scrittura di 0808.

| Comando | Risultato nel laboratorio |
|---|---|
| Clic sullo schermo | Posiziona il cursore nella cella indicata nella vista corrente a offset zero |
| Testo, Invio, Backspace | Sovrascrive, va a capo o cancella nella riga corrente |
| Rotella, PagSu, PagGiù, Fine | Scorre la cronologia o torna al testo attuale |
| F2, Esc | Ripete il messaggio progressivo o annulla i caratteri in attesa |
| F3 | Alterna la riduzione del movimento. Il testo in attesa appare subito |
| F4 | Spegne o riaccende il CRT |
| F5 | Attiva o disattiva la vignettatura. Le scanline restano al 40% |

Il buffer accetta i 95 caratteri ASCII stampabili, CR, LF, TAB e i 40 simboli Unicode corrispondenti ai bordi singoli, doppi e misti di CP437. Ogni simbolo occupa una cella 8×16. Le linee raggiungono i confini della cella.

```text
┌────────┬──────┐   ╔════════╦══════╗   ╒════════╤══════╕
│ CANALE │ 0808 │   ║ CANALE ║ 0808 ║   │ CANALE │ 0808 │
├────────┼──────┤   ╠════════╬══════╣   ╞════════╪══════╡
│ STATO  │ OK   │   ║ STATO  ║ OK   ║   │ STATO  │ OK   │
└────────┴──────┘   ╚════════╩══════╝   ╘════════╧══════╛
```

Per impostazione iniziale il cursore è un blocco statico in inversione. Input e animazioni richiedono attivazione esplicita. Il laboratorio abilita entrambi. Il cursore e le celle Blink condividono una fase di 550 ms per semiperiodo. Il cursore scompare in cronologia. Il testo accessibile e i fotogrammi pubblicati sono indipendenti dalla fase. I timer logici usano il clock condiviso e si fermano quando il terminale è spento, nascosto o scollegato.

`Buffer.Write` resta immediato. `Typewrite` accoda fino a 4096 caratteri e ne scrive uno ogni 40 ms, senza recuperare i tick persi. Il testo già scritto resta dopo un annullamento. Durante la scrittura progressiva e in cronologia le richieste di modifica sono sospese. Le richieste di testo e di posizionamento sono eventi per l'host. Solo il laboratorio applica la modifica al buffer. Nessun comando di sistema viene eseguito.

## CRT10 — API pubblica, accessibilità e lifecycle (candidato)

La baseline CRT09 dell'utente resta il riferimento validato. Audit: precedente host interno aveva proprietà CLR non associabili, metadata non aggiornati detached, input legato a Focusable e subscription buffer forte. CRT10 esporta il controllo esistente e i tipi dati, mantiene un buffer per istanza e la stessa pipeline software, con styled property OneWay e direct property per testo/offset. Contratto completo in [PUBLIC_API.md](PUBLIC_API.md). Nessun cambiamento a `CrtFace`, raster, font, lookup, geometria o palette; Fast default, vignetta opzionale. Nessuna adozione SkSL, nessuna nuova dipendenza. Il percorso software è il percorso supportato, non un fallback dinamico da uno shader in produzione.

- Buffer indipendente, con guardia dispatcher opzionale per quello posseduto dalla UI; accessi mutanti e snapshot verificati prima della mutazione/lettura. Subscription debole verso il controllo, permette al buffer trattenuto dall'host di non radicare un terminale detached; aggiornamento testo anche detached, refresh grafico al riattacco. Metadata generati tramite helper condiviso, aggiornamenti rientranti coalescenti; override host rispettati.
- Due handle logici invariati (550 e 40 ms); disattivati off/detach/hidden, riduzione movimento completa il testo in coda quando attivo; risorse grafiche già rilasciate da CrtFace su off/detach. Nessun timer aggiuntivo o IDisposable pubblico obbligatorio. Input esplicito, non delegato a Focusable; veto con IsEffectivelyEnabled e visibilità/attachment; scroll e testo restano indipendenti dall'input. Mappatura inversa invariata.
- Otto Fact CRT10, 166 casi CRT attesi (8 classi), stima cumulativa 2.627. Tre assert CRT02 aggiornati per nuova visibilità pubblica dei tipi dati, semantica dei test immutata. Lab CRT09 F5 usa ora Optics pubblica. `scripts/validate-crt10.cmd` build Release, suite CRT e due PNG di regressione CRT09 in `artifacts/crt10-preview`. Nessun SDK nel container; gate nuovo aperto, nessuna promozione. CRT11: catalogo, consumer indipendente e verifiche effettive UIA/performance/release. Residui ottici CRT07/08 non reintrodotti.

## CRT11 — demo live e gate unificato (acquisito in FIX1)

- `CrtCatalogView` è un host locale dichiarativo AXAML nella vera MainWindow, Diagnostics / CRT terminal. Default Fast, alimentato, input e animazioni disabilitati. Griglia 80×30 con tabella Unicode ed eventi: 29 righe iniziali e ultima riga vuota; APPEND ROW provoca scroll immediato. HISTORY/LIVE, PHOSPHOR, VIGNETTE, POWER e RESET SAMPLE sono comandi del solo host. Il laboratorio CRT09 resta disponibile per tastiera, cursore e typewriter. Nessuna modifica alla libreria, al renderer o ai test precedenti.
- `CRT11CatalogTests`: 3 Fact (contratto AXAML, finestra reale con clic e ancoraggio, istanze indipendenti). Totale CRT atteso 169 in 9 classi; minimo storico CRT11 1.726 in 78 classi / 2.630 cumulativo; FIX1 aggiunge MatrixRenderingTests (6 casi non CRT): 1.732 in 79 classi / 2.636 cumulativi. Il consumer NuGet prova tipi pubblici, default, Unicode, snapshot, scroll, ottica e reset senza tipi interni.
- `scripts/validate.cmd`: un unico build/test/pack Release con consumer e verifica dei marker; recupero M13–M16 con gli stessi assembly, 86 righe geometriche, 31 PNG precedenti + 2 regressioni CRT09 + 1 pannello CRT reale = 34 PNG attesi. Benchmark CRT06A esistente (24 misure, 3 setup; Neutral/Fast/Vignette, CRT06/Plan, compose e scroll 10/30/60 righe/s). Verifica hash libreria e manifest, nessuna ricompilazione per catture/benchmark. Obiettivo p95 5 ms candidato, non soglia automatica; non misura GPU, bitmap upload o UIA. Con C1 il gate aggiunge 72 misure matrix e 24 PNG comparativi, senza modifiche al CRT; la modalità `scripts/validate.cmd matrix` non ripete le prove CRT. Evidenza `artifacts/crt11-consolidation/<run>/crt11-evidence.zip`. PASS e visivo OK riferiti per FIX1 il 15/12; nessuna evidenza identificabile del gate completo ricevuta.
- Import solo dopo verifica PNG reali e approvazione, con Tag, guida e file contestuali per ciascuno dei cinque controlli; 46 tag registrati preservati, 5 pannelli in staging. Verifica manuale avvio, scorrimento, storia ancorata, fosfori, power, DPI, nome/HelpText e input opt-in (laboratorio CRT09); UIA nativa, screen reader e live performance restano distinti. Nessun TextPattern garantito. Dopo accettazione riprendere M12F4G2B, niente promozione.

## Roadmap CRT01–CRT11

| Fase | Obiettivo / gate |
|---|---|
| CRT01 | Specifica, bozzetti 4:3 e API definitiva; approvazione prima di codice pubblico |
| CRT02 | Modello interno implementato, 63 casi predisposti; collaudo aperto |
| CRT03 | Atlante originale MIT, framebuffer indicizzato e cache implementati, 26 casi predisposti; collaudo aperto |
| CRT04 | Faccia interna statica, scala uniforme, 15 casi e catture predisposte; collaudo aperto |
| CRT05 | Prototipo isolato nella demo, 9 casi, catture e misure predisposte; fattibilità runtime e confronto GPU/CPU aperti |
| CRT06 | Riferimento software statico e faccia integrati, 22 casi e 9 catture predisposti; collaudo/leggibilità aperti |
| CRT06A | Ottimizzazione statica e confronto CPU A/B; 13 casi, scanline come unico effetto predefinito |
| CRT07 | Vignettatura opzionale già implementata; bloom, aberrazione cromatica e separazione RGB residui opzionali, da decidere |
| CRT08 | Grana, neve e sfarfallio non implementati; opzionali, da decidere senza alterare la baseline |
| CRT09 | Laboratorio interno, cursore, typewriter, input opzionale e bordi di tabella acquisiti e validati globalmente; 9 casi propri, 158 CRT attesi |
| CRT10 | API pubblica e audit lifecycle implementati; software unico percorso, 8 nuovi casi, collaudo aperto |
| CRT11 | Demo e gate unificato acquisiti in FIX1, test e visivo OK riferiti; evidenze complete, benchmark live e import PNG aperti |

M17 segue M16 e precede la ripresa M12; CRT01–CRT11 senza rinumerazione; CRT06A inserito prima di CRT07. Nessuna promozione di release automatica. Nessun effetto di interferenza o persistenza da introdurre senza nuova approvazione.
