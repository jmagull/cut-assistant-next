using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;

namespace CutAssistantNext.App.Dialogs;

internal static class LightAudioChoicePresentation
{
    internal static void Apply(Button omitTrack, Button mp4Box)
    {
        SetContent(omitTrack, "Fehlerhafte Tonspur abwählen", "Framegenauer Schnitt mit otr-can Light");
        SetContent(mp4Box, "Alle Tonspuren behalten", "Keyframebasierter Schnitt mit MP4Box");
    }

    private static void SetContent(Button button, string heading, string description)
    {
        button.Width = 260;
        button.Content = new StackPanel
        {
            Children =
            {
                new TextBlock { Text = heading, FontWeight = FontWeights.SemiBold, TextAlignment = TextAlignment.Center },
                new TextBlock { Text = description, TextAlignment = TextAlignment.Center, TextWrapping = TextWrapping.Wrap },
            },
        };
        AutomationProperties.SetName(button, heading + ". " + description);
    }
}
