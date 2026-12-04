using HashGeneratorV3.Core.Hashing;

namespace HashGeneratorV3.Core.Scanning;

/// <summary>Opzioni di scansione/hash condivise da generazione hash e confronto.</summary>
public sealed class ScanOptions
{
    /// <summary>Algoritmo di hash. Default: SHA-256.</summary>
    public HashAlgorithmKind Algorithm { get; init; } = HashAlgorithmKind.Sha256;

    /// <summary>Estensioni da includere (es. ".exe", "dll"). Vuoto = tutti i file.</summary>
    public IReadOnlyList<string> Extensions { get; init; } = Array.Empty<string>();

    /// <summary>Se true scende nelle sottocartelle.</summary>
    public bool IncludeSubfolders { get; init; } = true;

    /// <summary>Numero massimo di file elaborati in parallelo. 0 = automatico.</summary>
    public int MaxDegreeOfParallelism { get; init; }

    /// <summary>
    /// Se true i percorsi relativi sono confrontati rispettando maiuscole/minuscole.
    /// Default: false su Windows, true altrove.
    /// </summary>
    public bool CaseSensitivePaths { get; init; } = !OperatingSystem.IsWindows();

    /// <summary>Se true gli hash sono prodotti in esadecimale maiuscolo.</summary>
    public bool UppercaseHex { get; init; }

    /// <summary>
    /// Solo confronto: calcola l'hash anche per i file senza corrispondenza o con dimensione diversa
    /// (di norma inutile: sono già "diversi"). Utile per report completi.
    /// </summary>
    public bool HashAllFiles { get; init; }

    /// <summary>Parallelismo effettivo (automatico = n. core, tra 1 e 8).</summary>
    public int EffectiveParallelism =>
        MaxDegreeOfParallelism > 0 ? MaxDegreeOfParallelism : Math.Clamp(Environment.ProcessorCount, 1, 8);

    /// <summary>Comparatore dei percorsi relativi coerente con <see cref="CaseSensitivePaths"/>.</summary>
    public StringComparer PathComparer =>
        CaseSensitivePaths ? StringComparer.Ordinal : StringComparer.OrdinalIgnoreCase;

    /// <summary>
    /// Normalizza un elenco di estensioni: minuscole, punto iniziale, senza duplicati.
    /// Accetta "exe", ".exe" e "*.exe".
    /// </summary>
    public static string[] NormalizeExtensions(IEnumerable<string>? raw)
    {
        if (raw is null) return Array.Empty<string>();

        var result = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string item in raw)
        {
            if (string.IsNullOrWhiteSpace(item)) continue;

            string ext = item.Trim().TrimStart('*').ToLowerInvariant();
            if (ext.Length == 0 || ext == ".") continue;
            if (ext[0] != '.') ext = "." + ext;

            if (seen.Add(ext)) result.Add(ext);
        }
        return result.ToArray();
    }
}
