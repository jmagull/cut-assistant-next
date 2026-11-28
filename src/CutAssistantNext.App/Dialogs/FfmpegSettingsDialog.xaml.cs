using System.Windows;
using CutAssistantNext.App.ViewModels;
using Microsoft.Win32;

namespace CutAssistantNext.App.Dialogs;

public partial class FfmpegSettingsDialog : GeometryWindow
{
    internal FfmpegSettingsDialog(
        FfmpegSettingsViewModel viewModel)
    {
        ArgumentNullException.ThrowIfNull(
            viewModel);

        InitializeComponent();

        DataContext = viewModel;
        Closed += (_, _) => viewModel.Dispose();
    }

    private async void CheckFunctionButton_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is FfmpegSettingsViewModel model) await model.CheckFunctionAsync();
    }

    private void BrowseFfprobeButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        var dialog =
            new OpenFileDialog
            {
                Title = "ffprobe.exe auswählen",
                Filter =
                    "ffprobe.exe|ffprobe.exe|" +
                    "Programme (*.exe)|*.exe|" +
                    "Alle Dateien (*.*)|*.*",
                CheckFileExists = true,
                Multiselect = false
            };

        if (dialog.ShowDialog(this) != true)
        {
            return;
        }

        if (DataContext is not FfmpegSettingsViewModel viewModel)
        {
            return;
        }

        viewModel.FfprobeExecutablePath =
            dialog.FileName;
    }

    private void BrowseFfmpegButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        var dialog =
            new OpenFileDialog
            {
                Title = "ffmpeg.exe auswählen",
                Filter =
                    "ffmpeg.exe|ffmpeg.exe|" +
                    "Programme (*.exe)|*.exe|" +
                    "Alle Dateien (*.*)|*.*",
                CheckFileExists = true,
                Multiselect = false
            };

        if (dialog.ShowDialog(this) != true)
        {
            return;
        }

        if (DataContext is not FfmpegSettingsViewModel viewModel)
        {
            return;
        }

        viewModel.FfmpegExecutablePath =
            dialog.FileName;
    }

    private async void CheckButton_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is FfmpegSettingsViewModel viewModel)
        {
            await viewModel.CheckAsync();
        }
    }

    private void SaveButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (DataContext is FfmpegSettingsViewModel { CanEdit: true })
        {
            DialogResult = true;
        }
    }

    private void CancelButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        DialogResult = false;
    }
}
