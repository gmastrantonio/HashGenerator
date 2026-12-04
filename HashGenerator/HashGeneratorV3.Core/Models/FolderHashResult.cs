using HashGeneratorV3.Core.Hashing;

namespace HashGeneratorV3.Core.Models;

/// <summary>Risultato della generazione hash su una cartella.</summary>
public sealed class FolderHashResult
{
    public FolderHashResult(string rootFolder, HashAlgorithmKind algorithm, IReadOnlyList<FileHashResult> items, TimeSpan duration)
    {
        RootFolder = rootFolder;
        Algorithm = algorithm;
        Items = items;
        Duration = duration;
        GeneratedAtUtc = DateTime.UtcNow;
    }

    public string RootFolder { get; }
    public HashAlgorithmKind Algorithm { get; }
    public IReadOnlyList<FileHashResult> Items { get; }
    public TimeSpan Duration { get; }
    public DateTime GeneratedAtUtc { get; }

    public int FileCount => Items.Count;
    public int ErrorCount => Items.Count(i => !i.IsSuccess);
    public long TotalBytes => Items.Sum(i => i.Size);
}
