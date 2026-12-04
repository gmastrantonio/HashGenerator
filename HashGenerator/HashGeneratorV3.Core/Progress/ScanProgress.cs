namespace HashGeneratorV3.Core.Progress;

public enum ScanPhase
{
    /// <summary>Enumerazione dei file (totale non ancora noto).</summary>
    Scanning,
    /// <summary>Calcolo degli hash.</summary>
    Hashing,
    /// <summary>Operazione conclusa.</summary>
    Completed
}

/// <summary>Stato di avanzamento di un'operazione.</summary>
public sealed record ScanProgress(
    ScanPhase Phase,
    int FilesDone,
    int FilesTotal,
    long BytesDone,
    long BytesTotal,
    string? CurrentFile = null)
{
    /// <summary>Avanzamento da 0 a 1 (sui byte se noti, altrimenti sul numero di file).</summary>
    public double Fraction =>
        BytesTotal > 0 ? Math.Min(1.0, (double)BytesDone / BytesTotal)
        : FilesTotal > 0 ? Math.Min(1.0, (double)FilesDone / FilesTotal)
        : 0.0;
}
