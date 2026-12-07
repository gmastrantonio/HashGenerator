# HashGenerator
# created by Michele Tamma 

Strumento per calcolare gli hash dei file di una cartella e confrontare due cartelle.

| Progetto | Descrizione |
|---|---|
| `HashGenerator/WindowsApplication1` | Versione originale (VB) |
| `HashGenerator/HashGeneratorV2` | Versione WinForms |
| **`HashGenerator/HashGeneratorV3`** | **Versione WPF (MahApps.Metro), tema scuro, motore ottimizzato** |
| `HashGenerator/HashGeneratorV3.Core` | Motore (hash, scansione, confronto, export) e ViewModel |
| `HashGenerator/HashGeneratorV3.Tests` | Test automatici xUnit |

Documentazione in [`HashGenerator/docs`](HashGenerator/docs):

* [Manuale d'uso](HashGenerator/docs/Manuale-Utente.md)
* [Documentazione tecnica](HashGenerator/docs/Documentazione-Tecnica.md)
* [Piano di test](HashGenerator/docs/Piano-di-Test.md)

Avvio rapido (richiede .NET SDK 8 o successivo), dalla cartella `HashGenerator`:

```powershell
dotnet build HashGenerator.sln -c Release
dotnet test  HashGeneratorV3.Tests -c Release
dotnet run   --project HashGeneratorV3

# Eseguibile unico in HashGeneratorV3/bin/publish/HashGeneratorV3.exe
# (richiede .NET Desktop Runtime 8 sulla macchina di destinazione)
dotnet publish HashGeneratorV3 -p:PublishProfile=SingleFile
```
