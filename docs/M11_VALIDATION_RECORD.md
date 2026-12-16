# Registro di validazione — M11A5C / HANDOFF R1

> Comandi storici: i launcher specifici di lotto qui citati sono stati ritirati in CRT11 FIX1 C1. Per i test usare `scripts/validate.cmd` (gate completo) o `scripts/validate.cmd tests`; per le diagnostiche usare `scripts/run.cmd` con i flag documentati in [PROJECT_HANDOFF.md](PROJECT_HANDOFF.md). I conteggi e le evidenze del lotto restano storici.


> Registro storico della baseline indicata. Stato operativo corrente in [VALIDATION_STATUS.md](VALIDATION_STATUS.md); non ripetere un gate già confermato per il solo handoff.

> M12 PLAN R1: l'approvazione dell'audit e della roadmap non modifica il risultato storico A5C né aggiunge esiti di test. Le evidenze originali locali restano non ricevute; acquisirle quando disponibili, senza bloccare la pianificazione M12. Vedi [registro M12](M12_AUDIT_DECISIONS.md).


## Provenienza e perimetro

13/12/2026, conferma diretta dell’utente: «Test passati e validato.»
Il risultato è registrato come PASS riferito per la suite cumulativa e il gate automatico, non come esecuzione autonoma o verifica dei log. Non ripetere il collaudo solo per il cambio chat.

| Evidenza | Stato |
|---|---|
| A5B, run 20261213-220454-7c9aa2de | Log parziale trascritto dall’utente: build 0 warning/0 errori; 1.038 totali, 1.033 pass, 5 fail, 0 skipped; stop prima di pack |
| A5C, test e validazione | PASS riferito dall’utente; conteggio finale e identificativo run non comunicati |
| Cattura IndustrialKnob | Prerequisito del gate; risultato positivo implicato dalla conferma, PNG e hash originali non ricevuti |
| Restore/build/pack/consumer | Inclusi nel gate dichiarato superato; log e checksum finali non ricevuti |
| Manuale e DPI, benchmark, approvazione stabile | Aperti; nessun PASS attribuito |

## Identità della fonte documentale

- ZIP di partenza: `IndustrialControls_M11A5C_TestIsolation_Headless_FIX_COMPLETO.zip`.
- SHA-256 ZIP: `3a41b1e5d3f4b159a4e8dbafa62dd05ceee28a4cee2895339a26fbf2ca4815a9`.
- SHA-256 manifest A5C pre-cattura: `a29c2f50a78b11b73a4e128d987c2f62678adf7ad233884cda93dd16af329a30`.
- Versione 1.2.0-dev.1. Il nuovo handoff modifica solo documentazione e manifest. Non è byte-identico alla cartella Windows validata post-cattura.

## Evidenze da preservare quando disponibili

Dalla cartella locale validata conservare `screenshot/controls/IndustrialKnob.png`, `README.md` post-cattura, `SHA256SUMS.txt`, l’intera esecuzione positiva in `artifacts/m11-catalog-capture/<run>/` e `artifacts/m10-package-validation/<run>/`, con `source-manifest.sha256`, `status.txt`, log e `packages.sha256`. Non sostituire i log con risultati sintetici. Il presente ZIP non contiene questi file locali. Non copiare il manifest precedente sopra file documentali nuovi.

## Riproducibilità

Se si estrae il nuovo ZIP per un nuovo gate, il marker README resta volutamente presente e il PNG non viene inventato. Eseguire prima `scripts\capture-m11-catalog.cmd`, poi `scripts\validate.cmd`. Il gate deve restare rigoroso. Per il solo cambio chat è sufficiente la conferma utente già registrata. La versione stabile richiede decisione esplicita e validazione della relativa identità.
