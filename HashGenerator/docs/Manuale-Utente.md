# HashGenerator V3 – Manuale d'uso

## 1. A cosa serve

HashGenerator calcola l'**impronta digitale (hash)** dei file: una stringa che cambia se anche un solo
byte del file cambia. Con questa puoi:

* **Genera hash** – ottenere l'elenco hash di tutti i file di una cartella (es. per documentare una
  consegna o verificare in seguito che nulla sia stato alterato);
* **Confronta cartelle** – confrontare una cartella *vecchia* (riferimento) con una *nuova* e vedere
  quali file sono **modificati, aggiunti, rimossi** o non leggibili.

## 2. Requisiti e avvio

* Windows 10 (20H1 o successivo) o Windows 11, 64 bit.
* **Runtime .NET 8 Desktop** installato (se manca, Windows propone il download al primo avvio).
* Nessuna installazione: avviare `HashGeneratorV3.exe`.

## 3. La finestra

```
┌───────────────────────────────────────────────────────────────────────────┐
│ HashGenerator  v3.0.0                                                     │
├──────────────┬────────────────────────────────────────────────────────────┤
│ Algoritmo    │  [ Genera hash ]  [ Confronta cartelle ]                   │
│ File da      │  ┌──────────────────────────────────────────────────────┐  │
│ includere    │  │ cartella/e + pulsanti  (Sfoglia…, azione principale) │  │
│ Opzioni      │  │ filtri e ricerca                                     │  │
│ Parallelismo │  │ tabella dei risultati                                │  │
│              │  └──────────────────────────────────────────────────────┘  │
├──────────────┴────────────────────────────────────────────────────────────┤
│ Stato · avanzamento file/byte/velocità · barra · [Annulla]                │
└───────────────────────────────────────────────────────────────────────────┘
```

Il pannello **Impostazioni** a sinistra vale per entrambe le schede.

## 4. Impostazioni

| Impostazione | Significato |
|---|---|
| **Algoritmo** | SHA-256 (predefinito, consigliato). MD5 e SHA-1 sono più veloci ma adatti solo a controlli di integrità non di sicurezza. SHA-384/512 per esigenze particolari. |
| **Tutti i file** | Attivo: nessun filtro. Disattivo: si usano i filtri sotto. |
| **Estensioni** (exe, dll, bat, cmd, ps1, reg, msi) | Seleziona i tipi di file da includere. |
| **Altre estensioni** | Elenco libero separato da virgola, es. `config, ini`. Si accetta `ini`, `.ini` o `*.ini`. |
| **Includi sottocartelle** | Se disattivo si elabora solo il primo livello. |
| **Hash maiuscolo** | Mostra l'hash con lettere A–F. Non cambia il confronto. |
| **Hash anche per i file diversi per forza** | Solo confronto. Calcola l'hash pure di file aggiunti, rimossi o di dimensione diversa. Più lento; utile per report completi. |
| **Parallelismo** | Quanti file leggere insieme. *Automatico* va bene quasi sempre; su **disco meccanico (HDD) scegli 1**. |

Se "Tutti i file" è disattivo **e** non è selezionata alcuna estensione, vengono elaborati tutti i file.

## 5. Scheda «Genera hash»

1. Scrivi il percorso, **trascina** una cartella sulla casella oppure premi **Sfoglia…**
2. Premi **Genera hash** (oppure **F5**).
3. Durante il calcolo la barra di stato mostra file elaborati, dati letti e velocità. **Annulla** (o **Esc**) interrompe.
4. La tabella mostra percorso relativo, dimensione e hash. Se un file non si può leggere compare
   "Errore: …" in rosso al posto dell'hash.

Strumenti sulla tabella:

* **Casella di ricerca** – filtra per parte del percorso **o dell'hash**.
* **Copia hash** – copia negli appunti le righe visibili nel formato `hash  percorso`.
* **Esporta…** – salva tutti i risultati (vedi §7).
* **Pulisci** – svuota i risultati.
* Clic sull'intestazione di colonna per ordinare; trascina il bordo per ridimensionare;
  **Ctrl+C** copia le righe selezionate.

## 6. Scheda «Confronta cartelle»

1. Indica la cartella **Vecchia** (il riferimento: ciò che ritieni corretto) e la **Nuova** (quella da verificare).
   Il pulsante **⇅** le scambia.
2. Premi **Confronta** (o **F5**).
3. Leggi l'esito sotto la tabella, ad esempio *"12 differenze rilevate"* oppure *"Nessuna differenza: le cartelle coincidono."*

### Significato degli stati

| Stato | Colore | Significato |
|---|---|---|
| **Modificato** | ambra | Il file esiste in entrambe le cartelle ma il contenuto è diverso. Se le dimensioni differiscono la colonna *Note* indica "Dimensione diversa" e l'hash non viene calcolato (non serve). |
| **Aggiunto** | azzurro | Presente solo nella cartella *Nuova*. |
| **Rimosso** | corallo | Presente solo nella cartella *Vecchia*. |
| **Errore** | viola | Uno dei due file non è leggibile (es. permessi, file bloccato): vedi *Note*. |
| **Identico** | verde | Stesso percorso e stesso hash. Nascosto di default. |

### Filtri e azioni
* Le "pillole" **Modificati / Aggiunti / Rimossi / Errori / Identici** mostrano il numero di file per stato
  e, cliccandole, mostrano o nascondono quelle righe.
* La casella di ricerca filtra per percorso.
* **Copia percorsi** copia i percorsi delle righe visibili (utile per preparare un pacchetto di aggiornamento).
* **Esporta…** salva l'intero confronto (anche le righe nascoste dai filtri).
* **Esporta CSA…** scrive i file aggiunti e modificati nel documento CSA (vedi §7.1).
* Passa il mouse su un hash abbreviato per vederlo per intero.

> **Nota:** il confronto è per **percorso relativo**. Un file rinominato o spostato compare come
> *Rimosso* (vecchio nome) + *Aggiunto* (nuovo nome).

## 7. Esportare i risultati

Nel dialogo di salvataggio scegli il tipo di file:

| Tipo | Quando usarlo |
|---|---|
| **CSV** (`.csv`) | Per Excel (separatore `;`, codifica UTF-8 con BOM). |
| **JSON** (`.json`) | Per altri programmi o script. |
| **Testo** (`.txt`) | Hash: formato `hash *percorso`, verificabile con `sha256sum -c` (Linux/WSL/Git Bash) dalla cartella radice. Confronto: riepilogo leggibile con simboli `= M + - !`. |

Nel CSV i valori che iniziano con `=`, `+`, `-` o `@` sono preceduti da un apice `'` per sicurezza:
Excel non li interpreterà come formule.

### 7.1 Esportare nel documento CSA

Nella scheda **Confronta cartelle**, dopo il confronto, **Esporta CSA…** compila il documento CSA
(es. `CSA_W10_V21.xlsx`) con i file **aggiunti** e **modificati** rilevati:

1. Chiudi il documento in Excel (se è aperto non può essere salvato).
2. Premi **Esporta CSA…** e scegli il file `.xlsx`.
3. Nella scheda **Processi Utente** il programma scrive, dalla **riga 6** in giù:

| Colonna | Contenuto |
|---|---|
| **C** – Path di esecuzione | Percorso sulla macchina, ricavato dal percorso nel confronto (vedi sotto). |
| **D** – Nome file | Nome del file. |
| **E** – Hash SHA256 | SHA-256 del file nella cartella **nuova**. |

Conversione del percorso (maiuscole/minuscole indifferenti, le sottocartelle restano):

| Nel confronto | Nel documento |
|---|---|
| `…\app_vassallo\AACS_AurigaAtmControlService.exe` | `C:\Vassallo\AACS_AurigaAtmControlService.exe` |
| `…\app_temp\addPci.cmd` | `C:\temp\addPci.cmd` |

* La **riga 5** è riservata alla patch e non viene toccata.
* I valori già presenti in C, D, E dalla riga 6 in giù vengono **sostituiti**; formattazione, legenda e
  il resto del documento restano invariati.
* L'esportazione non dipende dai filtri: include sempre tutti gli aggiunti e i modificati.
* Lo SHA-256 viene calcolato anche se il confronto è stato fatto con un altro algoritmo.
* I file fuori da `app_vassallo` e `app_temp` vengono scritti con il percorso relativo e segnalati in un
  avviso: correggili a mano nel documento.

## 8. Scorciatoie

| Tasto | Azione |
|---|---|
| **F5** | Esegue l'operazione della scheda attiva |
| **Esc** | Annulla l'operazione in corso |
| **Ctrl+C** | Copia le righe selezionate della tabella |

## 9. Consigli per prestazioni e affidabilità

* Per cartelle grandi, **filtra per estensione** se ti servono solo certi tipi di file.
* Nel confronto lascia disattivo *"Hash anche per i file diversi per forza"*: così i file aggiunti,
  rimossi o di dimensione diversa non vengono nemmeno letti.
* Su **HDD** imposta *Parallelismo = 1*; su SSD/NVMe lascia *Automatico*.
* Per confrontare due **copie** della stessa cartella (es. backup) usa lo stesso algoritmo e nessun filtro.
* Chiudi i programmi che tengono file aperti in modo esclusivo: appariranno come *Errore*.
* L'hash dimostra che il contenuto è uguale o diverso, **non** chi lo ha prodotto: per la firma serve altro.

## 10. Risoluzione dei problemi

| Sintomo | Causa probabile / rimedio |
|---|---|
| Il programma non si avvia | Manca il runtime .NET 8 Desktop: installarlo da dotnet.microsoft.com. |
| "La cartella indicata non esiste" | Percorso errato o unità di rete non connessa. Anche virgolette attorno al percorso sono tollerate. |
| Pulsante *Genera hash* / *Confronta* grigio | Manca un percorso, oppure è già in corso un'operazione. |
| Molti "Errore: Accesso negato" | Permessi insufficienti: avviare con un utente che può leggere la cartella. |
| Tutto "Aggiunto/Rimosso" tra due cartelle apparentemente uguali | I percorsi relativi non coincidono: controlla di aver scelto le cartelle radice corrette. |
| Lentezza su disco meccanico | Imposta *Parallelismo = 1*. |
| Titolo della finestra chiaro | Windows 10 precedente alla 20H1: solo estetica. |
| *Esporta CSA* : "probabilmente è aperto in Excel" | Chiudi il documento in Excel e riprova: il file non è stato modificato. |
| *Esporta CSA* : "non contiene la scheda Processi Utente" | Hai scelto un file diverso dal documento CSA. |
| Nessuna riga dopo il confronto | Tutti i file sono identici (le righe *Identici* sono nascoste): attiva la pillola *Identici*. |

## 11. Glossario

* **Hash** – "impronta" di lunghezza fissa calcolata dal contenuto di un file.
* **Percorso relativo** – percorso del file a partire dalla cartella scelta (es. `bin\app.dll`).
* **Cartella vecchia / nuova** – riferimento e oggetto della verifica.
* **Parallelismo** – numero di file elaborati contemporaneamente.
