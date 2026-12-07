# HashGenerator V3 – Documentazione tecnica

Versione documento: 1.0 – riferita a HashGenerator V3.0.0

## 1. Scopo

HashGenerator V3 calcola l'impronta (hash) dei file di una cartella e confronta due cartelle
("vecchia" e "nuova") per individuare file **modificati**, **aggiunti**, **rimossi** o **illeggibili**.
È la riscrittura completa in **WPF** del progetto `HashGeneratorV2` (Windows Forms), con motore
ottimizzato, test automatici e interfaccia **MahApps.Metro** in tema scuro. Il codice V2 e il progetto VB originale
restano nella soluzione, invariati.

## 2. Struttura della soluzione

```
HashGenerator.sln
├─ WindowsApplication1/          (VB, originale – invariato)
├─ HashGeneratorV2/              (WinForms – invariato)
├─ V3.Common.props               versione di .NET dei progetti V3 (un solo punto da modificare)
├─ HashGeneratorV3.Core/         motore + ViewModel (net8.0, nessuna dipendenza UI)
│   ├─ Hashing/                  HashAlgorithmKind, FileHasher
│   ├─ Scanning/                 ScanOptions, FileEntry, FileScanner
│   ├─ Engine/                   FolderHasher, FolderComparer
│   ├─ Models/                   FileHashResult, FolderHashResult, ComparisonItem/Result
│   ├─ Progress/                 ScanProgress, ProgressTracker, SyncProgress
│   ├─ Export/                   ResultExporter (CSV / JSON / testo), CsaExporter (documento CSA xlsx)
│   ├─ Mvvm/                     ObservableObject, RelayCommand, AsyncRelayCommand
│   ├─ Services/                 IDialogService, IClipboardService, IUiDispatcher
│   ├─ ViewModels/               Main, Settings, HashTab, CompareTab, OperationRunner, righe
│   └─ Utilities/                ByteSize
├─ HashGeneratorV3/              applicazione WPF (net8.0-windows): solo View e servizi di piattaforma
│   ├─ Themes/AppTheme.xaml      colori degli stati e ritocchi agli stili MahApps.Metro
│   ├─ MainWindow.xaml(.cs)      finestra unica (MetroWindow) con due schede
│   ├─ MessageDialog.xaml(.cs)   dialogo messaggi (MetroWindow con icona per tipo)
│   └─ Services/WpfServices.cs   dialoghi cartella/file, appunti, dispatcher
├─ HashGeneratorV3.Tests/        test xUnit (net8.0)
└─ docs/                         questa documentazione, manuale, piano di test
```

### Perché `Core` contiene anche i ViewModel
I ViewModel dipendono solo da interfacce (`IDialogService`, `IClipboardService`, `IUiDispatcher`),
mai da tipi WPF. Così **motore e logica della UI si testano su qualsiasi sistema operativo** senza
avviare finestre, e il progetto WPF resta sottile (XAML + implementazioni dei servizi).

## 3. Architettura

```
 View (XAML) ──binding──▶ ViewModel ──▶ Engine (FolderHasher / FolderComparer)
      ▲                      │                    │
      │               IDialogService          FileScanner ─▶ FileHasher
      └─ servizi WPF ◀─ IClipboardService     ProgressTracker ─▶ IProgress
                        IUiDispatcher
```

* **`OperationRunner`** è condiviso dalle due schede: garantisce **una sola operazione alla volta**,
  gestisce `CancellationToken`, esiti (`Completed/Cancelled/Failed`), errori (dialogo + stato) e
  trasforma il progresso del motore in percentuale, testo e velocità (MB/s) per la barra di stato.
* I comandi (`RelayCommand`, `AsyncRelayCommand`) non usano `CommandManager`: lo stato è rinfrescato
  esplicitamente con `RaiseCanExecuteChanged()` (nel Core non esiste WPF).
* Il marshalling verso la UI passa da `IUiDispatcher.Post`; nei test è sostituito da un dispatcher
  immediato, quindi i test sono deterministici.

## 4. Pipeline e ottimizzazioni

### 4.1 Generazione hash (`FolderHasher`)
1. **Scansione unica** (`FileScanner`): `FileSystemEnumerable<T>` restituisce percorso, dimensione e
   data dalla stessa enumerazione, senza creare un `FileInfo` (cioè una chiamata di sistema) per file.
   Il filtro per estensione è un confronto su `ReadOnlySpan<char>` (nessuna regex, nessuna allocazione).
   Junction/symlink di cartelle non vengono attraversati (niente cicli); file e cartelle non accessibili
   sono saltati senza interrompere la scansione.
2. **Hash in parallelo** (`Parallel.ForEachAsync`, grado configurabile): i file **più grandi partono
   per primi** per bilanciare il carico ed evitare che un file enorme resti solo in coda.
3. **Lettura in streaming** (`FileHasher`): blocchi da 1 MiB da `ArrayPool`, `IncrementalHash`,
   `FileOptions.SequentialScan`, `FileShare.ReadWrite | Delete` (si leggono anche file aperti da altri).
   Nessun file viene mai caricato per intero in memoria.
4. **Risultati ordinati** per percorso: output deterministico, indipendente dal parallelismo.

### 4.2 Confronto (`FolderComparer`)
1. Le due cartelle sono **scansionate in parallelo**.
2. Abbinamento per percorso relativo con **dizionario** (O(n)); V2 usava `FirstOrDefault` annidati (O(n²)).
3. **Si legge solo ciò che serve.** Classificazione preliminare dai soli metadati:

| Situazione | Stato | Hash calcolato? |
|---|---|---|
| solo nella cartella nuova | Aggiunto | no |
| solo nella cartella vecchia | Rimosso | no |
| in entrambe, **dimensione diversa** | Modificato | no |
| in entrambe, stessa dimensione | Identico / Modificato | **sì**, su entrambi i file |

   L'opzione *"Hash anche per i file diversi per forza"* (`HashAllFiles`) forza il calcolo anche nei
   primi tre casi, per report completi.
4. Hash in parallelo, file grandi per primi (come in 4.1).
5. Se uno dei due file di una coppia non è leggibile lo stato è **Errore** (con messaggio); l'altro
   file non viene letto inutilmente.

### 4.3 Progresso
`ProgressTracker` aggrega byte e file da più thread con operazioni atomiche e pubblica **al massimo
~10 volte al secondo**, così la UI non è sommersa da notifiche. Il progresso è calcolato sui byte
(aggiornato a ogni blocco letto, quindi si muove anche durante un singolo file enorme).

### 4.4 Confronto con V2

| Aspetto | V2 | V3 |
|---|---|---|
| Lettura file | `File.ReadAllBytes` (intero file in RAM) | streaming a blocchi da 1 MiB |
| Parallelismo | nessuno (`Task.CompletedTask`) | `Parallel.ForEachAsync`, configurabile |
| Abbinamento cartelle | O(n²), `FirstOrDefault` | dizionario O(n) |
| Scansione | `Directory.EnumerateFiles` + `FileInfo` implicite, regex sul percorso | un passaggio con `FileSystemEnumerable`, filtro su span |
| Hash nel confronto | tutti i file di entrambe le cartelle | solo coppie con stessa dimensione |
| Annullamento | assente | `CancellationToken` ovunque, controllato a ogni blocco |
| Errori di lettura | messaggio scritto nel campo hash | campo `Error` separato, stato **Errore** |
| Esito confronto | solo file nuovi/modificati della cartella nuova | anche **rimossi**, identici, errori, con filtri |
| Thread UI | `MessageBox` dal thread di background | tutto il marshalling via `IUiDispatcher` |
| Algoritmi | SHA-256 | MD5, SHA-1, SHA-256, SHA-384, SHA-512 |
| Export | nessuno | CSV, JSON, testo `sha256sum` |
| Test | nessuno | suite xUnit (vedi *Piano di test*) |

> **Cambio di comportamento voluto:** V2 mostrava nel confronto soltanto i file nuovi o modificati
> della cartella "nuova". V3 mostra anche i **rimossi** e, a richiesta, gli **identici**.

## 5. Modello dati

* `ScanOptions` – algoritmo, estensioni, sottocartelle, parallelismo, sensibilità alle maiuscole dei
  percorsi (default: *no* su Windows, *sì* altrove), hash maiuscolo, `HashAllFiles`.
  Le estensioni sono normalizzate (`exe`, `.EXE`, `*.exe` → `.exe`); lista vuota = tutti i file.
* `FileEntry` – `FullPath`, `RelativePath`, `Size`, `LastWriteUtc`.
* `FileHashResult` – `FileEntry` + `Hash` o `Error`.
* `FolderHashResult` – elenco risultati, algoritmo, durata, totali.
* `ComparisonItem` – percorso relativo, `ComparisonStatus` (`Identical|Modified|Added|Removed|Error`),
  hash/dimensioni/date di entrambi i lati (null se assenti o non calcolati), `Error`.
* `ComparisonResult` – elementi, conteggi per stato, `HasDifferences`, `FilesHashed`, `BytesHashed`, durata.

## 6. Interfaccia (MahApps.Metro)

L'interfaccia usa **MahApps.Metro 2.4** (pacchetto NuGet `MahApps.Metro`) e le icone
**MahApps.Metro.IconPacks.Material**. Sono le uniche dipendenze esterne e riguardano solo il
progetto WPF: `Core` e i test non le usano.

Finestra unica (`MetroWindow`): barra del titolo nel colore d'accento con icona e versione a destra,
pannello **Impostazioni** a sinistra (condiviso), due **schede** a destra con sottolineatura della
scheda attiva, barra di stato con progresso e *Annulla*. Anche `MessageDialog` è una `MetroWindow`:
icona e bagliore del bordo cambiano con il tipo di messaggio (informazione, avviso, errore).

* **Tema** – in `App.xaml` si caricano `Controls.xaml`, `Fonts.xaml` e il tema `Dark.Blue`; in
  `App.OnStartup` il tema viene rigenerato con `RuntimeThemeGenerator` (base *Dark*, accento indaco
  `#7C8CFF`, il colore storico dell'app). Se la generazione fallisce resta `Dark.Blue`.
* **Stili** (`Themes/AppTheme.xaml`) – stili impliciti *basati* su quelli MahApps
  (`MahApps.Styles.Button`, `.TextBox`, `.ComboBox`, `.TabItem`, `.DataGrid*`, `.ProgressBar`,
  `.ToolTip`): niente maiuscolo forzato su pulsanti e intestazioni di colonna, altezze uniformi
  (32 px), impostazioni comuni delle tabelle. `PrimaryButton` usa `MahApps.Styles.Button.Square.Accent`;
  le ricerche usano `MahApps.Styles.TextBox.Search` con pulsante di cancellazione. Restano propri
  solo i *chip* (`ChipCheckBox`) e gli stili di colonna (`PathText`, `RightText`, `MonoText`).
* **Colori** – sfondi, bordi e testi vengono dalle risorse dinamiche MahApps
  (`MahApps.Brushes.Gray1…10`, `ThemeForeground`, `Accent`…). Sono definiti in proprio solo i colori
  degli stati del confronto:

| Risorsa | Valore | Uso |
|---|---|---|
| `IdenticalBrush` | `#62C48E` | stato identico |
| `ModifiedBrush` | `#F2B35E` | stato modificato, messaggi di avviso |
| `AddedBrush` | `#4FC3E0` | stato aggiunto |
| `RemovedBrush` | `#F07C7C` | stato rimosso, messaggi di errore |
| `ErrorBrush` | `#C792EA` | stato errore |

Le righe del confronto hanno una tinta trasparente dello stesso colore (`*TintBrush`); la selezione
è quella di MahApps (sulle celle). `SatelliteResourceLanguages=it` evita di copiare nell'output le
risorse delle altre lingue delle librerie.

Gli stati sono distinguibili anche **senza colore** (etichetta testuale nella colonna *Stato*).
Le tabelle usano virtualizzazione di righe e colonne: restano fluide con centinaia di migliaia di righe.
I risultati vengono assegnati alla tabella **in un solo blocco a fine operazione** (non riga per riga),
evitando migliaia di notifiche di collezione.

## 7. Formati di esportazione

* **CSV** – separatore `;`, UTF-8 con BOM (si apre in Excel italiano). Valori che iniziano con
  `= + - @` sono preceduti da `'` per impedire l'esecuzione come formula (*CSV injection*).
  Hash: `RelativePath;SizeBytes;LastWriteUtc;Algorithm;Hash;Error`.
  Confronto: `Status;RelativePath;OldSizeBytes;NewSizeBytes;OldLastWriteUtc;NewLastWriteUtc;OldHash;NewHash;Note`
  (`Status` sempre in inglese: `Identical, Modified, Added, Removed, Error`, per l'elaborazione automatica).
* **JSON** – indentato, proprietà camelCase, enumerazioni come stringhe, valori null omessi.
* **Testo** – per gli hash, righe `hash *percorso/relativo` (percorsi con `/`), verificabili con
  `sha256sum -c file.txt` dalla cartella radice; i file in errore sono omessi. Per il confronto, un
  riepilogo e una riga per file con simbolo (`=`, `M`, `+`, `-`, `!`).

Il formato è scelto dall'estensione del file scelto nel dialogo di salvataggio. L'esportazione
include **tutte** le righe del risultato, non solo quelle visibili con i filtri correnti.

### 7.1 Documento CSA (`CsaExporter`)

Compila un documento CSA esistente (xlsx) con i file `Added` e `Modified` del confronto:
scheda `Processi Utente`, colonne C (percorso di esecuzione), D (nome file), E (SHA-256), dalla riga 6
(la riga 5 è della patch). Comando: `CompareTabViewModel.ExportCsaCommand` (pulsante *Esporta CSA…*).

* **Righe** (`BuildRows`): ordine del confronto. Hash = `NewHash` se il confronto è SHA-256 e l'ha
  calcolato, altrimenti SHA-256 calcolato sul file della cartella nuova (gli aggiunti, e i modificati
  per dimensione diversa, non hanno hash). Eseguito in background con annullamento.
* **Percorso** (`MapExecutionPath`): il primo segmento `app_vassallo` → `C:\Vassallo`, `app_temp` → `C:\temp`,
  confronto case-insensitive, sottocartelle mantenute. Nessuna regola → percorso relativo, `PathMapped = false`
  (l'interfaccia lo segnala). Le regole sono in `PathRules`.
* **Scrittura** (`WriteToWorkbook`): nessuna libreria esterna. Il pacchetto xlsx (zip) viene aperto con
  `System.IO.Compression` e si riscrive **solo** l'XML del foglio, trovato per nome tramite
  `workbook.xml` + relazioni: ActiveX, commenti, grafici, stili e stringhe condivise restano intatti.
  - valori di C:E dalla riga 6 cancellati, attributo `s` (stile) mantenuto;
  - celle scritte come `inlineStr` con lo stile delle celle di riga 6; righe e celle mancanti create in ordine;
    `spans` rimosso dove si aggiungono celle; `dimension` estesa;
  - se si cancella una formula, `calcChain.xml` viene rimosso (relazione e content type compresi): Excel lo ricostruisce.
  - si lavora su una copia temporanea e si sostituisce l'originale solo alla fine: se il file è aperto in Excel
    (`IOException`) o la scheda manca, l'originale non viene toccato.

## 8. Build, test, pubblicazione

Requisiti: **.NET SDK 8** (o successivo) e Windows (per l'app WPF). Core e test sono multipiattaforma.

```powershell
dotnet build HashGenerator.sln -c Release
dotnet test  HashGeneratorV3.Tests -c Release
dotnet run   --project HashGeneratorV3
# eseguibile unico, richiede il runtime .NET 8 desktop installato
dotnet publish HashGeneratorV3 -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true
```

Anche Visual Studio 2022/2026 può aprire `HashGenerator.sln`: V2 e VB restano compilabili come prima.

**Versione di .NET.** V3 è impostato su **.NET 8** (`net8.0` / `net8.0-windows`), la stessa di V2,
perché è supportata da tutte le versioni di Visual Studio 2022. La versione si sceglie in **un solo punto**,
`V3.Common.props` (proprietà `HgTfm`):

| `HgTfm` | Richiede |
|---|---|
| `net8.0` (predefinito) | Visual Studio 2022 o successivo, SDK .NET 8+ |
| `net9.0` | Visual Studio 2022 17.12+ |
| `net10.0` | Visual Studio 2026 (18.0)+ oppure SDK .NET 10 da riga di comando |

.NET 8 e .NET 9 escono dal supporto il **10 novembre 2026**; .NET 10 è la versione LTS corrente. Il codice usa
solo API disponibili in .NET 8, quindi il passaggio a .NET 10 non richiede modifiche ai sorgenti.

## 9. Estendere il progetto

* **Nuovo algoritmo**: aggiungere il valore a `HashAlgorithmKind` e i due `switch` di
  `HashAlgorithmKindExtensions`; compare automaticamente nella lista dell'interfaccia.
* **Nuovo formato di export**: aggiungere un valore a `ExportFormat` e i rami in `ResultExporter`.
* **Altri filtri** (es. dimensione, data): estendere `ScanOptions` e il predicato in `FileScanner.Scan`.
* **Localizzazione**: le stringhe sono nei ViewModel e in `MainWindow.xaml`; spostarle in `.resx`
  è il passo naturale.

## 10. Limiti noti e possibili evoluzioni

* Il confronto è per **percorso relativo**: un file spostato/rinominato appare come rimosso + aggiunto.
  Evoluzione: rilevamento di spostamenti per hash uguale.
* Su **dischi meccanici** il parallelismo alto può rallentare (letture concorrenti): usare *1*.
* Hash di file di rete molto lenti: nessun *timeout* per singolo file (si può annullare l'operazione).
* Non esistono ancora: salvataggio delle impostazioni tra le sessioni, verifica di una cartella contro
  un file di checksum esportato, hash incrementale con cache (data + dimensione).
* L'accesso a file protetti da blocco esclusivo produce lo stato **Errore** (non si tenta il Volume Shadow Copy).

## 11. Stato di verifica

Il codice di questa versione è stato scritto e **revisionato staticamente** in un ambiente privo di
.NET SDK e di Windows: **non è stato compilato né eseguito lì**. Prima del rilascio eseguire
`dotnet build` e `dotnet test`, e la checklist manuale in `Piano-di-Test.md` (la parte WPF in particolare).
Eventuali errori di compilazione residui sono attesi al massimo come correzioni puntuali di sintassi.
