using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using CutAssistantNext.App.Settings;

namespace CutAssistantNext.App;

public partial class MainWindow
{
    private FrameworkElement[] _standardMarkerChildren = [];
    private FrameworkElement[] _standardPendingChildren = [];
    private FrameworkElement[] _standardActionChildren = [];
    private Button[] _cutEngineButtons = [];
    private readonly Dictionary<Button, CutToolAppearance> _standardToolAppearance = [];
    private InterfaceLayout? _cutToolsLayout;
    private double _standardCutListMinimum;
    private double _standardPendingLabelFontSize;
    private FontWeight _standardPendingLabelFontWeight;
    private TextWrapping _standardPendingLabelWrapping;

    private sealed record CutToolAppearance(double MinWidth, double Height, double MinHeight, Thickness Margin,
        Thickness Padding, HorizontalAlignment Alignment, VerticalAlignment VerticalAlignment, object Content, DataTemplate? ContentTemplate);

    private void InitializeCutToolLayout()
    {
        _standardMarkerChildren = CutMarkersPanel.Children.Cast<FrameworkElement>().ToArray();
        _standardPendingChildren = PendingStartPanel.Children.Cast<FrameworkElement>().ToArray();
        _standardActionChildren = CutActionsPanel.Children.Cast<FrameworkElement>().ToArray();
        _cutEngineButtons = StandardCutEnginesPanel.Children.Cast<Button>().ToArray();
        _standardCutListMinimum = RemoveSegmentsGrid.MinHeight;
        foreach (var button in _standardMarkerChildren.Concat(_standardPendingChildren)
            .Concat(_standardActionChildren).OfType<Button>().Concat(_cutEngineButtons))
        {
            _standardToolAppearance.Add(button, CaptureCutTool(button));
        }
        _standardPendingLabelFontSize = PendingStartLabel.FontSize;
        _standardPendingLabelFontWeight = PendingStartLabel.FontWeight;
        _standardPendingLabelWrapping = PendingStartLabel.TextWrapping;
        CutContentGrid.LayoutUpdated += (_, _) => UpdateCutToolContentHeight();
        InitializePowerUser2Appearance();
    }

    internal void ApplyCutToolLayout(bool powerUser) => ApplyCutToolLayout(
        powerUser ? InterfaceLayout.PowerUser : InterfaceLayout.Standard);

    internal void ApplyCutToolLayout(InterfaceLayout layout)
    {
        if (!Enum.IsDefined(layout)) throw new ArgumentOutOfRangeException(nameof(layout));
        if (_cutToolsLayout == layout) return;
        RestoreStandardCutTools();
        RestorePowerUser2Appearance();
        _cutToolsLayout = layout;
        var powerUser = layout != InterfaceLayout.Standard;
        StandardCutHeader.Visibility = CutMarkersPanel.Visibility = CutActionsPanel.Visibility =
            powerUser ? Visibility.Collapsed : Visibility.Visible;
        PowerCutHeader.Visibility = PowerCutMarkersGrid.Visibility = PowerCutActionsGrid.Visibility =
            powerUser ? Visibility.Visible : Visibility.Collapsed;

        if (powerUser)
        {
            var template = (DataTemplate)FindResource("PowerToolButtonContentTemplate");
            foreach (var button in _standardToolAppearance.Keys)
            {
                button.MinWidth = 0;
                button.Height = 36;
                button.Margin = new Thickness(0);
                button.Padding = new Thickness(8, 0, 8, 0);
                button.HorizontalAlignment = HorizontalAlignment.Stretch;
                button.ContentTemplate = template;
            }
            // Reuse only the existing cutting tools. The player and table never change parents.
            MoveCutTool(VideoStartButton, PowerCutMarkersGrid, 0, 0);
            MoveCutTool(VideoEndButton, PowerCutMarkersGrid, 0, 2);
            MoveCutTool(CutStartButton, PowerCutMarkersGrid, 2, 0);
            MoveCutTool(CutEndButton, PowerCutMarkersGrid, 2, 2);
            MoveCutTool(PendingStartLabel, PowerPendingGrid, 0, 0);
            MoveCutTool(PendingStartTime, PowerPendingGrid, 0, 1);
            MoveCutTool(FrameLoupeButton, PowerPendingGrid, 0, 2);
            PendingStartLabel.FontSize = 12;
            PendingStartLabel.FontWeight = FontWeights.Normal;
            PendingStartLabel.TextWrapping = TextWrapping.Wrap;
            FrameLoupeButton.Margin = new Thickness(8, 0, 0, 0);

            MoveCutTool(RemoveCutSegmentButton, PowerCutActionsGrid, 0, 0);
            RemoveCutSegmentButton.MinWidth = 110;
            RemoveCutSegmentButton.HorizontalAlignment = HorizontalAlignment.Right;
            for (var index = 0; index < _cutEngineButtons.Length; index++)
            {
                var button = _cutEngineButtons[index];
                MoveCutTool(button, PowerCutEnginesGrid, index);
                button.Margin = new Thickness(0, index == 0 ? 0 : 6, 0, 0);
                button.ContentTemplate = null;
                button.FontSize = 12;
            }
            MoveCutTool(ReopenCutReviewButton, PowerCutEnginesGrid, 3);
            ReopenCutReviewButton.Margin = new Thickness(0, 16, 0, 0);
            MoveCutTool(LoadCutlistButton, PowerCutlistsGrid, 0, 0);
            MoveCutTool(LoadServerCutlistButton, PowerCutlistsGrid, 0, 2);
            MoveCutTool(GenerateCutlistButton, PowerCutlistsGrid, 2, 0);
            MoveCutTool(UploadCutlistButton, PowerCutlistsGrid, 2, 2);
            MoveCutTool(RateCurrentCutlistButton, PowerCutlistsGrid, 3);
            Grid.SetColumnSpan(RateCurrentCutlistButton, 3);
            RateCurrentCutlistButton.Margin = new Thickness(0, 8, 0, 0);
            MoveCutTool(NamingBatchButtons, PowerNamingGrid);
            NamingBatchButtons.Width = double.NaN;
            NamingBatchButtons.Margin = new Thickness(0);
        }
        if (layout == InterfaceLayout.PowerUser2) ApplyPowerUser2Tools();
        UpdateCutToolContentHeight();
    }

    private void RestoreStandardCutTools()
    {
        foreach (var element in _standardMarkerChildren) MoveCutTool(element, CutMarkersPanel);
        foreach (var element in _standardPendingChildren) MoveCutTool(element, PendingStartPanel);
        foreach (var element in _standardActionChildren) MoveCutTool(element, CutActionsPanel);
        foreach (var button in _cutEngineButtons) MoveCutTool(button, StandardCutEnginesPanel);
        NamingBatchButtons.Width = 210;
        NamingBatchButtons.Margin = new Thickness(12, 0, 0, 6);
        foreach (var (button, appearance) in _standardToolAppearance) RestoreCutTool(button, appearance);
        PendingStartLabel.FontSize = _standardPendingLabelFontSize;
        PendingStartLabel.FontWeight = _standardPendingLabelFontWeight;
        PendingStartLabel.TextWrapping = _standardPendingLabelWrapping;
        RemoveSegmentsGrid.MinHeight = _standardCutListMinimum;
    }

    private static CutToolAppearance CaptureCutTool(Button button) => new(button.MinWidth,
        button.Height, button.MinHeight, button.Margin, button.Padding, button.HorizontalAlignment, button.VerticalAlignment,
        button.Content, button.ContentTemplate);

    private static void RestoreCutTool(Button button, CutToolAppearance appearance)
    {
        button.MinWidth = appearance.MinWidth;
        button.Height = appearance.Height;
        button.MinHeight = appearance.MinHeight;
        button.Margin = appearance.Margin;
        button.Padding = appearance.Padding;
        button.HorizontalAlignment = appearance.Alignment;
        button.VerticalAlignment = appearance.VerticalAlignment;
        if (!BindingOperations.IsDataBound(button, ContentControl.ContentProperty)) button.Content = appearance.Content;
        button.ContentTemplate = appearance.ContentTemplate;
    }

    private static void MoveCutTool(FrameworkElement element, Panel target, int row = 0, int column = 0)
    {
        if (element.Parent is Panel parent) parent.Children.Remove(element);
        Grid.SetRow(element, row);
        Grid.SetColumn(element, column);
        Grid.SetRowSpan(element, 1);
        Grid.SetColumnSpan(element, 1);
        target.Children.Add(element);
    }

    private void UpdateCutToolContentHeight()
    {
        if (_cutToolsLayout is null or InterfaceLayout.Standard)
        {
            CutContentGrid.Height = double.NaN;
            CutContentGrid.MinHeight = 0;
            return;
        }
        // Bound the table to the remaining height so a long cutlist scrolls inside the table.
        // If the fixed tools need more space, the surrounding viewport scrolls instead of clipping.
        var rowHeight = (RemoveSegmentsGrid.ItemContainerGenerator.ContainerFromIndex(0) as DataGridRow)?.ActualHeight ?? 0;
        var minimumRowHeight = RemoveSegmentsGrid.FontSize * 2;
        var headerHeight = double.IsNaN(RemoveSegmentsGrid.ColumnHeaderHeight)
            ? minimumRowHeight : RemoveSegmentsGrid.ColumnHeaderHeight;
        RemoveSegmentsGrid.MinHeight = Math.Ceiling(headerHeight + 7 * Math.Max(rowHeight, minimumRowHeight)
            + RemoveSegmentsGrid.BorderThickness.Top + RemoveSegmentsGrid.BorderThickness.Bottom);
        var markersHeight = PowerCutMarkersGrid.Visibility == Visibility.Visible ? PowerCutMarkersGrid.DesiredSize.Height : 0;
        var minimum = PowerCutHeader.DesiredSize.Height + markersHeight +
            PowerCutActionsGrid.DesiredSize.Height + CutEngineRecommendationText.DesiredSize.Height + RemoveSegmentsGrid.MinHeight + RemoveSegmentsGrid.Margin.Top;
        var height = Math.Max(minimum, CutContentScrollViewer.ViewportHeight);
        if (!double.IsFinite(height)) return;
        if (double.IsNaN(CutContentGrid.Height) || Math.Abs(CutContentGrid.Height - height) > 0.5)
        {
            CutContentGrid.Height = height;
        }
        CutContentGrid.MinHeight = 0;
    }
}
