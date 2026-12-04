using System.Text;
using HashGeneratorV3.Core.Services;

namespace HashGeneratorV3.Tests.Helpers;

/// <summary>Cartella temporanea eliminata al Dispose.</summary>
public sealed class TempDirectory : IDisposable
{
    public TempDirectory()
    {
        Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "hg3-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path);
    }

    public string Path { get; }

    /// <summary>Crea (o sovrascrive) un file di testo con percorso relativo; crea le sottocartelle.</summary>
    public string Write(string relativePath, string content)
    {
        string full = Prepare(relativePath);
        File.WriteAllText(full, content, new UTF8Encoding(false));
        return full;
    }

    public string WriteBytes(string relativePath, byte[] content)
    {
        string full = Prepare(relativePath);
        File.WriteAllBytes(full, content);
        return full;
    }

    public string Combine(string relativePath) => System.IO.Path.Combine(Path, relativePath);

    private string Prepare(string relativePath)
    {
        string full = System.IO.Path.Combine(Path, relativePath);
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(full)!);
        return full;
    }

    public void Dispose()
    {
        try { Directory.Delete(Path, true); } catch { /* best effort */ }
    }
}

/// <summary>IProgress sincrono che registra tutti i valori (Progress&lt;T&gt; sarebbe asincrono).</summary>
public sealed class RecordingProgress<T> : IProgress<T>
{
    private readonly List<T> _items = new();
    private readonly object _lock = new();

    public void Report(T value)
    {
        lock (_lock) _items.Add(value);
    }

    public IReadOnlyList<T> Items
    {
        get { lock (_lock) return _items.ToArray(); }
    }
}

public sealed class ImmediateDispatcher : IUiDispatcher
{
    public void Post(Action action) => action();
}

public sealed class FakeDialogService : IDialogService
{
    public string? FolderToPick { get; set; }
    public string? SaveFileToPick { get; set; }
    public string? OpenFileToPick { get; set; }
    public List<(string Title, string Message, MessageKind Kind)> Messages { get; } = new();

    public string? PickFolder(string title, string? initialFolder) => FolderToPick;

    public string? PickSaveFile(string title, string suggestedFileName, string filter) => SaveFileToPick;

    public string? PickOpenFile(string title, string filter) => OpenFileToPick;

    public void ShowMessage(string title, string message, MessageKind kind) => Messages.Add((title, message, kind));
}

public sealed class FakeClipboard : IClipboardService
{
    public string? Text { get; private set; }

    public void SetText(string text) => Text = text;
}
