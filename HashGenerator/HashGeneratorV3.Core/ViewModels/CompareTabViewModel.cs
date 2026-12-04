using HashGeneratorV3.Core.Engine;
using HashGeneratorV3.Core.Export;
using HashGeneratorV3.Core.Hashing;
using HashGeneratorV3.Core.Models;
using HashGeneratorV3.Core.Mvvm;
using HashGeneratorV3.Core.Services;

namespace HashGeneratorV3.Core.ViewModels;

/// <summary>Scheda "Confronta cartelle".</summary>
public sealed class CompareTabViewModel : ObservableObject
{
    private readonly SettingsViewModel _settings;
    private readonly OperationRunner _runner;
    private readonly IDialogService _dialogs;
    private readonly IClipboardService _clipboard;
    private readonly FolderComparer _comparer = new();

    private string _oldFolder = string.Empty;
    private string _newFolder = string.Empty;
    private string _searchText = string.Empty;
    private bool _showIdentical;
    private bool _showModified = true;
    private bool _showAdded = true;
    private bool _showRemoved = true;
    private bool _showErrors = true;

    private ComparisonResult? _result;
    private IReadOnlyList<ComparisonRowViewModel> _allRows = Array.Empty<ComparisonRowViewModel>();
    private IReadOnlyList<ComparisonRowViewModel> _visibleRows = Array.Empty<ComparisonRowViewModel>();
    private string _headline = string.Empty;
    private string _summary = string.Empty;

    public CompareTabViewModel(
        SettingsViewModel settings,
        OperationRunner runner,
        IDialogService dialogs,
        IClipboardService clipboard)
    {
        _settings = settings;
        _runner = runner;
        _dialogs = dialogs;
        _clipboard = clipboard;

        BrowseOldCommand = new RelayCommand(() => Browse(true), () => !_runner.IsBusy);
        BrowseNewCommand = new RelayCommand(() => Browse(false), () => !_runner.IsBusy);
        SwapCommand = new RelayCommand(Swap, () => !_runner.IsBusy);
        CompareCommand = new AsyncRelayCommand(CompareAsync, CanCompare);
        ExportCommand = new RelayCommand(Export, () => _result is not null && !_runner.IsBusy);
        ExportCsaCommand = new AsyncRelayCommand(ExportCsaAsync, () => _result is not null && !_runner.IsBusy);
        CopyCommand = new RelayCommand(CopyPaths, () => _visibleRows.Count > 0);
        ClearCommand = new RelayCommand(Clear, () => _result is not null && !_runner.IsBusy);

        _runner.IsBusyChanged += (_, _) => RefreshCommands();
    }

    public RelayCommand BrowseOldCommand { get; }
    public RelayCommand BrowseNewCommand { get; }
    public RelayCommand SwapCommand { get; }
    public AsyncRelayCommand CompareCommand { get; }
    public RelayCommand ExportCommand { get; }
    public AsyncRelayCommand ExportCsaCommand { get; }
    public RelayCommand CopyCommand { get; }
    public RelayCommand ClearCommand { get; }

    public string OldFolder
    {
        get => _oldFolder;
        set
        {
            if (SetProperty(ref _oldFolder, value ?? string.Empty))
                CompareCommand.RaiseCanExecuteChanged();
        }
    }

    public string NewFolder
    {
        get => _newFolder;
        set
        {
            if (SetProperty(ref _newFolder, value ?? string.Empty))
                CompareCommand.RaiseCanExecuteChanged();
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

    public bool ShowIdentical
    {
        get => _showIdentical;
        set { if (SetProperty(ref _showIdentical, value)) ApplyFilter(); }
    }

    public bool ShowModified
    {
        get => _showModified;
        set { if (SetProperty(ref _showModified, value)) ApplyFilter(); }
    }

    public bool ShowAdded
    {
        get => _showAdded;
        set { if (SetProperty(ref _showAdded, value)) ApplyFilter(); }
    }

    public bool ShowRemoved
    {
        get => _showRemoved;
        set { if (SetProperty(ref _showRemoved, value)) ApplyFilter(); }
    }

    public bool ShowErrors
    {
        get => _showErrors;
        set { if (SetProperty(ref _showErrors, value)) ApplyFilter(); }
    }

    public int IdenticalCount => _result?.IdenticalCount ?? 0;
    public int ModifiedCount => _result?.ModifiedCount ?? 0;
    public int AddedCount => _result?.AddedCount ?? 0;
    public int RemovedCount => _result?.RemovedCount ?? 0;
    public int ErrorCount => _result?.ErrorCount ?? 0;

    public IReadOnlyList<ComparisonRowViewModel> VisibleRows
    {
        get => _visibleRows;
        private set => SetProperty(ref _visibleRows, value);
    }

    /// <summary>Messaggio principale dell'esito (es. "12 differenze rilevate").</summary>
    public string Headline
    {
        get => _headline;
        private set => SetProperty(ref _headline, value);
    }

    public string Summary
    {
        get => _summary;
        private set => SetProperty(ref _summary, value);
    }

    public bool ShowEmptyState => _result is null;

    public ComparisonResult? Result => _result;

    private bool CanCompare() =>
        !_runner.IsBusy && !string.IsNullOrWhiteSpace(OldFolder) && !string.IsNullOrWhiteSpace(NewFolder);

    private void RefreshCommands()
    {
        BrowseOldCommand.RaiseCanExecuteChanged();
        BrowseNewCommand.RaiseCanExecuteChanged();
        SwapCommand.RaiseCanExecuteChanged();
        CompareCommand.RaiseCanExecuteChanged();
        ExportCommand.RaiseCanExecuteChanged();
        ExportCsaCommand.RaiseCanExecuteChanged();
        ClearCommand.RaiseCanExecuteChanged();
    }

    private void Browse(bool isOld)
    {
        string title = isOld ? "Seleziona la cartella VECCHIA (riferimento)" : "Seleziona la cartella NUOVA (da verificare)";
        string? picked = _dialogs.PickFolder(title, isOld ? OldFolder : NewFolder);
        if (string.IsNullOrEmpty(picked)) return;

        if (isOld) OldFolder = picked;
        else NewFolder = picked;
    }

    private void Swap()
    {
        string tmp = OldFolder;
        OldFolder = NewFolder;
        NewFolder = tmp;
    }

    private async Task CompareAsync()
    {
        string oldFolder = OldFolder.Trim().Trim('"');
        string newFolder = NewFolder.Trim().Trim('"');

        if (!Directory.Exists(oldFolder) || !Directory.Exists(newFolder))
        {
            string missing = !Directory.Exists(oldFolder) ? oldFolder : newFolder;
            _dialogs.ShowMessage("Cartella non valida", $"La cartella indicata non esiste:\n{missing}", MessageKind.Warning);
            return;
        }

        var options = _settings.BuildOptions();
        ComparisonResult? result = null;

        OperationOutcome outcome = await _runner.RunAsync(
            "Confronto in corso…",
            async (progress, token) =>
            {
                result = await _comparer.CompareAsync(oldFolder, newFolder, options, progress, token);
            });

        if (outcome == OperationOutcome.Completed && result is not null)
        {
            SetResult(result);
            _runner.SetStatus(
                $"Confronto completato in {result.Duration.TotalSeconds:0.0} s • " +
                $"{result.FilesHashed:N0} file letti su {result.Items.Count:N0}");
        }
    }

    private void SetResult(ComparisonResult result)
    {
        _result = result;
        _allRows = result.Items.Select(i => new ComparisonRowViewModel(i)).ToArray();

        int differences = result.Items.Count - result.IdenticalCount;
        Headline = result.Items.Count == 0
            ? "Nessun file trovato con i filtri correnti."
            : differences == 0
                ? "Nessuna differenza: le cartelle coincidono."
                : $"{differences:N0} {(differences == 1 ? "differenza rilevata" : "differenze rilevate")}";

        OnPropertyChanged(nameof(ShowEmptyState));
        OnPropertyChanged(nameof(IdenticalCount));
        OnPropertyChanged(nameof(ModifiedCount));
        OnPropertyChanged(nameof(AddedCount));
        OnPropertyChanged(nameof(RemovedCount));
        OnPropertyChanged(nameof(ErrorCount));

        ApplyFilter();
        RefreshCommands();
    }

    private bool IsVisible(ComparisonStatus status) => status switch
    {
        ComparisonStatus.Identical => ShowIdentical,
        ComparisonStatus.Modified => ShowModified,
        ComparisonStatus.Added => ShowAdded,
        ComparisonStatus.Removed => ShowRemoved,
        _ => ShowErrors
    };

    private void ApplyFilter()
    {
        string term = SearchText.Trim();
        VisibleRows = _allRows
            .Where(r => IsVisible(r.Status) &&
                        (term.Length == 0 || r.RelativePath.Contains(term, StringComparison.OrdinalIgnoreCase)))
            .ToArray();

        Summary = _result is null
            ? string.Empty
            : $"{_visibleRows.Count:N0} righe visibili su {_allRows.Count:N0} • {_result.Algorithm.DisplayName()}";

        CopyCommand.RaiseCanExecuteChanged();
    }

    private void CopyPaths()
    {
        string text = string.Join(Environment.NewLine, _visibleRows.Select(r => r.RelativePath));
        if (text.Length == 0) return;

        _clipboard.SetText(text);
        _runner.SetStatus("Percorsi copiati negli appunti");
    }

    private void Export()
    {
        if (_result is null) return;

        string? path = _dialogs.PickSaveFile(
            "Esporta confronto",
            "confronto.csv",
            "CSV (*.csv)|*.csv|JSON (*.json)|*.json|Testo (*.txt)|*.txt");
        if (string.IsNullOrEmpty(path)) return;

        try
        {
            ResultExporter.SaveComparison(path, _result);
            _runner.SetStatus($"Esportato: {path}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _dialogs.ShowMessage("Esportazione non riuscita", ex.Message, MessageKind.Error);
        }
    }

    /// <summary>
    /// Scrive i file aggiunti e modificati nel documento CSA scelto dall'utente
    /// (scheda "Processi Utente", dalla riga 6). Vedi <see cref="CsaExporter"/>.
    /// </summary>
    private async Task ExportCsaAsync()
    {
        if (_result is null) return;
        ComparisonResult result = _result;

        if (result.AddedCount + result.ModifiedCount == 0)
        {
            _dialogs.ShowMessage("Esporta CSA", "Il confronto non ha file aggiunti o modificati da esportare.", MessageKind.Information);
            return;
        }

        string? path = _dialogs.PickOpenFile("Scegli il documento CSA da compilare", "Excel (*.xlsx)|*.xlsx");
        if (string.IsNullOrEmpty(path)) return;

        IReadOnlyList<CsaRow> rows = Array.Empty<CsaRow>();
        OperationOutcome outcome = await _runner.RunAsync(
            "Esportazione CSA in corso…",
            (_, token) => Task.Run(() =>
            {
                rows = CsaExporter.BuildRows(result, token);
                token.ThrowIfCancellationRequested();
                CsaExporter.WriteToWorkbook(path, rows);
            }, token));

        if (outcome != OperationOutcome.Completed) return;

        _runner.SetStatus($"CSA aggiornato: {rows.Count:N0} file scritti in {Path.GetFileName(path)}");

        string[] unmapped = rows.Where(r => !r.PathMapped).Select(r => r.ExecutionPath).ToArray();
        string message = $"{rows.Count:N0} file scritti nella scheda \"{CsaExporter.SheetName}\" " +
                         $"(righe {CsaExporter.FirstDataRow}–{CsaExporter.FirstDataRow + rows.Count - 1}).";
        if (unmapped.Length > 0)
        {
            message += "\n\nPercorsi fuori da app_vassallo e app_temp, scritti come percorso relativo da correggere a mano:\n" +
                       string.Join("\n", unmapped.Take(15)) +
                       (unmapped.Length > 15 ? $"\n… e altri {unmapped.Length - 15}" : string.Empty);
        }
        _dialogs.ShowMessage("Esporta CSA", message, unmapped.Length > 0 ? MessageKind.Warning : MessageKind.Information);
    }

    private void Clear()
    {
        _result = null;
        _allRows = Array.Empty<ComparisonRowViewModel>();
        Headline = string.Empty;
        SearchText = string.Empty;
        OnPropertyChanged(nameof(ShowEmptyState));
        OnPropertyChanged(nameof(IdenticalCount));
        OnPropertyChanged(nameof(ModifiedCount));
        OnPropertyChanged(nameof(AddedCount));
        OnPropertyChanged(nameof(RemovedCount));
        OnPropertyChanged(nameof(ErrorCount));
        ApplyFilter();
        RefreshCommands();
        _runner.SetStatus("Pronto");
    }
}
