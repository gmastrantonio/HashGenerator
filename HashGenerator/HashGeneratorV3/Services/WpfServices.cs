using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Threading;
using HashGeneratorV3.Core.Services;
using Microsoft.Win32;

namespace HashGeneratorV3.Services;

internal sealed class WpfDispatcher : IUiDispatcher
{
    private readonly Dispatcher _dispatcher;

    public WpfDispatcher(Dispatcher dispatcher) => _dispatcher = dispatcher;

    public void Post(Action action) => _dispatcher.BeginInvoke(action);
}

internal sealed class WpfClipboardService : IClipboardService
{
    public void SetText(string text)
    {
        // Gli appunti possono essere momentaneamente occupati da un altro processo.
        for (int attempt = 0; ; attempt++)
        {
            try
            {
                Clipboard.SetDataObject(text, true);
                return;
            }
            catch (COMException) when (attempt < 4)
            {
                Thread.Sleep(60);
            }
        }
    }
}

internal sealed class WpfDialogService : IDialogService
{
    public Window? Owner { get; set; }

    public string? PickFolder(string title, string? initialFolder)
    {
        var dialog = new OpenFolderDialog { Title = title };
        if (!string.IsNullOrWhiteSpace(initialFolder) && Directory.Exists(initialFolder))
            dialog.InitialDirectory = initialFolder;

        bool? ok = Owner is null ? dialog.ShowDialog() : dialog.ShowDialog(Owner);
        return ok == true ? dialog.FolderName : null;
    }

    public string? PickSaveFile(string title, string suggestedFileName, string filter)
    {
        var dialog = new SaveFileDialog
        {
            Title = title,
            FileName = suggestedFileName,
            Filter = filter,
            AddExtension = true,
            OverwritePrompt = true
        };

        bool? ok = Owner is null ? dialog.ShowDialog() : dialog.ShowDialog(Owner);
        return ok == true ? dialog.FileName : null;
    }

    public string? PickOpenFile(string title, string filter)
    {
        var dialog = new OpenFileDialog
        {
            Title = title,
            Filter = filter,
            CheckFileExists = true
        };

        bool? ok = Owner is null ? dialog.ShowDialog() : dialog.ShowDialog(Owner);
        return ok == true ? dialog.FileName : null;
    }

    public void ShowMessage(string title, string message, MessageKind kind)
    {
        var dialog = new MessageDialog(title, message, kind);
        if (Owner is not null) dialog.Owner = Owner;
        dialog.ShowDialog();
    }
}

internal static class DarkTitleBar
{
    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

    /// <summary>Attiva la barra del titolo scura (Windows 10 20H1+ / Windows 11). Fallisce in silenzio altrove.</summary>
    public static void Apply(Window window)
    {
        try
        {
            IntPtr handle = new System.Windows.Interop.WindowInteropHelper(window).Handle;
            if (handle == IntPtr.Zero) return;

            int on = 1;
            _ = DwmSetWindowAttribute(handle, 20, ref on, sizeof(int)); // DWMWA_USE_IMMERSIVE_DARK_MODE
            _ = DwmSetWindowAttribute(handle, 19, ref on, sizeof(int)); // valore usato dalle prime build Windows 10
        }
        catch
        {
            // Solo estetica: ignorare.
        }
    }
}
