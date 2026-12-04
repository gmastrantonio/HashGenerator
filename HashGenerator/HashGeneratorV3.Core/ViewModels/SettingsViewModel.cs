using System.Collections.ObjectModel;
using HashGeneratorV3.Core.Hashing;
using HashGeneratorV3.Core.Mvvm;
using HashGeneratorV3.Core.Scanning;

namespace HashGeneratorV3.Core.ViewModels;

public sealed record AlgorithmOption(HashAlgorithmKind Kind, string Name);

public sealed record ParallelismOption(int Value, string Label);

public sealed class ExtensionOptionViewModel : ObservableObject
{
    private bool _isSelected;

    public ExtensionOptionViewModel(string extension, bool isSelected = false)
    {
        Extension = extension;
        _isSelected = isSelected;
    }

    public string Extension { get; }

    public bool IsSelected
    {
        get => _isSelected;
        set => SetProperty(ref _isSelected, value);
    }
}

/// <summary>Impostazioni di scansione condivise dalle due schede.</summary>
public sealed class SettingsViewModel : ObservableObject
{
    public static readonly string[] PresetExtensions = { "exe", "dll", "bat", "cmd", "ps1", "reg", "msi" };

    private HashAlgorithmKind _selectedAlgorithm = HashAlgorithmKind.Sha256;
    private bool _useAllFiles = true;
    private string _customExtensions = string.Empty;
    private bool _includeSubfolders = true;
    private bool _hashAllFiles;
    private bool _uppercaseHex;
    private int _selectedParallelism;

    public SettingsViewModel()
    {
        AlgorithmOptions = Enum.GetValues<HashAlgorithmKind>()
            .Select(k => new AlgorithmOption(k, k.DisplayName()))
            .ToArray();

        ParallelismOptions = new[]
        {
            new ParallelismOption(0, "Automatico"),
            new ParallelismOption(1, "1 (consigliato per HDD)"),
            new ParallelismOption(2, "2"),
            new ParallelismOption(4, "4"),
            new ParallelismOption(8, "8"),
            new ParallelismOption(16, "16")
        };

        Extensions = new ObservableCollection<ExtensionOptionViewModel>(
            PresetExtensions.Select(e => new ExtensionOptionViewModel(e)));
    }

    public IReadOnlyList<AlgorithmOption> AlgorithmOptions { get; }
    public IReadOnlyList<ParallelismOption> ParallelismOptions { get; }
    public ObservableCollection<ExtensionOptionViewModel> Extensions { get; }

    public HashAlgorithmKind SelectedAlgorithm
    {
        get => _selectedAlgorithm;
        set => SetProperty(ref _selectedAlgorithm, value);
    }

    /// <summary>Se true nessun filtro per estensione.</summary>
    public bool UseAllFiles
    {
        get => _useAllFiles;
        set
        {
            if (SetProperty(ref _useAllFiles, value))
                OnPropertyChanged(nameof(CanEditExtensions));
        }
    }

    public bool CanEditExtensions => !UseAllFiles;

    /// <summary>Estensioni aggiuntive separate da virgola, punto e virgola o spazio.</summary>
    public string CustomExtensions
    {
        get => _customExtensions;
        set => SetProperty(ref _customExtensions, value ?? string.Empty);
    }

    public bool IncludeSubfolders
    {
        get => _includeSubfolders;
        set => SetProperty(ref _includeSubfolders, value);
    }

    public bool HashAllFiles
    {
        get => _hashAllFiles;
        set => SetProperty(ref _hashAllFiles, value);
    }

    public bool UppercaseHex
    {
        get => _uppercaseHex;
        set => SetProperty(ref _uppercaseHex, value);
    }

    /// <summary>0 = automatico.</summary>
    public int SelectedParallelism
    {
        get => _selectedParallelism;
        set => SetProperty(ref _selectedParallelism, value);
    }

    /// <summary>Estensioni effettive (vuoto = tutti i file).</summary>
    public IReadOnlyList<string> GetEffectiveExtensions()
    {
        if (UseAllFiles) return Array.Empty<string>();

        IEnumerable<string> custom = CustomExtensions.Split(
            new[] { ',', ';', ' ', '\t', '\r', '\n' },
            StringSplitOptions.RemoveEmptyEntries);

        return ScanOptions.NormalizeExtensions(
            Extensions.Where(e => e.IsSelected).Select(e => e.Extension).Concat(custom));
    }

    /// <summary>Descrizione breve del filtro attivo, per i riepiloghi.</summary>
    public string FilterDescription
    {
        get
        {
            IReadOnlyList<string> ext = GetEffectiveExtensions();
            return ext.Count == 0 ? "tutti i file" : string.Join(" ", ext);
        }
    }

    public ScanOptions BuildOptions() => new()
    {
        Algorithm = SelectedAlgorithm,
        Extensions = GetEffectiveExtensions(),
        IncludeSubfolders = IncludeSubfolders,
        MaxDegreeOfParallelism = SelectedParallelism,
        HashAllFiles = HashAllFiles,
        UppercaseHex = UppercaseHex
    };
}
