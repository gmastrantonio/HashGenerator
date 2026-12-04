using System.IO;
using System.Windows;
using System.Windows.Controls;
using HashGeneratorV3.Services;

namespace HashGeneratorV3;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        SourceInitialized += (_, _) => DarkTitleBar.Apply(this);
    }

    // Trascinamento di una cartella (o di un file: si usa la sua cartella) sulle caselle di percorso.
    private void PathBox_PreviewDragOver(object sender, DragEventArgs e)
    {
        e.Effects = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
        e.Handled = true;
    }

    private void PathBox_Drop(object sender, DragEventArgs e)
    {
        if (sender is TextBox box &&
            e.Data.GetData(DataFormats.FileDrop) is string[] paths &&
            paths.Length > 0)
        {
            string first = paths[0];
            box.Text = Directory.Exists(first) ? first : (Path.GetDirectoryName(first) ?? first);
        }
        e.Handled = true;
    }
}
