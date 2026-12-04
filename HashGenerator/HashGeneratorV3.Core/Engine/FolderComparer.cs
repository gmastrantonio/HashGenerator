using System.Diagnostics;
using HashGeneratorV3.Core.Hashing;
using HashGeneratorV3.Core.Models;
using HashGeneratorV3.Core.Progress;
using HashGeneratorV3.Core.Scanning;

namespace HashGeneratorV3.Core.Engine;

/// <summary>
/// Confronta due cartelle ("vecchia" e "nuova").
/// Ottimizzazioni rispetto a V2:
/// 1) le due cartelle sono scansionate in parallelo;
/// 2) l'abbinamento per percorso relativo usa un dizionario (O(n) invece di O(n²));
/// 3) si calcola l'hash SOLO per le coppie presenti in entrambe con la stessa dimensione:
///    file aggiunti, rimossi o con dimensione diversa sono già classificati senza leggerli
///    (salvo <see cref="ScanOptions.HashAllFiles"/>);
/// 4) hash in parallelo, file grandi per primi, lettura in streaming.
/// </summary>
public sealed class FolderComparer
{
    public async Task<ComparisonResult> CompareAsync(
        string oldFolder,
        string newFolder,
        ScanOptions? options = null,
        IProgress<ScanProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        options ??= new ScanOptions();
        var stopwatch = Stopwatch.StartNew();

        progress?.Report(new ScanProgress(ScanPhase.Scanning, 0, 0, 0, 0));

        Task<IReadOnlyList<FileEntry>> oldScan = Task.Run(
            () => FileScanner.Scan(oldFolder, options, cancellationToken), cancellationToken);
        Task<IReadOnlyList<FileEntry>> newScan = Task.Run(
            () => FileScanner.Scan(newFolder, options, cancellationToken), cancellationToken);

        await Task.WhenAll(oldScan, newScan).ConfigureAwait(false);

        List<Row> rows = BuildRows(oldScan.Result, newScan.Result, options);
        Row[] jobs = rows.Where(r => r.NeedsHash).ToArray();

        int filesTotal = 0;
        long bytesTotal = 0;
        foreach (Row job in jobs)
        {
            if (job.Old is not null) { filesTotal++; bytesTotal += job.Old.Size; }
            if (job.New is not null) { filesTotal++; bytesTotal += job.New.Size; }
        }

        var tracker = new ProgressTracker(progress, filesTotal, bytesTotal);
        tracker.ReportNow(ScanPhase.Hashing);

        int[] order = Enumerable.Range(0, jobs.Length)
            .OrderByDescending(i => (jobs[i].Old?.Size ?? 0) + (jobs[i].New?.Size ?? 0))
            .ToArray();

        var parallelOptions = new ParallelOptions
        {
            MaxDegreeOfParallelism = options.EffectiveParallelism,
            CancellationToken = cancellationToken,
            TaskScheduler = TaskScheduler.Default
        };

        await Parallel.ForEachAsync(order, parallelOptions, (index, token) =>
        {
            Execute(jobs[index], options, tracker, token);
            return ValueTask.CompletedTask;
        }).ConfigureAwait(false);

        var items = new ComparisonItem[rows.Count];
        int filesHashed = 0;
        long bytesHashed = 0;
        for (int i = 0; i < rows.Count; i++)
        {
            Row r = rows[i];
            if (r.OldHash is not null) { filesHashed++; bytesHashed += r.Old!.Size; }
            if (r.NewHash is not null) { filesHashed++; bytesHashed += r.New!.Size; }

            items[i] = new ComparisonItem(
                r.RelativePath,
                r.Status ?? ComparisonStatus.Error,
                r.OldHash,
                r.NewHash,
                r.Old?.Size,
                r.New?.Size,
                r.Old?.LastWriteUtc,
                r.New?.LastWriteUtc,
                r.Error);
        }

        Array.Sort(items, static (a, b) =>
            string.Compare(a.RelativePath, b.RelativePath, StringComparison.OrdinalIgnoreCase));

        tracker.ReportNow(ScanPhase.Completed);
        stopwatch.Stop();

        return new ComparisonResult(
            Path.GetFullPath(oldFolder),
            Path.GetFullPath(newFolder),
            options.Algorithm,
            items,
            stopwatch.Elapsed,
            filesHashed,
            bytesHashed);
    }

    private static List<Row> BuildRows(
        IReadOnlyList<FileEntry> oldEntries,
        IReadOnlyList<FileEntry> newEntries,
        ScanOptions options)
    {
        StringComparer comparer = options.PathComparer;

        var oldMap = new Dictionary<string, FileEntry>(oldEntries.Count, comparer);
        foreach (FileEntry e in oldEntries) oldMap[e.RelativePath] = e;

        var rows = new List<Row>(Math.Max(oldEntries.Count, newEntries.Count));
        var matched = new HashSet<string>(comparer);

        foreach (FileEntry n in newEntries)
        {
            if (oldMap.TryGetValue(n.RelativePath, out FileEntry? o))
            {
                matched.Add(n.RelativePath);
                if (o.Size != n.Size)
                {
                    // Dimensione diversa => contenuto diverso, senza leggere nulla.
                    rows.Add(new Row(n.RelativePath, o, n)
                    {
                        Status = ComparisonStatus.Modified,
                        NeedsHash = options.HashAllFiles
                    });
                }
                else
                {
                    // Stessa dimensione: solo l'hash può decidere (Status resta null = da stabilire).
                    rows.Add(new Row(n.RelativePath, o, n) { NeedsHash = true });
                }
            }
            else
            {
                rows.Add(new Row(n.RelativePath, null, n)
                {
                    Status = ComparisonStatus.Added,
                    NeedsHash = options.HashAllFiles
                });
            }
        }

        foreach (FileEntry o in oldEntries)
        {
            if (!matched.Contains(o.RelativePath))
            {
                rows.Add(new Row(o.RelativePath, o, null)
                {
                    Status = ComparisonStatus.Removed,
                    NeedsHash = options.HashAllFiles
                });
            }
        }

        return rows;
    }

    private static void Execute(Row row, ScanOptions options, ProgressTracker tracker, CancellationToken token)
    {
        string? error = null;
        bool pending = row.Status is null;

        if (row.Old is not null)
            row.OldHash = TryHash(row.Old, options, tracker, token, ref error);

        // Se una coppia "da stabilire" ha già fallito, inutile leggere anche l'altro file.
        if (row.New is not null && (error is null || !pending))
            row.NewHash = TryHash(row.New, options, tracker, token, ref error);

        row.Error = error;

        if (pending)
        {
            if (error is not null)
                row.Status = ComparisonStatus.Error;
            else
                row.Status = string.Equals(row.OldHash, row.NewHash, StringComparison.Ordinal)
                    ? ComparisonStatus.Identical
                    : ComparisonStatus.Modified;
        }
    }

    private static string? TryHash(
        FileEntry entry,
        ScanOptions options,
        ProgressTracker tracker,
        CancellationToken token,
        ref string? error)
    {
        try
        {
            string hash = FileHasher.ComputeHex(
                entry.FullPath,
                options.Algorithm,
                token,
                count => tracker.BytesRead(count, entry.RelativePath));

            tracker.FileCompleted(entry.RelativePath);
            return options.UppercaseHex ? hash.ToUpperInvariant() : hash;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            tracker.FileCompleted(entry.RelativePath);
            error = error is null ? ex.Message : error + " | " + ex.Message;
            return null;
        }
    }

    private sealed class Row
    {
        public Row(string relativePath, FileEntry? old, FileEntry? @new)
        {
            RelativePath = relativePath;
            Old = old;
            New = @new;
        }

        public string RelativePath { get; }
        public FileEntry? Old { get; }
        public FileEntry? New { get; }
        public ComparisonStatus? Status { get; set; }
        public bool NeedsHash { get; set; }
        public string? OldHash { get; set; }
        public string? NewHash { get; set; }
        public string? Error { get; set; }
    }
}
