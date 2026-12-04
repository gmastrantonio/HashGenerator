using System.Windows;
using System.Windows.Media;
using HashGeneratorV3.Core.Services;
using HashGeneratorV3.Services;

namespace HashGeneratorV3;

public partial class MessageDialog : Window
{
    public MessageDialog(string title, string message, MessageKind kind)
    {
        InitializeComponent();

        Title = title;
        TitleText.Text = title;
        MessageText.Text = message;

        string brushKey = kind switch
        {
            MessageKind.Error => "RemovedBrush",
            MessageKind.Warning => "ModifiedBrush",
            _ => "AccentBrush"
        };
        KindBar.Background = (Brush)FindResource(brushKey);

        SourceInitialized += (_, _) => DarkTitleBar.Apply(this);
    }

    private void Ok_Click(object sender, RoutedEventArgs e) => Close();
}
