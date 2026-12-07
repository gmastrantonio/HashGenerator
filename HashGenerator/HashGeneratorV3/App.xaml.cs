using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using ControlzEx.Theming;
using HashGeneratorV3.Core.Services;
using HashGeneratorV3.Core.ViewModels;
using HashGeneratorV3.Services;

namespace HashGeneratorV3;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        ApplyTheme();

        DispatcherUnhandledException += OnUnhandledException;

        var dialogs = new WpfDialogService();
        var viewModel = new MainViewModel(dialogs, new WpfClipboardService(), new WpfDispatcher(Dispatcher));

        var window = new MainWindow { DataContext = viewModel };
        dialogs.Owner = window;
        MainWindow = window;
        window.Show();
    }

    /// <summary>Tema MahApps scuro con l'accento indaco storico dell'app; se la generazione fallisce resta Dark.Blue.</summary>
    private void ApplyTheme()
    {
        try
        {
            var accent = (Color)ColorConverter.ConvertFromString("#7C8CFF");
            Theme? theme = RuntimeThemeGenerator.Current.GenerateRuntimeTheme(ThemeManager.BaseColorDark, accent);
            if (theme is not null)
                ThemeManager.Current.ChangeTheme(this, theme);
        }
        catch
        {
            // Solo estetica: resta il tema di App.xaml.
        }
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
