# M12F4G2A — Stati composti di tank e valvole

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


15/12/2026. F4G1 R2: «Tutti i test sono passati» riferito dall'utente, senza log o totale. Baseline 525 file e 524/524 hash verificati. F4G2 è suddiviso in A–E nel [piano macro/meso/micro](ROADMAP.md). Questo incremento riguarda solo tank e valvole.

## Contratto

Tre binding del tema Industrial90 passano da StatusText/PositionStatusText a Reading. I convertitori usano TankReading.State, ValveReading.DisplayState, PositionStatus, PositionQuality ed EndpointMismatch. Non interpretano stringhe inglesi, né dipendono da separatori localizzati. Le proprietà pubbliche conservano il testo neutro completo, compreso il suffisso di qualità; il template conserva il testo breve (es. ENDPOINT MISMATCH → MISMATCH, BELOW RANGE / UNCERTAIN → LOW / UNC, NO POSITION / BAD → BAD). Per un valore non finito con qualità incerta resta NO POSITION in matrice e NO POSITION / UNCERTAIN nel testo completo. Il colore e il modello di valutazione non cambiano. Tank: padding fino a 14 celle preservato; qualità proviene dal catalogo F4G1. Nuove chiavi neutre: 9 Tank, 5 Valve e 9 ValvePosition (6 estese, 3 abbreviate), totale 23. Le risorse inglesi sono identiche alle diciture legacy. Non sono introdotti satelliti né cambio cultura live. Le capacità 14/7/12 celle sono logiche; futuro testo tradotto richiede validazione geometrica. Il vecchio helper VesselReadoutPresentation.Lines rimane per le regressioni storiche; candidato a pulizia F5A, non chiamato dai template correnti. Nessuna nuova API pubblica.

## Collaudo

13 casi nuovi (2 Fact e 11 InlineData): tutti gli stati tank, stato discreto e qualità indipendenti, testo completo e matrice reale per posizione valida/incerta/fuori scala/non disponibile/mismatch. Regressioni F4F1 preesistenti restano identiche e incluse nel launcher. `scripts\validate-m12f4g2a.cmd`: 52 classi, minimo 1.014 esecuzioni; minimo cumulativo atteso 1.924 (1.911 + 13), non PASS. Verifiche statiche soltanto nell'ambiente di preparazione, SDK/PowerShell assenti. Tutti gli attributi grafici, demo, immagini, renderer R5 e logica dominio protetti; il confronto statico non sostituisce le catture reali. F4G2B (permissivi/interlock) è il prossimo micro M12, sospeso fino a CRT11 per la decisione utente 15/12; M13A1 è stato anticipato come proposta documentale; il gate F4G2A precede M13A2, insieme all’approvazione del contratto.
