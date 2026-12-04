namespace HashGeneratorV3.Core.Models;

/// <summary>Risultato dell'hash di un singolo file. In caso di errore <see cref="Hash"/> è null.</summary>
public sealed record FileHashResult(
    string RelativePath,
    string FullPath,
    long Size,
    DateTime LastWriteUtc,
    string? Hash,
    string? Error)
{
    public bool IsSuccess => Error is null;
}
