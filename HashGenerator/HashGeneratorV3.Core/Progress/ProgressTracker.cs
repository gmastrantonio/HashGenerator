using System.Diagnostics;

namespace HashGeneratorV3.Core.Progress;

/// <summary>
/// Raccoglie l'avanzamento da più thread e lo pubblica al massimo ~10 volte al secondo,
/// così la UI non viene sommersa da migliaia di notifiche.
/// </summary>
internal sealed class ProgressTracker
{
    private static readonly long IntervalTicks = Stopwatch.Frequency / 10;

    private readonly IProgress<ScanProgress>? _sink;
    private readonly int _filesTotal;
    private readonly long _bytesTotal;
    private int _filesDone;
    private long _bytesDone;
    private long _lastReport;

    public ProgressTracker(IProgress<ScanProgress>? sink, int filesTotal, long bytesTotal)
    {
        _sink = sink;
        _filesTotal = filesTotal;
        _bytesTotal = bytesTotal;
    }

    public void BytesRead(int count, string file)
    {
        Interlocked.Add(ref _bytesDone, count);
        TryReport(file);
    }

    public void FileCompleted(string file)
    {
        Interlocked.Increment(ref _filesDone);
        TryReport(file);
    }

    /// <summary>Pubblica subito, senza limitazione di frequenza.</summary>
    public void ReportNow(ScanPhase phase, string? file = null) => Publish(phase, file);

    private void TryReport(string file)
    {
        if (_sink is null) return;

        long now = Stopwatch.GetTimestamp();
        long last = Interlocked.Read(ref _lastReport);
        if (now - last < IntervalTicks) return;
        if (Interlocked.CompareExchange(ref _lastReport, now, last) != last) return;

        Publish(ScanPhase.Hashing, file);
    }

    private void Publish(ScanPhase phase, string? file)
    {
        _sink?.Report(new ScanProgress(
            phase,
            Volatile.Read(ref _filesDone),
            _filesTotal,
            Interlocked.Read(ref _bytesDone),
            _bytesTotal,
            file));
    }
}
