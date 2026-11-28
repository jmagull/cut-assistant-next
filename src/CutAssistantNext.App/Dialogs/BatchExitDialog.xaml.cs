using System.Windows;

namespace CutAssistantNext.App.Dialogs;

internal partial class BatchExitDialog : Window
{
    internal BatchExitDialog() => InitializeComponent();

    private void Confirm_Click(object sender, RoutedEventArgs e) => DialogResult = true;
}
