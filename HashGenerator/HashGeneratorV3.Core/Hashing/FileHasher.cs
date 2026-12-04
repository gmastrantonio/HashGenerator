using System.Buffers;
using System.Security.Cryptography;

namespace HashGeneratorV3.Core.Hashing;

/// <summary>
/// Calcolo dell'hash di un singolo file in streaming.
/// Il file non viene mai caricato per intero in memoria: si legge a blocchi da 1 MiB
/// con un buffer preso da <see cref="ArrayPool{T}"/> (nessuna allocazione per file).
/// </summary>
public static class FileHasher
{
    /// <summary>Dimensione del blocco di lettura (1 MiB).</summary>
    public const int BufferSize = 1024 * 1024;

    /// <summary>Calcola l'hash del file e lo restituisce in esadecimale (minuscolo).</summary>
    /// <param name="path">Percorso del file.</param>
    /// <param name="algorithm">Algoritmo.</param>
    /// <param name="cancellationToken">Annullamento (controllato a ogni blocco letto).</param>
    /// <param name="bytesRead">Callback opzionale con i byte letti a ogni blocco (per il progresso).</param>
    public static string ComputeHex(
        string path,
        HashAlgorithmKind algorithm,
        CancellationToken cancellationToken = default,
        Action<int>? bytesRead = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        cancellationToken.ThrowIfCancellationRequested();

        using var hash = IncrementalHash.CreateHash(algorithm.ToAlgorithmName());
        byte[] buffer = ArrayPool<byte>.Shared.Rent(BufferSize);
        try
        {
            using var stream = new FileStream(path, new FileStreamOptions
            {
                Mode = FileMode.Open,
                Access = FileAccess.Read,
                // Non blocca (e non viene bloccato da) altri lettori/scrittori.
                Share = FileShare.ReadWrite | FileShare.Delete,
                // Suggerisce al sistema operativo una lettura sequenziale (read-ahead).
                Options = FileOptions.SequentialScan,
                // Buffer interno disattivato: ne usiamo già uno grande noi.
                BufferSize = 0
            });

            int read;
            while ((read = stream.Read(buffer, 0, BufferSize)) > 0)
            {
                cancellationToken.ThrowIfCancellationRequested();
                hash.AppendData(buffer, 0, read);
                bytesRead?.Invoke(read);
            }

            return Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant();
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
        }
    }
}
