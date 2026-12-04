using System.Security.Cryptography;
using System.Text;
using HashGeneratorV3.Core.Engine;
using HashGeneratorV3.Core.Hashing;
using HashGeneratorV3.Core.Progress;
using HashGeneratorV3.Core.Scanning;
using HashGeneratorV3.Tests.Helpers;

namespace HashGeneratorV3.Tests;

public class FolderHasherTests
{
    private static string Sha256Of(string text) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text))).ToLowerInvariant();

    [Fact]
    public async Task HashFolder_ComputesCorrectHashForEveryFile()
    {
        using var dir = new TempDirectory();
        dir.Write("a.txt", "alpha");
        dir.Write(Path.Combine("sub", "b.txt"), "beta");

        var result = await new FolderHasher().HashFolderAsync(dir.Path, new ScanOptions());

        Assert.Equal(2, result.FileCount);
        Assert.Equal(0, result.ErrorCount);
        Assert.Equal(Sha256Of("alpha"), result.Items.Single(i => i.RelativePath == "a.txt").Hash);
        Assert.Equal(Sha256Of("beta"), result.Items.Single(i => i.RelativePath == Path.Combine("sub", "b.txt")).Hash);
    }

    [Fact]
    public async Task HashFolder_ResultsAreSortedByRelativePath()
    {
        using var dir = new TempDirectory();
        foreach (string name in new[] { "zeta.txt", "alpha.txt", "Mid.txt", "beta.txt" })
            dir.Write(name, name);

        var result = await new FolderHasher().HashFolderAsync(dir.Path, new ScanOptions());

        Assert.Equal(
            new[] { "alpha.txt", "beta.txt", "Mid.txt", "zeta.txt" },
            result.Items.Select(i => i.RelativePath));
    }

    [Fact]
    public async Task HashFolder_RespectsExtensionFilter()
    {
        using var dir = new TempDirectory();
        dir.Write("run.exe", "1");
        dir.Write("lib.dll", "2");
        dir.Write("readme.txt", "3");

        var result = await new FolderHasher().HashFolderAsync(
            dir.Path, new ScanOptions { Extensions = new[] { "exe", "dll" } });

        Assert.Equal(new[] { "lib.dll", "run.exe" }, result.Items.Select(i => i.RelativePath));
    }

    [Fact]
    public async Task HashFolder_UppercaseOption_UppercasesHex()
    {
        using var dir = new TempDirectory();
        dir.Write("a.txt", "abc");

        var result = await new FolderHasher().HashFolderAsync(dir.Path, new ScanOptions { UppercaseHex = true });

        Assert.Equal(Sha256Of("abc").ToUpperInvariant(), result.Items[0].Hash);
    }

    [Theory]
    [InlineData(HashAlgorithmKind.Md5, 32)]
    [InlineData(HashAlgorithmKind.Sha1, 40)]
    [InlineData(HashAlgorithmKind.Sha256, 64)]
    [InlineData(HashAlgorithmKind.Sha384, 96)]
    [InlineData(HashAlgorithmKind.Sha512, 128)]
    public async Task HashFolder_AlgorithmProducesExpectedLength(HashAlgorithmKind algorithm, int hexLength)
    {
        using var dir = new TempDirectory();
        dir.Write("a.txt", "abc");

        var result = await new FolderHasher().HashFolderAsync(dir.Path, new ScanOptions { Algorithm = algorithm });

        Assert.Equal(algorithm, result.Algorithm);
        Assert.Equal(hexLength, result.Items[0].Hash!.Length);
    }

    [Fact]
    public async Task HashFolder_EmptyFolder_ReturnsEmptyResult()
    {
        using var dir = new TempDirectory();

        var result = await new FolderHasher().HashFolderAsync(dir.Path, new ScanOptions());

        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalBytes);
    }

    [Fact]
    public async Task HashFolder_MissingFolder_Throws()
    {
        using var dir = new TempDirectory();

        await Assert.ThrowsAsync<DirectoryNotFoundException>(
            () => new FolderHasher().HashFolderAsync(dir.Combine("missing"), new ScanOptions()));
    }

    [Fact]
    public async Task HashFolder_SequentialAndParallel_GiveSameResults()
    {
        using var dir = new TempDirectory();
        for (int i = 0; i < 40; i++)
            dir.Write($"f{i:D2}.txt", "content-" + i);

        var sequential = await new FolderHasher().HashFolderAsync(dir.Path, new ScanOptions { MaxDegreeOfParallelism = 1 });
        var parallel = await new FolderHasher().HashFolderAsync(dir.Path, new ScanOptions { MaxDegreeOfParallelism = 8 });

        Assert.Equal(
            sequential.Items.Select(i => (i.RelativePath, i.Hash)),
            parallel.Items.Select(i => (i.RelativePath, i.Hash)));
    }

    [Fact]
    public async Task HashFolder_CancelledToken_ThrowsOperationCanceled()
    {
        using var dir = new TempDirectory();
        for (int i = 0; i < 10; i++) dir.Write($"f{i}.txt", "x");
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => new FolderHasher().HashFolderAsync(dir.Path, new ScanOptions(), null, cts.Token));
    }

    [Fact]
    public async Task HashFolder_ReportsProgressEndingAtCompletion()
    {
        using var dir = new TempDirectory();
        dir.Write("a.txt", "12345");
        dir.Write("b.txt", "678");
        var progress = new RecordingProgress<ScanProgress>();

        await new FolderHasher().HashFolderAsync(dir.Path, new ScanOptions(), progress);

        var last = progress.Items[^1];
        Assert.Equal(ScanPhase.Completed, last.Phase);
        Assert.Equal(2, last.FilesDone);
        Assert.Equal(2, last.FilesTotal);
        Assert.Equal(8, last.BytesTotal);
        Assert.Equal(1.0, last.Fraction);
        Assert.Equal(ScanPhase.Scanning, progress.Items[0].Phase);
    }

    [Fact]
    public async Task HashFolder_FileNotReadable_IsReportedAsErrorWithoutAbortingOthers()
    {
        // Su Unix un file senza permessi di lettura simula l'errore; su Windows il test è saltato.
        if (OperatingSystem.IsWindows() || Environment.UserName == "root") return;

        using var dir = new TempDirectory();
        dir.Write("ok.txt", "fine");
        string locked = dir.Write("locked.txt", "nope");
        File.SetUnixFileMode(locked, UnixFileMode.None);

        var result = await new FolderHasher().HashFolderAsync(dir.Path, new ScanOptions());

        Assert.Equal(2, result.FileCount);
        Assert.Equal(1, result.ErrorCount);
        Assert.NotNull(result.Items.Single(i => i.RelativePath == "ok.txt").Hash);
        Assert.NotNull(result.Items.Single(i => i.RelativePath == "locked.txt").Error);
    }
}
