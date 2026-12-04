using HashGeneratorV3.Core.Engine;
using HashGeneratorV3.Core.Export;
using HashGeneratorV3.Core.Hashing;
using HashGeneratorV3.Core.Models;
using HashGeneratorV3.Core.Mvvm;
using HashGeneratorV3.Core.Services;
using HashGeneratorV3.Core.Utilities;

namespace HashGeneratorV3.Core.ViewModels;

/// <summary>Scheda "Genera hash".</summary>
public sealed class HashTabViewModel : ObservableObject
{
    private readonly SettingsViewModel _settings;
    private readonly OperationRunner _runner;
    private readonly IDialogService _dialogs;
    private readonly IClipboardService _clipboard;
    private readonly FolderHasher _hasher = new();

    private string _folderPath = string.Empty;
    private string _searchText = string.Empty;
    private FolderHashResult? _result;
    private IReadOnlyList<HashRowViewModel> _allRows = Array.Empty<HashRowViewModel>();
    private IReadOnlyList<HashRowViewModel> _visibleRows = Array.Empty<HashRowViewModel>();
    private string _summary = "Seleziona una cartella e premi “Genera hash”.";

    public HashTabViewModel(
        SettingsViewModel settings,
        OperationRunner runner,
        IDialogService dialogs,
        IClipboardService clipboard)
    {
        _settings = settings;
        _runner = runner;
        _dialogs = dialogs;
        _clipboard = clipboard;

        BrowseCommand = new RelayCommand(Browse, () => !_runner.IsBusy);
        GenerateCommand = new AsyncRelayCommand(GenerateAsync, CanGenerate);
        ExportCommand = new RelayCommand(Export, () => _result is not null && !_runner.IsBusy);
        CopyCommand = new RelayCommand(CopyHashes, () => _visibleRows.Count > 0);
        ClearCommand = new RelayCommand(Clear, () => _result is not null && !_runner.IsBusy);

        _runner.IsBusyChanged += (_, _) => RefreshCommands();
    }

    public RelayCommand BrowseCommand { get; }
    public AsyncRelayCommand GenerateCommand { get; }
    public RelayCommand ExportCommand { get; }
    public RelayCommand CopyCommand { get; }
    public RelayCommand ClearCommand { get; }

    public string FolderPath
    {
        get => _folderPath;
        set
        {
            if (SetProperty(ref _folderPath, value ?? string.Empty))
                GenerateCommand.RaiseCanExecuteChanged();
        }
    }

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value ?? string.Empty))
                ApplyFilter();
        }
    }

    public IReadOnlyList<HashRowViewModel> VisibleRows
    {
        get => _visibleRows;
        private set => SetProperty(ref _visibleRows, value);
    }

    public string Summary
    {
        get => _summary;
        private set => SetProperty(ref _summary, value);
    }

    public bool ShowEmptyState => _result is null;

    public FolderHashResult? Result => _result;

    private bool CanGenerate() => !_runner.IsBusy && !string.IsNullOrWhiteSpace(FolderPath);

    private void RefreshCommands()
    {
        BrowseCommand.RaiseCanExecuteChanged();
        GenerateCommand.RaiseCanExecuteChanged();
        ExportCommand.RaiseCanExecuteChanged();
        ClearCommand.RaiseCanExecuteChanged();
    }

    private void Browse()
    {
        string? picked = _dialogs.PickFolder("Seleziona la cartella da analizzare", FolderPath);
        if (!string.IsNullOrEmpty(picked)) FolderPath = picked;
    }

    private async Task GenerateAsync()
    {
        string folder = FolderPath.Trim().Trim('"');
        if (!Directory.Exists(folder))
        {
            _dialogs.ShowMessage("Cartella non valida", $"La cartella indicata non esiste:\n{folder}", MessageKind.Warning);
            return;
        }

        var options = _settings.BuildOptions();
        FolderHashResult? result = null;

        OperationOutcome outcome = await _runner.RunAsync(
            "Calcolo degli hash in corso…",
            async (progress, token) =>
            {
                result = await _hasher.HashFolderAsync(folder, options, progress, token);
            });

        if (outcome == OperationOutcome.Completed && result is not null)
        {
            SetResult(result);
            _runner.SetStatus(
                $"Completato: {result.FileCount:N0} file in {result.Duration.TotalSeconds:0.0} s" +
                (result.ErrorCount > 0 ? $" ({result.ErrorCount:N0} con errori)" : string.Empty));
        }
    }

    private void SetResult(FolderHashResult result)
    {
        _result = result;
        _allRows = result.Items.Select(i => new HashRowViewModel(i)).ToArray();
        OnPropertyChanged(nameof(ShowEmptyState));
        ApplyFilter();
        RefreshCommands();
    }

    private void ApplyFilter()
    {
        string term = SearchText.Trim();
        VisibleRows = term.Length == 0
            ? _allRows
            : _allRows.Where(r =>
                    r.RelativePath.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    (r.Hash?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false))
                .ToArray();

        UpdateSummary();
        CopyCommand.RaiseCanExecuteChanged();
    }

    private void UpdateSummary()
    {
        if (_result is null)
        {
            Summary = "Seleziona una cartella e premi “Genera hash”.";
            return;
        }

        Summary =
            $"{_visibleRows.Count:N0} di {_allRows.Count:N0} file • {ByteSize.Format(_result.TotalBytes)} • " +
            $"{_result.Algorithm.DisplayName()} • {_result.ErrorCount:N0} errori • {_result.Duration.TotalSeconds:0.0} s";
    }

    private void CopyHashes()
    {
        string text = string.Join(
            Environment.NewLine,
            _visibleRows.Where(r => !r.HasError).Select(r => $"{r.Hash}  {r.RelativePath}"));
        if (text.Length == 0) return;

        _clipboard.SetText(text);
        _runner.SetStatus("Hash copiati negli appunti");
    }

    private void Export()
    {
        if (_result is null) return;

        string? path = _dialogs.PickSaveFile(
            "Esporta hash",
            $"hash-{_result.Algorithm.ToString().ToLowerInvariant()}.csv",
            "CSV (*.csv)|*.csv|JSON (*.json)|*.json|Testo checksum (*.txt)|*.txt");
        if (string.IsNullOrEmpty(path)) return;

        try
        {
            ResultExporter.SaveHashes(path, _result);
            _runner.SetStatus($"Esportato: {path}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _dialogs.ShowMessage("Esportazione non riuscita", ex.Message, MessageKind.Error);
        }
    }

    private void Clear()
    {
        _result = null;
        _allRows = Array.Empty<HashRowViewModel>();
        SearchText = string.Empty;
        OnPropertyChanged(nameof(ShowEmptyState));
        ApplyFilter();
        RefreshCommands();
        _runner.SetStatus("Pronto");
    }
}
