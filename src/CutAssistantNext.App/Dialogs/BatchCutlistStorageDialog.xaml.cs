using System.Windows;
using CutAssistantNext.App.Services.Cutting;

namespace CutAssistantNext.App.Dialogs;

internal partial class BatchCutlistStorageDialog : Window
{
    internal BatchCutlistStorageDialog(BatchCutlistStorage mode)
    {
        InitializeComponent();
        if (mode == BatchCutlistStorage.Published)
        {
            Question.Text = "Diese Cutlist wurde bereits auf den Cutlist-Server hochgeladen. Möchtest du zusätzlich eine lokale Kopie speichern?";
            CancelButton.Visibility = Visibility.Collapsed;
        }
        else
        {
            Question.Text = "Die Änderungen an dieser Cutlist sind nicht lokal gespeichert. Bei direkter Übergabe bleiben sie nur in der aktuellen Batch-Sitzung erhalten und gehen beim Beenden von CAN verloren. Möchtest du eine lokale Kopie speichern?";
        }
    }

    internal BatchCutlistChoice Choice { get; private set; }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        Choice = BatchCutlistChoice.Save;
        DialogResult = true;
    }

    private void Direct_Click(object sender, RoutedEventArgs e)
    {
        Choice = BatchCutlistChoice.Direct;
        DialogResult = true;
    }
}
