using System.IO.Enumeration;

namespace HashGeneratorV3.Core.Scanning;

/// <summary>
/// Scansione di una cartella in un unico passaggio.
/// Usa <see cref="FileSystemEnumerable{T}"/>: dimensione e data arrivano dalla stessa chiamata di
/// sistema dell'enumerazione, senza creare un <see cref="FileInfo"/> (e relativa syscall) per ogni file.
/// </summary>
public static class FileScanner
{
    /// <summary>Elenca i file di <paramref name="rootFolder"/> applicando i filtri di <paramref name="options"/>.</summary>
    /// <exception cref="DirectoryNotFoundException">La cartella non esiste.</exception>
    public static IReadOnlyList<FileEntry> Scan(
        string rootFolder,
        ScanOptions options,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentException.ThrowIfNullOrWhiteSpace(rootFolder);

        string root = Path.GetFullPath(rootFolder);
        if (!Directory.Exists(root))
            throw new DirectoryNotFoundException($"Cartella non trovata: {root}");

        string[] extensions = ScanOptions.NormalizeExtensions(options.Extensions);
        int rootLength = root.Length;

        var enumerationOptions = new EnumerationOptions
        {
            RecurseSubdirectories = options.IncludeSubfolders,
            // Cartelle/file non accessibili vengono saltati senza interrompere la scansione.
            IgnoreInaccessible = true,
            // Include anche file nascosti e di sistema (come faceva V2).
            AttributesToSkip = 0,
            ReturnSpecialDirectories = false
        };

        var enumerable = new FileSystemEnumerable<FileEntry>(
            root,
            (ref FileSystemEntry entry) =>
            {
                string full = entry.ToFullPath();
                return new FileEntry(full, ToRelative(full, rootLength), entry.Length, entry.LastWriteTimeUtc.UtcDateTime);
            },
            enumerationOptions)
        {
            ShouldIncludePredicate = (ref FileSystemEntry entry) =>
                !entry.IsDirectory && MatchesExtension(entry.FileName, extensions),

            // Non si entra in junction/symlink di cartelle: evita cicli infiniti e doppie scansioni.
            ShouldRecursePredicate = (ref FileSystemEntry entry) =>
                (entry.Attributes & FileAttributes.ReparsePoint) == 0
        };

        var list = new List<FileEntry>();
        foreach (FileEntry entry in enumerable)
        {
            if ((list.Count & 0x3FF) == 0)
                cancellationToken.ThrowIfCancellationRequested();
            list.Add(entry);
        }
        return list;
    }

    private static string ToRelative(string fullPath, int rootLength)
    {
        int start = rootLength;
        while (start < fullPath.Length &&
               (fullPath[start] == Path.DirectorySeparatorChar || fullPath[start] == Path.AltDirectorySeparatorChar))
        {
            start++;
        }
        return fullPath.Substring(start);
    }

    private static bool MatchesExtension(ReadOnlySpan<char> fileName, string[] extensions)
    {
        if (extensions.Length == 0) return true;

        ReadOnlySpan<char> ext = Path.GetExtension(fileName);
        foreach (string candidate in extensions)
        {
            if (MemoryExtensions.Equals(ext, candidate.AsSpan(), StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }
}
