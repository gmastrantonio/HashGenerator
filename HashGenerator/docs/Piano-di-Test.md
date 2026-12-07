# HashGenerator V3 – Piano di test

## 1. Test automatici (xUnit – `HashGeneratorV3.Tests`)

Esecuzione: `dotnet test HashGeneratorV3.Tests -c Release`.
I test usano cartelle temporanee reali (create e rimosse a ogni test) e non toccano altro sul disco.
Core e ViewModel non dipendono da WPF: la suite gira anche su Linux/macOS.

| File | Area | Casi principali |
|---|---|---|
| `FileHasherTests` | Hash di un file | vettori standard "abc" per MD5, SHA-1/256/384/512; file vuoto; file > 1 MiB (3,5 MiB, più letture) confrontato con l'implementazione di riferimento; byte riportati = dimensione file; annullamento; file mancante; lettura di file aperto in scrittura da altri |
| `ScanOptionsAndScannerTests` | Opzioni e scansione | normalizzazione estensioni (`EXE`, `*.dll`, duplicati, vuoti); parallelismo automatico/esplicito; comparatore percorsi; scansione ricorsiva con percorsi relativi; senza sottocartelle; filtro estensioni insensibile alle maiuscole; file senza estensione; file nascosti; cartella vuota/mancante; radice con separatore finale; annullamento |
| `FolderHasherTests` | Hash di cartella | hash corretti; ordinamento deterministico; filtro estensioni; hash maiuscolo; lunghezza per algoritmo; cartella vuota/mancante; risultato identico con parallelismo 1 e 8 (40 file); annullamento; progresso che termina a 100% con totali corretti; file illeggibile → errore senza interrompere gli altri (solo Unix non-root) |
| `FolderComparerTests` | Confronto | cartelle identiche; stessa dimensione/contenuto diverso → Modificato con due hash; **dimensione diversa → Modificato senza leggere i file**; `HashAllFiles`; aggiunti/rimossi non hashati; **solo le coppie con stessa dimensione sono hashate** (conteggio `FilesHashed`); filtro estensioni; percorsi insensibili/sensibili alle maiuscole; cartelle vuote; stessa cartella contro se stessa; ordinamento; scenario misto con 60+ file e parallelismo 4 (conteggi coerenti); cartella mancante; annullamento; progresso finale |
| `ResultExporterTests` | Export | formato dall'estensione; CSV (intestazione, righe, escaping di `;` e `"`, protezione da formule, righe in errore); testo `sha256sum` con `/` e senza errori; JSON valido, enum come stringhe, null omessi; confronto CSV/testo/JSON; BOM UTF-8 solo per CSV |
| `CsaExporterTests` | Documento CSA | mappatura `app_vassallo` → `C:\Vassallo` e `app_temp` → `C:\temp` (maiuscole, `/`, sottocartelle, nessuna regola); solo aggiunti e modificati; SHA-256 calcolato se manca o se il confronto usa un altro algoritmo; scrittura dalla riga 6 con riga 5 intatta, stile di riga 6, valori vecchi cancellati, colonna G e altre parti del pacchetto invariate; righe oltre il modello create in ordine con `dimension` estesa; `calcChain` rimosso se si cancella una formula; scheda mancante e file bloccato → errore e originale invariato |
| `ByteSizeTests` | Formattazione | 0 B, 999 B, 1.0 KB, 1.5 KB, MB, GB, valori negativi |
| `ViewModelTests` | Logica UI | **Settings**: default, fusione preset + estensioni libere, "tutti i file", notifiche, mapping opzioni. **Comandi**: `RelayCommand`, anti-rientranza di `AsyncRelayCommand`, notifiche. **HashTab**: abilitazione comando, generazione, cartella inesistente (avviso, nessuna eccezione), percorso tra virgolette, ricerca per percorso/hash, copia, esportazione, annullo del dialogo, pulizia, Sfoglia. **CompareTab**: abilitazione, conteggi, identici nascosti di default, filtri di stato, ricerca, messaggio "nessuna differenza", cartella mancante, scambio, righe (testo stato, note), esportazione, **Esporta CSA** (scrittura, avviso percorsi non mappati, nessuna differenza, dialogo annullato), copia, pulizia. **OperationRunner**: stato occupato, errori → dialogo, annullamento, rifiuto di una seconda operazione |

Totale: 108 metodi di test (le `Theory` generano più esecuzioni, quindi i casi eseguiti sono di più).

### Non coperto dai test automatici
Aspetto grafico, layout, template del tema, binding XAML, drag & drop, dialoghi di sistema,
tema MahApps.Metro: richiedono una sessione Windows interattiva → checklist §2.

## 2. Checklist di collaudo manuale (UI WPF)

Eseguire su Windows 10/11 con la build Release. Segnare ✔ / ✘.

**Avvio e aspetto**
- [ ] L'app si avvia senza errori; icona in barra e nella finestra.
- [ ] Sfondo scuro uniforme; barra del titolo MahApps nel colore d'accento indaco con la versione (v3.0.0) a destra.
- [ ] Nessun elemento "chiaro" residuo: menu a tendina, scrollbar (anche l'angolo), tooltip, menu contestuale delle caselle di testo, dialoghi.
- [ ] Testo leggibile ovunque; focus da tastiera visibile (Tab).
- [ ] Ridimensionamento fino a 1000×620 senza tagli; a 150% di scalatura DPI senza sovrapposizioni.

**Impostazioni**
- [ ] Elenco algoritmi con SHA-256 preselezionato.
- [ ] "Tutti i file" attivo → pillole e casella estensioni disabilitate; disattivandolo si abilitano.
- [ ] Le pillole si accendono/spengono; il menu Parallelismo mostra "Automatico".

**Scheda Genera hash**
- [ ] *Genera hash* disabilitato a percorso vuoto; abilitato appena si scrive.
- [ ] Sfoglia… apre il selettore cartelle; il percorso si compila.
- [ ] Trascinare una cartella dall'Esplora risorse sulla casella: il percorso si compila.
- [ ] Hash di una cartella con ~10 file: confrontare 2–3 hash con `Get-FileHash -Algorithm SHA256`.
- [ ] Barra: indeterminata in scansione, poi percentuale; testo con file, byte e MB/s; durante un file molto grande si muove comunque.
- [ ] **F5** avvia, **Esc**/Annulla interrompe (stato "Operazione annullata", UI di nuovo utilizzabile).
- [ ] Con una cartella di decine di migliaia di file la UI resta fluida e la tabella scorre bene.
- [ ] Ricerca per parte di percorso e per parte di hash; Copia hash (incolla in Blocco note); Esporta in CSV/JSON/TXT; Pulisci.
- [ ] CSV aperto in Excel: colonne separate correttamente, accenti corretti.
- [ ] File non leggibile (es. bloccato da un altro programma) → riga con "Errore: …" in rosso, le altre righe restano.

**Scheda Confronta cartelle**
- [ ] *Confronta* abilitato solo con entrambi i percorsi; ⇅ scambia.
- [ ] Preparare due cartelle: un file identico, uno modificato (stessa lunghezza), uno modificato (lunghezza diversa), uno aggiunto, uno rimosso → conteggi e colori corretti; "Dimensione diversa" in Note.
- [ ] Pillole: nascondere/mostrare gli stati; *Identici* nascosto di default.
- [ ] Hash abbreviato con tooltip completo.
- [ ] Cartelle identiche → "Nessuna differenza: le cartelle coincidono."
- [ ] Selezione riga: colore di selezione visibile sopra la tinta di stato.
- [ ] Esporta… (CSV/JSON/TXT) contiene anche le righe nascoste dai filtri.
- [ ] Esporta CSA… su una copia del documento CSA: aggiunti e modificati dalla riga 6 (C percorso `C:\Vassallo\…` / `C:\temp\…`, D nome, E SHA-256), riga 5 e legenda intatte; Excel apre il file senza chiedere riparazioni.
- [ ] Esporta CSA… con il documento aperto in Excel → messaggio "chiudilo e riprova", file invariato.
- [ ] Avviare un confronto e premere Annulla a metà.
- [ ] Opzione "Hash anche per i file diversi per forza": compaiono gli hash di aggiunti/rimossi.

**Robustezza**
- [ ] Percorso inesistente → dialogo scuro di avviso, nessun crash.
- [ ] Cartella di sistema con sottocartelle non accessibili: scansione completata senza errori fatali.
- [ ] Avviare due operazioni di seguito rapidamente: la seconda è bloccata finché la prima non termina.

## 3. Misura delle prestazioni (facoltativa)

Per quantificare il guadagno rispetto a V2 sul proprio hardware:

1. Preparare due cartelle di prova (es. 20.000 file piccoli e 5 file da 1–2 GB), con ~1% di file modificati.
2. Eseguire il confronto in V2 e in V3 (cache di Windows "fredda": riavviare o usare `RAMMap`), annotando tempo e picco di memoria (Gestione attività).
3. Ripetere in V3 con *Parallelismo* 1, 2, 4, 8 e, se serve, con *Hash anche per i file diversi per forza* attivo.

Attesi qualitativamente: memoria stabile (V2 caricava interi file in RAM) e tempi inferiori sul confronto,
perché i file aggiunti/rimossi/di dimensione diversa non vengono letti.
Non sono riportati valori numerici perché dipendono da disco, CPU e contenuto.
