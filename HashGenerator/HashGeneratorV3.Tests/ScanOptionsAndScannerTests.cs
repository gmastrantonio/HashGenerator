using HashGeneratorV3.Core.Scanning;
using HashGeneratorV3.Tests.Helpers;

namespace HashGeneratorV3.Tests;

public class ScanOptionsTests
{
    [Fact]
    public void NormalizeExtensions_CleansDedupesAndLowercases()
    {
        string[] result = ScanOptions.NormalizeExtensions(new[] { "EXE", ".Bat", "*.dll", " cmd ", "", "  ", "exe", "." });

        Assert.Equal(new[] { ".exe", ".bat", ".dll", ".cmd" }, result);
    }

    [Fact]
    public void NormalizeExtensions_Null_ReturnsEmpty() =>
        Assert.Empty(ScanOptions.NormalizeExtensions(null));

    [Fact]
    public void EffectiveParallelism_Auto_IsBetween1And8()
    {
        int value = new ScanOptions().EffectiveParallelism;

        Assert.InRange(value, 1, 8);
    }

    [Fact]
    public void EffectiveParallelism_Explicit_IsRespected() =>
        Assert.Equal(3, new ScanOptions { MaxDegreeOfParallelism = 3 }.EffectiveParallelism);

    [Fact]
    public void PathComparer_FollowsCaseSensitivity()
    {
        Assert.True(new ScanOptions { CaseSensitivePaths = false }.PathComparer.Equals("A.txt", "a.TXT"));
        Assert.False(new ScanOptions { CaseSensitivePaths = true }.PathComparer.Equals("A.txt", "a.TXT"));
    }
}

public class FileScannerTests
{
    private static ScanOptions Options(string[]? ext = null, bool subfolders = true) =>
        new() { Extensions = ext ?? Array.Empty<string>(), IncludeSubfolders = subfolders };

    [Fact]
    public void Scan_ReturnsFilesRecursivelyWithRelativePaths()
    {
        using var dir = new TempDirectory();
        dir.Write("a.txt", "1");
        dir.Write(Path.Combine("sub", "b.txt"), "22");
        dir.Write(Path.Combine("sub", "deep", "c.txt"), "333");

        var entries = FileScanner.Scan(dir.Path, Options());

        Assert.Equal(3, entries.Count);
        Assert.Equal(
            new[] { "a.txt", Path.Combine("sub", "b.txt"), Path.Combine("sub", "deep", "c.txt") }.OrderBy(x => x),
            entries.Select(e => e.RelativePath).OrderBy(x => x));
        Assert.Equal(new long[] { 1, 2, 3 }, entries.Select(e => e.Size).OrderBy(x => x));
    }

    [Fact]
    public void Scan_WithoutSubfolders_OnlyTopLevel()
    {
        using var dir = new TempDirectory();
        dir.Write("top.txt", "x");
        dir.Write(Path.Combine("sub", "inner.txt"), "y");

        var entries = FileScanner.Scan(dir.Path, Options(subfolders: false));

        Assert.Single(entries);
        Assert.Equal("top.txt", entries[0].RelativePath);
    }

    [Fact]
    public void Scan_ExtensionFilter_IsCaseInsensitive()
    {
        using var dir = new TempDirectory();
        dir.Write("tool.EXE", "1");
        dir.Write("lib.dll", "2");
        dir.Write("notes.txt", "3");

        var entries = FileScanner.Scan(dir.Path, Options(new[] { "exe", ".dll" }));

        Assert.Equal(new[] { "lib.dll", "tool.EXE" }, entries.Select(e => e.RelativePath).OrderBy(x => x, StringComparer.Ordinal));
    }

    [Fact]
    public void Scan_EmptyExtensionList_MeansAllFiles_IncludingNoExtension()
    {
        using var dir = new TempDirectory();
        dir.Write("README", "1");
        dir.Write("a.txt", "2");

        Assert.Equal(2, FileScanner.Scan(dir.Path, Options()).Count);
    }

    [Fact]
    public void Scan_IncludesHiddenFiles()
    {
        using var dir = new TempDirectory();
        string hidden = dir.Write("secret.txt", "x");
        File.SetAttributes(hidden, File.GetAttributes(hidden) | FileAttributes.Hidden);

        Assert.Single(FileScanner.Scan(dir.Path, Options()));
    }

    [Fact]
    public void Scan_EmptyFolder_ReturnsEmpty()
    {
        using var dir = new TempDirectory();

        Assert.Empty(FileScanner.Scan(dir.Path, Options()));
    }

    [Fact]
    public void Scan_MissingFolder_Throws()
    {
        using var dir = new TempDirectory();

        Assert.Throws<DirectoryNotFoundException>(() => FileScanner.Scan(dir.Combine("nope"), Options()));
    }

    [Fact]
    public void Scan_RootWithTrailingSeparator_ProducesSameRelativePaths()
    {
        using var dir = new TempDirectory();
        dir.Write(Path.Combine("sub", "f.txt"), "x");

        var entries = FileScanner.Scan(dir.Path + Path.DirectorySeparatorChar, Options());

        Assert.Equal(Path.Combine("sub", "f.txt"), Assert.Single(entries).RelativePath);
    }

    [Fact]
    public void Scan_CancelledToken_Throws()
    {
        using var dir = new TempDirectory();
        dir.Write("a.txt", "x");
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        Assert.Throws<OperationCanceledException>(() => FileScanner.Scan(dir.Path, Options(), cts.Token));
    }
}
