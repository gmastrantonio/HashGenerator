using HashGeneratorV3.Core.Hashing;

namespace HashGeneratorV3.Core.Models;

public enum ComparisonStatus
{
    /// <summary>Presente in entrambe le cartelle con lo stesso hash.</summary>
    Identical = 0,
    /// <summary>Presente in entrambe ma con contenuto diverso.</summary>
    Modified = 1,
    /// <summary>Presente solo nella cartella nuova.</summary>
    Added = 2,
    /// <summary>Presente solo nella cartella vecchia.</summary>
    Removed = 3,
    /// <summary>Impossibile leggere uno dei due file.</summary>
    Error = 4
}

/// <summary>Riga del confronto. Gli hash possono essere null se il calcolo non era necessario.</summary>
public sealed record ComparisonItem(
    string RelativePath,
    ComparisonStatus Status,
    string? OldHash,
    string? NewHash,
    long? OldSize,
    long? NewSize,
    DateTime? OldLastWriteUtc,
    DateTime? NewLastWriteUtc,
    string? Error);

/// <summary>Risultato completo del confronto tra due cartelle.</summary>
public sealed class ComparisonResult
{
    private readonly int[] _counts = new int[5];

    public ComparisonResult(
        string oldFolder,
        string newFolder,
        HashAlgorithmKind algorithm,
        IReadOnlyList<ComparisonItem> items,
        TimeSpan duration,
        int filesHashed,
        long bytesHashed)
    {
        OldFolder = oldFolder;
        NewFolder = newFolder;
        Algorithm = algorithm;
        Items = items;
        Duration = duration;
        FilesHashed = filesHashed;
        BytesHashed = bytesHashed;
        GeneratedAtUtc = DateTime.UtcNow;
        foreach (ComparisonItem item in items)
            _counts[(int)item.Status]++;
    }

    public string OldFolder { get; }
    public string NewFolder { get; }
    public HashAlgorithmKind Algorithm { get; }
    public IReadOnlyList<ComparisonItem> Items { get; }
    public TimeSpan Duration { get; }
    public DateTime GeneratedAtUtc { get; }

    /// <summary>File effettivamente letti e hashati (le scorciatoie per dimensione non contano).</summary>
    public int FilesHashed { get; }
    public long BytesHashed { get; }

    public int Count(ComparisonStatus status) => _counts[(int)status];
    public int IdenticalCount => Count(ComparisonStatus.Identical);
    public int ModifiedCount => Count(ComparisonStatus.Modified);
    public int AddedCount => Count(ComparisonStatus.Added);
    public int RemovedCount => Count(ComparisonStatus.Removed);
    public int ErrorCount => Count(ComparisonStatus.Error);

    public bool HasDifferences => Items.Count - IdenticalCount > 0;
}
