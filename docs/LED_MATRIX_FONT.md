# Industrial90 — alfabeto matriciale LED (M9J4A)

## Scopo

Su richiesta utente, il testo del pannello informativo deve essere composto
illuminando i singoli LED verdi o rossi, come uno strumento industriale degli
anni Novanta. Riferimento estetico, non una funzione di sicurezza certificata.

![Specimen deterministico delle maschere](LED_MATRIX_FONT.png)

La tavola è generata dalle maschere effettive del codice, non dal runtime Avalonia.
Non sostituisce un collaudo grafico. Alfabeto originale, nessun font esterno,
nessuna dipendenza aggiuntiva. Non è un file TTF/OTF.

## Contratto

- 5 colonne × 7 righe: 35 diodi per glifo. Un LED per cella, dischi pieni.
- 89 glifi distinti: 26 maiuscole, 10 cifre, 32 simboli ASCII, spazio,
  14 simboli tecnici e 6 lettere accentate italiane (À È É Ì Ò Ù).
  Le 26 minuscole ASCII sono alias delle maiuscole, quindi tutti i 95 caratteri
  ASCII stampabili sono rappresentabili. La proprietà Text resta invariata.
- Simboli tecnici: ° ± × ÷ Ω µ Δ ← → ↑ ↓ ≤ ≥ ≠. µ/μ, ω/Ω, δ/Δ,
  apostrofi e virgolette tipografiche, trattini lunghi, meno Unicode e spazi
  tipografici comuni hanno mapping esplicito; tab/CR/LF diventano spazi.
- Carattere sconosciuto: `?` visibile per code unit UTF-16 (un carattere
  supplementare può quindi mostrare due `?`). Nessuna traslitterazione generica.
- `Font7x9`: stessa forma 5×7 centrata in una cella 7×9 con una riga e colonna
  spenta su ogni lato; NON un secondo alfabeto a risoluzione superiore.
- `CharacterSpacing`: colonne spente fra glifi (0–8). Diodi non accesi e fondo
  scuro visibili; colore attivo e Brightness derivano dall'API esistente.
- Layout orizzontale, proporzioni quadrate, pitch nominale 3,2 DIP, minimo 1,5 DIP;
  riduzione adattiva senza deformazione. Se non entra tutto, massimo 200 celle
  visuali e puntini finali; sotto la dimensione minima non si disegna il testo.
  L'host deve dimensionare il pannello per mostrare i messaggi essenziali.
- Marquee: conserva il contratto di scorrimento esistente, incluso il calcolo
  della capienza stimata; LedMatrixDial usa DisplayText, non il testo intero.
- Nome automation dal Text integrale; non sostituisce la verifica UIA reale.

## Architettura

`LedMatrixFont.cs`: maschere originali (7 righe di 5 bit, bit 4 = sinistra).
`LedMatrixLayout.cs`: geometria e limite di lavoro, senza dipendenze grafiche.
`LedMatrixDial.cs`: renderer comune, usa DrawEllipse, nessun TextBlock per il
messaggio; un pennello spento riutilizzato e opacità unica per i LED accesi.
Industrial90 applica il renderer a LedMatrixDisplay e LedMarqueeDisplay.
SevenSegmentDisplay e SevenSegmentDial restano invariati.

## Verifica

17 casi xUnit predisposti in M9LedMatrixFontTests.cs. Verifiche runtime e UI
ancora aperte; vedi UI-23..25 nella matrice M9_VALIDATION.md. RC1 archiviato,
RC2 corrente. Nessun pacchetto pubblicato. M10A resta il prossimo sviluppo.
