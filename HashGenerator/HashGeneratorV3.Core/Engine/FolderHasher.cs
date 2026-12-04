using System.Diagnostics;
using HashGeneratorV3.Core.Hashing;
using HashGeneratorV3.Core.Models;
using HashGeneratorV3.Core.Progress;
using HashGeneratorV3.Core.Scanning;

namespace HashGeneratorV3.Core.Engine;

/// <summary>
/// Genera l'hash di tutti i file di una cartella.
/// Pipeline: scansione unica (metadati) -> hash in parallelo (file più grandi per primi)
/// -> ordinamento deterministico dei risultati.
/// </summary>
public sealed class FolderHasher
{
    public async Task<FolderHashResult> HashFolderAsync(
        string rootFolder,
        ScanOptions? options = null,
        IProgress<ScanProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        options ??= new ScanOptions();
        var stopwatch = Stopwatch.StartNew();

        progress?.Report(new ScanProgress(ScanPhase.Scanning, 0, 0, 0, 0));

        // La scansione è I/O sincrono: va fuori dal thread chiamante (che può essere quello della UI).
        IReadOnlyList<FileEntry> entries = await Task
            .Run(() => FileScanner.Scan(rootFolder, options, cancellationToken), cancellationToken)
            .ConfigureAwait(false);

        long totalBytes = 0;
        foreach (FileEntry entry in entries) totalBytes += entry.Size;

        var tracker = new ProgressTracker(progress, entries.Count, totalBytes);
        tracker.ReportNow(ScanPhase.Hashing);

        var results = new FileHashResult[entries.Count];

        // I file grandi partono per primi: evita che un file enorme resti da solo alla fine.
        int[] order = Enumerable.Range(0, entries.Count)
            .OrderByDescending(i => entries[i].Size)
            .ToArray();

        var parallelOptions = new ParallelOptions
        {
            MaxDegreeOfParallelism = options.EffectiveParallelism,
            CancellationToken = cancellationToken,
            TaskScheduler = TaskScheduler.Default
        };

        await Parallel.ForEachAsync(order, parallelOptions, (index, token) =>
        {
            results[index] = HashEntry(entries[index], options, tracker, token);
            return ValueTask.CompletedTask;
        }).ConfigureAwait(false);

        Array.Sort(results, static (a, b) =>
            string.Compare(a.RelativePath, b.RelativePath, StringComparison.OrdinalIgnoreCase));

        tracker.ReportNow(ScanPhase.Completed);
        stopwatch.Stop();

        return new FolderHashResult(Path.GetFullPath(rootFolder), options.Algorithm, results, stopwatch.Elapsed);
    }

    internal static FileHashResult HashEntry(
        FileEntry entry,
        ScanOptions options,
        ProgressTracker tracker,
        CancellationToken cancellationToken)
    {
        try
        {
            string hash = FileHasher.ComputeHex(
                entry.FullPath,
                options.Algorithm,
                cancellationToken,
                count => tracker.BytesRead(count, entry.RelativePath));

            if (options.UppercaseHex) hash = hash.ToUpperInvariant();
            tracker.FileCompleted(entry.RelativePath);
            return new FileHashResult(entry.RelativePath, entry.FullPath, entry.Size, entry.LastWriteUtc, hash, null);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            tracker.FileCompleted(entry.RelativePath);
            return new FileHashResult(entry.RelativePath, entry.FullPath, entry.Size, entry.LastWriteUtc, null, ex.Message);
        }
    }
}
