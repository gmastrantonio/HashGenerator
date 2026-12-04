using System.Windows;
using System.Windows.Threading;
using HashGeneratorV3.Core.Services;
using HashGeneratorV3.Core.ViewModels;
using HashGeneratorV3.Services;

namespace HashGeneratorV3;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        DispatcherUnhandledException += OnUnhandledException;

        var dialogs = new WpfDialogService();
        var viewModel = new MainViewModel(dialogs, new WpfClipboardService(), new WpfDispatcher(Dispatcher));

        var window = new MainWindow { DataContext = viewModel };
        dialogs.Owner = window;
        MainWindow = window;
        window.Show();
    }

    private void OnUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        e.Handled = true;
        try
        {
            new MessageDialog("Errore imprevisto", e.Exception.Message, MessageKind.Error)
            {
                Owner = MainWindow
            }.ShowDialog();
        }
        catch
        {
            MessageBox.Show(e.Exception.Message, "Errore imprevisto", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
