using HashGeneratorV3.Core.Engine;
using HashGeneratorV3.Core.Models;
using HashGeneratorV3.Core.Progress;
using HashGeneratorV3.Core.Scanning;
using HashGeneratorV3.Tests.Helpers;

namespace HashGeneratorV3.Tests;

public class FolderComparerTests
{
    private static ScanOptions Options(bool hashAll = false, bool caseSensitive = true, string[]? ext = null) => new()
    {
        HashAllFiles = hashAll,
        CaseSensitivePaths = caseSensitive,
        Extensions = ext ?? Array.Empty<string>()
    };

    private static Task<ComparisonResult> Compare(TempDirectory oldDir, TempDirectory newDir, ScanOptions? options = null) =>
        new FolderComparer().CompareAsync(oldDir.Path, newDir.Path, options ?? Options());

    private static ComparisonItem Item(ComparisonResult r, string relativePath) =>
        r.Items.Single(i => i.RelativePath == relativePath);

    [Fact]
    public async Task IdenticalFolders_AllIdentical_NoDifferences()
    {
        using var oldDir = new TempDirectory();
        using var newDir = new TempDirectory();
        foreach (var d in new[] { oldDir, newDir })
        {
            d.Write("a.txt", "same");
            d.Write(Path.Combine("sub", "b.txt"), "same too");
        }

        var result = await Compare(oldDir, newDir);

        Assert.Equal(2, result.IdenticalCount);
        Assert.False(result.HasDifferences);
        Assert.All(result.Items, i => Assert.Equal(ComparisonStatus.Identical, i.Status));
    }

    [Fact]
    public async Task SameSizeDifferentContent_IsModified_WithBothHashes()
    {
        using var oldDir = new TempDirectory();
        using var newDir = new TempDirectory();
        oldDir.Write("f.txt", "AAAA");
        newDir.Write("f.txt", "BBBB");

        var result = await Compare(oldDir, newDir);

        var item = Item(result, "f.txt");
        Assert.Equal(ComparisonStatus.Modified, item.Status);
        Assert.NotNull(item.OldHash);
        Assert.NotNull(item.NewHash);
        Assert.NotEqual(item.OldHash, item.NewHash);
    }

    [Fact]
    public async Task DifferentSize_IsModified_WithoutReadingFiles()
    {
        using var oldDir = new TempDirectory();
        using var newDir = new TempDirectory();
        oldDir.Write("f.txt", "short");
        newDir.Write("f.txt", "much longer content");

        var result = await Compare(oldDir, newDir);

        var item = Item(result, "f.txt");
        Assert.Equal(ComparisonStatus.Modified, item.Status);
        Assert.Null(item.OldHash);
        Assert.Null(item.NewHash);
        Assert.Equal(0, result.FilesHashed);
        Assert.Equal(5, item.OldSize);
        Assert.Equal(19, item.NewSize);
    }

    [Fact]
    public async Task HashAllFiles_AlsoHashesDifferentSizeAddedAndRemoved()
    {
        using var oldDir = new TempDirectory();
        using var newDir = new TempDirectory();
        oldDir.Write("size.txt", "short");
        newDir.Write("size.txt", "much longer content");
        oldDir.Write("removed.txt", "gone");
        newDir.Write("added.txt", "new");

        var result = await Compare(oldDir, newDir, Options(hashAll: true));

        Assert.NotNull(Item(result, "size.txt").OldHash);
        Assert.NotNull(Item(result, "size.txt").NewHash);
        Assert.NotNull(Item(result, "removed.txt").OldHash);
        Assert.NotNull(Item(result, "added.txt").NewHash);
        Assert.Equal(ComparisonStatus.Modified, Item(result, "size.txt").Status);
        Assert.Equal(4, result.FilesHashed);
    }

    [Fact]
    public async Task AddedAndRemoved_AreDetected_AndNotHashedByDefault()
    {
        using var oldDir = new TempDirectory();
        using var newDir = new TempDirectory();
        oldDir.Write("kept.txt", "k");
        newDir.Write("kept.txt", "k");
        oldDir.Write("removed.txt", "r");
        newDir.Write(Path.Combine("new", "added.txt"), "a");

        var result = await Compare(oldDir, newDir);

        Assert.Equal(ComparisonStatus.Identical, Item(result, "kept.txt").Status);
        Assert.Equal(ComparisonStatus.Removed, Item(result, "removed.txt").Status);
        Assert.Equal(ComparisonStatus.Added, Item(result, Path.Combine("new", "added.txt")).Status);
        Assert.Equal(1, result.AddedCount);
        Assert.Equal(1, result.RemovedCount);
        Assert.Null(Item(result, "removed.txt").OldHash);
        // Solo la coppia "kept.txt" (stessa dimensione) viene letta: 2 file.
        Assert.Equal(2, result.FilesHashed);
        Assert.True(result.HasDifferences);
    }

    [Fact]
    public async Task OnlyFilesPresentInBothWithSameSizeAreHashed()
    {
        using var oldDir = new TempDirectory();
        using var newDir = new TempDirectory();
        for (int i = 0; i < 5; i++)
        {
            oldDir.Write($"same{i}.txt", "1234");
            newDir.Write($"same{i}.txt", "1234");
        }
        oldDir.Write("diffsize.txt", "1");
        newDir.Write("diffsize.txt", "12");
        oldDir.Write("old-only.txt", "x");
        newDir.Write("new-only.txt", "y");

        var result = await Compare(oldDir, newDir);

        Assert.Equal(10, result.FilesHashed);
        Assert.Equal(8, result.Items.Count);
    }

    [Fact]
    public async Task ExtensionFilter_ExcludesOtherFiles()
    {
        using var oldDir = new TempDirectory();
        using var newDir = new TempDirectory();
        oldDir.Write("app.exe", "1111");
        newDir.Write("app.exe", "2222");
        oldDir.Write("notes.txt", "aaaa");
        newDir.Write("notes.txt", "bbbb");

        var result = await Compare(oldDir, newDir, Options(ext: new[] { "exe" }));

        Assert.Equal("app.exe", Assert.Single(result.Items).RelativePath);
    }

    [Fact]
    public async Task CaseInsensitivePaths_MatchDifferentCasing()
    {
        using var oldDir = new TempDirectory();
        using var newDir = new TempDirectory();
        oldDir.Write("Report.TXT", "data");
        newDir.Write("report.txt", "data");

        var result = await Compare(oldDir, newDir, Options(caseSensitive: false));

        Assert.Equal(ComparisonStatus.Identical, Assert.Single(result.Items).Status);
    }

    [Fact]
    public async Task CaseSensitivePaths_TreatDifferentCasingAsAddedAndRemoved()
    {
        using var oldDir = new TempDirectory();
        using var newDir = new TempDirectory();
        oldDir.Write("Report.TXT", "data");
        newDir.Write("report.txt", "data");

        var result = await Compare(oldDir, newDir, Options(caseSensitive: true));

        Assert.Equal(1, result.RemovedCount);
        Assert.Equal(1, result.AddedCount);
    }

    [Fact]
    public async Task BothFoldersEmpty_NoItems()
    {
        using var oldDir = new TempDirectory();
        using var newDir = new TempDirectory();

        var result = await Compare(oldDir, newDir);

        Assert.Empty(result.Items);
        Assert.False(result.HasDifferences);
    }

    [Fact]
    public async Task SameFolderComparedWithItself_IsIdentical()
    {
        using var dir = new TempDirectory();
        dir.Write("a.txt", "abc");
        dir.Write(Path.Combine("s", "b.txt"), "def");

        var result = await new FolderComparer().CompareAsync(dir.Path, dir.Path, Options());

        Assert.Equal(2, result.IdenticalCount);
    }

    [Fact]
    public async Task Results_AreSortedByRelativePath()
    {
        using var oldDir = new TempDirectory();
        using var newDir = new TempDirectory();
        foreach (string n in new[] { "c.txt", "a.txt", "b.txt" })
        {
            oldDir.Write(n, "x");
            newDir.Write(n, "x");
        }

        var result = await Compare(oldDir, newDir);

        Assert.Equal(new[] { "a.txt", "b.txt", "c.txt" }, result.Items.Select(i => i.RelativePath));
    }

    [Fact]
    public async Task ManyFiles_MixedChanges_CountsAreConsistent()
    {
        using var oldDir = new TempDirectory();
        using var newDir = new TempDirectory();
        for (int i = 0; i < 60; i++)
        {
            oldDir.Write($"d{i % 4}/f{i}.txt", "payload-" + i);
            newDir.Write($"d{i % 4}/f{i}.txt", i % 10 == 0 ? "PAYLOAD-" + i : "payload-" + i); // 6 modificati (stessa lunghezza)
        }
        for (int i = 0; i < 3; i++) oldDir.Write($"gone{i}.txt", "g");
        for (int i = 0; i < 4; i++) newDir.Write($"added{i}.txt", "a");

        var result = await Compare(oldDir, newDir, new ScanOptions { CaseSensitivePaths = true, MaxDegreeOfParallelism = 4 });

        Assert.Equal(6, result.ModifiedCount);
        Assert.Equal(54, result.IdenticalCount);
        Assert.Equal(3, result.RemovedCount);
        Assert.Equal(4, result.AddedCount);
        Assert.Equal(0, result.ErrorCount);
        Assert.Equal(result.Items.Count, result.IdenticalCount + result.ModifiedCount + result.AddedCount + result.RemovedCount);
    }

    [Fact]
    public async Task MissingFolder_Throws()
    {
        using var dir = new TempDirectory();

        await Assert.ThrowsAsync<DirectoryNotFoundException>(
            () => new FolderComparer().CompareAsync(dir.Path, dir.Combine("missing"), Options()));
    }

    [Fact]
    public async Task CancelledToken_ThrowsOperationCanceled()
    {
        using var oldDir = new TempDirectory();
        using var newDir = new TempDirectory();
        oldDir.Write("a.txt", "x");
        newDir.Write("a.txt", "x");
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => new FolderComparer().CompareAsync(oldDir.Path, newDir.Path, Options(), null, cts.Token));
    }

    [Fact]
    public async Task Progress_EndsCompleted()
    {
        using var oldDir = new TempDirectory();
        using var newDir = new TempDirectory();
        oldDir.Write("a.txt", "1234");
        newDir.Write("a.txt", "1234");
        var progress = new RecordingProgress<ScanProgress>();

        await new FolderComparer().CompareAsync(oldDir.Path, newDir.Path, Options(), progress);

        var last = progress.Items[^1];
        Assert.Equal(ScanPhase.Completed, last.Phase);
        Assert.Equal(2, last.FilesDone);
        Assert.Equal(2, last.FilesTotal);
        Assert.Equal(8, last.BytesTotal);
    }
}
