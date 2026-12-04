namespace HashGeneratorV3.Core.Scanning;

/// <summary>File trovato dalla scansione (solo metadati, hash non ancora calcolato).</summary>
/// <param name="FullPath">Percorso completo.</param>
/// <param name="RelativePath">Percorso relativo alla cartella radice.</param>
/// <param name="Size">Dimensione in byte.</param>
/// <param name="LastWriteUtc">Ultima modifica (UTC).</param>
public sealed record FileEntry(string FullPath, string RelativePath, long Size, DateTime LastWriteUtc);
