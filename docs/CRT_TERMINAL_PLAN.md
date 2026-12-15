# CrtTerminal — piano preliminare approvato (14/12/2026)

Stato: M17, quinto nuovo strumento approvato, dopo M16C2 e prima della ripresa M12. La decisione del 15/12 modifica il precedente ordine post-M12H; nessuna implementazione o dipendenza prima del proprio lotto. Separato da IndustrialScreen, che rimane ContentControl generico. Obiettivo: console testuale per diagnostica, log, dati operativi; non terminale di sistema, non comunicazione PLC autonoma.

## Vincoli concordati e proposte da precisare

- Area visibile virtuale 640 × 480 px, rapporto 4:3; mantenere proporzioni al resize, letterbox ove necessario. Cornice Industrial90 esterna all’area utile.
- Griglia proposta 80 × 30 (8 × 16 px), alternativa 80 × 25 con margini. ASCII stampabile, controllo di newline e cursore; font monospaziato incorporato con licenza documentata. Licenza e scelta del font da verificare prima della distribuzione.
- Buffer testuale indipendente, scrollback limitato e configurabile, scrittura righe/caratteri, cancellazione e cursore, attributi intenso/inverso/lampeggiante, typewriter opzionale. Input tastiera opzionale, non emulazione VT100 completa; nessun comando di sistema.
- Fosfori verde, ambra, bianco; curvatura, scanline, vignettatura, maschera monocromatica con RGB opzionale, bloom, aberrazione cromatica e separazione RGB, grana, neve e sfarfallio configurabili. Escludere interferenze/glitch (perdita sincronismo, righe spostate, roll) e persistenza dei fosfori (nessuna fusione tra frame).
- Preset proposti: pulito come default (curvatura/bloom/vignettatura leggere, scanline attive), disturbi e sfarfallio disattivati; Basic, Standard, High con fallback statico. Parametri esatti da approvare su rendering effettivo; i bozzetti interattivi in chat non sono misure né preset definitivamente approvati.
- Separare CrtTerminalBuffer, CrtTextRenderer, CrtShaderRenderer e CrtFallbackRenderer. Cache del framebuffer quando il testo cambia; nessuna animazione continua in stato statico. Prototipo SkiaSharp/SkSL e ICustomDrawOperation con le versioni esatte, valutare dipendenze e backend prima dell’adozione. Fallback senza shader: testo, scanline e vignettatura statiche; nessuna promessa di equivalenza o costo GPU senza misure.
- Accessibilità: testo esposto anche fuori dalla superficie raster, contrasto e leggibilità verificati, riduzione animazioni, lampeggio/sfarfallio disattivabili e sicuri, evitare lampeggi rapidi. Se si introduce selezione/input con curvatura, definire mapping inverso o disattivare la distorsione durante l’interazione. Timer arrestati quando non visibile/detached, risorse grafiche rilasciate.

## Roadmap CRT01–CRT11

| Fase | Obiettivo / gate |
|---|---|
| CRT01 | Specifica, bozzetti 4:3 e API definitiva; approvazione prima di codice pubblico |
| CRT02 | Buffer testuale, attributi, scrollback limitato; test di scrittura, wrap, scroll, reset |
| CRT03 | Font incorporato e licenza, renderer virtuale 640×480, cache e regressione delle celle |
| CRT04 | Cornice e geometria vetro, layout proporzionale e DPI |
| CRT05 | Prototipo isolato Skia/SkSL, compatibilità, fallbacks e confronto GPU/CPU |
| CRT06 | Curvatura, scanline e maschera fosfori; parametri e geometrie verificabili |
| CRT07 | Bloom, vignettatura, aberrazione cromatica e separazione RGB |
| CRT08 | Grana, neve e sfarfallio opzionali; default statico, verifica leggibilità |
| CRT09 | Cursore e typewriter, ciclo di vita, input opzionale da definire |
| CRT10 | Fallback, accessibilità, preferenza riduzione animazioni, disposal e rendering software |
| CRT11 | Demo, screenshot reali, benchmark, test cumulativi, consumer e approvazione |

M17 segue M16 e precede la ripresa M12; CRT01–CRT11 invariati. Nessuna promozione di release automatica. Nessun effetto di interferenza o persistenza da introdurre senza nuova approvazione.
