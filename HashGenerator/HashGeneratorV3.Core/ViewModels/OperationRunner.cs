using System.Diagnostics;
using HashGeneratorV3.Core.Mvvm;
using HashGeneratorV3.Core.Progress;
using HashGeneratorV3.Core.Services;
using HashGeneratorV3.Core.Utilities;

namespace HashGeneratorV3.Core.ViewModels;

public enum OperationOutcome
{
    Completed,
    Cancelled,
    Failed
}

/// <summary>
/// Esegue una sola operazione lunga alla volta, gestendo annullamento, progresso ed errori.
/// È condiviso dalle schede, così la barra di stato è unica e non si lanciano due operazioni insieme.
/// </summary>
public sealed class OperationRunner : ObservableObject
{
    private readonly IUiDispatcher _ui;
    private readonly IDialogService _dialogs;
    private CancellationTokenSource? _cts;
    private Stopwatch? _stopwatch;

    private bool _isBusy;
    private bool _isIndeterminate;
    private double _percent;
    private string _progressText = string.Empty;
    private string _status = "Pronto";

    public OperationRunner(IUiDispatcher ui, IDialogService dialogs)
    {
        _ui = ui;
        _dialogs = dialogs;
        CancelCommand = new RelayCommand(Cancel, () => IsBusy);
    }

    public RelayCommand CancelCommand { get; }

    /// <summary>Sollevato quando cambia <see cref="IsBusy"/> (le schede aggiornano i loro comandi).</summary>
    public event EventHandler? IsBusyChanged;

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            if (!SetProperty(ref _isBusy, value)) return;
            CancelCommand.RaiseCanExecuteChanged();
            IsBusyChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public bool IsIndeterminate
    {
        get => _isIndeterminate;
        private set => SetProperty(ref _isIndeterminate, value);
    }

    /// <summary>Avanzamento 0-100.</summary>
    public double Percent
    {
        get => _percent;
        private set => SetProperty(ref _percent, value);
    }

    public string ProgressText
    {
        get => _progressText;
        private set => SetProperty(ref _progressText, value);
    }

    public string Status
    {
        get => _status;
        private set => SetProperty(ref _status, value);
    }

    public void SetStatus(string status) => Status = status;

    public void Cancel()
    {
        if (_cts is null || _cts.IsCancellationRequested) return;
        _cts.Cancel();
        Status = "Annullamento in corso…";
    }

    public async Task<OperationOutcome> RunAsync(
        string startStatus,
        Func<IProgress<ScanProgress>, CancellationToken, Task> work)
    {
        if (IsBusy) return OperationOutcome.Failed;

        _cts = new CancellationTokenSource();
        CancellationToken token = _cts.Token;
        _stopwatch = Stopwatch.StartNew();

        Percent = 0;
        ProgressText = string.Empty;
        IsIndeterminate = true;
        Status = startStatus;
        IsBusy = true;

        var progress = new SyncProgress<ScanProgress>(p => _ui.Post(() => Apply(p)));

        try
        {
            await work(progress, token);
            return OperationOutcome.Completed;
        }
        catch (OperationCanceledException)
        {
            Status = "Operazione annullata";
            return OperationOutcome.Cancelled;
        }
        catch (Exception ex)
        {
            Status = "Errore: " + ex.Message;
            _dialogs.ShowMessage("Errore", ex.Message, MessageKind.Error);
            return OperationOutcome.Failed;
        }
        finally
        {
            IsBusy = false;
            IsIndeterminate = false;
            _stopwatch?.Stop();
            _cts?.Dispose();
            _cts = null;
        }
    }

    private void Apply(ScanProgress p)
    {
        // Notifiche arrivate in ritardo dopo la fine dell'operazione vanno ignorate.
        if (!IsBusy) return;

        IsIndeterminate = p.Phase == ScanPhase.Scanning;
        Percent = p.Fraction * 100.0;

        if (p.Phase == ScanPhase.Scanning)
        {
            ProgressText = "Scansione delle cartelle…";
            return;
        }

        double seconds = _stopwatch?.Elapsed.TotalSeconds ?? 0;
        string speed = seconds > 0.5 && p.BytesDone > 0
            ? $" • {ByteSize.Format((long)(p.BytesDone / seconds))}/s"
            : string.Empty;

        ProgressText =
            $"{p.FilesDone:N0} / {p.FilesTotal:N0} file • {ByteSize.Format(p.BytesDone)} / {ByteSize.Format(p.BytesTotal)}{speed}";
    }
}
