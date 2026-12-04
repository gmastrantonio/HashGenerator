namespace HashGeneratorV3.Core.Services;

public enum MessageKind
{
    Information,
    Warning,
    Error
}

/// <summary>Dialoghi di sistema (implementati dal livello WPF, sostituiti da finti nei test).</summary>
public interface IDialogService
{
    /// <summary>Selezione cartella. Null se annullata.</summary>
    string? PickFolder(string title, string? initialFolder);

    /// <summary>Selezione file di destinazione. <paramref name="filter"/> in formato WPF. Null se annullata.</summary>
    string? PickSaveFile(string title, string suggestedFileName, string filter);

    /// <summary>Selezione di un file esistente. <paramref name="filter"/> in formato WPF. Null se annullata.</summary>
    string? PickOpenFile(string title, string filter);

    void ShowMessage(string title, string message, MessageKind kind);
}

public interface IClipboardService
{
    void SetText(string text);
}

/// <summary>Esegue un'azione sul thread della UI.</summary>
public interface IUiDispatcher
{
    void Post(Action action);
}
