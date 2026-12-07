using System.Windows;
using System.Windows.Media;
using HashGeneratorV3.Core.Services;
using MahApps.Metro.Controls;
using MahApps.Metro.IconPacks;

namespace HashGeneratorV3;

public partial class MessageDialog : MetroWindow
{
    public MessageDialog(string title, string message, MessageKind kind)
    {
        InitializeComponent();

        Title = title;
        TitleText.Text = title;
        MessageText.Text = message;

        (PackIconMaterialKind icon, string? brushKey) = kind switch
        {
            MessageKind.Error => (PackIconMaterialKind.AlertCircleOutline, "RemovedBrush"),
            MessageKind.Warning => (PackIconMaterialKind.AlertOutline, "ModifiedBrush"),
            _ => (PackIconMaterialKind.InformationOutline, (string?)null)
        };
        KindIcon.Kind = icon;
        if (brushKey is not null)
        {
            var brush = (Brush)FindResource(brushKey);
            KindIcon.Foreground = brush;
            GlowBrush = brush;
        }
    }

    private void Ok_Click(object sender, RoutedEventArgs e) => Close();
}
