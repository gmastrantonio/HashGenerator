using HashGeneratorV3.Core.Mvvm;
using HashGeneratorV3.Core.Services;

namespace HashGeneratorV3.Core.ViewModels;

/// <summary>Radice dei ViewModel della finestra principale.</summary>
public sealed class MainViewModel : ObservableObject
{
    private int _selectedTabIndex;

    public MainViewModel(IDialogService dialogs, IClipboardService clipboard, IUiDispatcher dispatcher)
    {
        Runner = new OperationRunner(dispatcher, dialogs);
        Settings = new SettingsViewModel();
        Hash = new HashTabViewModel(Settings, Runner, dialogs, clipboard);
        Compare = new CompareTabViewModel(Settings, Runner, dialogs, clipboard);

        RunCurrentCommand = new RelayCommand(RunCurrent);
    }

    public OperationRunner Runner { get; }
    public SettingsViewModel Settings { get; }
    public HashTabViewModel Hash { get; }
    public CompareTabViewModel Compare { get; }

    /// <summary>F5: esegue l'operazione della scheda attiva.</summary>
    public RelayCommand RunCurrentCommand { get; }

    public int SelectedTabIndex
    {
        get => _selectedTabIndex;
        set => SetProperty(ref _selectedTabIndex, value);
    }

    public string VersionText { get; } =
        "v" + (typeof(MainViewModel).Assembly.GetName().Version?.ToString(3) ?? "3.0.0");

    private void RunCurrent()
    {
        if (SelectedTabIndex == 0)
            _ = Hash.GenerateCommand.ExecuteAsync();
        else
            _ = Compare.CompareCommand.ExecuteAsync();
    }
}
