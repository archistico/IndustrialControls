# Industrial90 — alfabeto matriciale LED (M9J4A, estensione M12C5)

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


## Scopo

Su richiesta utente, il testo del pannello informativo deve essere composto
illuminando i singoli LED verdi o rossi, come uno strumento industriale degli
anni Novanta. Riferimento estetico, non una funzione di sicurezza certificata.

![Specimen deterministico delle maschere](LED_MATRIX_FONT.png)

La tavola originale M9J4A è generata dalle maschere effettive del codice, non dal runtime Avalonia.
Non sostituisce un collaudo grafico. Alfabeto originale, nessun font esterno,
nessuna dipendenza aggiuntiva. Non è un file TTF/OTF.

## Contratto

- 5 colonne × 7 righe: 35 diodi per glifo. Un LED per cella, dischi pieni.
- 98 maschere canoniche distinte: le 89 originali (26 maiuscole, 10 cifre, 32 simboli ASCII, spazio,
  14 simboli tecnici e 6 lettere accentate italiane, À È É Ì Ò Ù), più cinque minuscole tecniche e quattro simboli nuovi.
  m, k, n, s, h conservano la propria forma; le altre 21 minuscole ASCII restano alias delle maiuscole. Tutti i 95 caratteri ASCII stampabili sono rappresentabili; Text e DisplayText restano invariati.
- Simboli tecnici: ° ± × ÷ Ω µ Δ ← → ↑ ↓ ≤ ≥ ≠. µ/μ, ω/Ω, δ/Δ,
  apostrofi e virgolette tipografiche, trattini lunghi, meno Unicode e spazi
  tipografici comuni hanno mapping esplicito; tab/CR/LF diventano spazi.
- Carattere sconosciuto: `?` visibile per code unit UTF-16 (un carattere
  supplementare può quindi mostrare due `?`). Nessuna traslitterazione generica.
- `Font7x9`: stessa forma 5×7 centrata in una cella 7×9 con una riga e colonna
  spenta su ogni lato; NON un secondo alfabeto a risoluzione superiore.
- `CharacterSpacing`: colonne spente fra glifi (0–8). Diodi non accesi e fondo
  scuro visibili; colore attivo e Brightness derivano dall'API esistente.
- La cella minima è 7×9 con passo fisso di 3,2 DIP. La griglia occupa 28,8 DIP in altezza.
  `Font5x7` resta nel tipo pubblico per compatibilità e viene normalizzato a `Font7x9`.
- I display autonomi Industrial90 e i marquee hanno altezza minima 80 DIP.
  Le matrici integrate nei display numerici, nei PID, nelle manopole e negli indicatori di qualità
  usano uno spazio di circa 30 DIP per riga, con lo stesso passo. Le righe sovrapposte
  condividono la cornice e mantengono lo stesso passo. La distanza tra le griglie è al massimo
  4 DIP, come il margine verticale interno. Ogni testo occupa una sola riga:
  se supera la larghezza disponibile scorre automaticamente, senza mai andare a capo, anche nelle
  matrici integrate. Se rientra nella finestra resta fermo.
- Il marquee usa una finestra di 4–200 caratteri. Conta la spaziatura solo tra celle e
  avanza di un carattere per tick, senza rimisurare il layout quando la lunghezza resta costante.
- Nome automation dal Text integrale; non sostituisce la verifica UIA reale.

## Architettura

`LedMatrixFont.cs`: maschere originali (7 righe di 5 bit, bit 4 = sinistra).
`LedMatrixLayout.cs`: geometria e limite di lavoro, senza dipendenze grafiche.
`LedMatrixDial.cs`: renderer comune, usa DrawEllipse, nessun TextBlock per il
messaggio; un pennello spento riutilizzato e opacità unica per i LED accesi.
Industrial90 applica il renderer a LedMatrixDisplay e LedMarqueeDisplay.
SevenSegmentDisplay e SevenSegmentDial restano invariati.

## M12C5 — confronto e perimetro

![Tavola comparativa M12C4–M12C5](LED_MATRIX_FONT_M12C5.svg)

Tavola derivata direttamente dai bit delle maschere; non è uno screenshot del controllo. La tavola PNG M9J4A sopra rimane il riferimento storico, non viene sovrascritta.

| Input | Prima | M12C5 |
|---|---|---|
| mA / MA | MA / MA | mA / MA |
| mW / MW | MW / MW | mW / MW |
| m³/h | M?/H | m³/h |
| k, n, s, h | K, N, S, H | glifi minuscoli distinti |
| μ / µ | µ / µ | µ / µ (identico) |
| ², ³, ‰, € | ? | quattro glifi distinti |

Il set è deliberatamente limitato alle minuscole richieste in M14: non è un alfabeto minuscolo completo né garantisce tutte le unità SI (per esempio z in Hz resta alias Z). Non c'è parsing contestuale delle unità: le cinque lettere cambiano anche nel testo ordinario. L'host può mantenere didascalie maiuscole esplicite; nessuna trasformazione di Text. Gli esponenti occupano una cella normale, come ogni altro carattere. Nessuna modifica a renderer, pitch, spaziatura, colori, auto-fit o timer.

## Verifica

`M12C5TechnicalGlyphTests.cs`: 16 nuovi casi; `M9LedMatrixFontTests.cs`: 17 regressioni (asserzione degli alias aggiornata soltanto per m/k/n/s/h); `M12C3MarqueeTests.cs`: 19 regressioni. Il launcher `scripts\validate-m12c5.cmd` esegue 52 casi. Verifiche statiche: 89 maschere precedenti identiche, nove nuove maschere distinte da quelle precedenti e fra loro, tutte in 35 bit. SDK assente, nessun risultato .NET o approvazione grafica attribuito. Demo Lamps & LED → Matrix & marquee → TECHNICAL GLYPHS / CASE COMPARISON, due dimensioni, confronto prima/dopo e scorrimento. Verifica visiva differita insieme a C3–C4; nessuna promozione di release.
