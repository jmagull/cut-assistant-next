using System.Windows;
using CutAssistantNext.App.Settings;

namespace CutAssistantNext.App.Dialogs;

/// <summary>Common WPF base for CAN-owned resizable windows.</summary>
public class GeometryWindow : Window
{
    private protected string? GeometryRole { get; set; }
    private protected WindowSettingsStore? CustomGeometryStore { get; set; }
    private protected virtual WindowSettingsStore GeometryStore =>
        CustomGeometryStore ?? WindowGeometryCatalog.CreateStore(GetType(), GeometryRole);
    private protected virtual WindowSettings SupplementGeometry(WindowSettings geometry) => geometry;

    public GeometryWindow()
    {
        WindowGeometryPersistence.Attach(this,
            () => GeometryStore,
            SupplementGeometry);
    }

    private protected void CommitGeometry() => WindowGeometryPersistence.Commit(this);
}

