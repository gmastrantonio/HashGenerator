using System.Security.Cryptography;
using HashGeneratorV3.Core.Hashing;
using HashGeneratorV3.Tests.Helpers;

namespace HashGeneratorV3.Tests;

public class FileHasherTests
{
    // Vettori di test standard per la stringa "abc".
    [Theory]
    [InlineData(HashAlgorithmKind.Md5, "900150983cd24fb0d6963f7d28e17f72")]
    [InlineData(HashAlgorithmKind.Sha1, "a9993e364706816aba3e25717850c26c9cd0d89d")]
    [InlineData(HashAlgorithmKind.Sha256, "ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad")]
    [InlineData(HashAlgorithmKind.Sha384, "cb00753f45a35e8bb5a03d699ac65007272c32ab0eded1631a8b605a43ff5bed8086072ba1e7cc2358baeca134c825a7")]
    [InlineData(HashAlgorithmKind.Sha512, "ddaf35a193617abacc417349ae20413112e6fa4e89a97ea20a9eeee64b55d39a2192992a274fc1a836ba3c23a3feebbd454d4423643ce80e2a9ac94fa54ca49f")]
    public void ComputeHex_KnownVector_abc(HashAlgorithmKind algorithm, string expected)
    {
        using var dir = new TempDirectory();
        string file = dir.Write("abc.txt", "abc");

        Assert.Equal(expected, FileHasher.ComputeHex(file, algorithm));
    }

    [Fact]
    public void ComputeHex_EmptyFile_ReturnsHashOfEmptyInput()
    {
        using var dir = new TempDirectory();
        string file = dir.WriteBytes("empty.bin", Array.Empty<byte>());

        Assert.Equal(
            "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855",
            FileHasher.ComputeHex(file, HashAlgorithmKind.Sha256));
    }

    [Fact]
    public void ComputeHex_FileLargerThanBuffer_MatchesReferenceImplementation()
    {
        // 3,5 MiB: richiede più letture da 1 MiB e un ultimo blocco parziale.
        byte[] data = new byte[(int)(3.5 * 1024 * 1024)];
        new Random(12345).NextBytes(data);

        using var dir = new TempDirectory();
        string file = dir.WriteBytes("big.bin", data);

        string expected = Convert.ToHexString(SHA256.HashData(data)).ToLowerInvariant();
        Assert.Equal(expected, FileHasher.ComputeHex(file, HashAlgorithmKind.Sha256));
    }

    [Fact]
    public void ComputeHex_ReportsAllBytesRead()
    {
        byte[] data = new byte[2_500_000];
        new Random(1).NextBytes(data);

        using var dir = new TempDirectory();
        string file = dir.WriteBytes("data.bin", data);

        long total = 0;
        FileHasher.ComputeHex(file, HashAlgorithmKind.Md5, default, n => total += n);

        Assert.Equal(data.Length, total);
    }

    [Fact]
    public void ComputeHex_AlreadyCancelledToken_Throws()
    {
        using var dir = new TempDirectory();
        string file = dir.Write("a.txt", "x");
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        Assert.Throws<OperationCanceledException>(
            () => FileHasher.ComputeHex(file, HashAlgorithmKind.Sha256, cts.Token));
    }

    [Fact]
    public void ComputeHex_MissingFile_ThrowsFileNotFound()
    {
        using var dir = new TempDirectory();

        Assert.Throws<FileNotFoundException>(
            () => FileHasher.ComputeHex(dir.Combine("missing.txt"), HashAlgorithmKind.Sha256));
    }

    [Fact]
    public void ComputeHex_FileOpenedForWriting_CanStillBeRead()
    {
        using var dir = new TempDirectory();
        string file = dir.Write("shared.txt", "abc");

        // Un altro processo sta tenendo il file aperto in scrittura: la lettura condivisa deve riuscire.
        using var writer = new FileStream(file, FileMode.Open, FileAccess.Write, FileShare.ReadWrite);

        Assert.Equal(
            "ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad",
            FileHasher.ComputeHex(file, HashAlgorithmKind.Sha256));
    }

    [Fact]
    public void DisplayName_IsHumanReadable()
    {
        Assert.Equal("SHA-256", HashAlgorithmKind.Sha256.DisplayName());
        Assert.Equal("MD5", HashAlgorithmKind.Md5.DisplayName());
    }
}
