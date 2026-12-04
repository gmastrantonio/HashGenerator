using System.Security.Cryptography;
using System.Text;
using HashGeneratorV3.Core.Hashing;
using HashGeneratorV3.Core.Models;
using HashGeneratorV3.Core.Mvvm;
using HashGeneratorV3.Core.Services;
using HashGeneratorV3.Core.ViewModels;
using HashGeneratorV3.Tests.Helpers;

namespace HashGeneratorV3.Tests;

public class SettingsViewModelTests
{
    [Fact]
    public void Defaults_AreSha256_AllFiles_Subfolders()
    {
        var options = new SettingsViewModel().BuildOptions();

        Assert.Equal(HashAlgorithmKind.Sha256, options.Algorithm);
        Assert.Empty(options.Extensions);
        Assert.True(options.IncludeSubfolders);
        Assert.False(options.HashAllFiles);
        Assert.Equal(0, options.MaxDegreeOfParallelism);
    }

    [Fact]
    public void SelectedPresetsAndCustomExtensions_AreMergedAndNormalized()
    {
        var settings = new SettingsViewModel { UseAllFiles = false, CustomExtensions = "MSI; .config,  *.ini" };
        settings.Extensions.Single(e => e.Extension == "exe").IsSelected = true;
        settings.Extensions.Single(e => e.Extension == "dll").IsSelected = true;

        Assert.Equal(new[] { ".exe", ".dll", ".msi", ".config", ".ini" }, settings.GetEffectiveExtensions());
    }

    [Fact]
    public void UseAllFiles_IgnoresSelectedExtensions()
    {
        var settings = new SettingsViewModel { UseAllFiles = true };
        settings.Extensions[0].IsSelected = true;

        Assert.Empty(settings.GetEffectiveExtensions());
        Assert.Equal("tutti i file", settings.FilterDescription);
    }

    [Fact]
    public void UseAllFiles_RaisesCanEditExtensionsChange()
    {
        var settings = new SettingsViewModel();
        var raised = new List<string?>();
        settings.PropertyChanged += (_, e) => raised.Add(e.PropertyName);

        settings.UseAllFiles = false;

        Assert.Contains(nameof(SettingsViewModel.CanEditExtensions), raised);
        Assert.True(settings.CanEditExtensions);
    }

    [Fact]
    public void BuildOptions_MapsAllFields()
    {
        var settings = new SettingsViewModel
        {
            SelectedAlgorithm = HashAlgorithmKind.Sha512,
            IncludeSubfolders = false,
            HashAllFiles = true,
            UppercaseHex = true,
            SelectedParallelism = 4
        };

        var options = settings.BuildOptions();

        Assert.Equal(HashAlgorithmKind.Sha512, options.Algorithm);
        Assert.False(options.IncludeSubfolders);
        Assert.True(options.HashAllFiles);
        Assert.True(options.UppercaseHex);
        Assert.Equal(4, options.MaxDegreeOfParallelism);
    }
}

public class CommandTests
{
    [Fact]
    public void RelayCommand_RespectsCanExecute()
    {
        int calls = 0;
        bool allowed = false;
        var command = new RelayCommand(() => calls++, () => allowed);

        command.Execute(null);
        Assert.Equal(0, calls);

        allowed = true;
        command.Execute(null);
        Assert.Equal(1, calls);
    }

    [Fact]
    public async Task AsyncRelayCommand_BlocksReentrancyWhileRunning()
    {
        var gate = new TaskCompletionSource();
        int calls = 0;
        var command = new AsyncRelayCommand(async () => { calls++; await gate.Task; });

        Task first = command.ExecuteAsync();
        Assert.False(command.CanExecute(null));

        await command.ExecuteAsync(); // ignorato: già in esecuzione
        Assert.Equal(1, calls);

        gate.SetResult();
        await first;
        Assert.True(command.CanExecute(null));
    }

    [Fact]
    public async Task AsyncRelayCommand_RaisesCanExecuteChangedOnStartAndEnd()
    {
        int raised = 0;
        var command = new AsyncRelayCommand(() => Task.CompletedTask);
        command.CanExecuteChanged += (_, _) => raised++;

        await command.ExecuteAsync();

        Assert.Equal(2, raised);
    }
}

public class HashTabViewModelTests
{
    private static (MainViewModel vm, FakeDialogService dialogs, FakeClipboard clipboard) Create()
    {
        var dialogs = new FakeDialogService();
        var clipboard = new FakeClipboard();
        return (new MainViewModel(dialogs, clipboard, new ImmediateDispatcher()), dialogs, clipboard);
    }

    [Fact]
    public void GenerateCommand_DisabledUntilFolderIsSet()
    {
        var (vm, _, _) = Create();
        Assert.False(vm.Hash.GenerateCommand.CanExecute(null));

        vm.Hash.FolderPath = "C:\\something";

        Assert.True(vm.Hash.GenerateCommand.CanExecute(null));
    }

    [Fact]
    public async Task Generate_PopulatesRows_AndSummary()
    {
        using var dir = new TempDirectory();
        dir.Write("a.txt", "abc");
        dir.Write("b.txt", "def");
        var (vm, _, _) = Create();
        vm.Hash.FolderPath = dir.Path;

        await vm.Hash.GenerateCommand.ExecuteAsync();

        Assert.Equal(2, vm.Hash.VisibleRows.Count);
        Assert.False(vm.Hash.ShowEmptyState);
        Assert.Contains("2 di 2", vm.Hash.Summary);
        Assert.False(vm.Runner.IsBusy);
        Assert.Equal(
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("abc"))).ToLowerInvariant(),
            vm.Hash.VisibleRows.Single(r => r.RelativePath == "a.txt").Hash);
    }

    [Fact]
    public async Task Generate_WithMissingFolder_ShowsWarning_AndDoesNotThrow()
    {
        using var dir = new TempDirectory();
        var (vm, dialogs, _) = Create();
        vm.Hash.FolderPath = dir.Combine("missing");

        await vm.Hash.GenerateCommand.ExecuteAsync();

        Assert.Single(dialogs.Messages);
        Assert.Equal(MessageKind.Warning, dialogs.Messages[0].Kind);
        Assert.Empty(vm.Hash.VisibleRows);
    }

    [Fact]
    public async Task Generate_AcceptsPathWrappedInQuotes()
    {
        using var dir = new TempDirectory();
        dir.Write("a.txt", "x");
        var (vm, _, _) = Create();
        vm.Hash.FolderPath = "\"" + dir.Path + "\"";

        await vm.Hash.GenerateCommand.ExecuteAsync();

        Assert.Single(vm.Hash.VisibleRows);
    }

    [Fact]
    public async Task SearchText_FiltersRowsByPathOrHash()
    {
        using var dir = new TempDirectory();
        dir.Write("alpha.txt", "1");
        dir.Write("beta.txt", "2");
        var (vm, _, _) = Create();
        vm.Hash.FolderPath = dir.Path;
        await vm.Hash.GenerateCommand.ExecuteAsync();

        vm.Hash.SearchText = "ALPHA";

        Assert.Equal("alpha.txt", Assert.Single(vm.Hash.VisibleRows).RelativePath);

        string hashOfBeta = vm.Hash.Result!.Items.Single(i => i.RelativePath == "beta.txt").Hash!;
        vm.Hash.SearchText = hashOfBeta.Substring(0, 12);
        Assert.Equal("beta.txt", Assert.Single(vm.Hash.VisibleRows).RelativePath);
    }

    [Fact]
    public async Task CopyCommand_CopiesHashAndPathLines()
    {
        using var dir = new TempDirectory();
        dir.Write("a.txt", "abc");
        var (vm, _, clipboard) = Create();
        vm.Hash.FolderPath = dir.Path;
        await vm.Hash.GenerateCommand.ExecuteAsync();

        vm.Hash.CopyCommand.Execute(null);

        Assert.Equal("ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad  a.txt", clipboard.Text);
    }

    [Fact]
    public async Task ExportCommand_WritesFileChosenInDialog()
    {
        using var dir = new TempDirectory();
        dir.Write("a.txt", "abc");
        var (vm, dialogs, _) = Create();
        vm.Hash.FolderPath = dir.Path;
        await vm.Hash.GenerateCommand.ExecuteAsync();
        string target = dir.Combine("export.csv");
        dialogs.SaveFileToPick = target;

        vm.Hash.ExportCommand.Execute(null);

        Assert.True(File.Exists(target));
        Assert.Contains("a.txt", File.ReadAllText(target));
    }

    [Fact]
    public async Task ExportCommand_DialogCancelled_WritesNothing()
    {
        using var dir = new TempDirectory();
        dir.Write("a.txt", "abc");
        var (vm, dialogs, _) = Create();
        vm.Hash.FolderPath = dir.Path;
        await vm.Hash.GenerateCommand.ExecuteAsync();
        dialogs.SaveFileToPick = null;

        vm.Hash.ExportCommand.Execute(null);

        Assert.Empty(dialogs.Messages);
    }

    [Fact]
    public async Task ClearCommand_ResetsResults()
    {
        using var dir = new TempDirectory();
        dir.Write("a.txt", "abc");
        var (vm, _, _) = Create();
        vm.Hash.FolderPath = dir.Path;
        await vm.Hash.GenerateCommand.ExecuteAsync();

        vm.Hash.ClearCommand.Execute(null);

        Assert.Empty(vm.Hash.VisibleRows);
        Assert.True(vm.Hash.ShowEmptyState);
        Assert.False(vm.Hash.ExportCommand.CanExecute(null));
    }

    [Fact]
    public void BrowseCommand_SetsFolderFromDialog()
    {
        var (vm, dialogs, _) = Create();
        dialogs.FolderToPick = "C:\\picked";

        vm.Hash.BrowseCommand.Execute(null);

        Assert.Equal("C:\\picked", vm.Hash.FolderPath);
    }

    [Fact]
    public void BrowseCommand_Cancelled_KeepsExistingPath()
    {
        var (vm, dialogs, _) = Create();
        vm.Hash.FolderPath = "C:\\keep";
        dialogs.FolderToPick = null;

        vm.Hash.BrowseCommand.Execute(null);

        Assert.Equal("C:\\keep", vm.Hash.FolderPath);
    }
}

public class CompareTabViewModelTests
{
    private static (MainViewModel vm, FakeDialogService dialogs, FakeClipboard clipboard) Create()
    {
        var dialogs = new FakeDialogService();
        var clipboard = new FakeClipboard();
        return (new MainViewModel(dialogs, clipboard, new ImmediateDispatcher()), dialogs, clipboard);
    }

    private static async Task<(MainViewModel vm, FakeDialogService dialogs, FakeClipboard clipboard)> CompareSample(
        TempDirectory oldDir, TempDirectory newDir)
    {
        oldDir.Write("same.txt", "aaaa");
        newDir.Write("same.txt", "aaaa");
        oldDir.Write("mod.txt", "1111");
        newDir.Write("mod.txt", "2222");
        oldDir.Write("gone.txt", "g");
        newDir.Write("added.txt", "a");

        var created = Create();
        created.vm.Settings.IncludeSubfolders = true;
        created.vm.Compare.OldFolder = oldDir.Path;
        created.vm.Compare.NewFolder = newDir.Path;
        await created.vm.Compare.CompareCommand.ExecuteAsync();
        return created;
    }

    [Fact]
    public void CompareCommand_RequiresBothFolders()
    {
        var (vm, _, _) = Create();
        Assert.False(vm.Compare.CompareCommand.CanExecute(null));

        vm.Compare.OldFolder = "C:\\a";
        Assert.False(vm.Compare.CompareCommand.CanExecute(null));

        vm.Compare.NewFolder = "C:\\b";
        Assert.True(vm.Compare.CompareCommand.CanExecute(null));
    }

    [Fact]
    public async Task Compare_SetsCounts_AndHidesIdenticalByDefault()
    {
        using var oldDir = new TempDirectory();
        using var newDir = new TempDirectory();

        var (vm, _, _) = await CompareSample(oldDir, newDir);

        Assert.Equal(1, vm.Compare.IdenticalCount);
        Assert.Equal(1, vm.Compare.ModifiedCount);
        Assert.Equal(1, vm.Compare.AddedCount);
        Assert.Equal(1, vm.Compare.RemovedCount);
        Assert.Equal(3, vm.Compare.VisibleRows.Count);
        Assert.DoesNotContain(vm.Compare.VisibleRows, r => r.Status == ComparisonStatus.Identical);
        Assert.Equal("3 differenze rilevate", vm.Compare.Headline);
        Assert.False(vm.Compare.ShowEmptyState);
    }

    [Fact]
    public async Task StatusToggles_ChangeVisibleRows()
    {
        using var oldDir = new TempDirectory();
        using var newDir = new TempDirectory();
        var (vm, _, _) = await CompareSample(oldDir, newDir);

        vm.Compare.ShowIdentical = true;
        Assert.Equal(4, vm.Compare.VisibleRows.Count);

        vm.Compare.ShowModified = false;
        vm.Compare.ShowAdded = false;
        vm.Compare.ShowRemoved = false;
        Assert.Equal("same.txt", Assert.Single(vm.Compare.VisibleRows).RelativePath);
    }

    [Fact]
    public async Task SearchText_FiltersByPath()
    {
        using var oldDir = new TempDirectory();
        using var newDir = new TempDirectory();
        var (vm, _, _) = await CompareSample(oldDir, newDir);

        vm.Compare.SearchText = "MOD";

        Assert.Equal("mod.txt", Assert.Single(vm.Compare.VisibleRows).RelativePath);
    }

    [Fact]
    public async Task IdenticalFolders_HeadlineSaysNoDifferences()
    {
        using var oldDir = new TempDirectory();
        using var newDir = new TempDirectory();
        oldDir.Write("a.txt", "x");
        newDir.Write("a.txt", "x");
        var (vm, _, _) = Create();
        vm.Compare.OldFolder = oldDir.Path;
        vm.Compare.NewFolder = newDir.Path;

        await vm.Compare.CompareCommand.ExecuteAsync();

        Assert.Contains("Nessuna differenza", vm.Compare.Headline);
        Assert.Empty(vm.Compare.VisibleRows);
    }

    [Fact]
    public async Task Compare_WithMissingFolder_ShowsWarning()
    {
        using var dir = new TempDirectory();
        var (vm, dialogs, _) = Create();
        vm.Compare.OldFolder = dir.Path;
        vm.Compare.NewFolder = dir.Combine("missing");

        await vm.Compare.CompareCommand.ExecuteAsync();

        Assert.Equal(MessageKind.Warning, Assert.Single(dialogs.Messages).Kind);
        Assert.True(vm.Compare.ShowEmptyState);
    }

    [Fact]
    public void SwapCommand_ExchangesFolders()
    {
        var (vm, _, _) = Create();
        vm.Compare.OldFolder = "C:\\old";
        vm.Compare.NewFolder = "C:\\new";

        vm.Compare.SwapCommand.Execute(null);

        Assert.Equal("C:\\new", vm.Compare.OldFolder);
        Assert.Equal("C:\\old", vm.Compare.NewFolder);
    }

    [Fact]
    public async Task Rows_ExposeFriendlyStatusAndNotes()
    {
        using var oldDir = new TempDirectory();
        using var newDir = new TempDirectory();
        oldDir.Write("size.txt", "a");
        newDir.Write("size.txt", "abc");
        var (vm, _, _) = Create();
        vm.Compare.OldFolder = oldDir.Path;
        vm.Compare.NewFolder = newDir.Path;

        await vm.Compare.CompareCommand.ExecuteAsync();

        var row = Assert.Single(vm.Compare.VisibleRows);
        Assert.Equal("Modificato", row.StatusText);
        Assert.Equal("Dimensione diversa", row.Note);
        Assert.Equal(string.Empty, row.OldHashShort);
    }

    [Fact]
    public async Task ExportCommand_WritesComparisonFile()
    {
        using var oldDir = new TempDirectory();
        using var newDir = new TempDirectory();
        var (vm, dialogs, _) = await CompareSample(oldDir, newDir);
        string target = oldDir.Combine("report.json");
        dialogs.SaveFileToPick = target;

        vm.Compare.ExportCommand.Execute(null);

        Assert.True(File.Exists(target));
        Assert.Contains("\"Modified\"", File.ReadAllText(target));
    }

    [Fact]
    public async Task ExportCsaCommand_WritesAddedAndModified_AndWarnsAboutUnmappedPaths()
    {
        using var oldDir = new TempDirectory();
        using var newDir = new TempDirectory();
        var (vm, dialogs, _) = await CompareSample(oldDir, newDir);
        string workbook = CsaTestWorkbook.Create(oldDir.Path);
        dialogs.OpenFileToPick = workbook;

        await vm.Compare.ExportCsaCommand.ExecuteAsync();

        var sheetData = CsaExporterTests.ReadSheet(workbook).Root!.Elements().Single(e => e.Name.LocalName == "sheetData");
        var written = new[] { CsaExporterTests.CellText(sheetData, "D6"), CsaExporterTests.CellText(sheetData, "D7") };
        Assert.Equal(new[] { "added.txt", "mod.txt" }, written.OrderBy(n => n));
        Assert.Null(CsaExporterTests.CellText(sheetData, "D8"));

        // I file del campione non sono in app_vassallo/app_temp: l'utente viene avvisato.
        var message = Assert.Single(dialogs.Messages);
        Assert.Equal(MessageKind.Warning, message.Kind);
        Assert.Contains("mod.txt", message.Message);
    }

    [Fact]
    public async Task ExportCsaCommand_WithoutDifferences_ShowsInfoAndAsksNothing()
    {
        using var oldDir = new TempDirectory();
        using var newDir = new TempDirectory();
        oldDir.Write("a.txt", "x");
        newDir.Write("a.txt", "x");
        var (vm, dialogs, _) = Create();
        vm.Compare.OldFolder = oldDir.Path;
        vm.Compare.NewFolder = newDir.Path;
        await vm.Compare.CompareCommand.ExecuteAsync();
        dialogs.OpenFileToPick = "should-not-be-used.xlsx";

        await vm.Compare.ExportCsaCommand.ExecuteAsync();

        Assert.Equal(MessageKind.Information, Assert.Single(dialogs.Messages).Kind);
    }

    [Fact]
    public async Task ExportCsaCommand_DialogCancelled_ChangesNothing()
    {
        using var oldDir = new TempDirectory();
        using var newDir = new TempDirectory();
        var (vm, dialogs, _) = await CompareSample(oldDir, newDir);
        dialogs.OpenFileToPick = null;

        await vm.Compare.ExportCsaCommand.ExecuteAsync();

        Assert.Empty(dialogs.Messages);
        Assert.False(vm.Runner.IsBusy);
    }

    [Fact]
    public async Task CopyCommand_CopiesVisiblePaths()
    {
        using var oldDir = new TempDirectory();
        using var newDir = new TempDirectory();
        var (vm, _, clipboard) = await CompareSample(oldDir, newDir);

        vm.Compare.CopyCommand.Execute(null);

        Assert.NotNull(clipboard.Text);
        Assert.Contains("mod.txt", clipboard.Text);
        Assert.Contains("added.txt", clipboard.Text);
        Assert.DoesNotContain("same.txt", clipboard.Text);
    }

    [Fact]
    public async Task ClearCommand_ResetsEverything()
    {
        using var oldDir = new TempDirectory();
        using var newDir = new TempDirectory();
        var (vm, _, _) = await CompareSample(oldDir, newDir);

        vm.Compare.ClearCommand.Execute(null);

        Assert.True(vm.Compare.ShowEmptyState);
        Assert.Empty(vm.Compare.VisibleRows);
        Assert.Equal(0, vm.Compare.ModifiedCount);
        Assert.Equal(string.Empty, vm.Compare.Headline);
    }
}

public class OperationRunnerTests
{
    [Fact]
    public async Task RunAsync_Completed_ResetsBusyState()
    {
        var runner = new OperationRunner(new ImmediateDispatcher(), new FakeDialogService());
        var busyStates = new List<bool>();
        runner.IsBusyChanged += (_, _) => busyStates.Add(runner.IsBusy);

        var outcome = await runner.RunAsync("start", (_, _) => Task.CompletedTask);

        Assert.Equal(OperationOutcome.Completed, outcome);
        Assert.Equal(new[] { true, false }, busyStates);
        Assert.False(runner.IsBusy);
    }

    [Fact]
    public async Task RunAsync_Exception_ShowsErrorDialog_AndReportsFailed()
    {
        var dialogs = new FakeDialogService();
        var runner = new OperationRunner(new ImmediateDispatcher(), dialogs);

        var outcome = await runner.RunAsync("start", (_, _) => throw new InvalidOperationException("boom"));

        Assert.Equal(OperationOutcome.Failed, outcome);
        Assert.Equal(MessageKind.Error, Assert.Single(dialogs.Messages).Kind);
        Assert.Contains("boom", runner.Status);
        Assert.False(runner.IsBusy);
    }

    [Fact]
    public async Task Cancel_DuringRun_ProducesCancelledOutcome()
    {
        var runner = new OperationRunner(new ImmediateDispatcher(), new FakeDialogService());
        var started = new TaskCompletionSource();

        Task<OperationOutcome> run = runner.RunAsync("start", async (_, token) =>
        {
            started.SetResult();
            await Task.Delay(Timeout.Infinite, token);
        });

        await started.Task;
        runner.Cancel();

        Assert.Equal(OperationOutcome.Cancelled, await run);
        Assert.False(runner.IsBusy);
    }

    [Fact]
    public async Task RunAsync_WhileBusy_IsRejected()
    {
        var runner = new OperationRunner(new ImmediateDispatcher(), new FakeDialogService());
        var gate = new TaskCompletionSource();
        var started = new TaskCompletionSource();

        Task<OperationOutcome> first = runner.RunAsync("one", async (_, _) =>
        {
            started.SetResult();
            await gate.Task;
        });
        await started.Task;

        var second = await runner.RunAsync("two", (_, _) => Task.CompletedTask);

        Assert.Equal(OperationOutcome.Failed, second);
        gate.SetResult();
        Assert.Equal(OperationOutcome.Completed, await first);
    }
}
